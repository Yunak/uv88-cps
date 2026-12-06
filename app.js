
'use strict';
// ============ 协议（逆向自 UV88对讲机写频241126.exe） ============
const CMD_CONNECT=[52,82,5,16,155], CMD_END=[52,82,5,238,121], ACK=0x06, HEAD=0x52, FRAME=1028;
const READ_MAP=[{s:8,e:11,buf:'CFG',off:8},{s:16,e:63,buf:'ALL',off:16},{s:112,e:239,buf:'ZONE',off:112},{s:856,e:859,buf:'FM',off:856}];
const WRITE_MAP=[{cmd:0x90,n:4,buf:'CFG'},{cmd:0x91,n:48,buf:'ALL'},{cmd:0x92,n:128,buf:'ZONE'},{cmd:0x99,n:4,buf:'FM'}];
const $=id=>document.getElementById(id);
function log(s,c){const l=$('log');l.innerHTML+=`<span style="color:${c||'#9f9'}">${tr(s)}</span>\n`;l.scrollTop=l.scrollHeight;}
function sum(b,o,n){let s=0;for(let i=0;i<n;i++)s=(s+b[o+i])&0xFF;return s;}
function setStat(s,ok){$('status').textContent=tr(s);$('status').style.color=ok===false?'#e55':'#4caf50';}

// ============ 数据缓冲 ============
const data={CFG:new Uint8Array(4096),ALL:new Uint8Array(49152),ZONE:new Uint8Array(131072),FM:new Uint8Array(4096)};
const bufPic=new Uint8Array(4096);
let connected=false, port=null, writer=null, keepReading=false, reader=null;
let busy=false;
let recvBuf=new Uint8Array(8192), recvLen=0;

// ============ 串口引擎 ============
function clearRecv(){recvLen=0;}
async function readLoop(){
  while(port&&port.readable&&keepReading){
    reader=port.readable.getReader();
    try{ while(true){ const {value,done}=await reader.read(); if(done)break;
      if(recvLen+value.length>recvBuf.length){const nb=new Uint8Array(recvBuf.length*2);nb.set(recvBuf.subarray(0,recvLen));recvBuf=nb;}
      recvBuf.set(value,recvLen); recvLen+=value.length; }
    }catch(e){} finally{ try{reader.releaseLock();}catch(e){} }
  }
}
function waitFor(n,t=3000){return new Promise(res=>{const t0=Date.now();(function c(){if(recvLen>=n){const b=recvBuf.subarray(0,n);recvBuf.copyWithin(0,n,recvLen);recvLen-=n;res(b);return;}if(Date.now()-t0>t){res(null);return;}setTimeout(c,5);})();});}
async function connect(){
  try{
    if(connected||(port&&port.readable&&keepReading)){log('端口已打开');return true;}
    port=await navigator.serial.requestPort();
    try{ await port.open({baudRate:115200,dataBits:8,stopBits:1,parity:'none',flowControl:'none'}); }
    catch(e){ if(!String(e.message).includes('already open')) throw e; }
    writer=port.writable.getWriter();
    try{ await port.setSignals({dataTerminalReady:true,requestToSend:true}); }catch(e){}
    keepReading=true; recvLen=0; readLoop();
    let ok=false;
    for(let i=0;i<3;i++){
      clearRecv(); await writer.write(new Uint8Array(CMD_CONNECT));
      const r=await waitFor(1,900);
      if(r&&r[0]!==0x00){ok=true;break;}
      await new Promise(x=>setTimeout(x,200));
    }
    await new Promise(x=>setTimeout(x,150)); clearRecv();
    connected=ok; updateButtons();
    if(ok){setStat('已连接');log('连接成功');}
    else{setStat('无应答',false);log('连接失败：设备无应答。检查开机状态/写频线插耳机孔/原厂工具是否占用串口。','#f66');await disconnect();}
    return ok;
  }catch(e){log('串口错误: '+e.message,'#f66');return false;}
}
async function disconnect(){
  const was=connected||(port&&port.readable&&keepReading);
  try{ if(writer&&was) await writer.write(new Uint8Array(CMD_END)); }catch(e){}
  keepReading=false;
  try{reader&&reader.cancel();}catch(e){}
  await new Promise(x=>setTimeout(x,100));
  try{writer&&writer.releaseLock();}catch(e){} writer=null;
  try{port&&port.close();}catch(e){}
  connected=false; setStat('未连接'); updateButtons();
  if(was) log('已断开');
}
function updateButtons(){for(const id of ['btnRead','btnWrite','btnCalTime','btnPicWrite'])$(id).disabled=!connected||busy;}

// ============ 读频 ============
async function doRead(){
  if(busy)return;
  if(!await ensureConn())return;
  busy=true; updateButtons();
  showProgress('读频中…',READ_MAP.reduce((a,m)=>a+m.e-m.s+1,0));
  let done=0;
  try{
    for(const m of READ_MAP){
      for(let blk=m.s;blk<=m.e;blk++){
        const req=new Uint8Array([HEAD,(blk>>8)&0xFF,blk&0xFF,0]); req[3]=sum(req,0,3);
        clearRecv(); await writer.write(req);
        const r=await waitFor(FRAME,2500);
        if(!r||r[0]!==HEAD) throw new Error(`块 ${blk} 读超时`);
        if(r[FRAME-1]!==sum(r,0,FRAME-1)) throw new Error(`块 ${blk} 校验错`);
        data[m.buf].set(r.subarray(3,3+1024),(blk-m.off)*1024);
        done++; $('prog').value=done;
      }
    }
    await writer.write(new Uint8Array(CMD_END));
    log(`读频完成：${done} 块`);
    buildAll(); saveLocal();
  }catch(e){log('读频失败: '+e.message,'#f66');}
  hideProgress();
  busy=false; updateButtons();
}
// ============ 写频 ============
async function doWrite(){
  if(busy)return;
  if(!await ensureConn())return;
  if(!confirm('确定写入对讲机？'))return;
  saveAll();
  const pic=$('chkPicNorm').checked;
  const total=1+WRITE_MAP.reduce((a,m)=>a+m.n,0)+(pic?4:0);
  busy=true; updateButtons();
  showProgress('写频中…',total);
  let done=0;
  try{
    const q=new Uint8Array([HEAD,0,0,HEAD]);
    clearRecv(); await writer.write(q);
    let r=await waitFor(FRAME,2500);
    if(r&&r.length>=FRAME&&r[1]===0&&r[2]===0){done++;$('prog').value=done;}
    // 写频握手后需重读块8（密码区）——原版 case3 流程：验证 CFG[0..11] 密码后再开始写
    const b8=new Uint8Array([HEAD,0,8,0x5A]);
    clearRecv(); await writer.write(b8);
    r=await waitFor(FRAME,2500);
    if(r&&r.length>=FRAME&&r[1]===0&&r[2]===8&&r[FRAME-1]===sum(r,0,FRAME-1)){done++;$('prog').value=done;}
    for(const m of WRITE_MAP){
      for(let blk=0;blk<m.n;blk++){
        const f=new Uint8Array(FRAME);
        f[0]=m.cmd;f[1]=(blk>>8)&0xFF;f[2]=blk&0xFF;
        f.set(data[m.buf].subarray(blk*1024,(blk+1)*1024),3);
        f[FRAME-1]=sum(f,0,FRAME-1);
        clearRecv(); await writer.write(f);
        const a=await waitFor(1,2500);
        if(!a||a[0]!==ACK) throw new Error(`cmd=${hex(m.cmd)} 块${blk} 无ACK`);
        done++; $('prog').value=done;
      }
    }
    if(pic){
      for(let blk=0;blk<4;blk++){
        const f=new Uint8Array(FRAME);
        f[0]=0x9A;f[1]=0;f[2]=blk;
        f.set(bufPic.subarray(blk*1024,(blk+1)*1024),3);
        f[FRAME-1]=sum(f,0,FRAME-1);
        clearRecv(); await writer.write(f);
        const a=await waitFor(1,2500);
        if(!a||a[0]!==ACK) throw new Error(`开机画面块${blk} 无ACK`);
        done++; $('prog').value=done;
      }
    }
    await writer.write(new Uint8Array(CMD_END));
    log(`写频完成：${done} 块${pic?'（含开机画面）':''}`);
  }catch(e){log('写频失败: '+e.message,'#f66');}
  hideProgress();
  busy=false; updateButtons();
}
async function ensureConn(){
  if(connected)return true;
  log('串口未连接，尝试连接…');
  return await connect();
}
// ============ 独立写开机画面（原版 case5 流程） ============
async function writePic(){
  if(!await ensureConn())return;
  showProgress('写入开机画面…',4);
  try{
    for(let blk=0;blk<4;blk++){
      const f=new Uint8Array(FRAME);
      f[0]=0x9A;f[1]=0;f[2]=blk;
      f.set(bufPic.subarray(blk*1024,(blk+1)*1024),3);
      f[FRAME-1]=sum(f,0,FRAME-1);
      clearRecv(); await writer.write(f);
      const a=await waitFor(1,2500);
      if(!a||a[0]!==ACK) throw new Error(`块${blk} 无ACK`);
      $('prog').value=blk+1;
    }
    await writer.write(new Uint8Array(CMD_END));
    log('开机画面写入完成');
  }catch(e){log('开机画面写入失败: '+e.message,'#f66');}
  hideProgress();
}
// ============ 校时（bufCalTime: '*'+YYMMDDHHMMSS+'#'） ============
async function calTime(){
  if(!await ensureConn())return;
  const d=new Date();
  const p=v=>String(v).padStart(2,'0');
  const s='*'+p(d.getFullYear()%100)+p(d.getMonth()+1)+p(d.getDate())+p(d.getHours())+p(d.getMinutes())+p(d.getSeconds())+'#';
  await writer.write(new Uint8Array([...s].map(c=>c.charCodeAt(0))));
  log('校时已发送: '+s);
}
function hex(b,n){return b.toString(16).padStart(n||2,'0').toUpperCase();}
// ============ 选项表（全部逆向自原版 cbox*.Items） ============
const ONOFF=['关闭','开启'];
const LOCKMODE=['不锁定','仅接收','锁定'];
const L43=['关闭','5','10','15','30'].concat([...Array(38)].map((_,i)=>String(45+i*15))); // 43项 定时器
const L43_SAVE=['0','5','10','15','30'].concat([...Array(38)].map((_,i)=>String(45+i*15))); // 省电开始首项"0"
const L41=['关闭'].concat([5,10,15,30,45,60,75,90,105,120,135,150,165,180,195,210,225,240,255,270,285,300,315,330,345,360,375,390,405,420,435,450,465,480,495,510,525,540,555,570,585,600].map(String)); // TOT 43项（原版 cboxTOT：关闭,5,10,15,30,45,...600）
const STEP=['0.25K','1.25K','2.5K','5K','6.25K','10K','12.5K','20K','25K','50K','100K','500K','1M','5M'];
const SIDEKEYS=['无定义','监听','功率切换','双频守候','优先发射','扫描','背光灯开关','发射结束音','收音机','脱网倒频','紧急报警','一键测频','远程解亚音','发送单音','状态查询','接收解调制式','频谱模式','静噪','步进频率','保存信道','声控','强制休眠','NOAA天气预报','GPS','信道显示切换'];
const UTC=['UTC 0','UTC+1','UTC+2','UTC+3','UTC+3.5','UTC+4','UTC+5','UTC+5.5','UTC+6','UTC+7','UTC+8','UTC+9','UTC+10','UTC+11','UTC+12','UTC-1','UTC-2','UTC-3','UTC-4','UTC-5','UTC-6','UTC-7','UTC-8','UTC-9','UTC-10','UTC-11','UTC-12'];
const GPSBAUD=['4800','9600','14400','19200','38400','56000','57600','115200','128000','256000'];
const WORKMODE=['频率模式','信道模式','区域模式'], DISPMODE=['显示信道','显示频率','显示信道名'];
const ROSTER=['关闭','结束音1','结束音2','MDC1200'];
const MS21=['0'].concat([...Array(20)].map((_,i)=>(i+1)*100+'ms'));
const MS18=[...Array(18)].map((_,i)=>(30+i*10)+'ms');
const VOXDELAY=['0','0.5','1','1.5','2','2.5','3','3.5','4','4.5','5'];
const DETECT=['18-64MHz','64-136MHz','136-174MHz','174-240MHz','240-320MHz','320-400MHz','400-480MHz','480-560MHz','560-640MHz','840-920MHz','920-1000MHz'];
const DTMFSEL=[...Array(16)].map((_,i)=>'DTMF-'+String(i+1).padStart(2,'0'));
const DWELL=[...Array(31)].map((_,i)=>String(i));
// ============ 信道结构 48B（bufAll / CFG+1024 VFO） ============
const MODES=['FM','AM','SSB'], BANDS=['宽带','窄带'], POWERS=['低','高'];
const TXPRI=['关闭','载波匹配','亚音匹配'], CTDCS=['标准亚音','加密1','加密2','加密3','解码亚音'];
const SCRAM=['关闭','1','2','3','4','5','6','7','8'], TAIL=['关闭','开启'];
function encSub(t){ if(!t||t==='无')return 0; try{ if(t[0]!=='D'){return (parseInt(t.replace('.',''))&0xFFF)|0x1000;} const n=((t.charCodeAt(1)-48)*64+(t.charCodeAt(2)-48)*8+(t.charCodeAt(3)-48))&0xFFF; return n|(t[4]==='I'?0x3000:0x2000);}catch(e){return 0;} }
function decSub(b0,b1){ const ty=b0&0xF0, n=((b0&0xF)<<8)|b1;
  if(ty===0x10)return (n/10).toFixed(1);
  if(ty===0x20)return 'D'+n.toString(8).padStart(3,'0')+'N';
  if(ty===0x30)return 'D'+n.toString(8).padStart(3,'0')+'I';
  return '无'; }
