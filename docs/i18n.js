'use strict';
// ============ i18n：中文 / English 语言切换 ============
let LANG='zh';
try{ LANG=localStorage.getItem('uv88_lang')||'zh'; }catch(e){}

// 字典：中文原文 → English。tr() 未命中时原样返回（兼容插值日志）。
const I18N={
// --- 通用 ---
'关闭':'Off','开启':'On','无':'None','是':'Yes','否':'No','秒':'s','时':'h','分':'min',
'未连接':'Disconnected','已连接':'Connected','无应答':'No response',
'添加':'Add','移除':'Remove','解锁':'Unlock','锁定':'Lock',
'编辑':'Edit','繁忙':'Busy','向上':'Up','向下':'Down',
'6':'6','8':'8','A':'A','B':'B',
'A 频段':'Band A','主频段':'Main band','初始信道':'Initial channel','当前信道':'Current channel',
// --- 信道/模式选项 ---
'宽带':'Wide','窄带':'Narrow','低':'Low','高':'High',
'载波匹配':'Carrier match','亚音匹配':'Tone match',
'标准亚音':'Standard','加密1':'Encrypt 1','加密2':'Encrypt 2','加密3':'Encrypt 3','解码亚音':'Decode',
'频率模式':'VFO mode','信道模式':'Channel mode','区域模式':'Zone mode',
'显示信道':'Show channel','显示频率':'Show frequency','显示信道名':'Show channel name',
'结束音1':'End tone 1','结束音2':'End tone 2','MDC1200':'MDC1200',
'发射开始':'TX start','发射结束':'TX end','开始及结束':'Start & end',
'脱网':'Talkaround','倒频':'Reverse',
'编辑':'Edit','繁忙':'Busy','向上':'Up','向下':'Down',
'1:1':'1:1','1:2':'1:2','1:3':'1:3',
'本地报警':'Local alarm','远程报警':'Remote alarm','本地+远程':'Local+Remote',
'音频模式':'Audio mode','写频模式':'Programming mode',
'不锁定':'Unlocked','仅接收':'RX only',
// --- 侧键 ---
'无定义':'Undefined','监听':'Monitor','功率切换':'Power toggle','双频守候':'Dual watch',
'优先发射':'TX priority','扫描':'Scan','背光灯开关':'Backlight toggle','发射结束音':'TX end tone',
'收音机':'FM radio','脱网倒频':'Talkaround','紧急报警':'Emergency alarm','一键测频':'One-key freq detect',
'远程解亚音':'Remote tone decode','发送单音':'Send tone','状态查询':'Status query','接收解调制式':'RX demod mode',
'频谱模式':'Spectrum mode','静噪':'Squelch','步进频率':'Step frequency','保存信道':'Save channel',
'声控':'VOX','强制休眠':'Force sleep','NOAA天气预报':'NOAA weather','GPS':'GPS','信道显示切换':'Channel display toggle',
// --- CFG 字段名 ---
'开机画面':'Boot screen','开机提示音':'Power-on beep','开机文字':'Boot text',
'提示信息起始行':'Message start row','提示信息起始列':'Message start column','开机密码':'Power-on password',
'电台名称':'Radio name','语音提示':'Voice prompt','按键音':'Key tone','键盘锁':'Keypad lock',
'键盘锁定时间':'Keypad lock time','LED指示灯':'LED indicator','LED时间':'LED time',
'发射保护时间':'TX protect time','省电模式':'Power save mode','省电开始':'Power save start',
'菜单时间':'Menu timeout','报警类型':'Alarm type','自动关机':'Auto power off',
'自动关机时间(秒)':'Auto off time (s)','自动唤醒':'Auto wake','自动唤醒时间(秒)':'Auto wake time (s)',
'闹钟1':'Alarm 1','闹钟2':'Alarm 2','闹钟3':'Alarm 3','闹钟4':'Alarm 4',
'发射优先':'TX priority','主PTT':'Main PTT','主范围':'Main range',
'A工作模式':'A work mode','A显示模式':'A display mode','A区域':'A zone','A信道':'A channel',
'B工作模式':'B work mode','B显示模式':'B display mode','B区域':'B zone','B信道':'B channel',
'频段锁1':'Band lock 1','频段锁2':'Band lock 2','频段锁3':'Band lock 3','频段锁4':'Band lock 4',
'扫描方向':'Scan direction','扫描模式':'Scan mode','扫描回复':'Scan resume','扫描驻留(s)':'Scan dwell (s)',
'FS1短按':'FS1 short press','FS1长按':'FS1 long press','FS2短按':'FS2 short press','FS2长按':'FS2 long press',
'报警键短按':'Alarm key short','报警键长按':'Alarm key long','FS1作为副PTT':'FS1 as second PTT',
'GPS开关':'GPS switch','GPS波特率':'GPS baud','时区':'Time zone',
'蓝牙':'Bluetooth','蓝牙名称':'BT name','蓝牙PIN':'BT PIN','蓝牙模式':'BT mode',
'蓝牙MIC':'BT MIC','蓝牙喇叭':'BT speaker','蓝牙MIC增益':'BT MIC gain','蓝牙喇叭增益':'BT speaker gain',
'LCD对比度':'LCD contrast','单音频率':'Tone frequency','静噪级别':'Squelch level',
'发射MIC增益':'TX MIC gain','接收喇叭增益':'RX speaker gain','接收DAC增益':'RX DAC gain','毛刺滤波':'Glitch filter',
'发射开始音':'TX start tone','VOX门限':'VOX threshold','VOX延迟(s)':'VOX delay (s)',
'频谱检测范围':'Spectrum detect range','中继延时':'Repeater delay','背光亮度':'Backlight',
'收音机守候接收':'FM standby RX','收音机守候信道':'FM standby channel',
'发送延时':'TX delay','发送时长':'TX duration','发送间隔':'TX interval',
'发送模式':'TX mode','发送选择':'TX selection','DTMF显示':'DTMF display','DTMF增益':'DTMF gain',
'解码门限':'Decode threshold','遥控':'Remote control','校时':'Time set','字符宽度':'Char width',
'RSSI刷新':'RSSI refresh','CW频率':'CW frequency',
'数字键0':'Key 0','数字键1':'Key 1','数字键2':'Key 2','数字键3':'Key 3','数字键4':'Key 4',
'数字键5':'Key 5','数字键6':'Key 6','数字键7':'Key 7','数字键8':'Key 8','数字键9':'Key 9',
// --- CFG 帮助文案 ---
'开机时显示自定义开机画面（在「开机画面」页编辑，4096B 位图）。':'Show a custom boot screen on power-on (edit in the "Boot screen" tab, 4096B bitmap).',
'开机时播放提示音（哔声）。':'Play a beep on power-on.',
'开机时在屏幕显示自定义文字（下方「开机文字」内容）。':'Show custom text on power-on (the "Boot text" below).',
'开机提示文字起始行（0-7，对应 8 行屏幕）。':'Boot text start row (0-7, for the 8-row screen).',
'开机提示文字起始列（0-127，对应 128 列）。':'Boot text start column (0-127, for the 128-column screen).',
'开机需输入密码（默认 707070）才能使用。':'Require a password on power-on (default 707070).',
'开机密码，16 字节（GBK，0xFF 填充）。':'Power-on password, 16 bytes (GBK, 0xFF padded).',
'开机显示的滚动文字，32 字节（GBK）。':'Scrolling text shown on boot, 32 bytes (GBK).',
'电台名称/呼号，16 字节（GBK），显示在开机界面。':'Radio name / callsign, 16 bytes (GBK), shown on boot.',
'按键/菜单语音播报开关（需语音芯片支持）。':'Key/menu voice prompt switch (needs voice chip).',
'按键时是否发出按键音。':'Emit key tone on key press.',
'键盘锁：解锁=可正常操作，锁定=需先解锁。':'Keypad lock: unlock = normal, lock = unlock required.',
'键盘无操作多久后自动上锁（秒）。':'Auto-lock after idle (seconds).',
'LED 指示灯（收发/状态灯）开关。':'LED indicator (TX/RX/status) switch.',
'LED 指示持续时间。':'LED indication duration.',
'发射保护时间（连续发射超时后自动停止，防止烧功放）。':'TX protect time (auto-stop after continuous TX timeout, prevents PA burnout).',
'省电模式（待机时周期性休眠射频/CPU 以省电）。':'Power save mode (periodically sleeps RF/CPU on standby).',
'省电开始前的等待时间。':'Wait time before power save starts.',
'菜单无操作自动退出时间。':'Menu auto-exit timeout.',
'双频守候（A/B 双频段同时监听，哪路有信号听哪路）。':'Dual watch (monitor A/B bands, listen to whichever has signal).',
'脱网倒频：脱网=脱离中继直通，倒频=收发频率互换。':'Talkaround/reverse: talkaround = bypass repeater, reverse = swap TX/RX.',
'紧急报警方式：本地报警=本机鸣响，远程报警=发送报警信号。':'Alarm type: local = local beep, remote = send alarm signal.',
'自动关机开关。':'Auto power off switch.',
'自动关机倒计时（秒）。':'Auto power off countdown (seconds).',
'自动唤醒开关（配合闹钟使用）。':'Auto wake switch (used with alarms).',
'自动唤醒时间（秒，相对闹钟时刻）。':'Auto wake time (seconds, relative to alarm).',
'闹钟 1（开/时/分）。':'Alarm 1 (on/hours/minutes).',
'闹钟 2（开/时/分）。':'Alarm 2 (on/hours/minutes).',
'闹钟 3（开/时/分）。':'Alarm 3 (on/hours/minutes).',
'闹钟 4（开/时/分）。':'Alarm 4 (on/hours/minutes).',
'发射优先：编辑=允许编辑时发射，繁忙=信道忙时禁发。':'TX priority: edit = allow TX while editing, busy = inhibit TX when busy.',
'主 PTT 键作用于 A 频段还是主频段。':'Main PTT acts on band A or main band.',
'频率步进（VFO 模式下每步的频率间隔）。':'Frequency step (VFO step interval).',
'主频率范围选择 A/B。':'Main frequency range A/B.',
'A 频段工作模式（信道/VFO）。':'Band A work mode (channel/VFO).',
'A 频段显示模式（频率/信道号）。':'Band A display mode (frequency/channel #).',
'A 频段当前所在分区（1-256）。':'Band A current zone (1-256).',
'A 频段当前信道（1-1024）。':'Band A current channel (1-1024).',
'B 频段工作模式。':'Band B work mode.',
'B 频段显示模式。':'Band B display mode.',
'B 频段当前所在分区。':'Band B current zone.',
'B 频段当前信道。':'Band B current channel.',
'频段锁 1（锁定禁止发射的频率范围，10kHz 单位）。':'Band lock 1 (TX-forbidden frequency range, 10kHz unit).',
'频段锁 2。':'Band lock 2.',
'频段锁 3。':'Band lock 3.',
'频段锁 4。':'Band lock 4.',
'扫描方向：向上/向下。':'Scan direction: up/down.',
'扫描模式：CO=载波，TO=时间，SE=搜索。':'Scan mode: CO=carrier, TO=time, SE=search.',
'扫描回复：扫描停止后回到初始信道还是当前信道。':'Scan resume: return to initial or current channel after scan stops.',
'扫描到信号后的驻留时间（秒）。':'Dwell time after signal found (seconds).',
'将 FS1 侧键作为副 PTT（第二发射键）使用。':'Use FS1 side key as second PTT (secondary TX key).',
'侧键 FS1 短按功能。':'Side key FS1 short-press function.',
'侧键 FS1 长按功能。':'Side key FS1 long-press function.',
'侧键 FS2 短按功能。':'Side key FS2 short-press function.',
'侧键 FS2 长按功能。':'Side key FS2 long-press function.',
'报警键短按功能。':'Alarm key short-press function.',
'报警键长按功能。':'Alarm key long-press function.',
'GPS 模块开关（选配，需外接 GPS）。':'GPS module switch (optional, external GPS).',
'GPS 模块串口波特率（默认 9600，ATGM336H）。':'GPS module serial baud (default 9600, ATGM336H).',
'UTC 时区偏移（GPS 授时用）。':'UTC time zone offset (for GPS time sync).',
'蓝牙开关（选配，需蓝牙 SoC）。':'Bluetooth switch (optional, needs BT SoC).',
'蓝牙广播名称，16 字节（GBK）。':'Bluetooth broadcast name, 16 bytes (GBK).',
'蓝牙配对码/PIN，16 字节。':'Bluetooth PIN, 16 bytes.',
'是否启用蓝牙配对码。':'Enable Bluetooth pairing code.',
'蓝牙模式：音频模式 / 写频模式。':'Bluetooth mode: audio / programming.',
'蓝牙连接时是否使用本机麦克风。':'Use local microphone during BT connection.',
'蓝牙连接时是否使用本机喇叭。':'Use local speaker during BT connection.',
'蓝牙 MIC 增益（0-255）。':'Bluetooth MIC gain (0-255).',
'蓝牙喇叭增益（0-255）。':'Bluetooth speaker gain (0-255).',
'LCD 对比度（0-30）。':'LCD contrast (0-30).',
'单音频率（发送单音功能用的音频频率，0-20000）。':'Tone frequency (audio frequency for send-tone, 0-20000).',
'静噪级别（0-10，越大越不敏感）。':'Squelch level (0-10, higher = less sensitive).',
'发射 MIC 增益（0-31）。':'TX MIC gain (0-31).',
'接收喇叭增益（0-63）。':'RX speaker gain (0-63).',
'接收 DAC 增益（0-15）。':'RX DAC gain (0-15).',
'毛刺滤波参数（0-10）。':'Glitch filter parameter (0-10).',
'发射开始时是否发提示音。':'Emit beep at TX start.',
'发射结束时是否发结束音（ROSTER 列表）。':'Emit end tone at TX end (ROSTER list).',
'VOX 声控发射开关。':'VOX (voice-activated TX) switch.',
'VOX 触发门限（灵敏度）。':'VOX trigger threshold (sensitivity).',
'VOX 停止说话后的延迟（秒）。':'VOX delay after speech stops (seconds).',
'频谱检测范围。':'Spectrum detect range.',
'中继延时（用于中继台应答等待）。':'Repeater delay (repeater reply wait).',
'背光亮度（0-6）。':'Backlight brightness (0-6).',
'NOAA 天气广播开关（北美天气频道）。':'NOAA weather broadcast switch (North America).',
'收音机守候接收：在守候频率时自动接收指定 FM 广播频道。':'FM standby RX: auto-receive a designated FM broadcast channel on standby.',
'收音机守候信道（1-128，存 0-127）。':'FM standby channel (1-128, stored 0-127).',
'发送延时。':'TX delay.',
'发送时长（DTMF/单音发送时长）。':'TX duration (DTMF/tone send duration).',
'发送间隔。':'TX interval.',
'发送模式（关闭/发射开始/发射结束/开始及结束）。':'TX mode (off/TX start/TX end/start+end).',
'发送内容选择（DTMF 码）。':'TX selection (DTMF code).',
'DTMF 显示开关。':'DTMF display switch.',
'DTMF 发送增益（0-127）。':'DTMF TX gain (0-127).',
'DTMF 解码门限（0-63）。':'DTMF decode threshold (0-63).',
'遥控功能开关（DTMF 遥控）。':'Remote control switch (DTMF remote).',
'校时功能开关。':'Time sync switch.',
'字符宽度（6 或 8 像素）。':'Character width (6 or 8 pixels).',
'RSSI 刷新间隔。':'RSSI refresh interval.',
'CW 频率（等幅报频点，0-20000）。':'CW frequency (continuous-wave point, 0-20000).',
'数字键 ':'Key ',' 的自定义功能（可映射到侧键/快捷功能）。':' custom function (mappable to side keys / shortcuts).',
// --- CFG 分组标题 ---
'开机':'Boot','提示/省电':'Prompt / Power save','闹钟':'Alarms','频率/区域':'Frequency / Zone',
'频段锁':'Band lock','功能键':'Function keys','数字键':'Numeric keys','GPS（选配）':'GPS (optional)',
'蓝牙（选配）':'Bluetooth (optional)','显示/音频':'Display / Audio','VOX/收音':'VOX / FM radio','DTMF/发送':'DTMF / TX',
// --- 信道表头 ---
'有效':'Valid','模式':'Mode','接收频率':'RX frequency','RX亚音':'RX tone','发射频率':'TX frequency',
'TX亚音':'TX tone','带宽':'Bandwidth','功率':'Power','禁发':'TX inhibit','TOT':'TOT','CT/DCS':'CT/DCS',
'尾音':'Tail','加密':'Scramble','静音码':'Mute code','名称':'Name','频段':'Band','解调':'Demod',
'频率':'Frequency','步进':'Step','衰减':'Attenuation','BFO':'BFO','信道号':'Channel #',
// --- 亚音选择器 optgroup ---
'CTCSS 模拟亚音（标准）':'CTCSS analog tones (standard)',
'DCS 数字亚音 (N)':'DCS digital codes (N)',
'DCS 数字亚音 (I)':'DCS digital codes (I)',
'CTCSS 自定义':'CTCSS custom',
'自定义…':'Custom…',
// --- DTMF ---
'遥晕码':'Stun code','遥毙码':'Kill code','唤醒码':'Wake code','监听码':'Monitor code',
'DTMF码（≤14字符 0-9ABCD*#）':'DTMF code (≤14 chars 0-9ABCD*#)',
'16-19 为固定功能项，不可编辑。':'16-19 are fixed function items, not editable.',
// --- 日志/状态 ---
'连接成功':'Connected successfully',
'连接失败：设备无应答。检查开机状态/写频线插耳机孔/原厂工具是否占用串口。':'Connection failed: no response. Check power, programming cable (earphone jack), or if another tool is using the port.',
'已断开':'Disconnected','端口已打开':'Port already open',
'串口错误: ':'Serial error: ','串口未连接，尝试连接…':'Serial not connected, trying…',
'读频中…':'Reading…','写频中…':'Writing…','固件升级中…':'Firmware upgrading…',
'写入开机画面…':'Writing boot screen…',
'读频完成：':'Read complete: ','写频完成：':'Write complete: ',
'开机画面写入完成':'Boot screen written',
'校时已发送: ':'Time sync sent: ',
'本地保存失败: ':'Local save failed: ','本地读取失败: ':'Local load failed: ',
'本地缓存已清除':'Local cache cleared',
'已恢复本地缓存的数据（上次读取/编辑的结果）':'Restored locally cached data (from last read/edit)',
'UV88 Web 写频工具·全功能版就绪。对讲机开机 → 连接 → 读频 → 编辑 → 写频':'UV88 Web CPS ready. Power on radio → connect → read → edit → write',
'此浏览器不支持 Web Serial API，请用 Chrome/Edge':'This browser does not support Web Serial API. Use Chrome/Edge.',
'已导出 ':'Exported ',' 个信道到 CSV':' channels to CSV',' 个收音机频道到 CSV':' FM channels to CSV',
'CSV 导入成功：':'CSV import: ',' 个信道':' channels',' 个':' items',
'CSV 无数据行':'CSV has no data rows',
'当前未内置 XLSX 解析库，请另存为 CSV 后导入（Excel 里「另存为 → CSV UTF-8」）':'XLSX parser not bundled; save as CSV and import (Excel → Save As → CSV UTF-8)',
'收音机频道已满 128 个':'FM radio full (128)','请先选中一个收音机频道':'Select an FM channel first',
'已新增收音机频道 ':'Added FM channel ','（默认 FM 88.000 MHz）':'(default FM 88.000 MHz)',
'已复制到收音机频道 ':'Copied to FM channel ','确定删除收音机频道 ':'Delete FM channel ',
'已删除收音机频道 ':'Deleted FM channel ',
'选中的信道无效':'Selected channel is invalid','请先选中一个有效信道（点表格行）':'Select a valid channel (click a row) first',
'已满 1024 个信道，无空位':'Full: 1024 channels','已在信道 ':'Added at channel ',
'（默认 144.000000 MHz，请修改频率）':'(default 144.000000 MHz; edit the frequency)',
'已复制信道 ':'Copied channel ',' 到空位 ':' to slot ',
'确定删除信道 ':'Delete channel ','已删除信道 ':'Deleted channel ',
'复制信道 ':'Copy channel ',' 到前多少个信道？':' to how many channels?',
'已复制到 ':'Copied to ',' 个信道':' channels',
'分区':'Zone','已保存':'saved','成员':'members','保存本分区':'Save this zone','(空)':'(empty)','(未命名)':'(unnamed)',
'从当前复制到全部':'Copy current to all','上一个':'Prev','下一个':'Next',
'把当前分区的名称和成员复制到全部 256 个分区？':'Copy current zone name & members to all 256 zones?',
'已复制到全部 256 个分区':'Copied to all 256 zones',
'分区名称':'Zone name','未命名':'Unnamed',
'（下方勾选要加入的信道，最多 200）':'(check channels to add, max 200)',
'确定清除浏览器本地缓存的数据？':'Clear browser-local cached data?',
'确定写入对讲机？':'Write to radio?','确定写入固件 ':'Write firmware ',' 到对讲机？\n升级过程中请勿断电。':' to the radio?\nDo not power off during upgrade.',
'固件升级完成！请重启对讲机。':'Firmware upgrade complete! Reboot the radio.',
'升级失败: ':'Upgrade failed: ','引导握手成功':'Bootloader handshake OK',
'开始传输固件（480 块）':'Starting firmware transfer (480 blocks)',
'已写入 ':'Written ','/480 块':'/480 blocks',
'内嵌固件加载失败（firmware.b64）: ':'Embedded firmware load failed (firmware.b64): ',
'内嵌固件解码失败':'Embedded firmware decode failed','内嵌固件大小错误':'Embedded firmware size error',
'内嵌固件大小 ':'Embedded firmware size ',' ≠ ':' != ',
'内嵌 firmware.bin（122880 字节，提取自 UV88 固件升级工具）':'Embedded firmware.bin (122880 bytes, extracted from UV88 upgrade tool)',
'已加载内嵌固件':'Embedded firmware loaded','已加载 ':'Loaded ','固件已加载: ':'Firmware loaded: ',
'请先选择固件文件（.bin / .hex）':'Select a firmware file (.bin / .hex) first',
'未选择固件':'No firmware selected','已加载 ':'Loaded ',
'引导模式已就绪':'Bootloader ready','检测到引导模式（ACK 0x06）':'Bootloader detected (ACK 0x06)',
'收到 0x00：请确认已按住 PTT 开机进入引导模式':'Got 0x00: hold PTT and power on to enter bootloader',
'无应答：请先按住 PTT 再开机进入引导模式':'No response: hold PTT and power on to enter bootloader',
'设备错误':'Device error','引导空闲(0x00)':'Bootloader idle (0x00)',
'检查引导模式':'Check bootloader','开始升级':'Start upgrade','在线升级（内嵌固件）':'Online upgrade (embedded firmware)',
'开机画面已加载（128×64 单色化）':'Boot image loaded (128×64 monochrome)',
'导入成功: ':'Imported: ','导入失败: ':'Import failed: ',
'连接对讲机':'Connect radio','断开':'Disconnect','读频':'Read','写频':'Write',
'导入JSON':'Import JSON','导出JSON':'Export JSON','信道填充':'Fill channels','校时':'Sync time',
'清除缓存':'Clear cache','设备密码':'Device password',
'信道 1024':'Channels 1024','VFO A/B':'VFO A/B','收音机 128':'FM radio 128','分区 256':'Zones 256',
'DTMF 20':'DTMF 20','基本/设置':'Basic / Settings','按键/GPS(选配)/蓝牙(选配)':'Keys / GPS(opt) / BT(opt)',
'音频/收发':'Audio / TX-RX','开机画面':'Boot screen','固件升级':'Firmware upgrade','原始数据':'Raw data',
'新增信道':'Add channel','复制选中信道到下一个空位':'Copy selected to next empty','删除选中信道':'Delete selected',
'导出CSV':'Export CSV','导入CSV/XLSX':'Import CSV/XLSX',
'选中某行后点「复制」即可；新增/复制都会自动设为有效':'Select a row then click "Copy"; add/copy auto-set valid',
'新增收音机频道':'Add FM channel','复制选中到下一个空位':'Copy selected to next empty','删除选中':'Delete selected','导入CSV':'Import CSV',
'写入开机画面':'Write boot screen','写频时附带开机画面':'Include boot screen on write',
'图片自动缩放为 128×64 单色。协议：cmd 0x9A×4块，每块等 ACK。':'Image auto-scaled to 128×64 monochrome. Protocol: cmd 0x9A×4 blocks, wait ACK each.',
'搜索设置项（名称/说明/偏移）…':'Search settings (name/description/offset)…',
'匹配 ':'Matches ','共 ':'Total ',' 项':' items',
'进入升级模式：':'Enter upgrade mode:','关机':'OFF','开机':'ON','PTT 键':'PTT key',
'警告：升级过程中请勿断电或拔出写频线。写入的是主固件（0x08002000 起 120KB），不覆盖前 8KB 引导区。':'Warning: do not power off or unplug the programming cable during upgrade. This writes the main firmware (120KB at 0x08002000) and does not overwrite the first 8KB bootloader.',
'CFG 4KB(块8-11) · 信道 48KB(块16-63) · 分区 128KB(块112-239) · 收音机 4KB(块856-859)。GPS记录下载在原版工具中未实现（case 4 为空），故不提供。':'CFG 4KB (blocks 8-11) · channels 48KB (16-63) · zones 128KB (112-239) · FM radio 4KB (856-859). GPS record download is not implemented in the original tool (case 4 empty), so it is not provided.',
'进入升级模式：':'Enter upgrade mode:','关机':'OFF','开机':'ON','PTT 键':'PTT key',
// --- 页面头部/特性 ---
'艾迪欧 UV88 写频工具':'iRadio UV88 Programming Tool',
'iRadio · 协议逆向自 V1.05_241125 · Web Serial · Chrome/Edge':'iRadio · reverse-engineered from V1.05_241125 · Web Serial · Chrome/Edge',
'全频段接收 RX（NOAA/FM/航空）':'Full-band RX (NOAA/FM/air)',
'1024 信道 + 2×VFO':'1024 channels + 2×VFO','单/双显示切换':'Single/dual display',
'动态信号强度指示':'Dynamic signal meter','一键破码':'One-key decode','两种尾音 + MDC1200':'Two tail tones + MDC1200',
'可编辑设备名称（MDC1200 发送）':'Editable device name (MDC1200 TX)','可编辑信道名称':'Editable channel names','自动省电':'Auto power save',
'频率/信道扫描':'Freq/channel scan','可定义按键':'Programmable keys','频谱功能':'Spectrum','VOX 声控':'VOX',
'监听功能':'Monitor','本地/远程报警':'Local/remote alarm','定制开机标志与问候语':'Custom boot logo & greeting',
'DTMF 编码发送/解码显示':'DTMF encode TX / decode display','DTMF 遥晕/击毙/激活':'DTMF stun/kill/activate','Type-C 充电':'Type-C charging',
'GPS（可选）':'GPS (optional)','137×60×36mm 约 255g':'137×60×36mm ~255g',
};

