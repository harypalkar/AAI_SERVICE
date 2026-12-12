using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MauliModule7.My;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportReceiptPayment : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("btnPrint")]
	private System.Windows.Forms.Button _btnPrint;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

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

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("lblDateTo")]
	private System.Windows.Forms.Label _lblDateTo;

	[AccessedThroughProperty("lblDateFrom")]
	private System.Windows.Forms.Label _lblDateFrom;

	[AccessedThroughProperty("grpVisible")]
	private System.Windows.Forms.GroupBox _grpVisible;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("grpShowReport")]
	private System.Windows.Forms.GroupBox _grpShowReport;

	[AccessedThroughProperty("btnShowReport")]
	private System.Windows.Forms.Button _btnShowReport;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("grpPrint")]
	private System.Windows.Forms.GroupBox _grpPrint;

	[AccessedThroughProperty("btnCancle")]
	private System.Windows.Forms.Button _btnCancle;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("txtFooter2")]
	private System.Windows.Forms.TextBox _txtFooter2;

	[AccessedThroughProperty("txtFooter1")]
	private System.Windows.Forms.TextBox _txtFooter1;

	[AccessedThroughProperty("chkSignPrint")]
	private System.Windows.Forms.CheckBox _chkSignPrint;

	[AccessedThroughProperty("btnExport")]
	private System.Windows.Forms.Button _btnExport;

	internal virtual System.Windows.Forms.Label Label1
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

	internal virtual System.Windows.Forms.Button btnPrint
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

	internal virtual ComboBox cmbCashbank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCashbank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbCashbank_KeyDown;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown -= value2;
			}
			_cmbCashbank = value;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown += value2;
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

	internal virtual System.Windows.Forms.Label lblDateTo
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

	internal virtual System.Windows.Forms.Label lblDateFrom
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

	internal virtual System.Windows.Forms.GroupBox grpVisible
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

	internal virtual System.Windows.Forms.Button Button2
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

	internal virtual System.Windows.Forms.GroupBox grpShowReport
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

	internal virtual System.Windows.Forms.Button btnShowReport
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
			EventHandler value2 = mtxtDateFrom_Validated;
			KeyEventHandler value3 = mtxtDateFrom_KeyDown;
			EventHandler value4 = mtxtDateFrom_GotFocus;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.Validated -= value2;
				_mtxtDateFrom.KeyDown -= value3;
				_mtxtDateFrom.GotFocus -= value4;
			}
			_mtxtDateFrom = value;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.Validated += value2;
				_mtxtDateFrom.KeyDown += value3;
				_mtxtDateFrom.GotFocus += value4;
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
			KeyEventHandler value2 = mtxtDateTo_KeyDown;
			EventHandler value3 = mtxtDateTo_GotFocus;
			EventHandler value4 = mtxtDateTo_Validated;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.KeyDown -= value2;
				_mtxtDateTo.GotFocus -= value3;
				_mtxtDateTo.Validated -= value4;
			}
			_mtxtDateTo = value;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.KeyDown += value2;
				_mtxtDateTo.GotFocus += value3;
				_mtxtDateTo.Validated += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label2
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

	internal virtual System.Windows.Forms.Label Label4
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

	internal virtual System.Windows.Forms.GroupBox grpPrint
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

	internal virtual System.Windows.Forms.Button btnCancle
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

	internal virtual DataGridView DataGridView9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = DataGridView9_KeyDown;
			DataGridViewCellEventHandler value3 = DataGridView9_CellDoubleClick;
			if (_DataGridView9 != null)
			{
				_DataGridView9.KeyDown -= value2;
				_DataGridView9.CellDoubleClick -= value3;
			}
			_DataGridView9 = value;
			if (_DataGridView9 != null)
			{
				_DataGridView9.KeyDown += value2;
				_DataGridView9.CellDoubleClick += value3;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox txtFooter2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFooter2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFooter2 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox txtFooter1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFooter1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFooter1 = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkSignPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSignPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSignPrint = value;
		}
	}

	internal virtual System.Windows.Forms.Button btnExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExport_Click;
			if (_btnExport != null)
			{
				_btnExport.Click -= value2;
			}
			_btnExport = value;
			if (_btnExport != null)
			{
				_btnExport.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmReportReceiptPayment()
	{
		base.KeyDown += frmReportReceiptPayment_KeyDown;
		base.Load += frmReportReceiptPayment_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportReceiptPayment));
		this.Label1 = new System.Windows.Forms.Label();
		this.btnPrint = new System.Windows.Forms.Button();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.btnShowReport = new System.Windows.Forms.Button();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.btnExport = new System.Windows.Forms.Button();
		this.txtFooter2 = new System.Windows.Forms.TextBox();
		this.txtFooter1 = new System.Windows.Forms.TextBox();
		this.chkSignPrint = new System.Windows.Forms.CheckBox();
		this.btnCancle = new System.Windows.Forms.Button();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		this.grpVisible.SuspendLayout();
		this.grpShowReport.SuspendLayout();
		this.grpPrint.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(98, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(65, 13);
		label2.Size = size;
		this.Label1.TabIndex = 22;
		this.Label1.Text = "Select Bank";
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(25, 117);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 4;
		this.btnPrint.Text = "Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCashbank;
		location = new System.Drawing.Point(25, 45);
		comboBox.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCashbank;
		size = new System.Drawing.Size(221, 24);
		comboBox2.Size = size;
		this.cmbCashbank.TabIndex = 0;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 10);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 14);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 23;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 74);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 24;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 46);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 25;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(6, 90);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 27;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(6, 30);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 26;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(6, 62);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 28;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(6, 106);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 29;
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDateTo;
		location = new System.Drawing.Point(6, 127);
		label3.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label4 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblDateTo.TabIndex = 31;
		this.lblDateTo.Text = "Label5";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDateFrom;
		location = new System.Drawing.Point(6, 119);
		label5.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label6 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.lblDateFrom.TabIndex = 30;
		this.lblDateFrom.Text = "Label4";
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView4);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(836, 521);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(136, 33);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 32;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(127, 193);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button4.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpShowReport.Controls.Add(this.btnShowReport);
		this.grpShowReport.Controls.Add(this.mtxtDateFrom);
		this.grpShowReport.Controls.Add(this.Label1);
		this.grpShowReport.Controls.Add(this.mtxtDateTo);
		this.grpShowReport.Controls.Add(this.Button2);
		this.grpShowReport.Controls.Add(this.Label2);
		this.grpShowReport.Controls.Add(this.cmbCashbank);
		this.grpShowReport.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShowReport;
		location = new System.Drawing.Point(735, 23);
		groupBox3.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShowReport;
		size = new System.Drawing.Size(257, 274);
		groupBox4.Size = size;
		this.grpShowReport.TabIndex = 4;
		this.grpShowReport.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnShowReport;
		location = new System.Drawing.Point(91, 192);
		button5.Location = location;
		this.btnShowReport.Name = "btnShowReport";
		System.Windows.Forms.Button button6 = this.btnShowReport;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnShowReport.TabIndex = 4;
		this.btnShowReport.Text = "&Show Report";
		this.btnShowReport.UseVisualStyleBackColor = true;
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(59, 118);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 2;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateTo;
		location = new System.Drawing.Point(169, 118);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 3;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(143, 123);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label8.Size = size;
		this.Label2.TabIndex = 43;
		this.Label2.Text = "To";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(14, 123);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(30, 13);
		label10.Size = size;
		this.Label4.TabIndex = 42;
		this.Label4.Text = "From";
		this.grpPrint.Controls.Add(this.btnExport);
		this.grpPrint.Controls.Add(this.txtFooter2);
		this.grpPrint.Controls.Add(this.txtFooter1);
		this.grpPrint.Controls.Add(this.chkSignPrint);
		this.grpPrint.Controls.Add(this.btnCancle);
		this.grpPrint.Controls.Add(this.btnPrint);
		System.Windows.Forms.GroupBox groupBox5 = this.grpPrint;
		location = new System.Drawing.Point(735, 323);
		groupBox5.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox6 = this.grpPrint;
		size = new System.Drawing.Size(257, 192);
		groupBox6.Size = size;
		this.grpPrint.TabIndex = 33;
		this.grpPrint.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnExport;
		location = new System.Drawing.Point(146, 117);
		button7.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button8 = this.btnExport;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnExport.TabIndex = 99;
		this.btnExport.Text = "Export to Excel";
		this.btnExport.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtFooter2;
		location = new System.Drawing.Point(39, 87);
		textBox.Location = location;
		this.txtFooter2.Name = "txtFooter2";
		System.Windows.Forms.TextBox textBox2 = this.txtFooter2;
		size = new System.Drawing.Size(197, 20);
		textBox2.Size = size;
		this.txtFooter2.TabIndex = 13;
		System.Windows.Forms.TextBox textBox3 = this.txtFooter1;
		location = new System.Drawing.Point(40, 52);
		textBox3.Location = location;
		this.txtFooter1.Name = "txtFooter1";
		System.Windows.Forms.TextBox textBox4 = this.txtFooter1;
		size = new System.Drawing.Size(197, 20);
		textBox4.Size = size;
		this.txtFooter1.TabIndex = 12;
		this.chkSignPrint.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSignPrint;
		location = new System.Drawing.Point(19, 18);
		checkBox.Location = location;
		this.chkSignPrint.Name = "chkSignPrint";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSignPrint;
		size = new System.Drawing.Size(104, 17);
		checkBox2.Size = size;
		this.chkSignPrint.TabIndex = 11;
		this.chkSignPrint.Text = "Print Footer Sign";
		this.chkSignPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancle;
		location = new System.Drawing.Point(91, 154);
		button9.Location = location;
		this.btnCancle.Name = "btnCancle";
		System.Windows.Forms.Button button10 = this.btnCancle;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnCancle.TabIndex = 7;
		this.btnCancle.Text = "Ca&ncel";
		this.btnCancle.UseVisualStyleBackColor = true;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView9;
		location = new System.Drawing.Point(0, 0);
		dataGridView15.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView9;
		size = new System.Drawing.Size(729, 577);
		dataGridView16.Size = size;
		this.DataGridView9.TabIndex = 34;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView9);
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.grpVisible);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportReceiptPayment";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Receipt & Payment Account";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.ResumeLayout(false);
	}

	private void frmReportReceiptPayment_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportReceiptPayment_Load(object sender, EventArgs e)
	{
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		GetFillCashCmb();
		grpVisible.Visible = false;
		txtFooter1.Text = "For " + Constant.societyname;
		txtFooter2.Text = "Chairman                Secretary               Treasurer";
	}

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		cmbCashbank.SelectedIndex = 0;
		oleDbConnection.Close();
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataSet result = default(DataSet);
		return result;
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		GetFillGrid();
		System.Data.DataTable dataTable = new System.Data.DataTable();
		System.Data.DataTable dataTable2 = dataTable;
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView6.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportReceiptPayment();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)"Receipt & Payment for ");
		val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
		val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PrintFooter", (object)chkSignPrint.Checked.ToString());
		val.SetParameterValue("Footer1", (object)txtFooter1.Text);
		val.SetParameterValue("Footer2", (object)txtFooter2.Text);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.AccCode, SocAccount.AccName, SocTran.* FROM (SocTran INNER JOIN SocAccountMain ON SocTran.SocAccountMainId = SocAccountMain.SocAccountMainId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocTran.SocTranType='Pymt' Or SocTran.SocTranType='Rcpt' Or SocTran.SocTranType='ctra') And ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#)", oleDbConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		oleDbConnection.Close();
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranType, SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE((SocTran.SocTranDate >=#" + Constant.dateRangeFrom, "# ) And (SocTran.SocTranDate <=#"), Constant.dateRangeto), "# ) And ((SocTran.SocTranType) = 'Mrct' Or (SocTran.SocTranType) = 'MAdj')) GROUP BY SocTran.SocTranType, SocTran.SocAccountMainId HAVING(((SocTran.SocAccountMainId) = "), cmbCashbank.SelectedValue), (object)"))")), oleDbConnection);
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		oleDbConnection2.Close();
		DataGridView4.DataSource = dataTable2;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE((SocTran.SocTranDate <#" + Constant.dateRangeFrom, "# ) And (SocTran.SocTranType) <> 'OpBr') GROUP BY SocTran.SocAccountMainId HAVING(((SocTran.SocAccountMainId) = "), cmbCashbank.SelectedValue), (object)"))")), oleDbConnection);
		System.Data.DataTable dataTable3 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		oleDbConnection3.Close();
		DataGridView5.DataSource = dataTable3;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.RowCount = 0;
		DataGridView3.ColumnCount = 20;
		string text = "";
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		int num4 = 0;
		checked
		{
			int num5 = DataGridView2.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num8 = num5;
				if (num7 > num8)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(cmbCashbank.SelectedValue, DataGridView2.Rows[num6].Cells[4].Value, false))
				{
					num2 = Conversions.ToLong(DataGridView2.Rows[num6].Cells[2].Value);
					text = Conversions.ToString(DataGridView2.Rows[num6].Cells[29].Value);
					num = Conversions.ToLong(DataGridView2.Rows[num6].Cells[30].Value);
					int num9 = DataGridView2.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						num8 = num9;
						if (num11 > num8)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectNotEqual(DataGridView2.Rows[num10].Cells[2].Value, (object)num2, false), (object)(Operators.CompareString(DataGridView2.Rows[num10].Cells[29].Value.ToString(), text, false) == 0)), Operators.CompareObjectEqual(DataGridView2.Rows[num10].Cells[30].Value, (object)num, false))))
						{
							int num12 = DataGridView3.RowCount - 1;
							int num13 = 0;
							while (true)
							{
								int num14 = num13;
								num8 = num12;
								if (num14 > num8)
								{
									break;
								}
								if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num10].Cells[4].Value, DataGridView3.Rows[num13].Cells[3].Value, false))
								{
									num3 = num13;
									if (num13 == 0)
									{
										num4 = 1;
									}
								}
								num13++;
							}
							if (unchecked(num3 == 0 && num4 == 0))
							{
								DataGridView3.Rows.Add();
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[2].Value);
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[29].Value);
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[30].Value);
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[4].Value);
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[0].Value);
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[1].Value);
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[16].Value);
							}
							else
							{
								DataGridView3.Rows[(int)num3].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[2].Value);
								DataGridView3.Rows[(int)num3].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[29].Value);
								DataGridView3.Rows[(int)num3].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[30].Value);
								DataGridView3.Rows[(int)num3].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[4].Value);
								DataGridView3.Rows[(int)num3].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[0].Value);
								DataGridView3.Rows[(int)num3].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[1].Value);
								DataGridView3.Rows[(int)num3].Cells[6].Value = Operators.AddObject(DataGridView2.Rows[num10].Cells[16].Value, DataGridView3.Rows[(int)num3].Cells[6].Value);
							}
							num3 = 0L;
							num4 = 0;
						}
						num10++;
					}
				}
				num6++;
			}
			int num15 = DataGridView4.RowCount - 1;
			int num16 = 0;
			while (true)
			{
				int num17 = num16;
				int num8 = num15;
				if (num17 > num8)
				{
					break;
				}
				if (Operators.CompareString(DataGridView4.Rows[num16].Cells[0].Value.ToString(), "MRct", false) == 0)
				{
					DataGridView3.Rows.Add();
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = "Member Contribution-Receipt";
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[2].Value);
				}
				if (Operators.CompareString(DataGridView4.Rows[num16].Cells[0].Value.ToString(), "MAdj", false) == 0)
				{
					DataGridView3.Rows.Add();
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = "Member Contribution-Cheque Return";
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[2].Value);
				}
				num16++;
			}
			double num18 = 0.0;
			double num19 = 0.0;
			double num20 = 0.0;
			double num21 = 0.0;
			double num22 = 0.0;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			DataGridView6.RowCount = 0;
			DataGridView6.ColumnCount = 20;
			DataGridView6.Rows.Add();
			DataGridView6.Rows[0].Cells[0].Value = "OPENING BALANCE";
			DataGridView6.Rows[0].Cells[2].Value = "B";
			int index = 0;
			int num23 = DataGridView1.RowCount - 1;
			int num24 = 0;
			while (true)
			{
				int num25 = num24;
				int num8 = num23;
				if (num25 > num8)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(cmbCashbank.SelectedValue, DataGridView1.Rows[num24].Cells[1].Value, false))
				{
					index = num24;
				}
				num24++;
			}
			DataGridView6.Rows.Add();
			DataGridView6.Rows[1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[3].Value);
			num18 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[6].Value));
			int num26 = DataGridView5.RowCount - 1;
			int num27 = 0;
			while (true)
			{
				int num28 = num27;
				int num8 = num26;
				if (num28 > num8)
				{
					break;
				}
				num18 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[1].Value));
				num27++;
			}
			DataGridView6.Rows[1].Cells[1].Value = Math.Round(Conversion.Val((object)num18), 2);
			DataGridView6.Rows[1].Cells[2].Value = "N";
			DataGridView6.Rows[1].Cells[6].Value = "A";
			DataGridView6.Rows[1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[2].Value);
			DataGridView6.Rows.Add();
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "TOTAL OPENING";
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = Math.Round(Conversion.Val((object)num18), 2);
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "B";
			DataGridView6.Rows.Add();
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "RECEIPTS";
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "B";
			int num29 = DataGridView3.RowCount - 1;
			int num30 = 0;
			while (true)
			{
				int num31 = num30;
				int num8 = num29;
				if (num31 > num8)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView3.Rows[num30].Cells[6].Value, (object)0, false))
				{
					DataGridView6.Rows.Add();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num30].Cells[5].Value);
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num30].Cells[6].Value)), 2);
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "N";
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[num30].Cells[5].Value, (object)"Member Contribution-Receipt", false))
					{
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "A";
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num30].Cells[4].Value);
					}
					num18 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num30].Cells[6].Value));
					num19 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num30].Cells[6].Value));
				}
				num30++;
			}
			DataGridView6.Rows.Add();
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "TOTAL RECEIPTS";
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = Math.Round(Conversion.Val((object)num19), 2);
			DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "B";
			DataGridView6.Rows[0].Cells[3].Value = "PAYMENTS";
			DataGridView6.Rows[0].Cells[5].Value = "B";
			int num32 = 1;
			int num33 = DataGridView3.RowCount - 1;
			int num34 = 0;
			while (true)
			{
				int num35 = num34;
				int num8 = num33;
				if (num35 > num8)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectLess(DataGridView3.Rows[num34].Cells[6].Value, (object)0, false))
				{
					if (num32 >= DataGridView6.RowCount)
					{
						DataGridView6.Rows.Add();
					}
					DataGridView6.Rows[num32].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num34].Cells[5].Value);
					DataGridView6.Rows[num32].Cells[4].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num34].Cells[6].Value)) * -1.0, 2);
					DataGridView6.Rows[num32].Cells[5].Value = "N";
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[num34].Cells[5].Value, (object)"Member Contribution-Cheque Return", false))
					{
						DataGridView6.Rows[num32].Cells[8].Value = "A";
						DataGridView6.Rows[num32].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num34].Cells[4].Value);
					}
					num18 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num34].Cells[6].Value));
					num20 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num32].Cells[4].Value));
					num32++;
				}
				num34++;
			}
			if (num32 >= DataGridView6.RowCount)
			{
				DataGridView6.Rows.Add();
			}
			DataGridView6.Rows[num32].Cells[3].Value = "TOTAL PAYMENT";
			DataGridView6.Rows[num32].Cells[4].Value = Math.Round(Conversion.Val((object)num20), 2);
			DataGridView6.Rows[num32].Cells[5].Value = "B";
			num32++;
			if (num32 >= DataGridView6.RowCount)
			{
				DataGridView6.Rows.Add();
			}
			DataGridView6.Rows[num32].Cells[3].Value = "CLOSING BALANCE";
			DataGridView6.Rows[num32].Cells[5].Value = "B";
			num32++;
			if (num32 >= DataGridView6.RowCount)
			{
				DataGridView6.Rows.Add();
			}
			DataGridView6.Rows[num32].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[3].Value);
			DataGridView6.Rows[num32].Cells[4].Value = Math.Round(num18, 2);
			DataGridView6.Rows[num32].Cells[5].Value = "N";
			DataGridView6.Rows[num32].Cells[8].Value = "A";
			DataGridView6.Rows[num32].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[2].Value);
			num32++;
			if (num32 >= DataGridView6.RowCount)
			{
				DataGridView6.Rows.Add();
			}
			DataGridView6.Rows[num32].Cells[3].Value = "TOTAL CLOSING BALANCE";
			DataGridView6.Rows[num32].Cells[4].Value = Math.Round(num18, 2);
			DataGridView6.Rows[num32].Cells[5].Value = "B";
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
			DataGridView6.Columns[15].Name = "C16";
			DataGridView6.Columns[16].Name = "C17";
			DataGridView6.Columns[17].Name = "C18";
			DataGridView6.Columns[18].Name = "C19";
			DataGridView6.Columns[19].Name = "C20";
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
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
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.RowCount = 0;
		DataGridView9.ColumnCount = 20;
		DataGridView9.Columns[0].HeaderText = "Receipt";
		DataGridView9.Columns[0].Width = 250;
		DataGridView9.Columns[1].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[1].ValueType = typeof(double);
		DataGridView9.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView9.Columns[1].HeaderText = "Amount";
		DataGridView9.Columns[2].Visible = false;
		DataGridView9.Columns[3].HeaderText = "Payment";
		DataGridView9.Columns[3].Width = 250;
		DataGridView9.Columns[4].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[4].ValueType = typeof(double);
		DataGridView9.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView9.Columns[4].HeaderText = "Amount";
		int num = 5;
		checked
		{
			int num2;
			int num3;
			do
			{
				DataGridView9.Columns[num].Visible = false;
				num++;
				num2 = num;
				num3 = 19;
			}
			while (num2 <= num3);
			double num4 = 0.0;
			double num5 = 0.0;
			int num6 = DataGridView6.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				num3 = num6;
				if (num8 > num3)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[0].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[1].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[2].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[3].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[4].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[5].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[6].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[7].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[8].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[9].Value);
				if (Operators.ConditionalCompareObjectEqual(DataGridView6.Rows[num7].Cells[2].Value, (object)"B", false))
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Style.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Style.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView6.Rows[num7].Cells[5].Value, (object)"B", false))
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Style.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Style.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
				}
				num4 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[1].Value));
				num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num7].Cells[4].Value));
				num7++;
			}
			DataGridView9.Rows.Add();
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = "TOTAL";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = Math.Round(Conversion.Val((object)(num4 / 2.0)), 2);
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = "B";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = "TOTAL";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = Math.Round(Conversion.Val((object)(num5 / 2.0)), 2);
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[5].Value = "B";
			DataGridView9.Rows[DataGridView9.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
			DataGridView9.Rows[DataGridView9.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
			DataGridView9.Rows[DataGridView9.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void DataGridView9_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if ((Operators.CompareString(Constant.loginLevel, "1", false) == 0) | (Operators.CompareString(Constant.loginLevel, "2", false) == 0))
		{
			int rowIndex = DataGridView9.CurrentCell.RowIndex;
			int columnIndex = DataGridView9.CurrentCell.ColumnIndex;
			if (DataGridView9.CurrentCell.ColumnIndex <= 2 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[6].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[7].Value.ToString().Trim();
				frmAccountDetailDirect2.Text = " Account Update ";
				frmAccountDetailDirect2.btnSave.Text = "&Update";
				frmAccountDetailDirect2.ShowDialog();
				frmAccountDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView9.Focus();
				DataGridView9.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView9.CurrentCell = DataGridView9[columnIndex, rowIndex];
			}
			if (DataGridView9.CurrentCell.ColumnIndex > 2 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[8].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect3 = new frmAccountDetailDirect();
				frmAccountDetailDirect3.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[9].Value.ToString().Trim();
				frmAccountDetailDirect3.Text = " Account Update ";
				frmAccountDetailDirect3.btnSave.Text = "&Update";
				frmAccountDetailDirect3.ShowDialog();
				frmAccountDetailDirect3 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView9.Focus();
				DataGridView9.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView9.CurrentCell = DataGridView9[columnIndex, rowIndex];
			}
		}
	}

	private void DataGridView9_KeyDown(object sender, KeyEventArgs e)
	{
		if (((Operators.CompareString(Constant.loginLevel, "1", false) == 0) | (Operators.CompareString(Constant.loginLevel, "2", false) == 0)) && e.KeyCode == Keys.Return)
		{
			e.SuppressKeyPress = true;
			int rowIndex = DataGridView9.CurrentCell.RowIndex;
			int columnIndex = DataGridView9.CurrentCell.ColumnIndex;
			if (DataGridView9.CurrentCell.ColumnIndex <= 2 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[6].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[7].Value.ToString().Trim();
				frmAccountDetailDirect2.Text = " Account Update ";
				frmAccountDetailDirect2.btnSave.Text = "&Update";
				frmAccountDetailDirect2.ShowDialog();
				frmAccountDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView9.Focus();
				DataGridView9.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView9.CurrentCell = DataGridView9[columnIndex, rowIndex];
			}
			if (DataGridView9.CurrentCell.ColumnIndex > 2 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[8].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect3 = new frmAccountDetailDirect();
				frmAccountDetailDirect3.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[9].Value.ToString().Trim();
				frmAccountDetailDirect3.Text = " Account Update ";
				frmAccountDetailDirect3.btnSave.Text = "&Update";
				frmAccountDetailDirect3.ShowDialog();
				frmAccountDetailDirect3 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView9.Focus();
				DataGridView9.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView9.CurrentCell = DataGridView9[columnIndex, rowIndex];
			}
		}
	}

	private void btnCancle_Click(object sender, EventArgs e)
	{
		grpPrint.Enabled = false;
		grpShowReport.Enabled = true;
		cmbCashbank.Focus();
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

	private void btnExport_Click(object sender, EventArgs e)
	{
		//IL_119d: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c0: Unknown result type (might be due to invalid IL or missing references)
		short num = 0;
		Cursor.Current = Cursors.WaitCursor;
		Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
		checked
		{
			try
			{
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				application.Visible = true;
				short num2 = (short)(DataGridView9.RowCount - 1);
				short num3 = (short)(DataGridView9.Columns.Count - 1);
				Worksheet worksheet2 = worksheet;
				worksheet2.Cells.Select();
				worksheet2.Cells.Delete(Missing.Value);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "Value", new object[1] { Constant.societyname }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[2, 1], (Type)null, "Value", new object[1] { "Receipt & Payment for " + mtxtDateFrom.Text + " - " + mtxtDateTo.Text }, (string[])null, (Type[])null, false, true);
				short num4 = num3;
				short num5 = 0;
				while (true)
				{
					short num6 = num5;
					short num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					NewLateBinding.LateSetComplex(worksheet2.Cells[3, num5 + 1], (Type)null, "Value", new object[1] { DataGridView9.Columns[num5].HeaderText }, (string[])null, (Type[])null, false, true);
					num5 = (short)unchecked(num5 + 1);
				}
				short num8 = num2;
				short num9 = 0;
				while (true)
				{
					short num10 = num9;
					short num7 = num8;
					if (num10 > num7)
					{
						break;
					}
					short num11 = num3;
					short num12 = 0;
					while (true)
					{
						short num13 = num12;
						num7 = num11;
						if (num13 > num7)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet2.Cells[num9 + 4, num12 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num9].Cells[num12].Value) }, (string[])null, (Type[])null, false, true);
						if (num12 == 2 && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(worksheet2.Cells[num9 + 4, num12 + 1], (Type)null, "value", new object[0], (string[])null, (Type[])null, (bool[])null), (object)"B", false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num9 + 4, 1], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num9 + 4, 2], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
						}
						if (num12 == 5 && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(worksheet2.Cells[num9 + 4, num12 + 1], (Type)null, "value", new object[0], (string[])null, (Type[])null, (bool[])null), (object)"B", false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num9 + 4, 4], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num9 + 4, 5], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
						}
						num12 = (short)unchecked(num12 + 1);
					}
					num9 = (short)unchecked(num9 + 1);
				}
				if (chkSignPrint.Checked)
				{
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 5, 2], (Type)null, "value", new object[1] { txtFooter1.Text }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 9, 2], (Type)null, "value", new object[1] { txtFooter2.Text }, (string[])null, (Type[])null, false, true);
				}
				worksheet2.Cells.Select();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 40 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 40 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 7], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 8], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 9], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 10], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["C:C", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["F:J", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 2]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 3, 2])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 5]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 3, 5])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 5])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 5])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 5])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 5])).VerticalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 5])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 5])).Font.Size = 11;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 5])).WrapText = true;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 5, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 5, 5])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 9, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 9, 5])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 5, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 9, 5])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 5, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 9, 5])).VerticalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 5, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 9, 5])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 5, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 9, 5])).Font.Size = 11;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 5, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 9, 5])).WrapText = true;
				worksheet2 = null;
				Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 3, 5])).Borders[XlBordersIndex.xlEdgeTop];
				border.LineStyle = XlLineStyle.xlContinuous;
				border.Weight = XlBorderWeight.xlThin;
				border = null;
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 3, 5])).Borders[XlBordersIndex.xlEdgeBottom];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 3, 5])).Borders[XlBordersIndex.xlEdgeLeft];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 3, 5])).Borders[XlBordersIndex.xlEdgeRight];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				Border border5 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 3, 2])).Borders[XlBordersIndex.xlEdgeRight];
				border5.LineStyle = XlLineStyle.xlContinuous;
				border5.Weight = XlBorderWeight.xlThin;
				border5 = null;
				Border border6 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 2, 5])).Borders[XlBordersIndex.xlEdgeBottom];
				border6.LineStyle = XlLineStyle.xlContinuous;
				border6.Weight = XlBorderWeight.xlThin;
				border6 = null;
				Border border7 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 5])).Borders[XlBordersIndex.xlEdgeBottom];
				border7.LineStyle = XlLineStyle.xlContinuous;
				border7.Weight = XlBorderWeight.xlThin;
				border7 = null;
				Border border8 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 5])).Borders[XlBordersIndex.xlEdgeBottom];
				border8.LineStyle = XlLineStyle.xlContinuous;
				border8.Weight = XlBorderWeight.xlThin;
				border8 = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)("Export Excel Error " + ex2.Message), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor.Current = Cursors.Default;
				application = null;
				Interaction.MsgBox((object)"Export Complete ", (MsgBoxStyle)0, (object)null);
			}
		}
	}
}
