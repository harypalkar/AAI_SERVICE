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
using CrystalDecisions.Shared;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class FrmReportTrialBalance : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("cmbIndex")]
	private ComboBox _cmbIndex;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("cmbZeroBalance")]
	private ComboBox _cmbZeroBalance;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("grpPeriod")]
	private GroupBox _grpPeriod;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("btnShowReport")]
	private Button _btnShowReport;

	[AccessedThroughProperty("grpPrint")]
	private GroupBox _grpPrint;

	[AccessedThroughProperty("btnCancle")]
	private Button _btnCancle;

	[AccessedThroughProperty("grpShowReport")]
	private GroupBox _grpShowReport;

	[AccessedThroughProperty("lblFileName")]
	private Label _lblFileName;

	[AccessedThroughProperty("lblBOA")]
	private Label _lblBOA;

	private int rk;

	private int balcol;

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
			KeyEventHandler value2 = cmbIndex_KeyDown;
			if (_cmbIndex != null)
			{
				_cmbIndex.KeyDown -= value2;
			}
			_cmbIndex = value;
			if (_cmbIndex != null)
			{
				_cmbIndex.KeyDown += value2;
			}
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

	internal virtual ComboBox cmbType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbType_SelectedIndexChanged;
			KeyEventHandler value3 = cmbType_KeyDown;
			if (_cmbType != null)
			{
				_cmbType.SelectedIndexChanged -= value2;
				_cmbType.KeyDown -= value3;
			}
			_cmbType = value;
			if (_cmbType != null)
			{
				_cmbType.SelectedIndexChanged += value2;
				_cmbType.KeyDown += value3;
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
			EventHandler value3 = mtxtDate_GotFocus;
			KeyEventHandler value4 = mtxtDate_KeyDown;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated -= value2;
				_mtxtDate.GotFocus -= value3;
				_mtxtDate.KeyDown -= value4;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated += value2;
				_mtxtDate.GotFocus += value3;
				_mtxtDate.KeyDown += value4;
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

	internal virtual ComboBox cmbZeroBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbZeroBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbZeroBalance_KeyDown;
			if (_cmbZeroBalance != null)
			{
				_cmbZeroBalance.KeyDown -= value2;
			}
			_cmbZeroBalance = value;
			if (_cmbZeroBalance != null)
			{
				_cmbZeroBalance.KeyDown += value2;
			}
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

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpPeriod
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPeriod = value;
		}
	}

	internal virtual MaskedTextBox mtxtDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtDateFrom_GotFocus;
			EventHandler value3 = mtxtDateFrom_Validated;
			KeyEventHandler value4 = mtxtDateFrom_KeyDown;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.GotFocus -= value2;
				_mtxtDateFrom.Validated -= value3;
				_mtxtDateFrom.KeyDown -= value4;
			}
			_mtxtDateFrom = value;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.GotFocus += value2;
				_mtxtDateFrom.Validated += value3;
				_mtxtDateFrom.KeyDown += value4;
			}
		}
	}

	internal virtual MaskedTextBox mtxtDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtDateTo_Validated;
			KeyEventHandler value3 = mtxtDateTo_KeyDown;
			EventHandler value4 = mtxtDateTo_GotFocus;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.Validated -= value2;
				_mtxtDateTo.KeyDown -= value3;
				_mtxtDateTo.GotFocus -= value4;
			}
			_mtxtDateTo = value;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.Validated += value2;
				_mtxtDateTo.KeyDown += value3;
				_mtxtDateTo.GotFocus += value4;
			}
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
			DataGridViewCellEventHandler value2 = DataGridView7_CellDoubleClick;
			KeyEventHandler value3 = DataGridView7_KeyDown;
			if (_DataGridView7 != null)
			{
				_DataGridView7.CellDoubleClick -= value2;
				_DataGridView7.KeyDown -= value3;
			}
			_DataGridView7 = value;
			if (_DataGridView7 != null)
			{
				_DataGridView7.CellDoubleClick += value2;
				_DataGridView7.KeyDown += value3;
			}
		}
	}

	internal virtual Button btnShowReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowReport_Click;
			if (_btnShowReport != null)
			{
				_btnShowReport.Click -= value2;
			}
			_btnShowReport = value;
			if (_btnShowReport != null)
			{
				_btnShowReport.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrint = value;
		}
	}

	internal virtual Button btnCancle
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancle_Click;
			if (_btnCancle != null)
			{
				_btnCancle.Click -= value2;
			}
			_btnCancle = value;
			if (_btnCancle != null)
			{
				_btnCancle.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpShowReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShowReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShowReport = value;
		}
	}

	internal virtual Label lblFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFileName = value;
		}
	}

	internal virtual Label lblBOA
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBOA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBOA = value;
		}
	}

	[DebuggerNonUserCode]
	public FrmReportTrialBalance()
	{
		base.KeyDown += FrmReportTrialBalance_KeyDown;
		base.Load += FrmReportTrialBalance_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.FrmReportTrialBalance));
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.cmbIndex = new System.Windows.Forms.ComboBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.cmbZeroBalance = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpPeriod = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.btnShowReport = new System.Windows.Forms.Button();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.btnCancle = new System.Windows.Forms.Button();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.lblFileName = new System.Windows.Forms.Label();
		this.lblBOA = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.grpVisible.SuspendLayout();
		this.grpPeriod.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		this.grpPrint.SuspendLayout();
		this.grpShowReport.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnPrint;
		System.Drawing.Point location = new System.Drawing.Point(76, 19);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 11;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 21);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 1;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(7, 38);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 20;
		this.cmbIndex.FormattingEnabled = true;
		this.cmbIndex.Items.AddRange(new object[2] { "Codewise", "Groupwise" });
		System.Windows.Forms.ComboBox comboBox = this.cmbIndex;
		location = new System.Drawing.Point(98, 66);
		comboBox.Location = location;
		this.cmbIndex.Name = "cmbIndex";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbIndex;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbIndex.TabIndex = 2;
		this.cmbIndex.Text = "Codewise";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 57);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 4;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(6, 72);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 5;
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[3] { "Opening", "Closing", "Period" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbType;
		location = new System.Drawing.Point(98, 22);
		comboBox3.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbType;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.cmbType.TabIndex = 1;
		this.cmbType.Text = "Opening";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label = this.lblDateTo;
		location = new System.Drawing.Point(3, 118);
		label.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label2 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblDateTo.TabIndex = 8;
		this.lblDateTo.Text = "Label1";
		this.GroupBox2.Controls.Add(this.mtxtDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(26, 252);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(193, 42);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "As On";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(72, 14);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 8;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(23, 25);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(69, 13);
		label4.Size = size;
		this.Label1.TabIndex = 18;
		this.Label1.Text = "Trial Balance";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(23, 69);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(31, 13);
		label6.Size = size;
		this.Label2.TabIndex = 19;
		this.Label2.Text = "Type";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(6, 89);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 20;
		this.cmbZeroBalance.FormattingEnabled = true;
		this.cmbZeroBalance.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbZeroBalance;
		location = new System.Drawing.Point(141, 113);
		comboBox5.Location = location;
		this.cmbZeroBalance.Name = "cmbZeroBalance";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbZeroBalance;
		size = new System.Drawing.Size(78, 21);
		comboBox6.Size = size;
		this.cmbZeroBalance.TabIndex = 3;
		this.cmbZeroBalance.Text = "No";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(24, 116);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(101, 13);
		label8.Size = size;
		this.Label3.TabIndex = 22;
		this.Label3.Text = "Show Zero Balance";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(6, 118);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 23;
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox3 = this.grpVisible;
		location = new System.Drawing.Point(786, 541);
		groupBox3.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox4 = this.grpVisible;
		size = new System.Drawing.Size(23, 150);
		groupBox4.Size = size;
		this.grpVisible.TabIndex = 24;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(382, 302);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button4.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpPeriod.Controls.Add(this.mtxtDateFrom);
		this.grpPeriod.Controls.Add(this.mtxtDateTo);
		this.grpPeriod.Controls.Add(this.Label4);
		this.grpPeriod.Controls.Add(this.lblDateFrom);
		System.Windows.Forms.GroupBox groupBox5 = this.grpPeriod;
		location = new System.Drawing.Point(26, 160);
		groupBox5.Location = location;
		this.grpPeriod.Name = "grpPeriod";
		System.Windows.Forms.GroupBox groupBox6 = this.grpPeriod;
		size = new System.Drawing.Size(193, 71);
		groupBox6.Size = size;
		this.grpPeriod.TabIndex = 4;
		this.grpPeriod.TabStop = false;
		this.grpPeriod.Text = "Period Range";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateFrom;
		location = new System.Drawing.Point(81, 14);
		maskedTextBox3.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateFrom.TabIndex = 5;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox5 = this.mtxtDateTo;
		location = new System.Drawing.Point(81, 42);
		maskedTextBox5.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox6 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox6.Size = size;
		this.mtxtDateTo.TabIndex = 6;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(14, 47);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label4.TabIndex = 43;
		this.Label4.Text = "To";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblDateFrom;
		location = new System.Drawing.Point(10, 19);
		label11.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label12 = this.lblDateFrom;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "From";
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(-1, -1);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(751, 565);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 13;
		System.Windows.Forms.Button button5 = this.btnShowReport;
		location = new System.Drawing.Point(75, 341);
		button5.Location = location;
		this.btnShowReport.Name = "btnShowReport";
		System.Windows.Forms.Button button6 = this.btnShowReport;
		size = new System.Drawing.Size(100, 39);
		button6.Size = size;
		this.btnShowReport.TabIndex = 9;
		this.btnShowReport.Text = "&Show Report";
		this.btnShowReport.UseVisualStyleBackColor = true;
		this.grpPrint.Controls.Add(this.btnCancle);
		this.grpPrint.Controls.Add(this.btnPrint);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(756, 432);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(235, 103);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 10;
		this.grpPrint.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnCancle;
		location = new System.Drawing.Point(76, 64);
		button7.Location = location;
		this.btnCancle.Name = "btnCancle";
		System.Windows.Forms.Button button8 = this.btnCancle;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnCancle.TabIndex = 12;
		this.btnCancle.Text = "Ca&ncel";
		this.btnCancle.UseVisualStyleBackColor = true;
		this.grpShowReport.Controls.Add(this.cmbZeroBalance);
		this.grpShowReport.Controls.Add(this.cmbIndex);
		this.grpShowReport.Controls.Add(this.btnShowReport);
		this.grpShowReport.Controls.Add(this.cmbType);
		this.grpShowReport.Controls.Add(this.Label2);
		this.grpShowReport.Controls.Add(this.GroupBox2);
		this.grpShowReport.Controls.Add(this.grpPeriod);
		this.grpShowReport.Controls.Add(this.Label1);
		this.grpShowReport.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox9 = this.grpShowReport;
		location = new System.Drawing.Point(756, 10);
		groupBox9.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox10 = this.grpShowReport;
		size = new System.Drawing.Size(235, 416);
		groupBox10.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.grpShowReport.Text = "GroupBox1";
		this.lblFileName.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblFileName;
		location = new System.Drawing.Point(-14, 76);
		label13.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label14 = this.lblFileName;
		size = new System.Drawing.Size(51, 13);
		label14.Size = size;
		this.lblFileName.TabIndex = 36;
		this.lblFileName.Text = "FileName";
		this.lblBOA.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblBOA;
		location = new System.Drawing.Point(-14, 61);
		label15.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label16 = this.lblBOA;
		size = new System.Drawing.Size(28, 13);
		label16.Size = size;
		this.lblBOA.TabIndex = 35;
		this.lblBOA.Text = "Print";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.DataGridView7);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "FrmReportTrialBalance";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Trial Balance";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.grpPeriod.ResumeLayout(false);
		this.grpPeriod.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		this.grpPrint.ResumeLayout(false);
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.ResumeLayout(false);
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView6.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbType.Text, "Period", false) != 0)
		{
			if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportTrialBalance();
			}
			if (Operators.CompareString(cmbIndex.Text, "Codewise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportTrialBalanceCodewise();
			}
		}
		else
		{
			val = (ReportDocument)(object)new CReportTrialBalancePeriod();
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		if (Operators.CompareString(cmbType.Text, "Opening", false) == 0)
		{
			val.SetParameterValue("TitleLine1", (object)"Opening Trial Balance");
			val.SetParameterValue("PeriodDateTo", (object)"");
		}
		if (Operators.CompareString(cmbType.Text, "Closing", false) == 0)
		{
			val.SetParameterValue("TitleLine1", (object)"Trial Balance As on ");
			val.SetParameterValue("PeriodDateTo", (object)mtxtDate.Text);
		}
		if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
		{
			val.SetParameterValue("TitleLine1", (object)"Trial Balance As on ");
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
		}
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("ZBalance", (object)cmbZeroBalance.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	public DataSet GetFillGrid()
	{
		if (Operators.CompareString(cmbType.Text, "Period", false) != 0)
		{
			Constant.dateRangeto = mtxtDate.Text;
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		}
		else
		{
			Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		}
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = ((Operators.CompareString(cmbIndex.Text, "Codewise", false) != 0) ? new OleDbDataAdapter("SELECT SocAccountMain.GrpMainId, SocMainGroup.MainGroupName, SocAccountMain.SocGroupId, SocAccountMain.SocSubGroupId, SocGroup.GrpPrimaryName, SocGroup.GrpName, SocAccountMain.SocAccountType, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int FROM (((SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId) INNER JOIN SocGroup ON SocAccountMain.SocSubGroupId = SocGroup.SocGroupId GROUP BY SocAccountMain.GrpMainId, SocMainGroup.MainGroupName, SocAccountMain.SocGroupId, SocAccountMain.SocSubGroupId, SocGroup.GrpPrimaryName, SocGroup.GrpName, SocAccountMain.SocAccountType, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int ORDER BY SocAccountMain.GrpMainId, SocGroup.GrpPrimaryName, SocGroup.GrpName, SocAccountMain.SocAccountMainId", oleDbConnection) : new OleDbDataAdapter("SELECT SocAccountMain.GrpMainId, SocMainGroup.MainGroupName, SocAccountMain.SocGroupId, SocAccountMain.SocSubGroupId, SocGroup.GrpName, SocGroup.GrpPrimaryName, SocAccountMain.SocAccountType, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int FROM (((SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) LEFT JOIN SocGroup ON SocAccountMain.SocGroupId = SocGroup.SocGroupId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId GROUP BY SocAccountMain.GrpMainId, SocMainGroup.MainGroupName, SocAccountMain.SocGroupId, SocAccountMain.SocSubGroupId, SocGroup.GrpName, SocGroup.GrpPrimaryName, SocAccountMain.SocAccountType, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int ORDER BY SocAccountMain.SocAccountType, SocAccount.AccCode, SocMember.MemCode", oleDbConnection));
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranAmount) > 0) and (SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#  AND SocTran.SocTranType <> 'OPBR'))GROUP BY SocTran.SocAccountMainId", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranAmount) < 0) and (SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#  AND SocTran.SocTranType <> 'OPBR'))GROUP BY SocTran.SocAccountMainId", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocAccountMain");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranDate < #" + Constant.dateRangeFrom + "# AND SocTran.SocTranType <> 'OPBR')))GROUP BY SocTran.SocAccountMainId", oleDbConnection);
		DataTable dataTable4 = new DataTable("SocAccountMain");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView5.DataSource = dataTable4;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 15;
		DataGridView2.RowCount = 0;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		DataGridView6.ColumnCount = 15;
		DataGridView6.RowCount = 0;
		rk = 0;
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
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value)))
				{
					DataGridView1.Rows[num2].Cells[10].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value)))
				{
					DataGridView1.Rows[num2].Cells[13].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[14].Value)))
				{
					DataGridView1.Rows[num2].Cells[14].Value = 0;
				}
				DataGridView2.Rows.Add();
				DataGridView2.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
				DataGridView2.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[5].Value);
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[6].Value, (object)1, false))
				{
					DataGridView2.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value);
					DataGridView2.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[9].Value);
					DataGridView2.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value);
					DataGridView2.Rows[num2].Cells[11].Value = "A";
				}
				else
				{
					DataGridView2.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value);
					DataGridView2.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value);
					DataGridView2.Rows[num2].Cells[4].Value = Operators.AddObject(DataGridView1.Rows[num2].Cells[13].Value, DataGridView1.Rows[num2].Cells[14].Value);
					DataGridView2.Rows[num2].Cells[11].Value = "M";
				}
				int num5 = DataGridView5.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[num6].Cells[0].Value, DataGridView1.Rows[num2].Cells[7].Value, false))
					{
						DataGridView2.Rows[num2].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[1].Value);
					}
					num6++;
				}
				int num8 = DataGridView3.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num9].Cells[0].Value, DataGridView1.Rows[num2].Cells[7].Value, false))
					{
						DataGridView2.Rows[num2].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[1].Value);
					}
					num9++;
				}
				int num11 = DataGridView4.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num12].Cells[0].Value, DataGridView1.Rows[num2].Cells[7].Value, false))
					{
						DataGridView2.Rows[num2].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[1].Value);
					}
					num12++;
				}
				num2++;
			}
			int num14 = DataGridView2.RowCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num15].Cells[4].Value)))
				{
					DataGridView2.Rows[num15].Cells[4].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num15].Cells[6].Value)))
				{
					DataGridView2.Rows[num15].Cells[6].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num15].Cells[7].Value)))
				{
					DataGridView2.Rows[num15].Cells[7].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num15].Cells[8].Value)))
				{
					DataGridView2.Rows[num15].Cells[8].Value = 0;
				}
				DataGridView2.Rows[num15].Cells[5].Value = Operators.AddObject(DataGridView2.Rows[num15].Cells[4].Value, DataGridView2.Rows[num15].Cells[6].Value);
				DataGridView2.Rows[num15].Cells[9].Value = Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num15].Cells[5].Value, DataGridView2.Rows[num15].Cells[7].Value), DataGridView2.Rows[num15].Cells[8].Value);
				num15++;
			}
			if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
			{
				if (Operators.CompareString(cmbType.Text, "Opening", false) == 0)
				{
					balcol = 4;
				}
				if (Operators.CompareString(cmbType.Text, "Closing", false) == 0)
				{
					balcol = 9;
				}
				int num17 = DataGridView2.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					int num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					if (Operators.CompareString(cmbZeroBalance.Text.Trim(), "No", false) == 0)
					{
						if (Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[balcol].Value)), 2) != 0.0)
						{
							DataGridView6.Rows.Add();
							if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) == 0)
							{
								DataGridView6.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[0].Value);
								DataGridView6.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[1].Value);
							}
							DataGridView6.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[2].Value);
							DataGridView6.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[3].Value);
							if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num18].Cells[balcol].Value, (object)0, false))
							{
								DataGridView6.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[balcol].Value);
							}
							else
							{
								DataGridView6.Rows[rk].Cells[5].Value = Operators.NegateObject(DataGridView2.Rows[num18].Cells[balcol].Value);
							}
							DataGridView6.Rows[rk].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[11].Value);
							rk++;
						}
					}
					else
					{
						DataGridView6.Rows.Add();
						if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) == 0)
						{
							DataGridView6.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[0].Value);
							DataGridView6.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[1].Value);
						}
						DataGridView6.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[2].Value);
						DataGridView6.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[3].Value);
						if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num18].Cells[balcol].Value, (object)0, false))
						{
							DataGridView6.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[balcol].Value);
						}
						else
						{
							DataGridView6.Rows[rk].Cells[5].Value = Operators.NegateObject(DataGridView2.Rows[num18].Cells[balcol].Value);
						}
						DataGridView6.Rows[rk].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[11].Value);
						rk++;
					}
					num18++;
				}
			}
			if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
			{
				int num20 = DataGridView2.RowCount - 1;
				int num21 = 0;
				while (true)
				{
					int num22 = num21;
					int num4 = num20;
					if (num22 > num4)
					{
						break;
					}
					if (Operators.CompareString(cmbZeroBalance.Text.Trim(), "No", false) == 0)
					{
						if ((Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[5].Value)), 2) != 0.0) | (Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[7].Value)), 2) != 0.0) | (Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[8].Value)), 2) != 0.0) | (Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[9].Value)), 2) != 0.0))
						{
							DataGridView6.Rows.Add();
							if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) == 0)
							{
								DataGridView6.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[0].Value);
								DataGridView6.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[1].Value);
							}
							DataGridView6.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[2].Value);
							DataGridView6.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[3].Value);
							if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num21].Cells[5].Value, (object)0, false))
							{
								DataGridView6.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[5].Value);
							}
							else
							{
								DataGridView6.Rows[rk].Cells[5].Value = Operators.NegateObject(DataGridView2.Rows[num21].Cells[5].Value);
							}
							DataGridView6.Rows[rk].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[7].Value);
							DataGridView6.Rows[rk].Cells[10].Value = Operators.NegateObject(DataGridView2.Rows[num21].Cells[8].Value);
							if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num21].Cells[9].Value, (object)0, false))
							{
								DataGridView6.Rows[rk].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[9].Value);
							}
							else
							{
								DataGridView6.Rows[rk].Cells[8].Value = Operators.NegateObject(DataGridView2.Rows[num21].Cells[9].Value);
							}
							DataGridView6.Rows[rk].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[11].Value);
							rk++;
						}
					}
					else
					{
						DataGridView6.Rows.Add();
						if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) == 0)
						{
							DataGridView6.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[0].Value);
							DataGridView6.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[1].Value);
						}
						DataGridView6.Rows[rk].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[2].Value);
						DataGridView6.Rows[rk].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[3].Value);
						if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num21].Cells[5].Value, (object)0, false))
						{
							DataGridView6.Rows[rk].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[5].Value);
						}
						else
						{
							DataGridView6.Rows[rk].Cells[5].Value = Operators.NegateObject(DataGridView2.Rows[num21].Cells[5].Value);
						}
						DataGridView6.Rows[rk].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[7].Value);
						DataGridView6.Rows[rk].Cells[10].Value = Operators.NegateObject(DataGridView2.Rows[num21].Cells[8].Value);
						if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num21].Cells[9].Value, (object)0, false))
						{
							DataGridView6.Rows[rk].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[9].Value);
						}
						else
						{
							DataGridView6.Rows[rk].Cells[8].Value = Operators.NegateObject(DataGridView2.Rows[num21].Cells[9].Value);
						}
						DataGridView6.Rows[rk].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[11].Value);
						rk++;
					}
					num21++;
				}
			}
			int num23 = DataGridView6.RowCount - 1;
			int num24 = 0;
			while (true)
			{
				int num25 = num24;
				int num4 = num23;
				if (num25 > num4)
				{
					break;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[4].Value)) != 0.0)
				{
					DataGridView6.Rows[num24].Cells[4].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[4].Value)), 2);
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[5].Value)) != 0.0)
				{
					DataGridView6.Rows[num24].Cells[5].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[5].Value)), 2);
				}
				if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
				{
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[7].Value)) != 0.0)
					{
						DataGridView6.Rows[num24].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[7].Value)), 2);
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[8].Value)) != 0.0)
					{
						DataGridView6.Rows[num24].Cells[8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[8].Value)), 2);
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[9].Value)) != 0.0)
					{
						DataGridView6.Rows[num24].Cells[9].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[9].Value)), 2);
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[10].Value)) != 0.0)
					{
						DataGridView6.Rows[num24].Cells[10].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[10].Value)), 2);
					}
				}
				num24++;
			}
			DataGridView6.Columns[0].Name = "C1";
			DataGridView6.Columns[1].Name = "C2";
			DataGridView6.Columns[2].Name = "C3";
			DataGridView6.Columns[3].Name = "C4";
			DataGridView6.Columns[4].Name = "C5";
			DataGridView6.Columns[5].Name = "C6";
			DataGridView6.Columns[6].Name = "C7";
			DataGridView6.Columns[7].Name = "C8";
			DataGridView6.Columns[8].Name = "C9";
			DataGridView6.Columns[9].Name = "C10";
			DataGridView6.Columns[10].Name = "C11";
			DataGridView6.Columns[11].Name = "C12";
			DataGridView6.Columns[12].Name = "C13";
			DataGridView6.Columns[13].Name = "C14";
			DataGridView6.Columns[14].Name = "C15";
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void FrmReportTrialBalance_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void FrmReportTrialBalance_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		cmbZeroBalance.Text = "No";
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		grpShowReport.Enabled = true;
		grpPrint.Enabled = false;
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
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

	private void cmbType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbIndex.Focus();
		}
	}

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbType.Text, "Opening", false) == 0)
		{
			grpPeriod.Visible = false;
			GroupBox2.Visible = false;
		}
		if (Operators.CompareString(cmbType.Text, "Closing", false) == 0)
		{
			grpPeriod.Visible = false;
			GroupBox2.Visible = true;
			mtxtDate.Focus();
		}
		if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
		{
			grpPeriod.Visible = true;
			GroupBox2.Visible = false;
		}
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbIndex_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbZeroBalance.Focus();
		}
	}

	private void cmbZeroBalance_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (Operators.CompareString(cmbType.Text, "Opening", false) == 0)
			{
				btnShowReport.Focus();
			}
			if (Operators.CompareString(cmbType.Text, "Closing", false) == 0)
			{
				mtxtDate.Focus();
			}
			if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
			{
				mtxtDateFrom.Focus();
			}
		}
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnShowReport.Focus();
		}
	}

	private void mtxtDateFrom_GotFocus(object sender, EventArgs e)
	{
		mtxtDateFrom.Select(0, 0);
	}

	private void mtxtDateFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateTo.Focus();
		}
	}

	private void mtxtDateTo_GotFocus(object sender, EventArgs e)
	{
		mtxtDateTo.Select(0, 0);
	}

	private void mtxtDateTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnShowReport.Focus();
		}
	}

	private void mtxtDateFrom_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDateFrom.Text.ToString()))
		{
			mtxtDateFrom.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDateFrom.Text)))
		{
			mtxtDateFrom.Focus();
		}
	}

	private void mtxtDateTo_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDateTo.Text.ToString()))
		{
			mtxtDateTo.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDateTo.Text)))
		{
			mtxtDateTo.Focus();
		}
	}

	private void btnShowReport_Click(object sender, EventArgs e)
	{
		Showreport();
		grpPrint.Enabled = true;
		grpShowReport.Enabled = false;
		btnPrint.Focus();
	}

	public DataSet Showreport()
	{
		GetFillGrid();
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 15;
		DataGridView7.Columns[0].HeaderText = "Code";
		DataGridView7.Columns[0].Width = 70;
		DataGridView7.Columns[1].HeaderText = "Account Name";
		DataGridView7.Columns[2].Width = 100;
		DataGridView7.Columns[3].Width = 100;
		DataGridView7.Columns[4].Width = 100;
		DataGridView7.Columns[5].Width = 100;
		DataGridView7.Columns[6].Width = 100;
		DataGridView7.Columns[7].Width = 100;
		if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
		{
			DataGridView7.Columns[1].Width = 400;
			DataGridView7.Columns[2].HeaderText = "Debit";
			DataGridView7.Columns[3].HeaderText = "Credit";
			DataGridView7.Columns[4].Visible = false;
			DataGridView7.Columns[5].Visible = false;
			DataGridView7.Columns[6].Visible = false;
			DataGridView7.Columns[7].Visible = false;
		}
		if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
		{
			DataGridView7.Columns[1].Width = 200;
			DataGridView7.Columns[2].HeaderText = "Op.Debit";
			DataGridView7.Columns[3].HeaderText = "Op.Credit";
			DataGridView7.Columns[4].Visible = true;
			DataGridView7.Columns[5].Visible = true;
			DataGridView7.Columns[6].Visible = true;
			DataGridView7.Columns[7].Visible = true;
		}
		DataGridView7.Columns[4].HeaderText = "Tran.Debit";
		DataGridView7.Columns[5].HeaderText = "Tran.Credit";
		DataGridView7.Columns[6].HeaderText = "Cl.Debit";
		DataGridView7.Columns[7].HeaderText = "Cl.Credit";
		DataGridView7.Columns[2].DefaultCellStyle.Format = "N2";
		DataGridView7.Columns[2].ValueType = typeof(double);
		DataGridView7.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView7.Columns[3].DefaultCellStyle.Format = "N2";
		DataGridView7.Columns[3].ValueType = typeof(double);
		DataGridView7.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView7.Columns[4].DefaultCellStyle.Format = "N2";
		DataGridView7.Columns[4].ValueType = typeof(double);
		DataGridView7.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView7.Columns[5].DefaultCellStyle.Format = "N2";
		DataGridView7.Columns[5].ValueType = typeof(double);
		DataGridView7.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView7.Columns[6].DefaultCellStyle.Format = "N2";
		DataGridView7.Columns[6].ValueType = typeof(double);
		DataGridView7.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView7.Columns[7].DefaultCellStyle.Format = "N2";
		DataGridView7.Columns[7].ValueType = typeof(double);
		DataGridView7.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		int num = 8;
		checked
		{
			int num2;
			int num3;
			do
			{
				DataGridView7.Columns[num].Visible = false;
				num++;
				num2 = num;
				num3 = 14;
			}
			while (num2 <= num3);
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			double num11 = 0.0;
			double num12 = 0.0;
			double num13 = 0.0;
			double num14 = 0.0;
			double num15 = 0.0;
			if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) != 0)
			{
				int num16 = DataGridView6.RowCount - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					num3 = num16;
					if (num18 > num3)
					{
						break;
					}
					DataGridView7.Rows.Add();
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[2].Value);
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[3].Value);
					if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
					{
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[4].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[5].Value);
						num4 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[4].Value));
						num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[5].Value));
					}
					if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
					{
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[4].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[5].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[9].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[10].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[7].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[8].Value);
						num4 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[4].Value));
						num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[5].Value));
						num6 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[9].Value));
						num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[10].Value));
						num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[7].Value));
						num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[8].Value));
					}
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num17].Cells[11].Value);
					num17++;
				}
			}
			if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) == 0)
			{
				string text = "";
				string text2 = "";
				int num19 = DataGridView6.RowCount - 1;
				int num20 = 0;
				while (true)
				{
					int num21 = num20;
					num3 = num19;
					if (num21 > num3)
					{
						break;
					}
					if ((Operators.CompareString(text, DataGridView6.Rows[num20].Cells[0].Value.ToString().Trim(), false) != 0) | (Operators.CompareString(text2, DataGridView6.Rows[num20].Cells[1].Value.ToString().Trim(), false) != 0))
					{
						if (num20 != 0)
						{
							DataGridView7.Rows.Add();
							DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = "";
							DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = "Group Total";
							if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
							{
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = num10;
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = num11;
								num10 = 0.0;
								num11 = 0.0;
							}
							if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
							{
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = num10;
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = num11;
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = num12;
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[5].Value = num13;
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[6].Value = num14;
								DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[7].Value = num15;
								num10 = 0.0;
								num11 = 0.0;
								num12 = 0.0;
								num13 = 0.0;
								num14 = 0.0;
								num15 = 0.0;
							}
							DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = "G";
							DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
							DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
							DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
						}
						DataGridView7.Rows.Add();
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = Operators.AddObject((object)string.Concat("( " + DataGridView6.Rows[num20].Cells[0].Value.ToString().Trim(), " ) "), DataGridView6.Rows[num20].Cells[1].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = "G";
						DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
						DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
						DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
					}
					DataGridView7.Rows.Add();
					text = DataGridView6.Rows[num20].Cells[0].Value.ToString().Trim();
					text2 = DataGridView6.Rows[num20].Cells[1].Value.ToString().Trim();
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[2].Value);
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[3].Value);
					if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
					{
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[4].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[5].Value);
						num4 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[4].Value));
						num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[5].Value));
						num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[4].Value));
						num11 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[5].Value));
					}
					if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
					{
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[4].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[5].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[9].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[10].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[7].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[8].Value);
						num4 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[4].Value));
						num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[5].Value));
						num6 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[9].Value));
						num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[10].Value));
						num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[7].Value));
						num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[8].Value));
						num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[4].Value));
						num11 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[5].Value));
						num12 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[9].Value));
						num13 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[10].Value));
						num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[7].Value));
						num15 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[8].Value));
					}
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num20].Cells[11].Value);
					num20++;
				}
				DataGridView7.Rows.Add();
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = "";
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = "Group Total";
				if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
				{
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = num10;
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = num11;
					num10 = 0.0;
					num11 = 0.0;
				}
				if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
				{
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = num10;
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = num11;
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = num12;
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[5].Value = num13;
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[6].Value = num14;
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[7].Value = num15;
					num10 = 0.0;
					num11 = 0.0;
					num12 = 0.0;
					num13 = 0.0;
					num14 = 0.0;
					num15 = 0.0;
				}
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = "G";
				DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
				DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
				DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
			}
			int num22 = 0;
			DataGridView7.Rows.Add();
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = "";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = "Total";
			if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
			{
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = Math.Round(num4, 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = Math.Round(num5, 2);
				if (Math.Round(num4, 2) != Math.Round(num5, 2))
				{
					num22 = 1;
				}
			}
			if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
			{
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = Math.Round(num4, 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = Math.Round(num5, 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = Math.Round(num6, 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[5].Value = Math.Round(num7, 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[6].Value = Math.Round(num8, 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[7].Value = Math.Round(num9, 2);
				if (Math.Round(num4, 2) != Math.Round(num5, 2))
				{
					num22 = 1;
				}
				if (Math.Round(num6, 2) != Math.Round(num7, 2))
				{
					num22 = 1;
				}
				if (Math.Round(num8, 2) != Math.Round(num9, 2))
				{
					num22 = 1;
				}
			}
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = "T";
			DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
			DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
			DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
			if (num22 == 1)
			{
				DataGridView7.Rows.Add();
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = "";
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = "Difference";
				if ((Operators.CompareString(cmbType.Text, "Opening", false) == 0) | (Operators.CompareString(cmbType.Text, "Closing", false) == 0))
				{
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = Math.Round(num4, 2) - Math.Round(num5, 2);
				}
				if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
				{
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = Math.Round(num4, 2) - Math.Round(num5, 2);
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[5].Value = Math.Round(num6, 2) - Math.Round(num7, 2);
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[7].Value = Math.Round(num8, 2) - Math.Round(num9, 2);
				}
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = "T";
				DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
				DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
				DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
				num22 = 0;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void DataGridView7_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0)
		{
			int rowIndex = DataGridView7.CurrentCell.RowIndex;
			int columnIndex = DataGridView7.CurrentCell.ColumnIndex;
			if (Operators.ConditionalCompareObjectEqual(DataGridView7.CurrentRow.Cells[8].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView7.CurrentRow.Cells[0].Value.ToString().Trim();
				frmAccountDetailDirect2.Text = " Account Update ";
				frmAccountDetailDirect2.btnSave.Text = "&Update";
				frmAccountDetailDirect2.ShowDialog();
				frmAccountDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView7.Focus();
				DataGridView7.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView7.CurrentCell = DataGridView7[columnIndex, rowIndex];
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView7.CurrentRow.Cells[8].Value, (object)"M", false))
			{
				frmMemberdetailsDirect frmMemberdetailsDirect2 = new frmMemberdetailsDirect();
				frmMemberdetailsDirect2.Text = " Member Update ";
				frmMemberdetailsDirect2.btnSave.Text = "&Update";
				frmMemberdetailsDirect2.lblMemberCode.Text = DataGridView7.CurrentRow.Cells[0].Value.ToString().Trim();
				frmMemberdetailsDirect2.ShowDialog();
				frmMemberdetailsDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView7.Focus();
				DataGridView7.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView7.CurrentCell = DataGridView7[columnIndex, rowIndex];
			}
		}
	}

	private void DataGridView7_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "3", false) != 0 && e.KeyCode == Keys.Return)
		{
			e.SuppressKeyPress = true;
			int rowIndex = DataGridView7.CurrentCell.RowIndex;
			int columnIndex = DataGridView7.CurrentCell.ColumnIndex;
			if (Operators.ConditionalCompareObjectEqual(DataGridView7.CurrentRow.Cells[8].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView7.CurrentRow.Cells[0].Value.ToString().Trim();
				frmAccountDetailDirect2.Text = " Account Update ";
				frmAccountDetailDirect2.btnSave.Text = "&Update";
				frmAccountDetailDirect2.ShowDialog();
				frmAccountDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView7.Focus();
				DataGridView7.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView7.CurrentCell = DataGridView7[columnIndex, rowIndex];
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView7.CurrentRow.Cells[8].Value, (object)"M", false))
			{
				frmMemberdetailsDirect frmMemberdetailsDirect2 = new frmMemberdetailsDirect();
				frmMemberdetailsDirect2.Text = " Member Update ";
				frmMemberdetailsDirect2.btnSave.Text = "&Update";
				frmMemberdetailsDirect2.lblMemberCode.Text = DataGridView7.CurrentRow.Cells[0].Value.ToString().Trim();
				frmMemberdetailsDirect2.ShowDialog();
				frmMemberdetailsDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView7.Focus();
				DataGridView7.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView7.CurrentCell = DataGridView7[columnIndex, rowIndex];
			}
		}
	}

	private void btnCancle_Click(object sender, EventArgs e)
	{
		grpPrint.Enabled = false;
		grpShowReport.Enabled = true;
		cmbType.Focus();
	}

	public DataSet PrintBOAtb()
	{
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Expected O, but got Unknown
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Expected O, but got Unknown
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView6.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbType.Text, "Period", false) != 0)
		{
			if (Operators.CompareString(cmbIndex.Text, "Groupwise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportTrialBalance();
			}
			if (Operators.CompareString(cmbIndex.Text, "Codewise", false) == 0)
			{
				val = (ReportDocument)(object)new CReportTrialBalanceCodewise();
			}
		}
		else
		{
			val = (ReportDocument)(object)new CReportTrialBalancePeriod();
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		if (Operators.CompareString(cmbType.Text, "Opening", false) == 0)
		{
			val.SetParameterValue("TitleLine1", (object)"Opening Trial Balance");
			val.SetParameterValue("PeriodDateTo", (object)"");
		}
		if (Operators.CompareString(cmbType.Text, "Closing", false) == 0)
		{
			val.SetParameterValue("TitleLine1", (object)"Trial Balance As on ");
			val.SetParameterValue("PeriodDateTo", (object)mtxtDate.Text);
		}
		if (Operators.CompareString(cmbType.Text, "Period", false) == 0)
		{
			val.SetParameterValue("TitleLine1", (object)"Trial Balance As on ");
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
		}
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("ZBalance", (object)cmbZeroBalance.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		if (Operators.CompareString(lblBOA.Text, "BOA", false) == 0)
		{
			try
			{
				DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
				PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\Booksofaccount\\" + lblFileName.Text + ".pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				val.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			MyProject.Forms.frmCRShow.ShowDialog();
		}
		MyProject.Forms.frmCRShow.Dispose();
		DataSet result = default(DataSet);
		return result;
	}
}
