using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Management;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class LoginForm1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[AccessedThroughProperty("LogoPictureBox")]
	private PictureBox _LogoPictureBox;

	[AccessedThroughProperty("UsernameLabel")]
	private Label _UsernameLabel;

	[AccessedThroughProperty("PasswordLabel")]
	private Label _PasswordLabel;

	[AccessedThroughProperty("UsernameTextBox")]
	private TextBox _UsernameTextBox;

	[AccessedThroughProperty("PasswordTextBox")]
	private TextBox _PasswordTextBox;

	[AccessedThroughProperty("OK")]
	private Button _OK;

	[AccessedThroughProperty("Cancel")]
	private Button _Cancel;

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("txtMaxLogCode")]
	private TextBox _txtMaxLogCode;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("HDNO")]
	private TextBox _HDNO;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtClientName")]
	private TextBox _txtClientName;

	[AccessedThroughProperty("txtClientCode")]
	private TextBox _txtClientCode;

	[AccessedThroughProperty("txtProductVersion")]
	private TextBox _txtProductVersion;

	[AccessedThroughProperty("mtxtTestDate")]
	private MaskedTextBox _mtxtTestDate;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	internal virtual PictureBox LogoPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _LogoPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LogoPictureBox = value;
		}
	}

	internal virtual Label UsernameLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _UsernameLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UsernameLabel = value;
		}
	}

	internal virtual Label PasswordLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasswordLabel = value;
		}
	}

	internal virtual TextBox UsernameTextBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _UsernameTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UsernameTextBox = value;
		}
	}

	internal virtual TextBox PasswordTextBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasswordTextBox = value;
		}
	}

	internal virtual Button OK
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OK_Click;
			if (_OK != null)
			{
				_OK.Click -= value2;
			}
			_OK = value;
			if (_OK != null)
			{
				_OK.Click += value2;
			}
		}
	}

	internal virtual Button Cancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _Cancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Cancel_Click;
			if (_Cancel != null)
			{
				_Cancel.Click -= value2;
			}
			_Cancel = value;
			if (_Cancel != null)
			{
				_Cancel.Click += value2;
			}
		}
	}

	internal virtual DataGridView DataGridView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView1 = value;
		}
	}

	internal virtual TextBox txtMaxLogCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaxLogCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaxLogCode = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual TextBox HDNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _HDNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HDNO = value;
		}
	}

	internal virtual DataGridView DataGridView2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView2 = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual TextBox txtClientName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClientName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClientName = value;
		}
	}

	internal virtual TextBox txtClientCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClientCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClientCode = value;
		}
	}

	internal virtual TextBox txtProductVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductVersion = value;
		}
	}

	internal virtual MaskedTextBox mtxtTestDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtTestDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtTestDate = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	[DebuggerNonUserCode]
	public LoginForm1()
	{
		base.Load += LoginForm1_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.LoginForm1));
		this.LogoPictureBox = new System.Windows.Forms.PictureBox();
		this.UsernameLabel = new System.Windows.Forms.Label();
		this.PasswordLabel = new System.Windows.Forms.Label();
		this.UsernameTextBox = new System.Windows.Forms.TextBox();
		this.PasswordTextBox = new System.Windows.Forms.TextBox();
		this.OK = new System.Windows.Forms.Button();
		this.Cancel = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.txtMaxLogCode = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.mtxtTestDate = new System.Windows.Forms.MaskedTextBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.HDNO = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.txtClientName = new System.Windows.Forms.TextBox();
		this.txtClientCode = new System.Windows.Forms.TextBox();
		this.txtProductVersion = new System.Windows.Forms.TextBox();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.LogoPictureBox.Image = (System.Drawing.Image)resources.GetObject("LogoPictureBox.Image");
		System.Windows.Forms.PictureBox logoPictureBox = this.LogoPictureBox;
		System.Drawing.Point location = new System.Drawing.Point(1, 1);
		logoPictureBox.Location = location;
		this.LogoPictureBox.Name = "LogoPictureBox";
		System.Windows.Forms.PictureBox logoPictureBox2 = this.LogoPictureBox;
		System.Drawing.Size size = new System.Drawing.Size(165, 193);
		logoPictureBox2.Size = size;
		this.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.LogoPictureBox.TabIndex = 0;
		this.LogoPictureBox.TabStop = false;
		this.UsernameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label usernameLabel = this.UsernameLabel;
		location = new System.Drawing.Point(173, 31);
		usernameLabel.Location = location;
		this.UsernameLabel.Name = "UsernameLabel";
		System.Windows.Forms.Label usernameLabel2 = this.UsernameLabel;
		size = new System.Drawing.Size(220, 23);
		usernameLabel2.Size = size;
		this.UsernameLabel.TabIndex = 15;
		this.UsernameLabel.Text = "&User name";
		this.UsernameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PasswordLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label passwordLabel = this.PasswordLabel;
		location = new System.Drawing.Point(173, 88);
		passwordLabel.Location = location;
		this.PasswordLabel.Name = "PasswordLabel";
		System.Windows.Forms.Label passwordLabel2 = this.PasswordLabel;
		size = new System.Drawing.Size(220, 23);
		passwordLabel2.Size = size;
		this.PasswordLabel.TabIndex = 20;
		this.PasswordLabel.Text = "&Password";
		this.PasswordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.UsernameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox usernameTextBox = this.UsernameTextBox;
		location = new System.Drawing.Point(175, 51);
		usernameTextBox.Location = location;
		this.UsernameTextBox.MaxLength = 80;
		this.UsernameTextBox.Name = "UsernameTextBox";
		System.Windows.Forms.TextBox usernameTextBox2 = this.UsernameTextBox;
		size = new System.Drawing.Size(220, 22);
		usernameTextBox2.Size = size;
		this.UsernameTextBox.TabIndex = 0;
		this.PasswordTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox passwordTextBox = this.PasswordTextBox;
		location = new System.Drawing.Point(175, 108);
		passwordTextBox.Location = location;
		this.PasswordTextBox.MaxLength = 25;
		this.PasswordTextBox.Name = "PasswordTextBox";
		this.PasswordTextBox.PasswordChar = '*';
		System.Windows.Forms.TextBox passwordTextBox2 = this.PasswordTextBox;
		size = new System.Drawing.Size(220, 22);
		passwordTextBox2.Size = size;
		this.PasswordTextBox.TabIndex = 1;
		System.Windows.Forms.Button oK = this.OK;
		location = new System.Drawing.Point(198, 161);
		oK.Location = location;
		this.OK.Name = "OK";
		System.Windows.Forms.Button oK2 = this.OK;
		size = new System.Drawing.Size(97, 23);
		oK2.Size = size;
		this.OK.TabIndex = 2;
		this.OK.Text = "&OK";
		this.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button cancel = this.Cancel;
		location = new System.Drawing.Point(301, 161);
		cancel.Location = location;
		this.Cancel.Name = "Cancel";
		System.Windows.Forms.Button cancel2 = this.Cancel;
		size = new System.Drawing.Size(94, 23);
		cancel2.Size = size;
		this.Cancel.TabIndex = 3;
		this.Cancel.Text = "&Cancel";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 114);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(89, 80);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 6;
		this.DataGridView1.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtMaxLogCode;
		location = new System.Drawing.Point(173, 1);
		textBox.Location = location;
		this.txtMaxLogCode.Name = "txtMaxLogCode";
		System.Windows.Forms.TextBox textBox2 = this.txtMaxLogCode;
		size = new System.Drawing.Size(220, 20);
		textBox2.Size = size;
		this.txtMaxLogCode.TabIndex = 7;
		this.txtMaxLogCode.TabStop = false;
		this.txtMaxLogCode.Visible = false;
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label6.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(107, 53);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(348, 15);
		label2.Size = size;
		this.Label6.TabIndex = 81;
		this.Label6.Text = "9869045370 / 9969507742 Email ID : maulisoftware07@gmail.com";
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label5.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(32, 38);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(530, 15);
		label4.Size = size;
		this.Label5.TabIndex = 80;
		this.Label5.Text = "379/D-43(Part-2), Sugam Co-op. Hsg. Soc. Ltd, Sector-3, Charkop, Kandiwali (W), Mumbai - 400 067.";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label3.Font = new System.Drawing.Font("Times New Roman", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(101, 15);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(392, 24);
		label6.Size = size;
		this.Label3.TabIndex = 79;
		this.Label3.Text = "MAULI SOFTWARE && ACCOUNTS LLP";
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label1.Font = new System.Drawing.Font("Times New Roman", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(181, 11);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(232, 26);
		label8.Size = size;
		this.Label1.TabIndex = 76;
		this.Label1.Text = "MAULI SOFTWARE";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label2.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(5, 468);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(146, 13);
		label10.Size = size;
		this.Label2.TabIndex = 77;
		this.Label2.Text = "Developed &&  Marketed by ";
		this.Panel1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.mtxtTestDate);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(-1, 26);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(597, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 82;
		this.mtxtTestDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtTestDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtTestDate;
		location = new System.Drawing.Point(267, 13);
		maskedTextBox.Location = location;
		this.mtxtTestDate.Mask = "00/00/0000";
		this.mtxtTestDate.Name = "mtxtTestDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtTestDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtTestDate.TabIndex = 87;
		this.mtxtTestDate.Text = "01042014";
		this.mtxtTestDate.ValidatingType = typeof(System.DateTime);
		this.Panel2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel2.Controls.Add(this.Label6);
		this.Panel2.Controls.Add(this.Label3);
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(0, 465);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(595, 79);
		panel4.Size = size;
		this.Panel2.TabIndex = 83;
		this.Panel3.BackColor = System.Drawing.SystemColors.Control;
		this.Panel3.Controls.Add(this.txtMaxLogCode);
		this.Panel3.Controls.Add(this.Cancel);
		this.Panel3.Controls.Add(this.OK);
		this.Panel3.Controls.Add(this.PasswordTextBox);
		this.Panel3.Controls.Add(this.UsernameTextBox);
		this.Panel3.Controls.Add(this.PasswordLabel);
		this.Panel3.Controls.Add(this.UsernameLabel);
		this.Panel3.Controls.Add(this.LogoPictureBox);
		this.Panel3.Controls.Add(this.GroupBox1);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(90, 165);
		panel5.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel6 = this.Panel3;
		size = new System.Drawing.Size(414, 195);
		panel6.Size = size;
		this.Panel3.TabIndex = 84;
		this.GroupBox1.Controls.Add(this.HDNO);
		this.GroupBox1.Controls.Add(this.DataGridView2);
		this.GroupBox1.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(34, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(102, 165);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 86;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "GroupBox1";
		System.Windows.Forms.TextBox hDNO = this.HDNO;
		location = new System.Drawing.Point(6, 19);
		hDNO.Location = location;
		this.HDNO.Name = "HDNO";
		System.Windows.Forms.TextBox hDNO2 = this.HDNO;
		size = new System.Drawing.Size(89, 20);
		hDNO2.Size = size;
		this.HDNO.TabIndex = 8;
		this.HDNO.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 45);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(89, 63);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 85;
		this.txtClientName.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.txtClientName.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtClientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtClientName.ForeColor = System.Drawing.Color.Gold;
		System.Windows.Forms.TextBox textBox3 = this.txtClientName;
		location = new System.Drawing.Point(91, 376);
		textBox3.Location = location;
		this.txtClientName.Name = "txtClientName";
		System.Windows.Forms.TextBox textBox4 = this.txtClientName;
		size = new System.Drawing.Size(413, 22);
		textBox4.Size = size;
		this.txtClientName.TabIndex = 90;
		this.txtClientName.TabStop = false;
		this.txtClientName.Text = "DEMO";
		this.txtClientName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtClientCode.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.txtClientCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtClientCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtClientCode.ForeColor = System.Drawing.Color.Gold;
		System.Windows.Forms.TextBox textBox5 = this.txtClientCode;
		location = new System.Drawing.Point(89, 408);
		textBox5.Location = location;
		this.txtClientCode.Name = "txtClientCode";
		System.Windows.Forms.TextBox textBox6 = this.txtClientCode;
		size = new System.Drawing.Size(413, 22);
		textBox6.Size = size;
		this.txtClientCode.TabIndex = 91;
		this.txtClientCode.TabStop = false;
		this.txtClientCode.Text = "00000";
		this.txtClientCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtProductVersion.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.txtProductVersion.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtProductVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtProductVersion.ForeColor = System.Drawing.Color.Gold;
		System.Windows.Forms.TextBox textBox7 = this.txtProductVersion;
		location = new System.Drawing.Point(89, 436);
		textBox7.Location = location;
		this.txtProductVersion.Name = "txtProductVersion";
		System.Windows.Forms.TextBox textBox8 = this.txtProductVersion;
		size = new System.Drawing.Size(413, 22);
		textBox8.Size = size;
		this.txtProductVersion.TabIndex = 92;
		this.txtProductVersion.TabStop = false;
		this.txtProductVersion.Text = "Version : 2024.25";
		this.txtProductVersion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtProductVersion.Visible = false;
		this.TextBox1.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.TextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TextBox1.ForeColor = System.Drawing.Color.Gold;
		System.Windows.Forms.TextBox textBox9 = this.TextBox1;
		location = new System.Drawing.Point(464, 436);
		textBox9.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox10 = this.TextBox1;
		size = new System.Drawing.Size(118, 22);
		textBox10.Size = size;
		this.TextBox1.TabIndex = 93;
		this.TextBox1.Text = "(Statutory)";
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TextBox1.Visible = false;
		this.AcceptButton = this.OK;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.CancelButton = this.Cancel;
		size = new System.Drawing.Size(594, 568);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TextBox1);
		this.Controls.Add(this.txtProductVersion);
		this.Controls.Add(this.txtClientCode);
		this.Controls.Add(this.txtClientName);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "LoginForm1";
		this.ShowIcon = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "LoginForm1";
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OK_Click(object sender, EventArgs e)
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		Constant.loginStatus = "N";
		checked
		{
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if ((Operators.CompareString(UsernameTextBox.Text, DataGridView1.Rows[num2].Cells[1].Value.ToString(), false) == 0) & (Operators.CompareString(PasswordTextBox.Text, DataGridView1.Rows[num2].Cells[2].Value.ToString(), false) == 0))
				{
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[3].Value.ToString(), "ADMIN", false) == 0)
					{
						Constant.loginStatus = "A";
						Constant.loginLevel = DataGridView1.Rows[num2].Cells[4].Value.ToString();
					}
					else
					{
						Constant.loginStatus = "U";
						Constant.loginLevel = DataGridView1.Rows[num2].Cells[4].Value.ToString();
					}
					Constant.loginUser = UsernameTextBox.Text;
					Constant.loginPassword = PasswordTextBox.Text;
				}
				num2++;
			}
			if ((Operators.CompareString(Constant.loginStatus, "U", false) == 0) | (Operators.CompareString(Constant.loginStatus, "A", false) == 0))
			{
				Close();
				MyProject.Forms.frmPath.MdiParent = MyProject.Forms.frmMenu;
				MyProject.Forms.frmPath.StartPosition = FormStartPosition.CenterScreen;
				MyProject.Forms.frmPath.Show();
			}
			else
			{
				Interaction.MsgBox((object)"Sorry... Wrong User Name or Password Try again", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void Cancel_Click(object sender, EventArgs e)
	{
		Close();
		MyProject.Forms.frmMenu.Close();
	}

	private void LoginForm1_Load(object sender, EventArgs e)
	{
		txtClientCode.Text = Constant.SoftSrno.Trim();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_LogicalDisk WHERE DeviceID = 'C:'");
		foreach (ManagementObject item in managementObjectSearcher.Get())
		{
			HDNO.Text = item["VolumeSerialNumber"].ToString();
		}
		CheckDateValid();
		CheckValid();
		GetFillGrid();
		mtxtTestDate.Visible = false;
	}

	public DataSet CheckValid()
	{
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		string text = "1";
		OleDbConnection oleDbConnection = new OleDbConnection(Constant.CnString4);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select * from SSys order by ID asc", oleDbConnection);
		DataTable dataTable = new DataTable("Ssys");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		checked
		{
			int num = DataGridView2.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value)) < 25.0)
				{
					text = Conversions.ToString(0);
					Constant.SoftSrno = "00000";
					Constant.Clientcode = "00000";
					Constant.vCliName = "DEMO SOFTWARE";
					txtClientName.Text = "DEMO SOFTWARE";
					txtClientCode.Text = "Attampt : " + DataGridView2.Rows[num2].Cells[4].Value.ToString() + " Times";
					string cmdText = "update SSys set ABR = " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value)) + 1.0) + " where ID =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				else
				{
					if (Operators.CompareString(HDNO.Text.Trim(), DataGridView2.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0)
					{
						text = Conversions.ToString(0);
						Constant.SoftSrno = DataGridView2.Rows[num2].Cells[2].Value.ToString();
						Constant.Clientcode = DataGridView2.Rows[num2].Cells[2].Value.ToString();
						Constant.vCliName = DataGridView2.Rows[num2].Cells[3].Value.ToString();
						Constant.ClientHDNO = DataGridView2.Rows[num2].Cells[1].Value.ToString();
						Constant.ClientMobile = DataGridView2.Rows[num2].Cells[5].Value.ToString();
						Constant.ClientEmail = DataGridView2.Rows[num2].Cells[6].Value.ToString();
						Constant.ClientAddress = DataGridView2.Rows[num2].Cells[10].Value.ToString();
						Constant.ClientAMCEnd = DataGridView2.Rows[num2].Cells[9].Value.ToString();
						Constant.SoftType = DataGridView2.Rows[num2].Cells[12].Value.ToString();
						txtClientCode.Text = "Sr.No. : " + DataGridView2.Rows[num2].Cells[2].Value.ToString();
						txtClientName.Text = "For : " + DataGridView2.Rows[num2].Cells[3].Value.ToString();
						object value = DataGridView2.Rows[num2].Cells[9].Value;
						object[] array = new object[1] { DateAndTime.Today };
						bool[] array2 = new bool[1] { true };
						object obj = NewLateBinding.LateGet(value, (Type)null, "Subtract", array, (string[])null, (Type[])null, array2);
						if (array2[0])
						{
							DateAndTime.Today = (DateTime)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DateTime));
						}
						int num5 = Conversions.ToInteger(Conversions.ToString(NewLateBinding.LateGet(obj, (Type)null, "Days", new object[0], (string[])null, (Type[])null, (bool[])null)));
						if ((Conversion.Val((object)num5) <= 15.0) & (Conversion.Val((object)num5) > 0.0))
						{
							Interaction.MsgBox((object)("Service period will be expired within " + Conversion.Str((object)num5) + " days, Please renew the AMC along with full payment, to avail further services."), (MsgBoxStyle)0, (object)null);
						}
						if ((Conversion.Val((object)num5) < 0.0) & (Conversion.Val((object)num5) > -30.0))
						{
							Interaction.MsgBox(Operators.AddObject(Operators.AddObject((object)"Service period was expired on ", DataGridView2.Rows[num2].Cells[9].Value), (object)", Please renew the AMC along with full payment at the earliest, to avail further services"), (MsgBoxStyle)0, (object)null);
						}
						if (Conversion.Val((object)num5) < -30.0)
						{
							Interaction.MsgBox((object)"Your service related this software was terminated, to avail any service please contact MAULI SOFTWARE & ACCOUNTS LLP", (MsgBoxStyle)0, (object)null);
						}
					}
					if (Conversion.Val(DataGridView2.Rows[num2].Cells[12].Value.ToString().Trim()) >= 5.0)
					{
						text = "1";
					}
				}
				num2++;
			}
			if (Operators.CompareString(text, "1", false) == 0)
			{
				Interaction.MsgBox((object)"SOFTWARE UNREGISTERED, FOR REGISTRATION DETAILS CONTACT : 9869045370 / 9969507742", (MsgBoxStyle)0, (object)"!!! MAULI SOFTWARE & ACCOUNTS LLP !!!");
				oleDbConnection.Close();
				Application.Exit();
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(Constant.CnString3);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select * from SoftUser order by LogID asc", oleDbConnection);
		DataTable dataTable = new DataTable("SoftUser");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[0].HeaderText = "LoginId";
		DataGridView1.Columns[1].HeaderText = "User Name";
		DataGridView1.Columns[2].HeaderText = "Password";
		DataGridView1.Columns[3].HeaderText = "Type";
		DataGridView1.Columns[0].Width = 50;
		DataGridView1.Columns[1].Width = 100;
		DataGridView1.Columns[2].Width = 100;
		DataGridView1.Columns[3].Width = 100;
		DataGridView1.AllowUserToAddRows = false;
		if (DataGridView1.RowCount != 0)
		{
			OK.Enabled = true;
		}
		else
		{
			OK.Enabled = false;
		}
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet CheckDateValid()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if ((double)DateAndTime.Month(Conversions.ToDate(mtxtTestDate.Text.Trim())) != Conversions.ToDouble("4"))
		{
			Interaction.MsgBox((object)"Please Change Date Fromat From Reginal Setting As United Kingdom", (MsgBoxStyle)0, (object)"!!! MAULI SOFTWARE & ACCOUNTS LLP !!!");
			Application.Exit();
		}
		DataSet result = default(DataSet);
		return result;
	}
}