// ============ 亚音标准表（逆向自原版 cboxContacts.AddRange，DCS_NO 512项全表） ============
// CTCSS：50 个标准音（67.0–254.1 Hz）；DCS：标准 104 组（D023–D754），每组分 N/I 极性。
const CTCSS_TONES=['67.0','69.3','71.9','74.4','77.0','79.7','82.5','85.4','88.5','91.5','94.8','97.4','100.0','103.5','107.2','110.9','114.8','118.8','123.0','127.3','131.8','136.5','141.3','146.2','151.4','156.7','159.8','162.2','165.5','167.9','171.3','173.8','177.3','179.9','183.5','186.2','189.9','192.8','196.6','199.5','203.5','206.5','210.7','218.1','225.7','229.1','233.6','241.8','250.3','254.1'];
// DCS 八进制组（标准 104 组），生成 DxxxN + DxxxI 两种极性。
const DCS_OCT=['023','025','026','031','032','036','043','047','051','053','054','065','071','072','073','074','114','115','116','122','125','131','132','134','143','145','152','155','156','162','165','172','174','205','212','223','225','226','243','244','245','246','251','252','255','261','263','265','266','271','274','306','311','315','325','331','332','343','346','351','356','364','365','371','411','412','413','423','431','432','445','446','452','454','455','462','464','465','466','503','506','516','523','526','532','546','565','606','612','624','627','631','632','645','654','662','664','703','712','723','731','732','734','743','754'];
const SUB_OPTIONS=[['无','无'],...CTCSS_TONES.map(t=>['CTCSS '+t,t]),...DCS_OCT.map(o=>['DCS D'+o+'N','D'+o+'N']),...DCS_OCT.map(o=>['DCS D'+o+'I','D'+o+'I'])];
// 自定义 CTCSS：60.0–254.9 Hz，0.1Hz 步进（固件按 0.1Hz 分辨率原始值存储，12 位）。
function customCtcPrompt(curVal){
  const v=prompt('自定义 CTCSS 亚音（60.0–254.9 Hz，一位小数）', curVal && curVal[0]!=='D' ? curVal : '');
  if(v===null) return null;                 // 用户取消
  const m=/^\s*(\d{2,3})(?:\.(\d))?\s*$/.exec(v);
  if(!m) { alert('格式错误：请输入如 88.0、179.9、250.0'); return null; }
  const hz=parseFloat(m[1]+'.'+(m[2]||'0'));
  if(hz<60.0 || hz>254.9){ alert('超出范围：仅支持 60.0–254.9 Hz'); return null; }
  return hz.toFixed(1);
}
function subSelectHtml(field,val){
  const cur=(val && val[0]==='D') ? val : (val && val!=='无' ? val : '无');
  const isStdCt=CTCSS_TONES.includes(cur);
  const h=`<select data-f="${field}" title="亚音" onchange="subOnChange(this,'${field}')">`+
    `<option value="无" ${cur==='无'?'selected':''}>${tr('无')}</option>`+
    `<optgroup label="${tr('CTCSS 模拟亚音（标准）')}">${CTCSS_TONES.map(t=>`<option value="${t}" ${val===t?'selected':''}>${t} Hz</option>`).join('')}</optgroup>`+
    `<optgroup label="${tr('DCS 数字亚音 (N)')}">${DCS_OCT.map(o=>{const v='D'+o+'N';return `<option value="${v}" ${val===v?'selected':''}>${v}</option>`;}).join('')}</optgroup>`+
    `<optgroup label="${tr('DCS 数字亚音 (I)')}">${DCS_OCT.map(o=>{const v='D'+o+'I';return `<option value="${v}" ${val===v?'selected':''}>${v}</option>`;}).join('')}</optgroup>`+
    `<optgroup label="${tr('CTCSS 自定义')}">`+
      (isStdCt ? '' : `<option value="${cur}" selected>${cur} Hz（自定义）</option>`)+
      `<option value="__CUSTOM__">${tr('自定义…')}</option>`+
    `</optgroup></select>`;
  return h;
}
// 下拉 onchange：若选中「自定义…」则弹输入框，覆盖当前选中值。
function subOnChange(sel,field){
  if(sel.value!=='__CUSTOM__') return;
  const cur=(sel.dataset.cur || '');
  const r=customCtcPrompt(cur);
  if(r===null){ sel.value=cur || '无'; return; }
  // 在“CTCSS 自定义”组插入/更新选中项
  let opt=sel.querySelector(`option[data-custom="1"]`);
  if(!opt){ opt=document.createElement('option'); opt.dataset.custom='1'; const g=sel.querySelector('optgroup[label="CTCSS 自定义"]'); g.insertBefore(opt, g.lastChild); }
  opt.value=r; opt.textContent=r+' Hz（自定义）'; opt.selected=true; opt.dataset.custom='1';
  sel.dataset.cur=r;
}
// ============ GBK 编解码（自包含，内置 GB2312 全字表，不依赖浏览器） ============
// 原版用 Encoding.Convert(utf8,gbk) 写入、gbk->utf8 读取，设备存 GBK 字节。
// 浏览器 TextEncoder 只输出 UTF-8，TextDecoder 对 gbk 的支持因环境而异，
// 且 gput 之前误用 UTF-8 编码导致中文写回设备后按 GBK 显示乱码。
// 这里内置 GB2312（区1-9符号 + 区16-87汉字，共 7478 字）双向映射表。
const _GBB64='IBghGCIYIxgkGCUYJhgnGCgYKRgqGCsYLBgtGC4YLxgwGDEYMhgzGDQYNRg2GDcYOBg5GDoYOxg8GD0YPhg/GEAYQRhCGEMYRBhFGEYYRxhIGEkYShhLGEwYTRhOGE8YUBhRGFIYUxhUGFUYVhhXGFgYWRhaGFsYXBhdGF4YXxhgGGEYYhhjGGQYZRhmGGcYaBhpGGoYaxhsGG0YbhhvGHAYcRhyGHMYdBh1GHYYdxh4GHkYehh7GHwYfRjeGN8Y4BjhGOIY4xjkGOUY5hjnGO4Y7xjwGPEY8hjzGPQY9Rj2GPcY+Bj5GPoY+xj8GP0Y/hj/GAAZARkCGQMZBBkFGQYZBxkIGQkZChkLGQwZDRkOGQ8ZEBkRGRIZExkUGRUZFhkXGRgZGRkaGRsZHBkdGR4ZHxkiGSMZJBklGSYZJxkoGSkZKhkrGS4ZLxkwGTEZMhkzGTQZNRk2GTcZOBk5GZwZnRmeGZ8ZoBmhGaIZoxmkGaUZphmnGagZqRmqGasZrBmtGa4ZrxmwGbEZshmzGbQZtRm2GbcZuBm5GboZuxm8Gb0Zvhm/GcAZwRnCGcMZxBnFGcYZxxnIGckZyhnLGcwZzRnOGc8Z0BnRGdIZ0xnUGdUZ1hnXGdgZ2RnaGdsZ3BndGd4Z3xngGeEZ4hnjGeQZ5RnmGecZ6BnpGeoZ6xnsGe0Z7hnvGfAZ8RnyGfMZ9Bn1GfYZ9xn4GfkZWhpbGlwaXRpeGl8aYBphGmIaYxpkGmUaZhpnGmgaaRpqGmsabBptGm4abxpwGnEachpzGnQadRp2GncaeBp5Gnoaexp8Gn0afhp/GoAagRqCGoMahBqFGoYahxqIGokaihqLGowajRqOGo8akBqRGpIakxqUGpUalhqXGpgamRqaGpsanBqdGp4anxqgGqEaohqjGqQapRqmGqcaqBqpGqoaqxqsGhgbGRsaGxsbHBsdGx4bHxsgGyEbIhsjGyQbJRsmGycbKBspGyobKxssGy0bLhsvGzAbMRsyGzMbNBs1GzYbNxs4GzkbOhs7GzwbPRs+Gz8bQBtBG0IbQxtEG0UbRhtHG0gbSRtKG0sbTBtNG04bTxtQG1EbUhtTG1QbVRtWG1cbWBtZG1obWxtcG10bXhtfG2AbYRtiG2MbZBtlG2YbZxtoG2kbahtrG2wbbRvWG9cb2BvZG9ob2xvcG90b3hvfG+Ab4RviG+Mb5BvlG+Yb5xvoG+kb6hvrG+wb7Rv2G/cb+Bv5G/ob+xv8G/0b/hv/GwAcARwCHAMcBBwFHAYcBxwIHAkcChwLHAwcDRwVHBYcFxwYHBkcGhwbHBwcHRweHB8cIBwjHCQcJRwmHCccKRwqHJQclRyWHJccmByZHJocmxycHJ0cnhyfHKAcoRyiHKMcpBylHKYcpxyoHKkcqhyrHKwcrRyuHK8csByxHLIcsxy0HMQcxRzGHMccyBzJHMocyxzMHM0czhzPHNAc0RzSHNMc1BzVHNYc1xzYHNkc2hzbHNwc3RzeHN8c4BzhHOIc4xzkHFIdUx1UHVUdVh1XHVgdWR1aHVsdXB1dHV4dXx1gHWEdYh1jHWQdZR1mHWcdaB1pHWodax1sHW4dbx1xHXYddx14HXkdeh17HXwdfR1+HX8dgB2BHYIdgx2EHYUdhh2HHYgdiR2KHYsdjB2NHY4djx2QHZEdkh2THZQdlR2WHZcdmB2ZHZodEx4UHhUeFh4XHhgeGR4aHhseHB4dHh4eHx4gHiEeIh4jHiQeJR4mHiceKB4pHioeKx4sHi0eLh4vHjAeMR4yHjMeNB41HjYeNx44HjkeOh47HjwePR4+Hj8eQB5BHkIeQx5EHkUeRh5HHkgeSR5KHkseTB5NHk4eTx5QHlEeUh5THlQeVR5WHlceWB5ZHloeWx5cHl0eXh5CI0MjRCNFI0YjRyNII0kjSiNLI0wjTSNOI08jUCNRI1IjUyNUI1UjViNXI1gjWSNaI1sjXCNdI14jXyNgI2EjYiNjI2QjZSNmI2cjaCNpI2ojayNsI20jbiNvI3AjcSNyI3MjdCN1I3YjdyN4I3kjeiN7I3wjfSN+I38jgCOBI4IjgyOEI4UjhiOHI4gjiSOKI4sjjCONI44jjyOQI5EjkiOTI5QjlSOWI5cjmCOZI5ojmyOcI50jniOfIwAkASQCJAMkBCQFJAYkByQIJAkkCiQLJAwkDSQOJA8kECQRJBIkEyQUJBUkFiQXJBgkGSQaJBskHCQdJB4kHyQgJCEkIiQjJCQkJSQmJCckKCQpJCokKyQsJC0kLiQvJDAkMSQyJDMkNCQ1JDYkNyQ4JDkkOiQ7JDwkPSQ+JD8kQCRBJEIkQyREJEUkRiRHJEgkSSRKJEskTCRNJE4kTyRQJFEkUiRTJFQkVSRWJFckWCRZJFokWyRcJF0kviS/JMAkwSTCJMMkxCTFJMYkxyTIJMkkyiTLJMwkzSTOJM8k0CTRJNIk0yTUJNUk1iTXJNgk2STaJNsk3CTdJN4k3yTgJOEk4iTjJOQk5STmJOck6CTpJOok6yTsJO0k7iTvJPAk8STyJPMk9CT1JPYk9yT4JPkk+iT7JPwk/ST+JP8kACUBJQIlAyUEJQUlBiUHJQglCSUKJQslDCUNJQ4lDyUQJRElEiUTJRQlFSUWJRclGCUZJRolGyV8JX0lfiV/JYAlgSWCJYMlhCWFJYYlhyWIJYkliiWLJYwljSWOJY8lkCWRJZIlkyWUJZUlliWXJZglmSWaJZslnCWdJZ4lnyWgJaEloiWjJaQlpSWmJaclqCWpJaolqyWsJa0lriWvJbAlsSWyJbMltCW1JbYltyW4JbkluiW7JbwlvSW+Jb8lwCXBJcIlwyXEJcUlxiXHJcglySXKJcslzCXNJc4lzyXQJdEl0iXTJdQl1SXWJdcl2CXZJTomOyY8Jj0mPiY/JkAmQSZCJkMmRCZFJkYmRyZIJkkmSiZLJkwmTSZOJk8mUCZRJlImUyZUJlUmViZXJlgmWSZaJlsmXCZdJl4mXyZgJmEmYiZjJmQmZSZmJmcmaCZpJmomayZsJm0mbiZvJnAmcSZyJnMmdCZ1JnYmdyZ4JnkmeiZ7JnwmfSZ+Jn8mgCaBJoImgyaEJoUmhiaHJogmiSaKJosmjCaNJo4mjyaQJpEmkiaTJpQmlSaWJpcm+Cb5Jvom+yb8Jv0m/ib/JgAnAScCJwMnBCcFJwYnBycIJwknCicLJwwnDScOJw8nECcRJxInEycUJxUnFicXJxgnGScaJxsnHCcdJx4nHycgJyEnIicjJyQnJScmJycnKCcpJyonKycsJy0nLicvJzAnMScyJzMnNCc1JzYnNyc4JzknOic7JzwnPSc+Jz8nQCdBJ0InQydEJ0UnRidHJ0gnSSdKJ0snTCdNJ04nTydQJ1EnUidTJ1QnVSe2J7cnuCe5J7onuye8J70nvie/J8AnwSfCJ8MnxCfFJ8YnxyfIJ8knyifLJ8wnzSfOJ88n0CfRJ9In0yfUJ9Un1ifXJ9gn2SfaJ9sn3CfdJ94n3yfgJ+En4ifjJ+Qn5SfmJ+cn6CfpJ+on6yfsJ+0n7ifvJ/An8SfyJ/Mn9Cf1J/Yn9yf4J/kn+if7J/wn/Sf+J/8nACgBKAIoAygEKAUoBigHKAgoCSgKKAsoDCgNKA4oDygQKBEoEigTKHQodSh2KHcoeCh5KHooeyh8KH0ofih/KIAogSiCKIMohCiFKIYohyiIKIkoiiiLKIwojSiOKI8okCiRKJIokyiUKJUoliiXKJgomSiaKJsonCidKJ4onyigKKEooiijKKQopSimKKcoqCipKKooqyisKK0oriivKLAosSiyKLMotCi1KLYotyi4KLkouii7KLwovSi+KL8owCjBKMIowyjEKMUoxijHKMgoySjKKMsozCjNKM4ozyjQKNEoMikzKTQpNSk2KTcpOCk5KTopOyk8KT0pPik/KUApQSlCKUMpRClFKUYpRylIKUkpSilLKUwpTSlOKU8pUClRKVIpUylUKVUpVilXKVgpWSlaKVspXCldKV4pXylgKWEpYiljKWQpZSlmKWcpaClpKWopaylsKW0pbilvKXApcSlyKXMpdCl1KXYpdyl4KXkpeil7KXwpfSl+KX8pgCmBKYIpgymEKYUphimHKYgpiSmKKYspjCmNKY4pjynwKfEp8inzKfQp9Sn2Kfcp+Cn5Kfop+yn8Kf0p/in/KQAqASoCKgMqBCoFKgYqByoIKgkqCioLKgwqDSoOKg8qECoRKhIqEyoUKhUqFioXKhgqGSoaKhsqHCodKh4qHyogKiEqIiojKiQqJSomKicqKCopKioqKyosKi0qLiovKjAqMSoyKjMqNCo1KjYqNyo4KjkqOio7KjwqPSo+Kj8qQCpBKkIqQypEKkUqRipHKkgqSSpKKksqTCpNKq4qryqwKrEqsiqzKrQqtSq2KrcquCq5Kroquyq8Kr0qviq/KsAqwSrCKsMqxCrFKsYqxyrIKskqyirLKswqzSrOKs8q0CrRKtIq0yrUKtUq1irXKtgq2SraKtsq3CrdKt4q3yrgKuEq4irjKuQq5SrmKucq6CrpKuoq6yrsKu0q7irvKvAq8SryKvMq9Cr1KvYq9yr4Kvkq+ir7Kvwq/Sr+Kv8qACsBKwIrAysEKwUrBisHKwgrCSsKKwsrbCttK24rbytwK3ErcitzK3QrdSt2K3creCt5K3oreyt8K30rfit/K4ArgSuCK4MrhCuFK4YrhyuIK4kriiuLK4wrjSuOK48rkCuRK5IrkyuUK5UrliuXK5grmSuaK5srnCudK54rnyugK6EroiujK6QrpSumK6crqCupK6orqyusK60rriuvK7ArsSuyK7MrtCu1K7Yrtyu4K7kruiu7K7wrvSu+K78rwCvBK8IrwyvEK8UrxivHK8grySsqLCssLCwtLC4sLywwLDEsMiwzLDQsNSw2LDcsOCw5LDosOyw8LD0sPiw/LEAsQSxCLEMsRCxFLEYsRyxILEksSixLLEwsTSxOLE8sUCxRLFIsUyxULFUsVixXLFgsWSxaLFssXCxdLF4sXyxgLGEsYixjLGQsZSxmLGcsaCxpLGosayxsLG0sbixvLHAscSxyLHMsdCx1LHYsdyx4LHkseix7LHwsfSx+LH8sgCyBLIIsgyyELIUshiyHLOgs6SzqLOss7CztLO4s7yzwLPEs8izzLPQs9Sz2LPcs+Cz5LPos+yz8LP0s/iz/LAAtAS0CLQMtBC0FLQYtBy0ILQktCi0LLQwtDS0OLQ8tEC0RLRItEy0ULRUtFi0XLRgtGS0aLRstHC0dLR4tHy0gLSEtIi0jLSQtJS0mLSctKC0pLSotKy0sLS0tLi0vLTAtMS0yLTMtNC01LTYtNy04LTktOi07LTwtPS0+LT8tQC1BLUItQy1ELUUtpi2nLagtqS2qLastrC2tLa4try2wLbEtsi2zLbQttS22LbctuC25Lbotuy28Lb0tvi2/LcAtwS3CLcMtxC3FLcYtxy3ILcktyi3LLcwtzS3OLc8t0C3RLdIt0y3ULdUt1i3XLdgt2S3aLdst3C3dLd4t3y3gLeEt4i3jLeQt5S3mLect6C3pLeot6y3sLe0t7i3vLfAt8S3yLfMt9C31LfYt9y34Lfkt+i37Lfwt/S3+Lf8tAC4BLgIuAy5kLmUuZi5nLmguaS5qLmsubC5tLm4uby5wLnEuci5zLnQudS52LncueC55Lnouey58Ln0ufi5/LoAugS6CLoMuhC6FLoYuhy6ILokuii6LLowujS6OLo8ukC6RLpIuky6ULpUuli6XLpgumS6aLpsunC6dLp4uny6gLqEuoi6jLqQupS6mLqcuqC6pLqouqy6sLq0uri6vLrAusS6yLrMutC61LrYuty64Lrkuui67LrwuvS6+Lr8uwC7BLiIvIy8kLyUvJi8nLygvKS8qLysvLC8tLy4vLy8wLzEvMi8zLzQvNS82LzcvOC85LzovOy88Lz0vPi8/L0AvQS9CL0MvRC9FL0YvRy9IL0kvSi9LL0wvTS9OL08vUC9RL1IvUy9UL1UvVi9XL1gvWS9aL1svXC9dL14vXy9gL2EvYi9jL2QvZS9mL2cvaC9pL2ovay9sL20vbi9vL3AvcS9yL3MvdC91L3Yvdy94L3kvei97L3wvfS9+L38v4C/hL+Iv4y/kL+Uv5i/nL+gv6S/qL+sv7C/tL+4v7y/wL/Ev8i/zL/Qv9S/2L/cv+C/5L/ov+y/8L/0v/i//LwAwATACMAMwBDAFMAYwBzAIMAkwCjALMAwwDTAOMA8wEDARMBIwEzAUMBUwFjAXMBgwGTAaMBswHDAdMB4wHzAgMCEwIjAjMCQwJTAmMCcwKDApMCowKzAsMC0wLjAvMDAwMTAyMDMwNDA1MDYwNzA4MDkwOjA7MDwwPTCeMJ8woDChMKIwozCkMKUwpjCnMKgwqTCqMKswrDCtMK4wrzCwMLEwsjCzMLQwtTC2MLcwuDC5MLowuzC8ML0wvjC/MMAwwTDCMMMwxDDFMMYwxzDIMMkwyjDLMMwwzTDOMM8w0DDRMNIw0zDUMNUw1jDXMNgw2TDaMNsw3DDdMN4w3zDgMOEw4jDjMOQw5TDmMOcw6DDpMOow6zDsMO0w7jDvMPAw8TDyMPMw9DD1MPYw9zD4MPkw+jD7MFwxXTFeMV8xYDFhMWIxYzFkMWUxZjFnMWgxaTFqMWsxbDFtMW4xbzFwMXExcjFzMXQxdTF2MXcxeDF5MXoxezF8MX0xfjF/MYAxgTGCMYMxhDGFMYYxhzGIMYkxijGLMYwxjTGOMY8xkDGRMZIxkzGUMZUxljGXMZgxmTGaMZsxnDGdMZ4xnzGgMaExojGjMaQxpTGmMacxqDGpMaoxqzGsMa0xrjGvMbAxsTGyMbMxtDG1MbYxtzG4MbkxGjIbMhwyHTIeMh8yIDIhMiIyIzIkMiUyJjInMigyKTIqMisyLDItMi4yLzIwMjEyMjIzMjQyNTI2MjcyODI5MjoyOzI8Mj0yPjI/MkAyQTJCMkMyRDJFMkYyRzJIMkkySjJLMkwyTTJOMk8yUDJRMlIyUzJUMlUyVjJXMlgyWTJaMlsyXDJdMl4yXzJgMmEyYjJjMmQyZTJmMmcyaDJpMmoyazJsMm0ybjJvMnAycTJyMnMydDJ1MnYydzLYMtky2jLbMtwy3TLeMt8y4DLhMuIy4zLkMuUy5jLnMugy6TLqMusy7DLtMu4y7zLwMvEy8jLzMvQy9TL2Mvcy+DL5Mvoy+zL8Mv0y/jL/MgAzATMCMwMzBDMFMwYzBzMIMwkzCjMLMwwzDTMOMw8zEDMRMxIzEzMUMxUzFjMXMxgzGTMaMxszHDMdMx4zHzMgMyEzIjMjMyQzJTMmMyczKDMpMyozKzMsMy0zLjMvMzAzMTMyMzMzNDM1M5YzlzOYM5kzmjObM5wznTOeM58zoDOhM6IzozOkM6UzpjOnM6gzqTOqM6szrDOtM64zrzOwM7EzsjOzM7QztTO2M7czuDO5M7ozuzO8M70zvjO/M8AzwTPCM8MzxDPFM8YzxzPIM8kzyjPLM8wzzTPOM88z0DPRM9Iz0zPUM9Uz1jPXM9gz2TPaM9sz3DPdM94z3zPgM+Ez4jPjM+Qz5TPmM+cz6DPpM+oz6zPsM+0z7jPvM/Az8TPyM/MzVDRVNFY0VzRYNFk0WjRbNFw0XTReNF80YDRhNGI0YzRkNGU0ZjRnNGg0aTRqNGs0bDRtNG40bzRwNHE0cjRzNHQ0dTR2NHc0eDR5NHo0ezR8NH00fjR/NIA0gTSCNIM0hDSFNIY0hzSINIk0ijSLNIw0jTSONI80kDSRNJI0kzSUNJU0ljSXNJg0mTSaNJs0nDSdNJ40nzSgNKE0ojSjNKQ0pTSmNKc0qDSpNKo0qzSsNK00rjSvNLA0sTQSNRM1FDUVNRY1FzUYNRk1GjUbNRw1HTUeNR81IDUhNSI1IzUkNSU1JjUnNSg1KTUqNSs1LDUtNS41LzUwNTE1MjUzNTQ1NTU2NTc1ODU5NTo1OzU8NT01PjU/NUA1QTVCNUM1RDVFNUY1RzVINUk1SjVLNUw1TTVONU81UDVRNVI1UzVUNVU1VjVXNVg1WTVaNVs1XDVdNV41XzVgNWE1YjVjNWQ1ZTVmNWc1aDVpNWo1azVsNW01bjVvNdA10TXSNdM11DXVNdY11zXYNdk12jXbNdw13TXeNd814DXhNeI14zXkNeU15jXnNeg16TXqNes17DXtNe417zXwNfE18jXzNfQ19TX2Nfc1+DX5Nfo1+zX8Nf01/jX/NQA2ATYCNgM2BDYFNgY2BzYINgk2CjYLNgw2DTYONg82EDYRNhI2EzYUNhU2FjYXNhg2GTYaNhs2HDYdNh42HzYgNiE2IjYjNiQ2JTYmNic2KDYpNio2KzYsNi02jjaPNpA2kTaSNpM2lDaVNpY2lzaYNpk2mjabNpw2nTaeNp82oDahNqI2ozakNqU2pjanNqg2qTaqNqs2rDatNq42rzawNrE2sjazNrQ2tTa2Nrc2uDa5Nro2uza8Nr02vja/NsA2wTbCNsM2xDbFNsY2xzbINsk2yjbLNsw2zTbONs820DbRNtI20zbUNtU21jbXNtg22TbaNts23DbdNt423zbgNuE24jbjNuQ25TbmNuc26DbpNuo26zZMN003TjdPN1A3UTdSN1M3VDdVN1Y3VzdYN1k3WjdbN1w3XTdeN183YDdhN2I3YzdkN2U3ZjdnN2g3aTdqN2s3bDdtN243bzdwN3E3cjdzN3Q3dTd2N3c3eDd5N3o3ezd8N303fjd/N4A3gTeCN4M3hDeFN4Y3hzeIN4k3ijeLN4w3jTeON483kDeRN5I3kzeUN5U3ljeXN5g3mTeaN5s3nDedN543nzegN6E3ojejN6Q3pTemN6c3qDepNwo4CzgMOA04DjgPOBA4ETgSOBM4FDgVOBY4FzgYOBk4GjgbOBw4HTgeOB84IDghOCI4IzgkOCU4JjgnOCg4KTgqOCs4LDgtOC44LzgwODE4MjgzODQ4NTg2ODc4ODg5ODo4Ozg8OD04Pjg/OEA4QThCOEM4RDhFOEY4RzhIOEk4SjhLOEw4TThOOE84UDhROFI4UzhUOFU4VjhXOFg4WThaOFs4XDhdOF44XzhgOGE4YjhjOGQ4ZThmOGc4yDjJOMo4yzjMOM04zjjPONA40TjSONM41DjVONY41zjYONk42jjbONw43TjeON844DjhOOI44zjkOOU45jjnOOg46TjqOOs47DjtOO447zjwOPE48jjzOPQ49Tj2OPc4+Dj5OPo4+zj8OP04/jj/OAA5ATkCOQM5BDkFOQY5BzkIOQk5CjkLOQw5DTkOOQ85EDkRORI5EzkUORU5FjkXORg5GTkaORs5HDkdOR45HzkgOSE5IjkjOSQ5JTmGOYc5iDmJOYo5izmMOY05jjmPOZA5kTmSOZM5lDmVOZY5lzmYOZk5mjmbOZw5nTmeOZ85oDmhOaI5ozmkOaU5pjmnOag5qTmqOas5rDmtOa45rzmwObE5sjmzObQ5tTm2Obc5uDm5Obo5uzm8Ob05vjm/OcA5wTnCOcM5xDnFOcY5xznIOck5yjnLOcw5zTnOOc850DnROdI50znUOdU51jnXOdg52TnaOds53DndOd453zngOeE54jnjOUQ6RTpGOkc6SDpJOko6SzpMOk06TjpPOlA6UTpSOlM6VDpVOlY6VzpYOlk6WjpbOlw6XTpeOl86YDphOmI6YzpkOmU6ZjpnOmg6aTpqOms6bDptOm46bzpwOnE6cjpzOnQ6dTp2Onc6eDp5Ono6ezp8On06fjp/OoA6gTqCOoM6hDqFOoY6hzqIOok6ijqLOow6jTqOOo86kDqROpI6kzqUOpU6ljqXOpg6mTqaOps6nDqdOp46nzqgOqE6AjsDOwQ7BTsGOwc7CDsJOwo7CzsMOw07DjsPOxA7ETsSOxM7FDsVOxY7FzsYOxk7GjsbOxw7HTseOx87IDshOyI7IzskOyU7JjsnOyg7KTsqOys7LDstOy47LzswOzE7MjszOzQ7NTs2Ozc7ODs5Ozo7Ozs8Oz07Pjs/O0A7QTtCO0M7RDtFO0Y7RztIO0k7SjtLO0w7TTtOO087UDtRO1I7UztUO1U7VjtXO1g7WTtaO1s7XDtdO147XzvAO8E7wjvDO8Q7xTvGO8c7yDvJO8o7yzvMO807zjvPO9A70TvSO9M71DvVO9Y71zvYO9k72jvbO9w73TveO9874DvhO+I74zvkO+U75jvnO+g76TvqO+s77DvtO+477zvwO/E78jvzO/Q79Tv2O/c7+Dv5O/o7+zv8O/07/jv/OwA8ATwCPAM8BDwFPAY8BzwIPAk8CjwLPAw8DTwOPA88EDwRPBI8EzwUPBU8FjwXPBg8GTwaPBs8HDwdPH48fzyAPIE8gjyDPIQ8hTyGPIc8iDyJPIo8izyMPI08jjyPPJA8kTySPJM8lDyVPJY8lzyYPJk8mjybPJw8nTyePJ88oDyhPKI8ozykPKU8pjynPKg8qTyqPKs8rDytPK48rzywPLE8sjyzPLQ8tTy2PLc8uDy5PLo8uzy8PL08vjy/PMA8wTzCPMM8xDzFPMY8xzzIPMk8yjzLPMw8zTzOPM880DzRPNI80zzUPNU81jzXPNg82TzaPNs8PD09PT49Pz1APUE9Qj1DPUQ9RT1GPUc9SD1JPUo9Sz1MPU09Tj1PPVA9UT1SPVM9VD1VPVY9Vz1YPVk9Wj1bPVw9XT1ePV89YD1hPWI9Yz1kPWU9Zj1nPWg9aT1qPWs9bD1tPW49bz1wPXE9cj1zPXQ9dT12PXc9eD15PXo9ez18PX09fj1/PYA9gT2CPYM9hD2FPYY9hz2IPYk9ij2LPYw9jT2OPY89kD2RPZI9kz2UPZU9lj2XPZg9mT36Pfs9/D39Pf49/z0APgE+Aj4DPgQ+BT4GPgc+CD4JPgo+Cz4MPg0+Dj4PPhA+ET4SPhM+FD4VPhY+Fz4YPhk+Gj4bPhw+HT4ePh8+ID4hPiI+Iz4kPiU+Jj4nPig+KT4qPis+LD4tPi4+Lz4wPjE+Mj4zPjQ+NT42Pjc+OD45Pjo+Oz48Pj0+Pj4/PkA+QT5CPkM+RD5FPkY+Rz5IPkk+Sj5LPkw+TT5OPk8+UD5RPlI+Uz5UPlU+Vj5XPrg+uT66Prs+vD69Pr4+vz7APsE+wj7DPsQ+xT7GPsc+yD7JPso+yz7MPs0+zj7PPtA+0T7SPtM+1D7VPtY+1z7YPtk+2j7bPtw+3T7ePt8+4D7hPuI+4z7kPuU+5j7nPug+6T7qPus+7D7tPu4+7z7wPvE+8j7zPvQ+9T72Pvc++D75Pvo++z78Pv0+/j7/PgA/AT8CPwM/BD8FPwY/Bz8IPwk/Cj8LPww/DT8OPw8/ED8RPxI/Ez8UPxU/dj93P3g/eT96P3s/fD99P34/fz+AP4E/gj+DP4Q/hT+GP4c/iD+JP4o/iz+MP40/jj+PP5A/kT+SP5M/lD+VP5Y/lz+YP5k/mj+bP5w/nT+eP58/oD+hP6I/oz+kP6U/pj+nP6g/qT+qP6s/rD+tP64/rz+wP7E/sj+zP7Q/tT+2P7c/uD+5P7o/uz+8P70/vj+/P8A/wT/CP8M/xD/FP8Y/xz/IP8k/yj/LP8w/zT/OP88/0D/RP9I/0z80QDVANkA3QDhAOUA6QDtAPEA9QD5AP0BAQEFAQkBDQERARUBGQEdASEBJQEpAS0BMQE1ATkBPQFBAUUBSQFNAVEBVQFZAV0BYQFlAWkBbQFxAXUBeQF9AYEBhQGJAY0BkQGVAZkBnQGhAaUBqQGtAbEBtQG5Ab0BwQHFAckBzQHRAdUB2QHdAeEB5QHpAe0B8QH1AfkB/QIBAgUCCQINAhECFQIZAh0CIQIlAikCLQIxA8kDzQPRA9UD2QPdA+ED5QPpA+0D8QP1A/kD/QABBAUECQQNBBEEFQQZBB0EIQQlBCkELQQxBDUEOQQ9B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OE85TzpPO088Tz1PPk8/T0BPQU9CT0NPRE9FT0ZPR09IT0lPSk9LT0xPTU9OT09PUE9RT1JPU09UT1VPVk9XT1hPWU9aT1tPXE9dT15PX09gT2FPYk9jT2RPZU9mT2dPaE9pT8pPy0/MT81Pzk/PT9BP0U/ST9NP1E/VT9ZP10/YT9lP2k/bT9xP3U/eT99P4E/hT+JP40/kT+VP5k/nT+hP6U/qT+tP7E/tT+5P70/wT/FP8k/zT/RP9U/2T/dP+E/5T/pP+0/8T/1P/k//TwBQAVACUANQBFAFUAZQB1AIUAlQClALUAxQDVAOUA9QEFARUBJQE1AUUBVQFlAXUBhQGVAaUBtQHFAdUB5QH1AgUCFQIlAjUCRQJVAmUCdQiFCJUIpQi1CMUI1QjlCPUJBQkVCSUJNQlFCVUJZQl1CYUJlQmlCbUJxQnVCeUJ9QoFChUKJQo1CkUKVQplCnUKhQqVCqUKtQrFCtUK5Qr1CwULFQslCzULRQtVC2ULdQuFC5ULpQu1C8UL1QvlC/UMBQwVDCUMNQxFDFUMZQx1DIUMlQylDLUMxQzVDOUM9Q0FDRUNJQ01DUUNVQ1lDXUNhQ2VDaUNtQ3FDdUN5Q31DgUOFQ4lDjUORQ5VBGUUdRSFFJUUpRS1FMUU1RTlFPUVBRUVFSUVNRVFFVUVZRV1FYUVlRWlFbUVxRXVFeUV9RYFFhUWJRY1FkUWVRZlFnUWhRaVFqUWtRbFFtUW5Rb1FwUXFRclFzUXRRdVF2UXdReFF5UXpRe1F8UX1RflF/UYBRgVGCUYNRhFGFUYZRh1GIUYlRilGLUYxRjVGOUY9RkFGRUZJRk1GUUZVRllGXUZhRmVGaUZtRnFGdUZ5Rn1GgUaFRolGjUQRSBVIGUgdSCFIJUgpSC1IMUg1SDlIPUhBSEVISUhNSFFIVUhZSF1IYUhlSGlIbUhxSHVIeUh9SIFIhUiJSI1IkUiVSJlInUihSKVIqUitSLFItUi5SL1IwUjFSMlIzUjRSNVI2UjdSOFI5UjpSO1I8Uj1SPlI/UkBSQVJCUkNSRFJFUkZSR1JIUklSSlJLUkxSTVJOUk9SUFJRUlJSU1JUUlVSVlJXUlhSWVJaUltSXFJdUl5SX1JgUmFSwlLDUsRSxVLGUsdSyFLJUspSy1LMUs1SzlLPUtBS0VLSUtNS1FLVUtZS11LYUtlS2lLbUtxS3VLeUt9S4FLhUuJS41LkUuVS5lLnUuhS6VLqUutS7FLtUu5S71LwUvFS8lLzUvRS9VL2UvdS+FL5UvpS+1L8Uv1S/lL/UgBTAVMCUwNTBFMFUwZTB1MIUwlTClMLUwxTDVMOUw9TEFMRUxJTE1MUUxVTFlMXUxhTGVMaUxtTHFMdUx5TH1OAU4FTglODU4RThVOGU4dTiFOJU4pTi1OMU41TjlOPU5BTkVOSU5NTlFOVU5ZTl1OYU5lTmlObU5xTnVOeU59ToFOhU6JTo1OkU6VTplOnU6hTqVOqU6tTrFOtU65Tr1OwU7FTslOzU7RTtVO2U7dTuFO5U7pTu1O8U71TvlO/U8BTwVPCU8NTxFPFU8ZTx1PIU8lTylPLU8xTzVPOU89T0FPRU9JT01PUU9VT1lPXU9hT2VPaU9tT3FPdUz5UP1RAVEFUQlRDVERURVRGVEdUSFRJVEpUS1RMVE1UTlRPVFBUUVRSVFNUVFRVVFZUV1RYVFlUWlRbVFxUXVReVF9UYFRhVGJUY1RkVGVUZlRnVGhUaVRqVGtUbFRtVG5Ub1RwVHFUclRzVHRUdVR2VHdUeFR5VHpUe1R8VH1UflR/VIBUgVSCVINUhFSFVIZUh1SIVIlUilSLVIxUjVSOVI9UkFSRVJJUk1SUVJVUllSXVJhUmVSaVJtU/FT9VP5U/1QAVQFVAlUDVQRVBVUGVQdVCFUJVQpVC1UMVQ1VDlUPVRBVEVUSVRNVFFUVVRZVF1UYVRlVGlUbVRxVHVUeVR9VIFUhVSJVI1UkVSVVJlUnVShVKVUqVStVLFUtVS5VL1UwVTFVMlUzVTRVNVU2VTdVOFU5VTpVO1U8VT1VPlU/VUBVQVVCVUNVRFVFVUZVR1VIVUlVSlVLVUxVTVVOVU9VUFVRVVJVU1VUVVVVVlVXVVhVWVW6VbtVvFW9Vb5Vv1XAVcFVwlXDVcRVxVXGVcdVyFXJVcpVy1XMVc1VzlXPVdBV0VXSVdNV1FXVVdZV11XYVdlV2lXbVdxV3VXeVd9V4FXhVeJV41XkVeVV5lXnVehV6VXqVetV7FXtVe5V71XwVfFV8lXzVfRV9VX2VfdV+FX5VfpV+1X8Vf1V/lX/VQBWAVYCVgNWBFYFVgZWB1YIVglWClYLVgxWDVYOVg9WEFYRVhJWE1YUVhVWFlYXVnhWeVZ6VntWfFZ9Vn5Wf1aAVoFWglaDVoRWhVaGVodWiFaJVopWi1aMVo1WjlaPVpBWkVaSVpNWlFaVVpZWl1aYVplWmlabVpxWnVaeVp9WoFahVqJWo1akVqVWplanVqhWqVaqVqtWrFatVq5Wr1awVrFWslazVrRWtVa2VrdWuFa5VrpWu1a8Vr1Wvla/VsBWwVbCVsNWxFbFVsZWx1bIVslWylbLVsxWzVbOVs9W0FbRVtJW01bUVtVWNlc3VzhXOVc6VztXPFc9Vz5XP1dAV0FXQldDV0RXRVdGV0dXSFdJV0pXS1dMV01XTldPV1BXUVdSV1NXVFdVV1ZXV1dYV1lXWldbV1xXXVdeV19XYFdhV2JXY1dkV2VXZldnV2hXaVdqV2tXbFdtV25Xb1dwV3FXcldzV3RXdVd2V3dXeFd5V3pXe1d8V31Xfld/V4BXgVeCV4NXhFeFV4ZXh1eIV4lXileLV4xXjVeOV49XkFeRV5JXk1f0V/VX9lf3V/hX+Vf6V/tX/Ff9V/5X/1cAWAFYAlgDWARYBVgGWAdYCFgJWApYC1gMWA1YDlgPWBBYEVgSWBNYFFgVWBZYF1gYWBlYGlgbWBxYHVgeWB9YIFghWCJYI1gkWCVYJlgnWChYKVgqWCtYLFgtWC5YL1gwWDFYMlgzWDRYNVg2WDdYOFg5WDpYO1g8WD1YPlg/WEBYQVhCWENYRFhFWEZYR1hIWElYSlhLWExYTVhOWE9YUFhRWA==';
const _GBU64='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yXl8mbNwxXV2Xrtz4IOtZOhitZTibFpTw1IPZMKUlHsvTxteNoIWgYqBJG7KbHOaVWNcU/pUZYjgVw1OA15laz986JAWYOZkHHPBiFBnTWIijWx3KY7HkWlf3IMhhRCZwlOVhotr7WDoYH9wzYIxgtNOp2zPhc1k2Xz9aflmSYOVU1Z7p0+MUUttQlxtjtJjyVMsgzaD5We0eD1k31uUXO5d54vGYvRneowAZLpjSYeLmReMIH/ylKdOEJakmAxmFnM6Vx1cOF5/lX9QoICCU15lRXUxVSFQhY2EYp6UHWcyVm5v4l01VJJwZo9vYqRko2N7X4hv9JDjgbCPGFxoZvFfiWxIloGNbIiRZPB5zldZahBiSFRYTgt66WCEb9qLf2IekIua5HkDVPR1AWMZU2Bs348bX3CaO4B/n4hPOlxkjcV/pWW9cEVRslFrhgddoFu9YmyRdHUMjiB6AWF5e8dO+H6FdxFO7YEdUvpRcWqoU4eOBJXPlsFuZJZaaUB4qFDXdxBk5okEWeNj3V1/ej1pIE85gphVMk6udZd6Yl6KXu+VG1I5VIpwdmMklYJXJWY/aYeRB1Xzba9+IogzYvB+tXUog8F4zJaej0hh93TNi2RrOlJQjSFraoBxhPFWBlPOThtO0VGXfIuRB3zDT3+O4XucemdkFF2sUAaBAXa5fOxt4H9RZ1hb+FvLeK5kE2SqYytjGZUtZL6PVHspdlNiJ1lGVHlro1A0YiZehmvjTjeNi4iFXy6QIGA9gMViOU5VU/iQuGPGgOZlLmxGT+5g4W3eizlfy4ZTXyFjWlFhg2NoAFJjY0iOElCbXHd5/FswUjt6vGBTkNd2t1+XX4R2bI5vcHt2SXuqd/NRk5AkWE5P9G7qj0xlG3vEcqRt33/hWrVilV4wV4KELHsdXh9fEpAUf6CYgmPHbph4uXB4UVuXq1c1dUNPOHWXXuZgYFnAbb9riXj8U9WWy1EBUoljClSTlAOMzI05cp94doftjw2M4FMBTu927lOJlHaYDp8tlZpboosiThxOrFFjhMJhqFILaJdPa2C7UR5tXFGWYpdlYZZGjBeQ2HX9kGN30muKcuxy+4s1WHl3TI1cZ0CVmoCmXiFuklnveu13O5W1a61lDn8GWFFRH5b5W6lYKFRyjmZlf5jkVp2U/nZBkIdjxlQaWTpZm1eyjjVn+o01gkFS8GAVWP6G6FxFnsRPnZi5iyVadmCEU3xiT5ACkX+ZaWAMgD9RM4AUXHWZMW2MTjCN0VNaf097EE9PTgCW1WzQc+mFBl5qdft/Cmr+d5KUQX7hUeZwzVPUjwODKY2vcm2Z22xKV7OCuWWqgD9iMpaoWf9Ov4u6fj5l8oNel2FV3pilgCpT/YsgVLqAn164bDmNrIJakSlUG2wGUrd+X1cacX5siXxLWf1O/18kYap8ME4BXKtnAofwXAuVzpivdf1wIpCvUR1/vYtJWeRRW08mVCtZd2WkgHVbdmLCYpCPRV4fbCZ7D0/YTw1nbm2qbY95sYgXXyt1mmKFj+9P3JGnZS+BUYGcXlCBdI1vUoaJS40NWYVQ2E4cljZyeYEfjcxbo4tElodZGn+QVHZWDlblizllgmmZlNZ2iW5yXhh1RmfRZ/96nYB2jR9hxnliZWONiFEaUqKUOH+bgLJ+l1wvbmBn2XuLdtiaj4GUf9V8HmRQlT96SlTlVExrAWQIYj2e84CZdXJSaZdbhDxo5IYBlpSW7JQqTgRU2X45aN+NFYD0ZppeuX/CVz+Al2jlXTtln1JtYJqfm0+sjmxRq1sTX+ldXmzxYiGNcVGplP5Sn2zfgtdyoleEZy2NH1mcj8eDlVSNezBPvWxkW9FZE5/kU8qGqJo3jKGARWV+mPpWx5YuUtx0UFLhWwJjAolWTtBiKmD6aHNRmFugUcKJoXuGmVB/72BMcC+NSVF/XhuQcHTEiS1XRXhSX5+f+pVojzyb4Yt4dkJo3GfqjTWNPVKKj9puzWgFle2Q/VacZ/mIx4/IVLiaaVt3bSZspU6zW4eaY5GoYa+Q6ZcrVLVt0lv9UYpVVX/wf7xkTWPxZb5hjWAKcVdsSWwvWW1nKoLVWI5Waozra92QfVkXgPdTaW11VJ1Vd4PPgzhovnmMVFVPCFTSdomMApazbLhta40QiWSeOo0/VtGe1XWIX+ByaGD8VKhOKmphiFJgcI/EVNhweYY/niptj1sYX6J+iVWvTzRzPFSaUxlQDlR8VE5O/V9adPZYa4ThgHSH0HLKfFZuJ19OhixVpGKSTqpsN2KxgtdUTlM+c9FuO3USUhZT3YvQaYpfAGDubU9XImuvc1No2I8Tf2Jjo2AkVep1YowVcaNtplt7XlKDTGHEnvp4V4cnfId28FH2YExxQ2ZMXk1gDoxwcCVjiY+9X2Jg1IbeVsFrlGBnYUlT4GBmZj+N/XkaT+lwR2yzi/KL2H5kgw9mWlpCm1Ft921BjDttGU9rcLeDFmLRYA2XJ414eftRPlf6VzpneHU9eu95lXuMgGWZ+Y/Ab6WLIZ7sWel+CX8JVIFn2GiRj018xpbKUyVgvnVybHNTyVqnfiRj4FEKgfFd34SAYoBRY1sOT215QlK4YE5txFvCW6GLsIviZcxfRZaTWed+qn4JVrdnOVlzT7ZboFJag4qYPo0ydb6UR1A8evdOtmd+msFafGvRdlpXFlw6e/SVTnF8UamAcIJ4WQR/J4PAaOxnsXh3eONiYWOAe+1PalLPUVCD22l0kvWNMY3BiS6VrXv2TmVQMIJRUm+ZEG6Fbqdt+l71UNxZBlxGbV9shnWLhGhoVlmyiyBTcZFNlkmFEmkBeSZx9oCkTsqQR22EmgdavFYFZPCU63elTxqB4XLSiXqZNH/efn9SWWV1kX+Pg4/rU5Z67WOlY4Z2+HlXiDaWKmKrUoKCVGhwZ3dja3ftegFt037jidBZEmLJhaWCTHUfUMtOpXXri0pc/l1Le6Rl0ZHKTiVtX4knfSaVxU4ojNuPc5dLZoF50Y/scHhtPVyyUkaDYlEOg1t3dma4nKxOymC+fLN8z36VTmaLb2aImFmXg1hsZVyVhF/JdVaX33reesBRr3CYeupjdnqgfpZz7ZdFTnhwXU5SkalTUWXnZfyBBYKOVDFcmnWgl9hi2XK9dUVceZrKg0BcgFTpdz5OrmxagNJibmPoXXdR3Y0eji+V8U/lU+dgrHBnUlBjQ54fWiZQN3d3U+J+hWQrZYlimGMUUDVyyYmzUcCL3X5HV8yDp5SbURtU+1zKT+N6Wm3hkI+agFWWVGFTr1QAX+ljd2nvUWhhClIqWNhSTlcNeAt3t153YeB8W2KXYqJOlXADgPdi5HBgl3dX24LvZ/Vo1XiXmNF581izVO9TNG5LUTtSolv+i6+AQ1WmV3NgUVctVHp6UGBUW6djoGLjU2Nix1uvZ+1Un3rmgneRk17kiDhZrlcOY+iN74BXV3d7qU/rX71bPmshU1B7wnJGaP93Nnf3ZbVRj07Udr9cpXp1hE5ZQZuAUIiZJ2GDbmRXBmZGY/BW7GJpYtNeFJaDV8lih1Uhh0qBo49mVbGDZWdWjd2EaloPaOZi7nsRlnBRnG8wjP1jyInSYQZ/wnDlbgV0lGn8cspezpAXZ2ptXmOzUmJyAYBsT+VZapHZcJ1t0lJQTveWbZV+hcp4L30hUZJXwmSLgHt86mzxaF5pt1GYU6hogXLOnvF7+HK7eRNvBnROZ8yRpJw8eYmDVIMPVBdoPU6JU7FSPniGUylSiFCLT9BP4nXLepJ8pWy2lptSg3TpVOlPVICyg96PcJXJXhxgn20YXltlOIH+lEtgvHDDfq58yVGBaLF8b4IkToaPz5F+Zq5OBYypZEqA2lCXdc5x5Vu9j2Zvhk6CZGOV1l6ZZRdSwojIcKNSDnMzdJdn93gWlzROu5DenMtt21FBjR1UzmKyc/GD9paEn8OUNk+af8xRdXB1lq1chpjmU+ROnG4JdLRpa3iPmVl1GFIkdkFt82dtUZmfS4CZVDx7v3qGloRX4mJHlnxpBFoCZNN7D29LlqaCYlOFmJBeiXCzY2RTT4aBnJOejHgyl++NQo1/nl5vhHlVX0aWLmJ0mhVU3ZSjT8VlZVxhXBV/UYYvbItfh3Pkbv9+5lwbY2pb5m51U3FOoGNldaFibo8mT9FOpmy2frqLHYS6h1d/O5Ajlal7oZr4iD2EG22Gmtx+iFm7nptzAXiChmyagpobVhdUy1dwTqaeVlPIjwmBkneSme6G4W4ThfxmYmErbymMkoIrg/J2E2zZX72DK3MFgxqV22vbd8aUb1MCg5JRPV6MjDiNSE6rc5pnhWh2kQmXZHGhbAl3klpBlc9rjn8nZtBbuVmaWuiV95XsTgyEmYSsat92MJUbc6ZoX1svd5qRYZfcfPePHIwlX3N82HnFicxsHIfGW0JeyWggd/V+lVFNUclSKVoFf2KX14LPY4R30IXSeTpumV6ZWRGFbXARbL9iv3ZPZa9g/ZUOZp+HI57tlA1UfVQsjHhkeWQRhiFqnIHoeGlkVJu5Yitnq4OoWNieq2wgb95bTJYLjF9y0GfHYmFyqU7GWc1rk1iuZlVe31JVYShn7nZmd2dyRnr/YupUUFSglKOQHFqzfhZsQ052WRCASFlXUzd1vpbKViBjEYF8YPmV1m1iVIGZhVHpWv2ArlkTlypQ5Ww8XN9iYE8/U3uBBpC6biuFyGJ0Xr54tWR7Y/VfGFp/kR+eP1xPY0KAfVtuVUqVTZWFbahg4Gfect1RgVvnYt5sW3JtYq6UvX4TgVNtnFEEX3RZqlISYHNZlmZQhp91KmPmYe98+ovmVCdrJZ60a9WFVVR2UKRsalW0jSxyFV4VYDZ0zWKSY0xymF9Dbj5tAGVYb9h20Hj8dlR1JFLbU1NOnl7BZSqA1oCbYoZUKFKucI2I0Y3hbHhU2oD5V/SIVI1qlk2RaU+bbLdVxnYweKhi+XCOb21f7ITaaHx493uogQtnT55nY7B4b1cSeDmXeWKrYohSNXTXa2RVPoGyda52OVPedftQQVxsi8d7T1BHcpea2JgCb+J0aHmHZKV3/GKRmCuNwVRYgFJOalf5gg2Ec17tUfZ0xItPXGFX/GyHmEZaNHhEm+uPlXxWUlFi+pTGToaDYYTpg7KE1Fc0ZwNXbmZmbTGM3WYRcB9nOmsWaBpiu1kDTsRRBm/SZ49sdlHLaEdZZ2tmdQ5dEIFQn9dlSHlBeZGad42CXF5OAU8vVFFZDHhoVhRsxI8DX31s42yri5BjcGA9bXVyZmKOlMWUQ1PBj357304mjH5O1J6xlLOUTVJcb2OQRW00jBFYTF0ga0lrqmdbVFSBjH+ZWDeFOl+iYkdqOZVyZYRgZWind1ROqE/nXZiXrGTYf+1cz0+NegdSBIMUTi9gg3qmlLVPsk7meTR05FK5gtJkvXndW4FsUpd7jyJsPlB/UwVuzmR0ZjBsxWB3mPeLhl48dHd6y3kYTrGQA3RCbNpWS5HFbIuNOlPGhvJmr45IXHGaIG7WUzZai5+jjbtTCFenmENnm5HJbGhRynXzYqxyOFKdUjp/lHA4dnRTSp63aW54wJbZiKR/NnHDcYlR02fkdORYGGW3VqmLdplwYtV++WDtcOxYwU66Ts1f55f7TqSLA1KKWat+VGLNTuVlDmI4g8mEY4ONh5Rxtm65W9J+l1HJY9RniYA5gxWIElF6W4JZsY9zTl1sZVEliW+PLpZKhV50EJXwlaZt5YIxX5JkEm0ohG6Bw5xeWFuNCU7BUx5PY2VRaNNVJ04UZJqaa2LCWl90coKpbe5o51COgwJ4QGc5UplssX67UGVVXnFbe1JmynPrgklncVwgUn1xa4jqlVWWxWRhjbOBhFVVbEdiLn+SWCRPRlVPjUxmCk4aXPOIomhOYw1653CNgvpS9pcRXOhUtZDNfmJZSo3HhgyCDYJmjURkBFxRYYltPnm+izd4M3V7VDhPq47xbSBaxX5eeYhsoVt2Whp1voBOYRdu8FgfdSV1cnJHU/N+AXfbdmlS3IAjVwheMVnucr1lf27XizhccYZBU/N3/mL2ZcBO35iAhp5bxovyU+J3f09OXHaay1kPXzp561gWTv9ni07tYpOKHZC/Ui9m3FVsVgKQ1U6NT8qRcJkPbAJeQ2CkW8aJ1Ys2ZUtilpmIW/9biGMuVddTJnZ9USyFomezaIprkmKTj9RTEoLRbY91Zk5OjXBbn3GvhZFm2WZyfwCHzZ4gn15cL2fwjxFoX2cNYtZ6hVi2XnBlMW9VYDdSDYBUZHCIKXUFXhNo9GIcl8xTPXIBjDRsYXcOei5UrHd6mByC9ItVeBRnwXCvZZVkNlYdYMF5+FMdTntrhoD6W+NV21Y6TzxPcpnzXX5nOIACYIKYAZCLW7yL9YscZFiC3mT9Vc+CZZHXTyB9H5CffPNQUVivbr9byYuDgHiRnISXe32Gi5aPluV+05qOeIFcV3pCkKeWX3lZW19jC3vRhK1oBlUpfxB0In0BlUBiTFjWToNbeVlUWG1zHmNLjg+OzoDUgqxi8FPwbF6RKlkBYHBsTVdKZCqNK3bpbltXgGrwdW1vLYwIjGZX72uSiLN4omP5U61wZGxYWCpkAljgaJuBEFXWfBhQuo7MbZ+N63CPY5tt1G7mfgSEQ2gDkNhtdpaoi1dZeXLkhX6BvHWKiq9oVFIijhGV0GOYmESOfFVTT/9mj1bVYJVtQ1JJXClZ+21rWDB1HHVsYBSCRoERY2Fn4o86d/ONNI3BlBZehVMsVMNwQGz3XlxQrU6tXjpjR4IakFBobpGzdwxU3JRkX+V6dmhFY1J7337bdXdQlWI0WQ+Q+FHDeYF6/laSXxSQgm1gXB9XEFRUUU1u4laoY5OYf4EVhyqJAJAeVG9cwIHWYlhiMYE1nkCWbpp8mi1ppVnTYj5VFmPHVNmGPG0DWuZ0nIhqaxZZTIwvX35uqXN9mDhO93CMW5d4PWNaZpZ2y2CbW0laB05VgWpsi3OhTolnUX+AX/plG2fYX4RZAVrNXa5fcVPml92PRWj0Vi9V32A6Tk1v9H7Hgg6E1FkfTypPPlysfipnGoVzVE91w4CCVU+bTU8tbhOMCVxwYWtTH3YpboqGh2X7lbl+O1Qzegp97pXhVcF/7nQdYxeHoW2dehFioWVnU+Fjg2zrXVxUqJRMTmFs7ItLXOBlnIKnaD5UNFTLa2ZrlE5CY0hTHoINT65PXlcKYv6WZGZpcv9SoVKfYO+LFGaZcZBnf4lSeP13cGY7VjhUIZV6cgB6b2AMXolgnYEVWdxghHHvcKpuUGyAcoRqrYgtXmBOs1qcVeOUF237fJmWD2LGfo53foYjUx6Xlo+HZuFcoE/tcgtOplMPWRNUgGMolUhR2U6cnKR+uFQkjVSIN4LylY5tJl/MWj5maZawcy5zv1N6gYWZoX+qW3eWUJa/fvh2olN2lZmZsXtEiVhuYU7Uf2V55ovzYM1Uq055mPddYWrPUBFUYYwnhF14BJdKUu5Uo1YAlYhttVvGbVNmD1xdWyFoloB4VRF7SGVUaZtOR2tOh4uXT1MfYzpkqpCcZcGAEIyZUbBoeFP5h8hhxGz7bCKMUVyqha+CDJUja5uPsGX7X8Nf4U9FiB9mZYEpc/pgdFERUotXYl+ikEyIkpF4Xk9nJ2DTWURR9lH4gAhTeWzElopxEU/uT55/PWfFVQiVwHmWiON+n1gMYgCXWoYYVnuYkF+4i8SEV5HZU+1lj15cdWRgbn1/Wup+7X5pj6dVo1usYMtlhHMJkGN2KXfafnSXm4VmW3R66pZAiMtSj3GqX+xl4ov7W2+a4V2Ja1tsrYuviwqQxY+LU7xiJp4tnkBUK069gllynIYWXVmIr23FltFUmk62iwlxvVQJlt9w+W3QdiVOFHgSh6lc9l4AipyYDpaOcL9sRFmpYzx3TYgUb3OCMFjVcYxTGnjBlgFVZl8wcbRbGoyMmoNrLlkvnud5aGdsYm9PoXWKfwttM5YnbPBO0nV7UTdoPm+AkHCBlll2dEdkJ1xlkJF6I4zaWaxUAIJvg4GJAIAwaU5WNoA3cs6RtlFfTnWYlmMaTvZT82ZLgRxZsm0ATvlYO1PWY/GUnU8KT2OIkJg3WVeQ+3nqTvCAkXWCbJxb6FldXwVpgYYaUPJdWU7jd+VOeoKRYhNmkZB5XL9OeV/GgTiQhICrdaZO1IgPYcVrxl9JTsp2om7ji66LCozRiwJf/H/Mf85+NYNrg+BWt2vzlzSW+1kfVPaU623FW26ZOVwVX5CWcFPxgjFqdFpwnpReKH+5gySEJYRng0eHzo9ijch2cV+WmGx4IGbfVOViY0/Dgch1uF7NlgqO+YaPVPNsjG04bH9gx1IodX1eGE+gYOdfJFwxda6QwJS5crlsOG5JkQlny1PzU1FPyZHxi8hTfF7Cj+Rtjk7CdoZpXoYaYQaCWU/eTz6QfJwJYR1uFG6FlohOMVrolg5Of1y5eYdb7Yu9f4lz31eLgsGQAVRHkLtV6lyhXwhhMmvxcrKAiYp0bdNb1YiEmGuMbZozngpupFFDUaNXgYifU/RjlY/tVlhUBlc/c5BuGH/cj9GCP2EoYGKW8GamfoqNw42llLNcpHwIZ6ZgBZYYgJFO55AAU2iWQVHQj3SFXZFVZvWXVVsdUzh4Qmc9aMlUfnCwW32PjVEoV7FUEmWCZl6NQ40PgWyEbZDffP9R+4WjZ+lloW+khoGOalYgkIJ2dnDlcSON6WIZUv1sPI0OYJ5YjmH+ZmCNTmKzVSNuLWdnj+GU+JUodwVoqGmLVE1OuHDIi1hki2WFW4R6OlDoW7t34Wt5iph8vmzPdqlll48tXVVcOIYIaGBTGGLZeltu/X4fauB6cF8zbyBfjGOobVZnCE4QXiaN107AgDR2nJbbYi1mfmK8bHWNZ3Fpf0ZRh4DsU26QmGLyVPCGmY8FgBeVF4XZj1ltzXOfZR93BHUnePuBHo2IlKZPlWe5dcqLB5cvY0eVNZa4hCNjQXeBX/ByiU4UYHRl72Jjaz9lJ17HddGQwYudgp1nL2UxVBiH5XeigAKBQWxLTsd+TID0dg1plmtnYjxQhE9AVwdjYmu+jepT6GW4ftdfGmO3Y/OB9IFufxxe2Vw2Unpm6XkaeiiNmXDUdd5uu2ySei1OxXbgX5+Ud4jIfs15v4DNkfJOF08fgmhU3l0ybcyLpXx0j5iAGl6SVLF2mVs8ZqSa4HMqaNuGMWcqc/iL24sQkPl623BuccRiqXcxVjtOV4TxZ6lSwIYujfiUUXtPT+hsXXl7mpNiKnL9YhNOFnhsj7BkWo3Ge2lohF7FiIZZnmTuWLZyDmkllf2PWI1gVwB/BozGUUlj2WJTU0xoInQBg0yRRFVAd3xwSm15UahURI3/WctuxG1cWyt91E59fNNuUFvqgQ1uV1sDm9VoKo6XW/x+O2C1frmQcI1PWc1j33mzjVJTz2VWecWLO5bEfruUgn40VomRAGdqfwpcdZAoZuZdUE/eZ1pQXE9QV6dejU4MTkBREE7/XkVTFU6YTh5OMptsW2lWKE66eT9OFVNHTi1ZO3JuUxBs31bkgJeZ02t+dxefNk6fThCfXE5pTpNOiIJbW2xVD1bETo1TnVOjU6VTrlNll12NGlP1UyZTLlM+U1yNZlNjUwJSCFIOUi1SM1I/UkBSTFJeUmFSXFKvhH1SglKBUpBSk1KCUVR/u07DTslOwk7oTuFO607eThtP804iT2RP9U4lTydPCU8rT15PZ084ZVpPXU9fT1dPMk89T3ZPdE+RT4lPg0+PT35Pe0+qT3xPrE+UT+ZP6E/qT8VP2k/jT9xP0U/fT/hPKVBMUPNPLFAPUC5QLVD+TxxQDFAlUChQflBDUFVQSFBOUGxQe1ClUKdQqVC6UNZQBlHtUOxQ5lDuUAdRC1HdTj1sWE9lT85PoJ9GbHR8blH9XcmemJmBURRZ+VINUweKEFPrURlZVVGgTlZRs05uiKSItU4UgdKIgHk0WwOIuH+rUbFRvVG8UcdRllGiUaVRoIumi6eLqou0i7WLt4vCi8OLy4vPi86L0ovTi9SL1ovYi9mL3Ivfi+CL5Ivoi+mL7ovwi/OL9ov5i/yL/4sAjAKMBIwHjAyMD4wRjBKMFIwVjBaMGYwbjBiMHYwfjCCMIYwljCeMKowrjC6ML4wyjDOMNYw2jGlTelMdliKWIZYxliqWPZY8lkKWSZZUll+WZ5ZslnKWdJaIlo2Wl5awlpeQm5CdkJmQrJChkLSQs5C2kLqQuJCwkM+QxZC+kNCQxJDHkNOQ5pDikNyQ15DbkOuQ75D+kASRIpEekSORMZEvkTmRQ5FGkQ1SQlmiUqxSrVK+Uv9U0FLWUvBS31Pucc139F71UfxRL5u2UwFfWnXvXUxXqVehV35YvFjFWNFYKVcsVypXM1c5Vy5XL1dcVztXQldpV4VXa1eGV3xXe1doV21XdldzV61XpFeMV7JXz1enV7RXk1egV9VX2FfaV9lX0le4V/RX71f4V+RX3VcLWA1Y/VftVwBYHlgZWERYIFhlWGxYgViJWJpYgFiomRmf/2F5gn2Cf4KPgoqCqIKEgo6CkYKXgpmCq4K4gr6CsILIgsqC44KYgreCroLLgsyCwYKpgrSCoYKqgp+CxILOgqSC4YIJg/eC5IIPgweD3IL0gtKC2IIMg/uC04IRgxqDBoMUgxWD4ILVghyDUYNbg1yDCIOSgzyDNIMxg5uDXoMvg0+DR4NDg1+DQIMXg2CDLYM6gzODZoNlg2iDG4Npg2yDaoNtg26DsIN4g7ODtIOgg6qDk4Ocg4WDfIO2g6mDfYO4g3uDmIOeg6iDuoO8g8GDAYTlg9iDB1gYhAuE3YP9g9aDHIQ4hBGEBoTUg9+DD4QDhPiD+YPqg8WDwIMmhPCD4YNchFGEWoRZhHOEh4SIhHqEiYR4hDyERoRphHaEjISOhDGEbYTBhM2E0ITmhL2E04TKhL+EuoTghKGEuYS0hJeE5YTjhAyFDXU4hfCEOYUfhTqFVoU7hf+E/IRZhUiFaIVkhV6FeoWid0OFcoV7haSFqIWHhY+FeYWuhZyFhYW5hbeFsIXThcGF3IX/hSeGBYYphhaGPIb+XghfPFlBWTeAVVlaWVhZD1MiXCVcLFw0XExiamKfYrtiymLaYtdi7mIiY/ZiOWNLY0NjrWP2Y3FjemOOY7RjbWOsY4pjaWOuY7xj8mP4Y+Bj/2PEY95jzmNSZMZjvmNFZEFkC2QbZCBkDGQmZCFkXmSEZG1klmR6ZLdkuGSZZLpkwGTQZNdk5GTiZAllJWUuZQtf0l8ZdRFfX1PxU/1T6VPoU/tTElQWVAZUS1RSVFNUVFRWVENUIVRXVFlUI1QyVIJUlFR3VHFUZFSaVJtUhFR2VGZUnVTQVK1UwlS0VNJUp1SmVNNU1FRyVKNU1VS7VL9UzFTZVNpU3FSpVKpUpFTdVM9U3lQbVedUIFX9VBRV81QiVSNVD1URVSdVKlVnVY9VtVVJVW1VQVVVVT9VUFU8VTdVVlV1VXZVd1UzVTBVXFWLVdJVg1WxVblViFWBVZ9VflXWVZFVe1XfVb1VvlWUVZlV6lX3VclVH1bRVetV7FXUVeZV3VXEVe9V5VXyVfNVzFXNVehV9VXkVZSPHlYIVgxWAVYkViNW/lUAVidWLVZYVjlWV1YsVk1WYlZZVlxWTFZUVoZWZFZxVmtWe1Z8VoVWk1avVtRW11bdVuFW9VbrVvlW/1YEVwpXCVccVw9eGV4UXhFeMV47XjxeN15EXlReW15eXmFejFx6XI1ckFyWXIhcmFyZXJFcmlycXLVcoly9XKxcq1yxXKNcwVy3XMRc0lzkXMtc5VwCXQNdJ10mXS5dJF0eXQZdG11YXT5dNF09XWxdW11vXV1da11LXUpdaV10XYJdmV2dXXOMt13FXXNfd1+CX4dfiV+MX5VfmV+cX6hfrV+1X7xfYohhX61ysHK0crdyuHLDcsFyznLNctJy6HLvculy8nL0cvdyAXPzcgNz+nL7chdzE3MhcwpzHnMdcxVzInM5cyVzLHM4czFzUHNNc1dzYHNsc29zfnMbgiVZ55gkWQJZY5lnmWiZaZlqmWuZbJl0mXeZfZmAmYSZh5mKmY2ZkJmRmZOZlJmVmYBekV6LXpZepV6gXrletV6+XrNeU43SXtFe217oXupeuoHEX8lf1l/PXwNg7l8EYOFf5F/+XwVgBmDqX+1f+F8ZYDVgJmAbYA9gDWApYCtgCmA/YCFgeGB5YHtgemBCYGpgfWCWYJpgrWCdYINgkmCMYJtg7GC7YLFg3WDYYMZg2mC0YCBhJmEVYSNh9GAAYQ5hK2FKYXVhrGGUYadht2HUYfVh3V+zlumV65XxlfOV9ZX2lfyV/pUDlgSWBpYIlgqWC5YMlg2WD5YSlhWWFpYXlhmWGpYsTj9yFWI1bFRsXGxKbKNshWyQbJRsjGxobGlsdGx2bIZsqWzQbNRsrWz3bPhs8WzXbLJs4GzWbPps62zubLFs02zvbP5sOW0nbQxtQ21IbQdtBG0ZbQ5tK21NbS5tNW0abU9tUm1UbTNtkW1vbZ5toG1ebZNtlG1cbWBtfG1jbRpux23Fbd5tDm6/beBtEW7mbd1t2W0WbqttDG6ubStubm5Obmtusm5fboZuU25UbjJuJW5Ebt9usW6YbuBuLW/ibqVup269brtut27XbrRuz26PbsJun25ib0ZvR28kbxVv+W4vbzZvS290bypvCW8pb4lvjW+Mb3hvcm98b3pv0W/Jb6dvuW+2b8Jv4W/ub95v4G/vbxpwI3AbcDlwNXBPcF5wgFuEW5Vbk1ulW7hbL3WemjRk5FvuWzCJ8FtHjgeLto/Tj9WP5Y/uj+SP6Y/mj/OP6I8FkASQC5AmkBGQDZAWkCGQNZA2kC2QL5BEkFGQUpBQkGiQWJBikFuQuWZ0kH2QgpCIkIOQi5BQX1dfVl9YXztcq1RQXFlccVtjXGZcvH8qXylfLV90gjxfO5tuXIFZg1mNWalZqlmjWZdZylmrWZ5ZpFnSWbJZr1nXWb5ZBVoGWt1ZCFrjWdhZ+VkMWglaMlo0WhFaI1oTWkBaZ1pKWlVaPFpiWnVa7ICqWptad1p6Wr5a61qyWtJa1Fq4WuBa41rxWtZa5lrYWtxaCVsXWxZbMls3W0BbFVwcXFpbZVtzW1FbU1tiW3Wad5p4mnqaf5p9moCagZqFmoiaipqQmpKak5qWmpiam5qcmp2an5qgmqKao5qlmqean36hfqN+pX6ofql+rX6wfr5+wH7BfsJ+yX7Lfsx+0H7Uftd+237gfuF+6H7rfu5+737xfvJ+DX/2fvp++37+fgF/An8Dfwd/CH8Lfwx/D38RfxJ/F38Zfxx/G38ffyF/In8jfyR/JX8mfyd/Kn8rfyx/LX8vfzB/MX8yfzN/NX96Xn91210+dZWQjnORc65zonOfc89zwnPRc7dzs3PAc8lzyHPlc9lzfJgKdOlz53Pec7pz8nMPdCp0W3QmdCV0KHQwdC50LHQbdBp0QXRcdFd0VXRZdHd0bXR+dJx0jnSAdIF0h3SLdJ50qHSpdJB0p3TSdLp06pfrl+yXTGdTZ15nSGdpZ6Vnh2dqZ3NnmGenZ3VnqGeeZ61ni2d3Z3xn8GcJaNhnCmjpZ7BnDGjZZ7Vn2mezZ91nAGjDZ7hn4mcOaMFn/WcyaDNoYGhhaE5oYmhEaGRog2gdaFVoZmhBaGdoQGg+aEpoSWgpaLVoj2h0aHdok2hraMJobmn8aB9pIGn5aCRp8GgLaQFpV2njaBBpcWk5aWBpQmldaYRpa2mAaZhpeGk0acxph2mIac5piWlmaWNpeWmbaadpu2mraa1p1GmxacFpymnfaZVp4GmNaf9pL2rtaRdqGGplavJpRGo+aqBqUGpbajVqjmp5aj1qKGpYanxqkWqQaqlql2qrajdzUnOBa4Jrh2uEa5Jrk2uNa5prm2uha6pra49tj3GPco9zj3WPdo94j3ePeY96j3yPfo+Bj4KPhI+Hj4uPjY+Oj4+PmI+aj86OC2IXYhtiH2IiYiFiJWIkYixi54HvdPR0/3QPdRF1E3U0Ze5l72XwZQpmGWZyZwNmFWYAZoVw92YdZjRmMWY2ZjVmBoBfZlRmQWZPZlZmYWZXZndmhGaMZqdmnWa+Zttm3GbmZulmMo0zjTaNO409jUCNRY1GjUiNSY1HjU2NVY1ZjceJyonLicyJzonPidCJ0Ylucp9yXXJmcm9yfnJ/coRyi3KNco9yknIIYzJjsGM/ZNhkBIDqa/Nr/Wv1a/lrBWwHbAZsDWwVbBhsGWwabCFsKWwkbCpsMmw1ZVVla2VNclJyVnIwcmKGFlKfgJyAk4C8gApnvYCxgKuArYC0gLeA54DogOmA6oDbgMKAxIDZgM2A14AQZ92A64DxgPSA7YANgQ6B8oD8gBVnEoFajDaBHoEsgRiBMoFIgUyBU4F0gVmBWoFxgWCBaYF8gX2BbYFngU1YtVqIgYKBkYHVbqOBqoHMgSZnyoG7gcGBpoEkazdrOWtDa0ZrWWvRmNKY05jVmNmY2piza0BfwmvziZBlUZ+TZbxlxmXEZcNlzGXOZdJl1mWAcJxwlnCdcLtwwHC3cKtwsXDocMpwEHETcRZxL3ExcXNxXHFocUVxcnFKcXhxenGYcbNxtXGocaBx4HHUcedx+XEdcihybHAYcWZxuXE+Yj1iQ2JIYkliO3lAeUZ5SXlbeVx5U3laeWJ5V3lgeW95Z3l6eYV5inmaead5s3nRX9BfPGBdYFpgZ2BBYFlgY2CrYAZhDWFdYalhnWHLYdFhBmKAgH+Ak2z2bPxt9nf4dwB4CXgXeBh4EXirZS14HHgdeDl4Ong7eB94PHgleCx4I3gpeE54bXhWeFd4JnhQeEd4THhqeJt4k3iaeId4nHiheKN4sni5eKV41HjZeMl47HjyeAV59HgTeSR5Hnk0eZuf+Z77nvye8XYEdw13+XYHdwh3Gncidxl3LXcmdzV3OHdQd1F3R3dDd1p3aHdid2V3f3eNd313gHeMd5F3n3egd7B3tXe9dzp1QHVOdUt1SHVbdXJ1eXWDdVh/YX9ff0iKaH90f3F/eX+Bf35/zXbldjKIhZSGlIeUi5SKlIyUjZSPlJCUlJSXlJWUmpSblJyUo5SklKuUqpStlKyUr5SwlLKUtJS2lLeUuJS5lLqUvJS9lL+UxJTIlMmUypTLlMyUzZTOlNCU0ZTSlNWU1pTXlNmU2JTblN6U35TglOKU5JTllOeU6JTqlOmU65TulO+U85T0lPWU95T5lPyU/ZT/lAOVApUGlQeVCZUKlQ2VDpUPlRKVE5UUlRWVFpUYlRuVHZUelR+VIpUqlSuVKZUslTGVMpU0lTaVN5U4lTyVPpU/lUKVNZVElUWVRpVJlUyVTpVPlVKVU5VUlVaVV5VYlVmVW5VelV+VXZVhlWKVZJVllWaVZ5VolWmVapVrlWyVb5VxlXKVc5U6led37HfJltV57Xnjeet5BnpHXQN6AnoeehR6OXo3elF6z56lmXB6iHaOdpN2mXakdt504HQsdSCeIp4onimeKp4rniyeMp4xnjaeOJ43njmeOp4+nkGeQp5EnkaeR55InkmeS55Mnk6eUZ5VnleeWp5bnlyeXp5jnmaeZ55onmmeap5rnmyecZ5tnnOeknWUdZZ1oHWddax1o3WzdbR1uHXEdbF1sHXDdcJ11nXNdeN16HXmdeR163XndQN28XX8df91EHYAdgV2DHYXdgp2JXYYdhV2GXYbdjx2InYgdkB2LXYwdj92NXZDdj52M3ZNdl52VHZcdlZ2a3Zvdsp/5np4enl6gHqGeoh6lXqmeqB6rHqoeq16s3pkiGmIcoh9iH+IgoiiiMaIt4i8iMmI4ojOiOOI5YjxiBqJ/IjoiP6I8IghiRmJE4kbiQqJNIkriTaJQYlmiXuJi3XlgLJ2tHbcdxKAFIAWgByAIIAigCWAJoAngCmAKIAxgAuANYBDgEaATYBSgGmAcYCDiXiYgJiDmImYjJiNmI+YlJiamJuYnpifmKGYopilmKaYTYZUhmyGboZ/hnqGfIZ7hqiGjYaLhqyGnYanhqOGqoaThqmGtobEhrWGzoawhrqGsYavhsmGz4a0humG8Ybyhu2G84bQhhOH3ob0ht+G2IbRhgOHB4f4hgiHCocNhwmHI4c7hx6HJYcuhxqHPodIhzSHMYcphzeHP4eChyKHfYd+h3uHYIdwh0yHboeLh1OHY4d8h2SHWYdlh5OHr4eoh9KHxoeIh4WHrYeXh4OHq4flh6yHtYezh8uH04e9h9GHwIfKh9uH6ofgh+6HFogTiP6HCogbiCGIOYg8iDZ/Qn9Ef0V/EIL6ev16CHsDewR7FXsKeyt7D3tHezh7KnsZey57MXsgeyV7JHszez57HntYe1p7RXt1e0x7XXtge257e3tie3J7cXuQe6Z7p3u4e6x7nXuoe4V7qnuce6J7q3u0e9F7wXvMe9172nvle+Z76nsMfP57/HsPfBZ8C3wffCp8Jnw4fEF8QHz+gQGCAoIEguyBRIghgiKCI4Itgi+CKIIrgjiCO4IzgjSCPoJEgkmCS4JPglqCX4Jogn6IhYiIiNiI34heiZ1/n3+nf69/sH+yf3x8SWWRfJ18nHyefKJ8sny8fL18wXzHfMx8zXzIfMV813zofG6CqGa/f85/1X/lf+F/5n/pf+5/83/4fHd9pn2ufUd+m364nrSec42EjZSNkY2xjWeNbY1HjEmMSpFQkU6RT5FkkWKRYZFwkWmRb5F9kX6RcpF0kXmRjJGFkZCRjZGRkaKRo5Gqka2RrpGvkbWRtJG6kVWMfp64jeuNBY5ZjmmOtY2/jbyNuo3EjdaN143ajd6Nzo3PjduNxo3sjfeN+I3jjfmN+43kjQmO/Y0Ujh2OH44sji6OI44vjjqOQI45jjWOPY4xjkmOQY5CjlGOUo5KjnCOdo58jm+OdI6Fjo+OlI6QjpyOno54jIKMioyFjJiMlIybZdaJ3onaidyJ5Ynrie+JPoomi1OX6Zbzlu+WBpcBlwiXD5cOlyqXLZcwlz6XgJ+Dn4Wfhp+Hn4ifiZ+Kn4yf/p4Lnw2fuZa8lr2WzpbSlr934JaOkq6SyJI+k2qTypOPkz6Ua5R/nIKchZyGnIeciJwjeoucjpyQnJGckpyUnJWcmpybnJ6cn5ygnKGcopyjnKWcppynnKicqZyrnK2crpywnLGcspyznLSctZy2nLecupy7nLycvZzEnMWcxpzHnMqcy5zMnM2czpzPnNCc05zUnNWc15zYnNmc3JzdnN+c4px8l4WXkZeSl5SXr5erl6OXspe0l7GasJq3mlietpq6mryawZrAmsWawprLmsya0ZpFm0ObR5tJm0ibTZtRm+iYDZkumVWZVJnfmuGa5prvmuua+5rtmvmaCJsPmxObH5sjm72evp47foKeh56Inouekp7Wk52en57bntye3Z7gnt+e4p7pnuee5Z7qnu+eIp8sny+fOZ83nz2fPp9Enw==';
const _GB = Uint8Array.from(atob(_GBB64), c=>c.charCodeAt(0));
const _GU = Uint8Array.from(atob(_GBU64), c=>c.charCodeAt(0));
const _GN = _GB.length>>1;
const _GBUB64='ZxhrGCYYYhg/GCMYQBhVHVMdWR1XHWsdXR1bHWEdXx1BGGUdYx1qHVIdVh1YHVodbh1vHV4dYh1UHVwdYB1kHWYdZx1oHWkdbB1xHSUYJBjWG9cb2BvZG9ob2xvcG90b3hvfG+Ab4RviG+Mb5BvlG+Yb5xvoG+kb6hvrG+wb7Rv2G/cb+Bv5G/ob+xv8G/0b/hv/GwAcARwCHAMcBBwFHAYcBxwIHAkcChwLHAwcDRyaHJQclRyWHJccmByZHJscnBydHJ4cnxygHKEcohyjHKQcpRymHKccqBypHKocqxysHK0crhyvHLAcsRyyHLMctBzEHMUcxhzHHMgcyRzLHMwczRzOHM8c0BzRHNIc0xzUHNUc1hzXHNgc2RzaHNsc3BzdHN4c3xzgHOEc4hzjHOQcyhwpGCsYLRguGC8YMBgsGGoYYxhkGHgYZRhsGC4ZLxkwGTEZMhkzGTQZNRk2GTcZOBk5Gd4Y3xjgGOEY4hjjGOQY5RjmGOcYehh7GHkYfBhJGEYYRRhLGFcYXRhOGE0YQxhEGEgYRxhRGFIYXxheGEIYShhWGFUYVBhYGFMYWxhcGFkYWhhQGEwYTxgWGRcZGBkZGRoZGxkcGR0ZHhkfGQIZAxkEGQUZBhkHGQgZCRkKGQsZDBkNGQ4ZDxkQGREZEhkTGRQZFRnuGO8Y8BjxGPIY8xj0GPUY9hj3GPgY+Rj6GPsY/Bj9GP4Y/xgAGQEZEx4UHhUeFh4XHhgeGR4aHhseHB4dHh4eHx4gHiEeIh4jHiQeJR4mHiceKB4pHioeKx4sHi0eLh4vHjAeMR4yHjMeNB41HjYeNx44HjkeOh47HjwePR4+Hj8eQB5BHkIeQx5EHkUeRh5HHkgeSR5KHkseTB5NHk4eTx5QHlEeUh5THlQeVR5WHlceWB5ZHloeWx5cHl0eXh51GHQYdxh2GHMYchhvGHEYcBhuGG0YYRhgGCAYIRgiGCcYKBgzGDQYNRg2GDcYOBg5GDoYPRg+GH0YMRgyGDsYPBhaGlsaXBpdGl4aXxpgGmEaYhpjGmQaZRpmGmcaaBppGmoaaxpsGm0abhpvGnAacRpyGnMadBp1GnYadxp4Gnkaehp7GnwafRp+Gn8agBqBGoIagxqEGoUahhqHGogaiRqKGosajBqNGo4ajxqQGpEakhqTGpQalRqWGpcamBqZGpoamxqcGp0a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';
const _GUUB64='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bFB2UHdQe1B+UH9QgFCFUIhQjVCjUKVQp1CoUKlQrFCyULpQu1DPUNZQ2lDmUOdQ7FDtUO5Q81D1UPtQBlEHUQtRElEhUT9RQFFBUUNRRFFFUUZRSFFJUUtRTVFRUVRRVVFWUVpRXFFiUWVRaFFrUWxRbVFuUXBRcVFzUXRRdVF2UXdReFF5UXtRfFF9UYBRgVGCUYVRiFGJUYxRjVGSUZVRllGXUZlRm1GcUaBRolGkUaVRq1GsUa9RsFGxUbJRs1G1UbZRt1G7UbxRvVHAUcRRxlHHUclRy1HMUc9R0VHbUd1R4FHhUeRR61HtUe9R8FHzUfVR9lH4UflR+lH7UfxR/VH/UQBSAVICUgNSBlIHUghSClINUg5SEVISUhZSF1IYUhlSGlIbUh1SIFIkUihSKVIrUi1SLlIwUjNSNlI3UjhSOVI6UjtSPVI/UkBSQVJCUkNSSlJMUk1SUFJRUlRSVlJcUl5SYVJlUmdSaVJqUm9SclJ9Un9SgVKCUohSkFKTUptSnVKeUp9SoFKhUqJSo1KoUqlSqlKrUqxSrVKxUrJSs1K+Ur9Sw1LHUslSy1LQUtJS1lLYUt9S5FLwUvlS+lL+Uv9SAFMFUwZTCFMNUw9TEFMVUxZTF1MZUxpTHVMgUyFTI1MmUypTLlM5UzpTO1M+Uz9TQVNDU0VTR1NIU0lTSlNOU09TUVNSU1NTVVNWU1dTWlNcU15TX1NgU2FTYlNjU2RTZlNnU2lTa1NuU29TcFNxU3NTdFN1U3dTeFN6U39TglOEU4VThlOJU4tTjFONU5VTmFOaU51Tn1OiU6NTpVOmU6hTqVOuU7ZTu1O/U8FTwlPIU8lTylPLU8xTzVPRU9RT1lPXU9hT2VPbU99T4FPjU+RT5VPmU+hT6VPqU+tT7FPtU+5T71PwU/FT8lPzU/VT9lP3U/hT+VP7U/xT/VMBVANUBFQGVAhUCVQKVAxUDVQOVA9UEFQRVBJUE1QVVBZUF1QbVB1UHlQfVCBUIVQjVCZUJ1QoVClUK1QsVC1ULlQvVDFUMlQ0VDVUOFQ5VDtUPFQ+VEBUQ1RGVEhUSlRLVFBUUlRTVFRUVVRWVFdUWFRZVFtUXFRiVGRUZlRoVHFUclRzVHVUdlR3VHhUe1R8VH1UgFSCVIRUhlSLVIxUjlSPVJBUklSUVJVUllSZVJpUm1SdVKNUpFSmVKdUqFSpVKpUq1SsVK1Ur1SxVLNUtFS4VLtUvVS/VMBUwVTCVMRUxlTHVMhUyVTMVM1UzlTPVNBU0VTSVNNU1FTVVNdU2VTaVNxU3VTeVN9U5VTmVOdU6FTpVOpU7VTuVPJU81T6VPxU/VT/VAFVBlUHVQlVD1UQVRFVFFUbVSBVIlUjVSRVJ1UqVSxVLlUvVTBVMVUzVTdVPFU+VT9VQVVDVURVRlVJVUpVUFVVVVZVXFVhVWRVZVVmVWdValVsVW1VblV1VXZVd1V4VXtVfFV+VYBVgVWCVYNVhFWHVYhViVWKVYtVj1WRVZRVmFWZVZxVnVWfVadVsVWzVbVVt1W5VbtVvVW+VcRVxVXJVcxVzVXRVdJV01XUVdZV3FXdVd9V4VXjVeRV5VXmVehV6lXrVexV71XyVfNV9VX3Vf1V/lUAVgFWCFYJVgxWDlYPVhhWG1YeVh9WI1YkVidWLFYtVjFWMlY0VjZWOVY7Vj9WTFZNVk5WVFZXVlhWWVZcVmJWZFZoVmlWalZrVmxWcVZ2VntWfFaFVoZWjlaPVpNWo1avVrdWvFbKVtRW11baVttW3VbeVt9W4FbhVuJW5FbrVu1W8FbxVvRW9Vb5VvpW/Vb+Vv9WA1cEVwZXCFcJVwpXHFcfVyNXKFcpVypXLFctVy5XL1cwVzNXOVc6VztXPldAV0JXR1dKV0xXTVdOV09XUFdRV1dXWldbV1xXXVdeV19XYFdhV2RXZldoV2lXaldrV21Xb1dzV3ZXd1d7V3xXgleDV4RXhVeGV4tXjFeSV5NXm1egV6FXolejV6RXplenV6lXq1etV65Xsle0V7hXwlfDV8tXzlfPV9JX1FfVV9hX2VfaV91X31fgV+RX7VfvV/RX+Ff5V/pX/VcAWAJYBlgHWAtYDVgRWBVYGVgeWCBYIVgkWCpYMFg1WERYTFhNWFFYVFhYWF5YZVhrWGxYfliAWIFYg1iFWIlYkliTWJlYmlieWJ9YqFipWLxYwVjFWNFY1VjkWOtY7FjuWPBY81j2WPlYAlkEWQdZDVkPWRRZFVkWWRlZGlkcWR9ZJFklWSdZKVkqWStZLVkuWS9ZMVk0WTdZOFk5WTpZPFlBWUJZRFlHWUhZSVlLWU5ZT1lRWVRZVVlWWVdZWFlaWWBZYlllWXNZdFl2WXhZeVl9WYFZglmDWYRZhlmHWYhZilmNWZJZk1mWWZdZmVmeWaNZpFmlWahZqVmqWatZrlmvWbJZuVm7Wb5ZxlnKWctZ0FnRWdJZ01nUWddZ2FnaWdxZ3VnjWeVZ6FnsWflZ+1n/WQFaA1oEWgVaBloHWghaCVoMWhFaE1oYWhxaH1ogWiNaJVopWjFaMlo0WjZaPFpAWkZaSVpKWlVaWlpiWmdaalp0WnVadlp3Wnpaf1qSWppam1qqWrJas1q1WrhavlrBWsJayVrMWtJa1FrWWtha3FrgWuFa41rmWula61rxWglbFlsXWzJbNFs3W0BbUFtRW1NbVFtVW1dbWFtZW1pbW1tcW11bX1tiW2NbZFtlW2ZbaVtqW2xbcFtxW3NbdVt6W31bgFuBW4NbhFuFW4dbiFuJW4tbjFuPW5NblVuXW5hbmVuaW5tbnFudW55boFuhW6Jbo1ukW6VbpluqW6tbsFuzW7RbtVu2W7hbuVu9W75bv1vCW8RbxVvGW8dbzFvQW9Jb01vdW95b31vhW+Rb5VvoW+5b8Fv4W/lb+lv7W/xb/1sBXARcBlwJXApcD1wRXBRcFVwWXBhcGlwcXB1cIlwkXCVcJ1wsXDFcNFw4XDlcOlw7XDxcPVw+XD9cQFxBXEJcRVxIXElcSlxLXE5cT1xQXFFcVVxZXF5cYFxhXGNcZVxmXG5cb1xxXHlcelx/XIFcglyIXIxcjVyQXJFclFyWXJdcmFyZXJpcm1ycXKJco1ypXKtcrFytXLFcs1y1XLdcuFy9XL9cwVzEXMtc0lzZXOFc5FzlXOZc6FzqXO1c8Fz7XAJdA10GXQddDl0UXRZdG10eXSRdJl0nXSldLV0uXTRdPV0+XUddSl1LXUxdWF1bXV1daV1rXWxdb110XYJdmV2dXbddxV3NXdtd3V3eXeFd4l3lXeZd513oXeld613uXe9d8V3yXfNd9F33Xf1d/l0BXgJeA14FXgZeCF4MXg9eEF4RXhReFV4WXhheGV4aXhteHF4dXiZeJ14tXi5eMV43XjheO148Xj1eQl5EXkVeTF5UXlVeW15eXmFeYl5yXnNedF52Xnheel57XnxefV5/XoBehF6GXodeil6LXo9ekF6RXpNelF6VXpZel16ZXppenF6eXp9eoF6lXqZep16tXrNetV62XrdeuF65Xr5eyV7KXtFe0l7TXtZe217oXupe9F72Xvde+l7+Xv9eAF8BXwJfA18EXwhfCl8LXw9fEV8TXxVfF18YXxtfH18gXyVfJl8nXylfKl8tXy9fMV85XzpfPF9AX1BfUl9TX1VfVl9XX1hfXV9hX2JfZF9mX2lfal9sX21fcF9xX3Nfd195X3tffF+AX4Ffgl+EX4Vfh1+IX4lfil+LX4xfkF+SX5Vfl1+YX5lfnF+hX6hfql+tX65ftV+3X7xfvV/DX8RfxV/GX8lfzF/NX89f0F/RX9Jf1l/XX9hf2V/dX+Bf4V/kX+df6l/rX+1f7l/xX/Vf+F/7X/1f/l//XwBgAWACYANgBGAFYAZgCmANYA5gD2ASYBRgFWAWYBlgG2AcYB1gIGAhYCVgJmAnYChgKWAqYCtgL2A1YDtgPGA/YEFgQmBDYEtgTWBQYFJgVWBZYFpgXWBiYGNgZGBnYGhgaWBqYGtgbGBtYG9gcGBzYHZgeGB5YHpge2B8YH1gf2CDYIRgiWCMYI1gkmCUYJZgmmCbYJ1gn2CgYKNgpmCoYKtgrGCtYK9gsWCyYLRguGC7YLxgxWDGYMpgy2DRYNVg2GDaYNxg3WDfYOBg5mDnYOhg6WDrYOxg7WDuYO9g8GDzYPRg9mD5YPpgAGEBYQZhCGEJYQ1hDmEPYRVhGmEfYSBhI2EkYSZhJ2ErYT9hSGFKYUxhTmFRYVVhXWFiYWdhaGFwYXVhd2GLYY5hlGGdYadhqGGpYaxht2G+YcJhyGHKYcth0WHSYdRh5mH1Yf9hBmIIYgpiC2IMYg1iDmIPYhBiEWISYhViFmIXYhhiGmIbYh9iIWIiYiRiJWIqYixiLmIzYjRiN2I9Yj5iP2JAYkFiQ2JHYkhiSWJLYkxiTWJOYlFiUmJTYlRiWGJbYmNiZmJnYmliamJrYmxibWJuYm9icGJzYnZieWJ8Yn5if2KAYoRiiWKKYpFikmKTYpVilmKXYphimmKbYp9ioGKhYqJipGKlYqhiq2KsYrFitWK5YrtivGK9Yr9iwmLEYsVixmLHYshiyWLKYsxizWLOYtBi0mLTYtRi1mLXYthi2WLaYtti3GLfYuJi42LlYuZi52LoYuli7GLtYu5i72LxYvNi9GL2Yvdi/GL9Yv5i/2IBYwJjB2MIYwljDmMRYxZjGmMbYx1jHmMfYyBjIWMiYyNjJGMlYyhjKmMrYy9jMmM5YzpjPWNCY0NjRWNGY0ljS2NMY01jTmNPY1BjVWNeY19jYWNiY2NjZ2NpY21jbmNxY3Zjd2N6Y3tjgGOCY4djiGOJY4pjjGOOY49jkGOSY5ZjmGOgY6Jjo2OlY6djqGOpY6pjrGOtY65jsGOzY7Rjt2O4Y7pjvGO+Y8RjxmPJY81jzmPPY9Bj0mPWY95j4GPhY+Nj6WPqY+1j8mP0Y/Zj+GP9Y/9jAGQBZAJkBWQLZAxkD2QQZBNkFGQbZBxkHmQgZCFkJmQqZCxkLWQ0ZDpkPWQ/ZEFkRGRFZEZkR2RIZEpkUmRUZFhkXmRnZGlkbWR4ZHlkemSCZIRkhWSHZJFkkmSVZJZkmWSeZKRkqWSsZK1krmSwZLVkt2S4ZLpkvGTAZMJkxWTNZM5k0GTSZNdk2GTeZOJk5GTmZABlCWUSZRhlJWUrZS5lL2U0ZTVlNmU4ZTllO2U+ZT9lRWVIZUllTGVPZVFlVWVWZVllW2VdZV5lYmVjZWZla2VsZXBlcmV0ZXdlh2WLZYxlkGWRZZNll2WZZZtlnGWfZaFlpGWlZadlqWWrZa1lr2WwZbllvGW9ZcFlw2XEZcVlxmXLZcxlzmXPZdJl1mXXZeBl4mXlZeZl52XoZell7GXtZe5l72XwZfFl9mX3ZfplAGYCZgNmBmYKZgxmDmYPZhNmFGYVZhlmHWYfZiBmJWYnZihmLWYvZjFmNGY1ZjZmPGY+ZkFmQ2ZLZkxmT2ZSZlNmVGZVZlZmV2ZaZl9mYWZkZmZmaGZuZm9mcGZ0ZnZmd2Z6Zn5mgmaEZodmjGaRZpZml2adZqdmqGauZrRmuWa+Ztlm22bcZt1m5mbpZvBm8mbzZvRm92b5Zvxm/mb/ZgBnCGcJZwpnC2cNZxBnFGcVZxdnG2cdZx9nJmcoZypnK2csZy1nL2cxZzRnNWc6Zz1nQGdCZ0NnRmdIZ0lnTGdOZ09nUGdRZ1NnVmdcZ15nX2dgZ2FnZWdoZ2lnamdtZ29ncGdyZ3NndWd3Z3xnfmd/Z4FnhGeHZ4lni2eQZ5Vnl2eYZ5pnnGedZ55nomejZ6Vnp2eoZ6pnq2etZ69nsGezZ7Vntme3Z7hnwWfDZ8Rnz2fQZ9Fn0mfTZ9Rn2GfZZ9pn3GfdZ95n4GfiZ+Vn6WfsZ+9n8GfxZ/Nn9Gf9Z/9nAGgFaAdoCGgJaApoC2gMaA5oD2gRaBNoFmgXaB1oIWgpaCpoMmgzaDdoOGg5aDxoPWg+aEBoQWhCaENoRGhFaEZoSGhJaEpoTGhOaFBoUWhTaFRoVWhgaGFoYmhjaGRoZWhmaGdoaGhpaGtodGh2aHdogWiDaIVohmiPaJNol2iiaKZop2ioaK1or2iwaLNotWjAaMJoyWjLaM1o0mjVaNho2mjgaONo7mjwaPFo9Wj5aPpo/GgBaQVpC2kNaQ5pEGkSaR9pIGkkaS1pMGk0aTlpPWk/aUJpVGlXaVppXWleaWBpY2lmaWtpbmlxaXdpeGl5aXxpgGmCaYRphmmHaYhpiWmNaZRplWmYaZtpnGmnaahpq2mtabFptGm3abtpwWnKacxpzmnQadRp22nfaeBp7Wnyaf1p/2kKahdqGGofaiFqKGoqai9qMWo1aj1qPmpEakdqUGpYallqW2phamVqcWp5anxqgGqEao5qkGqRapdqoGqpaqtqrGogayFrImsjayRrJ2syazdrOWs6az5rQ2tGa0drSWtMa1lrYmtja2RrZWtma2dramt5a3trfGuBa4Jrg2uEa4Zrh2uJa4pri2uNa5Jrk2uWa5prm2uha6prs2u0a7Vrt2u/a8FrwmvFa8trzWvPa9Jr02vUa9Vr1mvXa9lr22vha+pr62vva/Nr9Wv5a/1rBWwGbAdsDWwPbBBsEWwTbBRsFWwWbBhsGWwabBtsH2whbCJsJGwmbCdsKGwpbCpsLmwvbDBsMmw0bDVsOGw9bEBsQWxCbEZsR2xJbEpsUGxUbFVsV2xbbFxsXWxebF9sYGxhbGRsaGxpbGpscGxybHRsdmx5bH1sfmyBbIJsg2yFbIZsiGyJbIxsj2yQbJNslGyZbJtsn2yhbKNspGylbKZsp2ypbKpsq2ytbK5ssWyybLNsuGy5bLtsvGy9bL5sv2zEbMVsyWzKbMxs0GzTbNRs1WzWbNds22zebOBs4WzibONs5WzobOps62zubO9s8GzxbPNs9Wz2bPds+Gz6bPts/Gz9bP5sAW0EbQdtC20MbQ5tEm0XbRltGm0bbR5tJW0nbSptK20ubTFtMm0zbTVtOW07bTxtPW0+bUFtQ21FbUZtR21IbUptS21NbU5tT21RbVJtU21UbVltWm1cbV5tYG1jbWZtaW1qbW5tb210bXdteG18bYJthW2IbYltjG2ObZFtk22UbZVtm22dbZ5tn22gbaFto22kbaZtp22obaltqm2rba5tr22ybbVtuG2/bcBtxG3FbcZtx23Lbcxt0W3Wbdht2W3dbd5t4G3hbeRt5m3rbext7m3xbfNt9235bftt/G0FbgpuDG4Nbg5uEG4RbhRuFm4XbhpuHW4gbiFuI24kbiVuKW4rbi1uL24ybjRuOG46bkNuRG5Nbk5uU25UblZuWG5bbl9ua25ubn5uf26DboVuhm6Jbo9ukG6Ybpxun26ibqVup26qbq9usW6ybrRutm63brpuu269bsFuwm7Hbstuz27RbtNu1G7Vbtdu2m7ebt9u4G7hbuJu5G7lbuZu6G7pbvRu+W4CbwZvCW8PbxNvFG8VbyBvJG8pbypvK28tby9vMW8zbzZvPm9Gb0dvS29Nb1hvXG9eb2JvZm9tb25vcm90b3hvem98b4RviG+Jb4xvjW+Ob5xvoW+nb7Nvtm+5b8Bvwm/Jb9Fv0m/eb+Bv4W/ub+9vEXAacBtwI3A1cDlwTHBPcF5wa3BscG1wb3BwcHVwdnB4cHxwfnB/cIBwhXCJcIpwjnCScJRwlXCWcJlwnHCdcKtwrHCtcK5wr3CxcLNwt3C4cLlwu3C8cL1wwHDBcMJww3DIcMpw2HDZcNtw33DkcOZw53DocOlw63DscO1w73D3cPlw/XAJcQpxEHETcRVxFnEYcRlxGnEmcS9xMHExcTZxRXFKcUxxTnFccV5xZHFmcWdxaHFucXJxc3F4cXpxfXGEcYpxj3GUcZhxmXGfcaBxqHGscbNxtXG5ccNxznHUcdVx4HHlcedx7nH5cQZyHXIocipyLHIwcjFyNXI2cjdyOHI5cjtyPXI/ckdySHJMck1yUnJWcllyW3Jdcl9yYXJicmZyZ3Jpcm5yb3JycnVyeXJ6cn5yf3KAcoFyhHKKcotyjXKPcpJyn3Kscq1yr3KwcrRytnK3crhyuXLBcsJyw3LEcshyzXLOctBy0nLXctly3nLgcuFy6HLpcuxy7XLucu9y8HLxcvJy83L0cvdy+HL6cvty/HIBcwNzCnMOcxNzFXMWcxdzG3Mccx1zHnMhcyJzJXMpcypzK3Mscy5zMXM0czdzOHM5cz5zP3NNc1BzUnNXc2BzbHNtc29zfnOEc4dziXOLc45zkXOWc5tzn3Oic6lzq3Ouc69zsHOyc7Nzt3O6c7tzwHPCc8hzyXPKc81zz3PQc9Fz2XPec+Bz5XPnc+lz7XPycwN0BXQGdAl0CnQPdBB0GnQbdCJ0JXQmdCh0KnQsdC50MHQzdDR0NXQ2dDx0QXRVdFd0WXRadFt0XHRedF90bXRwdHZ0d3R+dIB0gXSDdId0i3SOdJB0nHSedKd0qHSpdLp00nTcdN504HTidON05HTmdO5073T0dPZ093T/dAR1DXUPdRF1E3UYdRl1GnUcdR91JXUodSl1K3UsdS11L3UwdTF1MnUzdTV1N3U4dTp1O3U+dUB1RXVIdUt1THVOdU91VHVZdVp1W3VcdWV1ZnVqdXJ1dHV4dXl1f3WDdYZ1i3WPdZF1knWUdZZ1l3WZdZp1nXWfdaB1oXWjdaR1pXWrdax1rnWvdbB1sXWydbN1tHW1dbh1uXW8db11vnXCdcN1xHXFdcd1yHXJdcp1zXXSddR11XXWddh123XedeJ143XkdeZ153Xodep163XwdfF19HX5dfx1/3UAdgF2A3YFdgp2DHYQdhV2F3YYdhl2G3YfdiB2InYkdiV2JnYpdip2K3YtdjB2M3Y0djV2OHY8dj52P3ZAdkN2THZNdlR2VnZcdl52Y3Zrdm92eHZ7dn12fnaCdoR2hnaHdoh2i3aOdpF2k3aWdpl2pHaudrF2sna0dr92wnbFdsZ2yHbKds12znbPdtB20XbSdtR21nbXdth223bfduV27nbvdvF28nb0dvh2+Xb8dv52AXcEdwd3CHcJdwt3DXcZdxp3H3cgdyJ3Jncodyl3LXcvdzV3Nnc3dzh3Onc8d0B3QXdDd0d3UHdRd1p3W3dhd2J3Y3dld2Z3aHdrd2x3eXd9d353f3eAd4R3hXeMd413jneRd5J3n3egd6J3pXend6l3qnesd7B3s3e1d7t3vXe/d81313fbd9x34nfjd+V353fpd+t37Hftd+5383f2d/h3/Xf+d/93AHgBeAJ4CXgMeA14EXgSeBR4FngXeBh4GngceB14H3gjeCV4JngneCl4LHgteDB4NHg3eDh4OXg6eDt4PHg+eEB4RXhHeEx4TnhQeFJ4VXhWeFd4XXhqeGt4bHhteG54d3h8eId4iXiMeI14jniReJN4l3iYeJp4m3iceJ94oXijeKV4p3iweLF4snizeLR4uXi+eMF4xXjJeMp4y3jQeNR41XjZeOh47HjyePR493j6eAF5BXkTeR55JHk0eTp5O3k8eT55QHlBeUZ5SHlJeVN5VnlXeVp5W3lceV15XnlfeWB5YnlleWd5aHlteW95d3l4eXp5gHmBeYR5hXmKeY95mnmnebN5uXm6ebt5vXm+ecB5wXnDecZ5yXnLec150XnSedV52HnfeeN55Hnmeed56Xnree1573nwefh5+3n9eQB6AnoDegZ6C3oNeg56FHoXehp6HnogeiN6M3o3ejl6O3o8ej16P3pGelF6V3pwenR6dnp3enh6eXp6en96gHqBeoN6hHqGeoh6jXqRepJ6lXqWepd6mHqcep16n3qgeqV6pnqoeqx6rXqzer96y3rWetl63nrfeuB643rleuZ67Xrvevl6+nr9ev96A3sEewZ7CHsKewt7D3sRexR7FXsZext7HnsgeyR7JXsmeyh7Knsreyx7LnsxezN7OHs6ezx7PntFe0d7SXtLe0x7T3tQe1F7UntUe1Z7WHtae1t7XXtge2J7bntxe3J7dXt3e3l7e3t+e4B7hXuNe5B7lHuVe5d7nHude6F7onume6d7qHupe6p7q3use617sXu0e7h7wXvGe8d7zHvRe9N72Xvae9174Xvle+Z76nvue/F793v8e/57B3wLfAx8D3wWfB98JnwnfCp8OHw/fEB8QXxNfHN8dHx7fHx8fXyJfJF8knyVfJd8mHycfJ18nnyffKJ8pHylfKp8rnyxfLJ8s3y5fLx8vXy+fMF8xXzHfMh8ynzMfM181XzWfNd82XzcfN984HzofO98+Hz7fAp9IH0ifSd9K30vfW59d32mfa59O35Bfkd+gn6bfp9+oH6hfqJ+o36kfqV+pn6nfqh+qX6qfqt+rH6tfq9+sH6xfrJ+s361frZ+t364frl+un69fr5+v37AfsF+wn7DfsR+xX7Gfsd+yH7Jfsp+y37Mfs1+zn7PftB+0X7SftN+1H7Vftd+2H7Zftp+237cft1+3n7ffuB+4X7ifuN+5X7mfud+6H7pfup+637tfu5+737wfvF+8n7zfvR+9X72fvd++H76fvt+/H79fv5+/34AfwF/An8DfwR/BX8Gfwd/CH8Jfwt/DH8Nfw5/D38RfxJ/E38UfxV/Fn8Xfxh/GX8afxt/HH8dfx9/IH8hfyJ/I38kfyV/Jn8nfyh/KX8qfyt/LH8tfy5/L38wfzF/Mn8zfzR/NX82fzh/On9Cf0R/RX9Qf1F/VH9Vf1d/WH9af19/YX9if2h/aX9qf25/cX9yf3R/eX9+f4F/in+Mf45/lH+af51/nn+ff6F/pH+nf69/sH+yf7h/uX+8f71/v3/Bf8V/yn/Mf85/1H/Vf9h/33/gf+F/5X/mf+l/7n/wf/F/83/7f/x/AIABgAOABIAFgAaAC4AMgA2AEIASgBSAFYAWgBeAGIAZgByAIIAigCWAJoAngCiAKYAqgDGAM4A1gDaAN4A4gDuAPYA/gEKAQ4BGgEqAS4BMgE2AUoBUgFiAWoBpgGqAcYB/gICAg4CEgIaAh4CJgIuAjICTgJaAmICagJuAnICdgJ+AoIChgKKApIClgKmAqoCrgK2AroCvgLGAsoC0gLeAuoC8gL2AvoC/gMCAwYDCgMOAxIDGgMyAzYDOgNaA14DZgNqA24DcgN2A3oDhgOSA5YDngOiA6YDqgOuA7IDtgO+A8IDxgPKA84D0gPaA+ID6gPyA/YACgQaBCYEKgQ2BDoEPgRCBEYESgROBFIEWgRiBGoEegSyBL4ExgTKBNoE4gT6BRoFIgUqBS4FMgVCBUYFTgVSBVYFZgVqBYIFlgWeBaYFtgW6BcIFxgXSBeYF6gXuBfIF9gX6Bf4GAgYKBiIGKgY+BkYGYgZuBnIGdgaOBpoGogaqBs4G6gbuBwIHBgcKBw4HGgcqBzIHjgeeB6oHsge2B84H0gfuB/IH+gQCCAYICggSCBYIGggyCDYIQghKCFIIbghyCHoIfgiGCIoIjgiiCKoIrgiyCLYIvgjCCMYIzgjSCNYI2gjeCOII5gjuCPoJEgkeCSYJLgk+CWIJagl+CaIJugm+CcIJygnOCdIJ5gnqCfYJ+gn+CgoKEgoiCioKLgo2CjoKPgpGCkoKXgpiCmYKcgp2Cn4KhgqSCpYKmgqiCqYKqgquCrIKtgq6Cr4KwgrGCs4K0greCuIK5gr2CvoLBgsSCx4LIgsqCy4LMgs2CzoLPgtGC0oLTgtSC1YLXgtiC24Lcgt6C34LgguGC44LkguWC5oLrgu+C8YL0gveC+YL7ggGDAoMDgwSDBYMGgweDCIMJgwyDDoMPgxGDFIMVgxeDGoMbgxyDJ4MogyuDLIMtgy+DMYMzgzSDNYM2gziDOYM6gzyDQINDg0aDR4NJg0+DUINRg1KDVINag1uDXINeg1+DYINhg2ODZINlg2aDZ4Nog2mDaoNrg2yDbYNug2+Dd4N4g3uDfIN9g4WDhoOJg46DkoOTg5iDm4Ocg56DoIOog6mDqoOrg7CDsYOyg7ODtIO2g7eDuIO5g7qDvIO9g8CDwYPFg8eDyoPMg8+D1IPWg9iD3IPdg9+D4IPhg+WD6YPqg/CD8YPyg/iD+YP9gwGEA4QEhAaEC4QMhA2EDoQPhBGEGIQchB2EJIQlhCaEJ4QohDGEOIQ8hD2ERoRRhFeEWYRahFuEXIRhhGOEaYRrhGyEbYRxhHOEdYR2hHiEeoSChIeEiISJhIuEjISOhJeEmYSchKGEr4SyhLSEuIS5hLqEvYS/hMGExITJhMqEzYTQhNGE04TWhN2E34TghOOE5YTmhOyE8IT8hP+EDIURhROFF4UahR+FIYUrhSyFN4U4hTmFOoU7hTyFPYVDhUiFSYVKhVaFWYVehWSFaIVyhXSFeYV6hXuFfoWEhYWFh4WPhZuFnIWkhaiFqoWuha+FsIW3hbmFwYXJhc+F0IXThdWF3IXkhemF+4X/hQWGEYYWhieGKYY4hjyGTYZOhk+GUIZRhlSGWoZehmKGa4Zshm6GcYZ5hnqGe4Z8hn2GfoZ/hoCGgYaChoqGi4aMho2Gk4aVhpyGnYajhqSGp4aohqmGqoashq+GsIaxhrSGtYa2hrqGwIbEhsaGx4bJhsqGy4bOhs+G0IbRhtSG2IbZhtuG3obfhuSG6Ybthu6G8IbxhvKG84b0hviG+Yb+hgCHAocDhweHCIcJhwqHDYcShxOHFYcXhxiHGocchx6HIYcihyOHJYcphy6HMYc0hzeHO4c+hz+HR4dIh0mHTIdOh1OHV4dZh2CHY4dkh2WHbodwh3SHdod7h3yHfYd+h4KHg4eFh4iHi4eNh5OHl4efh6iHq4esh62Hr4ezh7WHuoe9h8CHxofKh8uH0YfSh9OH24fgh+WH6ofuh/mH/ocDiAqIE4gViBaIG4ghiCKIMog5iDyIQIhEiEWITIhNiFSIV4hZiGGIYohjiGSIZYhoiGmIa4hsiG6IcIhyiHeIfYh+iH+IgYiCiISIhYiIiIuIjYiSiJaInIiiiKSIq4itiLGIt4i8iMGIwojFiMaIyYjOiNKI1IjViNiI2YjfiOKI44jkiOWI6IjwiPGI84j0iPiI+Yj8iP6IAokKiRCJEokTiRmJGokbiSGJJYkqiSuJMIk0iTaJQYlEiV6JX4lmiXuJf4mBiYOJhonBicKJxInFicaJx4nIicmJyonLicyJzonPidCJ0YnSidaJ2oncid6J44nlieaJ64nvifOJAIoHij6KSIp5iomKioqTigeLJotmi2yLoIuhi6KLo4uki6WLpouni6iLqYuqi6uLrYuui6+LsIuyi7OLtIu1i7aLt4u4i7mLuou8i72Lvou/i8CLwYvCi8OLxIvFi8aLyIvJi8qLy4vMi82LzovPi9GL0ovTi9SL1YvWi9eL2IvZi9qL24vci92L3ovfi+CL4Yvii+OL5Ivli+aL54voi+mL64vsi+2L7ovvi/CL8Yvyi/OL9Iv1i/aL94v4i/mL+ov7i/yL/Yv+i/+LAIwBjAKMA4wEjAWMBowHjAiMCowLjAyMDYwOjA+MEIwRjBKME4wUjBWMFowXjBiMGYwajBuMHIwdjB+MIIwhjCKMI4wkjCWMJownjCiMKYwqjCuMLIwtjC6ML4wwjDGMMowzjDSMNYw2jDeMQYxGjEeMSYxMjFWMWoxhjGKMaoxrjHOMeIx5jHqMgoyFjImMioyMjJSMmIwdjR6NH40hjSKNI40kjSWNJo0njSiNKY0qjSuNLI0tjS6NL40wjTGNMo0zjTSNNY02jTeNOI05jTqNO408jT2NPo0/jUCNQY1CjUONRI1FjUaNR41IjUmNSo1LjUyNTY1OjU+NUI1TjVSNVY1WjViNWY1ajVuNXI1djV6NYI1hjWKNY41kjWaNZ41rjW2NcI1zjXSNdY12jXeNgY2EjYWNio2LjZGNlI2fjaONsY2zjbSNtY24jbqNvI2+jb+Nw43EjcaNy43Mjc6Nz43RjdaN143ajduN3Y3ejd+N443kjeiN6o3rjeyN743zjfWN9434jfmN+o37jf2NBY4JjgqODI4PjhSOHY4ejh+OIo4jjimOKo4sji6OL44xjjWOOY46jj2OQI5BjkKORI5HjkiOSY5KjkuOUY5SjlmOZo5pjmyObY5vjnCOco50jnaOfI5/joGOhY6Hjo+OkI6UjpyOno6rjqyOr46yjrqOzo5mj2ePaI9pj2uPbI9tj26Pb49wj3GPco9zj3SPdY92j3ePeI95j3qPe498j32Pfo9/j4GPgo+Dj4SPhY+Gj4ePiI+Jj4qPi4+Nj46Pj4+Qj5GPk4+Uj5WPlo+Xj5iPmY+aj5uPnI+ej5+Po4+oj6mPq4+wj7GPto+5j72Pvo/Bj8KPxI/Fj8ePyI/Oj9CP0Y/Tj9SP1Y/Yj9mP24/cj92P3o/fj+KP5I/lj+aP6I/pj+qP64/tj+6P8I/zj/eP+I/5j/2PAJABkAKQA5AEkAWQBpAJkAqQC5ANkA+QEJARkBKQFJAWkBeQGpAbkB2QHpAfkCCQIZAikCaQLZAukC+QNZA2kDiQO5A8kD6QQZBCkESQR5BNkE+QUJBRkFKQU5BXkFiQW5BikGOQZZBokG2QbpB0kHWQfZB/kICQgpCDkIiQi5CRkJOQlZCXkJmQm5CdkKGQopCjkKaQqpCskK6Qr5CwkLGQs5C0kLWQtpC4kLmQupC7kL6QwZDEkMWQx5DKkM6Qz5DQkNGQ05DXkNuQ3JDdkOGQ4pDmkOeQ6JDrkO2Q75D0kPiQ/ZD+kAKRBJEZkR6RIpEjkS+RMZE5kUORRpFJkUqRS5FMkU2RTpFPkVCRUpFXkVqRXZFekWGRYpFjkWSRZZFpkWqRbJFukW+RcJFxkXKRdJF1kXaRd5F4kXmRfZF+kX+RhZGHkYmRi5GMkY2RkJGRkZKRmpGbkaKRo5Gqka2RrpGvkbSRtZG6kceRyZHKkcyRzZHOkc+R0ZHckXSSjpKuksiSPpNqk4+TypPWkz6Ua5SFlIaUh5SIlImUipSLlIyUjZSOlI+UkJSSlJOUlJSVlJeUmZSalJuUnJSdlJ6Un5SglKGUopSjlKSUpZSmlKeUqJSplKqUq5SslK2UrpSvlLCUsZSylLOUtJS1lLaUt5S4lLmUupS7lLyUvZS+lL+UwJTBlMKUw5TElMWUxpTIlMmUypTLlMyUzZTOlNCU0ZTSlNWU1pTXlNiU2ZTblNyU3ZTelN+U4JThlOKU45TklOWU55TolOmU6pTrlOyU7ZTulO+U8JTxlPKU85T0lPWU9pT3lPiU+ZT6lPyU/ZT+lP+UAJUBlQKVA5UElQWVBpUHlQiVCZUKlQuVDJUNlQ6VD5UQlRGVEpUTlRSVFZUWlReVGJUZlRqVG5UdlR6VH5UhlSKVI5UklSWVJpUolSmVKpUrlSyVLZUulS+VMJUxlTKVNJU1lTaVN5U4lTmVOpU7lTyVPpU/lUCVQZVClUSVRZVGlUeVSZVKlUyVTZVOlU+VUJVRlVKVU5VUlVaVV5VYlVmVW5VclV2VXpVflWGVYpVjlWSVZZVmlWeVaJVplWqVa5VslW2Vb5VwlXGVcpVzlXaVf5XolemV6pXrle2V7pXvlfCV8ZXylfOV9JX1lfaV95X4lfmV+pX7lfyV/ZX+lQCWAZYClgOWBJYFlgaWCJYJlgqWC5YMlg2WDpYPlhCWEZYSlhSWFZYWlheWGZYalhyWHZYfliGWIpYqli6WMZYyljOWNJY1ljaWO5Y8lj2WP5ZAlkKWRJZFlkaWR5ZIlkmWS5ZMlk2WUJZUllWWW5ZflmGWYpZklmeWaJZplmqWbJZylnSWdZZ2lneWhZaGloiWi5aNlo+WkJaUlpeWmJaZlpyWp5awlrOWtpa5lryWvZa+lsCWwZbElsWWxpbHlsmWzJbNls6Wz5bSltWW4JbolumW6pbvlvOW9pb3lvmW/pYAlwGXBJcGlweXCJcJlw2XDpcPlxOXFpcclx6XKpctlzCXMpc4lzmXPpdSl1OXVpdZl1uXXpdgl2GXYpdll2mXc5d0l3aXfJeFl4uXjZeRl5KXlJeYl6CXo5erl62Xr5eyl7SX5pfnl+mX6pfrl+yX7Zfzl/WX9pd1mHaYd5h4mHmYeph7mHyYfZh+mH+YgJiBmIKYg5iEmIWYhpiHmIiYiZiKmIyYjZiPmJCYkZiTmJSYlpiXmJiYmpibmJyYnZiemJ+YoJihmKKYpJilmKaYp5jOmNGY0pjTmNWY2JjZmNqY3pjfmOeY6JgNmRCZLplUmVWZY5llmWeZaJlpmWqZa5lsmW2ZbplvmXCZcZlymXSZdZl2mXeZepl8mX2Zf5mAmYGZhJmFmYaZh5mImYqZi5mNmY+ZkJmRmZKZk5mUmZWZlpmXmZiZmZmlmaiZbJptmm6ab5pwmnGac5p0mnWadpp3mniaeZp6mnuafJp9mn6af5qAmoGagpqEmoWahpqHmoiaipqLmoyaj5qQmpGakpqTmpaal5qYmpqam5qcmp2anpqfmqCaoZqimqOapJqlmqeaqJqwmrGatpq3mriaupq8msCawZrCmsWay5rMmtGa05rYmt+a4Zrmmuua7Zrvmvma+5oDmwibD5sTmx+bI5svmzKbO5s8m0GbQptDm0SbRZtHm0ibSZtNm0+bUZtUm3ycf5yBnIKchZyGnIeciJyLnI2cjpyQnJGckpyUnJWcmpybnJycnpyfnKCcoZyinKOcpJylnKacp5yonKmcq5ytnK6csJyxnLKcs5y0nLWctpy3nLicupy7nLycvZzDnMScxZzGnMecypzLnMyczZzOnM+c0JzTnNSc1ZzWnNec2JzZnNyc3ZzenN+c4pwfniCeIZ4iniOeJZ4mniieKZ4qniueLJ4tni+eMZ4ynjOeNZ42njeeOJ45njqePZ4+nj+eQZ5CnkOeRJ5FnkaeR55InkmeSp5LnkyeTp5PnlGeVZ5XnlieWp5bnlyeXp5jnmSeZp5nnmieaZ5qnmuebJ5tnnCecZ5znn6ef56CnoeeiJ6LnpKek56dnp+epp60nrieu569nr6exJ7Jns2ezp7PntGe1J7Yntue3J7dnt+e4J7inuWe557pnuqe7575nvue/J7+ngufDZ8OnxCfE58XnxmfIJ8inyyfL583nzmfO589nz6fRJ9Qn1Gff5+An4OfhJ+Fn4afh5+In4mfip+Ln4yfmZ+an5ufn5+gnzH+M/40/jX+Nv43/jj+Of46/jv+PP49/j7+P/5A/kH+Qv5D/kT+Af8C/wP/BP8F/wb/B/8I/wn/Cv8L/wz/Df8O/w//EP8R/xL/E/8U/xX/Fv8X/xj/Gf8a/xv/HP8d/x7/H/8g/yH/Iv8j/yT/Jf8m/yf/KP8p/yr/K/8s/y3/Lv8v/zD/Mf8y/zP/NP81/zb/N/84/zn/Ov87/zz/Pf8+/z//QP9B/0L/Q/9E/0X/Rv9H/0j/Sf9K/0v/TP9N/07/T/9Q/1H/Uv9T/1T/Vf9W/1f/WP9Z/1r/W/9c/13/Xv/g/+H/4//l/w==';
const _GBU = Uint8Array.from(atob(_GBUB64), c=>c.charCodeAt(0));
const _GUU = Uint8Array.from(atob(_GUUB64), c=>c.charCodeAt(0));
const _GNU = _GBU.length>>1;

