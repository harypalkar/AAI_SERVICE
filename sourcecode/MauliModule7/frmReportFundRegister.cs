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
public class frmReportFundRegister : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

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

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("cmbMonthlyBreak")]
	private ComboBox _cmbMonthlyBreak;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbBalance")]
	private ComboBox _cmbBalance;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpShowReport")]
	private GroupBox _grpShowReport;

	[AccessedThroughProperty("grpPrint")]
	private GroupBox _grpPrint;

	[AccessedThroughProperty("grpSearch")]
	private GroupBox _grpSearch;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("btnPrintRegister")]
	private Button _btnPrintRegister;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("txtAccCodeFrom")]
	private TextBox _txtAccCodeFrom;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("lblAccIdFrom")]
	private Label _lblAccIdFrom;

	[AccessedThroughProperty("lblAccCodeFrom")]
	private Label _lblAccCodeFrom;

	[AccessedThroughProperty("lblAccIdTo")]
	private Label _lblAccIdTo;

	[AccessedThroughProperty("lblAccCodeTo")]
	private Label _lblAccCodeTo;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtTitle")]
	private TextBox _txtTitle;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("lblTranAdd")]
	private Label _lblTranAdd;

	[AccessedThroughProperty("cmbBalanceShow")]
	private ComboBox _cmbBalanceShow;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbBillingSummary")]
	private ComboBox _cmbBillingSummary;

	private int cmpColumnNo;

	private int rcount;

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
			KeyEventHandler value2 = cmbNarration_KeyDown;
			if (_cmbNarration != null)
			{
				_cmbNarration.KeyDown -= value2;
			}
			_cmbNarration = value;
			if (_cmbNarration != null)
			{
				_cmbNarration.KeyDown += value2;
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
			KeyEventHandler value2 = cmbMonthlyBreak_KeyDown;
			if (_cmbMonthlyBreak != null)
			{
				_cmbMonthlyBreak.KeyDown -= value2;
			}
			_cmbMonthlyBreak = value;
			if (_cmbMonthlyBreak != null)
			{
				_cmbMonthlyBreak.KeyDown += value2;
			}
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
			KeyEventHandler value2 = cmbBalance_KeyDown;
			if (_cmbBalance != null)
			{
				_cmbBalance.KeyDown -= value2;
			}
			_cmbBalance = value;
			if (_cmbBalance != null)
			{
				_cmbBalance.KeyDown += value2;
			}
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

	internal virtual GroupBox grpSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearch = value;
		}
	}

	internal virtual ComboBox cmbSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbSearch_SelectedIndexChanged;
			KeyEventHandler value3 = cmbSearch_KeyDown;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged -= value2;
				_cmbSearch.KeyDown -= value3;
			}
			_cmbSearch = value;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged += value2;
				_cmbSearch.KeyDown += value3;
			}
		}
	}

	internal virtual TextBox txtSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSearch_TextChanged;
			KeyEventHandler value3 = txtSearch_KeyDown;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged -= value2;
				_txtSearch.KeyDown -= value3;
			}
			_txtSearch = value;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged += value2;
				_txtSearch.KeyDown += value3;
			}
		}
	}

	internal virtual Button btnPrintRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintRegister_Click;
			if (_btnPrintRegister != null)
			{
				_btnPrintRegister.Click -= value2;
			}
			_btnPrintRegister = value;
			if (_btnPrintRegister != null)
			{
				_btnPrintRegister.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual TextBox txtAccCodeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccCodeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccCodeFrom_KeyDown;
			EventHandler value3 = txtAccCodeFrom_Validated;
			if (_txtAccCodeFrom != null)
			{
				_txtAccCodeFrom.KeyDown -= value2;
				_txtAccCodeFrom.Validated -= value3;
			}
			_txtAccCodeFrom = value;
			if (_txtAccCodeFrom != null)
			{
				_txtAccCodeFrom.KeyDown += value2;
				_txtAccCodeFrom.Validated += value3;
			}
		}
	}

	internal virtual Button btnListFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnListFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnListFrom_Click;
			if (_btnListFrom != null)
			{
				_btnListFrom.Click -= value2;
			}
			_btnListFrom = value;
			if (_btnListFrom != null)
			{
				_btnListFrom.Click += value2;
			}
		}
	}

	internal virtual Label lblAccIdFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccIdFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccIdFrom = value;
		}
	}

	internal virtual Label lblAccCodeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCodeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCodeFrom = value;
		}
	}

	internal virtual Label lblAccIdTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccIdTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccIdTo = value;
		}
	}

	internal virtual Label lblAccCodeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCodeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCodeTo = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtTitle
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

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Label lblTranAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTranAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTranAdd = value;
		}
	}

	internal virtual ComboBox cmbBalanceShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBalanceShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBalanceShow = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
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

	internal virtual ComboBox cmbBillingSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBillingSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBillingSummary = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportFundRegister()
	{
		base.KeyDown += frmReportFundRegister_KeyDown;
		base.Load += frmReportFundRegister_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportFundRegister));
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.lblTranAdd = new System.Windows.Forms.Label();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.Label9 = new System.Windows.Forms.Label();
		this.lblAccIdTo = new System.Windows.Forms.Label();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.lblAccCodeTo = new System.Windows.Forms.Label();
		this.lblAccIdFrom = new System.Windows.Forms.Label();
		this.lblAccCodeFrom = new System.Windows.Forms.Label();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.cmbMonthlyBreak = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbBalance = new System.Windows.Forms.ComboBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtAccCodeFrom = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbBillingSummary = new System.Windows.Forms.ComboBox();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.cmbBalanceShow = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.grpSearch = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpShowReport.SuspendLayout();
		this.grpPrint.SuspendLayout();
		this.grpSearch.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView5;
		System.Drawing.Point location = new System.Drawing.Point(87, 44);
		dataGridView.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView5;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView5.TabIndex = 20;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(7, 17);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label1.TabIndex = 26;
		this.Label1.Text = "Narration";
		this.Label1.Visible = false;
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbNarration;
		location = new System.Drawing.Point(99, 12);
		comboBox.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox2.Size = size;
		this.cmbNarration.TabIndex = 15;
		this.cmbNarration.Text = "No";
		this.cmbNarration.Visible = false;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(43, 201);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(100, 39);
		button2.Size = size;
		this.btnPrint.TabIndex = 10;
		this.btnPrint.Text = "&Show Report";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(71, 42);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 16);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 20;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView1;
		location = new System.Drawing.Point(54, 19);
		dataGridView5.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView1.TabIndex = 19;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView3;
		location = new System.Drawing.Point(68, 28);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(13, 10);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 30;
		this.DataGridView4.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView4;
		location = new System.Drawing.Point(2, 12);
		dataGridView9.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView4;
		size = new System.Drawing.Size(808, 556);
		dataGridView10.Size = size;
		this.DataGridView4.TabIndex = 31;
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblTranAdd);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.Label9);
		this.grpVisible.Controls.Add(this.lblAccIdTo);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblAccCodeTo);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblAccIdFrom);
		this.grpVisible.Controls.Add(this.lblAccCodeFrom);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(680, 236);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(101, 64);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 32;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "As On";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView8;
		location = new System.Drawing.Point(9, 11);
		dataGridView11.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView8.TabIndex = 84;
		this.lblTranAdd.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblTranAdd;
		location = new System.Drawing.Point(65, 7);
		label3.Location = location;
		this.lblTranAdd.Name = "lblTranAdd";
		System.Windows.Forms.Label label4 = this.lblTranAdd;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.lblTranAdd.TabIndex = 45;
		this.lblTranAdd.Text = "Pymt";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(75, 10);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 46;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(34, 41);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.Label9.TabIndex = 36;
		this.Label9.Text = "Label9";
		this.lblAccIdTo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblAccIdTo;
		location = new System.Drawing.Point(48, 22);
		label7.Location = location;
		this.lblAccIdTo.Name = "lblAccIdTo";
		System.Windows.Forms.Label label8 = this.lblAccIdTo;
		size = new System.Drawing.Size(16, 13);
		label8.Size = size;
		this.lblAccIdTo.TabIndex = 12;
		this.lblAccIdTo.Text = "Id";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView6;
		location = new System.Drawing.Point(6, 41);
		dataGridView15.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView6.TabIndex = 35;
		this.lblAccCodeTo.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblAccCodeTo;
		location = new System.Drawing.Point(9, 19);
		label9.Location = location;
		this.lblAccCodeTo.Name = "lblAccCodeTo";
		System.Windows.Forms.Label label10 = this.lblAccCodeTo;
		size = new System.Drawing.Size(55, 13);
		label10.Size = size;
		this.lblAccCodeTo.TabIndex = 11;
		this.lblAccCodeTo.Text = "CodeFrom";
		this.lblAccIdFrom.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblAccIdFrom;
		location = new System.Drawing.Point(22, 38);
		label11.Location = location;
		this.lblAccIdFrom.Name = "lblAccIdFrom";
		System.Windows.Forms.Label label12 = this.lblAccIdFrom;
		size = new System.Drawing.Size(16, 13);
		label12.Size = size;
		this.lblAccIdFrom.TabIndex = 10;
		this.lblAccIdFrom.Text = "Id";
		this.lblAccCodeFrom.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblAccCodeFrom;
		location = new System.Drawing.Point(34, 13);
		label13.Location = location;
		this.lblAccCodeFrom.Name = "lblAccCodeFrom";
		System.Windows.Forms.Label label14 = this.lblAccCodeFrom;
		size = new System.Drawing.Size(55, 13);
		label14.Size = size;
		this.lblAccCodeFrom.TabIndex = 9;
		this.lblAccCodeFrom.Text = "CodeFrom";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblDateTo;
		location = new System.Drawing.Point(13, 110);
		label15.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label16 = this.lblDateTo;
		size = new System.Drawing.Size(20, 13);
		label16.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "To";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblDateFrom;
		location = new System.Drawing.Point(13, 89);
		label17.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label18 = this.lblDateFrom;
		size = new System.Drawing.Size(30, 13);
		label18.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "From";
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateTo;
		location = new System.Drawing.Point(86, 105);
		maskedTextBox.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateTo.TabIndex = 7;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.cmbMonthlyBreak.FormattingEnabled = true;
		this.cmbMonthlyBreak.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbMonthlyBreak;
		location = new System.Drawing.Point(99, 55);
		comboBox3.Location = location;
		this.cmbMonthlyBreak.Name = "cmbMonthlyBreak";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbMonthlyBreak;
		size = new System.Drawing.Size(56, 21);
		comboBox4.Size = size;
		this.cmbMonthlyBreak.TabIndex = 16;
		this.cmbMonthlyBreak.Text = "No";
		this.cmbMonthlyBreak.Visible = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(7, 58);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(75, 13);
		label20.Size = size;
		this.Label2.TabIndex = 34;
		this.Label2.Text = "Monthly Break";
		this.Label2.Visible = false;
		System.Windows.Forms.Label label21 = this.Label5;
		location = new System.Drawing.Point(7, 74);
		label21.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label22 = this.Label5;
		size = new System.Drawing.Size(94, 28);
		label22.Size = size;
		this.Label5.TabIndex = 41;
		this.Label5.Text = "Balance after   Each Transaction";
		this.Label5.Visible = false;
		this.cmbBalance.FormattingEnabled = true;
		this.cmbBalance.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbBalance;
		location = new System.Drawing.Point(99, 76);
		comboBox5.Location = location;
		this.cmbBalance.Name = "cmbBalance";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbBalance;
		size = new System.Drawing.Size(56, 21);
		comboBox6.Size = size;
		this.cmbBalance.TabIndex = 17;
		this.cmbBalance.Text = "No";
		this.cmbBalance.Visible = false;
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateFrom;
		location = new System.Drawing.Point(86, 84);
		maskedTextBox3.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateFrom.TabIndex = 6;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.GroupBox1.Controls.Add(this.txtAccCodeFrom);
		this.GroupBox1.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(2, 4);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(170, 75);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Account Ledger";
		this.txtAccCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtAccCodeFrom;
		location = new System.Drawing.Point(48, 19);
		textBox.Location = location;
		this.txtAccCodeFrom.Name = "txtAccCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtAccCodeFrom;
		size = new System.Drawing.Size(90, 22);
		textBox2.Size = size;
		this.txtAccCodeFrom.TabIndex = 2;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListFrom;
		location = new System.Drawing.Point(137, 18);
		button3.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button4 = this.btnListFrom;
		size = new System.Drawing.Size(21, 24);
		button4.Size = size;
		this.btnListFrom.TabIndex = 3;
		this.btnListFrom.Text = "&V";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.grpShowReport.Controls.Add(this.Label3);
		this.grpShowReport.Controls.Add(this.cmbBillingSummary);
		this.grpShowReport.Controls.Add(this.GroupBox1);
		this.grpShowReport.Controls.Add(this.mtxtDateTo);
		this.grpShowReport.Controls.Add(this.btnPrint);
		this.grpShowReport.Controls.Add(this.mtxtDateFrom);
		this.grpShowReport.Controls.Add(this.lblDateFrom);
		this.grpShowReport.Controls.Add(this.lblDateTo);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShowReport;
		location = new System.Drawing.Point(816, -1);
		groupBox5.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShowReport;
		size = new System.Drawing.Size(174, 263);
		groupBox6.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label3;
		location = new System.Drawing.Point(18, 149);
		label23.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label24 = this.Label3;
		size = new System.Drawing.Size(63, 13);
		label24.Size = size;
		this.Label3.TabIndex = 45;
		this.Label3.Text = "Transaction";
		this.cmbBillingSummary.FormattingEnabled = true;
		this.cmbBillingSummary.Items.AddRange(new object[2] { "Summary", "Detail" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbBillingSummary;
		location = new System.Drawing.Point(91, 146);
		comboBox7.Location = location;
		this.cmbBillingSummary.Name = "cmbBillingSummary";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbBillingSummary;
		size = new System.Drawing.Size(72, 21);
		comboBox8.Size = size;
		this.cmbBillingSummary.TabIndex = 44;
		this.cmbBillingSummary.Text = "Summary";
		this.grpPrint.Controls.Add(this.cmbBalanceShow);
		this.grpPrint.Controls.Add(this.Label11);
		this.grpPrint.Controls.Add(this.Label8);
		this.grpPrint.Controls.Add(this.txtTitle);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.cmbNarration);
		this.grpPrint.Controls.Add(this.Label1);
		this.grpPrint.Controls.Add(this.cmbMonthlyBreak);
		this.grpPrint.Controls.Add(this.Label2);
		this.grpPrint.Controls.Add(this.cmbBalance);
		this.grpPrint.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(818, 338);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(161, 214);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 14;
		this.grpPrint.TabStop = false;
		this.cmbBalanceShow.FormattingEnabled = true;
		this.cmbBalanceShow.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbBalanceShow;
		location = new System.Drawing.Point(99, 34);
		comboBox9.Location = location;
		this.cmbBalanceShow.Name = "cmbBalanceShow";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbBalanceShow;
		size = new System.Drawing.Size(56, 21);
		comboBox10.Size = size;
		this.cmbBalanceShow.TabIndex = 52;
		this.cmbBalanceShow.Text = "Yes";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label11;
		location = new System.Drawing.Point(5, 38);
		label25.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label26 = this.Label11;
		size = new System.Drawing.Size(76, 13);
		label26.Size = size;
		this.Label11.TabIndex = 51;
		this.Label11.Text = "Show Balance";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label8;
		location = new System.Drawing.Point(55, 104);
		label27.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label28 = this.Label8;
		size = new System.Drawing.Size(27, 13);
		label28.Size = size;
		this.Label8.TabIndex = 44;
		this.Label8.Text = "Title";
		System.Windows.Forms.TextBox textBox3 = this.txtTitle;
		location = new System.Drawing.Point(4, 120);
		textBox3.Location = location;
		this.txtTitle.Name = "txtTitle";
		System.Windows.Forms.TextBox textBox4 = this.txtTitle;
		size = new System.Drawing.Size(153, 20);
		textBox4.Size = size;
		this.txtTitle.TabIndex = 43;
		this.txtTitle.Text = "Fund Details From";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(32, 173);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnCancel.TabIndex = 19;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnPrintRegister;
		location = new System.Drawing.Point(32, 141);
		button7.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button8 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnPrintRegister.TabIndex = 18;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.grpSearch.Controls.Add(this.cmbSearch);
		this.grpSearch.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSearch;
		location = new System.Drawing.Point(818, 265);
		groupBox9.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearch;
		size = new System.Drawing.Size(170, 72);
		groupBox10.Size = size;
		this.grpSearch.TabIndex = 11;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[10] { "Code", "Particular", "Cheque No.", "Debit Amount", "Credit Amount", "Narration1", "Narration2", "Narration3", "Main Code", "Ledger Name" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbSearch;
		location = new System.Drawing.Point(10, 19);
		comboBox11.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbSearch;
		size = new System.Drawing.Size(153, 21);
		comboBox12.Size = size;
		this.cmbSearch.TabIndex = 12;
		System.Windows.Forms.TextBox textBox5 = this.txtSearch;
		location = new System.Drawing.Point(10, 47);
		textBox5.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox6 = this.txtSearch;
		size = new System.Drawing.Size(153, 20);
		textBox6.Size = size;
		this.txtSearch.TabIndex = 13;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(483, 270);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.grpSearch);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.grpVisible);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportFundRegister";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Account Ledger";
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		this.grpSearch.ResumeLayout(false);
		this.grpSearch.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmReportFundRegister_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportFundRegister_Load(object sender, EventArgs e)
	{
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		lblAccIdFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[0].Cells[0].Value);
		txtAccCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[0].Cells[7].Value);
		lblAccCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[0].Cells[7].Value);
		cmbNarration.Text = "No";
		grpVisible.Visible = false;
		grpSearch.Visible = false;
		grpPrint.Visible = false;
		grpShowReport.Visible = true;
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		txtSearch.Text = "";
		GetFillGrid();
		grpPrint.Visible = true;
		grpSearch.Visible = true;
		grpShowReport.Enabled = false;
		DataGridView4.Focus();
	}

	public DataSet GetFillGrid()
	{
		DataGridView1.DataSource = null;
		DataGridView1.ColumnCount = 0;
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocBillSetting WHERE (SocBillSetting.SocAccountMainId= " + Conversions.ToString(Conversion.Val(lblAccIdFrom.Text.ToString())) + ")", oleDbConnection);
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		string text = "Tran_Amt" + DataGridView1.Rows[0].Cells[2].Value.ToString();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE ((SocAccount.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblAccIdFrom.Text.ToString())) + ") order by SocAccount.AccCode asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccountMain.SocSubGroupId, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocAccountMain INNER JOIN (SocAccount INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranDate)<#" + Constant.dateRangeFrom + "#) AND ((SocTran.SocTranType)<>'OpBR')) GROUP BY SocAccountMain.SocSubGroupId, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName HAVING (((SocAccountMain.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblAccIdFrom.Text.ToString())) + "))", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView3.DataSource = dataTable3;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter();
		oleDbDataAdapter4 = ((Operators.CompareString(cmbBillingSummary.Text, "Summary", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMemberLedger." + text.ToString() + ", * FROM SocMemberLedger INNER JOIN SocMember ON SocMemberLedger.ledgerIndex = SocMember.SocAccountMainId WHERE(((SocMemberLedger." + text.ToString() + ") <> 0) And ((SocMemberLedger.Tran_Date) >= #" + Constant.dateRangeFrom + "# And (SocMemberLedger.Tran_Date) <= #" + Constant.dateRangeto + "#)) ORDER BY SocMemberLedger.ledgerIndex, SocMemberLedger.DateIndex", oleDbConnection) : new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, Sum(SocMemberLedger." + text.ToString() + ") AS SumOf" + text.ToString() + " FROM SocMemberLedger INNER JOIN SocMember ON SocMemberLedger.ledgerIndex = SocMember.SocAccountMainId WHERE (((SocMemberLedger.Tran_Date)>=#" + Constant.dateRangeFrom + "# And (SocMemberLedger.Tran_Date)<=#" + Constant.dateRangeto + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMemberLedger.ledgerIndex HAVING (((Sum(SocMemberLedger." + text.ToString() + "))<>0)) ORDER BY SocMemberLedger.ledgerIndex", oleDbConnection));
		DataTable dataTable4 = new DataTable("SocMemberLedger");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView5.DataSource = dataTable4;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 21;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		DataGridView4.Rows.Add();
		checked
		{
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Trim() + "-" + DataGridView2.Rows[0].Cells[3].Value.ToString().Trim();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = DataGridView2.Rows[0].Cells[3].Value.ToString().Trim();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[13].Value = "N";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Trim() + "-" + DataGridView2.Rows[0].Cells[3].Value.ToString().Trim();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = "Opening Balance";
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[13].Value = "O";
			num = Math.Round(Conversion.Val(DataGridView2.Rows[0].Cells[6].Value.ToString().Trim()), 2);
			if (DataGridView3.RowCount > 0)
			{
				num += Math.Round(Conversion.Val(DataGridView3.Rows[0].Cells[4].Value.ToString().Trim()), 2);
			}
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[7].Value = num;
			DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
			DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
			DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
			int num4 = DataGridView5.RowCount - 1;
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				DataGridView4.Rows.Add();
				if (Operators.CompareString(cmbBillingSummary.Text, "Summary", false) != 0)
				{
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Trim() + "-" + DataGridView2.Rows[0].Cells[3].Value.ToString().Trim();
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = DataGridView5.Rows[num5].Cells[16].Value.ToString().Trim().Substring(0, 10);
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = DataGridView5.Rows[num5].Cells[17].Value.ToString().Trim() + "-" + DataGridView5.Rows[num5].Cells[18].Value.ToString().Trim();
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[3].Value = DataGridView5.Rows[num5].Cells[1].Value.ToString().Trim();
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = DataGridView5.Rows[num5].Cells[2].Value.ToString().Trim();
				}
				else
				{
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Trim() + "-" + DataGridView2.Rows[0].Cells[3].Value.ToString().Trim();
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = mtxtDateFrom.Text + "-" + mtxtDateTo.Text;
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = "Summary";
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[3].Value = DataGridView5.Rows[num5].Cells[1].Value.ToString().Trim();
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = DataGridView5.Rows[num5].Cells[2].Value.ToString().Trim();
				}
				if (Conversion.Val(DataGridView5.Rows[num5].Cells[10].Value.ToString().Trim()) > 0.0)
				{
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = "0";
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[6].Value = DataGridView5.Rows[num5].Cells[10].Value.ToString().Trim();
					num3 += Math.Round(Conversion.Val(DataGridView5.Rows[num5].Cells[10].Value.ToString().Trim()), 2);
				}
				else
				{
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = 0.0 - Conversions.ToDouble(DataGridView5.Rows[num5].Cells[10].Value.ToString().Trim());
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[6].Value = "0";
					num2 += Math.Round(Conversion.Val(DataGridView5.Rows[num5].Cells[10].Value.ToString().Trim()), 2);
				}
				num -= Math.Round(Conversion.Val(DataGridView5.Rows[num5].Cells[10].Value.ToString().Trim()), 2);
				DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[7].Value = num;
				num5++;
			}
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Trim() + "-" + DataGridView2.Rows[0].Cells[3].Value.ToString().Trim();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = "Closing Balance";
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[13].Value = "C";
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = 0.0 - num2;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[6].Value = num3;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[7].Value = num;
			DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
			DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
			DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
			DataSet result = default(DataSet);
			return result;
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
		if (e.KeyCode != Keys.Return)
		{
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

	private void txtSearch_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbNarration.Focus();
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
	}

	private void cmbSearch_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSearch.Focus();
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grpPrint.Visible = false;
		grpSearch.Visible = false;
		grpShowReport.Enabled = true;
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		MyProject.Forms.frmAccount.lblAccountType.Text = "Billing";
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblAccCodeFrom.Text, "CodeFrom", false) != 0)
		{
			Constant.SearchStr = lblAccCodeFrom.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			lblAccIdFrom.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblAccCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			txtAccCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			Constant.SearchStr = txtAccCodeFrom.Text.Trim();
		}
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtAccCodeFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
		}
	}

	private void txtAccCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		DataGridView4.Columns[0].Name = "C1";
		DataGridView4.Columns[1].Name = "C2";
		DataGridView4.Columns[2].Name = "C3";
		DataGridView4.Columns[3].Name = "C4";
		DataGridView4.Columns[4].Name = "C5";
		DataGridView4.Columns[5].Name = "C6";
		DataGridView4.Columns[6].Name = "C7";
		DataGridView4.Columns[7].Name = "C8";
		DataGridView4.Columns[8].Name = "C9";
		DataGridView4.Columns[9].Name = "C10";
		DataGridView4.Columns[10].Name = "C11";
		DataGridView4.Columns[11].Name = "C12";
		DataGridView4.Columns[12].Name = "C13";
		DataGridView4.Columns[13].Name = "C14";
		DataGridView4.Columns[14].Name = "C15";
		DataGridView4.Columns[15].Name = "C16";
		DataGridView4.Columns[16].Name = "C17";
		DataGridView4.Columns[17].Name = "C18";
		DataGridView4.Columns[18].Name = "C19";
		DataGridView4.Columns[19].Name = "C20";
		DataGridView4.Columns[20].Name = "C21";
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
		string text = txtTitle.Text.Trim() + " ";
		foreach (DataGridViewRow item in (IEnumerable)DataGridView4.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportFundRegister();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
		val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PNarration", (object)cmbNarration.Text);
		val.SetParameterValue("PMonthlyBreak", (object)cmbBalanceShow.Text);
		val.SetParameterValue("Pbreak", (object)cmbBillingSummary.Text);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	private void txtAccCodeFrom_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num3].Cells[7].Value.ToString().Trim(), txtAccCodeFrom.Text.Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				lblAccIdFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[index].Cells[7].Value.ToString().Trim();
				txtAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[index].Cells[7].Value.ToString().Trim();
				Constant.SearchStr = txtAccCodeFrom.Text.Trim();
				return;
			}
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			MyProject.Forms.frmAccount.lblAccountType.Text = "Billing";
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "Q";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			Constant.SearchStr = txtAccCodeFrom.Text.Trim();
			MyProject.Forms.frmAccount.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
			{
				lblAccIdFrom.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
				lblAccCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				txtAccCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				Constant.SearchStr = txtAccCodeFrom.Text.Trim();
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbBillingSummary_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
		}
	}

	private void cmbJVDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void cmbNarration_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbMonthlyBreak.Focus();
		}
	}

	private void cmbMonthlyBreak_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbBalance.Focus();
		}
	}

	private void cmbBalance_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtTitle.Focus();
		}
	}

	private void txtTitle_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrintRegister.Focus();
		}
	}
}