function tr(s){
  if(s==null) return s;
  if(LANG==='zh'){
    return I18N_EN2ZH.hasOwnProperty(s) ? I18N_EN2ZH[s] : s;
  }
  return I18N.hasOwnProperty(s) ? I18N[s] : s;
}

// 帮助文案翻译：整串命中则直翻；否则按「数字键 N」模板拆分
function trHelp(s){
  if(s==null) return s;
  if(LANG==='en'){
    if(I18N.hasOwnProperty(s)) return I18N[s];
    const m=s.match(/^数字键 (\d) 的自定义功能/);
    if(m) return 'Key '+m[1]+' custom function (mappable to side keys / shortcuts).';
    return s;
  }
  if(I18N_EN2ZH.hasOwnProperty(s)) return I18N_EN2ZH[s];
  const m=s.match(/^Key (\d) custom function/);
  if(m) return '数字键 '+m[1]+' 的自定义功能（可映射到侧键/快捷功能）。';
  return s;
}

// 反向映射：English → 中文（用于切回中文时把已翻译的文本还原）
const I18N_EN2ZH={};
for(const k in I18N){ if(I18N[k]!==k) I18N_EN2ZH[I18N[k]]=k; }

// 遍历静态 DOM：文本节点整体匹配则替换；data-i18n / data-i18n-html 属性显式替换
function applyStaticLang(){
  document.documentElement.lang = LANG==='en'?'en':'zh-CN';
  const walker=document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
  const nodes=[];
  while(walker.nextNode()) nodes.push(walker.currentNode);
  for(const n of nodes){
    const s=n.nodeValue.trim();
    if(!s) continue;
    const t=tr(s);
    if(t!==s) n.nodeValue = n.nodeValue.replace(s, t);
  }
  document.querySelectorAll('[data-i18n]').forEach(el=>{ el.textContent=tr(el.getAttribute('data-i18n')); });
  document.querySelectorAll('[data-i18n-html]').forEach(el=>{ el.innerHTML=tr(el.getAttribute('data-i18n-html')); });
  document.querySelectorAll('[data-i18n-ph]').forEach(el=>{ el.placeholder=tr(el.getAttribute('data-i18n-ph')); });
  // upg 升级模式说明（多行块，用 id 替换）
  const upgMode=document.getElementById('upgmode');
  if(upgMode){ if(LANG==='en'){ upgMode.innerHTML='<b>Enter upgrade mode:</b> turn the radio <b>OFF</b> → hold <b>PTT</b> → turn it <b>ON</b> (green LED on = bootloader) → click "Start upgrade" below.<br>'+
    'Protocol reverse-engineered from "UV88固件升级工具241209.exe" (Ido_Update): prefix <b>0x39 0x33</b>, 115200 baud, firmware 122880 bytes @ 0x08002000, <b>480 blocks × 256 bytes</b>.'; } else { upgMode.innerHTML='<b>进入升级模式：</b>对讲机<b>关机</b> → 按住 <b>PTT 键</b>不放 → <b>开机</b>（绿灯亮起，进入引导/Bootloader）→ 再点下方「开始升级」。<br>'+
    '协议逆向自「UV88固件升级工具241209.exe」（Ido_Update）：前缀 <b>0x39 0x33</b>，115200 波特率，固件 122880 字节 @ 0x08002000，共 <b>480 块 × 256 字节</b>。'; } }
  // upg 固件信息卡（data-i18n-html 未覆盖的多行块，用文本替换）
  const upgInfo=document.getElementById('upginfo');
  if(upgInfo){ if(LANG==='en'){ upgInfo.innerHTML='<div style="font-weight:600;margin-bottom:6px">📦 Embedded firmware info</div>'+
    '<div class="small" style="line-height:1.7">'+
    'Version: <b>V1.05 (extracted from upgrade tool 241209, built 2024-12-09)</b><br>'+
    'Changes: <b>firmware-side CPS responder</b> (0x34 0x52 channel, 1024 channels / 256 zones / 128 FM / 20 DTMF / GPS / Bluetooth / boot screen 4096B), <b>bootloader upgrade channel</b> (0x39 0x33, 480-block checksum = sum + 0x43).<br>'+
    'Hardware: Cortex-M3 MCU (GD32F10x-compatible, GPIO 0x5000xxxx), 18–1000 MHz transceiver, FM radio (<b>Si4732</b>), APRS/NMEA GPS consumer (ATGM336H-5N suspected), 128×64 mono LCD (special bit order).'+
    '</div>'; } else { upgInfo.innerHTML='<div style="font-weight:600;margin-bottom:6px">📦 内嵌固件版本信息</div>'+
    '<div class="small" style="line-height:1.7">'+
    '版本：<b>V1.05（升级工具 241209 内提取，构建 2024-12-09）</b><br>'+
    '更新内容：<b>写频协议固件端应答器</b>（0x34 0x52 通道，1024 信道 / 256 分区 / 128 收音机 / 20 DTMF / GPS / 蓝牙 / 开机画面 4096B），<b>引导升级通道</b>（0x39 0x33，480 块校验和 = 累加 + 0x43）。<br>'+
    '硬件：Cortex-M3 主控（GD32F10x 兼容，GPIO 0x5000xxxx），18–1000 MHz 收发，FM 收音机（<b>Si4732</b>），APRS/NMEA GPS 消费端（ATGM336H-5N 疑似），128×64 单色屏（位图位序特殊）。'+
    '</div>'; } }
}

function setLang(l){
  LANG=l;
  try{ localStorage.setItem('uv88_lang',l); }catch(e){}
  applyStaticLang();
  if(typeof buildAll==='function') buildAll();
  // 更新切换按钮高亮
  document.querySelectorAll('.langbtn').forEach(b=>b.classList.toggle('active', b.dataset.lang===l));
}
