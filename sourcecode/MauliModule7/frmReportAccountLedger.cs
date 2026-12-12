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
public class frmReportAccountLedger : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("lblAccTo")]
	private Label _lblAccTo;

	[AccessedThroughProperty("lblAccForm")]
	private Label _lblAccForm;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("Rb1")]
	private RadioButton _Rb1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("cmbMonthlyBreak")]
	private ComboBox _cmbMonthlyBreak;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("cmbPrintDetail")]
	private ComboBox _cmbPrintDetail;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtHeading")]
	private TextBox _txtHeading;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbBalance")]
	private ComboBox _cmbBalance;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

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

	internal virtual Label lblAccTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccTo = value;
		}
	}

	internal virtual Label lblAccForm
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccForm = value;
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

	internal virtual ComboBox cmbMonthlyBreak
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMonthlyBreak;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMonthlyBreak = value;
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

	internal virtual ComboBox cmbPrintDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrintDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPrintDetail = value;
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

	internal virtual TextBox txtHeading
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHeading;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHeading = value;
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

	internal virtual ComboBox cmbBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBalance = value;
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

	[DebuggerNonUserCode]
	public frmReportAccountLedger()
	{
		base.Load += frmReportAccountLedger_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportAccountLedger));
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.lblAccTo = new System.Windows.Forms.Label();
		this.lblAccForm = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.Rb1 = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.cmbMonthlyBreak = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbPrintDetail = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtHeading = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbBalance = new System.Windows.Forms.ComboBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.SuspendLayout();
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView5;
		System.Drawing.Point location = new System.Drawing.Point(6, 119);
		dataGridView.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView5;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView5.TabIndex = 29;
		this.lblAccTo.AutoSize = true;
		System.Windows.Forms.Label label = this.lblAccTo;
		location = new System.Drawing.Point(19, 83);
		label.Location = location;
		this.lblAccTo.Name = "lblAccTo";
		System.Windows.Forms.Label label2 = this.lblAccTo;
		size = new System.Drawing.Size(34, 13);
		label2.Size = size;
		this.lblAccTo.TabIndex = 28;
		this.lblAccTo.Text = "F-003";
		this.lblAccForm.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblAccForm;
		location = new System.Drawing.Point(19, 70);
		label3.Location = location;
		this.lblAccForm.Name = "lblAccForm";
		System.Windows.Forms.Label label4 = this.lblAccForm;
		size = new System.Drawing.Size(34, 13);
		label4.Size = size;
		this.lblAccForm.TabIndex = 27;
		this.lblAccForm.Text = "F-001";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(65, 174);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label6.Size = size;
		this.Label1.TabIndex = 26;
		this.Label1.Text = "Narration";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbNarration;
		location = new System.Drawing.Point(170, 171);
		comboBox.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbNarration;
		size = new System.Drawing.Size(77, 21);
		comboBox2.Size = size;
		this.cmbNarration.TabIndex = 6;
		this.cmbNarration.Text = "No";
		this.GroupBox2.Controls.Add(this.rb2);
		this.GroupBox2.Controls.Add(this.Rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(54, 63);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(209, 42);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "     Date Range   ";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb2;
		location = new System.Drawing.Point(116, 14);
		radioButton.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton2 = this.rb2;
		size = new System.Drawing.Size(55, 17);
		radioButton2.Size = size;
		this.rb2.TabIndex = 2;
		this.rb2.TabStop = true;
		this.rb2.Text = "Period";
		this.rb2.UseVisualStyleBackColor = true;
		this.Rb1.AutoSize = true;
		System.Windows.Forms.RadioButton rb = this.Rb1;
		location = new System.Drawing.Point(17, 15);
		rb.Location = location;
		this.Rb1.Name = "Rb1";
		System.Windows.Forms.RadioButton rb2 = this.Rb1;
		size = new System.Drawing.Size(36, 17);
		rb2.Size = size;
		this.Rb1.TabIndex = 1;
		this.Rb1.TabStop = true;
		this.Rb1.Text = "All";
		this.Rb1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(54, 116);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(209, 43);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "    Account Code Range";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb4;
		location = new System.Drawing.Point(116, 17);
		radioButton3.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton4 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton4.Size = size;
		this.rb4.TabIndex = 5;
		this.rb4.TabStop = true;
		this.rb4.Text = "Selected";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb3;
		location = new System.Drawing.Point(18, 17);
		radioButton5.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton6 = this.rb3;
		size = new System.Drawing.Size(36, 17);
		radioButton6.Size = size;
		this.rb3.TabIndex = 0;
		this.rb3.TabStop = true;
		this.rb3.Text = "All";
		this.rb3.UseVisualStyleBackColor = true;
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[3] { "Normal", "with Summary", "Only Summary" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbReportType;
		location = new System.Drawing.Point(22, 115);
		comboBox3.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbReportType;
		size = new System.Drawing.Size(31, 21);
		comboBox4.Size = size;
		this.cmbReportType.TabIndex = 22;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(108, 306);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(100, 39);
		button2.Size = size;
		this.btnPrint.TabIndex = 10;
		this.btnPrint.Text = "&Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 103);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 20;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView1;
		location = new System.Drawing.Point(6, 135);
		dataGridView5.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView1.TabIndex = 19;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView3;
		location = new System.Drawing.Point(6, 55);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 30;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView4;
		location = new System.Drawing.Point(6, 83);
		dataGridView9.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView4.TabIndex = 31;
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.mtxtDate);
		this.grpVisible.Controls.Add(this.lblAccForm);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.lblAccTo);
		this.grpVisible.Controls.Add(this.cmbReportType);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView5);
		System.Windows.Forms.GroupBox groupBox5 = this.grpVisible;
		location = new System.Drawing.Point(283, 181);
		groupBox5.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox6 = this.grpVisible;
		size = new System.Drawing.Size(21, 173);
		groupBox6.Size = size;
		this.grpVisible.TabIndex = 32;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "As On";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDateTo;
		location = new System.Drawing.Point(10, 52);
		label7.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label8 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "Label5";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateFrom;
		location = new System.Drawing.Point(10, 39);
		label9.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label10 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "Label4";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(6, 12);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 7;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(6, 68);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 35;
		this.cmbMonthlyBreak.FormattingEnabled = true;
		this.cmbMonthlyBreak.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbMonthlyBreak;
		location = new System.Drawing.Point(170, 203);
		comboBox5.Location = location;
		this.cmbMonthlyBreak.Name = "cmbMonthlyBreak";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbMonthlyBreak;
		size = new System.Drawing.Size(77, 21);
		comboBox6.Size = size;
		this.cmbMonthlyBreak.TabIndex = 7;
		this.cmbMonthlyBreak.Text = "No";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(65, 206);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(75, 13);
		label12.Size = size;
		this.Label2.TabIndex = 34;
		this.Label2.Text = "Monthly Break";
		this.cmbPrintDetail.FormattingEnabled = true;
		this.cmbPrintDetail.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbPrintDetail;
		location = new System.Drawing.Point(170, 236);
		comboBox7.Location = location;
		this.cmbPrintDetail.Name = "cmbPrintDetail";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbPrintDetail;
		size = new System.Drawing.Size(77, 21);
		comboBox8.Size = size;
		this.cmbPrintDetail.TabIndex = 8;
		this.cmbPrintDetail.Text = "No";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(65, 239);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(58, 13);
		label14.Size = size;
		this.Label3.TabIndex = 37;
		this.Label3.Text = "Print Detail";
		System.Windows.Forms.TextBox textBox = this.txtHeading;
		location = new System.Drawing.Point(714, 395);
		textBox.Location = location;
		this.txtHeading.Name = "txtHeading";
		System.Windows.Forms.TextBox textBox2 = this.txtHeading;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtHeading.TabIndex = 38;
		this.txtHeading.Text = "General Ledger For Period :";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(89, 24);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(136, 20);
		label16.Size = size;
		this.Label4.TabIndex = 39;
		this.Label4.Text = "Account Ledger";
		System.Windows.Forms.Label label17 = this.Label5;
		location = new System.Drawing.Point(65, 262);
		label17.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label18 = this.Label5;
		size = new System.Drawing.Size(99, 32);
		label18.Size = size;
		this.Label5.TabIndex = 41;
		this.Label5.Text = "Balance after   Each Transaction";
		this.cmbBalance.FormattingEnabled = true;
		this.cmbBalance.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbBalance;
		location = new System.Drawing.Point(170, 268);
		comboBox9.Location = location;
		this.cmbBalance.Name = "cmbBalance";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbBalance;
		size = new System.Drawing.Size(77, 21);
		comboBox10.Size = size;
		this.cmbBalance.TabIndex = 9;
		this.cmbBalance.Text = "No";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.cmbBalance);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtHeading);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.cmbPrintDetail);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbMonthlyBreak);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbNarration);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnPrint);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportAccountLedger";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Account Ledger";
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportAccountLedger_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		Rb1.Checked = true;
		rb3.Checked = true;
		lblAccForm.Text = "";
		lblAccTo.Text = "";
	}

	public DataSet GetFillGrid()
	{
		DataGridView1.DataSource = null;
		DataGridView1.ColumnCount = 0;
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeFrom);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeto);
		checked
		{
			if ((Operators.CompareString(lblAccForm.Text, "", false) == 0) | (Operators.CompareString(lblAccTo.Text, "", false) == 0))
			{
				lblAccForm.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[0].Cells[7].Value.ToString();
				lblAccTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1].Cells[7].Value.ToString();
			}
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocAccountMain.SocAccountType) = 1) AND ((SocAccount.AccCode)>='" + lblAccForm.Text.Trim() + "' And (SocAccount.AccCode)<='" + lblAccTo.Text.Trim() + "')) ORDER BY SocAccount.AccCode", oleDbConnection);
			DataTable dataTable = new DataTable("SocAccountMain");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView1.DataSource = dataTable;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			oleDbConnection.Close();
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccount.AccCode, SocAccount.AccName, SocMember.MemCode, SocMember.MemName, SocTran.* FROM ((SocTran LEFT JOIN SocAccountMain ON SocTran.SocAccountMainId = SocAccountMain.SocAccountMainId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranType)<>'OPBR' And (SocTran.SocTranType)<>'MBil' And (SocTran.SocTranType)<>'MDbn' And (SocTran.SocTranType)<>'MCrn')) ORDER BY SocTran.SocAccountMainId, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			oleDbConnection.Close();
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccount.AccCode, SocAccount.AccName, SocMember.MemCode, SocMember.MemName, SocTran.* FROM ((SocTran LEFT JOIN SocAccountMain ON SocTran.SocAccountMainId = SocAccountMain.SocAccountMainId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranType)<>'OPBR' And (SocTran.SocTranType)<>'MBil' And (SocTran.SocTranType)<>'MDbn' And (SocTran.SocTranType)<>'MCrn')) ORDER BY SocTran.SocAccountMainId, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo", oleDbConnection);
			DataTable dataTable3 = new DataTable("SocTran");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView6.DataSource = dataTable3;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			oleDbConnection.Close();
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM (SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocTran ON SocAccountMain.SocAccountMainId = SocTran.SocAccountMainId WHERE(((SocTran.SocTranDate) < #" + Constant.dateRangeFrom + "#) And ((SocTran.SocTranType) <> 'OPBR') And ((SocAccountMain.SocAccountType) = 1)) GROUP BY SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName ORDER BY SocAccountMain.SocAccountMainId, SocAccount.AccName", oleDbConnection);
			DataTable dataTable4 = new DataTable("SocTran");
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView3.DataSource = dataTable4;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			oleDbConnection.Close();
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocAccount.AccCode, SocAccount.AccName, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount, SocTran.SocAccountMainId, SocTran.SocTranDate, SocTran.SocTranType, SocAccountMain.SocAccountType FROM ((SocTran LEFT JOIN SocAccountMain ON SocTran.SocAccountMainId = SocAccountMain.SocAccountMainId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId GROUP BY SocAccount.AccCode, SocAccount.AccName, SocTran.SocAccountMainId, SocTran.SocTranDate, SocTran.SocTranType, SocAccountMain.SocAccountType HAVING (((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranType)='MBil' Or (SocTran.SocTranType)='MDbn' Or (SocTran.SocTranType)='MCrn') AND ((SocAccountMain.SocAccountType)=1)) ORDER BY SocTran.SocAccountMainId, SocTran.SocTranDate, SocTran.SocTranType", oleDbConnection);
			DataTable dataTable5 = new DataTable("SocTran");
			oleDbDataAdapter5.Fill(dataTable5);
			DataGridView4.DataSource = dataTable5;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			oleDbConnection.Close();
			int num = 0;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			DataGridView5.RowCount = 0;
			DataGridView5.ColumnCount = 21;
			DataGridView1.Columns.Add("Tran", "Tran");
			DataGridView1.Columns.Add("Closing", "Closing");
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
				int num6 = DataGridView3.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num3].Cells[2].Value.ToString().Trim(), DataGridView3.Rows[num7].Cells[1].Value.ToString().Trim(), false) == 0)
					{
						DataGridView1.Rows[num3].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num7].Cells[3].Value);
					}
					num7++;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[4].Value)))
				{
					DataGridView1.Rows[num3].Cells[4].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[5].Value)))
				{
					DataGridView1.Rows[num3].Cells[5].Value = 0;
				}
				DataGridView1.Rows[num3].Cells[6].Value = Operators.AddObject(DataGridView1.Rows[num3].Cells[4].Value, DataGridView1.Rows[num3].Cells[5].Value);
				num3++;
			}
			int num9 = DataGridView1.RowCount - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num5 = num9;
				if (num11 > num5)
				{
					break;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
				DataGridView5.Rows[num].Cells[1].Value = "O";
				DataGridView5.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
				DataGridView5.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[3].Value);
				DataGridView5.Rows[num].Cells[4].Value = Constant.dateRangeFrom;
				DataGridView5.Rows[num].Cells[17].Value = DateAndTime.Year(Conversions.ToDate(MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeFrom)));
				DataGridView5.Rows[num].Cells[18].Value = DateAndTime.Month(Conversions.ToDate(MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeFrom)));
				DataGridView5.Rows[num].Cells[19].Value = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeFrom).Substring(1, 2);
				DataGridView5.Rows[num].Cells[7].Value = "Opening Balance";
				if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView1.Rows[num10].Cells[6].Value, (object)0, false))
				{
					DataGridView5.Rows[num].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[6].Value);
				}
				else
				{
					DataGridView5.Rows[num].Cells[9].Value = Operators.NegateObject(DataGridView1.Rows[num10].Cells[6].Value);
				}
				num++;
				int num12 = DataGridView4.RowCount - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num5 = num12;
					if (num14 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num10].Cells[2].Value.ToString().Trim(), DataGridView4.Rows[num13].Cells[0].Value.ToString().Trim(), false) == 0)
					{
						DataGridView5.Rows.Add();
						DataGridView5.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
						DataGridView5.Rows[num].Cells[1].Value = "T";
						DataGridView5.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
						DataGridView5.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[3].Value);
						DataGridView5.Rows[num].Cells[4].Value = DataGridView4.Rows[num13].Cells[4].Value.ToString().Substring(0, 10);
						DataGridView5.Rows[num].Cells[17].Value = DateAndTime.Year(Conversions.ToDate(DataGridView4.Rows[num13].Cells[4].Value));
						DataGridView5.Rows[num].Cells[18].Value = DateAndTime.Month(Conversions.ToDate(DataGridView4.Rows[num13].Cells[4].Value));
						DataGridView5.Rows[num].Cells[19].Value = DataGridView4.Rows[num13].Cells[4].Value.ToString().Substring(1, 2);
						DataGridView5.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num13].Cells[5].Value);
						DataGridView5.Rows[num].Cells[7].Value = "Summary Posting";
						if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView4.Rows[num13].Cells[2].Value, (object)0, false))
						{
							DataGridView5.Rows[num].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num13].Cells[2].Value);
						}
						else
						{
							DataGridView5.Rows[num].Cells[9].Value = Operators.NegateObject(DataGridView4.Rows[num13].Cells[2].Value);
						}
						num++;
					}
					num13++;
				}
				int num15 = DataGridView2.RowCount - 1;
				int num16 = 0;
				while (true)
				{
					int num17 = num16;
					num5 = num15;
					if (num17 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num10].Cells[2].Value.ToString().Trim(), DataGridView2.Rows[num16].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						int num18 = 0;
						int num19 = DataGridView6.RowCount - 1;
						int num20 = 0;
						while (true)
						{
							int num21 = num20;
							num5 = num19;
							if (num21 > num5)
							{
								break;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)(Operators.CompareString(DataGridView6.Rows[num20].Cells[12].Value.ToString().Trim(), DataGridView2.Rows[num16].Cells[12].Value.ToString().Trim(), false) == 0), Operators.CompareObjectEqual(DataGridView6.Rows[num20].Cells[13].Value, DataGridView2.Rows[num16].Cells[13].Value, false)), Operators.CompareObjectNotEqual(DataGridView6.Rows[num20].Cells[6].Value, DataGridView2.Rows[num16].Cells[6].Value, false))))
							{
								num18++;
							}
							num20++;
						}
						if (num18 == 1)
						{
							int num22 = DataGridView6.RowCount - 1;
							int num23 = 0;
							while (true)
							{
								int num24 = num23;
								num5 = num22;
								if (num24 > num5)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)(Operators.CompareString(DataGridView6.Rows[num23].Cells[12].Value.ToString().Trim(), DataGridView2.Rows[num16].Cells[12].Value.ToString().Trim(), false) == 0), Operators.CompareObjectEqual(DataGridView6.Rows[num23].Cells[13].Value, DataGridView2.Rows[num16].Cells[13].Value, false)), Operators.CompareObjectNotEqual(DataGridView6.Rows[num23].Cells[6].Value, DataGridView2.Rows[num16].Cells[6].Value, false))))
								{
									DataGridView5.Rows.Add();
									DataGridView5.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
									DataGridView5.Rows[num].Cells[1].Value = "T";
									DataGridView5.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
									DataGridView5.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[3].Value);
									DataGridView5.Rows[num].Cells[4].Value = DataGridView2.Rows[num16].Cells[14].Value.ToString().Substring(0, 10);
									DataGridView5.Rows[num].Cells[17].Value = DateAndTime.Year(Conversions.ToDate(DataGridView2.Rows[num16].Cells[14].Value));
									DataGridView5.Rows[num].Cells[18].Value = DateAndTime.Month(Conversions.ToDate(DataGridView2.Rows[num16].Cells[14].Value));
									DataGridView5.Rows[num].Cells[19].Value = DataGridView2.Rows[num16].Cells[14].Value.ToString().Substring(1, 2);
									DataGridView5.Rows[num].Cells[5].Value = DataGridView6.Rows[num23].Cells[12].Value.ToString().Trim() + "-" + DataGridView6.Rows[num23].Cells[13].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[6].Value = DataGridView6.Rows[num23].Cells[2].Value.ToString().Trim() + DataGridView6.Rows[num23].Cells[4].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[7].Value = DataGridView6.Rows[num23].Cells[3].Value.ToString().Trim() + DataGridView6.Rows[num23].Cells[5].Value.ToString().Trim();
									if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num16].Cells[19].Value, (object)0, false))
									{
										DataGridView5.Rows[num].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[19].Value);
									}
									else
									{
										DataGridView5.Rows[num].Cells[9].Value = Operators.NegateObject(DataGridView2.Rows[num16].Cells[19].Value);
									}
									DataGridView5.Rows[num].Cells[11].Value = DataGridView2.Rows[num16].Cells[22].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[12].Value = DataGridView2.Rows[num16].Cells[23].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[13].Value = DataGridView2.Rows[num16].Cells[24].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[14].Value = DataGridView2.Rows[num16].Cells[25].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[15].Value = DataGridView2.Rows[num16].Cells[26].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[16].Value = DataGridView2.Rows[num16].Cells[27].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[20].Value = DataGridView2.Rows[num16].Cells[23].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[24].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[25].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[26].Value.ToString().Trim();
									num++;
								}
								num23++;
							}
						}
						int num25 = 0;
						if (num18 > 1)
						{
							int num26 = DataGridView6.RowCount - 1;
							int num27 = 0;
							while (true)
							{
								int num28 = num27;
								num5 = num26;
								if (num28 > num5)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject((object)(Operators.CompareString(DataGridView6.Rows[num27].Cells[12].Value.ToString().Trim(), DataGridView2.Rows[num16].Cells[12].Value.ToString().Trim(), false) == 0), Operators.CompareObjectEqual(DataGridView6.Rows[num27].Cells[13].Value, DataGridView2.Rows[num16].Cells[13].Value, false)), Operators.CompareObjectNotEqual(DataGridView6.Rows[num27].Cells[6].Value, DataGridView2.Rows[num16].Cells[6].Value, false)), (object)(num25 == 0))))
								{
									DataGridView5.Rows.Add();
									DataGridView5.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
									DataGridView5.Rows[num].Cells[1].Value = "T";
									DataGridView5.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
									DataGridView5.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[3].Value);
									DataGridView5.Rows[num].Cells[4].Value = DataGridView2.Rows[num16].Cells[14].Value.ToString().Substring(0, 10);
									DataGridView5.Rows[num].Cells[17].Value = DateAndTime.Year(Conversions.ToDate(DataGridView2.Rows[num16].Cells[14].Value));
									DataGridView5.Rows[num].Cells[18].Value = DateAndTime.Month(Conversions.ToDate(DataGridView2.Rows[num16].Cells[14].Value));
									DataGridView5.Rows[num].Cells[19].Value = DataGridView2.Rows[num16].Cells[14].Value.ToString().Substring(1, 2);
									DataGridView5.Rows[num].Cells[5].Value = DataGridView2.Rows[num16].Cells[12].Value.ToString().Trim() + "-" + DataGridView2.Rows[num16].Cells[13].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[7].Value = "Summary";
									if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num16].Cells[19].Value, (object)0, false))
									{
										DataGridView5.Rows[num].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[19].Value);
									}
									else
									{
										DataGridView5.Rows[num].Cells[9].Value = Operators.NegateObject(DataGridView2.Rows[num16].Cells[19].Value);
									}
									DataGridView5.Rows[num].Cells[11].Value = DataGridView2.Rows[num16].Cells[22].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[12].Value = DataGridView2.Rows[num16].Cells[23].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[13].Value = DataGridView2.Rows[num16].Cells[24].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[14].Value = DataGridView2.Rows[num16].Cells[25].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[15].Value = DataGridView2.Rows[num16].Cells[26].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[16].Value = DataGridView2.Rows[num16].Cells[27].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[20].Value = DataGridView2.Rows[num16].Cells[23].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[24].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[25].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[26].Value.ToString().Trim();
									num++;
									num25 = 1;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)(Operators.CompareString(DataGridView6.Rows[num27].Cells[12].Value.ToString().Trim(), DataGridView2.Rows[num16].Cells[12].Value.ToString().Trim(), false) == 0), Operators.CompareObjectEqual(DataGridView6.Rows[num27].Cells[13].Value, DataGridView2.Rows[num16].Cells[13].Value, false)), Operators.CompareObjectNotEqual(DataGridView6.Rows[num27].Cells[6].Value, DataGridView2.Rows[num16].Cells[6].Value, false))))
								{
									DataGridView5.Rows.Add();
									DataGridView5.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
									DataGridView5.Rows[num].Cells[1].Value = "T1";
									DataGridView5.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
									DataGridView5.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[3].Value);
									DataGridView5.Rows[num].Cells[4].Value = DataGridView2.Rows[num16].Cells[14].Value.ToString().Substring(0, 10);
									DataGridView5.Rows[num].Cells[17].Value = DateAndTime.Year(Conversions.ToDate(DataGridView2.Rows[num16].Cells[14].Value));
									DataGridView5.Rows[num].Cells[18].Value = DateAndTime.Month(Conversions.ToDate(DataGridView2.Rows[num16].Cells[14].Value));
									DataGridView5.Rows[num].Cells[19].Value = DataGridView2.Rows[num16].Cells[14].Value.ToString().Substring(1, 2);
									DataGridView5.Rows[num].Cells[5].Value = DataGridView6.Rows[num27].Cells[12].Value.ToString().Trim() + "-" + DataGridView6.Rows[num27].Cells[13].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[6].Value = DataGridView6.Rows[num27].Cells[2].Value.ToString().Trim() + DataGridView6.Rows[num27].Cells[4].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[7].Value = DataGridView6.Rows[num27].Cells[3].Value.ToString().Trim() + DataGridView6.Rows[num27].Cells[5].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num27].Cells[19].Value);
									DataGridView5.Rows[num].Cells[11].Value = DataGridView6.Rows[num27].Cells[22].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[12].Value = DataGridView2.Rows[num16].Cells[23].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[13].Value = DataGridView2.Rows[num16].Cells[24].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[14].Value = DataGridView2.Rows[num16].Cells[25].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[15].Value = DataGridView2.Rows[num16].Cells[26].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[16].Value = DataGridView2.Rows[num16].Cells[27].Value.ToString().Trim();
									DataGridView5.Rows[num].Cells[20].Value = DataGridView2.Rows[num16].Cells[23].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[24].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[25].Value.ToString().Trim() + DataGridView2.Rows[num16].Cells[26].Value.ToString().Trim();
									num++;
								}
								num27++;
							}
						}
					}
					num16++;
				}
				num10++;
			}
			DataGridView5.Columns[0].Name = "C1";
			DataGridView5.Columns[1].Name = "C2";
			DataGridView5.Columns[2].Name = "C3";
			DataGridView5.Columns[3].Name = "C4";
			DataGridView5.Columns[4].Name = "C5";
			DataGridView5.Columns[5].Name = "C6";
			DataGridView5.Columns[6].Name = "C7";
			DataGridView5.Columns[7].Name = "C8";
			DataGridView5.Columns[8].Name = "C9";
			DataGridView5.Columns[9].Name = "C10";
			DataGridView5.Columns[10].Name = "C11";
			DataGridView5.Columns[11].Name = "C12";
			DataGridView5.Columns[12].Name = "C13";
			DataGridView5.Columns[13].Name = "C14";
			DataGridView5.Columns[14].Name = "C15";
			DataGridView5.Columns[15].Name = "C16";
			DataGridView5.Columns[16].Name = "C17";
			DataGridView5.Columns[17].Name = "C18";
			DataGridView5.Columns[18].Name = "C19";
			DataGridView5.Columns[19].Name = "C20";
			DataGridView5.Columns[20].Name = "C21";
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value));
		}
		ReportDocument val = (ReportDocument)((Operators.CompareString(cmbBalance.Text, "Yes", false) != 0) ? ((object)new CReprotLedger()) : ((object)new CReprotLedgerBalance()));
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
		val.SetParameterValue("TitleLine1", (object)txtHeading.Text);
		val.SetParameterValue("PeriodDateFrom", (object)lblDateFrom.Text);
		val.SetParameterValue("PeriodDateTo", (object)lblDateTo.Text);
		val.SetParameterValue("PNarration", (object)cmbNarration.Text);
		val.SetParameterValue("PDetail", (object)cmbPrintDetail.Text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("MBreak", (object)cmbMonthlyBreak.Text);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		Rb1.Checked = true;
		rb3.Checked = true;
		lblAccForm.Text = "";
		lblAccTo.Text = "";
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

	public string CheckRange()
	{
		if (rb4.Checked)
		{
			MyProject.Forms.frmDigAccountSelection.lblMemFrom.Text = lblAccForm.Text;
			MyProject.Forms.frmDigAccountSelection.lblMemTo.Text = lblAccTo.Text;
			MyProject.Forms.frmDigAccountSelection.ShowDialog();
			if (MyProject.Forms.frmDigAccountSelection.DialogResult == DialogResult.OK)
			{
				lblAccForm.Text = MyProject.Forms.frmDigAccountSelection.lblMemFrom.Text;
				lblAccTo.Text = MyProject.Forms.frmDigAccountSelection.lblMemTo.Text;
			}
		}
		else if (rb3.Checked)
		{
			lblAccForm.Text = "";
			lblAccTo.Text = "";
			MyProject.Forms.frmDigAccountSelection.lblMemNameFrom.Text = "";
			MyProject.Forms.frmDigAccountSelection.lblMemNameTo.Text = "";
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
}
