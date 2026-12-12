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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportMemAcc : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("Rb1")]
	private RadioButton _Rb1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("lblMemForm")]
	private Label _lblMemForm;

	[AccessedThroughProperty("lblMemTo")]
	private Label _lblMemTo;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridBillHead")]
	private DataGridView _DataGridBillHead;

	[AccessedThroughProperty("DataGridBills")]
	private DataGridView _DataGridBills;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbPageBreak")]
	private ComboBox _cmbPageBreak;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	private double clbal;

	private double clprin;

	private double clint;

	private double dbbal;

	private double crbal;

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

	internal virtual Label lblType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblType = value;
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

	internal virtual ComboBox cmbReportType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbReportType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbReportType = value;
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
			EventHandler value2 = rb4_Click;
			if (_rb4 != null)
			{
				_rb4.Click -= value2;
			}
			_rb4 = value;
			if (_rb4 != null)
			{
				_rb4.Click += value2;
			}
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
			EventHandler value2 = rb3_Click;
			if (_rb3 != null)
			{
				_rb3.Click -= value2;
			}
			_rb3 = value;
			if (_rb3 != null)
			{
				_rb3.Click += value2;
			}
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

	internal virtual RadioButton rb2
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb2_Click;
			if (_rb2 != null)
			{
				_rb2.Click -= value2;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.Click += value2;
			}
		}
	}

	internal virtual RadioButton Rb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Rb1_Click;
			if (_Rb1 != null)
			{
				_Rb1.Click -= value2;
			}
			_Rb1 = value;
			if (_Rb1 != null)
			{
				_Rb1.Click += value2;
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

	internal virtual ComboBox cmbNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbNarration = value;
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

	internal virtual DataGridView DataGridView5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView5 = value;
		}
	}

	internal virtual DataGridView DataGridBillHead
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridBillHead;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridBillHead = value;
		}
	}

	internal virtual DataGridView DataGridBills
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridBills;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridBills = value;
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

	internal virtual Label lblDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateFrom = value;
		}
	}

	internal virtual GroupBox grpVisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpVisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpVisible = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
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

	internal virtual ComboBox cmbPageBreak
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPageBreak;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPageBreak = value;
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

	[DebuggerNonUserCode]
	public frmReportMemAcc()
	{
		base.Load += frmReportMemAcc_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemAcc));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.btnPrint = new System.Windows.Forms.Button();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.Rb1 = new System.Windows.Forms.RadioButton();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.lblMemForm = new System.Windows.Forms.Label();
		this.lblMemTo = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridBillHead = new System.Windows.Forms.DataGridView();
		this.DataGridBills = new System.Windows.Forms.DataGridView();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbPageBreak = new System.Windows.Forms.ComboBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridBillHead).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridBills).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(6, 37);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(4, 271);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 14);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 1;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(101, 62);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(31, 13);
		label2.Size = size;
		this.lblType.TabIndex = 5;
		this.lblType.Text = "Type";
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(109, 315);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 4;
		this.btnPrint.Text = "&Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[4] { "Summary", "Detail", "Register", "Control A/c." });
		System.Windows.Forms.ComboBox comboBox = this.cmbReportType;
		location = new System.Drawing.Point(138, 59);
		comboBox.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbReportType;
		size = new System.Drawing.Size(98, 21);
		comboBox2.Size = size;
		this.cmbReportType.TabIndex = 0;
		this.cmbReportType.Text = "Summary";
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(71, 181);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(174, 43);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Type";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(91, 17);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 1;
		this.rb4.TabStop = true;
		this.rb4.Text = "Selected";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb3;
		location = new System.Drawing.Point(25, 17);
		radioButton3.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton4 = this.rb3;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rb3.TabIndex = 0;
		this.rb3.TabStop = true;
		this.rb3.Text = "All";
		this.rb3.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.rb2);
		this.GroupBox2.Controls.Add(this.Rb1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(71, 241);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(174, 44);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Date Range";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb2;
		location = new System.Drawing.Point(91, 16);
		radioButton5.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton6 = this.rb2;
		size = new System.Drawing.Size(55, 17);
		radioButton6.Size = size;
		this.rb2.TabIndex = 1;
		this.rb2.TabStop = true;
		this.rb2.Text = "Period";
		this.rb2.UseVisualStyleBackColor = true;
		this.Rb1.AutoSize = true;
		System.Windows.Forms.RadioButton rb = this.Rb1;
		location = new System.Drawing.Point(25, 16);
		rb.Location = location;
		this.Rb1.Name = "Rb1";
		System.Windows.Forms.RadioButton rb2 = this.Rb1;
		size = new System.Drawing.Size(36, 17);
		rb2.Size = size;
		this.Rb1.TabIndex = 0;
		this.Rb1.TabStop = true;
		this.Rb1.Text = "All";
		this.Rb1.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(82, 108);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label1.TabIndex = 13;
		this.Label1.Text = "Narration";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "NO", "YES" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbNarration;
		location = new System.Drawing.Point(138, 105);
		comboBox3.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbNarration;
		size = new System.Drawing.Size(98, 21);
		comboBox4.Size = size;
		this.cmbNarration.TabIndex = 1;
		this.cmbNarration.Text = "NO";
		this.lblMemForm.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblMemForm;
		location = new System.Drawing.Point(3, 125);
		label5.Location = location;
		this.lblMemForm.Name = "lblMemForm";
		System.Windows.Forms.Label label6 = this.lblMemForm;
		size = new System.Drawing.Size(34, 13);
		label6.Size = size;
		this.lblMemForm.TabIndex = 14;
		this.lblMemForm.Text = "F-001";
		this.lblMemTo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblMemTo;
		location = new System.Drawing.Point(1, 138);
		label7.Location = location;
		this.lblMemTo.Name = "lblMemTo";
		System.Windows.Forms.Label label8 = this.lblMemTo;
		size = new System.Drawing.Size(34, 13);
		label8.Size = size;
		this.lblMemTo.TabIndex = 15;
		this.lblMemTo.Text = "F-003";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView5;
		location = new System.Drawing.Point(4, 202);
		dataGridView5.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView5.TabIndex = 16;
		this.DataGridBillHead.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridBillHead = this.DataGridBillHead;
		location = new System.Drawing.Point(4, 252);
		dataGridBillHead.Location = location;
		this.DataGridBillHead.Name = "DataGridBillHead";
		System.Windows.Forms.DataGridView dataGridBillHead2 = this.DataGridBillHead;
		size = new System.Drawing.Size(10, 13);
		dataGridBillHead2.Size = size;
		this.DataGridBillHead.TabIndex = 17;
		this.DataGridBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridBills = this.DataGridBills;
		location = new System.Drawing.Point(3, 218);
		dataGridBills.Location = location;
		this.DataGridBills.Name = "DataGridBills";
		System.Windows.Forms.DataGridView dataGridBills2 = this.DataGridBills;
		size = new System.Drawing.Size(11, 10);
		dataGridBills2.Size = size;
		this.DataGridBills.TabIndex = 18;
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateTo;
		location = new System.Drawing.Point(1, 173);
		label9.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label10 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.lblDateTo.TabIndex = 20;
		this.lblDateTo.Text = "Label5";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblDateFrom;
		location = new System.Drawing.Point(6, 34);
		label11.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label12 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label12.Size = size;
		this.lblDateFrom.TabIndex = 19;
		this.lblDateFrom.Text = "Label4";
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.lblMemForm);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.lblMemTo);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridBills);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridBillHead);
		System.Windows.Forms.GroupBox groupBox5 = this.grpVisible;
		location = new System.Drawing.Point(12, 267);
		groupBox5.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox6 = this.grpVisible;
		size = new System.Drawing.Size(22, 51);
		groupBox6.Size = size;
		this.grpVisible.TabIndex = 21;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView3;
		location = new System.Drawing.Point(3, 19);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(10, 12);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 31;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(86, 9);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(144, 20);
		label14.Size = size;
		this.Label4.TabIndex = 28;
		this.Label4.Text = "Member Account";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(19, 148);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(113, 13);
		label16.Size = size;
		this.Label2.TabIndex = 30;
		this.Label2.Text = "New Page for Member";
		this.cmbPageBreak.FormattingEnabled = true;
		this.cmbPageBreak.Items.AddRange(new object[2] { "NO", "YES" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbPageBreak;
		location = new System.Drawing.Point(138, 145);
		comboBox5.Location = location;
		this.cmbPageBreak.Name = "cmbPageBreak";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbPageBreak;
		size = new System.Drawing.Size(98, 21);
		comboBox6.Size = size;
		this.cmbPageBreak.TabIndex = 2;
		this.cmbPageBreak.Text = "NO";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbPageBreak);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbNarration);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.cmbReportType);
		this.Controls.Add(this.lblType);
		this.Controls.Add(this.btnPrint);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemAcc";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridBillHead).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridBills).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportMemAcc_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		cmbReportType.Text = "Summary";
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Rb1.Checked = true;
		rb3.Checked = true;
		lblMemForm.Text = "";
		lblMemTo.Text = "";
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		GetFillMemGrid();
		if (Operators.CompareString(cmbReportType.Text, "Control A/c.", false) == 0)
		{
			GetFillMemControlGrid();
		}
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
		dataTable2.Columns.Add("C15");
		dataTable2.Columns.Add("C16");
		dataTable2.Columns.Add("C17");
		dataTable2.Columns.Add("C18");
		dataTable2.Columns.Add("C19");
		dataTable2.Columns.Add("C20");
		dataTable2.Columns.Add("C21");
		dataTable2.Columns.Add("C22");
		dataTable2.Columns.Add("C23");
		dataTable2.Columns.Add("C24");
		dataTable2.Columns.Add("C25");
		dataTable2.Columns.Add("C26");
		dataTable2.Columns.Add("C27");
		dataTable2.Columns.Add("C28");
		dataTable2.Columns.Add("C29");
		dataTable2.Columns.Add("C30");
		dataTable2.Columns.Add("C31");
		dataTable2.Columns.Add("C32");
		dataTable2.Columns.Add("C33");
		dataTable2.Columns.Add("C34");
		dataTable2.Columns.Add("C35");
		dataTable2.Columns.Add("C36");
		dataTable2.Columns.Add("C37");
		dataTable2.Columns.Add("C38");
		dataTable2.Columns.Add("C39");
		dataTable2.Columns.Add("C40");
		dataTable2.Columns.Add("C41");
		dataTable2.Columns.Add("C42");
		dataTable2.Columns.Add("C43");
		dataTable2 = null;
		string text = "Member Account from ";
		if (Operators.CompareString(cmbReportType.Text, "Control A/c.", false) != 0)
		{
			foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C41"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C42"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C43"].Value));
			}
		}
		else
		{
			foreach (DataGridViewRow item2 in (IEnumerable)DataGridView3.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item2.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C41"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C42"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C43"].Value));
			}
		}
		if (rb2.Checked)
		{
			lblDateFrom.Text = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
			lblDateTo.Text = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
		}
		else
		{
			lblDateFrom.Text = Strings.Mid(Constant.socFYSTART.ToString(), 1, 10);
			lblDateTo.Text = Strings.Mid(Constant.socFYEND.ToString(), 1, 10);
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbReportType.Text, "Summary", false) == 0)
		{
			val = (ReportDocument)(object)new CReprotMemAc();
		}
		if (Operators.CompareString(cmbReportType.Text, "Detail", false) == 0)
		{
			val = (ReportDocument)(object)new CReprotMemAcdetail();
		}
		if (Operators.CompareString(cmbReportType.Text, "Register", false) == 0)
		{
			text = "Member Register from ";
			val = (ReportDocument)(object)new CReprotMemRegister();
		}
		if (Operators.CompareString(cmbReportType.Text, "Control A/c.", false) == 0)
		{
			text = "Member Control Account from ";
			val = (ReportDocument)(object)new CReprotMemControl();
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		val.SetParameterValue("PeriodDateFrom", (object)lblDateFrom.Text);
		val.SetParameterValue("PeriodDateTo", (object)lblDateTo.Text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PNarration", (object)cmbNarration.Text);
		val.SetParameterValue("Pbreak", (object)cmbPageBreak.Text);
		checked
		{
			if ((Operators.CompareString(cmbReportType.Text, "Register", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Control A/c.", false) == 0))
			{
				int num = 1;
				int num2;
				int num3;
				do
				{
					val.SetParameterValue("H" + num.ToString().Trim() + "", (object)"");
					num++;
					num2 = num;
					num3 = 26;
				}
				while (num2 <= num3);
				int num4 = DataGridBillHead.RowCount - 1;
				int num5 = 0;
				int num7 = default(int);
				while (true)
				{
					int num6 = num5;
					num3 = num4;
					if (num6 > num3)
					{
						break;
					}
					val.SetParameterValue("H" + Conversion.Val((object)(num5 + 1)).ToString().Trim() + "", (object)DataGridBillHead.Rows[num5].Cells[6].Value.ToString().Trim());
					num7 = num5;
					num5++;
				}
				val.SetParameterValue("H" + Conversion.Val((object)(num7 + 2)).ToString().Trim() + "", (object)"Interest");
				val.SetParameterValue("H" + Conversion.Val((object)(num7 + 3)).ToString().Trim() + "", (object)"Total");
				val.SetParameterValue("H" + Conversion.Val((object)(num7 + 4)).ToString().Trim() + "", (object)"Receipt");
				val.SetParameterValue("H" + Conversion.Val((object)(num7 + 5)).ToString().Trim() + "", (object)"Closing");
			}
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			MyProject.Forms.frmCRShow.ShowDialog();
			MyProject.Forms.frmCRShow.Dispose();
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			cmbReportType.Text = "Summary";
			Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			Constant.dateRangeto = Constant.socFYEND.ToString();
			Rb1.Checked = true;
			rb3.Checked = true;
			lblMemForm.Text = "";
			lblMemTo.Text = "";
		}
	}

	private void Rb1_Click(object sender, EventArgs e)
	{
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigPeriodRange.ShowDialog();
		if (MyProject.Forms.frmDigPeriodRange.DialogResult == DialogResult.OK)
		{
			Constant.dateRangeFrom = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
			Constant.dateRangeto = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text.Length < 10)
			{
				Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			}
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text.Length < 10)
			{
				Constant.dateRangeto = Constant.socFYEND.ToString();
			}
			Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeFrom);
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		}
	}

	public string CheckRange()
	{
		if (rb4.Checked)
		{
			MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text = lblMemForm.Text;
			MyProject.Forms.frmDigMemberSelection.lblMemTo.Text = lblMemTo.Text;
			MyProject.Forms.frmDigMemberSelection.ShowDialog();
			if (MyProject.Forms.frmDigMemberSelection.DialogResult == DialogResult.OK)
			{
				lblMemForm.Text = MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text;
				lblMemTo.Text = MyProject.Forms.frmDigMemberSelection.lblMemTo.Text;
			}
		}
		else if (rb3.Checked)
		{
			lblMemForm.Text = "";
			lblMemTo.Text = "";
			MyProject.Forms.frmDigMemberSelection.lblMemNameFrom.Text = "";
			MyProject.Forms.frmDigMemberSelection.lblMemNameTo.Text = "";
		}
		string result = default(string);
		return result;
	}

	private void rb3_Click(object sender, EventArgs e)
	{
		CheckRange();
	}

	private void rb4_Click(object sender, EventArgs e)
	{
		CheckRange();
	}

	public DataSet GetFillMemGrid()
	{
		DataGridView5.DataSource = null;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# order by SocTran.SocTranDate asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView5.DataSource = dataTable;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		oleDbConnection.Close();
		checked
		{
			if ((Operators.CompareString(lblMemForm.Text, "", false) == 0) | (Operators.CompareString(lblMemTo.Text, "", false) == 0))
			{
				lblMemForm.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString().Trim();
				lblMemTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString().Trim();
			}
			DataGridView2.DataSource = null;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranDate < #" + Constant.dateRangeFrom + "# order by SocTran.SocTranDate asc", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			oleDbConnection.Close();
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", oleDbConnection);
			DataTable dataTable3 = new DataTable("SocBillSetting");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridBillHead.DataSource = dataTable3;
			DataGridBillHead.ReadOnly = true;
			DataGridBillHead.RowHeadersVisible = false;
			DataGridBillHead.AllowUserToAddRows = false;
			oleDbConnection.Close();
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocTranType='MBil' OR SocTran.SocTranType='MDbn' OR SocTran.SocTranType='MCrn') and SocTran.MainAccount='N' order by SocTran.SocTranNo asc", oleDbConnection);
			DataTable dataTable4 = new DataTable("SocTran");
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridBills.DataSource = dataTable4;
			DataGridBills.ReadOnly = true;
			DataGridBills.RowHeadersVisible = false;
			DataGridBills.AllowUserToAddRows = false;
			clbal = 0.0;
			clprin = 0.0;
			clint = 0.0;
			DataGridView1.RowCount = 0;
			DataGridView1.ColumnCount = 43;
			DataGridView1.Columns[0].HeaderText = "Date";
			DataGridView1.Columns[1].HeaderText = "Particular";
			DataGridView1.Columns[2].HeaderText = "Debit";
			DataGridView1.Columns[3].HeaderText = "Credit";
			DataGridView1.Columns[4].HeaderText = "Balance";
			DataGridView1.Columns[5].HeaderText = "Chq.No.";
			DataGridView1.Columns[6].HeaderText = "Chq.Dt.";
			DataGridView1.Columns[7].HeaderText = "Bank";
			DataGridView1.Columns[8].HeaderText = "Principal";
			DataGridView1.Columns[9].HeaderText = "Interest";
			DataGridView1.Columns[10].HeaderText = "Particular";
			DataGridView1.Columns[11].HeaderText = "Particular1";
			DataGridView1.Columns[12].HeaderText = "Particular2";
			DataGridView1.Columns[13].HeaderText = "Particular3";
			DataGridView1.Columns[14].HeaderText = "Code";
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
			DataGridView1.Columns[14].Name = "C15";
			DataGridView1.Columns[15].Name = "C16";
			DataGridView1.Columns[16].Name = "C17";
			DataGridView1.Columns[17].Name = "C18";
			DataGridView1.Columns[18].Name = "C19";
			DataGridView1.Columns[19].Name = "C20";
			DataGridView1.Columns[20].Name = "C21";
			DataGridView1.Columns[21].Name = "C22";
			DataGridView1.Columns[22].Name = "C23";
			DataGridView1.Columns[23].Name = "C24";
			DataGridView1.Columns[24].Name = "C25";
			DataGridView1.Columns[25].Name = "C26";
			DataGridView1.Columns[26].Name = "C27";
			DataGridView1.Columns[27].Name = "C28";
			DataGridView1.Columns[28].Name = "C29";
			DataGridView1.Columns[29].Name = "C30";
			DataGridView1.Columns[30].Name = "C31";
			DataGridView1.Columns[31].Name = "C32";
			DataGridView1.Columns[32].Name = "C33";
			DataGridView1.Columns[33].Name = "C34";
			DataGridView1.Columns[34].Name = "C35";
			DataGridView1.Columns[35].Name = "C36";
			DataGridView1.Columns[36].Name = "C37";
			DataGridView1.Columns[37].Name = "C38";
			DataGridView1.Columns[38].Name = "C39";
			DataGridView1.Columns[39].Name = "C40";
			DataGridView1.Columns[40].Name = "C41";
			DataGridView1.Columns[41].Name = "C42";
			DataGridView1.Columns[42].Name = "C43";
			int num = DataGridBillHead.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView1.Columns[15 + num2].HeaderText = DataGridBillHead.Rows[num2].Cells[0].Value.ToString().Trim();
				num2++;
			}
			DataGridView1.Columns[15 + DataGridBillHead.RowCount].HeaderText = "Interest";
			DataGridView1.Columns[16 + DataGridBillHead.RowCount].HeaderText = "Debit";
			DataGridView1.Columns[17 + DataGridBillHead.RowCount].HeaderText = "Credit";
			DataGridView1.Columns[18 + DataGridBillHead.RowCount].HeaderText = "Balance";
			int num5 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				string text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[7].Value.ToString().Trim();
				if ((Operators.CompareString(text, lblMemForm.Text.Trim(), false) >= 0) & (Operators.CompareString(text, lblMemTo.Text.Trim(), false) <= 0))
				{
					DataGridView1.Rows.Add();
					int index = DataGridView1.RowCount - 1;
					DataGridView1.Rows[index].Cells[1].Value = "Opening Balance";
					DataGridView1.Rows[index].Cells[14].Value = text.Trim();
					DataGridView1.Rows[index].Cells[40].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[14].Value.ToString().Trim() + " " + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[15].Value.ToString().Trim() + " " + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[16].Value.ToString().Trim();
					DataGridView1.Rows[index].Cells[42].Value = "O";
					dbbal = 0.0;
					crbal = 0.0;
					clprin = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[28].Value);
					clint = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[29].Value);
					int num8 = DataGridView2.RowCount - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						if ((Operators.CompareString(DataGridView2.Rows[num9].Cells[23].Value.ToString().Trim(), "Y", false) == 0) & (Operators.CompareString(DataGridView2.Rows[num9].Cells[10].Value.ToString().Trim(), text, false) == 0))
						{
							if ((Operators.CompareString(DataGridView2.Rows[num9].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView2.Rows[num9].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView2.Rows[num9].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
							{
								clprin = Conversions.ToDouble(Operators.AddObject((object)clprin, DataGridView2.Rows[num9].Cells[12].Value));
								clint = Conversions.ToDouble(Operators.AddObject((object)clint, DataGridView2.Rows[num9].Cells[11].Value));
							}
							else
							{
								clprin = Conversions.ToDouble(Operators.SubtractObject((object)clprin, DataGridView2.Rows[num9].Cells[12].Value));
								clint = Conversions.ToDouble(Operators.SubtractObject((object)clint, DataGridView2.Rows[num9].Cells[11].Value));
							}
						}
						num9++;
					}
					DataGridView1.Rows[index].Cells[8].Value = clprin;
					DataGridView1.Rows[index].Cells[9].Value = clint;
					if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value), (object)0, false))
					{
						DataGridView1.Rows[index].Cells[2].Value = Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value);
						dbbal = Conversions.ToDouble(Operators.AddObject((object)dbbal, Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value)));
					}
					else
					{
						DataGridView1.Rows[index].Cells[3].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value));
						crbal = Conversions.ToDouble(Operators.SubtractObject((object)crbal, Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value)));
					}
					DataGridView1.Rows[index].Cells[4].Value = Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value);
					clbal = Conversions.ToDouble(DataGridView1.Rows[index].Cells[4].Value);
					clprin = Conversions.ToDouble(DataGridView1.Rows[index].Cells[8].Value);
					clint = Conversions.ToDouble(DataGridView1.Rows[index].Cells[9].Value);
					int num11 = DataGridView5.RowCount - 1;
					num2 = 0;
					while (true)
					{
						int num12 = num2;
						num4 = num11;
						if (num12 > num4)
						{
							break;
						}
						if ((Operators.CompareString(DataGridView5.Rows[num2].Cells[23].Value.ToString().Trim(), "Y", false) == 0) & (Operators.CompareString(DataGridView5.Rows[num2].Cells[10].Value.ToString().Trim(), text, false) == 0))
						{
							DataGridView1.Rows.Add();
							index = DataGridView1.RowCount - 1;
							DataGridView1.Rows[index].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[8].Value);
							if ((Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MCrn", false) == 0))
							{
								DataGridView1.Rows[index].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[12].Value);
								DataGridView1.Rows[index].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[11].Value);
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MBil", false) == 0)
								{
									DataGridView1.Rows[index].Cells[42].Value = "B";
								}
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MDbn", false) == 0)
								{
									DataGridView1.Rows[index].Cells[42].Value = "D";
								}
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MCrn", false) == 0)
								{
									DataGridView1.Rows[index].Cells[42].Value = "C";
								}
							}
							else
							{
								DataGridView1.Rows[index].Cells[8].Value = Operators.NegateObject(DataGridView5.Rows[num2].Cells[12].Value);
								DataGridView1.Rows[index].Cells[9].Value = Operators.NegateObject(DataGridView5.Rows[num2].Cells[11].Value);
								DataGridView1.Rows[index].Cells[42].Value = "R";
							}
							if ((Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MCrn", false) == 0))
							{
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MBil", false) == 0)
								{
									DataGridView1.Rows[index].Cells[1].Value = "Bill -" + DataGridView5.Rows[num2].Cells[7].Value.ToString();
								}
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MDbn", false) == 0)
								{
									DataGridView1.Rows[index].Cells[1].Value = "Dr.Note -" + DataGridView5.Rows[num2].Cells[7].Value.ToString();
								}
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MCrn", false) == 0)
								{
									DataGridView1.Rows[index].Cells[1].Value = "Cr.Note -" + DataGridView5.Rows[num2].Cells[7].Value.ToString();
								}
								int num13 = DataGridBills.RowCount - 1;
								int num14 = 0;
								while (true)
								{
									int num15 = num14;
									num4 = num13;
									if (num15 > num4)
									{
										break;
									}
									if ((Operators.CompareString(DataGridBills.Rows[num14].Cells[7].Value.ToString(), DataGridView5.Rows[num2].Cells[7].Value.ToString(), false) == 0) & (Operators.CompareString(DataGridBills.Rows[num14].Cells[6].Value.ToString(), DataGridView5.Rows[num2].Cells[6].Value.ToString(), false) == 0))
									{
										int num16 = 15 + DataGridBillHead.RowCount;
										int num17 = 15;
										while (true)
										{
											int num18 = num17;
											num4 = num16;
											if (num18 > num4)
											{
												break;
											}
											if (Operators.CompareString(DataGridBills.Rows[num14].Cells[2].Value.ToString().Trim(), DataGridView1.Columns[num17].HeaderText.Trim(), false) == 0)
											{
												DataGridView1.Rows[index].Cells[num17].Value = Operators.NegateObject(DataGridBills.Rows[num14].Cells[13].Value);
											}
											num17++;
										}
									}
									num14++;
								}
							}
							if ((Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MAdj", false) == 0))
							{
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MRct", false) == 0)
								{
									DataGridView1.Rows[index].Cells[1].Value = "Receipt -" + DataGridView5.Rows[num2].Cells[7].Value.ToString();
								}
								if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MAdj", false) == 0)
								{
									DataGridView1.Rows[index].Cells[1].Value = "Adjustment -" + DataGridView5.Rows[num2].Cells[7].Value.ToString();
								}
								DataGridView1.Rows[index].Cells[5].Value = DataGridView5.Rows[num2].Cells[16].Value.ToString();
								DataGridView1.Rows[index].Cells[6].Value = DataGridView5.Rows[num2].Cells[17].Value.ToString();
								DataGridView1.Rows[index].Cells[7].Value = DataGridView5.Rows[num2].Cells[18].Value.ToString();
							}
							else
							{
								DataGridView1.Rows[index].Cells[5].Value = "";
								DataGridView1.Rows[index].Cells[6].Value = "";
								DataGridView1.Rows[index].Cells[7].Value = "";
							}
							DataGridView1.Rows[index].Cells[10].Value = DataGridView5.Rows[num2].Cells[19].Value.ToString();
							if ((Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MAdj", false) == 0))
							{
								DataGridView1.Rows[index].Cells[11].Value = DataGridView5.Rows[num2].Cells[20].Value.ToString();
							}
							if ((Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MCrn", false) == 0))
							{
								DataGridView1.Rows[index].Cells[5].Value = DataGridView5.Rows[num2].Cells[20].Value.ToString();
								DataGridView1.Rows[index].Cells[11].Value = "";
							}
							DataGridView1.Rows[index].Cells[12].Value = DataGridView5.Rows[num2].Cells[21].Value.ToString();
							DataGridView1.Rows[index].Cells[13].Value = DataGridView5.Rows[num2].Cells[22].Value.ToString();
							DataGridView1.Rows[index].Cells[14].Value = DataGridView5.Rows[num2].Cells[10].Value.ToString();
							if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value), (object)0, false))
							{
								DataGridView1.Rows[index].Cells[2].Value = Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value);
								dbbal = Conversions.ToDouble(Operators.AddObject((object)dbbal, Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value)));
							}
							else
							{
								DataGridView1.Rows[index].Cells[3].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value));
								crbal = Conversions.ToDouble(Operators.SubtractObject((object)crbal, Operators.AddObject(DataGridView1.Rows[index].Cells[8].Value, DataGridView1.Rows[index].Cells[9].Value)));
							}
							DataGridView1.Rows[index].Cells[4].Value = Operators.AddObject((object)clbal, Operators.SubtractObject(DataGridView1.Rows[index].Cells[2].Value, DataGridView1.Rows[index].Cells[3].Value));
							if ((Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MDbn", false) == 0))
							{
								DataGridView1.Rows[index].Cells[15 + DataGridBillHead.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[9].Value);
							}
							if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MCrn", false) == 0)
							{
								DataGridView1.Rows[index].Cells[15 + DataGridBillHead.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[9].Value);
							}
							clbal = Conversions.ToDouble(DataGridView1.Rows[index].Cells[4].Value);
							clprin = Conversions.ToDouble(Operators.AddObject((object)clprin, DataGridView1.Rows[index].Cells[8].Value));
							clint = Conversions.ToDouble(Operators.AddObject((object)clint, DataGridView1.Rows[index].Cells[9].Value));
							if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MRct", false) == 0)
							{
								DataGridView1.Rows[index].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[12].Value);
								DataGridView1.Rows[index].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[11].Value);
							}
							if (Operators.CompareString(DataGridView5.Rows[num2].Cells[6].Value.ToString(), "MCrn", false) == 0)
							{
								DataGridView1.Rows[index].Cells[8].Value = Operators.NegateObject(DataGridView5.Rows[num2].Cells[12].Value);
								DataGridView1.Rows[index].Cells[9].Value = Operators.NegateObject(DataGridView5.Rows[num2].Cells[11].Value);
							}
						}
						num2++;
					}
					if (Operators.CompareString(cmbReportType.Text, "Register", false) != 0)
					{
						DataGridView1.Rows.Add();
						index = DataGridView1.RowCount - 1;
						DataGridView1.Rows[index].Cells[1].Value = "Closing Balance";
						DataGridView1.Rows[index].Cells[2].Value = dbbal;
						DataGridView1.Rows[index].Cells[3].Value = crbal;
						DataGridView1.Rows[index].Cells[4].Value = clbal;
						DataGridView1.Rows[index].Cells[8].Value = clprin;
						DataGridView1.Rows[index].Cells[9].Value = clint;
						DataGridView1.Rows[index].Cells[14].Value = text.Trim();
						DataGridView1.Rows[index].Cells[42].Value = "X";
						DataGridView1.Rows[index].DefaultCellStyle.ForeColor = Color.Red;
						DataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.DarkGray;
					}
				}
				num6++;
			}
			DataGridView1.ClearSelection();
			int num19 = DataGridView1.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num20 = num2;
				int num4 = num19;
				if (num20 > num4)
				{
					break;
				}
				int num21 = 15 + DataGridBillHead.RowCount;
				num6 = 15;
				while (true)
				{
					int num22 = num6;
					num4 = num21;
					if (num22 > num4)
					{
						break;
					}
					if (((Operators.CompareString(DataGridView1.Rows[num2].Cells[42].Value.ToString().Trim(), "B", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[42].Value.ToString().Trim(), "C", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[42].Value.ToString().Trim(), "D", false) == 0)) && Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num6].Value)), Operators.CompareObjectEqual(DataGridView1.Rows[num2].Cells[num6].Value, (object)0, false))))
					{
						DataGridView1.Rows[num2].Cells[num6].Value = 0;
					}
					num6++;
				}
				num2++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillMemControlGrid()
	{
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.RowCount = 0;
		DataGridView3.ColumnCount = 43;
		DataGridView3.Columns[0].Name = "C1";
		DataGridView3.Columns[1].Name = "C2";
		DataGridView3.Columns[2].Name = "C3";
		DataGridView3.Columns[3].Name = "C4";
		DataGridView3.Columns[4].Name = "C5";
		DataGridView3.Columns[5].Name = "C6";
		DataGridView3.Columns[6].Name = "C7";
		DataGridView3.Columns[7].Name = "C8";
		DataGridView3.Columns[8].Name = "C9";
		DataGridView3.Columns[9].Name = "C10";
		DataGridView3.Columns[10].Name = "C11";
		DataGridView3.Columns[11].Name = "C12";
		DataGridView3.Columns[12].Name = "C13";
		DataGridView3.Columns[13].Name = "C14";
		DataGridView3.Columns[14].Name = "C15";
		DataGridView3.Columns[15].Name = "C16";
		DataGridView3.Columns[16].Name = "C17";
		DataGridView3.Columns[17].Name = "C18";
		DataGridView3.Columns[18].Name = "C19";
		DataGridView3.Columns[19].Name = "C20";
		DataGridView3.Columns[20].Name = "C21";
		DataGridView3.Columns[21].Name = "C22";
		DataGridView3.Columns[22].Name = "C23";
		DataGridView3.Columns[23].Name = "C24";
		DataGridView3.Columns[24].Name = "C25";
		DataGridView3.Columns[25].Name = "C26";
		DataGridView3.Columns[26].Name = "C27";
		DataGridView3.Columns[27].Name = "C28";
		DataGridView3.Columns[28].Name = "C29";
		DataGridView3.Columns[29].Name = "C30";
		DataGridView3.Columns[30].Name = "C31";
		DataGridView3.Columns[31].Name = "C32";
		DataGridView3.Columns[32].Name = "C33";
		DataGridView3.Columns[33].Name = "C34";
		DataGridView3.Columns[34].Name = "C35";
		DataGridView3.Columns[35].Name = "C36";
		DataGridView3.Columns[36].Name = "C37";
		DataGridView3.Columns[37].Name = "C38";
		DataGridView3.Columns[38].Name = "C39";
		DataGridView3.Columns[39].Name = "C40";
		DataGridView3.Columns[40].Name = "C41";
		DataGridView3.Columns[41].Name = "C42";
		DataGridView3.Columns[42].Name = "C43";
		int num = 0;
		checked
		{
			int num2 = DataGridView1.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num3].Cells[42].Value, (object)"O", false))
				{
					DataGridView3.Rows.Add();
					DataGridView3.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[14].Value);
					DataGridView3.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[40].Value);
					DataGridView3.Rows[num].Cells[2].Value = Operators.AddObject(DataGridView1.Rows[num3].Cells[8].Value, DataGridView1.Rows[num3].Cells[9].Value);
					num++;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[2].Value)))
				{
					DataGridView1.Rows[num3].Cells[2].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[3].Value)))
				{
					DataGridView1.Rows[num3].Cells[3].Value = 0;
				}
				num3++;
			}
			int num6 = DataGridView1.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[42].Value, (object)"B", false))
				{
					int num9 = DataGridView3.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						num5 = num9;
						if (num11 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView3.Rows[num10].Cells[0].Value.ToString().Trim(), DataGridView1.Rows[num7].Cells[14].Value.ToString().Trim(), false) == 0)
						{
							int num12 = 15 + DataGridBillHead.RowCount;
							int num13 = 15;
							while (true)
							{
								int num14 = num13;
								num5 = num12;
								if (num14 > num5)
								{
									break;
								}
								DataGridView3.Rows[num10].Cells[num13 - 12].Value = Operators.AddObject(DataGridView3.Rows[num10].Cells[num13 - 12].Value, DataGridView1.Rows[num7].Cells[num13].Value);
								num13++;
							}
						}
						num10++;
					}
				}
				num7++;
			}
			int num15 = DataGridView1.RowCount - 1;
			int num16 = 0;
			while (true)
			{
				int num17 = num16;
				int num5 = num15;
				if (num17 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num16].Cells[42].Value, (object)"D", false))
				{
					int num18 = DataGridView3.RowCount - 1;
					int num19 = 0;
					while (true)
					{
						int num20 = num19;
						num5 = num18;
						if (num20 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView3.Rows[num19].Cells[0].Value.ToString().Trim(), DataGridView1.Rows[num16].Cells[14].Value.ToString().Trim(), false) == 0)
						{
							int num21 = 15 + DataGridBillHead.RowCount;
							int num22 = 15;
							while (true)
							{
								int num23 = num22;
								num5 = num21;
								if (num23 > num5)
								{
									break;
								}
								DataGridView3.Rows[num19].Cells[num22 - 12].Value = Operators.AddObject(DataGridView3.Rows[num19].Cells[num22 - 12].Value, DataGridView1.Rows[num16].Cells[num22].Value);
								num22++;
							}
						}
						num19++;
					}
				}
				num16++;
			}
			int num24 = DataGridView1.RowCount - 1;
			int num25 = 0;
			while (true)
			{
				int num26 = num25;
				int num5 = num24;
				if (num26 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num25].Cells[42].Value, (object)"C", false))
				{
					int num27 = DataGridView3.RowCount - 1;
					int num28 = 0;
					while (true)
					{
						int num29 = num28;
						num5 = num27;
						if (num29 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView3.Rows[num28].Cells[0].Value.ToString().Trim(), DataGridView1.Rows[num25].Cells[14].Value.ToString().Trim(), false) == 0)
						{
							int num30 = 15 + DataGridBillHead.RowCount;
							int num31 = 15;
							while (true)
							{
								int num32 = num31;
								num5 = num30;
								if (num32 > num5)
								{
									break;
								}
								DataGridView3.Rows[num28].Cells[num31 - 12].Value = Operators.AddObject(DataGridView3.Rows[num28].Cells[num31 - 12].Value, DataGridView1.Rows[num25].Cells[num31].Value);
								num31++;
							}
						}
						num28++;
					}
				}
				num25++;
			}
			int num33 = DataGridView1.RowCount - 1;
			int num34 = 0;
			while (true)
			{
				int num35 = num34;
				int num5 = num33;
				if (num35 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num34].Cells[42].Value, (object)"R", false))
				{
					int num36 = DataGridView3.RowCount - 1;
					int num37 = 0;
					while (true)
					{
						int num38 = num37;
						num5 = num36;
						if (num38 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView3.Rows[num37].Cells[0].Value.ToString().Trim(), DataGridView1.Rows[num34].Cells[14].Value.ToString().Trim(), false) == 0)
						{
							DataGridView3.Rows[num37].Cells[5 + DataGridBillHead.RowCount].Value = Operators.AddObject(DataGridView3.Rows[num37].Cells[5 + DataGridBillHead.RowCount].Value, Operators.SubtractObject(DataGridView1.Rows[num34].Cells[3].Value, DataGridView1.Rows[num34].Cells[2].Value));
						}
						num37++;
					}
				}
				num34++;
			}
			int num39 = DataGridView3.RowCount - 1;
			int num40 = 0;
			while (true)
			{
				int num41 = num40;
				int num5 = num39;
				if (num41 > num5)
				{
					break;
				}
				int num42 = 3 + DataGridBillHead.RowCount;
				int num43 = 3;
				while (true)
				{
					int num44 = num43;
					num5 = num42;
					if (num44 > num5)
					{
						break;
					}
					DataGridView3.Rows[num40].Cells[4 + DataGridBillHead.RowCount].Value = Operators.AddObject(DataGridView3.Rows[num40].Cells[4 + DataGridBillHead.RowCount].Value, DataGridView3.Rows[num40].Cells[num43].Value);
					num43++;
				}
				num40++;
			}
			int num45 = DataGridView1.RowCount - 1;
			int num46 = 0;
			while (true)
			{
				int num47 = num46;
				int num5 = num45;
				if (num47 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num46].Cells[42].Value, (object)"X", false))
				{
					int num48 = DataGridView3.RowCount - 1;
					int num49 = 0;
					while (true)
					{
						int num50 = num49;
						num5 = num48;
						if (num50 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView3.Rows[num49].Cells[0].Value.ToString().Trim(), DataGridView1.Rows[num46].Cells[14].Value.ToString().Trim(), false) == 0)
						{
							DataGridView3.Rows[num49].Cells[6 + DataGridBillHead.RowCount].Value = Operators.AddObject(DataGridView3.Rows[num49].Cells[6 + DataGridBillHead.RowCount].Value, DataGridView1.Rows[num46].Cells[4].Value);
						}
						num49++;
					}
				}
				num46++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}
}