function _gbIdx(hi,lo){ return (hi-0x81)*190 + (lo-0x40) - (lo>0x7F?1:0); }
function _gbLookup(gbIdx){
  let lo=0, hi=_GN-1;
  while(lo<=hi){
    const m=(lo+hi)>>1;
    const g=_GB[m*2]|(_GB[m*2+1]<<8);
    if(g===gbIdx) return _GU[m*2]|(_GU[m*2+1]<<8);
    if(g<gbIdx) lo=m+1; else hi=m-1;
  }
  return -1;
}
function _uniLookup(cp){
  let lo=0, hi=_GNU-1;
  while(lo<=hi){
    const m=(lo+hi)>>1;
    const u=_GUU[m*2]|(_GUU[m*2+1]<<8);
    if(u===cp) return _GBU[m*2]|(_GBU[m*2+1]<<8);
    if(u<cp) lo=m+1; else hi=m-1;
  }
  return -1;
}
function _gbFromIdx(idx){ const hi=0x81+Math.floor(idx/190); let lo=0x40+(idx%190); if(lo>=0x7F)lo++; return [hi,lo]; }
function gstr(arr){
  const out=[]; let i=0;
  while(i<arr.length){
    const b=arr[i];
    if(b===0x00||b===0xFF){ i++; continue; }
    if(b<0x80){ out.push(b); i++; continue; }
    if(b===0x80){ out.push(0x20AC); i++; continue; }
    if(i+1<arr.length && arr[i+1]>=0x40 && arr[i+1]<=0xFE && arr[i+1]!==0x7F){
      const u=_gbLookup(_gbIdx(b,arr[i+1]));
      if(u>=0){ out.push(u); i+=2; continue; }
    }
    i++;
  }
  return String.fromCodePoint(...out);
}
function gput(buf,off,len,s){
  const out=[];
  for(const ch of String(s||'')){
    const cp=ch.codePointAt(0);
    if(cp<0x80){ out.push(cp); continue; }
    if(cp===0x20AC){ out.push(0x80); continue; }
    const gbIdx=_uniLookup(cp);
    if(gbIdx>=0){ const [hi,lo]=_gbFromIdx(gbIdx); out.push(hi,lo); }
  }
  for(let i=0;i<len;i++) buf[off+i]=i<out.length?out[i]:0xFF;
}
function be4(arr,p){ return ((arr[p]<<24)|(arr[p+1]<<16)|(arr[p+2]<<8)|arr[p+3])>>>0; }
function le4(arr,p){ return ((arr[p+3]<<24)|(arr[p+2]<<16)|(arr[p+1]<<8)|arr[p])>>>0; }
function wr4(arr,p,v){ for(let k=0;k<4;k++)arr[p+k]=(v>>>((3-k)*8))&0xFF; }
function wl4(arr,p,v){ for(let k=0;k<4;k++)arr[p+k]=(v>>>(k*8))&0xFF; }
// 频率以 Hz 输入（内部已换算）。显示为 "MHz.5位小数"（5位 = 10Hz 步进，与固件一致）
function fmtHz(v){ if(!v)return ''; const mhz=Math.floor(v/1000000); const frac=Math.round((v%1000000)/10); return mhz+'.'+String(frac).padStart(5,'0'); }
// 根据频率自动选择 MHz / KHz 单位显示（≥1MHz 用 MHz，否则 KHz）
function fmtFreqUnit(v){
  if(!v)return '';
  const mhz=v/1000000;
  if(mhz>=1){ // MHz，保留 4 位小数（去掉尾零）
    const fixed=mhz.toFixed(4);
    return (fixed.replace(/\.?0+$/,''))+' MHz';
  }
  const khz=v/1000;
  return khz.toFixed(khz>=100?2:3).replace(/\.?0+$/,'')+' KHz';
}
function parseHz(s){ const n=parseInt(String(s||'').replace('.','')); return isNaN(n)?0:n; }
// 解析频率字符串为 Hz。带单位按单位换算；裸数字（如 "438.50000"）按 MHz 解释（与原版 CPS 一致，存储值=Hz/10）。
function parseFreq(s){
  s=String(s||'').trim(); if(!s)return 0;
  const m=s.match(/^(-?[\d.]+)\s*(MHz|MHZ|Mhz|mhz|M|KHz|KHZ|Khz|khz|K|HZ|Hz|hz)?$/);
  if(!m)return parseHz(s);
  let v=parseFloat(m[1]); const u=(m[2]||'').toUpperCase();
  if(u.startsWith('M'))v*=1000000;
  else if(u.startsWith('K'))v*=1000;
  else if(!u)v*=1000000; // 无单位 → 按 MHz（与 fmtHz 导出的 "438.50000" 及原版 UI 一致）
  return Math.round(v);
}
function getCh(A,i){ const o=i*48;
  // 频率 4 字节大端（+6=LSB, +9=MSB），存储值=Hz/10（10Hz 单位）。
  // 原版写入 "438.50000"→Replace(".")→43850000 存入；读取 /100000+"."+%100000 复原。
  // 43850000×10=438,500,000Hz=438.5MHz，故存储值=Hz/10。
  const rx=be4(A,o+6)*10, tx=be4(A,o+10)*10;
  return {valid:A[o+2]===1&&rx>0, mode:A[o],band:A[o+3],rx,tx,
    rxSub:decSub(A[o+5],A[o+4]),txSub:decSub(A[o+15],A[o+14]),
    power:A[o+16],txpri:A[o+17],tot:A[o+18]&0x1F,ctdcs:(A[o+18]>>5)&7,
    scan:(A[o+19]>>7)&1,tail:(A[o+19]>>4)&7,scram:A[o+19]&0xF,
    mute:be4(A,o+20),name:gstr(A.subarray(o+32,o+48))}; }
