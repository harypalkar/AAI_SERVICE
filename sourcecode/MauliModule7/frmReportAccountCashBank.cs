using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportAccountCashBank : Form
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

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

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

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtTitle")]
	private TextBox _txtTitle;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("lblTranAdd")]
	private Label _lblTranAdd;

	[AccessedThroughProperty("cmbNarrationType")]
	private ComboBox _cmbNarrationType;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtAccCodeFrom")]
	private TextBox _txtAccCodeFrom;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("lblAccCodeFrom")]
	private Label _lblAccCodeFrom;

	[AccessedThroughProperty("lblAccIdFrom")]
	private Label _lblAccIdFrom;

	[AccessedThroughProperty("lblFileName")]
	private Label _lblFileName;

	[AccessedThroughProperty("lblBOA")]
	private Label _lblBOA;

	[AccessedThroughProperty("chkShowPANTAN")]
	private CheckBox _chkShowPANTAN;

	private int cmpColumnNo;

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
			DataGridViewCellEventHandler value2 = DataGridView5_CellDoubleClick;
			KeyEventHandler value3 = DataGridView5_KeyDown;
			if (_DataGridView5 != null)
			{
				_DataGridView5.CellDoubleClick -= value2;
				_DataGridView5.KeyDown -= value3;
			}
			_DataGridView5 = value;
			if (_DataGridView5 != null)
			{
				_DataGridView5.CellDoubleClick += value2;
				_DataGridView5.KeyDown += value3;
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
			KeyEventHandler value2 = cmbNarration_KeyDown;
			EventHandler value3 = cmbNarration_SelectedIndexChanged;
			if (_cmbNarration != null)
			{
				_cmbNarration.KeyDown -= value2;
				_cmbNarration.SelectedIndexChanged -= value3;
			}
			_cmbNarration = value;
			if (_cmbNarration != null)
			{
				_cmbNarration.KeyDown += value2;
				_cmbNarration.SelectedIndexChanged += value3;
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
			KeyEventHandler value2 = rb4_KeyDown;
			EventHandler value3 = rb4_Click;
			if (_rb4 != null)
			{
				_rb4.KeyDown -= value2;
				_rb4.Click -= value3;
			}
			_rb4 = value;
			if (_rb4 != null)
			{
				_rb4.KeyDown += value2;
				_rb4.Click += value3;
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
			KeyEventHandler value2 = rb3_KeyDown;
			EventHandler value3 = rb3_Click;
			if (_rb3 != null)
			{
				_rb3.KeyDown -= value2;
				_rb3.Click -= value3;
			}
			_rb3 = value;
			if (_rb3 != null)
			{
				_rb3.KeyDown += value2;
				_rb3.Click += value3;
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

	internal virtual ComboBox cmbNarrationType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNarrationType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbNarrationType = value;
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
			EventHandler value2 = txtAccCodeFrom_Validated;
			KeyEventHandler value3 = txtAccCodeFrom_KeyDown;
			if (_txtAccCodeFrom != null)
			{
				_txtAccCodeFrom.Validated -= value2;
				_txtAccCodeFrom.KeyDown -= value3;
			}
			_txtAccCodeFrom = value;
			if (_txtAccCodeFrom != null)
			{
				_txtAccCodeFrom.Validated += value2;
				_txtAccCodeFrom.KeyDown += value3;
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

	internal virtual CheckBox chkShowPANTAN
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPANTAN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowPANTAN = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportAccountCashBank()
	{
		base.KeyDown += frmReportAccountCashBank_KeyDown;
		base.Load += frmReportAccountCashBank_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportAccountCashBank));
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.lblFileName = new System.Windows.Forms.Label();
		this.lblBOA = new System.Windows.Forms.Label();
		this.lblAccCodeFrom = new System.Windows.Forms.Label();
		this.lblAccIdFrom = new System.Windows.Forms.Label();
		this.lblTranAdd = new System.Windows.Forms.Label();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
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
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.cmbNarrationType = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.grpSearch = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.chkShowPANTAN = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpShowReport.SuspendLayout();
		this.grpPrint.SuspendLayout();
		this.grpSearch.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView5;
		System.Drawing.Point location = new System.Drawing.Point(0, -1);
		dataGridView.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView5;
		System.Drawing.Size size = new System.Drawing.Size(810, 570);
		dataGridView2.Size = size;
		this.DataGridView5.TabIndex = 17;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(7, 18);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label1.TabIndex = 26;
		this.Label1.Text = "Narration";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbNarration;
		location = new System.Drawing.Point(98, 12);
		comboBox.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox2.Size = size;
		this.cmbNarration.TabIndex = 12;
		this.cmbNarration.Text = "No";
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(34, 169);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(100, 39);
		button2.Size = size;
		this.btnPrint.TabIndex = 7;
		this.btnPrint.Text = "&Show Report";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(38, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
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
		location = new System.Drawing.Point(22, 19);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(10, 13);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 30;
		this.DataGridView4.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView4;
		location = new System.Drawing.Point(6, 19);
		dataGridView9.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView4;
		size = new System.Drawing.Size(10, 15);
		dataGridView10.Size = size;
		this.DataGridView4.TabIndex = 31;
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.lblAccCodeFrom);
		this.grpVisible.Controls.Add(this.lblAccIdFrom);
		this.grpVisible.Controls.Add(this.lblTranAdd);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView4);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(72, 235);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(84, 35);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 32;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "As On";
		this.lblFileName.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblFileName;
		location = new System.Drawing.Point(17, 18);
		label3.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label4 = this.lblFileName;
		size = new System.Drawing.Size(51, 13);
		label4.Size = size;
		this.lblFileName.TabIndex = 53;
		this.lblFileName.Text = "FileName";
		this.lblBOA.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblBOA;
		location = new System.Drawing.Point(17, 3);
		label5.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label6 = this.lblBOA;
		size = new System.Drawing.Size(28, 13);
		label6.Size = size;
		this.lblBOA.TabIndex = 52;
		this.lblBOA.Text = "Print";
		this.lblAccCodeFrom.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblAccCodeFrom;
		location = new System.Drawing.Point(6, 16);
		label7.Location = location;
		this.lblAccCodeFrom.Name = "lblAccCodeFrom";
		System.Windows.Forms.Label label8 = this.lblAccCodeFrom;
		size = new System.Drawing.Size(55, 13);
		label8.Size = size;
		this.lblAccCodeFrom.TabIndex = 51;
		this.lblAccCodeFrom.Text = "CodeFrom";
		this.lblAccIdFrom.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblAccIdFrom;
		location = new System.Drawing.Point(34, 10);
		label9.Location = location;
		this.lblAccIdFrom.Name = "lblAccIdFrom";
		System.Windows.Forms.Label label10 = this.lblAccIdFrom;
		size = new System.Drawing.Size(16, 13);
		label10.Size = size;
		this.lblAccIdFrom.TabIndex = 44;
		this.lblAccIdFrom.Text = "Id";
		this.lblTranAdd.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblTranAdd;
		location = new System.Drawing.Point(24, 18);
		label11.Location = location;
		this.lblTranAdd.Name = "lblTranAdd";
		System.Windows.Forms.Label label12 = this.lblTranAdd;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.lblTranAdd.TabIndex = 43;
		this.lblTranAdd.Text = "Pymt";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(20, 19);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 35;
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblDateTo;
		location = new System.Drawing.Point(15, 133);
		label13.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label14 = this.lblDateTo;
		size = new System.Drawing.Size(20, 13);
		label14.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "To";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblDateFrom;
		location = new System.Drawing.Point(15, 105);
		label15.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label16 = this.lblDateFrom;
		size = new System.Drawing.Size(30, 13);
		label16.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "From";
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateTo;
		location = new System.Drawing.Point(86, 128);
		maskedTextBox.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateTo.TabIndex = 6;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.cmbMonthlyBreak.FormattingEnabled = true;
		this.cmbMonthlyBreak.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbMonthlyBreak;
		location = new System.Drawing.Point(99, 81);
		comboBox3.Location = location;
		this.cmbMonthlyBreak.Name = "cmbMonthlyBreak";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbMonthlyBreak;
		size = new System.Drawing.Size(56, 21);
		comboBox4.Size = size;
		this.cmbMonthlyBreak.TabIndex = 13;
		this.cmbMonthlyBreak.Text = "No";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(7, 83);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(75, 13);
		label18.Size = size;
		this.Label2.TabIndex = 34;
		this.Label2.Text = "Monthly Break";
		System.Windows.Forms.Label label19 = this.Label5;
		location = new System.Drawing.Point(7, 102);
		label19.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label20 = this.Label5;
		size = new System.Drawing.Size(94, 28);
		label20.Size = size;
		this.Label5.TabIndex = 41;
		this.Label5.Text = "Balance after   Each Transaction";
		this.cmbBalance.FormattingEnabled = true;
		this.cmbBalance.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbBalance;
		location = new System.Drawing.Point(99, 106);
		comboBox5.Location = location;
		this.cmbBalance.Name = "cmbBalance";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbBalance;
		size = new System.Drawing.Size(56, 21);
		comboBox6.Size = size;
		this.cmbBalance.TabIndex = 14;
		this.cmbBalance.Text = "No";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateFrom;
		location = new System.Drawing.Point(86, 100);
		maskedTextBox3.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateFrom.TabIndex = 5;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.GroupBox1.Controls.Add(this.txtAccCodeFrom);
		this.GroupBox1.Controls.Add(this.btnListFrom);
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(2, 4);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(170, 88);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Cash / Bank";
		this.txtAccCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtAccCodeFrom;
		location = new System.Drawing.Point(14, 57);
		textBox.Location = location;
		this.txtAccCodeFrom.Name = "txtAccCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtAccCodeFrom;
		size = new System.Drawing.Size(90, 22);
		textBox2.Size = size;
		this.txtAccCodeFrom.TabIndex = 5;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListFrom;
		location = new System.Drawing.Point(103, 56);
		button3.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button4 = this.btnListFrom;
		size = new System.Drawing.Size(21, 24);
		button4.Size = size;
		this.btnListFrom.TabIndex = 6;
		this.btnListFrom.Text = "&V";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(13, 35);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 3;
		this.rb4.TabStop = true;
		this.rb4.Text = "Selected";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb3;
		location = new System.Drawing.Point(13, 12);
		radioButton3.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton4 = this.rb3;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rb3.TabIndex = 2;
		this.rb3.TabStop = true;
		this.rb3.Text = "All";
		this.rb3.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(174, 220);
		groupBox6.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.grpPrint.Controls.Add(this.chkShowPANTAN);
		this.grpPrint.Controls.Add(this.cmbNarrationType);
		this.grpPrint.Controls.Add(this.Label4);
		this.grpPrint.Controls.Add(this.Label3);
		this.grpPrint.Controls.Add(this.txtTitle);
		this.grpPrint.Controls.Add(this.grpVisible);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.cmbNarration);
		this.grpPrint.Controls.Add(this.Label1);
		this.grpPrint.Controls.Add(this.cmbMonthlyBreak);
		this.grpPrint.Controls.Add(this.Label2);
		this.grpPrint.Controls.Add(this.cmbBalance);
		this.grpPrint.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(818, 299);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(161, 258);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 11;
		this.grpPrint.TabStop = false;
		this.cmbNarrationType.FormattingEnabled = true;
		this.cmbNarrationType.Items.AddRange(new object[3] { "Narration First", "Person Name First", "Only Person Name" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbNarrationType;
		location = new System.Drawing.Point(58, 35);
		comboBox7.Location = location;
		this.cmbNarrationType.Name = "cmbNarrationType";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbNarrationType;
		size = new System.Drawing.Size(98, 21);
		comboBox8.Size = size;
		this.cmbNarrationType.TabIndex = 50;
		this.cmbNarrationType.Text = "Narration First";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(6, 39);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(31, 13);
		label22.Size = size;
		this.Label4.TabIndex = 49;
		this.Label4.Text = "Type";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label3;
		location = new System.Drawing.Point(55, 131);
		label23.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label24 = this.Label3;
		size = new System.Drawing.Size(27, 13);
		label24.Size = size;
		this.Label3.TabIndex = 42;
		this.Label3.Text = "Title";
		System.Windows.Forms.TextBox textBox3 = this.txtTitle;
		location = new System.Drawing.Point(4, 147);
		textBox3.Location = location;
		this.txtTitle.Name = "txtTitle";
		System.Windows.Forms.TextBox textBox4 = this.txtTitle;
		size = new System.Drawing.Size(153, 20);
		textBox4.Size = size;
		this.txtTitle.TabIndex = 11;
		this.txtTitle.Text = "Cash/Bank Book from ";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(32, 208);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnCancel.TabIndex = 16;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnPrintRegister;
		location = new System.Drawing.Point(32, 173);
		button7.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button8 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnPrintRegister.TabIndex = 15;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.grpSearch.Controls.Add(this.cmbSearch);
		this.grpSearch.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSearch;
		location = new System.Drawing.Point(818, 224);
		groupBox9.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearch;
		size = new System.Drawing.Size(170, 77);
		groupBox10.Size = size;
		this.grpSearch.TabIndex = 8;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[10] { "Code", "Particular", "Cheque No.", "Debit Amount", "Credit Amount", "Narration1", "Narration2", "Narration3", "Main Code", "Cash/Bank Name" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbSearch;
		location = new System.Drawing.Point(10, 19);
		comboBox9.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbSearch;
		size = new System.Drawing.Size(153, 21);
		comboBox10.Size = size;
		this.cmbSearch.TabIndex = 9;
		System.Windows.Forms.TextBox textBox5 = this.txtSearch;
		location = new System.Drawing.Point(10, 49);
		textBox5.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox6 = this.txtSearch;
		size = new System.Drawing.Size(153, 20);
		textBox6.Size = size;
		this.txtSearch.TabIndex = 10;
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
		this.chkShowPANTAN.AutoSize = true;
		this.chkShowPANTAN.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkShowPANTAN;
		location = new System.Drawing.Point(7, 62);
		checkBox.Location = location;
		this.chkShowPANTAN.Name = "chkShowPANTAN";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowPANTAN;
		size = new System.Drawing.Size(123, 17);
		checkBox2.Size = size;
		this.chkShowPANTAN.TabIndex = 56;
		this.chkShowPANTAN.Text = "Show PAN/TAN no.";
		this.chkShowPANTAN.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.grpSearch);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportAccountCashBank";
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

	private void frmReportAccountCashBank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportAccountCashBank_Load(object sender, EventArgs e)
	{
		GetFillCashCmb();
		rb3.Checked = true;
		cmbNarrationType.Visible = false;
		txtAccCodeFrom.Enabled = false;
		btnListFrom.Enabled = false;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		grpVisible.Visible = false;
		grpVisible.Visible = false;
		grpSearch.Visible = false;
		grpPrint.Visible = false;
		grpShowReport.Visible = true;
	}

	public DataSet GetFillCashCmb()
	{
		DataSet result = default(DataSet);
		return result;
	}

	private void rb3_Click(object sender, EventArgs e)
	{
		if (rb3.Checked)
		{
			txtAccCodeFrom.Enabled = false;
			btnListFrom.Enabled = false;
		}
		if (rb4.Checked)
		{
			txtAccCodeFrom.Enabled = true;
			btnListFrom.Enabled = true;
		}
	}

	private void rb4_Click(object sender, EventArgs e)
	{
		if (rb3.Checked)
		{
			txtAccCodeFrom.Enabled = false;
			btnListFrom.Enabled = false;
		}
		if (rb4.Checked)
		{
			txtAccCodeFrom.Enabled = true;
			btnListFrom.Enabled = true;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		txtSearch.Text = "";
		checked
		{
			if (rb4.Checked)
			{
				int num = 0;
				int index = -1;
				int num2 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num3].Cells[7].Value.ToString().Trim(), txtAccCodeFrom.Text.Trim(), false) == 0)
					{
						num++;
						index = num3;
					}
					num3++;
				}
				if (num != 1)
				{
					txtAccCodeFrom.Focus();
					return;
				}
				lblAccIdFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[7].Value.ToString().Trim();
				txtAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[7].Value.ToString().Trim();
			}
			GetFillGrid();
			grpPrint.Visible = true;
			grpSearch.Visible = true;
			grpShowReport.Enabled = false;
			DataGridView4.Focus();
		}
	}

	public DataSet GetFillGrid()
	{
		DataGridView1.DataSource = null;
		DataGridView1.ColumnCount = 0;
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		string text = "";
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocCashBook.ID, SocCashBook.ledgerIndex, SocCashBook.DateIndex, SocCashBook.TranTypeIndex, SocCashBook.TranNoIndex, SocCashBook.LineNo, SocCashBook.NarrationYN, SocCashBook.Tran_Date, SocCashBook.Tran_Type, SocCashBook.Tran_No, SocCashBook.Tran_AccCode, SocCashBook.Tran_Particular, SocCashBook.Tran_ChqNo, SocCashBook.Amount_Debit, SocCashBook.Amount_Credit, SocCashBook.Tran_Narration1, SocCashBook.Tran_Narration2, SocCashBook.Tran_Narration3, SocCashBook.SubTranType, SocCashBook.SubTranNo, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN FROM SocCashBook LEFT JOIN VendorDetail ON SocCashBook.Tran_Narration3 = VendorDetail.VendorName WHERE (SocCashBook.DateIndex>=#" + Constant.dateRangeFrom + "#) and (SocCashBook.DateIndex<=#" + Constant.dateRangeto + "#)  ORDER BY SocCashBook.ledgerIndex, SocCashBook.DateIndex, SocCashBook.TranTypeIndex, SocCashBook.TranNoIndex, SocCashBook.LineNo", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = ((!rb3.Checked) ? new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocAccountMainId=" + Conversions.ToString(Conversion.Val(lblAccIdFrom.Text)) + " ) order by AccCode asc", oleDbConnection) : new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccCode asc", oleDbConnection));
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccountMain.SocSubGroupId, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocAccountMain INNER JOIN (SocAccount INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranDate)<#" + Constant.dateRangeFrom + "#) AND ((SocTran.SocTranType)<>'OpBR')) GROUP BY SocAccountMain.SocSubGroupId, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName HAVING (((SocAccountMain.SocSubGroupId)=" + Conversions.ToString(Constant.SocCashBank) + "))", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView3.DataSource = dataTable3;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 21;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 21;
		DataGridView5.Columns[0].HeaderText = "Date";
		DataGridView5.Columns[1].HeaderText = "Type-No";
		DataGridView5.Columns[2].HeaderText = "Code";
		DataGridView5.Columns[3].HeaderText = "Particular";
		DataGridView5.Columns[4].HeaderText = "Chq. No.";
		DataGridView5.Columns[5].HeaderText = "Debit";
		DataGridView5.Columns[6].HeaderText = "Credit";
		DataGridView5.Columns[7].HeaderText = "Balance";
		DataGridView5.Columns[8].HeaderText = "Narration 1";
		DataGridView5.Columns[9].HeaderText = "Narration 2";
		DataGridView5.Columns[10].HeaderText = "Narration 3";
		DataGridView5.Columns[11].HeaderText = "Main Code";
		DataGridView5.Columns[12].HeaderText = "Cash/Bank Name";
		DataGridView5.Columns[20].HeaderText = "Vendor PAN/TAN/GSTIN";
		DataGridView5.Columns[0].Width = 70;
		DataGridView5.Columns[1].Width = 70;
		DataGridView5.Columns[2].Width = 70;
		DataGridView5.Columns[3].Width = 232;
		DataGridView5.Columns[4].Width = 75;
		DataGridView5.Columns[5].Width = 90;
		DataGridView5.Columns[6].Width = 90;
		DataGridView5.Columns[7].Width = 90;
		DataGridView5.Columns[8].Width = 100;
		DataGridView5.Columns[9].Width = 100;
		DataGridView5.Columns[10].Width = 100;
		DataGridView5.Columns[11].Width = 100;
		DataGridView5.Columns[12].Width = 100;
		DataGridView5.Columns[5].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[6].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[7].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[5].ValueType = typeof(double);
		DataGridView5.Columns[6].ValueType = typeof(double);
		DataGridView5.Columns[7].ValueType = typeof(double);
		DataGridView5.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		int num = 13;
		checked
		{
			int num2;
			int num3;
			do
			{
				DataGridView5.Columns[num].Visible = false;
				num++;
				num2 = num;
				num3 = 19;
			}
			while (num2 <= num3);
			long num4 = -1L;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			int num9 = DataGridView2.RowCount - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				num3 = num9;
				if (num11 > num3)
				{
					break;
				}
				num4++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num4].Cells[0].Value = DataGridView2.Rows[num10].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num4].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[3].Value);
				DataGridView4.Rows[(int)num4].Cells[2].Value = "";
				DataGridView4.Rows[(int)num4].Cells[3].Value = "";
				DataGridView4.Rows[(int)num4].Cells[4].Value = "";
				DataGridView4.Rows[(int)num4].Cells[5].Value = "Opening Balance ..........";
				DataGridView4.Rows[(int)num4].Cells[6].Value = "";
				DataGridView4.Rows[(int)num4].Cells[7].Value = "";
				DataGridView4.Rows[(int)num4].Cells[8].Value = "";
				DataGridView4.Rows[(int)num4].Cells[10].Value = "";
				DataGridView4.Rows[(int)num4].Cells[11].Value = "";
				DataGridView4.Rows[(int)num4].Cells[12].Value = "";
				DataGridView4.Rows[(int)num4].Cells[13].Value = "O";
				DataGridView4.Rows[(int)num4].Cells[14].Value = DateAndTime.MonthName(DateAndTime.Month(Conversions.ToDate(mtxtDateFrom.Text)), false);
				DataGridView4.Rows[(int)num4].Cells[15].Value = DateAndTime.Year(Conversions.ToDate(mtxtDateFrom.Text));
				DataGridView4.Rows[(int)num4].Cells[16].Value = "";
				DataGridView4.Rows[(int)num4].Cells[17].Value = "";
				DataGridView4.Rows[(int)num4].Cells[18].Value = "";
				num5 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[6].Value)), 2);
				num6 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[6].Value)), 2);
				int num12 = DataGridView3.RowCount - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num3 = num12;
					if (num14 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num13].Cells[1].Value, DataGridView2.Rows[num10].Cells[1].Value, false))
					{
						num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num13].Cells[4].Value));
					}
					num13++;
				}
				DataGridView4.Rows[(int)num4].Cells[9].Value = Math.Round(num5, 2);
				if (num5 >= 0.0)
				{
					DataGridView4.Rows[(int)num4].Cells[7].Value = Math.Round(num5, 2);
					DataGridView4.Rows[(int)num4].Cells[8].Value = "";
					num7 = num5;
					num8 = 0.0;
				}
				else
				{
					DataGridView4.Rows[(int)num4].Cells[7].Value = "";
					DataGridView4.Rows[(int)num4].Cells[8].Value = Math.Round(0.0 - num5, 2);
					num7 = 0.0;
					num8 = 0.0 - num5;
				}
				int num15 = DataGridView1.RowCount - 1;
				int num16 = 0;
				while (true)
				{
					int num17 = num16;
					num3 = num15;
					if (num17 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num16].Cells[1].Value, DataGridView2.Rows[num10].Cells[1].Value, false))
					{
						num4++;
						DataGridView4.Rows.Add();
						DataGridView4.Rows[(int)num4].Cells[0].Value = DataGridView2.Rows[num10].Cells[2].Value.ToString().Trim();
						DataGridView4.Rows[(int)num4].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[3].Value);
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[7].Value)))
						{
							DataGridView4.Rows[(int)num4].Cells[2].Value = DataGridView1.Rows[num16].Cells[7].Value.ToString().Substring(0, 10);
						}
						else
						{
							DataGridView4.Rows[(int)num4].Cells[2].Value = "";
						}
						if (Operators.CompareString(DataGridView1.Rows[num16].Cells[8].Value.ToString().Trim(), "", false) != 0)
						{
							if ((Operators.CompareString(DataGridView1.Rows[num16].Cells[8].Value.ToString().Trim(), "Pymt", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num16].Cells[8].Value.ToString().Trim(), "Rcpt", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num16].Cells[8].Value.ToString().Trim(), "Ctra", false) == 0))
							{
								DataGridView4.Rows[(int)num4].Cells[3].Value = DataGridView1.Rows[num16].Cells[18].Value.ToString().Trim() + "-" + DataGridView1.Rows[num16].Cells[19].Value.ToString();
								DataGridView4.Rows[(int)num4].Cells[17].Value = DataGridView1.Rows[num16].Cells[18].Value.ToString().Trim();
								DataGridView4.Rows[(int)num4].Cells[18].Value = DataGridView1.Rows[num16].Cells[19].Value.ToString();
								DataGridView4.Rows[(int)num4].Cells[19].Value = DataGridView1.Rows[num16].Cells[8].Value.ToString();
							}
							else
							{
								DataGridView4.Rows[(int)num4].Cells[3].Value = DataGridView1.Rows[num16].Cells[8].Value.ToString().Trim() + "-" + DataGridView1.Rows[num16].Cells[9].Value.ToString();
								DataGridView4.Rows[(int)num4].Cells[17].Value = DataGridView1.Rows[num16].Cells[8].Value.ToString().Trim();
								DataGridView4.Rows[(int)num4].Cells[18].Value = DataGridView1.Rows[num16].Cells[9].Value.ToString();
								DataGridView4.Rows[(int)num4].Cells[19].Value = DataGridView1.Rows[num16].Cells[8].Value.ToString();
							}
						}
						DataGridView4.Rows[(int)num4].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[10].Value);
						DataGridView4.Rows[(int)num4].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[11].Value);
						DataGridView4.Rows[(int)num4].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[12].Value);
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value)) != 0.0)
						{
							DataGridView4.Rows[(int)num4].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value)), 2);
							DataGridView4.Rows[(int)num4].Cells[8].Value = "";
							num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value));
							num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value));
							DataGridView4.Rows[(int)num4].Cells[9].Value = Math.Round(num5, 2);
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[14].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[14].Value)) != 0.0)
						{
							DataGridView4.Rows[(int)num4].Cells[7].Value = "";
							DataGridView4.Rows[(int)num4].Cells[8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[14].Value)), 2);
							num5 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[14].Value));
							num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[14].Value));
							DataGridView4.Rows[(int)num4].Cells[9].Value = Math.Round(num5, 2);
						}
						DataGridView4.Rows[(int)num4].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[15].Value);
						DataGridView4.Rows[(int)num4].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[16].Value);
						DataGridView4.Rows[(int)num4].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[17].Value);
						text = "";
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[20].Value)) && Strings.Len(DataGridView1.Rows[num16].Cells[20].Value.ToString().Trim()) > 1)
						{
							text = "PAN No.: " + DataGridView1.Rows[num16].Cells[20].Value.ToString().Trim();
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[21].Value)) && Strings.Len(DataGridView1.Rows[num16].Cells[21].Value.ToString().Trim()) > 1)
						{
							text = text.Trim() + " : TAN No.: " + DataGridView1.Rows[num16].Cells[21].Value.ToString().Trim();
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[22].Value)) && Strings.Len(DataGridView1.Rows[num16].Cells[22].Value.ToString().Trim()) > 1)
						{
							text = text.Trim() + " : GSTIN No.: " + DataGridView1.Rows[num16].Cells[22].Value.ToString().Trim();
						}
						DataGridView4.Rows[(int)num4].Cells[20].Value = text.Trim();
						DataGridView4.Rows[(int)num4].Cells[13].Value = "T";
						DataGridView4.Rows[(int)num4].Cells[14].Value = DateAndTime.MonthName(DateAndTime.Month(Conversions.ToDate(DataGridView1.Rows[num16].Cells[7].Value)), false);
						DataGridView4.Rows[(int)num4].Cells[15].Value = DateAndTime.Year(Conversions.ToDate(DataGridView1.Rows[num16].Cells[7].Value));
						DataGridView4.Rows[(int)num4].Cells[16].Value = "";
					}
					num16++;
				}
				num4++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num4].Cells[0].Value = DataGridView2.Rows[num10].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num4].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num10].Cells[3].Value);
				DataGridView4.Rows[(int)num4].Cells[2].Value = "";
				DataGridView4.Rows[(int)num4].Cells[3].Value = "";
				DataGridView4.Rows[(int)num4].Cells[4].Value = "";
				DataGridView4.Rows[(int)num4].Cells[5].Value = "Closing Balance ..........";
				DataGridView4.Rows[(int)num4].Cells[6].Value = "";
				DataGridView4.Rows[(int)num4].Cells[7].Value = Math.Round(num7, 2);
				DataGridView4.Rows[(int)num4].Cells[8].Value = Math.Round(num8, 2);
				DataGridView4.Rows[(int)num4].Cells[9].Value = Math.Round(num5, 2);
				DataGridView4.Rows[(int)num4].Cells[10].Value = "";
				DataGridView4.Rows[(int)num4].Cells[11].Value = "";
				DataGridView4.Rows[(int)num4].Cells[12].Value = "";
				DataGridView4.Rows[(int)num4].Cells[13].Value = "C";
				DataGridView4.Rows[(int)num4].Cells[16].Value = "";
				DataGridView4.Rows[(int)num4].Cells[20].Value = "";
				num10++;
			}
			num4 = 0L;
			int num18 = DataGridView4.RowCount - 1;
			int num19 = 0;
			while (true)
			{
				int num20 = num19;
				num3 = num18;
				if (num20 > num3)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num19].Cells[13].Value, (object)"O", false))
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "[ " + DataGridView4.Rows[num19].Cells[0].Value.ToString() + " ]" + DataGridView4.Rows[num19].Cells[1].Value.ToString();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[18].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[19].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[20].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[12].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[19].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[17].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[18].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[19].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[20].Value);
				}
				else
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[12].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[19].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[17].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[18].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[19].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[20].Value);
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num19].Cells[13].Value, (object)"C", false))
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
					}
				}
				num19++;
			}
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
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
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
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 21;
		int num = 13;
		checked
		{
			int num2;
			int num3;
			do
			{
				DataGridView5.Columns[num].Visible = false;
				num++;
				num2 = num;
				num3 = 20;
			}
			while (num2 <= num3);
			if (Operators.CompareString(txtSearch.Text, "", false) == 0)
			{
				int num4 = DataGridView4.RowCount - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					num3 = num4;
					if (num6 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num5].Cells[13].Value, (object)"O", false))
					{
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "[ " + DataGridView4.Rows[num5].Cells[0].Value.ToString() + " ]" + DataGridView4.Rows[num5].Cells[1].Value.ToString();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[0].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[1].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[2].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[3].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[4].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[5].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[6].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[7].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[8].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[9].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[10].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[11].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[12].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[0].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[1].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[13].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[17].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[18].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[20].Value);
					}
					else
					{
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[2].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[3].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[4].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[5].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[6].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[7].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[8].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[9].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[10].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[11].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[12].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[0].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[1].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[13].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[17].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[18].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num5].Cells[20].Value);
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num5].Cells[13].Value, (object)"C", false))
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
						}
					}
					num5++;
				}
				return;
			}
			int num7 = 0;
			int num8 = DataGridView4.RowCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				num3 = num8;
				if (num10 > num3)
				{
					break;
				}
				if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView4.Rows[num9].Cells[cmpColumnNo].Value.ToString().Trim(), 1, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
				{
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num9].Cells[13].Value, (object)"O", false))
					{
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "[ " + DataGridView4.Rows[num9].Cells[0].Value.ToString() + " ]" + DataGridView4.Rows[num9].Cells[1].Value.ToString();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[0].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[1].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[2].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[3].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[4].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[5].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[6].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[7].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[8].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[9].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[10].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[11].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[12].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[0].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[1].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[13].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[17].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[18].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[20].Value);
					}
					else
					{
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[2].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[3].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[4].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[5].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[6].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[7].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[8].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[9].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[10].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[11].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[12].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[0].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[1].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[13].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[17].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[18].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[19].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[20].Value);
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num9].Cells[13].Value, (object)"C", false))
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
						}
					}
				}
				num9++;
			}
		}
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
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 4;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 5;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 6;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 7;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 8;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 10;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 11;
		}
		if (cmbSearch.SelectedIndex == 7)
		{
			cmpColumnNo = 12;
		}
		if (cmbSearch.SelectedIndex == 8)
		{
			cmpColumnNo = 0;
		}
		if (cmbSearch.SelectedIndex == 9)
		{
			cmpColumnNo = 1;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grpPrint.Visible = false;
		grpSearch.Visible = false;
		grpShowReport.Enabled = true;
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		PrintBOAcb();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void rb3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
	}

	private void rb4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccCodeFrom.Focus();
		}
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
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

	private void DataGridView5_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (!((Operators.CompareString(Constant.loginLevel, "1", false) == 0) | (Operators.CompareString(Constant.loginLevel, "2", false) == 0)))
		{
			return;
		}
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[16].Value, (object)"O", false))
		{
			frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
			frmAccountDetailDirect2.lblAccountCode.Text = DataGridView5.Rows[e.RowIndex].Cells[11].Value.ToString().Trim();
			frmAccountDetailDirect2.Text = " Account Update ";
			frmAccountDetailDirect2.btnSave.Text = "&Update";
			frmAccountDetailDirect2.ShowDialog();
			frmAccountDetailDirect2 = null;
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			txtSearch.Text = "";
			GetFillGrid();
			grpPrint.Visible = true;
			grpSearch.Visible = true;
			grpShowReport.Enabled = false;
			DataGridView5.Focus();
			DataGridView5.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView5.CurrentCell = DataGridView5[columnIndex, rowIndex];
		}
		if (!Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[16].Value, (object)"T", false))
		{
			return;
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[17].Value, (object)"MRct", false), Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[17].Value, (object)"MAdj", false))))
		{
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				frmMemReceiptDetailDirect frmMemReceiptDetailDirect2 = new frmMemReceiptDetailDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[17].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailDirect2.lblType.Text = "MRct";
					frmMemReceiptDetailDirect2.Text = " Member Receipt Update ";
					frmMemReceiptDetailDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[18].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[17].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailDirect2.lblType.Text = "MAdj";
					frmMemReceiptDetailDirect2.Text = " Member Adjustment Update ";
					frmMemReceiptDetailDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[18].Value);
				}
				frmMemReceiptDetailDirect2.btnSave.Text = "&Update";
				frmMemReceiptDetailDirect2.ShowDialog();
				frmMemReceiptDetailDirect2 = null;
			}
			else
			{
				frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect2 = new frmMemReceiptDetailBifDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[17].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailBifDirect2.lblType.Text = "MRct";
					frmMemReceiptDetailBifDirect2.Text = " Member Receipt Update ";
					frmMemReceiptDetailBifDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[18].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[17].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailBifDirect2.lblType.Text = "MAdj";
					frmMemReceiptDetailBifDirect2.Text = " Member Adjustment Update ";
					frmMemReceiptDetailBifDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[18].Value);
				}
				frmMemReceiptDetailBifDirect2.btnSave.Text = "&Update";
				frmMemReceiptDetailBifDirect2.ShowDialog();
				frmMemReceiptDetailBifDirect2 = null;
			}
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[13].Value, (object)"Pymt", false), Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[13].Value, (object)"Rcpt", false)), Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[13].Value, (object)"Ctra", false))))
		{
			int num = -1;
			frmPaymentDetailsDirect frmPaymentDetailsDirect2 = new frmPaymentDetailsDirect();
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[13].Value, (object)"Pymt", false))
			{
				frmPaymentDetailsDirect2.lblType.Text = "Pymt";
				frmPaymentDetailsDirect2.Text = " Payment Voucher Alter ";
				frmPaymentDetailsDirect2.lblSubTranType.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[17].Value);
				frmPaymentDetailsDirect2.lblSubTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[18].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[13].Value, (object)"Rcpt", false))
			{
				frmPaymentDetailsDirect2.lblType.Text = "Rcpt";
				frmPaymentDetailsDirect2.Text = " Receipt Voucher Alter ";
				frmPaymentDetailsDirect2.lblSubTranType.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[17].Value);
				frmPaymentDetailsDirect2.lblSubTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[18].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[13].Value, (object)"Ctra", false))
			{
				frmPaymentDetailsDirect2.lblType.Text = "Ctra";
				frmPaymentDetailsDirect2.Text = " Contra Voucher Alter ";
				frmPaymentDetailsDirect2.lblSubTranType.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[17].Value);
				frmPaymentDetailsDirect2.lblSubTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[18].Value);
			}
			frmPaymentDetailsDirect2.btnSave.Text = "&Update";
			frmPaymentDetailsDirect2.btnAddGrid.Visible = true;
			frmPaymentDetailsDirect2.btnUpdateGrid.Visible = false;
			frmPaymentDetailsDirect2.btnDeleteGrid.Visible = false;
			frmPaymentDetailsDirect2.ShowDialog();
			frmPaymentDetailsDirect2 = null;
		}
		txtSearch.Text = "";
		GetFillGrid();
		grpPrint.Visible = true;
		grpSearch.Visible = true;
		grpShowReport.Enabled = false;
		DataGridView5.Focus();
		DataGridView5.Rows[rowIndex].Cells[columnIndex].Selected = true;
		DataGridView5.CurrentCell = DataGridView5[columnIndex, rowIndex];
	}

	private void DataGridView5_KeyDown(object sender, KeyEventArgs e)
	{
		if (!((Operators.CompareString(Constant.loginLevel, "1", false) == 0) | (Operators.CompareString(Constant.loginLevel, "2", false) == 0)))
		{
			return;
		}
		if ((e.Alt && e.KeyCode == Keys.A) ? true : false)
		{
			MyProject.Forms.frmTranTypeAdd.lblCallFrom.Text = "Cash Bank Book";
			MyProject.Forms.frmTranTypeAdd.ShowDialog();
			lblTranAdd.Text = MyProject.Forms.frmTranTypeAdd.lblTranTypeSelect.Text.Trim();
			MyProject.Forms.frmTranTypeAdd = null;
			if (Operators.CompareString(lblTranAdd.Text, "Pymt", false) == 0)
			{
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Pymt' and SocTran.MainAccount='Y' order by SocTran.SubTranType,SocTran.SubTranNo asc", selectConnection);
				DataTable dataTable = new DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView6.DataSource = dataTable;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int rowIndex = DataGridView5.CurrentCell.RowIndex;
				int columnIndex = DataGridView5.CurrentCell.ColumnIndex;
				frmPaymentDetailsDirect frmPaymentDetailsDirect2 = new frmPaymentDetailsDirect();
				frmPaymentDetailsDirect2.lblType.Text = "Pymt";
				frmPaymentDetailsDirect2.Text = " Payment Voucher Add ";
				frmPaymentDetailsDirect2.btnSave.Text = "&Save";
				if (DataGridView6.RowCount > 0)
				{
					frmPaymentDetailsDirect2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					frmPaymentDetailsDirect2.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
				}
				else
				{
					frmPaymentDetailsDirect2.txtNo.Text = Conversions.ToString(0);
					frmPaymentDetailsDirect2.lblTranNo.Text = Conversions.ToString(0);
				}
				frmPaymentDetailsDirect2.ShowDialog();
				frmPaymentDetailsDirect2 = null;
				txtSearch.Text = "";
				GetFillGrid();
				grpPrint.Visible = true;
				grpSearch.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex, rowIndex];
			}
			if (Operators.CompareString(lblTranAdd.Text, "Rcpt", false) == 0)
			{
				OleDbConnection selectConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Rcpt' and SocTran.MainAccount='Y' order by SocTran.SubTranType,SocTran.SubTranNo asc", selectConnection2);
				DataTable dataTable2 = new DataTable("SocTran");
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView6.DataSource = dataTable2;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int rowIndex2 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex2 = DataGridView5.CurrentCell.ColumnIndex;
				frmPaymentDetailsDirect frmPaymentDetailsDirect3 = new frmPaymentDetailsDirect();
				frmPaymentDetailsDirect3.lblType.Text = "Rcpt";
				frmPaymentDetailsDirect3.Text = " Receipt Voucher Add ";
				frmPaymentDetailsDirect3.btnSave.Text = "&Save";
				if (DataGridView6.RowCount > 0)
				{
					frmPaymentDetailsDirect3.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					frmPaymentDetailsDirect3.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
				}
				else
				{
					frmPaymentDetailsDirect3.txtNo.Text = Conversions.ToString(0);
					frmPaymentDetailsDirect3.lblTranNo.Text = Conversions.ToString(0);
				}
				frmPaymentDetailsDirect3.ShowDialog();
				frmPaymentDetailsDirect3 = null;
				txtSearch.Text = "";
				GetFillGrid();
				grpPrint.Visible = true;
				grpSearch.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex2].Cells[columnIndex2].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex2, rowIndex2];
			}
			if (Operators.CompareString(lblTranAdd.Text, "Ctra", false) == 0)
			{
				OleDbConnection selectConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Ctra' and SocTran.MainAccount='Y' order by SocTran.SubTranType,SocTran.SubTranNo asc", selectConnection3);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView6.DataSource = dataTable3;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int rowIndex3 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex3 = DataGridView5.CurrentCell.ColumnIndex;
				frmPaymentDetailsDirect frmPaymentDetailsDirect4 = new frmPaymentDetailsDirect();
				frmPaymentDetailsDirect4.lblType.Text = "Ctra";
				frmPaymentDetailsDirect4.Text = " Contra Voucher Add ";
				frmPaymentDetailsDirect4.btnSave.Text = "&Save";
				if (DataGridView6.RowCount > 0)
				{
					frmPaymentDetailsDirect4.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					frmPaymentDetailsDirect4.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
				}
				else
				{
					frmPaymentDetailsDirect4.txtNo.Text = Conversions.ToString(0);
					frmPaymentDetailsDirect4.lblTranNo.Text = Conversions.ToString(0);
				}
				frmPaymentDetailsDirect4.ShowDialog();
				frmPaymentDetailsDirect4 = null;
				txtSearch.Text = "";
				GetFillGrid();
				grpPrint.Visible = true;
				grpSearch.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex3].Cells[columnIndex3].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex3, rowIndex3];
			}
			if (Operators.CompareString(lblTranAdd.Text, "MRct", false) == 0)
			{
				OleDbConnection selectConnection4 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MRct') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection4);
				DataTable dataTable4 = new DataTable("SocTran");
				oleDbDataAdapter4.Fill(dataTable4);
				DataGridView6.DataSource = dataTable4;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int rowIndex4 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex4 = DataGridView5.CurrentCell.ColumnIndex;
				if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
				{
					frmMemReceiptDetailDirect frmMemReceiptDetailDirect2 = new frmMemReceiptDetailDirect();
					frmMemReceiptDetailDirect2.lblType.Text = "MRct";
					frmMemReceiptDetailDirect2.Text = " Member Receipt Add ";
					frmMemReceiptDetailDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect2.btnSave.Text = "&Save";
					if (DataGridView6.RowCount > 0)
					{
						frmMemReceiptDetailDirect2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailDirect2.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					}
					else
					{
						frmMemReceiptDetailDirect2.txtNo.Text = Conversions.ToString(0);
						frmMemReceiptDetailDirect2.lblTranNo.Text = Conversions.ToString(0);
					}
					frmMemReceiptDetailDirect2.ShowDialog();
					frmMemReceiptDetailDirect2 = null;
				}
				else
				{
					frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect2 = new frmMemReceiptDetailBifDirect();
					frmMemReceiptDetailBifDirect2.lblType.Text = "MRct";
					frmMemReceiptDetailBifDirect2.Text = " Member Receipt Add ";
					frmMemReceiptDetailBifDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect2.btnSave.Text = "&Save";
					if (DataGridView6.RowCount > 0)
					{
						frmMemReceiptDetailBifDirect2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailBifDirect2.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					}
					else
					{
						frmMemReceiptDetailBifDirect2.txtNo.Text = Conversions.ToString(0);
						frmMemReceiptDetailBifDirect2.lblTranNo.Text = Conversions.ToString(0);
					}
					frmMemReceiptDetailBifDirect2.ShowDialog();
					frmMemReceiptDetailBifDirect2 = null;
				}
				txtSearch.Text = "";
				GetFillGrid();
				grpPrint.Visible = true;
				grpSearch.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex4].Cells[columnIndex4].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex4, rowIndex4];
			}
			if (Operators.CompareString(lblTranAdd.Text, "MAdj", false) == 0)
			{
				OleDbConnection selectConnection5 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MAdj') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection5);
				DataTable dataTable5 = new DataTable("SocTran");
				oleDbDataAdapter5.Fill(dataTable5);
				DataGridView6.DataSource = dataTable5;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int rowIndex5 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex5 = DataGridView5.CurrentCell.ColumnIndex;
				if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
				{
					frmMemReceiptDetailDirect frmMemReceiptDetailDirect3 = new frmMemReceiptDetailDirect();
					frmMemReceiptDetailDirect3.lblType.Text = "MAdj";
					frmMemReceiptDetailDirect3.Text = " Member Adjustment Add ";
					frmMemReceiptDetailDirect3.lblTranStat.Text = "Yes";
					frmMemReceiptDetailDirect3.btnSave.Text = "&Save";
					if (DataGridView6.RowCount > 0)
					{
						frmMemReceiptDetailDirect3.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailDirect3.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					}
					else
					{
						frmMemReceiptDetailDirect3.txtNo.Text = Conversions.ToString(0);
						frmMemReceiptDetailDirect3.lblTranNo.Text = Conversions.ToString(0);
					}
					frmMemReceiptDetailDirect3.ShowDialog();
					frmMemReceiptDetailDirect3 = null;
				}
				else
				{
					frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect3 = new frmMemReceiptDetailBifDirect();
					frmMemReceiptDetailBifDirect3.lblType.Text = "MAdj";
					frmMemReceiptDetailBifDirect3.Text = " Member Adjustment Add ";
					frmMemReceiptDetailBifDirect3.lblTranStat.Text = "Yes";
					frmMemReceiptDetailBifDirect3.btnSave.Text = "&Save";
					if (DataGridView6.RowCount > 0)
					{
						frmMemReceiptDetailBifDirect3.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailBifDirect3.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					}
					else
					{
						frmMemReceiptDetailBifDirect3.txtNo.Text = Conversions.ToString(0);
						frmMemReceiptDetailBifDirect3.lblTranNo.Text = Conversions.ToString(0);
					}
					frmMemReceiptDetailBifDirect3.ShowDialog();
					frmMemReceiptDetailBifDirect3 = null;
				}
				txtSearch.Text = "";
				GetFillGrid();
				grpPrint.Visible = true;
				grpSearch.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex5].Cells[columnIndex5].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex5, rowIndex5];
			}
		}
		if ((e.Alt && e.KeyCode == Keys.D) ? true : false)
		{
			int rowIndex6 = DataGridView5.CurrentCell.RowIndex;
			int columnIndex6 = DataGridView5.CurrentCell.ColumnIndex;
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[16].Value, (object)"T", false))
			{
				if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MRct", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MAdj", false))))
				{
					if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
					{
						frmMemReceiptDetailDirect frmMemReceiptDetailDirect4 = new frmMemReceiptDetailDirect();
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MRct", false))
						{
							frmMemReceiptDetailDirect4.lblType.Text = "MRct";
							frmMemReceiptDetailDirect4.Text = " Member Receipt Delete ";
							frmMemReceiptDetailDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MAdj", false))
						{
							frmMemReceiptDetailDirect4.lblType.Text = "MAdj";
							frmMemReceiptDetailDirect4.Text = " Member Adjustment Delete ";
							frmMemReceiptDetailDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
						}
						frmMemReceiptDetailDirect4.btnSave.Text = "&Delete";
						frmMemReceiptDetailDirect4.ShowDialog();
						frmMemReceiptDetailDirect4 = null;
					}
					else
					{
						frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect4 = new frmMemReceiptDetailBifDirect();
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MRct", false))
						{
							frmMemReceiptDetailBifDirect4.lblType.Text = "MRct";
							frmMemReceiptDetailBifDirect4.Text = " Member Receipt Delete ";
							frmMemReceiptDetailBifDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailBifDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MAdj", false))
						{
							frmMemReceiptDetailBifDirect4.lblType.Text = "MAdj";
							frmMemReceiptDetailBifDirect4.Text = " Member Adjustment Delete ";
							frmMemReceiptDetailBifDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailBifDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
						}
						frmMemReceiptDetailBifDirect4.btnSave.Text = "&Delete";
						frmMemReceiptDetailBifDirect4.ShowDialog();
						frmMemReceiptDetailBifDirect4 = null;
					}
				}
				if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Pymt", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Rcpt", false)), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Ctra", false))))
				{
					int num = -1;
					frmPaymentDetailsDirect frmPaymentDetailsDirect5 = new frmPaymentDetailsDirect();
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Pymt", false))
					{
						frmPaymentDetailsDirect5.lblType.Text = "Pymt";
						frmPaymentDetailsDirect5.Text = " Payment Voucher Delete ";
						frmPaymentDetailsDirect5.lblSubTranType.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[17].Value);
						frmPaymentDetailsDirect5.lblSubTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Rcpt", false))
					{
						frmPaymentDetailsDirect5.lblType.Text = "Rcpt";
						frmPaymentDetailsDirect5.Text = " Receipt Voucher Delete ";
						frmPaymentDetailsDirect5.lblSubTranType.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[17].Value);
						frmPaymentDetailsDirect5.lblSubTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Ctra", false))
					{
						frmPaymentDetailsDirect5.lblType.Text = "Ctra";
						frmPaymentDetailsDirect5.Text = " Contra Voucher Delete ";
						frmPaymentDetailsDirect5.lblSubTranType.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[17].Value);
						frmPaymentDetailsDirect5.lblSubTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
					}
					frmPaymentDetailsDirect5.btnSave.Text = "&Delete";
					frmPaymentDetailsDirect5.btnAddGrid.Visible = true;
					frmPaymentDetailsDirect5.btnUpdateGrid.Visible = false;
					frmPaymentDetailsDirect5.btnDeleteGrid.Visible = false;
					frmPaymentDetailsDirect5.ShowDialog();
					frmPaymentDetailsDirect5 = null;
				}
				txtSearch.Text = "";
				GetFillGrid();
				grpPrint.Visible = true;
				grpSearch.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex6].Cells[columnIndex6].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex6, rowIndex6];
			}
		}
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		int rowIndex7 = DataGridView5.CurrentCell.RowIndex;
		int columnIndex7 = DataGridView5.CurrentCell.ColumnIndex;
		if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[16].Value, (object)"O", false))
		{
			frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
			frmAccountDetailDirect2.lblAccountCode.Text = DataGridView5.CurrentRow.Cells[11].Value.ToString().Trim();
			frmAccountDetailDirect2.Text = " Account Update ";
			frmAccountDetailDirect2.btnSave.Text = "&Update";
			frmAccountDetailDirect2.ShowDialog();
			frmAccountDetailDirect2 = null;
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			txtSearch.Text = "";
			GetFillGrid();
			grpPrint.Visible = true;
			grpSearch.Visible = true;
			grpShowReport.Enabled = false;
			DataGridView5.Focus();
			DataGridView5.Rows[rowIndex7].Cells[columnIndex7].Selected = true;
			DataGridView5.CurrentCell = DataGridView5[columnIndex7, rowIndex7];
		}
		if (!Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[16].Value, (object)"T", false))
		{
			return;
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MRct", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MAdj", false))))
		{
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				frmMemReceiptDetailDirect frmMemReceiptDetailDirect5 = new frmMemReceiptDetailDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailDirect5.lblType.Text = "MRct";
					frmMemReceiptDetailDirect5.Text = " Member Receipt Update ";
					frmMemReceiptDetailDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailDirect5.lblType.Text = "MAdj";
					frmMemReceiptDetailDirect5.Text = " Member Adjustment Update ";
					frmMemReceiptDetailDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
				}
				frmMemReceiptDetailDirect5.btnSave.Text = "&Update";
				frmMemReceiptDetailDirect5.ShowDialog();
				frmMemReceiptDetailDirect5 = null;
			}
			else if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				frmMemReceiptDetailDirect frmMemReceiptDetailDirect6 = new frmMemReceiptDetailDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailDirect6.lblType.Text = "MRct";
					frmMemReceiptDetailDirect6.Text = " Member Receipt Update ";
					frmMemReceiptDetailDirect6.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect6.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailDirect6.lblType.Text = "MAdj";
					frmMemReceiptDetailDirect6.Text = " Member Adjustment Update ";
					frmMemReceiptDetailDirect6.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect6.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
				}
				frmMemReceiptDetailDirect6.btnSave.Text = "&Update";
				frmMemReceiptDetailDirect6.ShowDialog();
				frmMemReceiptDetailDirect6 = null;
			}
			else
			{
				frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect5 = new frmMemReceiptDetailBifDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailBifDirect5.lblType.Text = "MRct";
					frmMemReceiptDetailBifDirect5.Text = " Member Receipt Update ";
					frmMemReceiptDetailBifDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[17].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailBifDirect5.lblType.Text = "MAdj";
					frmMemReceiptDetailBifDirect5.Text = " Member Adjustment Update ";
					frmMemReceiptDetailBifDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
				}
				frmMemReceiptDetailBifDirect5.btnSave.Text = "&Update";
				frmMemReceiptDetailBifDirect5.ShowDialog();
				frmMemReceiptDetailBifDirect5 = null;
			}
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Pymt", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Rcpt", false)), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Ctra", false))))
		{
			int num2 = -1;
			frmPaymentDetailsDirect frmPaymentDetailsDirect6 = new frmPaymentDetailsDirect();
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Pymt", false))
			{
				frmPaymentDetailsDirect6.lblType.Text = "Pymt";
				frmPaymentDetailsDirect6.Text = " Payment Voucher Alter ";
				frmPaymentDetailsDirect6.lblSubTranType.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[17].Value);
				frmPaymentDetailsDirect6.lblSubTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Rcpt", false))
			{
				frmPaymentDetailsDirect6.lblType.Text = "Rcpt";
				frmPaymentDetailsDirect6.Text = " Receipt Voucher Alter ";
				frmPaymentDetailsDirect6.lblSubTranType.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[17].Value);
				frmPaymentDetailsDirect6.lblSubTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[13].Value, (object)"Ctra", false))
			{
				frmPaymentDetailsDirect6.lblType.Text = "Ctra";
				frmPaymentDetailsDirect6.Text = " Contra Voucher Alter ";
				frmPaymentDetailsDirect6.lblSubTranType.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[17].Value);
				frmPaymentDetailsDirect6.lblSubTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[18].Value);
			}
			frmPaymentDetailsDirect6.btnSave.Text = "&Update";
			frmPaymentDetailsDirect6.btnAddGrid.Visible = true;
			frmPaymentDetailsDirect6.btnUpdateGrid.Visible = false;
			frmPaymentDetailsDirect6.btnDeleteGrid.Visible = false;
			frmPaymentDetailsDirect6.ShowDialog();
			frmPaymentDetailsDirect6 = null;
		}
		txtSearch.Text = "";
		GetFillGrid();
		grpPrint.Visible = true;
		grpSearch.Visible = true;
		grpShowReport.Enabled = false;
		DataGridView5.Focus();
		DataGridView5.Rows[rowIndex7].Cells[columnIndex7].Selected = true;
		DataGridView5.CurrentCell = DataGridView5[columnIndex7, rowIndex7];
	}

	private void cmbNarration_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbNarration.Text, "Yes", false) == 0)
		{
			cmbNarrationType.Visible = true;
			chkShowPANTAN.Visible = true;
		}
		else
		{
			cmbNarrationType.Visible = false;
			chkShowPANTAN.Checked = false;
			chkShowPANTAN.Visible = false;
		}
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		MyProject.Forms.frmAccount.lblAccountType.Text = "Cash";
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
		txtAccCodeFrom.Focus();
	}

	private void txtAccCodeFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
	}

	private void txtAccCodeFrom_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num3].Cells[7].Value.ToString().Trim(), txtAccCodeFrom.Text.Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				lblAccIdFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[7].Value.ToString().Trim();
				txtAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[7].Value.ToString().Trim();
				Constant.SearchStr = txtAccCodeFrom.Text.Trim();
				return;
			}
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			MyProject.Forms.frmAccount.lblAccountType.Text = "Cash";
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

	public DataSet PrintBOAcb()
	{
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Expected O, but got Unknown
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Expected O, but got Unknown
		checked
		{
			if (Operators.CompareString(lblBOA.Text, "BOA", false) == 0)
			{
				txtSearch.Text = "";
				if (rb4.Checked)
				{
					int num = 0;
					int index = -1;
					int num2 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num3].Cells[7].Value.ToString().Trim(), txtAccCodeFrom.Text.Trim(), false) == 0)
						{
							num++;
							index = num3;
						}
						num3++;
					}
					if (num != 1)
					{
						txtAccCodeFrom.Focus();
						goto IL_0b87;
					}
					lblAccIdFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[0].Value.ToString().Trim();
					lblAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[7].Value.ToString().Trim();
					txtAccCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[7].Value.ToString().Trim();
				}
				GetFillGrid();
			}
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
			ReportDocument val = (ReportDocument)((Operators.CompareString(cmbBalance.Text, "Yes", false) == 0) ? ((Operators.CompareString(cmbNarrationType.Text, "Narration First", false) != 0) ? ((object)new CReprotCashBankBalanceNew()) : ((object)new CReprotCashBankBalance())) : ((Operators.CompareString(cmbNarrationType.Text, "Narration First", false) != 0) ? ((object)new CReprotCashBankNew()) : ((object)new CReprotCashBank())));
			val.SetDataSource(dataTable);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text);
			if (Operators.CompareString(cmbNarrationType.Text.Trim(), "Narration First", false) != 0)
			{
				val.SetParameterValue("PNarration1", (object)cmbNarrationType.Text);
			}
			val.SetParameterValue("ChkPAN", (object)chkShowPANTAN.Checked.ToString());
			val.SetParameterValue("Pbreak", (object)cmbBalance.Text);
			val.SetParameterValue("PMonthlyBreak", (object)cmbMonthlyBreak.Text);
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
			goto IL_0b87;
		}
		IL_0b87:
		DataSet result = default(DataSet);
		return result;
	}
}
