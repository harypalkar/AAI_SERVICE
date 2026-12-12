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
public class frmReportMemberMemberRegisterNew : Form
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

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("cmbPageBreak")]
	private ComboBox _cmbPageBreak;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("lblTranAdd")]
	private Label _lblTranAdd;

	[AccessedThroughProperty("rb21")]
	private RadioButton _rb21;

	[AccessedThroughProperty("rb14")]
	private RadioButton _rb14;

	[AccessedThroughProperty("chkReceiptBifurcation")]
	private CheckBox _chkReceiptBifurcation;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("cmbBldg")]
	private ComboBox _cmbBldg;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("lblBOA")]
	private Label _lblBOA;

	[AccessedThroughProperty("lblFileName")]
	private Label _lblFileName;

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
			EventHandler value2 = txtMemCodeTo_Validated;
			KeyEventHandler value3 = txtMemCodeTo_KeyDown;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.Validated -= value2;
				_txtMemCodeTo.KeyDown -= value3;
			}
			_txtMemCodeTo = value;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.Validated += value2;
				_txtMemCodeTo.KeyDown += value3;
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
			KeyEventHandler value2 = cmbPageBreak_KeyDown;
			if (_cmbPageBreak != null)
			{
				_cmbPageBreak.KeyDown -= value2;
			}
			_cmbPageBreak = value;
			if (_cmbPageBreak != null)
			{
				_cmbPageBreak.KeyDown += value2;
			}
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

	internal virtual RadioButton rb21
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb21 = value;
		}
	}

	internal virtual RadioButton rb14
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb14 = value;
		}
	}

	internal virtual CheckBox chkReceiptBifurcation
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkReceiptBifurcation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkReceiptBifurcation_KeyDown;
			if (_chkReceiptBifurcation != null)
			{
				_chkReceiptBifurcation.KeyDown -= value2;
			}
			_chkReceiptBifurcation = value;
			if (_chkReceiptBifurcation != null)
			{
				_chkReceiptBifurcation.KeyDown += value2;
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
			_DataGridView9 = value;
		}
	}

	internal virtual ComboBox cmbBldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBldg = value;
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

	[DebuggerNonUserCode]
	public frmReportMemberMemberRegisterNew()
	{
		base.KeyDown += frmReportMemberMemberRegisterNew_KeyDown;
		base.Load += frmReportMemberMemberRegisterNew_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemberMemberRegisterNew));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.chkReceiptBifurcation = new System.Windows.Forms.CheckBox();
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
		this.cmbBldg = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.rb21 = new System.Windows.Forms.RadioButton();
		this.rb14 = new System.Windows.Forms.RadioButton();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbPageBreak = new System.Windows.Forms.ComboBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.lblTranAdd = new System.Windows.Forms.Label();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.lblBOA = new System.Windows.Forms.Label();
		this.lblFileName = new System.Windows.Forms.Label();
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(38, 16);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(38, 11);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 1;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(69, 11);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(11, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 2;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(17, 16);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 3;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(0, 0);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(809, 574);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 10;
		this.grpShowReport.Controls.Add(this.chkReceiptBifurcation);
		this.grpShowReport.Controls.Add(this.GroupBox2);
		this.grpShowReport.Controls.Add(this.GroupBox1);
		this.grpShowReport.Controls.Add(this.btnPrint);
		System.Windows.Forms.GroupBox groupBox = this.grpShowReport;
		location = new System.Drawing.Point(812, 13);
		groupBox.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShowReport;
		size = new System.Drawing.Size(174, 280);
		groupBox2.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.chkReceiptBifurcation.AutoSize = true;
		this.chkReceiptBifurcation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkReceiptBifurcation;
		location = new System.Drawing.Point(16, 182);
		checkBox.Location = location;
		this.chkReceiptBifurcation.Name = "chkReceiptBifurcation";
		System.Windows.Forms.CheckBox checkBox2 = this.chkReceiptBifurcation;
		size = new System.Drawing.Size(146, 17);
		checkBox2.Size = size;
		this.chkReceiptBifurcation.TabIndex = 10;
		this.chkReceiptBifurcation.Text = "Show Receipt Bifurcation";
		this.chkReceiptBifurcation.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.mtxtDateFrom);
		this.GroupBox2.Controls.Add(this.mtxtDateTo);
		this.GroupBox2.Controls.Add(this.lblDateTo);
		this.GroupBox2.Controls.Add(this.lblDateFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(1, 104);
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
		location = new System.Drawing.Point(89, 14);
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
		location = new System.Drawing.Point(89, 42);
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
		location = new System.Drawing.Point(13, 47);
		label.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label2 = this.lblDateTo;
		size = new System.Drawing.Size(20, 13);
		label2.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "To";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDateFrom;
		location = new System.Drawing.Point(13, 19);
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
		location = new System.Drawing.Point(0, 16);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(172, 77);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(13, 51);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.Label2.TabIndex = 97;
		this.Label2.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMemCodeFrom;
		location = new System.Drawing.Point(64, 19);
		textBox.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox2.Size = size;
		this.txtMemCodeFrom.TabIndex = 2;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(13, 25);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label1.TabIndex = 96;
		this.Label1.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnListTo;
		location = new System.Drawing.Point(139, 47);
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
		location = new System.Drawing.Point(64, 48);
		textBox3.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox4.Size = size;
		this.txtMemCodeTo.TabIndex = 4;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListFrom;
		location = new System.Drawing.Point(139, 18);
		button3.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button4 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button4.Size = size;
		this.btnListFrom.TabIndex = 3;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button button5 = this.btnPrint;
		location = new System.Drawing.Point(42, 226);
		button5.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button6 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnPrint.TabIndex = 9;
		this.btnPrint.Text = "&Show Report";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.lblMemCodeTo.AutoSize = true;
		this.lblMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label9 = this.lblMemCodeTo;
		location = new System.Drawing.Point(96, 11);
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
		location = new System.Drawing.Point(126, 11);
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
		location = new System.Drawing.Point(29, 10);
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
		this.grpPrint.Controls.Add(this.cmbBldg);
		this.grpPrint.Controls.Add(this.Label8);
		this.grpPrint.Controls.Add(this.rb21);
		this.grpPrint.Controls.Add(this.rb14);
		this.grpPrint.Controls.Add(this.Label3);
		this.grpPrint.Controls.Add(this.cmbPageBreak);
		this.grpPrint.Controls.Add(this.Label5);
		this.grpPrint.Controls.Add(this.cmbNarration);
		this.grpPrint.Controls.Add(this.Label9);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(815, 299);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(172, 223);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 9;
		this.grpPrint.TabStop = false;
		this.cmbBldg.FormattingEnabled = true;
		this.cmbBldg.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbBldg;
		location = new System.Drawing.Point(96, 81);
		comboBox.Location = location;
		this.cmbBldg.Name = "cmbBldg";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbBldg;
		size = new System.Drawing.Size(56, 21);
		comboBox2.Size = size;
		this.cmbBldg.TabIndex = 54;
		this.cmbBldg.Text = "No";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(13, 83);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(58, 13);
		label22.Size = size;
		this.Label8.TabIndex = 55;
		this.Label8.Text = "Bldg/Wing";
		this.rb21.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb21;
		location = new System.Drawing.Point(93, 33);
		radioButton.Location = location;
		this.rb21.Name = "rb21";
		System.Windows.Forms.RadioButton radioButton2 = this.rb21;
		size = new System.Drawing.Size(66, 17);
		radioButton2.Size = size;
		this.rb21.TabIndex = 53;
		this.rb21.TabStop = true;
		this.rb21.Text = "21 Head";
		this.rb21.UseVisualStyleBackColor = true;
		this.rb14.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb14;
		location = new System.Drawing.Point(16, 33);
		radioButton3.Location = location;
		this.rb14.Name = "rb14";
		System.Windows.Forms.RadioButton radioButton4 = this.rb14;
		size = new System.Drawing.Size(66, 17);
		radioButton4.Size = size;
		this.rb14.TabIndex = 52;
		this.rb14.TabStop = true;
		this.rb14.Text = "14 Head";
		this.rb14.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label3;
		location = new System.Drawing.Point(11, 16);
		label23.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label24 = this.Label3;
		size = new System.Drawing.Size(66, 13);
		label24.Size = size;
		this.Label3.TabIndex = 51;
		this.Label3.Text = "Report Type";
		this.cmbPageBreak.FormattingEnabled = true;
		this.cmbPageBreak.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbPageBreak;
		location = new System.Drawing.Point(97, 108);
		comboBox3.Location = location;
		this.cmbPageBreak.Name = "cmbPageBreak";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbPageBreak;
		size = new System.Drawing.Size(56, 21);
		comboBox4.Size = size;
		this.cmbPageBreak.TabIndex = 13;
		this.cmbPageBreak.Text = "No";
		System.Windows.Forms.Label label25 = this.Label5;
		location = new System.Drawing.Point(11, 102);
		label25.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label26 = this.Label5;
		size = new System.Drawing.Size(94, 28);
		label26.Size = size;
		this.Label5.TabIndex = 49;
		this.Label5.Text = "New Page for Each member";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbNarration;
		location = new System.Drawing.Point(95, 56);
		comboBox5.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox6.Size = size;
		this.cmbNarration.TabIndex = 12;
		this.cmbNarration.Text = "No";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label9;
		location = new System.Drawing.Point(11, 59);
		label27.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label28 = this.Label9;
		size = new System.Drawing.Size(80, 13);
		label28.Size = size;
		this.Label9.TabIndex = 47;
		this.Label9.Text = "Show Narration";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(44, 179);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnCancel.TabIndex = 13;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnPrintRegister;
		location = new System.Drawing.Point(44, 138);
		button9.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button10 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnPrintRegister.TabIndex = 14;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.lblTranAdd);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.lblMemCodeFrom);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblMemIdTo);
		this.grpVisible.Controls.Add(this.lblMemCodeTo);
		this.grpVisible.Controls.Add(this.lblMemIdFrom);
		this.grpVisible.Controls.Add(this.lblMemNameTo);
		this.grpVisible.Controls.Add(this.lblMemNameFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.grpVisible;
		location = new System.Drawing.Point(812, 531);
		groupBox9.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox10 = this.grpVisible;
		size = new System.Drawing.Size(171, 30);
		groupBox10.Size = size;
		this.grpVisible.TabIndex = 100;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView9;
		location = new System.Drawing.Point(80, 10);
		dataGridView11.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView9;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView9.TabIndex = 104;
		this.lblTranAdd.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblTranAdd;
		location = new System.Drawing.Point(103, 12);
		label29.Location = location;
		this.lblTranAdd.Name = "lblTranAdd";
		System.Windows.Forms.Label label30 = this.lblTranAdd;
		size = new System.Drawing.Size(27, 13);
		label30.Size = size;
		this.lblTranAdd.TabIndex = 102;
		this.lblTranAdd.Text = "MBil";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(152, 11);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 102;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(54, 16);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 103;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView6;
		location = new System.Drawing.Point(67, 16);
		dataGridView17.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView18.Size = size;
		this.DataGridView6.TabIndex = 101;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblType;
		location = new System.Drawing.Point(93, 17);
		label31.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label32 = this.lblType;
		size = new System.Drawing.Size(27, 13);
		label32.Size = size;
		this.lblType.TabIndex = 47;
		this.lblType.Text = "MBil";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(483, 271);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button12.Size = size;
		this.Button2.TabIndex = 101;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.lblBOA.AutoSize = true;
		this.lblBOA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBOA.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label33 = this.lblBOA;
		location = new System.Drawing.Point(73, 11);
		label33.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label34 = this.lblBOA;
		size = new System.Drawing.Size(39, 16);
		label34.Size = size;
		this.lblBOA.TabIndex = 105;
		this.lblBOA.Text = "Print";
		this.lblFileName.AutoSize = true;
		this.lblFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFileName.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label35 = this.lblFileName;
		location = new System.Drawing.Point(116, 5);
		label35.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label36 = this.lblFileName;
		size = new System.Drawing.Size(75, 16);
		label36.Size = size;
		this.lblFileName.TabIndex = 106;
		this.lblFileName.Text = "FileName";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 573);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemberMemberRegisterNew";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Account";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.ResumeLayout(false);
	}

	private void frmReportMemberMemberRegisterNew_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemberMemberRegisterNew_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpShowReport.Enabled = true;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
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
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				chkReceiptBifurcation.Checked = false;
				chkReceiptBifurcation.Visible = false;
			}
			else
			{
				chkReceiptBifurcation.Checked = true;
				chkReceiptBifurcation.Visible = true;
			}
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		if (chkReceiptBifurcation.Checked)
		{
			GetFillGridBif();
		}
		else
		{
			GetFillGrid();
		}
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
		rb14.Checked = true;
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
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
		DataTable dataTable4 = new DataTable("SocTran");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView6.DataSource = dataTable4;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		oleDbConnection.Close();
		if (DataGridView6.RowCount > 14)
		{
			rb21.Checked = true;
			rb14.Enabled = false;
		}
		else
		{
			rb14.Enabled = true;
		}
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 52;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 44;
		DataGridView5.Columns[0].HeaderText = "Code1";
		DataGridView5.Columns[1].HeaderText = "Name";
		DataGridView5.Columns[2].HeaderText = "Type-No";
		DataGridView5.Columns[3].HeaderText = "Date";
		DataGridView5.Columns[4].HeaderText = "Period";
		checked
		{
			int num = DataGridView6.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView5.Columns[num2 + 5].HeaderText = Conversions.ToString(DataGridView6.Rows[num2].Cells[3].Value);
				DataGridView5.Columns[num2 + 5].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[num2 + 5].ValueType = typeof(double);
				DataGridView5.Columns[num2 + 5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				num2++;
			}
			DataGridView5.Columns[5 + DataGridView6.RowCount].HeaderText = "Interest";
			DataGridView5.Columns[6 + DataGridView6.RowCount].HeaderText = "Total Debit";
			DataGridView5.Columns[7 + DataGridView6.RowCount].HeaderText = "Total Credit";
			DataGridView5.Columns[8 + DataGridView6.RowCount].HeaderText = "Balance";
			DataGridView5.Columns[9 + DataGridView6.RowCount].HeaderText = "Chq.No.";
			DataGridView5.Columns[10 + DataGridView6.RowCount].HeaderText = "Chq.Date";
			DataGridView5.Columns[11 + DataGridView6.RowCount].HeaderText = "Bank";
			DataGridView5.Columns[12 + DataGridView6.RowCount].HeaderText = "Narration1";
			DataGridView5.Columns[13 + DataGridView6.RowCount].HeaderText = "Narration2";
			DataGridView5.Columns[14 + DataGridView6.RowCount].HeaderText = "Narration3";
			DataGridView5.Columns[5 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[5 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[6 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[7 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[8 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[5 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[0].Width = 80;
			DataGridView5.Columns[1].Width = 100;
			DataGridView5.Columns[2].Width = 100;
			DataGridView5.Columns[3].Width = 80;
			DataGridView5.Columns[4].Width = 100;
			DataGridView5.Columns[5].Width = 100;
			DataGridView5.Columns[6].Width = 100;
			DataGridView5.Columns[7].Width = 100;
			DataGridView5.Columns[8].Width = 100;
			DataGridView5.Columns[9].Width = 100;
			DataGridView5.Columns[10].Width = 100;
			DataGridView5.Columns[11].Width = 100;
			DataGridView5.Columns[12].Width = 100;
			DataGridView5.Columns[13].Width = 100;
			DataGridView5.Columns[14].Width = 100;
			DataGridView5.Columns[15].Width = 100;
			DataGridView5.Columns[0].Frozen = true;
			DataGridView5.Columns[1].Frozen = true;
			int num5 = 15 + DataGridView6.RowCount;
			while (true)
			{
				int num6 = num5;
				int num4 = 40;
				if (num6 > num4)
				{
					break;
				}
				DataGridView5.Columns[num5].Visible = true;
				num5++;
			}
			long num7 = -1L;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			double[] array = new double[41];
			int num11 = DataGridView2.RowCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num4 = num11;
				if (num13 > num4)
				{
					break;
				}
				num8 = 0.0;
				num9 = 0.0;
				num8 = Conversions.ToDouble(DataGridView2.Rows[num12].Cells[23].Value);
				num9 = Conversions.ToDouble(DataGridView2.Rows[num12].Cells[24].Value);
				int num14 = DataGridView3.RowCount - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					num4 = num14;
					if (num16 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num15].Cells[0].Value, DataGridView2.Rows[num12].Cells[1].Value, false))
					{
						num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[3].Value));
						num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[2].Value));
					}
					num15++;
				}
				num10 = num8 + num9;
				num7++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num7].Cells[2].Value = "Opening";
				DataGridView4.Rows[(int)num7].Cells[3].Value = "";
				DataGridView4.Rows[(int)num7].Cells[0].Value = DataGridView2.Rows[num12].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num7].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[9].Value);
				DataGridView4.Rows[(int)num7].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[10].Value);
				DataGridView4.Rows[(int)num7].Cells[46].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[11].Value);
				DataGridView4.Rows[(int)num7].Cells[47].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[12].Value);
				DataGridView4.Rows[(int)num7].Cells[48].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[3].Value);
				DataGridView4.Rows[(int)num7].Cells[49].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[4].Value);
				DataGridView4.Rows[(int)num7].Cells[50].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[5].Value);
				DataGridView4.Rows[(int)num7].Cells[51].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[6].Value);
				DataGridView4.Rows[(int)num7].Cells[44].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[8].Value);
				DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10);
				DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10);
				DataGridView4.Rows[(int)num7].Cells[37].Value = "O";
				DataGridView4.Rows[(int)num7].Cells[41].Value = "O";
				int num17 = DataGridView1.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num18].Cells[1].Value, DataGridView2.Rows[num12].Cells[1].Value, false))
					{
						if ((Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num7++;
							DataGridView4.Rows.Add();
							DataGridView4.Rows[(int)num7].Cells[2].Value = DataGridView1.Rows[num18].Cells[6].Value.ToString() + "-" + DataGridView1.Rows[num18].Cells[7].Value.ToString();
							DataGridView4.Rows[(int)num7].Cells[41].Value = "T";
							DataGridView4.Rows[(int)num7].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[6].Value);
							DataGridView4.Rows[(int)num7].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[7].Value);
							DataGridView4.Rows[(int)num7].Cells[3].Value = DataGridView1.Rows[num18].Cells[5].Value.ToString().Substring(0, 10);
							DataGridView4.Rows[(int)num7].Cells[0].Value = DataGridView2.Rows[num12].Cells[2].Value.ToString().Trim();
							DataGridView4.Rows[(int)num7].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[9].Value);
							DataGridView4.Rows[(int)num7].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[10].Value);
							DataGridView4.Rows[(int)num7].Cells[46].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[11].Value);
							DataGridView4.Rows[(int)num7].Cells[47].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[12].Value);
							DataGridView4.Rows[(int)num7].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[18].Value);
							DataGridView4.Rows[(int)num7].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[6].Value);
							if ((Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0))
							{
								int num20 = DataGridView6.RowCount - 1;
								int num21 = 0;
								while (true)
								{
									int num22 = num21;
									num4 = num20;
									if (num22 > num4)
									{
										break;
									}
									DataGridView4.Rows[(int)num7].Cells[5 + num21].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num21 + 22].Value));
									array[5 + num21] = Conversion.Val((object)array[5 + num21]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num21 + 22].Value));
									num21++;
								}
								DataGridView4.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
								DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								DataGridView4.Rows[(int)num7].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								num10 = num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							else
							{
								int num23 = DataGridView6.RowCount - 1;
								int num24 = 0;
								while (true)
								{
									int num25 = num24;
									num4 = num23;
									if (num25 > num4)
									{
										break;
									}
									DataGridView4.Rows[(int)num7].Cells[5 + num24].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num24 + 22].Value));
									array[5 + num24] = Conversion.Val((object)array[5 + num24]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num24 + 22].Value));
									num24++;
								}
								DataGridView4.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
								array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
								DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								DataGridView4.Rows[(int)num7].Cells[39].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								num10 = num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							DataGridView4.Rows[(int)num7].Cells[9 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[14].Value);
							DataGridView4.Rows[(int)num7].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[15].Value);
							DataGridView4.Rows[(int)num7].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[16].Value);
							DataGridView4.Rows[(int)num7].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[19].Value);
							DataGridView4.Rows[(int)num7].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[20].Value);
							DataGridView4.Rows[(int)num7].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[21].Value);
							DateTime dateTime = Conversions.ToDate(DataGridView1.Rows[num18].Cells[5].Value);
							DataGridView4.Rows[(int)num7].Cells[15 + DataGridView6.RowCount].Value = dateTime;
							array[5 + DataGridView6.RowCount] = Conversion.Val((object)array[5 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
							array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
							if ((Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0))
							{
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							else
							{
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num10);
							array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[14].Value));
						}
						else
						{
							num7++;
							DataGridView4.Rows.Add();
							DataGridView4.Rows[(int)num7].Cells[2].Value = DataGridView1.Rows[num18].Cells[6].Value.ToString() + "-" + DataGridView1.Rows[num18].Cells[7].Value.ToString();
							DataGridView4.Rows[(int)num7].Cells[41].Value = "T";
							DataGridView4.Rows[(int)num7].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[6].Value);
							DataGridView4.Rows[(int)num7].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[7].Value);
							DataGridView4.Rows[(int)num7].Cells[3].Value = DataGridView1.Rows[num18].Cells[5].Value.ToString().Substring(0, 10);
							DataGridView4.Rows[(int)num7].Cells[0].Value = DataGridView2.Rows[num12].Cells[2].Value.ToString().Trim();
							DataGridView4.Rows[(int)num7].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[9].Value);
							DataGridView4.Rows[(int)num7].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[10].Value);
							DataGridView4.Rows[(int)num7].Cells[46].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[11].Value);
							DataGridView4.Rows[(int)num7].Cells[47].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[12].Value);
							DataGridView4.Rows[(int)num7].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[18].Value);
							DataGridView4.Rows[(int)num7].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[6].Value);
							if (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MRct", false) == 0)
							{
								DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								DataGridView4.Rows[(int)num7].Cells[39].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							else if (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MJnl", false) == 0)
							{
								DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								DataGridView4.Rows[(int)num7].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								DataGridView4.Rows[(int)num7].Cells[39].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							else
							{
								DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								DataGridView4.Rows[(int)num7].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
							}
							num10 = num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10);
							DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10);
							DataGridView4.Rows[(int)num7].Cells[9 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[14].Value);
							DataGridView4.Rows[(int)num7].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[15].Value);
							DataGridView4.Rows[(int)num7].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[16].Value);
							DataGridView4.Rows[(int)num7].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[19].Value);
							DataGridView4.Rows[(int)num7].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[20].Value);
							DataGridView4.Rows[(int)num7].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[21].Value);
							DateTime dateTime = Conversions.ToDate(DataGridView1.Rows[num18].Cells[5].Value);
							DataGridView4.Rows[(int)num7].Cells[15 + DataGridView6.RowCount].Value = dateTime;
							if (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MRct", false) == 0)
							{
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							else if (Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), "MJnl", false) == 0)
							{
								array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							else
							{
								array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
							}
							array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num10);
							array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[14].Value));
						}
					}
					num18++;
				}
				num7++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = num10;
				DataGridView4.Rows[(int)num7].Cells[40].Value = num10;
				int num26 = DataGridView6.RowCount + 2;
				int num27 = 0;
				while (true)
				{
					int num28 = num27;
					num4 = num26;
					if (num28 > num4)
					{
						break;
					}
					DataGridView4.Rows[(int)num7].Cells[5 + num27].Value = array[5 + num27];
					array[5 + num27] = 0.0;
					num27++;
				}
				DataGridView4.Rows[(int)num7].Cells[2].Value = "Closing";
				DataGridView4.Rows[(int)num7].Cells[0].Value = DataGridView2.Rows[num12].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num7].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[9].Value);
				DataGridView4.Rows[(int)num7].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[10].Value);
				DataGridView4.Rows[(int)num7].Cells[46].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[11].Value);
				DataGridView4.Rows[(int)num7].Cells[47].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[12].Value);
				DataGridView4.Rows[(int)num7].Cells[37].Value = "C";
				DataGridView4.Rows[(int)num7].Cells[41].Value = "C";
				num12++;
			}
			int num29 = DataGridView4.RowCount - 1;
			int num30 = 0;
			while (true)
			{
				int num31 = num30;
				int num4 = num29;
				if (num31 > num4)
				{
					break;
				}
				DataGridView5.Rows.Add();
				int num32 = 0;
				int num33;
				do
				{
					DataGridView5.Rows[num30].Cells[num32].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num30].Cells[num32].Value);
					num32++;
					num33 = num32;
					num4 = 43;
				}
				while (num33 <= num4);
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num30].Cells[41].Value, (object)"O", false))
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Regular);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num30].Cells[41].Value, (object)"C", false))
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
				}
				num30++;
			}
			DataGridView5.Columns[4].Visible = true;
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void txtMemCodeFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeTo.Focus();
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
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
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
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				btnPrint.Focus();
			}
			else
			{
				chkReceiptBifurcation.Focus();
			}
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

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grpPrint.Visible = false;
		grpShowReport.Enabled = true;
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 46;
		checked
		{
			int num = DataGridView4.RowCount - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView7.Rows.Add();
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[0].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[1].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[39].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[45].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[40].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[46].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[41].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[47].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[48].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[49].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[44].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[50].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[51].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[2].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[3].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[37].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[9].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView4.Rows[num2].Cells[4].Value, (object)" "), DataGridView4.Rows[num2].Cells[9 + DataGridView6.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[10 + DataGridView6.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[11 + DataGridView6.RowCount].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[10].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView4.Rows[num2].Cells[12 + DataGridView6.RowCount].Value, (object)" "), DataGridView4.Rows[num2].Cells[13 + DataGridView6.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[14 + DataGridView6.RowCount].Value);
				int num5 = DataGridView6.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[11 + num6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5 + num6].Value));
					num6++;
				}
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[11 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5 + DataGridView6.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[12 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6 + DataGridView6.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[13 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[7 + DataGridView6.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[14 + DataGridView6.RowCount].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[8 + DataGridView6.RowCount].Value)), 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[37].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[38].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[44].Value);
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
			DataGridView7.Columns[38].Name = "C39";
			DataGridView7.Columns[39].Name = "C40";
			DataGridView7.Columns[40].Name = "C41";
			DataGridView7.Columns[41].Name = "C42";
			DataGridView7.Columns[42].Name = "C60";
			DataGridView7.Columns[43].Name = "C61";
			DataGridView7.Columns[44].Name = "C62";
			DataGridView7.Columns[45].Name = "C63";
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
			dataTable2.Columns.Add("C60");
			dataTable2.Columns.Add("C61");
			dataTable2.Columns.Add("C62");
			dataTable2.Columns.Add("C63");
			dataTable2 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView7.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C41"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C42"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value));
			}
			string text = "Member Register from ";
			ReportDocument val = default(ReportDocument);
			if (!chkReceiptBifurcation.Checked)
			{
				if (rb14.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister14head();
				}
				if (rb21.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister21head();
				}
			}
			else
			{
				if (rb14.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister14headBif();
				}
				if (rb21.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister21headBif();
				}
			}
			val.SetDataSource(dataTable);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
			val.SetParameterValue("P1", (object)cmbPageBreak.Text.Trim());
			val.SetParameterValue("P2", (object)cmbBldg.Text.Trim());
			int[] array = new int[28];
			int num8 = 1;
			int num9;
			do
			{
				val.SetParameterValue("H" + num8.ToString().Trim() + "", (object)"");
				array[num8] = 0;
				num8++;
				num9 = num8;
				num4 = 27;
			}
			while (num9 <= num4);
			int num10 = DataGridView6.RowCount - 1;
			int num11 = 0;
			while (true)
			{
				int num12 = num11;
				num4 = num10;
				if (num12 > num4)
				{
					break;
				}
				val.SetParameterValue("H" + Conversion.Val((object)(num11 + 1)).ToString().Trim() + "", RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num11].Cells[3].Value));
				num11++;
			}
			val.SetParameterValue("H" + Conversion.Val((object)(1 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Interest");
			val.SetParameterValue("H" + Conversion.Val((object)(2 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Debit");
			val.SetParameterValue("H" + Conversion.Val((object)(3 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Credit");
			val.SetParameterValue("H" + Conversion.Val((object)(4 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Balance");
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			MyProject.Forms.frmCRShow.ShowDialog();
			MyProject.Forms.frmCRShow.Dispose();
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

	private void cmbReportType_KeyDown(object sender, KeyEventArgs e)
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
			cmbPageBreak.Focus();
		}
	}

	private void cmbPageBreak_KeyDown(object sender, KeyEventArgs e)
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
		if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[41].Value, (object)"O", false))
		{
			frmMemberdetailsDirect frmMemberdetailsDirect2 = new frmMemberdetailsDirect();
			frmMemberdetailsDirect2.Text = " Member Update ";
			frmMemberdetailsDirect2.btnSave.Text = "&Update";
			frmMemberdetailsDirect2.lblMemberCode.Text = DataGridView5.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();
			frmMemberdetailsDirect2.ShowDialog();
			frmMemberdetailsDirect2 = null;
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			GetFillGrid();
			grpPrint.Visible = true;
			grpShowReport.Enabled = false;
			DataGridView5.Focus();
			DataGridView5.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView5.CurrentCell = DataGridView5[columnIndex, rowIndex];
		}
		if (!Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[41].Value, (object)"T", false))
		{
			return;
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MRct", false), Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MAdj", false))))
		{
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				frmMemReceiptDetailDirect frmMemReceiptDetailDirect2 = new frmMemReceiptDetailDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailDirect2.lblType.Text = "MRct";
					frmMemReceiptDetailDirect2.Text = " Member Receipt Update ";
					frmMemReceiptDetailDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[43].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailDirect2.lblType.Text = "MAdj";
					frmMemReceiptDetailDirect2.Text = " Member Adjustment Update ";
					frmMemReceiptDetailDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[43].Value);
				}
				frmMemReceiptDetailDirect2.btnSave.Text = "&Update";
				frmMemReceiptDetailDirect2.ShowDialog();
				frmMemReceiptDetailDirect2 = null;
			}
			else
			{
				frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect2 = new frmMemReceiptDetailBifDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailBifDirect2.lblType.Text = "MRct";
					frmMemReceiptDetailBifDirect2.Text = " Member Receipt Update ";
					frmMemReceiptDetailBifDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[43].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailBifDirect2.lblType.Text = "MAdj";
					frmMemReceiptDetailBifDirect2.Text = " Member Adjustment Update ";
					frmMemReceiptDetailBifDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[43].Value);
				}
				frmMemReceiptDetailBifDirect2.btnSave.Text = "&Update";
				frmMemReceiptDetailBifDirect2.ShowDialog();
				frmMemReceiptDetailBifDirect2 = null;
			}
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MBil", false), Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MDbn", false)), Operators.CompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MCrn", false))))
		{
			frmMemBilldetailDirect frmMemBilldetailDirect2 = new frmMemBilldetailDirect();
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MBil", false))
			{
				frmMemBilldetailDirect2.lblType.Text = "MBil";
				frmMemBilldetailDirect2.Text = " Member Bill Update";
				frmMemBilldetailDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[43].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MDbn", false))
			{
				frmMemBilldetailDirect2.lblType.Text = "MDbn";
				frmMemBilldetailDirect2.Text = " Member Debit Note Update";
				frmMemBilldetailDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[43].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[e.RowIndex].Cells[42].Value, (object)"MCrn", false))
			{
				frmMemBilldetailDirect2.lblType.Text = "MCrn";
				frmMemBilldetailDirect2.Text = " Member Credit Note Update";
				frmMemBilldetailDirect2.lblTranNo.Text = Conversions.ToString(DataGridView5.Rows[e.RowIndex].Cells[43].Value);
			}
			frmMemBilldetailDirect2.btnSave.Text = "&Update";
			frmMemBilldetailDirect2.ShowDialog();
			frmMemBilldetailDirect2 = null;
		}
		GetFillGrid();
		grpPrint.Visible = true;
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
			MyProject.Forms.frmTranTypeAdd.lblCallFrom.Text = "Member Account";
			MyProject.Forms.frmTranTypeAdd.ShowDialog();
			lblTranAdd.Text = MyProject.Forms.frmTranTypeAdd.lblTranTypeSelect.Text.Trim();
			MyProject.Forms.frmTranTypeAdd = null;
			if (Operators.CompareString(lblTranAdd.Text, "MRct", false) == 0)
			{
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MRct') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection);
				DataTable dataTable = new DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView8.DataSource = dataTable;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int rowIndex = DataGridView5.CurrentCell.RowIndex;
				int columnIndex = DataGridView5.CurrentCell.ColumnIndex;
				if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
				{
					frmMemReceiptDetailDirect frmMemReceiptDetailDirect2 = new frmMemReceiptDetailDirect();
					frmMemReceiptDetailDirect2.lblType.Text = "MRct";
					frmMemReceiptDetailDirect2.Text = " Member Receipt Add ";
					frmMemReceiptDetailDirect2.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect2.btnSave.Text = "&Save";
					if (DataGridView8.RowCount > 0)
					{
						frmMemReceiptDetailDirect2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailDirect2.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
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
					if (DataGridView8.RowCount > 0)
					{
						frmMemReceiptDetailBifDirect2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailBifDirect2.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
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
				GetFillGrid();
				grpPrint.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex, rowIndex];
			}
			if (Operators.CompareString(lblTranAdd.Text, "MAdj", false) == 0)
			{
				OleDbConnection selectConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MAdj') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection2);
				DataTable dataTable2 = new DataTable("SocTran");
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView8.DataSource = dataTable2;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int rowIndex2 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex2 = DataGridView5.CurrentCell.ColumnIndex;
				if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
				{
					frmMemReceiptDetailDirect frmMemReceiptDetailDirect3 = new frmMemReceiptDetailDirect();
					frmMemReceiptDetailDirect3.lblType.Text = "MAdj";
					frmMemReceiptDetailDirect3.Text = " Member Adjustment Add ";
					frmMemReceiptDetailDirect3.lblTranStat.Text = "Yes";
					frmMemReceiptDetailDirect3.btnSave.Text = "&Save";
					if (DataGridView8.RowCount > 0)
					{
						frmMemReceiptDetailDirect3.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailDirect3.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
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
					if (DataGridView8.RowCount > 0)
					{
						frmMemReceiptDetailBifDirect3.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
							select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
						frmMemReceiptDetailBifDirect3.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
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
				GetFillGrid();
				grpPrint.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex2].Cells[columnIndex2].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex2, rowIndex2];
			}
			if (Operators.CompareString(lblTranAdd.Text, "MBil", false) == 0)
			{
				OleDbConnection selectConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MBil') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection3);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView8.DataSource = dataTable3;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int rowIndex3 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex3 = DataGridView5.CurrentCell.ColumnIndex;
				frmMemBilldetailDirect frmMemBilldetailDirect2 = new frmMemBilldetailDirect();
				frmMemBilldetailDirect2.lblType.Text = "MBil";
				frmMemBilldetailDirect2.Text = " Member Bill Add ";
				frmMemBilldetailDirect2.btnSave.Text = "&Save";
				if (DataGridView8.RowCount > 0)
				{
					frmMemBilldetailDirect2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					frmMemBilldetailDirect2.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
				}
				else
				{
					frmMemBilldetailDirect2.txtNo.Text = Conversions.ToString(0);
					frmMemBilldetailDirect2.lblTranNo.Text = Conversions.ToString(0);
				}
				frmMemBilldetailDirect2.ShowDialog();
				frmMemBilldetailDirect2 = null;
				GetFillGrid();
				grpPrint.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex3].Cells[columnIndex3].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex3, rowIndex3];
			}
			if (Operators.CompareString(lblTranAdd.Text, "MDbn", false) == 0)
			{
				OleDbConnection selectConnection4 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MDbn') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection4);
				DataTable dataTable4 = new DataTable("SocTran");
				oleDbDataAdapter4.Fill(dataTable4);
				DataGridView8.DataSource = dataTable4;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int rowIndex4 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex4 = DataGridView5.CurrentCell.ColumnIndex;
				frmMemBilldetailDirect frmMemBilldetailDirect3 = new frmMemBilldetailDirect();
				frmMemBilldetailDirect3.lblType.Text = "MDbn";
				frmMemBilldetailDirect3.Text = " Member Debit Note Add ";
				frmMemBilldetailDirect3.btnSave.Text = "&Save";
				if (DataGridView8.RowCount > 0)
				{
					frmMemBilldetailDirect3.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					frmMemBilldetailDirect3.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
				}
				else
				{
					frmMemBilldetailDirect3.txtNo.Text = Conversions.ToString(0);
					frmMemBilldetailDirect3.lblTranNo.Text = Conversions.ToString(0);
				}
				frmMemBilldetailDirect3.ShowDialog();
				frmMemBilldetailDirect3 = null;
				GetFillGrid();
				grpPrint.Visible = true;
				grpShowReport.Enabled = false;
				DataGridView5.Focus();
				DataGridView5.Rows[rowIndex4].Cells[columnIndex4].Selected = true;
				DataGridView5.CurrentCell = DataGridView5[columnIndex4, rowIndex4];
			}
			if (Operators.CompareString(lblTranAdd.Text, "MCrn", false) == 0)
			{
				OleDbConnection selectConnection5 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MCrn') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection5);
				DataTable dataTable5 = new DataTable("SocTran");
				oleDbDataAdapter5.Fill(dataTable5);
				DataGridView8.DataSource = dataTable5;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int rowIndex5 = DataGridView5.CurrentCell.RowIndex;
				int columnIndex5 = DataGridView5.CurrentCell.ColumnIndex;
				frmMemBilldetailDirect frmMemBilldetailDirect4 = new frmMemBilldetailDirect();
				frmMemBilldetailDirect4.lblType.Text = "MCrn";
				frmMemBilldetailDirect4.Text = " Member Credit Note Add ";
				frmMemBilldetailDirect4.btnSave.Text = "&Save";
				if (DataGridView8.RowCount > 0)
				{
					frmMemBilldetailDirect4.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
					frmMemBilldetailDirect4.lblTranNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
						select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
				}
				else
				{
					frmMemBilldetailDirect4.txtNo.Text = Conversions.ToString(0);
					frmMemBilldetailDirect4.lblTranNo.Text = Conversions.ToString(0);
				}
				frmMemBilldetailDirect4.ShowDialog();
				frmMemBilldetailDirect4 = null;
				GetFillGrid();
				grpPrint.Visible = true;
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
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[41].Value, (object)"T", false))
			{
				if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MRct", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MAdj", false))))
				{
					if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
					{
						frmMemReceiptDetailDirect frmMemReceiptDetailDirect4 = new frmMemReceiptDetailDirect();
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MRct", false))
						{
							frmMemReceiptDetailDirect4.lblType.Text = "MRct";
							frmMemReceiptDetailDirect4.Text = " Member Receipt Delete ";
							frmMemReceiptDetailDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MAdj", false))
						{
							frmMemReceiptDetailDirect4.lblType.Text = "MAdj";
							frmMemReceiptDetailDirect4.Text = " Member Adjustment Delete ";
							frmMemReceiptDetailDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
						}
						frmMemReceiptDetailDirect4.btnSave.Text = "&Delete";
						frmMemReceiptDetailDirect4.ShowDialog();
						frmMemReceiptDetailDirect4 = null;
					}
					else
					{
						frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect4 = new frmMemReceiptDetailBifDirect();
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MRct", false))
						{
							frmMemReceiptDetailBifDirect4.lblType.Text = "MRct";
							frmMemReceiptDetailBifDirect4.Text = " Member Receipt Delete ";
							frmMemReceiptDetailBifDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailBifDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MAdj", false))
						{
							frmMemReceiptDetailBifDirect4.lblType.Text = "MAdj";
							frmMemReceiptDetailBifDirect4.Text = " Member Adjustment Delete ";
							frmMemReceiptDetailBifDirect4.lblTranStat.Text = "No";
							frmMemReceiptDetailBifDirect4.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
						}
						frmMemReceiptDetailBifDirect4.btnSave.Text = "&Delete";
						frmMemReceiptDetailBifDirect4.ShowDialog();
						frmMemReceiptDetailBifDirect4 = null;
					}
				}
				if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MBil", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MDbn", false)), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MCrn", false))))
				{
					frmMemBilldetailDirect frmMemBilldetailDirect5 = new frmMemBilldetailDirect();
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MBil", false))
					{
						frmMemBilldetailDirect5.lblType.Text = "MBil";
						frmMemBilldetailDirect5.Text = " Member Bill Delete";
						frmMemBilldetailDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MDbn", false))
					{
						frmMemBilldetailDirect5.lblType.Text = "MDbn";
						frmMemBilldetailDirect5.Text = " Member Debit Note Delete";
						frmMemBilldetailDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MCrn", false))
					{
						frmMemBilldetailDirect5.lblType.Text = "MCrn";
						frmMemBilldetailDirect5.Text = " Member Credit Note Delete";
						frmMemBilldetailDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
					}
					frmMemBilldetailDirect5.btnSave.Text = "&Delete";
					frmMemBilldetailDirect5.ShowDialog();
					frmMemBilldetailDirect5 = null;
				}
				GetFillGrid();
				grpPrint.Visible = true;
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
		if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[41].Value, (object)"O", false))
		{
			frmMemberdetailsDirect frmMemberdetailsDirect2 = new frmMemberdetailsDirect();
			frmMemberdetailsDirect2.Text = " Member Update ";
			frmMemberdetailsDirect2.btnSave.Text = "&Update";
			frmMemberdetailsDirect2.lblMemberCode.Text = DataGridView5.CurrentRow.Cells[0].Value.ToString().Trim();
			frmMemberdetailsDirect2.ShowDialog();
			frmMemberdetailsDirect2 = null;
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			GetFillGrid();
			grpPrint.Visible = true;
			grpShowReport.Enabled = false;
			DataGridView5.Focus();
			DataGridView5.Rows[rowIndex7].Cells[columnIndex7].Selected = true;
			DataGridView5.CurrentCell = DataGridView5[columnIndex7, rowIndex7];
		}
		if (!Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[41].Value, (object)"T", false))
		{
			return;
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MRct", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MAdj", false))))
		{
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				frmMemReceiptDetailDirect frmMemReceiptDetailDirect5 = new frmMemReceiptDetailDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailDirect5.lblType.Text = "MRct";
					frmMemReceiptDetailDirect5.Text = " Member Receipt Update ";
					frmMemReceiptDetailDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailDirect5.lblType.Text = "MAdj";
					frmMemReceiptDetailDirect5.Text = " Member Adjustment Update ";
					frmMemReceiptDetailDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
				}
				frmMemReceiptDetailDirect5.btnSave.Text = "&Update";
				frmMemReceiptDetailDirect5.ShowDialog();
				frmMemReceiptDetailDirect5 = null;
			}
			else
			{
				frmMemReceiptDetailBifDirect frmMemReceiptDetailBifDirect5 = new frmMemReceiptDetailBifDirect();
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MRct", false))
				{
					frmMemReceiptDetailBifDirect5.lblType.Text = "MRct";
					frmMemReceiptDetailBifDirect5.Text = " Member Receipt Update ";
					frmMemReceiptDetailBifDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MAdj", false))
				{
					frmMemReceiptDetailBifDirect5.lblType.Text = "MAdj";
					frmMemReceiptDetailBifDirect5.Text = " Member Adjustment Update ";
					frmMemReceiptDetailBifDirect5.lblTranStat.Text = "No";
					frmMemReceiptDetailBifDirect5.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
				}
				frmMemReceiptDetailBifDirect5.btnSave.Text = "&Update";
				frmMemReceiptDetailBifDirect5.ShowDialog();
				frmMemReceiptDetailBifDirect5 = null;
			}
		}
		if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MBil", false), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MDbn", false)), Operators.CompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MCrn", false))))
		{
			frmMemBilldetailDirect frmMemBilldetailDirect6 = new frmMemBilldetailDirect();
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MBil", false))
			{
				frmMemBilldetailDirect6.lblType.Text = "MBil";
				frmMemBilldetailDirect6.Text = " Member Bill Update";
				frmMemBilldetailDirect6.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MDbn", false))
			{
				frmMemBilldetailDirect6.lblType.Text = "MDbn";
				frmMemBilldetailDirect6.Text = " Member Debit Note Update";
				frmMemBilldetailDirect6.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
			}
			if (Operators.ConditionalCompareObjectEqual(DataGridView5.CurrentRow.Cells[42].Value, (object)"MCrn", false))
			{
				frmMemBilldetailDirect6.lblType.Text = "MCrn";
				frmMemBilldetailDirect6.Text = " Member Credit Note Update";
				frmMemBilldetailDirect6.lblTranNo.Text = Conversions.ToString(DataGridView5.CurrentRow.Cells[43].Value);
			}
			frmMemBilldetailDirect6.btnSave.Text = "&Update";
			frmMemBilldetailDirect6.ShowDialog();
			frmMemBilldetailDirect6 = null;
		}
		GetFillGrid();
		grpPrint.Visible = true;
		grpShowReport.Enabled = false;
		DataGridView5.Focus();
		DataGridView5.Rows[rowIndex7].Cells[columnIndex7].Selected = true;
		DataGridView5.CurrentCell = DataGridView5[columnIndex7, rowIndex7];
	}

	public DataSet GetFillGridBif()
	{
		DataGridView1.DataSource = null;
		DataGridView1.ColumnCount = 0;
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		rb14.Checked = true;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.* FROM SocMember WHERE (SocMember.MemCode>='" + lblMemCodeFrom.Text + "' AND SocMember.MemCode<='" + lblMemCodeTo.Text + "' ) ORDER BY SocMember.MemCode asc", oleDbConnection);
		DataTable dataTable = new DataTable("RctBif");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		string text = mtxtDateFrom.Text;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = ((Operators.CompareString(Constant.socFYSTART.ToString().Substring(0, 10), text.ToString().Substring(0, 10), false) != 0) ? new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM SocMember INNER JOIN (RctBif LEFT JOIN SocMemberLedger ON (RctBif.Tran_No = SocMemberLedger.Tran_No) AND (RctBif.Tran_Type = SocMemberLedger.Tran_Type)) ON SocMember.SocAccountMainId = RctBif.MemId WHERE(((RctBif.Tran_Date) < #" + Constant.dateRangeFrom + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode HAVING (((SocMember.MemCode)>='" + lblMemCodeFrom.Text + "' And (SocMember.MemCode)<='" + lblMemCodeTo.Text + "')) ORDER BY SocMember.MemCode", oleDbConnection) : new OleDbDataAdapter("SELECT RctBif.MemId, SocMember.MemCode, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM SocMember INNER JOIN (RctBif LEFT JOIN SocMemberLedger ON (RctBif.Tran_Type = SocMemberLedger.Tran_Type) AND (RctBif.Tran_No = SocMemberLedger.Tran_No)) ON SocMember.SocAccountMainId = RctBif.MemId WHERE (((SocMember.MemCode)>='" + lblMemCodeFrom.Text + "' And (SocMember.MemCode)<='" + lblMemCodeTo.Text + "') AND ((RctBif.Tran_Type)='(Opening)')) ORDER BY SocMember.MemCode", oleDbConnection));
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
		oleDbDataAdapter3 = new OleDbDataAdapter("SELECT RctBif.MemId, SocMember.MemCode, RctBif.Tran_Type, RctBif.Tran_No, RctBif.Tran_Date, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal, SocMemberLedger.Tran_AccCode, SocMemberLedger.Tran_Particular, SocMemberLedger.Tran_ChqNo, SocMemberLedger.Tran_ChqDate, SocMemberLedger.Tran_BankName, SocMemberLedger.Tran_PartyName, SocMemberLedger.Tran_Narration1, SocMemberLedger.Tran_Narration2, SocMemberLedger.Tran_Narration3 FROM SocMember INNER JOIN (RctBif LEFT JOIN SocMemberLedger ON (RctBif.Tran_Type = SocMemberLedger.Tran_Type) AND (RctBif.Tran_No = SocMemberLedger.Tran_No)) ON SocMember.SocAccountMainId = RctBif.MemId WHERE (((SocMember.MemCode)>='" + lblMemCodeFrom.Text + "' And (SocMember.MemCode)<='" + lblMemCodeTo.Text + "') AND ((RctBif.Tran_Date)>=#" + Constant.dateRangeFrom + "# And (RctBif.Tran_Date)<=#" + Constant.dateRangeto + "#) AND ((RctBif.Tran_Type)<>'(Opening)')) ORDER BY SocMember.MemCode, RctBif.Tran_Date, RctBif.Tran_Type", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocAccountMain");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView3.DataSource = dataTable3;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter();
		oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM SocMember INNER JOIN (RctBif LEFT JOIN SocMemberLedger ON (RctBif.Tran_No = SocMemberLedger.Tran_No) AND (RctBif.Tran_Type = SocMemberLedger.Tran_Type)) ON SocMember.SocAccountMainId = RctBif.MemId WHERE(((RctBif.Tran_Date) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode HAVING (((SocMember.MemCode)>='" + lblMemCodeFrom.Text + "' And (SocMember.MemCode)<='" + lblMemCodeTo.Text + "')) ORDER BY SocMember.MemCode", oleDbConnection);
		DataTable dataTable4 = new DataTable("SocAccountMain");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView9.DataSource = dataTable4;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
		DataTable dataTable5 = new DataTable("SocTran");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView6.DataSource = dataTable5;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		oleDbConnection.Close();
		if (DataGridView6.RowCount > 14)
		{
			rb21.Checked = true;
			rb14.Enabled = false;
		}
		else
		{
			rb14.Enabled = true;
		}
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 44;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 44;
		DataGridView5.Columns[0].HeaderText = "Code1";
		DataGridView5.Columns[1].HeaderText = "Name";
		DataGridView5.Columns[2].HeaderText = "Date";
		DataGridView5.Columns[3].HeaderText = "Type-No";
		DataGridView5.Columns[4].HeaderText = "Period";
		checked
		{
			int num = DataGridView6.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView5.Columns[num2 + 5].HeaderText = Conversions.ToString(DataGridView6.Rows[num2].Cells[3].Value);
				DataGridView5.Columns[num2 + 5].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[num2 + 5].ValueType = typeof(double);
				DataGridView5.Columns[num2 + 5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				num2++;
			}
			DataGridView5.Columns[5 + DataGridView6.RowCount].HeaderText = "Interest";
			DataGridView5.Columns[6 + DataGridView6.RowCount].HeaderText = "Total Debit";
			DataGridView5.Columns[7 + DataGridView6.RowCount].HeaderText = "Total Credit";
			DataGridView5.Columns[8 + DataGridView6.RowCount].HeaderText = "Balance";
			DataGridView5.Columns[9 + DataGridView6.RowCount].HeaderText = "Chq.No.";
			DataGridView5.Columns[10 + DataGridView6.RowCount].HeaderText = "Chq.Date";
			DataGridView5.Columns[11 + DataGridView6.RowCount].HeaderText = "Bank";
			DataGridView5.Columns[12 + DataGridView6.RowCount].HeaderText = "Narration1";
			DataGridView5.Columns[13 + DataGridView6.RowCount].HeaderText = "Narration2";
			DataGridView5.Columns[14 + DataGridView6.RowCount].HeaderText = "Narration3";
			DataGridView5.Columns[5 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[5 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[6 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[7 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[8 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[5 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[0].Width = 80;
			DataGridView5.Columns[1].Width = 100;
			DataGridView5.Columns[2].Width = 80;
			DataGridView5.Columns[3].Width = 80;
			DataGridView5.Columns[4].Width = 100;
			DataGridView5.Columns[5].Width = 100;
			DataGridView5.Columns[6].Width = 100;
			DataGridView5.Columns[7].Width = 100;
			DataGridView5.Columns[8].Width = 100;
			DataGridView5.Columns[9].Width = 100;
			DataGridView5.Columns[10].Width = 100;
			DataGridView5.Columns[11].Width = 100;
			DataGridView5.Columns[12].Width = 100;
			DataGridView5.Columns[13].Width = 100;
			DataGridView5.Columns[14].Width = 100;
			DataGridView5.Columns[15].Width = 100;
			DataGridView5.Columns[0].Frozen = true;
			DataGridView5.Columns[1].Frozen = true;
			int num5 = 15 + DataGridView6.RowCount;
			while (true)
			{
				int num6 = num5;
				int num4 = 40;
				if (num6 > num4)
				{
					break;
				}
				DataGridView5.Columns[num5].Visible = true;
				num5++;
			}
			long num7 = -1L;
			double num8 = 0.0;
			double num9 = 0.0;
			double[] array = new double[41];
			int num10 = 0;
			GeneralValidation generalValidation = new GeneralValidation();
			if (!generalValidation.VdateEqual(Conversions.ToDate(mtxtDateFrom.Text.ToString())))
			{
				num10 = 1;
			}
			int num11 = DataGridView1.RowCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num4 = num11;
				if (num13 > num4)
				{
					break;
				}
				num7++;
				double num14 = 0.0;
				double num15 = 0.0;
				double num16 = 0.0;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num7].Cells[2].Value = "Opening";
				DataGridView4.Rows[(int)num7].Cells[3].Value = "";
				DataGridView4.Rows[(int)num7].Cells[0].Value = DataGridView1.Rows[num12].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num7].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num12].Cells[9].Value);
				DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num14);
				DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num14);
				DataGridView4.Rows[(int)num7].Cells[37].Value = "O";
				DataGridView4.Rows[(int)num7].Cells[41].Value = "O";
				int num17 = DataGridView2.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num12].Cells[1].Value, DataGridView2.Rows[num18].Cells[0].Value, false))
					{
						int num20 = DataGridView6.RowCount - 1;
						int num21 = 0;
						while (true)
						{
							int num22 = num21;
							num4 = num20;
							if (num22 > num4)
							{
								break;
							}
							DataGridView4.Rows[(int)num7].Cells[num21 + 5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[num21 + 2].Value));
							num21++;
						}
						DataGridView4.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[23].Value));
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value)) >= 0.0)
						{
							DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value));
							num15 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value));
						}
						else
						{
							DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value));
							num16 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value));
						}
						DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value));
						DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value));
						num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[24].Value));
					}
					num18++;
				}
				int num23 = DataGridView3.RowCount - 1;
				int num24 = 0;
				while (true)
				{
					int num25 = num24;
					num4 = num23;
					if (num25 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num12].Cells[1].Value, DataGridView3.Rows[num24].Cells[0].Value, false))
					{
						num7++;
						DataGridView4.Rows.Add();
						DataGridView4.Rows[(int)num7].Cells[2].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString() + "-" + DataGridView3.Rows[num24].Cells[3].Value.ToString();
						DataGridView4.Rows[(int)num7].Cells[41].Value = "T";
						DataGridView4.Rows[(int)num7].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[2].Value);
						DataGridView4.Rows[(int)num7].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[3].Value);
						DataGridView4.Rows[(int)num7].Cells[3].Value = DataGridView3.Rows[num24].Cells[4].Value.ToString().Substring(0, 10);
						DataGridView4.Rows[(int)num7].Cells[0].Value = DataGridView3.Rows[num24].Cells[1].Value.ToString().Trim();
						DataGridView4.Rows[(int)num7].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num12].Cells[9].Value);
						DataGridView4.Rows[(int)num7].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[33].Value);
						DataGridView4.Rows[(int)num7].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[2].Value);
						int num26 = DataGridView6.RowCount - 1;
						int num27 = 0;
						while (true)
						{
							int num28 = num27;
							num4 = num26;
							if (num28 > num4)
							{
								break;
							}
							DataGridView4.Rows[(int)num7].Cells[5 + num27].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[num27 + 5].Value));
							num27++;
						}
						DataGridView4.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[26].Value));
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value)) >= 0.0)
						{
							DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
							num15 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
						}
						else
						{
							DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
							num16 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
						}
						DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num14) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
						DataGridView4.Rows[(int)num7].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
						DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num14) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
						num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[27].Value));
						DataGridView4.Rows[(int)num7].Cells[9 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[30].Value);
						DataGridView4.Rows[(int)num7].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[31].Value);
						DataGridView4.Rows[(int)num7].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[32].Value);
						DataGridView4.Rows[(int)num7].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[34].Value);
						DataGridView4.Rows[(int)num7].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[35].Value);
						DataGridView4.Rows[(int)num7].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num24].Cells[36].Value);
						DateTime dateTime = Conversions.ToDate(DataGridView3.Rows[num24].Cells[4].Value);
						DataGridView4.Rows[(int)num7].Cells[16 + DataGridView6.RowCount].Value = dateTime;
					}
					num24++;
				}
				int num29 = DataGridView9.RowCount - 1;
				int num30 = 0;
				while (true)
				{
					int num31 = num30;
					num4 = num29;
					if (num31 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num12].Cells[1].Value, DataGridView9.Rows[num30].Cells[0].Value, false))
					{
						num7++;
						DataGridView4.Rows.Add();
						DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = num15;
						DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = num16;
						DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num30].Cells[24].Value));
						int num32 = DataGridView6.RowCount - 1;
						int num33 = 0;
						while (true)
						{
							int num34 = num33;
							num4 = num32;
							if (num34 > num4)
							{
								break;
							}
							DataGridView4.Rows[(int)num7].Cells[num33 + 5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num30].Cells[num33 + 2].Value));
							num33++;
						}
						DataGridView4.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num30].Cells[23].Value));
						DataGridView4.Rows[(int)num7].Cells[40].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num30].Cells[24].Value));
						DataGridView4.Rows[(int)num7].Cells[2].Value = "Closing";
						DataGridView4.Rows[(int)num7].Cells[0].Value = DataGridView9.Rows[num12].Cells[1].Value.ToString().Trim();
						DataGridView4.Rows[(int)num7].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num12].Cells[9].Value);
						DataGridView4.Rows[(int)num7].Cells[37].Value = "C";
						DataGridView4.Rows[(int)num7].Cells[41].Value = "C";
					}
					num30++;
				}
				num12++;
			}
			int num35 = DataGridView4.RowCount - 1;
			int num36 = 0;
			while (true)
			{
				int num37 = num36;
				int num4 = num35;
				if (num37 > num4)
				{
					break;
				}
				DataGridView5.Rows.Add();
				int num38 = 0;
				int num39;
				do
				{
					DataGridView5.Rows[num36].Cells[num38].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num36].Cells[num38].Value);
					num38++;
					num39 = num38;
					num4 = 43;
				}
				while (num39 <= num4);
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num36].Cells[37].Value, (object)"O", false))
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Regular);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num36].Cells[37].Value, (object)"C", false))
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
				}
				num36++;
			}
			DataGridView5.Columns[4].Visible = true;
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void chkReceiptBifurcation_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	public DataSet PrintBOAmr()
	{
		//IL_1f31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea7: Expected O, but got Unknown
		//IL_1ea7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eae: Expected O, but got Unknown
		checked
		{
			if (Operators.CompareString(lblBOA.Text, "BOA", false) == 0)
			{
				mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
				mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
				lblMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
				lblMemNameFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[14].Value);
				lblMemIdFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[0].Value);
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
				lblMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
				lblMemNameTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[14].Value);
				lblMemIdTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[0].Value);
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
				if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
				{
					chkReceiptBifurcation.Checked = false;
					chkReceiptBifurcation.Visible = false;
				}
				else
				{
					chkReceiptBifurcation.Checked = true;
					chkReceiptBifurcation.Visible = true;
				}
				if (chkReceiptBifurcation.Checked)
				{
					GetFillGridBif();
				}
				else
				{
					GetFillGrid();
				}
			}
			DataGridView7.ReadOnly = true;
			DataGridView7.RowHeadersVisible = false;
			DataGridView7.AllowUserToAddRows = false;
			DataGridView7.RowCount = 0;
			DataGridView7.ColumnCount = 46;
			int num = DataGridView4.RowCount - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView7.Rows.Add();
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[0].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[1].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[39].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[45].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[40].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[46].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[41].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[47].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[48].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[49].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[44].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[50].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[51].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[2].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[3].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[37].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[9].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView4.Rows[num2].Cells[4].Value, (object)" "), DataGridView4.Rows[num2].Cells[9 + DataGridView6.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[10 + DataGridView6.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[11 + DataGridView6.RowCount].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[10].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView4.Rows[num2].Cells[12 + DataGridView6.RowCount].Value, (object)" "), DataGridView4.Rows[num2].Cells[13 + DataGridView6.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[14 + DataGridView6.RowCount].Value);
				int num5 = DataGridView6.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[11 + num6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5 + num6].Value));
					num6++;
				}
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[11 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5 + DataGridView6.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[12 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6 + DataGridView6.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[13 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[7 + DataGridView6.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[14 + DataGridView6.RowCount].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[8 + DataGridView6.RowCount].Value)), 2);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[37].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[38].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[44].Value);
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
			DataGridView7.Columns[38].Name = "C39";
			DataGridView7.Columns[39].Name = "C40";
			DataGridView7.Columns[40].Name = "C41";
			DataGridView7.Columns[41].Name = "C42";
			DataGridView7.Columns[42].Name = "C60";
			DataGridView7.Columns[43].Name = "C61";
			DataGridView7.Columns[44].Name = "C62";
			DataGridView7.Columns[45].Name = "C63";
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
			dataTable2.Columns.Add("C60");
			dataTable2.Columns.Add("C61");
			dataTable2.Columns.Add("C62");
			dataTable2.Columns.Add("C63");
			dataTable2 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView7.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C41"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C42"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value));
			}
			string text = "Member Register from ";
			ReportDocument val = default(ReportDocument);
			if (!chkReceiptBifurcation.Checked)
			{
				if (rb14.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister14head();
				}
				if (rb21.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister21head();
				}
			}
			else
			{
				if (rb14.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister14headBif();
				}
				if (rb21.Checked)
				{
					val = (ReportDocument)(object)new CReportMemberRegister21headBif();
				}
			}
			val.SetDataSource(dataTable);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
			val.SetParameterValue("P1", (object)cmbPageBreak.Text.Trim());
			val.SetParameterValue("P2", (object)cmbBldg.Text.Trim());
			int[] array = new int[28];
			int num8 = 1;
			int num9;
			do
			{
				val.SetParameterValue("H" + num8.ToString().Trim() + "", (object)"");
				array[num8] = 0;
				num8++;
				num9 = num8;
				num4 = 27;
			}
			while (num9 <= num4);
			int num10 = DataGridView6.RowCount - 1;
			int num11 = 0;
			while (true)
			{
				int num12 = num11;
				num4 = num10;
				if (num12 > num4)
				{
					break;
				}
				val.SetParameterValue("H" + Conversion.Val((object)(num11 + 1)).ToString().Trim() + "", RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num11].Cells[3].Value));
				num11++;
			}
			val.SetParameterValue("H" + Conversion.Val((object)(1 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Interest");
			val.SetParameterValue("H" + Conversion.Val((object)(2 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Debit");
			val.SetParameterValue("H" + Conversion.Val((object)(3 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Credit");
			val.SetParameterValue("H" + Conversion.Val((object)(4 + DataGridView6.RowCount)).ToString().Trim() + "", (object)"Balance");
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
}
