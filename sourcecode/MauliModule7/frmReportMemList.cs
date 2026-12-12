using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MauliModule7.My;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportMemList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb8")]
	private RadioButton _rb8;

	[AccessedThroughProperty("rb7")]
	private RadioButton _rb7;

	[AccessedThroughProperty("lblMemTo")]
	private Label _lblMemTo;

	[AccessedThroughProperty("lblMemForm")]
	private Label _lblMemForm;

	[AccessedThroughProperty("GrpHide")]
	private GroupBox _GrpHide;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	[AccessedThroughProperty("rb6")]
	private RadioButton _rb6;

	[AccessedThroughProperty("cmbBalanceType")]
	private ComboBox _cmbBalanceType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbListType")]
	private ComboBox _cmbListType;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	private int rk;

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

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
			}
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

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual RadioButton rb4
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb4 = value;
		}
	}

	internal virtual RadioButton rb3
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb3 = value;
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

	internal virtual RadioButton rb8
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb8_Click;
			if (_rb8 != null)
			{
				_rb8.Click -= value2;
			}
			_rb8 = value;
			if (_rb8 != null)
			{
				_rb8.Click += value2;
			}
		}
	}

	internal virtual RadioButton rb7
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb7_Click;
			if (_rb7 != null)
			{
				_rb7.Click -= value2;
			}
			_rb7 = value;
			if (_rb7 != null)
			{
				_rb7.Click += value2;
			}
		}
	}

	internal virtual Label lblMemTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemTo = value;
		}
	}

	internal virtual Label lblMemForm
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemForm = value;
		}
	}

	internal virtual GroupBox GrpHide
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpHide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpHide = value;
		}
	}

	internal virtual DataGridView DataGridView3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView3 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual RadioButton rb5
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb5_Click;
			if (_rb5 != null)
			{
				_rb5.Click -= value2;
			}
			_rb5 = value;
			if (_rb5 != null)
			{
				_rb5.Click += value2;
			}
		}
	}

	internal virtual RadioButton rb6
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb6_Click;
			if (_rb6 != null)
			{
				_rb6.Click -= value2;
			}
			_rb6 = value;
			if (_rb6 != null)
			{
				_rb6.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbBalanceType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBalanceType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbBalanceType_SelectedIndexChanged;
			if (_cmbBalanceType != null)
			{
				_cmbBalanceType.SelectedIndexChanged -= value2;
			}
			_cmbBalanceType = value;
			if (_cmbBalanceType != null)
			{
				_cmbBalanceType.SelectedIndexChanged += value2;
			}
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

	internal virtual ComboBox cmbListType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbListType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbListType = value;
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

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual MaskedTextBox mtxtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtDate_Validated;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated -= value2;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated += value2;
			}
		}
	}

	internal virtual Label lblDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateTo = value;
		}
	}

	internal virtual ComboBox cmbZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbZero = value;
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

	[DebuggerNonUserCode]
	public frmReportMemList()
	{
		base.Load += frmReportMemList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemList));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb8 = new System.Windows.Forms.RadioButton();
		this.rb7 = new System.Windows.Forms.RadioButton();
		this.lblMemForm = new System.Windows.Forms.Label();
		this.lblMemTo = new System.Windows.Forms.Label();
		this.GrpHide = new System.Windows.Forms.GroupBox();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.rb6 = new System.Windows.Forms.RadioButton();
		this.cmbBalanceType = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbListType = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GrpHide.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(10, 62);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 5;
		this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(111, 321);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 8;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(9, 35);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 14);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 9;
		this.GroupBox4.Controls.Add(this.rb4);
		this.GroupBox4.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(66, 251);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(188, 42);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 6;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Balance Type";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(101, 17);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(57, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 1;
		this.rb4.TabStop = true;
		this.rb4.Text = "Details";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb3;
		location = new System.Drawing.Point(16, 17);
		radioButton3.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton4 = this.rb3;
		size = new System.Drawing.Size(68, 17);
		radioButton4.Size = size;
		this.rb3.TabIndex = 0;
		this.rb3.TabStop = true;
		this.rb3.Text = "Summary";
		this.rb3.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.rb8);
		this.GroupBox1.Controls.Add(this.rb7);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(66, 132);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(188, 48);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.rb8.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb8;
		location = new System.Drawing.Point(101, 19);
		radioButton5.Location = location;
		this.rb8.Name = "rb8";
		System.Windows.Forms.RadioButton radioButton6 = this.rb8;
		size = new System.Drawing.Size(67, 17);
		radioButton6.Size = size;
		this.rb8.TabIndex = 1;
		this.rb8.TabStop = true;
		this.rb8.Text = "Selected";
		this.rb8.UseVisualStyleBackColor = true;
		this.rb7.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb7;
		location = new System.Drawing.Point(19, 19);
		radioButton7.Location = location;
		this.rb7.Name = "rb7";
		System.Windows.Forms.RadioButton radioButton8 = this.rb7;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.rb7.TabIndex = 0;
		this.rb7.TabStop = true;
		this.rb7.Text = "All";
		this.rb7.UseVisualStyleBackColor = true;
		this.lblMemForm.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMemForm;
		location = new System.Drawing.Point(6, 19);
		label.Location = location;
		this.lblMemForm.Name = "lblMemForm";
		System.Windows.Forms.Label label2 = this.lblMemForm;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblMemForm.TabIndex = 2;
		this.lblMemForm.Text = "0";
		this.lblMemTo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMemTo;
		location = new System.Drawing.Point(6, 59);
		label3.Location = location;
		this.lblMemTo.Name = "lblMemTo";
		System.Windows.Forms.Label label4 = this.lblMemTo;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblMemTo.TabIndex = 3;
		this.lblMemTo.Text = "0";
		this.GrpHide.Controls.Add(this.lblDateTo);
		this.GrpHide.Controls.Add(this.lblMemForm);
		this.GrpHide.Controls.Add(this.lblMemTo);
		this.GrpHide.Controls.Add(this.DataGridView2);
		this.GrpHide.Controls.Add(this.DataGridView1);
		this.GrpHide.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox grpHide = this.GrpHide;
		location = new System.Drawing.Point(279, 12);
		grpHide.Location = location;
		this.GrpHide.Name = "GrpHide";
		System.Windows.Forms.GroupBox grpHide2 = this.GrpHide;
		size = new System.Drawing.Size(26, 224);
		grpHide2.Size = size;
		this.GrpHide.TabIndex = 10;
		this.GrpHide.TabStop = false;
		this.GrpHide.Text = "GroupBox3";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDateTo;
		location = new System.Drawing.Point(0, 168);
		label5.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label6 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.lblDateTo.TabIndex = 4;
		this.lblDateTo.Text = "Label3";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(9, 110);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 11;
		this.GroupBox3.Controls.Add(this.rb5);
		this.GroupBox3.Controls.Add(this.rb6);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(66, 191);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(188, 48);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 5;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Amount Range";
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb5;
		location = new System.Drawing.Point(16, 19);
		radioButton9.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton10 = this.rb5;
		size = new System.Drawing.Size(36, 17);
		radioButton10.Size = size;
		this.rb5.TabIndex = 1;
		this.rb5.TabStop = true;
		this.rb5.Text = "All";
		this.rb5.UseVisualStyleBackColor = true;
		this.rb6.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rb6;
		location = new System.Drawing.Point(101, 19);
		radioButton11.Location = location;
		this.rb6.Name = "rb6";
		System.Windows.Forms.RadioButton radioButton12 = this.rb6;
		size = new System.Drawing.Size(67, 17);
		radioButton12.Size = size;
		this.rb6.TabIndex = 0;
		this.rb6.TabStop = true;
		this.rb6.Text = "Selected";
		this.rb6.UseVisualStyleBackColor = true;
		this.cmbBalanceType.FormattingEnabled = true;
		this.cmbBalanceType.Items.AddRange(new object[2] { "Opening", "Running" });
		System.Windows.Forms.ComboBox comboBox = this.cmbBalanceType;
		location = new System.Drawing.Point(133, 49);
		comboBox.Location = location;
		this.cmbBalanceType.Name = "cmbBalanceType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbBalanceType;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbBalanceType.TabIndex = 1;
		this.cmbBalanceType.Text = "Opening";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(63, 54);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(64, 13);
		label8.Size = size;
		this.Label1.TabIndex = 13;
		this.Label1.Text = "Member List";
		this.cmbListType.FormattingEnabled = true;
		this.cmbListType.Items.AddRange(new object[2] { "Code Wise", "Bldg. Wise" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbListType;
		location = new System.Drawing.Point(133, 16);
		comboBox3.Location = location;
		this.cmbListType.Name = "cmbListType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbListType;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.cmbListType.TabIndex = 0;
		this.cmbListType.Text = "Code Wise";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(63, 19);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(50, 13);
		label10.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "List Type";
		this.GroupBox2.Controls.Add(this.mtxtDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(64, 84);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(190, 42);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "As On";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(69, 12);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 3;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbZero;
		location = new System.Drawing.Point(167, 299);
		comboBox5.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbZero;
		size = new System.Drawing.Size(57, 21);
		comboBox6.Size = size;
		this.cmbZero.TabIndex = 7;
		this.cmbZero.Text = "No";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(79, 302);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(80, 13);
		label12.Size = size;
		this.Label3.TabIndex = 18;
		this.Label3.Text = "Show Zero Bal.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.cmbZero);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbListType);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbBalanceType);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GrpHide);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.btnPrint);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Outstanding List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GrpHide.ResumeLayout(false);
		this.GrpHide.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportMemList_Load(object sender, EventArgs e)
	{
		GrpHide.Visible = false;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
		cmbListType.Text = "Code Wise";
		Constant.NumberRangeFrom = -999999999;
		Constant.NumberRangeto = 999999999;
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		rb3.Checked = true;
		rb5.Checked = true;
		rb7.Checked = true;
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		GetFillGrid1();
		GetFillGrid();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2.Columns.Add("C7");
		dataTable2.Columns.Add("C8");
		dataTable2.Columns.Add("C9");
		dataTable2.Columns.Add("C10");
		dataTable2.Columns.Add("C11");
		dataTable2.Columns.Add("C12");
		dataTable2.Columns.Add("C13");
		dataTable2.Columns.Add("C14");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (rb3.Checked)
		{
			if (Operators.CompareString(cmbListType.Text, "Bldg. Wise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportMemberOsListBldgWiseSummary();
			}
			if (Operators.CompareString(cmbListType.Text, "Code Wise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportMemberOsList();
			}
		}
		if (rb4.Checked)
		{
			if (Operators.CompareString(cmbListType.Text, "Bldg. Wise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportMemberOsListBldgWiseDetail();
			}
			if (Operators.CompareString(cmbListType.Text, "Code Wise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportMemberOsListCodewiseDetail();
			}
		}
		string text = default(string);
		if (Operators.CompareString(cmbBalanceType.Text, "Opening", false) == 0)
		{
			text = "Member's Opening Balance ";
		}
		if (Operators.CompareString(cmbBalanceType.Text, "Running", false) == 0)
		{
			text = "Member's Balance As on ";
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		if (Operators.CompareString(cmbBalanceType.Text, "Opening", false) == 0)
		{
			val.SetParameterValue("PeriodDateTo", (object)"");
		}
		if (Operators.CompareString(cmbBalanceType.Text, "Running", false) == 0)
		{
			val.SetParameterValue("PeriodDateTo", (object)mtxtDate.Text);
		}
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("ListType", (object)cmbListType.Text);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		GrpHide.Visible = false;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
		cmbListType.Text = "Code Wise";
		Constant.NumberRangeFrom = -999999999;
		Constant.NumberRangeto = 999999999;
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		rb3.Checked = true;
		rb5.Checked = true;
		rb7.Checked = true;
	}

	public DataSet GetFillGrid()
	{
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.ColumnCount = 15;
		DataGridView1.RowCount = 0;
		rk = 0;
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
				if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)(Operators.CompareString(cmbBalanceType.Text, "Opening", false) == 0), Operators.CompareObjectGreaterEqual(Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value), (object)Constant.NumberRangeFrom, false)), Operators.CompareObjectLess(Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value), (object)Constant.NumberRangeto, false))))
				{
					if (Operators.CompareString(cmbZero.Text, "Yes", false) == 0)
					{
						DataGridView1.Rows.Add();
						DataGridView1.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
						DataGridView1.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
						DataGridView1.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
						DataGridView1.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
						DataGridView1.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
						DataGridView1.Rows[rk].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
						DataGridView1.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
						DataGridView1.Rows[rk].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value);
						DataGridView1.Rows[rk].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value);
						DataGridView1.Rows[rk].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value);
						DataGridView1.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value);
						DataGridView1.Rows[rk].Cells[11].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
						if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView1.Rows[rk].Cells[11].Value, (object)0, false))
						{
							DataGridView1.Rows[rk].Cells[12].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
						}
						else
						{
							DataGridView1.Rows[rk].Cells[13].Value = Operators.NegateObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value));
						}
						rk++;
					}
					else
					{
						if (rb3.Checked && Operators.ConditionalCompareObjectNotEqual(Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value), (object)0, false))
						{
							DataGridView1.Rows.Add();
							DataGridView1.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
							DataGridView1.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
							DataGridView1.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
							DataGridView1.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
							DataGridView1.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
							DataGridView1.Rows[rk].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
							DataGridView1.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
							DataGridView1.Rows[rk].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value);
							DataGridView1.Rows[rk].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value);
							DataGridView1.Rows[rk].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value);
							DataGridView1.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value);
							DataGridView1.Rows[rk].Cells[11].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
							if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView1.Rows[rk].Cells[11].Value, (object)0, false))
							{
								DataGridView1.Rows[rk].Cells[12].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
							}
							else
							{
								DataGridView1.Rows[rk].Cells[13].Value = Operators.NegateObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value));
							}
							rk++;
						}
						if (rb4.Checked && Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(DataGridView2.Rows[num2].Cells[9].Value, (object)0, false), Operators.CompareObjectNotEqual(DataGridView2.Rows[num2].Cells[10].Value, (object)0, false))))
						{
							DataGridView1.Rows.Add();
							DataGridView1.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
							DataGridView1.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
							DataGridView1.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
							DataGridView1.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
							DataGridView1.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
							DataGridView1.Rows[rk].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
							DataGridView1.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
							DataGridView1.Rows[rk].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value);
							DataGridView1.Rows[rk].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value);
							DataGridView1.Rows[rk].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value);
							DataGridView1.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value);
							DataGridView1.Rows[rk].Cells[11].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
							if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView1.Rows[rk].Cells[11].Value, (object)0, false))
							{
								DataGridView1.Rows[rk].Cells[12].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
							}
							else
							{
								DataGridView1.Rows[rk].Cells[13].Value = Operators.NegateObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value));
							}
							rk++;
						}
					}
				}
				if (Operators.CompareString(cmbBalanceType.Text, "Running", false) == 0)
				{
					double num5 = Conversions.ToDouble(DataGridView2.Rows[num2].Cells[9].Value);
					double num6 = Conversions.ToDouble(DataGridView2.Rows[num2].Cells[10].Value);
					double num7 = Conversions.ToDouble(DataGridView2.Rows[num2].Cells[9].Value);
					double num8 = Conversions.ToDouble(DataGridView2.Rows[num2].Cells[10].Value);
					int num9 = DataGridView3.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						num4 = num9;
						if (num11 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), DataGridView3.Rows[num10].Cells[0].Value.ToString().Trim(), false) == 0)
						{
							if ((Operators.CompareString(DataGridView3.Rows[num10].Cells[3].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView3.Rows[num10].Cells[3].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView3.Rows[num10].Cells[3].Value.ToString().Trim(), "MCrn", false) == 0))
							{
								num7 = Conversions.ToDouble(Operators.AddObject((object)num7, DataGridView3.Rows[num10].Cells[4].Value));
								num8 = Conversions.ToDouble(Operators.AddObject((object)num8, DataGridView3.Rows[num10].Cells[5].Value));
							}
							else
							{
								num7 = Conversions.ToDouble(Operators.SubtractObject((object)num7, DataGridView3.Rows[num10].Cells[4].Value));
								num8 = Conversions.ToDouble(Operators.SubtractObject((object)num8, DataGridView3.Rows[num10].Cells[5].Value));
							}
						}
						num10++;
					}
					if ((num7 + num8 >= (double)Constant.NumberRangeFrom) & (num7 + num8 < (double)Constant.NumberRangeto))
					{
						if (unchecked(num7 == 0.0 && num8 == 0.0))
						{
							if (Operators.CompareString(cmbZero.Text, "Yes", false) == 0)
							{
								DataGridView1.Rows.Add();
								DataGridView1.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
								DataGridView1.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
								DataGridView1.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
								DataGridView1.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
								DataGridView1.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
								DataGridView1.Rows[rk].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
								DataGridView1.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
								DataGridView1.Rows[rk].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value);
								DataGridView1.Rows[rk].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value);
								DataGridView1.Rows[rk].Cells[9].Value = num7;
								DataGridView1.Rows[rk].Cells[10].Value = num8;
								DataGridView1.Rows[rk].Cells[11].Value = num7 + num8;
								if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView1.Rows[rk].Cells[11].Value, (object)0, false))
								{
									DataGridView1.Rows[rk].Cells[12].Value = num7 + num8;
								}
								else
								{
									DataGridView1.Rows[rk].Cells[13].Value = 0.0 - (num7 + num8);
								}
								rk++;
							}
						}
						else
						{
							DataGridView1.Rows.Add();
							DataGridView1.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
							DataGridView1.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
							DataGridView1.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
							DataGridView1.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
							DataGridView1.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
							DataGridView1.Rows[rk].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
							DataGridView1.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
							DataGridView1.Rows[rk].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value);
							DataGridView1.Rows[rk].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value);
							DataGridView1.Rows[rk].Cells[9].Value = num7;
							DataGridView1.Rows[rk].Cells[10].Value = num8;
							DataGridView1.Rows[rk].Cells[11].Value = num7 + num8;
							if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView1.Rows[rk].Cells[11].Value, (object)0, false))
							{
								DataGridView1.Rows[rk].Cells[12].Value = num7 + num8;
							}
							else
							{
								DataGridView1.Rows[rk].Cells[13].Value = 0.0 - (num7 + num8);
							}
							rk++;
						}
					}
				}
				num2++;
			}
			DataGridView1.Columns[0].HeaderText = "Code";
			DataGridView1.Columns[1].HeaderText = "Bldg";
			DataGridView1.Columns[2].HeaderText = "Wing";
			DataGridView1.Columns[3].HeaderText = "Flat Type";
			DataGridView1.Columns[4].HeaderText = "Flat No";
			DataGridView1.Columns[5].HeaderText = "Name";
			DataGridView1.Columns[6].HeaderText = "Name1";
			DataGridView1.Columns[7].HeaderText = "Name2";
			DataGridView1.Columns[8].HeaderText = "Name3";
			DataGridView1.Columns[9].HeaderText = "Principal";
			DataGridView1.Columns[10].HeaderText = "Interest";
			DataGridView1.Columns[11].HeaderText = "Total";
			DataGridView1.Columns[12].HeaderText = "Debit";
			DataGridView1.Columns[13].HeaderText = "Credit";
			DataGridView1.Columns[0].Name = "C1";
			DataGridView1.Columns[1].Name = "C2";
			DataGridView1.Columns[2].Name = "C3";
			DataGridView1.Columns[3].Name = "C4";
			DataGridView1.Columns[4].Name = "C5";
			DataGridView1.Columns[5].Name = "C6";
			DataGridView1.Columns[6].Name = "C7";
			DataGridView1.Columns[7].Name = "C8";
			DataGridView1.Columns[8].Name = "C9";
			DataGridView1.Columns[9].Name = "C10";
			DataGridView1.Columns[10].Name = "C11";
			DataGridView1.Columns[11].Name = "C12";
			DataGridView1.Columns[12].Name = "C13";
			DataGridView1.Columns[13].Name = "C14";
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGrid1()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = ((Operators.CompareString(cmbListType.Text, "Code Wise", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Op_Prin, SocMember.Op_Int, SocMember.SocAccountMainId  FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocMember.MemCode)>= '" + Constant.MemberCodeRangeFrom + "' AND (SocMember.MemCode)<='" + Constant.MemberCodeRangeto + "')) ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", selectConnection) : new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Op_Prin, SocMember.Op_Int, SocMember.SocAccountMainId  FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocMember.MemCode)>= '" + Constant.MemberCodeRangeFrom + "' AND (SocMember.MemCode)<='" + Constant.MemberCodeRangeto + "')) ORDER BY SocMember.MemCode", selectConnection));
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		Constant.dateRangeto = mtxtDate.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.AccName1, SocTran.SocTranClass, SocTran.MainAccount, SocTran.SocTranType, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM(SocTran) WHERE(((SocTran.SocTranDate) <= #" + Constant.dateRangeto + "#)) GROUP BY SocTran.AccName1, SocTran.SocTranClass, SocTran.MainAccount, SocTran.SocTranType HAVING (((SocTran.SocTranClass)=2) AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.AccName1", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataSet result = default(DataSet);
		return result;
	}

	private void rb7_Click(object sender, EventArgs e)
	{
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
	}

	private void rb8_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text = "Code";
		MyProject.Forms.frmDigMemberSelection.lblMemTo.Text = "Code";
		MyProject.Forms.frmDigMemberSelection.lblMemNameFrom.Text = "-";
		MyProject.Forms.frmDigMemberSelection.lblMemNameTo.Text = "-";
		MyProject.Forms.frmDigMemberSelection.ShowDialog();
		if (MyProject.Forms.frmDigMemberSelection.DialogResult == DialogResult.OK)
		{
			if (Operators.CompareString(MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text, "Code", false) == 0)
			{
				MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			}
			if (Operators.CompareString(MyProject.Forms.frmDigMemberSelection.lblMemTo.Text, "Code", false) == 0)
			{
				MyProject.Forms.frmDigMemberSelection.lblMemTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
			}
			Constant.MemberCodeRangeFrom = MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text;
			Constant.MemberCodeRangeto = MyProject.Forms.frmDigMemberSelection.lblMemTo.Text;
		}
	}

	private void rb5_Click(object sender, EventArgs e)
	{
		Constant.NumberRangeFrom = -999999999;
		Constant.NumberRangeto = 999999999;
	}

	private void rb6_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigNumberRange.txtFromNumber.Text = Conversions.ToString(-999999999);
		MyProject.Forms.frmDigNumberRange.txtToNumber.Text = Conversions.ToString(999999999);
		MyProject.Forms.frmDigNumberRange.ShowDialog();
		if (MyProject.Forms.frmDigNumberRange.DialogResult == DialogResult.OK)
		{
			if (!Versioned.IsNumeric((object)MyProject.Forms.frmDigNumberRange.txtFromNumber.Text))
			{
				MyProject.Forms.frmDigNumberRange.txtFromNumber.Text = Conversions.ToString(-999999999);
			}
			if (!Versioned.IsNumeric((object)MyProject.Forms.frmDigNumberRange.txtToNumber.Text))
			{
				MyProject.Forms.frmDigNumberRange.txtToNumber.Text = Conversions.ToString(999999999);
			}
			Constant.NumberRangeFrom = Conversions.ToInteger(MyProject.Forms.frmDigNumberRange.txtFromNumber.Text);
			Constant.NumberRangeto = Conversions.ToInteger(MyProject.Forms.frmDigNumberRange.txtToNumber.Text);
		}
	}

	private void cmbBalanceType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbBalanceType.Text, "Opening", false) == 0)
		{
			GroupBox2.Visible = false;
		}
		else
		{
			GroupBox2.Visible = true;
			mtxtDate.Focus();
		}
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
	}

	private void mtxtDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDate.Text.ToString()))
		{
			mtxtDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
		{
			mtxtDate.Focus();
		}
	}
}