function setCh(A,i,c){ const o=i*48;
  if(!c.valid||!c.rx){A.fill(0xFF,o,o+48);return;}
  A.fill(0,o,48);
  A[o]=c.mode;A[o+1]=1;A[o+2]=1;A[o+3]=c.band;
  const rs=encSub(c.rxSub);A[o+4]=rs&0xFF;A[o+5]=rs>>8;
  // 频率回写：Hz → 10Hz 单位（÷10），大端
  wr4(A,o+6,Math.round(c.rx/10)); wr4(A,o+10,Math.round(c.tx/10));
  const ts=encSub(c.txSub);A[o+14]=ts&0xFF;A[o+15]=ts>>8;
  A[o+16]=c.power;A[o+17]=c.txpri;
  A[o+18]=(c.tot&0x1F)|((c.ctdcs&7)<<5);
  A[o+19]=((c.scan&1)<<7)|((c.tail&7)<<4)|(c.scram&0xF);
  wr4(A,o+20,(c.mute||0)>>>0);
  gput(A,o+32,16,c.name); }
// ============ 收音机 32B ============
const FMRANGES=['64-108 MHz','2.3-26.1 MHz','520-1710 KHz','153-279 KHz'];
const FMDEM=['FM','AM','LSB','USB','CW'], FMSTEP=['1K','5K','10','50K','100K','500K','1M','9K'];
const FMBW=['0.5 K','1.0 K','1.2 K','2.2 K','3.0 K','4.0 K'];
const FMATT=['AGC'].concat([...Array(38)].map((_,i)=>String(-i))); // 39项: AGC + 0..-37（原版 cboxFMATT）
function getFM(i){ const o=i*32, F=data.FM;
  const f=(F[o+8]<<8)|F[o+7], s=(F[o+6]<<8)|F[o+5];
  // 频率按频段分单位：0=FM(10kHz)、1=SW(kHz,3位小数)、2=MW(kHz)、3=LW(kHz)
  let freq='';
  if(f>0){
    const r=F[o];
    if(r===0)freq=(f/100).toFixed(2);
    else if(r===1)freq=(f/1000).toFixed(3);
    else freq=String(f);
  }
  return {valid:F[o+9]===1,range:F[o],demod:F[o+1],step:F[o+2],bw:F[o+3],att:F[o+4],
    freq,sig:F[o+9]===1?s-32768:0,name:gstr(F.subarray(o+16,o+32))}; }
