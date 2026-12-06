using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("R6000")]
[assembly: CompilationRelaxations(8)]
[assembly: AssemblyTitle("R6000")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCopyright("Copyright © Iradio 2023")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("86513fd7-520a-40cf-bd6b-2bd36a0868ec")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.0,Profile=Client", FrameworkDisplayName = ".NET Framework 4 Client Profile")]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyVersion("1.0.0.0")]
namespace DM550_NOLCD
{
	public class NewFileForm : Form
	{
		private IContainer components = null;

		private Button btnCancel;

		private Button btnEnsure;

		private MainForm pParentWin = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.NewFileForm));
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnEnsure = new System.Windows.Forms.Button();
			base.SuspendLayout();
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlText;
			this.btnCancel.Location = new System.Drawing.Point(120, 40);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(70, 30);
			this.btnCancel.TabIndex = 21;
			this.btnCancel.Text = "取消";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			this.btnEnsure.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnEnsure.ForeColor = System.Drawing.Color.Red;
			this.btnEnsure.Location = new System.Drawing.Point(30, 40);
			this.btnEnsure.Name = "btnEnsure";
			this.btnEnsure.Size = new System.Drawing.Size(70, 30);
			this.btnEnsure.TabIndex = 20;
			this.btnEnsure.Text = "新建";
			this.btnEnsure.UseVisualStyleBackColor = true;
			this.btnEnsure.Click += new System.EventHandler(btnEnsure_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(224, 112);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnEnsure);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "NewFileForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "新建";
			base.Load += new System.EventHandler(NewFileForm_Load);
			base.ResumeLayout(false);
		}

		public NewFileForm(MainForm WinMain)
		{
			InitializeComponent();
			pParentWin = WinMain;
		}

		private void NewFileForm_Load(object sender, EventArgs e)
		{
			switch (pParentWin.flgLanguage)
			{
			case 0:
				Text = "新建";
				btnEnsure.Text = "新建";
				btnCancel.Text = "取消";
				break;
			case 1:
				Text = "新建";
				btnEnsure.Text = "新建";
				btnCancel.Text = "取消";
				break;
			case 2:
				Text = "New";
				btnEnsure.Text = "New";
				btnCancel.Text = "Cancel";
				break;
			}
		}

		private void btnEnsure_Click(object sender, EventArgs e)
		{
			pParentWin.DataToPanel(flag: false);
			pParentWin.Show();
			pParentWin.TopMost = true;
			Dispose();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			pParentWin.Show();
			pParentWin.TopMost = true;
			Dispose();
		}
	}
	public class DigitalList : Form
	{
		private MainForm pParentWin = null;

		private IContainer components = null;

		private ImageList imgList;

		private ColumnHeader columnHeader39;

		private ColumnHeader columnHeader40;

		private ColumnHeader columnHeader41;

		private ColumnHeader columnHeader42;

		private ColumnHeader columnHeader43;

		private ColumnHeader columnHeader44;

		private ColumnHeader columnHeader45;

		private ColumnHeader columnHeader46;

		private ColumnHeader columnHeader47;

		private ColumnHeader columnHeader48;

		private ColumnHeader columnHeader49;

		public ListView listDigital;

		public DigitalList(MainForm WinMain)
		{
			InitializeComponent();
			pParentWin = WinMain;
		}

		private void DigitalList_Load(object sender, EventArgs e)
		{
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.DigitalList));
			this.imgList = new System.Windows.Forms.ImageList(this.components);
			this.listDigital = new System.Windows.Forms.ListView();
			this.columnHeader39 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader40 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader41 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader42 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader43 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader44 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader45 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader46 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader47 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader48 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader49 = new System.Windows.Forms.ColumnHeader();
			base.SuspendLayout();
			this.imgList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
			this.imgList.ImageSize = new System.Drawing.Size(22, 22);
			this.imgList.TransparentColor = System.Drawing.Color.Transparent;
			this.listDigital.Alignment = System.Windows.Forms.ListViewAlignment.Left;
			this.listDigital.BackColor = System.Drawing.SystemColors.Window;
			this.listDigital.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.listDigital.Columns.AddRange(new System.Windows.Forms.ColumnHeader[11]
			{
				this.columnHeader39, this.columnHeader40, this.columnHeader41, this.columnHeader42, this.columnHeader43, this.columnHeader44, this.columnHeader45, this.columnHeader46, this.columnHeader47, this.columnHeader48,
				this.columnHeader49
			});
			this.listDigital.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.listDigital.FullRowSelect = true;
			this.listDigital.GridLines = true;
			this.listDigital.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.listDigital.LabelWrap = false;
			this.listDigital.Location = new System.Drawing.Point(0, 0);
			this.listDigital.MultiSelect = false;
			this.listDigital.Name = "listDigital";
			this.listDigital.Size = new System.Drawing.Size(942, 394);
			this.listDigital.SmallImageList = this.imgList;
			this.listDigital.TabIndex = 401;
			this.listDigital.UseCompatibleStateImageBehavior = false;
			this.listDigital.View = System.Windows.Forms.View.Details;
			this.columnHeader39.Text = "";
			this.columnHeader39.Width = 0;
			this.columnHeader40.Text = "信道号";
			this.columnHeader40.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader41.Text = "接收组列表";
			this.columnHeader41.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader41.Width = 120;
			this.columnHeader42.Text = "主呼联系人";
			this.columnHeader42.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader42.Width = 120;
			this.columnHeader43.Text = "语音加密";
			this.columnHeader43.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader43.Width = 120;
			this.columnHeader44.Text = "DMR 模式";
			this.columnHeader44.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader44.Width = 100;
			this.columnHeader45.Text = "时隙";
			this.columnHeader45.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader45.Width = 80;
			this.columnHeader46.Text = "色码";
			this.columnHeader46.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader46.Width = 80;
			this.columnHeader47.Text = "发射权限";
			this.columnHeader47.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader47.Width = 100;
			this.columnHeader48.Text = "发射限时";
			this.columnHeader48.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader48.Width = 80;
			this.columnHeader49.Text = "紧急报警";
			this.columnHeader49.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader49.Width = 80;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(974, 422);
			base.Controls.Add(this.listDigital);
			this.DoubleBuffered = true;
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "DigitalList";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "数字信道设置";
			base.Load += new System.EventHandler(DigitalList_Load);
			base.ResumeLayout(false);
		}
	}
	public class PortForm : Form
	{
		private MainForm pParentWin = null;

		private IContainer components = null;

		private Button btnCancel;

		private Button btnEnsure;

		private ComboBox cboxPort;

		public PortForm(MainForm WinMain)
		{
			InitializeComponent();
			pParentWin = WinMain;
		}

		private void PortForm_Load(object sender, EventArgs e)
		{
			switch (pParentWin.flgLanguage)
			{
			case 0:
				Text = "端口选择";
				btnEnsure.Text = "确定";
				btnCancel.Text = "取消";
				break;
			case 1:
				Text = "端口选择";
				btnEnsure.Text = "确定";
				btnCancel.Text = "取消";
				break;
			case 2:
				Text = "Comm Port";
				btnEnsure.Text = "Yes";
				btnCancel.Text = "No";
				break;
			}
			string[] portNames = SerialPort.GetPortNames();
			Array.Sort(portNames);
			cboxPort.Items.Clear();
			string[] array = portNames;
			foreach (string item in array)
			{
				cboxPort.Items.Add(item);
			}
			cboxPort.Text = pParentWin.Comm.PortName;
		}

		private void btnEnsure_Click(object sender, EventArgs e)
		{
			if (cboxPort.Text != "")
			{
				try
				{
					pParentWin.Comm.PortName = cboxPort.Text;
					pParentWin.Comm.BaudRate = 115200;
					pParentWin.Comm.DtrEnable = true;
					pParentWin.Comm.Open();
					pParentWin.Comm.Close();
					pParentWin.labCom.Text = cboxPort.Text;
					pParentWin.SaveRenewWaysToRegistry("UV98 Comm", cboxPort.Text);
				}
				catch (Exception)
				{
					if (pParentWin.flgLanguage == 0)
					{
						MessageBox.Show("串口错误！");
					}
					else if (pParentWin.flgLanguage == 1)
					{
						MessageBox.Show("串口錯誤！");
					}
					else
					{
						MessageBox.Show("Port Error!");
					}
					base.TopMost = false;
					pParentWin.TopMost = false;
				}
			}
			pParentWin.Show();
			pParentWin.TopMost = true;
			Dispose();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			if (pParentWin.Comm.IsOpen)
			{
				pParentWin.Comm.Close();
			}
			pParentWin.Show();
			pParentWin.TopMost = true;
			Dispose();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.PortForm));
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnEnsure = new System.Windows.Forms.Button();
			this.cboxPort = new System.Windows.Forms.ComboBox();
			base.SuspendLayout();
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnCancel.Location = new System.Drawing.Point(90, 75);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(55, 30);
			this.btnCancel.TabIndex = 61;
			this.btnCancel.Text = "取消";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			this.btnEnsure.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnEnsure.ForeColor = System.Drawing.Color.Black;
			this.btnEnsure.Location = new System.Drawing.Point(30, 75);
			this.btnEnsure.Name = "btnEnsure";
			this.btnEnsure.Size = new System.Drawing.Size(55, 30);
			this.btnEnsure.TabIndex = 60;
			this.btnEnsure.Text = "确定";
			this.btnEnsure.UseVisualStyleBackColor = true;
			this.btnEnsure.Click += new System.EventHandler(btnEnsure_Click);
			this.cboxPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxPort.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxPort.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxPort.FormattingEnabled = true;
			this.cboxPort.Location = new System.Drawing.Point(30, 30);
			this.cboxPort.Name = "cboxPort";
			this.cboxPort.Size = new System.Drawing.Size(116, 25);
			this.cboxPort.TabIndex = 59;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(174, 132);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnEnsure);
			base.Controls.Add(this.cboxPort);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "PortForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "端口选择";
			base.Load += new System.EventHandler(PortForm_Load);
			base.ResumeLayout(false);
		}
	}
	internal class Image
	{
		public static Bitmap ResizeImage(Bitmap bmp, int newW, int newH, int Mode)
		{
			try
			{
				Bitmap bitmap = new Bitmap(newW, newH);
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.DrawImage(bmp, new Rectangle(0, 0, newW, newH), new Rectangle(0, 0, bmp.Width, bmp.Height), GraphicsUnit.Pixel);
				graphics.Dispose();
				return bitmap;
			}
			catch
			{
				return null;
			}
		}

		public static Bitmap Cut(Bitmap b, int StartX, int StartY, int iWidth, int iHeight)
		{
			if (b == null)
			{
				return null;
			}
			int width = b.Width;
			int height = b.Height;
			if (StartX >= width || StartY >= height)
			{
				return null;
			}
			if (StartX + iWidth > width)
			{
				iWidth = width - StartX;
			}
			if (StartY + iHeight > height)
			{
				iHeight = height - StartY;
			}
			try
			{
				Bitmap bitmap = new Bitmap(iWidth, iHeight, PixelFormat.Format24bppRgb);
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.DrawImage(b, new Rectangle(0, 0, iWidth, iHeight), new Rectangle(StartX, StartY, iWidth, iHeight), GraphicsUnit.Pixel);
				graphics.Dispose();
				return bitmap;
			}
			catch
			{
				return null;
			}
		}
	}
	public class AboutForm : Form
	{
		private MainForm pParentWin = null;

		private IContainer components = null;

		private Label labCopyRight;

		private Label labVersion;

		private Label labDeviceType;

		private PictureBox pictureBox1;

		public AboutForm(MainForm WinMain)
		{
			InitializeComponent();
			pParentWin = WinMain;
		}

		private void AboutForm_Load(object sender, EventArgs e)
		{
			switch (pParentWin.flgLanguage)
			{
			case 0:
				Text = "关于";
				labDeviceType.Text = "UV88对讲机写频软件";
				labDeviceType.Location = new Point(20, 150);
				labVersion.Text = "版本号：V1.05_241125";
				labVersion.Location = new Point(20, 200);
				labCopyRight.Text = "版权所有 © 2024-2026`";
				labCopyRight.Location = new Point(20, 250);
				break;
			case 1:
				Text = "關於";
				labDeviceType.Text = "UV88對講機写频軟件";
				labDeviceType.Location = new Point(20, 150);
				labVersion.Text = "版本號：V1.05_241125";
				labVersion.Location = new Point(20, 200);
				labCopyRight.Text = "版權所有 © 2024-2026";
				labCopyRight.Location = new Point(20, 250);
				break;
			case 2:
				Text = "About";
				labDeviceType.Text = "UV88 Radio Program Software";
				labDeviceType.Location = new Point(20, 150);
				labVersion.Text = "Edition：V1.05_241125";
				labVersion.Location = new Point(20, 200);
				labCopyRight.Text = "CopyRight © 2024-2026";
				labCopyRight.Location = new Point(20, 250);
				break;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.AboutForm));
			this.labCopyRight = new System.Windows.Forms.Label();
			this.labVersion = new System.Windows.Forms.Label();
			this.labDeviceType = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.labCopyRight.AutoSize = true;
			this.labCopyRight.Font = new System.Drawing.Font("微软雅黑", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.labCopyRight.Location = new System.Drawing.Point(20, 250);
			this.labCopyRight.Name = "labCopyRight";
			this.labCopyRight.Size = new System.Drawing.Size(228, 27);
			this.labCopyRight.TabIndex = 7;
			this.labCopyRight.Text = "版权所有 © 2023-2025";
			this.labVersion.AutoSize = true;
			this.labVersion.Font = new System.Drawing.Font("微软雅黑", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.labVersion.Location = new System.Drawing.Point(21, 200);
			this.labVersion.Name = "labVersion";
			this.labVersion.Size = new System.Drawing.Size(148, 27);
			this.labVersion.TabIndex = 6;
			this.labVersion.Text = "版本号：V1.01";
			this.labDeviceType.AutoSize = true;
			this.labDeviceType.Font = new System.Drawing.Font("微软雅黑", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.labDeviceType.Location = new System.Drawing.Point(20, 150);
			this.labDeviceType.Name = "labDeviceType";
			this.labDeviceType.Size = new System.Drawing.Size(212, 27);
			this.labDeviceType.TabIndex = 5;
			this.labDeviceType.Text = "UV88 对讲机写频软件";
			this.pictureBox1.Location = new System.Drawing.Point(-3, -1);
			this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(437, 133);
			this.pictureBox1.TabIndex = 4;
			this.pictureBox1.TabStop = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(432, 328);
			base.Controls.Add(this.labCopyRight);
			base.Controls.Add(this.labVersion);
			base.Controls.Add(this.labDeviceType);
			base.Controls.Add(this.pictureBox1);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "AboutForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "关于";
			base.Load += new System.EventHandler(AboutForm_Load);
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
	public class DigitalCH : Form
	{
		private IContainer components = null;

		private Button btnOffset;

		private Button btnCancel;

		private Button btnEnsure;

		private GroupBox groupBox1;

		private Label label16;

		private ComboBox cboxTOT;

		private Label label15;

		private ComboBox cboxTXPriority;

		private Label label14;

		private ComboBox cboxPower;

		private Label label11;

		private ComboBox cboxContacts;

		private Label label12;

		private TextBox txtTxFreq;

		private NumericUpDown numOffset;

		private Label label13;

		private Label label7;

		private ComboBox cboxDMRMode;

		private GroupBox groupBox3;

		private Label label5;

		private ComboBox cboxGPList;

		private Label label4;

		private TextBox txtRxFreq;

		private Label label3;

		private Label label2;

		private Label label1;

		private ComboBox cboxScan;

		private ComboBox cboxCC;

		private TextBox textCHName;

		private Label label6;

		private ComboBox cboxDMRSlot;

		private Label label8;

		private ComboBox cboxEncrypt;

		private Label label9;

		private ComboBox cboxAlarm;

		public DigitalCH()
		{
			InitializeComponent();
		}

		private void DigitalCH_Load(object sender, EventArgs e)
		{
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.DigitalCH));
			this.btnOffset = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnEnsure = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label16 = new System.Windows.Forms.Label();
			this.cboxTOT = new System.Windows.Forms.ComboBox();
			this.label15 = new System.Windows.Forms.Label();
			this.cboxTXPriority = new System.Windows.Forms.ComboBox();
			this.label14 = new System.Windows.Forms.Label();
			this.cboxPower = new System.Windows.Forms.ComboBox();
			this.label11 = new System.Windows.Forms.Label();
			this.cboxContacts = new System.Windows.Forms.ComboBox();
			this.label12 = new System.Windows.Forms.Label();
			this.txtTxFreq = new System.Windows.Forms.TextBox();
			this.numOffset = new System.Windows.Forms.NumericUpDown();
			this.label13 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.cboxDMRMode = new System.Windows.Forms.ComboBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label5 = new System.Windows.Forms.Label();
			this.cboxGPList = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.txtRxFreq = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.cboxScan = new System.Windows.Forms.ComboBox();
			this.cboxCC = new System.Windows.Forms.ComboBox();
			this.textCHName = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.cboxDMRSlot = new System.Windows.Forms.ComboBox();
			this.label8 = new System.Windows.Forms.Label();
			this.cboxEncrypt = new System.Windows.Forms.ComboBox();
			this.label9 = new System.Windows.Forms.Label();
			this.cboxAlarm = new System.Windows.Forms.ComboBox();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numOffset).BeginInit();
			this.groupBox3.SuspendLayout();
			base.SuspendLayout();
			this.btnOffset.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.btnOffset.Location = new System.Drawing.Point(335, 265);
			this.btnOffset.Name = "btnOffset";
			this.btnOffset.Size = new System.Drawing.Size(100, 30);
			this.btnOffset.TabIndex = 477;
			this.btnOffset.Text = "偏移";
			this.btnOffset.UseVisualStyleBackColor = true;
			this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.btnCancel.Location = new System.Drawing.Point(430, 480);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(120, 30);
			this.btnCancel.TabIndex = 476;
			this.btnCancel.Text = "取消";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnEnsure.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.btnEnsure.Location = new System.Drawing.Point(220, 480);
			this.btnEnsure.Name = "btnEnsure";
			this.btnEnsure.Size = new System.Drawing.Size(120, 30);
			this.btnEnsure.TabIndex = 475;
			this.btnEnsure.Text = "确定";
			this.btnEnsure.UseVisualStyleBackColor = true;
			this.groupBox1.Controls.Add(this.label16);
			this.groupBox1.Controls.Add(this.cboxTOT);
			this.groupBox1.Controls.Add(this.label15);
			this.groupBox1.Controls.Add(this.cboxTXPriority);
			this.groupBox1.Controls.Add(this.label14);
			this.groupBox1.Controls.Add(this.cboxPower);
			this.groupBox1.Controls.Add(this.label11);
			this.groupBox1.Controls.Add(this.cboxContacts);
			this.groupBox1.Controls.Add(this.label12);
			this.groupBox1.Controls.Add(this.txtTxFreq);
			this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.groupBox1.Location = new System.Drawing.Point(450, 170);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(310, 290);
			this.groupBox1.TabIndex = 474;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "发射设置";
			this.groupBox1.Visible = false;
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label16.Location = new System.Drawing.Point(68, 197);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(79, 20);
			this.label16.TabIndex = 100;
			this.label16.Text = "发射限时：";
			this.cboxTOT.BackColor = System.Drawing.SystemColors.Window;
			this.cboxTOT.DropDownHeight = 105;
			this.cboxTOT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTOT.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxTOT.FormattingEnabled = true;
			this.cboxTOT.IntegralHeight = false;
			this.cboxTOT.Items.AddRange(new object[41]
			{
				"不限时", "15", "30", "45", "60", "75", "90", "105", "120", "135",
				"150", "165", "180", "195", "210", "225", "240", "255", "270", "285",
				"300", "315", "330", "345", "360", "375", "390", "405", "420", "435",
				"450", "465", "480", "495", "510", "525", "540", "555", "570", "585",
				"600"
			});
			this.cboxTOT.Location = new System.Drawing.Point(150, 195);
			this.cboxTOT.MaxLength = 5;
			this.cboxTOT.Name = "cboxTOT";
			this.cboxTOT.Size = new System.Drawing.Size(140, 25);
			this.cboxTOT.TabIndex = 99;
			this.cboxTOT.Visible = false;
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label15.Location = new System.Drawing.Point(68, 157);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(79, 20);
			this.label15.TabIndex = 98;
			this.label15.Text = "发射权限：";
			this.cboxTXPriority.BackColor = System.Drawing.SystemColors.Window;
			this.cboxTXPriority.DropDownHeight = 105;
			this.cboxTXPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTXPriority.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxTXPriority.FormattingEnabled = true;
			this.cboxTXPriority.IntegralHeight = false;
			this.cboxTXPriority.Items.AddRange(new object[3] { "不禁发", "载波匹配禁发", "亚音匹配禁发" });
			this.cboxTXPriority.Location = new System.Drawing.Point(150, 155);
			this.cboxTXPriority.MaxLength = 5;
			this.cboxTXPriority.Name = "cboxTXPriority";
			this.cboxTXPriority.Size = new System.Drawing.Size(140, 25);
			this.cboxTXPriority.TabIndex = 97;
			this.cboxTXPriority.Visible = false;
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label14.Location = new System.Drawing.Point(68, 117);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(79, 20);
			this.label14.TabIndex = 96;
			this.label14.Text = "发射功率：";
			this.cboxPower.BackColor = System.Drawing.SystemColors.Window;
			this.cboxPower.DropDownHeight = 105;
			this.cboxPower.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxPower.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxPower.FormattingEnabled = true;
			this.cboxPower.IntegralHeight = false;
			this.cboxPower.Items.AddRange(new object[2] { "高功率", "低功率" });
			this.cboxPower.Location = new System.Drawing.Point(150, 115);
			this.cboxPower.MaxLength = 5;
			this.cboxPower.Name = "cboxPower";
			this.cboxPower.Size = new System.Drawing.Size(140, 25);
			this.cboxPower.TabIndex = 95;
			this.cboxPower.Visible = false;
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label11.Location = new System.Drawing.Point(53, 78);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(93, 20);
			this.label11.TabIndex = 94;
			this.label11.Text = "呼叫联系人：";
			this.cboxContacts.BackColor = System.Drawing.SystemColors.Window;
			this.cboxContacts.DropDownHeight = 105;
			this.cboxContacts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxContacts.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxContacts.FormattingEnabled = true;
			this.cboxContacts.IntegralHeight = false;
			this.cboxContacts.Items.AddRange(new object[261]
			{
				"无", "67.0", "69.3", "71.9", "74.4", "77.0", "79.7", "82.5", "85.4", "88.5",
				"91.5", "94.8", "97.4", "100.0", "103.5", "107.2", "110.9", "114.8", "118.8", "123.0",
				"127.3", "131.8", "136.5", "141.3", "146.2", "151.4", "156.7", "159.8", "162.2", "165.5",
				"167.9", "171.3", "173.8", "177.3", "179.9", "183.5", "186.2", "189.9", "192.8", "196.6",
				"199.5", "203.5", "206.5", "210.7", "218.1", "225.7", "229.1", "233.6", "241.8", "250.3",
				"254.1", "D023N", "D025N", "D026N", "D031N", "D032N", "D036N", "D043N", "D047N", "D051N",
				"D053N", "D054N", "D065N", "D071N", "D072N", "D073N", "D074N", "D114N", "D115N", "D116N",
				"D122N", "D125N", "D131N", "D132N", "D134N", "D143N", "D145N", "D152N", "D155N", "D156N",
				"D162N", "D165N", "D172N", "D174N", "D205N", "D212N", "D223N", "D225N", "D226N", "D243N",
				"D244N", "D245N", "D246N", "D251N", "D252N", "D255N", "D261N", "D263N", "D265N", "D266N",
				"D271N", "D274N", "D306N", "D311N", "D315N", "D325N", "D331N", "D332N", "D343N", "D346N",
				"D351N", "D356N", "D364N", "D365N", "D371N", "D411N", "D412N", "D413N", "D423N", "D431N",
				"D432N", "D445N", "D446N", "D452N", "D454N", "D455N", "D462N", "D464N", "D465N", "D466N",
				"D503N", "D506N", "D516N", "D523N", "D526N", "D532N", "D546N", "D565N", "D606N", "D612N",
				"D624N", "D627N", "D631N", "D632N", "D645N", "D654N", "D662N", "D664N", "D703N", "D712N",
				"D723N", "D731N", "D732N", "D734N", "D743N", "D754N", "D023I", "D025I", "D026I", "D031I",
				"D032I", "D036I", "D043I", "D047I", "D051I", "D053I", "D054I", "D065I", "D071I", "D072I",
				"D073I", "D074I", "D114I", "D115I", "D116I", "D122I", "D125I", "D131I", "D132I", "D134I",
				"D143I", "D145I", "D152I", "D155I", "D156I", "D162I", "D165I", "D172I", "D174I", "D205I",
				"D212I", "D223I", "D225I", "D226I", "D243I", "D244I", "D245I", "D246I", "D251I", "D252I",
				"D255I", "D261I", "D263I", "D265I", "D266I", "D271I", "D274I", "D306I", "D311I", "D315I",
				"D325I", "D331I", "D332I", "D343I", "D346I", "D351I", "D356I", "D364I", "D365I", "D371I",
				"D411I", "D412I", "D413I", "D423I", "D431I", "D432I", "D445I", "D446I", "D452I", "D454I",
				"D455I", "D462I", "D464I", "D465I", "D466I", "D503I", "D506I", "D516I", "D523I", "D526I",
				"D532I", "D546I", "D565I", "D606I", "D612I", "D624I", "D627I", "D631I", "D632I", "D645I",
				"D654I", "D662I", "D664I", "D703I", "D712I", "D723I", "D731I", "D732I", "D734I", "D743I",
				"D754I"
			});
			this.cboxContacts.Location = new System.Drawing.Point(150, 75);
			this.cboxContacts.MaxLength = 5;
			this.cboxContacts.Name = "cboxContacts";
			this.cboxContacts.Size = new System.Drawing.Size(140, 25);
			this.cboxContacts.TabIndex = 93;
			this.cboxContacts.Visible = false;
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label12.Location = new System.Drawing.Point(68, 36);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(79, 20);
			this.label12.TabIndex = 92;
			this.label12.Text = "发射频率：";
			this.txtTxFreq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTxFreq.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.txtTxFreq.Location = new System.Drawing.Point(150, 35);
			this.txtTxFreq.MaxLength = 9;
			this.txtTxFreq.Multiline = true;
			this.txtTxFreq.Name = "txtTxFreq";
			this.txtTxFreq.Size = new System.Drawing.Size(140, 24);
			this.txtTxFreq.TabIndex = 77;
			this.txtTxFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtTxFreq.Visible = false;
			this.numOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numOffset.DecimalPlaces = 5;
			this.numOffset.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numOffset.Increment = new decimal(new int[4] { 1, 0, 0, 327680 });
			this.numOffset.Location = new System.Drawing.Point(330, 230);
			this.numOffset.Maximum = new decimal(new int[4] { 80, 0, 0, 0 });
			this.numOffset.Minimum = new decimal(new int[4] { 80, 0, 0, -2147483648 });
			this.numOffset.Name = "numOffset";
			this.numOffset.Size = new System.Drawing.Size(110, 25);
			this.numOffset.TabIndex = 473;
			this.numOffset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label13.Location = new System.Drawing.Point(330, 200);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(114, 20);
			this.label13.TabIndex = 472;
			this.label13.Text = "频率偏移(MHz) :";
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label7.Location = new System.Drawing.Point(508, 27);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(89, 20);
			this.label7.TabIndex = 465;
			this.label7.Text = "DMR 模式：";
			this.cboxDMRMode.BackColor = System.Drawing.SystemColors.Window;
			this.cboxDMRMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxDMRMode.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxDMRMode.FormattingEnabled = true;
			this.cboxDMRMode.Items.AddRange(new object[2] { "添加", "移除" });
			this.cboxDMRMode.Location = new System.Drawing.Point(600, 25);
			this.cboxDMRMode.Name = "cboxDMRMode";
			this.cboxDMRMode.Size = new System.Drawing.Size(160, 25);
			this.cboxDMRMode.TabIndex = 464;
			this.cboxDMRMode.Visible = false;
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.cboxGPList);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.txtRxFreq);
			this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.groupBox3.Location = new System.Drawing.Point(10, 170);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(310, 290);
			this.groupBox3.TabIndex = 461;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "接收设置";
			this.groupBox3.Visible = false;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label5.Location = new System.Drawing.Point(53, 78);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(93, 20);
			this.label5.TabIndex = 94;
			this.label5.Text = "接收组列表：";
			this.cboxGPList.BackColor = System.Drawing.SystemColors.Window;
			this.cboxGPList.DropDownHeight = 105;
			this.cboxGPList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxGPList.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxGPList.FormattingEnabled = true;
			this.cboxGPList.IntegralHeight = false;
			this.cboxGPList.Items.AddRange(new object[1] { "无" });
			this.cboxGPList.Location = new System.Drawing.Point(150, 75);
			this.cboxGPList.MaxLength = 5;
			this.cboxGPList.Name = "cboxGPList";
			this.cboxGPList.Size = new System.Drawing.Size(140, 25);
			this.cboxGPList.TabIndex = 93;
			this.cboxGPList.Visible = false;
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label4.Location = new System.Drawing.Point(68, 36);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(79, 20);
			this.label4.TabIndex = 92;
			this.label4.Text = "接收频率：";
			this.txtRxFreq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtRxFreq.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.txtRxFreq.Location = new System.Drawing.Point(150, 35);
			this.txtRxFreq.MaxLength = 9;
			this.txtRxFreq.Multiline = true;
			this.txtRxFreq.Name = "txtRxFreq";
			this.txtRxFreq.Size = new System.Drawing.Size(140, 24);
			this.txtRxFreq.TabIndex = 77;
			this.txtRxFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtRxFreq.Visible = false;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label3.Location = new System.Drawing.Point(78, 132);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(79, 20);
			this.label3.TabIndex = 460;
			this.label3.Text = "扫描添加：";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label2.Location = new System.Drawing.Point(106, 62);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(51, 20);
			this.label2.TabIndex = 459;
			this.label2.Text = "色码：";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label1.Location = new System.Drawing.Point(78, 26);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(79, 20);
			this.label1.TabIndex = 458;
			this.label1.Text = "信道名称：";
			this.cboxScan.BackColor = System.Drawing.SystemColors.Window;
			this.cboxScan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxScan.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxScan.FormattingEnabled = true;
			this.cboxScan.Items.AddRange(new object[2] { "添加", "移除" });
			this.cboxScan.Location = new System.Drawing.Point(160, 130);
			this.cboxScan.Name = "cboxScan";
			this.cboxScan.Size = new System.Drawing.Size(160, 25);
			this.cboxScan.TabIndex = 457;
			this.cboxScan.Visible = false;
			this.cboxCC.BackColor = System.Drawing.SystemColors.Window;
			this.cboxCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxCC.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxCC.FormattingEnabled = true;
			this.cboxCC.Items.AddRange(new object[2] { "添加", "移除" });
			this.cboxCC.Location = new System.Drawing.Point(160, 60);
			this.cboxCC.Name = "cboxCC";
			this.cboxCC.Size = new System.Drawing.Size(160, 25);
			this.cboxCC.TabIndex = 456;
			this.cboxCC.Visible = false;
			this.textCHName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textCHName.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.textCHName.Location = new System.Drawing.Point(160, 25);
			this.textCHName.MaxLength = 16;
			this.textCHName.Multiline = true;
			this.textCHName.Name = "textCHName";
			this.textCHName.Size = new System.Drawing.Size(160, 24);
			this.textCHName.TabIndex = 455;
			this.textCHName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textCHName.Visible = false;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label6.Location = new System.Drawing.Point(508, 62);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(89, 20);
			this.label6.TabIndex = 479;
			this.label6.Text = "DMR 时隙：";
			this.cboxDMRSlot.BackColor = System.Drawing.SystemColors.Window;
			this.cboxDMRSlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxDMRSlot.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxDMRSlot.FormattingEnabled = true;
			this.cboxDMRSlot.Items.AddRange(new object[2] { "添加", "移除" });
			this.cboxDMRSlot.Location = new System.Drawing.Point(600, 60);
			this.cboxDMRSlot.Name = "cboxDMRSlot";
			this.cboxDMRSlot.Size = new System.Drawing.Size(160, 25);
			this.cboxDMRSlot.TabIndex = 478;
			this.cboxDMRSlot.Visible = false;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label8.Location = new System.Drawing.Point(78, 97);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(79, 20);
			this.label8.TabIndex = 481;
			this.label8.Text = "语音加密：";
			this.cboxEncrypt.BackColor = System.Drawing.SystemColors.Window;
			this.cboxEncrypt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxEncrypt.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxEncrypt.FormattingEnabled = true;
			this.cboxEncrypt.Items.AddRange(new object[2] { "添加", "移除" });
			this.cboxEncrypt.Location = new System.Drawing.Point(160, 95);
			this.cboxEncrypt.Name = "cboxEncrypt";
			this.cboxEncrypt.Size = new System.Drawing.Size(160, 25);
			this.cboxEncrypt.TabIndex = 480;
			this.cboxEncrypt.Visible = false;
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label9.Location = new System.Drawing.Point(490, 97);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(107, 20);
			this.label9.TabIndex = 483;
			this.label9.Text = "紧急报警系统：";
			this.cboxAlarm.BackColor = System.Drawing.SystemColors.Window;
			this.cboxAlarm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxAlarm.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.cboxAlarm.FormattingEnabled = true;
			this.cboxAlarm.Items.AddRange(new object[2] { "添加", "移除" });
			this.cboxAlarm.Location = new System.Drawing.Point(600, 95);
			this.cboxAlarm.Name = "cboxAlarm";
			this.cboxAlarm.Size = new System.Drawing.Size(160, 25);
			this.cboxAlarm.TabIndex = 482;
			this.cboxAlarm.Visible = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(794, 532);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.cboxAlarm);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.cboxEncrypt);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.cboxDMRSlot);
			base.Controls.Add(this.btnOffset);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnEnsure);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.numOffset);
			base.Controls.Add(this.label13);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.cboxDMRMode);
			base.Controls.Add(this.groupBox3);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.cboxScan);
			base.Controls.Add(this.cboxCC);
			base.Controls.Add(this.textCHName);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.Name = "DigitalCH";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "数字信道 - 001";
			base.Load += new System.EventHandler(DigitalCH_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numOffset).EndInit();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
	public class WriteForm : Form
	{
		private MainForm pParentWin = null;

		private IContainer components = null;

		private CheckBox chboxWrite;

		public ProgressBar prgWrite;

		private Button btnCancel;

		private Button btnWrite;

		private System.Windows.Forms.Timer CommWTimer;

		public WriteForm(MainForm WinMain)
		{
			InitializeComponent();
			pParentWin = WinMain;
		}

		private void WriteForm_Load(object sender, EventArgs e)
		{
			chboxWrite.CheckState = CheckState.Checked;
			switch (pParentWin.flgLanguage)
			{
			case 0:
				Text = "写入";
				btnWrite.Text = "写入";
				btnCancel.Text = "取消";
				chboxWrite.Text = "写入完成后关闭此窗口？";
				break;
			case 1:
				Text = "寫入";
				btnWrite.Text = "寫入";
				btnCancel.Text = "取消";
				chboxWrite.Text = "寫入完成后關閉此窗口？";
				break;
			case 2:
				Text = "Write Information";
				btnWrite.Text = "Write";
				btnCancel.Text = "Cancel";
				chboxWrite.Text = "Close after completed?";
				break;
			}
			pParentWin.maxWriteProgress = 184;
			if (pParentWin.flagFollow1)
			{
				pParentWin.maxWriteProgress = 185;
			}
			prgWrite.Maximum = pParentWin.maxWriteProgress;
		}

		private void btnWrite_Click(object sender, EventArgs e)
		{
			btnWrite.Enabled = false;
			if (!pParentWin.Comm.IsOpen)
			{
				try
				{
					pParentWin.Comm.Open();
				}
				catch (Exception)
				{
					if (pParentWin.flgLanguage == 0)
					{
						MessageBox.Show("端口打开失败！");
					}
					else if (pParentWin.flgLanguage == 0)
					{
						MessageBox.Show("端口打開失敗！");
					}
					else
					{
						MessageBox.Show("Port Error!");
					}
					pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
					if (pParentWin.Comm.IsOpen)
					{
						pParentWin.Comm.Close();
					}
					pParentWin.Show();
					pParentWin.TopMost = true;
					CommWTimer.Enabled = false;
					Dispose();
					return;
				}
			}
			prgWrite.Value = 0;
			CommWTimer.Enabled = false;
			pParentWin.cntProgress = 0;
			pParentWin.cntComTimer = 0;
			pParentWin.flgComState = 3;
			pParentWin.addrFlash = 0;
			pParentWin.cntRecv = 0;
			pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
			pParentWin.Comm.DataReceived += pParentWin.Comm_DataReceived;
			pParentWin.flgConnect = true;
			pParentWin.flgWriteASK = true;
			pParentWin.flgCommCompleted = false;
			pParentWin.Comm.DiscardOutBuffer();
			pParentWin.Comm.DiscardInBuffer();
			CommWTimer.Enabled = true;
			pParentWin.ASKLenth = 1;
			pParentWin.Comm.ReceivedBytesThreshold = 1;
			pParentWin.Comm.Write(pParentWin.bufCmdConnect, 0, pParentWin.bufCmdConnect.Length);
			Thread.Sleep(200);
			if (pParentWin.flgConnect)
			{
				pParentWin.cntRecv = 0;
				pParentWin.Comm.DiscardOutBuffer();
				pParentWin.Comm.DiscardInBuffer();
				pParentWin.ASKLenth = 1;
				pParentWin.Comm.ReceivedBytesThreshold = 1;
				pParentWin.Comm.Write(pParentWin.bufCmdConnect, 0, pParentWin.bufCmdConnect.Length);
				Thread.Sleep(200);
			}
			if (pParentWin.flgConnect)
			{
				pParentWin.cntRecv = 0;
				pParentWin.Comm.DiscardOutBuffer();
				pParentWin.Comm.DiscardInBuffer();
				pParentWin.ASKLenth = 1;
				pParentWin.Comm.ReceivedBytesThreshold = 1;
				pParentWin.Comm.Write(pParentWin.bufCmdConnect, 0, pParentWin.bufCmdConnect.Length);
				Thread.Sleep(200);
			}
			if (pParentWin.flgConnect)
			{
				if (pParentWin.flgLanguage == 0)
				{
					MessageBox.Show("通信错误！");
				}
				else if (pParentWin.flgLanguage == 1)
				{
					MessageBox.Show("通信錯誤！");
				}
				else
				{
					MessageBox.Show("Communication Error!");
				}
				pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
				pParentWin.Comm.Close();
			}
			btnWrite.Enabled = true;
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
			if (pParentWin.Comm.IsOpen)
			{
				pParentWin.Comm.Close();
			}
			pParentWin.Show();
			pParentWin.TopMost = true;
			CommWTimer.Enabled = false;
			Dispose();
		}

		private void chboxWrite_CheckedChanged(object sender, EventArgs e)
		{
			if (chboxWrite.CheckState == CheckState.Checked)
			{
				pParentWin.flgCloseWrite = true;
			}
			else
			{
				pParentWin.flgCloseWrite = false;
			}
		}

		private void CommWTimer_Tick(object sender, EventArgs e)
		{
			if (!pParentWin.flgCommCompleted && pParentWin.Comm.IsOpen)
			{
				pParentWin.cntComTimer++;
				prgWrite.Value = pParentWin.cntProgress;
				if (pParentWin.cntComTimer > 1000)
				{
					pParentWin.flgCommCompleted = true;
					pParentWin.cntComTimer = 0;
					pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
					pParentWin.Comm.Close();
				}
			}
			else
			{
				pParentWin.cntProgress = 0;
				pParentWin.cntComTimer = 0;
			}
		}

		private void WriteForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
			if (pParentWin.Comm.IsOpen)
			{
				pParentWin.Comm.Close();
			}
			pParentWin.Show();
			pParentWin.TopMost = true;
			CommWTimer.Enabled = false;
			Dispose();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.WriteForm));
			this.chboxWrite = new System.Windows.Forms.CheckBox();
			this.prgWrite = new System.Windows.Forms.ProgressBar();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnWrite = new System.Windows.Forms.Button();
			this.CommWTimer = new System.Windows.Forms.Timer(this.components);
			base.SuspendLayout();
			this.chboxWrite.AutoSize = true;
			this.chboxWrite.Checked = true;
			this.chboxWrite.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chboxWrite.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.chboxWrite.Location = new System.Drawing.Point(54, 76);
			this.chboxWrite.Name = "chboxWrite";
			this.chboxWrite.Size = new System.Drawing.Size(182, 24);
			this.chboxWrite.TabIndex = 50;
			this.chboxWrite.Text = "写入完成后关闭此窗口？";
			this.chboxWrite.UseVisualStyleBackColor = true;
			this.chboxWrite.CheckedChanged += new System.EventHandler(chboxWrite_CheckedChanged);
			this.prgWrite.Location = new System.Drawing.Point(-5, 110);
			this.prgWrite.Maximum = 185;
			this.prgWrite.Name = "prgWrite";
			this.prgWrite.Size = new System.Drawing.Size(310, 25);
			this.prgWrite.TabIndex = 49;
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnCancel.Location = new System.Drawing.Point(160, 30);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(80, 30);
			this.btnCancel.TabIndex = 48;
			this.btnCancel.Text = "取消";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			this.btnWrite.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnWrite.Location = new System.Drawing.Point(50, 30);
			this.btnWrite.Name = "btnWrite";
			this.btnWrite.Size = new System.Drawing.Size(80, 30);
			this.btnWrite.TabIndex = 47;
			this.btnWrite.Text = "写入";
			this.btnWrite.UseVisualStyleBackColor = true;
			this.btnWrite.Click += new System.EventHandler(btnWrite_Click);
			this.CommWTimer.Tick += new System.EventHandler(CommWTimer_Tick);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(304, 132);
			base.Controls.Add(this.chboxWrite);
			base.Controls.Add(this.prgWrite);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnWrite);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "WriteForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "写入";
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(WriteForm_FormClosed);
			base.Load += new System.EventHandler(WriteForm_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
	public class ReadForm : Form
	{
		private IContainer components = null;

		public Label labread;

		private Button btnCancel;

		private Button btnRead;

		private System.Windows.Forms.Timer CommRTimer;

		public ProgressBar prgRead;

		private MainForm pParentWin = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.ReadForm));
			this.labread = new System.Windows.Forms.Label();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnRead = new System.Windows.Forms.Button();
			this.CommRTimer = new System.Windows.Forms.Timer(this.components);
			this.prgRead = new System.Windows.Forms.ProgressBar();
			base.SuspendLayout();
			this.labread.AutoSize = true;
			this.labread.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.labread.ForeColor = System.Drawing.Color.FromArgb(0, 192, 0);
			this.labread.Location = new System.Drawing.Point(36, 66);
			this.labread.Name = "labread";
			this.labread.Size = new System.Drawing.Size(233, 19);
			this.labread.TabIndex = 46;
			this.labread.Text = "读取完成，正在加载数据，请稍候！";
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnCancel.Location = new System.Drawing.Point(160, 30);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(80, 30);
			this.btnCancel.TabIndex = 45;
			this.btnCancel.Text = "取消";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			this.btnRead.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.btnRead.Location = new System.Drawing.Point(50, 30);
			this.btnRead.Name = "btnRead";
			this.btnRead.Size = new System.Drawing.Size(80, 30);
			this.btnRead.TabIndex = 44;
			this.btnRead.Text = "读取";
			this.btnRead.UseVisualStyleBackColor = true;
			this.btnRead.Click += new System.EventHandler(btnRead_Click);
			this.CommRTimer.Tick += new System.EventHandler(CommRTimer_Tick);
			this.prgRead.Location = new System.Drawing.Point(-2, 93);
			this.prgRead.Maximum = 184;
			this.prgRead.Name = "prgRead";
			this.prgRead.Size = new System.Drawing.Size(310, 25);
			this.prgRead.TabIndex = 47;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(304, 117);
			base.Controls.Add(this.prgRead);
			base.Controls.Add(this.labread);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnRead);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ReadForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "读取";
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(ReadForm_FormClosed);
			base.Load += new System.EventHandler(ReadForm_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		public ReadForm(MainForm WinMain)
		{
			InitializeComponent();
			pParentWin = WinMain;
		}

		private void ReadForm_Load(object sender, EventArgs e)
		{
			labread.Visible = false;
			switch (pParentWin.flgLanguage)
			{
			case 0:
				Text = "读频";
				btnRead.Text = "读取";
				btnCancel.Text = "取消";
				labread.Text = "读频完成，正在加载数据，请稍候！";
				break;
			case 1:
				Text = "讀取";
				btnRead.Text = "讀取";
				btnCancel.Text = "取消";
				labread.Text = "讀取完成，正在加載數據，請稍後";
				break;
			case 2:
				Text = "Read Information";
				btnRead.Text = "Read";
				btnCancel.Text = "Cancel";
				labread.Text = "Completed! Loading data！";
				break;
			}
		}

		private void btnRead_Click(object sender, EventArgs e)
		{
			btnRead.Enabled = false;
			if (!pParentWin.Comm.IsOpen)
			{
				try
				{
					pParentWin.Comm.Open();
				}
				catch (Exception)
				{
					if (pParentWin.flgLanguage == 0)
					{
						MessageBox.Show("端口打开失败！");
					}
					else if (pParentWin.flgLanguage == 1)
					{
						MessageBox.Show("端口打開失敗！");
					}
					else
					{
						MessageBox.Show("Port Error!");
					}
					pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
					if (pParentWin.Comm.IsOpen)
					{
						pParentWin.Comm.Close();
					}
					pParentWin.Show();
					pParentWin.TopMost = true;
					CommRTimer.Enabled = false;
					Dispose();
					return;
				}
			}
			prgRead.Value = 0;
			CommRTimer.Enabled = false;
			pParentWin.cntProgress = 0;
			pParentWin.cntComTimer = 0;
			pParentWin.flgComState = 2;
			pParentWin.addrFlash = 0;
			pParentWin.cntRecv = 0;
			pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
			pParentWin.Comm.DataReceived += pParentWin.Comm_DataReceived;
			pParentWin.flgConnect = true;
			pParentWin.flgWriteASK = true;
			pParentWin.flgCommCompleted = false;
			pParentWin.Comm.DiscardOutBuffer();
			pParentWin.Comm.DiscardInBuffer();
			CommRTimer.Enabled = true;
			pParentWin.ASKLenth = 1;
			pParentWin.Comm.ReceivedBytesThreshold = 1;
			pParentWin.Comm.Write(pParentWin.bufCmdConnect, 0, pParentWin.bufCmdConnect.Length);
			Thread.Sleep(200);
			if (pParentWin.flgConnect)
			{
				pParentWin.cntRecv = 0;
				pParentWin.Comm.DiscardOutBuffer();
				pParentWin.Comm.DiscardInBuffer();
				pParentWin.ASKLenth = 1;
				pParentWin.Comm.ReceivedBytesThreshold = 1;
				pParentWin.Comm.Write(pParentWin.bufCmdConnect, 0, pParentWin.bufCmdConnect.Length);
				Thread.Sleep(200);
			}
			if (pParentWin.flgConnect)
			{
				pParentWin.cntRecv = 0;
				pParentWin.Comm.DiscardOutBuffer();
				pParentWin.Comm.DiscardInBuffer();
				pParentWin.ASKLenth = 1;
				pParentWin.Comm.ReceivedBytesThreshold = 1;
				pParentWin.Comm.Write(pParentWin.bufCmdConnect, 0, pParentWin.bufCmdConnect.Length);
				Thread.Sleep(200);
			}
			if (pParentWin.flgConnect)
			{
				if (pParentWin.flgLanguage == 0)
				{
					MessageBox.Show("通信错误！");
				}
				else if (pParentWin.flgLanguage == 1)
				{
					MessageBox.Show("通信錯誤！");
				}
				else
				{
					MessageBox.Show("Communication Error!");
				}
				pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
				pParentWin.Comm.Close();
			}
			btnRead.Enabled = true;
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
			if (pParentWin.Comm.IsOpen)
			{
				pParentWin.Comm.Close();
			}
			pParentWin.Show();
			pParentWin.TopMost = true;
			Dispose();
		}

		private void CommRTimer_Tick(object sender, EventArgs e)
		{
			if (!pParentWin.flgCommCompleted && pParentWin.Comm.IsOpen)
			{
				pParentWin.cntComTimer++;
				prgRead.Value = pParentWin.cntProgress;
				int bytesToRead = pParentWin.Comm.BytesToRead;
				if (pParentWin.cntComTimer > 1000)
				{
					pParentWin.flgCommCompleted = true;
					pParentWin.cntComTimer = 0;
					pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
					pParentWin.Comm.Close();
				}
			}
			else
			{
				pParentWin.cntProgress = 0;
				pParentWin.cntComTimer = 0;
			}
		}

		private void ReadForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			pParentWin.Comm.DataReceived -= pParentWin.Comm_DataReceived;
			if (pParentWin.Comm.IsOpen)
			{
				pParentWin.Comm.Close();
			}
			pParentWin.Show();
			pParentWin.TopMost = true;
			CommRTimer.Enabled = false;
			Dispose();
		}
	}
	public class MainForm : Form
	{
		private IContainer components = null;

		private MenuStrip menuStrip;

		private ToolStripMenuItem mbtnFile;

		private ToolStripMenuItem mbtnNew;

		private ToolStripMenuItem mbtnOpen;

		private ToolStripMenuItem mbtnSave;

		private ToolStripSeparator toolStripSeparator5;

		private ToolStripMenuItem mbtnExit;

		private ToolStripMenuItem mbtnProgram;

		private ToolStripMenuItem mbtnRead;

		private ToolStripMenuItem mbtnWrite;

		private ToolStripSeparator toolStripSeparator1;

		private ToolStripMenuItem mbtnPort;

		private ToolStripMenuItem mbtnLanguage;

		private ToolStripMenuItem mbtnCN;

		private ToolStripMenuItem mbtnEN;

		private ToolStripMenuItem mbtnHelp;

		private ToolStripMenuItem mbtnAbout;

		private System.Windows.Forms.Timer TimerMove;

		private StatusStrip statusStrip;

		private ToolStripStatusLabel labPort;

		public ToolStripStatusLabel labCom;

		private ToolStripStatusLabel labInsert1;

		private ToolStripStatusLabel toolStripStatusLabel7;

		private ToolStripStatusLabel labDate;

		private ToolStripStatusLabel toolStripStatusLabel1;

		private ToolStripStatusLabel labCompany;

		private System.Windows.Forms.Timer timer1;

		private ImageList imgList;

		private TabControl tabControl1;

		private ToolStrip toolStrip;

		private ToolStripButton tbtnNew;

		private ToolStripButton tbtnOpen;

		private ToolStripButton tbtnSave;

		private ToolStripSeparator toolStripSeparator2;

		private ToolStripButton tbtnRead;

		private ToolStripButton tbtnWrite;

		private ToolStripSeparator toolStripSeparator4;

		private ToolStripButton tbtnPort;

		private ToolStripSeparator toolStripSeparator3;

		private ToolStripButton tbtnAbout;

		private ToolStripMenuItem mbtnCNT;

		private TabPage tabPage7;

		private TextBox textCHName;

		private TextBox txtTxFreq;

		private TextBox txtRxFreq;

		private ComboBox cboxScan;

		private ComboBox cboxPower;

		private TabPage tabPage4;

		private TabPage tabPage1;

		private TextBox txtNew;

		private Label label20;

		private CheckBox chboxChangePW;

		private Label label24;

		private TextBox txtOld;

		private Label label29;

		private Label label28;

		private TextBox txtName;

		private Label label4;

		private PictureBox PIC_CH_CN;

		private PictureBox PIC_CH_CNT;

		private Label label3;

		private ComboBox cboxVoicePrompt;

		private ComboBox cboxSaveMode;

		private Label label9;

		private ComboBox cboxKeyBeep;

		private Label label2;

		private ComboBox cboxKeyLock;

		private Label label23;

		private ComboBox cboxLockTimer;

		private Label label22;

		private PictureBox PIC_CH_EN;

		private ListView listChannel;

		private ColumnHeader columnHeader1;

		private ColumnHeader columnHeader2;

		private ColumnHeader columnHeader3;

		private ColumnHeader columnHeader4;

		private ColumnHeader columnHeader5;

		private ColumnHeader columnHeader6;

		private ColumnHeader columnHeader7;

		private ColumnHeader columnHeader8;

		private ColumnHeader columnHeader9;

		private ComboBox cboxScanReturn;

		private Label label55;

		private ComboBox cboxScanDir;

		private Label label54;

		private ComboBox cboxScanMode;

		private Label label53;

		private ComboBox cboxStep;

		private Label label52;

		private ComboBox cboxMenuTimer;

		private Label label26;

		private ComboBox cboxLEDTimer;

		private Label label25;

		private GroupBox GrpBasic_1;

		private TabPage tabPage6;

		private TabPage tabPage9;

		private Label label67;

		private ComboBox cboxFMStandby;

		private Label label65;

		private TabPage tabPage10;

		private ComboBox cboxSendDuration;

		private Label label88;

		private NumericUpDown numDecodeTH;

		private NumericUpDown numDTMFGain;

		private Label label89;

		private Label label90;

		private ComboBox cboxDTMFDis;

		private Label label91;

		private ComboBox cboxSendInterval;

		private ComboBox cboxSendDelay;

		private ComboBox cboxSendSelect;

		private Label label92;

		private ComboBox cboxSendMode;

		private Label label93;

		private Label label94;

		private Label label95;

		private TabPage tabPage8;

		private GroupBox GrpSelectCH;

		private Button btnRemoveCH;

		private Button btnAddCH;

		private ListView ListZoneChecked;

		private ColumnHeader columnHeader13;

		private ColumnHeader columnHeader14;

		private ColumnHeader columnHeader15;

		private GroupBox GrpZone;

		private ListView listZone;

		private ColumnHeader columnHeader35;

		private ColumnHeader columnHeader36;

		private ColumnHeader columnHeader37;

		private GroupBox GrpFMFreq;

		private TabPage tabPage3;

		private GroupBox GrpLockRange;

		private Label label145;

		private Label label146;

		private ComboBox cboxLock4;

		private Label label147;

		private NumericUpDown numEnd4;

		private NumericUpDown numStart4;

		private Label label142;

		private Label label143;

		private ComboBox cboxLock3;

		private Label label144;

		private NumericUpDown numEnd3;

		private NumericUpDown numStart3;

		private Label label139;

		private Label label140;

		private ComboBox cboxLock2;

		private Label label141;

		private NumericUpDown numEnd2;

		private NumericUpDown numStart2;

		private Label label138;

		private Label label137;

		private ComboBox cboxLock1;

		private Label label136;

		private NumericUpDown numEnd1;

		private NumericUpDown numStart1;

		private GroupBox GrpPW;

		private GroupBox GrpID;

		private GroupBox GrpRange;

		private Label label135;

		private TextBox textBox2;

		private Label label134;

		private TextBox txtRange;

		private GroupBox GrpPowerOn;

		private Label label127;

		private TextBox txtStartPW;

		private CheckBox chboxStartPW;

		private CheckBox chboxStartBeep;

		private Label label130;

		private Label label128;

		private NumericUpDown numStartColume;

		private Label label126;

		private NumericUpDown numStartLine;

		private CheckBox chboxStartPIC;

		private CheckBox chboxStartupLab;

		private TextBox txtStart;

		private Label label151;

		private Label label150;

		private Label label149;

		private Label label148;

		private NumericUpDown numCHB;

		private NumericUpDown numZoneOfB;

		private Label label21;

		private Label label30;

		private Label label56;

		private ComboBox cboxDisModeB;

		private Label label57;

		private ComboBox cboxWorkModeB;

		private ComboBox cboxMainPTT;

		private Label label13;

		private NumericUpDown numCHA;

		private NumericUpDown numZoneOfA;

		private Label label157;

		private Label label156;

		private Label label155;

		private ComboBox cboxDisModeA;

		private Label label154;

		private ComboBox cboxWorkModeA;

		private Label label19;

		private ComboBox cboxMainRange;

		private Label label1;

		private ComboBox cboxAlarmType;

		private Label label27;

		private ComboBox cboxTalkaround;

		private ComboBox cboxDW;

		private Label label32;

		private ComboBox cboxScanDwell;

		private Label label5;

		private ComboBox cboxSaveStart;

		private Label label10;

		private Label label152;

		private ComboBox cboxTProtect;

		private ComboBox cboxTXPri;

		private Label label51;

		private TabPage tabPage5;

		private GroupBox GrpBasic_2;

		private NumericUpDown numSQ;

		private ComboBox cboxNOAA;

		private Label label172;

		private Label label171;

		private ComboBox cboxDetectRange;

		private Label label170;

		private ComboBox cboxVOXDelay;

		private Label label169;

		private Label label168;

		private ComboBox cboxVOX;

		private Label label167;

		private Label label162;

		private Label label61;

		private ComboBox cboxTXStartBeep;

		private Label label6;

		private ComboBox cboxRogerBeep;

		private Label label8;

		private NumericUpDown numTone;

		private Label label18;

		private Label label17;

		private TabPage tabPage11;

		private Label label119;

		private Label label120;

		private Label label121;

		private NumericUpDown numSecond;

		private NumericUpDown numMinute;

		private NumericUpDown numHour;

		private NumericUpDown numRXSPK;

		private NumericUpDown numTXMIC;

		private GroupBox GrpNumKey;

		private Label label181;

		private Label label182;

		private ComboBox cboxKey9;

		private ComboBox cboxKey8;

		private Label label177;

		private Label label178;

		private Label label179;

		private ComboBox cboxKey4;

		private ComboBox cboxKey5;

		private Label label180;

		private ComboBox cboxKey7;

		private ComboBox cboxKey6;

		private Label label176;

		private Label label175;

		private Label label116;

		private ComboBox cboxKey0;

		private ComboBox cboxKey1;

		private Label label115;

		private ComboBox cboxKey3;

		private ComboBox cboxKey2;

		private ColumnHeader columnHeader10;

		private ColumnHeader columnHeader11;

		private ColumnHeader columnHeader12;

		private GroupBox GrpFM;

		private ListView listFM;

		private ColumnHeader columnHeader17;

		private ColumnHeader columnHeader19;

		private ColumnHeader columnHeader20;

		private ColumnHeader columnHeader21;

		private ColumnHeader columnHeader22;

		private ColumnHeader columnHeader23;

		private ListView ListZoneUnChecked;

		private ColumnHeader columnHeader16;

		private ColumnHeader columnHeader33;

		private ColumnHeader columnHeader34;

		private GroupBox GrpDTMFCode;

		private Label labDTMF;

		private ListView listDTMF;

		private ColumnHeader columnHeader49;

		private ColumnHeader columnHeader50;

		private ColumnHeader columnHeader51;

		private ColumnHeader columnHeader52;

		private GroupBox GrpDTMFSet;

		private ComboBox cboxCalTime;

		private Label label48;

		private ComboBox cboxRemote;

		private Label label47;

		private Button btnCalTime;

		private GroupBox GrpAlarm4;

		private Label label43;

		private ComboBox cboxClock4;

		private Label label44;

		private NumericUpDown numHour4;

		private Label label45;

		private NumericUpDown numMin4;

		private GroupBox GrpAlarm3;

		private Label label40;

		private ComboBox cboxClock3;

		private Label label41;

		private NumericUpDown numHour3;

		private Label label42;

		private NumericUpDown numMin3;

		private GroupBox GrpAlarm2;

		private Label label35;

		private ComboBox cboxClock2;

		private Label label38;

		private NumericUpDown numHour2;

		private Label label39;

		private NumericUpDown numMin2;

		private GroupBox GrpAlarm1;

		private Label label34;

		private ComboBox cboxClock1;

		private Label label36;

		private NumericUpDown numHour1;

		private Label label37;

		private NumericUpDown numMin1;

		private GroupBox GrpAPO;

		private CheckBox chboxAPO;

		private Label label33;

		private TabPage tabPage12;

		private Label labExtend;

		private TabControl tabControl2;

		private TabPage tabPage14;

		private GroupBox GrpBT;

		private CheckBox chboxBTPin;

		private Label label70;

		private CheckBox chboxBT;

		private Label label69;

		private TextBox txtBTPin;

		private Label label68;

		private Label label63;

		private ComboBox cboxBTMode;

		private NumericUpDown numBTSPKGain;

		private Label label74;

		private NumericUpDown numBTMICGain;

		private Label label73;

		private Label label62;

		private TextBox txtBTName;

		private Label label72;

		private CheckBox chboxBTSPK;

		private Label label71;

		private CheckBox chboxBTMIC;

		private PictureBox PIC_CHECKED_EN;

		private PictureBox PIC_UNCHECK_EN;

		private PictureBox PIC_UNCHECK_CN;

		private PictureBox PIC_UNCHECK_CNT;

		private PictureBox PIC_CHECKED_CNT;

		private PictureBox PIC_CHECKED_CN;

		private PictureBox PIC_ZONE_CN;

		private PictureBox PIC_ZONE_CNT;

		private PictureBox PIC_ZONE_EN;

		private PictureBox PIC_FMCH_CN;

		private PictureBox PIC_DTMFCODE_EN;

		private PictureBox PIC_DTMFCODE_CN;

		private PictureBox PIC_DTMFCODE_CNT;

		private PictureBox PIC_LOCKRANGE_CN;

		private PictureBox PIC_PASSWORD_CN;

		private PictureBox PIC_NAME_CN;

		private PictureBox PIC_RANGE_CN;

		private PictureBox PIC_START_CN;

		private PictureBox PIC_BASIC_1_CN;

		private PictureBox PIC_BASIC_2_CN;

		private PictureBox PIC_KEY_2;

		private PictureBox PIC_FMSET_CN;

		private PictureBox PIC_DTMFSET_CN;

		private PictureBox PIC_CLOCK_4_CN;

		private PictureBox PIC_CLOCK_3_CN;

		private PictureBox PIC_CLOCK_2_CN;

		private PictureBox PIC_CLOCK_1_CN;

		private PictureBox PIC_APO_CN;

		private PictureBox PIC_LOCKRANGE_CNT;

		private PictureBox PIC_PASSWORD_CNT;

		private PictureBox PIC_NAME_CNT;

		private PictureBox PIC_RANGE_CNT;

		private PictureBox PIC_START_CNT;

		private PictureBox PIC_BASIC_1_CNT;

		private PictureBox PIC_BASIC_2_CNT;

		private PictureBox PIC_FMSET_CNT;

		private PictureBox PIC_DTMFSET_CNT;

		private PictureBox PIC_CLOCK_4_CNT;

		private PictureBox PIC_CLOCK_3_CNT;

		private PictureBox PIC_CLOCK_2_CNT;

		private PictureBox PIC_CLOCK_1_CNT;

		private PictureBox PIC_APO_CNT;

		private PictureBox PIC_BT_CN;

		private PictureBox PIC_BT_CNT;

		private PictureBox PIC_LOCKRANGE_EN;

		private PictureBox PIC_PASSWORD_EN;

		private PictureBox PIC_NAME_EN;

		private PictureBox PIC_RANGE_EN;

		private PictureBox PIC_START_EN;

		private PictureBox PIC_BASIC_1_EN;

		private PictureBox PIC_BASIC_2_EN;

		private PictureBox PIC_FMSET_EN;

		private PictureBox PIC_DTMFSET_EN;

		private PictureBox PIC_CLOCK_4_EN;

		private PictureBox PIC_CLOCK_3_EN;

		private PictureBox PIC_CLOCK_2_EN;

		private PictureBox PIC_CLOCK_1_EN;

		private PictureBox PIC_APO_EN;

		private PictureBox PIC_BT_EN;

		private Label label79;

		private Label label78;

		private Label label77;

		private Label label75;

		private TextBox textMuteCode;

		private ComboBox cboxTxSub;

		private ComboBox cboxRxSub;

		private ComboBox cboxCTDCSelet;

		private ComboBox cboxBand;

		private TextBox textZoneName;

		private NumericUpDown numVOXTH;

		private TextBox txtDTMFCode;

		private NumericUpDown numFMFreq;

		private NumericUpDown numLWFreq;

		private NumericUpDown numMWFreq;

		private NumericUpDown numSWFreq;

		private ComboBox cboxTailTone;

		private ComboBox cboxScramble;

		private ColumnHeader columnHeader58;

		private ColumnHeader columnHeader59;

		private ColumnHeader columnHeader60;

		private ComboBox cboxTOT;

		private ComboBox cboxTXPriority;

		private ColumnHeader columnHeader61;

		private Button btnDown;

		private Button btnUp;

		private ComboBox cboxRelayDelay;

		private GroupBox GrpAWU;

		private CheckBox chboxAPW;

		private Label label49;

		private Label label50;

		private NumericUpDown numWSecond;

		private Label label80;

		private NumericUpDown numWHour;

		private Label label84;

		private NumericUpDown numWMinute;

		private PictureBox PIC_AWU_CNT;

		private PictureBox PIC_AWU_EN;

		private PictureBox PIC_AWU_CN;

		private GroupBox GrpFuncKey;

		private CheckBox chboxSPTT;

		private Label label125;

		private ComboBox cboxFS2S;

		private ComboBox cboxFS2L;

		private Label label76;

		private Label label81;

		private ComboBox cboxFS1S;

		private ComboBox cboxFS1L;

		private Label label83;

		private Label label82;

		private Label label100;

		private ComboBox cboxKeyAlarmL;

		private Label label101;

		private ComboBox cboxKeyAlarmS;

		private PictureBox PIC_KEY_1_CNT;

		private PictureBox PIC_KEY_1_CN;

		private PictureBox PIC_KEY_1_EN;

		private NumericUpDown numGlitch;

		private Label label102;

		private Label label103;

		private NumericUpDown numCWFreq;

		private NumericUpDown numContrast;

		private Label label129;

		private NumericUpDown numRXDAC;

		private Label label60;

		private ComboBox cboxLED;

		private Label label11;

		private GroupBox GrpPicture;

		private CheckBox chboxWRLogo;

		private Label label7;

		private Button BtnPPSub;

		private Label label123;

		private Label labCntPIC;

		private Button BtnWritePIC;

		private Button BtnPPlus;

		private Button BtnOpenPIC;

		private Panel panel1;

		private PictureBox Pic_Startup;

		private PictureBox Pic_Startup_2;

		private Button BtnPDown;

		private Button BtnPRight;

		private Button BtnPUp;

		private Button BtnPLeft;

		private ComboBox cboxAMFM;

		private ColumnHeader columnHeader18;

		private GroupBox GrpGPS;

		private ComboBox cboxUTC;

		private Label label85;

		private ComboBox cboxGPS;

		private Label label86;

		private ComboBox cboxGPSBaud;

		private Label label117;

		private PictureBox PIC_GPS_EN;

		private PictureBox PIC_GPS_CN;

		private PictureBox PIC_GPS_CNT;

		private ComboBox cbox6Or8;

		private Label label12;

		private NumericUpDown numFMCH;

		private TextBox txtFMCHAlias;

		private NumericUpDown numFMBFO;

		private ComboBox cboxFMATT;

		private ComboBox cboxFMBW;

		private ComboBox cboxFMStep;

		private ComboBox cboxFMDemod;

		private ComboBox cboxFMRange;

		private ColumnHeader columnHeader24;

		private ColumnHeader columnHeader25;

		private ColumnHeader columnHeader26;

		private ColumnHeader columnHeader27;

		private PictureBox PIC_FMCH_EN;

		private PictureBox PIC_FMCH_CNT;

		private ComboBox cboxRSSIRefresh;

		private Label label14;

		private NumericUpDown numBrightness;

		private Label label15;

		public GetOS GetOS = new GetOS();

		public SerialPort Comm = new SerialPort();

		public ReadForm FormRead;

		public WriteForm FormWrite;

		public Bitmap Init1;

		public Bitmap Init2;

		public Bitmap SourPic;

		public Bitmap Init1_2;

		public Bitmap Init2_2;

		public Bitmap SourPic_2;

		public Encoding gbk = Encoding.GetEncoding("gbk");

		public Encoding utf8 = Encoding.GetEncoding("utf-8");

		public int numAllCH = 1024;

		public int numZone = 256;

		public int numRangeMin = 18;

		public int numRangeMax = 1000;

		public int numSelectedCH = 0;

		public int numSelectedFM = 0;

		public int numSelectedDTMF = 0;

		public int numSelectedTime = 0;

		public int numSelectedGPS = 0;

		public int numSelectZoneList = 0;

		public int numSelectZoneCH = 0;

		public int numSelectedZoneCH = 0;

		public int numGPSRec = 1024;

		public bool flgSelectItems = false;

		public bool flgChangeItems = false;

		public int flgLanguage = 0;

		public int flgComState = 0;

		public bool flgConnect = false;

		public bool flgCommCompleted = true;

		public bool flgCloseWrite = true;

		public bool flgWriteASK = true;

		public bool flgPortMode = true;

		public bool flgChangePW = false;

		public bool flgIDIncrease = false;

		public bool flagUPButton = false;

		public bool flagDownButton = false;

		public bool flagLeftButton = false;

		public bool flagRightButton = false;

		public bool flagPlusButton = false;

		public bool flagSubButton = false;

		public bool flagFollow1 = false;

		public bool flagFollow2 = false;

		public bool flagUPButton2 = false;

		public bool flagDownButton2 = false;

		public bool flagLeftButton2 = false;

		public bool flagRightButton2 = false;

		public bool flagPlusButton2 = false;

		public bool flagSubButton2 = false;

		public int TimerPicture = 0;

		public int cntProgress = 0;

		public int cntComTimer = 0;

		public int cntRecv = 0;

		public byte[] bufSend = new byte[1028];

		public byte[] bufRecv = new byte[1028];

		public int FMTypeSelect = 0;

		public int TimerSend = 0;

		public bool flagSend = false;

		public int addrFlash = 0;

		public int WriteStep = 0;

		public int WriteAddr = 0;

		public string strPort = "COM1";

		public byte[] bufCmdConnect = new byte[5] { 52, 82, 5, 16, 155 };

		public byte[] bufCmdEnd = new byte[5] { 52, 82, 5, 238, 121 };

		public byte[] bufCalTime = new byte[14]
		{
			42, 50, 52, 48, 49, 48, 49, 48, 48, 48,
			48, 48, 48, 35
		};

		public int ASKLenth = 0;

		public byte[] bufOld = new byte[12];

		public byte[] bufNew = new byte[12];

		public byte[] bufClear = new byte[1024];

		public byte[] bufGPSRecord = new byte[49152];

		public byte[] bufStartPic = new byte[4096];

		public string[] ALL_NONE = new string[3] { "无", "無", "None" };

		public string[] MENU_FILE = new string[3] { "文件(F)", "文件(F)", "File(F)" };

		public string[] MENU_PROGRAM = new string[3] { "编程(P)", "編程(p)", "Program(P)" };

		public string[] MENU_HELP = new string[3] { "帮助(H)", "幫助(H)", "Help(H)" };

		public string[] MENU_LANGUAGE = new string[3] { "Language(L)", "Language(L)", "语言(L)" };

		public string[] MENU_NEW = new string[3] { "新建", "新建", "New" };

		public string[] MENU_OPEN = new string[3] { "打开", "打開", "Open" };

		public string[] MENU_SAVE = new string[3] { "保存", "保存", "Save" };

		public string[] MENU_EXIT = new string[3] { "退出", "退出", "Exit" };

		public string[] MENU_READ = new string[3] { "读取", "讀取", "Read" };

		public string[] MENU_WRITE = new string[3] { "写入", "寫入", "Write" };

		public string[] MENU_ABOUT = new string[3] { "关于", "關於", "About" };

		public string[] MENU_PORT = new string[3] { "端口选择", "端口選擇", "Port Select" };

		public string[] MENU_COMM = new string[3] { "端口：", "端口：", "Comm Port :" };

		public string[] TAB_DEVICE = new string[3] { "设备信息", "設備信息", "Device" };

		public string[] TAB_PICTURE = new string[3] { "图片编辑", "圖片編輯", "Image" };

		public string[] TAB_POWERON = new string[3] { "开机设置", "開機設置", "Power On" };

		public string[] TAB_BASIC_1 = new string[3] { "基本设置1", "基本設置1", "Config 1" };

		public string[] TAB_BASIC_2 = new string[3] { "基本设置2", "基本設置2", "Config 2" };

		public string[] TAB_KEY = new string[3] { "按键定义", "按鍵定義", "Key" };

		public string[] TAB_CH = new string[3] { "信道设置", "信道設置", "Channel" };

		public string[] TAB_ZONE = new string[3] { "区域选择", "區域選擇", "Zone" };

		public string[] TAB_FM = new string[3] { "收音机", "收音機", "FM Radio" };

		public string[] TAB_DTMF = new string[3] { "DTMF", "DTMF", "DTMF" };

		public string[] TAB_TIME = new string[3] { "时间管理", "時間管理", "Time" };

		public string[] TAB_EXTEND = new string[3] { "扩展功能", "擴展功能", "Extend" };

		public string[] TAB_BT = new string[3] { "GPS/蓝牙", "GPS/藍牙", "GPS/Bluetooth" };

		public string[] TAB_CONTACT = new string[3] { "联系人", "聯繫人", "Contacts" };

		public string[] TAB_GROUPLIST = new string[3] { "接收组呼列表", "接收組呼列表", "RX Group List" };

		public string[] TAB_ENCRYPT = new string[3] { "语音加密", "語音加密", "Encryption" };

		public string[] TAB_SMS = new string[3] { "短信", "短信", "Message" };

		public string[] TAB_SMS_PRE = new string[3] { "预设短信", "預設短信", "Preset" };

		public string[] TAB_SMS_DRAFT = new string[3] { "草稿箱", "草稿箱", "Drafts" };

		public string[] TAB_SMS_INBOX = new string[3] { "收件箱", "收件箱", "Inbox" };

		public string[] TAB_SMS_SENTBOX = new string[3] { "发件箱", "發件箱", "Outox" };

		public string[] CTRL_GETRANGE = new string[3] { "读取工作频段", "讀取工作頻段", "Get Range" };

		public string[] GRP_RANGE = new string[3] { "工作频段", "工作頻段", "Work Range" };

		public string[] GRP_LOCKRANGE = new string[3] { "锁定频段", "鎖定頻段", "Lock Range" };

		public string[] GRP_NAME_ID = new string[3] { "本机名称与ID", "本機名稱與ID", "Name And ID" };

		public string[] GRP_PASSWORD = new string[3] { "本机名称与ID", "讀寫頻密碼", "Password" };

		public string[] GRP_PICTURE = new string[3] { "开机图片编辑", "開機圖片編輯", "Startup Logo" };

		public string[] GRP_PROTECT = new string[3] { "屏保图片编辑", "屏保圖片編輯", "Screen Saver Image" };

		public string[] GRP_PWRON = new string[3] { "开机设置", "開機設置", "Power On Settings" };

		public string[] GRP_BASIC_1 = new string[3] { "基本设置1", "基本設置1", "Basic Settings 1" };

		public string[] GRP_BASIC_2 = new string[3] { "基本设置2", "基本設置2", "Basic Settings 2" };

		public string[] GRP_FUNC_KEY = new string[3] { "功能键定义", "功能鍵定義", "Function Key" };

		public string[] GRP_NUM_KEY = new string[3] { "数字键定义", "數字鍵定義", "Number Key" };

		public string[] GRP_ZONE = new string[3] { "工作区域", "工作區域", "Work Zone" };

		public string[] GRP_SELECTCH = new string[3] { "选择信道", "選擇信道", "Select CH" };

		public string[] GRP_FM = new string[3] { "收音机设置", "收音機設置", "FM Radio Settings" };

		public string[] GRP_FMFREQ = new string[3] { "收音机频道", "收音機頻道", "FM Radio Channel" };

		public string[] GRP_DTMF_SETTING = new string[3] { "DTMF 设置", "DTMF 設置", "DTMF Settings" };

		public string[] GRP_DTMF_CODE = new string[3] { "DTMF 编码", "DTMF 編碼", "DTMF Codes" };

		public string[] GRP_APO = new string[3] { "自动关机", "自動關機", "Automatic Power Off" };

		public string[] GRP_AWU = new string[3] { "自动唤醒", "自動喚醒", "Automatic Wake Up" };

		public string[] GRP_ALARM_1 = new string[3] { "闹钟一", "鬧鐘一", "Alarm Clock 1" };

		public string[] GRP_ALARM_2 = new string[3] { "闹钟二", "鬧鐘二", "Alarm Clock 2" };

		public string[] GRP_ALARM_3 = new string[3] { "闹钟三", "鬧鐘三", "Alarm Clock 3" };

		public string[] GRP_ALARM_4 = new string[3] { "闹钟四", "鬧鐘四", "Alarm Clock 4" };

		public string[] GRP_TIMETEXT = new string[3] { "行程备忘", "行程備忘", "Memorandum" };

		public string[] GRP_GPS_SET = new string[3] { "GPS设置", "GPS設置", "GPS Settings" };

		public string[] GRP_GPS_REC = new string[3] { "GPS记录", "GPS記録", "GPS Record" };

		public string[] GRP_BT = new string[3] { "蓝牙设置", "藍牙設置", "Bluetooth" };

		public string[] BUTTON_IMPORT = new string[3] { "导入", "導入", "Import" };

		public string[] BUTTON_WRITE = new string[3] { "写入", "寫入", "Write" };

		public string[] BUTTON_ADD = new string[3] { "添加>>", "添加>>", "ADD>>" };

		public string[] BUTTON_REMOVE = new string[3] { "<<移除", "<<移除", "<<Remove" };

		public string[] BUTTON_ADDLIST = new string[3] { "添加列表", "添加列表", "Add List" };

		public string[] BUTTON_DELLIST = new string[3] { "删除列表", "刪除列表", "Remove List" };

		public string[] BUTTON_CALTIME = new string[3] { "校准对讲机时间", "校準對講機時間", "Calibrate Raido Time" };

		public string[] BUTTON_READRECORD = new string[3] { "读取记录", "讀取記録", "Read" };

		public string[] BUTTON_DELRECORD = new string[3] { "删除记录", "刪除記録", "Delete" };

		public string[] CHBOX_FOLLOWWRITE = new string[3] { "跟随写频", "跟隨寫頻", "Follow Program" };

		public string[] CFG_LOCKRANGE = new string[9] { "不锁定", "仅接收", "锁定", "不鎖定", "僅接收", "鎖定", "Unlock", "RX Only", "Lock" };

		public string[] CFG_LOGO = new string[3] { "开机图片", "開機圖片", "Startup Logo" };

		public string[] CFG_WR_LOGO = new string[3] { "写入", "寫入", "Write" };

		public string[] CFG_IMPORT = new string[3] { "导入", "導入", "Import" };

		public string[] CFG_FOLLOW = new string[3] { "跟随写频", "跟隨寫頻", "Follow Program" };

		public string[] CFG_ONOFF = new string[6] { "关闭", "开启", "關閉", "開啓", "Off", "On" };

		public string[] CFG_LOCK = new string[6] { "解锁", "锁定", "解鎖", "鎖定", "Unlock", "Lock" };

		public string[] CFG_SCANMODE = new string[9] { "载波模式", "时间模式", "搜索模式", "載波模式", "時間模式", "搜索模式", "CO", "TO", "SE" };

		public string[] CFG_SCANDIR = new string[6] { "向上", "向下", "向上", "向下", "Up", "Down" };

		public string[] CFG_SCANCH = new string[6] { "初始信道", "当前信道", "初始信道", "當前信道", "Original CH", "Current CH" };

		public string[] CFG_ALARMTYPE = new string[9] { "本地报警", "远程报警", "本地+远程", "本地報警", "遠程報警", "本地+遠程", "Local", "Remote", "Local + Remote" };

		public string[] CFG_TXPRI = new string[6] { "编辑", "繁忙", "編輯", "繁忙", "Edit", "Busy" };

		public string[] CFG_MAINPTT = new string[6] { "A 频段", "主频段", "A 頻段", "主頻段", "CH A", "Main CH" };

		public string[] CFG_TALKAROUND = new string[9] { "关闭", "脱网", "倒频", "關閉", "脫網", "倒頻", "Off", "Talkaround", "Inverse" };

		public string[] CFG_WORKMODE = new string[9] { "频率模式", "信道模式", "区域模式", "頻率模式", "信道模式", "區域模式", "Freq Mode", "CH Mode", "Zone Mode" };

		public string[] CFG_DISPLAYMODE = new string[9] { "显示信道", "显示频率", "显示信道名", "顯示信道", "顯示頻率", "顯示信道名", "Channel", "Freq", "Alias" };

		public string[] CFG_ROGER = new string[12]
		{
			"关闭", "结束音1", "结束音2", "MDC1200", "關閉", "結束音1", "結束音2", "MDC1200", "Off", "Roger 1",
			"Roger 2", "MDC1200"
		};

		public string[] CFG_KEY = new string[75]
		{
			"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
			"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
			"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换", "無定義", "監聽", "功率切換", "雙頻守候", "優先發射",
			"掃描", "背光燈開關", "發射結束音", "收音機", "脫網倒頻", "緊急報警", "一鍵測頻", "遠程解亞音", "發送單音", "狀態查詢",
			"接收解調制式", "頻譜模式", "靜噪", "步進頻率", "保存信道", "聲控", "強制休眠", "NOAA天氣預報", "GPS", "信道顯示切換",
			"None", "Monitor", "Power Switch", "Dual Standby", "TX Priority", "Scanning", "Backlight On-off", "Roger Beep", "Radio", "Talkaround",
			"Alarm", "Freq Detect", "Remote CTC/DCS", "Send Tone", "Query State", "RX Demodulation", "Spectrum Mode", "SQ", "Freq Step", "Save CH",
			"VOX", "Deep Sleep", "NOAA Channel", "GPS", "Change CH Show"
		};

		public string[] CFG_FMMODE = new string[6] { "信道模式", "频率模式", "信道模式", "頻率模式", "CH Mode", "Freq Mode" };

		public string[] CFG_FMSCANMODE = new string[6] { "遇台停止", "全段搜台", "遇臺停止", "全段搜臺", "Carrier Stop", "Scanning All" };

		public string[] CFG_DTMFMODE = new string[12]
		{
			"关闭", "发射开始", "发射结束", "开始及结束", "關閉", "發射開始", "發射結束", "開始及結束", "Off", "TX Begin",
			"TX End", "Begin And End"
		};

		public string[] CFG_ALARMCLOCK = new string[9] { "关闭", "仅一次", "每天", "關閉", "僅一次", "每天", "Off", "Only Once", "Every Day" };

		public string[] CFG_BTMODE = new string[6] { "音频模式", "写频模式", "音頻模式", "寫頻模式", "Audio Mode", "Program Mode" };

		public string[] CH_TYPE = new string[6] { "数字信道", "模拟信道", "數字信道", "模擬信道", "Digital CH", "Analog CH" };

		public string[] CH_POWER = new string[6] { "低", "高", "低", "高", "Low", "High" };

		public string[] CH_SCAN = new string[6] { "添加", "移除", "添加", "移除", "Add", "Remove" };

		public string[] CH_BAND = new string[6] { "宽带", "窄带", "寬帶", "窄帶", "W", "N" };

		public string[] CH_ENCRYPT = new string[15]
		{
			"标准亚音", "加密1", "加密2", "加密3", "解码亚音", "標準亞音", "加密1", "加密2", "加密3", "解碼亞音",
			"Normal", "Enc 1", "Enc 2", "Enc 3", "Mute Code"
		};

		public string[] CH_BUSYLOCK = new string[9] { "关闭", "载波匹配", "亚音匹配", "關閉", "載波匹配", "亞音匹配", "Off", "Carrier", "CT/DCS" };

		public string[] CH_TOT = new string[3] { "关闭", "關閉", "Off" };

		public string[] GPS_STATE = new string[6] { "自动", "手动", "自動", "手動", "Automatic", "Manual" };

		public string[] TEXT_PROMPT = new string[3] { "开机提示语颜色", "開機提示語顔色", "Prompt Text Color" };

		public string[] TEXT_INPUT = new string[3] { "请输入：0-9,A,B,C,D,*,#", "請輸入：0-9,A,B,C,D,*,#", "Please Input: 0-9,A,B,C,D,*,#" };

		public string[] CommucationError = new string[18]
		{
			"串口不可用！", "通信错误！", "完成！", "密码错误！", "未调试！", "频段错误！", "串口不可用！", "通信錯誤！", "完成！", "密碼錯誤！",
			"未調試！", "頻段錯誤！", "Port Invalid!", "Communication Error!", "Success!", "Password Error!", "No Tuning Information!", "Range Error!"
		};

		public byte[] bufCFGInit = new byte[576]
		{
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 1, 1, 1, 0, 0, 0,
			49, 50, 51, 52, 53, 54, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 187, 182, 211, 173,
			202, 185, 211, 195, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 1, 1, 0, 0, 1, 0,
			0, 1, 2, 0, 0, 0, 0, 0, 8, 7,
			0, 0, 0, 8, 7, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 18, 0, 232, 3, 0, 18,
			0, 232, 3, 0, 18, 0, 232, 3, 0, 18,
			0, 232, 3, 0, 0, 0, 5, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 1, 0, 0, 0, 1,
			0, 0, 82, 54, 48, 48, 48, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 0, 0, 0, 0, 0, 0,
			13, 214, 6, 4, 0, 0, 15, 50, 15, 4,
			0, 0, 0, 150, 0, 0, 5, 6, 0, 0,
			0, 1, 3, 3, 0, 0, 0, 64, 22, 0,
			0, 0, 5, 0, 232, 3, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255
		};

		public byte[] bufVFOInit = new byte[96]
		{
			0, 0, 1, 0, 0, 0, 204, 50, 99, 2,
			204, 50, 99, 2, 0, 0, 1, 0, 0, 16,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 0, 0,
			1, 0, 0, 0, 108, 25, 222, 0, 108, 25,
			222, 0, 0, 0, 1, 0, 0, 16, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255
		};

		public string[] DCS_NO = new string[512]
		{
			"D000", "D001", "D002", "D003", "D004", "D005", "D006", "D007", "D010", "D011",
			"D012", "D013", "D014", "D015", "D016", "D017", "D020", "D021", "D022", "D023",
			"D024", "D025", "D026", "D027", "D030", "D031", "D032", "D033", "D034", "D035",
			"D036", "D037", "D040", "D041", "D042", "D043", "D044", "D045", "D046", "D047",
			"D050", "D051", "D052", "D053", "D054", "D055", "D056", "D057", "D060", "D061",
			"D062", "D063", "D064", "D065", "D066", "D067", "D070", "D071", "D072", "D073",
			"D074", "D075", "D076", "D077", "D100", "D101", "D102", "D103", "D104", "D105",
			"D106", "D107", "D110", "D111", "D112", "D113", "D114", "D115", "D116", "D117",
			"D120", "D121", "D122", "D123", "D124", "D125", "D126", "D127", "D130", "D131",
			"D132", "D133", "D134", "D135", "D136", "D137", "D140", "D141", "D142", "D143",
			"D144", "D145", "D146", "D147", "D150", "D151", "D152", "D153", "D154", "D155",
			"D156", "D157", "D160", "D161", "D162", "D163", "D164", "D165", "D166", "D167",
			"D170", "D171", "D172", "D173", "D174", "D175", "D176", "D177", "D200", "D201",
			"D202", "D203", "D204", "D205", "D206", "D207", "D210", "D211", "D212", "D213",
			"D214", "D215", "D216", "D217", "D220", "D221", "D222", "D223", "D224", "D225",
			"D226", "D227", "D230", "D231", "D232", "D233", "D234", "D235", "D236", "D237",
			"D240", "D241", "D242", "D243", "D244", "D245", "D246", "D247", "D250", "D251",
			"D252", "D253", "D254", "D255", "D256", "D257", "D260", "D261", "D262", "D263",
			"D264", "D265", "D266", "D267", "D270", "D271", "D272", "D273", "D274", "D275",
			"D276", "D277", "D300", "D301", "D302", "D303", "D304", "D305", "D306", "D307",
			"D310", "D311", "D312", "D313", "D314", "D315", "D316", "D317", "D320", "D321",
			"D322", "D323", "D324", "D325", "D326", "D327", "D330", "D331", "D332", "D333",
			"D334", "D335", "D336", "D337", "D340", "D341", "D342", "D343", "D344", "D345",
			"D346", "D347", "D350", "D351", "D352", "D353", "D354", "D355", "D356", "D357",
			"D360", "D361", "D362", "D363", "D364", "D365", "D366", "D367", "D370", "D371",
			"D372", "D373", "D374", "D375", "D376", "D377", "D400", "D401", "D402", "D403",
			"D404", "D405", "D406", "D407", "D410", "D411", "D412", "D413", "D414", "D415",
			"D416", "D417", "D420", "D421", "D422", "D423", "D424", "D425", "D426", "D427",
			"D430", "D431", "D432", "D433", "D434", "D435", "D436", "D437", "D440", "D441",
			"D442", "D443", "D444", "D445", "D446", "D447", "D450", "D451", "D452", "D453",
			"D454", "D455", "D456", "D457", "D460", "D461", "D462", "D463", "D464", "D465",
			"D466", "D467", "D470", "D471", "D472", "D473", "D474", "D475", "D476", "D477",
			"D500", "D501", "D502", "D503", "D504", "D505", "D506", "D507", "D510", "D511",
			"D512", "D513", "D514", "D515", "D516", "D517", "D520", "D521", "D522", "D523",
			"D524", "D525", "D526", "D527", "D530", "D531", "D532", "D533", "D534", "D535",
			"D536", "D537", "D540", "D541", "D542", "D543", "D544", "D545", "D546", "D547",
			"D550", "D551", "D552", "D553", "D554", "D555", "D556", "D557", "D560", "D561",
			"D562", "D563", "D564", "D565", "D566", "D567", "D570", "D571", "D572", "D573",
			"D574", "D575", "D576", "D577", "D600", "D601", "D602", "D603", "D604", "D605",
			"D606", "D607", "D610", "D611", "D612", "D613", "D614", "D615", "D616", "D617",
			"D620", "D621", "D622", "D623", "D624", "D625", "D626", "D627", "D630", "D631",
			"D632", "D633", "D634", "D635", "D636", "D637", "D640", "D641", "D642", "D643",
			"D644", "D645", "D646", "D647", "D650", "D651", "D652", "D653", "D654", "D655",
			"D656", "D657", "D660", "D661", "D662", "D663", "D664", "D665", "D666", "D667",
			"D670", "D671", "D672", "D673", "D674", "D675", "D676", "D677", "D700", "D701",
			"D702", "D703", "D704", "D705", "D706", "D707", "D710", "D711", "D712", "D713",
			"D714", "D715", "D716", "D717", "D720", "D721", "D722", "D723", "D724", "D725",
			"D726", "D727", "D730", "D731", "D732", "D733", "D734", "D735", "D736", "D737",
			"D740", "D741", "D742", "D743", "D744", "D745", "D746", "D747", "D750", "D751",
			"D752", "D753", "D754", "D755", "D756", "D757", "D760", "D761", "D762", "D763",
			"D764", "D765", "D766", "D767", "D770", "D771", "D772", "D773", "D774", "D775",
			"D776", "D777"
		};

		public byte[] bufCFG = new byte[4096];

		public byte[] bufAll = new byte[49152];

		public byte[] bufZone = new byte[131072];

		public byte[] bufTuneData = new byte[1024];

		public byte[] bufFM = new byte[4096];

		public byte[] bufTime = new byte[32768];

		public int[,] bufZoneListRight = new int[256, 250];

		public int[] bufZoneListLeft = new int[1024];

		public int maxWriteProgress = 185;

		public int Channelno
		{
			get
			{
				if (listChannel.SelectedItems.Count == 0)
				{
					return 1;
				}
				if (listChannel.SelectedItems[0].SubItems[1].Text == "VFO-A")
				{
					return 1025;
				}
				if (listChannel.SelectedItems[0].SubItems[1].Text == "VFO-B")
				{
					return 1026;
				}
				return Convert.ToInt32(listChannel.SelectedItems[0].SubItems[1].Text);
			}
		}

		public int Topchannelno => Convert.ToInt32(listChannel.TopItem.SubItems[1].Text);

		public int ListZoneno
		{
			get
			{
				if (listZone.SelectedItems.Count == 0)
				{
					return 1;
				}
				return Convert.ToInt32(listZone.SelectedItems[0].SubItems[1].Text);
			}
		}

		public int TopListZoneno => Convert.ToInt32(listZone.TopItem.SubItems[1].Text);

		public int ListSelectZoneCHno
		{
			get
			{
				if (ListZoneUnChecked.SelectedItems.Count == 0)
				{
					return 1;
				}
				return Convert.ToInt32(ListZoneUnChecked.SelectedItems[0].SubItems[1].Text);
			}
		}

		public int TopListSelectZoneCHno => Convert.ToInt32(ListZoneUnChecked.TopItem.SubItems[1].Text);

		public int ListSelectedZoneCHno
		{
			get
			{
				if (ListZoneChecked.SelectedItems.Count == 0)
				{
					return 1;
				}
				return Convert.ToInt32(ListZoneChecked.SelectedItems[0].SubItems[1].Text);
			}
		}

		public int TopListSelectedZoneCHno => Convert.ToInt32(ListZoneChecked.TopItem.SubItems[1].Text);

		public int ListFMCHno
		{
			get
			{
				if (listFM.SelectedItems.Count == 0)
				{
					return 1;
				}
				return Convert.ToInt32(listFM.SelectedItems[0].SubItems[1].Text);
			}
		}

		public int TopListFMCHno => Convert.ToInt32(listFM.TopItem.SubItems[1].Text);

		public int ListDTMFno
		{
			get
			{
				if (listDTMF.SelectedItems.Count == 0)
				{
					return 1;
				}
				return Convert.ToInt32(listDTMF.SelectedItems[0].SubItems[1].Text);
			}
		}

		public int TopListDTMFno => Convert.ToInt32(listDTMF.TopItem.SubItems[1].Text);

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DM550_NOLCD.MainForm));
			this.menuStrip = new System.Windows.Forms.MenuStrip();
			this.mbtnFile = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnNew = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnOpen = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnSave = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
			this.mbtnExit = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnProgram = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnRead = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnWrite = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.mbtnPort = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnLanguage = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnCN = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnCNT = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnEN = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnHelp = new System.Windows.Forms.ToolStripMenuItem();
			this.mbtnAbout = new System.Windows.Forms.ToolStripMenuItem();
			this.TimerMove = new System.Windows.Forms.Timer(this.components);
			this.statusStrip = new System.Windows.Forms.StatusStrip();
			this.labPort = new System.Windows.Forms.ToolStripStatusLabel();
			this.labCom = new System.Windows.Forms.ToolStripStatusLabel();
			this.labInsert1 = new System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel7 = new System.Windows.Forms.ToolStripStatusLabel();
			this.labDate = new System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
			this.labCompany = new System.Windows.Forms.ToolStripStatusLabel();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.imgList = new System.Windows.Forms.ImageList(this.components);
			this.tabControl1 = new System.Windows.Forms.TabControl();
			this.tabPage1 = new System.Windows.Forms.TabPage();
			this.GrpLockRange = new System.Windows.Forms.GroupBox();
			this.label79 = new System.Windows.Forms.Label();
			this.label78 = new System.Windows.Forms.Label();
			this.label77 = new System.Windows.Forms.Label();
			this.label75 = new System.Windows.Forms.Label();
			this.label145 = new System.Windows.Forms.Label();
			this.label146 = new System.Windows.Forms.Label();
			this.cboxLock4 = new System.Windows.Forms.ComboBox();
			this.label147 = new System.Windows.Forms.Label();
			this.numEnd4 = new System.Windows.Forms.NumericUpDown();
			this.numStart4 = new System.Windows.Forms.NumericUpDown();
			this.label142 = new System.Windows.Forms.Label();
			this.label143 = new System.Windows.Forms.Label();
			this.cboxLock3 = new System.Windows.Forms.ComboBox();
			this.label144 = new System.Windows.Forms.Label();
			this.numEnd3 = new System.Windows.Forms.NumericUpDown();
			this.numStart3 = new System.Windows.Forms.NumericUpDown();
			this.label139 = new System.Windows.Forms.Label();
			this.label140 = new System.Windows.Forms.Label();
			this.cboxLock2 = new System.Windows.Forms.ComboBox();
			this.label141 = new System.Windows.Forms.Label();
			this.numEnd2 = new System.Windows.Forms.NumericUpDown();
			this.numStart2 = new System.Windows.Forms.NumericUpDown();
			this.label138 = new System.Windows.Forms.Label();
			this.label137 = new System.Windows.Forms.Label();
			this.cboxLock1 = new System.Windows.Forms.ComboBox();
			this.label136 = new System.Windows.Forms.Label();
			this.numEnd1 = new System.Windows.Forms.NumericUpDown();
			this.numStart1 = new System.Windows.Forms.NumericUpDown();
			this.PIC_LOCKRANGE_CN = new System.Windows.Forms.PictureBox();
			this.PIC_LOCKRANGE_EN = new System.Windows.Forms.PictureBox();
			this.PIC_LOCKRANGE_CNT = new System.Windows.Forms.PictureBox();
			this.GrpPW = new System.Windows.Forms.GroupBox();
			this.txtOld = new System.Windows.Forms.TextBox();
			this.label29 = new System.Windows.Forms.Label();
			this.txtNew = new System.Windows.Forms.TextBox();
			this.label24 = new System.Windows.Forms.Label();
			this.label20 = new System.Windows.Forms.Label();
			this.chboxChangePW = new System.Windows.Forms.CheckBox();
			this.PIC_PASSWORD_CN = new System.Windows.Forms.PictureBox();
			this.PIC_PASSWORD_EN = new System.Windows.Forms.PictureBox();
			this.PIC_PASSWORD_CNT = new System.Windows.Forms.PictureBox();
			this.GrpID = new System.Windows.Forms.GroupBox();
			this.txtName = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.PIC_NAME_CN = new System.Windows.Forms.PictureBox();
			this.PIC_NAME_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_NAME_EN = new System.Windows.Forms.PictureBox();
			this.GrpRange = new System.Windows.Forms.GroupBox();
			this.label135 = new System.Windows.Forms.Label();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label134 = new System.Windows.Forms.Label();
			this.txtRange = new System.Windows.Forms.TextBox();
			this.label28 = new System.Windows.Forms.Label();
			this.PIC_RANGE_CN = new System.Windows.Forms.PictureBox();
			this.PIC_RANGE_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_RANGE_EN = new System.Windows.Forms.PictureBox();
			this.tabPage3 = new System.Windows.Forms.TabPage();
			this.GrpPicture = new System.Windows.Forms.GroupBox();
			this.chboxWRLogo = new System.Windows.Forms.CheckBox();
			this.label7 = new System.Windows.Forms.Label();
			this.BtnPPSub = new System.Windows.Forms.Button();
			this.label123 = new System.Windows.Forms.Label();
			this.labCntPIC = new System.Windows.Forms.Label();
			this.BtnWritePIC = new System.Windows.Forms.Button();
			this.BtnPPlus = new System.Windows.Forms.Button();
			this.BtnOpenPIC = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.Pic_Startup = new System.Windows.Forms.PictureBox();
			this.Pic_Startup_2 = new System.Windows.Forms.PictureBox();
			this.BtnPDown = new System.Windows.Forms.Button();
			this.BtnPRight = new System.Windows.Forms.Button();
			this.BtnPUp = new System.Windows.Forms.Button();
			this.BtnPLeft = new System.Windows.Forms.Button();
			this.GrpPowerOn = new System.Windows.Forms.GroupBox();
			this.label151 = new System.Windows.Forms.Label();
			this.label150 = new System.Windows.Forms.Label();
			this.label149 = new System.Windows.Forms.Label();
			this.label148 = new System.Windows.Forms.Label();
			this.label127 = new System.Windows.Forms.Label();
			this.txtStartPW = new System.Windows.Forms.TextBox();
			this.chboxStartPW = new System.Windows.Forms.CheckBox();
			this.chboxStartBeep = new System.Windows.Forms.CheckBox();
			this.label130 = new System.Windows.Forms.Label();
			this.label128 = new System.Windows.Forms.Label();
			this.numStartColume = new System.Windows.Forms.NumericUpDown();
			this.label126 = new System.Windows.Forms.Label();
			this.numStartLine = new System.Windows.Forms.NumericUpDown();
			this.chboxStartPIC = new System.Windows.Forms.CheckBox();
			this.chboxStartupLab = new System.Windows.Forms.CheckBox();
			this.txtStart = new System.Windows.Forms.TextBox();
			this.PIC_START_CN = new System.Windows.Forms.PictureBox();
			this.PIC_START_EN = new System.Windows.Forms.PictureBox();
			this.PIC_START_CNT = new System.Windows.Forms.PictureBox();
			this.tabPage4 = new System.Windows.Forms.TabPage();
			this.GrpBasic_1 = new System.Windows.Forms.GroupBox();
			this.cboxLED = new System.Windows.Forms.ComboBox();
			this.label11 = new System.Windows.Forms.Label();
			this.numContrast = new System.Windows.Forms.NumericUpDown();
			this.label129 = new System.Windows.Forms.Label();
			this.numCHB = new System.Windows.Forms.NumericUpDown();
			this.numZoneOfB = new System.Windows.Forms.NumericUpDown();
			this.cboxDW = new System.Windows.Forms.ComboBox();
			this.label27 = new System.Windows.Forms.Label();
			this.label21 = new System.Windows.Forms.Label();
			this.label30 = new System.Windows.Forms.Label();
			this.label56 = new System.Windows.Forms.Label();
			this.cboxDisModeB = new System.Windows.Forms.ComboBox();
			this.label57 = new System.Windows.Forms.Label();
			this.cboxWorkModeB = new System.Windows.Forms.ComboBox();
			this.cboxMainPTT = new System.Windows.Forms.ComboBox();
			this.label13 = new System.Windows.Forms.Label();
			this.numCHA = new System.Windows.Forms.NumericUpDown();
			this.numZoneOfA = new System.Windows.Forms.NumericUpDown();
			this.label157 = new System.Windows.Forms.Label();
			this.label156 = new System.Windows.Forms.Label();
			this.label155 = new System.Windows.Forms.Label();
			this.cboxDisModeA = new System.Windows.Forms.ComboBox();
			this.label154 = new System.Windows.Forms.Label();
			this.cboxWorkModeA = new System.Windows.Forms.ComboBox();
			this.label19 = new System.Windows.Forms.Label();
			this.cboxMainRange = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.cboxAlarmType = new System.Windows.Forms.ComboBox();
			this.cboxTalkaround = new System.Windows.Forms.ComboBox();
			this.label32 = new System.Windows.Forms.Label();
			this.cboxScanDwell = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.cboxSaveStart = new System.Windows.Forms.ComboBox();
			this.label10 = new System.Windows.Forms.Label();
			this.label152 = new System.Windows.Forms.Label();
			this.cboxTProtect = new System.Windows.Forms.ComboBox();
			this.cboxVoicePrompt = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.cboxKeyBeep = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.cboxKeyLock = new System.Windows.Forms.ComboBox();
			this.label23 = new System.Windows.Forms.Label();
			this.cboxScanReturn = new System.Windows.Forms.ComboBox();
			this.label55 = new System.Windows.Forms.Label();
			this.cboxLockTimer = new System.Windows.Forms.ComboBox();
			this.label22 = new System.Windows.Forms.Label();
			this.cboxScanDir = new System.Windows.Forms.ComboBox();
			this.label54 = new System.Windows.Forms.Label();
			this.cboxStep = new System.Windows.Forms.ComboBox();
			this.cboxLEDTimer = new System.Windows.Forms.ComboBox();
			this.cboxScanMode = new System.Windows.Forms.ComboBox();
			this.label53 = new System.Windows.Forms.Label();
			this.label52 = new System.Windows.Forms.Label();
			this.label25 = new System.Windows.Forms.Label();
			this.cboxSaveMode = new System.Windows.Forms.ComboBox();
			this.label9 = new System.Windows.Forms.Label();
			this.cboxTXPri = new System.Windows.Forms.ComboBox();
			this.label51 = new System.Windows.Forms.Label();
			this.cboxMenuTimer = new System.Windows.Forms.ComboBox();
			this.label26 = new System.Windows.Forms.Label();
			this.PIC_BASIC_1_EN = new System.Windows.Forms.PictureBox();
			this.PIC_BASIC_1_CN = new System.Windows.Forms.PictureBox();
			this.PIC_BASIC_1_CNT = new System.Windows.Forms.PictureBox();
			this.tabPage5 = new System.Windows.Forms.TabPage();
			this.GrpBasic_2 = new System.Windows.Forms.GroupBox();
			this.cboxRSSIRefresh = new System.Windows.Forms.ComboBox();
			this.label14 = new System.Windows.Forms.Label();
			this.cbox6Or8 = new System.Windows.Forms.ComboBox();
			this.label12 = new System.Windows.Forms.Label();
			this.numRXDAC = new System.Windows.Forms.NumericUpDown();
			this.label60 = new System.Windows.Forms.Label();
			this.numCWFreq = new System.Windows.Forms.NumericUpDown();
			this.label103 = new System.Windows.Forms.Label();
			this.numGlitch = new System.Windows.Forms.NumericUpDown();
			this.label102 = new System.Windows.Forms.Label();
			this.cboxRelayDelay = new System.Windows.Forms.ComboBox();
			this.numVOXTH = new System.Windows.Forms.NumericUpDown();
			this.numRXSPK = new System.Windows.Forms.NumericUpDown();
			this.numTXMIC = new System.Windows.Forms.NumericUpDown();
			this.numSQ = new System.Windows.Forms.NumericUpDown();
			this.cboxNOAA = new System.Windows.Forms.ComboBox();
			this.label172 = new System.Windows.Forms.Label();
			this.label171 = new System.Windows.Forms.Label();
			this.cboxDetectRange = new System.Windows.Forms.ComboBox();
			this.label170 = new System.Windows.Forms.Label();
			this.cboxVOXDelay = new System.Windows.Forms.ComboBox();
			this.label169 = new System.Windows.Forms.Label();
			this.label168 = new System.Windows.Forms.Label();
			this.cboxVOX = new System.Windows.Forms.ComboBox();
			this.label167 = new System.Windows.Forms.Label();
			this.label162 = new System.Windows.Forms.Label();
			this.label61 = new System.Windows.Forms.Label();
			this.cboxTXStartBeep = new System.Windows.Forms.ComboBox();
			this.label6 = new System.Windows.Forms.Label();
			this.cboxRogerBeep = new System.Windows.Forms.ComboBox();
			this.label8 = new System.Windows.Forms.Label();
			this.numTone = new System.Windows.Forms.NumericUpDown();
			this.label18 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.PIC_BASIC_2_EN = new System.Windows.Forms.PictureBox();
			this.PIC_BASIC_2_CN = new System.Windows.Forms.PictureBox();
			this.PIC_BASIC_2_CNT = new System.Windows.Forms.PictureBox();
			this.tabPage6 = new System.Windows.Forms.TabPage();
			this.GrpFuncKey = new System.Windows.Forms.GroupBox();
			this.chboxSPTT = new System.Windows.Forms.CheckBox();
			this.label125 = new System.Windows.Forms.Label();
			this.cboxFS2S = new System.Windows.Forms.ComboBox();
			this.cboxFS2L = new System.Windows.Forms.ComboBox();
			this.label76 = new System.Windows.Forms.Label();
			this.label81 = new System.Windows.Forms.Label();
			this.cboxFS1S = new System.Windows.Forms.ComboBox();
			this.cboxFS1L = new System.Windows.Forms.ComboBox();
			this.label83 = new System.Windows.Forms.Label();
			this.label82 = new System.Windows.Forms.Label();
			this.label100 = new System.Windows.Forms.Label();
			this.cboxKeyAlarmL = new System.Windows.Forms.ComboBox();
			this.label101 = new System.Windows.Forms.Label();
			this.cboxKeyAlarmS = new System.Windows.Forms.ComboBox();
			this.PIC_KEY_1_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_KEY_1_CN = new System.Windows.Forms.PictureBox();
			this.PIC_KEY_1_EN = new System.Windows.Forms.PictureBox();
			this.GrpNumKey = new System.Windows.Forms.GroupBox();
			this.label181 = new System.Windows.Forms.Label();
			this.label182 = new System.Windows.Forms.Label();
			this.cboxKey9 = new System.Windows.Forms.ComboBox();
			this.cboxKey8 = new System.Windows.Forms.ComboBox();
			this.label177 = new System.Windows.Forms.Label();
			this.label178 = new System.Windows.Forms.Label();
			this.label179 = new System.Windows.Forms.Label();
			this.cboxKey4 = new System.Windows.Forms.ComboBox();
			this.cboxKey5 = new System.Windows.Forms.ComboBox();
			this.label180 = new System.Windows.Forms.Label();
			this.cboxKey7 = new System.Windows.Forms.ComboBox();
			this.cboxKey6 = new System.Windows.Forms.ComboBox();
			this.label176 = new System.Windows.Forms.Label();
			this.label175 = new System.Windows.Forms.Label();
			this.label116 = new System.Windows.Forms.Label();
			this.cboxKey0 = new System.Windows.Forms.ComboBox();
			this.cboxKey1 = new System.Windows.Forms.ComboBox();
			this.label115 = new System.Windows.Forms.Label();
			this.cboxKey3 = new System.Windows.Forms.ComboBox();
			this.cboxKey2 = new System.Windows.Forms.ComboBox();
			this.PIC_KEY_2 = new System.Windows.Forms.PictureBox();
			this.tabPage7 = new System.Windows.Forms.TabPage();
			this.cboxAMFM = new System.Windows.Forms.ComboBox();
			this.cboxTXPriority = new System.Windows.Forms.ComboBox();
			this.cboxTOT = new System.Windows.Forms.ComboBox();
			this.cboxTailTone = new System.Windows.Forms.ComboBox();
			this.cboxScramble = new System.Windows.Forms.ComboBox();
			this.cboxCTDCSelet = new System.Windows.Forms.ComboBox();
			this.cboxBand = new System.Windows.Forms.ComboBox();
			this.cboxTxSub = new System.Windows.Forms.ComboBox();
			this.cboxRxSub = new System.Windows.Forms.ComboBox();
			this.textMuteCode = new System.Windows.Forms.TextBox();
			this.textCHName = new System.Windows.Forms.TextBox();
			this.txtTxFreq = new System.Windows.Forms.TextBox();
			this.txtRxFreq = new System.Windows.Forms.TextBox();
			this.cboxScan = new System.Windows.Forms.ComboBox();
			this.cboxPower = new System.Windows.Forms.ComboBox();
			this.PIC_CH_CN = new System.Windows.Forms.PictureBox();
			this.PIC_CH_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_CH_EN = new System.Windows.Forms.PictureBox();
			this.listChannel = new System.Windows.Forms.ListView();
			this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader9 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader10 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader11 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader12 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader58 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader59 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader60 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader61 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader18 = new System.Windows.Forms.ColumnHeader();
			this.tabPage8 = new System.Windows.Forms.TabPage();
			this.GrpSelectCH = new System.Windows.Forms.GroupBox();
			this.btnDown = new System.Windows.Forms.Button();
			this.btnUp = new System.Windows.Forms.Button();
			this.PIC_CHECKED_EN = new System.Windows.Forms.PictureBox();
			this.btnRemoveCH = new System.Windows.Forms.Button();
			this.btnAddCH = new System.Windows.Forms.Button();
			this.PIC_UNCHECK_EN = new System.Windows.Forms.PictureBox();
			this.PIC_UNCHECK_CN = new System.Windows.Forms.PictureBox();
			this.PIC_UNCHECK_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_CHECKED_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_CHECKED_CN = new System.Windows.Forms.PictureBox();
			this.ListZoneUnChecked = new System.Windows.Forms.ListView();
			this.columnHeader16 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader33 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader34 = new System.Windows.Forms.ColumnHeader();
			this.ListZoneChecked = new System.Windows.Forms.ListView();
			this.columnHeader13 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader14 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader15 = new System.Windows.Forms.ColumnHeader();
			this.GrpZone = new System.Windows.Forms.GroupBox();
			this.textZoneName = new System.Windows.Forms.TextBox();
			this.PIC_ZONE_CN = new System.Windows.Forms.PictureBox();
			this.PIC_ZONE_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_ZONE_EN = new System.Windows.Forms.PictureBox();
			this.listZone = new System.Windows.Forms.ListView();
			this.columnHeader35 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader36 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader37 = new System.Windows.Forms.ColumnHeader();
			this.tabPage9 = new System.Windows.Forms.TabPage();
			this.GrpFM = new System.Windows.Forms.GroupBox();
			this.numFMCH = new System.Windows.Forms.NumericUpDown();
			this.label65 = new System.Windows.Forms.Label();
			this.cboxFMStandby = new System.Windows.Forms.ComboBox();
			this.label67 = new System.Windows.Forms.Label();
			this.PIC_FMSET_CN = new System.Windows.Forms.PictureBox();
			this.PIC_FMSET_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_FMSET_EN = new System.Windows.Forms.PictureBox();
			this.GrpFMFreq = new System.Windows.Forms.GroupBox();
			this.txtFMCHAlias = new System.Windows.Forms.TextBox();
			this.numFMBFO = new System.Windows.Forms.NumericUpDown();
			this.cboxFMATT = new System.Windows.Forms.ComboBox();
			this.cboxFMBW = new System.Windows.Forms.ComboBox();
			this.cboxFMStep = new System.Windows.Forms.ComboBox();
			this.cboxFMDemod = new System.Windows.Forms.ComboBox();
			this.cboxFMRange = new System.Windows.Forms.ComboBox();
			this.numLWFreq = new System.Windows.Forms.NumericUpDown();
			this.numMWFreq = new System.Windows.Forms.NumericUpDown();
			this.numSWFreq = new System.Windows.Forms.NumericUpDown();
			this.numFMFreq = new System.Windows.Forms.NumericUpDown();
			this.PIC_FMCH_EN = new System.Windows.Forms.PictureBox();
			this.PIC_FMCH_CN = new System.Windows.Forms.PictureBox();
			this.PIC_FMCH_CNT = new System.Windows.Forms.PictureBox();
			this.listFM = new System.Windows.Forms.ListView();
			this.columnHeader17 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader19 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader20 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader21 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader22 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader23 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader24 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader25 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader26 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader27 = new System.Windows.Forms.ColumnHeader();
			this.tabPage10 = new System.Windows.Forms.TabPage();
			this.GrpDTMFCode = new System.Windows.Forms.GroupBox();
			this.txtDTMFCode = new System.Windows.Forms.TextBox();
			this.labDTMF = new System.Windows.Forms.Label();
			this.PIC_DTMFCODE_CN = new System.Windows.Forms.PictureBox();
			this.PIC_DTMFCODE_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_DTMFCODE_EN = new System.Windows.Forms.PictureBox();
			this.listDTMF = new System.Windows.Forms.ListView();
			this.columnHeader49 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader50 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader51 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader52 = new System.Windows.Forms.ColumnHeader();
			this.GrpDTMFSet = new System.Windows.Forms.GroupBox();
			this.cboxCalTime = new System.Windows.Forms.ComboBox();
			this.label48 = new System.Windows.Forms.Label();
			this.cboxRemote = new System.Windows.Forms.ComboBox();
			this.label47 = new System.Windows.Forms.Label();
			this.cboxSendDuration = new System.Windows.Forms.ComboBox();
			this.label88 = new System.Windows.Forms.Label();
			this.numDecodeTH = new System.Windows.Forms.NumericUpDown();
			this.numDTMFGain = new System.Windows.Forms.NumericUpDown();
			this.label89 = new System.Windows.Forms.Label();
			this.label90 = new System.Windows.Forms.Label();
			this.cboxDTMFDis = new System.Windows.Forms.ComboBox();
			this.label91 = new System.Windows.Forms.Label();
			this.cboxSendInterval = new System.Windows.Forms.ComboBox();
			this.cboxSendDelay = new System.Windows.Forms.ComboBox();
			this.cboxSendSelect = new System.Windows.Forms.ComboBox();
			this.label92 = new System.Windows.Forms.Label();
			this.cboxSendMode = new System.Windows.Forms.ComboBox();
			this.label93 = new System.Windows.Forms.Label();
			this.label94 = new System.Windows.Forms.Label();
			this.label95 = new System.Windows.Forms.Label();
			this.PIC_DTMFSET_CN = new System.Windows.Forms.PictureBox();
			this.PIC_DTMFSET_EN = new System.Windows.Forms.PictureBox();
			this.PIC_DTMFSET_CNT = new System.Windows.Forms.PictureBox();
			this.tabPage11 = new System.Windows.Forms.TabPage();
			this.GrpAWU = new System.Windows.Forms.GroupBox();
			this.chboxAPW = new System.Windows.Forms.CheckBox();
			this.label49 = new System.Windows.Forms.Label();
			this.label50 = new System.Windows.Forms.Label();
			this.numWSecond = new System.Windows.Forms.NumericUpDown();
			this.label80 = new System.Windows.Forms.Label();
			this.numWHour = new System.Windows.Forms.NumericUpDown();
			this.label84 = new System.Windows.Forms.Label();
			this.numWMinute = new System.Windows.Forms.NumericUpDown();
			this.PIC_AWU_CN = new System.Windows.Forms.PictureBox();
			this.PIC_AWU_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_AWU_EN = new System.Windows.Forms.PictureBox();
			this.btnCalTime = new System.Windows.Forms.Button();
			this.GrpAlarm4 = new System.Windows.Forms.GroupBox();
			this.label43 = new System.Windows.Forms.Label();
			this.cboxClock4 = new System.Windows.Forms.ComboBox();
			this.label44 = new System.Windows.Forms.Label();
			this.numHour4 = new System.Windows.Forms.NumericUpDown();
			this.label45 = new System.Windows.Forms.Label();
			this.numMin4 = new System.Windows.Forms.NumericUpDown();
			this.PIC_CLOCK_4_CN = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_4_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_4_EN = new System.Windows.Forms.PictureBox();
			this.GrpAlarm3 = new System.Windows.Forms.GroupBox();
			this.label40 = new System.Windows.Forms.Label();
			this.cboxClock3 = new System.Windows.Forms.ComboBox();
			this.label41 = new System.Windows.Forms.Label();
			this.numHour3 = new System.Windows.Forms.NumericUpDown();
			this.label42 = new System.Windows.Forms.Label();
			this.numMin3 = new System.Windows.Forms.NumericUpDown();
			this.PIC_CLOCK_3_EN = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_3_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_3_CN = new System.Windows.Forms.PictureBox();
			this.GrpAlarm2 = new System.Windows.Forms.GroupBox();
			this.label35 = new System.Windows.Forms.Label();
			this.cboxClock2 = new System.Windows.Forms.ComboBox();
			this.label38 = new System.Windows.Forms.Label();
			this.numHour2 = new System.Windows.Forms.NumericUpDown();
			this.label39 = new System.Windows.Forms.Label();
			this.numMin2 = new System.Windows.Forms.NumericUpDown();
			this.PIC_CLOCK_2_EN = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_2_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_2_CN = new System.Windows.Forms.PictureBox();
			this.GrpAlarm1 = new System.Windows.Forms.GroupBox();
			this.label34 = new System.Windows.Forms.Label();
			this.cboxClock1 = new System.Windows.Forms.ComboBox();
			this.label36 = new System.Windows.Forms.Label();
			this.numHour1 = new System.Windows.Forms.NumericUpDown();
			this.label37 = new System.Windows.Forms.Label();
			this.numMin1 = new System.Windows.Forms.NumericUpDown();
			this.PIC_CLOCK_1_EN = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_1_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_CLOCK_1_CN = new System.Windows.Forms.PictureBox();
			this.GrpAPO = new System.Windows.Forms.GroupBox();
			this.chboxAPO = new System.Windows.Forms.CheckBox();
			this.label33 = new System.Windows.Forms.Label();
			this.label119 = new System.Windows.Forms.Label();
			this.numSecond = new System.Windows.Forms.NumericUpDown();
			this.label120 = new System.Windows.Forms.Label();
			this.numHour = new System.Windows.Forms.NumericUpDown();
			this.label121 = new System.Windows.Forms.Label();
			this.numMinute = new System.Windows.Forms.NumericUpDown();
			this.PIC_APO_CN = new System.Windows.Forms.PictureBox();
			this.PIC_APO_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_APO_EN = new System.Windows.Forms.PictureBox();
			this.tabPage12 = new System.Windows.Forms.TabPage();
			this.labExtend = new System.Windows.Forms.Label();
			this.tabControl2 = new System.Windows.Forms.TabControl();
			this.tabPage14 = new System.Windows.Forms.TabPage();
			this.GrpGPS = new System.Windows.Forms.GroupBox();
			this.cboxUTC = new System.Windows.Forms.ComboBox();
			this.label85 = new System.Windows.Forms.Label();
			this.cboxGPS = new System.Windows.Forms.ComboBox();
			this.label86 = new System.Windows.Forms.Label();
			this.cboxGPSBaud = new System.Windows.Forms.ComboBox();
			this.label117 = new System.Windows.Forms.Label();
			this.PIC_GPS_CNT = new System.Windows.Forms.PictureBox();
			this.PIC_GPS_EN = new System.Windows.Forms.PictureBox();
			this.PIC_GPS_CN = new System.Windows.Forms.PictureBox();
			this.GrpBT = new System.Windows.Forms.GroupBox();
			this.numBTSPKGain = new System.Windows.Forms.NumericUpDown();
			this.label74 = new System.Windows.Forms.Label();
			this.numBTMICGain = new System.Windows.Forms.NumericUpDown();
			this.label73 = new System.Windows.Forms.Label();
			this.label62 = new System.Windows.Forms.Label();
			this.txtBTName = new System.Windows.Forms.TextBox();
			this.label72 = new System.Windows.Forms.Label();
			this.chboxBTSPK = new System.Windows.Forms.CheckBox();
			this.label71 = new System.Windows.Forms.Label();
			this.chboxBTMIC = new System.Windows.Forms.CheckBox();
			this.chboxBTPin = new System.Windows.Forms.CheckBox();
			this.label70 = new System.Windows.Forms.Label();
			this.chboxBT = new System.Windows.Forms.CheckBox();
			this.label69 = new System.Windows.Forms.Label();
			this.txtBTPin = new System.Windows.Forms.TextBox();
			this.label68 = new System.Windows.Forms.Label();
			this.label63 = new System.Windows.Forms.Label();
			this.cboxBTMode = new System.Windows.Forms.ComboBox();
			this.PIC_BT_EN = new System.Windows.Forms.PictureBox();
			this.PIC_BT_CN = new System.Windows.Forms.PictureBox();
			this.PIC_BT_CNT = new System.Windows.Forms.PictureBox();
			this.toolStrip = new System.Windows.Forms.ToolStrip();
			this.tbtnNew = new System.Windows.Forms.ToolStripButton();
			this.tbtnOpen = new System.Windows.Forms.ToolStripButton();
			this.tbtnSave = new System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.tbtnRead = new System.Windows.Forms.ToolStripButton();
			this.tbtnWrite = new System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
			this.tbtnPort = new System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
			this.tbtnAbout = new System.Windows.Forms.ToolStripButton();
			this.numBrightness = new System.Windows.Forms.NumericUpDown();
			this.label15 = new System.Windows.Forms.Label();
			this.menuStrip.SuspendLayout();
			this.statusStrip.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.GrpLockRange.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numEnd4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numStart4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numEnd3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numStart3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numEnd2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numStart2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numEnd1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numStart1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_LOCKRANGE_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_LOCKRANGE_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_LOCKRANGE_CNT).BeginInit();
			this.GrpPW.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_PASSWORD_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_PASSWORD_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_PASSWORD_CNT).BeginInit();
			this.GrpID.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_NAME_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_NAME_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_NAME_EN).BeginInit();
			this.GrpRange.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_RANGE_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_RANGE_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_RANGE_EN).BeginInit();
			this.tabPage3.SuspendLayout();
			this.GrpPicture.SuspendLayout();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.Pic_Startup).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.Pic_Startup_2).BeginInit();
			this.GrpPowerOn.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numStartColume).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numStartLine).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_START_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_START_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_START_CNT).BeginInit();
			this.tabPage4.SuspendLayout();
			this.GrpBasic_1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numContrast).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numCHB).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numZoneOfB).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numCHA).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numZoneOfA).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_1_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_1_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_1_CNT).BeginInit();
			this.tabPage5.SuspendLayout();
			this.GrpBasic_2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numRXDAC).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numCWFreq).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numGlitch).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numVOXTH).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numRXSPK).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numTXMIC).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numSQ).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numTone).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_2_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_2_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_2_CNT).BeginInit();
			this.tabPage6.SuspendLayout();
			this.GrpFuncKey.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_1_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_1_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_1_EN).BeginInit();
			this.GrpNumKey.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_2).BeginInit();
			this.tabPage7.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_CH_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CH_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CH_EN).BeginInit();
			this.tabPage8.SuspendLayout();
			this.GrpSelectCH.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_CHECKED_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_UNCHECK_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_UNCHECK_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_UNCHECK_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CHECKED_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CHECKED_CN).BeginInit();
			this.GrpZone.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_ZONE_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_ZONE_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_ZONE_EN).BeginInit();
			this.tabPage9.SuspendLayout();
			this.GrpFM.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numFMCH).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMSET_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMSET_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMSET_EN).BeginInit();
			this.GrpFMFreq.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numFMBFO).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numLWFreq).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numMWFreq).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numSWFreq).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numFMFreq).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMCH_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMCH_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMCH_CNT).BeginInit();
			this.tabPage10.SuspendLayout();
			this.GrpDTMFCode.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFCODE_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFCODE_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFCODE_EN).BeginInit();
			this.GrpDTMFSet.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numDecodeTH).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numDTMFGain).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFSET_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFSET_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFSET_CNT).BeginInit();
			this.tabPage11.SuspendLayout();
			this.GrpAWU.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numWSecond).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numWHour).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numWMinute).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_AWU_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_AWU_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_AWU_EN).BeginInit();
			this.GrpAlarm4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numMin4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_4_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_4_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_4_EN).BeginInit();
			this.GrpAlarm3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numMin3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_3_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_3_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_3_CN).BeginInit();
			this.GrpAlarm2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numMin2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_2_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_2_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_2_CN).BeginInit();
			this.GrpAlarm1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numMin1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_1_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_1_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_1_CN).BeginInit();
			this.GrpAPO.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numSecond).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numHour).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numMinute).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_APO_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_APO_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_APO_EN).BeginInit();
			this.tabPage12.SuspendLayout();
			this.tabControl2.SuspendLayout();
			this.tabPage14.SuspendLayout();
			this.GrpGPS.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_GPS_CNT).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_GPS_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_GPS_CN).BeginInit();
			this.GrpBT.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numBTSPKGain).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numBTMICGain).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BT_EN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BT_CN).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BT_CNT).BeginInit();
			this.toolStrip.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numBrightness).BeginInit();
			base.SuspendLayout();
			this.menuStrip.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
			this.menuStrip.Font = new System.Drawing.Font("Courier New", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mbtnFile, this.mbtnProgram, this.mbtnLanguage, this.mbtnHelp });
			this.menuStrip.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.menuStrip.Location = new System.Drawing.Point(0, 0);
			this.menuStrip.MdiWindowListItem = this.mbtnFile;
			this.menuStrip.Name = "menuStrip";
			this.menuStrip.Padding = new System.Windows.Forms.Padding(9, 2, 0, 2);
			this.menuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
			this.menuStrip.ShowItemToolTips = true;
			this.menuStrip.Size = new System.Drawing.Size(1144, 25);
			this.menuStrip.TabIndex = 38;
			this.menuStrip.Text = "menuStrip1";
			this.menuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(menuStrip_ItemClicked);
			this.mbtnFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.mbtnNew, this.mbtnOpen, this.mbtnSave, this.toolStripSeparator5, this.mbtnExit });
			this.mbtnFile.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnFile.Name = "mbtnFile";
			this.mbtnFile.ShortcutKeys = System.Windows.Forms.Keys.F | System.Windows.Forms.Keys.Alt;
			this.mbtnFile.Size = new System.Drawing.Size(58, 21);
			this.mbtnFile.Text = "文件(F)";
			this.mbtnNew.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnNew.Image = (System.Drawing.Image)resources.GetObject("mbtnNew.Image");
			this.mbtnNew.Name = "mbtnNew";
			this.mbtnNew.ShortcutKeys = System.Windows.Forms.Keys.N | System.Windows.Forms.Keys.Control;
			this.mbtnNew.Size = new System.Drawing.Size(147, 22);
			this.mbtnNew.Text = "新建";
			this.mbtnNew.Click += new System.EventHandler(mbtnNew_Click);
			this.mbtnOpen.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnOpen.Image = (System.Drawing.Image)resources.GetObject("mbtnOpen.Image");
			this.mbtnOpen.Name = "mbtnOpen";
			this.mbtnOpen.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
			this.mbtnOpen.Size = new System.Drawing.Size(147, 22);
			this.mbtnOpen.Text = "打开";
			this.mbtnOpen.Click += new System.EventHandler(mbtnOpen_Click);
			this.mbtnSave.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnSave.Image = (System.Drawing.Image)resources.GetObject("mbtnSave.Image");
			this.mbtnSave.Name = "mbtnSave";
			this.mbtnSave.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
			this.mbtnSave.Size = new System.Drawing.Size(147, 22);
			this.mbtnSave.Text = "保存";
			this.mbtnSave.Click += new System.EventHandler(mbtnSave_Click);
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new System.Drawing.Size(144, 6);
			this.mbtnExit.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnExit.Image = (System.Drawing.Image)resources.GetObject("mbtnExit.Image");
			this.mbtnExit.Name = "mbtnExit";
			this.mbtnExit.ShortcutKeys = System.Windows.Forms.Keys.Q | System.Windows.Forms.Keys.Control;
			this.mbtnExit.Size = new System.Drawing.Size(147, 22);
			this.mbtnExit.Text = "退出";
			this.mbtnExit.Click += new System.EventHandler(mbtnExit_Click);
			this.mbtnProgram.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mbtnRead, this.mbtnWrite, this.toolStripSeparator1, this.mbtnPort });
			this.mbtnProgram.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnProgram.Name = "mbtnProgram";
			this.mbtnProgram.Size = new System.Drawing.Size(59, 21);
			this.mbtnProgram.Text = "编程(P)";
			this.mbtnRead.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnRead.Image = (System.Drawing.Image)resources.GetObject("mbtnRead.Image");
			this.mbtnRead.Name = "mbtnRead";
			this.mbtnRead.ShortcutKeys = System.Windows.Forms.Keys.R | System.Windows.Forms.Keys.Control;
			this.mbtnRead.Size = new System.Drawing.Size(168, 22);
			this.mbtnRead.Text = "读取";
			this.mbtnRead.Click += new System.EventHandler(mbtnRead_Click);
			this.mbtnWrite.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnWrite.Image = (System.Drawing.Image)resources.GetObject("mbtnWrite.Image");
			this.mbtnWrite.Name = "mbtnWrite";
			this.mbtnWrite.ShortcutKeys = System.Windows.Forms.Keys.W | System.Windows.Forms.Keys.Control;
			this.mbtnWrite.Size = new System.Drawing.Size(168, 22);
			this.mbtnWrite.Text = "写入";
			this.mbtnWrite.Click += new System.EventHandler(mbtnWrite_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(165, 6);
			this.mbtnPort.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnPort.Image = (System.Drawing.Image)resources.GetObject("mbtnPort.Image");
			this.mbtnPort.Name = "mbtnPort";
			this.mbtnPort.ShortcutKeys = System.Windows.Forms.Keys.P | System.Windows.Forms.Keys.Control;
			this.mbtnPort.Size = new System.Drawing.Size(168, 22);
			this.mbtnPort.Text = "端口选择";
			this.mbtnPort.Click += new System.EventHandler(mbtnPort_Click);
			this.mbtnLanguage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.mbtnCN, this.mbtnCNT, this.mbtnEN });
			this.mbtnLanguage.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnLanguage.Name = "mbtnLanguage";
			this.mbtnLanguage.ShortcutKeys = System.Windows.Forms.Keys.L | System.Windows.Forms.Keys.Alt;
			this.mbtnLanguage.Size = new System.Drawing.Size(91, 21);
			this.mbtnLanguage.Text = "Language(L)";
			this.mbtnCN.Name = "mbtnCN";
			this.mbtnCN.Size = new System.Drawing.Size(124, 22);
			this.mbtnCN.Text = "简体中文";
			this.mbtnCN.Click += new System.EventHandler(mbtnCN_Click);
			this.mbtnCNT.Name = "mbtnCNT";
			this.mbtnCNT.Size = new System.Drawing.Size(124, 22);
			this.mbtnCNT.Text = "繁體中文";
			this.mbtnCNT.Click += new System.EventHandler(mbtnCNT_Click);
			this.mbtnEN.Name = "mbtnEN";
			this.mbtnEN.Size = new System.Drawing.Size(124, 22);
			this.mbtnEN.Text = "English";
			this.mbtnEN.Click += new System.EventHandler(mbtnEN_Click);
			this.mbtnHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.mbtnAbout });
			this.mbtnHelp.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnHelp.Name = "mbtnHelp";
			this.mbtnHelp.ShortcutKeys = System.Windows.Forms.Keys.H | System.Windows.Forms.Keys.Alt;
			this.mbtnHelp.Size = new System.Drawing.Size(61, 21);
			this.mbtnHelp.Text = "帮助(H)";
			this.mbtnAbout.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.mbtnAbout.Image = (System.Drawing.Image)resources.GetObject("mbtnAbout.Image");
			this.mbtnAbout.Name = "mbtnAbout";
			this.mbtnAbout.ShortcutKeys = System.Windows.Forms.Keys.A | System.Windows.Forms.Keys.Control;
			this.mbtnAbout.Size = new System.Drawing.Size(145, 22);
			this.mbtnAbout.Text = "关于";
			this.mbtnAbout.Click += new System.EventHandler(mbtnAbout_Click);
			this.TimerMove.Enabled = true;
			this.TimerMove.Interval = 10;
			this.TimerMove.Tick += new System.EventHandler(TimerMove_Tick);
			this.statusStrip.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
			this.statusStrip.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[7] { this.labPort, this.labCom, this.labInsert1, this.toolStripStatusLabel7, this.labDate, this.toolStripStatusLabel1, this.labCompany });
			this.statusStrip.Location = new System.Drawing.Point(0, 638);
			this.statusStrip.Name = "statusStrip";
			this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 22, 0);
			this.statusStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
			this.statusStrip.Size = new System.Drawing.Size(1144, 24);
			this.statusStrip.TabIndex = 41;
			this.statusStrip.Text = "statusStrip1";
			this.statusStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(statusStrip_ItemClicked);
			this.labPort.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.labPort.Name = "labPort";
			this.labPort.Size = new System.Drawing.Size(41, 19);
			this.labPort.Text = "端口:";
			this.labCom.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.labCom.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.labCom.Name = "labCom";
			this.labCom.Size = new System.Drawing.Size(32, 19);
			this.labCom.Text = "      ";
			this.labInsert1.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.labInsert1.ForeColor = System.Drawing.Color.Green;
			this.labInsert1.Name = "labInsert1";
			this.labInsert1.Size = new System.Drawing.Size(284, 19);
			this.labInsert1.Text = "                                                                     ";
			this.toolStripStatusLabel7.Font = new System.Drawing.Font("微软雅黑", 9.1f);
			this.toolStripStatusLabel7.Name = "toolStripStatusLabel7";
			this.toolStripStatusLabel7.Size = new System.Drawing.Size(0, 19);
			this.labDate.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.labDate.Name = "labDate";
			this.labDate.Size = new System.Drawing.Size(126, 19);
			this.labDate.Text = "2023-07-22 14:35:59";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 19);
			this.labCompany.Font = new System.Drawing.Font("仿宋", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.labCompany.ForeColor = System.Drawing.Color.OrangeRed;
			this.labCompany.Name = "labCompany";
			this.labCompany.Size = new System.Drawing.Size(0, 19);
			this.labCompany.Visible = false;
			this.timer1.Enabled = true;
			this.timer1.Interval = 1000;
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			this.imgList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
			this.imgList.ImageSize = new System.Drawing.Size(22, 22);
			this.imgList.TransparentColor = System.Drawing.Color.Transparent;
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage3);
			this.tabControl1.Controls.Add(this.tabPage4);
			this.tabControl1.Controls.Add(this.tabPage5);
			this.tabControl1.Controls.Add(this.tabPage6);
			this.tabControl1.Controls.Add(this.tabPage7);
			this.tabControl1.Controls.Add(this.tabPage8);
			this.tabControl1.Controls.Add(this.tabPage9);
			this.tabControl1.Controls.Add(this.tabPage10);
			this.tabControl1.Controls.Add(this.tabPage11);
			this.tabControl1.Controls.Add(this.tabPage12);
			this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new System.Drawing.Point(19, 60);
			this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(1110, 560);
			this.tabControl1.TabIndex = 42;
			this.tabPage1.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.GrpLockRange);
			this.tabPage1.Controls.Add(this.GrpPW);
			this.tabPage1.Controls.Add(this.GrpID);
			this.tabPage1.Controls.Add(this.GrpRange);
			this.tabPage1.Location = new System.Drawing.Point(4, 24);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new System.Drawing.Size(1102, 532);
			this.tabPage1.TabIndex = 14;
			this.tabPage1.Text = "设备信息";
			this.GrpLockRange.Controls.Add(this.label79);
			this.GrpLockRange.Controls.Add(this.label78);
			this.GrpLockRange.Controls.Add(this.label77);
			this.GrpLockRange.Controls.Add(this.label75);
			this.GrpLockRange.Controls.Add(this.label145);
			this.GrpLockRange.Controls.Add(this.label146);
			this.GrpLockRange.Controls.Add(this.cboxLock4);
			this.GrpLockRange.Controls.Add(this.label147);
			this.GrpLockRange.Controls.Add(this.numEnd4);
			this.GrpLockRange.Controls.Add(this.numStart4);
			this.GrpLockRange.Controls.Add(this.label142);
			this.GrpLockRange.Controls.Add(this.label143);
			this.GrpLockRange.Controls.Add(this.cboxLock3);
			this.GrpLockRange.Controls.Add(this.label144);
			this.GrpLockRange.Controls.Add(this.numEnd3);
			this.GrpLockRange.Controls.Add(this.numStart3);
			this.GrpLockRange.Controls.Add(this.label139);
			this.GrpLockRange.Controls.Add(this.label140);
			this.GrpLockRange.Controls.Add(this.cboxLock2);
			this.GrpLockRange.Controls.Add(this.label141);
			this.GrpLockRange.Controls.Add(this.numEnd2);
			this.GrpLockRange.Controls.Add(this.numStart2);
			this.GrpLockRange.Controls.Add(this.label138);
			this.GrpLockRange.Controls.Add(this.label137);
			this.GrpLockRange.Controls.Add(this.cboxLock1);
			this.GrpLockRange.Controls.Add(this.label136);
			this.GrpLockRange.Controls.Add(this.numEnd1);
			this.GrpLockRange.Controls.Add(this.numStart1);
			this.GrpLockRange.Controls.Add(this.PIC_LOCKRANGE_CN);
			this.GrpLockRange.Controls.Add(this.PIC_LOCKRANGE_EN);
			this.GrpLockRange.Controls.Add(this.PIC_LOCKRANGE_CNT);
			this.GrpLockRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpLockRange.Location = new System.Drawing.Point(20, 195);
			this.GrpLockRange.Name = "GrpLockRange";
			this.GrpLockRange.Size = new System.Drawing.Size(480, 330);
			this.GrpLockRange.TabIndex = 414;
			this.GrpLockRange.TabStop = false;
			this.GrpLockRange.Text = "锁定频段";
			this.label79.AutoSize = true;
			this.label79.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label79.Location = new System.Drawing.Point(378, 290);
			this.label79.Name = "label79";
			this.label79.Size = new System.Drawing.Size(36, 17);
			this.label79.TabIndex = 426;
			this.label79.Text = "MHz";
			this.label78.AutoSize = true;
			this.label78.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label78.Location = new System.Drawing.Point(378, 215);
			this.label78.Name = "label78";
			this.label78.Size = new System.Drawing.Size(36, 17);
			this.label78.TabIndex = 425;
			this.label78.Text = "MHz";
			this.label77.AutoSize = true;
			this.label77.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label77.Location = new System.Drawing.Point(378, 140);
			this.label77.Name = "label77";
			this.label77.Size = new System.Drawing.Size(36, 17);
			this.label77.TabIndex = 424;
			this.label77.Text = "MHz";
			this.label75.AutoSize = true;
			this.label75.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label75.Location = new System.Drawing.Point(378, 65);
			this.label75.Name = "label75";
			this.label75.Size = new System.Drawing.Size(36, 17);
			this.label75.TabIndex = 423;
			this.label75.Text = "MHz";
			this.label145.AutoSize = true;
			this.label145.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label145.Location = new System.Drawing.Point(252, 286);
			this.label145.Name = "label145";
			this.label145.Size = new System.Drawing.Size(39, 20);
			this.label145.TabIndex = 420;
			this.label145.Text = "——";
			this.label146.AutoSize = true;
			this.label146.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label146.Location = new System.Drawing.Point(63, 289);
			this.label146.Name = "label146";
			this.label146.Size = new System.Drawing.Size(104, 17);
			this.label146.TabIndex = 419;
			this.label146.Text = "Lock Range 4 :";
			this.label146.Visible = false;
			this.cboxLock4.BackColor = System.Drawing.Color.White;
			this.cboxLock4.DropDownHeight = 100;
			this.cboxLock4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxLock4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxLock4.FormattingEnabled = true;
			this.cboxLock4.IntegralHeight = false;
			this.cboxLock4.Items.AddRange(new object[3] { "不锁定", "仅接收", "锁定" });
			this.cboxLock4.Location = new System.Drawing.Point(170, 250);
			this.cboxLock4.Name = "cboxLock4";
			this.cboxLock4.Size = new System.Drawing.Size(110, 25);
			this.cboxLock4.TabIndex = 418;
			this.label147.AutoSize = true;
			this.label147.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label147.Location = new System.Drawing.Point(27, 254);
			this.label147.Name = "label147";
			this.label147.Size = new System.Drawing.Size(140, 17);
			this.label147.TabIndex = 417;
			this.label147.Text = "Range 4 Lock Type :";
			this.label147.Visible = false;
			this.numEnd4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numEnd4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numEnd4.Location = new System.Drawing.Point(295, 285);
			this.numEnd4.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numEnd4.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numEnd4.Name = "numEnd4";
			this.numEnd4.Size = new System.Drawing.Size(80, 25);
			this.numEnd4.TabIndex = 416;
			this.numEnd4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numEnd4.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numStart4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numStart4.Location = new System.Drawing.Point(170, 285);
			this.numStart4.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart4.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numStart4.Name = "numStart4";
			this.numStart4.Size = new System.Drawing.Size(80, 25);
			this.numStart4.TabIndex = 415;
			this.numStart4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numStart4.Value = new decimal(new int[4] { 18, 0, 0, 0 });
			this.label142.AutoSize = true;
			this.label142.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label142.Location = new System.Drawing.Point(252, 211);
			this.label142.Name = "label142";
			this.label142.Size = new System.Drawing.Size(39, 20);
			this.label142.TabIndex = 414;
			this.label142.Text = "——";
			this.label143.AutoSize = true;
			this.label143.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label143.Location = new System.Drawing.Point(63, 214);
			this.label143.Name = "label143";
			this.label143.Size = new System.Drawing.Size(104, 17);
			this.label143.TabIndex = 413;
			this.label143.Text = "Lock Range 3 :";
			this.label143.Visible = false;
			this.cboxLock3.BackColor = System.Drawing.Color.White;
			this.cboxLock3.DropDownHeight = 100;
			this.cboxLock3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxLock3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxLock3.FormattingEnabled = true;
			this.cboxLock3.IntegralHeight = false;
			this.cboxLock3.Items.AddRange(new object[3] { "不锁定", "仅接收", "锁定" });
			this.cboxLock3.Location = new System.Drawing.Point(170, 175);
			this.cboxLock3.Name = "cboxLock3";
			this.cboxLock3.Size = new System.Drawing.Size(110, 25);
			this.cboxLock3.TabIndex = 412;
			this.label144.AutoSize = true;
			this.label144.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label144.Location = new System.Drawing.Point(27, 179);
			this.label144.Name = "label144";
			this.label144.Size = new System.Drawing.Size(140, 17);
			this.label144.TabIndex = 411;
			this.label144.Text = "Range 3 Lock Type :";
			this.label144.Visible = false;
			this.numEnd3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numEnd3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numEnd3.Location = new System.Drawing.Point(295, 210);
			this.numEnd3.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numEnd3.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numEnd3.Name = "numEnd3";
			this.numEnd3.Size = new System.Drawing.Size(80, 25);
			this.numEnd3.TabIndex = 410;
			this.numEnd3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numEnd3.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numStart3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numStart3.Location = new System.Drawing.Point(170, 210);
			this.numStart3.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart3.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numStart3.Name = "numStart3";
			this.numStart3.Size = new System.Drawing.Size(80, 25);
			this.numStart3.TabIndex = 409;
			this.numStart3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numStart3.Value = new decimal(new int[4] { 18, 0, 0, 0 });
			this.label139.AutoSize = true;
			this.label139.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label139.Location = new System.Drawing.Point(252, 136);
			this.label139.Name = "label139";
			this.label139.Size = new System.Drawing.Size(39, 20);
			this.label139.TabIndex = 408;
			this.label139.Text = "——";
			this.label140.AutoSize = true;
			this.label140.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label140.Location = new System.Drawing.Point(63, 139);
			this.label140.Name = "label140";
			this.label140.Size = new System.Drawing.Size(104, 17);
			this.label140.TabIndex = 407;
			this.label140.Text = "Lock Range 2 :";
			this.label140.Visible = false;
			this.cboxLock2.BackColor = System.Drawing.Color.White;
			this.cboxLock2.DropDownHeight = 100;
			this.cboxLock2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxLock2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxLock2.FormattingEnabled = true;
			this.cboxLock2.IntegralHeight = false;
			this.cboxLock2.Items.AddRange(new object[3] { "不锁定", "仅接收", "锁定" });
			this.cboxLock2.Location = new System.Drawing.Point(170, 100);
			this.cboxLock2.Name = "cboxLock2";
			this.cboxLock2.Size = new System.Drawing.Size(110, 25);
			this.cboxLock2.TabIndex = 406;
			this.label141.AutoSize = true;
			this.label141.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label141.Location = new System.Drawing.Point(28, 103);
			this.label141.Name = "label141";
			this.label141.Size = new System.Drawing.Size(140, 17);
			this.label141.TabIndex = 405;
			this.label141.Text = "Range 2 Lock Type :";
			this.label141.Visible = false;
			this.numEnd2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numEnd2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numEnd2.Location = new System.Drawing.Point(295, 135);
			this.numEnd2.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numEnd2.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numEnd2.Name = "numEnd2";
			this.numEnd2.Size = new System.Drawing.Size(80, 25);
			this.numEnd2.TabIndex = 404;
			this.numEnd2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numEnd2.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numStart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numStart2.Location = new System.Drawing.Point(170, 135);
			this.numStart2.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart2.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numStart2.Name = "numStart2";
			this.numStart2.Size = new System.Drawing.Size(80, 25);
			this.numStart2.TabIndex = 403;
			this.numStart2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numStart2.Value = new decimal(new int[4] { 18, 0, 0, 0 });
			this.label138.AutoSize = true;
			this.label138.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.label138.Location = new System.Drawing.Point(252, 61);
			this.label138.Name = "label138";
			this.label138.Size = new System.Drawing.Size(39, 20);
			this.label138.TabIndex = 402;
			this.label138.Text = "——";
			this.label137.AutoSize = true;
			this.label137.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label137.Location = new System.Drawing.Point(63, 64);
			this.label137.Name = "label137";
			this.label137.Size = new System.Drawing.Size(104, 17);
			this.label137.TabIndex = 401;
			this.label137.Text = "Lock Range 1 :";
			this.label137.Visible = false;
			this.cboxLock1.BackColor = System.Drawing.Color.White;
			this.cboxLock1.DropDownHeight = 100;
			this.cboxLock1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxLock1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxLock1.FormattingEnabled = true;
			this.cboxLock1.IntegralHeight = false;
			this.cboxLock1.Items.AddRange(new object[3] { "不锁定", "仅接收", "锁定" });
			this.cboxLock1.Location = new System.Drawing.Point(170, 25);
			this.cboxLock1.Name = "cboxLock1";
			this.cboxLock1.Size = new System.Drawing.Size(110, 25);
			this.cboxLock1.TabIndex = 400;
			this.label136.AutoSize = true;
			this.label136.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label136.Location = new System.Drawing.Point(27, 29);
			this.label136.Name = "label136";
			this.label136.Size = new System.Drawing.Size(140, 17);
			this.label136.TabIndex = 393;
			this.label136.Text = "Range 1 Lock Type :";
			this.label136.Visible = false;
			this.numEnd1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numEnd1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numEnd1.Location = new System.Drawing.Point(295, 60);
			this.numEnd1.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numEnd1.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numEnd1.Name = "numEnd1";
			this.numEnd1.Size = new System.Drawing.Size(80, 25);
			this.numEnd1.TabIndex = 5;
			this.numEnd1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numEnd1.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numStart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5f);
			this.numStart1.Location = new System.Drawing.Point(170, 60);
			this.numStart1.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
			this.numStart1.Minimum = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numStart1.Name = "numStart1";
			this.numStart1.Size = new System.Drawing.Size(80, 25);
			this.numStart1.TabIndex = 4;
			this.numStart1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numStart1.Value = new decimal(new int[4] { 18, 0, 0, 0 });
			this.PIC_LOCKRANGE_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_LOCKRANGE_CN.Image");
			this.PIC_LOCKRANGE_CN.Location = new System.Drawing.Point(5, 19);
			this.PIC_LOCKRANGE_CN.Name = "PIC_LOCKRANGE_CN";
			this.PIC_LOCKRANGE_CN.Size = new System.Drawing.Size(470, 310);
			this.PIC_LOCKRANGE_CN.TabIndex = 401;
			this.PIC_LOCKRANGE_CN.TabStop = false;
			this.PIC_LOCKRANGE_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_LOCKRANGE_EN.Image");
			this.PIC_LOCKRANGE_EN.Location = new System.Drawing.Point(4, 20);
			this.PIC_LOCKRANGE_EN.Name = "PIC_LOCKRANGE_EN";
			this.PIC_LOCKRANGE_EN.Size = new System.Drawing.Size(470, 310);
			this.PIC_LOCKRANGE_EN.TabIndex = 422;
			this.PIC_LOCKRANGE_EN.TabStop = false;
			this.PIC_LOCKRANGE_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_LOCKRANGE_CNT.Image");
			this.PIC_LOCKRANGE_CNT.Location = new System.Drawing.Point(4, 18);
			this.PIC_LOCKRANGE_CNT.Name = "PIC_LOCKRANGE_CNT";
			this.PIC_LOCKRANGE_CNT.Size = new System.Drawing.Size(470, 310);
			this.PIC_LOCKRANGE_CNT.TabIndex = 421;
			this.PIC_LOCKRANGE_CNT.TabStop = false;
			this.GrpPW.Controls.Add(this.txtOld);
			this.GrpPW.Controls.Add(this.label29);
			this.GrpPW.Controls.Add(this.txtNew);
			this.GrpPW.Controls.Add(this.label24);
			this.GrpPW.Controls.Add(this.label20);
			this.GrpPW.Controls.Add(this.chboxChangePW);
			this.GrpPW.Controls.Add(this.PIC_PASSWORD_CN);
			this.GrpPW.Controls.Add(this.PIC_PASSWORD_EN);
			this.GrpPW.Controls.Add(this.PIC_PASSWORD_CNT);
			this.GrpPW.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpPW.Location = new System.Drawing.Point(510, 195);
			this.GrpPW.Name = "GrpPW";
			this.GrpPW.Size = new System.Drawing.Size(480, 170);
			this.GrpPW.TabIndex = 413;
			this.GrpPW.TabStop = false;
			this.GrpPW.Text = "读写频密码";
			this.txtOld.BackColor = System.Drawing.Color.White;
			this.txtOld.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtOld.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtOld.Location = new System.Drawing.Point(170, 30);
			this.txtOld.MaxLength = 6;
			this.txtOld.Multiline = true;
			this.txtOld.Name = "txtOld";
			this.txtOld.Size = new System.Drawing.Size(160, 25);
			this.txtOld.TabIndex = 5;
			this.txtOld.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtOld.TextChanged += new System.EventHandler(txtOld_TextChanged);
			this.label29.AutoSize = true;
			this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label29.Location = new System.Drawing.Point(64, 35);
			this.label29.Name = "label29";
			this.label29.Size = new System.Drawing.Size(103, 17);
			this.label29.TabIndex = 392;
			this.label29.Text = "Old Password :";
			this.label29.Visible = false;
			this.txtNew.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f);
			this.txtNew.Location = new System.Drawing.Point(170, 70);
			this.txtNew.MaxLength = 6;
			this.txtNew.Multiline = true;
			this.txtNew.Name = "txtNew";
			this.txtNew.ReadOnly = true;
			this.txtNew.Size = new System.Drawing.Size(160, 25);
			this.txtNew.TabIndex = 6;
			this.txtNew.TextChanged += new System.EventHandler(txtNew_TextChanged);
			this.label24.AutoSize = true;
			this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label24.Location = new System.Drawing.Point(59, 75);
			this.label24.Name = "label24";
			this.label24.Size = new System.Drawing.Size(108, 17);
			this.label24.TabIndex = 394;
			this.label24.Text = "New Password :";
			this.label24.Visible = false;
			this.label20.AutoSize = true;
			this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new System.Drawing.Point(186, 118);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(119, 17);
			this.label20.TabIndex = 399;
			this.label20.Text = "Update Password";
			this.label20.Visible = false;
			this.chboxChangePW.AutoSize = true;
			this.chboxChangePW.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxChangePW.Location = new System.Drawing.Point(170, 120);
			this.chboxChangePW.Name = "chboxChangePW";
			this.chboxChangePW.Size = new System.Drawing.Size(15, 14);
			this.chboxChangePW.TabIndex = 7;
			this.chboxChangePW.UseVisualStyleBackColor = true;
			this.chboxChangePW.CheckedChanged += new System.EventHandler(chboxChangePW_CheckedChanged);
			this.PIC_PASSWORD_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_PASSWORD_CN.Image");
			this.PIC_PASSWORD_CN.Location = new System.Drawing.Point(3, 18);
			this.PIC_PASSWORD_CN.Name = "PIC_PASSWORD_CN";
			this.PIC_PASSWORD_CN.Size = new System.Drawing.Size(470, 150);
			this.PIC_PASSWORD_CN.TabIndex = 397;
			this.PIC_PASSWORD_CN.TabStop = false;
			this.PIC_PASSWORD_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_PASSWORD_EN.Image");
			this.PIC_PASSWORD_EN.Location = new System.Drawing.Point(6, 20);
			this.PIC_PASSWORD_EN.Name = "PIC_PASSWORD_EN";
			this.PIC_PASSWORD_EN.Size = new System.Drawing.Size(470, 150);
			this.PIC_PASSWORD_EN.TabIndex = 401;
			this.PIC_PASSWORD_EN.TabStop = false;
			this.PIC_PASSWORD_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_PASSWORD_CNT.Image");
			this.PIC_PASSWORD_CNT.Location = new System.Drawing.Point(4, 18);
			this.PIC_PASSWORD_CNT.Name = "PIC_PASSWORD_CNT";
			this.PIC_PASSWORD_CNT.Size = new System.Drawing.Size(470, 150);
			this.PIC_PASSWORD_CNT.TabIndex = 400;
			this.PIC_PASSWORD_CNT.TabStop = false;
			this.GrpID.Controls.Add(this.txtName);
			this.GrpID.Controls.Add(this.label4);
			this.GrpID.Controls.Add(this.PIC_NAME_CN);
			this.GrpID.Controls.Add(this.PIC_NAME_CNT);
			this.GrpID.Controls.Add(this.PIC_NAME_EN);
			this.GrpID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpID.Location = new System.Drawing.Point(510, 20);
			this.GrpID.Name = "GrpID";
			this.GrpID.Size = new System.Drawing.Size(480, 170);
			this.GrpID.TabIndex = 412;
			this.GrpID.TabStop = false;
			this.GrpID.Text = "本机名称";
			this.txtName.BackColor = System.Drawing.Color.White;
			this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtName.Location = new System.Drawing.Point(205, 75);
			this.txtName.MaxLength = 16;
			this.txtName.Multiline = true;
			this.txtName.Name = "txtName";
			this.txtName.Size = new System.Drawing.Size(160, 25);
			this.txtName.TabIndex = 2;
			this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtName.TextChanged += new System.EventHandler(txtName_TextChanged);
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new System.Drawing.Point(123, 77);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(79, 20);
			this.label4.TabIndex = 392;
			this.label4.Text = "本机名称：";
			this.label4.Visible = false;
			this.PIC_NAME_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_NAME_CN.Image");
			this.PIC_NAME_CN.Location = new System.Drawing.Point(5, 17);
			this.PIC_NAME_CN.Name = "PIC_NAME_CN";
			this.PIC_NAME_CN.Size = new System.Drawing.Size(470, 150);
			this.PIC_NAME_CN.TabIndex = 400;
			this.PIC_NAME_CN.TabStop = false;
			this.PIC_NAME_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_NAME_CNT.Image");
			this.PIC_NAME_CNT.Location = new System.Drawing.Point(4, 16);
			this.PIC_NAME_CNT.Name = "PIC_NAME_CNT";
			this.PIC_NAME_CNT.Size = new System.Drawing.Size(470, 150);
			this.PIC_NAME_CNT.TabIndex = 401;
			this.PIC_NAME_CNT.TabStop = false;
			this.PIC_NAME_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_NAME_EN.Image");
			this.PIC_NAME_EN.Location = new System.Drawing.Point(4, 20);
			this.PIC_NAME_EN.Name = "PIC_NAME_EN";
			this.PIC_NAME_EN.Size = new System.Drawing.Size(470, 147);
			this.PIC_NAME_EN.TabIndex = 402;
			this.PIC_NAME_EN.TabStop = false;
			this.GrpRange.Controls.Add(this.label135);
			this.GrpRange.Controls.Add(this.textBox2);
			this.GrpRange.Controls.Add(this.label134);
			this.GrpRange.Controls.Add(this.txtRange);
			this.GrpRange.Controls.Add(this.label28);
			this.GrpRange.Controls.Add(this.PIC_RANGE_CN);
			this.GrpRange.Controls.Add(this.PIC_RANGE_CNT);
			this.GrpRange.Controls.Add(this.PIC_RANGE_EN);
			this.GrpRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpRange.Location = new System.Drawing.Point(20, 20);
			this.GrpRange.Name = "GrpRange";
			this.GrpRange.Size = new System.Drawing.Size(480, 170);
			this.GrpRange.TabIndex = 411;
			this.GrpRange.TabStop = false;
			this.GrpRange.Text = "工作频段";
			this.label135.AutoSize = true;
			this.label135.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label135.Location = new System.Drawing.Point(36, 113);
			this.label135.Name = "label135";
			this.label135.Size = new System.Drawing.Size(421, 34);
			this.label135.TabIndex = 395;
			this.label135.Text = "Note: The above ranges are only open for software input\r\n and are not actual usable ranges.";
			this.label135.Visible = false;
			this.textBox2.BackColor = System.Drawing.SystemColors.Control;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.textBox2.Location = new System.Drawing.Point(170, 70);
			this.textBox2.MaxLength = 16;
			this.textBox2.Multiline = true;
			this.textBox2.Name = "textBox2";
			this.textBox2.ReadOnly = true;
			this.textBox2.Size = new System.Drawing.Size(160, 25);
			this.textBox2.TabIndex = 393;
			this.textBox2.Text = "840MHz - 1GHz";
			this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label134.AutoSize = true;
			this.label134.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label134.Location = new System.Drawing.Point(97, 75);
			this.label134.Name = "label134";
			this.label134.Size = new System.Drawing.Size(70, 17);
			this.label134.TabIndex = 394;
			this.label134.Text = "Range 2 :";
			this.label134.Visible = false;
			this.txtRange.BackColor = System.Drawing.SystemColors.Control;
			this.txtRange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtRange.Location = new System.Drawing.Point(170, 30);
			this.txtRange.MaxLength = 16;
			this.txtRange.Multiline = true;
			this.txtRange.Name = "txtRange";
			this.txtRange.ReadOnly = true;
			this.txtRange.Size = new System.Drawing.Size(160, 25);
			this.txtRange.TabIndex = 0;
			this.txtRange.Text = "18MHz - 660MHz";
			this.txtRange.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label28.AutoSize = true;
			this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label28.Location = new System.Drawing.Point(97, 35);
			this.label28.Name = "label28";
			this.label28.Size = new System.Drawing.Size(70, 17);
			this.label28.TabIndex = 392;
			this.label28.Text = "Range 1 :";
			this.label28.Visible = false;
			this.PIC_RANGE_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_RANGE_CN.Image");
			this.PIC_RANGE_CN.Location = new System.Drawing.Point(3, 17);
			this.PIC_RANGE_CN.Name = "PIC_RANGE_CN";
			this.PIC_RANGE_CN.Size = new System.Drawing.Size(470, 150);
			this.PIC_RANGE_CN.TabIndex = 396;
			this.PIC_RANGE_CN.TabStop = false;
			this.PIC_RANGE_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_RANGE_CNT.Image");
			this.PIC_RANGE_CNT.Location = new System.Drawing.Point(2, 17);
			this.PIC_RANGE_CNT.Name = "PIC_RANGE_CNT";
			this.PIC_RANGE_CNT.Size = new System.Drawing.Size(470, 150);
			this.PIC_RANGE_CNT.TabIndex = 397;
			this.PIC_RANGE_CNT.TabStop = false;
			this.PIC_RANGE_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_RANGE_EN.Image");
			this.PIC_RANGE_EN.Location = new System.Drawing.Point(2, 18);
			this.PIC_RANGE_EN.Name = "PIC_RANGE_EN";
			this.PIC_RANGE_EN.Size = new System.Drawing.Size(470, 150);
			this.PIC_RANGE_EN.TabIndex = 398;
			this.PIC_RANGE_EN.TabStop = false;
			this.tabPage3.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage3.Controls.Add(this.GrpPicture);
			this.tabPage3.Controls.Add(this.GrpPowerOn);
			this.tabPage3.Location = new System.Drawing.Point(4, 24);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new System.Drawing.Size(1102, 532);
			this.tabPage3.TabIndex = 20;
			this.tabPage3.Text = "开机设置";
			this.GrpPicture.Controls.Add(this.chboxWRLogo);
			this.GrpPicture.Controls.Add(this.label7);
			this.GrpPicture.Controls.Add(this.BtnPPSub);
			this.GrpPicture.Controls.Add(this.label123);
			this.GrpPicture.Controls.Add(this.labCntPIC);
			this.GrpPicture.Controls.Add(this.BtnWritePIC);
			this.GrpPicture.Controls.Add(this.BtnPPlus);
			this.GrpPicture.Controls.Add(this.BtnOpenPIC);
			this.GrpPicture.Controls.Add(this.panel1);
			this.GrpPicture.Controls.Add(this.BtnPDown);
			this.GrpPicture.Controls.Add(this.BtnPRight);
			this.GrpPicture.Controls.Add(this.BtnPUp);
			this.GrpPicture.Controls.Add(this.BtnPLeft);
			this.GrpPicture.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpPicture.Location = new System.Drawing.Point(460, 20);
			this.GrpPicture.Name = "GrpPicture";
			this.GrpPicture.Size = new System.Drawing.Size(400, 480);
			this.GrpPicture.TabIndex = 412;
			this.GrpPicture.TabStop = false;
			this.GrpPicture.Text = "开机圖片编辑";
			this.chboxWRLogo.AutoSize = true;
			this.chboxWRLogo.Location = new System.Drawing.Point(23, 321);
			this.chboxWRLogo.Name = "chboxWRLogo";
			this.chboxWRLogo.Size = new System.Drawing.Size(87, 21);
			this.chboxWRLogo.TabIndex = 285;
			this.chboxWRLogo.Text = "跟随写频";
			this.chboxWRLogo.UseVisualStyleBackColor = true;
			this.chboxWRLogo.CheckedChanged += new System.EventHandler(chboxWRLogo_CheckedChanged);
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = System.Drawing.Color.Red;
			this.label7.Location = new System.Drawing.Point(346, 203);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(34, 20);
			this.label7.TabIndex = 284;
			this.label7.Text = "2:1";
			this.BtnPPSub.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.BtnPPSub.Location = new System.Drawing.Point(225, 270);
			this.BtnPPSub.Name = "BtnPPSub";
			this.BtnPPSub.Size = new System.Drawing.Size(25, 25);
			this.BtnPPSub.TabIndex = 283;
			this.BtnPPSub.Text = "-";
			this.BtnPPSub.UseVisualStyleBackColor = true;
			this.BtnPPSub.Click += new System.EventHandler(BtnPPSub_Click);
			this.BtnPPSub.MouseDown += new System.Windows.Forms.MouseEventHandler(BtnPPSub_MouseDown);
			this.BtnPPSub.MouseUp += new System.Windows.Forms.MouseEventHandler(BtnPPSub_MouseUp);
			this.label123.AutoSize = true;
			this.label123.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label123.Location = new System.Drawing.Point(358, 233);
			this.label123.Name = "label123";
			this.label123.Size = new System.Drawing.Size(20, 17);
			this.label123.TabIndex = 279;
			this.label123.Text = "/4";
			this.labCntPIC.AutoSize = true;
			this.labCntPIC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.labCntPIC.Location = new System.Drawing.Point(348, 233);
			this.labCntPIC.Name = "labCntPIC";
			this.labCntPIC.Size = new System.Drawing.Size(16, 17);
			this.labCntPIC.TabIndex = 278;
			this.labCntPIC.Text = "0";
			this.BtnWritePIC.Location = new System.Drawing.Point(20, 270);
			this.BtnWritePIC.Name = "BtnWritePIC";
			this.BtnWritePIC.Size = new System.Drawing.Size(90, 30);
			this.BtnWritePIC.TabIndex = 277;
			this.BtnWritePIC.Text = "写入";
			this.BtnWritePIC.UseVisualStyleBackColor = true;
			this.BtnWritePIC.Click += new System.EventHandler(BtnWritePIC_Click);
			this.BtnPPlus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.BtnPPlus.Location = new System.Drawing.Point(225, 220);
			this.BtnPPlus.Name = "BtnPPlus";
			this.BtnPPlus.Size = new System.Drawing.Size(25, 25);
			this.BtnPPlus.TabIndex = 282;
			this.BtnPPlus.Text = "+";
			this.BtnPPlus.UseVisualStyleBackColor = true;
			this.BtnPPlus.Click += new System.EventHandler(BtnPPlus_Click);
			this.BtnPPlus.MouseDown += new System.Windows.Forms.MouseEventHandler(BtnPPlus_MouseDown);
			this.BtnOpenPIC.Location = new System.Drawing.Point(20, 220);
			this.BtnOpenPIC.Name = "BtnOpenPIC";
			this.BtnOpenPIC.Size = new System.Drawing.Size(90, 30);
			this.BtnOpenPIC.TabIndex = 276;
			this.BtnOpenPIC.Text = "导入";
			this.BtnOpenPIC.UseVisualStyleBackColor = true;
			this.BtnOpenPIC.Click += new System.EventHandler(BtnOpenPIC_Click);
			this.panel1.Controls.Add(this.Pic_Startup);
			this.panel1.Controls.Add(this.Pic_Startup_2);
			this.panel1.Location = new System.Drawing.Point(20, 20);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(360, 180);
			this.panel1.TabIndex = 277;
			this.Pic_Startup.BackColor = System.Drawing.Color.White;
			this.Pic_Startup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.Pic_Startup.Location = new System.Drawing.Point(0, 0);
			this.Pic_Startup.Name = "Pic_Startup";
			this.Pic_Startup.Size = new System.Drawing.Size(128, 64);
			this.Pic_Startup.TabIndex = 276;
			this.Pic_Startup.TabStop = false;
			this.Pic_Startup_2.BackColor = System.Drawing.Color.White;
			this.Pic_Startup_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.Pic_Startup_2.Image = (System.Drawing.Image)resources.GetObject("Pic_Startup_2.Image");
			this.Pic_Startup_2.InitialImage = null;
			this.Pic_Startup_2.Location = new System.Drawing.Point(0, 0);
			this.Pic_Startup_2.Name = "Pic_Startup_2";
			this.Pic_Startup_2.Size = new System.Drawing.Size(360, 180);
			this.Pic_Startup_2.TabIndex = 275;
			this.Pic_Startup_2.TabStop = false;
			this.BtnPDown.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.BtnPDown.Location = new System.Drawing.Point(155, 270);
			this.BtnPDown.Name = "BtnPDown";
			this.BtnPDown.Size = new System.Drawing.Size(25, 25);
			this.BtnPDown.TabIndex = 280;
			this.BtnPDown.Text = "▼";
			this.BtnPDown.UseVisualStyleBackColor = true;
			this.BtnPDown.Click += new System.EventHandler(BtnPDown_Click);
			this.BtnPDown.MouseDown += new System.Windows.Forms.MouseEventHandler(BtnPDown_MouseDown);
			this.BtnPDown.MouseUp += new System.Windows.Forms.MouseEventHandler(BtnPDown_MouseUp);
			this.BtnPRight.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.BtnPRight.Location = new System.Drawing.Point(180, 245);
			this.BtnPRight.Name = "BtnPRight";
			this.BtnPRight.Size = new System.Drawing.Size(25, 25);
			this.BtnPRight.TabIndex = 281;
			this.BtnPRight.Text = "▶";
			this.BtnPRight.UseVisualStyleBackColor = true;
			this.BtnPRight.Click += new System.EventHandler(BtnPRight_Click);
			this.BtnPRight.MouseDown += new System.Windows.Forms.MouseEventHandler(BtnPRight_MouseDown);
			this.BtnPRight.MouseUp += new System.Windows.Forms.MouseEventHandler(BtnPRight_MouseUp);
			this.BtnPUp.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.BtnPUp.Location = new System.Drawing.Point(155, 220);
			this.BtnPUp.Name = "BtnPUp";
			this.BtnPUp.Size = new System.Drawing.Size(25, 25);
			this.BtnPUp.TabIndex = 278;
			this.BtnPUp.Text = "▲";
			this.BtnPUp.UseVisualStyleBackColor = true;
			this.BtnPUp.Click += new System.EventHandler(BtnPUp_Click);
			this.BtnPUp.MouseDown += new System.Windows.Forms.MouseEventHandler(BtnPUp_MouseDown);
			this.BtnPUp.MouseUp += new System.Windows.Forms.MouseEventHandler(BtnPUp_MouseUp);
			this.BtnPLeft.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.BtnPLeft.Location = new System.Drawing.Point(130, 245);
			this.BtnPLeft.Name = "BtnPLeft";
			this.BtnPLeft.Size = new System.Drawing.Size(25, 25);
			this.BtnPLeft.TabIndex = 279;
			this.BtnPLeft.Text = "◀";
			this.BtnPLeft.UseVisualStyleBackColor = true;
			this.BtnPLeft.Click += new System.EventHandler(BtnPLeft_Click);
			this.BtnPLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(BtnPLeft_MouseDown);
			this.BtnPLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(BtnPLeft_MouseUp);
			this.GrpPowerOn.Controls.Add(this.label151);
			this.GrpPowerOn.Controls.Add(this.label150);
			this.GrpPowerOn.Controls.Add(this.label149);
			this.GrpPowerOn.Controls.Add(this.label148);
			this.GrpPowerOn.Controls.Add(this.label127);
			this.GrpPowerOn.Controls.Add(this.txtStartPW);
			this.GrpPowerOn.Controls.Add(this.chboxStartPW);
			this.GrpPowerOn.Controls.Add(this.chboxStartBeep);
			this.GrpPowerOn.Controls.Add(this.label130);
			this.GrpPowerOn.Controls.Add(this.label128);
			this.GrpPowerOn.Controls.Add(this.numStartColume);
			this.GrpPowerOn.Controls.Add(this.label126);
			this.GrpPowerOn.Controls.Add(this.numStartLine);
			this.GrpPowerOn.Controls.Add(this.chboxStartPIC);
			this.GrpPowerOn.Controls.Add(this.chboxStartupLab);
			this.GrpPowerOn.Controls.Add(this.txtStart);
			this.GrpPowerOn.Controls.Add(this.PIC_START_CN);
			this.GrpPowerOn.Controls.Add(this.PIC_START_EN);
			this.GrpPowerOn.Controls.Add(this.PIC_START_CNT);
			this.GrpPowerOn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpPowerOn.Location = new System.Drawing.Point(20, 20);
			this.GrpPowerOn.Name = "GrpPowerOn";
			this.GrpPowerOn.Size = new System.Drawing.Size(420, 480);
			this.GrpPowerOn.TabIndex = 411;
			this.GrpPowerOn.TabStop = false;
			this.GrpPowerOn.Text = "开机设置";
			this.label151.AutoSize = true;
			this.label151.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label151.Location = new System.Drawing.Point(101, 30);
			this.label151.Name = "label151";
			this.label151.Size = new System.Drawing.Size(121, 20);
			this.label151.TabIndex = 435;
			this.label151.Text = "使用开机提示信息";
			this.label151.Visible = false;
			this.label150.AutoSize = true;
			this.label150.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label150.Location = new System.Drawing.Point(36, 230);
			this.label150.Name = "label150";
			this.label150.Size = new System.Drawing.Size(93, 20);
			this.label150.TabIndex = 434;
			this.label150.Text = "使用开机密码";
			this.label150.Visible = false;
			this.label149.AutoSize = true;
			this.label149.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label149.Location = new System.Drawing.Point(35, 395);
			this.label149.Name = "label149";
			this.label149.Size = new System.Drawing.Size(107, 20);
			this.label149.TabIndex = 433;
			this.label149.Text = "使用开机提示音";
			this.label149.Visible = false;
			this.label148.AutoSize = true;
			this.label148.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label148.Location = new System.Drawing.Point(36, 344);
			this.label148.Name = "label148";
			this.label148.Size = new System.Drawing.Size(93, 20);
			this.label148.TabIndex = 432;
			this.label148.Text = "显示开机图片";
			this.label148.Visible = false;
			this.label127.AutoSize = true;
			this.label127.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label127.Location = new System.Drawing.Point(22, 262);
			this.label127.Name = "label127";
			this.label127.Size = new System.Drawing.Size(65, 20);
			this.label127.TabIndex = 431;
			this.label127.Text = "开机密码";
			this.label127.Visible = false;
			this.txtStartPW.BackColor = System.Drawing.Color.White;
			this.txtStartPW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtStartPW.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtStartPW.Location = new System.Drawing.Point(20, 285);
			this.txtStartPW.MaxLength = 16;
			this.txtStartPW.Multiline = true;
			this.txtStartPW.Name = "txtStartPW";
			this.txtStartPW.Size = new System.Drawing.Size(289, 28);
			this.txtStartPW.TabIndex = 430;
			this.txtStartPW.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.chboxStartPW.AutoSize = true;
			this.chboxStartPW.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxStartPW.Location = new System.Drawing.Point(20, 235);
			this.chboxStartPW.Name = "chboxStartPW";
			this.chboxStartPW.Size = new System.Drawing.Size(15, 14);
			this.chboxStartPW.TabIndex = 429;
			this.chboxStartPW.UseVisualStyleBackColor = true;
			this.chboxStartBeep.AutoSize = true;
			this.chboxStartBeep.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxStartBeep.Location = new System.Drawing.Point(20, 400);
			this.chboxStartBeep.Name = "chboxStartBeep";
			this.chboxStartBeep.Size = new System.Drawing.Size(15, 14);
			this.chboxStartBeep.TabIndex = 428;
			this.chboxStartBeep.UseVisualStyleBackColor = true;
			this.label130.AutoSize = true;
			this.label130.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label130.Location = new System.Drawing.Point(23, 152);
			this.label130.Name = "label130";
			this.label130.Size = new System.Drawing.Size(107, 20);
			this.label130.TabIndex = 427;
			this.label130.Text = "开机提示信息：";
			this.label130.Visible = false;
			this.label128.AutoSize = true;
			this.label128.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label128.Location = new System.Drawing.Point(103, 110);
			this.label128.Name = "label128";
			this.label128.Size = new System.Drawing.Size(135, 20);
			this.label128.TabIndex = 426;
			this.label128.Text = "开机提示信息起始列";
			this.label128.Visible = false;
			this.numStartColume.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numStartColume.Location = new System.Drawing.Point(20, 110);
			this.numStartColume.Maximum = new decimal(new int[4] { 127, 0, 0, 0 });
			this.numStartColume.Name = "numStartColume";
			this.numStartColume.Size = new System.Drawing.Size(80, 23);
			this.numStartColume.TabIndex = 425;
			this.numStartColume.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label126.AutoSize = true;
			this.label126.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label126.Location = new System.Drawing.Point(102, 70);
			this.label126.Name = "label126";
			this.label126.Size = new System.Drawing.Size(135, 20);
			this.label126.TabIndex = 424;
			this.label126.Text = "开机提示信息起始行";
			this.label126.Visible = false;
			this.numStartLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numStartLine.Location = new System.Drawing.Point(20, 70);
			this.numStartLine.Maximum = new decimal(new int[4] { 7, 0, 0, 0 });
			this.numStartLine.Name = "numStartLine";
			this.numStartLine.Size = new System.Drawing.Size(80, 23);
			this.numStartLine.TabIndex = 423;
			this.numStartLine.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.chboxStartPIC.AutoSize = true;
			this.chboxStartPIC.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxStartPIC.Location = new System.Drawing.Point(20, 350);
			this.chboxStartPIC.Name = "chboxStartPIC";
			this.chboxStartPIC.Size = new System.Drawing.Size(15, 14);
			this.chboxStartPIC.TabIndex = 422;
			this.chboxStartPIC.UseVisualStyleBackColor = true;
			this.chboxStartupLab.AutoSize = true;
			this.chboxStartupLab.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxStartupLab.Location = new System.Drawing.Point(85, 35);
			this.chboxStartupLab.Name = "chboxStartupLab";
			this.chboxStartupLab.Size = new System.Drawing.Size(15, 14);
			this.chboxStartupLab.TabIndex = 421;
			this.chboxStartupLab.UseVisualStyleBackColor = true;
			this.txtStart.BackColor = System.Drawing.Color.White;
			this.txtStart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtStart.Location = new System.Drawing.Point(20, 175);
			this.txtStart.MaxLength = 32;
			this.txtStart.Multiline = true;
			this.txtStart.Name = "txtStart";
			this.txtStart.Size = new System.Drawing.Size(289, 28);
			this.txtStart.TabIndex = 420;
			this.txtStart.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PIC_START_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_START_CN.Image");
			this.PIC_START_CN.Location = new System.Drawing.Point(4, 18);
			this.PIC_START_CN.Name = "PIC_START_CN";
			this.PIC_START_CN.Size = new System.Drawing.Size(410, 455);
			this.PIC_START_CN.TabIndex = 436;
			this.PIC_START_CN.TabStop = false;
			this.PIC_START_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_START_EN.Image");
			this.PIC_START_EN.Location = new System.Drawing.Point(3, 18);
			this.PIC_START_EN.Name = "PIC_START_EN";
			this.PIC_START_EN.Size = new System.Drawing.Size(410, 455);
			this.PIC_START_EN.TabIndex = 438;
			this.PIC_START_EN.TabStop = false;
			this.PIC_START_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_START_CNT.Image");
			this.PIC_START_CNT.Location = new System.Drawing.Point(4, 19);
			this.PIC_START_CNT.Name = "PIC_START_CNT";
			this.PIC_START_CNT.Size = new System.Drawing.Size(410, 455);
			this.PIC_START_CNT.TabIndex = 437;
			this.PIC_START_CNT.TabStop = false;
			this.tabPage4.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage4.Controls.Add(this.GrpBasic_1);
			this.tabPage4.Location = new System.Drawing.Point(4, 24);
			this.tabPage4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tabPage4.Name = "tabPage4";
			this.tabPage4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tabPage4.Size = new System.Drawing.Size(1102, 532);
			this.tabPage4.TabIndex = 3;
			this.tabPage4.Text = "基本设置 1";
			this.GrpBasic_1.Controls.Add(this.numBrightness);
			this.GrpBasic_1.Controls.Add(this.label15);
			this.GrpBasic_1.Controls.Add(this.cboxLED);
			this.GrpBasic_1.Controls.Add(this.label11);
			this.GrpBasic_1.Controls.Add(this.numContrast);
			this.GrpBasic_1.Controls.Add(this.label129);
			this.GrpBasic_1.Controls.Add(this.numCHB);
			this.GrpBasic_1.Controls.Add(this.numZoneOfB);
			this.GrpBasic_1.Controls.Add(this.cboxDW);
			this.GrpBasic_1.Controls.Add(this.label27);
			this.GrpBasic_1.Controls.Add(this.label21);
			this.GrpBasic_1.Controls.Add(this.label30);
			this.GrpBasic_1.Controls.Add(this.label56);
			this.GrpBasic_1.Controls.Add(this.cboxDisModeB);
			this.GrpBasic_1.Controls.Add(this.label57);
			this.GrpBasic_1.Controls.Add(this.cboxWorkModeB);
			this.GrpBasic_1.Controls.Add(this.cboxMainPTT);
			this.GrpBasic_1.Controls.Add(this.label13);
			this.GrpBasic_1.Controls.Add(this.numCHA);
			this.GrpBasic_1.Controls.Add(this.numZoneOfA);
			this.GrpBasic_1.Controls.Add(this.label157);
			this.GrpBasic_1.Controls.Add(this.label156);
			this.GrpBasic_1.Controls.Add(this.label155);
			this.GrpBasic_1.Controls.Add(this.cboxDisModeA);
			this.GrpBasic_1.Controls.Add(this.label154);
			this.GrpBasic_1.Controls.Add(this.cboxWorkModeA);
			this.GrpBasic_1.Controls.Add(this.label19);
			this.GrpBasic_1.Controls.Add(this.cboxMainRange);
			this.GrpBasic_1.Controls.Add(this.label1);
			this.GrpBasic_1.Controls.Add(this.cboxAlarmType);
			this.GrpBasic_1.Controls.Add(this.cboxTalkaround);
			this.GrpBasic_1.Controls.Add(this.label32);
			this.GrpBasic_1.Controls.Add(this.cboxScanDwell);
			this.GrpBasic_1.Controls.Add(this.label5);
			this.GrpBasic_1.Controls.Add(this.cboxSaveStart);
			this.GrpBasic_1.Controls.Add(this.label10);
			this.GrpBasic_1.Controls.Add(this.label152);
			this.GrpBasic_1.Controls.Add(this.cboxTProtect);
			this.GrpBasic_1.Controls.Add(this.cboxVoicePrompt);
			this.GrpBasic_1.Controls.Add(this.label3);
			this.GrpBasic_1.Controls.Add(this.cboxKeyBeep);
			this.GrpBasic_1.Controls.Add(this.label2);
			this.GrpBasic_1.Controls.Add(this.cboxKeyLock);
			this.GrpBasic_1.Controls.Add(this.label23);
			this.GrpBasic_1.Controls.Add(this.cboxScanReturn);
			this.GrpBasic_1.Controls.Add(this.label55);
			this.GrpBasic_1.Controls.Add(this.cboxLockTimer);
			this.GrpBasic_1.Controls.Add(this.label22);
			this.GrpBasic_1.Controls.Add(this.cboxScanDir);
			this.GrpBasic_1.Controls.Add(this.label54);
			this.GrpBasic_1.Controls.Add(this.cboxStep);
			this.GrpBasic_1.Controls.Add(this.cboxLEDTimer);
			this.GrpBasic_1.Controls.Add(this.cboxScanMode);
			this.GrpBasic_1.Controls.Add(this.label53);
			this.GrpBasic_1.Controls.Add(this.label52);
			this.GrpBasic_1.Controls.Add(this.label25);
			this.GrpBasic_1.Controls.Add(this.cboxSaveMode);
			this.GrpBasic_1.Controls.Add(this.label9);
			this.GrpBasic_1.Controls.Add(this.cboxTXPri);
			this.GrpBasic_1.Controls.Add(this.label51);
			this.GrpBasic_1.Controls.Add(this.cboxMenuTimer);
			this.GrpBasic_1.Controls.Add(this.label26);
			this.GrpBasic_1.Controls.Add(this.PIC_BASIC_1_CNT);
			this.GrpBasic_1.Controls.Add(this.PIC_BASIC_1_EN);
			this.GrpBasic_1.Controls.Add(this.PIC_BASIC_1_CN);
			this.GrpBasic_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpBasic_1.Location = new System.Drawing.Point(20, 10);
			this.GrpBasic_1.Name = "GrpBasic_1";
			this.GrpBasic_1.Size = new System.Drawing.Size(1000, 510);
			this.GrpBasic_1.TabIndex = 396;
			this.GrpBasic_1.TabStop = false;
			this.GrpBasic_1.Text = "基本设置 1";
			this.cboxLED.BackColor = System.Drawing.Color.White;
			this.cboxLED.DropDownHeight = 100;
			this.cboxLED.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxLED.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxLED.FormattingEnabled = true;
			this.cboxLED.IntegralHeight = false;
			this.cboxLED.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxLED.Location = new System.Drawing.Point(210, 300);
			this.cboxLED.Name = "cboxLED";
			this.cboxLED.Size = new System.Drawing.Size(110, 25);
			this.cboxLED.TabIndex = 577;
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new System.Drawing.Point(134, 304);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(73, 17);
			this.label11.TabIndex = 578;
			this.label11.Text = "Backlight :";
			this.label11.Visible = false;
			this.numContrast.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numContrast.Location = new System.Drawing.Point(210, 420);
			this.numContrast.Maximum = new decimal(new int[4] { 30, 0, 0, 0 });
			this.numContrast.Name = "numContrast";
			this.numContrast.Size = new System.Drawing.Size(110, 23);
			this.numContrast.TabIndex = 576;
			this.numContrast.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numContrast.Value = new decimal(new int[4] { 13, 0, 0, 0 });
			this.label129.AutoSize = true;
			this.label129.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label129.Location = new System.Drawing.Point(107, 424);
			this.label129.Name = "label129";
			this.label129.Size = new System.Drawing.Size(100, 17);
			this.label129.TabIndex = 575;
			this.label129.Text = "LCD Contrast :";
			this.label129.Visible = false;
			this.numCHB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numCHB.Location = new System.Drawing.Point(840, 340);
			this.numCHB.Maximum = new decimal(new int[4] { 999, 0, 0, 0 });
			this.numCHB.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numCHB.Name = "numCHB";
			this.numCHB.Size = new System.Drawing.Size(110, 23);
			this.numCHB.TabIndex = 552;
			this.numCHB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numCHB.Value = new decimal(new int[4] { 2, 0, 0, 0 });
			this.numZoneOfB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numZoneOfB.Location = new System.Drawing.Point(840, 300);
			this.numZoneOfB.Maximum = new decimal(new int[4] { 250, 0, 0, 0 });
			this.numZoneOfB.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numZoneOfB.Name = "numZoneOfB";
			this.numZoneOfB.Size = new System.Drawing.Size(110, 23);
			this.numZoneOfB.TabIndex = 551;
			this.numZoneOfB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numZoneOfB.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.cboxDW.BackColor = System.Drawing.Color.White;
			this.cboxDW.DropDownHeight = 100;
			this.cboxDW.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxDW.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxDW.FormattingEnabled = true;
			this.cboxDW.IntegralHeight = false;
			this.cboxDW.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxDW.Location = new System.Drawing.Point(840, 420);
			this.cboxDW.Name = "cboxDW";
			this.cboxDW.Size = new System.Drawing.Size(110, 25);
			this.cboxDW.TabIndex = 464;
			this.label27.AutoSize = true;
			this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label27.Location = new System.Drawing.Point(736, 424);
			this.label27.Name = "label27";
			this.label27.Size = new System.Drawing.Size(101, 17);
			this.label27.TabIndex = 465;
			this.label27.Text = "Dual Standby :";
			this.label27.Visible = false;
			this.label21.AutoSize = true;
			this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new System.Drawing.Point(736, 344);
			this.label21.Name = "label21";
			this.label21.Size = new System.Drawing.Size(101, 17);
			this.label21.TabIndex = 550;
			this.label21.Text = "CH Of Area B :";
			this.label21.Visible = false;
			this.label30.AutoSize = true;
			this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label30.Location = new System.Drawing.Point(722, 304);
			this.label30.Name = "label30";
			this.label30.Size = new System.Drawing.Size(115, 17);
			this.label30.TabIndex = 549;
			this.label30.Text = "Zone Of Area B :";
			this.label30.Visible = false;
			this.label56.AutoSize = true;
			this.label56.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label56.Location = new System.Drawing.Point(740, 264);
			this.label56.Name = "label56";
			this.label56.Size = new System.Drawing.Size(97, 17);
			this.label56.TabIndex = 548;
			this.label56.Text = "Area B Show :";
			this.label56.Visible = false;
			this.cboxDisModeB.BackColor = System.Drawing.Color.White;
			this.cboxDisModeB.DropDownHeight = 100;
			this.cboxDisModeB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxDisModeB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxDisModeB.FormattingEnabled = true;
			this.cboxDisModeB.IntegralHeight = false;
			this.cboxDisModeB.Items.AddRange(new object[3] { "显示信道", "显示频率", "显示信道名" });
			this.cboxDisModeB.Location = new System.Drawing.Point(840, 260);
			this.cboxDisModeB.Name = "cboxDisModeB";
			this.cboxDisModeB.Size = new System.Drawing.Size(110, 25);
			this.cboxDisModeB.TabIndex = 547;
			this.label57.AutoSize = true;
			this.label57.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label57.Location = new System.Drawing.Point(739, 224);
			this.label57.Name = "label57";
			this.label57.Size = new System.Drawing.Size(98, 17);
			this.label57.TabIndex = 546;
			this.label57.Text = "Area B Mode :";
			this.label57.Visible = false;
			this.cboxWorkModeB.BackColor = System.Drawing.Color.White;
			this.cboxWorkModeB.DropDownHeight = 100;
			this.cboxWorkModeB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxWorkModeB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxWorkModeB.FormattingEnabled = true;
			this.cboxWorkModeB.IntegralHeight = false;
			this.cboxWorkModeB.Items.AddRange(new object[3] { "频率模式", "信道模式", "区域模式" });
			this.cboxWorkModeB.Location = new System.Drawing.Point(840, 220);
			this.cboxWorkModeB.Name = "cboxWorkModeB";
			this.cboxWorkModeB.Size = new System.Drawing.Size(110, 25);
			this.cboxWorkModeB.TabIndex = 545;
			this.cboxMainPTT.BackColor = System.Drawing.Color.White;
			this.cboxMainPTT.DropDownHeight = 100;
			this.cboxMainPTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxMainPTT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxMainPTT.FormattingEnabled = true;
			this.cboxMainPTT.IntegralHeight = false;
			this.cboxMainPTT.Items.AddRange(new object[2] { "A 频段", "主频段" });
			this.cboxMainPTT.Location = new System.Drawing.Point(530, 300);
			this.cboxMainPTT.Name = "cboxMainPTT";
			this.cboxMainPTT.Size = new System.Drawing.Size(110, 25);
			this.cboxMainPTT.TabIndex = 543;
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new System.Drawing.Point(428, 304);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(99, 17);
			this.label13.TabIndex = 544;
			this.label13.Text = "Main PTT TX :";
			this.label13.Visible = false;
			this.numCHA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numCHA.Location = new System.Drawing.Point(840, 180);
			this.numCHA.Maximum = new decimal(new int[4] { 999, 0, 0, 0 });
			this.numCHA.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numCHA.Name = "numCHA";
			this.numCHA.Size = new System.Drawing.Size(110, 23);
			this.numCHA.TabIndex = 534;
			this.numCHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numCHA.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numZoneOfA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numZoneOfA.Location = new System.Drawing.Point(840, 140);
			this.numZoneOfA.Maximum = new decimal(new int[4] { 250, 0, 0, 0 });
			this.numZoneOfA.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numZoneOfA.Name = "numZoneOfA";
			this.numZoneOfA.Size = new System.Drawing.Size(110, 23);
			this.numZoneOfA.TabIndex = 533;
			this.numZoneOfA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numZoneOfA.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.label157.AutoSize = true;
			this.label157.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label157.Location = new System.Drawing.Point(736, 184);
			this.label157.Name = "label157";
			this.label157.Size = new System.Drawing.Size(101, 17);
			this.label157.TabIndex = 532;
			this.label157.Text = "CH Of Area A :";
			this.label157.Visible = false;
			this.label156.AutoSize = true;
			this.label156.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label156.Location = new System.Drawing.Point(722, 144);
			this.label156.Name = "label156";
			this.label156.Size = new System.Drawing.Size(115, 17);
			this.label156.TabIndex = 530;
			this.label156.Text = "Zone Of Area A :";
			this.label156.Visible = false;
			this.label155.AutoSize = true;
			this.label155.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label155.Location = new System.Drawing.Point(740, 104);
			this.label155.Name = "label155";
			this.label155.Size = new System.Drawing.Size(97, 17);
			this.label155.TabIndex = 528;
			this.label155.Text = "Area A Show :";
			this.label155.Visible = false;
			this.cboxDisModeA.BackColor = System.Drawing.Color.White;
			this.cboxDisModeA.DropDownHeight = 100;
			this.cboxDisModeA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxDisModeA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxDisModeA.FormattingEnabled = true;
			this.cboxDisModeA.IntegralHeight = false;
			this.cboxDisModeA.Items.AddRange(new object[3] { "显示信道", "显示频率", "显示信道名" });
			this.cboxDisModeA.Location = new System.Drawing.Point(840, 100);
			this.cboxDisModeA.Name = "cboxDisModeA";
			this.cboxDisModeA.Size = new System.Drawing.Size(110, 25);
			this.cboxDisModeA.TabIndex = 527;
			this.label154.AutoSize = true;
			this.label154.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label154.Location = new System.Drawing.Point(739, 64);
			this.label154.Name = "label154";
			this.label154.Size = new System.Drawing.Size(98, 17);
			this.label154.TabIndex = 526;
			this.label154.Text = "Area A Mode :";
			this.label154.Visible = false;
			this.cboxWorkModeA.BackColor = System.Drawing.Color.White;
			this.cboxWorkModeA.DropDownHeight = 100;
			this.cboxWorkModeA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxWorkModeA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxWorkModeA.FormattingEnabled = true;
			this.cboxWorkModeA.IntegralHeight = false;
			this.cboxWorkModeA.Items.AddRange(new object[3] { "频率模式", "信道模式", "区域模式" });
			this.cboxWorkModeA.Location = new System.Drawing.Point(840, 60);
			this.cboxWorkModeA.Name = "cboxWorkModeA";
			this.cboxWorkModeA.Size = new System.Drawing.Size(110, 25);
			this.cboxWorkModeA.TabIndex = 525;
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new System.Drawing.Point(757, 384);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(80, 17);
			this.label19.TabIndex = 522;
			this.label19.Text = "Main Area :";
			this.label19.Visible = false;
			this.cboxMainRange.BackColor = System.Drawing.Color.White;
			this.cboxMainRange.DropDownHeight = 100;
			this.cboxMainRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxMainRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxMainRange.FormattingEnabled = true;
			this.cboxMainRange.IntegralHeight = false;
			this.cboxMainRange.Items.AddRange(new object[2] { "A", "B" });
			this.cboxMainRange.Location = new System.Drawing.Point(840, 380);
			this.cboxMainRange.Name = "cboxMainRange";
			this.cboxMainRange.Size = new System.Drawing.Size(110, 25);
			this.cboxMainRange.TabIndex = 521;
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(439, 224);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(88, 17);
			this.label1.TabIndex = 511;
			this.label1.Text = "Alarm Type :";
			this.label1.Visible = false;
			this.cboxAlarmType.BackColor = System.Drawing.Color.White;
			this.cboxAlarmType.DropDownHeight = 100;
			this.cboxAlarmType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxAlarmType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxAlarmType.FormattingEnabled = true;
			this.cboxAlarmType.IntegralHeight = false;
			this.cboxAlarmType.Items.AddRange(new object[3] { "本地报警", "远程报警", "本地+远程" });
			this.cboxAlarmType.Location = new System.Drawing.Point(530, 220);
			this.cboxAlarmType.Name = "cboxAlarmType";
			this.cboxAlarmType.Size = new System.Drawing.Size(110, 25);
			this.cboxAlarmType.TabIndex = 510;
			this.cboxTalkaround.BackColor = System.Drawing.Color.White;
			this.cboxTalkaround.DropDownHeight = 100;
			this.cboxTalkaround.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTalkaround.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxTalkaround.FormattingEnabled = true;
			this.cboxTalkaround.IntegralHeight = false;
			this.cboxTalkaround.Items.AddRange(new object[3] { "关闭", "脱网", "倒频" });
			this.cboxTalkaround.Location = new System.Drawing.Point(530, 340);
			this.cboxTalkaround.Name = "cboxTalkaround";
			this.cboxTalkaround.Size = new System.Drawing.Size(110, 25);
			this.cboxTalkaround.TabIndex = 18;
			this.label32.AutoSize = true;
			this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new System.Drawing.Point(439, 344);
			this.label32.Name = "label32";
			this.label32.Size = new System.Drawing.Size(88, 17);
			this.label32.TabIndex = 421;
			this.label32.Text = "Talkaround :";
			this.label32.Visible = false;
			this.cboxScanDwell.BackColor = System.Drawing.Color.White;
			this.cboxScanDwell.DropDownHeight = 100;
			this.cboxScanDwell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxScanDwell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxScanDwell.FormattingEnabled = true;
			this.cboxScanDwell.IntegralHeight = false;
			this.cboxScanDwell.Items.AddRange(new object[31]
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
				"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
				"30"
			});
			this.cboxScanDwell.Location = new System.Drawing.Point(530, 180);
			this.cboxScanDwell.Name = "cboxScanDwell";
			this.cboxScanDwell.Size = new System.Drawing.Size(110, 25);
			this.cboxScanDwell.TabIndex = 510;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new System.Drawing.Point(375, 184);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(152, 17);
			this.label5.TabIndex = 511;
			this.label5.Text = "Scanning Dwell Timer :";
			this.label5.Visible = false;
			this.cboxSaveStart.BackColor = System.Drawing.Color.White;
			this.cboxSaveStart.DropDownHeight = 100;
			this.cboxSaveStart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxSaveStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxSaveStart.FormattingEnabled = true;
			this.cboxSaveStart.IntegralHeight = false;
			this.cboxSaveStart.Items.AddRange(new object[43]
			{
				"0", "5", "10", "15", "30", "45", "60", "75", "90", "105",
				"120", "135", "150", "165", "180", "195", "210", "225", "240", "255",
				"270", "285", "300", "315", "330", "345", "360", "375", "390", "405",
				"420", "435", "450", "465", "480", "495", "510", "525", "540", "555",
				"570", "585", "600"
			});
			this.cboxSaveStart.Location = new System.Drawing.Point(210, 380);
			this.cboxSaveStart.Name = "cboxSaveStart";
			this.cboxSaveStart.Size = new System.Drawing.Size(110, 25);
			this.cboxSaveStart.TabIndex = 508;
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new System.Drawing.Point(85, 384);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(122, 17);
			this.label10.TabIndex = 509;
			this.label10.Text = "Save Start Timer :";
			this.label10.Visible = false;
			this.label152.AutoSize = true;
			this.label152.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label152.Location = new System.Drawing.Point(83, 224);
			this.label152.Name = "label152";
			this.label152.Size = new System.Drawing.Size(124, 17);
			this.label152.TabIndex = 505;
			this.label152.Text = "LCD Saver Timer :";
			this.label152.Visible = false;
			this.cboxTProtect.BackColor = System.Drawing.Color.White;
			this.cboxTProtect.DropDownHeight = 100;
			this.cboxTProtect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTProtect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxTProtect.FormattingEnabled = true;
			this.cboxTProtect.IntegralHeight = false;
			this.cboxTProtect.Items.AddRange(new object[43]
			{
				"关闭", "5", "10", "15", "30", "45", "60", "75", "90", "105",
				"120", "135", "150", "165", "180", "195", "210", "225", "240", "255",
				"270", "285", "300", "315", "330", "345", "360", "375", "390", "405",
				"420", "435", "450", "465", "480", "495", "510", "525", "540", "555",
				"570", "585", "600"
			});
			this.cboxTProtect.Location = new System.Drawing.Point(210, 220);
			this.cboxTProtect.Name = "cboxTProtect";
			this.cboxTProtect.Size = new System.Drawing.Size(110, 25);
			this.cboxTProtect.TabIndex = 504;
			this.cboxVoicePrompt.BackColor = System.Drawing.Color.White;
			this.cboxVoicePrompt.DropDownHeight = 100;
			this.cboxVoicePrompt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxVoicePrompt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxVoicePrompt.FormattingEnabled = true;
			this.cboxVoicePrompt.IntegralHeight = false;
			this.cboxVoicePrompt.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxVoicePrompt.Location = new System.Drawing.Point(210, 60);
			this.cboxVoicePrompt.Name = "cboxVoicePrompt";
			this.cboxVoicePrompt.Size = new System.Drawing.Size(110, 25);
			this.cboxVoicePrompt.TabIndex = 8;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(107, 64);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 17);
			this.label3.TabIndex = 409;
			this.label3.Text = "Voice Prompt :";
			this.label3.Visible = false;
			this.cboxKeyBeep.BackColor = System.Drawing.Color.White;
			this.cboxKeyBeep.DropDownHeight = 100;
			this.cboxKeyBeep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKeyBeep.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKeyBeep.FormattingEnabled = true;
			this.cboxKeyBeep.IntegralHeight = false;
			this.cboxKeyBeep.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxKeyBeep.Location = new System.Drawing.Point(210, 100);
			this.cboxKeyBeep.Name = "cboxKeyBeep";
			this.cboxKeyBeep.Size = new System.Drawing.Size(110, 25);
			this.cboxKeyBeep.TabIndex = 9;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new System.Drawing.Point(130, 104);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(77, 17);
			this.label2.TabIndex = 407;
			this.label2.Text = "Key Beep :";
			this.label2.Visible = false;
			this.cboxKeyLock.BackColor = System.Drawing.Color.White;
			this.cboxKeyLock.DropDownHeight = 100;
			this.cboxKeyLock.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKeyLock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKeyLock.FormattingEnabled = true;
			this.cboxKeyLock.IntegralHeight = false;
			this.cboxKeyLock.Items.AddRange(new object[2] { "解锁", "锁定" });
			this.cboxKeyLock.Location = new System.Drawing.Point(210, 140);
			this.cboxKeyLock.Name = "cboxKeyLock";
			this.cboxKeyLock.Size = new System.Drawing.Size(110, 25);
			this.cboxKeyLock.TabIndex = 10;
			this.label23.AutoSize = true;
			this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label23.Location = new System.Drawing.Point(133, 144);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(74, 17);
			this.label23.TabIndex = 413;
			this.label23.Text = "Key Lock :";
			this.label23.Visible = false;
			this.cboxScanReturn.BackColor = System.Drawing.Color.White;
			this.cboxScanReturn.DropDownHeight = 100;
			this.cboxScanReturn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxScanReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxScanReturn.FormattingEnabled = true;
			this.cboxScanReturn.IntegralHeight = false;
			this.cboxScanReturn.Items.AddRange(new object[2] { "初始信道", "当前信道" });
			this.cboxScanReturn.Location = new System.Drawing.Point(530, 140);
			this.cboxScanReturn.Name = "cboxScanReturn";
			this.cboxScanReturn.Size = new System.Drawing.Size(110, 25);
			this.cboxScanReturn.TabIndex = 474;
			this.label55.AutoSize = true;
			this.label55.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label55.Location = new System.Drawing.Point(371, 144);
			this.label55.Name = "label55";
			this.label55.Size = new System.Drawing.Size(156, 17);
			this.label55.TabIndex = 475;
			this.label55.Text = "Return After Scanning :";
			this.label55.Visible = false;
			this.cboxLockTimer.BackColor = System.Drawing.Color.White;
			this.cboxLockTimer.DropDownHeight = 100;
			this.cboxLockTimer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxLockTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxLockTimer.FormattingEnabled = true;
			this.cboxLockTimer.IntegralHeight = false;
			this.cboxLockTimer.Items.AddRange(new object[43]
			{
				"关闭", "5", "10", "15", "30", "45", "60", "75", "90", "105",
				"120", "135", "150", "165", "180", "195", "210", "225", "240", "255",
				"270", "285", "300", "315", "330", "345", "360", "375", "390", "405",
				"420", "435", "450", "465", "480", "495", "510", "525", "540", "555",
				"570", "585", "600"
			});
			this.cboxLockTimer.Location = new System.Drawing.Point(210, 180);
			this.cboxLockTimer.Name = "cboxLockTimer";
			this.cboxLockTimer.Size = new System.Drawing.Size(110, 25);
			this.cboxLockTimer.TabIndex = 11;
			this.label22.AutoSize = true;
			this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new System.Drawing.Point(88, 184);
			this.label22.Name = "label22";
			this.label22.Size = new System.Drawing.Size(119, 17);
			this.label22.TabIndex = 411;
			this.label22.Text = "Auto Lock Timer :";
			this.label22.Visible = false;
			this.cboxScanDir.BackColor = System.Drawing.Color.White;
			this.cboxScanDir.DropDownHeight = 100;
			this.cboxScanDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxScanDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxScanDir.FormattingEnabled = true;
			this.cboxScanDir.IntegralHeight = false;
			this.cboxScanDir.Items.AddRange(new object[2] { "向上", "向下" });
			this.cboxScanDir.Location = new System.Drawing.Point(530, 100);
			this.cboxScanDir.Name = "cboxScanDir";
			this.cboxScanDir.Size = new System.Drawing.Size(110, 25);
			this.cboxScanDir.TabIndex = 472;
			this.label54.AutoSize = true;
			this.label54.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label54.Location = new System.Drawing.Point(392, 104);
			this.label54.Name = "label54";
			this.label54.Size = new System.Drawing.Size(135, 17);
			this.label54.TabIndex = 473;
			this.label54.Text = "Scanning Direction :";
			this.label54.Visible = false;
			this.cboxStep.BackColor = System.Drawing.Color.White;
			this.cboxStep.DropDownHeight = 100;
			this.cboxStep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxStep.FormattingEnabled = true;
			this.cboxStep.IntegralHeight = false;
			this.cboxStep.Items.AddRange(new object[14]
			{
				"0.25K", "1.25K", "2.5K", "5K", "6.25K", "10K", "12.5K", "20K", "25K", "50K",
				"100K", "500K", "1M", "5M"
			});
			this.cboxStep.Location = new System.Drawing.Point(530, 380);
			this.cboxStep.Name = "cboxStep";
			this.cboxStep.Size = new System.Drawing.Size(110, 25);
			this.cboxStep.TabIndex = 468;
			this.cboxLEDTimer.BackColor = System.Drawing.Color.White;
			this.cboxLEDTimer.DropDownHeight = 100;
			this.cboxLEDTimer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxLEDTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxLEDTimer.FormattingEnabled = true;
			this.cboxLEDTimer.IntegralHeight = false;
			this.cboxLEDTimer.Items.AddRange(new object[43]
			{
				"关闭", "5", "10", "15", "30", "45", "60", "75", "90", "105",
				"120", "135", "150", "165", "180", "195", "210", "225", "240", "255",
				"270", "285", "300", "315", "330", "345", "360", "375", "390", "405",
				"420", "435", "450", "465", "480", "495", "510", "525", "540", "555",
				"570", "585", "600"
			});
			this.cboxLEDTimer.Location = new System.Drawing.Point(210, 260);
			this.cboxLEDTimer.Name = "cboxLEDTimer";
			this.cboxLEDTimer.Size = new System.Drawing.Size(110, 25);
			this.cboxLEDTimer.TabIndex = 460;
			this.cboxScanMode.BackColor = System.Drawing.Color.White;
			this.cboxScanMode.DropDownHeight = 100;
			this.cboxScanMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxScanMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxScanMode.FormattingEnabled = true;
			this.cboxScanMode.IntegralHeight = false;
			this.cboxScanMode.Items.AddRange(new object[3] { "CO", "TO", "SE" });
			this.cboxScanMode.Location = new System.Drawing.Point(530, 60);
			this.cboxScanMode.Name = "cboxScanMode";
			this.cboxScanMode.Size = new System.Drawing.Size(110, 25);
			this.cboxScanMode.TabIndex = 470;
			this.label53.AutoSize = true;
			this.label53.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label53.Location = new System.Drawing.Point(413, 64);
			this.label53.Name = "label53";
			this.label53.Size = new System.Drawing.Size(114, 17);
			this.label53.TabIndex = 471;
			this.label53.Text = "Scanning Mode :";
			this.label53.Visible = false;
			this.label52.AutoSize = true;
			this.label52.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label52.Location = new System.Drawing.Point(449, 384);
			this.label52.Name = "label52";
			this.label52.Size = new System.Drawing.Size(78, 17);
			this.label52.TabIndex = 469;
			this.label52.Text = "Freq Step :";
			this.label52.Visible = false;
			this.label25.AutoSize = true;
			this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label25.Location = new System.Drawing.Point(105, 264);
			this.label25.Name = "label25";
			this.label25.Size = new System.Drawing.Size(102, 17);
			this.label25.TabIndex = 461;
			this.label25.Text = "Display Timer :";
			this.label25.Visible = false;
			this.cboxSaveMode.BackColor = System.Drawing.Color.White;
			this.cboxSaveMode.DropDownHeight = 100;
			this.cboxSaveMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxSaveMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxSaveMode.FormattingEnabled = true;
			this.cboxSaveMode.IntegralHeight = false;
			this.cboxSaveMode.Items.AddRange(new object[4] { "关闭", "1:1", "1:2", "1:3" });
			this.cboxSaveMode.Location = new System.Drawing.Point(210, 340);
			this.cboxSaveMode.Name = "cboxSaveMode";
			this.cboxSaveMode.Size = new System.Drawing.Size(110, 25);
			this.cboxSaveMode.TabIndex = 17;
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new System.Drawing.Point(120, 344);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(87, 17);
			this.label9.TabIndex = 424;
			this.label9.Text = "Save Mode :";
			this.label9.Visible = false;
			this.cboxTXPri.BackColor = System.Drawing.Color.White;
			this.cboxTXPri.DropDownHeight = 100;
			this.cboxTXPri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTXPri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxTXPri.FormattingEnabled = true;
			this.cboxTXPri.IntegralHeight = false;
			this.cboxTXPri.Items.AddRange(new object[2] { "编辑", "繁忙" });
			this.cboxTXPri.Location = new System.Drawing.Point(530, 260);
			this.cboxTXPri.Name = "cboxTXPri";
			this.cboxTXPri.Size = new System.Drawing.Size(110, 25);
			this.cboxTXPri.TabIndex = 466;
			this.label51.AutoSize = true;
			this.label51.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label51.Location = new System.Drawing.Point(445, 264);
			this.label51.Name = "label51";
			this.label51.Size = new System.Drawing.Size(82, 17);
			this.label51.TabIndex = 467;
			this.label51.Text = "TX Priority :";
			this.label51.Visible = false;
			this.cboxMenuTimer.BackColor = System.Drawing.Color.White;
			this.cboxMenuTimer.DropDownHeight = 100;
			this.cboxMenuTimer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxMenuTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxMenuTimer.FormattingEnabled = true;
			this.cboxMenuTimer.IntegralHeight = false;
			this.cboxMenuTimer.Items.AddRange(new object[43]
			{
				"关闭", "5", "10", "15", "30", "45", "60", "75", "90", "105",
				"120", "135", "150", "165", "180", "195", "210", "225", "240", "255",
				"270", "285", "300", "315", "330", "345", "360", "375", "390", "405",
				"420", "435", "450", "465", "480", "495", "510", "525", "540", "555",
				"570", "585", "600"
			});
			this.cboxMenuTimer.Location = new System.Drawing.Point(530, 420);
			this.cboxMenuTimer.Name = "cboxMenuTimer";
			this.cboxMenuTimer.Size = new System.Drawing.Size(110, 25);
			this.cboxMenuTimer.TabIndex = 462;
			this.label26.AutoSize = true;
			this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label26.Location = new System.Drawing.Point(410, 424);
			this.label26.Name = "label26";
			this.label26.Size = new System.Drawing.Size(117, 17);
			this.label26.TabIndex = 463;
			this.label26.Text = "Menu Exit Timer :";
			this.label26.Visible = false;
			this.PIC_BASIC_1_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_BASIC_1_EN.Image");
			this.PIC_BASIC_1_EN.Location = new System.Drawing.Point(5, 16);
			this.PIC_BASIC_1_EN.Name = "PIC_BASIC_1_EN";
			this.PIC_BASIC_1_EN.Size = new System.Drawing.Size(990, 488);
			this.PIC_BASIC_1_EN.TabIndex = 555;
			this.PIC_BASIC_1_EN.TabStop = false;
			this.PIC_BASIC_1_EN.Visible = false;
			this.PIC_BASIC_1_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_BASIC_1_CN.Image");
			this.PIC_BASIC_1_CN.Location = new System.Drawing.Point(3, 15);
			this.PIC_BASIC_1_CN.Name = "PIC_BASIC_1_CN";
			this.PIC_BASIC_1_CN.Size = new System.Drawing.Size(990, 489);
			this.PIC_BASIC_1_CN.TabIndex = 553;
			this.PIC_BASIC_1_CN.TabStop = false;
			this.PIC_BASIC_1_CN.Visible = false;
			this.PIC_BASIC_1_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_BASIC_1_CNT.Image");
			this.PIC_BASIC_1_CNT.Location = new System.Drawing.Point(4, 17);
			this.PIC_BASIC_1_CNT.Name = "PIC_BASIC_1_CNT";
			this.PIC_BASIC_1_CNT.Size = new System.Drawing.Size(990, 487);
			this.PIC_BASIC_1_CNT.TabIndex = 554;
			this.PIC_BASIC_1_CNT.TabStop = false;
			this.PIC_BASIC_1_CNT.Visible = false;
			this.tabPage5.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage5.Controls.Add(this.GrpBasic_2);
			this.tabPage5.Location = new System.Drawing.Point(4, 24);
			this.tabPage5.Name = "tabPage5";
			this.tabPage5.Size = new System.Drawing.Size(1102, 532);
			this.tabPage5.TabIndex = 23;
			this.tabPage5.Text = "基本设置 2";
			this.GrpBasic_2.Controls.Add(this.cboxRSSIRefresh);
			this.GrpBasic_2.Controls.Add(this.label14);
			this.GrpBasic_2.Controls.Add(this.cbox6Or8);
			this.GrpBasic_2.Controls.Add(this.label12);
			this.GrpBasic_2.Controls.Add(this.numRXDAC);
			this.GrpBasic_2.Controls.Add(this.label60);
			this.GrpBasic_2.Controls.Add(this.numCWFreq);
			this.GrpBasic_2.Controls.Add(this.label103);
			this.GrpBasic_2.Controls.Add(this.numGlitch);
			this.GrpBasic_2.Controls.Add(this.label102);
			this.GrpBasic_2.Controls.Add(this.cboxRelayDelay);
			this.GrpBasic_2.Controls.Add(this.numVOXTH);
			this.GrpBasic_2.Controls.Add(this.numRXSPK);
			this.GrpBasic_2.Controls.Add(this.numTXMIC);
			this.GrpBasic_2.Controls.Add(this.numSQ);
			this.GrpBasic_2.Controls.Add(this.cboxNOAA);
			this.GrpBasic_2.Controls.Add(this.label172);
			this.GrpBasic_2.Controls.Add(this.label171);
			this.GrpBasic_2.Controls.Add(this.cboxDetectRange);
			this.GrpBasic_2.Controls.Add(this.label170);
			this.GrpBasic_2.Controls.Add(this.cboxVOXDelay);
			this.GrpBasic_2.Controls.Add(this.label169);
			this.GrpBasic_2.Controls.Add(this.label168);
			this.GrpBasic_2.Controls.Add(this.cboxVOX);
			this.GrpBasic_2.Controls.Add(this.label167);
			this.GrpBasic_2.Controls.Add(this.label162);
			this.GrpBasic_2.Controls.Add(this.label61);
			this.GrpBasic_2.Controls.Add(this.cboxTXStartBeep);
			this.GrpBasic_2.Controls.Add(this.label6);
			this.GrpBasic_2.Controls.Add(this.cboxRogerBeep);
			this.GrpBasic_2.Controls.Add(this.label8);
			this.GrpBasic_2.Controls.Add(this.numTone);
			this.GrpBasic_2.Controls.Add(this.label18);
			this.GrpBasic_2.Controls.Add(this.label17);
			this.GrpBasic_2.Controls.Add(this.PIC_BASIC_2_EN);
			this.GrpBasic_2.Controls.Add(this.PIC_BASIC_2_CN);
			this.GrpBasic_2.Controls.Add(this.PIC_BASIC_2_CNT);
			this.GrpBasic_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpBasic_2.ForeColor = System.Drawing.Color.Black;
			this.GrpBasic_2.Location = new System.Drawing.Point(20, 20);
			this.GrpBasic_2.Name = "GrpBasic_2";
			this.GrpBasic_2.Size = new System.Drawing.Size(960, 500);
			this.GrpBasic_2.TabIndex = 529;
			this.GrpBasic_2.TabStop = false;
			this.GrpBasic_2.Text = "基本设置 2";
			this.cboxRSSIRefresh.BackColor = System.Drawing.Color.White;
			this.cboxRSSIRefresh.DropDownHeight = 100;
			this.cboxRSSIRefresh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxRSSIRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxRSSIRefresh.FormattingEnabled = true;
			this.cboxRSSIRefresh.IntegralHeight = false;
			this.cboxRSSIRefresh.Items.AddRange(new object[21]
			{
				"0", "100ms", "200ms", "300ms", "400ms", "500ms", "600ms", "700ms", "800ms", "900ms",
				"1000ms", "1100ms", "1200ms", "1300ms", "1400ms", "1500ms", "1600ms", "1700ms", "1800ms", "1900ms",
				"2000ms"
			});
			this.cboxRSSIRefresh.Location = new System.Drawing.Point(640, 60);
			this.cboxRSSIRefresh.Name = "cboxRSSIRefresh";
			this.cboxRSSIRefresh.Size = new System.Drawing.Size(110, 25);
			this.cboxRSSIRefresh.TabIndex = 583;
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new System.Drawing.Point(486, 64);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(151, 17);
			this.label14.TabIndex = 582;
			this.label14.Text = "RSSI Refresh Interval :";
			this.label14.Visible = false;
			this.cbox6Or8.BackColor = System.Drawing.Color.White;
			this.cbox6Or8.DropDownHeight = 100;
			this.cbox6Or8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbox6Or8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cbox6Or8.FormattingEnabled = true;
			this.cbox6Or8.IntegralHeight = false;
			this.cbox6Or8.Items.AddRange(new object[2] { "6", "8" });
			this.cbox6Or8.Location = new System.Drawing.Point(642, 260);
			this.cbox6Or8.Name = "cbox6Or8";
			this.cbox6Or8.Size = new System.Drawing.Size(110, 25);
			this.cbox6Or8.TabIndex = 580;
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new System.Drawing.Point(521, 264);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(118, 17);
			this.label12.TabIndex = 581;
			this.label12.Text = "6 Or 8 Bits Input :";
			this.label12.Visible = false;
			this.numRXDAC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numRXDAC.Location = new System.Drawing.Point(640, 180);
			this.numRXDAC.Maximum = new decimal(new int[4] { 15, 0, 0, 0 });
			this.numRXDAC.Name = "numRXDAC";
			this.numRXDAC.Size = new System.Drawing.Size(110, 23);
			this.numRXDAC.TabIndex = 579;
			this.numRXDAC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numRXDAC.Value = new decimal(new int[4] { 15, 0, 0, 0 });
			this.label60.AutoSize = true;
			this.label60.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label60.Location = new System.Drawing.Point(518, 183);
			this.label60.Name = "label60";
			this.label60.Size = new System.Drawing.Size(119, 17);
			this.label60.TabIndex = 578;
			this.label60.Text = "AM Demod Gain :";
			this.label60.Visible = false;
			this.numCWFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numCWFreq.Location = new System.Drawing.Point(642, 382);
			this.numCWFreq.Maximum = new decimal(new int[4] { 20000, 0, 0, 0 });
			this.numCWFreq.Name = "numCWFreq";
			this.numCWFreq.Size = new System.Drawing.Size(110, 23);
			this.numCWFreq.TabIndex = 577;
			this.numCWFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numCWFreq.Value = new decimal(new int[4] { 1030, 0, 0, 0 });
			this.numCWFreq.Visible = false;
			this.label103.AutoSize = true;
			this.label103.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label103.Location = new System.Drawing.Point(529, 384);
			this.label103.Name = "label103";
			this.label103.Size = new System.Drawing.Size(110, 20);
			this.label103.TabIndex = 576;
			this.label103.Text = "CW 音頻 (Hz)：";
			this.label103.Visible = false;
			this.numGlitch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numGlitch.Location = new System.Drawing.Point(640, 220);
			this.numGlitch.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
			this.numGlitch.Name = "numGlitch";
			this.numGlitch.Size = new System.Drawing.Size(110, 23);
			this.numGlitch.TabIndex = 574;
			this.numGlitch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numGlitch.Value = new decimal(new int[4] { 10, 0, 0, 0 });
			this.label102.AutoSize = true;
			this.label102.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label102.Location = new System.Drawing.Point(562, 223);
			this.label102.Name = "label102";
			this.label102.Size = new System.Drawing.Size(75, 17);
			this.label102.TabIndex = 573;
			this.label102.Text = "Glitch TH :";
			this.label102.Visible = false;
			this.cboxRelayDelay.BackColor = System.Drawing.Color.White;
			this.cboxRelayDelay.DropDownHeight = 100;
			this.cboxRelayDelay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxRelayDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxRelayDelay.FormattingEnabled = true;
			this.cboxRelayDelay.IntegralHeight = false;
			this.cboxRelayDelay.Items.AddRange(new object[21]
			{
				"0", "100ms", "200ms", "300ms", "400ms", "500ms", "600ms", "700ms", "800ms", "900ms",
				"1000ms", "1100ms", "1200ms", "1300ms", "1400ms", "1500ms", "1600ms", "1700ms", "1800ms", "1900ms",
				"2000ms"
			});
			this.cboxRelayDelay.Location = new System.Drawing.Point(642, 300);
			this.cboxRelayDelay.Name = "cboxRelayDelay";
			this.cboxRelayDelay.Size = new System.Drawing.Size(110, 25);
			this.cboxRelayDelay.TabIndex = 572;
			this.numVOXTH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numVOXTH.Location = new System.Drawing.Point(210, 260);
			this.numVOXTH.Maximum = new decimal(new int[4] { 255, 0, 0, 0 });
			this.numVOXTH.Name = "numVOXTH";
			this.numVOXTH.Size = new System.Drawing.Size(110, 23);
			this.numVOXTH.TabIndex = 571;
			this.numVOXTH.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numVOXTH.Value = new decimal(new int[4] { 150, 0, 0, 0 });
			this.numRXSPK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numRXSPK.Location = new System.Drawing.Point(640, 140);
			this.numRXSPK.Maximum = new decimal(new int[4] { 63, 0, 0, 0 });
			this.numRXSPK.Name = "numRXSPK";
			this.numRXSPK.Size = new System.Drawing.Size(110, 23);
			this.numRXSPK.TabIndex = 563;
			this.numRXSPK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numRXSPK.Value = new decimal(new int[4] { 55, 0, 0, 0 });
			this.numTXMIC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numTXMIC.Location = new System.Drawing.Point(640, 100);
			this.numTXMIC.Maximum = new decimal(new int[4] { 31, 0, 0, 0 });
			this.numTXMIC.Name = "numTXMIC";
			this.numTXMIC.Size = new System.Drawing.Size(110, 23);
			this.numTXMIC.TabIndex = 562;
			this.numTXMIC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numTXMIC.Value = new decimal(new int[4] { 18, 0, 0, 0 });
			this.numSQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numSQ.Location = new System.Drawing.Point(210, 100);
			this.numSQ.Maximum = new decimal(new int[4] { 10, 0, 0, 0 });
			this.numSQ.Name = "numSQ";
			this.numSQ.Size = new System.Drawing.Size(110, 23);
			this.numSQ.TabIndex = 559;
			this.numSQ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numSQ.Value = new decimal(new int[4] { 4, 0, 0, 0 });
			this.cboxNOAA.BackColor = System.Drawing.Color.White;
			this.cboxNOAA.DropDownHeight = 100;
			this.cboxNOAA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxNOAA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxNOAA.FormattingEnabled = true;
			this.cboxNOAA.IntegralHeight = false;
			this.cboxNOAA.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxNOAA.Location = new System.Drawing.Point(640, 411);
			this.cboxNOAA.Name = "cboxNOAA";
			this.cboxNOAA.Size = new System.Drawing.Size(110, 25);
			this.cboxNOAA.TabIndex = 555;
			this.cboxNOAA.Visible = false;
			this.label172.AutoSize = true;
			this.label172.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label172.Location = new System.Drawing.Point(540, 414);
			this.label172.Name = "label172";
			this.label172.Size = new System.Drawing.Size(97, 20);
			this.label172.TabIndex = 556;
			this.label172.Text = "NOAA 預警：";
			this.label172.Visible = false;
			this.label171.AutoSize = true;
			this.label171.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label171.Location = new System.Drawing.Point(511, 304);
			this.label171.Name = "label171";
			this.label171.Size = new System.Drawing.Size(128, 17);
			this.label171.TabIndex = 554;
			this.label171.Text = "Replay Delay(ms) :";
			this.label171.Visible = false;
			this.cboxDetectRange.BackColor = System.Drawing.Color.White;
			this.cboxDetectRange.DropDownHeight = 100;
			this.cboxDetectRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxDetectRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxDetectRange.FormattingEnabled = true;
			this.cboxDetectRange.IntegralHeight = false;
			this.cboxDetectRange.Items.AddRange(new object[11]
			{
				"18-64MHz", "64-136MHz", "136-174MHz", "174-240MHz", "240-320MHz", "320-400MHz", "400-480MHz", "480-560MHz", "560-640MHz", "840-920MHz",
				"920-1000MHz"
			});
			this.cboxDetectRange.Location = new System.Drawing.Point(210, 340);
			this.cboxDetectRange.Name = "cboxDetectRange";
			this.cboxDetectRange.Size = new System.Drawing.Size(110, 25);
			this.cboxDetectRange.TabIndex = 551;
			this.label170.AutoSize = true;
			this.label170.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label170.Location = new System.Drawing.Point(104, 344);
			this.label170.Name = "label170";
			this.label170.Size = new System.Drawing.Size(103, 17);
			this.label170.TabIndex = 552;
			this.label170.Text = "Detect Range :";
			this.label170.Visible = false;
			this.cboxVOXDelay.BackColor = System.Drawing.Color.White;
			this.cboxVOXDelay.DropDownHeight = 100;
			this.cboxVOXDelay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxVOXDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxVOXDelay.FormattingEnabled = true;
			this.cboxVOXDelay.IntegralHeight = false;
			this.cboxVOXDelay.Items.AddRange(new object[11]
			{
				"0", "0.5", "1", "1.5", "2", "2.5", "3", "3.5", "4", "4.5",
				"5"
			});
			this.cboxVOXDelay.Location = new System.Drawing.Point(210, 300);
			this.cboxVOXDelay.Name = "cboxVOXDelay";
			this.cboxVOXDelay.Size = new System.Drawing.Size(110, 25);
			this.cboxVOXDelay.TabIndex = 549;
			this.label169.AutoSize = true;
			this.label169.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label169.Location = new System.Drawing.Point(122, 304);
			this.label169.Name = "label169";
			this.label169.Size = new System.Drawing.Size(85, 17);
			this.label169.TabIndex = 550;
			this.label169.Text = "VOX Delay :";
			this.label169.Visible = false;
			this.label168.AutoSize = true;
			this.label168.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label168.Location = new System.Drawing.Point(139, 263);
			this.label168.Name = "label168";
			this.label168.Size = new System.Drawing.Size(68, 17);
			this.label168.TabIndex = 548;
			this.label168.Text = "VOX TH :";
			this.label168.Visible = false;
			this.cboxVOX.BackColor = System.Drawing.Color.White;
			this.cboxVOX.DropDownHeight = 100;
			this.cboxVOX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxVOX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxVOX.FormattingEnabled = true;
			this.cboxVOX.IntegralHeight = false;
			this.cboxVOX.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxVOX.Location = new System.Drawing.Point(210, 220);
			this.cboxVOX.Name = "cboxVOX";
			this.cboxVOX.Size = new System.Drawing.Size(110, 25);
			this.cboxVOX.TabIndex = 545;
			this.label167.AutoSize = true;
			this.label167.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label167.Location = new System.Drawing.Point(162, 224);
			this.label167.Name = "label167";
			this.label167.Size = new System.Drawing.Size(45, 17);
			this.label167.TabIndex = 546;
			this.label167.Text = "VOX :";
			this.label167.Visible = false;
			this.label162.AutoSize = true;
			this.label162.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label162.Location = new System.Drawing.Point(560, 143);
			this.label162.Name = "label162";
			this.label162.Size = new System.Drawing.Size(77, 17);
			this.label162.TabIndex = 536;
			this.label162.Text = "SPK Gain :";
			this.label162.Visible = false;
			this.label61.AutoSize = true;
			this.label61.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label61.Location = new System.Drawing.Point(564, 103);
			this.label61.Name = "label61";
			this.label61.Size = new System.Drawing.Size(73, 17);
			this.label61.TabIndex = 534;
			this.label61.Text = "MIC Gain :";
			this.label61.Visible = false;
			this.cboxTXStartBeep.BackColor = System.Drawing.Color.White;
			this.cboxTXStartBeep.DropDownHeight = 100;
			this.cboxTXStartBeep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTXStartBeep.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxTXStartBeep.FormattingEnabled = true;
			this.cboxTXStartBeep.IntegralHeight = false;
			this.cboxTXStartBeep.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxTXStartBeep.Location = new System.Drawing.Point(210, 140);
			this.cboxTXStartBeep.Name = "cboxTXStartBeep";
			this.cboxTXStartBeep.Size = new System.Drawing.Size(110, 25);
			this.cboxTXStartBeep.TabIndex = 525;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new System.Drawing.Point(102, 144);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(105, 17);
			this.label6.TabIndex = 527;
			this.label6.Text = "TX Start Tone :";
			this.label6.Visible = false;
			this.cboxRogerBeep.BackColor = System.Drawing.Color.White;
			this.cboxRogerBeep.DropDownHeight = 100;
			this.cboxRogerBeep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxRogerBeep.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxRogerBeep.FormattingEnabled = true;
			this.cboxRogerBeep.IntegralHeight = false;
			this.cboxRogerBeep.Items.AddRange(new object[4] { "关闭", "结束音1", "结束音2", "MDC1200" });
			this.cboxRogerBeep.Location = new System.Drawing.Point(210, 180);
			this.cboxRogerBeep.Name = "cboxRogerBeep";
			this.cboxRogerBeep.Size = new System.Drawing.Size(110, 25);
			this.cboxRogerBeep.TabIndex = 526;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new System.Drawing.Point(107, 184);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(100, 17);
			this.label8.TabIndex = 528;
			this.label8.Text = "TX End Tone :";
			this.label8.Visible = false;
			this.numTone.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numTone.Location = new System.Drawing.Point(210, 60);
			this.numTone.Maximum = new decimal(new int[4] { 20000, 0, 0, 0 });
			this.numTone.Name = "numTone";
			this.numTone.Size = new System.Drawing.Size(110, 23);
			this.numTone.TabIndex = 524;
			this.numTone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numTone.Value = new decimal(new int[4] { 1750, 0, 0, 0 });
			this.label18.AutoSize = true;
			this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new System.Drawing.Point(89, 63);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(119, 17);
			this.label18.TabIndex = 523;
			this.label18.Text = "Single Tone(Hz) :";
			this.label18.Visible = false;
			this.label17.AutoSize = true;
			this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new System.Drawing.Point(133, 103);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(74, 17);
			this.label17.TabIndex = 522;
			this.label17.Text = "SQ Level :";
			this.label17.Visible = false;
			this.PIC_BASIC_2_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_BASIC_2_EN.Image");
			this.PIC_BASIC_2_EN.Location = new System.Drawing.Point(3, 18);
			this.PIC_BASIC_2_EN.Name = "PIC_BASIC_2_EN";
			this.PIC_BASIC_2_EN.Size = new System.Drawing.Size(950, 470);
			this.PIC_BASIC_2_EN.TabIndex = 570;
			this.PIC_BASIC_2_EN.TabStop = false;
			this.PIC_BASIC_2_EN.Visible = false;
			this.PIC_BASIC_2_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_BASIC_2_CN.Image");
			this.PIC_BASIC_2_CN.Location = new System.Drawing.Point(3, 18);
			this.PIC_BASIC_2_CN.Name = "PIC_BASIC_2_CN";
			this.PIC_BASIC_2_CN.Size = new System.Drawing.Size(950, 470);
			this.PIC_BASIC_2_CN.TabIndex = 568;
			this.PIC_BASIC_2_CN.TabStop = false;
			this.PIC_BASIC_2_CN.Visible = false;
			this.PIC_BASIC_2_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_BASIC_2_CNT.Image");
			this.PIC_BASIC_2_CNT.Location = new System.Drawing.Point(4, 18);
			this.PIC_BASIC_2_CNT.Name = "PIC_BASIC_2_CNT";
			this.PIC_BASIC_2_CNT.Size = new System.Drawing.Size(950, 471);
			this.PIC_BASIC_2_CNT.TabIndex = 569;
			this.PIC_BASIC_2_CNT.TabStop = false;
			this.PIC_BASIC_2_CNT.Visible = false;
			this.tabPage6.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage6.Controls.Add(this.GrpFuncKey);
			this.tabPage6.Controls.Add(this.GrpNumKey);
			this.tabPage6.Location = new System.Drawing.Point(4, 24);
			this.tabPage6.Name = "tabPage6";
			this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage6.Size = new System.Drawing.Size(1102, 532);
			this.tabPage6.TabIndex = 15;
			this.tabPage6.Text = "按键定义";
			this.GrpFuncKey.Controls.Add(this.chboxSPTT);
			this.GrpFuncKey.Controls.Add(this.label125);
			this.GrpFuncKey.Controls.Add(this.cboxFS2S);
			this.GrpFuncKey.Controls.Add(this.cboxFS2L);
			this.GrpFuncKey.Controls.Add(this.label76);
			this.GrpFuncKey.Controls.Add(this.label81);
			this.GrpFuncKey.Controls.Add(this.cboxFS1S);
			this.GrpFuncKey.Controls.Add(this.cboxFS1L);
			this.GrpFuncKey.Controls.Add(this.label83);
			this.GrpFuncKey.Controls.Add(this.label82);
			this.GrpFuncKey.Controls.Add(this.label100);
			this.GrpFuncKey.Controls.Add(this.cboxKeyAlarmL);
			this.GrpFuncKey.Controls.Add(this.label101);
			this.GrpFuncKey.Controls.Add(this.cboxKeyAlarmS);
			this.GrpFuncKey.Controls.Add(this.PIC_KEY_1_CNT);
			this.GrpFuncKey.Controls.Add(this.PIC_KEY_1_CN);
			this.GrpFuncKey.Controls.Add(this.PIC_KEY_1_EN);
			this.GrpFuncKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpFuncKey.Location = new System.Drawing.Point(26, 20);
			this.GrpFuncKey.Name = "GrpFuncKey";
			this.GrpFuncKey.Size = new System.Drawing.Size(450, 480);
			this.GrpFuncKey.TabIndex = 527;
			this.GrpFuncKey.TabStop = false;
			this.GrpFuncKey.Text = "功能键定义";
			this.chboxSPTT.AutoSize = true;
			this.chboxSPTT.Location = new System.Drawing.Point(185, 291);
			this.chboxSPTT.Name = "chboxSPTT";
			this.chboxSPTT.Size = new System.Drawing.Size(15, 14);
			this.chboxSPTT.TabIndex = 526;
			this.chboxSPTT.UseVisualStyleBackColor = true;
			this.label125.AutoSize = true;
			this.label125.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label125.Location = new System.Drawing.Point(200, 287);
			this.label125.Name = "label125";
			this.label125.Size = new System.Drawing.Size(137, 20);
			this.label125.TabIndex = 525;
			this.label125.Text = "FS-1 作為副PTT使用";
			this.label125.Visible = false;
			this.cboxFS2S.BackColor = System.Drawing.Color.White;
			this.cboxFS2S.DropDownHeight = 100;
			this.cboxFS2S.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFS2S.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFS2S.FormattingEnabled = true;
			this.cboxFS2S.IntegralHeight = false;
			this.cboxFS2S.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxFS2S.Location = new System.Drawing.Point(200, 120);
			this.cboxFS2S.Name = "cboxFS2S";
			this.cboxFS2S.Size = new System.Drawing.Size(200, 25);
			this.cboxFS2S.TabIndex = 521;
			this.cboxFS2L.BackColor = System.Drawing.Color.White;
			this.cboxFS2L.DropDownHeight = 100;
			this.cboxFS2L.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFS2L.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFS2L.FormattingEnabled = true;
			this.cboxFS2L.IntegralHeight = false;
			this.cboxFS2L.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxFS2L.Location = new System.Drawing.Point(200, 160);
			this.cboxFS2L.Name = "cboxFS2L";
			this.cboxFS2L.Size = new System.Drawing.Size(200, 25);
			this.cboxFS2L.TabIndex = 522;
			this.label76.AutoSize = true;
			this.label76.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label76.Location = new System.Drawing.Point(113, 123);
			this.label76.Name = "label76";
			this.label76.Size = new System.Drawing.Size(84, 20);
			this.label76.TabIndex = 523;
			this.label76.Text = "FS-2 短按：";
			this.label76.Visible = false;
			this.label81.AutoSize = true;
			this.label81.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label81.Location = new System.Drawing.Point(113, 163);
			this.label81.Name = "label81";
			this.label81.Size = new System.Drawing.Size(84, 20);
			this.label81.TabIndex = 524;
			this.label81.Text = "FS-2 長按：";
			this.label81.Visible = false;
			this.cboxFS1S.BackColor = System.Drawing.Color.White;
			this.cboxFS1S.DropDownHeight = 100;
			this.cboxFS1S.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFS1S.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFS1S.FormattingEnabled = true;
			this.cboxFS1S.IntegralHeight = false;
			this.cboxFS1S.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxFS1S.Location = new System.Drawing.Point(200, 40);
			this.cboxFS1S.Name = "cboxFS1S";
			this.cboxFS1S.Size = new System.Drawing.Size(200, 25);
			this.cboxFS1S.TabIndex = 510;
			this.cboxFS1L.BackColor = System.Drawing.Color.White;
			this.cboxFS1L.DropDownHeight = 100;
			this.cboxFS1L.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFS1L.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFS1L.FormattingEnabled = true;
			this.cboxFS1L.IntegralHeight = false;
			this.cboxFS1L.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxFS1L.Location = new System.Drawing.Point(200, 80);
			this.cboxFS1L.Name = "cboxFS1L";
			this.cboxFS1L.Size = new System.Drawing.Size(200, 25);
			this.cboxFS1L.TabIndex = 512;
			this.label83.AutoSize = true;
			this.label83.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label83.Location = new System.Drawing.Point(113, 43);
			this.label83.Name = "label83";
			this.label83.Size = new System.Drawing.Size(84, 20);
			this.label83.TabIndex = 514;
			this.label83.Text = "FS-1 短按：";
			this.label83.Visible = false;
			this.label82.AutoSize = true;
			this.label82.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label82.Location = new System.Drawing.Point(113, 83);
			this.label82.Name = "label82";
			this.label82.Size = new System.Drawing.Size(84, 20);
			this.label82.TabIndex = 517;
			this.label82.Text = "FS-1 長按：";
			this.label82.Visible = false;
			this.label100.AutoSize = true;
			this.label100.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label100.Location = new System.Drawing.Point(104, 243);
			this.label100.Name = "label100";
			this.label100.Size = new System.Drawing.Size(93, 20);
			this.label100.TabIndex = 515;
			this.label100.Text = "報警鍵長按：";
			this.label100.Visible = false;
			this.cboxKeyAlarmL.BackColor = System.Drawing.Color.White;
			this.cboxKeyAlarmL.DropDownHeight = 100;
			this.cboxKeyAlarmL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKeyAlarmL.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKeyAlarmL.FormattingEnabled = true;
			this.cboxKeyAlarmL.IntegralHeight = false;
			this.cboxKeyAlarmL.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKeyAlarmL.Location = new System.Drawing.Point(200, 240);
			this.cboxKeyAlarmL.Name = "cboxKeyAlarmL";
			this.cboxKeyAlarmL.Size = new System.Drawing.Size(200, 25);
			this.cboxKeyAlarmL.TabIndex = 511;
			this.label101.AutoSize = true;
			this.label101.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label101.Location = new System.Drawing.Point(104, 203);
			this.label101.Name = "label101";
			this.label101.Size = new System.Drawing.Size(93, 20);
			this.label101.TabIndex = 516;
			this.label101.Text = "報警鍵短按：";
			this.label101.Visible = false;
			this.cboxKeyAlarmS.BackColor = System.Drawing.Color.White;
			this.cboxKeyAlarmS.DropDownHeight = 100;
			this.cboxKeyAlarmS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKeyAlarmS.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKeyAlarmS.FormattingEnabled = true;
			this.cboxKeyAlarmS.IntegralHeight = false;
			this.cboxKeyAlarmS.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKeyAlarmS.Location = new System.Drawing.Point(200, 200);
			this.cboxKeyAlarmS.Name = "cboxKeyAlarmS";
			this.cboxKeyAlarmS.Size = new System.Drawing.Size(200, 25);
			this.cboxKeyAlarmS.TabIndex = 513;
			this.PIC_KEY_1_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_KEY_1_CNT.Image");
			this.PIC_KEY_1_CNT.Location = new System.Drawing.Point(3, 18);
			this.PIC_KEY_1_CNT.Name = "PIC_KEY_1_CNT";
			this.PIC_KEY_1_CNT.Size = new System.Drawing.Size(441, 454);
			this.PIC_KEY_1_CNT.TabIndex = 519;
			this.PIC_KEY_1_CNT.TabStop = false;
			this.PIC_KEY_1_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_KEY_1_CN.Image");
			this.PIC_KEY_1_CN.Location = new System.Drawing.Point(2, 17);
			this.PIC_KEY_1_CN.Name = "PIC_KEY_1_CN";
			this.PIC_KEY_1_CN.Size = new System.Drawing.Size(441, 456);
			this.PIC_KEY_1_CN.TabIndex = 518;
			this.PIC_KEY_1_CN.TabStop = false;
			this.PIC_KEY_1_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_KEY_1_EN.Image");
			this.PIC_KEY_1_EN.Location = new System.Drawing.Point(3, 17);
			this.PIC_KEY_1_EN.Name = "PIC_KEY_1_EN";
			this.PIC_KEY_1_EN.Size = new System.Drawing.Size(442, 456);
			this.PIC_KEY_1_EN.TabIndex = 520;
			this.PIC_KEY_1_EN.TabStop = false;
			this.GrpNumKey.Controls.Add(this.label181);
			this.GrpNumKey.Controls.Add(this.label182);
			this.GrpNumKey.Controls.Add(this.cboxKey9);
			this.GrpNumKey.Controls.Add(this.cboxKey8);
			this.GrpNumKey.Controls.Add(this.label177);
			this.GrpNumKey.Controls.Add(this.label178);
			this.GrpNumKey.Controls.Add(this.label179);
			this.GrpNumKey.Controls.Add(this.cboxKey4);
			this.GrpNumKey.Controls.Add(this.cboxKey5);
			this.GrpNumKey.Controls.Add(this.label180);
			this.GrpNumKey.Controls.Add(this.cboxKey7);
			this.GrpNumKey.Controls.Add(this.cboxKey6);
			this.GrpNumKey.Controls.Add(this.label176);
			this.GrpNumKey.Controls.Add(this.label175);
			this.GrpNumKey.Controls.Add(this.label116);
			this.GrpNumKey.Controls.Add(this.cboxKey0);
			this.GrpNumKey.Controls.Add(this.cboxKey1);
			this.GrpNumKey.Controls.Add(this.label115);
			this.GrpNumKey.Controls.Add(this.cboxKey3);
			this.GrpNumKey.Controls.Add(this.cboxKey2);
			this.GrpNumKey.Controls.Add(this.PIC_KEY_2);
			this.GrpNumKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpNumKey.Location = new System.Drawing.Point(500, 20);
			this.GrpNumKey.Name = "GrpNumKey";
			this.GrpNumKey.Size = new System.Drawing.Size(450, 480);
			this.GrpNumKey.TabIndex = 525;
			this.GrpNumKey.TabStop = false;
			this.GrpNumKey.Text = "数字键盘长按定义";
			this.label181.AutoSize = true;
			this.label181.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label181.Location = new System.Drawing.Point(120, 393);
			this.label181.Name = "label181";
			this.label181.Size = new System.Drawing.Size(47, 17);
			this.label181.TabIndex = 529;
			this.label181.Text = "[ 9 ] :";
			this.label181.Visible = false;
			this.label182.AutoSize = true;
			this.label182.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label182.Location = new System.Drawing.Point(120, 353);
			this.label182.Name = "label182";
			this.label182.Size = new System.Drawing.Size(47, 17);
			this.label182.TabIndex = 528;
			this.label182.Text = "[ 8 ] :";
			this.label182.Visible = false;
			this.cboxKey9.BackColor = System.Drawing.Color.White;
			this.cboxKey9.DropDownHeight = 100;
			this.cboxKey9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey9.FormattingEnabled = true;
			this.cboxKey9.IntegralHeight = false;
			this.cboxKey9.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey9.Location = new System.Drawing.Point(170, 390);
			this.cboxKey9.Name = "cboxKey9";
			this.cboxKey9.Size = new System.Drawing.Size(200, 25);
			this.cboxKey9.TabIndex = 526;
			this.cboxKey8.BackColor = System.Drawing.Color.White;
			this.cboxKey8.DropDownHeight = 100;
			this.cboxKey8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey8.FormattingEnabled = true;
			this.cboxKey8.IntegralHeight = false;
			this.cboxKey8.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey8.Location = new System.Drawing.Point(170, 350);
			this.cboxKey8.Name = "cboxKey8";
			this.cboxKey8.Size = new System.Drawing.Size(200, 25);
			this.cboxKey8.TabIndex = 527;
			this.label177.AutoSize = true;
			this.label177.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label177.Location = new System.Drawing.Point(120, 313);
			this.label177.Name = "label177";
			this.label177.Size = new System.Drawing.Size(47, 17);
			this.label177.TabIndex = 525;
			this.label177.Text = "[ 7 ] :";
			this.label177.Visible = false;
			this.label178.AutoSize = true;
			this.label178.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label178.Location = new System.Drawing.Point(120, 273);
			this.label178.Name = "label178";
			this.label178.Size = new System.Drawing.Size(47, 17);
			this.label178.TabIndex = 524;
			this.label178.Text = "[ 6 ] :";
			this.label178.Visible = false;
			this.label179.AutoSize = true;
			this.label179.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label179.Location = new System.Drawing.Point(120, 233);
			this.label179.Name = "label179";
			this.label179.Size = new System.Drawing.Size(47, 17);
			this.label179.TabIndex = 523;
			this.label179.Text = "[ 5 ] :";
			this.label179.Visible = false;
			this.cboxKey4.BackColor = System.Drawing.Color.White;
			this.cboxKey4.DropDownHeight = 100;
			this.cboxKey4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey4.FormattingEnabled = true;
			this.cboxKey4.IntegralHeight = false;
			this.cboxKey4.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey4.Location = new System.Drawing.Point(170, 190);
			this.cboxKey4.Name = "cboxKey4";
			this.cboxKey4.Size = new System.Drawing.Size(200, 25);
			this.cboxKey4.TabIndex = 518;
			this.cboxKey5.BackColor = System.Drawing.Color.White;
			this.cboxKey5.DropDownHeight = 100;
			this.cboxKey5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey5.FormattingEnabled = true;
			this.cboxKey5.IntegralHeight = false;
			this.cboxKey5.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey5.Location = new System.Drawing.Point(170, 230);
			this.cboxKey5.Name = "cboxKey5";
			this.cboxKey5.Size = new System.Drawing.Size(200, 25);
			this.cboxKey5.TabIndex = 520;
			this.label180.AutoSize = true;
			this.label180.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label180.Location = new System.Drawing.Point(120, 193);
			this.label180.Name = "label180";
			this.label180.Size = new System.Drawing.Size(47, 17);
			this.label180.TabIndex = 522;
			this.label180.Text = "[ 4 ] :";
			this.label180.Visible = false;
			this.cboxKey7.BackColor = System.Drawing.Color.White;
			this.cboxKey7.DropDownHeight = 100;
			this.cboxKey7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey7.FormattingEnabled = true;
			this.cboxKey7.IntegralHeight = false;
			this.cboxKey7.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey7.Location = new System.Drawing.Point(170, 310);
			this.cboxKey7.Name = "cboxKey7";
			this.cboxKey7.Size = new System.Drawing.Size(200, 25);
			this.cboxKey7.TabIndex = 519;
			this.cboxKey6.BackColor = System.Drawing.Color.White;
			this.cboxKey6.DropDownHeight = 100;
			this.cboxKey6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey6.FormattingEnabled = true;
			this.cboxKey6.IntegralHeight = false;
			this.cboxKey6.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey6.Location = new System.Drawing.Point(170, 270);
			this.cboxKey6.Name = "cboxKey6";
			this.cboxKey6.Size = new System.Drawing.Size(200, 25);
			this.cboxKey6.TabIndex = 521;
			this.label176.AutoSize = true;
			this.label176.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label176.Location = new System.Drawing.Point(120, 153);
			this.label176.Name = "label176";
			this.label176.Size = new System.Drawing.Size(47, 17);
			this.label176.TabIndex = 517;
			this.label176.Text = "[ 3 ] :";
			this.label176.Visible = false;
			this.label175.AutoSize = true;
			this.label175.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label175.Location = new System.Drawing.Point(120, 113);
			this.label175.Name = "label175";
			this.label175.Size = new System.Drawing.Size(47, 17);
			this.label175.TabIndex = 516;
			this.label175.Text = "[ 2 ] :";
			this.label175.Visible = false;
			this.label116.AutoSize = true;
			this.label116.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label116.Location = new System.Drawing.Point(120, 73);
			this.label116.Name = "label116";
			this.label116.Size = new System.Drawing.Size(47, 17);
			this.label116.TabIndex = 515;
			this.label116.Text = "[ 1 ] :";
			this.label116.Visible = false;
			this.cboxKey0.BackColor = System.Drawing.Color.White;
			this.cboxKey0.DropDownHeight = 100;
			this.cboxKey0.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey0.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey0.FormattingEnabled = true;
			this.cboxKey0.IntegralHeight = false;
			this.cboxKey0.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey0.Location = new System.Drawing.Point(170, 30);
			this.cboxKey0.Name = "cboxKey0";
			this.cboxKey0.Size = new System.Drawing.Size(200, 25);
			this.cboxKey0.TabIndex = 510;
			this.cboxKey1.BackColor = System.Drawing.Color.White;
			this.cboxKey1.DropDownHeight = 100;
			this.cboxKey1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey1.FormattingEnabled = true;
			this.cboxKey1.IntegralHeight = false;
			this.cboxKey1.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey1.Location = new System.Drawing.Point(170, 70);
			this.cboxKey1.Name = "cboxKey1";
			this.cboxKey1.Size = new System.Drawing.Size(200, 25);
			this.cboxKey1.TabIndex = 512;
			this.label115.AutoSize = true;
			this.label115.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label115.Location = new System.Drawing.Point(120, 33);
			this.label115.Name = "label115";
			this.label115.Size = new System.Drawing.Size(47, 17);
			this.label115.TabIndex = 514;
			this.label115.Text = "[ 0 ] :";
			this.label115.Visible = false;
			this.cboxKey3.BackColor = System.Drawing.Color.White;
			this.cboxKey3.DropDownHeight = 100;
			this.cboxKey3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey3.FormattingEnabled = true;
			this.cboxKey3.IntegralHeight = false;
			this.cboxKey3.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey3.Location = new System.Drawing.Point(170, 150);
			this.cboxKey3.Name = "cboxKey3";
			this.cboxKey3.Size = new System.Drawing.Size(200, 25);
			this.cboxKey3.TabIndex = 511;
			this.cboxKey2.BackColor = System.Drawing.Color.White;
			this.cboxKey2.DropDownHeight = 100;
			this.cboxKey2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxKey2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxKey2.FormattingEnabled = true;
			this.cboxKey2.IntegralHeight = false;
			this.cboxKey2.Items.AddRange(new object[25]
			{
				"无定义", "监听", "功率切换", "双频守候", "优先发射", "扫描", "背光灯开关", "发射结束音", "收音机", "脱网倒频",
				"紧急报警", "一键测频", "远程解亚音", "发送单音", "状态查询", "接收解调制式", "频谱模式", "静噪", "步进频率", "保存信道",
				"声控", "强制休眠", "NOAA天气预报", "GPS", "信道显示切换"
			});
			this.cboxKey2.Location = new System.Drawing.Point(170, 110);
			this.cboxKey2.Name = "cboxKey2";
			this.cboxKey2.Size = new System.Drawing.Size(200, 25);
			this.cboxKey2.TabIndex = 513;
			this.PIC_KEY_2.Image = (System.Drawing.Image)resources.GetObject("PIC_KEY_2.Image");
			this.PIC_KEY_2.Location = new System.Drawing.Point(5, 21);
			this.PIC_KEY_2.Name = "PIC_KEY_2";
			this.PIC_KEY_2.Size = new System.Drawing.Size(440, 455);
			this.PIC_KEY_2.TabIndex = 530;
			this.PIC_KEY_2.TabStop = false;
			this.tabPage7.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage7.Controls.Add(this.cboxAMFM);
			this.tabPage7.Controls.Add(this.cboxTXPriority);
			this.tabPage7.Controls.Add(this.cboxTOT);
			this.tabPage7.Controls.Add(this.cboxTailTone);
			this.tabPage7.Controls.Add(this.cboxScramble);
			this.tabPage7.Controls.Add(this.cboxCTDCSelet);
			this.tabPage7.Controls.Add(this.cboxBand);
			this.tabPage7.Controls.Add(this.cboxTxSub);
			this.tabPage7.Controls.Add(this.cboxRxSub);
			this.tabPage7.Controls.Add(this.textMuteCode);
			this.tabPage7.Controls.Add(this.textCHName);
			this.tabPage7.Controls.Add(this.txtTxFreq);
			this.tabPage7.Controls.Add(this.txtRxFreq);
			this.tabPage7.Controls.Add(this.cboxScan);
			this.tabPage7.Controls.Add(this.cboxPower);
			this.tabPage7.Controls.Add(this.PIC_CH_CN);
			this.tabPage7.Controls.Add(this.PIC_CH_CNT);
			this.tabPage7.Controls.Add(this.PIC_CH_EN);
			this.tabPage7.Controls.Add(this.listChannel);
			this.tabPage7.Location = new System.Drawing.Point(4, 24);
			this.tabPage7.Name = "tabPage7";
			this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage7.Size = new System.Drawing.Size(1102, 532);
			this.tabPage7.TabIndex = 10;
			this.tabPage7.Text = "信道设置";
			this.cboxAMFM.BackColor = System.Drawing.Color.White;
			this.cboxAMFM.DropDownHeight = 100;
			this.cboxAMFM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxAMFM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxAMFM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxAMFM.FormattingEnabled = true;
			this.cboxAMFM.IntegralHeight = false;
			this.cboxAMFM.Items.AddRange(new object[3] { "FM", "AM", "SSB" });
			this.cboxAMFM.Location = new System.Drawing.Point(1035, 28);
			this.cboxAMFM.Name = "cboxAMFM";
			this.cboxAMFM.Size = new System.Drawing.Size(50, 23);
			this.cboxAMFM.TabIndex = 463;
			this.cboxAMFM.Visible = false;
			this.cboxAMFM.VisibleChanged += new System.EventHandler(cboxAMFM_VisibleChanged);
			this.cboxAMFM.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxAMFM_KeyPress);
			this.cboxTXPriority.BackColor = System.Drawing.SystemColors.Window;
			this.cboxTXPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTXPriority.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxTXPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxTXPriority.FormattingEnabled = true;
			this.cboxTXPriority.Items.AddRange(new object[3] { "关闭", "载波匹配", "亚音匹配" });
			this.cboxTXPriority.Location = new System.Drawing.Point(501, 29);
			this.cboxTXPriority.Name = "cboxTXPriority";
			this.cboxTXPriority.Size = new System.Drawing.Size(80, 23);
			this.cboxTXPriority.TabIndex = 462;
			this.cboxTXPriority.Visible = false;
			this.cboxTXPriority.VisibleChanged += new System.EventHandler(cboxTXPriority_VisibleChanged);
			this.cboxTXPriority.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxTXPriority_KeyPress);
			this.cboxTOT.BackColor = System.Drawing.Color.White;
			this.cboxTOT.DropDownHeight = 100;
			this.cboxTOT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTOT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxTOT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxTOT.FormattingEnabled = true;
			this.cboxTOT.IntegralHeight = false;
			this.cboxTOT.Items.AddRange(new object[43]
			{
				"关闭", "5", "10", "15", "30", "45", "60", "75", "90", "105",
				"120", "135", "150", "165", "180", "195", "210", "225", "240", "255",
				"270", "285", "300", "315", "330", "345", "360", "375", "390", "405",
				"420", "435", "450", "465", "480", "495", "510", "525", "540", "555",
				"570", "585", "600"
			});
			this.cboxTOT.Location = new System.Drawing.Point(681, 29);
			this.cboxTOT.Name = "cboxTOT";
			this.cboxTOT.Size = new System.Drawing.Size(50, 23);
			this.cboxTOT.TabIndex = 461;
			this.cboxTOT.Visible = false;
			this.cboxTOT.VisibleChanged += new System.EventHandler(cboxTOT_VisibleChanged);
			this.cboxTOT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxTOT_KeyPress);
			this.cboxTailTone.BackColor = System.Drawing.SystemColors.Window;
			this.cboxTailTone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxTailTone.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxTailTone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxTailTone.FormattingEnabled = true;
			this.cboxTailTone.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxTailTone.Location = new System.Drawing.Point(631, 29);
			this.cboxTailTone.Name = "cboxTailTone";
			this.cboxTailTone.Size = new System.Drawing.Size(50, 23);
			this.cboxTailTone.TabIndex = 97;
			this.cboxTailTone.Visible = false;
			this.cboxTailTone.VisibleChanged += new System.EventHandler(cboxTailTone_VisibleChanged);
			this.cboxTailTone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxTailTone_KeyPress);
			this.cboxScramble.BackColor = System.Drawing.SystemColors.Window;
			this.cboxScramble.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxScramble.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxScramble.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxScramble.FormattingEnabled = true;
			this.cboxScramble.Items.AddRange(new object[9] { "关闭", "1", "2", "3", "4", "5", "6", "7", "8" });
			this.cboxScramble.Location = new System.Drawing.Point(581, 29);
			this.cboxScramble.Name = "cboxScramble";
			this.cboxScramble.Size = new System.Drawing.Size(50, 23);
			this.cboxScramble.TabIndex = 96;
			this.cboxScramble.Visible = false;
			this.cboxScramble.VisibleChanged += new System.EventHandler(cboxScramble_VisibleChanged);
			this.cboxScramble.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxScramble_KeyPress);
			this.cboxCTDCSelet.BackColor = System.Drawing.SystemColors.Window;
			this.cboxCTDCSelet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxCTDCSelet.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxCTDCSelet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxCTDCSelet.FormattingEnabled = true;
			this.cboxCTDCSelet.Items.AddRange(new object[5] { "标准亚音", "加密1", "加密2", "加密3", "解码亚音" });
			this.cboxCTDCSelet.Location = new System.Drawing.Point(731, 29);
			this.cboxCTDCSelet.Name = "cboxCTDCSelet";
			this.cboxCTDCSelet.Size = new System.Drawing.Size(80, 23);
			this.cboxCTDCSelet.TabIndex = 95;
			this.cboxCTDCSelet.Visible = false;
			this.cboxCTDCSelet.VisibleChanged += new System.EventHandler(cboxCTDCSelet_VisibleChanged);
			this.cboxCTDCSelet.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxCTDCSelet_KeyPress);
			this.cboxBand.BackColor = System.Drawing.SystemColors.Window;
			this.cboxBand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxBand.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxBand.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxBand.FormattingEnabled = true;
			this.cboxBand.Items.AddRange(new object[2] { "宽带", "窄带" });
			this.cboxBand.Location = new System.Drawing.Point(401, 29);
			this.cboxBand.Name = "cboxBand";
			this.cboxBand.Size = new System.Drawing.Size(50, 23);
			this.cboxBand.TabIndex = 94;
			this.cboxBand.Visible = false;
			this.cboxBand.VisibleChanged += new System.EventHandler(cboxBand_VisibleChanged);
			this.cboxBand.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxBand_KeyPress);
			this.cboxTxSub.BackColor = System.Drawing.SystemColors.Window;
			this.cboxTxSub.DropDownHeight = 105;
			this.cboxTxSub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxTxSub.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxTxSub.FormattingEnabled = true;
			this.cboxTxSub.IntegralHeight = false;
			this.cboxTxSub.Items.AddRange(new object[261]
			{
				"无", "67.0", "69.3", "71.9", "74.4", "77.0", "79.7", "82.5", "85.4", "88.5",
				"91.5", "94.8", "97.4", "100.0", "103.5", "107.2", "110.9", "114.8", "118.8", "123.0",
				"127.3", "131.8", "136.5", "141.3", "146.2", "151.4", "156.7", "159.8", "162.2", "165.5",
				"167.9", "171.3", "173.8", "177.3", "179.9", "183.5", "186.2", "189.9", "192.8", "196.6",
				"199.5", "203.5", "206.5", "210.7", "218.1", "225.7", "229.1", "233.6", "241.8", "250.3",
				"254.1", "D023N", "D025N", "D026N", "D031N", "D032N", "D036N", "D043N", "D047N", "D051N",
				"D053N", "D054N", "D065N", "D071N", "D072N", "D073N", "D074N", "D114N", "D115N", "D116N",
				"D122N", "D125N", "D131N", "D132N", "D134N", "D143N", "D145N", "D152N", "D155N", "D156N",
				"D162N", "D165N", "D172N", "D174N", "D205N", "D212N", "D223N", "D225N", "D226N", "D243N",
				"D244N", "D245N", "D246N", "D251N", "D252N", "D255N", "D261N", "D263N", "D265N", "D266N",
				"D271N", "D274N", "D306N", "D311N", "D315N", "D325N", "D331N", "D332N", "D343N", "D346N",
				"D351N", "D356N", "D364N", "D365N", "D371N", "D411N", "D412N", "D413N", "D423N", "D431N",
				"D432N", "D445N", "D446N", "D452N", "D454N", "D455N", "D462N", "D464N", "D465N", "D466N",
				"D503N", "D506N", "D516N", "D523N", "D526N", "D532N", "D546N", "D565N", "D606N", "D612N",
				"D624N", "D627N", "D631N", "D632N", "D645N", "D654N", "D662N", "D664N", "D703N", "D712N",
				"D723N", "D731N", "D732N", "D734N", "D743N", "D754N", "D023I", "D025I", "D026I", "D031I",
				"D032I", "D036I", "D043I", "D047I", "D051I", "D053I", "D054I", "D065I", "D071I", "D072I",
				"D073I", "D074I", "D114I", "D115I", "D116I", "D122I", "D125I", "D131I", "D132I", "D134I",
				"D143I", "D145I", "D152I", "D155I", "D156I", "D162I", "D165I", "D172I", "D174I", "D205I",
				"D212I", "D223I", "D225I", "D226I", "D243I", "D244I", "D245I", "D246I", "D251I", "D252I",
				"D255I", "D261I", "D263I", "D265I", "D266I", "D271I", "D274I", "D306I", "D311I", "D315I",
				"D325I", "D331I", "D332I", "D343I", "D346I", "D351I", "D356I", "D364I", "D365I", "D371I",
				"D411I", "D412I", "D413I", "D423I", "D431I", "D432I", "D445I", "D446I", "D452I", "D454I",
				"D455I", "D462I", "D464I", "D465I", "D466I", "D503I", "D506I", "D516I", "D523I", "D526I",
				"D532I", "D546I", "D565I", "D606I", "D612I", "D624I", "D627I", "D631I", "D632I", "D645I",
				"D654I", "D662I", "D664I", "D703I", "D712I", "D723I", "D731I", "D732I", "D734I", "D743I",
				"D754I"
			});
			this.cboxTxSub.Location = new System.Drawing.Point(291, 29);
			this.cboxTxSub.MaxLength = 5;
			this.cboxTxSub.Name = "cboxTxSub";
			this.cboxTxSub.Size = new System.Drawing.Size(60, 23);
			this.cboxTxSub.TabIndex = 93;
			this.cboxTxSub.Visible = false;
			this.cboxTxSub.VisibleChanged += new System.EventHandler(cboxTxSub_VisibleChanged);
			this.cboxTxSub.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxTxSub_KeyPress);
			this.cboxRxSub.BackColor = System.Drawing.SystemColors.Window;
			this.cboxRxSub.DropDownHeight = 105;
			this.cboxRxSub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxRxSub.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxRxSub.FormattingEnabled = true;
			this.cboxRxSub.IntegralHeight = false;
			this.cboxRxSub.Items.AddRange(new object[261]
			{
				"无", "67.0", "69.3", "71.9", "74.4", "77.0", "79.7", "82.5", "85.4", "88.5",
				"91.5", "94.8", "97.4", "100.0", "103.5", "107.2", "110.9", "114.8", "118.8", "123.0",
				"127.3", "131.8", "136.5", "141.3", "146.2", "151.4", "156.7", "159.8", "162.2", "165.5",
				"167.9", "171.3", "173.8", "177.3", "179.9", "183.5", "186.2", "189.9", "192.8", "196.6",
				"199.5", "203.5", "206.5", "210.7", "218.1", "225.7", "229.1", "233.6", "241.8", "250.3",
				"254.1", "D023N", "D025N", "D026N", "D031N", "D032N", "D036N", "D043N", "D047N", "D051N",
				"D053N", "D054N", "D065N", "D071N", "D072N", "D073N", "D074N", "D114N", "D115N", "D116N",
				"D122N", "D125N", "D131N", "D132N", "D134N", "D143N", "D145N", "D152N", "D155N", "D156N",
				"D162N", "D165N", "D172N", "D174N", "D205N", "D212N", "D223N", "D225N", "D226N", "D243N",
				"D244N", "D245N", "D246N", "D251N", "D252N", "D255N", "D261N", "D263N", "D265N", "D266N",
				"D271N", "D274N", "D306N", "D311N", "D315N", "D325N", "D331N", "D332N", "D343N", "D346N",
				"D351N", "D356N", "D364N", "D365N", "D371N", "D411N", "D412N", "D413N", "D423N", "D431N",
				"D432N", "D445N", "D446N", "D452N", "D454N", "D455N", "D462N", "D464N", "D465N", "D466N",
				"D503N", "D506N", "D516N", "D523N", "D526N", "D532N", "D546N", "D565N", "D606N", "D612N",
				"D624N", "D627N", "D631N", "D632N", "D645N", "D654N", "D662N", "D664N", "D703N", "D712N",
				"D723N", "D731N", "D732N", "D734N", "D743N", "D754N", "D023I", "D025I", "D026I", "D031I",
				"D032I", "D036I", "D043I", "D047I", "D051I", "D053I", "D054I", "D065I", "D071I", "D072I",
				"D073I", "D074I", "D114I", "D115I", "D116I", "D122I", "D125I", "D131I", "D132I", "D134I",
				"D143I", "D145I", "D152I", "D155I", "D156I", "D162I", "D165I", "D172I", "D174I", "D205I",
				"D212I", "D223I", "D225I", "D226I", "D243I", "D244I", "D245I", "D246I", "D251I", "D252I",
				"D255I", "D261I", "D263I", "D265I", "D266I", "D271I", "D274I", "D306I", "D311I", "D315I",
				"D325I", "D331I", "D332I", "D343I", "D346I", "D351I", "D356I", "D364I", "D365I", "D371I",
				"D411I", "D412I", "D413I", "D423I", "D431I", "D432I", "D445I", "D446I", "D452I", "D454I",
				"D455I", "D462I", "D464I", "D465I", "D466I", "D503I", "D506I", "D516I", "D523I", "D526I",
				"D532I", "D546I", "D565I", "D606I", "D612I", "D624I", "D627I", "D631I", "D632I", "D645I",
				"D654I", "D662I", "D664I", "D703I", "D712I", "D723I", "D731I", "D732I", "D734I", "D743I",
				"D754I"
			});
			this.cboxRxSub.Location = new System.Drawing.Point(141, 29);
			this.cboxRxSub.MaxLength = 5;
			this.cboxRxSub.Name = "cboxRxSub";
			this.cboxRxSub.Size = new System.Drawing.Size(60, 23);
			this.cboxRxSub.TabIndex = 92;
			this.cboxRxSub.Visible = false;
			this.cboxRxSub.VisibleChanged += new System.EventHandler(cboxRxSub_VisibleChanged);
			this.cboxRxSub.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxRxSub_KeyPress);
			this.textMuteCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textMuteCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.textMuteCode.Location = new System.Drawing.Point(812, 26);
			this.textMuteCode.MaxLength = 8;
			this.textMuteCode.Multiline = true;
			this.textMuteCode.Name = "textMuteCode";
			this.textMuteCode.Size = new System.Drawing.Size(110, 24);
			this.textMuteCode.TabIndex = 91;
			this.textMuteCode.Visible = false;
			this.textMuteCode.TextChanged += new System.EventHandler(textMuteCode_TextChanged);
			this.textMuteCode.VisibleChanged += new System.EventHandler(textMuteCode_VisibleChanged);
			this.textMuteCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textMuteCode_KeyPress);
			this.textCHName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textCHName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.textCHName.Location = new System.Drawing.Point(921, 29);
			this.textCHName.MaxLength = 16;
			this.textCHName.Multiline = true;
			this.textCHName.Name = "textCHName";
			this.textCHName.Size = new System.Drawing.Size(112, 24);
			this.textCHName.TabIndex = 39;
			this.textCHName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textCHName.Visible = false;
			this.textCHName.TextChanged += new System.EventHandler(textCHName_TextChanged);
			this.textCHName.VisibleChanged += new System.EventHandler(textCHName_VisibleChanged);
			this.textCHName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textCHName_KeyPress);
			this.txtTxFreq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTxFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.txtTxFreq.Location = new System.Drawing.Point(201, 29);
			this.txtTxFreq.MaxLength = 9;
			this.txtTxFreq.Multiline = true;
			this.txtTxFreq.Name = "txtTxFreq";
			this.txtTxFreq.Size = new System.Drawing.Size(90, 24);
			this.txtTxFreq.TabIndex = 36;
			this.txtTxFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtTxFreq.Visible = false;
			this.txtTxFreq.VisibleChanged += new System.EventHandler(txtTxFreq_VisibleChanged);
			this.txtTxFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtTxFreq_KeyPress);
			this.txtRxFreq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtRxFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtRxFreq.Location = new System.Drawing.Point(51, 29);
			this.txtRxFreq.MaxLength = 9;
			this.txtRxFreq.Multiline = true;
			this.txtRxFreq.Name = "txtRxFreq";
			this.txtRxFreq.Size = new System.Drawing.Size(90, 24);
			this.txtRxFreq.TabIndex = 35;
			this.txtRxFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtRxFreq.Visible = false;
			this.txtRxFreq.VisibleChanged += new System.EventHandler(txtRxFreq_VisibleChanged);
			this.txtRxFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtRxFreq_KeyPress);
			this.cboxScan.BackColor = System.Drawing.SystemColors.Window;
			this.cboxScan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxScan.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxScan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxScan.FormattingEnabled = true;
			this.cboxScan.Items.AddRange(new object[2] { "添加", "移除" });
			this.cboxScan.Location = new System.Drawing.Point(451, 29);
			this.cboxScan.Name = "cboxScan";
			this.cboxScan.Size = new System.Drawing.Size(50, 23);
			this.cboxScan.TabIndex = 38;
			this.cboxScan.Visible = false;
			this.cboxScan.VisibleChanged += new System.EventHandler(cboxScan_VisibleChanged);
			this.cboxScan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxScan_KeyPress);
			this.cboxPower.BackColor = System.Drawing.SystemColors.Window;
			this.cboxPower.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxPower.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxPower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cboxPower.FormattingEnabled = true;
			this.cboxPower.Items.AddRange(new object[2] { "低", "高" });
			this.cboxPower.Location = new System.Drawing.Point(351, 29);
			this.cboxPower.Name = "cboxPower";
			this.cboxPower.Size = new System.Drawing.Size(50, 23);
			this.cboxPower.TabIndex = 37;
			this.cboxPower.Visible = false;
			this.cboxPower.VisibleChanged += new System.EventHandler(cboxPower_VisibleChanged);
			this.cboxPower.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxPower_KeyPress);
			this.PIC_CH_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_CH_CN.Image");
			this.PIC_CH_CN.Location = new System.Drawing.Point(0, 0);
			this.PIC_CH_CN.Name = "PIC_CH_CN";
			this.PIC_CH_CN.Size = new System.Drawing.Size(1085, 25);
			this.PIC_CH_CN.TabIndex = 88;
			this.PIC_CH_CN.TabStop = false;
			this.PIC_CH_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_CH_CNT.Image");
			this.PIC_CH_CNT.Location = new System.Drawing.Point(0, 0);
			this.PIC_CH_CNT.Name = "PIC_CH_CNT";
			this.PIC_CH_CNT.Size = new System.Drawing.Size(1085, 25);
			this.PIC_CH_CNT.TabIndex = 89;
			this.PIC_CH_CNT.TabStop = false;
			this.PIC_CH_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_CH_EN.Image");
			this.PIC_CH_EN.Location = new System.Drawing.Point(0, 0);
			this.PIC_CH_EN.Name = "PIC_CH_EN";
			this.PIC_CH_EN.Size = new System.Drawing.Size(1085, 25);
			this.PIC_CH_EN.TabIndex = 90;
			this.PIC_CH_EN.TabStop = false;
			this.listChannel.Alignment = System.Windows.Forms.ListViewAlignment.Left;
			this.listChannel.BackColor = System.Drawing.SystemColors.Window;
			this.listChannel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.listChannel.Columns.AddRange(new System.Windows.Forms.ColumnHeader[17]
			{
				this.columnHeader1, this.columnHeader2, this.columnHeader3, this.columnHeader4, this.columnHeader5, this.columnHeader6, this.columnHeader7, this.columnHeader8, this.columnHeader9, this.columnHeader10,
				this.columnHeader11, this.columnHeader12, this.columnHeader58, this.columnHeader59, this.columnHeader60, this.columnHeader61, this.columnHeader18
			});
			this.listChannel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.listChannel.FullRowSelect = true;
			this.listChannel.GridLines = true;
			this.listChannel.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.listChannel.HideSelection = false;
			this.listChannel.LabelWrap = false;
			this.listChannel.Location = new System.Drawing.Point(0, 0);
			this.listChannel.MultiSelect = false;
			this.listChannel.Name = "listChannel";
			this.listChannel.Size = new System.Drawing.Size(1100, 532);
			this.listChannel.SmallImageList = this.imgList;
			this.listChannel.TabIndex = 45;
			this.listChannel.UseCompatibleStateImageBehavior = false;
			this.listChannel.View = System.Windows.Forms.View.Details;
			this.listChannel.SelectedIndexChanged += new System.EventHandler(listChannel_SelectedIndexChanged);
			this.listChannel.MouseCaptureChanged += new System.EventHandler(listChannel_MouseCaptureChanged);
			this.listChannel.MouseDown += new System.Windows.Forms.MouseEventHandler(listChannel_MouseDown);
			this.listChannel.MouseUp += new System.Windows.Forms.MouseEventHandler(listChannel_MouseUp);
			this.columnHeader1.Text = "";
			this.columnHeader1.Width = 0;
			this.columnHeader2.Text = "";
			this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader2.Width = 50;
			this.columnHeader3.Text = "";
			this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader3.Width = 90;
			this.columnHeader4.Text = "";
			this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader5.Text = "";
			this.columnHeader5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader5.Width = 90;
			this.columnHeader6.Text = "";
			this.columnHeader6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader7.Text = "";
			this.columnHeader7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader7.Width = 50;
			this.columnHeader8.Text = "";
			this.columnHeader8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader8.Width = 50;
			this.columnHeader9.Text = "";
			this.columnHeader9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader9.Width = 50;
			this.columnHeader10.Text = "";
			this.columnHeader10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader10.Width = 80;
			this.columnHeader11.Text = "";
			this.columnHeader11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader11.Width = 50;
			this.columnHeader12.Text = "";
			this.columnHeader12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader12.Width = 50;
			this.columnHeader58.Text = "";
			this.columnHeader58.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader58.Width = 50;
			this.columnHeader59.Text = "";
			this.columnHeader59.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader59.Width = 80;
			this.columnHeader60.Text = "";
			this.columnHeader60.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader60.Width = 110;
			this.columnHeader61.Text = "";
			this.columnHeader61.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader61.Width = 112;
			this.columnHeader18.Text = "";
			this.columnHeader18.Width = 50;
			this.tabPage8.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage8.Controls.Add(this.GrpSelectCH);
			this.tabPage8.Controls.Add(this.GrpZone);
			this.tabPage8.Location = new System.Drawing.Point(4, 24);
			this.tabPage8.Name = "tabPage8";
			this.tabPage8.Size = new System.Drawing.Size(1102, 532);
			this.tabPage8.TabIndex = 18;
			this.tabPage8.Text = "区域选择";
			this.GrpSelectCH.Controls.Add(this.btnDown);
			this.GrpSelectCH.Controls.Add(this.btnUp);
			this.GrpSelectCH.Controls.Add(this.PIC_CHECKED_EN);
			this.GrpSelectCH.Controls.Add(this.btnRemoveCH);
			this.GrpSelectCH.Controls.Add(this.btnAddCH);
			this.GrpSelectCH.Controls.Add(this.PIC_UNCHECK_EN);
			this.GrpSelectCH.Controls.Add(this.PIC_UNCHECK_CN);
			this.GrpSelectCH.Controls.Add(this.PIC_UNCHECK_CNT);
			this.GrpSelectCH.Controls.Add(this.PIC_CHECKED_CNT);
			this.GrpSelectCH.Controls.Add(this.PIC_CHECKED_CN);
			this.GrpSelectCH.Controls.Add(this.ListZoneUnChecked);
			this.GrpSelectCH.Controls.Add(this.ListZoneChecked);
			this.GrpSelectCH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpSelectCH.Location = new System.Drawing.Point(323, 16);
			this.GrpSelectCH.Name = "GrpSelectCH";
			this.GrpSelectCH.Size = new System.Drawing.Size(580, 480);
			this.GrpSelectCH.TabIndex = 53;
			this.GrpSelectCH.TabStop = false;
			this.GrpSelectCH.Text = "选择信道";
			this.btnDown.Enabled = false;
			this.btnDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btnDown.Location = new System.Drawing.Point(235, 290);
			this.btnDown.Name = "btnDown";
			this.btnDown.Size = new System.Drawing.Size(100, 30);
			this.btnDown.TabIndex = 98;
			this.btnDown.Text = "↓";
			this.btnDown.UseVisualStyleBackColor = true;
			this.btnDown.Click += new System.EventHandler(btnDown_Click);
			this.btnUp.Enabled = false;
			this.btnUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btnUp.Location = new System.Drawing.Point(235, 250);
			this.btnUp.Name = "btnUp";
			this.btnUp.Size = new System.Drawing.Size(100, 30);
			this.btnUp.TabIndex = 97;
			this.btnUp.Text = "↑";
			this.btnUp.UseVisualStyleBackColor = true;
			this.btnUp.Click += new System.EventHandler(btnUp_Click);
			this.PIC_CHECKED_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_CHECKED_EN.Image");
			this.PIC_CHECKED_EN.Location = new System.Drawing.Point(360, 25);
			this.PIC_CHECKED_EN.Name = "PIC_CHECKED_EN";
			this.PIC_CHECKED_EN.Size = new System.Drawing.Size(163, 25);
			this.PIC_CHECKED_EN.TabIndex = 96;
			this.PIC_CHECKED_EN.TabStop = false;
			this.btnRemoveCH.Enabled = false;
			this.btnRemoveCH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btnRemoveCH.Location = new System.Drawing.Point(235, 140);
			this.btnRemoveCH.Name = "btnRemoveCH";
			this.btnRemoveCH.Size = new System.Drawing.Size(100, 30);
			this.btnRemoveCH.TabIndex = 68;
			this.btnRemoveCH.Text = "<<移除";
			this.btnRemoveCH.UseVisualStyleBackColor = true;
			this.btnRemoveCH.Click += new System.EventHandler(btnRemoveCH_Click);
			this.btnAddCH.Enabled = false;
			this.btnAddCH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.btnAddCH.Location = new System.Drawing.Point(235, 100);
			this.btnAddCH.Name = "btnAddCH";
			this.btnAddCH.Size = new System.Drawing.Size(100, 30);
			this.btnAddCH.TabIndex = 67;
			this.btnAddCH.Text = "添加>>";
			this.btnAddCH.UseVisualStyleBackColor = true;
			this.btnAddCH.Click += new System.EventHandler(btnAddCH_Click);
			this.PIC_UNCHECK_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_UNCHECK_EN.Image");
			this.PIC_UNCHECK_EN.Location = new System.Drawing.Point(30, 25);
			this.PIC_UNCHECK_EN.Name = "PIC_UNCHECK_EN";
			this.PIC_UNCHECK_EN.Size = new System.Drawing.Size(163, 25);
			this.PIC_UNCHECK_EN.TabIndex = 93;
			this.PIC_UNCHECK_EN.TabStop = false;
			this.PIC_UNCHECK_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_UNCHECK_CN.Image");
			this.PIC_UNCHECK_CN.Location = new System.Drawing.Point(30, 25);
			this.PIC_UNCHECK_CN.Name = "PIC_UNCHECK_CN";
			this.PIC_UNCHECK_CN.Size = new System.Drawing.Size(163, 25);
			this.PIC_UNCHECK_CN.TabIndex = 91;
			this.PIC_UNCHECK_CN.TabStop = false;
			this.PIC_UNCHECK_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_UNCHECK_CNT.Image");
			this.PIC_UNCHECK_CNT.Location = new System.Drawing.Point(30, 25);
			this.PIC_UNCHECK_CNT.Name = "PIC_UNCHECK_CNT";
			this.PIC_UNCHECK_CNT.Size = new System.Drawing.Size(163, 25);
			this.PIC_UNCHECK_CNT.TabIndex = 94;
			this.PIC_UNCHECK_CNT.TabStop = false;
			this.PIC_CHECKED_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_CHECKED_CNT.Image");
			this.PIC_CHECKED_CNT.Location = new System.Drawing.Point(360, 25);
			this.PIC_CHECKED_CNT.Name = "PIC_CHECKED_CNT";
			this.PIC_CHECKED_CNT.Size = new System.Drawing.Size(163, 25);
			this.PIC_CHECKED_CNT.TabIndex = 95;
			this.PIC_CHECKED_CNT.TabStop = false;
			this.PIC_CHECKED_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_CHECKED_CN.Image");
			this.PIC_CHECKED_CN.Location = new System.Drawing.Point(360, 25);
			this.PIC_CHECKED_CN.Name = "PIC_CHECKED_CN";
			this.PIC_CHECKED_CN.Size = new System.Drawing.Size(163, 25);
			this.PIC_CHECKED_CN.TabIndex = 92;
			this.PIC_CHECKED_CN.TabStop = false;
			this.ListZoneUnChecked.Alignment = System.Windows.Forms.ListViewAlignment.Left;
			this.ListZoneUnChecked.BackColor = System.Drawing.SystemColors.Window;
			this.ListZoneUnChecked.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.ListZoneUnChecked.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this.columnHeader16, this.columnHeader33, this.columnHeader34 });
			this.ListZoneUnChecked.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.ListZoneUnChecked.FullRowSelect = true;
			this.ListZoneUnChecked.GridLines = true;
			this.ListZoneUnChecked.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.ListZoneUnChecked.HideSelection = false;
			this.ListZoneUnChecked.LabelWrap = false;
			this.ListZoneUnChecked.Location = new System.Drawing.Point(30, 25);
			this.ListZoneUnChecked.MultiSelect = false;
			this.ListZoneUnChecked.Name = "ListZoneUnChecked";
			this.ListZoneUnChecked.Size = new System.Drawing.Size(179, 417);
			this.ListZoneUnChecked.SmallImageList = this.imgList;
			this.ListZoneUnChecked.TabIndex = 48;
			this.ListZoneUnChecked.UseCompatibleStateImageBehavior = false;
			this.ListZoneUnChecked.View = System.Windows.Forms.View.Details;
			this.ListZoneUnChecked.MouseUp += new System.Windows.Forms.MouseEventHandler(ListZoneUnChecked_MouseUp);
			this.columnHeader16.Text = "";
			this.columnHeader16.Width = 0;
			this.columnHeader33.Text = "";
			this.columnHeader33.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader33.Width = 40;
			this.columnHeader34.Text = "";
			this.columnHeader34.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader34.Width = 120;
			this.ListZoneChecked.Alignment = System.Windows.Forms.ListViewAlignment.Left;
			this.ListZoneChecked.BackColor = System.Drawing.SystemColors.Window;
			this.ListZoneChecked.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.ListZoneChecked.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this.columnHeader13, this.columnHeader14, this.columnHeader15 });
			this.ListZoneChecked.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.ListZoneChecked.FullRowSelect = true;
			this.ListZoneChecked.GridLines = true;
			this.ListZoneChecked.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.ListZoneChecked.HideSelection = false;
			this.ListZoneChecked.LabelWrap = false;
			this.ListZoneChecked.Location = new System.Drawing.Point(360, 25);
			this.ListZoneChecked.MultiSelect = false;
			this.ListZoneChecked.Name = "ListZoneChecked";
			this.ListZoneChecked.Size = new System.Drawing.Size(179, 417);
			this.ListZoneChecked.SmallImageList = this.imgList;
			this.ListZoneChecked.TabIndex = 49;
			this.ListZoneChecked.UseCompatibleStateImageBehavior = false;
			this.ListZoneChecked.View = System.Windows.Forms.View.Details;
			this.ListZoneChecked.MouseUp += new System.Windows.Forms.MouseEventHandler(ListZoneChecked_MouseUp);
			this.columnHeader13.Text = "";
			this.columnHeader13.Width = 0;
			this.columnHeader14.Text = "";
			this.columnHeader14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader14.Width = 40;
			this.columnHeader15.Text = "";
			this.columnHeader15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader15.Width = 120;
			this.GrpZone.Controls.Add(this.textZoneName);
			this.GrpZone.Controls.Add(this.PIC_ZONE_CN);
			this.GrpZone.Controls.Add(this.PIC_ZONE_CNT);
			this.GrpZone.Controls.Add(this.PIC_ZONE_EN);
			this.GrpZone.Controls.Add(this.listZone);
			this.GrpZone.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpZone.Location = new System.Drawing.Point(13, 16);
			this.GrpZone.Name = "GrpZone";
			this.GrpZone.Size = new System.Drawing.Size(300, 480);
			this.GrpZone.TabIndex = 52;
			this.GrpZone.TabStop = false;
			this.GrpZone.Text = "工作区域";
			this.textZoneName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textZoneName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.textZoneName.Location = new System.Drawing.Point(96, 49);
			this.textZoneName.MaxLength = 16;
			this.textZoneName.Multiline = true;
			this.textZoneName.Name = "textZoneName";
			this.textZoneName.Size = new System.Drawing.Size(161, 24);
			this.textZoneName.TabIndex = 93;
			this.textZoneName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textZoneName.Visible = false;
			this.textZoneName.TextChanged += new System.EventHandler(textZoneName_TextChanged);
			this.textZoneName.VisibleChanged += new System.EventHandler(textZoneName_VisibleChanged);
			this.textZoneName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textZoneName_KeyPress);
			this.PIC_ZONE_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_ZONE_CN.Image");
			this.PIC_ZONE_CN.Location = new System.Drawing.Point(15, 25);
			this.PIC_ZONE_CN.Name = "PIC_ZONE_CN";
			this.PIC_ZONE_CN.Size = new System.Drawing.Size(243, 25);
			this.PIC_ZONE_CN.TabIndex = 90;
			this.PIC_ZONE_CN.TabStop = false;
			this.PIC_ZONE_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_ZONE_CNT.Image");
			this.PIC_ZONE_CNT.Location = new System.Drawing.Point(15, 25);
			this.PIC_ZONE_CNT.Name = "PIC_ZONE_CNT";
			this.PIC_ZONE_CNT.Size = new System.Drawing.Size(243, 25);
			this.PIC_ZONE_CNT.TabIndex = 92;
			this.PIC_ZONE_CNT.TabStop = false;
			this.PIC_ZONE_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_ZONE_EN.Image");
			this.PIC_ZONE_EN.Location = new System.Drawing.Point(15, 25);
			this.PIC_ZONE_EN.Name = "PIC_ZONE_EN";
			this.PIC_ZONE_EN.Size = new System.Drawing.Size(243, 25);
			this.PIC_ZONE_EN.TabIndex = 91;
			this.PIC_ZONE_EN.TabStop = false;
			this.listZone.Alignment = System.Windows.Forms.ListViewAlignment.Left;
			this.listZone.BackColor = System.Drawing.SystemColors.Window;
			this.listZone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.listZone.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this.columnHeader35, this.columnHeader36, this.columnHeader37 });
			this.listZone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.listZone.FullRowSelect = true;
			this.listZone.GridLines = true;
			this.listZone.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.listZone.HideSelection = false;
			this.listZone.LabelWrap = false;
			this.listZone.Location = new System.Drawing.Point(15, 25);
			this.listZone.MultiSelect = false;
			this.listZone.Name = "listZone";
			this.listZone.Size = new System.Drawing.Size(258, 417);
			this.listZone.SmallImageList = this.imgList;
			this.listZone.TabIndex = 47;
			this.listZone.UseCompatibleStateImageBehavior = false;
			this.listZone.View = System.Windows.Forms.View.Details;
			this.listZone.SelectedIndexChanged += new System.EventHandler(listZone_SelectedIndexChanged);
			this.listZone.MouseCaptureChanged += new System.EventHandler(listZone_MouseCaptureChanged);
			this.listZone.MouseDown += new System.Windows.Forms.MouseEventHandler(listZone_MouseDown);
			this.listZone.MouseUp += new System.Windows.Forms.MouseEventHandler(listZone_MouseUp);
			this.columnHeader35.Text = "";
			this.columnHeader35.Width = 0;
			this.columnHeader36.Text = "";
			this.columnHeader36.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader36.Width = 80;
			this.columnHeader37.Text = "";
			this.columnHeader37.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader37.Width = 160;
			this.tabPage9.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage9.Controls.Add(this.GrpFM);
			this.tabPage9.Controls.Add(this.GrpFMFreq);
			this.tabPage9.Location = new System.Drawing.Point(4, 24);
			this.tabPage9.Name = "tabPage9";
			this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage9.Size = new System.Drawing.Size(1102, 532);
			this.tabPage9.TabIndex = 16;
			this.tabPage9.Text = "收音机";
			this.GrpFM.Controls.Add(this.numFMCH);
			this.GrpFM.Controls.Add(this.label65);
			this.GrpFM.Controls.Add(this.cboxFMStandby);
			this.GrpFM.Controls.Add(this.label67);
			this.GrpFM.Controls.Add(this.PIC_FMSET_CN);
			this.GrpFM.Controls.Add(this.PIC_FMSET_CNT);
			this.GrpFM.Controls.Add(this.PIC_FMSET_EN);
			this.GrpFM.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpFM.Location = new System.Drawing.Point(20, 10);
			this.GrpFM.Name = "GrpFM";
			this.GrpFM.Size = new System.Drawing.Size(640, 80);
			this.GrpFM.TabIndex = 540;
			this.GrpFM.TabStop = false;
			this.GrpFM.Text = "收音机设置";
			this.numFMCH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numFMCH.Location = new System.Drawing.Point(160, 35);
			this.numFMCH.Maximum = new decimal(new int[4] { 128, 0, 0, 0 });
			this.numFMCH.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numFMCH.Name = "numFMCH";
			this.numFMCH.Size = new System.Drawing.Size(110, 23);
			this.numFMCH.TabIndex = 567;
			this.numFMCH.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numFMCH.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.label65.AutoSize = true;
			this.label65.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label65.Location = new System.Drawing.Point(316, 38);
			this.label65.Name = "label65";
			this.label65.Size = new System.Drawing.Size(121, 20);
			this.label65.TabIndex = 497;
			this.label65.Text = "收音机守候接收：";
			this.label65.Visible = false;
			this.cboxFMStandby.BackColor = System.Drawing.Color.White;
			this.cboxFMStandby.DropDownHeight = 100;
			this.cboxFMStandby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFMStandby.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFMStandby.FormattingEnabled = true;
			this.cboxFMStandby.IntegralHeight = false;
			this.cboxFMStandby.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxFMStandby.Location = new System.Drawing.Point(440, 35);
			this.cboxFMStandby.Name = "cboxFMStandby";
			this.cboxFMStandby.Size = new System.Drawing.Size(110, 25);
			this.cboxFMStandby.TabIndex = 496;
			this.label67.AutoSize = true;
			this.label67.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label67.Location = new System.Drawing.Point(64, 37);
			this.label67.Name = "label67";
			this.label67.Size = new System.Drawing.Size(93, 20);
			this.label67.TabIndex = 501;
			this.label67.Text = "收音机频道：";
			this.label67.Visible = false;
			this.PIC_FMSET_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_FMSET_CN.Image");
			this.PIC_FMSET_CN.Location = new System.Drawing.Point(4, 17);
			this.PIC_FMSET_CN.Name = "PIC_FMSET_CN";
			this.PIC_FMSET_CN.Size = new System.Drawing.Size(630, 55);
			this.PIC_FMSET_CN.TabIndex = 506;
			this.PIC_FMSET_CN.TabStop = false;
			this.PIC_FMSET_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_FMSET_CNT.Image");
			this.PIC_FMSET_CNT.Location = new System.Drawing.Point(5, 17);
			this.PIC_FMSET_CNT.Name = "PIC_FMSET_CNT";
			this.PIC_FMSET_CNT.Size = new System.Drawing.Size(630, 55);
			this.PIC_FMSET_CNT.TabIndex = 507;
			this.PIC_FMSET_CNT.TabStop = false;
			this.PIC_FMSET_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_FMSET_EN.Image");
			this.PIC_FMSET_EN.Location = new System.Drawing.Point(5, 18);
			this.PIC_FMSET_EN.Name = "PIC_FMSET_EN";
			this.PIC_FMSET_EN.Size = new System.Drawing.Size(626, 55);
			this.PIC_FMSET_EN.TabIndex = 508;
			this.PIC_FMSET_EN.TabStop = false;
			this.GrpFMFreq.Controls.Add(this.txtFMCHAlias);
			this.GrpFMFreq.Controls.Add(this.numFMBFO);
			this.GrpFMFreq.Controls.Add(this.cboxFMATT);
			this.GrpFMFreq.Controls.Add(this.cboxFMBW);
			this.GrpFMFreq.Controls.Add(this.cboxFMStep);
			this.GrpFMFreq.Controls.Add(this.cboxFMDemod);
			this.GrpFMFreq.Controls.Add(this.cboxFMRange);
			this.GrpFMFreq.Controls.Add(this.numLWFreq);
			this.GrpFMFreq.Controls.Add(this.numMWFreq);
			this.GrpFMFreq.Controls.Add(this.numSWFreq);
			this.GrpFMFreq.Controls.Add(this.numFMFreq);
			this.GrpFMFreq.Controls.Add(this.PIC_FMCH_EN);
			this.GrpFMFreq.Controls.Add(this.PIC_FMCH_CN);
			this.GrpFMFreq.Controls.Add(this.PIC_FMCH_CNT);
			this.GrpFMFreq.Controls.Add(this.listFM);
			this.GrpFMFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpFMFreq.Location = new System.Drawing.Point(25, 102);
			this.GrpFMFreq.Name = "GrpFMFreq";
			this.GrpFMFreq.Size = new System.Drawing.Size(1040, 413);
			this.GrpFMFreq.TabIndex = 535;
			this.GrpFMFreq.TabStop = false;
			this.GrpFMFreq.Text = "收音机频道";
			this.txtFMCHAlias.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtFMCHAlias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.txtFMCHAlias.Location = new System.Drawing.Point(851, 50);
			this.txtFMCHAlias.MaxLength = 16;
			this.txtFMCHAlias.Multiline = true;
			this.txtFMCHAlias.Name = "txtFMCHAlias";
			this.txtFMCHAlias.Size = new System.Drawing.Size(160, 24);
			this.txtFMCHAlias.TabIndex = 570;
			this.txtFMCHAlias.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtFMCHAlias.Visible = false;
			this.txtFMCHAlias.TextChanged += new System.EventHandler(txtFMCHAlias_TextChanged);
			this.txtFMCHAlias.VisibleChanged += new System.EventHandler(txtFMCHAlias_VisibleChanged);
			this.txtFMCHAlias.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtFMCHAlias_KeyPress);
			this.numFMBFO.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numFMBFO.Location = new System.Drawing.Point(751, 50);
			this.numFMBFO.Maximum = new decimal(new int[4] { 32767, 0, 0, 0 });
			this.numFMBFO.Minimum = new decimal(new int[4] { 32767, 0, 0, -2147483648 });
			this.numFMBFO.Name = "numFMBFO";
			this.numFMBFO.Size = new System.Drawing.Size(100, 23);
			this.numFMBFO.TabIndex = 569;
			this.numFMBFO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numFMBFO.VisibleChanged += new System.EventHandler(numFMBFO_VisibleChanged);
			this.numFMBFO.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numFMBFO_KeyPress);
			this.cboxFMATT.BackColor = System.Drawing.Color.White;
			this.cboxFMATT.DropDownHeight = 100;
			this.cboxFMATT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFMATT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxFMATT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFMATT.FormattingEnabled = true;
			this.cboxFMATT.IntegralHeight = false;
			this.cboxFMATT.Items.AddRange(new object[39]
			{
				"AGC", "0", "-1", "-2", "-3", "-4", "-5", "-6", "-7", "-8",
				"-9", "-10", "-11", "-12", "-13", "-14", "-15", "-16", "-17", "-18",
				"-19", "-20", "-21", "-22", "-23", "-24", "-25", "-26", "-27", "-28",
				"-29", "-30", "-31", "-32", "-33", "-34", "-35", "-36", "-37"
			});
			this.cboxFMATT.Location = new System.Drawing.Point(651, 50);
			this.cboxFMATT.Name = "cboxFMATT";
			this.cboxFMATT.Size = new System.Drawing.Size(100, 25);
			this.cboxFMATT.TabIndex = 568;
			this.cboxFMATT.VisibleChanged += new System.EventHandler(cboxFMATT_VisibleChanged);
			this.cboxFMATT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxFMATT_KeyPress);
			this.cboxFMBW.BackColor = System.Drawing.Color.White;
			this.cboxFMBW.DropDownHeight = 100;
			this.cboxFMBW.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFMBW.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxFMBW.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFMBW.FormattingEnabled = true;
			this.cboxFMBW.IntegralHeight = false;
			this.cboxFMBW.Items.AddRange(new object[6] { "0.5 K", "1.0 K", "1.2 K", "2.2 K", "3.0 K", "4.0 K" });
			this.cboxFMBW.Location = new System.Drawing.Point(551, 50);
			this.cboxFMBW.Name = "cboxFMBW";
			this.cboxFMBW.Size = new System.Drawing.Size(100, 25);
			this.cboxFMBW.TabIndex = 567;
			this.cboxFMBW.VisibleChanged += new System.EventHandler(cboxFMBW_VisibleChanged);
			this.cboxFMBW.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxFMBW_KeyPress);
			this.cboxFMStep.BackColor = System.Drawing.Color.White;
			this.cboxFMStep.DropDownHeight = 100;
			this.cboxFMStep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFMStep.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxFMStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFMStep.FormattingEnabled = true;
			this.cboxFMStep.IntegralHeight = false;
			this.cboxFMStep.Items.AddRange(new object[8] { "1K", "5K", "10", "50K", "100K", "500K", "1M", "9K" });
			this.cboxFMStep.Location = new System.Drawing.Point(451, 50);
			this.cboxFMStep.Name = "cboxFMStep";
			this.cboxFMStep.Size = new System.Drawing.Size(100, 25);
			this.cboxFMStep.TabIndex = 566;
			this.cboxFMStep.VisibleChanged += new System.EventHandler(cboxFMStep_VisibleChanged);
			this.cboxFMStep.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxFMStep_KeyPress);
			this.cboxFMDemod.BackColor = System.Drawing.Color.White;
			this.cboxFMDemod.DropDownHeight = 100;
			this.cboxFMDemod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxFMDemod.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cboxFMDemod.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFMDemod.FormattingEnabled = true;
			this.cboxFMDemod.IntegralHeight = false;
			this.cboxFMDemod.Items.AddRange(new object[4] { "AM", "LSB", "USB", "CW" });
			this.cboxFMDemod.Location = new System.Drawing.Point(251, 50);
			this.cboxFMDemod.Name = "cboxFMDemod";
			this.cboxFMDemod.Size = new System.Drawing.Size(100, 25);
			this.cboxFMDemod.TabIndex = 565;
			this.cboxFMDemod.VisibleChanged += new System.EventHandler(cboxFMDemod_VisibleChanged);
			this.cboxFMDemod.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxFMDemod_KeyPress);
			this.cboxFMRange.BackColor = System.Drawing.Color.White;
			this.cboxFMRange.DropDownHeight = 100;
			this.cboxFMRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxFMRange.FormattingEnabled = true;
			this.cboxFMRange.IntegralHeight = false;
			this.cboxFMRange.Items.AddRange(new object[4] { "64-108 MHz", "2.3-26.1 MHz", "520-1710 KHz", "153-279 KHz" });
			this.cboxFMRange.Location = new System.Drawing.Point(91, 50);
			this.cboxFMRange.Name = "cboxFMRange";
			this.cboxFMRange.Size = new System.Drawing.Size(160, 25);
			this.cboxFMRange.TabIndex = 564;
			this.cboxFMRange.VisibleChanged += new System.EventHandler(cboxFMRange_VisibleChanged);
			this.cboxFMRange.KeyPress += new System.Windows.Forms.KeyPressEventHandler(cboxFMRange_KeyPress);
			this.numLWFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numLWFreq.Location = new System.Drawing.Point(353, 123);
			this.numLWFreq.Maximum = new decimal(new int[4] { 279, 0, 0, 0 });
			this.numLWFreq.Minimum = new decimal(new int[4] { 153, 0, 0, 0 });
			this.numLWFreq.Name = "numLWFreq";
			this.numLWFreq.Size = new System.Drawing.Size(100, 23);
			this.numLWFreq.TabIndex = 563;
			this.numLWFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numLWFreq.Value = new decimal(new int[4] { 153, 0, 0, 0 });
			this.numLWFreq.VisibleChanged += new System.EventHandler(numLWFreq_VisibleChanged);
			this.numLWFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numLWFreq_KeyPress);
			this.numMWFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numMWFreq.Location = new System.Drawing.Point(351, 94);
			this.numMWFreq.Maximum = new decimal(new int[4] { 1710, 0, 0, 0 });
			this.numMWFreq.Minimum = new decimal(new int[4] { 520, 0, 0, 0 });
			this.numMWFreq.Name = "numMWFreq";
			this.numMWFreq.Size = new System.Drawing.Size(100, 23);
			this.numMWFreq.TabIndex = 562;
			this.numMWFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numMWFreq.Value = new decimal(new int[4] { 520, 0, 0, 0 });
			this.numMWFreq.VisibleChanged += new System.EventHandler(numMWFreq_VisibleChanged);
			this.numMWFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numMWFreq_KeyPress);
			this.numSWFreq.DecimalPlaces = 3;
			this.numSWFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numSWFreq.Increment = new decimal(new int[4] { 1, 0, 0, 196608 });
			this.numSWFreq.Location = new System.Drawing.Point(353, 152);
			this.numSWFreq.Maximum = new decimal(new int[4] { 2610, 0, 0, 131072 });
			this.numSWFreq.Minimum = new decimal(new int[4] { 230, 0, 0, 131072 });
			this.numSWFreq.Name = "numSWFreq";
			this.numSWFreq.Size = new System.Drawing.Size(100, 23);
			this.numSWFreq.TabIndex = 561;
			this.numSWFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numSWFreq.Value = new decimal(new int[4] { 2185, 0, 0, 131072 });
			this.numSWFreq.VisibleChanged += new System.EventHandler(numSWFreq_VisibleChanged);
			this.numSWFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numSWFreq_KeyPress);
			this.numFMFreq.DecimalPlaces = 2;
			this.numFMFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numFMFreq.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
			this.numFMFreq.Location = new System.Drawing.Point(351, 65);
			this.numFMFreq.Maximum = new decimal(new int[4] { 108, 0, 0, 0 });
			this.numFMFreq.Minimum = new decimal(new int[4] { 64, 0, 0, 0 });
			this.numFMFreq.Name = "numFMFreq";
			this.numFMFreq.Size = new System.Drawing.Size(100, 23);
			this.numFMFreq.TabIndex = 560;
			this.numFMFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numFMFreq.Value = new decimal(new int[4] { 108, 0, 0, 0 });
			this.numFMFreq.VisibleChanged += new System.EventHandler(numFMFreq_VisibleChanged);
			this.numFMFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numFMFreq_KeyPress);
			this.PIC_FMCH_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_FMCH_EN.Image");
			this.PIC_FMCH_EN.Location = new System.Drawing.Point(10, 25);
			this.PIC_FMCH_EN.Name = "PIC_FMCH_EN";
			this.PIC_FMCH_EN.Size = new System.Drawing.Size(1000, 25);
			this.PIC_FMCH_EN.TabIndex = 572;
			this.PIC_FMCH_EN.TabStop = false;
			this.PIC_FMCH_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_FMCH_CN.Image");
			this.PIC_FMCH_CN.Location = new System.Drawing.Point(10, 25);
			this.PIC_FMCH_CN.Name = "PIC_FMCH_CN";
			this.PIC_FMCH_CN.Size = new System.Drawing.Size(1000, 25);
			this.PIC_FMCH_CN.TabIndex = 94;
			this.PIC_FMCH_CN.TabStop = false;
			this.PIC_FMCH_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_FMCH_CNT.Image");
			this.PIC_FMCH_CNT.Location = new System.Drawing.Point(10, 25);
			this.PIC_FMCH_CNT.Name = "PIC_FMCH_CNT";
			this.PIC_FMCH_CNT.Size = new System.Drawing.Size(1000, 25);
			this.PIC_FMCH_CNT.TabIndex = 571;
			this.PIC_FMCH_CNT.TabStop = false;
			this.listFM.Alignment = System.Windows.Forms.ListViewAlignment.Left;
			this.listFM.BackColor = System.Drawing.SystemColors.Window;
			this.listFM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.listFM.Columns.AddRange(new System.Windows.Forms.ColumnHeader[10] { this.columnHeader17, this.columnHeader19, this.columnHeader20, this.columnHeader21, this.columnHeader22, this.columnHeader23, this.columnHeader24, this.columnHeader25, this.columnHeader26, this.columnHeader27 });
			this.listFM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.listFM.FullRowSelect = true;
			this.listFM.GridLines = true;
			this.listFM.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.listFM.HideSelection = false;
			this.listFM.LabelWrap = false;
			this.listFM.Location = new System.Drawing.Point(10, 25);
			this.listFM.MultiSelect = false;
			this.listFM.Name = "listFM";
			this.listFM.Size = new System.Drawing.Size(1019, 371);
			this.listFM.SmallImageList = this.imgList;
			this.listFM.TabIndex = 46;
			this.listFM.UseCompatibleStateImageBehavior = false;
			this.listFM.View = System.Windows.Forms.View.Details;
			this.listFM.SelectedIndexChanged += new System.EventHandler(listFM_SelectedIndexChanged);
			this.listFM.MouseCaptureChanged += new System.EventHandler(listFM_MouseCaptureChanged);
			this.listFM.MouseDown += new System.Windows.Forms.MouseEventHandler(listFM_MouseDown);
			this.listFM.MouseUp += new System.Windows.Forms.MouseEventHandler(listFM_MouseUp);
			this.columnHeader17.Text = "";
			this.columnHeader17.Width = 0;
			this.columnHeader19.Text = "";
			this.columnHeader19.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader19.Width = 80;
			this.columnHeader20.Text = "";
			this.columnHeader20.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader20.Width = 160;
			this.columnHeader21.Text = "";
			this.columnHeader21.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader21.Width = 100;
			this.columnHeader22.Text = "";
			this.columnHeader22.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader22.Width = 100;
			this.columnHeader23.Text = "";
			this.columnHeader23.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader23.Width = 100;
			this.columnHeader24.Text = "";
			this.columnHeader24.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader24.Width = 100;
			this.columnHeader25.Text = "";
			this.columnHeader25.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader25.Width = 100;
			this.columnHeader26.Text = "";
			this.columnHeader26.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader26.Width = 100;
			this.columnHeader27.Text = "";
			this.columnHeader27.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader27.Width = 160;
			this.tabPage10.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage10.Controls.Add(this.GrpDTMFCode);
			this.tabPage10.Controls.Add(this.GrpDTMFSet);
			this.tabPage10.Location = new System.Drawing.Point(4, 24);
			this.tabPage10.Name = "tabPage10";
			this.tabPage10.Size = new System.Drawing.Size(1102, 532);
			this.tabPage10.TabIndex = 17;
			this.tabPage10.Text = "DTMF设置";
			this.GrpDTMFCode.Controls.Add(this.txtDTMFCode);
			this.GrpDTMFCode.Controls.Add(this.labDTMF);
			this.GrpDTMFCode.Controls.Add(this.PIC_DTMFCODE_CN);
			this.GrpDTMFCode.Controls.Add(this.PIC_DTMFCODE_CNT);
			this.GrpDTMFCode.Controls.Add(this.PIC_DTMFCODE_EN);
			this.GrpDTMFCode.Controls.Add(this.listDTMF);
			this.GrpDTMFCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpDTMFCode.Location = new System.Drawing.Point(360, 20);
			this.GrpDTMFCode.Name = "GrpDTMFCode";
			this.GrpDTMFCode.Size = new System.Drawing.Size(660, 495);
			this.GrpDTMFCode.TabIndex = 543;
			this.GrpDTMFCode.TabStop = false;
			this.GrpDTMFCode.Text = "编码";
			this.txtDTMFCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDTMFCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.txtDTMFCode.Location = new System.Drawing.Point(286, 48);
			this.txtDTMFCode.MaxLength = 14;
			this.txtDTMFCode.Multiline = true;
			this.txtDTMFCode.Name = "txtDTMFCode";
			this.txtDTMFCode.Size = new System.Drawing.Size(339, 24);
			this.txtDTMFCode.TabIndex = 394;
			this.txtDTMFCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDTMFCode.Visible = false;
			this.txtDTMFCode.TextChanged += new System.EventHandler(txtDTMFCode_TextChanged);
			this.txtDTMFCode.VisibleChanged += new System.EventHandler(txtDTMFCode_VisibleChanged);
			this.txtDTMFCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtDTMFCode_KeyPress);
			this.labDTMF.AutoSize = true;
			this.labDTMF.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.labDTMF.ForeColor = System.Drawing.Color.Black;
			this.labDTMF.Location = new System.Drawing.Point(30, 435);
			this.labDTMF.Name = "labDTMF";
			this.labDTMF.Size = new System.Drawing.Size(178, 17);
			this.labDTMF.TabIndex = 390;
			this.labDTMF.Text = "請輸入：0-9,A,B,C,D,*,#";
			this.PIC_DTMFCODE_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_DTMFCODE_CN.Image");
			this.PIC_DTMFCODE_CN.Location = new System.Drawing.Point(25, 25);
			this.PIC_DTMFCODE_CN.Name = "PIC_DTMFCODE_CN";
			this.PIC_DTMFCODE_CN.Size = new System.Drawing.Size(600, 25);
			this.PIC_DTMFCODE_CN.TabIndex = 391;
			this.PIC_DTMFCODE_CN.TabStop = false;
			this.PIC_DTMFCODE_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_DTMFCODE_CNT.Image");
			this.PIC_DTMFCODE_CNT.Location = new System.Drawing.Point(25, 25);
			this.PIC_DTMFCODE_CNT.Name = "PIC_DTMFCODE_CNT";
			this.PIC_DTMFCODE_CNT.Size = new System.Drawing.Size(600, 25);
			this.PIC_DTMFCODE_CNT.TabIndex = 393;
			this.PIC_DTMFCODE_CNT.TabStop = false;
			this.PIC_DTMFCODE_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_DTMFCODE_EN.Image");
			this.PIC_DTMFCODE_EN.Location = new System.Drawing.Point(25, 25);
			this.PIC_DTMFCODE_EN.Name = "PIC_DTMFCODE_EN";
			this.PIC_DTMFCODE_EN.Size = new System.Drawing.Size(600, 25);
			this.PIC_DTMFCODE_EN.TabIndex = 392;
			this.PIC_DTMFCODE_EN.TabStop = false;
			this.listDTMF.Alignment = System.Windows.Forms.ListViewAlignment.Left;
			this.listDTMF.BackColor = System.Drawing.SystemColors.Window;
			this.listDTMF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.listDTMF.Columns.AddRange(new System.Windows.Forms.ColumnHeader[4] { this.columnHeader49, this.columnHeader50, this.columnHeader51, this.columnHeader52 });
			this.listDTMF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.listDTMF.FullRowSelect = true;
			this.listDTMF.GridLines = true;
			this.listDTMF.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.listDTMF.HideSelection = false;
			this.listDTMF.LabelWrap = false;
			this.listDTMF.Location = new System.Drawing.Point(25, 25);
			this.listDTMF.MultiSelect = false;
			this.listDTMF.Name = "listDTMF";
			this.listDTMF.Size = new System.Drawing.Size(616, 393);
			this.listDTMF.SmallImageList = this.imgList;
			this.listDTMF.TabIndex = 47;
			this.listDTMF.UseCompatibleStateImageBehavior = false;
			this.listDTMF.View = System.Windows.Forms.View.Details;
			this.listDTMF.SelectedIndexChanged += new System.EventHandler(listDTMF_SelectedIndexChanged);
			this.listDTMF.MouseCaptureChanged += new System.EventHandler(listDTMF_MouseCaptureChanged);
			this.listDTMF.MouseDown += new System.Windows.Forms.MouseEventHandler(listDTMF_MouseDown);
			this.listDTMF.MouseUp += new System.Windows.Forms.MouseEventHandler(listDTMF_MouseUp);
			this.columnHeader49.Text = "";
			this.columnHeader49.Width = 0;
			this.columnHeader50.Text = "";
			this.columnHeader50.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader51.Text = "";
			this.columnHeader51.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader51.Width = 200;
			this.columnHeader52.Text = "";
			this.columnHeader52.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader52.Width = 338;
			this.GrpDTMFSet.Controls.Add(this.cboxCalTime);
			this.GrpDTMFSet.Controls.Add(this.label48);
			this.GrpDTMFSet.Controls.Add(this.cboxRemote);
			this.GrpDTMFSet.Controls.Add(this.label47);
			this.GrpDTMFSet.Controls.Add(this.cboxSendDuration);
			this.GrpDTMFSet.Controls.Add(this.label88);
			this.GrpDTMFSet.Controls.Add(this.numDecodeTH);
			this.GrpDTMFSet.Controls.Add(this.numDTMFGain);
			this.GrpDTMFSet.Controls.Add(this.label89);
			this.GrpDTMFSet.Controls.Add(this.label90);
			this.GrpDTMFSet.Controls.Add(this.cboxDTMFDis);
			this.GrpDTMFSet.Controls.Add(this.label91);
			this.GrpDTMFSet.Controls.Add(this.cboxSendInterval);
			this.GrpDTMFSet.Controls.Add(this.cboxSendDelay);
			this.GrpDTMFSet.Controls.Add(this.cboxSendSelect);
			this.GrpDTMFSet.Controls.Add(this.label92);
			this.GrpDTMFSet.Controls.Add(this.cboxSendMode);
			this.GrpDTMFSet.Controls.Add(this.label93);
			this.GrpDTMFSet.Controls.Add(this.label94);
			this.GrpDTMFSet.Controls.Add(this.label95);
			this.GrpDTMFSet.Controls.Add(this.PIC_DTMFSET_CN);
			this.GrpDTMFSet.Controls.Add(this.PIC_DTMFSET_EN);
			this.GrpDTMFSet.Controls.Add(this.PIC_DTMFSET_CNT);
			this.GrpDTMFSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpDTMFSet.Location = new System.Drawing.Point(20, 20);
			this.GrpDTMFSet.Name = "GrpDTMFSet";
			this.GrpDTMFSet.Size = new System.Drawing.Size(330, 495);
			this.GrpDTMFSet.TabIndex = 542;
			this.GrpDTMFSet.TabStop = false;
			this.GrpDTMFSet.Text = "DTMF设置";
			this.cboxCalTime.BackColor = System.Drawing.Color.White;
			this.cboxCalTime.DropDownHeight = 100;
			this.cboxCalTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxCalTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxCalTime.FormattingEnabled = true;
			this.cboxCalTime.IntegralHeight = false;
			this.cboxCalTime.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxCalTime.Location = new System.Drawing.Point(170, 310);
			this.cboxCalTime.Name = "cboxCalTime";
			this.cboxCalTime.Size = new System.Drawing.Size(110, 25);
			this.cboxCalTime.TabIndex = 397;
			this.label48.AutoSize = true;
			this.label48.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label48.Location = new System.Drawing.Point(43, 314);
			this.label48.Name = "label48";
			this.label48.Size = new System.Drawing.Size(124, 17);
			this.label48.TabIndex = 396;
			this.label48.Text = "Remote Cal Time :";
			this.label48.Visible = false;
			this.cboxRemote.BackColor = System.Drawing.Color.White;
			this.cboxRemote.DropDownHeight = 100;
			this.cboxRemote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxRemote.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxRemote.FormattingEnabled = true;
			this.cboxRemote.IntegralHeight = false;
			this.cboxRemote.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxRemote.Location = new System.Drawing.Point(170, 270);
			this.cboxRemote.Name = "cboxRemote";
			this.cboxRemote.Size = new System.Drawing.Size(110, 25);
			this.cboxRemote.TabIndex = 395;
			this.label47.AutoSize = true;
			this.label47.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label47.Location = new System.Drawing.Point(53, 274);
			this.label47.Name = "label47";
			this.label47.Size = new System.Drawing.Size(114, 17);
			this.label47.TabIndex = 394;
			this.label47.Text = "Remote Control :";
			this.label47.Visible = false;
			this.cboxSendDuration.BackColor = System.Drawing.Color.White;
			this.cboxSendDuration.DropDownHeight = 100;
			this.cboxSendDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxSendDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxSendDuration.FormattingEnabled = true;
			this.cboxSendDuration.IntegralHeight = false;
			this.cboxSendDuration.Items.AddRange(new object[18]
			{
				"30ms", "40ms", "50ms", "60ms", "70ms", "80ms", "90ms", "100ms", "110ms", "120ms",
				"130ms", "140ms", "150ms", "160ms", "170ms", "180ms", "190ms", "200ms"
			});
			this.cboxSendDuration.Location = new System.Drawing.Point(170, 70);
			this.cboxSendDuration.Name = "cboxSendDuration";
			this.cboxSendDuration.Size = new System.Drawing.Size(110, 25);
			this.cboxSendDuration.TabIndex = 393;
			this.label88.AutoSize = true;
			this.label88.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label88.Location = new System.Drawing.Point(60, 74);
			this.label88.Name = "label88";
			this.label88.Size = new System.Drawing.Size(107, 17);
			this.label88.TabIndex = 392;
			this.label88.Text = "Send Duration :";
			this.label88.Visible = false;
			this.numDecodeTH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numDecodeTH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f);
			this.numDecodeTH.Location = new System.Drawing.Point(170, 392);
			this.numDecodeTH.Maximum = new decimal(new int[4] { 63, 0, 0, 0 });
			this.numDecodeTH.Name = "numDecodeTH";
			this.numDecodeTH.Size = new System.Drawing.Size(110, 23);
			this.numDecodeTH.TabIndex = 391;
			this.numDecodeTH.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numDTMFGain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numDTMFGain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f);
			this.numDTMFGain.Location = new System.Drawing.Point(170, 352);
			this.numDTMFGain.Maximum = new decimal(new int[4] { 127, 0, 0, 0 });
			this.numDTMFGain.Name = "numDTMFGain";
			this.numDTMFGain.Size = new System.Drawing.Size(110, 23);
			this.numDTMFGain.TabIndex = 390;
			this.numDTMFGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label89.AutoSize = true;
			this.label89.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label89.Location = new System.Drawing.Point(79, 395);
			this.label89.Name = "label89";
			this.label89.Size = new System.Drawing.Size(88, 17);
			this.label89.TabIndex = 389;
			this.label89.Text = "Decode TH :";
			this.label89.Visible = false;
			this.label90.AutoSize = true;
			this.label90.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label90.Location = new System.Drawing.Point(69, 355);
			this.label90.Name = "label90";
			this.label90.Size = new System.Drawing.Size(98, 17);
			this.label90.TabIndex = 388;
			this.label90.Text = "Encode Gain :";
			this.label90.Visible = false;
			this.cboxDTMFDis.BackColor = System.Drawing.Color.White;
			this.cboxDTMFDis.DropDownHeight = 100;
			this.cboxDTMFDis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxDTMFDis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxDTMFDis.FormattingEnabled = true;
			this.cboxDTMFDis.IntegralHeight = false;
			this.cboxDTMFDis.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxDTMFDis.Location = new System.Drawing.Point(170, 230);
			this.cboxDTMFDis.Name = "cboxDTMFDis";
			this.cboxDTMFDis.Size = new System.Drawing.Size(110, 25);
			this.cboxDTMFDis.TabIndex = 387;
			this.label91.AutoSize = true;
			this.label91.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label91.Location = new System.Drawing.Point(69, 233);
			this.label91.Name = "label91";
			this.label91.Size = new System.Drawing.Size(98, 17);
			this.label91.TabIndex = 386;
			this.label91.Text = "Recv Display :";
			this.label91.Visible = false;
			this.cboxSendInterval.BackColor = System.Drawing.Color.White;
			this.cboxSendInterval.DropDownHeight = 100;
			this.cboxSendInterval.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxSendInterval.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxSendInterval.FormattingEnabled = true;
			this.cboxSendInterval.IntegralHeight = false;
			this.cboxSendInterval.Items.AddRange(new object[18]
			{
				"30ms", "40ms", "50ms", "60ms", "70ms", "80ms", "90ms", "100ms", "110ms", "120ms",
				"130ms", "140ms", "150ms", "160ms", "170ms", "180ms", "190ms", "200ms"
			});
			this.cboxSendInterval.Location = new System.Drawing.Point(170, 110);
			this.cboxSendInterval.Name = "cboxSendInterval";
			this.cboxSendInterval.Size = new System.Drawing.Size(110, 25);
			this.cboxSendInterval.TabIndex = 385;
			this.cboxSendDelay.BackColor = System.Drawing.Color.White;
			this.cboxSendDelay.DropDownHeight = 100;
			this.cboxSendDelay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxSendDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxSendDelay.FormattingEnabled = true;
			this.cboxSendDelay.IntegralHeight = false;
			this.cboxSendDelay.Items.AddRange(new object[21]
			{
				"0", "100ms", "200ms", "300ms", "400ms", "500ms", "600ms", "700ms", "800ms", "900ms",
				"1000ms", "1100ms", "1200ms", "1300ms", "1400ms", "1500ms", "1600ms", "1700ms", "1800ms", "1900ms",
				"2000ms"
			});
			this.cboxSendDelay.Location = new System.Drawing.Point(170, 30);
			this.cboxSendDelay.Name = "cboxSendDelay";
			this.cboxSendDelay.Size = new System.Drawing.Size(110, 25);
			this.cboxSendDelay.TabIndex = 384;
			this.cboxSendSelect.BackColor = System.Drawing.Color.White;
			this.cboxSendSelect.DropDownHeight = 100;
			this.cboxSendSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxSendSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxSendSelect.FormattingEnabled = true;
			this.cboxSendSelect.IntegralHeight = false;
			this.cboxSendSelect.Items.AddRange(new object[16]
			{
				"DTMF-01", "DTMF-02", "DTMF-03", "DTMF-04", "DTMF-05", "DTMF-06", "DTMF-07", "DTMF-08", "DTMF-09", "DTMF-10",
				"DTMF-11", "DTMF-12", "DTMF-13", "DTMF-14", "DTMF-15", "DTMF-16"
			});
			this.cboxSendSelect.Location = new System.Drawing.Point(170, 190);
			this.cboxSendSelect.Name = "cboxSendSelect";
			this.cboxSendSelect.Size = new System.Drawing.Size(110, 25);
			this.cboxSendSelect.TabIndex = 383;
			this.label92.AutoSize = true;
			this.label92.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label92.Location = new System.Drawing.Point(75, 194);
			this.label92.Name = "label92";
			this.label92.Size = new System.Drawing.Size(92, 17);
			this.label92.TabIndex = 382;
			this.label92.Text = "Send Select :";
			this.label92.Visible = false;
			this.cboxSendMode.BackColor = System.Drawing.Color.White;
			this.cboxSendMode.DropDownHeight = 100;
			this.cboxSendMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxSendMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxSendMode.FormattingEnabled = true;
			this.cboxSendMode.IntegralHeight = false;
			this.cboxSendMode.Items.AddRange(new object[4] { "关闭", "发射开始", "发射结束", "开始及结束" });
			this.cboxSendMode.Location = new System.Drawing.Point(170, 150);
			this.cboxSendMode.Name = "cboxSendMode";
			this.cboxSendMode.Size = new System.Drawing.Size(110, 25);
			this.cboxSendMode.TabIndex = 381;
			this.label93.AutoSize = true;
			this.label93.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label93.Location = new System.Drawing.Point(79, 154);
			this.label93.Name = "label93";
			this.label93.Size = new System.Drawing.Size(88, 17);
			this.label93.TabIndex = 380;
			this.label93.Text = "Send Mode :";
			this.label93.Visible = false;
			this.label94.AutoSize = true;
			this.label94.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label94.Location = new System.Drawing.Point(72, 114);
			this.label94.Name = "label94";
			this.label94.Size = new System.Drawing.Size(95, 17);
			this.label94.TabIndex = 379;
			this.label94.Text = "Send Inerval :";
			this.label94.Visible = false;
			this.label95.AutoSize = true;
			this.label95.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label95.Location = new System.Drawing.Point(78, 34);
			this.label95.Name = "label95";
			this.label95.Size = new System.Drawing.Size(89, 17);
			this.label95.TabIndex = 378;
			this.label95.Text = "Send Delay :";
			this.label95.Visible = false;
			this.PIC_DTMFSET_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_DTMFSET_CN.Image");
			this.PIC_DTMFSET_CN.Location = new System.Drawing.Point(4, 19);
			this.PIC_DTMFSET_CN.Name = "PIC_DTMFSET_CN";
			this.PIC_DTMFSET_CN.Size = new System.Drawing.Size(320, 470);
			this.PIC_DTMFSET_CN.TabIndex = 437;
			this.PIC_DTMFSET_CN.TabStop = false;
			this.PIC_DTMFSET_CN.Visible = false;
			this.PIC_DTMFSET_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_DTMFSET_EN.Image");
			this.PIC_DTMFSET_EN.Location = new System.Drawing.Point(4, 19);
			this.PIC_DTMFSET_EN.Name = "PIC_DTMFSET_EN";
			this.PIC_DTMFSET_EN.Size = new System.Drawing.Size(320, 470);
			this.PIC_DTMFSET_EN.TabIndex = 439;
			this.PIC_DTMFSET_EN.TabStop = false;
			this.PIC_DTMFSET_EN.Visible = false;
			this.PIC_DTMFSET_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_DTMFSET_CNT.Image");
			this.PIC_DTMFSET_CNT.Location = new System.Drawing.Point(4, 19);
			this.PIC_DTMFSET_CNT.Name = "PIC_DTMFSET_CNT";
			this.PIC_DTMFSET_CNT.Size = new System.Drawing.Size(320, 470);
			this.PIC_DTMFSET_CNT.TabIndex = 438;
			this.PIC_DTMFSET_CNT.TabStop = false;
			this.PIC_DTMFSET_CNT.Visible = false;
			this.tabPage11.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage11.Controls.Add(this.GrpAWU);
			this.tabPage11.Controls.Add(this.btnCalTime);
			this.tabPage11.Controls.Add(this.GrpAlarm4);
			this.tabPage11.Controls.Add(this.GrpAlarm3);
			this.tabPage11.Controls.Add(this.GrpAlarm2);
			this.tabPage11.Controls.Add(this.GrpAlarm1);
			this.tabPage11.Controls.Add(this.GrpAPO);
			this.tabPage11.Location = new System.Drawing.Point(4, 24);
			this.tabPage11.Name = "tabPage11";
			this.tabPage11.Size = new System.Drawing.Size(1102, 532);
			this.tabPage11.TabIndex = 22;
			this.tabPage11.Text = "时间管理";
			this.GrpAWU.Controls.Add(this.chboxAPW);
			this.GrpAWU.Controls.Add(this.label49);
			this.GrpAWU.Controls.Add(this.label50);
			this.GrpAWU.Controls.Add(this.numWSecond);
			this.GrpAWU.Controls.Add(this.label80);
			this.GrpAWU.Controls.Add(this.numWHour);
			this.GrpAWU.Controls.Add(this.label84);
			this.GrpAWU.Controls.Add(this.numWMinute);
			this.GrpAWU.Controls.Add(this.PIC_AWU_CN);
			this.GrpAWU.Controls.Add(this.PIC_AWU_CNT);
			this.GrpAWU.Controls.Add(this.PIC_AWU_EN);
			this.GrpAWU.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpAWU.Location = new System.Drawing.Point(20, 95);
			this.GrpAWU.Name = "GrpAWU";
			this.GrpAWU.Size = new System.Drawing.Size(480, 70);
			this.GrpAWU.TabIndex = 517;
			this.GrpAWU.TabStop = false;
			this.GrpAWU.Text = "自动唤醒";
			this.chboxAPW.AutoSize = true;
			this.chboxAPW.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxAPW.Location = new System.Drawing.Point(61, 31);
			this.chboxAPW.Name = "chboxAPW";
			this.chboxAPW.Size = new System.Drawing.Size(15, 14);
			this.chboxAPW.TabIndex = 513;
			this.chboxAPW.UseVisualStyleBackColor = true;
			this.label49.AutoSize = true;
			this.label49.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label49.Location = new System.Drawing.Point(77, 27);
			this.label49.Name = "label49";
			this.label49.Size = new System.Drawing.Size(65, 20);
			this.label49.TabIndex = 512;
			this.label49.Text = "自动唤醒";
			this.label49.Visible = false;
			this.label50.AutoSize = true;
			this.label50.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label50.Location = new System.Drawing.Point(443, 28);
			this.label50.Name = "label50";
			this.label50.Size = new System.Drawing.Size(17, 17);
			this.label50.TabIndex = 510;
			this.label50.Text = "S";
			this.label50.Visible = false;
			this.numWSecond.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numWSecond.Location = new System.Drawing.Point(380, 25);
			this.numWSecond.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numWSecond.Name = "numWSecond";
			this.numWSecond.Size = new System.Drawing.Size(60, 23);
			this.numWSecond.TabIndex = 507;
			this.numWSecond.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label80.AutoSize = true;
			this.label80.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label80.Location = new System.Drawing.Point(343, 28);
			this.label80.Name = "label80";
			this.label80.Size = new System.Drawing.Size(19, 17);
			this.label80.TabIndex = 509;
			this.label80.Text = "M";
			this.label80.Visible = false;
			this.numWHour.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numWHour.Location = new System.Drawing.Point(160, 25);
			this.numWHour.Maximum = new decimal(new int[4] { 65535, 0, 0, 0 });
			this.numWHour.Name = "numWHour";
			this.numWHour.Size = new System.Drawing.Size(80, 23);
			this.numWHour.TabIndex = 505;
			this.numWHour.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numWHour.Value = new decimal(new int[4] { 12, 0, 0, 0 });
			this.label84.AutoSize = true;
			this.label84.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label84.Location = new System.Drawing.Point(243, 28);
			this.label84.Name = "label84";
			this.label84.Size = new System.Drawing.Size(18, 17);
			this.label84.TabIndex = 508;
			this.label84.Text = "H";
			this.label84.Visible = false;
			this.numWMinute.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numWMinute.Location = new System.Drawing.Point(280, 25);
			this.numWMinute.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numWMinute.Name = "numWMinute";
			this.numWMinute.Size = new System.Drawing.Size(60, 23);
			this.numWMinute.TabIndex = 506;
			this.numWMinute.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PIC_AWU_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_AWU_CN.Image");
			this.PIC_AWU_CN.Location = new System.Drawing.Point(5, 18);
			this.PIC_AWU_CN.Name = "PIC_AWU_CN";
			this.PIC_AWU_CN.Size = new System.Drawing.Size(470, 50);
			this.PIC_AWU_CN.TabIndex = 516;
			this.PIC_AWU_CN.TabStop = false;
			this.PIC_AWU_CN.Visible = false;
			this.PIC_AWU_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_AWU_CNT.Image");
			this.PIC_AWU_CNT.Location = new System.Drawing.Point(4, 18);
			this.PIC_AWU_CNT.Name = "PIC_AWU_CNT";
			this.PIC_AWU_CNT.Size = new System.Drawing.Size(470, 50);
			this.PIC_AWU_CNT.TabIndex = 514;
			this.PIC_AWU_CNT.TabStop = false;
			this.PIC_AWU_CNT.Visible = false;
			this.PIC_AWU_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_AWU_EN.Image");
			this.PIC_AWU_EN.Location = new System.Drawing.Point(6, 18);
			this.PIC_AWU_EN.Name = "PIC_AWU_EN";
			this.PIC_AWU_EN.Size = new System.Drawing.Size(470, 50);
			this.PIC_AWU_EN.TabIndex = 515;
			this.PIC_AWU_EN.TabStop = false;
			this.PIC_AWU_EN.Visible = false;
			this.btnCalTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.btnCalTime.Location = new System.Drawing.Point(24, 195);
			this.btnCalTime.Name = "btnCalTime";
			this.btnCalTime.Size = new System.Drawing.Size(197, 42);
			this.btnCalTime.TabIndex = 516;
			this.btnCalTime.Text = "校准对讲机时间";
			this.btnCalTime.UseVisualStyleBackColor = true;
			this.btnCalTime.Click += new System.EventHandler(btnCalTime_Click);
			this.GrpAlarm4.Controls.Add(this.label43);
			this.GrpAlarm4.Controls.Add(this.cboxClock4);
			this.GrpAlarm4.Controls.Add(this.label44);
			this.GrpAlarm4.Controls.Add(this.numHour4);
			this.GrpAlarm4.Controls.Add(this.label45);
			this.GrpAlarm4.Controls.Add(this.numMin4);
			this.GrpAlarm4.Controls.Add(this.PIC_CLOCK_4_CN);
			this.GrpAlarm4.Controls.Add(this.PIC_CLOCK_4_CNT);
			this.GrpAlarm4.Controls.Add(this.PIC_CLOCK_4_EN);
			this.GrpAlarm4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpAlarm4.Location = new System.Drawing.Point(545, 245);
			this.GrpAlarm4.Name = "GrpAlarm4";
			this.GrpAlarm4.Size = new System.Drawing.Size(480, 70);
			this.GrpAlarm4.TabIndex = 514;
			this.GrpAlarm4.TabStop = false;
			this.GrpAlarm4.Text = "闹钟四";
			this.GrpAlarm4.Visible = false;
			this.label43.AutoSize = true;
			this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label43.Location = new System.Drawing.Point(67, 29);
			this.label43.Name = "label43";
			this.label43.Size = new System.Drawing.Size(90, 17);
			this.label43.TabIndex = 511;
			this.label43.Text = "Alarm Clock :";
			this.label43.Visible = false;
			this.cboxClock4.BackColor = System.Drawing.Color.White;
			this.cboxClock4.DropDownHeight = 100;
			this.cboxClock4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxClock4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxClock4.FormattingEnabled = true;
			this.cboxClock4.IntegralHeight = false;
			this.cboxClock4.Items.AddRange(new object[3] { "关闭", "仅一次", "每天" });
			this.cboxClock4.Location = new System.Drawing.Point(160, 25);
			this.cboxClock4.Name = "cboxClock4";
			this.cboxClock4.Size = new System.Drawing.Size(110, 25);
			this.cboxClock4.TabIndex = 510;
			this.label44.AutoSize = true;
			this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label44.Location = new System.Drawing.Point(443, 28);
			this.label44.Name = "label44";
			this.label44.Size = new System.Drawing.Size(19, 17);
			this.label44.TabIndex = 509;
			this.label44.Text = "M";
			this.label44.Visible = false;
			this.numHour4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numHour4.Location = new System.Drawing.Point(280, 25);
			this.numHour4.Maximum = new decimal(new int[4] { 24, 0, 0, 0 });
			this.numHour4.Name = "numHour4";
			this.numHour4.Size = new System.Drawing.Size(60, 23);
			this.numHour4.TabIndex = 505;
			this.numHour4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label45.AutoSize = true;
			this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label45.Location = new System.Drawing.Point(343, 28);
			this.label45.Name = "label45";
			this.label45.Size = new System.Drawing.Size(18, 17);
			this.label45.TabIndex = 508;
			this.label45.Text = "H";
			this.label45.Visible = false;
			this.numMin4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numMin4.Location = new System.Drawing.Point(380, 25);
			this.numMin4.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numMin4.Name = "numMin4";
			this.numMin4.Size = new System.Drawing.Size(60, 23);
			this.numMin4.TabIndex = 506;
			this.numMin4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PIC_CLOCK_4_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_4_CN.Image");
			this.PIC_CLOCK_4_CN.Location = new System.Drawing.Point(4, 18);
			this.PIC_CLOCK_4_CN.Name = "PIC_CLOCK_4_CN";
			this.PIC_CLOCK_4_CN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_4_CN.TabIndex = 518;
			this.PIC_CLOCK_4_CN.TabStop = false;
			this.PIC_CLOCK_4_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_4_CNT.Image");
			this.PIC_CLOCK_4_CNT.Location = new System.Drawing.Point(3, 18);
			this.PIC_CLOCK_4_CNT.Name = "PIC_CLOCK_4_CNT";
			this.PIC_CLOCK_4_CNT.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_4_CNT.TabIndex = 519;
			this.PIC_CLOCK_4_CNT.TabStop = false;
			this.PIC_CLOCK_4_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_4_EN.Image");
			this.PIC_CLOCK_4_EN.Location = new System.Drawing.Point(4, 19);
			this.PIC_CLOCK_4_EN.Name = "PIC_CLOCK_4_EN";
			this.PIC_CLOCK_4_EN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_4_EN.TabIndex = 520;
			this.PIC_CLOCK_4_EN.TabStop = false;
			this.GrpAlarm3.Controls.Add(this.label40);
			this.GrpAlarm3.Controls.Add(this.cboxClock3);
			this.GrpAlarm3.Controls.Add(this.label41);
			this.GrpAlarm3.Controls.Add(this.numHour3);
			this.GrpAlarm3.Controls.Add(this.label42);
			this.GrpAlarm3.Controls.Add(this.numMin3);
			this.GrpAlarm3.Controls.Add(this.PIC_CLOCK_3_EN);
			this.GrpAlarm3.Controls.Add(this.PIC_CLOCK_3_CNT);
			this.GrpAlarm3.Controls.Add(this.PIC_CLOCK_3_CN);
			this.GrpAlarm3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpAlarm3.Location = new System.Drawing.Point(545, 170);
			this.GrpAlarm3.Name = "GrpAlarm3";
			this.GrpAlarm3.Size = new System.Drawing.Size(480, 70);
			this.GrpAlarm3.TabIndex = 514;
			this.GrpAlarm3.TabStop = false;
			this.GrpAlarm3.Text = "闹钟三";
			this.GrpAlarm3.Visible = false;
			this.label40.AutoSize = true;
			this.label40.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label40.Location = new System.Drawing.Point(67, 29);
			this.label40.Name = "label40";
			this.label40.Size = new System.Drawing.Size(90, 17);
			this.label40.TabIndex = 511;
			this.label40.Text = "Alarm Clock :";
			this.label40.Visible = false;
			this.cboxClock3.BackColor = System.Drawing.Color.White;
			this.cboxClock3.DropDownHeight = 100;
			this.cboxClock3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxClock3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxClock3.FormattingEnabled = true;
			this.cboxClock3.IntegralHeight = false;
			this.cboxClock3.Items.AddRange(new object[3] { "关闭", "仅一次", "每天" });
			this.cboxClock3.Location = new System.Drawing.Point(160, 25);
			this.cboxClock3.Name = "cboxClock3";
			this.cboxClock3.Size = new System.Drawing.Size(110, 25);
			this.cboxClock3.TabIndex = 510;
			this.label41.AutoSize = true;
			this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label41.Location = new System.Drawing.Point(443, 28);
			this.label41.Name = "label41";
			this.label41.Size = new System.Drawing.Size(19, 17);
			this.label41.TabIndex = 509;
			this.label41.Text = "M";
			this.label41.Visible = false;
			this.numHour3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numHour3.Location = new System.Drawing.Point(280, 25);
			this.numHour3.Maximum = new decimal(new int[4] { 24, 0, 0, 0 });
			this.numHour3.Name = "numHour3";
			this.numHour3.Size = new System.Drawing.Size(60, 23);
			this.numHour3.TabIndex = 505;
			this.numHour3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label42.AutoSize = true;
			this.label42.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label42.Location = new System.Drawing.Point(343, 28);
			this.label42.Name = "label42";
			this.label42.Size = new System.Drawing.Size(18, 17);
			this.label42.TabIndex = 508;
			this.label42.Text = "H";
			this.label42.Visible = false;
			this.numMin3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numMin3.Location = new System.Drawing.Point(380, 25);
			this.numMin3.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numMin3.Name = "numMin3";
			this.numMin3.Size = new System.Drawing.Size(60, 23);
			this.numMin3.TabIndex = 506;
			this.numMin3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PIC_CLOCK_3_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_3_EN.Image");
			this.PIC_CLOCK_3_EN.Location = new System.Drawing.Point(4, 19);
			this.PIC_CLOCK_3_EN.Name = "PIC_CLOCK_3_EN";
			this.PIC_CLOCK_3_EN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_3_EN.TabIndex = 519;
			this.PIC_CLOCK_3_EN.TabStop = false;
			this.PIC_CLOCK_3_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_3_CNT.Image");
			this.PIC_CLOCK_3_CNT.Location = new System.Drawing.Point(3, 18);
			this.PIC_CLOCK_3_CNT.Name = "PIC_CLOCK_3_CNT";
			this.PIC_CLOCK_3_CNT.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_3_CNT.TabIndex = 518;
			this.PIC_CLOCK_3_CNT.TabStop = false;
			this.PIC_CLOCK_3_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_3_CN.Image");
			this.PIC_CLOCK_3_CN.Location = new System.Drawing.Point(4, 18);
			this.PIC_CLOCK_3_CN.Name = "PIC_CLOCK_3_CN";
			this.PIC_CLOCK_3_CN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_3_CN.TabIndex = 517;
			this.PIC_CLOCK_3_CN.TabStop = false;
			this.GrpAlarm2.Controls.Add(this.label35);
			this.GrpAlarm2.Controls.Add(this.cboxClock2);
			this.GrpAlarm2.Controls.Add(this.label38);
			this.GrpAlarm2.Controls.Add(this.numHour2);
			this.GrpAlarm2.Controls.Add(this.label39);
			this.GrpAlarm2.Controls.Add(this.numMin2);
			this.GrpAlarm2.Controls.Add(this.PIC_CLOCK_2_EN);
			this.GrpAlarm2.Controls.Add(this.PIC_CLOCK_2_CNT);
			this.GrpAlarm2.Controls.Add(this.PIC_CLOCK_2_CN);
			this.GrpAlarm2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpAlarm2.Location = new System.Drawing.Point(545, 95);
			this.GrpAlarm2.Name = "GrpAlarm2";
			this.GrpAlarm2.Size = new System.Drawing.Size(480, 70);
			this.GrpAlarm2.TabIndex = 514;
			this.GrpAlarm2.TabStop = false;
			this.GrpAlarm2.Text = "闹钟二";
			this.GrpAlarm2.Visible = false;
			this.label35.AutoSize = true;
			this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label35.Location = new System.Drawing.Point(67, 29);
			this.label35.Name = "label35";
			this.label35.Size = new System.Drawing.Size(90, 17);
			this.label35.TabIndex = 511;
			this.label35.Text = "Alarm Clock :";
			this.label35.Visible = false;
			this.cboxClock2.BackColor = System.Drawing.Color.White;
			this.cboxClock2.DropDownHeight = 100;
			this.cboxClock2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxClock2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxClock2.FormattingEnabled = true;
			this.cboxClock2.IntegralHeight = false;
			this.cboxClock2.Items.AddRange(new object[3] { "关闭", "仅一次", "每天" });
			this.cboxClock2.Location = new System.Drawing.Point(160, 25);
			this.cboxClock2.Name = "cboxClock2";
			this.cboxClock2.Size = new System.Drawing.Size(110, 25);
			this.cboxClock2.TabIndex = 510;
			this.label38.AutoSize = true;
			this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label38.Location = new System.Drawing.Point(443, 28);
			this.label38.Name = "label38";
			this.label38.Size = new System.Drawing.Size(19, 17);
			this.label38.TabIndex = 509;
			this.label38.Text = "M";
			this.label38.Visible = false;
			this.numHour2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numHour2.Location = new System.Drawing.Point(280, 25);
			this.numHour2.Maximum = new decimal(new int[4] { 24, 0, 0, 0 });
			this.numHour2.Name = "numHour2";
			this.numHour2.Size = new System.Drawing.Size(60, 23);
			this.numHour2.TabIndex = 505;
			this.numHour2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label39.AutoSize = true;
			this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label39.Location = new System.Drawing.Point(343, 28);
			this.label39.Name = "label39";
			this.label39.Size = new System.Drawing.Size(18, 17);
			this.label39.TabIndex = 508;
			this.label39.Text = "H";
			this.label39.Visible = false;
			this.numMin2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numMin2.Location = new System.Drawing.Point(380, 25);
			this.numMin2.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numMin2.Name = "numMin2";
			this.numMin2.Size = new System.Drawing.Size(60, 23);
			this.numMin2.TabIndex = 506;
			this.numMin2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PIC_CLOCK_2_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_2_EN.Image");
			this.PIC_CLOCK_2_EN.Location = new System.Drawing.Point(4, 19);
			this.PIC_CLOCK_2_EN.Name = "PIC_CLOCK_2_EN";
			this.PIC_CLOCK_2_EN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_2_EN.TabIndex = 518;
			this.PIC_CLOCK_2_EN.TabStop = false;
			this.PIC_CLOCK_2_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_2_CNT.Image");
			this.PIC_CLOCK_2_CNT.Location = new System.Drawing.Point(3, 18);
			this.PIC_CLOCK_2_CNT.Name = "PIC_CLOCK_2_CNT";
			this.PIC_CLOCK_2_CNT.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_2_CNT.TabIndex = 517;
			this.PIC_CLOCK_2_CNT.TabStop = false;
			this.PIC_CLOCK_2_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_2_CN.Image");
			this.PIC_CLOCK_2_CN.Location = new System.Drawing.Point(4, 18);
			this.PIC_CLOCK_2_CN.Name = "PIC_CLOCK_2_CN";
			this.PIC_CLOCK_2_CN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_2_CN.TabIndex = 516;
			this.PIC_CLOCK_2_CN.TabStop = false;
			this.GrpAlarm1.Controls.Add(this.label34);
			this.GrpAlarm1.Controls.Add(this.cboxClock1);
			this.GrpAlarm1.Controls.Add(this.label36);
			this.GrpAlarm1.Controls.Add(this.numHour1);
			this.GrpAlarm1.Controls.Add(this.label37);
			this.GrpAlarm1.Controls.Add(this.numMin1);
			this.GrpAlarm1.Controls.Add(this.PIC_CLOCK_1_EN);
			this.GrpAlarm1.Controls.Add(this.PIC_CLOCK_1_CNT);
			this.GrpAlarm1.Controls.Add(this.PIC_CLOCK_1_CN);
			this.GrpAlarm1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpAlarm1.Location = new System.Drawing.Point(545, 20);
			this.GrpAlarm1.Name = "GrpAlarm1";
			this.GrpAlarm1.Size = new System.Drawing.Size(480, 70);
			this.GrpAlarm1.TabIndex = 513;
			this.GrpAlarm1.TabStop = false;
			this.GrpAlarm1.Text = "闹钟一";
			this.GrpAlarm1.Visible = false;
			this.label34.AutoSize = true;
			this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label34.Location = new System.Drawing.Point(67, 29);
			this.label34.Name = "label34";
			this.label34.Size = new System.Drawing.Size(90, 17);
			this.label34.TabIndex = 511;
			this.label34.Text = "Alarm Clock :";
			this.label34.Visible = false;
			this.cboxClock1.BackColor = System.Drawing.Color.White;
			this.cboxClock1.DropDownHeight = 100;
			this.cboxClock1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxClock1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxClock1.FormattingEnabled = true;
			this.cboxClock1.IntegralHeight = false;
			this.cboxClock1.Items.AddRange(new object[3] { "关闭", "仅一次", "每天" });
			this.cboxClock1.Location = new System.Drawing.Point(160, 25);
			this.cboxClock1.Name = "cboxClock1";
			this.cboxClock1.Size = new System.Drawing.Size(110, 25);
			this.cboxClock1.TabIndex = 510;
			this.label36.AutoSize = true;
			this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label36.Location = new System.Drawing.Point(443, 28);
			this.label36.Name = "label36";
			this.label36.Size = new System.Drawing.Size(19, 17);
			this.label36.TabIndex = 509;
			this.label36.Text = "M";
			this.label36.Visible = false;
			this.numHour1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numHour1.Location = new System.Drawing.Point(280, 25);
			this.numHour1.Maximum = new decimal(new int[4] { 24, 0, 0, 0 });
			this.numHour1.Name = "numHour1";
			this.numHour1.Size = new System.Drawing.Size(60, 23);
			this.numHour1.TabIndex = 505;
			this.numHour1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label37.AutoSize = true;
			this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label37.Location = new System.Drawing.Point(343, 28);
			this.label37.Name = "label37";
			this.label37.Size = new System.Drawing.Size(18, 17);
			this.label37.TabIndex = 508;
			this.label37.Text = "H";
			this.label37.Visible = false;
			this.numMin1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numMin1.Location = new System.Drawing.Point(380, 25);
			this.numMin1.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numMin1.Name = "numMin1";
			this.numMin1.Size = new System.Drawing.Size(60, 23);
			this.numMin1.TabIndex = 506;
			this.numMin1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PIC_CLOCK_1_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_1_EN.Image");
			this.PIC_CLOCK_1_EN.Location = new System.Drawing.Point(4, 19);
			this.PIC_CLOCK_1_EN.Name = "PIC_CLOCK_1_EN";
			this.PIC_CLOCK_1_EN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_1_EN.TabIndex = 517;
			this.PIC_CLOCK_1_EN.TabStop = false;
			this.PIC_CLOCK_1_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_1_CNT.Image");
			this.PIC_CLOCK_1_CNT.Location = new System.Drawing.Point(3, 18);
			this.PIC_CLOCK_1_CNT.Name = "PIC_CLOCK_1_CNT";
			this.PIC_CLOCK_1_CNT.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_1_CNT.TabIndex = 516;
			this.PIC_CLOCK_1_CNT.TabStop = false;
			this.PIC_CLOCK_1_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_CLOCK_1_CN.Image");
			this.PIC_CLOCK_1_CN.Location = new System.Drawing.Point(4, 18);
			this.PIC_CLOCK_1_CN.Name = "PIC_CLOCK_1_CN";
			this.PIC_CLOCK_1_CN.Size = new System.Drawing.Size(470, 50);
			this.PIC_CLOCK_1_CN.TabIndex = 515;
			this.PIC_CLOCK_1_CN.TabStop = false;
			this.GrpAPO.Controls.Add(this.chboxAPO);
			this.GrpAPO.Controls.Add(this.label33);
			this.GrpAPO.Controls.Add(this.label119);
			this.GrpAPO.Controls.Add(this.numSecond);
			this.GrpAPO.Controls.Add(this.label120);
			this.GrpAPO.Controls.Add(this.numHour);
			this.GrpAPO.Controls.Add(this.label121);
			this.GrpAPO.Controls.Add(this.numMinute);
			this.GrpAPO.Controls.Add(this.PIC_APO_CN);
			this.GrpAPO.Controls.Add(this.PIC_APO_CNT);
			this.GrpAPO.Controls.Add(this.PIC_APO_EN);
			this.GrpAPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpAPO.Location = new System.Drawing.Point(20, 20);
			this.GrpAPO.Name = "GrpAPO";
			this.GrpAPO.Size = new System.Drawing.Size(480, 70);
			this.GrpAPO.TabIndex = 512;
			this.GrpAPO.TabStop = false;
			this.GrpAPO.Text = "自动关机";
			this.chboxAPO.AutoSize = true;
			this.chboxAPO.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxAPO.Location = new System.Drawing.Point(61, 31);
			this.chboxAPO.Name = "chboxAPO";
			this.chboxAPO.Size = new System.Drawing.Size(15, 14);
			this.chboxAPO.TabIndex = 513;
			this.chboxAPO.UseVisualStyleBackColor = true;
			this.label33.AutoSize = true;
			this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label33.Location = new System.Drawing.Point(77, 29);
			this.label33.Name = "label33";
			this.label33.Size = new System.Drawing.Size(37, 17);
			this.label33.TabIndex = 512;
			this.label33.Text = "APO";
			this.label33.Visible = false;
			this.label119.AutoSize = true;
			this.label119.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label119.Location = new System.Drawing.Point(443, 28);
			this.label119.Name = "label119";
			this.label119.Size = new System.Drawing.Size(17, 17);
			this.label119.TabIndex = 510;
			this.label119.Text = "S";
			this.label119.Visible = false;
			this.numSecond.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numSecond.Location = new System.Drawing.Point(380, 25);
			this.numSecond.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numSecond.Name = "numSecond";
			this.numSecond.Size = new System.Drawing.Size(60, 23);
			this.numSecond.TabIndex = 507;
			this.numSecond.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label120.AutoSize = true;
			this.label120.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label120.Location = new System.Drawing.Point(343, 28);
			this.label120.Name = "label120";
			this.label120.Size = new System.Drawing.Size(19, 17);
			this.label120.TabIndex = 509;
			this.label120.Text = "M";
			this.label120.Visible = false;
			this.numHour.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numHour.Location = new System.Drawing.Point(160, 25);
			this.numHour.Maximum = new decimal(new int[4] { 65535, 0, 0, 0 });
			this.numHour.Name = "numHour";
			this.numHour.Size = new System.Drawing.Size(80, 23);
			this.numHour.TabIndex = 505;
			this.numHour.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numHour.Value = new decimal(new int[4] { 12, 0, 0, 0 });
			this.label121.AutoSize = true;
			this.label121.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label121.Location = new System.Drawing.Point(243, 28);
			this.label121.Name = "label121";
			this.label121.Size = new System.Drawing.Size(18, 17);
			this.label121.TabIndex = 508;
			this.label121.Text = "H";
			this.label121.Visible = false;
			this.numMinute.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numMinute.Location = new System.Drawing.Point(280, 25);
			this.numMinute.Maximum = new decimal(new int[4] { 59, 0, 0, 0 });
			this.numMinute.Name = "numMinute";
			this.numMinute.Size = new System.Drawing.Size(60, 23);
			this.numMinute.TabIndex = 506;
			this.numMinute.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PIC_APO_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_APO_CN.Image");
			this.PIC_APO_CN.Location = new System.Drawing.Point(4, 17);
			this.PIC_APO_CN.Name = "PIC_APO_CN";
			this.PIC_APO_CN.Size = new System.Drawing.Size(470, 50);
			this.PIC_APO_CN.TabIndex = 514;
			this.PIC_APO_CN.TabStop = false;
			this.PIC_APO_CN.Visible = false;
			this.PIC_APO_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_APO_CNT.Image");
			this.PIC_APO_CNT.Location = new System.Drawing.Point(4, 19);
			this.PIC_APO_CNT.Name = "PIC_APO_CNT";
			this.PIC_APO_CNT.Size = new System.Drawing.Size(470, 50);
			this.PIC_APO_CNT.TabIndex = 515;
			this.PIC_APO_CNT.TabStop = false;
			this.PIC_APO_CNT.Visible = false;
			this.PIC_APO_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_APO_EN.Image");
			this.PIC_APO_EN.Location = new System.Drawing.Point(5, 19);
			this.PIC_APO_EN.Name = "PIC_APO_EN";
			this.PIC_APO_EN.Size = new System.Drawing.Size(470, 50);
			this.PIC_APO_EN.TabIndex = 516;
			this.PIC_APO_EN.TabStop = false;
			this.PIC_APO_EN.Visible = false;
			this.tabPage12.BackColor = System.Drawing.SystemColors.Control;
			this.tabPage12.Controls.Add(this.labExtend);
			this.tabPage12.Controls.Add(this.tabControl2);
			this.tabPage12.Location = new System.Drawing.Point(4, 24);
			this.tabPage12.Name = "tabPage12";
			this.tabPage12.Size = new System.Drawing.Size(1102, 532);
			this.tabPage12.TabIndex = 24;
			this.tabPage12.Text = "扩展功能";
			this.labExtend.AutoSize = true;
			this.labExtend.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			this.labExtend.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
			this.labExtend.Location = new System.Drawing.Point(5, 500);
			this.labExtend.Name = "labExtend";
			this.labExtend.Size = new System.Drawing.Size(471, 19);
			this.labExtend.TabIndex = 508;
			this.labExtend.Text = "扩展功能非本机标配功能，有选配的客户请与经销商沟通了解最新更新内容";
			this.tabControl2.Controls.Add(this.tabPage14);
			this.tabControl2.Location = new System.Drawing.Point(4, 3);
			this.tabControl2.Name = "tabControl2";
			this.tabControl2.SelectedIndex = 0;
			this.tabControl2.Size = new System.Drawing.Size(1035, 480);
			this.tabControl2.TabIndex = 0;
			this.tabPage14.Controls.Add(this.GrpGPS);
			this.tabPage14.Controls.Add(this.GrpBT);
			this.tabPage14.Location = new System.Drawing.Point(4, 24);
			this.tabPage14.Name = "tabPage14";
			this.tabPage14.Size = new System.Drawing.Size(1027, 452);
			this.tabPage14.TabIndex = 1;
			this.tabPage14.Text = "GPS、蓝牙";
			this.GrpGPS.Controls.Add(this.cboxUTC);
			this.GrpGPS.Controls.Add(this.label85);
			this.GrpGPS.Controls.Add(this.cboxGPS);
			this.GrpGPS.Controls.Add(this.label86);
			this.GrpGPS.Controls.Add(this.cboxGPSBaud);
			this.GrpGPS.Controls.Add(this.label117);
			this.GrpGPS.Controls.Add(this.PIC_GPS_CNT);
			this.GrpGPS.Controls.Add(this.PIC_GPS_EN);
			this.GrpGPS.Controls.Add(this.PIC_GPS_CN);
			this.GrpGPS.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold);
			this.GrpGPS.Location = new System.Drawing.Point(20, 20);
			this.GrpGPS.Name = "GrpGPS";
			this.GrpGPS.Size = new System.Drawing.Size(333, 177);
			this.GrpGPS.TabIndex = 514;
			this.GrpGPS.TabStop = false;
			this.GrpGPS.Text = "GPS设置";
			this.cboxUTC.BackColor = System.Drawing.Color.White;
			this.cboxUTC.DropDownHeight = 100;
			this.cboxUTC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxUTC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxUTC.FormattingEnabled = true;
			this.cboxUTC.IntegralHeight = false;
			this.cboxUTC.Items.AddRange(new object[27]
			{
				"UTC 0", "UTC+1", "UTC+2", "UTC+3", "UTC+3.5", "UTC+4", "UTC+5", "UTC+5.5", "UTC+6", "UTC+7",
				"UTC+8", "UTC+9", "UTC+10", "UTC+11", "UTC+12", "UTC-1", "UTC-2", "UTC-3", "UTC-4", "UTC-5",
				"UTC-6", "UTC-7", "UTC-8", "UTC-9", "UTC-10", "UTC-11", "UTC-12"
			});
			this.cboxUTC.Location = new System.Drawing.Point(160, 120);
			this.cboxUTC.Name = "cboxUTC";
			this.cboxUTC.Size = new System.Drawing.Size(110, 25);
			this.cboxUTC.TabIndex = 390;
			this.label85.AutoSize = true;
			this.label85.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label85.Location = new System.Drawing.Point(75, 43);
			this.label85.Name = "label85";
			this.label85.Size = new System.Drawing.Size(82, 20);
			this.label85.TabIndex = 385;
			this.label85.Text = "GPS 開關：";
			this.label85.Visible = false;
			this.cboxGPS.BackColor = System.Drawing.Color.White;
			this.cboxGPS.DropDownHeight = 100;
			this.cboxGPS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxGPS.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxGPS.FormattingEnabled = true;
			this.cboxGPS.IntegralHeight = false;
			this.cboxGPS.Items.AddRange(new object[2] { "关闭", "开启" });
			this.cboxGPS.Location = new System.Drawing.Point(160, 40);
			this.cboxGPS.Name = "cboxGPS";
			this.cboxGPS.Size = new System.Drawing.Size(110, 25);
			this.cboxGPS.TabIndex = 386;
			this.label86.AutoSize = true;
			this.label86.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label86.Location = new System.Drawing.Point(92, 83);
			this.label86.Name = "label86";
			this.label86.Size = new System.Drawing.Size(65, 20);
			this.label86.TabIndex = 387;
			this.label86.Text = "波特率：";
			this.label86.Visible = false;
			this.cboxGPSBaud.BackColor = System.Drawing.Color.White;
			this.cboxGPSBaud.DropDownHeight = 100;
			this.cboxGPSBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxGPSBaud.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxGPSBaud.FormattingEnabled = true;
			this.cboxGPSBaud.IntegralHeight = false;
			this.cboxGPSBaud.Items.AddRange(new object[10] { "4800", "9600", "14400", "19200", "38400", "56000", "57600", "115200", "128000", "256000" });
			this.cboxGPSBaud.Location = new System.Drawing.Point(160, 80);
			this.cboxGPSBaud.Name = "cboxGPSBaud";
			this.cboxGPSBaud.Size = new System.Drawing.Size(110, 25);
			this.cboxGPSBaud.TabIndex = 388;
			this.label117.AutoSize = true;
			this.label117.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label117.Location = new System.Drawing.Point(75, 123);
			this.label117.Name = "label117";
			this.label117.Size = new System.Drawing.Size(82, 20);
			this.label117.TabIndex = 389;
			this.label117.Text = "UTC 時區：";
			this.label117.Visible = false;
			this.PIC_GPS_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_GPS_CNT.Image");
			this.PIC_GPS_CNT.Location = new System.Drawing.Point(5, 18);
			this.PIC_GPS_CNT.Name = "PIC_GPS_CNT";
			this.PIC_GPS_CNT.Size = new System.Drawing.Size(321, 153);
			this.PIC_GPS_CNT.TabIndex = 516;
			this.PIC_GPS_CNT.TabStop = false;
			this.PIC_GPS_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_GPS_EN.Image");
			this.PIC_GPS_EN.Location = new System.Drawing.Point(5, 18);
			this.PIC_GPS_EN.Name = "PIC_GPS_EN";
			this.PIC_GPS_EN.Size = new System.Drawing.Size(322, 153);
			this.PIC_GPS_EN.TabIndex = 517;
			this.PIC_GPS_EN.TabStop = false;
			this.PIC_GPS_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_GPS_CN.Image");
			this.PIC_GPS_CN.Location = new System.Drawing.Point(6, 20);
			this.PIC_GPS_CN.Name = "PIC_GPS_CN";
			this.PIC_GPS_CN.Size = new System.Drawing.Size(320, 151);
			this.PIC_GPS_CN.TabIndex = 515;
			this.PIC_GPS_CN.TabStop = false;
			this.GrpBT.Controls.Add(this.numBTSPKGain);
			this.GrpBT.Controls.Add(this.label74);
			this.GrpBT.Controls.Add(this.numBTMICGain);
			this.GrpBT.Controls.Add(this.label73);
			this.GrpBT.Controls.Add(this.label62);
			this.GrpBT.Controls.Add(this.txtBTName);
			this.GrpBT.Controls.Add(this.label72);
			this.GrpBT.Controls.Add(this.chboxBTSPK);
			this.GrpBT.Controls.Add(this.label71);
			this.GrpBT.Controls.Add(this.chboxBTMIC);
			this.GrpBT.Controls.Add(this.chboxBTPin);
			this.GrpBT.Controls.Add(this.label70);
			this.GrpBT.Controls.Add(this.chboxBT);
			this.GrpBT.Controls.Add(this.label69);
			this.GrpBT.Controls.Add(this.txtBTPin);
			this.GrpBT.Controls.Add(this.label68);
			this.GrpBT.Controls.Add(this.label63);
			this.GrpBT.Controls.Add(this.cboxBTMode);
			this.GrpBT.Controls.Add(this.PIC_BT_EN);
			this.GrpBT.Controls.Add(this.PIC_BT_CN);
			this.GrpBT.Controls.Add(this.PIC_BT_CNT);
			this.GrpBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.GrpBT.Location = new System.Drawing.Point(360, 20);
			this.GrpBT.Name = "GrpBT";
			this.GrpBT.Size = new System.Drawing.Size(640, 300);
			this.GrpBT.TabIndex = 513;
			this.GrpBT.TabStop = false;
			this.GrpBT.Text = "蓝牙设置";
			this.GrpBT.Visible = false;
			this.numBTSPKGain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numBTSPKGain.Location = new System.Drawing.Point(480, 97);
			this.numBTSPKGain.Maximum = new decimal(new int[4] { 255, 0, 0, 0 });
			this.numBTSPKGain.Name = "numBTSPKGain";
			this.numBTSPKGain.Size = new System.Drawing.Size(110, 23);
			this.numBTSPKGain.TabIndex = 528;
			this.numBTSPKGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numBTSPKGain.Value = new decimal(new int[4] { 240, 0, 0, 0 });
			this.label74.AutoSize = true;
			this.label74.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label74.Location = new System.Drawing.Point(336, 100);
			this.label74.Name = "label74";
			this.label74.Size = new System.Drawing.Size(141, 17);
			this.label74.TabIndex = 527;
			this.label74.Text = "Bluetooth SPK Gain :";
			this.label74.Visible = false;
			this.numBTMICGain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numBTMICGain.Location = new System.Drawing.Point(480, 62);
			this.numBTMICGain.Maximum = new decimal(new int[4] { 255, 0, 0, 0 });
			this.numBTMICGain.Name = "numBTMICGain";
			this.numBTMICGain.Size = new System.Drawing.Size(110, 23);
			this.numBTMICGain.TabIndex = 526;
			this.numBTMICGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numBTMICGain.Value = new decimal(new int[4] { 180, 0, 0, 0 });
			this.label73.AutoSize = true;
			this.label73.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label73.Location = new System.Drawing.Point(340, 65);
			this.label73.Name = "label73";
			this.label73.Size = new System.Drawing.Size(137, 17);
			this.label73.TabIndex = 525;
			this.label73.Text = "Bluetooth MIC Gain :";
			this.label73.Visible = false;
			this.label62.AutoSize = true;
			this.label62.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label62.Location = new System.Drawing.Point(63, 220);
			this.label62.Name = "label62";
			this.label62.Size = new System.Drawing.Size(121, 17);
			this.label62.TabIndex = 444;
			this.label62.Text = "Broadcast Name :";
			this.label62.Visible = false;
			this.txtBTName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBTName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtBTName.Location = new System.Drawing.Point(60, 240);
			this.txtBTName.MaxLength = 16;
			this.txtBTName.Multiline = true;
			this.txtBTName.Name = "txtBTName";
			this.txtBTName.Size = new System.Drawing.Size(200, 24);
			this.txtBTName.TabIndex = 443;
			this.txtBTName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label72.AutoSize = true;
			this.label72.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label72.Location = new System.Drawing.Point(76, 88);
			this.label72.Name = "label72";
			this.label72.Size = new System.Drawing.Size(144, 17);
			this.label72.TabIndex = 442;
			this.label72.Text = "Local SPK In Blutooth";
			this.label72.Visible = false;
			this.chboxBTSPK.AutoSize = true;
			this.chboxBTSPK.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxBTSPK.Location = new System.Drawing.Point(60, 90);
			this.chboxBTSPK.Name = "chboxBTSPK";
			this.chboxBTSPK.Size = new System.Drawing.Size(15, 14);
			this.chboxBTSPK.TabIndex = 441;
			this.chboxBTSPK.UseVisualStyleBackColor = true;
			this.label71.AutoSize = true;
			this.label71.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label71.Location = new System.Drawing.Point(76, 58);
			this.label71.Name = "label71";
			this.label71.Size = new System.Drawing.Size(140, 17);
			this.label71.TabIndex = 440;
			this.label71.Text = "Local MIC In Blutooth";
			this.label71.Visible = false;
			this.chboxBTMIC.AutoSize = true;
			this.chboxBTMIC.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxBTMIC.Location = new System.Drawing.Point(60, 60);
			this.chboxBTMIC.Name = "chboxBTMIC";
			this.chboxBTMIC.Size = new System.Drawing.Size(15, 14);
			this.chboxBTMIC.TabIndex = 439;
			this.chboxBTMIC.UseVisualStyleBackColor = true;
			this.chboxBTPin.AutoSize = true;
			this.chboxBTPin.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxBTPin.Location = new System.Drawing.Point(60, 120);
			this.chboxBTPin.Name = "chboxBTPin";
			this.chboxBTPin.Size = new System.Drawing.Size(15, 14);
			this.chboxBTPin.TabIndex = 438;
			this.chboxBTPin.UseVisualStyleBackColor = true;
			this.label70.AutoSize = true;
			this.label70.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label70.Location = new System.Drawing.Point(76, 28);
			this.label70.Name = "label70";
			this.label70.Size = new System.Drawing.Size(116, 17);
			this.label70.TabIndex = 437;
			this.label70.Text = "Enable Bluetooth";
			this.label70.Visible = false;
			this.chboxBT.AutoSize = true;
			this.chboxBT.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chboxBT.Location = new System.Drawing.Point(60, 30);
			this.chboxBT.Name = "chboxBT";
			this.chboxBT.Size = new System.Drawing.Size(15, 14);
			this.chboxBT.TabIndex = 436;
			this.chboxBT.UseVisualStyleBackColor = true;
			this.label69.AutoSize = true;
			this.label69.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label69.Location = new System.Drawing.Point(63, 150);
			this.label69.Name = "label69";
			this.label69.Size = new System.Drawing.Size(97, 17);
			this.label69.TabIndex = 394;
			this.label69.Text = "Pairing Code :";
			this.label69.Visible = false;
			this.txtBTPin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBTPin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txtBTPin.Location = new System.Drawing.Point(60, 170);
			this.txtBTPin.MaxLength = 16;
			this.txtBTPin.Multiline = true;
			this.txtBTPin.Name = "txtBTPin";
			this.txtBTPin.Size = new System.Drawing.Size(200, 24);
			this.txtBTPin.TabIndex = 393;
			this.txtBTPin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label68.AutoSize = true;
			this.label68.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label68.Location = new System.Drawing.Point(76, 118);
			this.label68.Name = "label68";
			this.label68.Size = new System.Drawing.Size(137, 17);
			this.label68.TabIndex = 391;
			this.label68.Text = "Enable Pairing Code";
			this.label68.Visible = false;
			this.label63.AutoSize = true;
			this.label63.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label63.Location = new System.Drawing.Point(362, 29);
			this.label63.Name = "label63";
			this.label63.Size = new System.Drawing.Size(115, 17);
			this.label63.TabIndex = 389;
			this.label63.Text = "Bluetooth Mode :";
			this.label63.Visible = false;
			this.cboxBTMode.BackColor = System.Drawing.Color.White;
			this.cboxBTMode.DropDownHeight = 100;
			this.cboxBTMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboxBTMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cboxBTMode.FormattingEnabled = true;
			this.cboxBTMode.IntegralHeight = false;
			this.cboxBTMode.Items.AddRange(new object[2] { "音频模式", "写频模式" });
			this.cboxBTMode.Location = new System.Drawing.Point(480, 25);
			this.cboxBTMode.Name = "cboxBTMode";
			this.cboxBTMode.Size = new System.Drawing.Size(110, 25);
			this.cboxBTMode.TabIndex = 390;
			this.PIC_BT_EN.Image = (System.Drawing.Image)resources.GetObject("PIC_BT_EN.Image");
			this.PIC_BT_EN.Location = new System.Drawing.Point(3, 17);
			this.PIC_BT_EN.Name = "PIC_BT_EN";
			this.PIC_BT_EN.Size = new System.Drawing.Size(630, 275);
			this.PIC_BT_EN.TabIndex = 531;
			this.PIC_BT_EN.TabStop = false;
			this.PIC_BT_CN.Image = (System.Drawing.Image)resources.GetObject("PIC_BT_CN.Image");
			this.PIC_BT_CN.Location = new System.Drawing.Point(4, 22);
			this.PIC_BT_CN.Name = "PIC_BT_CN";
			this.PIC_BT_CN.Size = new System.Drawing.Size(630, 275);
			this.PIC_BT_CN.TabIndex = 529;
			this.PIC_BT_CN.TabStop = false;
			this.PIC_BT_CNT.Image = (System.Drawing.Image)resources.GetObject("PIC_BT_CNT.Image");
			this.PIC_BT_CNT.Location = new System.Drawing.Point(4, 22);
			this.PIC_BT_CNT.Name = "PIC_BT_CNT";
			this.PIC_BT_CNT.Size = new System.Drawing.Size(630, 275);
			this.PIC_BT_CNT.TabIndex = 530;
			this.PIC_BT_CNT.TabStop = false;
			this.toolStrip.AllowMerge = false;
			this.toolStrip.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
			this.toolStrip.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.tbtnNew, this.tbtnOpen, this.tbtnSave, this.toolStripSeparator2, this.tbtnRead, this.tbtnWrite, this.toolStripSeparator4, this.tbtnPort, this.toolStripSeparator3, this.tbtnAbout });
			this.toolStrip.Location = new System.Drawing.Point(0, 25);
			this.toolStrip.Name = "toolStrip";
			this.toolStrip.Size = new System.Drawing.Size(1144, 25);
			this.toolStrip.TabIndex = 43;
			this.toolStrip.Text = "        ";
			this.toolStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(toolStrip_ItemClicked);
			this.tbtnNew.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.tbtnNew.Image = (System.Drawing.Image)resources.GetObject("tbtnNew.Image");
			this.tbtnNew.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tbtnNew.Name = "tbtnNew";
			this.tbtnNew.Size = new System.Drawing.Size(52, 22);
			this.tbtnNew.Text = "新建";
			this.tbtnNew.Click += new System.EventHandler(tbtnNew_Click);
			this.tbtnOpen.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.tbtnOpen.Image = (System.Drawing.Image)resources.GetObject("tbtnOpen.Image");
			this.tbtnOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tbtnOpen.Name = "tbtnOpen";
			this.tbtnOpen.Size = new System.Drawing.Size(52, 22);
			this.tbtnOpen.Text = "打开";
			this.tbtnOpen.Click += new System.EventHandler(tbtnOpen_Click);
			this.tbtnSave.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.tbtnSave.Image = (System.Drawing.Image)resources.GetObject("tbtnSave.Image");
			this.tbtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tbtnSave.Name = "tbtnSave";
			this.tbtnSave.Size = new System.Drawing.Size(52, 22);
			this.tbtnSave.Text = "保存";
			this.tbtnSave.Click += new System.EventHandler(tbtnSave_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
			this.tbtnRead.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.tbtnRead.Image = (System.Drawing.Image)resources.GetObject("tbtnRead.Image");
			this.tbtnRead.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tbtnRead.Name = "tbtnRead";
			this.tbtnRead.Size = new System.Drawing.Size(52, 22);
			this.tbtnRead.Text = "读取";
			this.tbtnRead.Click += new System.EventHandler(tbtnRead_Click);
			this.tbtnWrite.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.tbtnWrite.Image = (System.Drawing.Image)resources.GetObject("tbtnWrite.Image");
			this.tbtnWrite.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tbtnWrite.Name = "tbtnWrite";
			this.tbtnWrite.Size = new System.Drawing.Size(52, 22);
			this.tbtnWrite.Text = "写入";
			this.tbtnWrite.Click += new System.EventHandler(tbtnWrite_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
			this.tbtnPort.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.tbtnPort.Image = (System.Drawing.Image)resources.GetObject("tbtnPort.Image");
			this.tbtnPort.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tbtnPort.Name = "tbtnPort";
			this.tbtnPort.Size = new System.Drawing.Size(76, 22);
			this.tbtnPort.Text = "端口选择";
			this.tbtnPort.Click += new System.EventHandler(tbtnPort_Click);
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
			this.tbtnAbout.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			this.tbtnAbout.Image = (System.Drawing.Image)resources.GetObject("tbtnAbout.Image");
			this.tbtnAbout.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tbtnAbout.Name = "tbtnAbout";
			this.tbtnAbout.Size = new System.Drawing.Size(52, 22);
			this.tbtnAbout.Text = "关于";
			this.tbtnAbout.Click += new System.EventHandler(tbtnAbout_Click);
			this.numBrightness.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.numBrightness.Location = new System.Drawing.Point(210, 460);
			this.numBrightness.Maximum = new decimal(new int[4] { 6, 0, 0, 0 });
			this.numBrightness.Name = "numBrightness";
			this.numBrightness.Size = new System.Drawing.Size(110, 23);
			this.numBrightness.TabIndex = 580;
			this.numBrightness.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.numBrightness.Value = new decimal(new int[4] { 6, 0, 0, 0 });
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new System.Drawing.Point(114, 461);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(93, 20);
			this.label15.TabIndex = 579;
			this.label15.Text = "背光燈亮度：";
			this.label15.Visible = false;
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1144, 662);
			base.Controls.Add(this.toolStrip);
			base.Controls.Add(this.tabControl1);
			base.Controls.Add(this.statusStrip);
			base.Controls.Add(this.menuStrip);
			this.DoubleBuffered = true;
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.Name = "MainForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "UV-88 对讲机写频软件";
			base.Load += new System.EventHandler(MainForm_Load);
			this.menuStrip.ResumeLayout(false);
			this.menuStrip.PerformLayout();
			this.statusStrip.ResumeLayout(false);
			this.statusStrip.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.GrpLockRange.ResumeLayout(false);
			this.GrpLockRange.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numEnd4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numStart4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numEnd3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numStart3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numEnd2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numStart2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numEnd1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numStart1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_LOCKRANGE_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_LOCKRANGE_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_LOCKRANGE_CNT).EndInit();
			this.GrpPW.ResumeLayout(false);
			this.GrpPW.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_PASSWORD_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_PASSWORD_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_PASSWORD_CNT).EndInit();
			this.GrpID.ResumeLayout(false);
			this.GrpID.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_NAME_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_NAME_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_NAME_EN).EndInit();
			this.GrpRange.ResumeLayout(false);
			this.GrpRange.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_RANGE_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_RANGE_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_RANGE_EN).EndInit();
			this.tabPage3.ResumeLayout(false);
			this.GrpPicture.ResumeLayout(false);
			this.GrpPicture.PerformLayout();
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.Pic_Startup).EndInit();
			((System.ComponentModel.ISupportInitialize)this.Pic_Startup_2).EndInit();
			this.GrpPowerOn.ResumeLayout(false);
			this.GrpPowerOn.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numStartColume).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numStartLine).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_START_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_START_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_START_CNT).EndInit();
			this.tabPage4.ResumeLayout(false);
			this.GrpBasic_1.ResumeLayout(false);
			this.GrpBasic_1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numContrast).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numCHB).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numZoneOfB).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numCHA).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numZoneOfA).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_1_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_1_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_1_CNT).EndInit();
			this.tabPage5.ResumeLayout(false);
			this.GrpBasic_2.ResumeLayout(false);
			this.GrpBasic_2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numRXDAC).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numCWFreq).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numGlitch).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numVOXTH).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numRXSPK).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numTXMIC).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numSQ).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numTone).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_2_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_2_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BASIC_2_CNT).EndInit();
			this.tabPage6.ResumeLayout(false);
			this.GrpFuncKey.ResumeLayout(false);
			this.GrpFuncKey.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_1_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_1_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_1_EN).EndInit();
			this.GrpNumKey.ResumeLayout(false);
			this.GrpNumKey.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_KEY_2).EndInit();
			this.tabPage7.ResumeLayout(false);
			this.tabPage7.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_CH_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CH_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CH_EN).EndInit();
			this.tabPage8.ResumeLayout(false);
			this.GrpSelectCH.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.PIC_CHECKED_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_UNCHECK_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_UNCHECK_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_UNCHECK_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CHECKED_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CHECKED_CN).EndInit();
			this.GrpZone.ResumeLayout(false);
			this.GrpZone.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_ZONE_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_ZONE_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_ZONE_EN).EndInit();
			this.tabPage9.ResumeLayout(false);
			this.GrpFM.ResumeLayout(false);
			this.GrpFM.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numFMCH).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMSET_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMSET_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMSET_EN).EndInit();
			this.GrpFMFreq.ResumeLayout(false);
			this.GrpFMFreq.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numFMBFO).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numLWFreq).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numMWFreq).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numSWFreq).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numFMFreq).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMCH_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMCH_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_FMCH_CNT).EndInit();
			this.tabPage10.ResumeLayout(false);
			this.GrpDTMFCode.ResumeLayout(false);
			this.GrpDTMFCode.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFCODE_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFCODE_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFCODE_EN).EndInit();
			this.GrpDTMFSet.ResumeLayout(false);
			this.GrpDTMFSet.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numDecodeTH).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numDTMFGain).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFSET_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFSET_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_DTMFSET_CNT).EndInit();
			this.tabPage11.ResumeLayout(false);
			this.GrpAWU.ResumeLayout(false);
			this.GrpAWU.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numWSecond).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numWHour).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numWMinute).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_AWU_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_AWU_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_AWU_EN).EndInit();
			this.GrpAlarm4.ResumeLayout(false);
			this.GrpAlarm4.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numMin4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_4_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_4_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_4_EN).EndInit();
			this.GrpAlarm3.ResumeLayout(false);
			this.GrpAlarm3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numMin3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_3_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_3_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_3_CN).EndInit();
			this.GrpAlarm2.ResumeLayout(false);
			this.GrpAlarm2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numMin2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_2_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_2_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_2_CN).EndInit();
			this.GrpAlarm1.ResumeLayout(false);
			this.GrpAlarm1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numHour1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numMin1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_1_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_1_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_CLOCK_1_CN).EndInit();
			this.GrpAPO.ResumeLayout(false);
			this.GrpAPO.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numSecond).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numHour).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numMinute).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_APO_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_APO_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_APO_EN).EndInit();
			this.tabPage12.ResumeLayout(false);
			this.tabPage12.PerformLayout();
			this.tabControl2.ResumeLayout(false);
			this.tabPage14.ResumeLayout(false);
			this.GrpGPS.ResumeLayout(false);
			this.GrpGPS.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.PIC_GPS_CNT).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_GPS_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_GPS_CN).EndInit();
			this.GrpBT.ResumeLayout(false);
			this.GrpBT.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numBTSPKGain).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numBTMICGain).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BT_EN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BT_CN).EndInit();
			((System.ComponentModel.ISupportInitialize)this.PIC_BT_CNT).EndInit();
			this.toolStrip.ResumeLayout(false);
			this.toolStrip.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numBrightness).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		public byte[] CopyArrayToString(byte[] a, int offset, int lenth)
		{
			byte[] array = new byte[lenth];
			for (int i = 0; i < lenth; i++)
			{
				if (a[offset + i] == byte.MaxValue)
				{
					return array;
				}
				array[i] = a[offset + i];
			}
			return array;
		}

		public void Memcpy(byte[] a, int addr, int lenth, byte data)
		{
			for (int i = 0; i < lenth; i++)
			{
				a[addr + i] = data;
			}
		}

		public void Arraycpy(byte[] a1, byte[] a2, int addr1, int addr2, int lenth)
		{
			for (int i = 0; i < lenth; i++)
			{
				a1[addr1 + i] = a2[addr2 + i];
			}
		}

		public int GetInt32Data(byte[] a, int addr)
		{
			int num = a[addr + 3];
			num <<= 8;
			num += a[addr + 2];
			num <<= 8;
			num += a[addr + 1];
			num <<= 8;
			return num + a[addr];
		}

		public int GetInt16Data(byte[] a, int addr)
		{
			int num = a[addr + 1];
			num <<= 8;
			return num + a[addr];
		}

		public int ConvertToBCD(int dat)
		{
			int num = 0;
			int num2 = 10000000;
			for (int i = 0; i < 8; i++)
			{
				num <<= 4;
				num |= dat / num2 % 10;
				num2 /= 10;
			}
			return num;
		}

		public int ConvertToHex(int dat)
		{
			int num = 0;
			for (int num2 = 8; num2 > 0; num2--)
			{
				num *= 10;
				num += (dat >> (num2 - 1) * 4) & 0xF;
			}
			return num;
		}

		public string GetString(byte[] a, int lenth)
		{
			string text = "";
			for (int i = 0; i < lenth; i++)
			{
				text += (char)a[i];
			}
			return text;
		}

		public void SaveRenewWaysToRegistry(string name, string value)
		{
			try
			{
				RegistryKey localMachine = Registry.LocalMachine;
				if (!IsRegeditItemExist("software", name))
				{
					RegistryKey registryKey = localMachine.CreateSubKey("software\\" + name);
				}
				RegistryKey registryKey2 = localMachine.OpenSubKey("software\\" + name, writable: true);
				registryKey2.SetValue(name, value);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private bool IsRegeditItemExist(string subKey, string value)
		{
			RegistryKey localMachine = Registry.LocalMachine;
			RegistryKey registryKey = localMachine.OpenSubKey(subKey);
			string[] subKeyNames = registryKey.GetSubKeyNames();
			string[] array = subKeyNames;
			foreach (string text in array)
			{
				if (text.Equals(value))
				{
					localMachine.Close();
					return true;
				}
			}
			localMachine.Close();
			return false;
		}

		private string ReadFromRegistry(string name)
		{
			try
			{
				if (!IsRegeditItemExist("software", name))
				{
					return string.Empty;
				}
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("software\\" + name, writable: true);
				return registryKey.GetValue(name).ToString();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public bool ArrayCompare(byte[] ar1, int offset1, byte[] ar2, int offset2, int length)
		{
			for (int i = 0; i < length; i++)
			{
				if (ar1[offset1 + i] != ar2[offset2 + i])
				{
					return false;
				}
			}
			return true;
		}

		public byte ArraySum(byte[] array, int offset, int length)
		{
			byte b = 0;
			for (int i = 0; i < length; i++)
			{
				b += array[offset + i];
			}
			return b;
		}

		public void SaveCHName(int ch)
		{
			byte[] bytes = utf8.GetBytes(listChannel.Items[ch].SubItems[15].Text);
			bytes = Encoding.Convert(utf8, gbk, bytes);
			if (bytes.Length <= 16)
			{
				for (int i = 0; i < bytes.Length; i++)
				{
					bufAll[ch * 48 + 32 + i] = bytes[i];
				}
				for (int i = bytes.Length; i < 16; i++)
				{
					bufAll[ch * 48 + 32 + i] = byte.MaxValue;
				}
			}
			else
			{
				for (int i = 0; i < 16; i++)
				{
					bufAll[ch * 48 + 32 + i] = bytes[i];
				}
			}
		}

		public void ClearVFOCH(int ch)
		{
			for (int i = 0; i < 48; i++)
			{
				bufCFG[1024 + ch * 48 + i] = byte.MaxValue;
			}
		}

		public void SaveVFO(int i)
		{
			int num = 0;
			if (listChannel.Items[1024 + i].SubItems[2].Text == "")
			{
				ClearVFOCH(i);
				return;
			}
			try
			{
				for (int j = 0; j < cboxAMFM.Items.Count; j++)
				{
					if (listChannel.Items[1024 + i].SubItems[16].Text == cboxAMFM.Items[j].ToString())
					{
						bufCFG[1024 + i * 48] = (byte)j;
						break;
					}
				}
				bufCFG[1024 + i * 48 + 1] = 1;
				num = Convert.ToInt32(listChannel.Items[1024 + i].SubItems[2].Text.Replace(".", ""));
				bufCFG[1024 + i * 48 + 9] = (byte)((num & 0xFF000000u) >> 24);
				bufCFG[1024 + i * 48 + 8] = (byte)((num & 0xFF0000) >> 16);
				bufCFG[1024 + i * 48 + 7] = (byte)((num & 0xFF00) >> 8);
				bufCFG[1024 + i * 48 + 6] = (byte)((uint)num & 0xFFu);
				num = ((!(listChannel.Items[1024 + i].SubItems[3].Text == ALL_NONE[flgLanguage])) ? SaveSubaudio(listChannel.Items[1024 + i].SubItems[3].Text, encodeflag: true) : SaveSubaudio(listChannel.Items[1024 + i].SubItems[3].Text, encodeflag: false));
				bufCFG[1024 + i * 48 + 5] = (byte)((num & 0xFF00) >> 8);
				bufCFG[1024 + i * 48 + 4] = (byte)((uint)num & 0xFFu);
				num = Convert.ToInt32(listChannel.Items[1024 + i].SubItems[4].Text.Replace(".", ""));
				bufCFG[1024 + i * 48 + 13] = (byte)((num & 0xFF000000u) >> 24);
				bufCFG[1024 + i * 48 + 12] = (byte)((num & 0xFF0000) >> 16);
				bufCFG[1024 + i * 48 + 11] = (byte)((num & 0xFF00) >> 8);
				bufCFG[1024 + i * 48 + 10] = (byte)((uint)num & 0xFFu);
				num = ((!(listChannel.Items[1024 + i].SubItems[5].Text == ALL_NONE[flgLanguage])) ? SaveSubaudio(listChannel.Items[1024 + i].SubItems[5].Text, encodeflag: true) : SaveSubaudio(listChannel.Items[1024 + i].SubItems[5].Text, encodeflag: false));
				bufCFG[1024 + i * 48 + 15] = (byte)((num & 0xFF00) >> 8);
				bufCFG[1024 + i * 48 + 14] = (byte)((uint)num & 0xFFu);
				bufCFG[1024 + i * 48 + 2] = 1;
				if (listChannel.Items[1024 + i].SubItems[6].Text == CH_POWER[0] || listChannel.Items[1024 + i].SubItems[6].Text == CH_POWER[2] || listChannel.Items[1024 + i].SubItems[6].Text == CH_POWER[4])
				{
					bufCFG[1024 + i * 48 + 16] = 0;
				}
				else
				{
					bufCFG[1024 + i * 48 + 16] = 1;
				}
				for (int j = 0; j < cboxBand.Items.Count; j++)
				{
					if (listChannel.Items[1024 + i].SubItems[7].Text == cboxBand.Items[j].ToString())
					{
						bufCFG[1024 + i * 48 + 3] = (byte)j;
						break;
					}
				}
				bufCFG[1024 + i * 48 + 18] = 0;
				bufCFG[1024 + i * 48 + 19] = 0;
				if (listChannel.Items[1024 + i].SubItems[8].Text == CH_SCAN[0] || listChannel.Items[1024 + i].SubItems[8].Text == CH_SCAN[2] || listChannel.Items[1024 + i].SubItems[8].Text == CH_SCAN[4])
				{
					bufCFG[1024 + i * 48 + 19] &= 127;
				}
				else
				{
					bufCFG[1024 + i * 48 + 19] |= 128;
				}
				for (int j = 0; j < cboxTXPriority.Items.Count; j++)
				{
					if (listChannel.Items[1024 + i].SubItems[9].Text == cboxTXPriority.Items[j].ToString())
					{
						bufCFG[1024 + i * 48 + 17] = (byte)j;
						break;
					}
				}
				for (int j = 0; j < cboxScramble.Items.Count; j++)
				{
					if (listChannel.Items[1024 + i].SubItems[10].Text == cboxScramble.Items[j].ToString())
					{
						bufCFG[1024 + i * 48 + 19] |= (byte)j;
						break;
					}
				}
				for (int j = 0; j < cboxTailTone.Items.Count; j++)
				{
					if (listChannel.Items[1024 + i].SubItems[11].Text == cboxTailTone.Items[j].ToString())
					{
						bufCFG[1024 + i * 48 + 19] |= (byte)(j << 4);
						break;
					}
				}
				for (int j = 0; j < cboxTOT.Items.Count; j++)
				{
					if (listChannel.Items[1024 + i].SubItems[12].Text == cboxTOT.Items[j].ToString())
					{
						bufCFG[1024 + i * 48 + 18] |= (byte)j;
						break;
					}
				}
				for (int j = 0; j < cboxCTDCSelet.Items.Count; j++)
				{
					if (listChannel.Items[1024 + i].SubItems[13].Text == cboxCTDCSelet.Items[j].ToString())
					{
						bufCFG[1024 + i * 48 + 18] |= (byte)(j << 5);
						break;
					}
				}
				string text = listChannel.Items[1024 + i].SubItems[14].Text;
				try
				{
					num = Convert.ToInt32(text.Substring(0, 8), 16);
				}
				catch (Exception)
				{
					num = 0;
				}
				bufCFG[1024 + i * 48 + 23] = (byte)((num & 0xFF000000u) >> 24);
				bufCFG[1024 + i * 48 + 22] = (byte)((num & 0xFF0000) >> 16);
				bufCFG[1024 + i * 48 + 21] = (byte)((num & 0xFF00) >> 8);
				bufCFG[1024 + i * 48 + 20] = (byte)((uint)num & 0xFFu);
				bufCFG[1024 + i * 48 + 27] = 0;
				bufCFG[1024 + i * 48 + 26] = 0;
				bufCFG[1024 + i * 48 + 25] = 0;
				bufCFG[1024 + i * 48 + 24] = 0;
				bufCFG[1024 + i * 48 + 31] = 0;
				bufCFG[1024 + i * 48 + 30] = 0;
				bufCFG[1024 + i * 48 + 29] = 0;
				bufCFG[1024 + i * 48 + 28] = 0;
			}
			catch (Exception)
			{
				ClearVFOCH(i);
			}
		}

		public void SetVFOChInfo(int chno)
		{
			int num = 0;
			byte[] array = new byte[2];
			if (bufCFG[1024 + chno * 48 + 2] != 1)
			{
				ClearCHRow(1024 + chno);
				return;
			}
			listChannel.Items[1024 + chno].SubItems[16].Text = cboxAMFM.Items[bufCFG[1024 + chno * 48]].ToString();
			num = bufCFG[1024 + chno * 48 + 9];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 8];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 7];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 6];
			listChannel.Items[1024 + chno].SubItems[2].Text = num / 100000 + "." + (num % 100000).ToString("00000");
			num = bufCFG[1024 + chno * 48 + 13];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 12];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 11];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 10];
			listChannel.Items[1024 + chno].SubItems[4].Text = num / 100000 + "." + (num % 100000).ToString("00000");
			array[0] = bufCFG[1024 + chno * 48 + 5];
			array[1] = bufCFG[1024 + chno * 48 + 4];
			listChannel.Items[1024 + chno].SubItems[3].Text = SetSubaudio(array);
			array[0] = bufCFG[1024 + chno * 48 + 15];
			array[1] = bufCFG[1024 + chno * 48 + 14];
			listChannel.Items[1024 + chno].SubItems[5].Text = SetSubaudio(array);
			num = bufCFG[1024 + chno * 48 + 16];
			listChannel.Items[1024 + chno].SubItems[6].Text = cboxPower.Items[num].ToString();
			listChannel.Items[1024 + chno].SubItems[7].Text = cboxBand.Items[bufCFG[1024 + chno * 48 + 3]].ToString();
			num = (bufCFG[1024 + chno * 48 + 19] >> 7) & 1;
			listChannel.Items[1024 + chno].SubItems[8].Text = cboxScan.Items[num].ToString();
			listChannel.Items[1024 + chno].SubItems[9].Text = cboxTXPriority.Items[bufCFG[1024 + chno * 48 + 17]].ToString();
			listChannel.Items[1024 + chno].SubItems[10].Text = cboxScramble.Items[bufCFG[1024 + chno * 48 + 19] & 0xF].ToString();
			listChannel.Items[1024 + chno].SubItems[11].Text = cboxTailTone.Items[(bufCFG[1024 + chno * 48 + 19] >> 4) & 1].ToString();
			listChannel.Items[1024 + chno].SubItems[12].Text = cboxTOT.Items[bufCFG[1024 + chno * 48 + 18] & 0x1F].ToString();
			listChannel.Items[1024 + chno].SubItems[13].Text = cboxCTDCSelet.Items[(bufCFG[1024 + chno * 48 + 18] >> 5) & 7].ToString();
			string text = "";
			num = bufCFG[1024 + chno * 48 + 23];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 22];
			num <<= 8;
			num += bufCFG[1024 + chno * 48 + 21];
			num <<= 8;
			text = (num + bufCFG[1024 + chno * 48 + 20]).ToString("X8");
			listChannel.Items[1024 + chno].SubItems[14].Text = text;
			listChannel.Items[1024 + chno].SubItems[15].Text = "VFO-" + (char)(65 + chno);
		}

		public void ClearSingleCH(int ch)
		{
			for (int i = 0; i < 48; i++)
			{
				bufAll[ch * 48 + i] = byte.MaxValue;
			}
		}

		public void SaveSingle(int i)
		{
			int num = 0;
			if (listChannel.Items[i].SubItems[2].Text == "")
			{
				ClearSingleCH(i);
				return;
			}
			try
			{
				for (int j = 0; j < cboxAMFM.Items.Count; j++)
				{
					if (listChannel.Items[i].SubItems[16].Text == cboxAMFM.Items[j].ToString())
					{
						bufAll[i * 48] = (byte)j;
						break;
					}
				}
				bufAll[i * 48 + 1] = 1;
				num = Convert.ToInt32(listChannel.Items[i].SubItems[2].Text.Replace(".", ""));
				bufAll[i * 48 + 9] = (byte)((num & 0xFF000000u) >> 24);
				bufAll[i * 48 + 8] = (byte)((num & 0xFF0000) >> 16);
				bufAll[i * 48 + 7] = (byte)((num & 0xFF00) >> 8);
				bufAll[i * 48 + 6] = (byte)((uint)num & 0xFFu);
				num = ((!(listChannel.Items[i].SubItems[3].Text == ALL_NONE[flgLanguage])) ? SaveSubaudio(listChannel.Items[i].SubItems[3].Text, encodeflag: true) : SaveSubaudio(listChannel.Items[i].SubItems[3].Text, encodeflag: false));
				bufAll[i * 48 + 5] = (byte)((num & 0xFF00) >> 8);
				bufAll[i * 48 + 4] = (byte)((uint)num & 0xFFu);
				num = Convert.ToInt32(listChannel.Items[i].SubItems[4].Text.Replace(".", ""));
				bufAll[i * 48 + 13] = (byte)((num & 0xFF000000u) >> 24);
				bufAll[i * 48 + 12] = (byte)((num & 0xFF0000) >> 16);
				bufAll[i * 48 + 11] = (byte)((num & 0xFF00) >> 8);
				bufAll[i * 48 + 10] = (byte)((uint)num & 0xFFu);
				num = ((!(listChannel.Items[i].SubItems[5].Text == ALL_NONE[flgLanguage])) ? SaveSubaudio(listChannel.Items[i].SubItems[5].Text, encodeflag: true) : SaveSubaudio(listChannel.Items[i].SubItems[5].Text, encodeflag: false));
				bufAll[i * 48 + 15] = (byte)((num & 0xFF00) >> 8);
				bufAll[i * 48 + 14] = (byte)((uint)num & 0xFFu);
				bufAll[i * 48 + 2] = 1;
				if (listChannel.Items[i].SubItems[6].Text == CH_POWER[0] || listChannel.Items[i].SubItems[6].Text == CH_POWER[2] || listChannel.Items[i].SubItems[6].Text == CH_POWER[4])
				{
					bufAll[i * 48 + 16] = 0;
				}
				else
				{
					bufAll[i * 48 + 16] = 1;
				}
				for (int j = 0; j < cboxBand.Items.Count; j++)
				{
					if (listChannel.Items[i].SubItems[7].Text == cboxBand.Items[j].ToString())
					{
						bufAll[i * 48 + 3] = (byte)j;
						break;
					}
				}
				bufAll[i * 48 + 18] = 0;
				bufAll[i * 48 + 19] = 0;
				if (listChannel.Items[i].SubItems[8].Text == CH_SCAN[0] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[2] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[4])
				{
					bufAll[i * 48 + 19] &= 127;
				}
				else
				{
					bufAll[i * 48 + 19] |= 128;
				}
				for (int j = 0; j < cboxTXPriority.Items.Count; j++)
				{
					if (listChannel.Items[i].SubItems[9].Text == cboxTXPriority.Items[j].ToString())
					{
						bufAll[i * 48 + 17] = (byte)j;
						break;
					}
				}
				for (int j = 0; j < cboxScramble.Items.Count; j++)
				{
					if (listChannel.Items[i].SubItems[10].Text == cboxScramble.Items[j].ToString())
					{
						bufAll[i * 48 + 19] |= (byte)j;
						break;
					}
				}
				for (int j = 0; j < cboxTailTone.Items.Count; j++)
				{
					if (listChannel.Items[i].SubItems[11].Text == cboxTailTone.Items[j].ToString())
					{
						bufAll[i * 48 + 19] |= (byte)(j << 4);
						break;
					}
				}
				for (int j = 0; j < cboxTOT.Items.Count; j++)
				{
					if (listChannel.Items[i].SubItems[12].Text == cboxTOT.Items[j].ToString())
					{
						bufAll[i * 48 + 18] |= (byte)j;
						break;
					}
				}
				for (int j = 0; j < cboxCTDCSelet.Items.Count; j++)
				{
					if (listChannel.Items[i].SubItems[13].Text == cboxCTDCSelet.Items[j].ToString())
					{
						bufAll[i * 48 + 18] |= (byte)(j << 5);
						break;
					}
				}
				string text = listChannel.Items[i].SubItems[14].Text;
				try
				{
					num = Convert.ToInt32(text.Substring(0, 8), 16);
				}
				catch (Exception)
				{
					num = 0;
				}
				bufAll[i * 48 + 23] = (byte)((num & 0xFF000000u) >> 24);
				bufAll[i * 48 + 22] = (byte)((num & 0xFF0000) >> 16);
				bufAll[i * 48 + 21] = (byte)((num & 0xFF00) >> 8);
				bufAll[i * 48 + 20] = (byte)((uint)num & 0xFFu);
				bufAll[i * 48 + 27] = 0;
				bufAll[i * 48 + 26] = 0;
				bufAll[i * 48 + 25] = 0;
				bufAll[i * 48 + 24] = 0;
				bufAll[i * 48 + 31] = 0;
				bufAll[i * 48 + 30] = 0;
				bufAll[i * 48 + 29] = 0;
				bufAll[i * 48 + 28] = 0;
				SaveCHName(i);
			}
			catch (Exception)
			{
				ClearSingleCH(i);
			}
		}

		public void SaveAllChannel()
		{
			for (int i = 0; i < 1024; i++)
			{
				SaveSingle(i);
			}
		}

		public void SaveFMCHName(int ch)
		{
			byte[] bytes = utf8.GetBytes(listFM.Items[ch].SubItems[9].Text);
			bytes = Encoding.Convert(utf8, gbk, bytes);
			if (bytes.Length <= 16)
			{
				for (int i = 0; i < bytes.Length; i++)
				{
					bufFM[ch * 32 + 16 + i] = bytes[i];
				}
				for (int i = bytes.Length; i < 16; i++)
				{
					bufFM[ch * 32 + 16 + i] = byte.MaxValue;
				}
			}
			else
			{
				for (int i = 0; i < 16; i++)
				{
					bufFM[ch * 32 + 16 + i] = bytes[i];
				}
			}
		}

		public void ClearSingleFMCH(int ch)
		{
			for (int i = 0; i < 32; i++)
			{
				bufFM[ch * 32 + i] = byte.MaxValue;
			}
		}

		public void SaveSingleFM(int i)
		{
			int num = 0;
			if (listFM.Items[i].SubItems[2].Text == "")
			{
				ClearSingleFMCH(i);
				return;
			}
			try
			{
				bufFM[i * 32 + 9] = 1;
				for (int j = 0; j < 4; j++)
				{
					if (listFM.Items[i].SubItems[2].Text == cboxFMRange.Items[j].ToString())
					{
						bufFM[i * 32] = (byte)j;
						break;
					}
				}
				if (listFM.Items[i].SubItems[3].Text == "FM")
				{
					bufFM[i * 32 + 1] = 0;
				}
				else
				{
					for (int j = 0; j < 4; j++)
					{
						if (listFM.Items[i].SubItems[3].Text == cboxFMDemod.Items[j].ToString())
						{
							bufFM[i * 32 + 1] = (byte)(j + 1);
							break;
						}
					}
				}
				num = Convert.ToInt32(listFM.Items[i].SubItems[4].Text.Replace(".", ""));
				bufFM[i * 32 + 8] = (byte)((num & 0xFF00) >> 8);
				bufFM[i * 32 + 7] = (byte)((uint)num & 0xFFu);
				for (int j = 0; j < 7; j++)
				{
					if (listFM.Items[i].SubItems[5].Text == cboxFMStep.Items[j].ToString())
					{
						bufFM[i * 32 + 2] = (byte)j;
						break;
					}
				}
				for (int j = 0; j < 6; j++)
				{
					if (listFM.Items[i].SubItems[6].Text == cboxFMBW.Items[j].ToString())
					{
						bufFM[i * 32 + 3] = (byte)j;
						break;
					}
				}
				for (int j = 0; j < 6; j++)
				{
					if (listFM.Items[i].SubItems[7].Text == cboxFMATT.Items[j].ToString())
					{
						bufFM[i * 32 + 4] = (byte)j;
						break;
					}
				}
				num = Convert.ToInt32(listFM.Items[i].SubItems[8].Text);
				num += 32768;
				bufFM[i * 32 + 6] = (byte)((num & 0xFF00) >> 8);
				bufFM[i * 32 + 5] = (byte)((uint)num & 0xFFu);
				SaveFMCHName(i);
			}
			catch (Exception)
			{
				ClearSingleFMCH(i);
			}
		}

		public void SaveAllFMChannel()
		{
			for (int i = 0; i < 128; i++)
			{
				SaveSingleFM(i);
			}
		}

		public string CheckFreq(string s)
		{
			int num = 0;
			int length = 0;
			string text = "";
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] == '.')
				{
					num++;
					length = i;
				}
				else if (s[i] < '0' || s[i] > '9')
				{
					return "";
				}
			}
			if (num > 1)
			{
				return "";
			}
			int num2;
			if (num == 1)
			{
				text = s.Substring(0, length);
				num2 = Convert.ToInt32(text);
				if (num2 < 18 || (num2 >= 660 && num2 < 840) || num2 >= 1000)
				{
					return "";
				}
				text = s;
				if (num2 < 100)
				{
					if (text.Length == 9)
					{
						text = text.Substring(0, 8);
					}
					while (text.Length < 8)
					{
						text += "0";
					}
				}
				else
				{
					while (text.Length < 9)
					{
						text += "0";
					}
				}
				return text;
			}
			num2 = Convert.ToInt32(s);
			if (num2 < 18 || (num2 >= 660 && num2 < 840) || num2 >= 1000)
			{
				return "";
			}
			text = s + ".";
			if (num2 < 100)
			{
				while (text.Length < 8)
				{
					text += "0";
				}
			}
			else
			{
				while (text.Length < 9)
				{
					text += "0";
				}
			}
			return text;
		}

		public bool CheckSubaudio(string s)
		{
			if (s == "无" || s == "無" || s == "None")
			{
				return true;
			}
			if (s[0] != 'D')
			{
				if (s.Length < 2)
				{
					return false;
				}
				if (s.Length == 2 && (s[0] < '6' || s[0] > '9' || s[1] < '0' || s[1] > '9'))
				{
					return false;
				}
				if (s.Length == 3)
				{
					if (s[2] == '.' && (s[0] < '6' || s[0] > '9' || s[1] < '0' || s[1] > '9'))
					{
						return false;
					}
					if (s[2] != '.' && (s[0] < '0' || s[0] > '2' || s[1] < '0' || s[1] > '9' || s[2] < '0' || s[2] > '9'))
					{
						return false;
					}
				}
				if (s.Length == 4)
				{
					if (s[2] != '.' && s[3] != '.')
					{
						return false;
					}
					if (s[2] == '.' && (s[0] < '6' || s[0] > '9' || s[1] < '0' || s[1] > '9' || s[3] < '0' || s[3] > '9'))
					{
						return false;
					}
					if (s[3] == '.' && (s[0] < '0' || s[0] > '2' || s[1] < '0' || s[1] > '9' || s[2] < '0' || s[2] > '9'))
					{
						return false;
					}
				}
				if (s.Length == 5)
				{
					if (s[3] != '.')
					{
						return false;
					}
					if (s[0] < '0' || s[0] > '2' || s[1] < '0' || s[1] > '9' || s[2] < '0' || s[2] > '9' || s[4] < '0' || s[4] > '9')
					{
						return false;
					}
				}
				if (s.Length > 5)
				{
					return false;
				}
			}
			else
			{
				if (s.Length < 5)
				{
					return false;
				}
				if ((s[4] != 'N' && s[4] != 'I') || s[1] < '0' || s[1] > '7' || s[2] < '0' || s[2] > '7' || s[3] < '0' || s[3] > '7')
				{
					return false;
				}
			}
			return true;
		}

		public void PositionControl()
		{
			int num = Channelno - Topchannelno;
			int num2 = 0;
			string oSstm = GetOS.OSstm;
			num2 = ((oSstm == null || !(oSstm == "WindowsXP")) ? 24 : 20);
			txtRxFreq.SetBounds(51, num2 + num * 23, 90, 24);
			cboxRxSub.SetBounds(141, num2 + num * 23, 60, 23);
			txtTxFreq.SetBounds(201, num2 + num * 23, 90, 24);
			cboxTxSub.SetBounds(291, num2 + num * 23, 60, 23);
			cboxPower.SetBounds(351, num2 + num * 23, 50, 23);
			cboxBand.SetBounds(401, num2 + num * 23, 50, 23);
			cboxScan.SetBounds(451, num2 + num * 23, 50, 23);
			cboxTXPriority.SetBounds(501, num2 + num * 23, 80, 23);
			cboxScramble.SetBounds(581, num2 + num * 23, 50, 23);
			cboxTailTone.SetBounds(631, num2 + num * 23, 50, 23);
			cboxTOT.SetBounds(681, num2 + num * 23, 50, 23);
			cboxCTDCSelet.SetBounds(731, num2 + num * 23, 80, 23);
			textMuteCode.SetBounds(811, num2 + num * 23, 110, 24);
			textCHName.SetBounds(921, num2 + num * 23, 160, 24);
			cboxAMFM.SetBounds(1033, num2 + num * 23, 50, 23);
		}

		public void PositionZoneControl()
		{
			int num = ListZoneno - TopListZoneno;
			int num2 = 0;
			string oSstm = GetOS.OSstm;
			num2 = ((oSstm == null || !(oSstm == "WindowsXP")) ? 49 : 45);
			textZoneName.SetBounds(96, num2 + num * 23, 161, 24);
		}

		public void PositionFMControl()
		{
			int num = ListFMCHno - TopListFMCHno;
			int num2 = 0;
			string oSstm = GetOS.OSstm;
			num2 = ((oSstm == null || !(oSstm == "WindowsXP")) ? 50 : 46);
			cboxFMRange.SetBounds(91, num2 + num * 23, 160, 25);
			cboxFMDemod.SetBounds(251, num2 + num * 23, 100, 25);
			numFMFreq.SetBounds(351, num2 + num * 23, 100, 23);
			numSWFreq.SetBounds(351, num2 + num * 23, 100, 23);
			numMWFreq.SetBounds(351, num2 + num * 23, 100, 23);
			numLWFreq.SetBounds(351, num2 + num * 23, 100, 23);
			cboxFMStep.SetBounds(451, num2 + num * 23, 100, 25);
			cboxFMBW.SetBounds(551, num2 + num * 23, 100, 25);
			cboxFMATT.SetBounds(651, num2 + num * 23, 100, 25);
			numFMBFO.SetBounds(751, num2 + num * 23, 100, 23);
			txtFMCHAlias.SetBounds(851, num2 + num * 23, 160, 24);
		}

		public void PositionDTMFControl()
		{
			int num = ListDTMFno - TopListDTMFno;
			int num2 = 0;
			string oSstm = GetOS.OSstm;
			num2 = ((oSstm == null || !(oSstm == "WindowsXP")) ? 48 : 44);
			txtDTMFCode.SetBounds(286, num2 + num * 23, 339, 24);
		}

		public string SubaudioToList(string s)
		{
			if (s[0] == 'D')
			{
				return s;
			}
			if (s.Length == 2)
			{
				return s + ".0";
			}
			if (s.Length == 3)
			{
				if (s[2] == '.')
				{
					return s + "0";
				}
				return s + ".0";
			}
			if (s.Length == 4)
			{
				if (s[3] == '.')
				{
					return s + "0";
				}
				return s;
			}
			return s;
		}

		public int SaveSubaudio(string Subaudio, bool encodeflag)
		{
			int num = 0;
			try
			{
				if (Subaudio[0] != 'D')
				{
					num = Convert.ToInt32(Subaudio.Replace(".", ""));
					num &= 0xFFF;
					return num | 0x1000;
				}
				num = ((byte)Subaudio[1] - 48) * 64 + ((byte)Subaudio[2] - 48) * 8 + ((byte)Subaudio[3] - 48);
				num &= 0xFFF;
				if (Subaudio[4] == 'I')
				{
					return num | 0x3000;
				}
				return num | 0x2000;
			}
			catch (Exception)
			{
				return 0;
			}
		}

		public string SetSubaudio(byte[] Subaudio)
		{
			string text = "";
			int num = 0;
			num = Subaudio[0] & 0xF;
			num <<= 8;
			num += Subaudio[1];
			if ((Subaudio[0] & 0xF0) == 16)
			{
				return num / 10 + "." + num % 10;
			}
			if ((Subaudio[0] & 0xF0) == 32)
			{
				return DCS_NO[num] + "N";
			}
			if ((Subaudio[0] & 0x30) == 48)
			{
				return DCS_NO[num] + "I";
			}
			if (flgLanguage == 0)
			{
				return "无";
			}
			if (flgLanguage == 0)
			{
				return "無";
			}
			return "None";
		}

		public void SetChInfo(int chno)
		{
			int num = 0;
			byte[] array = new byte[2];
			if (bufAll[chno * 48 + 2] != 1)
			{
				ClearCHRow(chno);
			}
			else
			{
				listChannel.Items[chno].SubItems[16].Text = cboxAMFM.Items[bufAll[chno * 48]].ToString();
				num = bufAll[chno * 48 + 9];
				num <<= 8;
				num += bufAll[chno * 48 + 8];
				num <<= 8;
				num += bufAll[chno * 48 + 7];
				num <<= 8;
				num += bufAll[chno * 48 + 6];
				listChannel.Items[chno].SubItems[2].Text = num / 100000 + "." + (num % 100000).ToString("00000");
				num = bufAll[chno * 48 + 13];
				num <<= 8;
				num += bufAll[chno * 48 + 12];
				num <<= 8;
				num += bufAll[chno * 48 + 11];
				num <<= 8;
				num += bufAll[chno * 48 + 10];
				listChannel.Items[chno].SubItems[4].Text = num / 100000 + "." + (num % 100000).ToString("00000");
				array[0] = bufAll[chno * 48 + 5];
				array[1] = bufAll[chno * 48 + 4];
				listChannel.Items[chno].SubItems[3].Text = SetSubaudio(array);
				array[0] = bufAll[chno * 48 + 15];
				array[1] = bufAll[chno * 48 + 14];
				listChannel.Items[chno].SubItems[5].Text = SetSubaudio(array);
				num = bufAll[chno * 48 + 16];
				listChannel.Items[chno].SubItems[6].Text = cboxPower.Items[num].ToString();
				listChannel.Items[chno].SubItems[7].Text = cboxBand.Items[bufAll[chno * 48 + 3]].ToString();
				num = (bufAll[chno * 48 + 19] >> 7) & 1;
				listChannel.Items[chno].SubItems[8].Text = cboxScan.Items[num].ToString();
				listChannel.Items[chno].SubItems[9].Text = cboxTXPriority.Items[bufAll[chno * 48 + 17]].ToString();
				listChannel.Items[chno].SubItems[10].Text = cboxScramble.Items[bufAll[chno * 48 + 19] & 0xF].ToString();
				listChannel.Items[chno].SubItems[11].Text = cboxTailTone.Items[(bufAll[chno * 48 + 19] >> 4) & 7].ToString();
				listChannel.Items[chno].SubItems[12].Text = cboxTOT.Items[bufAll[chno * 48 + 18] & 0x1F].ToString();
				listChannel.Items[chno].SubItems[13].Text = cboxCTDCSelet.Items[(bufAll[chno * 48 + 18] >> 5) & 7].ToString();
				string text = "";
				num = bufAll[chno * 48 + 23];
				num <<= 8;
				num += bufAll[chno * 48 + 22];
				num <<= 8;
				num += bufAll[chno * 48 + 21];
				num <<= 8;
				text = (num + bufAll[chno * 48 + 20]).ToString("X8");
				listChannel.Items[chno].SubItems[14].Text = text;
				byte[] bytes = CopyArrayToString(bufAll, chno * 48 + 32, 16);
				bytes = Encoding.Convert(gbk, utf8, bytes);
				string @string = utf8.GetString(bytes);
				@string = @string.Replace("\0", "");
				listChannel.Items[chno].SubItems[15].Text = @string;
			}
			SetSelectList();
			ResetSelectedList();
		}

		private void ClearFMCH(int ch)
		{
			for (int i = 2; i < 10; i++)
			{
				listFM.Items[ch].SubItems[i].Text = "";
			}
		}

		public void SetFMChInfo(int chno)
		{
			int num = 0;
			if (bufFM[chno * 32 + 9] != 1)
			{
				ClearFMCH(chno);
				return;
			}
			listFM.Items[chno].SubItems[2].Text = cboxFMRange.Items[bufFM[chno * 32]].ToString();
			if (bufFM[chno * 32] == 0 || bufFM[chno * 32 + 1] == 0)
			{
				listFM.Items[chno].SubItems[3].Text = "FM";
			}
			else
			{
				listFM.Items[chno].SubItems[3].Text = cboxFMDemod.Items[bufFM[chno * 32 + 1] - 1].ToString();
			}
			num = bufFM[chno * 32 + 8];
			num <<= 8;
			num += bufFM[chno * 32 + 7];
			switch (bufFM[chno * 32])
			{
			case 0:
				listFM.Items[chno].SubItems[4].Text = num / 100 + "." + (num % 100).ToString("00");
				break;
			case 1:
				listFM.Items[chno].SubItems[4].Text = num / 1000 + "." + (num % 1000).ToString("000");
				break;
			case 2:
				listFM.Items[chno].SubItems[4].Text = num.ToString();
				break;
			case 3:
				listFM.Items[chno].SubItems[4].Text = num.ToString();
				break;
			}
			listFM.Items[chno].SubItems[5].Text = cboxFMStep.Items[bufFM[chno * 32 + 2]].ToString();
			listFM.Items[chno].SubItems[6].Text = cboxFMBW.Items[bufFM[chno * 32 + 3]].ToString();
			listFM.Items[chno].SubItems[7].Text = cboxFMATT.Items[bufFM[chno * 32 + 4]].ToString();
			num = bufFM[chno * 32 + 6];
			num <<= 8;
			num += bufFM[chno * 32 + 5];
			listFM.Items[chno].SubItems[8].Text = (num - 32768).ToString();
			byte[] bytes = CopyArrayToString(bufFM, chno * 32 + 16, 16);
			bytes = Encoding.Convert(gbk, utf8, bytes);
			string @string = utf8.GetString(bytes);
			@string = @string.Replace("\0", "");
			listFM.Items[chno].SubItems[9].Text = @string;
		}

		public void HideControl()
		{
			txtRxFreq.Visible = false;
			txtRxFreq.Text = "";
			cboxRxSub.Visible = false;
			cboxRxSub.SelectedIndex = 0;
			txtTxFreq.Visible = false;
			txtTxFreq.Text = "";
			cboxTxSub.Visible = false;
			cboxTxSub.SelectedIndex = 0;
			cboxPower.Visible = false;
			cboxPower.SelectedIndex = 0;
			cboxBand.Visible = false;
			cboxBand.SelectedIndex = 0;
			cboxScan.Visible = false;
			cboxScan.SelectedIndex = 0;
			cboxTXPriority.Visible = false;
			cboxTXPriority.SelectedIndex = 0;
			cboxScramble.Visible = false;
			cboxScramble.SelectedIndex = 0;
			cboxTailTone.Visible = false;
			cboxTailTone.SelectedIndex = 0;
			cboxTOT.Visible = false;
			cboxTOT.SelectedIndex = 0;
			cboxCTDCSelet.Visible = false;
			cboxCTDCSelet.SelectedIndex = 0;
			textMuteCode.Visible = false;
			textMuteCode.Text = "";
			textCHName.Visible = false;
			textCHName.Text = "";
			cboxAMFM.Visible = false;
			cboxAMFM.SelectedIndex = 0;
			textZoneName.Visible = false;
			textZoneName.Text = "";
			txtDTMFCode.Visible = false;
			txtDTMFCode.Text = "";
			cboxFMRange.Visible = false;
			cboxFMDemod.Visible = false;
			numFMFreq.Visible = false;
			numSWFreq.Visible = false;
			numMWFreq.Visible = false;
			numLWFreq.Visible = false;
			cboxFMStep.Visible = false;
			cboxFMBW.Visible = false;
			cboxFMATT.Visible = false;
			numFMBFO.Visible = false;
			txtFMCHAlias.Visible = false;
		}

		public void ClearCHRow(int channo)
		{
			for (int i = 2; i < 17; i++)
			{
				listChannel.Items[channo].SubItems[i].Text = "";
			}
		}

		public void InitZoneList()
		{
			for (int i = 0; i < 256; i++)
			{
				for (int j = 0; j < 200; j++)
				{
					bufZoneListRight[i, j] = 65535;
				}
			}
			listZone.SelectedIndices.Clear();
			listZone.SelectedIndices.Add(0);
			numSelectZoneList = 0;
			listZone.Items[numSelectZoneList].EnsureVisible();
			ListZoneChecked.SelectedIndices.Clear();
			ListZoneChecked.SelectedIndices.Add(0);
			numSelectedZoneCH = 0;
			ListZoneChecked.Items[numSelectedZoneCH].EnsureVisible();
			ListZoneUnChecked.SelectedIndices.Clear();
			ListZoneUnChecked.SelectedIndices.Add(0);
			numSelectZoneCH = 0;
			ListZoneUnChecked.Items[numSelectZoneCH].EnsureVisible();
		}

		public void DataToPanel(bool flag)
		{
			byte[] array = new byte[4096];
			byte[] array2 = new byte[4096];
			int num = 0;
			InitZoneList();
			if (flag)
			{
				for (int i = 0; i < 4096; i++)
				{
					array[i] = bufCFG[i];
				}
				for (int i = 0; i < 4096; i++)
				{
					array2[i] = bufFM[i];
				}
				for (int i = 0; i < 1024; i++)
				{
					SetChInfo(i);
				}
				for (int i = 0; i < 128; i++)
				{
					SetFMChInfo(i);
				}
				for (int i = 0; i < 256; i++)
				{
					byte[] bytes = CopyArrayToString(bufZone, i * 512 + 4, 16);
					bytes = Encoding.Convert(gbk, utf8, bytes);
					string @string = utf8.GetString(bytes);
					@string = @string.Replace("\0", "");
					listZone.Items[i].SubItems[2].Text = @string;
				}
			}
			else
			{
				for (int i = 0; i < bufZone.Length; i++)
				{
					bufZone[i] = byte.MaxValue;
				}
				for (int i = 0; i < bufClear.Length; i++)
				{
					bufClear[i] = byte.MaxValue;
				}
				for (int i = 0; i < 96; i++)
				{
					bufCFG[1024 + i] = bufVFOInit[i];
				}
				for (int i = 0; i < bufCFGInit.Length; i++)
				{
					array[i] = bufCFGInit[i];
				}
				for (int i = 0; i < 1024; i++)
				{
					ClearCHRow(i);
					ClearSingleCH(i);
				}
				for (int i = 0; i < 128; i++)
				{
					ClearFMCH(i);
					ClearSingleFMCH(i);
				}
				for (int i = 0; i < 256; i++)
				{
					listZone.Items[i].SubItems[2].Text = "Zone-" + (i + 1).ToString("000");
				}
			}
			SetVFOChInfo(0);
			SetVFOChInfo(1);
			for (int i = 0; i < 256; i++)
			{
				for (int j = 0; j < 200; j++)
				{
					bufZoneListRight[i, j] = bufZone[i * 512 + 20 + j * 2 + 1];
					bufZoneListRight[i, j] <<= 8;
					bufZoneListRight[i, j] += bufZone[i * 512 + 20 + j * 2];
				}
			}
			SetSelectList();
			ResetSelectedList();
			try
			{
				if (array[14] == 0)
				{
					chboxStartPIC.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxStartPIC.CheckState = CheckState.Checked;
				}
				if (array[15] == 0)
				{
					chboxStartBeep.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxStartBeep.CheckState = CheckState.Checked;
				}
				if (array[16] == 0)
				{
					chboxStartupLab.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxStartupLab.CheckState = CheckState.Checked;
				}
				numStartLine.Value = array[17];
				numStartColume.Value = array[18];
				if (array[19] == 0)
				{
					chboxStartPW.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxStartPW.CheckState = CheckState.Checked;
				}
				byte[] bytes2 = CopyArrayToString(array, 20, 16);
				bytes2 = Encoding.Convert(gbk, utf8, bytes2);
				string @string = utf8.GetString(bytes2);
				@string = @string.Replace("\0", "");
				txtStartPW.Text = @string;
				byte[] bytes3 = CopyArrayToString(array, 36, 32);
				bytes3 = Encoding.Convert(gbk, utf8, bytes3);
				@string = utf8.GetString(bytes3);
				@string = @string.Replace("\0", "");
				txtStart.Text = @string;
				byte[] bytes4 = CopyArrayToString(array, 68, 16);
				bytes4 = Encoding.Convert(gbk, utf8, bytes4);
				@string = utf8.GetString(bytes4);
				@string = @string.Replace("\0", "");
				txtName.Text = @string;
				cboxVoicePrompt.SelectedIndex = array[84];
				cboxKeyBeep.SelectedIndex = array[85];
				cboxKeyLock.SelectedIndex = array[86];
				cboxLockTimer.SelectedIndex = array[87];
				cboxLED.SelectedIndex = array[88];
				cboxLEDTimer.SelectedIndex = array[89];
				cboxTProtect.SelectedIndex = array[90];
				cboxSaveMode.SelectedIndex = array[91];
				cboxSaveStart.SelectedIndex = array[92];
				cboxMenuTimer.SelectedIndex = array[93];
				cboxDW.SelectedIndex = array[94];
				cboxTalkaround.SelectedIndex = array[95];
				cboxAlarmType.SelectedIndex = array[96];
				if (array[97] == 0)
				{
					chboxAPO.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxAPO.CheckState = CheckState.Checked;
				}
				num = array[101];
				num <<= 8;
				num += array[100];
				num <<= 8;
				num += array[99];
				num <<= 8;
				num += array[98];
				numHour.Value = num / 3600;
				numMinute.Value = num % 3600 / 60;
				numSecond.Value = num % 60;
				if (array[102] == 0)
				{
					chboxAPW.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxAPW.CheckState = CheckState.Checked;
				}
				num = array[106];
				num <<= 8;
				num += array[105];
				num <<= 8;
				num += array[104];
				num <<= 8;
				num += array[103];
				numWHour.Value = num / 3600;
				numWMinute.Value = num % 3600 / 60;
				numWSecond.Value = num % 60;
				cboxClock1.SelectedIndex = array[107];
				numHour1.Value = array[108];
				numMin1.Value = array[109];
				cboxClock2.SelectedIndex = array[110];
				numHour2.Value = array[111];
				numMin2.Value = array[112];
				cboxClock3.SelectedIndex = array[113];
				numHour3.Value = array[114];
				numMin3.Value = array[115];
				cboxClock4.SelectedIndex = array[116];
				numHour4.Value = array[117];
				numMin4.Value = array[118];
				cboxTXPri.SelectedIndex = array[119];
				cboxMainPTT.SelectedIndex = array[120];
				cboxStep.SelectedIndex = array[121];
				cboxMainRange.SelectedIndex = array[122];
				cboxWorkModeA.SelectedIndex = array[123];
				cboxDisModeA.SelectedIndex = array[124];
				numZoneOfA.Value = array[125] + 1;
				num = array[127];
				num <<= 8;
				num += array[126];
				numCHA.Value = num + 1;
				cboxWorkModeB.SelectedIndex = array[128];
				cboxDisModeB.SelectedIndex = array[129];
				numZoneOfB.Value = array[130] + 1;
				num = array[132];
				num <<= 8;
				num += array[131];
				numCHB.Value = num + 1;
				cboxLock1.SelectedIndex = array[133];
				num = array[135];
				num <<= 8;
				num += array[134];
				numStart1.Value = num;
				num = array[137];
				num <<= 8;
				num += array[136];
				numEnd1.Value = num;
				cboxLock2.SelectedIndex = array[138];
				num = array[140];
				num <<= 8;
				num += array[139];
				numStart2.Value = num;
				num = array[142];
				num <<= 8;
				num += array[141];
				numEnd2.Value = num;
				cboxLock3.SelectedIndex = array[143];
				num = array[145];
				num <<= 8;
				num += array[144];
				numStart3.Value = num;
				num = array[147];
				num <<= 8;
				num += array[146];
				numEnd3.Value = num;
				cboxLock4.SelectedIndex = array[148];
				num = array[150];
				num <<= 8;
				num += array[149];
				numStart4.Value = num;
				num = array[152];
				num <<= 8;
				num += array[151];
				numEnd4.Value = num;
				cboxScanDir.SelectedIndex = array[153];
				cboxScanMode.SelectedIndex = array[154];
				cboxScanReturn.SelectedIndex = array[155];
				cboxScanDwell.SelectedIndex = array[156];
				if (array[157] == 0)
				{
					chboxSPTT.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxSPTT.CheckState = CheckState.Checked;
				}
				cboxFS1S.SelectedIndex = array[158];
				cboxFS1L.SelectedIndex = array[159];
				cboxFS2S.SelectedIndex = array[160];
				cboxFS2L.SelectedIndex = array[161];
				cboxKeyAlarmS.SelectedIndex = array[162];
				cboxKeyAlarmL.SelectedIndex = array[163];
				cboxKey0.SelectedIndex = array[164];
				cboxKey1.SelectedIndex = array[165];
				cboxKey2.SelectedIndex = array[166];
				cboxKey3.SelectedIndex = array[167];
				cboxKey4.SelectedIndex = array[168];
				cboxKey5.SelectedIndex = array[169];
				cboxKey6.SelectedIndex = array[170];
				cboxKey7.SelectedIndex = array[171];
				cboxKey8.SelectedIndex = array[172];
				cboxKey9.SelectedIndex = array[173];
				cboxGPS.SelectedIndex = array[174];
				cboxGPSBaud.SelectedIndex = array[175];
				cboxUTC.SelectedIndex = array[176];
				if (array[181] == 0)
				{
					chboxBT.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxBT.CheckState = CheckState.Checked;
				}
				byte[] bytes5 = CopyArrayToString(array, 182, 16);
				bytes5 = Encoding.Convert(gbk, utf8, bytes5);
				@string = utf8.GetString(bytes5);
				@string = @string.Replace("\0", "");
				txtBTName.Text = @string;
				byte[] bytes6 = CopyArrayToString(array, 198, 16);
				bytes6 = Encoding.Convert(gbk, utf8, bytes6);
				@string = utf8.GetString(bytes6);
				@string = @string.Replace("\0", "");
				txtBTPin.Text = @string;
				if (array[214] == 0)
				{
					chboxBTPin.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxBTPin.CheckState = CheckState.Checked;
				}
				cboxBTMode.SelectedIndex = array[215];
				if (array[216] == 0)
				{
					chboxBTMIC.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxBTMIC.CheckState = CheckState.Checked;
				}
				if (array[217] == 0)
				{
					chboxBTSPK.CheckState = CheckState.Unchecked;
				}
				else
				{
					chboxBTSPK.CheckState = CheckState.Checked;
				}
				numBTMICGain.Value = array[218];
				numBTSPKGain.Value = array[219];
				numContrast.Value = array[220];
				num = array[222];
				num <<= 8;
				num += array[221];
				numTone.Value = num;
				numSQ.Value = array[223];
				numTXMIC.Value = array[226];
				numRXSPK.Value = array[227];
				numRXDAC.Value = array[228];
				numGlitch.Value = array[229];
				cboxTXStartBeep.SelectedIndex = array[230];
				cboxRogerBeep.SelectedIndex = array[231];
				cboxVOX.SelectedIndex = array[232];
				numVOXTH.Value = array[233];
				cboxVOXDelay.SelectedIndex = array[234];
				cboxDetectRange.SelectedIndex = array[235];
				cboxRelayDelay.SelectedIndex = array[236];
				numBrightness.Value = array[237];
				cboxNOAA.SelectedIndex = array[238];
				cboxFMStandby.SelectedIndex = array[239];
				numFMCH.Value = array[240] + 1;
				cbox6Or8.SelectedIndex = array[251];
				cboxRSSIRefresh.SelectedIndex = array[252];
				num = array[255];
				num <<= 8;
				num += array[254];
				numCWFreq.Value = num;
				cboxSendDelay.SelectedIndex = array[241];
				cboxSendDuration.SelectedIndex = array[242];
				cboxSendInterval.SelectedIndex = array[243];
				cboxSendMode.SelectedIndex = array[244];
				cboxSendSelect.SelectedIndex = array[245];
				cboxDTMFDis.SelectedIndex = array[246];
				numDTMFGain.Value = array[247];
				numDecodeTH.Value = array[248];
				cboxRemote.SelectedIndex = array[249];
				cboxCalTime.SelectedIndex = array[250];
				for (int i = 0; i < 20; i++)
				{
					num = array[271 + i * 16];
					if (num <= 14)
					{
						byte[] bytes7 = CopyArrayToString(array, 256 + i * 16, num);
						bytes7 = Encoding.Convert(gbk, utf8, bytes7);
						@string = utf8.GetString(bytes7);
						@string = @string.Replace("\0", "");
						listDTMF.Items[i].SubItems[3].Text = @string;
					}
					else
					{
						listDTMF.Items[i].SubItems[3].Text = "";
					}
				}
			}
			catch
			{
				if (flgLanguage == 0)
				{
					MessageBox.Show("数据异常!");
				}
				else if (flgLanguage == 1)
				{
					MessageBox.Show("數據異常!");
				}
				else
				{
					MessageBox.Show("Data Error!");
				}
			}
		}

		public byte CheckASCII(char asc)
		{
			if (asc >= '0' && asc <= '9')
			{
				return (byte)(asc - 48);
			}
			if (asc >= 'A' && asc <= 'F')
			{
				return (byte)(asc - 65 + 10);
			}
			if (asc >= 'a' && asc <= 'f')
			{
				return (byte)(asc - 97 + 10);
			}
			return 15;
		}

		public void SaveData()
		{
			int num = 0;
			bufCFG[12] = 205;
			bufCFG[13] = 171;
			if (chboxStartPIC.CheckState == CheckState.Checked)
			{
				bufCFG[14] = 1;
			}
			else
			{
				bufCFG[14] = 0;
			}
			if (chboxStartBeep.CheckState == CheckState.Checked)
			{
				bufCFG[15] = 1;
			}
			else
			{
				bufCFG[15] = 0;
			}
			if (chboxStartupLab.CheckState == CheckState.Checked)
			{
				bufCFG[16] = 1;
			}
			else
			{
				bufCFG[16] = 0;
			}
			bufCFG[17] = (byte)numStartLine.Value;
			bufCFG[18] = (byte)numStartColume.Value;
			if (chboxStartPW.CheckState == CheckState.Checked)
			{
				bufCFG[19] = 1;
			}
			else
			{
				bufCFG[19] = 0;
			}
			byte[] bytes = utf8.GetBytes(txtStartPW.Text);
			bytes = Encoding.Convert(utf8, gbk, bytes);
			if (bytes.Length <= 16)
			{
				for (int i = 0; i < bytes.Length; i++)
				{
					bufCFG[20 + i] = bytes[i];
				}
				for (int i = bytes.Length; i < 16; i++)
				{
					bufCFG[20 + i] = byte.MaxValue;
				}
			}
			else
			{
				for (int i = 0; i < 16; i++)
				{
					bufCFG[20 + i] = bytes[i];
				}
			}
			byte[] bytes2 = utf8.GetBytes(txtStart.Text);
			bytes2 = Encoding.Convert(utf8, gbk, bytes2);
			if (bytes2.Length <= 32)
			{
				for (int i = 0; i < bytes2.Length; i++)
				{
					bufCFG[36 + i] = bytes2[i];
				}
				for (int i = bytes2.Length; i < 32; i++)
				{
					bufCFG[36 + i] = byte.MaxValue;
				}
			}
			else
			{
				for (int i = 0; i < 32; i++)
				{
					bufCFG[36 + i] = bytes2[i];
				}
			}
			byte[] bytes3 = utf8.GetBytes(txtName.Text);
			bytes3 = Encoding.Convert(utf8, gbk, bytes3);
			if (bytes3.Length <= 16)
			{
				for (int i = 0; i < bytes3.Length; i++)
				{
					bufCFG[68 + i] = bytes3[i];
				}
				for (int i = bytes3.Length; i < 16; i++)
				{
					bufCFG[68 + i] = byte.MaxValue;
				}
			}
			else
			{
				for (int i = 0; i < 16; i++)
				{
					bufCFG[68 + i] = bytes3[i];
				}
			}
			bufCFG[84] = (byte)cboxVoicePrompt.SelectedIndex;
			bufCFG[85] = (byte)cboxKeyBeep.SelectedIndex;
			bufCFG[86] = (byte)cboxKeyLock.SelectedIndex;
			bufCFG[87] = (byte)cboxLockTimer.SelectedIndex;
			bufCFG[88] = (byte)cboxLED.SelectedIndex;
			bufCFG[89] = (byte)cboxLEDTimer.SelectedIndex;
			bufCFG[90] = (byte)cboxTProtect.SelectedIndex;
			bufCFG[91] = (byte)cboxSaveMode.SelectedIndex;
			bufCFG[92] = (byte)cboxSaveStart.SelectedIndex;
			bufCFG[93] = (byte)cboxMenuTimer.SelectedIndex;
			bufCFG[94] = (byte)cboxDW.SelectedIndex;
			bufCFG[95] = (byte)cboxTalkaround.SelectedIndex;
			bufCFG[96] = (byte)cboxAlarmType.SelectedIndex;
			if (chboxAPO.CheckState == CheckState.Checked)
			{
				bufCFG[97] = 1;
			}
			else
			{
				bufCFG[97] = 0;
			}
			num = (int)numHour.Value;
			num *= 60;
			num += (int)numMinute.Value;
			num *= 60;
			num += (int)numSecond.Value;
			bufCFG[98] = (byte)((uint)num & 0xFFu);
			bufCFG[99] = (byte)((uint)(num >> 8) & 0xFFu);
			bufCFG[100] = (byte)((uint)(num >> 16) & 0xFFu);
			bufCFG[101] = (byte)((uint)(num >> 24) & 0xFFu);
			if (chboxAPW.CheckState == CheckState.Checked)
			{
				bufCFG[102] = 1;
			}
			else
			{
				bufCFG[102] = 0;
			}
			num = (int)numWHour.Value;
			num *= 60;
			num += (int)numWMinute.Value;
			num *= 60;
			num += (int)numWSecond.Value;
			bufCFG[103] = (byte)((uint)num & 0xFFu);
			bufCFG[104] = (byte)((uint)(num >> 8) & 0xFFu);
			bufCFG[105] = (byte)((uint)(num >> 16) & 0xFFu);
			bufCFG[106] = (byte)((uint)(num >> 24) & 0xFFu);
			bufCFG[107] = (byte)cboxClock1.SelectedIndex;
			bufCFG[108] = (byte)numHour1.Value;
			bufCFG[109] = (byte)numMin1.Value;
			bufCFG[110] = (byte)cboxClock2.SelectedIndex;
			bufCFG[111] = (byte)numHour2.Value;
			bufCFG[112] = (byte)numMin2.Value;
			bufCFG[113] = (byte)cboxClock3.SelectedIndex;
			bufCFG[114] = (byte)numHour3.Value;
			bufCFG[115] = (byte)numMin3.Value;
			bufCFG[116] = (byte)cboxClock4.SelectedIndex;
			bufCFG[117] = (byte)numHour4.Value;
			bufCFG[118] = (byte)numMin4.Value;
			bufCFG[119] = (byte)cboxTXPri.SelectedIndex;
			bufCFG[120] = (byte)cboxMainPTT.SelectedIndex;
			bufCFG[121] = (byte)cboxStep.SelectedIndex;
			bufCFG[122] = (byte)cboxMainRange.SelectedIndex;
			bufCFG[123] = (byte)cboxWorkModeA.SelectedIndex;
			bufCFG[124] = (byte)cboxDisModeA.SelectedIndex;
			bufCFG[125] = (byte)(numZoneOfA.Value - 1m);
			num = (int)(numCHA.Value - 1m);
			bufCFG[126] = (byte)((uint)num & 0xFFu);
			bufCFG[127] = (byte)(num >> 8);
			bufCFG[128] = (byte)cboxWorkModeB.SelectedIndex;
			bufCFG[129] = (byte)cboxDisModeB.SelectedIndex;
			bufCFG[130] = (byte)(numZoneOfB.Value - 1m);
			num = (int)(numCHB.Value - 1m);
			bufCFG[131] = (byte)((uint)num & 0xFFu);
			bufCFG[132] = (byte)(num >> 8);
			bufCFG[133] = (byte)cboxLock1.SelectedIndex;
			num = (int)numStart1.Value;
			bufCFG[134] = (byte)((uint)num & 0xFFu);
			bufCFG[135] = (byte)(num >> 8);
			num = (int)numEnd1.Value;
			bufCFG[136] = (byte)((uint)num & 0xFFu);
			bufCFG[137] = (byte)(num >> 8);
			bufCFG[138] = (byte)cboxLock2.SelectedIndex;
			num = (int)numStart2.Value;
			bufCFG[139] = (byte)((uint)num & 0xFFu);
			bufCFG[140] = (byte)(num >> 8);
			num = (int)numEnd2.Value;
			bufCFG[141] = (byte)((uint)num & 0xFFu);
			bufCFG[142] = (byte)(num >> 8);
			bufCFG[143] = (byte)cboxLock3.SelectedIndex;
			num = (int)numStart3.Value;
			bufCFG[144] = (byte)((uint)num & 0xFFu);
			bufCFG[145] = (byte)(num >> 8);
			num = (int)numEnd3.Value;
			bufCFG[146] = (byte)((uint)num & 0xFFu);
			bufCFG[147] = (byte)(num >> 8);
			bufCFG[148] = (byte)cboxLock4.SelectedIndex;
			num = (int)numStart4.Value;
			bufCFG[149] = (byte)((uint)num & 0xFFu);
			bufCFG[150] = (byte)(num >> 8);
			num = (int)numEnd4.Value;
			bufCFG[151] = (byte)((uint)num & 0xFFu);
			bufCFG[152] = (byte)(num >> 8);
			bufCFG[153] = (byte)cboxScanDir.SelectedIndex;
			bufCFG[154] = (byte)cboxScanMode.SelectedIndex;
			bufCFG[155] = (byte)cboxScanReturn.SelectedIndex;
			bufCFG[156] = (byte)cboxScanDwell.SelectedIndex;
			if (chboxSPTT.CheckState == CheckState.Checked)
			{
				bufCFG[157] = 1;
			}
			else
			{
				bufCFG[157] = 0;
			}
			bufCFG[158] = (byte)cboxFS1S.SelectedIndex;
			bufCFG[159] = (byte)cboxFS1L.SelectedIndex;
			bufCFG[160] = (byte)cboxFS2S.SelectedIndex;
			bufCFG[161] = (byte)cboxFS2L.SelectedIndex;
			bufCFG[162] = (byte)cboxKeyAlarmS.SelectedIndex;
			bufCFG[163] = (byte)cboxKeyAlarmL.SelectedIndex;
			bufCFG[164] = (byte)cboxKey0.SelectedIndex;
			bufCFG[165] = (byte)cboxKey1.SelectedIndex;
			bufCFG[166] = (byte)cboxKey2.SelectedIndex;
			bufCFG[167] = (byte)cboxKey3.SelectedIndex;
			bufCFG[168] = (byte)cboxKey4.SelectedIndex;
			bufCFG[169] = (byte)cboxKey5.SelectedIndex;
			bufCFG[170] = (byte)cboxKey6.SelectedIndex;
			bufCFG[171] = (byte)cboxKey7.SelectedIndex;
			bufCFG[172] = (byte)cboxKey8.SelectedIndex;
			bufCFG[173] = (byte)cboxKey9.SelectedIndex;
			bufCFG[174] = (byte)cboxGPS.SelectedIndex;
			bufCFG[175] = (byte)cboxGPSBaud.SelectedIndex;
			bufCFG[176] = (byte)cboxUTC.SelectedIndex;
			bufCFG[177] = 0;
			bufCFG[178] = 0;
			num = 0;
			bufCFG[179] = (byte)((uint)num & 0xFFu);
			bufCFG[180] = (byte)(num >> 8);
			if (chboxBT.CheckState == CheckState.Checked)
			{
				bufCFG[181] = 1;
			}
			else
			{
				bufCFG[181] = 0;
			}
			byte[] bytes4 = utf8.GetBytes(txtBTName.Text);
			bytes4 = Encoding.Convert(utf8, gbk, bytes4);
			if (bytes4.Length <= 16)
			{
				for (int i = 0; i < bytes4.Length; i++)
				{
					bufCFG[182 + i] = bytes4[i];
				}
				for (int i = bytes4.Length; i < 16; i++)
				{
					bufCFG[182 + i] = byte.MaxValue;
				}
			}
			else
			{
				for (int i = 0; i < 16; i++)
				{
					bufCFG[182 + i] = bytes4[i];
				}
			}
			byte[] bytes5 = utf8.GetBytes(txtBTPin.Text);
			bytes5 = Encoding.Convert(utf8, gbk, bytes5);
			if (bytes5.Length <= 16)
			{
				for (int i = 0; i < bytes5.Length; i++)
				{
					bufCFG[198 + i] = bytes5[i];
				}
				for (int i = bytes5.Length; i < 16; i++)
				{
					bufCFG[198 + i] = byte.MaxValue;
				}
			}
			else
			{
				for (int i = 0; i < 16; i++)
				{
					bufCFG[198 + i] = bytes5[i];
				}
			}
			if (chboxBTPin.CheckState == CheckState.Checked)
			{
				bufCFG[214] = 1;
			}
			else
			{
				bufCFG[214] = 0;
			}
			bufCFG[215] = (byte)cboxBTMode.SelectedIndex;
			if (chboxBTMIC.CheckState == CheckState.Checked)
			{
				bufCFG[216] = 1;
			}
			else
			{
				bufCFG[216] = 0;
			}
			if (chboxBTSPK.CheckState == CheckState.Checked)
			{
				bufCFG[217] = 1;
			}
			else
			{
				bufCFG[217] = 0;
			}
			bufCFG[218] = (byte)numBTMICGain.Value;
			bufCFG[219] = (byte)numBTSPKGain.Value;
			bufCFG[220] = (byte)numContrast.Value;
			num = (int)numTone.Value;
			bufCFG[221] = (byte)((uint)num & 0xFFu);
			bufCFG[222] = (byte)(num >> 8);
			bufCFG[223] = (byte)numSQ.Value;
			bufCFG[224] = 0;
			bufCFG[225] = 0;
			bufCFG[226] = (byte)numTXMIC.Value;
			bufCFG[227] = (byte)numRXSPK.Value;
			bufCFG[228] = (byte)numRXDAC.Value;
			bufCFG[229] = (byte)numGlitch.Value;
			bufCFG[230] = (byte)cboxTXStartBeep.SelectedIndex;
			bufCFG[231] = (byte)cboxRogerBeep.SelectedIndex;
			bufCFG[232] = (byte)cboxVOX.SelectedIndex;
			bufCFG[233] = (byte)numVOXTH.Value;
			bufCFG[234] = (byte)cboxVOXDelay.SelectedIndex;
			bufCFG[235] = (byte)cboxDetectRange.SelectedIndex;
			bufCFG[236] = (byte)cboxRelayDelay.SelectedIndex;
			bufCFG[237] = (byte)numBrightness.Value;
			bufCFG[238] = (byte)cboxNOAA.SelectedIndex;
			bufCFG[239] = (byte)cboxFMStandby.SelectedIndex;
			bufCFG[240] = (byte)(numFMCH.Value - 1m);
			bufCFG[241] = (byte)cboxSendDelay.SelectedIndex;
			bufCFG[242] = (byte)cboxSendDuration.SelectedIndex;
			bufCFG[243] = (byte)cboxSendInterval.SelectedIndex;
			bufCFG[244] = (byte)cboxSendMode.SelectedIndex;
			bufCFG[245] = (byte)cboxSendSelect.SelectedIndex;
			bufCFG[246] = (byte)cboxDTMFDis.SelectedIndex;
			bufCFG[247] = (byte)numDTMFGain.Value;
			bufCFG[248] = (byte)numDecodeTH.Value;
			bufCFG[249] = (byte)cboxRemote.SelectedIndex;
			bufCFG[250] = (byte)cboxCalTime.SelectedIndex;
			for (int i = 0; i < 20; i++)
			{
				byte[] bytes6 = utf8.GetBytes(listDTMF.Items[i].SubItems[3].Text);
				bytes6 = Encoding.Convert(utf8, gbk, bytes6);
				if (bytes6.Length <= 14)
				{
					for (int j = 0; j < bytes6.Length; j++)
					{
						bufCFG[256 + i * 16 + j] = bytes6[j];
					}
					for (int j = bytes6.Length; j < 16; j++)
					{
						bufCFG[256 + i * 16 + j] = byte.MaxValue;
					}
					bufCFG[256 + i * 16 + 15] = (byte)bytes6.Length;
				}
				else
				{
					for (int j = 0; j < 14; j++)
					{
						bufCFG[256 + i * 16 + j] = bytes6[j];
					}
					bufCFG[256 + i * 16 + 15] = 14;
				}
			}
			bufCFG[251] = (byte)cbox6Or8.SelectedIndex;
			bufCFG[252] = (byte)cboxRSSIRefresh.SelectedIndex;
			bufCFG[253] = 0;
			num = (int)numCWFreq.Value;
			bufCFG[254] = (byte)((uint)num & 0xFFu);
			bufCFG[255] = (byte)(num >> 8);
			for (int i = 0; i < 256; i++)
			{
				byte[] bytes7 = utf8.GetBytes(listZone.Items[i].SubItems[2].Text);
				bytes7 = Encoding.Convert(utf8, gbk, bytes7);
				if (bytes7.Length <= 16)
				{
					for (int j = 0; j < bytes7.Length; j++)
					{
						bufZone[i * 512 + 4 + j] = bytes7[j];
					}
					for (int j = bytes7.Length; j < 16; j++)
					{
						bufZone[i * 512 + 4 + j] = byte.MaxValue;
					}
				}
				else
				{
					for (int j = 0; j < 16; j++)
					{
						bufZone[i * 512 + 4 + j] = bytes7[j];
					}
				}
				num = 0;
				for (int j = 0; j < 200; j++)
				{
					if (bufZoneListRight[i, j] < 1024)
					{
						num++;
					}
					bufZone[i * 512 + 20 + j * 2] = (byte)((uint)bufZoneListRight[i, j] & 0xFFu);
					bufZone[i * 512 + 20 + j * 2 + 1] = (byte)(bufZoneListRight[i, j] >> 8);
				}
				bufZone[i * 512] = (byte)((uint)num & 0xFFu);
				bufZone[i * 512 + 1] = (byte)((uint)num & 0xFFu);
			}
			SaveAllFMChannel();
			SaveAllChannel();
			SaveVFO(0);
			SaveVFO(1);
		}

		public void DrawCHList(int no)
		{
			for (int i = 0; i < no - 2; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add((i + 1).ToString());
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listChannel.Items.Add(listViewItem);
			}
			for (int i = 0; i < 2; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add("VFO-" + (char)(65 + i));
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listChannel.Items.Add(listViewItem);
			}
			for (int i = 0; i < no; i++)
			{
				if (i % 2 == 0)
				{
					listChannel.Items[i].BackColor = Color.LemonChiffon;
				}
			}
		}

		public void DrawAnalogList(int no, ListView list)
		{
			for (int i = 0; i < no; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add((i + 1).ToString());
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				list.Items.Add(listViewItem);
			}
			for (int i = 0; i < no; i++)
			{
				if (i % 2 == 0)
				{
					list.Items[i].BackColor = Color.LemonChiffon;
				}
			}
		}

		public void DrawDigitalList(int no, ListView list)
		{
			for (int i = 0; i < no; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add((i + 1).ToString());
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				list.Items.Add(listViewItem);
			}
			for (int i = 0; i < no; i++)
			{
				if (i % 2 == 0)
				{
					list.Items[i].BackColor = Color.LemonChiffon;
				}
			}
		}

		public void DrawZoneList(int no)
		{
			for (int i = 0; i < no; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add((i + 1).ToString());
				listViewItem.SubItems.Add("Zone-" + (i + 1).ToString("000"));
				listZone.Items.Add(listViewItem);
			}
			for (int i = 0; i < no; i++)
			{
				if (i % 2 == 0)
				{
					listZone.Items[i].BackColor = Color.LemonChiffon;
				}
			}
		}

		public void DrawCheckZoneCHList(int no, ListView list)
		{
			for (int i = 0; i < no; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add((i + 1).ToString());
				listViewItem.SubItems.Add("");
				list.Items.Add(listViewItem);
			}
			for (int i = 0; i < no; i++)
			{
				if (i % 2 == 0)
				{
					list.Items[i].BackColor = Color.LemonChiffon;
				}
			}
		}

		public void DrawFMList(int no)
		{
			for (int i = 0; i < no; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add((i + 1).ToString());
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listViewItem.SubItems.Add("");
				listFM.Items.Add(listViewItem);
			}
			for (int i = 0; i < no; i++)
			{
				if (i % 2 == 0)
				{
					listFM.Items[i].BackColor = Color.LemonChiffon;
				}
			}
		}

		public void DrawDTMFList(int no)
		{
			for (int i = 0; i < no; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.ImageIndex = i;
				listViewItem.Text = "subitem" + i;
				listViewItem.SubItems.Add((i + 1).ToString());
				listViewItem.SubItems.Add("DTMF-" + (i + 1));
				listViewItem.SubItems.Add("");
				listDTMF.Items.Add(listViewItem);
			}
			for (int i = 0; i < no; i++)
			{
				if (i % 2 == 0)
				{
					listDTMF.Items[i].BackColor = Color.LemonChiffon;
				}
			}
		}

		public MainForm()
		{
			InitializeComponent();
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
			SourPic = new Bitmap(Pic_Startup_2.Image);
			Init1 = new Bitmap(Image.ResizeImage(SourPic, 560, 280, 0));
			Pic_Startup_2.Image = Init1;
			Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
			Pic_Startup.Image = Init2;
			DrawCHList(1026);
			DrawZoneList(256);
			DrawCheckZoneCHList(1024, ListZoneUnChecked);
			DrawCheckZoneCHList(200, ListZoneChecked);
			DrawFMList(128);
			DrawDTMFList(20);
			listChannel.DoubleBufferedListView(flag: true);
			listZone.DoubleBufferedListView(flag: true);
			ListZoneUnChecked.DoubleBufferedListView(flag: true);
			ListZoneChecked.DoubleBufferedListView(flag: true);
			listFM.DoubleBufferedListView(flag: true);
			listDTMF.DoubleBufferedListView(flag: true);
			InitZoneList();
			HideControl();
			try
			{
				strPort = ReadFromRegistry("UV98 Comm");
			}
			catch
			{
				strPort = "COM1";
			}
			labCom.Text = strPort;
			try
			{
				flgLanguage = Convert.ToByte(ReadFromRegistry("UV98 Language"));
			}
			catch
			{
				flgLanguage = 0;
			}
			DataToPanel(flag: false);
			switch (flgLanguage)
			{
			case 0:
				mbtnCN_Click(sender, e);
				break;
			case 1:
				mbtnCNT_Click(sender, e);
				break;
			case 2:
				mbtnEN_Click(sender, e);
				break;
			}
			try
			{
				Comm.PortName = strPort;
				Comm.BaudRate = 115200;
				Comm.DtrEnable = true;
				Comm.Open();
				Comm.Close();
				labCom.Text = strPort;
			}
			catch (Exception)
			{
				labCom.Text = "      ";
			}
			txtOld_TextChanged(sender, e);
			txtNew_TextChanged(sender, e);
		}

		private void mbtnNew_Click(object sender, EventArgs e)
		{
			NewFileForm newFileForm = new NewFileForm(this);
			newFileForm.ShowDialog();
			base.TopMost = false;
		}

		private void tbtnNew_Click(object sender, EventArgs e)
		{
			mbtnNew_Click(sender, e);
		}

		private void mbtnOpen_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Untitled(*.88dat)|*.88dat";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				FileStream fileStream = new FileStream(openFileDialog.FileName, FileMode.Open);
				fileStream.Read(bufCFG, 0, bufCFG.Length);
				fileStream.Read(bufAll, 0, bufAll.Length);
				fileStream.Read(bufFM, 0, bufFM.Length);
				fileStream.Read(bufTime, 0, bufTime.Length);
				fileStream.Read(bufZone, 0, bufZone.Length);
				DataToPanel(flag: true);
				fileStream.Close();
				fileStream.Dispose();
			}
			openFileDialog.Dispose();
		}

		private void tbtnOpen_Click(object sender, EventArgs e)
		{
			mbtnOpen_Click(sender, e);
		}

		private void mbtnSave_Click(object sender, EventArgs e)
		{
			SaveData();
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "Untitled(*.88dat)|*.88dat";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				FileStream fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create);
				fileStream.Write(bufCFG, 0, bufCFG.Length);
				fileStream.Write(bufAll, 0, bufAll.Length);
				fileStream.Write(bufFM, 0, bufFM.Length);
				fileStream.Write(bufTime, 0, bufTime.Length);
				fileStream.Write(bufZone, 0, bufZone.Length);
				fileStream.Close();
				fileStream.Dispose();
			}
			saveFileDialog.Dispose();
		}

		private void tbtnSave_Click(object sender, EventArgs e)
		{
			mbtnSave_Click(sender, e);
		}

		private void mbtnExit_Click(object sender, EventArgs e)
		{
			Close();
			Dispose();
		}

		private void mbtnRead_Click(object sender, EventArgs e)
		{
			try
			{
				Comm.Open();
				Comm.Close();
				tabControl1.SelectedIndex = 0;
				FormRead = new ReadForm(this);
				FormRead.ShowDialog();
				base.TopMost = false;
			}
			catch (Exception)
			{
				if (flgLanguage == 0)
				{
					MessageBox.Show("端口打开失败！");
				}
				else if (flgLanguage == 1)
				{
					MessageBox.Show("端口打開失敗！");
				}
				else
				{
					MessageBox.Show("Port Error!");
				}
			}
		}

		private void tbtnRead_Click(object sender, EventArgs e)
		{
			mbtnRead_Click(sender, e);
		}

		private void mbtnWrite_Click(object sender, EventArgs e)
		{
			SaveData();
			if (flagFollow1)
			{
				imageToByte();
			}
			try
			{
				Comm.Open();
				Comm.Close();
				FormWrite = new WriteForm(this);
				FormWrite.ShowDialog();
				base.TopMost = false;
			}
			catch (Exception)
			{
				if (flgLanguage == 0)
				{
					MessageBox.Show("端口打开失败！");
				}
				else if (flgLanguage == 1)
				{
					MessageBox.Show("端口打開失敗！");
				}
				else
				{
					MessageBox.Show("Port Error!");
				}
			}
		}

		private void tbtnWrite_Click(object sender, EventArgs e)
		{
			mbtnWrite_Click(sender, e);
		}

		private void mbtnPort_Click(object sender, EventArgs e)
		{
			PortForm portForm = new PortForm(this);
			portForm.ShowDialog();
			base.TopMost = false;
		}

		private void tbtnPort_Click(object sender, EventArgs e)
		{
			mbtnPort_Click(sender, e);
		}

		private void txtName_TextChanged(object sender, EventArgs e)
		{
			int num = 0;
			for (int i = 0; i < txtName.Text.Length; i++)
			{
				num = ((txtName.Text[i] <= '~' && txtName.Text[i] >= ' ') ? (num + 1) : (num + 2));
				if (num > 16)
				{
					txtName.Text = txtName.Text.Substring(0, i);
					txtName.Select(i, 0);
					break;
				}
			}
		}

		public void ChangeLanguage()
		{
			mbtnFile.Text = MENU_FILE[flgLanguage];
			mbtnNew.Text = MENU_NEW[flgLanguage];
			mbtnOpen.Text = MENU_OPEN[flgLanguage];
			mbtnSave.Text = MENU_SAVE[flgLanguage];
			mbtnExit.Text = MENU_EXIT[flgLanguage];
			mbtnProgram.Text = MENU_PROGRAM[flgLanguage];
			mbtnRead.Text = MENU_READ[flgLanguage];
			mbtnWrite.Text = MENU_WRITE[flgLanguage];
			mbtnPort.Text = MENU_PORT[flgLanguage];
			mbtnLanguage.Text = MENU_LANGUAGE[flgLanguage];
			mbtnHelp.Text = MENU_HELP[flgLanguage];
			mbtnAbout.Text = MENU_ABOUT[flgLanguage];
			tbtnNew.Text = MENU_NEW[flgLanguage];
			tbtnOpen.Text = MENU_OPEN[flgLanguage];
			tbtnSave.Text = MENU_SAVE[flgLanguage];
			tbtnRead.Text = MENU_READ[flgLanguage];
			tbtnWrite.Text = MENU_WRITE[flgLanguage];
			tbtnPort.Text = MENU_PORT[flgLanguage];
			tbtnAbout.Text = MENU_ABOUT[flgLanguage];
			labPort.Text = MENU_COMM[flgLanguage];
			tabPage1.Text = TAB_DEVICE[flgLanguage];
			tabPage3.Text = TAB_POWERON[flgLanguage];
			tabPage4.Text = TAB_BASIC_1[flgLanguage];
			tabPage5.Text = TAB_BASIC_2[flgLanguage];
			tabPage6.Text = TAB_KEY[flgLanguage];
			tabPage7.Text = TAB_CH[flgLanguage];
			tabPage8.Text = TAB_ZONE[flgLanguage];
			tabPage9.Text = TAB_FM[flgLanguage];
			tabPage10.Text = TAB_DTMF[flgLanguage];
			tabPage11.Text = TAB_TIME[flgLanguage];
			tabPage12.Text = TAB_EXTEND[flgLanguage];
			tabPage14.Text = "GPS";
			GrpRange.Text = GRP_RANGE[flgLanguage];
			GrpLockRange.Text = GRP_LOCKRANGE[flgLanguage];
			GrpID.Text = GRP_NAME_ID[flgLanguage];
			GrpPW.Text = GRP_PASSWORD[flgLanguage];
			GrpPicture.Text = GRP_PICTURE[flgLanguage];
			GrpPowerOn.Text = GRP_PWRON[flgLanguage];
			GrpBasic_1.Text = GRP_BASIC_1[flgLanguage];
			GrpBasic_2.Text = GRP_BASIC_2[flgLanguage];
			GrpFuncKey.Text = GRP_FUNC_KEY[flgLanguage];
			GrpNumKey.Text = GRP_NUM_KEY[flgLanguage];
			GrpZone.Text = GRP_ZONE[flgLanguage];
			GrpSelectCH.Text = GRP_SELECTCH[flgLanguage];
			GrpFM.Text = GRP_FM[flgLanguage];
			GrpFMFreq.Text = GRP_FMFREQ[flgLanguage];
			GrpDTMFSet.Text = GRP_DTMF_SETTING[flgLanguage];
			GrpDTMFCode.Text = GRP_DTMF_CODE[flgLanguage];
			GrpAPO.Text = GRP_APO[flgLanguage];
			GrpAWU.Text = GRP_AWU[flgLanguage];
			GrpAlarm1.Text = GRP_ALARM_1[flgLanguage];
			GrpAlarm2.Text = GRP_ALARM_2[flgLanguage];
			GrpAlarm3.Text = GRP_ALARM_3[flgLanguage];
			GrpAlarm4.Text = GRP_ALARM_4[flgLanguage];
			GrpBT.Text = GRP_BT[flgLanguage];
			BtnOpenPIC.Text = BUTTON_IMPORT[flgLanguage];
			BtnWritePIC.Text = BUTTON_WRITE[flgLanguage];
			btnAddCH.Text = BUTTON_ADD[flgLanguage];
			btnRemoveCH.Text = BUTTON_REMOVE[flgLanguage];
			btnCalTime.Text = BUTTON_CALTIME[flgLanguage];
			chboxWRLogo.Text = CHBOX_FOLLOWWRITE[flgLanguage];
			int num = 0;
			num = cboxLock1.SelectedIndex;
			cboxLock1.Items[0] = CFG_LOCKRANGE[flgLanguage * 3];
			cboxLock1.Items[1] = CFG_LOCKRANGE[1 + flgLanguage * 3];
			cboxLock1.Items[2] = CFG_LOCKRANGE[2 + flgLanguage * 3];
			cboxLock1.SelectedIndex = num;
			num = cboxLock2.SelectedIndex;
			cboxLock2.Items[0] = CFG_LOCKRANGE[flgLanguage * 3];
			cboxLock2.Items[1] = CFG_LOCKRANGE[1 + flgLanguage * 3];
			cboxLock2.Items[2] = CFG_LOCKRANGE[2 + flgLanguage * 3];
			cboxLock2.SelectedIndex = num;
			num = cboxLock3.SelectedIndex;
			cboxLock3.Items[0] = CFG_LOCKRANGE[flgLanguage * 3];
			cboxLock3.Items[1] = CFG_LOCKRANGE[1 + flgLanguage * 3];
			cboxLock3.Items[2] = CFG_LOCKRANGE[2 + flgLanguage * 3];
			cboxLock3.SelectedIndex = num;
			num = cboxLock4.SelectedIndex;
			cboxLock4.Items[0] = CFG_LOCKRANGE[flgLanguage * 3];
			cboxLock4.Items[1] = CFG_LOCKRANGE[1 + flgLanguage * 3];
			cboxLock4.Items[2] = CFG_LOCKRANGE[2 + flgLanguage * 3];
			cboxLock4.SelectedIndex = num;
			num = cboxTProtect.SelectedIndex;
			cboxTProtect.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxTProtect.SelectedIndex = num;
			num = cboxVoicePrompt.SelectedIndex;
			cboxVoicePrompt.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxVoicePrompt.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxVoicePrompt.SelectedIndex = num;
			num = cboxKeyBeep.SelectedIndex;
			cboxKeyBeep.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxKeyBeep.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxKeyBeep.SelectedIndex = num;
			num = cboxKeyLock.SelectedIndex;
			cboxKeyLock.Items[0] = CFG_LOCK[flgLanguage * 2];
			cboxKeyLock.Items[1] = CFG_LOCK[1 + flgLanguage * 2];
			cboxKeyLock.SelectedIndex = num;
			num = cboxLockTimer.SelectedIndex;
			cboxLockTimer.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxLockTimer.SelectedIndex = num;
			num = cboxLEDTimer.SelectedIndex;
			cboxLEDTimer.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxLEDTimer.SelectedIndex = num;
			num = cboxLED.SelectedIndex;
			cboxLED.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxLED.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxLED.SelectedIndex = num;
			num = cboxSaveMode.SelectedIndex;
			cboxSaveMode.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxSaveMode.SelectedIndex = num;
			num = cboxMenuTimer.SelectedIndex;
			cboxMenuTimer.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxMenuTimer.SelectedIndex = num;
			num = cboxScanMode.SelectedIndex;
			cboxScanMode.Items[0] = CFG_SCANMODE[flgLanguage * 3];
			cboxScanMode.Items[1] = CFG_SCANMODE[1 + flgLanguage * 3];
			cboxScanMode.Items[2] = CFG_SCANMODE[2 + flgLanguage * 3];
			cboxScanMode.SelectedIndex = num;
			num = cboxScanDir.SelectedIndex;
			cboxScanDir.Items[0] = CFG_SCANDIR[flgLanguage * 2];
			cboxScanDir.Items[1] = CFG_SCANDIR[1 + flgLanguage * 2];
			cboxScanDir.SelectedIndex = num;
			num = cboxScanReturn.SelectedIndex;
			cboxScanReturn.Items[0] = CFG_SCANCH[flgLanguage * 2];
			cboxScanReturn.Items[1] = CFG_SCANCH[1 + flgLanguage * 2];
			cboxScanReturn.SelectedIndex = num;
			num = cboxAlarmType.SelectedIndex;
			cboxAlarmType.Items[0] = CFG_ALARMTYPE[flgLanguage * 3];
			cboxAlarmType.Items[1] = CFG_ALARMTYPE[1 + flgLanguage * 3];
			cboxAlarmType.Items[2] = CFG_ALARMTYPE[2 + flgLanguage * 3];
			cboxAlarmType.SelectedIndex = num;
			num = cboxTXPri.SelectedIndex;
			cboxTXPri.Items[0] = CFG_TXPRI[flgLanguage * 2];
			cboxTXPri.Items[1] = CFG_TXPRI[1 + flgLanguage * 2];
			cboxTXPri.SelectedIndex = num;
			num = cboxMainPTT.SelectedIndex;
			cboxMainPTT.Items[0] = CFG_MAINPTT[flgLanguage * 2];
			cboxMainPTT.Items[1] = CFG_MAINPTT[1 + flgLanguage * 2];
			cboxMainPTT.SelectedIndex = num;
			num = cboxTalkaround.SelectedIndex;
			cboxTalkaround.Items[0] = CFG_TALKAROUND[flgLanguage * 3];
			cboxTalkaround.Items[1] = CFG_TALKAROUND[1 + flgLanguage * 3];
			cboxTalkaround.Items[2] = CFG_TALKAROUND[2 + flgLanguage * 3];
			cboxTalkaround.SelectedIndex = num;
			num = cboxDW.SelectedIndex;
			cboxDW.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxDW.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxDW.SelectedIndex = num;
			num = cboxDW.SelectedIndex;
			cboxDW.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxDW.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxDW.SelectedIndex = num;
			num = cboxWorkModeA.SelectedIndex;
			cboxWorkModeA.Items[0] = CFG_WORKMODE[flgLanguage * 3];
			cboxWorkModeA.Items[1] = CFG_WORKMODE[1 + flgLanguage * 3];
			cboxWorkModeA.Items[2] = CFG_WORKMODE[2 + flgLanguage * 3];
			cboxWorkModeA.SelectedIndex = num;
			num = cboxWorkModeB.SelectedIndex;
			cboxWorkModeB.Items[0] = CFG_WORKMODE[flgLanguage * 3];
			cboxWorkModeB.Items[1] = CFG_WORKMODE[1 + flgLanguage * 3];
			cboxWorkModeB.Items[2] = CFG_WORKMODE[2 + flgLanguage * 3];
			cboxWorkModeB.SelectedIndex = num;
			num = cboxDisModeA.SelectedIndex;
			cboxDisModeA.Items[0] = CFG_DISPLAYMODE[flgLanguage * 3];
			cboxDisModeA.Items[1] = CFG_DISPLAYMODE[1 + flgLanguage * 3];
			cboxDisModeA.Items[2] = CFG_DISPLAYMODE[2 + flgLanguage * 3];
			cboxDisModeA.SelectedIndex = num;
			num = cboxDisModeB.SelectedIndex;
			cboxDisModeB.Items[0] = CFG_DISPLAYMODE[flgLanguage * 3];
			cboxDisModeB.Items[1] = CFG_DISPLAYMODE[1 + flgLanguage * 3];
			cboxDisModeB.Items[2] = CFG_DISPLAYMODE[2 + flgLanguage * 3];
			cboxDisModeB.SelectedIndex = num;
			num = cboxTXStartBeep.SelectedIndex;
			cboxTXStartBeep.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxTXStartBeep.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxTXStartBeep.SelectedIndex = num;
			num = cboxRogerBeep.SelectedIndex;
			cboxRogerBeep.Items[0] = CFG_ROGER[flgLanguage * 4];
			cboxRogerBeep.Items[1] = CFG_ROGER[1 + flgLanguage * 4];
			cboxRogerBeep.Items[2] = CFG_ROGER[2 + flgLanguage * 4];
			cboxRogerBeep.Items[3] = CFG_ROGER[3 + flgLanguage * 4];
			cboxRogerBeep.SelectedIndex = num;
			num = cboxVOX.SelectedIndex;
			cboxVOX.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxVOX.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxVOX.SelectedIndex = num;
			num = cboxNOAA.SelectedIndex;
			cboxNOAA.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxNOAA.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxNOAA.SelectedIndex = num;
			num = cboxFS1S.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxFS1S.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxFS1S.SelectedIndex = num;
			num = cboxFS1L.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxFS1L.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxFS1L.SelectedIndex = num;
			num = cboxFS2S.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxFS2S.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxFS2S.SelectedIndex = num;
			num = cboxFS2L.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxFS2L.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxFS2L.SelectedIndex = num;
			num = cboxKeyAlarmS.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKeyAlarmS.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKeyAlarmS.SelectedIndex = num;
			num = cboxKeyAlarmL.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKeyAlarmL.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKeyAlarmL.SelectedIndex = num;
			num = cboxKey0.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey0.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey0.SelectedIndex = num;
			num = cboxKey1.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey1.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey1.SelectedIndex = num;
			num = cboxKey2.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey2.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey2.SelectedIndex = num;
			num = cboxKey3.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey3.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey3.SelectedIndex = num;
			num = cboxKey4.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey4.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey4.SelectedIndex = num;
			num = cboxKey5.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey5.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey5.SelectedIndex = num;
			num = cboxKey6.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey6.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey6.SelectedIndex = num;
			num = cboxKey7.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey7.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey7.SelectedIndex = num;
			num = cboxKey8.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey8.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey8.SelectedIndex = num;
			num = cboxKey9.SelectedIndex;
			for (int i = 0; i < CFG_KEY.Length / 3; i++)
			{
				cboxKey9.Items[i] = CFG_KEY[i + flgLanguage * (CFG_KEY.Length / 3)];
			}
			cboxKey9.SelectedIndex = num;
			num = cboxFMStandby.SelectedIndex;
			cboxFMStandby.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxFMStandby.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxFMStandby.SelectedIndex = num;
			num = cboxSendMode.SelectedIndex;
			cboxSendMode.Items[0] = CFG_DTMFMODE[flgLanguage * 4];
			cboxSendMode.Items[1] = CFG_DTMFMODE[1 + flgLanguage * 4];
			cboxSendMode.Items[2] = CFG_DTMFMODE[2 + flgLanguage * 4];
			cboxSendMode.Items[3] = CFG_DTMFMODE[3 + flgLanguage * 4];
			cboxSendMode.SelectedIndex = num;
			num = cboxDTMFDis.SelectedIndex;
			cboxDTMFDis.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxDTMFDis.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxDTMFDis.SelectedIndex = num;
			num = cboxRemote.SelectedIndex;
			cboxRemote.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxRemote.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxRemote.SelectedIndex = num;
			num = cboxCalTime.SelectedIndex;
			cboxCalTime.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxCalTime.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxCalTime.SelectedIndex = num;
			num = cboxClock1.SelectedIndex;
			cboxClock1.Items[0] = CFG_ALARMCLOCK[flgLanguage * 3];
			cboxClock1.Items[1] = CFG_ALARMCLOCK[1 + flgLanguage * 3];
			cboxClock1.Items[2] = CFG_ALARMCLOCK[2 + flgLanguage * 3];
			cboxClock1.SelectedIndex = num;
			num = cboxClock2.SelectedIndex;
			cboxClock2.Items[0] = CFG_ALARMCLOCK[flgLanguage * 3];
			cboxClock2.Items[1] = CFG_ALARMCLOCK[1 + flgLanguage * 3];
			cboxClock2.Items[2] = CFG_ALARMCLOCK[2 + flgLanguage * 3];
			cboxClock2.SelectedIndex = num;
			num = cboxClock3.SelectedIndex;
			cboxClock3.Items[0] = CFG_ALARMCLOCK[flgLanguage * 3];
			cboxClock3.Items[1] = CFG_ALARMCLOCK[1 + flgLanguage * 3];
			cboxClock3.Items[2] = CFG_ALARMCLOCK[2 + flgLanguage * 3];
			cboxClock3.SelectedIndex = num;
			num = cboxClock4.SelectedIndex;
			cboxClock4.Items[0] = CFG_ALARMCLOCK[flgLanguage * 3];
			cboxClock4.Items[1] = CFG_ALARMCLOCK[1 + flgLanguage * 3];
			cboxClock4.Items[2] = CFG_ALARMCLOCK[2 + flgLanguage * 3];
			cboxClock4.SelectedIndex = num;
			num = cboxGPS.SelectedIndex;
			cboxGPS.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxGPS.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxGPS.SelectedIndex = num;
			num = cboxBTMode.SelectedIndex;
			cboxBTMode.Items[0] = CFG_BTMODE[flgLanguage * 2];
			cboxBTMode.Items[1] = CFG_BTMODE[1 + flgLanguage * 2];
			cboxBTMode.SelectedIndex = num;
			num = cboxRxSub.SelectedIndex;
			cboxRxSub.Items[0] = ALL_NONE[flgLanguage];
			cboxRxSub.SelectedIndex = num;
			cboxRxSub.Text = cboxRxSub.Items[num].ToString();
			num = cboxTxSub.SelectedIndex;
			cboxTxSub.Items[0] = ALL_NONE[flgLanguage];
			cboxTxSub.SelectedIndex = num;
			cboxTxSub.Text = cboxTxSub.Items[num].ToString();
			num = cboxPower.SelectedIndex;
			cboxPower.Items[0] = CH_POWER[flgLanguage * 2];
			cboxPower.Items[1] = CH_POWER[1 + flgLanguage * 2];
			cboxPower.SelectedIndex = num;
			cboxPower.Text = cboxPower.Items[num].ToString();
			num = cboxBand.SelectedIndex;
			cboxBand.Items[0] = CH_BAND[flgLanguage * 2];
			cboxBand.Items[1] = CH_BAND[1 + flgLanguage * 2];
			cboxBand.SelectedIndex = num;
			cboxBand.Text = cboxBand.Items[num].ToString();
			num = cboxScan.SelectedIndex;
			cboxScan.Items[0] = CH_SCAN[flgLanguage * 2];
			cboxScan.Items[1] = CH_SCAN[1 + flgLanguage * 2];
			cboxScan.SelectedIndex = num;
			cboxScan.Text = cboxScan.Items[num].ToString();
			num = cboxTXPriority.SelectedIndex;
			cboxTXPriority.Items[0] = CH_BUSYLOCK[flgLanguage * 3];
			cboxTXPriority.Items[1] = CH_BUSYLOCK[1 + flgLanguage * 3];
			cboxTXPriority.Items[2] = CH_BUSYLOCK[2 + flgLanguage * 3];
			cboxTXPriority.SelectedIndex = num;
			cboxTXPriority.Text = cboxTXPriority.Items[num].ToString();
			num = cboxScramble.SelectedIndex;
			cboxScramble.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxScramble.SelectedIndex = num;
			cboxScramble.Text = cboxScramble.Items[num].ToString();
			num = cboxTailTone.SelectedIndex;
			cboxTailTone.Items[0] = CFG_ONOFF[flgLanguage * 2];
			cboxTailTone.Items[1] = CFG_ONOFF[1 + flgLanguage * 2];
			cboxTailTone.SelectedIndex = num;
			cboxTailTone.Text = cboxTailTone.Items[num].ToString();
			num = cboxTOT.SelectedIndex;
			cboxTOT.Items[0] = CH_TOT[flgLanguage];
			cboxTOT.SelectedIndex = num;
			cboxTOT.Text = cboxTOT.Items[num].ToString();
			num = cboxCTDCSelet.SelectedIndex;
			cboxCTDCSelet.Items[0] = CH_ENCRYPT[flgLanguage * 5];
			cboxCTDCSelet.Items[1] = CH_ENCRYPT[1 + flgLanguage * 5];
			cboxCTDCSelet.Items[2] = CH_ENCRYPT[2 + flgLanguage * 5];
			cboxCTDCSelet.Items[3] = CH_ENCRYPT[3 + flgLanguage * 5];
			cboxCTDCSelet.Items[4] = CH_ENCRYPT[4 + flgLanguage * 5];
			cboxCTDCSelet.SelectedIndex = num;
			cboxCTDCSelet.Text = cboxCTDCSelet.Items[num].ToString();
			labDTMF.Text = TEXT_INPUT[flgLanguage];
		}

		private void mbtnCN_Click(object sender, EventArgs e)
		{
			flgLanguage = 0;
			SaveRenewWaysToRegistry("UV98 Language", flgLanguage.ToString());
			Text = "UV-88 写频软件";
			ChangeLanguage();
			PIC_RANGE_CN.Visible = true;
			PIC_NAME_CN.Visible = true;
			PIC_LOCKRANGE_CN.Visible = true;
			PIC_PASSWORD_CN.Visible = true;
			PIC_START_CN.Visible = true;
			PIC_BASIC_1_CN.Visible = true;
			PIC_BASIC_2_CN.Visible = true;
			PIC_KEY_1_CN.Visible = true;
			PIC_CH_CN.Visible = true;
			PIC_FMCH_CN.Visible = true;
			PIC_ZONE_CN.Visible = true;
			PIC_UNCHECK_CN.Visible = true;
			PIC_CHECKED_CN.Visible = true;
			PIC_FMSET_CN.Visible = true;
			PIC_DTMFSET_CN.Visible = true;
			PIC_DTMFCODE_CN.Visible = true;
			PIC_APO_CN.Visible = true;
			PIC_AWU_CN.Visible = true;
			PIC_CLOCK_1_CN.Visible = true;
			PIC_CLOCK_2_CN.Visible = true;
			PIC_CLOCK_3_CN.Visible = true;
			PIC_CLOCK_4_CN.Visible = true;
			PIC_GPS_CN.Visible = true;
			PIC_BT_CN.Visible = true;
			PIC_RANGE_CNT.Visible = false;
			PIC_NAME_CNT.Visible = false;
			PIC_LOCKRANGE_CNT.Visible = false;
			PIC_PASSWORD_CNT.Visible = false;
			PIC_START_CNT.Visible = false;
			PIC_BASIC_1_CNT.Visible = false;
			PIC_BASIC_2_CNT.Visible = false;
			PIC_KEY_1_CNT.Visible = false;
			PIC_CH_CNT.Visible = false;
			PIC_FMCH_CNT.Visible = false;
			PIC_ZONE_CNT.Visible = false;
			PIC_UNCHECK_CNT.Visible = false;
			PIC_CHECKED_CNT.Visible = false;
			PIC_FMSET_CNT.Visible = false;
			PIC_DTMFSET_CNT.Visible = false;
			PIC_DTMFCODE_CNT.Visible = false;
			PIC_APO_CNT.Visible = false;
			PIC_AWU_CNT.Visible = false;
			PIC_CLOCK_1_CNT.Visible = false;
			PIC_CLOCK_2_CNT.Visible = false;
			PIC_CLOCK_3_CNT.Visible = false;
			PIC_CLOCK_4_CNT.Visible = false;
			PIC_GPS_CNT.Visible = false;
			PIC_BT_CNT.Visible = false;
			PIC_RANGE_EN.Visible = false;
			PIC_NAME_EN.Visible = false;
			PIC_LOCKRANGE_EN.Visible = false;
			PIC_PASSWORD_EN.Visible = false;
			PIC_START_EN.Visible = false;
			PIC_BASIC_1_EN.Visible = false;
			PIC_BASIC_2_EN.Visible = false;
			PIC_KEY_1_EN.Visible = false;
			PIC_CH_EN.Visible = false;
			PIC_FMCH_EN.Visible = false;
			PIC_ZONE_EN.Visible = false;
			PIC_UNCHECK_EN.Visible = false;
			PIC_CHECKED_EN.Visible = false;
			PIC_FMSET_EN.Visible = false;
			PIC_DTMFSET_EN.Visible = false;
			PIC_DTMFCODE_EN.Visible = false;
			PIC_APO_EN.Visible = false;
			PIC_AWU_EN.Visible = false;
			PIC_CLOCK_1_EN.Visible = false;
			PIC_CLOCK_2_EN.Visible = false;
			PIC_CLOCK_3_EN.Visible = false;
			PIC_CLOCK_4_EN.Visible = false;
			PIC_GPS_EN.Visible = false;
			PIC_BT_EN.Visible = false;
			for (int i = 0; i < 1026; i++)
			{
				if (listChannel.Items[i].SubItems[3].Text == ALL_NONE[1] || listChannel.Items[i].SubItems[3].Text == ALL_NONE[2])
				{
					listChannel.Items[i].SubItems[3].Text = ALL_NONE[0];
				}
				if (listChannel.Items[i].SubItems[5].Text == ALL_NONE[1] || listChannel.Items[i].SubItems[5].Text == ALL_NONE[2])
				{
					listChannel.Items[i].SubItems[5].Text = ALL_NONE[0];
				}
				if (listChannel.Items[i].SubItems[6].Text == CH_POWER[2] || listChannel.Items[i].SubItems[6].Text == CH_POWER[4])
				{
					listChannel.Items[i].SubItems[6].Text = CH_POWER[0];
				}
				if (listChannel.Items[i].SubItems[6].Text == CH_POWER[3] || listChannel.Items[i].SubItems[6].Text == CH_POWER[5])
				{
					listChannel.Items[i].SubItems[6].Text = CH_POWER[1];
				}
				if (listChannel.Items[i].SubItems[7].Text == CH_BAND[2] || listChannel.Items[i].SubItems[7].Text == CH_BAND[4])
				{
					listChannel.Items[i].SubItems[7].Text = CH_BAND[0];
				}
				if (listChannel.Items[i].SubItems[7].Text == CH_BAND[3] || listChannel.Items[i].SubItems[7].Text == CH_BAND[5])
				{
					listChannel.Items[i].SubItems[7].Text = CH_BAND[1];
				}
				if (listChannel.Items[i].SubItems[8].Text == CH_SCAN[2] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[4])
				{
					listChannel.Items[i].SubItems[8].Text = CH_SCAN[0];
				}
				if (listChannel.Items[i].SubItems[8].Text == CH_SCAN[3] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[5])
				{
					listChannel.Items[i].SubItems[8].Text = CH_SCAN[1];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[3] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[6])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[0];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[4] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[7])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[1];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[5] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[8])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[2];
				}
				if (listChannel.Items[i].SubItems[10].Text == CFG_ONOFF[2] || listChannel.Items[i].SubItems[10].Text == CFG_ONOFF[4])
				{
					listChannel.Items[i].SubItems[10].Text = CFG_ONOFF[0];
				}
				if (listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[2] || listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[4])
				{
					listChannel.Items[i].SubItems[11].Text = CFG_ONOFF[0];
				}
				if (listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[3] || listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[5])
				{
					listChannel.Items[i].SubItems[11].Text = CFG_ONOFF[1];
				}
				if (listChannel.Items[i].SubItems[12].Text == CH_TOT[1] || listChannel.Items[i].SubItems[12].Text == CH_TOT[2])
				{
					listChannel.Items[i].SubItems[12].Text = CH_TOT[0];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[5] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[10])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[0];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[6] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[11])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[1];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[7] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[12])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[2];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[8] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[13])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[3];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[9] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[14])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[4];
				}
			}
			listDTMF.Items[16].SubItems[2].Text = "遥晕码";
			listDTMF.Items[17].SubItems[2].Text = "遥毙码";
			listDTMF.Items[18].SubItems[2].Text = "唤醒码";
			listDTMF.Items[19].SubItems[2].Text = "监听码";
			labExtend.Text = "扩展功能非本机标配功能，有选配的客户请与经销商沟通了解最新更新内容";
			btnCalTime.Text = "校准对讲机时间";
		}

		private void mbtnCNT_Click(object sender, EventArgs e)
		{
			flgLanguage = 1;
			SaveRenewWaysToRegistry("UV98 Language", flgLanguage.ToString());
			Text = "UV-98 寫頻軟件";
			ChangeLanguage();
			PIC_RANGE_CN.Visible = false;
			PIC_NAME_CN.Visible = false;
			PIC_LOCKRANGE_CN.Visible = false;
			PIC_PASSWORD_CN.Visible = false;
			PIC_START_CN.Visible = false;
			PIC_BASIC_1_CN.Visible = false;
			PIC_BASIC_2_CN.Visible = false;
			PIC_KEY_1_CN.Visible = false;
			PIC_CH_CN.Visible = false;
			PIC_FMCH_CN.Visible = false;
			PIC_ZONE_CN.Visible = false;
			PIC_UNCHECK_CN.Visible = false;
			PIC_CHECKED_CN.Visible = false;
			PIC_FMSET_CN.Visible = false;
			PIC_DTMFSET_CN.Visible = false;
			PIC_DTMFCODE_CN.Visible = false;
			PIC_APO_CN.Visible = false;
			PIC_AWU_CN.Visible = false;
			PIC_CLOCK_1_CN.Visible = false;
			PIC_CLOCK_2_CN.Visible = false;
			PIC_CLOCK_3_CN.Visible = false;
			PIC_CLOCK_4_CN.Visible = false;
			PIC_GPS_CN.Visible = false;
			PIC_BT_CN.Visible = false;
			PIC_RANGE_CNT.Visible = true;
			PIC_NAME_CNT.Visible = true;
			PIC_LOCKRANGE_CNT.Visible = true;
			PIC_PASSWORD_CNT.Visible = true;
			PIC_START_CNT.Visible = true;
			PIC_BASIC_1_CNT.Visible = true;
			PIC_BASIC_2_CNT.Visible = true;
			PIC_KEY_1_CNT.Visible = true;
			PIC_CH_CNT.Visible = true;
			PIC_FMCH_CNT.Visible = true;
			PIC_ZONE_CNT.Visible = true;
			PIC_UNCHECK_CNT.Visible = true;
			PIC_CHECKED_CNT.Visible = true;
			PIC_FMSET_CNT.Visible = true;
			PIC_DTMFSET_CNT.Visible = true;
			PIC_DTMFCODE_CNT.Visible = true;
			PIC_APO_CNT.Visible = true;
			PIC_AWU_CNT.Visible = true;
			PIC_CLOCK_1_CNT.Visible = true;
			PIC_CLOCK_2_CNT.Visible = true;
			PIC_CLOCK_3_CNT.Visible = true;
			PIC_CLOCK_4_CNT.Visible = true;
			PIC_GPS_CNT.Visible = true;
			PIC_BT_CNT.Visible = true;
			PIC_RANGE_EN.Visible = false;
			PIC_NAME_EN.Visible = false;
			PIC_LOCKRANGE_EN.Visible = false;
			PIC_PASSWORD_EN.Visible = false;
			PIC_START_EN.Visible = false;
			PIC_BASIC_1_EN.Visible = false;
			PIC_BASIC_2_EN.Visible = false;
			PIC_KEY_1_EN.Visible = false;
			PIC_CH_EN.Visible = false;
			PIC_FMCH_EN.Visible = false;
			PIC_ZONE_EN.Visible = false;
			PIC_UNCHECK_EN.Visible = false;
			PIC_CHECKED_EN.Visible = false;
			PIC_FMSET_EN.Visible = false;
			PIC_DTMFSET_EN.Visible = false;
			PIC_DTMFCODE_EN.Visible = false;
			PIC_APO_EN.Visible = false;
			PIC_AWU_EN.Visible = false;
			PIC_CLOCK_1_EN.Visible = false;
			PIC_CLOCK_2_EN.Visible = false;
			PIC_CLOCK_3_EN.Visible = false;
			PIC_CLOCK_4_EN.Visible = false;
			PIC_GPS_EN.Visible = false;
			PIC_BT_EN.Visible = false;
			for (int i = 0; i < 1026; i++)
			{
				if (listChannel.Items[i].SubItems[3].Text == ALL_NONE[0] || listChannel.Items[i].SubItems[3].Text == ALL_NONE[2])
				{
					listChannel.Items[i].SubItems[3].Text = ALL_NONE[1];
				}
				if (listChannel.Items[i].SubItems[5].Text == ALL_NONE[0] || listChannel.Items[i].SubItems[5].Text == ALL_NONE[2])
				{
					listChannel.Items[i].SubItems[5].Text = ALL_NONE[1];
				}
				if (listChannel.Items[i].SubItems[6].Text == CH_POWER[0] || listChannel.Items[i].SubItems[6].Text == CH_POWER[4])
				{
					listChannel.Items[i].SubItems[6].Text = CH_POWER[2];
				}
				if (listChannel.Items[i].SubItems[6].Text == CH_POWER[1] || listChannel.Items[i].SubItems[6].Text == CH_POWER[5])
				{
					listChannel.Items[i].SubItems[6].Text = CH_POWER[3];
				}
				if (listChannel.Items[i].SubItems[7].Text == CH_BAND[0] || listChannel.Items[i].SubItems[7].Text == CH_BAND[4])
				{
					listChannel.Items[i].SubItems[7].Text = CH_BAND[2];
				}
				if (listChannel.Items[i].SubItems[7].Text == CH_BAND[1] || listChannel.Items[i].SubItems[7].Text == CH_BAND[5])
				{
					listChannel.Items[i].SubItems[7].Text = CH_BAND[3];
				}
				if (listChannel.Items[i].SubItems[8].Text == CH_SCAN[0] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[4])
				{
					listChannel.Items[i].SubItems[8].Text = CH_SCAN[2];
				}
				if (listChannel.Items[i].SubItems[8].Text == CH_SCAN[1] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[5])
				{
					listChannel.Items[i].SubItems[8].Text = CH_SCAN[3];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[0] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[6])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[3];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[1] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[7])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[4];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[2] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[8])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[5];
				}
				if (listChannel.Items[i].SubItems[10].Text == CFG_ONOFF[0] || listChannel.Items[i].SubItems[10].Text == CFG_ONOFF[4])
				{
					listChannel.Items[i].SubItems[10].Text = CFG_ONOFF[2];
				}
				if (listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[0] || listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[4])
				{
					listChannel.Items[i].SubItems[11].Text = CFG_ONOFF[2];
				}
				if (listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[1] || listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[5])
				{
					listChannel.Items[i].SubItems[11].Text = CFG_ONOFF[3];
				}
				if (listChannel.Items[i].SubItems[12].Text == CH_TOT[0] || listChannel.Items[i].SubItems[12].Text == CH_TOT[2])
				{
					listChannel.Items[i].SubItems[12].Text = CH_TOT[1];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[0] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[10])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[5];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[1] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[11])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[6];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[2] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[12])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[7];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[3] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[13])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[8];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[4] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[14])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[9];
				}
			}
			listDTMF.Items[16].SubItems[2].Text = "遙暈碼";
			listDTMF.Items[17].SubItems[2].Text = "遙斃碼";
			listDTMF.Items[18].SubItems[2].Text = "喚醒碼";
			listDTMF.Items[19].SubItems[2].Text = "監聽碼";
			labExtend.Text = "擴展功能非本機標配功能，有選配的客戶請與經銷商溝通瞭解最新更新內容";
			btnCalTime.Text = "校準對講機時間";
		}

		private void mbtnEN_Click(object sender, EventArgs e)
		{
			flgLanguage = 2;
			SaveRenewWaysToRegistry("UV98 Language", flgLanguage.ToString());
			Text = "UV-98 Program Software";
			GrpGPS.Text = "GPS Settings";
			ChangeLanguage();
			PIC_RANGE_CN.Visible = false;
			PIC_NAME_CN.Visible = false;
			PIC_LOCKRANGE_CN.Visible = false;
			PIC_PASSWORD_CN.Visible = false;
			PIC_START_CN.Visible = false;
			PIC_BASIC_1_CN.Visible = false;
			PIC_BASIC_2_CN.Visible = false;
			PIC_KEY_1_CN.Visible = false;
			PIC_CH_CN.Visible = false;
			PIC_FMCH_CN.Visible = false;
			PIC_ZONE_CN.Visible = false;
			PIC_UNCHECK_CN.Visible = false;
			PIC_CHECKED_CN.Visible = false;
			PIC_FMSET_CN.Visible = false;
			PIC_DTMFSET_CN.Visible = false;
			PIC_DTMFCODE_CN.Visible = false;
			PIC_APO_CN.Visible = false;
			PIC_AWU_CN.Visible = false;
			PIC_CLOCK_1_CN.Visible = false;
			PIC_CLOCK_2_CN.Visible = false;
			PIC_CLOCK_3_CN.Visible = false;
			PIC_CLOCK_4_CN.Visible = false;
			PIC_GPS_CN.Visible = false;
			PIC_BT_CN.Visible = false;
			PIC_RANGE_CNT.Visible = false;
			PIC_NAME_CNT.Visible = false;
			PIC_LOCKRANGE_CNT.Visible = false;
			PIC_PASSWORD_CNT.Visible = false;
			PIC_START_CNT.Visible = false;
			PIC_BASIC_1_CNT.Visible = false;
			PIC_BASIC_2_CNT.Visible = false;
			PIC_KEY_1_CNT.Visible = false;
			PIC_CH_CNT.Visible = false;
			PIC_FMCH_CN.Visible = false;
			PIC_ZONE_CNT.Visible = false;
			PIC_UNCHECK_CNT.Visible = false;
			PIC_CHECKED_CNT.Visible = false;
			PIC_FMSET_CNT.Visible = false;
			PIC_DTMFSET_CNT.Visible = false;
			PIC_DTMFCODE_CNT.Visible = false;
			PIC_APO_CNT.Visible = false;
			PIC_AWU_CNT.Visible = false;
			PIC_CLOCK_1_CNT.Visible = false;
			PIC_CLOCK_2_CNT.Visible = false;
			PIC_CLOCK_3_CNT.Visible = false;
			PIC_CLOCK_4_CNT.Visible = false;
			PIC_GPS_CNT.Visible = false;
			PIC_BT_CNT.Visible = false;
			PIC_RANGE_EN.Visible = true;
			PIC_NAME_EN.Visible = true;
			PIC_LOCKRANGE_EN.Visible = true;
			PIC_PASSWORD_EN.Visible = true;
			PIC_START_EN.Visible = true;
			PIC_BASIC_1_EN.Visible = true;
			PIC_BASIC_2_EN.Visible = true;
			PIC_KEY_1_EN.Visible = true;
			PIC_CH_EN.Visible = true;
			PIC_FMCH_EN.Visible = false;
			PIC_ZONE_EN.Visible = true;
			PIC_UNCHECK_EN.Visible = true;
			PIC_CHECKED_EN.Visible = true;
			PIC_FMSET_EN.Visible = true;
			PIC_DTMFSET_EN.Visible = true;
			PIC_DTMFCODE_EN.Visible = true;
			PIC_APO_EN.Visible = true;
			PIC_AWU_EN.Visible = true;
			PIC_CLOCK_1_EN.Visible = true;
			PIC_CLOCK_2_EN.Visible = true;
			PIC_CLOCK_3_EN.Visible = true;
			PIC_CLOCK_4_EN.Visible = true;
			PIC_GPS_EN.Visible = true;
			PIC_BT_EN.Visible = true;
			for (int i = 0; i < 1026; i++)
			{
				if (listChannel.Items[i].SubItems[3].Text == ALL_NONE[0] || listChannel.Items[i].SubItems[3].Text == ALL_NONE[1])
				{
					listChannel.Items[i].SubItems[3].Text = ALL_NONE[2];
				}
				if (listChannel.Items[i].SubItems[5].Text == ALL_NONE[0] || listChannel.Items[i].SubItems[5].Text == ALL_NONE[1])
				{
					listChannel.Items[i].SubItems[5].Text = ALL_NONE[2];
				}
				if (listChannel.Items[i].SubItems[6].Text == CH_POWER[0] || listChannel.Items[i].SubItems[6].Text == CH_POWER[2])
				{
					listChannel.Items[i].SubItems[6].Text = CH_POWER[4];
				}
				if (listChannel.Items[i].SubItems[6].Text == CH_POWER[1] || listChannel.Items[i].SubItems[6].Text == CH_POWER[3])
				{
					listChannel.Items[i].SubItems[6].Text = CH_POWER[5];
				}
				if (listChannel.Items[i].SubItems[7].Text == CH_BAND[0] || listChannel.Items[i].SubItems[7].Text == CH_BAND[2])
				{
					listChannel.Items[i].SubItems[7].Text = CH_BAND[4];
				}
				if (listChannel.Items[i].SubItems[7].Text == CH_BAND[1] || listChannel.Items[i].SubItems[7].Text == CH_BAND[3])
				{
					listChannel.Items[i].SubItems[7].Text = CH_BAND[5];
				}
				if (listChannel.Items[i].SubItems[8].Text == CH_SCAN[0] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[2])
				{
					listChannel.Items[i].SubItems[8].Text = CH_SCAN[4];
				}
				if (listChannel.Items[i].SubItems[8].Text == CH_SCAN[1] || listChannel.Items[i].SubItems[8].Text == CH_SCAN[3])
				{
					listChannel.Items[i].SubItems[8].Text = CH_SCAN[5];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[0] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[3])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[6];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[1] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[4])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[7];
				}
				if (listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[2] || listChannel.Items[i].SubItems[9].Text == CH_BUSYLOCK[5])
				{
					listChannel.Items[i].SubItems[9].Text = CH_BUSYLOCK[8];
				}
				if (listChannel.Items[i].SubItems[10].Text == CFG_ONOFF[0] || listChannel.Items[i].SubItems[10].Text == CFG_ONOFF[2])
				{
					listChannel.Items[i].SubItems[10].Text = CFG_ONOFF[4];
				}
				if (listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[0] || listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[2])
				{
					listChannel.Items[i].SubItems[11].Text = CFG_ONOFF[4];
				}
				if (listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[1] || listChannel.Items[i].SubItems[11].Text == CFG_ONOFF[3])
				{
					listChannel.Items[i].SubItems[11].Text = CFG_ONOFF[5];
				}
				if (listChannel.Items[i].SubItems[12].Text == CH_TOT[0] || listChannel.Items[i].SubItems[12].Text == CH_TOT[1])
				{
					listChannel.Items[i].SubItems[12].Text = CH_TOT[2];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[0] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[5])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[10];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[1] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[6])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[11];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[2] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[7])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[12];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[3] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[8])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[13];
				}
				if (listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[4] || listChannel.Items[i].SubItems[13].Text == CH_ENCRYPT[9])
				{
					listChannel.Items[i].SubItems[13].Text = CH_ENCRYPT[14];
				}
			}
			listDTMF.Items[16].SubItems[2].Text = "Remote Stun";
			listDTMF.Items[17].SubItems[2].Text = "Remote Kill";
			listDTMF.Items[18].SubItems[2].Text = "Remote Wake";
			listDTMF.Items[19].SubItems[2].Text = "Remote Monitor";
			labExtend.Text = "The extended function is not a standard feature on this device. Please communicate with the dealer to obtain the latest updates!";
			btnCalTime.Text = "Calibrate Radio Time";
		}

		private void mbtnAbout_Click(object sender, EventArgs e)
		{
			AboutForm aboutForm = new AboutForm(this);
			aboutForm.ShowDialog();
			base.TopMost = false;
		}

		private void tbtnAbout_Click(object sender, EventArgs e)
		{
			mbtnAbout_Click(sender, e);
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", DateTimeFormatInfo.InvariantInfo);
			labDate.Text = text;
			bufCalTime[1] = (byte)text[2];
			bufCalTime[2] = (byte)text[3];
			bufCalTime[3] = (byte)text[5];
			bufCalTime[4] = (byte)text[6];
			bufCalTime[5] = (byte)text[8];
			bufCalTime[6] = (byte)text[9];
			bufCalTime[7] = (byte)text[11];
			bufCalTime[8] = (byte)text[12];
			bufCalTime[9] = (byte)text[14];
			bufCalTime[10] = (byte)text[15];
			bufCalTime[11] = (byte)text[17];
			bufCalTime[12] = (byte)text[18];
		}

		private void txtOld_TextChanged(object sender, EventArgs e)
		{
			for (int i = 0; i < txtOld.Text.Length; i++)
			{
				if (txtOld.Text[i] < ' ' || txtOld.Text[i] > '~')
				{
					txtOld.Text = "";
					return;
				}
			}
			string text = ((!(txtOld.Text != "")) ? "" : DesClass.DESEncrypt(txtOld.Text, "badworks"));
			for (int i = 0; i < text.Length; i++)
			{
				bufOld[i] = (byte)text[i];
			}
			for (int i = text.Length; i < 12; i++)
			{
				bufOld[i] = byte.MaxValue;
			}
		}

		private void txtNew_TextChanged(object sender, EventArgs e)
		{
			for (int i = 0; i < txtNew.Text.Length; i++)
			{
				if (txtNew.Text[i] < ' ' || txtNew.Text[i] > '~')
				{
					txtNew.Text = "";
					return;
				}
			}
			string text = ((!(txtNew.Text != "")) ? "" : DesClass.DESEncrypt(txtNew.Text, "badworks"));
			for (int i = 0; i < 12; i++)
			{
				bufNew[i] = byte.MaxValue;
			}
			for (int i = 0; i < text.Length; i++)
			{
				bufNew[i] = (byte)text[i];
			}
		}

		private void chboxChangePW_CheckedChanged(object sender, EventArgs e)
		{
			txtNew.Text = "";
			if (chboxChangePW.CheckState == CheckState.Checked)
			{
				txtNew_TextChanged(sender, e);
				txtNew.ReadOnly = false;
				txtNew.BackColor = Color.White;
				flgChangePW = true;
			}
			else
			{
				txtNew.ReadOnly = true;
				txtNew.BackColor = SystemColors.Control;
				flgChangePW = false;
			}
		}

		private void listChannel_MouseCaptureChanged(object sender, EventArgs e)
		{
			HideControl();
		}

		private void listChannel_MouseDown(object sender, MouseEventArgs e)
		{
			HideControl();
		}

		private void listChannel_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.X >= 1085 || e.X < 51)
			{
				HideControl();
				return;
			}
			PositionControl();
			int index = (numSelectedCH = Channelno - 1);
			if (listChannel.Items[index].SubItems[2].Text == "")
			{
				txtRxFreq.Text = listChannel.Items[index].SubItems[2].Text;
				txtRxFreq.Visible = true;
				txtRxFreq.Focus();
			}
			else if (e.X <= 140 && e.X > 50)
			{
				txtRxFreq.Text = listChannel.Items[index].SubItems[2].Text;
				txtRxFreq.Visible = true;
				txtRxFreq.Focus();
			}
			else if (e.X <= 200 && e.X > 140)
			{
				cboxRxSub.Text = listChannel.Items[index].SubItems[3].Text;
				cboxRxSub.Visible = true;
				cboxRxSub.Focus();
			}
			else if (e.X <= 290 && e.X > 200)
			{
				txtTxFreq.Text = listChannel.Items[index].SubItems[4].Text;
				txtTxFreq.Visible = true;
				txtTxFreq.Focus();
			}
			else if (e.X <= 350 && e.X > 290)
			{
				cboxTxSub.Text = listChannel.Items[index].SubItems[5].Text;
				cboxTxSub.Visible = true;
				cboxTxSub.Focus();
			}
			else if (e.X <= 400 && e.X > 350)
			{
				cboxPower.Text = listChannel.Items[index].SubItems[6].Text;
				cboxPower.Visible = true;
				cboxPower.Focus();
			}
			else if (e.X <= 450 && e.X > 400)
			{
				cboxBand.Text = listChannel.Items[index].SubItems[7].Text;
				cboxBand.Visible = true;
				cboxBand.Focus();
			}
			else if (e.X <= 500 && e.X > 450)
			{
				cboxScan.Text = listChannel.Items[index].SubItems[8].Text;
				cboxScan.Visible = true;
				cboxScan.Focus();
			}
			else if (e.X <= 580 && e.X > 500)
			{
				cboxTXPriority.Text = listChannel.Items[index].SubItems[9].Text;
				cboxTXPriority.Visible = true;
				cboxTXPriority.Focus();
			}
			else if (e.X <= 630 && e.X > 580)
			{
				cboxScramble.Text = listChannel.Items[index].SubItems[10].Text;
				cboxScramble.Visible = true;
				cboxScramble.Focus();
			}
			else if (e.X <= 680 && e.X > 630)
			{
				cboxTailTone.Text = listChannel.Items[index].SubItems[11].Text;
				cboxTailTone.Visible = true;
				cboxTailTone.Focus();
			}
			else if (e.X <= 730 && e.X > 680)
			{
				cboxTOT.Text = listChannel.Items[index].SubItems[12].Text;
				cboxTOT.Visible = true;
				cboxTOT.Focus();
			}
			else if (e.X <= 810 && e.X > 730)
			{
				cboxCTDCSelet.Text = listChannel.Items[index].SubItems[13].Text;
				cboxCTDCSelet.Visible = true;
				cboxCTDCSelet.Focus();
			}
			else if (e.X <= 920 && e.X > 810)
			{
				textMuteCode.Text = listChannel.Items[index].SubItems[14].Text;
				textMuteCode.Visible = true;
				textMuteCode.Focus();
			}
			else if (e.X <= 1032 && e.X > 920)
			{
				textCHName.Text = listChannel.Items[index].SubItems[15].Text;
				textCHName.Visible = true;
				textCHName.Focus();
			}
			else if (e.X > 1032)
			{
				cboxAMFM.Text = listChannel.Items[index].SubItems[16].Text;
				cboxAMFM.Visible = true;
				cboxAMFM.Focus();
			}
		}

		private void listChannel_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num = Channelno - 1;
			numSelectedCH = num;
		}

		private void txtRxFreq_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				txtRxFreq.Visible = false;
			}
			else if (e.KeyChar == ' ')
			{
				txtRxFreq.Text = "";
			}
		}

		private void txtRxFreq_VisibleChanged(object sender, EventArgs e)
		{
			int num = Channelno - 1;
			if (txtRxFreq.Visible)
			{
				txtRxFreq.Text = listChannel.Items[num].SubItems[2].Text;
				return;
			}
			if (txtRxFreq.Text == "")
			{
				ClearCHRow(num);
			}
			else
			{
				string text = CheckFreq(txtRxFreq.Text);
				if (text != "")
				{
					if (listChannel.Items[num].SubItems[2].Text == "")
					{
						cboxAMFM.SelectedIndex = 0;
						listChannel.Items[num].SubItems[16].Text = cboxAMFM.Text;
						listChannel.Items[num].SubItems[2].Text = text;
						cboxRxSub.SelectedIndex = 0;
						listChannel.Items[num].SubItems[3].Text = cboxRxSub.Text;
						listChannel.Items[num].SubItems[4].Text = text;
						cboxTxSub.SelectedIndex = 0;
						listChannel.Items[num].SubItems[5].Text = cboxTxSub.Text;
						cboxPower.SelectedIndex = 1;
						listChannel.Items[num].SubItems[6].Text = cboxPower.Text;
						cboxBand.SelectedIndex = 0;
						listChannel.Items[num].SubItems[7].Text = cboxBand.Text;
						cboxScan.SelectedIndex = 0;
						listChannel.Items[num].SubItems[8].Text = cboxScan.Text;
						cboxTXPriority.SelectedIndex = 0;
						listChannel.Items[num].SubItems[9].Text = cboxTXPriority.Text;
						cboxScramble.SelectedIndex = 0;
						listChannel.Items[num].SubItems[10].Text = cboxScramble.Text;
						cboxTailTone.SelectedIndex = 1;
						listChannel.Items[num].SubItems[11].Text = cboxTailTone.Text;
						cboxTOT.SelectedIndex = 0;
						listChannel.Items[num].SubItems[12].Text = cboxTOT.Text;
						cboxCTDCSelet.SelectedIndex = 0;
						listChannel.Items[num].SubItems[13].Text = cboxCTDCSelet.Text;
						listChannel.Items[num].SubItems[14].Text = "";
						listChannel.Items[num].SubItems[15].Text = "";
					}
					else
					{
						listChannel.Items[num].SubItems[2].Text = text;
					}
				}
			}
			SetSelectList();
			ResetSelectedList();
		}

		private void txtTxFreq_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				txtTxFreq.Visible = false;
			}
			else if (e.KeyChar == ' ')
			{
				txtTxFreq.Text = "";
			}
		}

		private void txtTxFreq_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (txtTxFreq.Visible)
			{
				txtTxFreq.Text = listChannel.Items[index].SubItems[4].Text;
				return;
			}
			string text = CheckFreq(txtTxFreq.Text);
			if (text != "")
			{
				listChannel.Items[index].SubItems[4].Text = text;
			}
		}

		private void cboxRxSub_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxRxSub.Visible = false;
			}
			else if (e.KeyChar == ' ')
			{
				cboxRxSub.Text = "";
			}
		}

		private void cboxRxSub_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxRxSub.Visible)
			{
				cboxRxSub.Text = listChannel.Items[index].SubItems[3].Text;
				return;
			}
			if (cboxRxSub.Text == "")
			{
				cboxRxSub.Text = cboxRxSub.Items[0].ToString();
			}
			if (CheckSubaudio(cboxRxSub.Text))
			{
				listChannel.Items[index].SubItems[3].Text = SubaudioToList(cboxRxSub.Text);
				listChannel.Items[index].SubItems[5].Text = SubaudioToList(cboxRxSub.Text);
			}
		}

		private void cboxTxSub_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxTxSub.Visible = false;
			}
			else if (e.KeyChar == ' ')
			{
				cboxTxSub.Text = "";
			}
		}

		private void cboxTxSub_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxTxSub.Visible)
			{
				cboxTxSub.Text = listChannel.Items[index].SubItems[5].Text;
				return;
			}
			if (cboxTxSub.Text == "")
			{
				cboxTxSub.Text = cboxTxSub.Items[0].ToString();
			}
			if (CheckSubaudio(cboxTxSub.Text))
			{
				listChannel.Items[index].SubItems[5].Text = SubaudioToList(cboxTxSub.Text);
			}
		}

		private void cboxPower_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxPower.Visible = false;
			}
		}

		private void cboxPower_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxPower.Visible)
			{
				cboxPower.Text = listChannel.Items[index].SubItems[6].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[6].Text = cboxPower.Text;
			}
		}

		private void cboxBand_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxBand.Visible = false;
			}
		}

		private void cboxBand_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxBand.Visible)
			{
				cboxBand.Text = listChannel.Items[index].SubItems[7].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[7].Text = cboxBand.Text;
			}
		}

		private void cboxScan_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxScan.Visible = false;
			}
		}

		private void cboxScan_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxScan.Visible)
			{
				cboxScan.Text = listChannel.Items[index].SubItems[8].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[8].Text = cboxScan.Text;
			}
		}

		private void cboxTXPriority_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxTXPriority.Visible = false;
			}
		}

		private void cboxTXPriority_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxTXPriority.Visible)
			{
				cboxTXPriority.Text = listChannel.Items[index].SubItems[9].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[9].Text = cboxTXPriority.Text;
			}
		}

		private void cboxScramble_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxScramble.Visible = false;
			}
		}

		private void cboxScramble_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxScramble.Visible)
			{
				cboxScramble.Text = listChannel.Items[index].SubItems[10].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[10].Text = cboxScramble.Text;
			}
		}

		private void cboxTailTone_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxTailTone.Visible = false;
			}
		}

		private void cboxTailTone_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxTailTone.Visible)
			{
				cboxTailTone.Text = listChannel.Items[index].SubItems[11].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[11].Text = cboxTailTone.Text;
			}
		}

		private void cboxTOT_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxTOT.Visible = false;
			}
		}

		private void cboxTOT_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxTOT.Visible)
			{
				cboxTOT.Text = listChannel.Items[index].SubItems[12].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[12].Text = cboxTOT.Text;
			}
		}

		private void cboxCTDCSelet_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxCTDCSelet.Visible = false;
			}
		}

		private void cboxCTDCSelet_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxCTDCSelet.Visible)
			{
				cboxCTDCSelet.Text = listChannel.Items[index].SubItems[13].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[13].Text = cboxCTDCSelet.Text;
			}
		}

		private void textMuteCode_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				textMuteCode.Visible = false;
			}
		}

		private void textMuteCode_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (textMuteCode.Visible)
			{
				textMuteCode.Text = listChannel.Items[index].SubItems[14].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[14].Text = textMuteCode.Text;
			}
		}

		private void textMuteCode_TextChanged(object sender, EventArgs e)
		{
			string text = textMuteCode.Text;
			for (int i = 0; i < textMuteCode.Text.Length; i++)
			{
				if (text[i] < '0' || (text[i] > '9' && text[i] < 'A') || text[i] > 'F')
				{
					textMuteCode.Text = textMuteCode.Text.Substring(0, i);
					textMuteCode.Select(i, 0);
					break;
				}
			}
		}

		private void textCHName_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				textCHName.Visible = false;
			}
		}

		private void textCHName_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (textCHName.Visible)
			{
				textCHName.Text = listChannel.Items[index].SubItems[15].Text;
				return;
			}
			listChannel.Items[index].SubItems[15].Text = textCHName.Text;
			SetSelectList();
			ResetSelectedList();
		}

		private void textCHName_TextChanged(object sender, EventArgs e)
		{
			int selectionStart = textCHName.SelectionStart;
			byte[] bytes = utf8.GetBytes(textCHName.Text);
			bytes = Encoding.Convert(utf8, gbk, bytes);
			if (bytes.Length > 16)
			{
				textCHName.Text = textCHName.Text.Substring(0, textCHName.Text.Length - 1);
			}
			textCHName.Select(textCHName.Text.Length, 0);
			textCHName.SelectionStart = selectionStart;
		}

		private void cboxAMFM_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxAMFM.Visible = false;
			}
		}

		private void cboxAMFM_VisibleChanged(object sender, EventArgs e)
		{
			int index = Channelno - 1;
			if (cboxAMFM.Visible)
			{
				cboxAMFM.Text = listChannel.Items[index].SubItems[16].Text;
			}
			else
			{
				listChannel.Items[index].SubItems[16].Text = cboxAMFM.Text;
			}
		}

		public void SetSelectList()
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < 1024; i++)
			{
				if (listChannel.Items[i].SubItems[2].Text != "")
				{
					bufZoneListLeft[num2++] = i;
				}
			}
			for (int i = num2; i < 1024; i++)
			{
				bufZoneListLeft[i] = 65535;
				if (ListZoneUnChecked.Items[i].SubItems[2].Text != "")
				{
					ListZoneUnChecked.Items[i].SubItems[2].Text = "";
				}
			}
			for (int i = 0; i < num2; i++)
			{
				num = bufZoneListLeft[i];
				if (listChannel.Items[num].SubItems[15].Text != "")
				{
					if (ListZoneUnChecked.Items[i].SubItems[2].Text != listChannel.Items[num].SubItems[15].Text)
					{
						ListZoneUnChecked.Items[i].SubItems[2].Text = listChannel.Items[num].SubItems[15].Text;
					}
				}
				else if (ListZoneUnChecked.Items[i].SubItems[2].Text != "CH-" + (num + 1).ToString("0000"))
				{
					ListZoneUnChecked.Items[i].SubItems[2].Text = "CH-" + (num + 1).ToString("0000");
				}
			}
		}

		public void ResetSelectedList()
		{
			int num = 0;
			for (int i = 0; i < 256; i++)
			{
				for (int j = 0; j < 200; j++)
				{
					num = bufZoneListRight[i, j];
					if (num < 1024)
					{
						if (listChannel.Items[num].SubItems[2].Text == "")
						{
							bufZoneListRight[i, j] = 65535;
						}
					}
					else
					{
						bufZoneListRight[i, j] = 65535;
					}
				}
			}
			int[] array = new int[200];
			int num2 = 0;
			for (int i = 0; i < 256; i++)
			{
				num2 = 0;
				for (int j = 0; j < 200; j++)
				{
					if (bufZoneListRight[i, j] < 1024)
					{
						array[num2++] = bufZoneListRight[i, j];
					}
				}
				for (int j = num2; j < 200; j++)
				{
					array[j] = 65535;
				}
				for (int j = 0; j < 200; j++)
				{
					bufZoneListRight[i, j] = array[j];
				}
			}
			for (int i = 0; i < 1024; i++)
			{
				if (!(listChannel.Items[i].SubItems[2].Text != ""))
				{
					continue;
				}
				for (int j = 0; j < 200; j++)
				{
					if (bufZoneListRight[numSelectZoneList, j] != i)
					{
						continue;
					}
					if (listChannel.Items[i].SubItems[15].Text != "")
					{
						if (ListZoneChecked.Items[j].SubItems[2].Text != listChannel.Items[i].SubItems[15].Text)
						{
							ListZoneChecked.Items[j].SubItems[2].Text = listChannel.Items[i].SubItems[15].Text;
						}
					}
					else if (ListZoneChecked.Items[j].SubItems[2].Text != "CH-" + (i + 1).ToString("0000"))
					{
						ListZoneChecked.Items[j].SubItems[2].Text = "CH-" + (i + 1).ToString("0000");
					}
				}
			}
			for (int i = 0; i < 200; i++)
			{
				if (bufZoneListRight[numSelectZoneList, i] > 1023 && ListZoneChecked.Items[i].SubItems[2].Text != "")
				{
					ListZoneChecked.Items[i].SubItems[2].Text = "";
				}
			}
		}

		private void listZone_MouseCaptureChanged(object sender, EventArgs e)
		{
			HideControl();
		}

		private void listZone_MouseDown(object sender, MouseEventArgs e)
		{
			HideControl();
		}

		private void listZone_MouseUp(object sender, MouseEventArgs e)
		{
			HideControl();
			if (e.X >= 95)
			{
				PositionZoneControl();
				int index = (numSelectZoneList = ListZoneno - 1);
				textZoneName.Text = listZone.Items[index].SubItems[2].Text;
				textZoneName.Visible = true;
				textZoneName.Focus();
			}
		}

		private void listZone_SelectedIndexChanged(object sender, EventArgs e)
		{
			int index = 0;
			int num = 0;
			int num2 = ListZoneno - 1;
			numSelectZoneList = num2;
			HideControl();
			for (int i = 0; i < 200; i++)
			{
				if (bufZoneListRight[numSelectZoneList, i] < 1024)
				{
					for (int j = 0; j < 1024; j++)
					{
						if (bufZoneListRight[numSelectZoneList, i] == bufZoneListLeft[j])
						{
							index = j;
							break;
						}
					}
					if (ListZoneUnChecked.Items[index].SubItems[2].Text != "")
					{
						ListZoneChecked.Items[num++].SubItems[2].Text = ListZoneUnChecked.Items[index].SubItems[2].Text;
					}
					else
					{
						bufZoneListRight[numSelectZoneList, i] = 65535;
					}
				}
				else
				{
					bufZoneListRight[numSelectZoneList, i] = 65535;
				}
			}
			for (int i = num; i < 200; i++)
			{
				ListZoneChecked.Items[i].SubItems[2].Text = "";
			}
		}

		private void ListZoneUnChecked_MouseUp(object sender, MouseEventArgs e)
		{
			int num = ListSelectZoneCHno - 1;
			numSelectZoneCH = num;
			btnAddCH.Enabled = true;
			HideControl();
		}

		private void ListZoneChecked_MouseUp(object sender, MouseEventArgs e)
		{
			btnRemoveCH.Enabled = true;
			btnUp.Enabled = true;
			btnDown.Enabled = true;
			int num = ListSelectedZoneCHno - 1;
			numSelectedZoneCH = num;
			HideControl();
		}

		private void btnAddCH_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			int num3 = bufZoneListLeft[numSelectZoneCH];
			HideControl();
			if (num3 > 1023)
			{
				return;
			}
			for (num2 = 0; num2 < 200; num2++)
			{
				if (bufZoneListRight[numSelectZoneList, num2] == num3)
				{
					return;
				}
				if (ListZoneChecked.Items[num2].SubItems[2].Text == "")
				{
					break;
				}
				num++;
			}
			if (num != 200)
			{
				bufZoneListRight[numSelectZoneList, num2] = num3;
				ListZoneChecked.Items[num2].SubItems[2].Text = ListZoneUnChecked.Items[numSelectZoneCH].SubItems[2].Text;
				if (numSelectZoneCH < 1023)
				{
					int itemIndex = numSelectZoneCH + 1;
					ListZoneUnChecked.SelectedIndices.Clear();
					ListZoneUnChecked.SelectedIndices.Add(itemIndex);
					numSelectZoneCH = itemIndex;
				}
				else
				{
					ListZoneUnChecked.SelectedIndices.Clear();
					ListZoneUnChecked.SelectedIndices.Add(1023);
					numSelectZoneCH = 1023;
				}
				ListZoneChecked.SelectedIndices.Clear();
				ListZoneChecked.SelectedIndices.Add(num2);
				numSelectedZoneCH = num2;
				ListZoneUnChecked.Items[numSelectZoneCH].EnsureVisible();
				ListZoneChecked.Items[numSelectedZoneCH].EnsureVisible();
			}
		}

		private void btnRemoveCH_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			HideControl();
			if (bufZoneListRight[numSelectZoneList, numSelectedZoneCH] > 1023)
			{
				for (num = 0; num < 200; num++)
				{
					if (bufZoneListRight[numSelectZoneList, num] > 1023)
					{
						if (num == 0)
						{
							return;
						}
						ListZoneChecked.SelectedIndices.Clear();
						ListZoneChecked.SelectedIndices.Add(num - 1);
						numSelectedZoneCH = num - 1;
						ListZoneChecked.Items[numSelectedZoneCH].EnsureVisible();
						break;
					}
				}
			}
			bufZoneListRight[numSelectZoneList, numSelectedZoneCH] = 65535;
			for (int i = numSelectedZoneCH; i < 199; i++)
			{
				bufZoneListRight[numSelectZoneList, i] = bufZoneListRight[numSelectZoneList, i + 1];
			}
			bufZoneListRight[numSelectZoneList, 199] = 65535;
			for (int i = 0; i < 200; i++)
			{
				if (bufZoneListRight[numSelectZoneList, i] < 1024)
				{
					num2 = bufZoneListRight[numSelectZoneList, i];
					if (listChannel.Items[num2].SubItems[15].Text != "")
					{
						if (ListZoneChecked.Items[i].SubItems[2].Text != listChannel.Items[num2].SubItems[15].Text)
						{
							ListZoneChecked.Items[i].SubItems[2].Text = listChannel.Items[num2].SubItems[15].Text;
						}
					}
					else if (ListZoneChecked.Items[i].SubItems[2].Text != "CH-" + (num2 + 1).ToString("0000"))
					{
						ListZoneChecked.Items[i].SubItems[2].Text = "CH-" + (num2 + 1).ToString("0000");
					}
				}
				else
				{
					ListZoneChecked.Items[i].SubItems[2].Text = "";
				}
			}
			if (bufZoneListRight[numSelectZoneList, numSelectedZoneCH] <= 1023)
			{
				return;
			}
			for (num = 0; num < 200; num++)
			{
				if (bufZoneListRight[numSelectZoneList, num] > 1023)
				{
					if (num != 0)
					{
						ListZoneChecked.SelectedIndices.Clear();
						ListZoneChecked.SelectedIndices.Add(num - 1);
						numSelectedZoneCH = num - 1;
						ListZoneChecked.Items[numSelectedZoneCH].EnsureVisible();
					}
					break;
				}
			}
		}

		private void btnUp_Click(object sender, EventArgs e)
		{
			HideControl();
			if (!(ListZoneChecked.Items[numSelectedZoneCH].SubItems[2].Text == "") && numSelectedZoneCH != 0)
			{
				int num = bufZoneListRight[numSelectZoneList, numSelectedZoneCH - 1];
				string text = ListZoneChecked.Items[numSelectedZoneCH - 1].SubItems[2].Text;
				bufZoneListRight[numSelectZoneList, numSelectedZoneCH - 1] = bufZoneListRight[numSelectZoneList, numSelectedZoneCH];
				ListZoneChecked.Items[numSelectedZoneCH - 1].SubItems[2].Text = ListZoneChecked.Items[numSelectedZoneCH].SubItems[2].Text;
				bufZoneListRight[numSelectZoneList, numSelectedZoneCH] = num;
				ListZoneChecked.Items[numSelectedZoneCH].SubItems[2].Text = text;
				int itemIndex = numSelectedZoneCH - 1;
				ListZoneChecked.SelectedIndices.Clear();
				ListZoneChecked.SelectedIndices.Add(itemIndex);
				numSelectedZoneCH = itemIndex;
				ListZoneChecked.Items[numSelectedZoneCH].EnsureVisible();
			}
		}

		private void btnDown_Click(object sender, EventArgs e)
		{
			int num = 0;
			HideControl();
			for (num = 0; num < 200 && !(ListZoneChecked.Items[num].SubItems[2].Text == ""); num++)
			{
			}
			if (numSelectedZoneCH < num - 1)
			{
				int num2 = bufZoneListRight[numSelectZoneList, numSelectedZoneCH + 1];
				string text = ListZoneChecked.Items[numSelectedZoneCH + 1].SubItems[2].Text;
				bufZoneListRight[numSelectZoneList, numSelectedZoneCH + 1] = bufZoneListRight[numSelectZoneList, numSelectedZoneCH];
				ListZoneChecked.Items[numSelectedZoneCH + 1].SubItems[2].Text = ListZoneChecked.Items[numSelectedZoneCH].SubItems[2].Text;
				bufZoneListRight[numSelectZoneList, numSelectedZoneCH] = num2;
				ListZoneChecked.Items[numSelectedZoneCH].SubItems[2].Text = text;
				int itemIndex = numSelectedZoneCH + 1;
				ListZoneChecked.SelectedIndices.Clear();
				ListZoneChecked.SelectedIndices.Add(itemIndex);
				numSelectedZoneCH = itemIndex;
				ListZoneChecked.Items[numSelectedZoneCH].EnsureVisible();
			}
		}

		private void textZoneName_TextChanged(object sender, EventArgs e)
		{
			int selectionStart = textZoneName.SelectionStart;
			byte[] bytes = utf8.GetBytes(textZoneName.Text);
			bytes = Encoding.Convert(utf8, gbk, bytes);
			if (bytes.Length > 16)
			{
				textZoneName.Text = textZoneName.Text.Substring(0, textZoneName.Text.Length - 1);
			}
			textZoneName.Select(textZoneName.Text.Length, 0);
			textZoneName.SelectionStart = selectionStart;
		}

		private void textZoneName_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListZoneno - 1;
			if (textZoneName.Visible)
			{
				textZoneName.Text = listZone.Items[index].SubItems[2].Text;
			}
			else
			{
				listZone.Items[index].SubItems[2].Text = textZoneName.Text;
			}
		}

		private void textZoneName_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				textZoneName.Visible = false;
			}
		}

		private void listFM_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.X >= 1001)
			{
				HideControl();
				return;
			}
			PositionFMControl();
			int index = (numSelectedFM = ListFMCHno - 1);
			if (listFM.Items[index].SubItems[2].Text == "")
			{
				cboxFMRange.SelectedIndex = 0;
				cboxFMRange.Visible = true;
				cboxFMRange.Focus();
				FMTypeSelect = cboxFMRange.SelectedIndex;
			}
			else if (e.X <= 250)
			{
				cboxFMRange.Text = listFM.Items[index].SubItems[2].Text;
				cboxFMRange.Visible = true;
				cboxFMRange.Focus();
				FMTypeSelect = cboxFMRange.SelectedIndex;
			}
			else if (e.X <= 350)
			{
				if (!(listFM.Items[index].SubItems[2].Text == cboxFMRange.Items[0].ToString()))
				{
					cboxFMDemod.Text = listFM.Items[index].SubItems[3].Text;
					cboxFMDemod.Visible = true;
					cboxFMDemod.Focus();
				}
			}
			else if (e.X <= 450)
			{
				if (listFM.Items[index].SubItems[2].Text == cboxFMRange.Items[0].ToString())
				{
					numFMFreq.Text = listFM.Items[index].SubItems[4].Text;
					numFMFreq.Visible = true;
					numFMFreq.Focus();
				}
				else if (listFM.Items[index].SubItems[2].Text == cboxFMRange.Items[1].ToString())
				{
					numSWFreq.Text = listFM.Items[index].SubItems[4].Text;
					numSWFreq.Visible = true;
					numSWFreq.Focus();
				}
				else if (listFM.Items[index].SubItems[2].Text == cboxFMRange.Items[2].ToString())
				{
					numMWFreq.Text = listFM.Items[index].SubItems[4].Text;
					numMWFreq.Visible = true;
					numMWFreq.Focus();
				}
				else if (listFM.Items[index].SubItems[2].Text == cboxFMRange.Items[3].ToString())
				{
					numLWFreq.Text = listFM.Items[index].SubItems[4].Text;
					numLWFreq.Visible = true;
					numLWFreq.Focus();
				}
			}
			else if (e.X <= 550)
			{
				cboxFMStep.Text = listFM.Items[index].SubItems[4].Text;
				cboxFMStep.Visible = true;
				cboxFMStep.Focus();
			}
			else if (e.X <= 650)
			{
				cboxFMBW.Text = listFM.Items[index].SubItems[4].Text;
				cboxFMBW.Visible = true;
				cboxFMBW.Focus();
			}
			else if (e.X <= 750)
			{
				cboxFMATT.Text = listFM.Items[index].SubItems[4].Text;
				cboxFMATT.Visible = true;
				cboxFMATT.Focus();
			}
			else if (e.X <= 850)
			{
				numFMBFO.Text = listFM.Items[index].SubItems[4].Text;
				numFMBFO.Visible = true;
				numFMBFO.Focus();
			}
			else
			{
				txtFMCHAlias.Text = listFM.Items[index].SubItems[5].Text;
				txtFMCHAlias.Visible = true;
				txtFMCHAlias.Focus();
			}
		}

		private void listFM_MouseDown(object sender, MouseEventArgs e)
		{
			HideControl();
		}

		private void listFM_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num = ListFMCHno - 1;
			numSelectedFM = num;
		}

		private void listFM_MouseCaptureChanged(object sender, EventArgs e)
		{
			HideControl();
		}

		private void numFM1_ValueChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			listFM.Items[index].SubItems[2].Text = numFMFreq.Value.ToString("000.0");
		}

		private void numFM2_ValueChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			listFM.Items[index].SubItems[3].Text = numSWFreq.Value.ToString("00.00");
		}

		private void numFM3_ValueChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			listFM.Items[index].SubItems[4].Text = numMWFreq.Value.ToString();
		}

		private void numFM4_ValueChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			listFM.Items[index].SubItems[5].Text = numLWFreq.Value.ToString();
		}

		private bool CheckText(char a)
		{
			if (a >= '0' && a <= '9')
			{
				return true;
			}
			if (a == 'A' || a == 'B' || a == 'C' || a == 'D' || a == '*' || a == '#')
			{
				return true;
			}
			return false;
		}

		private void listDTMF_MouseDown(object sender, MouseEventArgs e)
		{
			HideControl();
		}

		private void listDTMF_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.X >= 997)
			{
				HideControl();
				return;
			}
			PositionDTMFControl();
			int index = (numSelectedDTMF = ListDTMFno - 1);
			if (e.X >= 286)
			{
				txtDTMFCode.Text = listDTMF.Items[index].SubItems[3].Text;
				txtDTMFCode.Visible = true;
				txtDTMFCode.Focus();
			}
		}

		private void listDTMF_MouseCaptureChanged(object sender, EventArgs e)
		{
			HideControl();
		}

		private void listDTMF_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num = ListDTMFno - 1;
			numSelectedDTMF = num;
		}

		private void txtDTMFCode_TextChanged(object sender, EventArgs e)
		{
			int selectionStart = txtDTMFCode.SelectionStart;
			for (int i = 0; i < txtDTMFCode.Text.Length; i++)
			{
				string text = txtDTMFCode.Text.Substring(i, 1);
				if (!CheckText(text[0]))
				{
					txtDTMFCode.Text = txtDTMFCode.Text.Replace(text, string.Empty);
				}
			}
			txtDTMFCode.Select(txtDTMFCode.Text.Length, 0);
			txtDTMFCode.SelectionStart = selectionStart;
		}

		private void txtDTMFCode_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListDTMFno - 1;
			if (txtDTMFCode.Visible)
			{
				txtDTMFCode.Text = listDTMF.Items[index].SubItems[3].Text;
			}
			else
			{
				listDTMF.Items[index].SubItems[3].Text = txtDTMFCode.Text;
			}
		}

		private void txtDTMFCode_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				txtDTMFCode.Visible = false;
			}
		}

		public void FillPIC1()
		{
			bufSend[0] = 154;
			bufSend[1] = (byte)(WriteAddr >> 8);
			bufSend[2] = (byte)((uint)WriteAddr & 0xFFu);
			for (int i = 0; i < 1024; i++)
			{
				bufSend[3 + i] = bufStartPic[WriteAddr * 1024 + i];
			}
			bufSend[1027] = ArraySum(bufSend, 0, 1027);
			Comm.Write(bufSend, 0, 1028);
		}

		private void BtnOpenPIC_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Untitled(*.*)|*.*";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = openFileDialog.FileName;
				Pic_Startup_2.Load(fileName);
				SourPic = new Bitmap(Pic_Startup_2.Image);
				Init1 = new Bitmap(Image.ResizeImage(SourPic, 360, 180, 0));
				Pic_Startup_2.Image = Init1;
				Pic_Startup.SetBounds(0, 0, 128, 64);
				Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
				Pic_Startup.Image = Init2;
			}
			openFileDialog.Dispose();
		}

		public void imageToByte()
		{
			int num = 0;
			Bitmap bitmap = new Bitmap(Pic_Startup.Image);
			for (int i = 0; i < 1024; i++)
			{
				bufStartPic[i] = 0;
			}
			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < 128; j++)
				{
					for (int k = 0; k < 8; k++)
					{
						Color pixel = bitmap.GetPixel(j, i * 8 + k);
						byte r = pixel.R;
						byte g = pixel.G;
						byte b = pixel.B;
						num = 1023 - (i * 128 + (127 - j));
						bufStartPic[num] >>= 1;
						if (r > 128 && g > 128 && b > 128)
						{
							bufStartPic[num] &= 127;
						}
						else
						{
							bufStartPic[num] |= 128;
						}
					}
				}
			}
			for (int i = 1024; i < 4096; i++)
			{
				bufStartPic[i] = 0;
			}
		}

		private void BtnWritePIC_Click(object sender, EventArgs e)
		{
			imageToByte();
			try
			{
				Comm.Open();
				Comm.DataReceived -= Comm_DataReceived;
				Comm.DataReceived += Comm_DataReceived;
				WriteStep = 8;
				WriteAddr = 0;
				BtnWritePIC.Enabled = false;
				flgComState = 5;
				flgConnect = true;
				if (flgConnect)
				{
					Comm.Write(bufCmdConnect, 0, bufCmdConnect.Length);
				}
				Thread.Sleep(200);
				if (flgConnect)
				{
					Comm.Write(bufCmdConnect, 0, bufCmdConnect.Length);
				}
				Thread.Sleep(200);
				if (flgConnect)
				{
					if (flgLanguage == 0)
					{
						MessageBox.Show("通信错误！");
					}
					else if (flgLanguage == 1)
					{
						MessageBox.Show("通信錯誤！");
					}
					else
					{
						MessageBox.Show("Communication Error!");
					}
					BtnWritePIC.Enabled = true;
					flgComState = 0;
					Comm.DataReceived -= Comm_DataReceived;
					Comm.Close();
				}
			}
			catch (Exception)
			{
				Comm.Close();
				if (flgLanguage == 0)
				{
					MessageBox.Show("串口错误！");
				}
				else if (flgLanguage == 1)
				{
					MessageBox.Show("串口錯誤！");
				}
				else
				{
					MessageBox.Show("Port Error!");
				}
			}
		}

		private void BtnPUp_Click(object sender, EventArgs e)
		{
			int num = Pic_Startup.Location.Y;
			int num2 = Pic_Startup.Location.X;
			if (num > 0)
			{
				num--;
			}
			Pic_Startup.Location = new Point(num2, num);
			Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
			Pic_Startup.Image = Init2;
		}

		private void BtnPDown_Click(object sender, EventArgs e)
		{
			int num = Pic_Startup.Location.Y;
			int num2 = Pic_Startup.Location.X;
			if (num < 115)
			{
				num++;
			}
			if (num + 64 <= Init1.Size.Height)
			{
				Pic_Startup.Location = new Point(num2, num);
				Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
				Pic_Startup.Image = Init2;
			}
		}

		private void BtnPLeft_Click(object sender, EventArgs e)
		{
			int num = Pic_Startup.Location.Y;
			int num2 = Pic_Startup.Location.X;
			if (num2 > 0)
			{
				num2--;
			}
			Pic_Startup.Location = new Point(num2, num);
			Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
			Pic_Startup.Image = Init2;
		}

		private void BtnPRight_Click(object sender, EventArgs e)
		{
			int num = Pic_Startup.Location.Y;
			int num2 = Pic_Startup.Location.X;
			if (num2 < 231)
			{
				num2++;
			}
			if (num2 + 128 <= Init1.Size.Width)
			{
				Pic_Startup.Location = new Point(num2, num);
				Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
				Pic_Startup.Image = Init2;
			}
		}

		private void BtnPPlus_Click(object sender, EventArgs e)
		{
			int num = Init1.Size.Width;
			int num2 = Init1.Size.Height;
			if (num < 360 && num2 < 180)
			{
				num += 2;
				num2++;
			}
			if (num > 360)
			{
				num = 360;
			}
			if (num2 > 180)
			{
				num2 = 180;
			}
			Init1 = new Bitmap(Image.ResizeImage(SourPic, num, num2, 0));
			Pic_Startup_2.Image = Init1;
			Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
			Pic_Startup.Image = Init2;
		}

		private void BtnPPSub_Click(object sender, EventArgs e)
		{
			int num = Init1.Size.Width;
			int num2 = Init1.Size.Height;
			if (num > 128 && num2 > 64)
			{
				num -= 2;
				num2--;
			}
			if (num < 128)
			{
				num = 128;
			}
			if (num2 < 64)
			{
				num2 = 64;
			}
			if (num >= Pic_Startup.Location.X + 128 && num2 >= Pic_Startup.Location.Y + 64)
			{
				Init1 = new Bitmap(Image.ResizeImage(SourPic, num, num2, 0));
				Pic_Startup_2.Image = Init1;
				Init2 = new Bitmap(Image.Cut(Init1, Pic_Startup.Location.X, Pic_Startup.Location.Y, 128, 64));
				Pic_Startup.Image = Init2;
			}
		}

		private void TimerMove_Tick(object sender, EventArgs e)
		{
			TimerPicture++;
			if (TimerPicture > 50)
			{
				if (flagUPButton)
				{
					BtnPUp_Click(sender, e);
				}
				else if (flagDownButton)
				{
					BtnPDown_Click(sender, e);
				}
				else if (flagLeftButton)
				{
					BtnPLeft_Click(sender, e);
				}
				else if (flagRightButton)
				{
					BtnPRight_Click(sender, e);
				}
				else if (flagPlusButton)
				{
					BtnPPlus_Click(sender, e);
				}
				else if (flagSubButton)
				{
					BtnPPSub_Click(sender, e);
				}
			}
		}

		private void BtnPUp_MouseDown(object sender, MouseEventArgs e)
		{
			TimerPicture = 0;
			flagUPButton = true;
		}

		private void BtnPUp_MouseUp(object sender, MouseEventArgs e)
		{
			flagUPButton = false;
		}

		private void BtnPDown_MouseDown(object sender, MouseEventArgs e)
		{
			TimerPicture = 0;
			flagDownButton = true;
		}

		private void BtnPDown_MouseUp(object sender, MouseEventArgs e)
		{
			flagDownButton = false;
		}

		private void BtnPLeft_MouseDown(object sender, MouseEventArgs e)
		{
			TimerPicture = 0;
			flagLeftButton = true;
		}

		private void BtnPLeft_MouseUp(object sender, MouseEventArgs e)
		{
			flagLeftButton = false;
		}

		private void BtnPRight_MouseDown(object sender, MouseEventArgs e)
		{
			TimerPicture = 0;
			flagRightButton = true;
		}

		private void BtnPRight_MouseUp(object sender, MouseEventArgs e)
		{
			flagRightButton = false;
		}

		private void BtnPPlus_MouseDown(object sender, MouseEventArgs e)
		{
			TimerPicture = 0;
			flagPlusButton = true;
		}

		private void BtnPPlus_MouseUp(object sender, MouseEventArgs e)
		{
			flagPlusButton = false;
		}

		private void BtnPPSub_MouseDown(object sender, MouseEventArgs e)
		{
			TimerPicture = 0;
			flagSubButton = true;
		}

		private void BtnPPSub_MouseUp(object sender, MouseEventArgs e)
		{
			flagSubButton = false;
		}

		private void chboxWRLogo_CheckedChanged(object sender, EventArgs e)
		{
			if (chboxWRLogo.CheckState == CheckState.Checked)
			{
				flagFollow1 = true;
			}
			else
			{
				flagFollow1 = false;
			}
		}

		private void MainForm_MouseClick(object sender, MouseEventArgs e)
		{
			HideControl();
		}

		private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			HideControl();
		}

		private void toolStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			HideControl();
		}

		private void statusStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			HideControl();
		}

		public void Comm_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			if (e.EventType == SerialData.Eof || !Comm.IsOpen || Comm.BytesToRead <= 0)
			{
				return;
			}
			flagSend = false;
			TimerSend = 0;
			try
			{
				bufRecv[cntRecv++] = (byte)Comm.ReadByte();
				if (bufRecv[0] == 0)
				{
					cntRecv = 0;
					flgConnect = true;
					Comm.ReceivedBytesThreshold = 1;
					Thread.Sleep(200);
				}
				else
				{
					flgConnect = false;
					Comm.ReceivedBytesThreshold = 1;
					RevDateOperation();
				}
			}
			catch (Exception)
			{
				Comm.DataReceived -= Comm_DataReceived;
				Comm.Close();
				Invoke((EventHandler)delegate
				{
					if (flgLanguage == 0)
					{
						MessageBox.Show("通信错误！");
					}
					else if (flgLanguage == 1)
					{
						MessageBox.Show("通信錯誤！");
					}
					else
					{
						MessageBox.Show("Communication Error!");
					}
				});
			}
		}

		public void RevDateOperation()
		{
			switch (flgComState)
			{
			case 2:
				if (bufRecv[0] != 6 && bufRecv[0] != 82 && cntRecv == 1)
				{
					cntRecv = 0;
					Invoke((EventHandler)delegate
					{
						if (flgLanguage == 0)
						{
							MessageBox.Show("通信错误！");
						}
						else if (flgLanguage == 1)
						{
							MessageBox.Show("通信錯誤！");
						}
						else
						{
							MessageBox.Show("Communication Error!");
						}
					});
					Comm.DataReceived -= Comm_DataReceived;
					Comm.Close();
				}
				else if (bufRecv[0] == 6 && cntRecv == 1)
				{
					cntRecv = 0;
					flgWriteASK = false;
					addrFlash = 0;
					bufSend[0] = 82;
					bufSend[1] = 0;
					bufSend[2] = 8;
					bufSend[3] = 90;
					ASKLenth = 1028;
					Comm.ReceivedBytesThreshold = 1;
					Comm.Write(bufSend, 0, 4);
					Thread.Sleep(1);
					flagSend = true;
					TimerSend = 0;
				}
				else
				{
					if (bufRecv[0] != 82 || cntRecv != 1028)
					{
						break;
					}
					cntRecv = 0;
					cntProgress++;
					if (bufRecv[1027] != ArraySum(bufRecv, 0, 1027))
					{
						Invoke((EventHandler)delegate
						{
							if (flgLanguage == 0)
							{
								MessageBox.Show("数据校验出错！");
							}
							else if (flgLanguage == 1)
							{
								MessageBox.Show("數據校驗出錯！");
							}
							else
							{
								MessageBox.Show("Data Error!");
							}
						});
						Comm.DataReceived -= Comm_DataReceived;
						Comm.Close();
						break;
					}
					if (bufRecv[1] == 0 && bufRecv[2] == 8)
					{
						if (!ArrayCompare(bufOld, 0, bufRecv, 3, 12) && txtOld.Text != "707070")
						{
							Comm.DataReceived -= Comm_DataReceived;
							Comm.Write(bufCmdEnd, 0, bufCmdEnd.Length);
							Invoke((EventHandler)delegate
							{
								if (flgLanguage == 0)
								{
									MessageBox.Show("密码错误！");
								}
								else if (flgLanguage == 1)
								{
									MessageBox.Show("密碼錯誤！");
								}
								else
								{
									MessageBox.Show("Password Error!");
								}
							});
							Thread.Sleep(10);
							Comm.Close();
							break;
						}
						for (int i = 0; i < 1024; i++)
						{
							bufCFG[i] = bufRecv[3 + i];
						}
						addrFlash = 9;
						bufSend[0] = 82;
						bufSend[1] = (byte)((uint)(addrFlash >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)addrFlash & 0xFFu);
						bufSend[3] = ArraySum(bufSend, 0, 3);
						ASKLenth = 1028;
						Comm.ReceivedBytesThreshold = 1;
						Comm.Write(bufSend, 0, 4);
						Thread.Sleep(1);
						flagSend = true;
						TimerSend = 0;
						break;
					}
					if (addrFlash < 12)
					{
						for (int i = 0; i < 1024; i++)
						{
							bufCFG[(addrFlash - 8) * 1024 + i] = bufRecv[3 + i];
						}
					}
					else if (addrFlash < 64)
					{
						for (int i = 0; i < 1024; i++)
						{
							bufAll[(addrFlash - 16) * 1024 + i] = bufRecv[3 + i];
						}
					}
					else if (addrFlash < 240)
					{
						for (int i = 0; i < 1024; i++)
						{
							bufZone[(addrFlash - 112) * 1024 + i] = bufRecv[3 + i];
						}
					}
					else if (addrFlash == 856)
					{
						for (int i = 0; i < 1024; i++)
						{
							bufFM[(addrFlash - 856) * 1024 + i] = bufRecv[3 + i];
						}
					}
					if (addrFlash == 11)
					{
						addrFlash = 16;
					}
					else if (addrFlash == 63)
					{
						addrFlash = 112;
					}
					else if (addrFlash == 239)
					{
						addrFlash = 856;
					}
					else
					{
						addrFlash++;
					}
					if (addrFlash >= 860)
					{
						Comm.Write(bufCmdEnd, 0, bufCmdEnd.Length);
						flgCommCompleted = true;
						Invoke((EventHandler)delegate
						{
							FormRead.labread.Visible = true;
							FormRead.prgRead.Value = cntProgress;
							DataToPanel(flag: true);
							if (flgLanguage == 0)
							{
								MessageBox.Show("读频完成！");
							}
							else if (flgLanguage == 1)
							{
								MessageBox.Show("讀頻完成！");
							}
							else
							{
								MessageBox.Show("Completed!");
							}
							FormRead.Close();
						});
						Thread.Sleep(150);
						Comm.DataReceived -= Comm_DataReceived;
						Comm.Close();
					}
					else
					{
						bufSend[0] = 82;
						bufSend[1] = (byte)((uint)(addrFlash >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)addrFlash & 0xFFu);
						bufSend[3] = ArraySum(bufSend, 0, 3);
						ASKLenth = 1028;
						Comm.ReceivedBytesThreshold = 1;
						Comm.Write(bufSend, 0, 4);
						Thread.Sleep(1);
						flagSend = true;
						TimerSend = 0;
					}
				}
				break;
			case 3:
				if (bufRecv[0] != 6 && bufRecv[0] != 82 && cntRecv == 1)
				{
					cntRecv = 0;
					Invoke((EventHandler)delegate
					{
						if (flgLanguage == 0)
						{
							MessageBox.Show("通信错误！");
						}
						else if (flgLanguage == 1)
						{
							MessageBox.Show("通信錯誤！");
						}
						else
						{
							MessageBox.Show("Communication Error!");
						}
					});
					Comm.DataReceived -= Comm_DataReceived;
					Comm.Close();
				}
				else if (bufRecv[0] == 6 && cntRecv == 1)
				{
					cntRecv = 0;
					if (flgWriteASK)
					{
						addrFlash = 0;
						bufSend[0] = 82;
						bufSend[1] = 0;
						bufSend[2] = 0;
						bufSend[3] = 82;
						ASKLenth = 1028;
						Comm.ReceivedBytesThreshold = 1;
						Comm.Write(bufSend, 0, 4);
						Thread.Sleep(1);
						flagSend = true;
						TimerSend = 0;
						break;
					}
					addrFlash++;
					if (addrFlash < 4)
					{
						bufSend[0] = 144;
						bufSend[1] = (byte)((uint)(addrFlash >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)addrFlash & 0xFFu);
						for (int i = 0; i < 1024; i++)
						{
							bufSend[3 + i] = bufCFG[addrFlash * 1024 + i];
						}
						bufSend[1027] = ArraySum(bufSend, 0, 1027);
						ASKLenth = 1;
						Comm.ReceivedBytesThreshold = 1;
						cntProgress++;
						Comm.Write(bufSend, 0, 1028);
					}
					else if (addrFlash < 52)
					{
						bufSend[0] = 145;
						bufSend[1] = (byte)((uint)(addrFlash - 4 >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)(addrFlash - 4) & 0xFFu);
						for (int i = 0; i < 1024; i++)
						{
							bufSend[3 + i] = bufAll[(addrFlash - 4) * 1024 + i];
						}
						bufSend[1027] = ArraySum(bufSend, 0, 1027);
						ASKLenth = 1;
						Comm.ReceivedBytesThreshold = 1;
						cntProgress++;
						Comm.Write(bufSend, 0, 1028);
					}
					else if (addrFlash < 180)
					{
						bufSend[0] = 146;
						bufSend[1] = (byte)((uint)(addrFlash - 52 >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)(addrFlash - 52) & 0xFFu);
						for (int i = 0; i < 1024; i++)
						{
							bufSend[3 + i] = bufZone[(addrFlash - 52) * 1024 + i];
						}
						bufSend[1027] = ArraySum(bufSend, 0, 1027);
						ASKLenth = 1;
						Comm.ReceivedBytesThreshold = 1;
						cntProgress++;
						Comm.Write(bufSend, 0, 1028);
					}
					else if (addrFlash < 184)
					{
						bufSend[0] = 153;
						bufSend[1] = (byte)((uint)(addrFlash - 180 >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)(addrFlash - 180) & 0xFFu);
						for (int i = 0; i < 1024; i++)
						{
							bufSend[3 + i] = bufFM[(addrFlash - 180) * 1024 + i];
						}
						bufSend[1027] = ArraySum(bufSend, 0, 1027);
						ASKLenth = 1;
						Comm.ReceivedBytesThreshold = 1;
						cntProgress++;
						Comm.Write(bufSend, 0, 1028);
					}
					else if (flagFollow1 && addrFlash < 185)
					{
						bufSend[0] = 154;
						bufSend[1] = (byte)((uint)(addrFlash - 184 >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)(addrFlash - 184) & 0xFFu);
						for (int i = 0; i < 1024; i++)
						{
							bufSend[3 + i] = bufStartPic[(addrFlash - 184) * 1024 + i];
						}
						bufSend[1027] = ArraySum(bufSend, 0, 1027);
						ASKLenth = 1;
						Comm.ReceivedBytesThreshold = 1;
						cntProgress++;
						Comm.Write(bufSend, 0, 1028);
					}
					if ((flagFollow1 || addrFlash < 184) && (!flagFollow1 || addrFlash < 185))
					{
						break;
					}
					Comm.DataReceived -= Comm_DataReceived;
					Comm.Write(bufCmdEnd, 0, bufCmdEnd.Length);
					cntProgress = maxWriteProgress;
					Thread.Sleep(150);
					flgCommCompleted = true;
					Invoke((EventHandler)delegate
					{
						if (flgLanguage == 0)
						{
							MessageBox.Show("写频完成！");
						}
						else if (flgLanguage == 1)
						{
							MessageBox.Show("寫頻完成！");
						}
						else
						{
							MessageBox.Show("Completed!");
						}
						if (flgCloseWrite)
						{
							flgCloseWrite = true;
							FormWrite.Close();
						}
					});
					Thread.Sleep(150);
					Comm.DataReceived -= Comm_DataReceived;
					Comm.Close();
				}
				else
				{
					if (bufRecv[0] != 82 || cntRecv != 1028)
					{
						break;
					}
					cntRecv = 0;
					if (bufRecv[1027] != ArraySum(bufRecv, 0, 1027))
					{
						Invoke((EventHandler)delegate
						{
							if (flgLanguage == 0)
							{
								MessageBox.Show("数据校验出错！");
							}
							else if (flgLanguage == 1)
							{
								MessageBox.Show("數據校驗出錯！");
							}
							else
							{
								MessageBox.Show("Data Error!");
							}
						});
						Comm.DataReceived -= Comm_DataReceived;
						Comm.Close();
					}
					else if (bufRecv[1] == 0 && bufRecv[2] == 0)
					{
						flgWriteASK = false;
						addrFlash = 0;
						bufSend[0] = 82;
						bufSend[1] = 0;
						bufSend[2] = 8;
						bufSend[3] = 90;
						ASKLenth = 1028;
						Comm.ReceivedBytesThreshold = 1;
						Comm.Write(bufSend, 0, 4);
						Thread.Sleep(1);
						flagSend = true;
						TimerSend = 0;
					}
					else
					{
						if (bufRecv[1] != 0 || bufRecv[2] != 8)
						{
							break;
						}
						if (!ArrayCompare(bufOld, 0, bufRecv, 3, 12) && txtOld.Text != "707070")
						{
							Comm.DataReceived -= Comm_DataReceived;
							Comm.Write(bufCmdEnd, 0, bufCmdEnd.Length);
							Invoke((EventHandler)delegate
							{
								if (flgLanguage == 0)
								{
									MessageBox.Show("密码错误！");
								}
								else if (flgLanguage == 1)
								{
									MessageBox.Show("密碼錯誤！");
								}
								else
								{
									MessageBox.Show("Password Error!");
								}
							});
							Thread.Sleep(10);
							Comm.Close();
							break;
						}
						addrFlash = 0;
						bufSend[0] = 144;
						bufSend[1] = (byte)((uint)(addrFlash >> 8) & 0xFFu);
						bufSend[2] = (byte)((uint)addrFlash & 0xFFu);
						for (int i = 0; i < 12; i++)
						{
							if (flgChangePW)
							{
								bufCFG[i] = bufNew[i];
							}
							else
							{
								bufCFG[i] = bufRecv[3 + i];
							}
						}
						for (int i = 0; i < 1024; i++)
						{
							bufSend[3 + i] = bufCFG[i];
						}
						bufSend[1027] = ArraySum(bufSend, 0, 1027);
						ASKLenth = 1;
						Comm.ReceivedBytesThreshold = 1;
						cntProgress++;
						Comm.Write(bufSend, 0, 1028);
					}
				}
				break;
			case 5:
				if (bufRecv[0] == 6)
				{
					cntRecv = 0;
					if (WriteAddr >= 4)
					{
						Comm.Write(bufCmdEnd, 0, bufCmdEnd.Length);
						Invoke((EventHandler)delegate
						{
							if (flgLanguage == 0)
							{
								MessageBox.Show("写入完成！");
							}
							else if (flgLanguage == 1)
							{
								MessageBox.Show("寫入完成！");
							}
							else
							{
								MessageBox.Show("Completed!");
							}
							BtnWritePIC.Enabled = true;
						});
						Comm.DataReceived -= Comm_DataReceived;
						Comm.Close();
					}
					else
					{
						FillPIC1();
						WriteAddr++;
						Invoke((EventHandler)delegate
						{
							labCntPIC.Text = WriteAddr.ToString();
						});
					}
					break;
				}
				cntRecv = 0;
				Comm.Write(bufCmdEnd, 0, bufCmdEnd.Length);
				Invoke((EventHandler)delegate
				{
					if (flgLanguage == 0)
					{
						MessageBox.Show("通信错误！");
					}
					else if (flgLanguage == 1)
					{
						MessageBox.Show("通信錯誤！");
					}
					else
					{
						MessageBox.Show("Communication Error!");
					}
					BtnWritePIC.Enabled = true;
				});
				Comm.DataReceived -= Comm_DataReceived;
				Comm.Close();
				break;
			case 4:
				break;
			}
		}

		private void btnCalTime_Click(object sender, EventArgs e)
		{
			try
			{
				Comm.Open();
				Comm.DataReceived -= Comm_DataReceived;
				Comm.DataReceived += Comm_DataReceived;
				Comm.Write(bufCalTime, 0, bufCalTime.Length);
				Thread.Sleep(200);
				Comm.DataReceived -= Comm_DataReceived;
				Comm.Close();
			}
			catch (Exception)
			{
				Comm.Close();
				if (flgLanguage == 0)
				{
					MessageBox.Show("串口错误！");
				}
				else if (flgLanguage == 1)
				{
					MessageBox.Show("串口錯誤！");
				}
				else
				{
					MessageBox.Show("Poryt Error!");
				}
			}
		}

		private void cboxFMRange_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxFMRange.Visible = false;
			}
		}

		private void cboxFMRange_VisibleChanged(object sender, EventArgs e)
		{
			int num = ListFMCHno - 1;
			int num2 = 0;
			if (cboxFMRange.Visible)
			{
				cboxFMRange.Text = listFM.Items[num].SubItems[2].Text;
				return;
			}
			for (num2 = 0; num2 < 4 && !(cboxFMRange.Text == cboxFMRange.Items[num2].ToString()); num2++)
			{
			}
			if (num2 == 4)
			{
				ClearFMCH(num);
			}
			else if (listFM.Items[num].SubItems[2].Text == "" || FMTypeSelect != cboxFMRange.SelectedIndex)
			{
				listFM.Items[num].SubItems[2].Text = cboxFMRange.Text;
				if (flgLanguage == 0)
				{
					listFM.Items[num].SubItems[9].Text = "    未知电台    ";
				}
				else if (flgLanguage == 1)
				{
					listFM.Items[num].SubItems[9].Text = "    未知電臺    ";
				}
				else if (flgLanguage == 2)
				{
					listFM.Items[num].SubItems[9].Text = "Unknown Station";
				}
				listFM.Items[num].SubItems[5].Text = cboxFMStep.Items[0].ToString();
				listFM.Items[num].SubItems[6].Text = cboxFMBW.Items[0].ToString();
				listFM.Items[num].SubItems[7].Text = cboxFMATT.Items[0].ToString();
				listFM.Items[num].SubItems[8].Text = "0";
				switch (cboxFMRange.SelectedIndex)
				{
				case 0:
					listFM.Items[num].SubItems[3].Text = "FM";
					listFM.Items[num].SubItems[4].Text = "108.00";
					break;
				case 1:
					listFM.Items[num].SubItems[3].Text = cboxFMDemod.Items[0].ToString();
					listFM.Items[num].SubItems[4].Text = "2.300";
					break;
				case 2:
					listFM.Items[num].SubItems[3].Text = cboxFMDemod.Items[0].ToString();
					listFM.Items[num].SubItems[4].Text = "520";
					break;
				case 3:
					listFM.Items[num].SubItems[3].Text = cboxFMDemod.Items[0].ToString();
					listFM.Items[num].SubItems[4].Text = "153";
					break;
				}
			}
			else
			{
				listFM.Items[num].SubItems[2].Text = cboxFMRange.Text;
			}
		}

		private void cboxFMDemod_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxFMDemod.Visible = false;
			}
		}

		private void cboxFMDemod_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (cboxFMDemod.Visible)
			{
				cboxFMDemod.Text = listFM.Items[index].SubItems[3].Text;
			}
			else
			{
				listFM.Items[index].SubItems[3].Text = cboxFMDemod.Text;
			}
		}

		private void numFMFreq_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				numFMFreq.Visible = false;
			}
		}

		private void numFMFreq_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (numFMFreq.Visible)
			{
				numFMFreq.Text = listFM.Items[index].SubItems[4].Text;
			}
			else
			{
				listFM.Items[index].SubItems[4].Text = numFMFreq.Text;
			}
		}

		private void numMWFreq_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				numMWFreq.Visible = false;
			}
		}

		private void numMWFreq_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (numMWFreq.Visible)
			{
				numMWFreq.Text = listFM.Items[index].SubItems[4].Text;
			}
			else
			{
				listFM.Items[index].SubItems[4].Text = numMWFreq.Text;
			}
		}

		private void numLWFreq_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				numLWFreq.Visible = false;
			}
		}

		private void numLWFreq_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (numLWFreq.Visible)
			{
				numLWFreq.Text = listFM.Items[index].SubItems[4].Text;
			}
			else
			{
				listFM.Items[index].SubItems[4].Text = numLWFreq.Text;
			}
		}

		private void numSWFreq_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				numSWFreq.Visible = false;
			}
		}

		private void numSWFreq_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (numSWFreq.Visible)
			{
				numSWFreq.Text = listFM.Items[index].SubItems[4].Text;
			}
			else
			{
				listFM.Items[index].SubItems[4].Text = numSWFreq.Text;
			}
		}

		private void cboxFMStep_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxFMStep.Visible = false;
			}
		}

		private void cboxFMStep_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (cboxFMStep.Visible)
			{
				cboxFMStep.Text = listFM.Items[index].SubItems[5].Text;
			}
			else
			{
				listFM.Items[index].SubItems[5].Text = cboxFMStep.Text;
			}
		}

		private void cboxFMBW_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxFMBW.Visible = false;
			}
		}

		private void cboxFMBW_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (cboxFMBW.Visible)
			{
				cboxFMBW.Text = listFM.Items[index].SubItems[6].Text;
			}
			else
			{
				listFM.Items[index].SubItems[6].Text = cboxFMBW.Text;
			}
		}

		private void cboxFMATT_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cboxFMATT.Visible = false;
			}
		}

		private void cboxFMATT_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (cboxFMATT.Visible)
			{
				cboxFMATT.Text = listFM.Items[index].SubItems[7].Text;
			}
			else
			{
				listFM.Items[index].SubItems[7].Text = cboxFMATT.Text;
			}
		}

		private void numFMBFO_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				numFMBFO.Visible = false;
			}
		}

		private void numFMBFO_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (numFMBFO.Visible)
			{
				numFMBFO.Text = listFM.Items[index].SubItems[8].Text;
			}
			else
			{
				listFM.Items[index].SubItems[8].Text = numFMBFO.Text;
			}
		}

		private void txtFMCHAlias_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				txtFMCHAlias.Visible = false;
			}
		}

		private void txtFMCHAlias_VisibleChanged(object sender, EventArgs e)
		{
			int index = ListFMCHno - 1;
			if (txtFMCHAlias.Visible)
			{
				txtFMCHAlias.Text = listFM.Items[index].SubItems[9].Text;
			}
			else
			{
				listFM.Items[index].SubItems[9].Text = txtFMCHAlias.Text;
			}
		}

		private void txtFMCHAlias_TextChanged(object sender, EventArgs e)
		{
			byte[] bytes = utf8.GetBytes(txtFMCHAlias.Text);
			bytes = Encoding.Convert(utf8, gbk, bytes);
			int selectionStart = txtFMCHAlias.SelectionStart;
			if (bytes.Length > 16)
			{
				txtFMCHAlias.Text = txtFMCHAlias.Text.Substring(0, txtFMCHAlias.Text.Length - 1);
			}
			txtFMCHAlias.Select(txtFMCHAlias.Text.Length, 0);
			txtFMCHAlias.SelectionStart = selectionStart;
		}
	}
}
namespace UV_98.Properties
{
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("UV_98.Properties.Resources", typeof(Resources).Assembly);
					resourceMan = resourceManager;
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		internal Resources()
		{
		}
	}
}
namespace DM550_NOLCD
{
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
			if (windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
			{
				try
				{
					Application.Run(new MainForm());
					return;
				}
				catch (Exception)
				{
					Application.Exit();
					return;
				}
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.UseShellExecute = true;
			processStartInfo.WorkingDirectory = Environment.CurrentDirectory;
			processStartInfo.FileName = Application.ExecutablePath;
			processStartInfo.Verb = "runas";
			try
			{
				Process.Start(processStartInfo);
			}
			catch
			{
				return;
			}
			Application.Exit();
		}
	}
	public class GetOS
	{
		private const string Windows2000 = "5.0";

		private const string WindowsXP = "5.1";

		private const string Windows2003 = "5.2";

		private const string Windows2008 = "6.0";

		private const string Windows7 = "6.1";

		private const string Windows8OrWindows81 = "6.2";

		private const string Windows10 = "10.0";

		private string OSystemName;

		public string OSstm
		{
			get
			{
				return OSystemName;
			}
			set
			{
				OSystemName = value;
			}
		}

		public GetOS()
		{
			switch (Environment.OSVersion.Version.Major + "." + Environment.OSVersion.Version.Minor)
			{
			case "5.0":
				OSstm = "Windows2000";
				break;
			case "5.1":
				OSstm = "WindowsXP";
				break;
			case "5.2":
				OSstm = "Windows2003";
				break;
			case "6.0":
				OSstm = "Windows2008";
				break;
			case "6.1":
				OSstm = "Windows7";
				break;
			case "6.2":
				OSstm = "Windows8.OrWindows8.1";
				break;
			case "10.0":
				OSstm = "Windows10";
				break;
			}
		}
	}
	public class DesClass
	{
		public static SecureString key = new SecureString();

		public static void DESSetKey()
		{
			key.AppendChar('b');
			key.AppendChar('a');
			key.AppendChar('d');
			key.AppendChar('w');
			key.AppendChar('o');
			key.AppendChar('r');
			key.AppendChar('k');
			key.AppendChar('s');
		}

		public static string fromSecurityString(SecureString ss)
		{
			return Marshal.PtrToStringBSTR(Marshal.SecureStringToBSTR(key));
		}

		public static string RSAEncryption(string express)
		{
			CspParameters cspParameters = new CspParameters();
			cspParameters.KeyContainerName = "rsa_hs";
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(cspParameters);
			byte[] bytes = Encoding.Default.GetBytes(express);
			byte[] inArray = rSACryptoServiceProvider.Encrypt(bytes, fOAEP: false);
			return Convert.ToBase64String(inArray);
		}

		public static string RSAEncryption(object express)
		{
			CspParameters cspParameters = new CspParameters();
			cspParameters.KeyContainerName = "rsa_hs";
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(cspParameters);
			MemoryStream memoryStream = new MemoryStream();
			IFormatter formatter = new BinaryFormatter();
			formatter.Serialize(memoryStream, express);
			memoryStream.Position = 0L;
			byte[] array = new byte[memoryStream.Length];
			memoryStream.Read(array, 0, array.Length);
			byte[] inArray = rSACryptoServiceProvider.Encrypt(array, fOAEP: false);
			return Convert.ToBase64String(inArray);
		}

		public static string RSADecrypt(string ciphertext)
		{
			CspParameters cspParameters = new CspParameters();
			cspParameters.KeyContainerName = "rsa_hs";
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(cspParameters);
			byte[] rgb = Convert.FromBase64String(ciphertext);
			byte[] bytes = rSACryptoServiceProvider.Decrypt(rgb, fOAEP: false);
			return Encoding.Default.GetString(bytes);
		}

		public static object RSADecryptObj(string ciphertext)
		{
			CspParameters cspParameters = new CspParameters();
			cspParameters.KeyContainerName = "rsa_hs";
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(cspParameters);
			byte[] rgb = Convert.FromBase64String(ciphertext);
			byte[] array = rSACryptoServiceProvider.Decrypt(rgb, fOAEP: false);
			MemoryStream memoryStream = new MemoryStream();
			IFormatter formatter = new BinaryFormatter();
			memoryStream.Write(array, 0, array.Length);
			memoryStream.Position = 0L;
			return formatter.Deserialize(memoryStream);
		}

		public static string DESEncrypt(string _strQ, string strKey)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(_strQ);
			MemoryStream memoryStream = new MemoryStream();
			DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateEncryptor(Encoding.UTF8.GetBytes(strKey), Encoding.UTF8.GetBytes(strKey)), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			return Convert.ToBase64String(memoryStream.ToArray()).Replace("+", "%");
		}

		public static string DESDecrypt(string _strQ, string strKey)
		{
			_strQ = _strQ.Replace("%", "+");
			byte[] array = Convert.FromBase64String(_strQ);
			MemoryStream memoryStream = new MemoryStream();
			DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateDecryptor(Encoding.UTF8.GetBytes(strKey), Encoding.UTF8.GetBytes(strKey)), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.FlushFinalBlock();
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
	}
	public static class DoubleBufferListView
	{
		public static void DoubleBufferedListView(this ListView lv, bool flag)
		{
			Type type = lv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(lv, flag, null);
		}
	}
}
namespace UV_98.Properties
{
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "10.0.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

		public static Settings Default => defaultInstance;
	}
}
