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
public class frmReportBillDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbIndex")]
	private ComboBox _cmbIndex;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("rb8")]
	private RadioButton _rb8;

	[AccessedThroughProperty("rb7")]
	private RadioButton _rb7;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rb6")]
	private RadioButton _rb6;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	[AccessedThroughProperty("lblReprotType")]
	private Label _lblReprotType;

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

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

	internal virtual DataGridView DataGridView4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView4 = value;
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

	internal virtual ComboBox cmbIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbIndex = value;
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

	internal virtual RadioButton rb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb1_Click;
			if (_rb1 != null)
			{
				_rb1.Click -= value2;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.Click += value2;
			}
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

	internal virtual Label lblReprotType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReprotType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReprotType = value;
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

	internal virtual DataGridView DataGridView6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView6 = value;
		}
	}

	internal virtual DataGridView DataGridView7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView7 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportBillDetail()
	{
		base.Load += frmReportBillDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportBillDetail));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbIndex = new System.Windows.Forms.ComboBox();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.btnPrint = new System.Windows.Forms.Button();
		this.lblType = new System.Windows.Forms.Label();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.rb8 = new System.Windows.Forms.RadioButton();
		this.rb7 = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rb6 = new System.Windows.Forms.RadioButton();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.lblReprotType = new System.Windows.Forms.Label();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(6, 40);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 15);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(356, 186);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(360, 168);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 58);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 3;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(6, 75);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 13);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 4;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(6, 94);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 13);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(152, 28);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(41, 13);
		label2.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "Sort By";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(24, 28);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label1.TabIndex = 16;
		this.Label1.Text = "Narration";
		this.cmbIndex.FormattingEnabled = true;
		this.cmbIndex.Items.AddRange(new object[2] { "No.", "Date" });
		System.Windows.Forms.ComboBox comboBox = this.cmbIndex;
		location = new System.Drawing.Point(199, 25);
		comboBox.Location = location;
		this.cmbIndex.Name = "cmbIndex";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbIndex;
		size = new System.Drawing.Size(66, 21);
		comboBox2.Size = size;
		this.cmbIndex.TabIndex = 1;
		this.cmbIndex.Text = "No.";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "NO", "YES" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbNarration;
		location = new System.Drawing.Point(80, 25);
		comboBox3.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbNarration;
		size = new System.Drawing.Size(66, 21);
		comboBox4.Size = size;
		this.cmbNarration.TabIndex = 0;
		this.cmbNarration.Text = "NO";
		this.GroupBox1.Controls.Add(this.rb2);
		this.GroupBox1.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(27, 171);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(253, 42);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range   ";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb2;
		location = new System.Drawing.Point(142, 15);
		radioButton.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton2 = this.rb2;
		size = new System.Drawing.Size(55, 17);
		radioButton2.Size = size;
		this.rb2.TabIndex = 10;
		this.rb2.TabStop = true;
		this.rb2.Text = "Period";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb1;
		location = new System.Drawing.Point(53, 15);
		radioButton3.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton4 = this.rb1;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rb1.TabIndex = 9;
		this.rb1.TabStop = true;
		this.rb1.Text = "All";
		this.rb1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(112, 285);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(100, 39);
		button2.Size = size;
		this.btnPrint.TabIndex = 12;
		this.btnPrint.Text = "Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblType;
		location = new System.Drawing.Point(1, 114);
		label5.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label6 = this.lblType;
		size = new System.Drawing.Size(27, 13);
		label6.Size = size;
		this.lblType.TabIndex = 19;
		this.lblType.Text = "MBil";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDateTo;
		location = new System.Drawing.Point(1, 152);
		label7.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label8 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.lblDateTo.TabIndex = 21;
		this.lblDateTo.Text = "Label5";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateFrom;
		location = new System.Drawing.Point(0, 133);
		label9.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label10 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.lblDateFrom.TabIndex = 20;
		this.lblDateFrom.Text = "Label4";
		this.GroupBox4.Controls.Add(this.rb8);
		this.GroupBox4.Controls.Add(this.rb7);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(27, 115);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(253, 42);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 5;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "MemberRange";
		this.rb8.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb8;
		location = new System.Drawing.Point(142, 15);
		radioButton5.Location = location;
		this.rb8.Name = "rb8";
		System.Windows.Forms.RadioButton radioButton6 = this.rb8;
		size = new System.Drawing.Size(67, 17);
		radioButton6.Size = size;
		this.rb8.TabIndex = 7;
		this.rb8.TabStop = true;
		this.rb8.Text = "Selected";
		this.rb8.UseVisualStyleBackColor = true;
		this.rb7.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb7;
		location = new System.Drawing.Point(53, 15);
		radioButton7.Location = location;
		this.rb7.Name = "rb7";
		System.Windows.Forms.RadioButton radioButton8 = this.rb7;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.rb7.TabIndex = 6;
		this.rb7.TabStop = true;
		this.rb7.Text = "All";
		this.rb7.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.rb6);
		this.GroupBox3.Controls.Add(this.rb5);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(27, 55);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(253, 42);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "No.";
		this.rb6.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb6;
		location = new System.Drawing.Point(142, 19);
		radioButton9.Location = location;
		this.rb6.Name = "rb6";
		System.Windows.Forms.RadioButton radioButton10 = this.rb6;
		size = new System.Drawing.Size(67, 17);
		radioButton10.Size = size;
		this.rb6.TabIndex = 4;
		this.rb6.TabStop = true;
		this.rb6.Text = "Selected";
		this.rb6.UseVisualStyleBackColor = true;
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rb5;
		location = new System.Drawing.Point(53, 15);
		radioButton11.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton12 = this.rb5;
		size = new System.Drawing.Size(36, 17);
		radioButton12.Size = size;
		this.rb5.TabIndex = 3;
		this.rb5.TabStop = true;
		this.rb5.Text = "All";
		this.rb5.UseVisualStyleBackColor = true;
		this.lblReprotType.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblReprotType;
		location = new System.Drawing.Point(22, 227);
		label11.Location = location;
		this.lblReprotType.Name = "lblReprotType";
		System.Windows.Forms.Label label12 = this.lblReprotType;
		size = new System.Drawing.Size(66, 13);
		label12.Size = size;
		this.lblReprotType.TabIndex = 25;
		this.lblReprotType.Text = "Report Type";
		this.cmbReportType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[9] { "Data Sheet", "Register With Arrears without Name - 14 Heads", "Register With Arrears without Name - 21 Heads", "Register Without Arrears  without Name - 14 Heads", "Register Without Arrears  without Name - 21 Heads", "Register With Arrears with Name - 14 Heads", "Register With Arrears with Name - 21 Heads", "Register Without Arrears with Name - 14 Heads", "Register Without Arrears with Name - 21 Heads" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbReportType;
		location = new System.Drawing.Point(12, 246);
		comboBox5.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbReportType;
		size = new System.Drawing.Size(304, 24);
		comboBox6.Size = size;
		this.cmbReportType.TabIndex = 11;
		this.cmbReportType.Text = "Register With Arrears without Name - 14 Heads";
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.grpVisible;
		location = new System.Drawing.Point(277, 12);
		groupBox7.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox8 = this.grpVisible;
		size = new System.Drawing.Size(28, 113);
		groupBox8.Size = size;
		this.grpVisible.TabIndex = 27;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView7;
		location = new System.Drawing.Point(356, 12);
		dataGridView11.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView7;
		size = new System.Drawing.Size(360, 165);
		dataGridView12.Size = size;
		this.DataGridView7.TabIndex = 28;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView6;
		location = new System.Drawing.Point(18, 94);
		dataGridView13.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView6.TabIndex = 22;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(728, 366);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView7);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.cmbReportType);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.lblReprotType);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbIndex);
		this.Controls.Add(this.cmbNarration);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnPrint);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportBillDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Register Printing";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportBillDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
		rb1.Checked = true;
		rb5.Checked = true;
		rb7.Checked = true;
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeFrom);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeto);
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = ((Operators.CompareString(cmbIndex.Text, "No.", false) != 0) ? new OleDbDataAdapter("SELECT * FROM SocTran WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + "  and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' ) ORDER BY SocTran.SocTranDate, SocTran.SocTranNo, SocTran.MainAccount DESC", selectConnection) : new OleDbDataAdapter("SELECT * FROM SocTran WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection));
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView1.DataSource = dataTable2;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblType.Text + "' and SocTran.MainAccount='N' order by SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocTranClass=2) and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable4 = new DataTable("SocTran");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView5.DataSource = dataTable4;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridView2.ColumnCount = 38;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		DataGridView6.RowCount = 0;
		DataGridView6.ColumnCount = 4;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 38;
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
				DataGridView2.Rows.Add();
				DataGridView2.Rows[num2].Cells[0].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
				int num5 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[0].Value, DataGridView1.Rows[num2].Cells[2].Value, false))
					{
						if (Operators.CompareString(cmbReportType.Text.Trim(), "Data Sheet", false) == 0)
						{
							DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[14].Value.ToString().Trim();
						}
						else
						{
							DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[14].Value.ToString().Trim() + " " + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[15].Value.ToString().Trim() + " " + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[16].Value.ToString().Trim();
						}
					}
					num6++;
				}
				DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[5].Value = 0.0 - Conversions.ToDouble(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim());
					DataGridView2.Rows[num2].Cells[6].Value = 0.0 - Conversions.ToDouble(DataGridView1.Rows[num2].Cells[12].Value.ToString().Trim());
					DataGridView2.Rows[num2].Cells[7].Value = 0.0 - Conversions.ToDouble(DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim());
				}
				else
				{
					DataGridView2.Rows[num2].Cells[5].Value = DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[12].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim();
				}
				DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[11 + DataGridView3.RowCount].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[11].Value);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[num2].Cells[11].Value, DataGridView1.Rows[num2].Cells[12].Value));
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView2.Rows[num2].Cells[11 + DataGridView3.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value = Operators.AddObject(DataGridView1.Rows[num2].Cells[12].Value, DataGridView1.Rows[num2].Cells[11].Value);
				}
				num2++;
			}
			DataGridView2.Columns[0].HeaderText = "Bill No.";
			DataGridView2.Columns[1].HeaderText = "Bill Date";
			DataGridView2.Columns[2].HeaderText = "Mem Code";
			DataGridView2.Columns[3].HeaderText = "Mem.Name";
			DataGridView2.Columns[4].HeaderText = "Period";
			DataGridView2.Columns[5].HeaderText = "Interest";
			DataGridView2.Columns[6].HeaderText = "Principal";
			DataGridView2.Columns[7].HeaderText = "Total";
			DataGridView2.Columns[8].HeaderText = "Due Date";
			DataGridView2.Columns[9].HeaderText = "Particular1";
			DataGridView2.Columns[10].HeaderText = "Particular2";
			DataGridView2.ClearSelection();
			int num8 = DataGridView3.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num9 = num2;
				int num4 = num8;
				if (num9 > num4)
				{
					break;
				}
				DataGridView2.Columns[11 + num2].HeaderText = DataGridView3.Rows[num2].Cells[0].Value.ToString().Trim();
				num2++;
			}
			DataGridView2.Columns[11 + DataGridView3.RowCount].HeaderText = "Interest";
			DataGridView2.Columns[12 + DataGridView3.RowCount].HeaderText = "Total Bill";
			DataGridView2.Columns[13 + DataGridView3.RowCount].HeaderText = "Arr. Principle";
			DataGridView2.Columns[14 + DataGridView3.RowCount].HeaderText = "Arr. Interest";
			DataGridView2.Columns[15 + DataGridView3.RowCount].HeaderText = "Arr. Total";
			DataGridView2.Columns[16 + DataGridView3.RowCount].HeaderText = "Total Dues";
			int num10 = DataGridView2.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num11 = num2;
				int num4 = num10;
				if (num11 > num4)
				{
					break;
				}
				int num12 = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[0].Value);
				int num13 = DataGridView4.RowCount - 1;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					num4 = num13;
					if (num15 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num14].Cells[7].Value, (object)num12, false))
					{
						int num16 = 11 + DataGridView3.RowCount;
						int num17 = 11;
						while (true)
						{
							int num18 = num17;
							num4 = num16;
							if (num18 > num4)
							{
								break;
							}
							if (Operators.CompareString(DataGridView4.Rows[num14].Cells[2].Value.ToString().Trim(), DataGridView2.Columns[num17].HeaderText.Trim(), false) == 0)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num17].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[13].Value);
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num17].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[13].Value);
								}
							}
							num17++;
						}
					}
					num14++;
				}
				num2++;
			}
			int num19 = DataGridView2.RowCount - 1;
			num2 = 0;
			double num29 = default(double);
			double num30 = default(double);
			double num31 = default(double);
			double num32 = default(double);
			while (true)
			{
				int num20 = num2;
				int num4 = num19;
				if (num20 > num4)
				{
					break;
				}
				double num21 = 0.0;
				double num22 = 0.0;
				int num23 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num24 = 0;
				while (true)
				{
					int num25 = num24;
					num4 = num23;
					if (num25 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num24].Cells[7].Value, DataGridView2.Rows[num2].Cells[2].Value, false))
					{
						num21 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num24].Cells[28].Value);
						num22 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num24].Cells[29].Value);
					}
					num24++;
				}
				int num26 = DataGridView5.RowCount - 1;
				int num27 = 0;
				while (true)
				{
					int num28 = num27;
					num4 = num26;
					if (num28 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num27].Cells[8].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num27].Cells[7].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num27].Cells[10].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num22 = Conversions.ToDouble(Operators.AddObject((object)num22, DataGridView5.Rows[num27].Cells[11].Value));
							num21 = Conversions.ToDouble(Operators.AddObject((object)num21, DataGridView5.Rows[num27].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num22 = Conversions.ToDouble(Operators.SubtractObject((object)num22, DataGridView5.Rows[num27].Cells[11].Value));
							num21 = Conversions.ToDouble(Operators.SubtractObject((object)num21, DataGridView5.Rows[num27].Cells[12].Value));
						}
					}
					num27++;
				}
				if ((Operators.CompareString(cmbReportType.Text, "Register With Arrears with Name - 14 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register With Arrears without Name - 14 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register With Arrears without Name - 21 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register With Arrears with Name - 21 Heads", false) == 0))
				{
					DataGridView2.Rows[num2].Cells[13 + DataGridView3.RowCount].Value = num21 + num22;
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[14 + DataGridView3.RowCount].Value = Operators.AddObject(Operators.NegateObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num21 + num22));
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[14 + DataGridView3.RowCount].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num21 + num22));
					}
				}
				if (Operators.CompareString(cmbReportType.Text, "Data Sheet", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[13 + DataGridView3.RowCount].Value = num21;
					DataGridView2.Rows[num2].Cells[14 + DataGridView3.RowCount].Value = num22;
					DataGridView2.Rows[num2].Cells[15 + DataGridView3.RowCount].Value = num29 + num30 + num31 + num32;
					DataGridView2.Rows[num2].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
					DataGridView2.Rows[num2].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
					DataGridView2.Rows[num2].Cells[13].Value = num21 + num22;
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[14].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num21 + num22));
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[14].Value = Operators.AddObject(Operators.NegateObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num29 + num30 + num31 + num32));
					}
				}
				num2++;
			}
			int num33 = 0;
			int num34 = DataGridView3.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num35 = num2;
				int num4 = num34;
				if (num35 > num4)
				{
					break;
				}
				int num36 = DataGridView2.RowCount - 1;
				int num14 = 0;
				while (true)
				{
					int num37 = num14;
					num4 = num36;
					if (num37 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView2.Rows[num14].Cells[num2 + 11].Value, (object)0, false))
					{
						num33 = 1;
					}
					num14++;
				}
				if (num33 == 1)
				{
					DataGridView6.Rows.Add();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = num2 + 11;
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = DataGridView2.Columns[num2 + 11].HeaderText;
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[6].Value);
				}
				num33 = 0;
				num2++;
			}
			int num38 = DataGridView2.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num39 = num2;
				int num4 = num38;
				if (num39 > num4)
				{
					break;
				}
				int num40 = DataGridView3.RowCount + 16;
				int num41 = 11;
				while (true)
				{
					int num42 = num41;
					num4 = num40;
					if (num42 > num4)
					{
						break;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[num41].Value)))
					{
						DataGridView2.Rows[num2].Cells[num41].Value = "0";
					}
					num41++;
				}
				num2++;
			}
			int num43 = DataGridView2.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num44 = num2;
				int num4 = num43;
				if (num44 > num4)
				{
					break;
				}
				DataGridView7.Rows.Add();
				DataGridView7.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
				DataGridView7.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
				DataGridView7.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
				DataGridView7.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
				DataGridView7.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
				DataGridView7.Rows[num2].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
				DataGridView7.Rows[num2].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
				DataGridView7.Rows[num2].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value);
				DataGridView7.Rows[num2].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value);
				DataGridView7.Rows[num2].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value);
				DataGridView7.Rows[num2].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value);
				int num45 = DataGridView6.RowCount - 1;
				int num46 = 0;
				while (true)
				{
					int num47 = num46;
					num4 = num45;
					if (num47 > num4)
					{
						break;
					}
					DataGridView7.Rows[num2].Cells[11 + num46].Value = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet((object)DataGridView2.Rows[num2].Cells, (Type)null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num46].Cells[0].Value) }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Value", new object[0], (string[])null, (Type[])null, (bool[])null));
					num46++;
				}
				DataGridView7.Rows[num2].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11 + DataGridView3.RowCount].Value);
				DataGridView7.Rows[num2].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value);
				DataGridView7.Rows[num2].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[13 + DataGridView3.RowCount].Value);
				DataGridView7.Rows[num2].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[14 + DataGridView3.RowCount].Value);
				DataGridView7.Rows[num2].Cells[15 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[15 + DataGridView3.RowCount].Value);
				DataGridView7.Rows[num2].Cells[16 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[16 + DataGridView3.RowCount].Value);
				num2++;
			}
			int num48 = DataGridView7.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num49 = num2;
				int num4 = num48;
				if (num49 > num4)
				{
					break;
				}
				int num50 = DataGridView6.RowCount + 16;
				int num51 = 11;
				while (true)
				{
					int num52 = num51;
					num4 = num50;
					if (num52 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[num51].Value)), Operators.CompareObjectEqual(DataGridView7.Rows[num2].Cells[num51].Value, (object)0, false))))
					{
						DataGridView7.Rows[num2].Cells[num51].Value = 0;
					}
					num51++;
				}
				num2++;
			}
			DataGridView7.Columns[0].Name = "C1";
			DataGridView7.Columns[1].Name = "C2";
			DataGridView7.Columns[2].Name = "C3";
			DataGridView7.Columns[3].Name = "C4";
			DataGridView7.Columns[4].Name = "C5";
			DataGridView7.Columns[5].Name = "C6";
			DataGridView7.Columns[6].Name = "C7";
			DataGridView7.Columns[7].Name = "C8";
			DataGridView7.Columns[8].Name = "C9";
			DataGridView7.Columns[9].Name = "C10";
			DataGridView7.Columns[10].Name = "C11";
			DataGridView7.Columns[11].Name = "C12";
			DataGridView7.Columns[12].Name = "C13";
			DataGridView7.Columns[13].Name = "C14";
			DataGridView7.Columns[14].Name = "C15";
			DataGridView7.Columns[15].Name = "C16";
			DataGridView7.Columns[16].Name = "C17";
			DataGridView7.Columns[17].Name = "C18";
			DataGridView7.Columns[18].Name = "C19";
			DataGridView7.Columns[19].Name = "C20";
			DataGridView7.Columns[20].Name = "C21";
			DataGridView7.Columns[21].Name = "C22";
			DataGridView7.Columns[22].Name = "C23";
			DataGridView7.Columns[23].Name = "C24";
			DataGridView7.Columns[24].Name = "C25";
			DataGridView7.Columns[25].Name = "C26";
			DataGridView7.Columns[26].Name = "C27";
			DataGridView7.Columns[27].Name = "C28";
			DataGridView7.Columns[28].Name = "C29";
			DataGridView7.Columns[29].Name = "C30";
			DataGridView7.Columns[30].Name = "C31";
			DataGridView7.Columns[31].Name = "C32";
			DataGridView7.Columns[32].Name = "C33";
			DataGridView7.Columns[33].Name = "C34";
			DataGridView7.Columns[34].Name = "C35";
			DataGridView7.Columns[35].Name = "C36";
			DataGridView7.Columns[36].Name = "C37";
			DataGridView7.Columns[37].Name = "C38";
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView7.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value));
		}
		ReportDocument val = default(ReportDocument);
		string text = default(string);
		if (Operators.CompareString(cmbReportType.Text.Trim(), "Data Sheet", false) != 0)
		{
			if ((Operators.CompareString(cmbReportType.Text, "Register With Arrears without Name - 14 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register Without Arrears  without Name - 14 Heads", false) == 0))
			{
				val = (ReportDocument)(object)new CReportBillRegister14head();
			}
			if ((Operators.CompareString(cmbReportType.Text, "Register With Arrears with Name - 14 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register Without Arrears with Name - 14 Heads", false) == 0))
			{
				val = (ReportDocument)(object)new CReportBillRegister14headWithName();
			}
			if ((Operators.CompareString(cmbReportType.Text, "Register With Arrears with Name - 21 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register Without Arrears with Name - 21 Heads", false) == 0))
			{
				val = (ReportDocument)(object)new CReportBillRegister21headWithName();
			}
			if ((Operators.CompareString(cmbReportType.Text, "Register With Arrears without Name - 21 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register Without Arrears  without Name - 21 Heads", false) == 0))
			{
				val = (ReportDocument)(object)new CReportBillRegister();
			}
			if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
			{
				text = "Bill Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
			{
				text = "Debit Note Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
			{
				text = "Credit Note Register from ";
			}
		}
		else
		{
			val = (ReportDocument)(object)new CReportDataSheet();
			if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
			{
				text = "Bill & Collection Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
			{
				text = "Debit Note & Collection Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
			{
				text = "Credit Note & Collection Register from ";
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
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		val.SetParameterValue("PeriodDateFrom", (object)lblDateFrom.Text);
		val.SetParameterValue("PeriodDateTo", (object)lblDateTo.Text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
		int num = 1;
		checked
		{
			int num2;
			int num3;
			do
			{
				val.SetParameterValue("H" + num.ToString().Trim() + "", (object)"");
				num++;
				num2 = num;
				num3 = 27;
			}
			while (num2 <= num3);
			int num4 = DataGridView6.RowCount - 1;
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
				val.SetParameterValue("H" + Conversion.Val((object)(num5 + 1)).ToString().Trim() + "", (object)DataGridView6.Rows[num5].Cells[2].Value.ToString().Trim());
				num7 = num5;
				num5++;
			}
			val.SetParameterValue("H" + Conversion.Val((object)(num7 + 2)).ToString().Trim() + "", (object)"Interest");
			val.SetParameterValue("H" + Conversion.Val((object)(num7 + 3)).ToString().Trim() + "", (object)"Total");
			if ((Operators.CompareString(cmbReportType.Text, "Register With Arrears with Name - 14 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register With Arrears without Name - 14 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register With Arrears with Name - 21 Heads", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Register With Arrears without Name - 21 Heads", false) == 0))
			{
				val.SetParameterValue("H" + Conversion.Val((object)(num7 + 4)).ToString().Trim() + "", (object)"Arrears");
				val.SetParameterValue("H" + Conversion.Val((object)(num7 + 5)).ToString().Trim() + "", (object)"Total Dues");
			}
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			MyProject.Forms.frmCRShow.ShowDialog();
			MyProject.Forms.frmCRShow.Dispose();
			grpVisible.Visible = false;
			Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			Constant.dateRangeto = Constant.socFYEND.ToString();
			Constant.NumberRangeFrom = 1;
			Constant.NumberRangeto = 999999;
			Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			rb1.Checked = true;
			rb5.Checked = true;
			rb7.Checked = true;
		}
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

	private void rb1_Click(object sender, EventArgs e)
	{
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
	}

	private void rb5_Click(object sender, EventArgs e)
	{
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
	}

	private void rb6_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigNumberRange.txtFromNumber.Text = Conversions.ToString(0);
		MyProject.Forms.frmDigNumberRange.txtToNumber.Text = Conversions.ToString(999999);
		MyProject.Forms.frmDigNumberRange.ShowDialog();
		if (MyProject.Forms.frmDigNumberRange.DialogResult == DialogResult.OK)
		{
			if (!Versioned.IsNumeric((object)MyProject.Forms.frmDigNumberRange.txtFromNumber.Text))
			{
				MyProject.Forms.frmDigNumberRange.txtFromNumber.Text = Conversions.ToString(0);
			}
			if (!Versioned.IsNumeric((object)MyProject.Forms.frmDigNumberRange.txtToNumber.Text))
			{
				MyProject.Forms.frmDigNumberRange.txtToNumber.Text = Conversions.ToString(999999);
			}
			Constant.NumberRangeFrom = Conversions.ToInteger(MyProject.Forms.frmDigNumberRange.txtFromNumber.Text);
			Constant.NumberRangeto = Conversions.ToInteger(MyProject.Forms.frmDigNumberRange.txtToNumber.Text);
		}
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
}