function setFM(i,c){ const o=i*32, F=data.FM;
  if(!c.valid||!c.freq){F.fill(0xFF,o,o+32);return;}
  F.fill(0,o,32);
  F[o]=c.range;F[o+1]=c.demod;F[o+2]=c.step;F[o+3]=c.bw;F[o+4]=c.att;
  // 按频段反算存储值：0=FM×100、1=SW×1000、2/3=MW/LW 整数 kHz
  let f;
  const r=c.range;
  if(r===0)f=Math.round(parseFloat(c.freq||0)*100);
  else if(r===1)f=Math.round(parseFloat(c.freq||0)*1000);
  else f=Math.round(parseFloat(c.freq||0));
  F[o+7]=f&0xFF;F[o+8]=(f>>8)&0xFF;
  const s=(parseInt(c.sig||0)+32768)&0xFFFF;F[o+5]=s&0xFF;F[o+6]=s>>8;
  F[o+9]=1; gput(F,o+16,16,c.name); }
// ============ 分区 512B×256：[0/1]=成员数 [4-19]名称 [20..419]=200×u16信道号 ============
function getZone(i){ const o=i*512, Z=data.ZONE;
  const chs=[]; for(let j=0;j<200;j++){const v=Z[o+20+j*2]|(Z[o+20+j*2+1]<<8); if(v<1024)chs.push(v);}
  return {name:gstr(Z.subarray(o+4,o+20)),chs}; }
