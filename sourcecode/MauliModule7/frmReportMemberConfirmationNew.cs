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
public class frmReportMemberConfirmationNew : Form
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

	[AccessedThroughProperty("grpShowReport")]
	private GroupBox _grpShowReport;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("lblMemNameFrom")]
	private Label _lblMemNameFrom;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("lblMemNameTo")]
	private Label _lblMemNameTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("lblMemCodeFrom")]
	private Label _lblMemCodeFrom;

	[AccessedThroughProperty("lblMemIdFrom")]
	private Label _lblMemIdFrom;

	[AccessedThroughProperty("lblMemCodeTo")]
	private Label _lblMemCodeTo;

	[AccessedThroughProperty("lblMemIdTo")]
	private Label _lblMemIdTo;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("grpPrint")]
	private GroupBox _grpPrint;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrintRegister")]
	private Button _btnPrintRegister;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbMonthlyBreak")]
	private ComboBox _cmbMonthlyBreak;

	[AccessedThroughProperty("cmbBalance")]
	private ComboBox _cmbBalance;

	[AccessedThroughProperty("cmbShowCashBank")]
	private ComboBox _cmbShowCashBank;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("txtDetail1")]
	private TextBox _txtDetail1;

	[AccessedThroughProperty("txtDetail2")]
	private TextBox _txtDetail2;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtFooter")]
	private TextBox _txtFooter;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("txtDate")]
	private TextBox _txtDate;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	private int cmpColumnNo;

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

	internal virtual Label lblMemNameFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemNameFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemNameFrom = value;
		}
	}

	internal virtual TextBox txtMemCodeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCodeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemCodeFrom_KeyDown;
			EventHandler value3 = txtMemCodeFrom_Validated;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.KeyDown -= value2;
				_txtMemCodeFrom.Validated -= value3;
			}
			_txtMemCodeFrom = value;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.KeyDown += value2;
				_txtMemCodeFrom.Validated += value3;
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

	internal virtual Label lblMemNameTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemNameTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemNameTo = value;
		}
	}

	internal virtual TextBox txtMemCodeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCodeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemCodeTo_KeyDown;
			EventHandler value3 = txtMemCodeTo_Validated;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.KeyDown -= value2;
				_txtMemCodeTo.Validated -= value3;
			}
			_txtMemCodeTo = value;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.KeyDown += value2;
				_txtMemCodeTo.Validated += value3;
			}
		}
	}

	internal virtual Button btnListTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnListTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnListTo_Click;
			if (_btnListTo != null)
			{
				_btnListTo.Click -= value2;
			}
			_btnListTo = value;
			if (_btnListTo != null)
			{
				_btnListTo.Click += value2;
			}
		}
	}

	internal virtual Label lblMemCodeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemCodeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemCodeFrom = value;
		}
	}

	internal virtual Label lblMemIdFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemIdFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemIdFrom = value;
		}
	}

	internal virtual Label lblMemCodeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemCodeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemCodeTo = value;
		}
	}

	internal virtual Label lblMemIdTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemIdTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemIdTo = value;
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

	internal virtual ComboBox cmbShowCashBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShowCashBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbShowCashBank_KeyDown;
			if (_cmbShowCashBank != null)
			{
				_cmbShowCashBank.KeyDown -= value2;
			}
			_cmbShowCashBank = value;
			if (_cmbShowCashBank != null)
			{
				_cmbShowCashBank.KeyDown += value2;
			}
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

	internal virtual TextBox txtSubject
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSubject_KeyDown;
			if (_txtSubject != null)
			{
				_txtSubject.KeyDown -= value2;
			}
			_txtSubject = value;
			if (_txtSubject != null)
			{
				_txtSubject.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDetail1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDetail1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDetail1_KeyDown;
			if (_txtDetail1 != null)
			{
				_txtDetail1.KeyDown -= value2;
			}
			_txtDetail1 = value;
			if (_txtDetail1 != null)
			{
				_txtDetail1.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDetail2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDetail2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDetail2_KeyDown;
			if (_txtDetail2 != null)
			{
				_txtDetail2.KeyDown -= value2;
			}
			_txtDetail2 = value;
			if (_txtDetail2 != null)
			{
				_txtDetail2.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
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

	internal virtual TextBox txtFooter
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFooter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFooter_KeyDown;
			if (_txtFooter != null)
			{
				_txtFooter.KeyDown -= value2;
			}
			_txtFooter = value;
			if (_txtFooter != null)
			{
				_txtFooter.KeyDown += value2;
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

	internal virtual TextBox txtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDate = value;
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

	[DebuggerNonUserCode]
	public frmReportMemberConfirmationNew()
	{
		base.KeyDown += frmReportMemberConfirmationNew_KeyDown;
		base.Load += frmReportMemberConfirmationNew_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemberConfirmationNew));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.lblMemCodeTo = new System.Windows.Forms.Label();
		this.lblMemIdTo = new System.Windows.Forms.Label();
		this.lblMemIdFrom = new System.Windows.Forms.Label();
		this.lblMemCodeFrom = new System.Windows.Forms.Label();
		this.lblMemNameFrom = new System.Windows.Forms.Label();
		this.lblMemNameTo = new System.Windows.Forms.Label();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.cmbShowCashBank = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbMonthlyBreak = new System.Windows.Forms.ComboBox();
		this.cmbBalance = new System.Windows.Forms.ComboBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtSubject = new System.Windows.Forms.TextBox();
		this.txtDetail1 = new System.Windows.Forms.TextBox();
		this.txtDetail2 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtFooter = new System.Windows.Forms.TextBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.txtDate = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpShowReport.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpPrint.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(54, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 11);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 1;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(38, 19);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 2;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(70, 16);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 3;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(-2, -1);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(805, 580);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 20;
		this.grpShowReport.Controls.Add(this.GroupBox2);
		this.grpShowReport.Controls.Add(this.GroupBox1);
		this.grpShowReport.Controls.Add(this.btnPrint);
		System.Windows.Forms.GroupBox groupBox = this.grpShowReport;
		location = new System.Drawing.Point(806, 12);
		groupBox.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShowReport;
		size = new System.Drawing.Size(174, 218);
		groupBox2.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.GroupBox2.Controls.Add(this.mtxtDateFrom);
		this.GroupBox2.Controls.Add(this.mtxtDateTo);
		this.GroupBox2.Controls.Add(this.lblDateTo);
		this.GroupBox2.Controls.Add(this.lblDateFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 93);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(171, 71);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 6;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Period Range";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(81, 14);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 7;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateTo;
		location = new System.Drawing.Point(81, 42);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 8;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label = this.lblDateTo;
		location = new System.Drawing.Point(14, 47);
		label.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label2 = this.lblDateTo;
		size = new System.Drawing.Size(20, 13);
		label2.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "To";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDateFrom;
		location = new System.Drawing.Point(10, 19);
		label3.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label4 = this.lblDateFrom;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "From";
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btnListTo);
		this.GroupBox1.Controls.Add(this.txtMemCodeTo);
		this.GroupBox1.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(172, 87);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(10, 55);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(27, 16);
		label6.Size = size;
		this.Label2.TabIndex = 97;
		this.Label2.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMemCodeFrom;
		location = new System.Drawing.Point(66, 19);
		textBox.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox2.Size = size;
		this.txtMemCodeFrom.TabIndex = 2;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(10, 25);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(43, 16);
		label8.Size = size;
		this.Label1.TabIndex = 96;
		this.Label1.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnListTo;
		location = new System.Drawing.Point(141, 51);
		button.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button2 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button2.Size = size;
		this.btnListTo.TabIndex = 5;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeTo;
		location = new System.Drawing.Point(66, 52);
		textBox3.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox4.Size = size;
		this.txtMemCodeTo.TabIndex = 4;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListFrom;
		location = new System.Drawing.Point(141, 18);
		button3.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button4 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button4.Size = size;
		this.btnListFrom.TabIndex = 3;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button button5 = this.btnPrint;
		location = new System.Drawing.Point(44, 170);
		button5.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button6 = this.btnPrint;
		size = new System.Drawing.Size(100, 39);
		button6.Size = size;
		this.btnPrint.TabIndex = 9;
		this.btnPrint.Text = "&Show Report";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.lblMemCodeTo.AutoSize = true;
		this.lblMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label9 = this.lblMemCodeTo;
		location = new System.Drawing.Point(86, 16);
		label9.Location = location;
		this.lblMemCodeTo.Name = "lblMemCodeTo";
		System.Windows.Forms.Label label10 = this.lblMemCodeTo;
		size = new System.Drawing.Size(45, 16);
		label10.Size = size;
		this.lblMemCodeTo.TabIndex = 99;
		this.lblMemCodeTo.Text = "Code";
		this.lblMemIdTo.AutoSize = true;
		this.lblMemIdTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label11 = this.lblMemIdTo;
		location = new System.Drawing.Point(126, 16);
		label11.Location = location;
		this.lblMemIdTo.Name = "lblMemIdTo";
		System.Windows.Forms.Label label12 = this.lblMemIdTo;
		size = new System.Drawing.Size(45, 16);
		label12.Size = size;
		this.lblMemIdTo.TabIndex = 98;
		this.lblMemIdTo.Text = "Code";
		this.lblMemIdFrom.AutoSize = true;
		this.lblMemIdFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label13 = this.lblMemIdFrom;
		location = new System.Drawing.Point(54, 20);
		label13.Location = location;
		this.lblMemIdFrom.Name = "lblMemIdFrom";
		System.Windows.Forms.Label label14 = this.lblMemIdFrom;
		size = new System.Drawing.Size(45, 16);
		label14.Size = size;
		this.lblMemIdFrom.TabIndex = 97;
		this.lblMemIdFrom.Text = "Code";
		this.lblMemCodeFrom.AutoSize = true;
		this.lblMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label15 = this.lblMemCodeFrom;
		location = new System.Drawing.Point(22, 14);
		label15.Location = location;
		this.lblMemCodeFrom.Name = "lblMemCodeFrom";
		System.Windows.Forms.Label label16 = this.lblMemCodeFrom;
		size = new System.Drawing.Size(45, 16);
		label16.Size = size;
		this.lblMemCodeFrom.TabIndex = 96;
		this.lblMemCodeFrom.Text = "Code";
		this.lblMemNameFrom.AutoSize = true;
		this.lblMemNameFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label17 = this.lblMemNameFrom;
		location = new System.Drawing.Point(22, 13);
		label17.Location = location;
		this.lblMemNameFrom.Name = "lblMemNameFrom";
		System.Windows.Forms.Label label18 = this.lblMemNameFrom;
		size = new System.Drawing.Size(10, 13);
		label18.Size = size;
		this.lblMemNameFrom.TabIndex = 95;
		this.lblMemNameFrom.Text = ".";
		this.lblMemNameTo.AutoSize = true;
		this.lblMemNameTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.lblMemNameTo;
		location = new System.Drawing.Point(73, 13);
		label19.Location = location;
		this.lblMemNameTo.Name = "lblMemNameTo";
		System.Windows.Forms.Label label20 = this.lblMemNameTo;
		size = new System.Drawing.Size(10, 13);
		label20.Size = size;
		this.lblMemNameTo.TabIndex = 92;
		this.lblMemNameTo.Text = ".";
		this.grpPrint.Controls.Add(this.cmbShowCashBank);
		this.grpPrint.Controls.Add(this.Label6);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.cmbNarration);
		this.grpPrint.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(806, 390);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(172, 158);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 13;
		this.grpPrint.TabStop = false;
		this.cmbShowCashBank.FormattingEnabled = true;
		this.cmbShowCashBank.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbShowCashBank;
		location = new System.Drawing.Point(103, 48);
		comboBox.Location = location;
		this.cmbShowCashBank.Name = "cmbShowCashBank";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShowCashBank;
		size = new System.Drawing.Size(57, 21);
		comboBox2.Size = size;
		this.cmbShowCashBank.TabIndex = 16;
		this.cmbShowCashBank.Text = "No";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label6;
		location = new System.Drawing.Point(9, 51);
		label21.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label22 = this.Label6;
		size = new System.Drawing.Size(91, 13);
		label22.Size = size;
		this.Label6.TabIndex = 45;
		this.Label6.Text = "Show Cash/Bank";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(38, 116);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnCancel.TabIndex = 19;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnPrintRegister;
		location = new System.Drawing.Point(38, 75);
		button9.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button10 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnPrintRegister.TabIndex = 18;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbNarration;
		location = new System.Drawing.Point(104, 19);
		comboBox3.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox4.Size = size;
		this.cmbNarration.TabIndex = 15;
		this.cmbNarration.Text = "No";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label3;
		location = new System.Drawing.Point(10, 23);
		label23.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label24 = this.Label3;
		size = new System.Drawing.Size(50, 13);
		label24.Size = size;
		this.Label3.TabIndex = 26;
		this.Label3.Text = "Narration";
		this.cmbMonthlyBreak.FormattingEnabled = true;
		this.cmbMonthlyBreak.Items.AddRange(new object[2] { "Summary", "Detail" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbMonthlyBreak;
		location = new System.Drawing.Point(54, 5);
		comboBox5.Location = location;
		this.cmbMonthlyBreak.Name = "cmbMonthlyBreak";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbMonthlyBreak;
		size = new System.Drawing.Size(38, 21);
		comboBox6.Size = size;
		this.cmbMonthlyBreak.TabIndex = 14;
		this.cmbMonthlyBreak.Text = "Summary";
		this.cmbBalance.FormattingEnabled = true;
		this.cmbBalance.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbBalance;
		location = new System.Drawing.Point(102, 5);
		comboBox7.Location = location;
		this.cmbBalance.Name = "cmbBalance";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbBalance;
		size = new System.Drawing.Size(29, 21);
		comboBox8.Size = size;
		this.cmbBalance.TabIndex = 17;
		this.cmbBalance.Text = "Yes";
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblMemIdTo);
		this.grpVisible.Controls.Add(this.lblMemCodeTo);
		this.grpVisible.Controls.Add(this.cmbMonthlyBreak);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.lblMemIdFrom);
		this.grpVisible.Controls.Add(this.lblMemCodeFrom);
		this.grpVisible.Controls.Add(this.cmbBalance);
		this.grpVisible.Controls.Add(this.lblMemNameTo);
		this.grpVisible.Controls.Add(this.lblMemNameFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.grpVisible;
		location = new System.Drawing.Point(806, 549);
		groupBox9.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox10 = this.grpVisible;
		size = new System.Drawing.Size(171, 56);
		groupBox10.Size = size;
		this.grpVisible.TabIndex = 100;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(86, 13);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 13);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 100;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label5;
		location = new System.Drawing.Point(816, 263);
		label25.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label26 = this.Label5;
		size = new System.Drawing.Size(43, 13);
		label26.Size = size;
		this.Label5.TabIndex = 101;
		this.Label5.Text = "Subject";
		System.Windows.Forms.TextBox textBox5 = this.txtSubject;
		location = new System.Drawing.Point(860, 260);
		textBox5.Location = location;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox6 = this.txtSubject;
		size = new System.Drawing.Size(117, 20);
		textBox6.Size = size;
		this.txtSubject.TabIndex = 102;
		System.Windows.Forms.TextBox textBox7 = this.txtDetail1;
		location = new System.Drawing.Point(860, 285);
		textBox7.Location = location;
		this.txtDetail1.Name = "txtDetail1";
		System.Windows.Forms.TextBox textBox8 = this.txtDetail1;
		size = new System.Drawing.Size(117, 20);
		textBox8.Size = size;
		this.txtDetail1.TabIndex = 103;
		this.txtDetail1.Text = resources.GetString("txtDetail1.Text");
		System.Windows.Forms.TextBox textBox9 = this.txtDetail2;
		location = new System.Drawing.Point(860, 319);
		textBox9.Location = location;
		this.txtDetail2.Name = "txtDetail2";
		System.Windows.Forms.TextBox textBox10 = this.txtDetail2;
		size = new System.Drawing.Size(117, 20);
		textBox10.Size = size;
		this.txtDetail2.TabIndex = 104;
		this.txtDetail2.Text = "Please Note that if copy is not received from you within 7 days from receipt of this confirmation, it will be assumed that balance shown below is correct.";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label7;
		location = new System.Drawing.Point(816, 288);
		label27.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label28 = this.Label7;
		size = new System.Drawing.Size(34, 13);
		label28.Size = size;
		this.Label7.TabIndex = 105;
		this.Label7.Text = "Detail";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label8;
		location = new System.Drawing.Point(816, 322);
		label29.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label30 = this.Label8;
		size = new System.Drawing.Size(40, 13);
		label30.Size = size;
		this.Label8.TabIndex = 106;
		this.Label8.Text = "Detail1";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label9;
		location = new System.Drawing.Point(816, 354);
		label31.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label32 = this.Label9;
		size = new System.Drawing.Size(40, 13);
		label32.Size = size;
		this.Label9.TabIndex = 108;
		this.Label9.Text = "Footer ";
		System.Windows.Forms.TextBox textBox11 = this.txtFooter;
		location = new System.Drawing.Point(860, 351);
		textBox11.Location = location;
		this.txtFooter.Name = "txtFooter";
		System.Windows.Forms.TextBox textBox12 = this.txtFooter;
		size = new System.Drawing.Size(117, 20);
		textBox12.Size = size;
		this.txtFooter.TabIndex = 107;
		this.txtFooter.Text = "I / We hereby confirm that the above is correct";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(483, 271);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button12.Size = size;
		this.Button2.TabIndex = 109;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox13 = this.txtDate;
		location = new System.Drawing.Point(859, 234);
		textBox13.Location = location;
		this.txtDate.Name = "txtDate";
		System.Windows.Forms.TextBox textBox14 = this.txtDate;
		size = new System.Drawing.Size(117, 20);
		textBox14.Size = size;
		this.txtDate.TabIndex = 111;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label4;
		location = new System.Drawing.Point(815, 237);
		label33.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label34 = this.Label4;
		size = new System.Drawing.Size(30, 13);
		label34.Size = size;
		this.Label4.TabIndex = 110;
		this.Label4.Text = "Date";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 573);
		this.ClientSize = size;
		this.Controls.Add(this.txtDate);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.txtFooter);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtDetail2);
		this.Controls.Add(this.txtDetail1);
		this.Controls.Add(this.txtSubject);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemberConfirmationNew";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Account";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpShowReport.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportMemberConfirmationNew_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemberConfirmationNew_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpShowReport.Enabled = true;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		txtSubject.Text = "Confirmation of Account for the period " + mtxtDateFrom.Text + " to " + mtxtDateTo.Text + ".";
		lblMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
		lblMemNameFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[14].Value);
		lblMemIdFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[0].Value);
		txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
		checked
		{
			lblMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
			lblMemNameTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[14].Value);
			lblMemIdTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[0].Value);
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		GetFillGrid();
		grpPrint.Visible = true;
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
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocMemberLedger WHERE (((SocMemberLedger.DateIndex)>=#" + Constant.dateRangeFrom + "#)) and (((SocMemberLedger.DateIndex)<=#" + Constant.dateRangeto + "#)) ORDER BY SocMemberLedger.ledgerIndex, SocMemberLedger.DateIndex, SocMemberLedger.TranTypeIndex, SocMemberLedger.TranNoIndex", oleDbConnection);
		DataTable dataTable = new DataTable("SocMemberLedger");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocMember.* FROM SocMember WHERE (SocMember.MemCode>='" + lblMemCodeFrom.Text + "' AND SocMember.MemCode<='" + lblMemCodeTo.Text + "' ) ORDER BY SocMember.MemCode asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) < #" + Constant.dateRangeFrom + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView3.DataSource = dataTable3;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable4 = new DataTable("SocInfo");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView6.DataSource = dataTable4;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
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
		DataGridView5.Columns[2].HeaderText = "Period";
		DataGridView5.Columns[3].HeaderText = "Priniciple";
		DataGridView5.Columns[4].HeaderText = "Intest";
		DataGridView5.Columns[5].HeaderText = "Debit";
		DataGridView5.Columns[6].HeaderText = "Credit";
		DataGridView5.Columns[7].HeaderText = "Balance";
		DataGridView5.Columns[8].HeaderText = "Chq.No.";
		DataGridView5.Columns[9].HeaderText = "Chq.Date";
		DataGridView5.Columns[10].HeaderText = "Bank";
		DataGridView5.Columns[11].HeaderText = "Narration1";
		DataGridView5.Columns[12].HeaderText = "Narration2";
		DataGridView5.Columns[13].HeaderText = "Narration3";
		DataGridView5.Columns[14].HeaderText = "Code1";
		DataGridView5.Columns[15].HeaderText = "Name";
		DataGridView5.Columns[0].Width = 80;
		DataGridView5.Columns[1].Width = 80;
		DataGridView5.Columns[2].Width = 205;
		DataGridView5.Columns[3].Width = 80;
		DataGridView5.Columns[4].Width = 80;
		DataGridView5.Columns[5].Width = 80;
		DataGridView5.Columns[6].Width = 80;
		DataGridView5.Columns[7].Width = 80;
		DataGridView5.Columns[8].Width = 100;
		DataGridView5.Columns[9].Width = 100;
		DataGridView5.Columns[10].Width = 100;
		DataGridView5.Columns[11].Width = 100;
		DataGridView5.Columns[12].Width = 100;
		DataGridView5.Columns[13].Width = 100;
		DataGridView5.Columns[14].Width = 100;
		DataGridView5.Columns[15].Width = 100;
		DataGridView5.Columns[3].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[4].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[5].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[6].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[7].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[3].ValueType = typeof(double);
		DataGridView5.Columns[4].ValueType = typeof(double);
		DataGridView5.Columns[5].ValueType = typeof(double);
		DataGridView5.Columns[6].ValueType = typeof(double);
		DataGridView5.Columns[7].ValueType = typeof(double);
		DataGridView5.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		int num = 16;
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
			long num4 = -1L;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			int num10 = DataGridView2.RowCount - 1;
			int num11 = 0;
			while (true)
			{
				int num12 = num11;
				num3 = num10;
				if (num12 > num3)
				{
					break;
				}
				num5 = 0.0;
				num6 = 0.0;
				num9 = 0.0;
				num4++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num4].Cells[0].Value = DataGridView2.Rows[num11].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num4].Cells[1].Value = DataGridView2.Rows[num11].Cells[9].Value.ToString().Trim();
				DataGridView4.Rows[(int)num4].Cells[2].Value = "";
				DataGridView4.Rows[(int)num4].Cells[3].Value = "";
				DataGridView4.Rows[(int)num4].Cells[4].Value = "Opening Balance ..........";
				DataGridView4.Rows[(int)num4].Cells[7].Value = "";
				DataGridView4.Rows[(int)num4].Cells[8].Value = "";
				DataGridView4.Rows[(int)num4].Cells[10].Value = "";
				DataGridView4.Rows[(int)num4].Cells[11].Value = "";
				DataGridView4.Rows[(int)num4].Cells[12].Value = "";
				DataGridView4.Rows[(int)num4].Cells[13].Value = "";
				DataGridView4.Rows[(int)num4].Cells[14].Value = "";
				DataGridView4.Rows[(int)num4].Cells[15].Value = "";
				DataGridView4.Rows[(int)num4].Cells[16].Value = "O";
				num5 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num11].Cells[23].Value));
				num6 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num11].Cells[24].Value));
				int num13 = DataGridView3.RowCount - 1;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					num3 = num13;
					if (num15 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num14].Cells[0].Value, DataGridView2.Rows[num11].Cells[1].Value, false))
					{
						num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[3].Value));
						num6 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[2].Value));
					}
					num14++;
				}
				DataGridView4.Rows[(int)num4].Cells[9].Value = num5 + num6;
				num9 = num5 + num6;
				DataGridView4.Rows[(int)num4].Cells[5].Value = num5;
				DataGridView4.Rows[(int)num4].Cells[6].Value = num6;
				if (num5 + num6 >= 0.0)
				{
					DataGridView4.Rows[(int)num4].Cells[7].Value = num5 + num6;
					DataGridView4.Rows[(int)num4].Cells[8].Value = "";
					num7 = num9;
					num8 = 0.0;
				}
				else
				{
					DataGridView4.Rows[(int)num4].Cells[7].Value = "";
					DataGridView4.Rows[(int)num4].Cells[8].Value = 0.0 - (num5 + num6);
					num7 = 0.0;
					num8 = 0.0 - (num5 + num6);
				}
				int num16 = DataGridView1.RowCount - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					num3 = num16;
					if (num18 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num17].Cells[1].Value, DataGridView2.Rows[num11].Cells[1].Value, false))
					{
						num4++;
						DataGridView4.Rows.Add();
						DataGridView4.Rows[(int)num4].Cells[0].Value = DataGridView2.Rows[num11].Cells[2].Value.ToString().Trim();
						DataGridView4.Rows[(int)num4].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num11].Cells[9].Value);
						DataGridView4.Rows[(int)num4].Cells[2].Value = DataGridView1.Rows[num17].Cells[5].Value.ToString().Substring(0, 10);
						DataGridView4.Rows[(int)num4].Cells[3].Value = DataGridView1.Rows[num17].Cells[6].Value.ToString().Trim() + "-" + DataGridView1.Rows[num17].Cells[7].Value.ToString();
						DataGridView4.Rows[(int)num4].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[18].Value);
						if (Operators.CompareString(DataGridView1.Rows[num17].Cells[6].Value.ToString(), "MCrn", false) == 0)
						{
							DataGridView4.Rows[(int)num4].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[10].Value));
							DataGridView4.Rows[(int)num4].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[11].Value));
							DataGridView4.Rows[(int)num4].Cells[7].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[12].Value));
							DataGridView4.Rows[(int)num4].Cells[8].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[13].Value));
							num9 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[13].Value));
							num7 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[12].Value));
							num8 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[13].Value));
						}
						else
						{
							if (Operators.CompareString(DataGridView1.Rows[num17].Cells[6].Value.ToString(), "MAdj", false) == 0)
							{
								DataGridView4.Rows[(int)num4].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[10].Value));
								DataGridView4.Rows[(int)num4].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[11].Value));
							}
							else
							{
								DataGridView4.Rows[(int)num4].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[10].Value));
								DataGridView4.Rows[(int)num4].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[11].Value));
							}
							num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[12].Value));
							num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[13].Value));
							DataGridView4.Rows[(int)num4].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[12].Value));
							DataGridView4.Rows[(int)num4].Cells[8].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[13].Value));
							num9 = num9 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[13].Value));
						}
						DataGridView4.Rows[(int)num4].Cells[9].Value = Conversion.Val((object)num9);
						if ((Operators.CompareString(DataGridView1.Rows[num17].Cells[6].Value.ToString(), "MBil", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num17].Cells[6].Value.ToString(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num17].Cells[6].Value.ToString(), "MCrn", false) == 0))
						{
							num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[10].Value));
							num6 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[11].Value));
						}
						else
						{
							num5 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[10].Value));
							num6 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[11].Value));
						}
						DataGridView4.Rows[(int)num4].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[14].Value);
						DataGridView4.Rows[(int)num4].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[15].Value);
						DataGridView4.Rows[(int)num4].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[16].Value);
						DataGridView4.Rows[(int)num4].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[19].Value);
						DataGridView4.Rows[(int)num4].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[20].Value);
						DataGridView4.Rows[(int)num4].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[21].Value);
						DataGridView4.Rows[(int)num4].Cells[16].Value = "T";
						if (Operators.CompareString(DataGridView1.Rows[num17].Cells[6].Value.ToString(), "MRct", false) == 0)
						{
							DataGridView4.Rows[(int)num4].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[8].Value);
							DataGridView4.Rows[(int)num4].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num17].Cells[9].Value);
						}
					}
					num17++;
				}
				num4++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num4].Cells[0].Value = DataGridView2.Rows[num11].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num4].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num11].Cells[9].Value);
				DataGridView4.Rows[(int)num4].Cells[2].Value = "";
				DataGridView4.Rows[(int)num4].Cells[3].Value = "";
				DataGridView4.Rows[(int)num4].Cells[4].Value = "Closing Balance ..........";
				DataGridView4.Rows[(int)num4].Cells[5].Value = num5;
				DataGridView4.Rows[(int)num4].Cells[6].Value = num6;
				DataGridView4.Rows[(int)num4].Cells[7].Value = num7;
				DataGridView4.Rows[(int)num4].Cells[8].Value = num8;
				DataGridView4.Rows[(int)num4].Cells[9].Value = num9;
				DataGridView4.Rows[(int)num4].Cells[10].Value = "";
				DataGridView4.Rows[(int)num4].Cells[11].Value = "";
				DataGridView4.Rows[(int)num4].Cells[12].Value = "";
				DataGridView4.Rows[(int)num4].Cells[13].Value = "";
				DataGridView4.Rows[(int)num4].Cells[14].Value = "";
				DataGridView4.Rows[(int)num4].Cells[15].Value = "";
				DataGridView4.Rows[(int)num4].Cells[16].Value = "C";
				num11++;
			}
			int num19 = DataGridView4.RowCount - 1;
			int num20 = 0;
			while (true)
			{
				int num21 = num20;
				num3 = num19;
				if (num21 > num3)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num20].Cells[16].Value, (object)"O", false))
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "[ " + DataGridView4.Rows[num20].Cells[0].Value.ToString() + " ]";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = DataGridView4.Rows[num20].Cells[1].Value.ToString();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = "";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[12].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[14].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[15].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[1].Value);
				}
				else
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[12].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[14].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[15].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[1].Value);
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num20].Cells[16].Value, (object)"C", false))
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
					}
				}
				num20++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		if (Operators.CompareString(lblMemCodeFrom.Text.Trim(), "Code", false) != 0)
		{
			Constant.SearchStr = lblMemCodeFrom.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			lblMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			lblMemNameFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
			lblMemIdFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
			txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			txtMemCodeTo.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnListTo_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		if (Operators.CompareString(lblMemCodeTo.Text.Trim(), "Code", false) != 0)
		{
			Constant.SearchStr = lblMemCodeTo.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			lblMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			lblMemNameTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
			lblMemIdTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			mtxtDateFrom.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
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
			return;
		}
		if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDateTo.Text)))
		{
			mtxtDateTo.Focus();
		}
		txtSubject.Text = "Confirmation of Account for the period " + mtxtDateFrom.Text + " to " + mtxtDateTo.Text + ".";
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grpPrint.Visible = false;
		grpShowReport.Enabled = true;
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
		string text = "Member Account from ";
		foreach (DataGridViewRow item in (IEnumerable)DataGridView4.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
		{
			if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) == 0)
			{
				val = (ReportDocument)(object)new CReprotMemAcConfNew03();
			}
		}
		else
		{
			if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) == 0)
			{
				val = (ReportDocument)(object)new CReprotMemAcConfNew();
			}
			if (Operators.CompareString(cmbMonthlyBreak.Text, "Detail", false) == 0)
			{
				val = (ReportDocument)(object)new CReprotMemAcDetailNew();
			}
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("t1", RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[2].Value));
		val.SetParameterValue("t2", RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[18].Value));
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
		{
			val.SetParameterValue("t3", (object)("email Id: " + DataGridView6.Rows[0].Cells[23].Value.ToString().Trim()));
		}
		else
		{
			val.SetParameterValue("t3", (object)"");
		}
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
		{
			val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView6.Rows[0].Cells[24].Value.ToString().Trim()));
		}
		else
		{
			val.SetParameterValue("t4", (object)"");
		}
		val.SetParameterValue("TitleLine1", RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[11].Value));
		val.SetParameterValue("Ptext1", (object)txtDetail1.Text);
		val.SetParameterValue("Ptext2", (object)txtDetail2.Text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PNarration", (object)cmbNarration.Text);
		val.SetParameterValue("PSubject", (object)txtSubject.Text);
		val.SetParameterValue("PCashBank", (object)cmbShowCashBank.Text);
		val.SetParameterValue("Pbreak", (object)"YES");
		val.SetParameterValue("FooterText", (object)txtFooter.Text);
		val.SetParameterValue("t5", (object)txtDate.Text);
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[19].Value)))
			{
				val.SetParameterValue("t19", (object)"");
			}
			else
			{
				val.SetParameterValue("t19", (object)("PAN No.: " + DataGridView6.Rows[0].Cells[19].Value.ToString().Trim()));
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[21].Value)))
			{
				val.SetParameterValue("t20", (object)"");
			}
			else
			{
				val.SetParameterValue("t20", (object)("GSTIN: " + DataGridView6.Rows[0].Cells[21].Value.ToString().Trim()));
			}
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	private void txtMemCodeFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeTo.Focus();
		}
	}

	private void txtMemCodeFrom_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeFrom.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				lblMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				lblMemNameFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[14].Value);
				lblMemIdFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[0].Value);
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			if (Operators.CompareString(lblMemCodeFrom.Text.Trim(), "Code", false) != 0)
			{
				Constant.SearchStr = lblMemCodeFrom.Text;
			}
			else
			{
				Constant.SearchStr = "";
			}
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				lblMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				lblMemNameFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
				lblMemIdFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
	}

	private void txtMemCodeTo_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeTo.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				lblMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				lblMemNameTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[14].Value);
				lblMemIdTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[0].Value);
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			if (Operators.CompareString(lblMemCodeTo.Text.Trim(), "Code", false) != 0)
			{
				Constant.SearchStr = lblMemCodeTo.Text;
			}
			else
			{
				Constant.SearchStr = "";
			}
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				lblMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				lblMemNameTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
				lblMemIdTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtSubject_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDetail1.Focus();
		}
	}

	private void txtDetail1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDetail2.Focus();
		}
	}

	private void txtDetail2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFooter.Focus();
		}
	}

	private void txtFooter_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbNarration.Focus();
		}
	}

	private void cmbNarration_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbShowCashBank.Focus();
		}
	}

	private void cmbShowCashBank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrintRegister.Focus();
		}
	}
}
