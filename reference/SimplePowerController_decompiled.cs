using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using CControls;
using SimplePowerController.Properties;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("磁场控制系统软件")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("中国船舶集团第七一〇研究所\n\n国防科技工业弱磁一级计量站")]
[assembly: AssemblyProduct("磁场控制系统软件")]
[assembly: AssemblyCopyright("Copyright ©  2023")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("937ca88f-1851-42b2-ab2d-8665326d27ca")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]
[assembly: AssemblyVersion("1.0.2.0")]
namespace SimplePowerController
{
	internal class AboutBox1 : Form
	{
		private IContainer components;

		private PictureBox logoPictureBox;

		private Label labelProductName;

		private Label labelVersion;

		private Label labelCopyright;

		private Label labelCompanyName;

		private Button button1;

		private TextBox textBoxDescription;

		public string AssemblyTitle
		{
			get
			{
				object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), inherit: false);
				if (customAttributes.Length != 0)
				{
					AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)customAttributes[0];
					if (assemblyTitleAttribute.Title != "")
					{
						return assemblyTitleAttribute.Title;
					}
				}
				return Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
			}
		}

		public string AssemblyVersion
		{
			get
			{
				Version version = Assembly.GetExecutingAssembly().GetName().Version;
				return $"V{version.Major}.{version.Minor}.{version.Build}";
			}
		}

		public string AssemblyDescription
		{
			get
			{
				object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), inherit: false);
				if (customAttributes.Length == 0)
				{
					return "";
				}
				return ((AssemblyDescriptionAttribute)customAttributes[0]).Description;
			}
		}

		public string AssemblyProduct
		{
			get
			{
				object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), inherit: false);
				if (customAttributes.Length == 0)
				{
					return "";
				}
				return ((AssemblyProductAttribute)customAttributes[0]).Product;
			}
		}

		public string AssemblyCopyright
		{
			get
			{
				object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), inherit: false);
				if (customAttributes.Length == 0)
				{
					return "";
				}
				return ((AssemblyCopyrightAttribute)customAttributes[0]).Copyright;
			}
		}

		public string AssemblyCompany
		{
			get
			{
				object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), inherit: false);
				if (customAttributes.Length == 0)
				{
					return "";
				}
				return ((AssemblyCompanyAttribute)customAttributes[0]).Company;
			}
		}

		public AboutBox1()
		{
			InitializeComponent();
			((Control)this).Text = $"关于 {AssemblyTitle}";
			((Control)labelProductName).Text = AssemblyProduct;
			((Control)labelVersion).Text = $"版本 {AssemblyVersion}";
			((Control)labelCopyright).Text = AssemblyCopyright;
			((Control)labelCompanyName).Text = AssemblyCompany;
			((Control)textBoxDescription).Text = AssemblyDescription;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			((Form)this).Close();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Expected O, but got Unknown
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(AboutBox1));
			labelProductName = new Label();
			labelVersion = new Label();
			labelCopyright = new Label();
			labelCompanyName = new Label();
			button1 = new Button();
			logoPictureBox = new PictureBox();
			textBoxDescription = new TextBox();
			((ISupportInitialize)logoPictureBox).BeginInit();
			((Control)this).SuspendLayout();
			((Control)labelProductName).AutoSize = true;
			((Control)labelProductName).Location = new Point(216, 23);
			((Control)labelProductName).Name = "labelProductName";
			((Control)labelProductName).Size = new Size(53, 12);
			((Control)labelProductName).TabIndex = 13;
			((Control)labelProductName).Text = "产品名称";
			((Control)labelVersion).AutoSize = true;
			((Control)labelVersion).Location = new Point(216, 52);
			((Control)labelVersion).Name = "labelVersion";
			((Control)labelVersion).Size = new Size(29, 12);
			((Control)labelVersion).TabIndex = 14;
			((Control)labelVersion).Text = "版本";
			((Control)labelCopyright).AutoSize = true;
			((Control)labelCopyright).Location = new Point(216, 85);
			((Control)labelCopyright).Name = "labelCopyright";
			((Control)labelCopyright).Size = new Size(29, 12);
			((Control)labelCopyright).TabIndex = 15;
			((Control)labelCopyright).Text = "版权";
			((Control)labelCompanyName).AutoSize = true;
			((Control)labelCompanyName).Location = new Point(216, 121);
			((Control)labelCompanyName).Name = "labelCompanyName";
			((Control)labelCompanyName).Size = new Size(53, 12);
			((Control)labelCompanyName).TabIndex = 16;
			((Control)labelCompanyName).Text = "公司信息";
			((Control)button1).Location = new Point(339, 181);
			((Control)button1).Name = "button1";
			((Control)button1).Size = new Size(75, 23);
			((Control)button1).TabIndex = 18;
			((Control)button1).Text = "关闭";
			((ButtonBase)button1).UseVisualStyleBackColor = true;
			((Control)button1).Click += button1_Click;
			logoPictureBox.Image = (Image)componentResourceManager.GetObject("logoPictureBox.Image");
			((Control)logoPictureBox).Location = new Point(10, 59);
			((Control)logoPictureBox).Name = "logoPictureBox";
			((Control)logoPictureBox).Size = new Size(191, 50);
			logoPictureBox.SizeMode = (PictureBoxSizeMode)1;
			logoPictureBox.TabIndex = 12;
			logoPictureBox.TabStop = false;
			((Control)textBoxDescription).Location = new Point(134, 152);
			((Control)textBoxDescription).Name = "textBoxDescription";
			((Control)textBoxDescription).Size = new Size(100, 21);
			((Control)textBoxDescription).TabIndex = 19;
			((Control)textBoxDescription).Visible = false;
			((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
			((Form)this).ClientSize = new Size(426, 216);
			((Control)this).Controls.Add((Control)(object)textBoxDescription);
			((Control)this).Controls.Add((Control)(object)button1);
			((Control)this).Controls.Add((Control)(object)labelCompanyName);
			((Control)this).Controls.Add((Control)(object)labelCopyright);
			((Control)this).Controls.Add((Control)(object)labelVersion);
			((Control)this).Controls.Add((Control)(object)labelProductName);
			((Control)this).Controls.Add((Control)(object)logoPictureBox);
			((Form)this).FormBorderStyle = (FormBorderStyle)3;
			((Form)this).MaximizeBox = false;
			((Form)this).MinimizeBox = false;
			((Control)this).Name = "AboutBox1";
			((Control)this).Padding = new Padding(9, 8, 9, 8);
			((Form)this).ShowIcon = false;
			((Form)this).ShowInTaskbar = false;
			((Form)this).StartPosition = (FormStartPosition)4;
			((Control)this).Text = "AboutBox1";
			((ISupportInitialize)logoPictureBox).EndInit();
			((Control)this).ResumeLayout(false);
			((Control)this).PerformLayout();
		}
	}
	public class ErrorLogger
	{
		private static readonly object thisLock = new object();

		private static string path = AppDomain.CurrentDomain.BaseDirectory + "Errors\\";

		public static void Write(string msg)
		{
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			lock (thisLock)
			{
				using StreamWriter streamWriter = File.AppendText($"{path}{DateTime.Now:yyyyMMdd}.Log");
				streamWriter.Write(DateTime.Now.ToString("HH:mm:ss.f  "));
				streamWriter.WriteLine(msg);
				streamWriter.Close();
			}
		}
	}
	public class FormComm : Form
	{
		private ComboBox[] comboBoxPorts;

		private ComboBox[] comboBoxBaudRates;

		private IContainer components;

		private GroupBox groupBox3;

		private Label label5;

		private ComboBox comboBoxBaudRate3;

		private Label label6;

		private ComboBox comboBoxPort3;

		private GroupBox groupBox2;

		private Label label3;

		private ComboBox comboBoxBaudRate2;

		private Label label4;

		private ComboBox comboBoxPort2;

		private GroupBox groupBox1;

		private Label label2;

		private ComboBox comboBoxBaudRate1;

		private Label label1;

		private ComboBox comboBoxPort1;

		private Button buttonCancel;

		private Button buttonOK;

		public FormComm()
		{
			InitializeComponent();
			comboBoxPorts = (ComboBox[])(object)new ComboBox[3] { comboBoxPort1, comboBoxPort2, comboBoxPort3 };
			comboBoxBaudRates = (ComboBox[])(object)new ComboBox[3] { comboBoxBaudRate1, comboBoxBaudRate2, comboBoxBaudRate3 };
			int[] array = new int[9] { 1200, 2400, 4800, 9600, 14400, 19200, 38400, 57600, 115200 };
			ComboBox[] array2 = comboBoxBaudRates;
			foreach (ComboBox val in array2)
			{
				val.BeginUpdate();
				for (int j = 0; j < array.Length; j++)
				{
					val.Items.Add((object)array[j]);
				}
				val.EndUpdate();
			}
		}

		private void FormComm_Load(object sender, EventArgs e)
		{
			string[] portNames = SerialPort.GetPortNames();
			LocalSettingAccessor.ReadCommports(out var ports, out var baudRates);
			for (int i = 0; i < 3; i++)
			{
				comboBoxPorts[i].Items.Clear();
				ObjectCollection items = comboBoxPorts[i].Items;
				object[] array = portNames;
				items.AddRange(array);
				if (!string.IsNullOrWhiteSpace(ports[i]) && comboBoxPorts[i].Items.Contains((object)ports[i]))
				{
					((ListControl)comboBoxPorts[i]).SelectedIndex = comboBoxPorts[i].Items.IndexOf((object)ports[i]);
				}
				((ListControl)comboBoxBaudRates[i]).SelectedIndex = comboBoxBaudRates[i].Items.IndexOf((object)baudRates[i]);
			}
		}

		private void buttonOK_Click(object sender, EventArgs e)
		{
			string[] array = new string[comboBoxPorts.Length];
			int[] array2 = new int[comboBoxBaudRates.Length];
			for (int i = 0; i < comboBoxPorts.Length; i++)
			{
				if (string.IsNullOrWhiteSpace((string)comboBoxPorts[i].SelectedItem))
				{
					array[i] = string.Empty;
				}
				else
				{
					array[i] = comboBoxPorts[i].SelectedItem.ToString();
				}
				array2[i] = (int)comboBoxBaudRates[i].SelectedItem;
			}
			LocalSettingAccessor.SaveCommports(array, array2);
			((Form)this).DialogResult = (DialogResult)1;
			((Form)this).Close();
		}

		private void buttonCancel_Click(object sender, EventArgs e)
		{
			((Form)this).DialogResult = (DialogResult)2;
			((Form)this).Close();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Expected O, but got Unknown
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected O, but got Unknown
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected O, but got Unknown
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected O, but got Unknown
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0490: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_069b: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0730: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0811: Unknown result type (might be due to invalid IL or missing references)
			//IL_088e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a66: Expected O, but got Unknown
			//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
			groupBox3 = new GroupBox();
			label5 = new Label();
			comboBoxBaudRate3 = new ComboBox();
			label6 = new Label();
			comboBoxPort3 = new ComboBox();
			groupBox2 = new GroupBox();
			label3 = new Label();
			comboBoxBaudRate2 = new ComboBox();
			label4 = new Label();
			comboBoxPort2 = new ComboBox();
			groupBox1 = new GroupBox();
			label2 = new Label();
			comboBoxBaudRate1 = new ComboBox();
			label1 = new Label();
			comboBoxPort1 = new ComboBox();
			buttonCancel = new Button();
			buttonOK = new Button();
			((Control)groupBox3).SuspendLayout();
			((Control)groupBox2).SuspendLayout();
			((Control)groupBox1).SuspendLayout();
			((Control)this).SuspendLayout();
			((Control)groupBox3).Controls.Add((Control)(object)label5);
			((Control)groupBox3).Controls.Add((Control)(object)comboBoxBaudRate3);
			((Control)groupBox3).Controls.Add((Control)(object)label6);
			((Control)groupBox3).Controls.Add((Control)(object)comboBoxPort3);
			((Control)groupBox3).Location = new Point(240, 18);
			((Control)groupBox3).Margin = new Padding(2);
			((Control)groupBox3).Name = "groupBox3";
			((Control)groupBox3).Padding = new Padding(2);
			((Control)groupBox3).Size = new Size(185, 98);
			((Control)groupBox3).TabIndex = 12;
			groupBox3.TabStop = false;
			((Control)groupBox3).Text = "电流源3（Z轴）";
			((Control)label5).AutoSize = true;
			((Control)label5).Location = new Point(16, 65);
			((Control)label5).Margin = new Padding(2, 0, 2, 0);
			((Control)label5).Name = "label5";
			((Control)label5).Size = new Size(63, 14);
			((Control)label5).TabIndex = 8;
			((Control)label5).Text = "波特率：";
			comboBoxBaudRate3.DropDownStyle = (ComboBoxStyle)2;
			((ListControl)comboBoxBaudRate3).FormattingEnabled = true;
			((Control)comboBoxBaudRate3).Location = new Point(93, 61);
			((Control)comboBoxBaudRate3).Margin = new Padding(2);
			((Control)comboBoxBaudRate3).Name = "comboBoxBaudRate3";
			((Control)comboBoxBaudRate3).Size = new Size(74, 22);
			((Control)comboBoxBaudRate3).TabIndex = 7;
			((Control)label6).AutoSize = true;
			((Control)label6).Location = new Point(16, 32);
			((Control)label6).Margin = new Padding(2, 0, 2, 0);
			((Control)label6).Name = "label6";
			((Control)label6).Size = new Size(63, 14);
			((Control)label6).TabIndex = 6;
			((Control)label6).Text = "串口号：";
			comboBoxPort3.DropDownStyle = (ComboBoxStyle)2;
			((ListControl)comboBoxPort3).FormattingEnabled = true;
			((Control)comboBoxPort3).Location = new Point(93, 28);
			((Control)comboBoxPort3).Margin = new Padding(2);
			((Control)comboBoxPort3).Name = "comboBoxPort3";
			((Control)comboBoxPort3).Size = new Size(74, 22);
			((Control)comboBoxPort3).TabIndex = 5;
			((Control)groupBox2).Controls.Add((Control)(object)label3);
			((Control)groupBox2).Controls.Add((Control)(object)comboBoxBaudRate2);
			((Control)groupBox2).Controls.Add((Control)(object)label4);
			((Control)groupBox2).Controls.Add((Control)(object)comboBoxPort2);
			((Control)groupBox2).Location = new Point(11, 138);
			((Control)groupBox2).Margin = new Padding(2);
			((Control)groupBox2).Name = "groupBox2";
			((Control)groupBox2).Padding = new Padding(2);
			((Control)groupBox2).Size = new Size(185, 98);
			((Control)groupBox2).TabIndex = 11;
			groupBox2.TabStop = false;
			((Control)groupBox2).Text = "电流源2（Y轴）";
			((Control)label3).AutoSize = true;
			((Control)label3).Location = new Point(16, 65);
			((Control)label3).Margin = new Padding(2, 0, 2, 0);
			((Control)label3).Name = "label3";
			((Control)label3).Size = new Size(63, 14);
			((Control)label3).TabIndex = 8;
			((Control)label3).Text = "波特率：";
			comboBoxBaudRate2.DropDownStyle = (ComboBoxStyle)2;
			((ListControl)comboBoxBaudRate2).FormattingEnabled = true;
			((Control)comboBoxBaudRate2).Location = new Point(93, 61);
			((Control)comboBoxBaudRate2).Margin = new Padding(2);
			((Control)comboBoxBaudRate2).Name = "comboBoxBaudRate2";
			((Control)comboBoxBaudRate2).Size = new Size(74, 22);
			((Control)comboBoxBaudRate2).TabIndex = 7;
			((Control)label4).AutoSize = true;
			((Control)label4).Location = new Point(16, 32);
			((Control)label4).Margin = new Padding(2, 0, 2, 0);
			((Control)label4).Name = "label4";
			((Control)label4).Size = new Size(63, 14);
			((Control)label4).TabIndex = 6;
			((Control)label4).Text = "串口号：";
			comboBoxPort2.DropDownStyle = (ComboBoxStyle)2;
			((ListControl)comboBoxPort2).FormattingEnabled = true;
			((Control)comboBoxPort2).Location = new Point(93, 28);
			((Control)comboBoxPort2).Margin = new Padding(2);
			((Control)comboBoxPort2).Name = "comboBoxPort2";
			((Control)comboBoxPort2).Size = new Size(74, 22);
			((Control)comboBoxPort2).TabIndex = 5;
			((Control)groupBox1).Controls.Add((Control)(object)label2);
			((Control)groupBox1).Controls.Add((Control)(object)comboBoxBaudRate1);
			((Control)groupBox1).Controls.Add((Control)(object)label1);
			((Control)groupBox1).Controls.Add((Control)(object)comboBoxPort1);
			((Control)groupBox1).Location = new Point(11, 18);
			((Control)groupBox1).Margin = new Padding(2);
			((Control)groupBox1).Name = "groupBox1";
			((Control)groupBox1).Padding = new Padding(2);
			((Control)groupBox1).Size = new Size(185, 98);
			((Control)groupBox1).TabIndex = 10;
			groupBox1.TabStop = false;
			((Control)groupBox1).Text = "电流源1（X轴）";
			((Control)label2).AutoSize = true;
			((Control)label2).Location = new Point(16, 65);
			((Control)label2).Margin = new Padding(2, 0, 2, 0);
			((Control)label2).Name = "label2";
			((Control)label2).Size = new Size(63, 14);
			((Control)label2).TabIndex = 8;
			((Control)label2).Text = "波特率：";
			comboBoxBaudRate1.DropDownStyle = (ComboBoxStyle)2;
			((ListControl)comboBoxBaudRate1).FormattingEnabled = true;
			((Control)comboBoxBaudRate1).Location = new Point(93, 61);
			((Control)comboBoxBaudRate1).Margin = new Padding(2);
			((Control)comboBoxBaudRate1).Name = "comboBoxBaudRate1";
			((Control)comboBoxBaudRate1).Size = new Size(74, 22);
			((Control)comboBoxBaudRate1).TabIndex = 7;
			((Control)label1).AutoSize = true;
			((Control)label1).Location = new Point(16, 32);
			((Control)label1).Margin = new Padding(2, 0, 2, 0);
			((Control)label1).Name = "label1";
			((Control)label1).Size = new Size(63, 14);
			((Control)label1).TabIndex = 6;
			((Control)label1).Text = "串口号：";
			comboBoxPort1.DropDownStyle = (ComboBoxStyle)2;
			((ListControl)comboBoxPort1).FormattingEnabled = true;
			((Control)comboBoxPort1).Location = new Point(93, 28);
			((Control)comboBoxPort1).Margin = new Padding(2);
			((Control)comboBoxPort1).Name = "comboBoxPort1";
			((Control)comboBoxPort1).Size = new Size(74, 22);
			((Control)comboBoxPort1).TabIndex = 5;
			((Control)buttonCancel).Location = new Point(328, 255);
			((Control)buttonCancel).Name = "buttonCancel";
			((Control)buttonCancel).Size = new Size(79, 28);
			((Control)buttonCancel).TabIndex = 19;
			((Control)buttonCancel).Text = "取消";
			((ButtonBase)buttonCancel).UseVisualStyleBackColor = true;
			((Control)buttonCancel).Click += buttonCancel_Click;
			((Control)buttonOK).Location = new Point(234, 255);
			((Control)buttonOK).Name = "buttonOK";
			((Control)buttonOK).Size = new Size(79, 28);
			((Control)buttonOK).TabIndex = 18;
			((Control)buttonOK).Text = "确认";
			((ButtonBase)buttonOK).UseVisualStyleBackColor = true;
			((Control)buttonOK).Click += buttonOK_Click;
			((ContainerControl)this).AutoScaleDimensions = new SizeF(7f, 14f);
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
			((Form)this).ClientSize = new Size(437, 295);
			((Control)this).Controls.Add((Control)(object)buttonCancel);
			((Control)this).Controls.Add((Control)(object)buttonOK);
			((Control)this).Controls.Add((Control)(object)groupBox3);
			((Control)this).Controls.Add((Control)(object)groupBox2);
			((Control)this).Controls.Add((Control)(object)groupBox1);
			((Control)this).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Form)this).FormBorderStyle = (FormBorderStyle)3;
			((Form)this).Margin = new Padding(4, 4, 4, 4);
			((Form)this).MaximizeBox = false;
			((Form)this).MinimizeBox = false;
			((Control)this).Name = "FormComm";
			((Control)this).Text = "通信设置";
			((Form)this).Load += FormComm_Load;
			((Control)groupBox3).ResumeLayout(false);
			((Control)groupBox3).PerformLayout();
			((Control)groupBox2).ResumeLayout(false);
			((Control)groupBox2).PerformLayout();
			((Control)groupBox1).ResumeLayout(false);
			((Control)groupBox1).PerformLayout();
			((Control)this).ResumeLayout(false);
		}
	}
	public class FormMain : Form
	{
		private readonly double POWER_MAX_CURR = 5000.0;

		private SerialPort[] recurrencePorts = (SerialPort[])(object)new SerialPort[3];

		private double coilConstantX;

		private double coilConstantY;

		private double coilConstantZ;

		private bool save_Flag;

		private string savePath;

		private StreamWriter dataWriter;

		private bool saveLedRed;

		private IContainer components;

		private ToolStrip toolStrip1;

		private ToolStripButton toolStripButton1;

		private ToolStripButton toolStripButton2;

		private ToolStripButton toolStripButton3;

		private ToolStripButton toolStripButton4;

		private ToolStripButton toolStripButton5;

		private Panel panel1;

		private Label label8;

		private CToggleButton cToggleButtonOutputX;

		private Label label10;

		private TextBox textBoxRecurMagX;

		private Label label24;

		private Label label29;

		private Label label62;

		private Label label59;

		private TextBox textBoxTotalCurrX;

		private Label label89;

		private Label label57;

		private Label label58;

		private Label label1;

		private Label label3;

		private Label label2;

		private Label label4;

		private Label label5;

		private TextBox textBoxZeroCurrX;

		private Label label6;

		private CToggleButton cToggleButtonLockZeroX;

		private Label label7;

		private Label label9;

		private TextBox textBoxRecurCurrX;

		private Panel panel2;

		private Label label11;

		private Label label12;

		private TextBox textBoxRecurCurrY;

		private Label label13;

		private CToggleButton cToggleButtonLockZeroY;

		private Label label14;

		private Label label15;

		private TextBox textBoxZeroCurrY;

		private Label label19;

		private CToggleButton cToggleButtonOutputY;

		private TextBox textBoxRecurMagY;

		private Label label21;

		private Label label22;

		private Label label23;

		private Label label25;

		private TextBox textBoxTotalCurrY;

		private Label label26;

		private Panel panel3;

		private Label label30;

		private Label label31;

		private TextBox textBoxRecurCurrZ;

		private Label label32;

		private CToggleButton cToggleButtonLockZeroZ;

		private Label label33;

		private Label label34;

		private TextBox textBoxZeroCurrZ;

		private Label label38;

		private CToggleButton cToggleButtonOutputZ;

		private TextBox textBoxRecurMagZ;

		private Label label40;

		private Label label41;

		private Label label42;

		private Label label43;

		private TextBox textBoxTotalCurrZ;

		private Label label44;

		private CRegulator6x1 recurSetMagX;

		private CRegulator4x2 recurSetCurrX;

		private CRegulator4x2 zeroSetCurrX;

		private CRegulator6x1 recurSetMagY;

		private CRegulator4x2 recurSetCurrY;

		private CRegulator4x2 zeroSetCurrY;

		private Label label16;

		private Label label17;

		private Label label18;

		private Label label20;

		private Label label27;

		private Label label28;

		private CRegulator6x1 recurSetMagZ;

		private CRegulator4x2 recurSetCurrZ;

		private CRegulator4x2 zeroSetCurrZ;

		private Label label35;

		private Label label36;

		private Label label37;

		private Label label39;

		private Label label45;

		private Label label46;

		private Timer timer1;

		private Timer timer2;

		private ToolStripButton toolStripButton6;

		public FormMain()
		{
			InitializeComponent();
		}

		private void FormMain_Load(object sender, EventArgs e)
		{
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			((Control)this).Text = ((Control)this).Text + $"V{version.Major}.{version.Minor}.{version.Build}";
			LocalSettingAccessor.ReadZeroOffset(out var zeroOffsetX, out var zeroOffsetY, out var zeroOffsetZ);
			zeroSetCurrX.Value = zeroOffsetX;
			zeroSetCurrY.Value = zeroOffsetY;
			zeroSetCurrZ.Value = zeroOffsetZ;
			LocalSettingAccessor.ReadCoilConstant(out var num, out var num2, out var num3);
			coilConstantX = num;
			coilConstantY = num2;
			coilConstantZ = num3;
		}

		private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (!((ToolStripItem)toolStripButton1).Text.Equals("连接设备"))
			{
				MessageBox.Show("退出程序前，请先断开设备连接！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				((CancelEventArgs)(object)e).Cancel = true;
			}
		}

		private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
		{
			LocalSettingAccessor.SaveZeroOffset(zeroSetCurrX.Value, zeroSetCurrY.Value, zeroSetCurrZ.Value);
		}

		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Invalid comparison between Unknown and I4
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected O, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Expected O, but got Unknown
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Expected O, but got Unknown
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected O, but got Unknown
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Expected O, but got Unknown
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Expected O, but got Unknown
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Expected O, but got Unknown
			if (((ToolStripItem)toolStripButton1).Text.Equals("连接设备"))
			{
				if (checkHardware())
				{
					SerialPort[] array = recurrencePorts;
					foreach (SerialPort obj in array)
					{
						obj.Write("SYST:REM\n");
						obj.Write("VOLT 75\n");
						obj.Write("CURR 0\n");
						obj.Write("OUTP 0\n");
					}
					recurrencePorts[0].DataReceived -= new SerialDataReceivedEventHandler(RecurrenceX_DataReceived);
					recurrencePorts[0].DataReceived += new SerialDataReceivedEventHandler(RecurrenceX_DataReceived);
					recurrencePorts[1].DataReceived -= new SerialDataReceivedEventHandler(RecurrenceY_DataReceived);
					recurrencePorts[1].DataReceived += new SerialDataReceivedEventHandler(RecurrenceY_DataReceived);
					recurrencePorts[2].DataReceived -= new SerialDataReceivedEventHandler(RecurrenceZ_DataReceived);
					recurrencePorts[2].DataReceived += new SerialDataReceivedEventHandler(RecurrenceZ_DataReceived);
					((ToolStripItem)toolStripButton1).Image = (Image)(object)Resources.连接;
					((ToolStripItem)toolStripButton1).Text = "断开连接";
					((Control)cToggleButtonLockZeroX).Enabled = false;
					((Control)cToggleButtonLockZeroY).Enabled = false;
					((Control)cToggleButtonLockZeroZ).Enabled = false;
					((Control)cToggleButtonOutputX).Enabled = true;
					((Control)cToggleButtonOutputY).Enabled = true;
					((Control)cToggleButtonOutputZ).Enabled = true;
					timer1.Interval = 300;
					timer1.Start();
				}
			}
			else if ((!((CheckBox)cToggleButtonOutputX).Checked && !((CheckBox)cToggleButtonOutputY).Checked && !((CheckBox)cToggleButtonOutputZ).Checked) || (int)MessageBox.Show("断开连接将关闭电源输出，是否继续？", "警告", (MessageBoxButtons)4, (MessageBoxIcon)48) != 7)
			{
				((CheckBox)cToggleButtonLockZeroX).Checked = false;
				((CheckBox)cToggleButtonLockZeroY).Checked = false;
				((CheckBox)cToggleButtonLockZeroZ).Checked = false;
				((CheckBox)cToggleButtonOutputX).Checked = false;
				((CheckBox)cToggleButtonOutputY).Checked = false;
				((CheckBox)cToggleButtonOutputZ).Checked = false;
				timer1.Stop();
				SerialPort[] array = recurrencePorts;
				foreach (SerialPort obj2 in array)
				{
					obj2.Write("SYST:LOC\n");
					Thread.Sleep(20);
					obj2.Close();
				}
				recurrencePorts[0].DataReceived -= new SerialDataReceivedEventHandler(RecurrenceX_DataReceived);
				recurrencePorts[1].DataReceived -= new SerialDataReceivedEventHandler(RecurrenceY_DataReceived);
				recurrencePorts[2].DataReceived -= new SerialDataReceivedEventHandler(RecurrenceZ_DataReceived);
				((ToolStripItem)toolStripButton1).Image = (Image)(object)Resources.断开连接;
				((ToolStripItem)toolStripButton1).Text = "连接设备";
				((Control)cToggleButtonOutputX).Enabled = false;
				((Control)cToggleButtonOutputY).Enabled = false;
				((Control)cToggleButtonOutputZ).Enabled = false;
			}
		}

		private void toolStripButton2_Click(object sender, EventArgs e)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((Form)new FormComm()).ShowDialog((IWin32Window)(object)this);
		}

		private void toolStripButton3_Click(object sender, EventArgs e)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if ((int)((Form)new FormParamSet()).ShowDialog((IWin32Window)(object)this) == 1)
			{
				LocalSettingAccessor.ReadCoilConstant(out var num, out var num2, out var num3);
				coilConstantX = num;
				coilConstantY = num2;
				coilConstantZ = num3;
			}
		}

		private void toolStripButton4_Click(object sender, EventArgs e)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Invalid comparison between Unknown and I4
			if (((ToolStripItem)toolStripButton4).Text.Equals("数据保存"))
			{
				FormSaveDirSet formSaveDirSet = new FormSaveDirSet();
				if ((int)((Form)formSaveDirSet).ShowDialog((IWin32Window)(object)this) == 1)
				{
					((ToolStripItem)toolStripButton4).Text = "保存中...";
					((ToolStripItem)toolStripButton4).Image = (Image)(object)Resources.红灯;
					saveLedRed = true;
					timer2.Start();
					savePath = formSaveDirSet.SavePath;
					timer1.Interval = (int)(formSaveDirSet.SamplingInterval * 1000.0);
					save_Flag = true;
					dataWriter = File.AppendText(savePath);
				}
			}
			else
			{
				((ToolStripItem)toolStripButton4).Text = "数据保存";
				((ToolStripItem)toolStripButton4).Image = (Image)(object)Resources.保存;
				saveLedRed = false;
				timer1.Interval = 500;
				timer2.Stop();
				save_Flag = false;
				dataWriter.Close();
			}
		}

		private void toolStripButton5_Click(object sender, EventArgs e)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((Form)new AboutBox1()).ShowDialog((IWin32Window)(object)this);
		}

		private void toolStripButton6_Click(object sender, EventArgs e)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			string text = "磁场控制系统软件使用说明.pdf";
			if (!File.Exists(text))
			{
				MessageBox.Show((IWin32Window)(object)this, "找不到帮助文档！", "错误");
			}
			else
			{
				Process.Start(text);
			}
		}

		private void cToggleButtonOutputX_CheckedChanged(object sender, EventArgs e)
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			if (((CheckBox)cToggleButtonOutputX).Checked)
			{
				double num = ((!((CheckBox)cToggleButtonLockZeroX).Checked) ? zeroSetCurrX.Value : (zeroSetCurrX.Value + recurSetCurrX.Value));
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("设置电流超出了电源输出范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				}
				SetPowerCurr(recurrencePorts[0], num);
				recurrencePorts[0].Write("OUTP 1\n");
				((Control)cToggleButtonLockZeroX).Enabled = true;
			}
			else
			{
				SetPowerCurr(recurrencePorts[0], 0.0);
				recurrencePorts[0].Write("OUTP 0\n");
				((Control)cToggleButtonLockZeroX).Enabled = false;
			}
		}

		private void cToggleButtonOutputY_CheckedChanged(object sender, EventArgs e)
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			if (((CheckBox)cToggleButtonOutputY).Checked)
			{
				double num = ((!((CheckBox)cToggleButtonLockZeroY).Checked) ? zeroSetCurrY.Value : (zeroSetCurrY.Value + recurSetCurrY.Value));
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("设置电流超出了电源输出范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				}
				SetPowerCurr(recurrencePorts[1], num);
				recurrencePorts[1].Write("OUTP 1\n");
				((Control)cToggleButtonLockZeroY).Enabled = true;
			}
			else
			{
				recurrencePorts[1].Write("OUTP 0\n");
				((Control)cToggleButtonLockZeroY).Enabled = false;
			}
		}

		private void cToggleButtonOutputZ_CheckedChanged(object sender, EventArgs e)
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			if (((CheckBox)cToggleButtonOutputZ).Checked)
			{
				double num = ((!((CheckBox)cToggleButtonLockZeroZ).Checked) ? zeroSetCurrZ.Value : (zeroSetCurrZ.Value + recurSetCurrZ.Value));
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("设置电流超出了电源输出范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				}
				SetPowerCurr(recurrencePorts[2], num);
				recurrencePorts[2].Write("OUTP 1\n");
				((Control)cToggleButtonLockZeroZ).Enabled = true;
			}
			else
			{
				recurrencePorts[2].Write("OUTP 0\n");
				((Control)cToggleButtonLockZeroZ).Enabled = false;
			}
		}

		private void cToggleButtonLockZeroX_CheckedChanged(object sender, EventArgs e)
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (((CheckBox)cToggleButtonLockZeroX).Checked)
			{
				double num = zeroSetCurrX.Value + recurSetCurrX.Value;
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("设置电流超出了电源输出范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				}
				SetPowerCurr(recurrencePorts[0], num);
				((Control)zeroSetCurrX).Enabled = false;
			}
			else
			{
				double value = zeroSetCurrX.Value;
				SetPowerCurr(recurrencePorts[0], value);
				((Control)zeroSetCurrX).Enabled = true;
			}
		}

		private void cToggleButtonLockZeroY_CheckedChanged(object sender, EventArgs e)
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (((CheckBox)cToggleButtonLockZeroY).Checked)
			{
				double num = zeroSetCurrY.Value + recurSetCurrY.Value;
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("设置电流超出了电源输出范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				}
				SetPowerCurr(recurrencePorts[1], num);
				((Control)zeroSetCurrY).Enabled = false;
			}
			else
			{
				double value = zeroSetCurrY.Value;
				SetPowerCurr(recurrencePorts[1], value);
				((Control)zeroSetCurrY).Enabled = true;
			}
		}

		private void cToggleButtonLockZeroZ_CheckedChanged(object sender, EventArgs e)
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (((CheckBox)cToggleButtonLockZeroZ).Checked)
			{
				double num = zeroSetCurrZ.Value + recurSetCurrZ.Value;
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("设置电流超出了电源输出范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				}
				SetPowerCurr(recurrencePorts[2], num);
				((Control)zeroSetCurrZ).Enabled = false;
			}
			else
			{
				double value = zeroSetCurrZ.Value;
				SetPowerCurr(recurrencePorts[2], value);
				((Control)zeroSetCurrZ).Enabled = true;
			}
		}

		private void RecurrenceX_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			((Control)this).BeginInvoke((Delegate)(MethodInvoker)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SerialPort val = (SerialPort)sender;
				if (val == null || !val.IsOpen || val.BytesToRead <= 0)
				{
					return;
				}
				try
				{
					string text = val.ReadLine();
					if (!string.IsNullOrWhiteSpace(text))
					{
						if (double.TryParse(text, out var result))
						{
							((Control)textBoxTotalCurrX).Text = (result * 1000.0).ToString("f2");
							if (((CheckBox)cToggleButtonLockZeroX).Checked)
							{
								if (((CheckBox)cToggleButtonOutputX).Checked)
								{
									double num = result * 1000.0 - double.Parse(((Control)textBoxZeroCurrX).Text);
									double num2 = num * coilConstantX;
									((Control)textBoxRecurCurrX).Text = num.ToString("f2");
									((Control)textBoxRecurMagX).Text = num2.ToString("f2");
								}
								else
								{
									((Control)textBoxRecurCurrX).Text = string.Empty;
									((Control)textBoxRecurMagX).Text = string.Empty;
								}
							}
							else
							{
								((Control)textBoxZeroCurrX).Text = (result * 1000.0).ToString("f2");
								((Control)textBoxRecurCurrX).Text = string.Empty;
								((Control)textBoxRecurMagX).Text = string.Empty;
							}
						}
						else
						{
							((Control)textBoxTotalCurrX).Text = string.Empty;
							if (((CheckBox)cToggleButtonLockZeroX).Checked)
							{
								((Control)textBoxRecurCurrX).Text = string.Empty;
								((Control)textBoxRecurMagX).Text = string.Empty;
							}
							else
							{
								((Control)textBoxZeroCurrX).Text = string.Empty;
								((Control)textBoxRecurCurrX).Text = string.Empty;
								((Control)textBoxRecurMagX).Text = string.Empty;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ErrorLogger.Write(ex.Message);
				}
			});
		}

		private void RecurrenceY_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			((Control)this).BeginInvoke((Delegate)(MethodInvoker)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SerialPort val = (SerialPort)sender;
				if (val == null || !val.IsOpen || val.BytesToRead <= 0)
				{
					return;
				}
				try
				{
					string text = val.ReadLine();
					if (!string.IsNullOrWhiteSpace(text))
					{
						if (double.TryParse(text, out var result))
						{
							((Control)textBoxTotalCurrY).Text = (result * 1000.0).ToString("f2");
							if (((CheckBox)cToggleButtonLockZeroY).Checked)
							{
								if (((CheckBox)cToggleButtonOutputY).Checked)
								{
									double num = result * 1000.0 - double.Parse(((Control)textBoxZeroCurrY).Text);
									double num2 = num * coilConstantY;
									((Control)textBoxRecurCurrY).Text = num.ToString("f2");
									((Control)textBoxRecurMagY).Text = num2.ToString("f2");
								}
								else
								{
									((Control)textBoxRecurCurrY).Text = string.Empty;
									((Control)textBoxRecurMagY).Text = string.Empty;
								}
							}
							else
							{
								((Control)textBoxZeroCurrY).Text = (result * 1000.0).ToString("f2");
								((Control)textBoxRecurCurrY).Text = string.Empty;
								((Control)textBoxRecurMagY).Text = string.Empty;
							}
						}
						else
						{
							((Control)textBoxTotalCurrY).Text = string.Empty;
							if (((CheckBox)cToggleButtonLockZeroY).Checked)
							{
								((Control)textBoxRecurCurrY).Text = string.Empty;
								((Control)textBoxRecurMagY).Text = string.Empty;
							}
							else
							{
								((Control)textBoxZeroCurrY).Text = string.Empty;
								((Control)textBoxRecurCurrY).Text = string.Empty;
								((Control)textBoxRecurMagY).Text = string.Empty;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ErrorLogger.Write(ex.Message);
				}
			});
		}

		private void RecurrenceZ_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			((Control)this).BeginInvoke((Delegate)(MethodInvoker)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SerialPort val = (SerialPort)sender;
				if (val == null || !val.IsOpen || val.BytesToRead <= 0)
				{
					return;
				}
				try
				{
					string text = val.ReadLine();
					if (!string.IsNullOrWhiteSpace(text))
					{
						if (double.TryParse(text, out var result))
						{
							((Control)textBoxTotalCurrZ).Text = (result * 1000.0).ToString("f2");
							if (((CheckBox)cToggleButtonLockZeroZ).Checked)
							{
								if (((CheckBox)cToggleButtonOutputZ).Checked)
								{
									double num = result * 1000.0 - double.Parse(((Control)textBoxZeroCurrZ).Text);
									double num2 = num * coilConstantZ;
									((Control)textBoxRecurCurrZ).Text = num.ToString("f2");
									((Control)textBoxRecurMagZ).Text = num2.ToString("f2");
								}
								else
								{
									((Control)textBoxRecurCurrZ).Text = string.Empty;
									((Control)textBoxRecurMagZ).Text = string.Empty;
								}
							}
							else
							{
								((Control)textBoxZeroCurrZ).Text = (result * 1000.0).ToString("f2");
								((Control)textBoxRecurCurrZ).Text = string.Empty;
								((Control)textBoxRecurMagZ).Text = string.Empty;
							}
						}
						else
						{
							((Control)textBoxTotalCurrZ).Text = string.Empty;
							if (((CheckBox)cToggleButtonLockZeroZ).Checked)
							{
								((Control)textBoxRecurCurrZ).Text = string.Empty;
								((Control)textBoxRecurMagZ).Text = string.Empty;
							}
							else
							{
								((Control)textBoxZeroCurrZ).Text = string.Empty;
								((Control)textBoxRecurCurrZ).Text = string.Empty;
								((Control)textBoxRecurMagZ).Text = string.Empty;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ErrorLogger.Write(ex.Message);
				}
			});
		}

		private bool checkHardware()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			LocalSettingAccessor.ReadCommports(out var ports, out var baudRates);
			for (int i = 0; i < 3; i++)
			{
				try
				{
					recurrencePorts[i] = new SerialPort();
					recurrencePorts[i].PortName = ports[i];
					recurrencePorts[i].BaudRate = baudRates[i];
					recurrencePorts[i].Parity = (Parity)0;
					recurrencePorts[i].StopBits = (StopBits)1;
					recurrencePorts[i].DataBits = 8;
					recurrencePorts[i].Handshake = (Handshake)0;
					recurrencePorts[i].DtrEnable = true;
					recurrencePorts[i].ReadTimeout = 100;
					recurrencePorts[i].Open();
				}
				catch (Exception ex)
				{
					MessageBox.Show($"{recurrencePorts[i].PortName}打开失败！\n" + ex.Message, "异常", (MessageBoxButtons)0, (MessageBoxIcon)16);
					while (i > 0)
					{
						recurrencePorts[--i].Close();
					}
					return false;
				}
			}
			Thread.Sleep(100);
			SerialPort[] array = recurrencePorts;
			foreach (SerialPort obj in array)
			{
				obj.DiscardInBuffer();
				obj.Write("*IDN?\n");
			}
			Thread.Sleep(100);
			for (int k = 0; k < 3; k++)
			{
				string text = recurrencePorts[k].ReadExisting();
				if (string.IsNullOrEmpty(text) || text.Split(new char[1] { ',' }).Length < 2)
				{
					MessageBox.Show($"{recurrencePorts[k].PortName}未收到响应！");
					array = recurrencePorts;
					for (int j = 0; j < array.Length; j++)
					{
						array[j].Close();
					}
					return false;
				}
			}
			return true;
		}

		private void SetPowerCurr(SerialPort sp, double totalCurr)
		{
			string text = $"CURR {Math.Abs(totalCurr) / 1000.0:f5}\n";
			sp.Write(text);
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			SerialPort[] array = recurrencePorts;
			foreach (SerialPort val in array)
			{
				if (val.IsOpen)
				{
					val.Write("MEAS:CURR?\n");
				}
			}
		}

		private void timer2_Tick(object sender, EventArgs e)
		{
			if (saveLedRed)
			{
				((ToolStripItem)toolStripButton4).Image = (Image)(object)Resources.透明灯;
				saveLedRed = false;
				if (save_Flag)
				{
					double num = double.Parse(((Control)textBoxZeroCurrX).Text);
					double num2 = double.Parse(((Control)textBoxRecurCurrX).Text);
					double num3 = double.Parse(((Control)textBoxRecurMagX).Text);
					double num4 = double.Parse(((Control)textBoxZeroCurrY).Text);
					double num5 = double.Parse(((Control)textBoxRecurCurrY).Text);
					double num6 = double.Parse(((Control)textBoxRecurMagY).Text);
					double num7 = double.Parse(((Control)textBoxZeroCurrZ).Text);
					double num8 = double.Parse(((Control)textBoxRecurCurrZ).Text);
					double num9 = double.Parse(((Control)textBoxRecurMagZ).Text);
					string value = $"{DateTime.Now:yyyyMMddHHmmss},{num:f2},{num2:f2},{num3:f2},{num4:f2},{num5:f2},{num6:f2},{num7:f2},{num8:f2},{num9:f2}";
					dataWriter.WriteLine(value);
					dataWriter.Flush();
				}
			}
			else
			{
				((ToolStripItem)toolStripButton4).Image = (Image)(object)Resources.红灯;
				saveLedRed = true;
			}
		}

		private void zeroSetCurrX_ValueChanged(object sender, double e)
		{
			if (((CheckBox)cToggleButtonOutputX).Checked)
			{
				double value = zeroSetCurrX.Value;
				SetPowerCurr(recurrencePorts[0], value);
			}
		}

		private void recurSetCurrX_ValueChanged(object sender, double e)
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			double num = zeroSetCurrX.Value + recurSetCurrX.Value;
			if (((CheckBox)cToggleButtonOutputX).Checked && ((CheckBox)cToggleButtonLockZeroX).Checked)
			{
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("总电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
					double num2 = POWER_MAX_CURR - zeroSetCurrX.Value;
					recurSetCurrX.Value = num2;
					recurSetMagX.Value = num2 * coilConstantX;
					SetPowerCurr(recurrencePorts[0], POWER_MAX_CURR);
				}
				else
				{
					recurSetMagX.Value = recurSetCurrX.Value * coilConstantX;
					SetPowerCurr(recurrencePorts[0], num);
				}
			}
			else
			{
				recurSetMagX.Value = recurSetCurrX.Value * coilConstantX;
			}
		}

		private void magSetValueX_ValueChanged(object sender, double e)
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			double num = recurSetMagX.Value / coilConstantX;
			if (((CheckBox)cToggleButtonOutputX).Checked && ((CheckBox)cToggleButtonLockZeroX).Checked)
			{
				double num2 = zeroSetCurrX.Value + num;
				if (num2 - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("总电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
					num = POWER_MAX_CURR - zeroSetCurrX.Value;
					recurSetCurrX.Value = num;
					recurSetMagX.Value = num * coilConstantX;
					SetPowerCurr(recurrencePorts[0], POWER_MAX_CURR);
				}
				else
				{
					recurSetCurrX.Value = num;
					SetPowerCurr(recurrencePorts[0], num2);
				}
			}
			else if (num - POWER_MAX_CURR > 0.001)
			{
				MessageBox.Show("复现电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				recurSetCurrX.Value = POWER_MAX_CURR;
				recurSetMagX.Value = POWER_MAX_CURR * coilConstantX;
			}
			else
			{
				recurSetCurrX.Value = num;
			}
		}

		private void zeroSetCurrY_ValueChanged(object sender, double e)
		{
			if (((CheckBox)cToggleButtonOutputY).Checked)
			{
				double value = zeroSetCurrY.Value;
				SetPowerCurr(recurrencePorts[1], value);
			}
		}

		private void recurSetCurrY_ValueChanged(object sender, double e)
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			double num = zeroSetCurrY.Value + recurSetCurrY.Value;
			if (((CheckBox)cToggleButtonOutputY).Checked && ((CheckBox)cToggleButtonLockZeroY).Checked)
			{
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("总电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
					double num2 = POWER_MAX_CURR - zeroSetCurrY.Value;
					recurSetCurrY.Value = num2;
					recurSetMagY.Value = num2 * coilConstantY;
					SetPowerCurr(recurrencePorts[1], POWER_MAX_CURR);
				}
				else
				{
					recurSetMagY.Value = recurSetCurrY.Value * coilConstantY;
					SetPowerCurr(recurrencePorts[1], num);
				}
			}
			else
			{
				recurSetMagY.Value = recurSetCurrY.Value * coilConstantY;
			}
		}

		private void magSetValueY_ValueChanged(object sender, double e)
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			double num = recurSetMagY.Value / coilConstantY;
			if (((CheckBox)cToggleButtonOutputY).Checked && ((CheckBox)cToggleButtonLockZeroY).Checked)
			{
				double num2 = zeroSetCurrY.Value + num;
				if (num2 - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("总电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
					num = POWER_MAX_CURR - zeroSetCurrY.Value;
					recurSetCurrY.Value = num;
					recurSetMagY.Value = num * coilConstantY;
					SetPowerCurr(recurrencePorts[1], POWER_MAX_CURR);
				}
				else
				{
					recurSetCurrY.Value = num;
					SetPowerCurr(recurrencePorts[1], num2);
				}
			}
			else if (num - POWER_MAX_CURR > 0.001)
			{
				MessageBox.Show("复现电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				recurSetCurrY.Value = POWER_MAX_CURR;
				recurSetMagY.Value = POWER_MAX_CURR * coilConstantY;
			}
			else
			{
				recurSetCurrY.Value = num;
			}
		}

		private void zeroSetCurrZ_ValueChanged(object sender, double e)
		{
			if (((CheckBox)cToggleButtonOutputZ).Checked)
			{
				double value = zeroSetCurrZ.Value;
				SetPowerCurr(recurrencePorts[2], value);
			}
		}

		private void recurSetCurrZ_ValueChanged(object sender, double e)
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			double num = zeroSetCurrZ.Value + recurSetCurrZ.Value;
			if (((CheckBox)cToggleButtonOutputZ).Checked && ((CheckBox)cToggleButtonLockZeroZ).Checked)
			{
				if (num - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("总电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
					double num2 = POWER_MAX_CURR - zeroSetCurrZ.Value;
					recurSetCurrZ.Value = num2;
					recurSetMagZ.Value = num2 * coilConstantZ;
					SetPowerCurr(recurrencePorts[2], POWER_MAX_CURR);
				}
				else
				{
					recurSetMagZ.Value = recurSetCurrZ.Value * coilConstantZ;
					SetPowerCurr(recurrencePorts[2], num);
				}
			}
			else
			{
				recurSetMagZ.Value = recurSetCurrZ.Value * coilConstantZ;
			}
		}

		private void magSetValueZ_ValueChanged(object sender, double e)
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			double num = recurSetMagZ.Value / coilConstantZ;
			if (((CheckBox)cToggleButtonOutputZ).Checked && ((CheckBox)cToggleButtonLockZeroZ).Checked)
			{
				double num2 = zeroSetCurrZ.Value + num;
				if (num2 - POWER_MAX_CURR > 0.001)
				{
					MessageBox.Show("总电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
					num = POWER_MAX_CURR - zeroSetCurrZ.Value;
					recurSetCurrZ.Value = num;
					recurSetMagZ.Value = num * coilConstantZ;
					SetPowerCurr(recurrencePorts[2], POWER_MAX_CURR);
				}
				else
				{
					recurSetCurrZ.Value = num;
					SetPowerCurr(recurrencePorts[2], num2);
				}
			}
			else if (num - POWER_MAX_CURR > 0.001)
			{
				MessageBox.Show("复现电流超范围！", "提示", (MessageBoxButtons)0, (MessageBoxIcon)64);
				recurSetCurrZ.Value = POWER_MAX_CURR;
				recurSetMagZ.Value = POWER_MAX_CURR * coilConstantZ;
			}
			else
			{
				recurSetCurrZ.Value = num;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected O, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected O, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected O, but got Unknown
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Expected O, but got Unknown
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Expected O, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected O, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected O, but got Unknown
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Expected O, but got Unknown
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Expected O, but got Unknown
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Expected O, but got Unknown
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Expected O, but got Unknown
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Expected O, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Expected O, but got Unknown
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected O, but got Unknown
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Expected O, but got Unknown
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Expected O, but got Unknown
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Expected O, but got Unknown
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Expected O, but got Unknown
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Expected O, but got Unknown
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected O, but got Unknown
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Expected O, but got Unknown
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Expected O, but got Unknown
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Expected O, but got Unknown
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Expected O, but got Unknown
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Expected O, but got Unknown
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Expected O, but got Unknown
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Expected O, but got Unknown
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Expected O, but got Unknown
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Expected O, but got Unknown
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Expected O, but got Unknown
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected O, but got Unknown
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Expected O, but got Unknown
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Expected O, but got Unknown
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Expected O, but got Unknown
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Expected O, but got Unknown
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Expected O, but got Unknown
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Expected O, but got Unknown
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Expected O, but got Unknown
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Expected O, but got Unknown
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Expected O, but got Unknown
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Expected O, but got Unknown
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Expected O, but got Unknown
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Expected O, but got Unknown
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Expected O, but got Unknown
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Expected O, but got Unknown
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Expected O, but got Unknown
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Expected O, but got Unknown
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Expected O, but got Unknown
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Expected O, but got Unknown
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Expected O, but got Unknown
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Expected O, but got Unknown
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Expected O, but got Unknown
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Expected O, but got Unknown
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Expected O, but got Unknown
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Expected O, but got Unknown
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Expected O, but got Unknown
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Expected O, but got Unknown
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Expected O, but got Unknown
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Expected O, but got Unknown
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Expected O, but got Unknown
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Expected O, but got Unknown
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ac: Expected O, but got Unknown
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Expected O, but got Unknown
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Expected O, but got Unknown
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Expected O, but got Unknown
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Expected O, but got Unknown
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e3: Expected O, but got Unknown
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f4: Expected O, but got Unknown
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Expected O, but got Unknown
			//IL_0503: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Expected O, but got Unknown
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0528: Expected O, but got Unknown
			//IL_059a: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a4: Expected O, but got Unknown
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bf: Expected O, but got Unknown
			//IL_0631: Unknown result type (might be due to invalid IL or missing references)
			//IL_063b: Expected O, but got Unknown
			//IL_064c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0656: Expected O, but got Unknown
			//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d2: Expected O, but got Unknown
			//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ed: Expected O, but got Unknown
			//IL_0759: Unknown result type (might be due to invalid IL or missing references)
			//IL_0763: Expected O, but got Unknown
			//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d9: Expected O, but got Unknown
			//IL_0b25: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b2f: Expected O, but got Unknown
			//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c2c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c36: Expected O, but got Unknown
			//IL_0c54: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d3d: Expected O, but got Unknown
			//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f4d: Expected O, but got Unknown
			//IL_1315: Unknown result type (might be due to invalid IL or missing references)
			//IL_131f: Expected O, but got Unknown
			//IL_1545: Unknown result type (might be due to invalid IL or missing references)
			//IL_154f: Expected O, but got Unknown
			//IL_1758: Unknown result type (might be due to invalid IL or missing references)
			//IL_1762: Expected O, but got Unknown
			//IL_1b86: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b90: Expected O, but got Unknown
			//IL_1bae: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c97: Expected O, but got Unknown
			//IL_1cb5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d94: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d9e: Expected O, but got Unknown
			//IL_1dbc: Unknown result type (might be due to invalid IL or missing references)
			//IL_220b: Unknown result type (might be due to invalid IL or missing references)
			//IL_2215: Expected O, but got Unknown
			//IL_24a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_24b2: Expected O, but got Unknown
			//IL_2671: Unknown result type (might be due to invalid IL or missing references)
			//IL_267b: Expected O, but got Unknown
			//IL_2884: Unknown result type (might be due to invalid IL or missing references)
			//IL_288e: Expected O, but got Unknown
			//IL_2be7: Unknown result type (might be due to invalid IL or missing references)
			//IL_2bf1: Expected O, but got Unknown
			//IL_2c0f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2d58: Unknown result type (might be due to invalid IL or missing references)
			//IL_2d62: Expected O, but got Unknown
			//IL_2d80: Unknown result type (might be due to invalid IL or missing references)
			//IL_2e5f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2e69: Expected O, but got Unknown
			//IL_2e87: Unknown result type (might be due to invalid IL or missing references)
			//IL_30d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_30dd: Expected O, but got Unknown
			//IL_3509: Unknown result type (might be due to invalid IL or missing references)
			//IL_3513: Expected O, but got Unknown
			//IL_36d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_36dc: Expected O, but got Unknown
			//IL_38e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_38ef: Expected O, but got Unknown
			//IL_3a19: Unknown result type (might be due to invalid IL or missing references)
			//IL_3a23: Expected O, but got Unknown
			//IL_3a36: Unknown result type (might be due to invalid IL or missing references)
			//IL_3a40: Expected O, but got Unknown
			//IL_3a42: Unknown result type (might be due to invalid IL or missing references)
			//IL_3a71: Unknown result type (might be due to invalid IL or missing references)
			//IL_3a7b: Expected O, but got Unknown
			//IL_3a83: Unknown result type (might be due to invalid IL or missing references)
			//IL_3a8d: Expected O, but got Unknown
			components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FormMain));
			toolStrip1 = new ToolStrip();
			toolStripButton1 = new ToolStripButton();
			toolStripButton2 = new ToolStripButton();
			toolStripButton3 = new ToolStripButton();
			toolStripButton4 = new ToolStripButton();
			toolStripButton5 = new ToolStripButton();
			toolStripButton6 = new ToolStripButton();
			panel1 = new Panel();
			recurSetMagX = new CRegulator6x1();
			recurSetCurrX = new CRegulator4x2();
			zeroSetCurrX = new CRegulator4x2();
			label7 = new Label();
			label9 = new Label();
			textBoxRecurCurrX = new TextBox();
			label6 = new Label();
			cToggleButtonLockZeroX = new CToggleButton();
			label4 = new Label();
			label5 = new Label();
			textBoxZeroCurrX = new TextBox();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			label8 = new Label();
			cToggleButtonOutputX = new CToggleButton();
			label10 = new Label();
			textBoxRecurMagX = new TextBox();
			label24 = new Label();
			label29 = new Label();
			label62 = new Label();
			label59 = new Label();
			textBoxTotalCurrX = new TextBox();
			label89 = new Label();
			label57 = new Label();
			label58 = new Label();
			panel2 = new Panel();
			recurSetMagY = new CRegulator6x1();
			recurSetCurrY = new CRegulator4x2();
			zeroSetCurrY = new CRegulator4x2();
			label16 = new Label();
			label17 = new Label();
			label18 = new Label();
			label20 = new Label();
			label27 = new Label();
			label28 = new Label();
			label11 = new Label();
			label12 = new Label();
			textBoxRecurCurrY = new TextBox();
			label13 = new Label();
			cToggleButtonLockZeroY = new CToggleButton();
			label14 = new Label();
			label15 = new Label();
			textBoxZeroCurrY = new TextBox();
			label19 = new Label();
			cToggleButtonOutputY = new CToggleButton();
			textBoxRecurMagY = new TextBox();
			label21 = new Label();
			label22 = new Label();
			label23 = new Label();
			label25 = new Label();
			textBoxTotalCurrY = new TextBox();
			label26 = new Label();
			panel3 = new Panel();
			recurSetMagZ = new CRegulator6x1();
			label30 = new Label();
			recurSetCurrZ = new CRegulator4x2();
			zeroSetCurrZ = new CRegulator4x2();
			label31 = new Label();
			label35 = new Label();
			textBoxRecurCurrZ = new TextBox();
			label36 = new Label();
			label32 = new Label();
			label37 = new Label();
			cToggleButtonLockZeroZ = new CToggleButton();
			label39 = new Label();
			label33 = new Label();
			label45 = new Label();
			label34 = new Label();
			label46 = new Label();
			textBoxZeroCurrZ = new TextBox();
			label38 = new Label();
			cToggleButtonOutputZ = new CToggleButton();
			textBoxRecurMagZ = new TextBox();
			label40 = new Label();
			label41 = new Label();
			label42 = new Label();
			label43 = new Label();
			textBoxTotalCurrZ = new TextBox();
			label44 = new Label();
			timer1 = new Timer(components);
			timer2 = new Timer(components);
			((Control)toolStrip1).SuspendLayout();
			((Control)panel1).SuspendLayout();
			((Control)panel2).SuspendLayout();
			((Control)panel3).SuspendLayout();
			((Control)this).SuspendLayout();
			toolStrip1.ImageScalingSize = new Size(24, 24);
			toolStrip1.Items.AddRange((ToolStripItem[])(object)new ToolStripItem[6]
			{
				(ToolStripItem)toolStripButton1,
				(ToolStripItem)toolStripButton2,
				(ToolStripItem)toolStripButton3,
				(ToolStripItem)toolStripButton4,
				(ToolStripItem)toolStripButton5,
				(ToolStripItem)toolStripButton6
			});
			((Control)toolStrip1).Location = new Point(0, 0);
			((Control)toolStrip1).Name = "toolStrip1";
			((Control)toolStrip1).Size = new Size(1085, 31);
			((Control)toolStrip1).TabIndex = 1;
			((Control)toolStrip1).Text = "toolStrip1";
			((ToolStripItem)toolStripButton1).Font = new Font("新宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((ToolStripItem)toolStripButton1).Image = (Image)componentResourceManager.GetObject("toolStripButton1.Image");
			((ToolStripItem)toolStripButton1).ImageTransparentColor = Color.Magenta;
			((ToolStripItem)toolStripButton1).Name = "toolStripButton1";
			((ToolStripItem)toolStripButton1).Size = new Size(91, 28);
			((ToolStripItem)toolStripButton1).Text = "连接设备";
			((ToolStripItem)toolStripButton1).Click += toolStripButton1_Click;
			((ToolStripItem)toolStripButton2).Font = new Font("新宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((ToolStripItem)toolStripButton2).Image = (Image)componentResourceManager.GetObject("toolStripButton2.Image");
			((ToolStripItem)toolStripButton2).ImageTransparentColor = Color.Magenta;
			((ToolStripItem)toolStripButton2).Name = "toolStripButton2";
			((ToolStripItem)toolStripButton2).Size = new Size(91, 28);
			((ToolStripItem)toolStripButton2).Text = "连接设置";
			((ToolStripItem)toolStripButton2).Click += toolStripButton2_Click;
			((ToolStripItem)toolStripButton3).Font = new Font("新宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((ToolStripItem)toolStripButton3).Image = (Image)componentResourceManager.GetObject("toolStripButton3.Image");
			((ToolStripItem)toolStripButton3).ImageTransparentColor = Color.Magenta;
			((ToolStripItem)toolStripButton3).Name = "toolStripButton3";
			((ToolStripItem)toolStripButton3).Size = new Size(91, 28);
			((ToolStripItem)toolStripButton3).Text = "参数设置";
			((ToolStripItem)toolStripButton3).Click += toolStripButton3_Click;
			((ToolStripItem)toolStripButton4).Font = new Font("新宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((ToolStripItem)toolStripButton4).Image = (Image)componentResourceManager.GetObject("toolStripButton4.Image");
			((ToolStripItem)toolStripButton4).ImageTransparentColor = Color.Magenta;
			((ToolStripItem)toolStripButton4).Name = "toolStripButton4";
			((ToolStripItem)toolStripButton4).Size = new Size(91, 28);
			((ToolStripItem)toolStripButton4).Text = "数据保存";
			((ToolStripItem)toolStripButton4).Click += toolStripButton4_Click;
			((ToolStripItem)toolStripButton5).Image = (Image)componentResourceManager.GetObject("toolStripButton5.Image");
			((ToolStripItem)toolStripButton5).ImageTransparentColor = Color.Magenta;
			((ToolStripItem)toolStripButton5).Name = "toolStripButton5";
			((ToolStripItem)toolStripButton5).Size = new Size(60, 28);
			((ToolStripItem)toolStripButton5).Text = "关于";
			((ToolStripItem)toolStripButton5).Click += toolStripButton5_Click;
			((ToolStripItem)toolStripButton6).Image = (Image)componentResourceManager.GetObject("toolStripButton6.Image");
			((ToolStripItem)toolStripButton6).ImageTransparentColor = Color.Magenta;
			((ToolStripItem)toolStripButton6).Name = "toolStripButton6";
			((ToolStripItem)toolStripButton6).Size = new Size(60, 28);
			((ToolStripItem)toolStripButton6).Text = "帮助";
			((ToolStripItem)toolStripButton6).Click += toolStripButton6_Click;
			((Control)panel1).BackColor = Color.Lavender;
			panel1.BorderStyle = (BorderStyle)2;
			((Control)panel1).Controls.Add((Control)(object)recurSetMagX);
			((Control)panel1).Controls.Add((Control)(object)recurSetCurrX);
			((Control)panel1).Controls.Add((Control)(object)zeroSetCurrX);
			((Control)panel1).Controls.Add((Control)(object)label7);
			((Control)panel1).Controls.Add((Control)(object)label9);
			((Control)panel1).Controls.Add((Control)(object)textBoxRecurCurrX);
			((Control)panel1).Controls.Add((Control)(object)label6);
			((Control)panel1).Controls.Add((Control)(object)cToggleButtonLockZeroX);
			((Control)panel1).Controls.Add((Control)(object)label4);
			((Control)panel1).Controls.Add((Control)(object)label5);
			((Control)panel1).Controls.Add((Control)(object)textBoxZeroCurrX);
			((Control)panel1).Controls.Add((Control)(object)label3);
			((Control)panel1).Controls.Add((Control)(object)label2);
			((Control)panel1).Controls.Add((Control)(object)label1);
			((Control)panel1).Controls.Add((Control)(object)label8);
			((Control)panel1).Controls.Add((Control)(object)cToggleButtonOutputX);
			((Control)panel1).Controls.Add((Control)(object)label10);
			((Control)panel1).Controls.Add((Control)(object)textBoxRecurMagX);
			((Control)panel1).Controls.Add((Control)(object)label24);
			((Control)panel1).Controls.Add((Control)(object)label29);
			((Control)panel1).Controls.Add((Control)(object)label62);
			((Control)panel1).Controls.Add((Control)(object)label59);
			((Control)panel1).Controls.Add((Control)(object)textBoxTotalCurrX);
			((Control)panel1).Controls.Add((Control)(object)label89);
			((Control)panel1).Controls.Add((Control)(object)label57);
			((Control)panel1).Controls.Add((Control)(object)label58);
			((Control)panel1).Location = new Point(12, 34);
			((Control)panel1).Name = "panel1";
			((Control)panel1).Size = new Size(1063, 237);
			((Control)panel1).TabIndex = 153;
			recurSetMagX.ColorBackground = Color.Black;
			recurSetMagX.ColorDark = Color.FromArgb(0, 64, 0);
			recurSetMagX.ColorLight = Color.Lime;
			((Control)recurSetMagX).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)recurSetMagX).Location = new Point(819, 19);
			((Control)recurSetMagX).Margin = new Padding(4);
			recurSetMagX.MaxValue = 999999.0;
			recurSetMagX.MinValue = 0.0;
			((Control)recurSetMagX).Name = "recurSetMagX";
			((Control)recurSetMagX).Size = new Size(195, 97);
			((Control)recurSetMagX).TabIndex = 218;
			recurSetMagX.Value = 0.0;
			recurSetMagX.ValueChanged += magSetValueX_ValueChanged;
			recurSetCurrX.ColorBackground = Color.Black;
			recurSetCurrX.ColorDark = Color.FromArgb(80, 0, 0);
			recurSetCurrX.ColorLight = Color.Red;
			((Control)recurSetCurrX).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)recurSetCurrX).Location = new Point(522, 18);
			((Control)recurSetCurrX).Margin = new Padding(4);
			recurSetCurrX.MaxValue = 5000.0;
			recurSetCurrX.MinValue = 0.0;
			((Control)recurSetCurrX).Name = "recurSetCurrX";
			((Control)recurSetCurrX).Size = new Size(169, 98);
			((Control)recurSetCurrX).TabIndex = 217;
			recurSetCurrX.Value = 0.0;
			recurSetCurrX.ValueChanged += recurSetCurrX_ValueChanged;
			zeroSetCurrX.ColorBackground = Color.Black;
			zeroSetCurrX.ColorDark = Color.FromArgb(80, 0, 0);
			zeroSetCurrX.ColorLight = Color.Red;
			((Control)zeroSetCurrX).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)zeroSetCurrX).Location = new Point(201, 18);
			((Control)zeroSetCurrX).Margin = new Padding(4);
			zeroSetCurrX.MaxValue = 5000.0;
			zeroSetCurrX.MinValue = 0.0;
			((Control)zeroSetCurrX).Name = "zeroSetCurrX";
			((Control)zeroSetCurrX).Size = new Size(169, 98);
			((Control)zeroSetCurrX).TabIndex = 216;
			zeroSetCurrX.Value = 0.0;
			zeroSetCurrX.ValueChanged += zeroSetCurrX_ValueChanged;
			((Control)label7).AutoSize = true;
			((Control)label7).Location = new Point(653, 137);
			((Control)label7).Name = "label7";
			((Control)label7).Size = new Size(21, 14);
			((Control)label7).TabIndex = 215;
			((Control)label7).Text = "mA";
			((Control)label9).AutoSize = true;
			((Control)label9).Location = new Point(415, 137);
			((Control)label9).Name = "label9";
			((Control)label9).Size = new Size(147, 14);
			((Control)label9).TabIndex = 214;
			((Control)label9).Text = "复现磁场电流计算值：";
			((Control)textBoxRecurCurrX).Location = new Point(573, 133);
			((Control)textBoxRecurCurrX).Name = "textBoxRecurCurrX";
			((TextBoxBase)textBoxRecurCurrX).ReadOnly = true;
			((Control)textBoxRecurCurrX).Size = new Size(75, 23);
			((Control)textBoxRecurCurrX).TabIndex = 213;
			((Control)label6).AutoSize = true;
			((Control)label6).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
			((Control)label6).Location = new Point(663, 194);
			((Control)label6).Name = "label6";
			((Control)label6).Size = new Size(67, 14);
			((Control)label6).TabIndex = 212;
			((Control)label6).Text = "锁定零场";
			((Control)cToggleButtonLockZeroX).AutoSize = true;
			((Control)cToggleButtonLockZeroX).Enabled = false;
			((Control)cToggleButtonLockZeroX).Location = new Point(741, 190);
			((Control)cToggleButtonLockZeroX).MinimumSize = new Size(45, 22);
			((Control)cToggleButtonLockZeroX).Name = "cToggleButtonLockZeroX";
			cToggleButtonLockZeroX.OffBackColor = Color.Gray;
			cToggleButtonLockZeroX.OffToggleColor = Color.Gainsboro;
			cToggleButtonLockZeroX.OnBackColor = Color.FromArgb(0, 192, 0);
			cToggleButtonLockZeroX.OnToggleColor = Color.WhiteSmoke;
			((Control)cToggleButtonLockZeroX).Size = new Size(45, 22);
			((Control)cToggleButtonLockZeroX).TabIndex = 211;
			((ButtonBase)cToggleButtonLockZeroX).UseVisualStyleBackColor = true;
			((CheckBox)cToggleButtonLockZeroX).CheckedChanged += cToggleButtonLockZeroX_CheckedChanged;
			((Control)label4).AutoSize = true;
			((Control)label4).Location = new Point(321, 137);
			((Control)label4).Name = "label4";
			((Control)label4).Size = new Size(21, 14);
			((Control)label4).TabIndex = 210;
			((Control)label4).Text = "mA";
			((Control)label5).AutoSize = true;
			((Control)label5).Location = new Point(91, 137);
			((Control)label5).Name = "label5";
			((Control)label5).Size = new Size(147, 14);
			((Control)label5).TabIndex = 209;
			((Control)label5).Text = "零场偏置电流回读值：";
			((Control)textBoxZeroCurrX).Location = new Point(242, 133);
			((Control)textBoxZeroCurrX).Name = "textBoxZeroCurrX";
			((TextBoxBase)textBoxZeroCurrX).ReadOnly = true;
			((Control)textBoxZeroCurrX).Size = new Size(75, 23);
			((Control)textBoxZeroCurrX).TabIndex = 208;
			((Control)label3).AutoSize = true;
			((Control)label3).Location = new Point(1016, 60);
			((Control)label3).Name = "label3";
			((Control)label3).Size = new Size(21, 14);
			((Control)label3).TabIndex = 207;
			((Control)label3).Text = "nT";
			((Control)label2).AutoSize = true;
			((Control)label2).Location = new Point(741, 60);
			((Control)label2).Name = "label2";
			((Control)label2).Size = new Size(77, 14);
			((Control)label2).TabIndex = 206;
			((Control)label2).Text = "复现磁场：";
			((Control)label1).AutoSize = true;
			((Control)label1).Location = new Point(691, 60);
			((Control)label1).Name = "label1";
			((Control)label1).Size = new Size(21, 14);
			((Control)label1).TabIndex = 202;
			((Control)label1).Text = "mA";
			((Control)label8).AutoSize = true;
			((Control)label8).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
			((Control)label8).Location = new Point(856, 194);
			((Control)label8).Name = "label8";
			((Control)label8).Size = new Size(37, 14);
			((Control)label8).TabIndex = 199;
			((Control)label8).Text = "输出";
			((Control)cToggleButtonOutputX).AutoSize = true;
			((Control)cToggleButtonOutputX).Enabled = false;
			((Control)cToggleButtonOutputX).Location = new Point(905, 190);
			((Control)cToggleButtonOutputX).MinimumSize = new Size(45, 22);
			((Control)cToggleButtonOutputX).Name = "cToggleButtonOutputX";
			cToggleButtonOutputX.OffBackColor = Color.Gray;
			cToggleButtonOutputX.OffToggleColor = Color.Gainsboro;
			cToggleButtonOutputX.OnBackColor = Color.FromArgb(0, 192, 0);
			cToggleButtonOutputX.OnToggleColor = Color.WhiteSmoke;
			((Control)cToggleButtonOutputX).Size = new Size(45, 22);
			((Control)cToggleButtonOutputX).TabIndex = 198;
			((ButtonBase)cToggleButtonOutputX).UseVisualStyleBackColor = true;
			((CheckBox)cToggleButtonOutputX).CheckedChanged += cToggleButtonOutputX_CheckedChanged;
			((Control)label10).AutoSize = true;
			((Control)label10).Location = new Point(415, 60);
			((Control)label10).Name = "label10";
			((Control)label10).Size = new Size(105, 14);
			((Control)label10).TabIndex = 179;
			((Control)label10).Text = "复现磁场电流：";
			((Control)textBoxRecurMagX).Location = new Point(866, 133);
			((Control)textBoxRecurMagX).Name = "textBoxRecurMagX";
			((TextBoxBase)textBoxRecurMagX).ReadOnly = true;
			((Control)textBoxRecurMagX).Size = new Size(84, 23);
			((Control)textBoxRecurMagX).TabIndex = 157;
			((Control)label24).AutoSize = true;
			((Control)label24).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)label24).Location = new Point(742, 137);
			((Control)label24).Name = "label24";
			((Control)label24).Size = new Size(119, 14);
			((Control)label24).TabIndex = 156;
			((Control)label24).Text = "复现磁场计算值：";
			((Control)label29).AutoSize = true;
			((Control)label29).Location = new Point(957, 137);
			((Control)label29).Name = "label29";
			((Control)label29).Size = new Size(21, 14);
			((Control)label29).TabIndex = 158;
			((Control)label29).Text = "nT";
			((Control)label62).AutoSize = true;
			((Control)label62).Location = new Point(320, 171);
			((Control)label62).Name = "label62";
			((Control)label62).Size = new Size(21, 14);
			((Control)label62).TabIndex = 155;
			((Control)label62).Text = "mA";
			((Control)label59).AutoSize = true;
			((Control)label59).Location = new Point(91, 170);
			((Control)label59).Name = "label59";
			((Control)label59).Size = new Size(133, 14);
			((Control)label59).TabIndex = 154;
			((Control)label59).Text = "输出总电流回读值：";
			((Control)textBoxTotalCurrX).Location = new Point(242, 167);
			((Control)textBoxTotalCurrX).Name = "textBoxTotalCurrX";
			((TextBoxBase)textBoxTotalCurrX).ReadOnly = true;
			((Control)textBoxTotalCurrX).Size = new Size(75, 23);
			((Control)textBoxTotalCurrX).TabIndex = 153;
			((Control)label89).Font = new Font("Microsoft Sans Serif", 18f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
			((Control)label89).ForeColor = SystemColors.Highlight;
			((Control)label89).Location = new Point(28, 68);
			((Control)label89).Name = "label89";
			((Control)label89).Size = new Size(45, 92);
			((Control)label89).TabIndex = 9;
			((Control)label89).Text = "X轴";
			((Control)label57).AutoSize = true;
			((Control)label57).Location = new Point(91, 60);
			((Control)label57).Name = "label57";
			((Control)label57).Size = new Size(105, 14);
			((Control)label57).TabIndex = 150;
			((Control)label57).Text = "零场偏置电流：";
			((Control)label58).AutoSize = true;
			((Control)label58).Location = new Point(370, 60);
			((Control)label58).Name = "label58";
			((Control)label58).Size = new Size(21, 14);
			((Control)label58).TabIndex = 151;
			((Control)label58).Text = "mA";
			((Control)panel2).BackColor = Color.Lavender;
			panel2.BorderStyle = (BorderStyle)2;
			((Control)panel2).Controls.Add((Control)(object)recurSetMagY);
			((Control)panel2).Controls.Add((Control)(object)recurSetCurrY);
			((Control)panel2).Controls.Add((Control)(object)zeroSetCurrY);
			((Control)panel2).Controls.Add((Control)(object)label16);
			((Control)panel2).Controls.Add((Control)(object)label17);
			((Control)panel2).Controls.Add((Control)(object)label18);
			((Control)panel2).Controls.Add((Control)(object)label20);
			((Control)panel2).Controls.Add((Control)(object)label27);
			((Control)panel2).Controls.Add((Control)(object)label28);
			((Control)panel2).Controls.Add((Control)(object)label11);
			((Control)panel2).Controls.Add((Control)(object)label12);
			((Control)panel2).Controls.Add((Control)(object)textBoxRecurCurrY);
			((Control)panel2).Controls.Add((Control)(object)label13);
			((Control)panel2).Controls.Add((Control)(object)cToggleButtonLockZeroY);
			((Control)panel2).Controls.Add((Control)(object)label14);
			((Control)panel2).Controls.Add((Control)(object)label15);
			((Control)panel2).Controls.Add((Control)(object)textBoxZeroCurrY);
			((Control)panel2).Controls.Add((Control)(object)label19);
			((Control)panel2).Controls.Add((Control)(object)cToggleButtonOutputY);
			((Control)panel2).Controls.Add((Control)(object)textBoxRecurMagY);
			((Control)panel2).Controls.Add((Control)(object)label21);
			((Control)panel2).Controls.Add((Control)(object)label22);
			((Control)panel2).Controls.Add((Control)(object)label23);
			((Control)panel2).Controls.Add((Control)(object)label25);
			((Control)panel2).Controls.Add((Control)(object)textBoxTotalCurrY);
			((Control)panel2).Controls.Add((Control)(object)label26);
			((Control)panel2).Location = new Point(12, 277);
			((Control)panel2).Name = "panel2";
			((Control)panel2).Size = new Size(1063, 237);
			((Control)panel2).TabIndex = 154;
			recurSetMagY.ColorBackground = Color.Black;
			recurSetMagY.ColorDark = Color.FromArgb(0, 64, 0);
			recurSetMagY.ColorLight = Color.Lime;
			((Control)recurSetMagY).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)recurSetMagY).Location = new Point(819, 18);
			((Control)recurSetMagY).Margin = new Padding(4);
			recurSetMagY.MaxValue = 999999.0;
			recurSetMagY.MinValue = 0.0;
			((Control)recurSetMagY).Name = "recurSetMagY";
			((Control)recurSetMagY).Size = new Size(195, 97);
			((Control)recurSetMagY).TabIndex = 227;
			recurSetMagY.Value = 0.0;
			recurSetMagY.ValueChanged += magSetValueY_ValueChanged;
			recurSetCurrY.ColorBackground = Color.Black;
			recurSetCurrY.ColorDark = Color.FromArgb(80, 0, 0);
			recurSetCurrY.ColorLight = Color.Red;
			((Control)recurSetCurrY).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)recurSetCurrY).Location = new Point(522, 17);
			((Control)recurSetCurrY).Margin = new Padding(4);
			recurSetCurrY.MaxValue = 5000.0;
			recurSetCurrY.MinValue = 0.0;
			((Control)recurSetCurrY).Name = "recurSetCurrY";
			((Control)recurSetCurrY).Size = new Size(169, 98);
			((Control)recurSetCurrY).TabIndex = 226;
			recurSetCurrY.Value = 0.0;
			recurSetCurrY.ValueChanged += recurSetCurrY_ValueChanged;
			zeroSetCurrY.ColorBackground = Color.Black;
			zeroSetCurrY.ColorDark = Color.FromArgb(80, 0, 0);
			zeroSetCurrY.ColorLight = Color.Red;
			((Control)zeroSetCurrY).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)zeroSetCurrY).Location = new Point(201, 17);
			((Control)zeroSetCurrY).Margin = new Padding(4);
			zeroSetCurrY.MaxValue = 5000.0;
			zeroSetCurrY.MinValue = 0.0;
			((Control)zeroSetCurrY).Name = "zeroSetCurrY";
			((Control)zeroSetCurrY).Size = new Size(169, 98);
			((Control)zeroSetCurrY).TabIndex = 225;
			zeroSetCurrY.Value = 0.0;
			zeroSetCurrY.ValueChanged += zeroSetCurrY_ValueChanged;
			((Control)label16).AutoSize = true;
			((Control)label16).Location = new Point(1016, 59);
			((Control)label16).Name = "label16";
			((Control)label16).Size = new Size(21, 14);
			((Control)label16).TabIndex = 224;
			((Control)label16).Text = "nT";
			((Control)label17).AutoSize = true;
			((Control)label17).Location = new Point(741, 59);
			((Control)label17).Name = "label17";
			((Control)label17).Size = new Size(77, 14);
			((Control)label17).TabIndex = 223;
			((Control)label17).Text = "复现磁场：";
			((Control)label18).AutoSize = true;
			((Control)label18).Location = new Point(691, 59);
			((Control)label18).Name = "label18";
			((Control)label18).Size = new Size(21, 14);
			((Control)label18).TabIndex = 222;
			((Control)label18).Text = "mA";
			((Control)label20).AutoSize = true;
			((Control)label20).Location = new Point(415, 59);
			((Control)label20).Name = "label20";
			((Control)label20).Size = new Size(105, 14);
			((Control)label20).TabIndex = 221;
			((Control)label20).Text = "复现磁场电流：";
			((Control)label27).AutoSize = true;
			((Control)label27).Location = new Point(91, 59);
			((Control)label27).Name = "label27";
			((Control)label27).Size = new Size(105, 14);
			((Control)label27).TabIndex = 219;
			((Control)label27).Text = "零场偏置电流：";
			((Control)label28).AutoSize = true;
			((Control)label28).Location = new Point(370, 59);
			((Control)label28).Name = "label28";
			((Control)label28).Size = new Size(21, 14);
			((Control)label28).TabIndex = 220;
			((Control)label28).Text = "mA";
			((Control)label11).AutoSize = true;
			((Control)label11).Location = new Point(651, 142);
			((Control)label11).Name = "label11";
			((Control)label11).Size = new Size(21, 14);
			((Control)label11).TabIndex = 215;
			((Control)label11).Text = "mA";
			((Control)label12).AutoSize = true;
			((Control)label12).Location = new Point(415, 142);
			((Control)label12).Name = "label12";
			((Control)label12).Size = new Size(147, 14);
			((Control)label12).TabIndex = 214;
			((Control)label12).Text = "复现磁场电流计算值：";
			((Control)textBoxRecurCurrY).Location = new Point(573, 138);
			((Control)textBoxRecurCurrY).Name = "textBoxRecurCurrY";
			((TextBoxBase)textBoxRecurCurrY).ReadOnly = true;
			((Control)textBoxRecurCurrY).Size = new Size(75, 23);
			((Control)textBoxRecurCurrY).TabIndex = 213;
			((Control)label13).AutoSize = true;
			((Control)label13).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
			((Control)label13).Location = new Point(663, 189);
			((Control)label13).Name = "label13";
			((Control)label13).Size = new Size(67, 14);
			((Control)label13).TabIndex = 212;
			((Control)label13).Text = "锁定零场";
			((Control)cToggleButtonLockZeroY).AutoSize = true;
			((Control)cToggleButtonLockZeroY).Enabled = false;
			((Control)cToggleButtonLockZeroY).Location = new Point(741, 185);
			((Control)cToggleButtonLockZeroY).MinimumSize = new Size(45, 22);
			((Control)cToggleButtonLockZeroY).Name = "cToggleButtonLockZeroY";
			cToggleButtonLockZeroY.OffBackColor = Color.Gray;
			cToggleButtonLockZeroY.OffToggleColor = Color.Gainsboro;
			cToggleButtonLockZeroY.OnBackColor = Color.FromArgb(0, 192, 0);
			cToggleButtonLockZeroY.OnToggleColor = Color.WhiteSmoke;
			((Control)cToggleButtonLockZeroY).Size = new Size(45, 22);
			((Control)cToggleButtonLockZeroY).TabIndex = 211;
			((ButtonBase)cToggleButtonLockZeroY).UseVisualStyleBackColor = true;
			((CheckBox)cToggleButtonLockZeroY).CheckedChanged += cToggleButtonLockZeroY_CheckedChanged;
			((Control)label14).AutoSize = true;
			((Control)label14).Location = new Point(323, 138);
			((Control)label14).Name = "label14";
			((Control)label14).Size = new Size(21, 14);
			((Control)label14).TabIndex = 210;
			((Control)label14).Text = "mA";
			((Control)label15).AutoSize = true;
			((Control)label15).Location = new Point(91, 138);
			((Control)label15).Name = "label15";
			((Control)label15).Size = new Size(147, 14);
			((Control)label15).TabIndex = 209;
			((Control)label15).Text = "零场偏置电流回读值：";
			((Control)textBoxZeroCurrY).Location = new Point(242, 134);
			((Control)textBoxZeroCurrY).Name = "textBoxZeroCurrY";
			((TextBoxBase)textBoxZeroCurrY).ReadOnly = true;
			((Control)textBoxZeroCurrY).Size = new Size(75, 23);
			((Control)textBoxZeroCurrY).TabIndex = 208;
			((Control)label19).AutoSize = true;
			((Control)label19).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
			((Control)label19).Location = new Point(856, 189);
			((Control)label19).Name = "label19";
			((Control)label19).Size = new Size(37, 14);
			((Control)label19).TabIndex = 199;
			((Control)label19).Text = "输出";
			((Control)cToggleButtonOutputY).AutoSize = true;
			((Control)cToggleButtonOutputY).Enabled = false;
			((Control)cToggleButtonOutputY).Location = new Point(905, 185);
			((Control)cToggleButtonOutputY).MinimumSize = new Size(45, 22);
			((Control)cToggleButtonOutputY).Name = "cToggleButtonOutputY";
			cToggleButtonOutputY.OffBackColor = Color.Gray;
			cToggleButtonOutputY.OffToggleColor = Color.Gainsboro;
			cToggleButtonOutputY.OnBackColor = Color.FromArgb(0, 192, 0);
			cToggleButtonOutputY.OnToggleColor = Color.WhiteSmoke;
			((Control)cToggleButtonOutputY).Size = new Size(45, 22);
			((Control)cToggleButtonOutputY).TabIndex = 198;
			((ButtonBase)cToggleButtonOutputY).UseVisualStyleBackColor = true;
			((CheckBox)cToggleButtonOutputY).CheckedChanged += cToggleButtonOutputY_CheckedChanged;
			((Control)textBoxRecurMagY).Location = new Point(866, 134);
			((Control)textBoxRecurMagY).Name = "textBoxRecurMagY";
			((TextBoxBase)textBoxRecurMagY).ReadOnly = true;
			((Control)textBoxRecurMagY).Size = new Size(84, 23);
			((Control)textBoxRecurMagY).TabIndex = 157;
			((Control)label21).AutoSize = true;
			((Control)label21).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)label21).Location = new Point(742, 138);
			((Control)label21).Name = "label21";
			((Control)label21).Size = new Size(119, 14);
			((Control)label21).TabIndex = 156;
			((Control)label21).Text = "复现磁场计算值：";
			((Control)label22).AutoSize = true;
			((Control)label22).Location = new Point(957, 138);
			((Control)label22).Name = "label22";
			((Control)label22).Size = new Size(21, 14);
			((Control)label22).TabIndex = 158;
			((Control)label22).Text = "nT";
			((Control)label23).AutoSize = true;
			((Control)label23).Location = new Point(320, 172);
			((Control)label23).Name = "label23";
			((Control)label23).Size = new Size(21, 14);
			((Control)label23).TabIndex = 155;
			((Control)label23).Text = "mA";
			((Control)label25).AutoSize = true;
			((Control)label25).Location = new Point(91, 171);
			((Control)label25).Name = "label25";
			((Control)label25).Size = new Size(133, 14);
			((Control)label25).TabIndex = 154;
			((Control)label25).Text = "输出总电流回读值：";
			((Control)textBoxTotalCurrY).Location = new Point(242, 168);
			((Control)textBoxTotalCurrY).Name = "textBoxTotalCurrY";
			((TextBoxBase)textBoxTotalCurrY).ReadOnly = true;
			((Control)textBoxTotalCurrY).Size = new Size(75, 23);
			((Control)textBoxTotalCurrY).TabIndex = 153;
			((Control)label26).Font = new Font("Microsoft Sans Serif", 18f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
			((Control)label26).ForeColor = SystemColors.Highlight;
			((Control)label26).Location = new Point(28, 68);
			((Control)label26).Name = "label26";
			((Control)label26).Size = new Size(45, 92);
			((Control)label26).TabIndex = 9;
			((Control)label26).Text = "Y轴";
			((Control)panel3).BackColor = Color.Lavender;
			panel3.BorderStyle = (BorderStyle)2;
			((Control)panel3).Controls.Add((Control)(object)recurSetMagZ);
			((Control)panel3).Controls.Add((Control)(object)label30);
			((Control)panel3).Controls.Add((Control)(object)recurSetCurrZ);
			((Control)panel3).Controls.Add((Control)(object)zeroSetCurrZ);
			((Control)panel3).Controls.Add((Control)(object)label31);
			((Control)panel3).Controls.Add((Control)(object)label35);
			((Control)panel3).Controls.Add((Control)(object)textBoxRecurCurrZ);
			((Control)panel3).Controls.Add((Control)(object)label36);
			((Control)panel3).Controls.Add((Control)(object)label32);
			((Control)panel3).Controls.Add((Control)(object)label37);
			((Control)panel3).Controls.Add((Control)(object)cToggleButtonLockZeroZ);
			((Control)panel3).Controls.Add((Control)(object)label39);
			((Control)panel3).Controls.Add((Control)(object)label33);
			((Control)panel3).Controls.Add((Control)(object)label45);
			((Control)panel3).Controls.Add((Control)(object)label34);
			((Control)panel3).Controls.Add((Control)(object)label46);
			((Control)panel3).Controls.Add((Control)(object)textBoxZeroCurrZ);
			((Control)panel3).Controls.Add((Control)(object)label38);
			((Control)panel3).Controls.Add((Control)(object)cToggleButtonOutputZ);
			((Control)panel3).Controls.Add((Control)(object)textBoxRecurMagZ);
			((Control)panel3).Controls.Add((Control)(object)label40);
			((Control)panel3).Controls.Add((Control)(object)label41);
			((Control)panel3).Controls.Add((Control)(object)label42);
			((Control)panel3).Controls.Add((Control)(object)label43);
			((Control)panel3).Controls.Add((Control)(object)textBoxTotalCurrZ);
			((Control)panel3).Controls.Add((Control)(object)label44);
			((Control)panel3).Location = new Point(12, 520);
			((Control)panel3).Name = "panel3";
			((Control)panel3).Size = new Size(1063, 237);
			((Control)panel3).TabIndex = 155;
			recurSetMagZ.ColorBackground = Color.Black;
			recurSetMagZ.ColorDark = Color.FromArgb(0, 64, 0);
			recurSetMagZ.ColorLight = Color.Lime;
			((Control)recurSetMagZ).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)recurSetMagZ).Location = new Point(819, 18);
			((Control)recurSetMagZ).Margin = new Padding(4);
			recurSetMagZ.MaxValue = 999999.0;
			recurSetMagZ.MinValue = 0.0;
			((Control)recurSetMagZ).Name = "recurSetMagZ";
			((Control)recurSetMagZ).Size = new Size(195, 97);
			((Control)recurSetMagZ).TabIndex = 236;
			recurSetMagZ.Value = 0.0;
			recurSetMagZ.ValueChanged += magSetValueZ_ValueChanged;
			((Control)label30).AutoSize = true;
			((Control)label30).Location = new Point(651, 142);
			((Control)label30).Name = "label30";
			((Control)label30).Size = new Size(21, 14);
			((Control)label30).TabIndex = 215;
			((Control)label30).Text = "mA";
			recurSetCurrZ.ColorBackground = Color.Black;
			recurSetCurrZ.ColorDark = Color.FromArgb(80, 0, 0);
			recurSetCurrZ.ColorLight = Color.Red;
			((Control)recurSetCurrZ).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)recurSetCurrZ).Location = new Point(522, 17);
			((Control)recurSetCurrZ).Margin = new Padding(4);
			recurSetCurrZ.MaxValue = 5000.0;
			recurSetCurrZ.MinValue = 0.0;
			((Control)recurSetCurrZ).Name = "recurSetCurrZ";
			((Control)recurSetCurrZ).Size = new Size(169, 98);
			((Control)recurSetCurrZ).TabIndex = 235;
			recurSetCurrZ.Value = 0.0;
			recurSetCurrZ.ValueChanged += recurSetCurrZ_ValueChanged;
			zeroSetCurrZ.ColorBackground = Color.Black;
			zeroSetCurrZ.ColorDark = Color.FromArgb(80, 0, 0);
			zeroSetCurrZ.ColorLight = Color.Red;
			((Control)zeroSetCurrZ).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)zeroSetCurrZ).Location = new Point(201, 17);
			((Control)zeroSetCurrZ).Margin = new Padding(4);
			zeroSetCurrZ.MaxValue = 5000.0;
			zeroSetCurrZ.MinValue = 0.0;
			((Control)zeroSetCurrZ).Name = "zeroSetCurrZ";
			((Control)zeroSetCurrZ).Size = new Size(169, 98);
			((Control)zeroSetCurrZ).TabIndex = 234;
			zeroSetCurrZ.Value = 0.0;
			zeroSetCurrZ.ValueChanged += zeroSetCurrZ_ValueChanged;
			((Control)label31).AutoSize = true;
			((Control)label31).Location = new Point(415, 142);
			((Control)label31).Name = "label31";
			((Control)label31).Size = new Size(147, 14);
			((Control)label31).TabIndex = 214;
			((Control)label31).Text = "复现磁场电流计算值：";
			((Control)label35).AutoSize = true;
			((Control)label35).Location = new Point(1016, 59);
			((Control)label35).Name = "label35";
			((Control)label35).Size = new Size(21, 14);
			((Control)label35).TabIndex = 233;
			((Control)label35).Text = "nT";
			((Control)textBoxRecurCurrZ).Location = new Point(573, 138);
			((Control)textBoxRecurCurrZ).Name = "textBoxRecurCurrZ";
			((TextBoxBase)textBoxRecurCurrZ).ReadOnly = true;
			((Control)textBoxRecurCurrZ).Size = new Size(75, 23);
			((Control)textBoxRecurCurrZ).TabIndex = 213;
			((Control)label36).AutoSize = true;
			((Control)label36).Location = new Point(741, 59);
			((Control)label36).Name = "label36";
			((Control)label36).Size = new Size(77, 14);
			((Control)label36).TabIndex = 232;
			((Control)label36).Text = "复现磁场：";
			((Control)label32).AutoSize = true;
			((Control)label32).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
			((Control)label32).Location = new Point(663, 190);
			((Control)label32).Name = "label32";
			((Control)label32).Size = new Size(67, 14);
			((Control)label32).TabIndex = 212;
			((Control)label32).Text = "锁定零场";
			((Control)label37).AutoSize = true;
			((Control)label37).Location = new Point(691, 59);
			((Control)label37).Name = "label37";
			((Control)label37).Size = new Size(21, 14);
			((Control)label37).TabIndex = 231;
			((Control)label37).Text = "mA";
			((Control)cToggleButtonLockZeroZ).AutoSize = true;
			((Control)cToggleButtonLockZeroZ).Enabled = false;
			((Control)cToggleButtonLockZeroZ).Location = new Point(741, 186);
			((Control)cToggleButtonLockZeroZ).MinimumSize = new Size(45, 22);
			((Control)cToggleButtonLockZeroZ).Name = "cToggleButtonLockZeroZ";
			cToggleButtonLockZeroZ.OffBackColor = Color.Gray;
			cToggleButtonLockZeroZ.OffToggleColor = Color.Gainsboro;
			cToggleButtonLockZeroZ.OnBackColor = Color.FromArgb(0, 192, 0);
			cToggleButtonLockZeroZ.OnToggleColor = Color.WhiteSmoke;
			((Control)cToggleButtonLockZeroZ).Size = new Size(45, 22);
			((Control)cToggleButtonLockZeroZ).TabIndex = 211;
			((ButtonBase)cToggleButtonLockZeroZ).UseVisualStyleBackColor = true;
			((CheckBox)cToggleButtonLockZeroZ).CheckedChanged += cToggleButtonLockZeroZ_CheckedChanged;
			((Control)label39).AutoSize = true;
			((Control)label39).Location = new Point(415, 59);
			((Control)label39).Name = "label39";
			((Control)label39).Size = new Size(105, 14);
			((Control)label39).TabIndex = 230;
			((Control)label39).Text = "复现磁场电流：";
			((Control)label33).AutoSize = true;
			((Control)label33).Location = new Point(323, 138);
			((Control)label33).Name = "label33";
			((Control)label33).Size = new Size(21, 14);
			((Control)label33).TabIndex = 210;
			((Control)label33).Text = "mA";
			((Control)label45).AutoSize = true;
			((Control)label45).Location = new Point(91, 59);
			((Control)label45).Name = "label45";
			((Control)label45).Size = new Size(105, 14);
			((Control)label45).TabIndex = 228;
			((Control)label45).Text = "零场偏置电流：";
			((Control)label34).AutoSize = true;
			((Control)label34).Location = new Point(91, 138);
			((Control)label34).Name = "label34";
			((Control)label34).Size = new Size(147, 14);
			((Control)label34).TabIndex = 209;
			((Control)label34).Text = "零场偏置电流回读值：";
			((Control)label46).AutoSize = true;
			((Control)label46).Location = new Point(370, 59);
			((Control)label46).Name = "label46";
			((Control)label46).Size = new Size(21, 14);
			((Control)label46).TabIndex = 229;
			((Control)label46).Text = "mA";
			((Control)textBoxZeroCurrZ).Location = new Point(242, 134);
			((Control)textBoxZeroCurrZ).Name = "textBoxZeroCurrZ";
			((TextBoxBase)textBoxZeroCurrZ).ReadOnly = true;
			((Control)textBoxZeroCurrZ).Size = new Size(75, 23);
			((Control)textBoxZeroCurrZ).TabIndex = 208;
			((Control)label38).AutoSize = true;
			((Control)label38).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
			((Control)label38).Location = new Point(856, 190);
			((Control)label38).Name = "label38";
			((Control)label38).Size = new Size(37, 14);
			((Control)label38).TabIndex = 199;
			((Control)label38).Text = "输出";
			((Control)cToggleButtonOutputZ).AutoSize = true;
			((Control)cToggleButtonOutputZ).Enabled = false;
			((Control)cToggleButtonOutputZ).Location = new Point(905, 186);
			((Control)cToggleButtonOutputZ).MinimumSize = new Size(45, 22);
			((Control)cToggleButtonOutputZ).Name = "cToggleButtonOutputZ";
			cToggleButtonOutputZ.OffBackColor = Color.Gray;
			cToggleButtonOutputZ.OffToggleColor = Color.Gainsboro;
			cToggleButtonOutputZ.OnBackColor = Color.FromArgb(0, 192, 0);
			cToggleButtonOutputZ.OnToggleColor = Color.WhiteSmoke;
			((Control)cToggleButtonOutputZ).Size = new Size(45, 22);
			((Control)cToggleButtonOutputZ).TabIndex = 198;
			((ButtonBase)cToggleButtonOutputZ).UseVisualStyleBackColor = true;
			((CheckBox)cToggleButtonOutputZ).CheckedChanged += cToggleButtonOutputZ_CheckedChanged;
			((Control)textBoxRecurMagZ).Location = new Point(866, 134);
			((Control)textBoxRecurMagZ).Name = "textBoxRecurMagZ";
			((TextBoxBase)textBoxRecurMagZ).ReadOnly = true;
			((Control)textBoxRecurMagZ).Size = new Size(84, 23);
			((Control)textBoxRecurMagZ).TabIndex = 157;
			((Control)label40).AutoSize = true;
			((Control)label40).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Control)label40).Location = new Point(742, 138);
			((Control)label40).Name = "label40";
			((Control)label40).Size = new Size(119, 14);
			((Control)label40).TabIndex = 156;
			((Control)label40).Text = "复现磁场计算值：";
			((Control)label41).AutoSize = true;
			((Control)label41).Location = new Point(957, 138);
			((Control)label41).Name = "label41";
			((Control)label41).Size = new Size(21, 14);
			((Control)label41).TabIndex = 158;
			((Control)label41).Text = "nT";
			((Control)label42).AutoSize = true;
			((Control)label42).Location = new Point(320, 172);
			((Control)label42).Name = "label42";
			((Control)label42).Size = new Size(21, 14);
			((Control)label42).TabIndex = 155;
			((Control)label42).Text = "mA";
			((Control)label43).AutoSize = true;
			((Control)label43).Location = new Point(91, 171);
			((Control)label43).Name = "label43";
			((Control)label43).Size = new Size(133, 14);
			((Control)label43).TabIndex = 154;
			((Control)label43).Text = "输出总电流回读值：";
			((Control)textBoxTotalCurrZ).Location = new Point(242, 168);
			((Control)textBoxTotalCurrZ).Name = "textBoxTotalCurrZ";
			((TextBoxBase)textBoxTotalCurrZ).ReadOnly = true;
			((Control)textBoxTotalCurrZ).Size = new Size(75, 23);
			((Control)textBoxTotalCurrZ).TabIndex = 153;
			((Control)label44).Font = new Font("Microsoft Sans Serif", 18f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
			((Control)label44).ForeColor = SystemColors.Highlight;
			((Control)label44).Location = new Point(28, 68);
			((Control)label44).Name = "label44";
			((Control)label44).Size = new Size(45, 92);
			((Control)label44).TabIndex = 9;
			((Control)label44).Text = "Z轴";
			timer1.Tick += timer1_Tick;
			timer2.Interval = 500;
			timer2.Tick += timer2_Tick;
			((ContainerControl)this).AutoScaleDimensions = new SizeF(7f, 14f);
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
			((Form)this).ClientSize = new Size(1085, 767);
			((Control)this).Controls.Add((Control)(object)panel3);
			((Control)this).Controls.Add((Control)(object)panel2);
			((Control)this).Controls.Add((Control)(object)panel1);
			((Control)this).Controls.Add((Control)(object)toolStrip1);
			((Control)this).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Form)this).FormBorderStyle = (FormBorderStyle)1;
			((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
			((Form)this).Margin = new Padding(4);
			((Form)this).MaximizeBox = false;
			((Control)this).Name = "FormMain";
			((Control)this).Text = "磁场控制系统软件";
			((Form)this).FormClosing += new FormClosingEventHandler(FormMain_FormClosing);
			((Form)this).FormClosed += new FormClosedEventHandler(FormMain_FormClosed);
			((Form)this).Load += FormMain_Load;
			((Control)toolStrip1).ResumeLayout(false);
			((Control)toolStrip1).PerformLayout();
			((Control)panel1).ResumeLayout(false);
			((Control)panel1).PerformLayout();
			((Control)panel2).ResumeLayout(false);
			((Control)panel2).PerformLayout();
			((Control)panel3).ResumeLayout(false);
			((Control)panel3).PerformLayout();
			((Control)this).ResumeLayout(false);
			((Control)this).PerformLayout();
		}
	}
	public class FormParamSet : Form
	{
		private IContainer components;

		private GroupBox groupBox2;

		private Label label7;

		private TextBox textBoxConstantZ;

		private Label label6;

		private TextBox textBoxConstantY;

		private Label label5;

		private TextBox textBoxConstantX;

		private Button buttonCancel;

		private Button buttonOK;

		private Label label3;

		private Label label2;

		private Label label1;

		public FormParamSet()
		{
			InitializeComponent();
		}

		private void FormParamSet_Load(object sender, EventArgs e)
		{
			LocalSettingAccessor.ReadCoilConstant(out var coilConstantX, out var coilConstantY, out var coilConstantZ);
			((Control)textBoxConstantX).Text = coilConstantX.ToString();
			((Control)textBoxConstantY).Text = coilConstantY.ToString();
			((Control)textBoxConstantZ).Text = coilConstantZ.ToString();
		}

		private void buttonOK_Click(object sender, EventArgs e)
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			double result;
			bool num = double.TryParse(((Control)textBoxConstantX).Text, out result);
			double result2;
			bool flag = double.TryParse(((Control)textBoxConstantY).Text, out result2);
			double result3;
			bool flag2 = double.TryParse(((Control)textBoxConstantZ).Text, out result3);
			if (!num || !flag || !flag2)
			{
				MessageBox.Show("线圈常数输入不合法！");
				return;
			}
			if (result == 0.0 || result2 == 0.0 || result3 == 0.0)
			{
				MessageBox.Show("线圈常数不能为0！");
				return;
			}
			LocalSettingAccessor.SaveCoilConstant(result, result2, result3);
			((Form)this).DialogResult = (DialogResult)1;
			((Form)this).Close();
		}

		private void buttonCancel_Click(object sender, EventArgs e)
		{
			((Form)this).DialogResult = (DialogResult)2;
			((Form)this).Close();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			//IL_0654: Unknown result type (might be due to invalid IL or missing references)
			//IL_065e: Expected O, but got Unknown
			//IL_0667: Unknown result type (might be due to invalid IL or missing references)
			groupBox2 = new GroupBox();
			label7 = new Label();
			textBoxConstantZ = new TextBox();
			label6 = new Label();
			textBoxConstantY = new TextBox();
			label5 = new Label();
			textBoxConstantX = new TextBox();
			buttonCancel = new Button();
			buttonOK = new Button();
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			((Control)groupBox2).SuspendLayout();
			((Control)this).SuspendLayout();
			((Control)groupBox2).Controls.Add((Control)(object)label3);
			((Control)groupBox2).Controls.Add((Control)(object)label2);
			((Control)groupBox2).Controls.Add((Control)(object)label1);
			((Control)groupBox2).Controls.Add((Control)(object)label7);
			((Control)groupBox2).Controls.Add((Control)(object)textBoxConstantZ);
			((Control)groupBox2).Controls.Add((Control)(object)label6);
			((Control)groupBox2).Controls.Add((Control)(object)textBoxConstantY);
			((Control)groupBox2).Controls.Add((Control)(object)label5);
			((Control)groupBox2).Controls.Add((Control)(object)textBoxConstantX);
			((Control)groupBox2).Location = new Point(12, 60);
			((Control)groupBox2).Name = "groupBox2";
			((Control)groupBox2).Size = new Size(590, 91);
			((Control)groupBox2).TabIndex = 57;
			groupBox2.TabStop = false;
			((Control)groupBox2).Text = "线圈常数";
			((Control)label7).AutoSize = true;
			((Control)label7).Location = new Point(398, 40);
			((Control)label7).Name = "label7";
			((Control)label7).Size = new Size(42, 14);
			((Control)label7).TabIndex = 5;
			((Control)label7).Text = "Z轴：";
			((Control)textBoxConstantZ).Location = new Point(452, 36);
			((Control)textBoxConstantZ).Name = "textBoxConstantZ";
			((Control)textBoxConstantZ).Size = new Size(83, 23);
			((Control)textBoxConstantZ).TabIndex = 4;
			((Control)label6).AutoSize = true;
			((Control)label6).Location = new Point(207, 40);
			((Control)label6).Name = "label6";
			((Control)label6).Size = new Size(42, 14);
			((Control)label6).TabIndex = 3;
			((Control)label6).Text = "Y轴：";
			((Control)textBoxConstantY).Location = new Point(258, 36);
			((Control)textBoxConstantY).Name = "textBoxConstantY";
			((Control)textBoxConstantY).Size = new Size(83, 23);
			((Control)textBoxConstantY).TabIndex = 2;
			((Control)label5).AutoSize = true;
			((Control)label5).Location = new Point(15, 40);
			((Control)label5).Name = "label5";
			((Control)label5).Size = new Size(42, 14);
			((Control)label5).TabIndex = 1;
			((Control)label5).Text = "X轴：";
			((Control)textBoxConstantX).Location = new Point(67, 36);
			((Control)textBoxConstantX).Name = "textBoxConstantX";
			((Control)textBoxConstantX).Size = new Size(83, 23);
			((Control)textBoxConstantX).TabIndex = 0;
			((Control)buttonCancel).Location = new Point(448, 226);
			((Control)buttonCancel).Name = "buttonCancel";
			((Control)buttonCancel).Size = new Size(79, 28);
			((Control)buttonCancel).TabIndex = 59;
			((Control)buttonCancel).Text = "取消";
			((ButtonBase)buttonCancel).UseVisualStyleBackColor = true;
			((Control)buttonCancel).Click += buttonCancel_Click;
			((Control)buttonOK).Location = new Point(354, 226);
			((Control)buttonOK).Name = "buttonOK";
			((Control)buttonOK).Size = new Size(79, 28);
			((Control)buttonOK).TabIndex = 58;
			((Control)buttonOK).Text = "确认";
			((ButtonBase)buttonOK).UseVisualStyleBackColor = true;
			((Control)buttonOK).Click += buttonOK_Click;
			((Control)label1).AutoSize = true;
			((Control)label1).Location = new Point(153, 40);
			((Control)label1).Name = "label1";
			((Control)label1).Size = new Size(42, 14);
			((Control)label1).TabIndex = 6;
			((Control)label1).Text = "nT/mA";
			((Control)label2).AutoSize = true;
			((Control)label2).Location = new Point(339, 40);
			((Control)label2).Name = "label2";
			((Control)label2).Size = new Size(42, 14);
			((Control)label2).TabIndex = 60;
			((Control)label2).Text = "nT/mA";
			((Control)label3).AutoSize = true;
			((Control)label3).Location = new Point(538, 40);
			((Control)label3).Name = "label3";
			((Control)label3).Size = new Size(42, 14);
			((Control)label3).TabIndex = 61;
			((Control)label3).Text = "nT/mA";
			((ContainerControl)this).AutoScaleDimensions = new SizeF(7f, 14f);
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
			((Form)this).ClientSize = new Size(614, 289);
			((Control)this).Controls.Add((Control)(object)buttonCancel);
			((Control)this).Controls.Add((Control)(object)buttonOK);
			((Control)this).Controls.Add((Control)(object)groupBox2);
			((Control)this).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Form)this).FormBorderStyle = (FormBorderStyle)3;
			((Form)this).Margin = new Padding(4);
			((Form)this).MaximizeBox = false;
			((Form)this).MinimizeBox = false;
			((Control)this).Name = "FormParamSet";
			((Control)this).Text = "参数设置";
			((Form)this).Load += FormParamSet_Load;
			((Control)groupBox2).ResumeLayout(false);
			((Control)groupBox2).PerformLayout();
			((Control)this).ResumeLayout(false);
		}
	}
	public class FormSaveDirSet : Form
	{
		public string SavePath;

		public double SamplingInterval;

		private IContainer components;

		private GroupBox groupBox3;

		private TextBox textBoxSaveDir;

		private Button buttonSelSaveDir;

		private Button buttonCancel;

		private Button buttonOK;

		private GroupBox groupBox1;

		private TextBox textBoxFileName;

		private GroupBox groupBox2;

		private Label label1;

		private Label label3;

		private Label label2;

		private NumericUpDown numericUpDown1;

		public FormSaveDirSet()
		{
			InitializeComponent();
		}

		private void FormSaveDirSet_Load(object sender, EventArgs e)
		{
			((Control)textBoxSaveDir).Text = LocalSettingAccessor.DataSaveDir;
			((Control)textBoxFileName).Text = string.Format("{0}.txt", DateTime.Now.ToString("yyyyMMddHHmmss"));
		}

		private void buttonOK_Click(object sender, EventArgs e)
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			string text = ((Control)textBoxSaveDir).Text;
			if (!Directory.Exists(text))
			{
				MessageBox.Show("保存路径不存在！");
				return;
			}
			SavePath = $"{text}\\{((Control)textBoxFileName).Text}";
			if (File.Exists(SavePath))
			{
				MessageBox.Show("已存在同名的文件！");
				return;
			}
			try
			{
				using StreamWriter streamWriter = File.AppendText(SavePath);
				streamWriter.WriteLine("时间,x零场偏置,x复现电流,x复现磁场磁场值,y零场偏置,y复现电流,y复现磁场磁场值,z零场偏置,z复现电流,z复现磁场磁场值");
				streamWriter.Flush();
			}
			catch (Exception ex)
			{
				MessageBox.Show("请输入合法的文件名！\n" + ex.Message);
				return;
			}
			SamplingInterval = (double)numericUpDown1.Value;
			LocalSettingAccessor.DataSaveDir = ((Control)textBoxSaveDir).Text;
			((Form)this).DialogResult = (DialogResult)1;
			((Form)this).Close();
		}

		private void buttonCancel_Click(object sender, EventArgs e)
		{
			((Form)this).DialogResult = (DialogResult)2;
			((Form)this).Close();
		}

		private void buttonSelSaveDir_Click(object sender, EventArgs e)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			FolderBrowserDialog val = new FolderBrowserDialog();
			if (Directory.Exists(((Control)textBoxSaveDir).Text))
			{
				val.SelectedPath = ((Control)textBoxSaveDir).Text;
			}
			if ((int)((CommonDialog)val).ShowDialog() == 1)
			{
				((Control)textBoxSaveDir).Text = val.SelectedPath;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			((Form)this).Dispose(disposing);
		}

		private void InitializeComponent()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			//IL_0733: Unknown result type (might be due to invalid IL or missing references)
			//IL_073d: Expected O, but got Unknown
			//IL_0746: Unknown result type (might be due to invalid IL or missing references)
			groupBox3 = new GroupBox();
			textBoxSaveDir = new TextBox();
			buttonSelSaveDir = new Button();
			buttonCancel = new Button();
			buttonOK = new Button();
			groupBox1 = new GroupBox();
			label1 = new Label();
			textBoxFileName = new TextBox();
			groupBox2 = new GroupBox();
			label3 = new Label();
			label2 = new Label();
			numericUpDown1 = new NumericUpDown();
			((Control)groupBox3).SuspendLayout();
			((Control)groupBox1).SuspendLayout();
			((Control)groupBox2).SuspendLayout();
			((ISupportInitialize)numericUpDown1).BeginInit();
			((Control)this).SuspendLayout();
			((Control)groupBox3).Controls.Add((Control)(object)textBoxSaveDir);
			((Control)groupBox3).Controls.Add((Control)(object)buttonSelSaveDir);
			((Control)groupBox3).Location = new Point(26, 36);
			((Control)groupBox3).Name = "groupBox3";
			((Control)groupBox3).Size = new Size(563, 105);
			((Control)groupBox3).TabIndex = 61;
			groupBox3.TabStop = false;
			((Control)groupBox3).Text = "数据保存路径";
			((Control)textBoxSaveDir).Location = new Point(26, 40);
			((Control)textBoxSaveDir).Name = "textBoxSaveDir";
			((TextBoxBase)textBoxSaveDir).ReadOnly = true;
			((Control)textBoxSaveDir).Size = new Size(458, 23);
			((Control)textBoxSaveDir).TabIndex = 57;
			((Control)buttonSelSaveDir).Location = new Point(492, 34);
			((Control)buttonSelSaveDir).Name = "buttonSelSaveDir";
			((Control)buttonSelSaveDir).Size = new Size(44, 32);
			((Control)buttonSelSaveDir).TabIndex = 58;
			((Control)buttonSelSaveDir).Text = "...";
			((ButtonBase)buttonSelSaveDir).UseVisualStyleBackColor = true;
			((Control)buttonSelSaveDir).Click += buttonSelSaveDir_Click;
			((Control)buttonCancel).Location = new Point(477, 310);
			((Control)buttonCancel).Name = "buttonCancel";
			((Control)buttonCancel).Size = new Size(94, 28);
			((Control)buttonCancel).TabIndex = 63;
			((Control)buttonCancel).Text = "取消";
			((ButtonBase)buttonCancel).UseVisualStyleBackColor = true;
			((Control)buttonCancel).Click += buttonCancel_Click;
			((Control)buttonOK).Location = new Point(329, 310);
			((Control)buttonOK).Name = "buttonOK";
			((Control)buttonOK).Size = new Size(113, 28);
			((Control)buttonOK).TabIndex = 62;
			((Control)buttonOK).Text = "开始保存";
			((ButtonBase)buttonOK).UseVisualStyleBackColor = true;
			((Control)buttonOK).Click += buttonOK_Click;
			((Control)groupBox1).Controls.Add((Control)(object)label1);
			((Control)groupBox1).Controls.Add((Control)(object)textBoxFileName);
			((Control)groupBox1).Location = new Point(26, 182);
			((Control)groupBox1).Name = "groupBox1";
			((Control)groupBox1).Size = new Size(303, 84);
			((Control)groupBox1).TabIndex = 64;
			groupBox1.TabStop = false;
			((Control)groupBox1).Text = "设置保存文件名";
			((Control)label1).AutoSize = true;
			((Control)label1).Location = new Point(16, 37);
			((Control)label1).Name = "label1";
			((Control)label1).Size = new Size(91, 14);
			((Control)label1).TabIndex = 1;
			((Control)label1).Text = "保存文件名：";
			((Control)textBoxFileName).Location = new Point(112, 34);
			((Control)textBoxFileName).Name = "textBoxFileName";
			((Control)textBoxFileName).Size = new Size(168, 23);
			((Control)textBoxFileName).TabIndex = 0;
			((Control)groupBox2).Controls.Add((Control)(object)label3);
			((Control)groupBox2).Controls.Add((Control)(object)label2);
			((Control)groupBox2).Controls.Add((Control)(object)numericUpDown1);
			((Control)groupBox2).Location = new Point(346, 182);
			((Control)groupBox2).Name = "groupBox2";
			((Control)groupBox2).Size = new Size(242, 83);
			((Control)groupBox2).TabIndex = 65;
			groupBox2.TabStop = false;
			((Control)groupBox2).Text = "设置采样频率";
			((Control)groupBox2).Visible = false;
			((Control)label3).AutoSize = true;
			((Control)label3).Location = new Point(28, 39);
			((Control)label3).Name = "label3";
			((Control)label3).Size = new Size(77, 14);
			((Control)label3).TabIndex = 2;
			((Control)label3).Text = "采样频率：";
			((Control)label2).AutoSize = true;
			((Control)label2).Location = new Point(196, 39);
			((Control)label2).Name = "label2";
			((Control)label2).Size = new Size(14, 14);
			((Control)label2).TabIndex = 1;
			((Control)label2).Text = "s";
			numericUpDown1.DecimalPlaces = 1;
			numericUpDown1.Increment = new decimal(new int[4] { 1, 0, 0, 65536 });
			((Control)numericUpDown1).Location = new Point(111, 35);
			numericUpDown1.Maximum = new decimal(new int[4] { 60, 0, 0, 0 });
			numericUpDown1.Minimum = new decimal(new int[4] { 2, 0, 0, 65536 });
			((Control)numericUpDown1).Name = "numericUpDown1";
			((Control)numericUpDown1).Size = new Size(79, 23);
			((Control)numericUpDown1).TabIndex = 0;
			((UpDownBase)numericUpDown1).TextAlign = (HorizontalAlignment)2;
			numericUpDown1.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			((ContainerControl)this).AutoScaleDimensions = new SizeF(7f, 14f);
			((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
			((Form)this).ClientSize = new Size(614, 374);
			((Control)this).Controls.Add((Control)(object)groupBox2);
			((Control)this).Controls.Add((Control)(object)groupBox1);
			((Control)this).Controls.Add((Control)(object)buttonCancel);
			((Control)this).Controls.Add((Control)(object)buttonOK);
			((Control)this).Controls.Add((Control)(object)groupBox3);
			((Control)this).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
			((Form)this).FormBorderStyle = (FormBorderStyle)3;
			((Form)this).Margin = new Padding(4);
			((Form)this).MaximizeBox = false;
			((Form)this).MinimizeBox = false;
			((Control)this).Name = "FormSaveDirSet";
			((Control)this).Text = "记录数据";
			((Form)this).Load += FormSaveDirSet_Load;
			((Control)groupBox3).ResumeLayout(false);
			((Control)groupBox3).PerformLayout();
			((Control)groupBox1).ResumeLayout(false);
			((Control)groupBox1).PerformLayout();
			((Control)groupBox2).ResumeLayout(false);
			((Control)groupBox2).PerformLayout();
			((ISupportInitialize)numericUpDown1).EndInit();
			((Control)this).ResumeLayout(false);
		}
	}
	internal class LocalSettingAccessor
	{
		private static string XmlPath;

		private static XElement root;

		public static string DataSaveDir
		{
			get
			{
				return ((XContainer)root).Element(XName.op_Implicit("DataSaveDir")).Value;
			}
			set
			{
				((XContainer)root).Element(XName.op_Implicit("DataSaveDir")).Value = value;
				root.Save(XmlPath);
			}
		}

		static LocalSettingAccessor()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected O, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected O, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected O, but got Unknown
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Expected O, but got Unknown
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected O, but got Unknown
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Expected O, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Expected O, but got Unknown
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Expected O, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Expected O, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected O, but got Unknown
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Expected O, but got Unknown
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Expected O, but got Unknown
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Expected O, but got Unknown
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Expected O, but got Unknown
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Expected O, but got Unknown
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Expected O, but got Unknown
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Expected O, but got Unknown
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Expected O, but got Unknown
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Expected O, but got Unknown
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Expected O, but got Unknown
			XmlPath = AppDomain.CurrentDomain.BaseDirectory + "para.xml";
			if (!File.Exists(XmlPath))
			{
				string text = AppDomain.CurrentDomain.BaseDirectory + "Data";
				root = new XElement(XName.op_Implicit("Root"), new object[4]
				{
					(object)new XElement(XName.op_Implicit("Commports"), new object[3]
					{
						(object)new XElement(XName.op_Implicit("PortX"), new object[2]
						{
							(object)new XAttribute(XName.op_Implicit("Port"), (object)""),
							(object)new XAttribute(XName.op_Implicit("BaudRate"), (object)"9600")
						}),
						(object)new XElement(XName.op_Implicit("PortY"), new object[2]
						{
							(object)new XAttribute(XName.op_Implicit("Port"), (object)""),
							(object)new XAttribute(XName.op_Implicit("BaudRate"), (object)"9600")
						}),
						(object)new XElement(XName.op_Implicit("PortZ"), new object[2]
						{
							(object)new XAttribute(XName.op_Implicit("Port"), (object)""),
							(object)new XAttribute(XName.op_Implicit("BaudRate"), (object)"9600")
						})
					}),
					(object)new XElement(XName.op_Implicit("DataSaveDir"), (object)text),
					(object)new XElement(XName.op_Implicit("CoilConstant"), new object[3]
					{
						(object)new XAttribute(XName.op_Implicit("X"), (object)"1.0"),
						(object)new XAttribute(XName.op_Implicit("Y"), (object)"1.0"),
						(object)new XAttribute(XName.op_Implicit("Z"), (object)"1.0")
					}),
					(object)new XElement(XName.op_Implicit("ZeroOffset"), new object[3]
					{
						(object)new XAttribute(XName.op_Implicit("X"), (object)"0.0"),
						(object)new XAttribute(XName.op_Implicit("Y"), (object)"0.0"),
						(object)new XAttribute(XName.op_Implicit("Z"), (object)"0.0")
					})
				});
				root.Save(XmlPath);
			}
			else
			{
				root = XElement.Load(XmlPath);
			}
		}

		public static void ReadCommports(out string[] ports, out int[] baudRates)
		{
			ports = new string[3];
			baudRates = new int[3];
			IEnumerable<XElement> enumerable = ((XContainer)((XContainer)root).Element(XName.op_Implicit("Commports"))).Elements();
			if (enumerable.Count() != 3)
			{
				throw new Exception("配置文件读取错误！");
			}
			int num = 0;
			foreach (XElement item in enumerable)
			{
				ports[num] = item.Attribute(XName.op_Implicit("Port")).Value;
				baudRates[num] = int.Parse(item.Attribute(XName.op_Implicit("BaudRate")).Value);
				num++;
			}
		}

		public static void SaveCommports(string[] ports, int[] baudRates)
		{
			IEnumerable<XElement> enumerable = ((XContainer)((XContainer)root).Element(XName.op_Implicit("Commports"))).Elements();
			int num = 0;
			foreach (XElement item in enumerable)
			{
				item.Attribute(XName.op_Implicit("Port")).Value = ports[num];
				item.Attribute(XName.op_Implicit("BaudRate")).Value = baudRates[num].ToString();
				num++;
			}
			root.Save(XmlPath);
		}

		public static void ReadCoilConstant(out double coilConstantX, out double coilConstantY, out double coilConstantZ)
		{
			XElement val = ((XContainer)root).Element(XName.op_Implicit("CoilConstant"));
			coilConstantX = double.Parse(val.Attribute(XName.op_Implicit("X")).Value);
			coilConstantY = double.Parse(val.Attribute(XName.op_Implicit("Y")).Value);
			coilConstantZ = double.Parse(val.Attribute(XName.op_Implicit("Z")).Value);
		}

		public static void SaveCoilConstant(double coilConstantX, double coilConstantY, double coilConstantZ)
		{
			XElement obj = ((XContainer)root).Element(XName.op_Implicit("CoilConstant"));
			obj.Attribute(XName.op_Implicit("X")).Value = coilConstantX.ToString();
			obj.Attribute(XName.op_Implicit("Y")).Value = coilConstantY.ToString();
			obj.Attribute(XName.op_Implicit("Z")).Value = coilConstantZ.ToString();
			root.Save(XmlPath);
		}

		public static void ReadZeroOffset(out double zeroOffsetX, out double zeroOffsetY, out double zeroOffsetZ)
		{
			XElement val = ((XContainer)root).Element(XName.op_Implicit("ZeroOffset"));
			zeroOffsetX = double.Parse(val.Attribute(XName.op_Implicit("X")).Value);
			zeroOffsetY = double.Parse(val.Attribute(XName.op_Implicit("Y")).Value);
			zeroOffsetZ = double.Parse(val.Attribute(XName.op_Implicit("Z")).Value);
		}

		public static void SaveZeroOffset(double zeroOffsetX, double zeroOffsetY, double zeroOffsetZ)
		{
			XElement obj = ((XContainer)root).Element(XName.op_Implicit("ZeroOffset"));
			obj.Attribute(XName.op_Implicit("X")).Value = zeroOffsetX.ToString();
			obj.Attribute(XName.op_Implicit("Y")).Value = zeroOffsetY.ToString();
			obj.Attribute(XName.op_Implicit("Z")).Value = zeroOffsetZ.ToString();
			root.Save(XmlPath);
		}
	}
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			Application.ThreadException += UI_ThreadException;
			Application.SetUnhandledExceptionMode((UnhandledExceptionMode)2);
			AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run((Form)(object)new FormMain());
		}

		private static void UI_ThreadException(object sender, ThreadExceptionEventArgs t)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				ErrorLogger.Write(t.Exception.ToString());
			}
			catch
			{
				try
				{
					MessageBox.Show("不可恢复的Windows窗体异常，请截图保存错误信息并联系管理员！\r\n错误信息：\r\n" + t.Exception.ToString(), "错误");
				}
				finally
				{
					Application.Exit();
				}
			}
		}

		private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				ErrorLogger.Write(e.ExceptionObject.ToString());
			}
			catch
			{
				try
				{
					MessageBox.Show("不可恢复的非Windows窗体异常，请截图保存错误信息并联系管理员！\r\n错误信息：\r\n" + e.ExceptionObject.ToString(), "错误");
				}
				finally
				{
					Application.Exit();
				}
			}
		}
	}
}
namespace SimplePowerController.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (resourceMan == null)
				{
					resourceMan = new ResourceManager("SimplePowerController.Properties.Resources", typeof(Resources).Assembly);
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

		internal static Bitmap 保存 => (Bitmap)ResourceManager.GetObject("保存", resourceCulture);

		internal static Bitmap 断开连接 => (Bitmap)ResourceManager.GetObject("断开连接", resourceCulture);

		internal static Bitmap 灰灯 => (Bitmap)ResourceManager.GetObject("灰灯", resourceCulture);

		internal static Bitmap 红灯 => (Bitmap)ResourceManager.GetObject("红灯", resourceCulture);

		internal static Bitmap 绿灯 => (Bitmap)ResourceManager.GetObject("绿灯", resourceCulture);

		internal static Bitmap 连接 => (Bitmap)ResourceManager.GetObject("连接", resourceCulture);

		internal static Bitmap 透明灯 => (Bitmap)ResourceManager.GetObject("透明灯", resourceCulture);

		internal Resources()
		{
		}
	}
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)(object)SettingsBase.Synchronized((SettingsBase)(object)new Settings());

		public static Settings Default => defaultInstance;
	}
}
You are not using the latest version of the tool, please update.
Latest version is '10.0.1.8346' (yours is '8.2.0.7535-95108c96')
