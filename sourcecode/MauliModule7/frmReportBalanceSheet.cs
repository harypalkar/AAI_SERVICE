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
using CrystalDecisions.Shared;
using MauliModule7.My;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportBalanceSheet : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpShowReport")]
	private System.Windows.Forms.GroupBox _grpShowReport;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("btnPrint")]
	private System.Windows.Forms.Button _btnPrint;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpVisible")]
	private System.Windows.Forms.GroupBox _grpVisible;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("txtTitle")]
	private System.Windows.Forms.TextBox _txtTitle;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("btnShow")]
	private System.Windows.Forms.Button _btnShow;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("btnCancle")]
	private System.Windows.Forms.Button _btnCancle;

	[AccessedThroughProperty("grpPrint")]
	private System.Windows.Forms.GroupBox _grpPrint;

	[AccessedThroughProperty("chkPrintFooter")]
	private System.Windows.Forms.CheckBox _chkPrintFooter;

	[AccessedThroughProperty("txtEndYear")]
	private System.Windows.Forms.TextBox _txtEndYear;

	[AccessedThroughProperty("txtStartYear")]
	private System.Windows.Forms.TextBox _txtStartYear;

	[AccessedThroughProperty("chkHeaderDate")]
	private System.Windows.Forms.CheckBox _chkHeaderDate;

	[AccessedThroughProperty("btnExport")]
	private System.Windows.Forms.Button _btnExport;

	[AccessedThroughProperty("lblFileName")]
	private System.Windows.Forms.Label _lblFileName;

	[AccessedThroughProperty("lblBOA")]
	private System.Windows.Forms.Label _lblBOA;

	private int rk;

	private int fk;

	private string vgpname;

	private double vgptotal;

	private double vgpprevtotal;

	private double vmdbtotal;

	private double vmcrtotal;

	private double vmdbop;

	private double vmcrop;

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

	internal virtual System.Windows.Forms.TextBox txtTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtTitle_KeyDown;
			if (_txtTitle != null)
			{
				_txtTitle.KeyDown -= value2;
			}
			_txtTitle = value;
			if (_txtTitle != null)
			{
				_txtTitle.KeyDown += value2;
			}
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

	internal virtual DataGridView DataGridView8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView8 = value;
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

	internal virtual System.Windows.Forms.Button btnShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShow_Click;
			if (_btnShow != null)
			{
				_btnShow.Click -= value2;
			}
			_btnShow = value;
			if (_btnShow != null)
			{
				_btnShow.Click += value2;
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

	internal virtual System.Windows.Forms.CheckBox chkPrintFooter
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintFooter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintFooter = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox txtEndYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEndYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEndYear = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox txtStartYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStartYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStartYear = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkHeaderDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHeaderDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkHeaderDate = value;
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

	internal virtual System.Windows.Forms.Label lblFileName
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

	internal virtual System.Windows.Forms.Label lblBOA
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
	public frmReportBalanceSheet()
	{
		base.KeyDown += frmReportBalanceSheet_KeyDown;
		base.Load += frmReportBalanceSheet_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportBalanceSheet));
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.btnShow = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.lblFileName = new System.Windows.Forms.Label();
		this.lblBOA = new System.Windows.Forms.Label();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.btnCancle = new System.Windows.Forms.Button();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.btnExport = new System.Windows.Forms.Button();
		this.txtEndYear = new System.Windows.Forms.TextBox();
		this.txtStartYear = new System.Windows.Forms.TextBox();
		this.chkHeaderDate = new System.Windows.Forms.CheckBox();
		this.chkPrintFooter = new System.Windows.Forms.CheckBox();
		this.grpShowReport.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.grpPrint.SuspendLayout();
		this.SuspendLayout();
		this.grpShowReport.Controls.Add(this.mtxtDate);
		this.grpShowReport.Controls.Add(this.btnShow);
		System.Windows.Forms.GroupBox groupBox = this.grpShowReport;
		System.Drawing.Point location = new System.Drawing.Point(32, 504);
		groupBox.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShowReport;
		System.Drawing.Size size = new System.Drawing.Size(222, 42);
		groupBox2.Size = size;
		this.grpShowReport.TabIndex = 1;
		this.grpShowReport.TabStop = false;
		this.grpShowReport.Text = "As On";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(6, 14);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 2;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		System.Windows.Forms.Button button = this.btnShow;
		location = new System.Drawing.Point(104, 8);
		button.Location = location;
		this.btnShow.Name = "btnShow";
		System.Windows.Forms.Button button2 = this.btnShow;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnShow.TabIndex = 84;
		this.btnShow.Text = "&Show Report";
		this.btnShow.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(417, 19);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnPrint.TabIndex = 3;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView5;
		location = new System.Drawing.Point(6, 73);
		dataGridView.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView5;
		size = new System.Drawing.Size(15, 10);
		dataGridView2.Size = size;
		this.DataGridView5.TabIndex = 25;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView4;
		location = new System.Drawing.Point(6, 53);
		dataGridView3.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView4;
		size = new System.Drawing.Size(10, 14);
		dataGridView4.Size = size;
		this.DataGridView4.TabIndex = 24;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 38);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 13);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 23;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView2;
		location = new System.Drawing.Point(26, 37);
		dataGridView7.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView2.TabIndex = 22;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView9.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView10.Size = size;
		this.DataGridView1.TabIndex = 21;
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView7);
		System.Windows.Forms.GroupBox groupBox3 = this.grpVisible;
		location = new System.Drawing.Point(12, 467);
		groupBox3.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox4 = this.grpVisible;
		size = new System.Drawing.Size(48, 100);
		groupBox4.Size = size;
		this.grpVisible.TabIndex = 26;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.lblFileName.AutoSize = true;
		System.Windows.Forms.Label label = this.lblFileName;
		location = new System.Drawing.Point(17, 52);
		label.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label2 = this.lblFileName;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblFileName.TabIndex = 34;
		this.lblFileName.Text = "Label3";
		this.lblBOA.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblBOA;
		location = new System.Drawing.Point(9, 37);
		label3.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label4 = this.lblBOA;
		size = new System.Drawing.Size(28, 13);
		label4.Size = size;
		this.lblBOA.TabIndex = 33;
		this.lblBOA.Text = "Print";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView8;
		location = new System.Drawing.Point(22, 64);
		dataGridView11.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView8.TabIndex = 32;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView6;
		location = new System.Drawing.Point(26, 22);
		dataGridView13.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView6;
		size = new System.Drawing.Size(16, 10);
		dataGridView14.Size = size;
		this.DataGridView6.TabIndex = 26;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView7;
		location = new System.Drawing.Point(32, 53);
		dataGridView15.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView7.TabIndex = 31;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(21, 17);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(27, 13);
		label6.Size = size;
		this.Label1.TabIndex = 30;
		this.Label1.Text = "Title";
		System.Windows.Forms.TextBox textBox = this.txtTitle;
		location = new System.Drawing.Point(54, 14);
		textBox.Location = location;
		this.txtTitle.MaxLength = 80;
		this.txtTitle.Name = "txtTitle";
		System.Windows.Forms.TextBox textBox2 = this.txtTitle;
		size = new System.Drawing.Size(353, 20);
		textBox2.Size = size;
		this.txtTitle.TabIndex = 0;
		this.txtTitle.Text = "Balance Sheet As On";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(658, 375);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(0, 1);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(991, 483);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 86;
		System.Windows.Forms.Button button7 = this.btnCancle;
		location = new System.Drawing.Point(621, 19);
		button7.Location = location;
		this.btnCancle.Name = "btnCancle";
		System.Windows.Forms.Button button8 = this.btnCancle;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnCancle.TabIndex = 87;
		this.btnCancle.Text = "Ca&ncel";
		this.btnCancle.UseVisualStyleBackColor = true;
		this.grpPrint.Controls.Add(this.btnExport);
		this.grpPrint.Controls.Add(this.txtEndYear);
		this.grpPrint.Controls.Add(this.txtStartYear);
		this.grpPrint.Controls.Add(this.chkHeaderDate);
		this.grpPrint.Controls.Add(this.chkPrintFooter);
		this.grpPrint.Controls.Add(this.Label1);
		this.grpPrint.Controls.Add(this.btnCancle);
		this.grpPrint.Controls.Add(this.txtTitle);
		this.grpPrint.Controls.Add(this.btnPrint);
		System.Windows.Forms.GroupBox groupBox5 = this.grpPrint;
		location = new System.Drawing.Point(260, 490);
		groupBox5.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox6 = this.grpPrint;
		size = new System.Drawing.Size(731, 67);
		groupBox6.Size = size;
		this.grpPrint.TabIndex = 88;
		this.grpPrint.TabStop = false;
		System.Windows.Forms.Button button9 = this.btnExport;
		location = new System.Drawing.Point(520, 19);
		button9.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button10 = this.btnExport;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnExport.TabIndex = 96;
		this.btnExport.Text = "&Export to Excel";
		this.btnExport.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtEndYear;
		location = new System.Drawing.Point(227, 38);
		textBox3.Location = location;
		this.txtEndYear.MaxLength = 80;
		this.txtEndYear.Name = "txtEndYear";
		System.Windows.Forms.TextBox textBox4 = this.txtEndYear;
		size = new System.Drawing.Size(81, 20);
		textBox4.Size = size;
		this.txtEndYear.TabIndex = 95;
		System.Windows.Forms.TextBox textBox5 = this.txtStartYear;
		location = new System.Drawing.Point(140, 38);
		textBox5.Location = location;
		this.txtStartYear.MaxLength = 80;
		this.txtStartYear.Name = "txtStartYear";
		System.Windows.Forms.TextBox textBox6 = this.txtStartYear;
		size = new System.Drawing.Size(81, 20);
		textBox6.Size = size;
		this.txtStartYear.TabIndex = 94;
		this.chkHeaderDate.AutoSize = true;
		this.chkHeaderDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkHeaderDate;
		location = new System.Drawing.Point(21, 41);
		checkBox.Location = location;
		this.chkHeaderDate.Name = "chkHeaderDate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHeaderDate;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHeaderDate.TabIndex = 93;
		this.chkHeaderDate.Text = "Show Date in Title";
		this.chkHeaderDate.UseVisualStyleBackColor = true;
		this.chkPrintFooter.AutoSize = true;
		this.chkPrintFooter.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPrintFooter;
		location = new System.Drawing.Point(327, 41);
		checkBox3.Location = location;
		this.chkPrintFooter.Name = "chkPrintFooter";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPrintFooter;
		size = new System.Drawing.Size(80, 17);
		checkBox4.Size = size;
		this.chkPrintFooter.TabIndex = 90;
		this.chkPrintFooter.Text = "Print Footer";
		this.chkPrintFooter.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.DataGridView9);
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.grpShowReport);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportBalanceSheet";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Balance Sheet";
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmReportBalanceSheet_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportBalanceSheet_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpShowReport.Visible = true;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		txtStartYear.Text = Conversions.ToString(Constant.socFYSTART.AddDays(-1.0));
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnShow.Focus();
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		PrintBOABS();
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeto = mtxtDate.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		DataGridView1.DataSource = null;
		DataGridView1.ColumnCount = 0;
		DataGridView3.DataSource = null;
		DataGridView3.ColumnCount = 0;
		DataGridView5.DataSource = null;
		DataGridView5.ColumnCount = 0;
		DataGridView7.DataSource = null;
		DataGridView7.ColumnCount = 0;
		DataGridView8.DataSource = null;
		DataGridView8.ColumnCount = 0;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocGroup.GrpPrimaryId, SocGroup.GrpPrimaryName, SocGroup.SocGroupId, SocGroup.GrpName, SocAccount.AccCode, SocAccount.AccName1, SocAccount.Pr_Bal, SocAccount.Op_Bal, SocGroup.Grpsubtotal FROM ((SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId) INNER JOIN SocGroup ON SocAccountMain.SocSubGroupId = SocGroup.SocGroupId WHERE(((SocGroup.SocGroupId) <> 31) And ((SocAccountMain.GrpMainId) = 2) And ((SocAccountMain.SocAccountType) = 1)) ORDER BY SocGroup.GrpPrimaryName, SocGroup.GrpName, SocAccount.AccCode", oleDbConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocGroup.GrpPrimaryId, SocGroup.GrpPrimaryName, SocGroup.SocGroupId, SocGroup.GrpName, SocAccount.AccCode, SocAccount.AccName1, SocAccount.Pr_Bal, SocAccount.Op_Bal, SocGroup.Grpsubtotal FROM ((SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId) INNER JOIN SocGroup ON SocAccountMain.SocSubGroupId = SocGroup.SocGroupId WHERE(((SocGroup.SocGroupId) <> 20) And ((SocAccountMain.GrpMainId) = 1) And ((SocAccountMain.SocAccountType) = 1)) ORDER BY SocGroup.GrpPrimaryName, SocGroup.GrpName, SocAccount.AccCode", oleDbConnection);
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Round(Sum(SocTran.SocTranAmount),2) AS SumOfSocTranAmount FROM SocTran WHERE(SocTran.SocTranDate <= #" + Constant.dateRangeto + "#  AND SocTran.SocTranType <> 'OPBR')GROUP BY SocTran.SocAccountMainId ORDER BY SocTran.SocAccountMainId", oleDbConnection);
		System.Data.DataTable dataTable3 = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocGroup.GrpPrimaryId, SocGroup.GrpPrimaryName, SocGroup.SocGroupId, SocGroup.GrpName, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocGroup.Grpsubtotal  FROM (((SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocGroup ON SocAccountMain.SocGroupId = SocGroup.SocGroupId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId) INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocAccountMain.GrpMainId) = 1) And ((SocAccountMain.SocAccountType) = 2)) ORDER BY SocGroup.GrpPrimaryName, SocGroup.GrpName", oleDbConnection);
		System.Data.DataTable dataTable4 = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView5.DataSource = dataTable4;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocInfo.* FROM SocInfo", oleDbConnection);
		System.Data.DataTable dataTable5 = new System.Data.DataTable("SocInfo");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView6.DataSource = dataTable5;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocGroup.GrpPrimaryId, SocGroup.GrpPrimaryName, SocGroup.SocGroupId, SocGroup.GrpName, SocAccount.AccCode, SocAccount.AccName1, SocAccount.Pr_Bal, SocAccount.Op_Bal, SocGroup.Grpsubtotal FROM ((SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId) INNER JOIN SocGroup ON SocAccountMain.SocSubGroupId = SocGroup.SocGroupId WHERE(((SocGroup.SocGroupId) = 31) And ((SocAccountMain.GrpMainId) = 2) And ((SocAccountMain.SocAccountType) = 1)) ORDER BY SocGroup.GrpPrimaryName, SocGroup.GrpName, SocAccount.AccCode", oleDbConnection);
		System.Data.DataTable dataTable6 = new System.Data.DataTable("SocInfo");
		oleDbDataAdapter6.Fill(dataTable6);
		DataGridView7.DataSource = dataTable6;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocGroup.GrpPrimaryId, SocGroup.GrpPrimaryName, SocGroup.SocGroupId, SocGroup.GrpName, SocAccount.AccCode, SocAccount.AccName1, SocAccount.Pr_Bal, SocAccount.Op_Bal, SocGroup.Grpsubtotal FROM ((SocAccountMain LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId) INNER JOIN SocGroup ON SocAccountMain.SocSubGroupId = SocGroup.SocGroupId WHERE(((SocGroup.SocGroupId) = 20) And ((SocAccountMain.GrpMainId) = 1) And ((SocAccountMain.SocAccountType) = 1)) ORDER BY SocGroup.GrpPrimaryName, SocGroup.GrpName, SocAccount.AccCode", oleDbConnection);
		System.Data.DataTable dataTable7 = new System.Data.DataTable("SocInfo");
		oleDbDataAdapter7.Fill(dataTable7);
		DataGridView8.DataSource = dataTable7;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView1.Columns.Add("Tran", "Tran");
		DataGridView1.Columns.Add("Closing", "Closing");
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
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value)))
				{
					DataGridView1.Rows[num2].Cells[7].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value)))
				{
					DataGridView1.Rows[num2].Cells[8].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value)))
				{
					DataGridView1.Rows[num2].Cells[10].Value = 0;
				}
				int num5 = DataGridView4.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[0].Value, DataGridView4.Rows[num6].Cells[0].Value, false))
					{
						DataGridView1.Rows[num2].Cells[10].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num6].Cells[1].Value));
						DataGridView1.Rows[num2].Cells[11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value));
					}
					num6++;
				}
				num2++;
			}
			DataGridView7.Columns.Add("Tran", "Tran");
			DataGridView7.Columns.Add("Closing", "Closing");
			int num8 = DataGridView7.RowCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num9].Cells[7].Value)))
				{
					DataGridView7.Rows[num9].Cells[7].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num9].Cells[8].Value)))
				{
					DataGridView7.Rows[num9].Cells[8].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num9].Cells[10].Value)))
				{
					DataGridView7.Rows[num9].Cells[10].Value = 0;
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[num9].Cells[0].Value, DataGridView4.Rows[num12].Cells[0].Value, false))
					{
						DataGridView7.Rows[num9].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[1].Value);
						DataGridView7.Rows[num9].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num9].Cells[10].Value);
					}
					num12++;
				}
				num9++;
			}
			DataGridView3.Columns.Add("Tran", "Tran");
			DataGridView3.Columns.Add("Closing", "Closing");
			int num14 = DataGridView3.RowCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[7].Value)))
				{
					DataGridView3.Rows[num15].Cells[7].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[8].Value)))
				{
					DataGridView3.Rows[num15].Cells[8].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[10].Value)))
				{
					DataGridView3.Rows[num15].Cells[10].Value = 0;
				}
				int num17 = DataGridView4.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num15].Cells[0].Value, DataGridView4.Rows[num18].Cells[0].Value, false))
					{
						DataGridView3.Rows[num15].Cells[10].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[1].Value));
						DataGridView3.Rows[num15].Cells[11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[10].Value));
					}
					num18++;
				}
				num15++;
			}
			DataGridView8.Columns.Add("Tran", "Tran");
			DataGridView8.Columns.Add("Closing", "Closing");
			int num20 = DataGridView8.RowCount - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				int num4 = num20;
				if (num22 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num21].Cells[7].Value)))
				{
					DataGridView8.Rows[num21].Cells[7].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num21].Cells[8].Value)))
				{
					DataGridView8.Rows[num21].Cells[8].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num21].Cells[10].Value)))
				{
					DataGridView8.Rows[num21].Cells[10].Value = 0;
				}
				int num23 = DataGridView4.RowCount - 1;
				int num24 = 0;
				while (true)
				{
					int num25 = num24;
					num4 = num23;
					if (num25 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView8.Rows[num21].Cells[0].Value, DataGridView4.Rows[num24].Cells[0].Value, false))
					{
						DataGridView8.Rows[num21].Cells[10].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[1].Value));
						DataGridView8.Rows[num21].Cells[11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num21].Cells[10].Value));
					}
					num24++;
				}
				num21++;
			}
			DataGridView5.Columns.Add("Tran", "Tran");
			DataGridView5.Columns.Add("Closing", "Closing");
			int num26 = DataGridView5.RowCount - 1;
			int num27 = 0;
			while (true)
			{
				int num28 = num27;
				int num4 = num26;
				if (num28 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[7].Value)))
				{
					DataGridView5.Rows[num27].Cells[7].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[8].Value)))
				{
					DataGridView5.Rows[num27].Cells[8].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[10].Value)))
				{
					DataGridView5.Rows[num27].Cells[10].Value = 0;
				}
				DataGridView5.Rows[num27].Cells[11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[8].Value));
				int num29 = DataGridView4.RowCount - 1;
				int num30 = 0;
				while (true)
				{
					int num31 = num30;
					num4 = num29;
					if (num31 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[num27].Cells[0].Value, DataGridView4.Rows[num30].Cells[0].Value, false))
					{
						DataGridView5.Rows[num27].Cells[10].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num30].Cells[1].Value)), 2);
						DataGridView5.Rows[num27].Cells[11].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num27].Cells[10].Value)), 2);
					}
					num30++;
				}
				num27++;
			}
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			DataGridView2.ColumnCount = 15;
			DataGridView2.RowCount = 0;
			rk = 0;
			vgpname = "";
			vgptotal = 0.0;
			vgpprevtotal = 0.0;
			vmdbtotal = 0.0;
			vmcrtotal = 0.0;
			if (DataGridView1.RowCount > 0)
			{
				int num32 = DataGridView1.RowCount - 1;
				int num33 = 0;
				while (true)
				{
					int num34 = num33;
					int num4 = num32;
					if (num34 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(DataGridView1.Rows[num33].Cells[8].Value, (object)0, false), Operators.CompareObjectNotEqual(DataGridView1.Rows[num33].Cells[10].Value, (object)0, false))))
					{
						if (Operators.CompareString(vgpname.Trim(), DataGridView1.Rows[num33].Cells[4].Value.ToString().Trim(), false) == 0)
						{
							if (Operators.CompareString(DataGridView1.Rows[num33].Cells[9].Value.ToString().Trim(), "False", false) == 0)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
								{
									Operators.NegateObject(DataGridView1.Rows[num33].Cells[8].Value),
									2
								}, (string[])null, (Type[])null, (bool[])null));
								DataGridView2.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[6].Value);
								DataGridView2.Rows[rk].Cells[2].Value = Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[11].Value))), 2);
								DataGridView2.Rows[rk].Cells[4].Value = "A";
								DataGridView2.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[5].Value);
								DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[9].Value);
								vgptotal = Conversions.ToDouble(Operators.AddObject(Operators.AddObject((object)vgptotal, DataGridView1.Rows[num33].Cells[11].Value), DataGridView1.Rows[num33].Cells[8].Value));
								vgpname = DataGridView1.Rows[num33].Cells[4].Value.ToString();
								rk++;
							}
							else
							{
								vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView1.Rows[num33].Cells[8].Value));
								vgptotal = Conversions.ToDouble(Operators.AddObject(Operators.AddObject((object)vgptotal, DataGridView1.Rows[num33].Cells[11].Value), DataGridView1.Rows[num33].Cells[8].Value));
								vgpname = DataGridView1.Rows[num33].Cells[4].Value.ToString();
							}
						}
						else
						{
							if (rk >= 1)
							{
								if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
								{
									DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
								}
								else
								{
									DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
									DataGridView2.Rows[rk - 1].Cells[0].Value = Math.Round(0.0 - vgpprevtotal, 2);
								}
								vgptotal = 0.0;
								vgpprevtotal = 0.0;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[rk].Cells[1].Value = DataGridView1.Rows[num33].Cells[4].Value.ToString();
							DataGridView2.Rows[rk].Cells[4].Value = "G";
							DataGridView2.Rows[rk].Cells[12].Value = DataGridView1.Rows[num33].Cells[9].Value.ToString();
							rk++;
							if (Operators.CompareString(DataGridView1.Rows[num33].Cells[9].Value.ToString().Trim(), "False", false) == 0)
							{
								vgptotal = 0.0;
								vgpprevtotal = 0.0;
								DataGridView2.Rows.Add();
								DataGridView2.Rows[rk].Cells[0].Value = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
								{
									Operators.NegateObject(DataGridView1.Rows[num33].Cells[8].Value),
									2
								}, (string[])null, (Type[])null, (bool[])null));
								DataGridView2.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[6].Value);
								DataGridView2.Rows[rk].Cells[2].Value = Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[11].Value))), 2);
								DataGridView2.Rows[rk].Cells[4].Value = "A";
								DataGridView2.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[5].Value);
								DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[9].Value);
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[8].Value));
								vgpname = DataGridView1.Rows[num33].Cells[4].Value.ToString();
								rk++;
							}
							else
							{
								vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView1.Rows[num33].Cells[8].Value));
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num33].Cells[8].Value));
								vgpname = DataGridView1.Rows[num33].Cells[4].Value.ToString();
							}
						}
					}
					num33++;
				}
				if (rk >= 1)
				{
					if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
					{
						DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
					}
					else
					{
						DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
						DataGridView2.Rows[rk - 1].Cells[0].Value = Math.Round(0.0 - vgpprevtotal, 2);
					}
					vgptotal = 0.0;
					vgpprevtotal = 0.0;
				}
			}
			fk = DataGridView2.RowCount - 1;
			rk = 0;
			vgpname = "";
			vgptotal = 0.0;
			vgpprevtotal = 0.0;
			int num35 = DataGridView3.RowCount - 1;
			int num36 = 0;
			while (true)
			{
				int num37 = num36;
				int num4 = num35;
				if (num37 > num4)
				{
					break;
				}
				if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(DataGridView3.Rows[num36].Cells[8].Value, (object)0, false), Operators.CompareObjectNotEqual(DataGridView3.Rows[num36].Cells[11].Value, (object)0, false))))
				{
					if (Operators.CompareString(vgpname.Trim(), DataGridView3.Rows[num36].Cells[4].Value.ToString().Trim(), false) == 0)
					{
						if (Operators.CompareString(DataGridView3.Rows[num36].Cells[9].Value.ToString().Trim(), "False", false) == 0)
						{
							if (rk > fk)
							{
								DataGridView2.Rows.Add();
							}
							DataGridView2.Rows[rk].Cells[5].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[8].Value)), 2);
							DataGridView2.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[6].Value);
							DataGridView2.Rows[rk].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[11].Value)), 2);
							DataGridView2.Rows[rk].Cells[9].Value = "A";
							DataGridView2.Rows[rk].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[5].Value);
							DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[9].Value);
							vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[8].Value));
							vgpname = DataGridView3.Rows[num36].Cells[4].Value.ToString();
							rk++;
						}
						else
						{
							vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView3.Rows[num36].Cells[7].Value));
							vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[8].Value));
							vgpname = DataGridView3.Rows[num36].Cells[4].Value.ToString();
						}
					}
					else
					{
						if (rk >= 1)
						{
							if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
							{
								DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
							}
							else
							{
								DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
								DataGridView2.Rows[rk - 1].Cells[5].Value = Math.Round(vgpprevtotal, 2);
							}
							vgptotal = 0.0;
							vgpprevtotal = 0.0;
						}
						if (rk > fk)
						{
							DataGridView2.Rows.Add();
						}
						DataGridView2.Rows[rk].Cells[6].Value = DataGridView3.Rows[num36].Cells[4].Value.ToString();
						DataGridView2.Rows[rk].Cells[9].Value = "G";
						DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[9].Value);
						rk++;
						if (Operators.CompareString(DataGridView3.Rows[num36].Cells[9].Value.ToString().Trim(), "False", false) == 0)
						{
							vgptotal = 0.0;
							vgpprevtotal = 0.0;
							if (rk > fk)
							{
								DataGridView2.Rows.Add();
							}
							DataGridView2.Rows[rk].Cells[5].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[8].Value)), 2);
							DataGridView2.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[6].Value);
							DataGridView2.Rows[rk].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[11].Value)), 2);
							DataGridView2.Rows[rk].Cells[9].Value = "A";
							DataGridView2.Rows[rk].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[5].Value);
							DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num36].Cells[9].Value);
							vgptotal = Conversions.ToDouble(Operators.AddObject(Operators.AddObject((object)vgptotal, DataGridView3.Rows[num36].Cells[11].Value), DataGridView3.Rows[num36].Cells[8].Value));
							vgpname = DataGridView3.Rows[num36].Cells[4].Value.ToString();
							rk++;
						}
						else
						{
							vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView3.Rows[num36].Cells[7].Value));
							vgptotal = Conversions.ToDouble(Operators.AddObject(Operators.AddObject((object)vgptotal, DataGridView3.Rows[num36].Cells[11].Value), DataGridView3.Rows[num36].Cells[8].Value));
							vgpname = DataGridView3.Rows[num36].Cells[4].Value.ToString();
						}
					}
				}
				num36++;
			}
			if (rk >= 1)
			{
				if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
				{
					DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
				}
				else
				{
					DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
					DataGridView2.Rows[rk - 1].Cells[5].Value = Math.Round(vgpprevtotal, 2);
				}
			}
			vgptotal = 0.0;
			vgpprevtotal = 0.0;
			vmdbop = 0.0;
			vmcrop = 0.0;
			vmdbtotal = 0.0;
			vmcrtotal = 0.0;
			string text = "0";
			int num38 = DataGridView5.RowCount - 1;
			int num39 = 0;
			while (true)
			{
				int num40 = num39;
				int num4 = num38;
				if (num40 > num4)
				{
					break;
				}
				if (Operators.CompareString(DataGridView5.Rows[num39].Cells[9].Value.ToString().Trim(), "True", false) == 0)
				{
					text = "0";
					if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(DataGridView5.Rows[num39].Cells[7].Value, DataGridView5.Rows[num39].Cells[8].Value), (object)0, false))
					{
						vmdbop += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num39].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num39].Cells[8].Value)), 2);
					}
					else
					{
						vmcrop += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num39].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num39].Cells[8].Value)), 2);
					}
					if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView5.Rows[num39].Cells[11].Value, (object)0, false))
					{
						vmdbtotal += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num39].Cells[11].Value)), 2);
					}
					else
					{
						vmcrtotal += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num39].Cells[11].Value)), 2);
					}
				}
				else
				{
					text = "1";
				}
				num39++;
			}
			rk = DataGridView2.RowCount;
			if (Operators.CompareString(text, "0", false) == 0)
			{
				DataGridView2.Rows.Add();
				DataGridView2.Rows[rk].Cells[0].Value = Math.Round(0.0 - vmcrop, 2);
				DataGridView2.Rows[rk].Cells[1].Value = "Advance From Member";
				DataGridView2.Rows[rk].Cells[3].Value = Math.Round(0.0 - vmcrtotal, 2);
				DataGridView2.Rows[rk].Cells[4].Value = "D";
				DataGridView2.Rows[rk].Cells[5].Value = Math.Round(vmdbop, 2);
				DataGridView2.Rows[rk].Cells[6].Value = "Dues from Member";
				DataGridView2.Rows[rk].Cells[8].Value = Math.Round(vmdbtotal, 2);
				DataGridView2.Rows[rk].Cells[9].Value = "D";
				rk++;
			}
			if (Operators.CompareString(text, "1", false) == 0)
			{
				DataGridView2.Rows.Add();
				DataGridView2.Rows[rk].Cells[1].Value = "Advance From Member";
				DataGridView2.Rows[rk].Cells[4].Value = "D";
				DataGridView2.Rows[rk].Cells[6].Value = "Dues from Member";
				DataGridView2.Rows[rk].Cells[9].Value = "D";
				rk++;
				vmdbtotal = 0.0;
				vmcrtotal = 0.0;
				int num41 = rk;
				int num42 = DataGridView5.RowCount - 1;
				int num43 = 0;
				while (true)
				{
					int num44 = num43;
					int num4 = num42;
					if (num44 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectGreater(Operators.AddObject(DataGridView5.Rows[num43].Cells[7].Value, DataGridView5.Rows[num43].Cells[8].Value), (object)0, false), Operators.CompareObjectGreater(DataGridView5.Rows[num43].Cells[11].Value, (object)0, false))))
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[rk].Cells[5].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num43].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num43].Cells[8].Value)), 2);
						DataGridView2.Rows[rk].Cells[6].Value = DataGridView5.Rows[num43].Cells[5].Value.ToString().Trim() + " - " + DataGridView5.Rows[num43].Cells[6].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num43].Cells[11].Value)), 2);
						DataGridView2.Rows[rk].Cells[9].Value = "B";
						if (Operators.ConditionalCompareObjectLess(DataGridView2.Rows[rk].Cells[5].Value, (object)0, false))
						{
							DataGridView2.Rows[rk].Cells[5].Value = 0;
						}
						if (Operators.ConditionalCompareObjectLess(DataGridView2.Rows[rk].Cells[7].Value, (object)0, false))
						{
							DataGridView2.Rows[rk].Cells[7].Value = 0;
						}
						vmdbtotal += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[rk].Cells[7].Value)), 2);
						rk++;
					}
					num43++;
				}
				DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(Conversion.Val((object)vmdbtotal), 2);
				int num45 = rk - 1;
				rk = num41;
				int num46 = DataGridView5.RowCount - 1;
				int num47 = 0;
				while (true)
				{
					int num48 = num47;
					int num4 = num46;
					if (num48 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectLess(Operators.AddObject(DataGridView5.Rows[num47].Cells[7].Value, DataGridView5.Rows[num47].Cells[8].Value), (object)0, false), Operators.CompareObjectLess(DataGridView5.Rows[num47].Cells[11].Value, (object)0, false))))
					{
						if (rk > num45)
						{
							DataGridView2.Rows.Add();
						}
						DataGridView2.Rows[rk].Cells[0].Value = Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num47].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num47].Cells[8].Value))), 2);
						DataGridView2.Rows[rk].Cells[1].Value = DataGridView5.Rows[num47].Cells[5].Value.ToString().Trim() + " - " + DataGridView5.Rows[num47].Cells[6].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[2].Value = Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num47].Cells[11].Value)), 2);
						DataGridView2.Rows[rk].Cells[4].Value = "B";
						if (Operators.ConditionalCompareObjectLess(DataGridView2.Rows[rk].Cells[0].Value, (object)0, false))
						{
							DataGridView2.Rows[rk].Cells[0].Value = 0;
						}
						if (Operators.ConditionalCompareObjectLess(DataGridView2.Rows[rk].Cells[2].Value, (object)0, false))
						{
							DataGridView2.Rows[rk].Cells[2].Value = 0;
						}
						vmcrtotal += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[rk].Cells[2].Value)), 2);
						rk++;
					}
					num47++;
				}
				DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(Conversion.Val((object)vmcrtotal), 2);
				if (rk <= num45)
				{
					rk = num45 + 1;
				}
			}
			int num49 = rk;
			vgpname = "";
			vgptotal = 0.0;
			vgpprevtotal = 0.0;
			if (DataGridView7.RowCount > 0)
			{
				int num50 = DataGridView7.RowCount - 1;
				int num51 = 0;
				while (true)
				{
					int num52 = num51;
					int num4 = num50;
					if (num52 > num4)
					{
						break;
					}
					if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[8].Value)) != 0.0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[11].Value)) != 0.0))
					{
						if (Operators.CompareString(vgpname.Trim(), DataGridView7.Rows[num51].Cells[4].Value.ToString().Trim(), false) == 0)
						{
							if (Operators.CompareString(DataGridView7.Rows[num51].Cells[9].Value.ToString().Trim(), "False", false) == 0)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[rk].Cells[0].Value = Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[8].Value)), 2);
								DataGridView2.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[6].Value);
								DataGridView2.Rows[rk].Cells[2].Value = Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[11].Value))), 2);
								DataGridView2.Rows[rk].Cells[4].Value = "A";
								DataGridView2.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[5].Value);
								DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[9].Value);
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[8].Value));
								vgpname = DataGridView7.Rows[num51].Cells[4].Value.ToString();
								rk++;
							}
							else
							{
								vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView7.Rows[num51].Cells[7].Value));
								vgptotal = Conversions.ToDouble(Operators.AddObject(Operators.AddObject((object)vgptotal, DataGridView7.Rows[num51].Cells[11].Value), DataGridView7.Rows[num51].Cells[8].Value));
								vgpname = DataGridView7.Rows[num51].Cells[4].Value.ToString();
							}
						}
						else
						{
							if (num51 >= 3)
							{
								if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
								{
									DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
								}
								else
								{
									DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
									DataGridView2.Rows[rk - 1].Cells[0].Value = Math.Round(0.0 - vgpprevtotal, 2);
								}
								vgptotal = 0.0;
								vgpprevtotal = 0.0;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[rk].Cells[1].Value = DataGridView7.Rows[num51].Cells[4].Value.ToString();
							DataGridView2.Rows[rk].Cells[4].Value = "G";
							DataGridView2.Rows[rk].Cells[12].Value = DataGridView7.Rows[num51].Cells[9].Value.ToString();
							rk++;
							if (Operators.CompareString(DataGridView7.Rows[num51].Cells[9].Value.ToString().Trim(), "False", false) == 0)
							{
								vgptotal = 0.0;
								vgpprevtotal = 0.0;
								DataGridView2.Rows.Add();
								DataGridView2.Rows[rk].Cells[0].Value = Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[8].Value)), 2);
								DataGridView2.Rows[rk].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[6].Value);
								DataGridView2.Rows[rk].Cells[2].Value = Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[11].Value))), 2);
								DataGridView2.Rows[rk].Cells[4].Value = "A";
								DataGridView2.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[5].Value);
								DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[9].Value);
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num51].Cells[8].Value));
								vgpname = DataGridView7.Rows[num51].Cells[4].Value.ToString();
								rk++;
							}
							else
							{
								vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView7.Rows[num51].Cells[7].Value));
								vgptotal = Conversions.ToDouble(Operators.AddObject(Operators.AddObject((object)vgptotal, DataGridView7.Rows[num51].Cells[11].Value), DataGridView7.Rows[num51].Cells[8].Value));
								vgpname = DataGridView7.Rows[num51].Cells[4].Value.ToString();
							}
						}
					}
					num51++;
				}
				if (num49 != rk)
				{
					if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
					{
						DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
					}
					else
					{
						DataGridView2.Rows[rk - 1].Cells[3].Value = Math.Round(0.0 - vgptotal, 2);
						DataGridView2.Rows[rk - 1].Cells[0].Value = Math.Round(0.0 - vgpprevtotal, 2);
					}
					vgptotal = 0.0;
					vgpprevtotal = 0.0;
				}
			}
			if (DataGridView8.RowCount > 0)
			{
				fk = DataGridView2.RowCount - 1;
				vgpname = "";
				vgptotal = 0.0;
				vgpprevtotal = 0.0;
				int num53 = DataGridView8.RowCount - 1;
				int num54 = 0;
				while (true)
				{
					int num55 = num54;
					int num4 = num53;
					if (num55 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(DataGridView8.Rows[num54].Cells[8].Value, (object)0, false), Operators.CompareObjectNotEqual(DataGridView8.Rows[num54].Cells[11].Value, (object)0, false))))
					{
						if (Operators.CompareString(vgpname.Trim(), DataGridView8.Rows[num54].Cells[4].Value.ToString().Trim(), false) == 0)
						{
							if (Operators.CompareString(DataGridView8.Rows[num54].Cells[9].Value.ToString().Trim(), "False", false) == 0)
							{
								if (rk > fk)
								{
									DataGridView2.Rows.Add();
								}
								DataGridView2.Rows[rk].Cells[5].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value)), 2);
								DataGridView2.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[6].Value);
								DataGridView2.Rows[rk].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[11].Value)), 2);
								DataGridView2.Rows[rk].Cells[9].Value = "A";
								DataGridView2.Rows[rk].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[5].Value);
								DataGridView2.Rows[rk].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[9].Value);
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value));
								vgpname = DataGridView8.Rows[num54].Cells[4].Value.ToString();
								rk++;
							}
							else
							{
								vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView8.Rows[num54].Cells[7].Value));
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value));
								vgpname = DataGridView8.Rows[num54].Cells[4].Value.ToString();
							}
						}
						else
						{
							if (num54 >= 3)
							{
								if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
								{
									DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
								}
								else
								{
									DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
									DataGridView2.Rows[rk - 1].Cells[0].Value = Math.Round(vgpprevtotal, 2);
								}
								vgptotal = 0.0;
								vgpprevtotal = 0.0;
							}
							if (rk > fk)
							{
								DataGridView2.Rows.Add();
							}
							DataGridView2.Rows[rk].Cells[6].Value = DataGridView8.Rows[num54].Cells[4].Value.ToString();
							DataGridView2.Rows[rk].Cells[9].Value = "G";
							DataGridView2.Rows[rk].Cells[12].Value = DataGridView8.Rows[num54].Cells[9].Value.ToString();
							rk++;
							if (Operators.CompareString(DataGridView8.Rows[num54].Cells[9].Value.ToString().Trim(), "False", false) == 0)
							{
								vgptotal = 0.0;
								vgpprevtotal = 0.0;
								if (rk > fk)
								{
									DataGridView2.Rows.Add();
								}
								DataGridView2.Rows[rk].Cells[5].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value)), 2);
								DataGridView2.Rows[rk].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[6].Value);
								DataGridView2.Rows[rk].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[11].Value)), 2);
								DataGridView2.Rows[rk].Cells[9].Value = "A";
								DataGridView2.Rows[rk].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[5].Value);
								DataGridView2.Rows[rk].Cells[12].Value = DataGridView8.Rows[num54].Cells[9].Value.ToString();
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value));
								vgpname = DataGridView8.Rows[num54].Cells[4].Value.ToString();
								rk++;
							}
							else
							{
								vgpprevtotal = Conversions.ToDouble(Operators.AddObject((object)vgpprevtotal, DataGridView8.Rows[num54].Cells[7].Value));
								vgptotal = vgptotal + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[11].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num54].Cells[8].Value));
								vgpname = DataGridView8.Rows[num54].Cells[4].Value.ToString();
							}
						}
					}
					num54++;
				}
				if (rk >= 1)
				{
					if (Operators.CompareString(DataGridView2.Rows[rk - 1].Cells[12].Value.ToString().Trim(), "False", false) == 0)
					{
						DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
					}
					else
					{
						DataGridView2.Rows[rk - 1].Cells[8].Value = Math.Round(vgptotal, 2);
						DataGridView2.Rows[rk - 1].Cells[0].Value = Math.Round(vgpprevtotal, 2);
					}
				}
				vgptotal = 0.0;
				vgpprevtotal = 0.0;
			}
			DataGridView2.Columns[0].Name = "C1";
			DataGridView2.Columns[1].Name = "C2";
			DataGridView2.Columns[2].Name = "C3";
			DataGridView2.Columns[3].Name = "C4";
			DataGridView2.Columns[4].Name = "C5";
			DataGridView2.Columns[5].Name = "C6";
			DataGridView2.Columns[6].Name = "C7";
			DataGridView2.Columns[7].Name = "C8";
			DataGridView2.Columns[8].Name = "C9";
			DataGridView2.Columns[9].Name = "C10";
			DataGridView2.Columns[10].Name = "C11";
			DataGridView2.Columns[11].Name = "C12";
			DataGridView2.Columns[12].Name = "C13";
			DataGridView2.Columns[13].Name = "C14";
			DataGridView2.Columns[14].Name = "C15";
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

	private void txtTitle_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void btnShow_Click(object sender, EventArgs e)
	{
		Showreport();
		grpPrint.Visible = true;
		grpShowReport.Visible = false;
		txtEndYear.Text = mtxtDate.Text;
		txtTitle.Focus();
	}

	public DataSet Showreport()
	{
		GetFillGrid();
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.ColumnCount = 15;
		DataGridView9.RowCount = 0;
		DataGridView9.Columns[0].HeaderText = "Previous Year";
		DataGridView9.Columns[1].HeaderText = "Liabilities";
		DataGridView9.Columns[3].HeaderText = "Current Year";
		DataGridView9.Columns[6].HeaderText = "Previous Year";
		DataGridView9.Columns[7].HeaderText = "Assets";
		DataGridView9.Columns[9].HeaderText = "Current Year";
		DataGridView9.Columns[0].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[0].ValueType = typeof(double);
		DataGridView9.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView9.Columns[1].Width = 200;
		DataGridView9.Columns[2].Width = 80;
		DataGridView9.Columns[2].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[2].ValueType = typeof(double);
		DataGridView9.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView9.Columns[3].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[3].ValueType = typeof(double);
		DataGridView9.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView9.Columns[4].Visible = false;
		DataGridView9.Columns[5].Width = 5;
		DataGridView9.Columns[6].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[6].ValueType = typeof(double);
		DataGridView9.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView9.Columns[7].Width = 200;
		DataGridView9.Columns[8].Width = 80;
		DataGridView9.Columns[8].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[8].ValueType = typeof(double);
		DataGridView9.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView9.Columns[9].DefaultCellStyle.Format = "N2";
		DataGridView9.Columns[9].ValueType = typeof(double);
		DataGridView9.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		int num = 10;
		checked
		{
			int num2;
			int num3;
			do
			{
				DataGridView9.Columns[num].Visible = false;
				num++;
				num2 = num;
				num3 = 14;
			}
			while (num2 <= num3);
			DataGridView9.Rows.Add();
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = "AUTHORISED SHARE CAPITAL";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Style.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
			DataGridView9.Rows.Add();
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[17].Value);
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[16].Value);
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[17].Value);
			int num4 = DataGridView2.RowCount - 1;
			int num5 = 0;
			double num7 = default(double);
			double num8 = default(double);
			double num9 = default(double);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			while (true)
			{
				int num6 = num5;
				num3 = num4;
				if (num6 > num3)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[0].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[1].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[2].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[3].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[4].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[5].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[6].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[7].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[8].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[9].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[10].Value);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[11].Value);
				if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView2.Rows[num5].Cells[4].Value, (object)"G", false), Operators.CompareObjectEqual(DataGridView2.Rows[num5].Cells[4].Value, (object)"D", false))))
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Style.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
				}
				if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView2.Rows[num5].Cells[9].Value, (object)"G", false), Operators.CompareObjectEqual(DataGridView2.Rows[num5].Cells[9].Value, (object)"D", false))))
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Style.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
				}
				num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[0].Value));
				num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[2].Value));
				num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[3].Value));
				num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[5].Value));
				num11 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[7].Value));
				num12 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num5].Cells[8].Value));
				num5++;
			}
			if (num12 > num9)
			{
				DataGridView9.Rows.Add();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = 0;
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = "To Surplus during the year";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = Conversion.Val((object)num12) - Conversion.Val((object)num9);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = "T";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[6].Value = "";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Value = "";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[8].Value = "";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[10].Value = "T";
				num9 = num12;
			}
			else
			{
				DataGridView9.Rows.Add();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = "";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = "";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = "";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = "T";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[6].Value = 0;
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Value = "By Deficit during the year";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[8].Value = Conversion.Val((object)num9) - Conversion.Val((object)num12);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[10].Value = "T";
				num12 = num9;
			}
			DataGridView9.Rows.Add();
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = num7;
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = "Total";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = num9;
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = "T";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[6].Value = num10;
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Value = "Total";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[9].Value = num12;
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[10].Value = "T";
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
			if (DataGridView9.CurrentCell.ColumnIndex <= 4 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[4].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[11].Value.ToString().Trim();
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
			if (DataGridView9.CurrentCell.ColumnIndex > 5 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[10].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect3 = new frmAccountDetailDirect();
				frmAccountDetailDirect3.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[12].Value.ToString().Trim();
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
			if (DataGridView9.CurrentCell.ColumnIndex <= 4 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[4].Value, (object)"G", false))
			{
				frmGroupDetailDirect frmGroupDetailDirect2 = new frmGroupDetailDirect();
				frmGroupDetailDirect2.lblMainGroupName.Text = "Liabilities";
				frmGroupDetailDirect2.txtGrpName.Text = DataGridView9.CurrentRow.Cells[1].Value.ToString().Trim();
				frmGroupDetailDirect2.lblGroupId.Text = "0";
				frmGroupDetailDirect2.Text = " Update Group";
				frmGroupDetailDirect2.btnSave.Text = "&Update";
				frmGroupDetailDirect2.ShowDialog();
				frmGroupDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView9.Focus();
				DataGridView9.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView9.CurrentCell = DataGridView9[columnIndex, rowIndex];
			}
			if (DataGridView9.CurrentCell.ColumnIndex > 5 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[10].Value, (object)"G", false))
			{
				frmGroupDetailDirect frmGroupDetailDirect3 = new frmGroupDetailDirect();
				frmGroupDetailDirect3.lblMainGroupName.Text = "Assets";
				frmGroupDetailDirect3.txtGrpName.Text = DataGridView9.CurrentRow.Cells[7].Value.ToString().Trim();
				frmGroupDetailDirect3.lblGroupId.Text = "0";
				frmGroupDetailDirect3.Text = " Update Group";
				frmGroupDetailDirect3.btnSave.Text = "&Update";
				frmGroupDetailDirect3.ShowDialog();
				frmGroupDetailDirect3 = null;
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
			if (DataGridView9.CurrentCell.ColumnIndex <= 4 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[4].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[11].Value.ToString().Trim();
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
			if (DataGridView9.CurrentCell.ColumnIndex > 5 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[10].Value, (object)"A", false))
			{
				frmAccountDetailDirect frmAccountDetailDirect3 = new frmAccountDetailDirect();
				frmAccountDetailDirect3.lblAccountCode.Text = DataGridView9.CurrentRow.Cells[12].Value.ToString().Trim();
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
			if (DataGridView9.CurrentCell.ColumnIndex <= 4 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[4].Value, (object)"G", false))
			{
				frmGroupDetailDirect frmGroupDetailDirect2 = new frmGroupDetailDirect();
				frmGroupDetailDirect2.lblMainGroupName.Text = "Liabilities";
				frmGroupDetailDirect2.txtGrpName.Text = DataGridView9.CurrentRow.Cells[1].Value.ToString().Trim();
				frmGroupDetailDirect2.lblGroupId.Text = "0";
				frmGroupDetailDirect2.Text = " Update Group";
				frmGroupDetailDirect2.btnSave.Text = "&Update";
				frmGroupDetailDirect2.ShowDialog();
				frmGroupDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				Showreport();
				DataGridView9.Focus();
				DataGridView9.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView9.CurrentCell = DataGridView9[columnIndex, rowIndex];
			}
			if (DataGridView9.CurrentCell.ColumnIndex > 5 && Operators.ConditionalCompareObjectEqual(DataGridView9.CurrentRow.Cells[10].Value, (object)"G", false))
			{
				frmGroupDetailDirect frmGroupDetailDirect3 = new frmGroupDetailDirect();
				frmGroupDetailDirect3.lblMainGroupName.Text = "Assets";
				frmGroupDetailDirect3.txtGrpName.Text = DataGridView9.CurrentRow.Cells[7].Value.ToString().Trim();
				frmGroupDetailDirect3.lblGroupId.Text = "0";
				frmGroupDetailDirect3.Text = " Update Group";
				frmGroupDetailDirect3.btnSave.Text = "&Update";
				frmGroupDetailDirect3.ShowDialog();
				frmGroupDetailDirect3 = null;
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
		grpPrint.Visible = false;
		grpShowReport.Visible = true;
	}

	private void btnExport_Click(object sender, EventArgs e)
	{
		//IL_1542: Unknown result type (might be due to invalid IL or missing references)
		//IL_1565: Unknown result type (might be due to invalid IL or missing references)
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
				NewLateBinding.LateSetComplex(worksheet2.Cells[2, 1], (Type)null, "Value", new object[1] { "Registration No. : " + DataGridView6.Rows[0].Cells[2].Value.ToString().Trim() }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[3, 1], (Type)null, "Value", new object[1] { txtTitle.Text.Trim() + " " + mtxtDate.Text }, (string[])null, (Type[])null, false, true);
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
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, num5 + 1], (Type)null, "Value", new object[1] { DataGridView9.Columns[num5].HeaderText }, (string[])null, (Type[])null, false, true);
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
						NewLateBinding.LateSetComplex(worksheet2.Cells[num9 + 5, num12 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num9].Cells[num12].Value) }, (string[])null, (Type[])null, false, true);
						if (num12 == 4 && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(worksheet2.Cells[num9 + 5, num12 + 1], (Type)null, "value", new object[0], (string[])null, (Type[])null, (bool[])null), (object)"G", false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num9 + 5, 2], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
						}
						if (num12 == 10 && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(worksheet2.Cells[num9 + 5, num12 + 1], (Type)null, "value", new object[0], (string[])null, (Type[])null, (bool[])null), (object)"G", false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num9 + 5, 8], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
						}
						num12 = (short)unchecked(num12 + 1);
					}
					num9 = (short)unchecked(num9 + 1);
				}
				if (chkHeaderDate.Checked)
				{
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 1], (Type)null, "value", new object[1] { txtStartYear.Text + " Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 4], (Type)null, "value", new object[1] { txtEndYear.Text + " Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 7], (Type)null, "value", new object[1] { txtStartYear.Text + " Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 10], (Type)null, "value", new object[1] { txtEndYear.Text + " Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
				}
				else
				{
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 1], (Type)null, "value", new object[1] { "Previous Year  Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 4], (Type)null, "value", new object[1] { "Current Year  Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 7], (Type)null, "value", new object[1] { "Previous Year  Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[4, 10], (Type)null, "value", new object[1] { "Current Year  Amount(Rs.) " }, (string[])null, (Type[])null, false, true);
				}
				if (chkPrintFooter.Checked)
				{
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 6, 1], (Type)null, "value", new object[1] { DataGridView6.Rows[0].Cells[53].Value.ToString() }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 7, 1], (Type)null, "value", new object[1] { DataGridView6.Rows[0].Cells[54].Value.ToString() }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 8, 1], (Type)null, "value", new object[1] { DataGridView6.Rows[0].Cells[55].Value.ToString() }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 9, 1], (Type)null, "value", new object[1] { DataGridView6.Rows[0].Cells[56].Value.ToString() }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 10, 1], (Type)null, "value", new object[1] { DataGridView6.Rows[0].Cells[57].Value.ToString() }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet2.Cells[DataGridView9.RowCount + 11, 1], (Type)null, "value", new object[1] { DataGridView6.Rows[0].Cells[58].Value.ToString() }, (string[])null, (Type[])null, false, true);
				}
				worksheet2.Cells.Select();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 40 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 3 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 3 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 7], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 8], (Type)null, "ColumnWidth", new object[1] { 40 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 9], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 10], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["E:F", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["K:M", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 1])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 3]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 3])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 4]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 4])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 7])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 9]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 9])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 10]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 10])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 10])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 10])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 10])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 10])).VerticalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 10])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 10])).Font.Size = 11;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 10])).WrapText = true;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).Font.Size = 11;
				worksheet2 = null;
				Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).Borders[XlBordersIndex.xlEdgeTop];
				border.LineStyle = XlLineStyle.xlContinuous;
				border.Weight = XlBorderWeight.xlThin;
				border = null;
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).Borders[XlBordersIndex.xlEdgeBottom];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).Borders[XlBordersIndex.xlEdgeLeft];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).Borders[XlBordersIndex.xlEdgeRight];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				Border border5 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 4])).Borders[XlBordersIndex.xlEdgeRight];
				border5.LineStyle = XlLineStyle.xlContinuous;
				border5.Weight = XlBorderWeight.xlThin;
				border5 = null;
				Border border6 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 10])).Borders[XlBordersIndex.xlEdgeTop];
				border6.LineStyle = XlLineStyle.xlContinuous;
				border6.Weight = XlBorderWeight.xlThin;
				border6 = null;
				Border border7 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 10])).Borders[XlBordersIndex.xlEdgeBottom];
				border7.LineStyle = XlLineStyle.xlContinuous;
				border7.Weight = XlBorderWeight.xlThin;
				border7 = null;
				Border border8 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView9.RowCount + 4, 10])).Borders[XlBordersIndex.xlEdgeTop];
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

	public DataSet PrintBOABS()
	{
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Expected O, but got Unknown
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Expected O, but got Unknown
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView2.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportBalanceSheet();
		val.SetDataSource(dataTable);
		val.SetParameterValue("RType", (object)"B");
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)txtTitle.Text);
		val.SetParameterValue("PeriodDateTo", (object)mtxtDate.Text);
		val.SetParameterValue("PrevDate", (object)txtStartYear.Text);
		val.SetParameterValue("CurrDate", (object)txtEndYear.Text);
		val.SetParameterValue("PrintDate", (object)chkHeaderDate.Checked.ToString());
		val.SetParameterValue("AuthoName", (object)DataGridView6.Rows[0].Cells[16].Value.ToString().Trim());
		val.SetParameterValue("AuthoAmt", RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[17].Value));
		val.SetParameterValue("FYEAR", (object)("Registration No. : " + DataGridView6.Rows[0].Cells[2].Value.ToString().Trim()));
		val.SetParameterValue("L1", (object)DataGridView6.Rows[0].Cells[53].Value.ToString().Trim());
		val.SetParameterValue("L2", (object)DataGridView6.Rows[0].Cells[54].Value.ToString().Trim());
		val.SetParameterValue("L3", (object)DataGridView6.Rows[0].Cells[55].Value.ToString().Trim());
		val.SetParameterValue("L4", (object)DataGridView6.Rows[0].Cells[56].Value.ToString().Trim());
		val.SetParameterValue("L5", (object)DataGridView6.Rows[0].Cells[57].Value.ToString().Trim());
		val.SetParameterValue("L6", (object)DataGridView6.Rows[0].Cells[58].Value.ToString().Trim());
		val.SetParameterValue("L1Bold", (object)DataGridView6.Rows[0].Cells[59].Value.ToString().Trim());
		val.SetParameterValue("L2Bold", (object)DataGridView6.Rows[0].Cells[60].Value.ToString().Trim());
		val.SetParameterValue("L3Bold", (object)DataGridView6.Rows[0].Cells[61].Value.ToString().Trim());
		val.SetParameterValue("L4Bold", (object)DataGridView6.Rows[0].Cells[62].Value.ToString().Trim());
		val.SetParameterValue("L5Bold", (object)DataGridView6.Rows[0].Cells[63].Value.ToString().Trim());
		val.SetParameterValue("L6Bold", (object)DataGridView6.Rows[0].Cells[64].Value.ToString().Trim());
		val.SetParameterValue("LPrint", (object)chkPrintFooter.Checked.ToString());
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