function setZone(i,z){ const o=i*512, Z=data.ZONE;
  Z.fill(0xFF,o,o+512);
  gput(Z,o+4,16,z.name);
  const n=Math.min(z.chs.length,200);
  for(let j=0;j<n;j++){ const v=z.chs[j]; Z[o+20+j*2]=v&0xFF; Z[o+20+j*2+1]=v>>8; }
  Z[o]=n; Z[o+1]=n; }
// ============ DTMF：CFG[256+i*16] 名称14B + [15]长度，i<20 ============
function getDTMF(i){ return gstr(data.CFG.subarray(256+i*16,256+i*16+14)); }
function setDTMF(i,s){ gput(data.CFG,256+i*16,14,s); data.CFG[256+i*16+15]=Math.min(s.length,14); }
// ============ CFG 全局设置字段定义（index→控件） ============
const CFGFIELDS=[
 {i:14,t:'chk',n:'开机画面'},{i:15,t:'chk',n:'开机提示音'},{i:16,t:'chk',n:'开机文字'},{i:17,t:'num',n:'提示信息起始行',max:7},{i:18,t:'num',n:'提示信息起始列',max:127},{i:19,t:'chk',n:'开机密码'},
 {i:20,t:'str',n:'开机密码',len:16},{i:36,t:'str',n:'开机文字',len:32},{i:68,t:'str',n:'电台名称',len:16},
 {i:84,t:'sel',n:'语音提示',o:ONOFF},{i:85,t:'sel',n:'按键音',o:ONOFF},{i:86,t:'sel',n:'键盘锁',o:['解锁','锁定']},
 {i:87,t:'sel',n:'键盘锁定时间',o:L43},{i:88,t:'sel',n:'LED指示灯',o:ONOFF},{i:89,t:'sel',n:'LED时间',o:L43},
 {i:90,t:'sel',n:'发射保护时间',o:L43},{i:91,t:'sel',n:'省电模式',o:['关闭','1:1','1:2','1:3']},{i:92,t:'sel',n:'省电开始',o:L43_SAVE},
 {i:93,t:'sel',n:'菜单时间',o:L43},{i:94,t:'sel',n:'双频守候',o:ONOFF},{i:95,t:'sel',n:'脱网倒频',o:['关闭','脱网','倒频']},
 {i:96,t:'sel',n:'报警类型',o:['本地报警','远程报警','本地+远程']},{i:97,t:'chk',n:'自动关机'},
 {i:98,t:'sec',n:'自动关机时间(秒)'},{i:102,t:'chk',n:'自动唤醒'},{i:103,t:'sec',n:'自动唤醒时间(秒)'},
 {i:107,t:'clk',n:'闹钟1'},{i:110,t:'clk',n:'闹钟2'},{i:113,t:'clk',n:'闹钟3'},{i:116,t:'clk',n:'闹钟4'},
 {i:119,t:'sel',n:'发射优先',o:['编辑','繁忙']},{i:120,t:'sel',n:'主PTT',o:['A 频段','主频段']},
 {i:121,t:'sel',n:'步进频率',o:STEP},{i:122,t:'sel',n:'主范围',o:['A','B']},
 {i:123,t:'sel',n:'A工作模式',o:WORKMODE},{i:124,t:'sel',n:'A显示模式',o:DISPMODE},
 {i:125,t:'zone',n:'A区域'},{i:126,t:'ch',n:'A信道'},{i:128,t:'sel',n:'B工作模式',o:WORKMODE},{i:129,t:'sel',n:'B显示模式',o:DISPMODE},
 {i:130,t:'zone',n:'B区域'},{i:131,t:'ch',n:'B信道'},
 {i:133,t:'lock',n:'频段锁1'},{i:138,t:'lock',n:'频段锁2'},{i:143,t:'lock',n:'频段锁3'},{i:148,t:'lock',n:'频段锁4'},
 {i:153,t:'sel',n:'扫描方向',o:['向上','向下']},{i:154,t:'sel',n:'扫描模式',o:['CO','TO','SE']},
 {i:155,t:'sel',n:'扫描回复',o:['初始信道','当前信道']},{i:156,t:'sel',n:'扫描驻留(s)',o:DWELL},
 {i:158,t:'sel',n:'FS1短按',o:SIDEKEYS},{i:159,t:'sel',n:'FS1长按',o:SIDEKEYS},
 {i:160,t:'sel',n:'FS2短按',o:SIDEKEYS},{i:161,t:'sel',n:'FS2长按',o:SIDEKEYS},
 {i:162,t:'sel',n:'报警键短按',o:SIDEKEYS},{i:163,t:'sel',n:'报警键长按',o:SIDEKEYS},
 {i:157,t:'chk',n:'FS1作为副PTT'},
 {i:174,t:'sel',n:'GPS开关',o:ONOFF},{i:175,t:'sel',n:'GPS波特率',o:GPSBAUD},{i:176,t:'sel',n:'时区',o:UTC},
 {i:181,t:'chk',n:'蓝牙'},{i:182,t:'str',n:'蓝牙名称',len:16},{i:198,t:'str',n:'蓝牙PIN',len:16},
 {i:214,t:'chk',n:'蓝牙PIN'},{i:215,t:'sel',n:'蓝牙模式',o:['音频模式','写频模式']},{i:216,t:'chk',n:'蓝牙MIC'},{i:217,t:'chk',n:'蓝牙喇叭'},
 {i:218,t:'num',n:'蓝牙MIC增益',max:255},{i:219,t:'num',n:'蓝牙喇叭增益',max:255},
 {i:220,t:'num',n:'LCD对比度',max:30},{i:221,t:'u16',n:'单音频率',max:20000},{i:223,t:'num',n:'静噪级别',max:10},
 {i:226,t:'num',n:'发射MIC增益',max:31},{i:227,t:'num',n:'接收喇叭增益',max:63},{i:228,t:'num',n:'接收DAC增益',max:15},{i:229,t:'num',n:'毛刺滤波',max:10},
 {i:230,t:'sel',n:'发射开始音',o:ONOFF},{i:231,t:'sel',n:'发射结束音',o:ROSTER},
 {i:232,t:'sel',n:'VOX',o:ONOFF},{i:233,t:'num',n:'VOX门限',max:255},{i:234,t:'sel',n:'VOX延迟(s)',o:VOXDELAY},
 {i:235,t:'sel',n:'频谱检测范围',o:DETECT},{i:236,t:'sel',n:'中继延时',o:MS21},{i:237,t:'num',n:'背光亮度',max:6},
 {i:238,t:'sel',n:'NOAA',o:ONOFF},{i:239,t:'sel',n:'收音机守候接收',o:ONOFF},{i:240,t:'num1',n:'收音机守候信道',max:128},
 {i:241,t:'sel',n:'发送延时',o:MS21},{i:242,t:'sel',n:'发送时长',o:MS18},{i:243,t:'sel',n:'发送间隔',o:MS18},
 {i:244,t:'sel',n:'发送模式',o:['关闭','发射开始','发射结束','开始及结束']},{i:245,t:'sel',n:'发送选择',o:DTMFSEL},
 {i:246,t:'sel',n:'DTMF显示',o:ONOFF},{i:247,t:'num',n:'DTMF增益',max:127},{i:248,t:'num',n:'解码门限',max:63},
 {i:249,t:'sel',n:'遥控',o:ONOFF},{i:250,t:'sel',n:'校时',o:ONOFF},
 {i:251,t:'sel',n:'字符宽度',o:['6','8']},{i:252,t:'sel',n:'RSSI刷新',o:MS21},{i:254,t:'u16',n:'CW频率',max:20000},
];
// 数字键0-9 (idx164-173)
for(let k=0;k<10;k++) CFGFIELDS.push({i:164+k,t:'sel',n:'数字键'+k,o:SIDEKEYS});
// ============ 设置项说明（CFG 偏移 → 中文解释） ============
const CFG_HELP={
  14:'开机时显示自定义开机画面（在「开机画面」页编辑，4096B 位图）。',
  15:'开机时播放提示音（哔声）。',
  16:'开机时在屏幕显示自定义文字（下方「开机文字」内容）。',
  17:'开机提示文字起始行（0-7，对应 8 行屏幕）。',
  18:'开机提示文字起始列（0-127，对应 128 列）。',
  19:'开机需输入密码（默认 707070）才能使用。',
  20:'开机密码，16 字节（GBK，0xFF 填充）。',
  36:'开机显示的滚动文字，32 字节（GBK）。',
  68:'电台名称/呼号，16 字节（GBK），显示在开机界面。',
  84:'按键/菜单语音播报开关（需语音芯片支持）。',
  85:'按键时是否发出按键音。',
  86:'键盘锁：解锁=可正常操作，锁定=需先解锁。',
  87:'键盘无操作多久后自动上锁（秒）。',
  88:'LED 指示灯（收发/状态灯）开关。',
  89:'LED 指示持续时间。',
  90:'发射保护时间（连续发射超时后自动停止，防止烧功放）。',
  91:'省电模式（待机时周期性休眠射频/CPU 以省电）。',
  92:'省电开始前的等待时间。',
  93:'菜单无操作自动退出时间。',
  94:'双频守候（A/B 双频段同时监听，哪路有信号听哪路）。',
  95:'脱网倒频：脱网=脱离中继直通，倒频=收发频率互换。',
  96:'紧急报警方式：本地报警=本机鸣响，远程报警=发送报警信号。',
  97:'自动关机开关。',
  98:'自动关机倒计时（秒）。',
  102:'自动唤醒开关（配合闹钟使用）。',
  103:'自动唤醒时间（秒，相对闹钟时刻）。',
  107:'闹钟 1（开/时/分）。',
  110:'闹钟 2（开/时/分）。',
  113:'闹钟 3（开/时/分）。',
  116:'闹钟 4（开/时/分）。',
  119:'发射优先：编辑=允许编辑时发射，繁忙=信道忙时禁发。',
  120:'主 PTT 键作用于 A 频段还是主频段。',
  121:'频率步进（VFO 模式下每步的频率间隔）。',
  122:'主频率范围选择 A/B。',
  123:'A 频段工作模式（信道/VFO）。',
  124:'A 频段显示模式（频率/信道号）。',
  125:'A 频段当前所在分区（1-256）。',
  126:'A 频段当前信道（1-1024）。',
  128:'B 频段工作模式。',
  129:'B 频段显示模式。',
  130:'B 频段当前所在分区。',
  131:'B 频段当前信道。',
  133:'频段锁 1（锁定禁止发射的频率范围，10kHz 单位）。',
  138:'频段锁 2。',
  143:'频段锁 3。',
  148:'频段锁 4。',
  153:'扫描方向：向上/向下。',
  154:'扫描模式：CO=载波，TO=时间，SE=搜索。',
  155:'扫描回复：扫描停止后回到初始信道还是当前信道。',
  156:'扫描到信号后的驻留时间（秒）。',
  157:'将 FS1 侧键作为副 PTT（第二发射键）使用。',
  158:'侧键 FS1 短按功能。',
  159:'侧键 FS1 长按功能。',
  160:'侧键 FS2 短按功能。',
  161:'侧键 FS2 长按功能。',
  162:'报警键短按功能。',
  163:'报警键长按功能。',
  174:'GPS 模块开关（选配，需外接 GPS）。',
  175:'GPS 模块串口波特率（默认 9600，ATGM336H）。',
  176:'UTC 时区偏移（GPS 授时用）。',
  181:'蓝牙开关（选配，需蓝牙 SoC）。',
  182:'蓝牙广播名称，16 字节（GBK）。',
  198:'蓝牙配对码/PIN，16 字节。',
  214:'是否启用蓝牙配对码。',
  215:'蓝牙模式：音频模式 / 写频模式。',
  216:'蓝牙连接时是否使用本机麦克风。',
  217:'蓝牙连接时是否使用本机喇叭。',
  218:'蓝牙 MIC 增益（0-255）。',
  219:'蓝牙喇叭增益（0-255）。',
  220:'LCD 对比度（0-30）。',
  221:'单音频率（发送单音功能用的音频频率，0-20000）。',
  223:'静噪级别（0-10，越大越不敏感）。',
  226:'发射 MIC 增益（0-31）。',
  227:'接收喇叭增益（0-63）。',
  228:'接收 DAC 增益（0-15）。',
  229:'毛刺滤波参数（0-10）。',
  230:'发射开始时是否发提示音。',
  231:'发射结束时是否发结束音（ROSTER 列表）。',
  232:'VOX 声控发射开关。',
  233:'VOX 触发门限（灵敏度）。',
  234:'VOX 停止说话后的延迟（秒）。',
  235:'频谱检测范围。',
  236:'中继延时（用于中继台应答等待）。',
  237:'背光亮度（0-6）。',
  238:'NOAA 天气广播开关（北美天气频道）。',
  239:'收音机守候接收：在守候频率时自动接收指定 FM 广播频道。',
  240:'收音机守候信道（1-128，存 0-127）。',
  241:'发送延时。',
  242:'发送时长（DTMF/单音发送时长）。',
  243:'发送间隔。',
  244:'发送模式（关闭/发射开始/发射结束/开始及结束）。',
  245:'发送内容选择（DTMF 码）。',
  246:'DTMF 显示开关。',
  247:'DTMF 发送增益（0-127）。',
  248:'DTMF 解码门限（0-63）。',
  249:'遥控功能开关（DTMF 遥控）。',
  250:'校时功能开关。',
  251:'字符宽度（6 或 8 像素）。',
  252:'RSSI 刷新间隔。',
  254:'CW 频率（等幅报频点，0-20000）。',
};
for(let k=0;k<10;k++) CFG_HELP[164+k]='数字键 '+k+' 的自定义功能（可映射到侧键/快捷功能）。';
// ============ UI 构建 ============
let selCh=0;
function buildAll(){ buildCh(); buildVFO(); buildFM(); buildZone(); buildDTMF(); buildCFG(); buildPic(); dumpHex(); }
// ============ 本地临时存储（localStorage 持久化，刷新/关闭后不丢失） ============
const LS_KEY='uv88_cps_data_v2';
function saveLocal(){
  try{
    const o={t:Date.now(),CFG:b64(data.CFG),ALL:b64(data.ALL),ZONE:b64(data.ZONE),FM:b64(data.FM),PIC:b64(bufPic)};
    localStorage.setItem(LS_KEY,JSON.stringify(o));
  }catch(e){log('本地保存失败: '+e.message,'#f66');}
}
function loadLocal(){
  try{
    const s=localStorage.getItem(LS_KEY); if(!s)return false;
    const o=JSON.parse(s);
    if(!o||!o.CFG||!o.ALL)return false;
    un64(data.CFG,o.CFG); un64(data.ALL,o.ALL);
    if(o.ZONE)un64(data.ZONE,o.ZONE); if(o.FM)un64(data.FM,o.FM);
    if(o.PIC)un64(bufPic,o.PIC);
    return true;
  }catch(e){log('本地读取失败: '+e.message,'#f66');return false;}
}
function clearLocal(){
  try{ localStorage.removeItem(LS_KEY); log('本地缓存已清除'); }catch(e){}
}
function b64(b){let s='';const chunk=0x8000;for(let i=0;i<b.length;i+=chunk)s+=String.fromCharCode.apply(null,b.subarray(i,i+chunk));return btoa(s);}
function un64(dst,s){const bin=atob(s);for(let i=0;i<bin.length;i++)dst[i]=bin.charCodeAt(i);}
function buildCh(){
  const t=$('chtable');
  let h=`<tr><th>#</th><th>${tr('有效')}</th><th>${tr('模式')}</th><th>${tr('接收频率')}</th><th>${tr('RX亚音')}</th><th>${tr('发射频率')}</th><th>${tr('TX亚音')}</th><th>${tr('带宽')}</th><th>${tr('功率')}</th><th>${tr('禁发')}</th><th>${tr('TOT')}</th><th>${tr('CT/DCS')}</th><th>${tr('扫描')}</th><th>${tr('尾音')}</th><th>${tr('加密')}</th><th>${tr('静音码')}</th><th>${tr('名称')}</th></tr>`;
  for(let i=0;i<1024;i++){
    const c=getCh(data.ALL,i);
    if(!c.valid)continue; // 只展示有效信道
    h+=`<tr data-ch="${i}" class="${i===selCh?'sel':''}"><td>${i+1}</td>
    <td><input type="checkbox" data-f="valid" ${c.valid?'checked':''}></td>
    <td><select data-f="mode">${MODES.map((m,j)=>`<option value="${j}" ${c.mode===j?'selected':''}>${tr(m)}</option>`).join('')}</select></td>
    <td><input value="${c.valid?fmtFreqUnit(c.rx):''}" data-f="rx" size="12" title="MHz/KHz"></td>
    <td>${subSelectHtml('rxSub',c.rxSub)}</td>
    <td><input value="${c.valid?fmtFreqUnit(c.tx):''}" data-f="tx" size="12" title="MHz/KHz"></td>
    <td>${subSelectHtml('txSub',c.txSub)}</td>
    <td><select data-f="band">${BANDS.map((m,j)=>`<option value="${j}" ${c.band===j?'selected':''}>${tr(m)}</option>`).join('')}</select></td>
    <td><select data-f="power">${POWERS.map((m,j)=>`<option value="${j}" ${c.power===j?'selected':''}>${tr(m)}</option>`).join('')}</select></td>
    <td><select data-f="txpri">${TXPRI.map((m,j)=>`<option value="${j}" ${c.txpri===j?'selected':''}>${tr(m)}</option>`).join('')}</select></td>
    <td><select data-f="tot">${L41.map((m,j)=>`<option value="${j}" ${c.tot===j?'selected':''}>${m}</option>`).join('')}</select></td>
    <td><select data-f="ctdcs">${CTDCS.map((m,j)=>`<option value="${j}" ${c.ctdcs===j?'selected':''}>${tr(m)}</option>`).join('')}</select></td>
    <td><select data-f="scan"><option value="0" ${!c.scan?'selected':''}>${tr('添加')}</option><option value="1" ${c.scan?'selected':''}>${tr('移除')}</option></select></td>
    <td><select data-f="tail">${TAIL.map((m,j)=>`<option value="${j}" ${c.tail===j?'selected':''}>${tr(m)}</option>`).join('')}</select></td>
    <td><select data-f="scram">${SCRAM.map((m,j)=>`<option value="${j}" ${c.scram===j?'selected':''}>${tr(m)}</option>`).join('')}</select></td>
    <td><input value="${c.mute?c.mute.toString(16).padStart(8,'0').toUpperCase():''}" data-f="mute" size="9" title="静音码（8位十六进制）"></td>
    <td><input value="${c.name}" data-f="name" size="8"></td></tr>`;
  }
  t.innerHTML=h;
  t.querySelectorAll('tr[data-ch]').forEach(tr=>tr.addEventListener('click',e=>{ if(e.target.tagName==='TD'){selCh=+tr.dataset.ch;t.querySelectorAll('tr').forEach(r=>r.classList.remove('sel'));tr.classList.add('sel');} }));
}
function buildVFO(){
  const box=$('vfobox'); let h='';
  for(let v=0;v<2;v++){
    const tmp=new Uint8Array(48);
    tmp.set(data.CFG.subarray(1024+v*48,1024+v*48+48));
    const cc=getCh(tmp,0);
    h+=`<h3>VFO ${v?'B':'A'}</h3>
    <div class="frow"><label>${tr('有效')}</label><input type="checkbox" id="vfo${v}valid" ${cc.valid?'checked':''}></div>
    <div class="frow"><label>${tr('模式')}</label><select id="vfo${v}mode">${MODES.map((m,j)=>`<option value="${j}" ${cc.mode===j?'selected':''}>${tr(m)}</option>`).join('')}</select>
    <label>${tr('接收频率')}</label><input id="vfo${v}rx" value="${cc.valid?fmtHz(cc.rx):''}" size="10">
    <label>${tr('RX亚音')}</label>${subSelectHtml('vfo'+v+'rxSub',cc.rxSub)}</div>
    <div class="frow"><label>${tr('发射频率')}</label><input id="vfo${v}tx" value="${cc.valid?fmtHz(cc.tx):''}" size="10">
    <label>${tr('TX亚音')}</label>${subSelectHtml('vfo'+v+'txSub',cc.txSub)}
    <label>${tr('带宽')}</label><select id="vfo${v}band">${BANDS.map((m,j)=>`<option value="${j}" ${cc.band===j?'selected':''}>${tr(m)}</option>`).join('')}</select>
    <label>${tr('功率')}</label><select id="vfo${v}power">${POWERS.map((m,j)=>`<option value="${j}" ${cc.power===j?'selected':''}>${tr(m)}</option>`).join('')}</select></div>`;
  }
  box.innerHTML=h;
}
let selFM=0;
function buildFM(){
  const t=$('fmtable');
  let h=`<tr><th>#</th><th>${tr('有效')}</th><th>${tr('频段')}</th><th>${tr('解调')}</th><th>${tr('频率')}</th><th>${tr('步进')}</th><th>${tr('带宽')}</th><th>${tr('衰减')}</th><th>${tr('BFO')}</th><th>${tr('名称')}</th></tr>`;
  for(let i=0;i<128;i++){
    const c=getFM(i);
    if(!c.valid)continue; // 只展示有效收音机频道
    h+=`<tr data-fm="${i}" class="${i===selFM?'sel':''}"><td>${i+1}</td><td><input type="checkbox" data-f="valid" ${c.valid?'checked':''}></td>
    <td><select data-f="range">${FMRANGES.map((m,j)=>`<option value="${j}" ${c.range===j?'selected':''}>${m}</option>`).join('')}</select></td>
    <td><select data-f="demod">${FMDEM.map((m,j)=>`<option value="${j}" ${c.demod===j?'selected':''}>${m}</option>`).join('')}</select></td>
    <td><input value="${c.freq}" data-f="freq" size="9"></td>
    <td><select data-f="step">${FMSTEP.map((m,j)=>`<option value="${j}" ${c.step===j?'selected':''}>${m}</option>`).join('')}</select></td>
    <td><select data-f="bw">${FMBW.map((m,j)=>`<option value="${j}" ${c.bw===j?'selected':''}>${m}</option>`).join('')}</select></td>
    <td><select data-f="att">${FMATT.map((m,j)=>`<option value="${j}" ${c.att===j?'selected':''}>${m}</option>`).join('')}</select></td>
    <td><input value="${c.sig}" data-f="sig" size="4"></td>
    <td><input value="${c.name}" data-f="name" size="10"></td></tr>`;
  }
  t.innerHTML=h;
  t.querySelectorAll('tr[data-fm]').forEach(tr=>tr.addEventListener('click',e=>{ if(e.target.tagName==='TD'){selFM=+tr.dataset.fm;t.querySelectorAll('tr').forEach(r=>r.classList.remove('sel'));tr.classList.add('sel');} }));
}
// ============ 收音机频道 新增/复制/删除/CSV ============
function addFM(){
  let idx=-1; for(let i=0;i<128;i++){ if(!getFM(i).valid){idx=i;break;} }
  if(idx<0){log('收音机频道已满 128 个','#f66');return;}
  setFM(idx,{valid:true,range:0,demod:0,step:2,bw:3,att:0,freq:'88.000',sig:'0',name:''});
  selFM=idx; buildFM(); log(`已新增收音机频道 ${idx+1}（默认 FM 88.000 MHz）`); saveLocal();
}
function copyFM(){
  const src=getFM(selFM);
  if(!src.valid){log('请先选中一个收音机频道','#f66');return;}
  let idx=-1; for(let i=0;i<128;i++){ if(!getFM(i).valid){idx=i;break;} }
  if(idx<0){log('收音机频道已满 128 个','#f66');return;}
  setFM(idx,{...src}); selFM=idx; buildFM(); log(`已复制到收音机频道 ${idx+1}`); saveLocal();
}
function delFM(){
  const src=getFM(selFM);
  if(!src.valid){log('请先选中一个收音机频道','#f66');return;}
  if(!confirm(`确定删除收音机频道 ${selFM+1}（${src.name||src.freq}）？`))return;
  data.FM.fill(0xFF,selFM*32,selFM*32+32);
  buildFM(); log(`已删除收音机频道 ${selFM+1}`); saveLocal();
}
function exportFMCSV(){
  saveAll(); saveLocal();
  const rows=['频道号,有效,频段,解调,频率,步进,带宽,衰减,BFO,名称'];
  for(let i=0;i<128;i++){
    const c=getFM(i); if(!c.valid)continue;
    rows.push([i+1,'是',FMRANGES[c.range],FMDEM[c.demod],c.freq,FMSTEP[c.step],FMBW[c.bw],FMATT[c.att],c.sig,c.name].map(csvEscape).join(','));
  }
  const a=document.createElement('a'); a.href=URL.createObjectURL(new Blob(['\uFEFF'+rows.join('\r\n')],{type:'text/csv;charset=utf-8'}));
  a.download='uv88_fm_'+new Date().toISOString().slice(0,10)+'.csv'; a.click();
  log(`已导出 ${rows.length-1} 个收音机频道到 CSV`);
}
$('fmcsvfile').addEventListener('change',async e=>{
  const f=e.target.files[0]; if(!f)return;
  try{
    const rows=parseCSV(await f.text());
    if(rows.length<2){log('CSV 无数据行','#f66');e.target.value='';return;}
    let hdr=0;
    for(let r=0;r<Math.min(5,rows.length);r++) if(rows[r].some(c=>/频率|频段|名称/.test(c))){hdr=r;break;}
    const col={ch:-1,range:-1,demod:-1,freq:-1,step:-1,bw:-1,att:-1,sig:-1,name:-1};
    rows[hdr].forEach((h,i)=>{const t=h.replace(/\s/g,'');
      if(t.includes('频道')||t==='#'||t==='ID')col.ch=i;
      else if(t.includes('频段')||t.includes('波段'))col.range=i;
      else if(t.includes('解调')||t.includes('模式'))col.demod=i;
      else if(t.includes('频率'))col.freq=i;
      else if(t.includes('步进'))col.step=i;
      else if(t.includes('带宽'))col.bw=i;
      else if(t.includes('衰减'))col.att=i;
      else if(t.includes('BFO')||t.includes('拍频')||t.includes('信号'))col.sig=i;
      else if(t.includes('名称'))col.name=i;
    });
    let n=0;
    for(let r=hdr+1;r<rows.length;r++){
      const row=rows[r]; if(!row.length)continue;
      let idx=col.ch>=0?parseInt(row[col.ch])-1:-1;
      if(idx<0||idx>=128){ for(let i=0;i<128;i++){if(!getFM(i).valid){idx=i;break;}} }
      if(idx<0||idx>=128)continue;
      const c={valid:true,range:0,demod:0,step:2,bw:3,att:0,freq:'',sig:'0',name:''};
      if(col.range>=0)c.range=FMRANGES.indexOf(row[col.range])>=0?FMRANGES.indexOf(row[col.range]):(+row[col.range]||0);
      if(col.demod>=0)c.demod=FMDEM.indexOf(row[col.demod])>=0?FMDEM.indexOf(row[col.demod]):(+row[col.demod]||0);
      if(col.freq>=0)c.freq=row[col.freq];
      if(col.step>=0)c.step=FMSTEP.indexOf(row[col.step])>=0?FMSTEP.indexOf(row[col.step]):(+row[col.step]||0);
      if(col.bw>=0)c.bw=FMBW.indexOf(row[col.bw])>=0?FMBW.indexOf(row[col.bw]):(+row[col.bw]||0);
      if(col.att>=0)c.att=FMATT.indexOf(row[col.att])>=0?FMATT.indexOf(row[col.att]):(+row[col.att]||0);
      if(col.sig>=0)c.sig=row[col.sig];
      if(col.name>=0)c.name=row[col.name]||'';
      setFM(idx,c); n++;
    }
    buildFM(); saveLocal(); log(`收音机 CSV 导入成功：${n} 个`);
  }catch(err){log('收音机 CSV 导入失败: '+err.message,'#f66');}
  e.target.value='';
});
// 当前正在编辑的分区索引
let curZone=0;
function buildZone(){
  const box=$('zonebox');
  // 信道选项：1024 个，显示 "信道号 名称"（只生成一次，供所有分区复用）
  let chanOpts='';
  for(let c=0;c<1024;c++){
    const ch=getCh(data.ALL,c);
    const label=ch.valid&&ch.name?`${c+1}·${ch.name}`:`${c+1}·${ch.valid?fmtHz(ch.rx):tr('(空)')}`;
    chanOpts+=`<option value="${c}">${label}</option>`;
  }
  // 分区下拉选择框（只显示一个分区的编辑界面，避免 256×1024 个 option 卡死）
  let zsel='<select id="zonesel" style="min-width:180px">';
  for(let i=0;i<256;i++){
    const z=getZone(i);
    zsel+=`<option value="${i}" ${i===curZone?'selected':''}>${i+1}·${z.name||tr('(未命名)')}（${z.chs.length}${tr('成员')}）</option>`;
  }
  zsel+='</select>';
  box.innerHTML=`<div class="bar">${zsel}
    <button id="zprev">← ${tr('上一个')}</button>
    <button id="znext">${tr('下一个')} →</button>
    <button id="zcopy">${tr('从当前复制到全部')}</button>
  </div><div id="zoneedit"></div>`;
  $('zonesel').addEventListener('change',()=>{ curZone=+$('zonesel').value; renderZone(); });
  $('zprev').onclick=()=>{ curZone=(curZone+255)%256; $('zonesel').value=curZone; renderZone(); };
  $('znext').onclick=()=>{ curZone=(curZone+1)%256; $('zonesel').value=curZone; renderZone(); };
  $('zcopy').onclick=()=>{ if(!confirm(tr('把当前分区的名称和成员复制到全部 256 个分区？')))return; saveZone(curZone); const z=getZone(curZone); for(let i=0;i<256;i++)if(i!==curZone)setZone(i,{name:z.name,chs:[...z.chs]}); buildZone(); log(tr('已复制到全部 256 个分区')); };
  renderZone();
}
// 渲染单个分区的编辑界面（成员列表 + 可添加/删除）
function renderZone(){
  const box=$('zoneedit');
  const z=getZone(curZone);
  const sel=new Set(z.chs);
  let chk='';
  for(let c=0;c<1024;c++){
    const ch=getCh(data.ALL,c);
    if(!ch.valid)continue; // 只展示有效信道
    const label=ch.name?`${c+1}·${ch.name}`:`${c+1}·${fmtHz(ch.rx)}`;
    chk+=`<label class="zch" title="${label}"><input type="checkbox" value="${c}" ${sel.has(c)?'checked':''}>${label}</label>`;
  }
  box.innerHTML=`<div class="small" style="margin-bottom:8px">${tr('分区')} <b>${curZone+1}</b> ${tr('成员')}：<b id="zcount">${z.chs.length}</b>/200
    （${tr('下方勾选要加入的信道，最多 200')}）</div>
    <div style="margin-bottom:8px"><input id="zn" value="${z.name}" size="20" placeholder="${tr('分区名称')}"> <button id="zsave" class="primary">${tr('保存本分区')}</button></div>
    <div id="zchbox" style="max-height:420px;overflow:auto;border:1px solid var(--border);border-radius:8px;padding:8px">${chk}</div>`;
  $('zchbox').addEventListener('change',()=>{
    const n=$('zchbox').querySelectorAll('input:checked').length;
    $('zcount').textContent=n;
    if(n>200)$('zcount').style.color='#e55';else $('zcount').style.color='';
  });
  $('zsave').onclick=()=>{ saveZone(curZone); buildZone(); log(`${tr('分区')} ${curZone+1} ${tr('已保存')}`); };
}
// 把当前编辑界面的分区写回缓冲
function saveZone(i){
  const chs=Array.from($('zchbox').querySelectorAll('input:checked')).map(x=>+x.value).slice(0,200);
  setZone(i,{name:$('zn').value,chs});
}
function buildDTMF(){
  const box=$('dtmfbox'); let h=`<table><tr><th>#</th><th>${tr('DTMF码（≤14字符 0-9ABCD*#）')}</th></tr>`;
  const names=[...Array(16)].map((_,i)=>'DTMF-'+String(i+1).padStart(2,'0')).concat([tr('遥晕码'),tr('遥毙码'),tr('唤醒码'),tr('监听码')]);
  for(let i=0;i<20;i++){
    h+=`<tr><td>${names[i]}</td><td><input id="dt${i}" value="${i<16?getDTMF(i):''}" size="20" ${i>=16?'disabled':''}></td></tr>`;
  }
  box.innerHTML=h+`</table><div class="small">${tr('16-19 为固定功能项，不可编辑。')}</div>`;
}
function fieldHTML(f){
  const C=data.CFG, v=C[f.i];
  const id=`cf${f.i}`;
  const label=`<label>${tr(f.n)}</label>`;
  const help=CFG_HELP[f.i]||'';
  const desc=help?`<span class="fhelp">${trHelp(help)}</span>`:'';
  if(f.t==='chk') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<input type="checkbox" id="${id}" ${v?'checked':''}>${desc}</div>`;
  if(f.t==='str'||f.t==='txt') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<input id="${id}" value="${gstr(C.subarray(f.i,f.i+f.len))}" size="${Math.min(f.len,24)}">${desc}</div>`;
  if(f.t==='sel') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<select id="${id}">${f.o.map((m,j)=>`<option value="${j}" ${v===j?'selected':''}>${tr(m)}</option>`).join('')}</select>${desc}</div>`;
  if(f.t==='num'||f.t==='num1') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<input type="number" id="${id}" value="${f.t==='num1'?(v+1):v}" min="${f.t==='num1'?1:0}" max="${f.max||255}" style="width:80px">${desc}</div>`;
  if(f.t==='u16') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<input type="number" id="${id}" value="${(C[f.i+1]<<8)|C[f.i]}" min="0" max="${f.max||65535}" style="width:90px">${desc}</div>`;
  if(f.t==='sec') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<input type="number" id="${id}" value="${le4(C,f.i)}" min="0" max="86399" style="width:72px"><span class="unit">${tr('秒')}</span>${desc}</div>`;
  if(f.t==='clk'){ const on=C[f.i],h_=C[f.i+1],m=C[f.i+2];
    return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<select id="${id}on">${ONOFF.map((x,j)=>`<option value="${j}" ${on===j?'selected':''}>${tr(x)}</option>`).join('')}</select>
    <input type="number" id="${id}h" value="${h_}" min="0" max="23" style="width:52px"><span class="unit">${tr('时')}</span>
    <input type="number" id="${id}m" value="${m}" min="0" max="59" style="width:52px"><span class="unit">${tr('分')}</span>${desc}</div>`; }
  if(f.t==='zone') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<input type="number" id="${id}" value="${v+1}" min="1" max="256" style="width:70px">${desc}</div>`;
  if(f.t==='ch') return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}<input type="number" id="${id}" value="${((C[f.i+1]<<8)|C[f.i])+1}" min="1" max="1024" style="width:70px">${desc}</div>`;
  if(f.t==='lock'){ const v0=C[f.i], a=(C[f.i+2]<<8)|C[f.i+1], b=(C[f.i+4]<<8)|C[f.i+3];
    return `<div class="frow" data-fname="${f.n}" data-fidx="${f.i}">${label}
    <select id="${id}on">${LOCKMODE.map((x,j)=>`<option value="${j}" ${v0===j?'selected':''}>${tr(x)}</option>`).join('')}</select>
    <input type="number" id="${id}a" value="${a}" min="18" max="1000" style="width:60px"><span class="unit">MHz</span>
    <input type="number" id="${id}b" value="${b}" min="18" max="1000" style="width:60px"><span class="unit">MHz</span>${desc}</div>`; }
  return '';
}
function buildCFG(){
  const basic=[14,15,16,17,18,19,20,36,68,84,85,86,87,88,89,90,91,92,93,94,95,96,97,98,102,103,107,110,113,116,119,120,121,122,123,124,125,126,128,129,130,131,133,138,143,148,153,154,155,156];
  const keys=[158,159,160,161,162,163,164,165,166,167,168,169,170,171,172,173,174,175,176,181,182,198,214,215,216,217,218,219];
  const audio=[220,221,223,226,227,228,229,230,231,232,233,234,235,236,237,238,239,240,241,242,243,244,245,246,247,248,249,250,251,252,254];
  const byIdx=Object.fromEntries(CFGFIELDS.map(f=>[f.i,f]));
  const render=idxs=>idxs.map(i=>fieldHTML(byIdx[i])).join('');
  const grp=(t,d)=>`<h3>${tr(t)}<span class="h3desc">${tr(d)}</span></h3>`;
  $('cfgbox1').innerHTML=grp('开机','开机画面/提示音/文字、开机密码')
    +render(basic.slice(0,9))+grp('提示/省电','语音提示、按键音、键盘锁、LED、省电、报警、自动关机')
    +render(basic.slice(9,25))+grp('闹钟','4 组闹钟（开关/时/分）')
    +render(basic.slice(25,29))+grp('频率/区域','发射优先、PTT、步进、A/B 工作/显示模式与信道')
    +render(basic.slice(29,41))+grp('频段锁','4 组可锁定频段（收发频率范围限制）')
    +render(basic.slice(41,45))+grp('扫描','方向/模式/回复/驻留')
    +render(basic.slice(45));
  $('cfgbox2').innerHTML=grp('功能键','FS1/FS2/报警键 短按与长按功能定义、FS1作为副PTT')
    +render([158,159,160,161,162,163,157])+grp('数字键','数字键 0-9 功能定义')
    +render([164,165,166,167,168,169,170,171,172,173])+grp('GPS（选配）','GPS 开关、波特率、时区')
    +render([174,175,176])+grp('蓝牙（选配）','开关、名称、PIN、模式、MIC/喇叭与增益')
    +render([181,182,198,214,215,216,217,218,219]);
  $('cfgbox3').innerHTML=grp('显示/音频','对比度、静噪、MIC/喇叭/DAC 增益、背光')
    +render(audio.slice(0,10))+grp('VOX/收音','声控发射、频谱检测、中继延时、收音机守候')
    +render(audio.slice(10,19))+grp('DTMF/发送','发送延时/时长/间隔/模式、DTMF 显示与增益、遥控/校时')
    +render(audio.slice(19));
  applyCfgFilter();
}
// ============ 设置项搜索 ============
function applyCfgFilter(){
  const q=($('cfgsearch').value||'').trim().toLowerCase();
  let hit=0, total=0;
  ['cfgbox1','cfgbox2','cfgbox3'].forEach(bid=>{
    const box=$(bid);
    box.querySelectorAll('.frow').forEach(row=>{
      total++;
      const name=(row.dataset.fname||'').toLowerCase();
      const idx=+row.dataset.fidx;
      const help=(CFG_HELP[idx]||'').toLowerCase();
      const match=!q||name.includes(q)||help.includes(q)||String(idx).includes(q);
      row.style.display=match?'':'none';
      if(match)hit++;
    });
    // 隐藏空分组标题
    box.querySelectorAll('h3').forEach(h3=>{
      let nxt=h3.nextElementSibling, any=false;
      while(nxt&&nxt.tagName!=='H3'){ if(nxt.style.display!=='none')any=true; nxt=nxt.nextElementSibling; }
      h3.style.display=any?'':'none';
    });
  });
  $('cfgcount').textContent=q?`匹配 ${hit}/${total}`:`共 ${total} 项`;
}
// ============ 开机画面：128×64 单色，8页×128列，位序特殊（逆向自 imageToByte） ============
// 原版: num=1023-(i*128+(127-j))，每列8bit LSB先移。等效：字节 k 对应页 i=15-k/128? 直接重实现：
// bufPic[1023-(page*128+(127-x))] 逐 y 填 8 行。实现为: for page 0..7, x 0..127, y 0..7:
//   idx=1023-(page*128+(127-x)); bufPic[idx] = ((bufPic[idx]>>1)) | (dark?0x80:0) —— 每 y 迭代一次
function buildPic(){ drawPic(); }
function drawPic(){
  const can=$('piccan'), ctx=can.getContext('2d');
  ctx.fillStyle='#000'; ctx.fillRect(0,0,256,128);
  ctx.fillStyle='#4f4';
  for(let page=0;page<8;page++) for(let x=0;x<128;x++){
    let b=bufPic[1023-(page*128+(127-x))];
    for(let y=0;y<8;y++) if(b&(1<<y)) ctx.fillRect(x*2,(page*8+y)*2,2,2);
  }
}
$('picfile').addEventListener('change',async e=>{
  const f=e.target.files[0]; if(!f)return;
  const img=new Image(); img.src=URL.createObjectURL(f);
  await img.decode();
  const c=document.createElement('canvas'); c.width=128; c.height=64;
  const cx=c.getContext('2d'); cx.fillStyle='#000'; cx.fillRect(0,0,128,64);
  const s=Math.min(128/img.width,64/img.height);
  cx.drawImage(img,(128-img.width*s)/2,(64-img.height*s)/2,img.width*s,img.height*s);
  const px=cx.getImageData(0,0,128,64).data;
  bufPic.fill(0);
  for(let page=0;page<8;page++) for(let x=0;x<128;x++) for(let y=0;y<8;y++){
    const p=((page*8+y)*128+x)*4, dark=!(px[p]>128&&px[p+1]>128&&px[p+2]>128);
    const idx=1023-(page*128+(127-x));
    bufPic[idx]>>>=1; bufPic[idx]|=dark?0x80:0;
  }
  bufPic.fill(0,1024,4096);
  drawPic(); log('开机画面已加载（128×64 单色化）');
  e.target.value='';
});
// ============ 保存 UI → 缓冲 ============
function saveAll(){
  // 信道
  $('chtable').querySelectorAll('tr[data-ch]').forEach(tr=>{
    const i=+tr.dataset.ch, g=f=>tr.querySelector(`[data-f="${f}"]`);
    setCh(data.ALL,i,{valid:g('valid').checked,mode:+g('mode').value,band:+g('band').value,
      rx:parseFreq(g('rx').value),tx:parseFreq(g('tx').value),rxSub:g('rxSub').value,txSub:g('txSub').value,
      power:+g('power').value,txpri:+g('txpri').value,tot:+g('tot').value,ctdcs:+g('ctdcs').value,
      scan:+g('scan').value,tail:+g('tail').value,scram:+g('scram').value,
      mute:parseInt(g('mute').value.replace(/[^0-9A-Fa-f]/g,'')||'0',16),name:g('name').value});
  });
  // VFO
  for(let v=0;v<2;v++){
    const g=i=>$(`vfo${v}${i}`);
    const base=1024+v*48;
    const c={valid:g('valid').checked,mode:+g('mode').value,band:+g('band').value,
      rx:parseFreq(g('rx').value),tx:parseFreq(g('tx').value),rxSub:g('rxSub').value,txSub:g('txSub').value,
      power:+g('power').value,txpri:0,tot:0,ctdcs:0,scan:0,tail:0,scram:0,mute:0,name:''};
    if(!c.valid||!c.rx){ data.CFG.fill(0xFF,base,base+48); }
    else { const tmp=new Uint8Array(48); setCh(tmp,0,c); data.CFG.set(tmp,base); }
  }
  // 收音机
  $('fmtable').querySelectorAll('tr[data-fm]').forEach(tr=>{
    const i=+tr.dataset.fm, g=f=>tr.querySelector(`[data-f="${f}"]`);
    setFM(i,{valid:g('valid').checked,range:+g('range').value,demod:+g('demod').value,
      freq:g('freq').value,step:+g('step').value,bw:+g('bw').value,att:+g('att').value,
      sig:g('sig').value,name:g('name').value});
  });
  // 分区（只回写当前正在编辑的分区；其他分区已在保存时写回）
  if(document.getElementById('zn')&&document.getElementById('zchbox')) saveZone(curZone);
  // DTMF
  for(let i=0;i<16;i++) setDTMF(i,$('dt'+i).value.replace(/[^0-9ABCD*#]/g,'').slice(0,14));
  // CFG 全局
  data.CFG[12]=0xCD; data.CFG[13]=0xAB;
  for(const f of CFGFIELDS){
    const id=`cf${f.i}`;
    if(f.t==='chk') data.CFG[f.i]=$(id).checked?1:0;
    else if(f.t==='str') gput(data.CFG,f.i,f.len,$(id).value);
    else if(f.t==='sel') data.CFG[f.i]=+$(id).value&0xFF;
    else if(f.t==='num') data.CFG[f.i]=Math.max(0,Math.min(f.max||255,parseInt($(id).value)||0));
    else if(f.t==='num1') data.CFG[f.i]=Math.max(0,Math.min(f.max||255,(parseInt($(id).value)||1)-1));
    else if(f.t==='u16'){ const v=Math.max(0,Math.min(f.max||65535,parseInt($(id).value)||0)); data.CFG[f.i]=v&0xFF; data.CFG[f.i+1]=(v>>8)&0xFF; }
    else if(f.t==='sec'){ const v=parseInt($(id).value)||0; wl4(data.CFG,f.i,Math.max(0,Math.min(86399,v))); }
    else if(f.t==='clk'){ data.CFG[f.i]=+$(id+'on').value; data.CFG[f.i+1]=Math.min(23,parseInt($(id+'h').value)||0); data.CFG[f.i+2]=Math.min(59,parseInt($(id+'m').value)||0); }
    else if(f.t==='zone') data.CFG[f.i]=Math.max(0,Math.min(255,(parseInt($(id).value)||1)-1));
    else if(f.t==='ch'){ const v=Math.max(1,Math.min(1024,(parseInt($(id).value)||1)-1)); data.CFG[f.i]=v&0xFF; data.CFG[f.i+1]=(v>>8)&0xFF; }
    else if(f.t==='rng'){ const a=parseInt($(id+'a').value)||0, b=parseInt($(id+'b').value)||0;
      data.CFG[f.i]=a&0xFF;data.CFG[f.i+1]=(a>>8)&0xFF;data.CFG[f.i+2]=b&0xFF;data.CFG[f.i+3]=(b>>8)&0xFF; }
    else if(f.t==='lock'){ data.CFG[f.i]=+$(id+'on').value&0xFF;
      const a=Math.max(18,Math.min(1000,parseInt($(id+'a').value)||18)), b=Math.max(18,Math.min(1000,parseInt($(id+'b').value)||18));
      data.CFG[f.i+1]=a&0xFF;data.CFG[f.i+2]=(a>>8)&0xFF;data.CFG[f.i+3]=b&0xFF;data.CFG[f.i+4]=(b>>8)&0xFF; }
  }
  debounceSave();
}
// 防抖自动保存：编辑后 600ms 静默写入本地缓存
let _saveTimer=null;
function debounceSave(){ clearTimeout(_saveTimer); _saveTimer=setTimeout(()=>{saveAll();saveLocal();},600); }
// ============ 填充/导入导出/HEX ============
function fillChannels(){
  const src=getCh(data.ALL,selCh);
  if(!src.valid){log('选中的信道无效','#f66');return;}
  const n=parseInt(prompt('复制信道 '+(selCh+1)+' 到前多少个信道？','128')); if(!n)return;
  for(let i=0;i<Math.min(n,1024);i++) if(i!==selCh) setCh(data.ALL,i,{...src});
  buildCh(); log(`已复制到 ${Math.min(n,1024)} 个信道`);
}
// 新增信道：找第一个空位，设为有效并给默认频率
function addChannel(){
  let idx=-1;
  for(let i=0;i<1024;i++){ if(!getCh(data.ALL,i).valid){idx=i;break;} }
  if(idx<0){log('已满 1024 个信道，无空位','#f66');return;}
  setCh(data.ALL,idx,{valid:true,mode:0,band:0,rx:144000000,tx:144000000,rxSub:'',txSub:'',
    power:1,txpri:0,tot:0,ctdcs:0,scan:0,tail:0,scram:0,name:''});
  selCh=idx; buildCh(); log(`已在信道 ${idx+1} 新增（默认 144.000000 MHz，请修改频率）`);
  saveLocal();
}
// 复制选中信道到下一个空位
function copyChannel(){
  const src=getCh(data.ALL,selCh);
  if(!src.valid){log('请先选中一个有效信道（点表格行）','#f66');return;}
  let idx=-1;
  for(let i=0;i<1024;i++){ if(!getCh(data.ALL,i).valid){idx=i;break;} }
  if(idx<0){log('已满 1024 个信道，无空位','#f66');return;}
  setCh(data.ALL,idx,{...src});
  selCh=idx; buildCh(); log(`已复制信道 ${selCh+1} 到空位 ${idx+1}`);
  saveLocal();
}
// 删除选中信道
function delChannel(){
  const src=getCh(data.ALL,selCh);
  if(!src.valid){log('请先选中一个有效信道（点表格行）','#f66');return;}
  if(!confirm(`确定删除信道 ${selCh+1}（${src.name||fmtHz(src.rx)}）？`))return;
  data.ALL.fill(0xFF,selCh*48,selCh*48+48);
  buildCh(); log(`已删除信道 ${selCh+1}`); saveLocal();
}
function exportJSON(){
  saveAll(); saveLocal();
  const o={tool:'uv88-web-cps',version:2,CFG:[...data.CFG],ALL:[...data.ALL],ZONE:[...data.ZONE],FM:[...data.FM],PIC:[...bufPic]};
  const a=document.createElement('a'); a.href=URL.createObjectURL(new Blob([JSON.stringify(o)],{type:'application/json'}));
  a.download='uv88_'+new Date().toISOString().slice(0,10)+'.json'; a.click();
}
// ============ 信道 CSV 导出/导入（Excel 友好） ============
const CSV_HEAD=['信道号','有效','模式','接收频率(MHz)','RX亚音','发射频率(MHz)','TX亚音','带宽','功率','禁发','TOT','CT/DCS','扫描','尾音','加密','静音码','名称'];
function csvEscape(v){ v=String(v??''); return /[",\n]/.test(v)?'"'+v.replace(/"/g,'""')+'"':v; }
function exportCSV(){
  saveAll(); saveLocal();
  const rows=[CSV_HEAD.join(',')];
  for(let i=0;i<1024;i++){
    const c=getCh(data.ALL,i);
    if(!c.valid)continue;
    rows.push([i+1,c.valid?'是':'否',MODES[c.mode],fmtHz(c.rx),c.rxSub,fmtHz(c.tx),c.txSub,
      BANDS[c.band],POWERS[c.power],TXPRI[c.txpri],L41[c.tot],CTDCS[c.ctdcs],
      c.scan?'移除':'添加',TAIL[c.tail],c.scram,
      c.mute?c.mute.toString(16).padStart(8,'0').toUpperCase():'',c.name].map(csvEscape).join(','));
  }
  const csv='\uFEFF'+rows.join('\r\n');
  const a=document.createElement('a'); a.href=URL.createObjectURL(new Blob([csv],{type:'text/csv;charset=utf-8'}));
  a.download='uv88_channels_'+new Date().toISOString().slice(0,10)+'.csv'; a.click();
  log(`已导出 ${rows.length-1} 个信道到 CSV`);
}
function importCSV(){
  $('csvfile').click();
}
// 解析 CSV（支持带引号字段、CRLF、BOM），返回二维数组
function parseCSV(text){
  text=text.replace(/^\uFEFF/,'');
  const rows=[]; let row=[],cur='',inQ=false;
  for(let i=0;i<text.length;i++){
    const ch=text[i];
    if(inQ){
      if(ch==='"'){ if(text[i+1]==='"'){cur+='"';i++;} else inQ=false; }
      else cur+=ch;
    }else{
      if(ch==='"')inQ=true;
      else if(ch===','){row.push(cur);cur='';}
      else if(ch==='\n'){row.push(cur);rows.push(row);row=[];cur='';}
      else if(ch!=='\r')cur+=ch;
    }
  }
  if(cur!==''||row.length)row.push(cur),rows.push(row);
  return rows;
}
$('csvfile').addEventListener('change',async e=>{
  const f=e.target.files[0]; if(!f)return;
  try{
    let text;
    if(/\.xlsx?$/i.test(f.name)){
      // XLSX 需要 SheetJS；无库则提示用 CSV
      log('当前未内置 XLSX 解析库，请另存为 CSV 后导入（Excel 里「另存为 → CSV UTF-8」）','#f66');
      e.target.value=''; return;
    }
    text=await f.text();
    const rows=parseCSV(text);
    if(rows.length<2){log('CSV 无数据行','#f66');e.target.value='';return;}
    // 找表头行（含「信道号」或「接收频率」）
    let hdr=0;
    for(let r=0;r<Math.min(5,rows.length);r++){
      if(rows[r].some(c=>/信道|频率|接收|名称/.test(c))){hdr=r;break;}
    }
    const col={ch:-1,valid:-1,mode:-1,rx:-1,rxSub:-1,tx:-1,txSub:-1,band:-1,power:-1,txpri:-1,tot:-1,ctdcs:-1,scan:-1,tail:-1,scram:-1,mute:-1,name:-1};
    rows[hdr].forEach((h,i)=>{ const t=h.replace(/\s/g,'');
      if(t.includes('信道号')||t==='信道'||t==='#'||t==='ID')col.ch=i;
      else if(t.includes('有效'))col.valid=i;
      else if(t.includes('模式'))col.mode=i;
      else if(t.includes('接收频率'))col.rx=i;
      else if(t.includes('RX亚音')||t.includes('接收亚音'))col.rxSub=i;
      else if(t.includes('发射频率'))col.tx=i;
      else if(t.includes('TX亚音')||t.includes('发射亚音'))col.txSub=i;
      else if(t.includes('带宽'))col.band=i;
      else if(t.includes('功率'))col.power=i;
      else if(t.includes('禁发'))col.txpri=i;
      else if(t==='TOT')col.tot=i;
      else if(t.includes('CT')||t.includes('DCS')||t.includes('亚音类型'))col.ctdcs=i;
      else if(t.includes('扫描'))col.scan=i;
      else if(t.includes('尾音'))col.tail=i;
      else if(t.includes('加密'))col.scram=i;
      else if(t.includes('静音码')||t.includes('静音'))col.mute=i;
      else if(t.includes('名称'))col.name=i;
    });
    let n=0;
    for(let r=hdr+1;r<rows.length;r++){
      const row=rows[r]; if(!row.length)continue;
      const chIdx=col.ch>=0?parseInt(row[col.ch])-1:-1;
      let idx=chIdx;
      if(idx<0||idx>=1024){ for(let i=0;i<1024;i++){if(!getCh(data.ALL,i).valid){idx=i;break;}} }
      if(idx<0||idx>=1024)continue;
      const c={valid:true,mode:0,band:0,rx:0,tx:0,rxSub:'',txSub:'',power:1,txpri:0,tot:0,ctdcs:0,scan:0,tail:0,scram:0,mute:0,name:''};
      if(col.valid>=0)c.valid=!/否|0|false|off/i.test(row[col.valid]);
      if(col.mode>=0)c.mode=MODES.indexOf(row[col.mode])>=0?MODES.indexOf(row[col.mode]):(+row[col.mode]||0);
      if(col.rx>=0)c.rx=parseFreq(row[col.rx]);
      if(col.rxSub>=0)c.rxSub=row[col.rxSub];
      if(col.tx>=0)c.tx=parseFreq(row[col.tx])||c.rx;
      if(col.txSub>=0)c.txSub=row[col.txSub];
      if(col.band>=0)c.band=BANDS.indexOf(row[col.band])>=0?BANDS.indexOf(row[col.band]):(+row[col.band]||0);
      if(col.power>=0)c.power=POWERS.indexOf(row[col.power])>=0?POWERS.indexOf(row[col.power]):(+row[col.power]||0);
      if(col.txpri>=0)c.txpri=TXPRI.indexOf(row[col.txpri])>=0?TXPRI.indexOf(row[col.txpri]):(+row[col.txpri]||0);
      if(col.tot>=0)c.tot=Math.max(0,Math.min(42,+row[col.tot]||0));
      if(col.ctdcs>=0)c.ctdcs=CTDCS.indexOf(row[col.ctdcs])>=0?CTDCS.indexOf(row[col.ctdcs]):(+row[col.ctdcs]||0);
      if(col.scan>=0)c.scan=/移除|1|是|true/i.test(row[col.scan])?1:0;
      if(col.tail>=0)c.tail=TAIL.indexOf(row[col.tail])>=0?TAIL.indexOf(row[col.tail]):(+row[col.tail]||0);
      if(col.scram>=0)c.scram=Math.max(0,Math.min(8,+row[col.scram]||0));
      if(col.mute>=0)c.mute=parseInt(String(row[col.mute]).replace(/[^0-9A-Fa-f]/g,'')||'0',16)>>>0;
      if(col.name>=0)c.name=row[col.name]||'';
      setCh(data.ALL,idx,c); n++;
    }
    buildCh(); saveLocal(); log(`CSV 导入成功：${n} 个信道`);
  }catch(err){log('CSV 导入失败: '+err.message,'#f66');}
  e.target.value='';
});
$('fileinput').addEventListener('change',async e=>{
  const f=e.target.files[0]; if(!f)return;
  try{
    const o=JSON.parse(await f.text());
    for(const k of ['CFG','ALL','ZONE','FM']) if(o[k]) data[k].set(o[k].slice(0,data[k].length));
    if(o.PIC) bufPic.set(o.PIC.slice(0,4096));
    buildAll(); saveLocal(); log(`导入成功: ${f.name}`);
  }catch(err){log('导入失败: '+err.message,'#f66');}
  e.target.value='';
});
function dumpHex(){
  let out='';
  for(const [n,b] of [['CFG',data.CFG],['ALL前4KB',data.ALL.subarray(0,4096)],['FM',data.FM]]){
    out+=`=== ${n} ===\n`;
    for(let i=0;i<b.length;i+=16) out+=i.toString(16).padStart(4,'0')+'  '+[...b.subarray(i,i+16)].map(x=>hex(x)).join(' ')+'\n';
  }
  $('hexdump').textContent=out;
}
// ============ 固件升级（逆向自 UV88固件升级工具241209.exe / Ido_Update） ============
const UPG_CONNECT=[57,51,5,16,196];  // 0x39 0x33 0x05 0x10 0xC4  连接/握手
const UPG_START=[57,51,5,85,9];     // 0x39 0x33 0x05 0x55 0x09  开始升级
const UPG_END=[57,51,5,238,162];    // 0x39 0x33 0x05 0xEE 0xA2  结束
const UPG_BLOCK=260, UPG_FW_SIZE=122880, UPG_BLOCKN=480;  // 480 块 × 256B = 122880
// 在线固件（内嵌 firmware.bin，122880B）——已分离到 firmware.b64，按需 fetch 解码
let _fwCache=null;
async function embeddedFirmware(){
  try{
    if(_fwCache) return _fwCache;
    const s=await (await fetch('firmware.b64')).text();
    const b64=s.replace(/[\r\n\s]/g,'');
    const bin=atob(b64);
    const b=new Uint8Array(bin.length);
    for(let i=0;i<bin.length;i++) b[i]=bin.charCodeAt(i);
    _fwCache=b;
    return b;
  }catch(e){ log('内嵌固件加载失败（firmware.b64）: '+e.message,'#f66'); return null; }
}
let fwImage=null, fwName='';
function upgSetStat(s,ok){$('upgstat').textContent=tr(s);$('upgstat').style.color=ok===false?'#e55':'#2dd4bf';}
// Intel HEX 解析（标准格式，支持扩展线性地址 04 / EOF 01）
function parseHex(text){
  const lines=text.split(/\r?\n/); let buf=new Uint8Array(UPG_FW_SIZE); let base=0, n=0;
  for(const ln of lines){
    const t=ln.trim(); if(!t.startsWith(':'))continue;
    const cnt=parseInt(t.substr(1,2),16), addr=parseInt(t.substr(3,4),16), type=parseInt(t.substr(7,2),16);
    if(type===0x04){base=parseInt(t.substr(9,4),16)<<16;continue;}
    if(type===0x01)break;
    if(type===0x00){
      for(let i=0;i<cnt;i++){
        const off=base+addr+i-0x2000; // 固件基址 0x08002000
        if(off>=0&&off<UPG_FW_SIZE){buf[off]=parseInt(t.substr(9+i*2,2),16);n++;}
      }
    }
  }
  return {buf,n};
}
function loadFwFile(f){
  return new Promise(res=>{
    const r=new FileReader();
    r.onload=()=>{
      try{
        const nm=f.name.toLowerCase();
        let buf,n;
        if(nm.endsWith('.hex')){
          const p=parseHex(r.result); buf=p.buf; n=p.n;
          fwName=f.name+'（HEX，数据 '+n+' 字节）';
        }else{
          buf=new Uint8Array(r.result); n=buf.length;
          fwName=f.name+'（BIN，'+n+' 字节）';
        }
        if(n!==UPG_FW_SIZE){fwImage=null;upgSetStat('大小错误',false);log(`固件大小 ${n} ≠ ${UPG_FW_SIZE} 字节`,'#f66');$('fwinfo').textContent='';res(false);return;}
        fwImage=buf; upgSetStat('已加载 '+fwName); $('fwinfo').textContent=fwName; log('固件已加载: '+fwName); res(true);
      }catch(e){fwImage=null;upgSetStat('解析失败',false);log('固件解析失败: '+e.message,'#f66');res(false);}
    };
    r.onerror=()=>{upgSetStat('读取失败',false);res(false);};
    if(f.name.toLowerCase().endsWith('.hex')) r.readAsText(f); else r.readAsArrayBuffer(f);
  });
}
// 打开串口（引导模式复用现有串口引擎）
async function upgOpen(){
  try{
    if(port&&port.readable&&keepReading){return true;}
    port=await navigator.serial.requestPort();
    try{ await port.open({baudRate:115200,dataBits:8,stopBits:1,parity:'none',flowControl:'none'}); }
    catch(e){ if(!String(e.message).includes('already open')) throw e; }
    writer=port.writable.getWriter();
    try{ await port.setSignals({dataTerminalReady:true,requestToSend:true}); }catch(e){}
    keepReading=true; recvLen=0; readLoop();
    return true;
  }catch(e){log('串口错误: '+e.message,'#f66');return false;}
}
// 发送一条命令并等待 ACK(0x06)；返回收到的首字节或 null
async function upgSendExpect(cmd,what,t=1500){
  clearRecv(); await writer.write(new Uint8Array(cmd));
  const r=await waitFor(1,t);
  if(!r){log(`  ${what}：无响应`,'#f66');return null;}
  if(r[0]===0xFF){log(`  ${what}：设备返回错误(0xFF)`,'#f66');return 0xFF;}
  if(r[0]===0x06)return 0x06;
  if(r[0]===0x00){log(`  ${what}：收到 0x00（引导空闲），重试握手`);return 0x00;}
  return r[0];
}
// 检查引导模式：发 Connect，看是否收到 0x06/0x00/0xFF
async function upgCheck(){
  if(!await upgOpen())return false;
  const r=await upgSendExpect(UPG_CONNECT,'连接');
  if(r===0x06){upgSetStat('引导模式已就绪');log('检测到引导模式（ACK 0x06）');return true;}
  if(r===0x00){upgSetStat('引导空闲(0x00)');log('收到 0x00：请确认已按住 PTT 开机进入引导模式');return false;}
  if(r===0xFF){upgSetStat('设备错误',false);return false;}
  upgSetStat('无应答',false);log('无应答：请先按住 PTT 再开机进入引导模式','#f66');return false;
}
// 升级主流程
async function doUpgrade(){
  if(!fwImage){log('请先选择固件文件（.bin / .hex）','#f66');return;}
  if(!confirm('确定写入固件 '+fwName+' 到对讲机？\n升级过程中请勿断电。'))return;
  if(!await upgOpen())return;
  showProgress('固件升级中…',UPG_BLOCKN);
  let done=0;
  try{
    // 1) 连接握手：反复发 Connect 直到 ACK(0x06)，最多 6 次（对应原版 4×重试 + step 机器）
    let ok=false;
    for(let i=0;i<6;i++){
      clearRecv(); await writer.write(new Uint8Array(UPG_CONNECT));
      const r=await waitFor(1,400);
      if(r&&r[0]===0x06){ok=true;break;}
      await new Promise(x=>setTimeout(x,150));
    }
    if(!ok)throw new Error('连接握手失败：未收到引导 ACK。请确认按住 PTT 开机（绿灯）后重试。');
    log('引导握手成功');
    // 2) 发送升级启动命令，等 ACK
    const s=await upgSendExpect(UPG_START,'开始升级');
    if(s!==0x06)throw new Error('升级启动命令无 ACK');
    log('开始传输固件（480 块）');
    // 3) 逐块发送：每块 260B = [0x00, blkHi, blkLo, 256B数据, checksum]，等 ACK 后发下一块
    for(let blk=0;blk<UPG_BLOCKN;blk++){
      const f=new Uint8Array(UPG_BLOCK);
      f[0]=0x00; f[1]=(blk>>8)&0xFF; f[2]=blk&0xFF;
      f.set(fwImage.subarray(blk*256,(blk+1)*256),3);
      let cs=0; for(let i=0;i<UPG_BLOCK-1;i++)cs=(cs+f[i])&0xFF;
      f[UPG_BLOCK-1]=(cs+0x43)&0xFF; // checksum = sum[0..258] + 0x43（原版 checksum()）
      clearRecv(); await writer.write(f);
      const a=await waitFor(1,1500);
      if(!a||a[0]!==0x06)throw new Error(`块 ${blk+1}/480 无 ACK`);
      done++; $('prog').value=done;
      if(done%32===0||done===UPG_BLOCKN)log(`已写入 ${done}/480 块`);
    }
    // 4) 结束
    await writer.write(new Uint8Array(UPG_END));
    log('固件升级完成！请重启对讲机。','#9f9'); upgSetStat('升级完成');
  }catch(e){
    log('升级失败: '+e.message,'#f66'); upgSetStat('升级失败',false);
  }
  hideProgress();
}

function showProgress(t,max){$('modaltext').textContent=tr(t);$('prog').max=max;$('prog').value=0;$('modalbg').style.display='flex';}
function hideProgress(){$('modalbg').style.display='none';}
document.querySelectorAll('.tab').forEach(t=>t.addEventListener('click',()=>{
  document.querySelectorAll('.tab').forEach(x=>x.classList.remove('active'));
  document.querySelectorAll('.pane').forEach(x=>x.classList.remove('active'));
  t.classList.add('active'); $('pane-'+t.dataset.pane).classList.add('active');
}));
// 全局编辑监听：任何输入变化 → 防抖保存
document.addEventListener('input',e=>{ if(e.target.closest('.pane')) debounceSave(); });
document.addEventListener('change',e=>{ if(e.target.closest('.pane')) debounceSave(); });
$('btnConnect').onclick=connect;
$('btnDisconnect').onclick=disconnect;
$('btnRead').onclick=doRead;
$('btnWrite').onclick=doWrite;
$('btnImport').onclick=()=>$('fileinput').click();
$('btnExport').onclick=exportJSON;
$('btnFill').onclick=fillChannels;
$('btnAddCh').onclick=addChannel;
$('btnCopyCh').onclick=copyChannel;
$('btnDelCh').onclick=delChannel;
$('btnExportCSV').onclick=exportCSV;
$('btnImportCSV').onclick=importCSV;
$('btnAddFM').onclick=addFM;
$('btnCopyFM').onclick=copyFM;
$('btnDelFM').onclick=delFM;
$('btnExportFMCSV').onclick=exportFMCSV;
$('btnImportFMCSV').onclick=()=>$('fmcsvfile').click();
$('btnCalTime').onclick=calTime;
$('btnClearLocal').onclick=()=>{if(confirm('确定清除浏览器本地缓存的数据？'))clearLocal();};
$('btnPicWrite').onclick=writePic;
$('fwfile').addEventListener('change',async e=>{const f=e.target.files[0];if(f)await loadFwFile(f);e.target.value='';});
$('btnUpg').onclick=doUpgrade;
$('btnUpgCheck').onclick=upgCheck;
$('btnUpgOnline').onclick=async()=>{
  const fw=await embeddedFirmware();
  if(!fw){upgSetStat('内嵌固件解码失败',false);return;}
  if(fw.length!==UPG_FW_SIZE){upgSetStat('内嵌固件大小错误',false);log('内嵌固件大小 '+fw.length+' ≠ '+UPG_FW_SIZE,'#f66');return;}
  fwImage=fw; fwName='内嵌 firmware.bin（122880 字节，提取自 UV88 固件升级工具）';
  upgSetStat('已加载 '+fwName); $('fwinfo').textContent=fwName; log('已加载内嵌固件');
  await doUpgrade();
};
if(!('serial' in navigator)) log('此浏览器不支持 Web Serial API，请用 Chrome/Edge','#f66');
// 启动时恢复语言（localStorage 持久化）+ 应用静态文本翻译
if(typeof applyStaticLang==='function') applyStaticLang();
document.querySelectorAll('.langbtn').forEach(b=>b.classList.toggle('active', b.dataset.lang===LANG));
// 启动时恢复本地缓存（刷新/关闭后数据不丢失）
if(loadLocal()){
  buildAll();
  log('已恢复本地缓存的数据（上次读取/编辑的结果）');
}else{
  log('UV88 Web 写频工具·全功能版就绪。对讲机开机 → 连接 → 读频 → 编辑 → 写频');
}

