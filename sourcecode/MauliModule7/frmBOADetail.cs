using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmBOADetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtSrNo")]
	private TextBox _txtSrNo;

	[AccessedThroughProperty("lblNo1")]
	private Label _lblNo1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("cmbReportName")]
	private ComboBox _cmbReportName;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtReportTitle")]
	private TextBox _txtReportTitle;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpIE")]
	private GroupBox _grpIE;

	[AccessedThroughProperty("txtEndYear")]
	private TextBox _txtEndYear;

	[AccessedThroughProperty("txtStartYear")]
	private TextBox _txtStartYear;

	[AccessedThroughProperty("chkHeaderDate")]
	private CheckBox _chkHeaderDate;

	[AccessedThroughProperty("chkPrintFooter")]
	private CheckBox _chkPrintFooter;

	[AccessedThroughProperty("grpRP")]
	private GroupBox _grpRP;

	[AccessedThroughProperty("txtFooter2")]
	private TextBox _txtFooter2;

	[AccessedThroughProperty("txtFooter1")]
	private TextBox _txtFooter1;

	[AccessedThroughProperty("chkSignPrint")]
	private CheckBox _chkSignPrint;

	[AccessedThroughProperty("grptb")]
	private GroupBox _grptb;

	[AccessedThroughProperty("cmbZeroBalance")]
	private ComboBox _cmbZeroBalance;

	[AccessedThroughProperty("cmbIndex")]
	private ComboBox _cmbIndex;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("grpCB")]
	private GroupBox _grpCB;

	[AccessedThroughProperty("txtAccCodeFrom")]
	private TextBox _txtAccCodeFrom;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("cmbNarrationType")]
	private ComboBox _cmbNarrationType;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbMonthlyBreak")]
	private ComboBox _cmbMonthlyBreak;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("cmbBalance")]
	private ComboBox _cmbBalance;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("grpLE")]
	private GroupBox _grpLE;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("cmbPVDetail")]
	private ComboBox _cmbPVDetail;

	[AccessedThroughProperty("cmbBlank")]
	private ComboBox _cmbBlank;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("cmbJVDetail")]
	private ComboBox _cmbJVDetail;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("cmbBillingSummary")]
	private ComboBox _cmbBillingSummary;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("cmbLedNarType")]
	private ComboBox _cmbLedNarType;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("cmbledNarration")]
	private ComboBox _cmbledNarration;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("cmbLedMBreak")]
	private ComboBox _cmbLedMBreak;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("cmbLedBaleachtran")]
	private ComboBox _cmbLedBaleachtran;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("grpMemAc")]
	private GroupBox _grpMemAc;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("cmbBldg")]
	private ComboBox _cmbBldg;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("cmbShowCashBank")]
	private ComboBox _cmbShowCashBank;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("cmbMemacNarration")]
	private ComboBox _cmbMemacNarration;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("cmbMemacReptype")]
	private ComboBox _cmbMemacReptype;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("cmbMemacNewpage")]
	private ComboBox _cmbMemacNewpage;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("grpMemReg")]
	private GroupBox _grpMemReg;

	[AccessedThroughProperty("cmbMemRegBldg")]
	private ComboBox _cmbMemRegBldg;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("rb21")]
	private RadioButton _rb21;

	[AccessedThroughProperty("rb14")]
	private RadioButton _rb14;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("cmbPageBreak")]
	private ComboBox _cmbPageBreak;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("cmbMemregNarration")]
	private ComboBox _cmbMemregNarration;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("chkReceiptBifurcation")]
	private CheckBox _chkReceiptBifurcation;

	[AccessedThroughProperty("grpMemOs")]
	private GroupBox _grpMemOs;

	[AccessedThroughProperty("chkShowBifurcation")]
	private CheckBox _chkShowBifurcation;

	[AccessedThroughProperty("cmbListType")]
	private ComboBox _cmbListType;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("cmbMemOsZero")]
	private ComboBox _cmbMemOsZero;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("ChkShowLine")]
	private CheckBox _ChkShowLine;

	[AccessedThroughProperty("cmbMemOsType")]
	private ComboBox _cmbMemOsType;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("grpBillRegister")]
	private GroupBox _grpBillRegister;

	[AccessedThroughProperty("cmbShowGrid")]
	private ComboBox _cmbShowGrid;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("cmbArea")]
	private ComboBox _cmbArea;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("cmbVertical")]
	private ComboBox _cmbVertical;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("cmbBillRegNarration")]
	private ComboBox _cmbBillRegNarration;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("cmbShowName")]
	private ComboBox _cmbShowName;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("cmbShowArrears")]
	private ComboBox _cmbShowArrears;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("chkArrBifurcation")]
	private CheckBox _chkArrBifurcation;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("cmbSortType")]
	private ComboBox _cmbSortType;

	[AccessedThroughProperty("grpMemRecReg")]
	private GroupBox _grpMemRecReg;

	[AccessedThroughProperty("cmbRecRegSort")]
	private ComboBox _cmbRecRegSort;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("cmbRecRegNarration")]
	private ComboBox _cmbRecRegNarration;

	[AccessedThroughProperty("lblAccCodeFrom")]
	private Label _lblAccCodeFrom;

	[AccessedThroughProperty("lblAccIdFrom")]
	private Label _lblAccIdFrom;

	[AccessedThroughProperty("cmbLedtype")]
	private ComboBox _cmbLedtype;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("lblID")]
	private Label _lblID;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpBankReco")]
	private GroupBox _grpBankReco;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("cmbBrNarration")]
	private ComboBox _cmbBrNarration;

	[AccessedThroughProperty("cmbRecRegType")]
	private ComboBox _cmbRecRegType;

	internal virtual TextBox txtSrNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSrNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSrNo = value;
		}
	}

	internal virtual Label lblNo1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNo1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNo1 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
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

	internal virtual ComboBox cmbReportName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbReportName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbReportName_SelectedIndexChanged;
			if (_cmbReportName != null)
			{
				_cmbReportName.SelectedIndexChanged -= value2;
			}
			_cmbReportName = value;
			if (_cmbReportName != null)
			{
				_cmbReportName.SelectedIndexChanged += value2;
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
			_Button2 = value;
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

	internal virtual TextBox txtReportTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReportTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReportTitle = value;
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

	internal virtual GroupBox grpIE
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpIE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpIE = value;
		}
	}

	internal virtual TextBox txtEndYear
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

	internal virtual TextBox txtStartYear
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

	internal virtual CheckBox chkHeaderDate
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

	internal virtual CheckBox chkPrintFooter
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

	internal virtual GroupBox grpRP
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpRP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpRP = value;
		}
	}

	internal virtual TextBox txtFooter2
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

	internal virtual TextBox txtFooter1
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

	internal virtual CheckBox chkSignPrint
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

	internal virtual GroupBox grptb
	{
		[DebuggerNonUserCode]
		get
		{
			return _grptb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grptb = value;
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
			_cmbZeroBalance = value;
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
			_cmbType = value;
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

	internal virtual GroupBox grpCB
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCB = value;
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
			if (_txtAccCodeFrom != null)
			{
				_txtAccCodeFrom.Validated -= value2;
			}
			_txtAccCodeFrom = value;
			if (_txtAccCodeFrom != null)
			{
				_txtAccCodeFrom.Validated += value2;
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

	internal virtual GroupBox grpLE
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLE = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual ComboBox cmbPVDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPVDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPVDetail = value;
		}
	}

	internal virtual ComboBox cmbBlank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBlank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBlank = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual ComboBox cmbJVDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbJVDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbJVDetail = value;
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

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual ComboBox cmbLedNarType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLedNarType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLedNarType = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual ComboBox cmbledNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbledNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbledNarration = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual ComboBox cmbLedMBreak
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLedMBreak;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLedMBreak = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual ComboBox cmbLedBaleachtran
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLedBaleachtran;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLedBaleachtran = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual GroupBox grpMemAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemAc = value;
		}
	}

	internal virtual ComboBox cmbZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbZero = value;
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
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

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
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
			_cmbShowCashBank = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual ComboBox cmbMemacNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemacNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemacNarration = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual ComboBox cmbMemacReptype
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemacReptype;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemacReptype = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual ComboBox cmbMemacNewpage
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemacNewpage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemacNewpage = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual GroupBox grpMemReg
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemReg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemReg = value;
		}
	}

	internal virtual ComboBox cmbMemRegBldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemRegBldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemRegBldg = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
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

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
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

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual ComboBox cmbMemregNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemregNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemregNarration = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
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
			_chkReceiptBifurcation = value;
		}
	}

	internal virtual GroupBox grpMemOs
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemOs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemOs = value;
		}
	}

	internal virtual CheckBox chkShowBifurcation
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowBifurcation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowBifurcation = value;
		}
	}

	internal virtual ComboBox cmbListType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbListType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbListType = value;
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual ComboBox cmbMemOsZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemOsZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemOsZero = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual CheckBox ChkShowLine
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkShowLine;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkShowLine = value;
		}
	}

	internal virtual ComboBox cmbMemOsType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemOsType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemOsType = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual GroupBox grpBillRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBillRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBillRegister = value;
		}
	}

	internal virtual ComboBox cmbShowGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShowGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShowGrid = value;
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual ComboBox cmbArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbArea = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual ComboBox cmbVertical
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbVertical;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbVertical = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual ComboBox cmbBillRegNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBillRegNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBillRegNarration = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual ComboBox cmbShowName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShowName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShowName = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual ComboBox cmbShowArrears
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShowArrears;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShowArrears = value;
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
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

	internal virtual Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual CheckBox chkArrBifurcation
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkArrBifurcation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkArrBifurcation = value;
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual ComboBox cmbSortType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSortType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSortType = value;
		}
	}

	internal virtual GroupBox grpMemRecReg
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemRecReg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemRecReg = value;
		}
	}

	internal virtual ComboBox cmbRecRegSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRecRegSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbRecRegSort = value;
		}
	}

	internal virtual Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual ComboBox cmbRecRegNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRecRegNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbRecRegNarration = value;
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

	internal virtual ComboBox cmbLedtype
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLedtype;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLedtype = value;
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
		}
	}

	internal virtual Label lblID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblID = value;
		}
	}

	internal virtual ComboBox cmbSubTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSubTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSubTranType = value;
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

	internal virtual GroupBox grpBankReco
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBankReco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBankReco = value;
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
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
			_cmbCashbank = value;
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual ComboBox cmbBrNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBrNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBrNarration = value;
		}
	}

	internal virtual ComboBox cmbRecRegType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRecRegType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbRecRegType = value;
		}
	}

	[DebuggerNonUserCode]
	public frmBOADetail()
	{
		base.KeyDown += frmBOADetail_KeyDown;
		base.Load += frmBOADetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmBOADetail));
		this.txtSrNo = new System.Windows.Forms.TextBox();
		this.lblNo1 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.chkReceiptBifurcation = new System.Windows.Forms.CheckBox();
		this.lblID = new System.Windows.Forms.Label();
		this.lblAccIdFrom = new System.Windows.Forms.Label();
		this.lblAccCodeFrom = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.cmbReportName = new System.Windows.Forms.ComboBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtReportTitle = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.grpIE = new System.Windows.Forms.GroupBox();
		this.txtEndYear = new System.Windows.Forms.TextBox();
		this.txtStartYear = new System.Windows.Forms.TextBox();
		this.chkHeaderDate = new System.Windows.Forms.CheckBox();
		this.chkPrintFooter = new System.Windows.Forms.CheckBox();
		this.grpRP = new System.Windows.Forms.GroupBox();
		this.txtFooter2 = new System.Windows.Forms.TextBox();
		this.txtFooter1 = new System.Windows.Forms.TextBox();
		this.chkSignPrint = new System.Windows.Forms.CheckBox();
		this.grptb = new System.Windows.Forms.GroupBox();
		this.cmbZeroBalance = new System.Windows.Forms.ComboBox();
		this.cmbIndex = new System.Windows.Forms.ComboBox();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.grpCB = new System.Windows.Forms.GroupBox();
		this.cmbNarrationType = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.cmbMonthlyBreak = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.cmbBalance = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtAccCodeFrom = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.grpLE = new System.Windows.Forms.GroupBox();
		this.cmbLedtype = new System.Windows.Forms.ComboBox();
		this.Label41 = new System.Windows.Forms.Label();
		this.cmbLedNarType = new System.Windows.Forms.ComboBox();
		this.chkShowBifurcation = new System.Windows.Forms.CheckBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.cmbledNarration = new System.Windows.Forms.ComboBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.cmbLedMBreak = new System.Windows.Forms.ComboBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.cmbLedBaleachtran = new System.Windows.Forms.ComboBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.cmbPVDetail = new System.Windows.Forms.ComboBox();
		this.cmbBlank = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.cmbJVDetail = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.cmbBillingSummary = new System.Windows.Forms.ComboBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.grpMemAc = new System.Windows.Forms.GroupBox();
		this.cmbBldg = new System.Windows.Forms.ComboBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.cmbShowCashBank = new System.Windows.Forms.ComboBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.cmbMemacNarration = new System.Windows.Forms.ComboBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.cmbMemacReptype = new System.Windows.Forms.ComboBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.cmbMemacNewpage = new System.Windows.Forms.ComboBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.grpMemReg = new System.Windows.Forms.GroupBox();
		this.cmbMemRegBldg = new System.Windows.Forms.ComboBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.rb21 = new System.Windows.Forms.RadioButton();
		this.rb14 = new System.Windows.Forms.RadioButton();
		this.Label25 = new System.Windows.Forms.Label();
		this.cmbPageBreak = new System.Windows.Forms.ComboBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.cmbMemregNarration = new System.Windows.Forms.ComboBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.grpMemOs = new System.Windows.Forms.GroupBox();
		this.ChkShowLine = new System.Windows.Forms.CheckBox();
		this.cmbMemOsType = new System.Windows.Forms.ComboBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.cmbListType = new System.Windows.Forms.ComboBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.cmbMemOsZero = new System.Windows.Forms.ComboBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.grpBillRegister = new System.Windows.Forms.GroupBox();
		this.chkArrBifurcation = new System.Windows.Forms.CheckBox();
		this.Label38 = new System.Windows.Forms.Label();
		this.cmbSortType = new System.Windows.Forms.ComboBox();
		this.cmbShowGrid = new System.Windows.Forms.ComboBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.cmbArea = new System.Windows.Forms.ComboBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.cmbVertical = new System.Windows.Forms.ComboBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.cmbBillRegNarration = new System.Windows.Forms.ComboBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.cmbShowName = new System.Windows.Forms.ComboBox();
		this.Label35 = new System.Windows.Forms.Label();
		this.cmbShowArrears = new System.Windows.Forms.ComboBox();
		this.Label36 = new System.Windows.Forms.Label();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.Label37 = new System.Windows.Forms.Label();
		this.grpMemRecReg = new System.Windows.Forms.GroupBox();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.Label40 = new System.Windows.Forms.Label();
		this.cmbRecRegNarration = new System.Windows.Forms.ComboBox();
		this.cmbRecRegSort = new System.Windows.Forms.ComboBox();
		this.Label39 = new System.Windows.Forms.Label();
		this.grpBankReco = new System.Windows.Forms.GroupBox();
		this.Label43 = new System.Windows.Forms.Label();
		this.cmbBrNarration = new System.Windows.Forms.ComboBox();
		this.Label42 = new System.Windows.Forms.Label();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.cmbRecRegType = new System.Windows.Forms.ComboBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpIE.SuspendLayout();
		this.grpRP.SuspendLayout();
		this.grptb.SuspendLayout();
		this.grpCB.SuspendLayout();
		this.grpLE.SuspendLayout();
		this.grpMemAc.SuspendLayout();
		this.grpMemReg.SuspendLayout();
		this.grpMemOs.SuspendLayout();
		this.grpBillRegister.SuspendLayout();
		this.grpMemRecReg.SuspendLayout();
		this.grpBankReco.SuspendLayout();
		this.SuspendLayout();
		this.txtSrNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSrNo;
		System.Drawing.Point location = new System.Drawing.Point(152, 42);
		textBox.Location = location;
		this.txtSrNo.MaxLength = 7;
		this.txtSrNo.Name = "txtSrNo";
		System.Windows.Forms.TextBox textBox2 = this.txtSrNo;
		System.Drawing.Size size = new System.Drawing.Size(319, 22);
		textBox2.Size = size;
		this.txtSrNo.TabIndex = 0;
		this.txtSrNo.Text = "0";
		this.lblNo1.AutoSize = true;
		this.lblNo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblNo1;
		location = new System.Drawing.Point(108, 45);
		label.Location = location;
		this.lblNo1.Name = "lblNo1";
		System.Windows.Forms.Label label2 = this.lblNo1;
		size = new System.Drawing.Size(45, 16);
		label2.Size = size;
		this.lblNo1.TabIndex = 4;
		this.lblNo1.Text = "Sr.No.";
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(309, 503);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 17;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(185, 503);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 16;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		location = new System.Drawing.Point(9, 72);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(12, 17);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 66;
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.chkReceiptBifurcation);
		this.grpVisible.Controls.Add(this.lblID);
		this.grpVisible.Controls.Add(this.lblAccIdFrom);
		this.grpVisible.Controls.Add(this.lblAccCodeFrom);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(12, 371);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(29, 103);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 71;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView3;
		location = new System.Drawing.Point(8, 43);
		dataGridView3.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView3;
		size = new System.Drawing.Size(12, 17);
		dataGridView4.Size = size;
		this.DataGridView3.TabIndex = 72;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblType;
		location = new System.Drawing.Point(8, 45);
		label3.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label4 = this.lblType;
		size = new System.Drawing.Size(10, 13);
		label4.Size = size;
		this.lblType.TabIndex = 71;
		this.lblType.Text = " ";
		this.chkReceiptBifurcation.AutoSize = true;
		this.chkReceiptBifurcation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkReceiptBifurcation;
		location = new System.Drawing.Point(-26, 41);
		checkBox.Location = location;
		this.chkReceiptBifurcation.Name = "chkReceiptBifurcation";
		System.Windows.Forms.CheckBox checkBox2 = this.chkReceiptBifurcation;
		size = new System.Drawing.Size(146, 17);
		checkBox2.Size = size;
		this.chkReceiptBifurcation.TabIndex = 56;
		this.chkReceiptBifurcation.Text = "Show Receipt Bifurcation";
		this.chkReceiptBifurcation.UseVisualStyleBackColor = true;
		this.lblID.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblID;
		location = new System.Drawing.Point(14, 53);
		label5.Location = location;
		this.lblID.Name = "lblID";
		System.Windows.Forms.Label label6 = this.lblID;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.lblID.TabIndex = 70;
		this.lblID.Text = "0";
		this.lblAccIdFrom.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblAccIdFrom;
		location = new System.Drawing.Point(6, 45);
		label7.Location = location;
		this.lblAccIdFrom.Name = "lblAccIdFrom";
		System.Windows.Forms.Label label8 = this.lblAccIdFrom;
		size = new System.Drawing.Size(16, 13);
		label8.Size = size;
		this.lblAccIdFrom.TabIndex = 69;
		this.lblAccIdFrom.Text = "Id";
		this.lblAccCodeFrom.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblAccCodeFrom;
		location = new System.Drawing.Point(-13, 45);
		label9.Location = location;
		this.lblAccCodeFrom.Name = "lblAccCodeFrom";
		System.Windows.Forms.Label label10 = this.lblAccCodeFrom;
		size = new System.Drawing.Size(55, 13);
		label10.Size = size;
		this.lblAccCodeFrom.TabIndex = 68;
		this.lblAccCodeFrom.Text = "CodeFrom";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView1;
		location = new System.Drawing.Point(11, 26);
		dataGridView5.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView1;
		size = new System.Drawing.Size(12, 17);
		dataGridView6.Size = size;
		this.DataGridView1.TabIndex = 67;
		this.cmbReportName.DisplayMember = "1";
		this.cmbReportName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbReportName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbReportName.FormattingEnabled = true;
		this.cmbReportName.Items.AddRange(new object[20]
		{
			"Income & Expenditure", "Balance Sheet", "Receipt & Payment", "Trial Balance", "Cash /Bank Book", "Ledger", "Member A/c", "Member Register", "Outstanding List", "Bill Register",
			"Debit Note Register", "Credit Note Register", "Member Receipt Register", "Adjustment Register", "Member JV Register", "JV Register", "RV Register", "PV Register", "CONTRA Register", "Bank Reco"
		});
		System.Windows.Forms.ComboBox comboBox = this.cmbReportName;
		location = new System.Drawing.Point(152, 12);
		comboBox.Location = location;
		this.cmbReportName.Name = "cmbReportName";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbReportName;
		size = new System.Drawing.Size(319, 24);
		comboBox2.Size = size;
		this.cmbReportName.TabIndex = 6;
		this.cmbReportName.ValueMember = "1";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(375, 504);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button6.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(21, 15);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(125, 16);
		label12.Size = size;
		this.Label1.TabIndex = 85;
		this.Label1.Text = "Select Report Type";
		this.txtReportTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtReportTitle;
		location = new System.Drawing.Point(152, 70);
		textBox3.Location = location;
		this.txtReportTitle.MaxLength = 80;
		this.txtReportTitle.Name = "txtReportTitle";
		System.Windows.Forms.TextBox textBox4 = this.txtReportTitle;
		size = new System.Drawing.Size(319, 22);
		textBox4.Size = size;
		this.txtReportTitle.TabIndex = 86;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(68, 73);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(78, 16);
		label14.Size = size;
		this.Label2.TabIndex = 87;
		this.Label2.Text = "Report Title";
		this.grpIE.Controls.Add(this.txtEndYear);
		this.grpIE.Controls.Add(this.txtStartYear);
		this.grpIE.Controls.Add(this.chkHeaderDate);
		this.grpIE.Controls.Add(this.chkPrintFooter);
		System.Windows.Forms.GroupBox groupBox3 = this.grpIE;
		location = new System.Drawing.Point(71, 98);
		groupBox3.Location = location;
		this.grpIE.Name = "grpIE";
		System.Windows.Forms.GroupBox groupBox4 = this.grpIE;
		size = new System.Drawing.Size(407, 40);
		groupBox4.Size = size;
		this.grpIE.TabIndex = 90;
		this.grpIE.TabStop = false;
		System.Windows.Forms.TextBox textBox5 = this.txtEndYear;
		location = new System.Drawing.Point(219, 9);
		textBox5.Location = location;
		this.txtEndYear.MaxLength = 80;
		this.txtEndYear.Name = "txtEndYear";
		System.Windows.Forms.TextBox textBox6 = this.txtEndYear;
		size = new System.Drawing.Size(81, 20);
		textBox6.Size = size;
		this.txtEndYear.TabIndex = 92;
		System.Windows.Forms.TextBox textBox7 = this.txtStartYear;
		location = new System.Drawing.Point(132, 9);
		textBox7.Location = location;
		this.txtStartYear.MaxLength = 80;
		this.txtStartYear.Name = "txtStartYear";
		System.Windows.Forms.TextBox textBox8 = this.txtStartYear;
		size = new System.Drawing.Size(81, 20);
		textBox8.Size = size;
		this.txtStartYear.TabIndex = 91;
		this.chkHeaderDate.AutoSize = true;
		this.chkHeaderDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHeaderDate;
		location = new System.Drawing.Point(13, 12);
		checkBox3.Location = location;
		this.chkHeaderDate.Name = "chkHeaderDate";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHeaderDate;
		size = new System.Drawing.Size(113, 17);
		checkBox4.Size = size;
		this.chkHeaderDate.TabIndex = 90;
		this.chkHeaderDate.Text = "Show Date in Title";
		this.chkHeaderDate.UseVisualStyleBackColor = true;
		this.chkPrintFooter.AutoSize = true;
		this.chkPrintFooter.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkPrintFooter;
		location = new System.Drawing.Point(304, 11);
		checkBox5.Location = location;
		this.chkPrintFooter.Name = "chkPrintFooter";
		System.Windows.Forms.CheckBox checkBox6 = this.chkPrintFooter;
		size = new System.Drawing.Size(80, 17);
		checkBox6.Size = size;
		this.chkPrintFooter.TabIndex = 89;
		this.chkPrintFooter.Text = "Print Footer";
		this.chkPrintFooter.UseVisualStyleBackColor = true;
		this.grpRP.Controls.Add(this.txtFooter2);
		this.grpRP.Controls.Add(this.txtFooter1);
		this.grpRP.Controls.Add(this.chkSignPrint);
		System.Windows.Forms.GroupBox groupBox5 = this.grpRP;
		location = new System.Drawing.Point(71, 138);
		groupBox5.Location = location;
		this.grpRP.Name = "grpRP";
		System.Windows.Forms.GroupBox groupBox6 = this.grpRP;
		size = new System.Drawing.Size(407, 75);
		groupBox6.Size = size;
		this.grpRP.TabIndex = 91;
		this.grpRP.TabStop = false;
		System.Windows.Forms.TextBox textBox9 = this.txtFooter2;
		location = new System.Drawing.Point(132, 44);
		textBox9.Location = location;
		this.txtFooter2.Name = "txtFooter2";
		System.Windows.Forms.TextBox textBox10 = this.txtFooter2;
		size = new System.Drawing.Size(197, 20);
		textBox10.Size = size;
		this.txtFooter2.TabIndex = 10;
		System.Windows.Forms.TextBox textBox11 = this.txtFooter1;
		location = new System.Drawing.Point(132, 18);
		textBox11.Location = location;
		this.txtFooter1.Name = "txtFooter1";
		System.Windows.Forms.TextBox textBox12 = this.txtFooter1;
		size = new System.Drawing.Size(197, 20);
		textBox12.Size = size;
		this.txtFooter1.TabIndex = 9;
		this.chkSignPrint.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkSignPrint;
		location = new System.Drawing.Point(17, 20);
		checkBox7.Location = location;
		this.chkSignPrint.Name = "chkSignPrint";
		System.Windows.Forms.CheckBox checkBox8 = this.chkSignPrint;
		size = new System.Drawing.Size(104, 17);
		checkBox8.Size = size;
		this.chkSignPrint.TabIndex = 8;
		this.chkSignPrint.Text = "Print Footer Sign";
		this.chkSignPrint.UseVisualStyleBackColor = true;
		this.grptb.Controls.Add(this.cmbZeroBalance);
		this.grptb.Controls.Add(this.cmbIndex);
		this.grptb.Controls.Add(this.cmbType);
		this.grptb.Controls.Add(this.Label3);
		this.grptb.Controls.Add(this.Label5);
		this.grptb.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox7 = this.grptb;
		location = new System.Drawing.Point(71, 215);
		groupBox7.Location = location;
		this.grptb.Name = "grptb";
		System.Windows.Forms.GroupBox groupBox8 = this.grptb;
		size = new System.Drawing.Size(407, 83);
		groupBox8.Size = size;
		this.grptb.TabIndex = 92;
		this.grptb.TabStop = false;
		this.cmbZeroBalance.FormattingEnabled = true;
		this.cmbZeroBalance.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbZeroBalance;
		location = new System.Drawing.Point(141, 49);
		comboBox3.Location = location;
		this.cmbZeroBalance.Name = "cmbZeroBalance";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbZeroBalance;
		size = new System.Drawing.Size(78, 21);
		comboBox4.Size = size;
		this.cmbZeroBalance.TabIndex = 3;
		this.cmbZeroBalance.Text = "No";
		this.cmbIndex.FormattingEnabled = true;
		this.cmbIndex.Items.AddRange(new object[2] { "Codewise", "Groupwise" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbIndex;
		location = new System.Drawing.Point(263, 22);
		comboBox5.Location = location;
		this.cmbIndex.Name = "cmbIndex";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbIndex;
		size = new System.Drawing.Size(121, 21);
		comboBox6.Size = size;
		this.cmbIndex.TabIndex = 2;
		this.cmbIndex.Text = "Codewise";
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[2] { "Closing", "Period" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbType;
		location = new System.Drawing.Point(98, 22);
		comboBox7.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbType;
		size = new System.Drawing.Size(121, 21);
		comboBox8.Size = size;
		this.cmbType.TabIndex = 1;
		this.cmbType.Text = "Closing";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(225, 25);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(31, 13);
		label16.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Text = "Type";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label5;
		location = new System.Drawing.Point(23, 25);
		label17.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label18 = this.Label5;
		size = new System.Drawing.Size(69, 13);
		label18.Size = size;
		this.Label5.TabIndex = 18;
		this.Label5.Text = "Trial Balance";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label6;
		location = new System.Drawing.Point(23, 52);
		label19.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label20 = this.Label6;
		size = new System.Drawing.Size(101, 13);
		label20.Size = size;
		this.Label6.TabIndex = 22;
		this.Label6.Text = "Show Zero Balance";
		this.grpCB.Controls.Add(this.cmbNarrationType);
		this.grpCB.Controls.Add(this.Label4);
		this.grpCB.Controls.Add(this.cmbNarration);
		this.grpCB.Controls.Add(this.Label7);
		this.grpCB.Controls.Add(this.cmbMonthlyBreak);
		this.grpCB.Controls.Add(this.Label8);
		this.grpCB.Controls.Add(this.cmbBalance);
		this.grpCB.Controls.Add(this.Label9);
		this.grpCB.Controls.Add(this.txtAccCodeFrom);
		this.grpCB.Controls.Add(this.btnListFrom);
		this.grpCB.Controls.Add(this.rb4);
		this.grpCB.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox9 = this.grpCB;
		location = new System.Drawing.Point(71, 304);
		groupBox9.Location = location;
		this.grpCB.Name = "grpCB";
		System.Windows.Forms.GroupBox groupBox10 = this.grpCB;
		size = new System.Drawing.Size(407, 66);
		groupBox10.Size = size;
		this.grpCB.TabIndex = 93;
		this.grpCB.TabStop = false;
		this.cmbNarrationType.FormattingEnabled = true;
		this.cmbNarrationType.Items.AddRange(new object[3] { "Narration First", "Person Name First", "Only Person Name" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbNarrationType;
		location = new System.Drawing.Point(40, 39);
		comboBox9.Location = location;
		this.cmbNarrationType.Name = "cmbNarrationType";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbNarrationType;
		size = new System.Drawing.Size(98, 21);
		comboBox10.Size = size;
		this.cmbNarrationType.TabIndex = 58;
		this.cmbNarrationType.Text = "Narration First";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(3, 43);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(31, 13);
		label22.Size = size;
		this.Label4.TabIndex = 57;
		this.Label4.Text = "Type";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbNarration;
		location = new System.Drawing.Point(304, 13);
		comboBox11.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbNarration;
		size = new System.Drawing.Size(45, 21);
		comboBox12.Size = size;
		this.cmbNarration.TabIndex = 51;
		this.cmbNarration.Text = "No";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label7;
		location = new System.Drawing.Point(245, 16);
		label23.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label24 = this.Label7;
		size = new System.Drawing.Size(50, 13);
		label24.Size = size;
		this.Label7.TabIndex = 54;
		this.Label7.Text = "Narration";
		this.cmbMonthlyBreak.FormattingEnabled = true;
		this.cmbMonthlyBreak.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbMonthlyBreak;
		location = new System.Drawing.Point(228, 39);
		comboBox13.Location = location;
		this.cmbMonthlyBreak.Name = "cmbMonthlyBreak";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbMonthlyBreak;
		size = new System.Drawing.Size(49, 21);
		comboBox14.Size = size;
		this.cmbMonthlyBreak.TabIndex = 52;
		this.cmbMonthlyBreak.Text = "No";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label8;
		location = new System.Drawing.Point(144, 43);
		label25.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label26 = this.Label8;
		size = new System.Drawing.Size(75, 13);
		label26.Size = size;
		this.Label8.TabIndex = 55;
		this.Label8.Text = "Monthly Break";
		this.cmbBalance.FormattingEnabled = true;
		this.cmbBalance.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbBalance;
		location = new System.Drawing.Point(371, 39);
		comboBox15.Location = location;
		this.cmbBalance.Name = "cmbBalance";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbBalance;
		size = new System.Drawing.Size(37, 21);
		comboBox16.Size = size;
		this.cmbBalance.TabIndex = 53;
		this.cmbBalance.Text = "No";
		System.Windows.Forms.Label label27 = this.Label9;
		location = new System.Drawing.Point(290, 35);
		label27.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label28 = this.Label9;
		size = new System.Drawing.Size(94, 28);
		label28.Size = size;
		this.Label9.TabIndex = 56;
		this.Label9.Text = "Balance after Each Transaction";
		this.txtAccCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtAccCodeFrom;
		location = new System.Drawing.Point(129, 12);
		textBox13.Location = location;
		this.txtAccCodeFrom.Name = "txtAccCodeFrom";
		System.Windows.Forms.TextBox textBox14 = this.txtAccCodeFrom;
		size = new System.Drawing.Size(90, 22);
		textBox14.Size = size;
		this.txtAccCodeFrom.TabIndex = 5;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListFrom;
		location = new System.Drawing.Point(218, 11);
		button7.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button8 = this.btnListFrom;
		size = new System.Drawing.Size(21, 24);
		button8.Size = size;
		this.btnListFrom.TabIndex = 6;
		this.btnListFrom.Text = "&V";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(59, 12);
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
		this.grpLE.Controls.Add(this.cmbLedtype);
		this.grpLE.Controls.Add(this.Label41);
		this.grpLE.Controls.Add(this.cmbLedNarType);
		this.grpLE.Controls.Add(this.chkShowBifurcation);
		this.grpLE.Controls.Add(this.Label14);
		this.grpLE.Controls.Add(this.cmbledNarration);
		this.grpLE.Controls.Add(this.Label15);
		this.grpLE.Controls.Add(this.cmbLedMBreak);
		this.grpLE.Controls.Add(this.Label16);
		this.grpLE.Controls.Add(this.cmbLedBaleachtran);
		this.grpLE.Controls.Add(this.Label17);
		this.grpLE.Controls.Add(this.Label12);
		this.grpLE.Controls.Add(this.cmbPVDetail);
		this.grpLE.Controls.Add(this.cmbBlank);
		this.grpLE.Controls.Add(this.Label10);
		this.grpLE.Controls.Add(this.cmbJVDetail);
		this.grpLE.Controls.Add(this.Label11);
		this.grpLE.Controls.Add(this.cmbBillingSummary);
		this.grpLE.Controls.Add(this.Label13);
		System.Windows.Forms.GroupBox groupBox11 = this.grpLE;
		location = new System.Drawing.Point(71, 369);
		groupBox11.Location = location;
		this.grpLE.Name = "grpLE";
		System.Windows.Forms.GroupBox groupBox12 = this.grpLE;
		size = new System.Drawing.Size(409, 128);
		groupBox12.Size = size;
		this.grpLE.TabIndex = 94;
		this.grpLE.TabStop = false;
		this.cmbLedtype.FormattingEnabled = true;
		this.cmbLedtype.Items.AddRange(new object[2] { "Codewise", "Groupwise" });
		System.Windows.Forms.ComboBox comboBox17 = this.cmbLedtype;
		location = new System.Drawing.Point(90, 7);
		comboBox17.Location = location;
		this.cmbLedtype.Name = "cmbLedtype";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbLedtype;
		size = new System.Drawing.Size(72, 21);
		comboBox18.Size = size;
		this.cmbLedtype.TabIndex = 61;
		this.cmbLedtype.Text = "Codewise";
		this.Label41.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label41;
		location = new System.Drawing.Point(12, 10);
		label29.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label30 = this.Label41;
		size = new System.Drawing.Size(67, 13);
		label30.Size = size;
		this.Label41.TabIndex = 62;
		this.Label41.Text = "Ledger Type";
		this.cmbLedNarType.FormattingEnabled = true;
		this.cmbLedNarType.Items.AddRange(new object[3] { "Narration First", "Person Name First", "Only Person Name" });
		System.Windows.Forms.ComboBox comboBox19 = this.cmbLedNarType;
		location = new System.Drawing.Point(222, 71);
		comboBox19.Location = location;
		this.cmbLedNarType.Name = "cmbLedNarType";
		System.Windows.Forms.ComboBox comboBox20 = this.cmbLedNarType;
		size = new System.Drawing.Size(98, 21);
		comboBox20.Size = size;
		this.cmbLedNarType.TabIndex = 60;
		this.cmbLedNarType.Text = "Narration First";
		this.chkShowBifurcation.AutoSize = true;
		this.chkShowBifurcation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox9 = this.chkShowBifurcation;
		location = new System.Drawing.Point(-78, 55);
		checkBox9.Location = location;
		this.chkShowBifurcation.Name = "chkShowBifurcation";
		System.Windows.Forms.CheckBox checkBox10 = this.chkShowBifurcation;
		size = new System.Drawing.Size(127, 17);
		checkBox10.Size = size;
		this.chkShowBifurcation.TabIndex = 99;
		this.chkShowBifurcation.Text = "Show O/s Bifurcation";
		this.chkShowBifurcation.UseVisualStyleBackColor = true;
		this.chkShowBifurcation.Visible = false;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label14;
		location = new System.Drawing.Point(170, 73);
		label31.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label32 = this.Label14;
		size = new System.Drawing.Size(31, 13);
		label32.Size = size;
		this.Label14.TabIndex = 59;
		this.Label14.Text = "Type";
		this.cmbledNarration.FormattingEnabled = true;
		this.cmbledNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox21 = this.cmbledNarration;
		location = new System.Drawing.Point(105, 73);
		comboBox21.Location = location;
		this.cmbledNarration.Name = "cmbledNarration";
		System.Windows.Forms.ComboBox comboBox22 = this.cmbledNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox22.Size = size;
		this.cmbledNarration.TabIndex = 53;
		this.cmbledNarration.Text = "No";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label15;
		location = new System.Drawing.Point(11, 76);
		label33.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label34 = this.Label15;
		size = new System.Drawing.Size(50, 13);
		label34.Size = size;
		this.Label15.TabIndex = 56;
		this.Label15.Text = "Narration";
		this.cmbLedMBreak.FormattingEnabled = true;
		this.cmbLedMBreak.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox23 = this.cmbLedMBreak;
		location = new System.Drawing.Point(105, 97);
		comboBox23.Location = location;
		this.cmbLedMBreak.Name = "cmbLedMBreak";
		System.Windows.Forms.ComboBox comboBox24 = this.cmbLedMBreak;
		size = new System.Drawing.Size(56, 21);
		comboBox24.Size = size;
		this.cmbLedMBreak.TabIndex = 54;
		this.cmbLedMBreak.Text = "No";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label16;
		location = new System.Drawing.Point(11, 100);
		label35.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label36 = this.Label16;
		size = new System.Drawing.Size(75, 13);
		label36.Size = size;
		this.Label16.TabIndex = 57;
		this.Label16.Text = "Monthly Break";
		this.cmbLedBaleachtran.FormattingEnabled = true;
		this.cmbLedBaleachtran.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox25 = this.cmbLedBaleachtran;
		location = new System.Drawing.Point(263, 94);
		comboBox25.Location = location;
		this.cmbLedBaleachtran.Name = "cmbLedBaleachtran";
		System.Windows.Forms.ComboBox comboBox26 = this.cmbLedBaleachtran;
		size = new System.Drawing.Size(56, 21);
		comboBox26.Size = size;
		this.cmbLedBaleachtran.TabIndex = 55;
		this.cmbLedBaleachtran.Text = "No";
		System.Windows.Forms.Label label37 = this.Label17;
		location = new System.Drawing.Point(170, 94);
		label37.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label38 = this.Label17;
		size = new System.Drawing.Size(94, 28);
		label38.Size = size;
		this.Label17.TabIndex = 58;
		this.Label17.Text = "Balance after   Each Transaction";
		System.Windows.Forms.Label label39 = this.Label12;
		location = new System.Drawing.Point(11, 53);
		label39.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label40 = this.Label12;
		size = new System.Drawing.Size(94, 15);
		label40.Size = size;
		this.Label12.TabIndex = 49;
		this.Label12.Text = "Print PV Detail";
		this.cmbPVDetail.FormattingEnabled = true;
		this.cmbPVDetail.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox27 = this.cmbPVDetail;
		location = new System.Drawing.Point(105, 51);
		comboBox27.Location = location;
		this.cmbPVDetail.Name = "cmbPVDetail";
		System.Windows.Forms.ComboBox comboBox28 = this.cmbPVDetail;
		size = new System.Drawing.Size(56, 21);
		comboBox28.Size = size;
		this.cmbPVDetail.TabIndex = 48;
		this.cmbPVDetail.Text = "No";
		this.cmbBlank.FormattingEnabled = true;
		this.cmbBlank.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox29 = this.cmbBlank;
		location = new System.Drawing.Point(264, 50);
		comboBox29.Location = location;
		this.cmbBlank.Name = "cmbBlank";
		System.Windows.Forms.ComboBox comboBox30 = this.cmbBlank;
		size = new System.Drawing.Size(56, 21);
		comboBox30.Size = size;
		this.cmbBlank.TabIndex = 46;
		this.cmbBlank.Text = "No";
		System.Windows.Forms.Label label41 = this.Label10;
		location = new System.Drawing.Point(170, 53);
		label41.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label42 = this.Label10;
		size = new System.Drawing.Size(94, 15);
		label42.Size = size;
		this.Label10.TabIndex = 47;
		this.Label10.Text = "Print Blank A/c";
		this.cmbJVDetail.FormattingEnabled = true;
		this.cmbJVDetail.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox31 = this.cmbJVDetail;
		location = new System.Drawing.Point(264, 30);
		comboBox31.Location = location;
		this.cmbJVDetail.Name = "cmbJVDetail";
		System.Windows.Forms.ComboBox comboBox32 = this.cmbJVDetail;
		size = new System.Drawing.Size(56, 21);
		comboBox32.Size = size;
		this.cmbJVDetail.TabIndex = 9;
		this.cmbJVDetail.Text = "No";
		System.Windows.Forms.Label label43 = this.Label11;
		location = new System.Drawing.Point(170, 33);
		label43.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label44 = this.Label11;
		size = new System.Drawing.Size(94, 15);
		label44.Size = size;
		this.Label11.TabIndex = 45;
		this.Label11.Text = "Print JV Detail";
		this.cmbBillingSummary.FormattingEnabled = true;
		this.cmbBillingSummary.Items.AddRange(new object[2] { "Summary", "Detail" });
		System.Windows.Forms.ComboBox comboBox33 = this.cmbBillingSummary;
		location = new System.Drawing.Point(89, 30);
		comboBox33.Location = location;
		this.cmbBillingSummary.Name = "cmbBillingSummary";
		System.Windows.Forms.ComboBox comboBox34 = this.cmbBillingSummary;
		size = new System.Drawing.Size(72, 21);
		comboBox34.Size = size;
		this.cmbBillingSummary.TabIndex = 8;
		this.cmbBillingSummary.Text = "Summary";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label13;
		location = new System.Drawing.Point(11, 33);
		label45.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label46 = this.Label13;
		size = new System.Drawing.Size(77, 13);
		label46.Size = size;
		this.Label13.TabIndex = 45;
		this.Label13.Text = "Billing Account";
		this.grpMemAc.Controls.Add(this.cmbBldg);
		this.grpMemAc.Controls.Add(this.Label19);
		this.grpMemAc.Controls.Add(this.cmbShowCashBank);
		this.grpMemAc.Controls.Add(this.Label20);
		this.grpMemAc.Controls.Add(this.cmbMemacNarration);
		this.grpMemAc.Controls.Add(this.Label21);
		this.grpMemAc.Controls.Add(this.cmbMemacReptype);
		this.grpMemAc.Controls.Add(this.Label22);
		this.grpMemAc.Controls.Add(this.cmbMemacNewpage);
		this.grpMemAc.Controls.Add(this.Label23);
		this.grpMemAc.Controls.Add(this.cmbZero);
		this.grpMemAc.Controls.Add(this.Label18);
		System.Windows.Forms.GroupBox groupBox13 = this.grpMemAc;
		location = new System.Drawing.Point(484, 12);
		groupBox13.Location = location;
		this.grpMemAc.Name = "grpMemAc";
		System.Windows.Forms.GroupBox groupBox14 = this.grpMemAc;
		size = new System.Drawing.Size(394, 99);
		groupBox14.Size = size;
		this.grpMemAc.TabIndex = 95;
		this.grpMemAc.TabStop = false;
		this.cmbBldg.FormattingEnabled = true;
		this.cmbBldg.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox35 = this.cmbBldg;
		location = new System.Drawing.Point(106, 40);
		comboBox35.Location = location;
		this.cmbBldg.Name = "cmbBldg";
		System.Windows.Forms.ComboBox comboBox36 = this.cmbBldg;
		size = new System.Drawing.Size(57, 21);
		comboBox36.Size = size;
		this.cmbBldg.TabIndex = 56;
		this.cmbBldg.Text = "No";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label19;
		location = new System.Drawing.Point(12, 44);
		label47.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label48 = this.Label19;
		size = new System.Drawing.Size(58, 13);
		label48.Size = size;
		this.Label19.TabIndex = 57;
		this.Label19.Text = "Bldg/Wing";
		this.cmbShowCashBank.FormattingEnabled = true;
		this.cmbShowCashBank.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox37 = this.cmbShowCashBank;
		location = new System.Drawing.Point(106, 67);
		comboBox37.Location = location;
		this.cmbShowCashBank.Name = "cmbShowCashBank";
		System.Windows.Forms.ComboBox comboBox38 = this.cmbShowCashBank;
		size = new System.Drawing.Size(57, 21);
		comboBox38.Size = size;
		this.cmbShowCashBank.TabIndex = 50;
		this.cmbShowCashBank.Text = "No";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label20;
		location = new System.Drawing.Point(12, 70);
		label49.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label50 = this.Label20;
		size = new System.Drawing.Size(91, 13);
		label50.Size = size;
		this.Label20.TabIndex = 55;
		this.Label20.Text = "Show Cash/Bank";
		this.cmbMemacNarration.FormattingEnabled = true;
		this.cmbMemacNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox39 = this.cmbMemacNarration;
		location = new System.Drawing.Point(263, 36);
		comboBox39.Location = location;
		this.cmbMemacNarration.Name = "cmbMemacNarration";
		System.Windows.Forms.ComboBox comboBox40 = this.cmbMemacNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox40.Size = size;
		this.cmbMemacNarration.TabIndex = 49;
		this.cmbMemacNarration.Text = "No";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label21;
		location = new System.Drawing.Point(169, 40);
		label51.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label52 = this.Label21;
		size = new System.Drawing.Size(50, 13);
		label52.Size = size;
		this.Label21.TabIndex = 52;
		this.Label21.Text = "Narration";
		this.cmbMemacReptype.FormattingEnabled = true;
		this.cmbMemacReptype.Items.AddRange(new object[2] { "Summary", "Detail" });
		System.Windows.Forms.ComboBox comboBox41 = this.cmbMemacReptype;
		location = new System.Drawing.Point(252, 13);
		comboBox41.Location = location;
		this.cmbMemacReptype.Name = "cmbMemacReptype";
		System.Windows.Forms.ComboBox comboBox42 = this.cmbMemacReptype;
		size = new System.Drawing.Size(68, 21);
		comboBox42.Size = size;
		this.cmbMemacReptype.TabIndex = 48;
		this.cmbMemacReptype.Text = "Summary";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label22;
		location = new System.Drawing.Point(170, 17);
		label53.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label54 = this.Label22;
		size = new System.Drawing.Size(66, 13);
		label54.Size = size;
		this.Label22.TabIndex = 53;
		this.Label22.Text = "Report Type";
		this.cmbMemacNewpage.FormattingEnabled = true;
		this.cmbMemacNewpage.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox43 = this.cmbMemacNewpage;
		location = new System.Drawing.Point(264, 63);
		comboBox43.Location = location;
		this.cmbMemacNewpage.Name = "cmbMemacNewpage";
		System.Windows.Forms.ComboBox comboBox44 = this.cmbMemacNewpage;
		size = new System.Drawing.Size(56, 21);
		comboBox44.Size = size;
		this.cmbMemacNewpage.TabIndex = 51;
		this.cmbMemacNewpage.Text = "No";
		System.Windows.Forms.Label label55 = this.Label23;
		location = new System.Drawing.Point(170, 57);
		label55.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label56 = this.Label23;
		size = new System.Drawing.Size(94, 28);
		label56.Size = size;
		this.Label23.TabIndex = 54;
		this.Label23.Text = "New Page for Each member";
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox45 = this.cmbZero;
		location = new System.Drawing.Point(118, 13);
		comboBox45.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox46 = this.cmbZero;
		size = new System.Drawing.Size(41, 21);
		comboBox46.Size = size;
		this.cmbZero.TabIndex = 46;
		this.cmbZero.Text = "Yes";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label18;
		location = new System.Drawing.Point(6, 16);
		label57.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label58 = this.Label18;
		size = new System.Drawing.Size(106, 13);
		label58.Size = size;
		this.Label18.TabIndex = 47;
		this.Label18.Text = "Show Zero Bal Mem.";
		this.grpMemReg.Controls.Add(this.cmbMemRegBldg);
		this.grpMemReg.Controls.Add(this.Label24);
		this.grpMemReg.Controls.Add(this.rb21);
		this.grpMemReg.Controls.Add(this.rb14);
		this.grpMemReg.Controls.Add(this.Label25);
		this.grpMemReg.Controls.Add(this.cmbPageBreak);
		this.grpMemReg.Controls.Add(this.Label26);
		this.grpMemReg.Controls.Add(this.cmbMemregNarration);
		this.grpMemReg.Controls.Add(this.Label27);
		System.Windows.Forms.GroupBox groupBox15 = this.grpMemReg;
		location = new System.Drawing.Point(484, 117);
		groupBox15.Location = location;
		this.grpMemReg.Name = "grpMemReg";
		System.Windows.Forms.GroupBox groupBox16 = this.grpMemReg;
		size = new System.Drawing.Size(394, 69);
		groupBox16.Size = size;
		this.grpMemReg.TabIndex = 96;
		this.grpMemReg.TabStop = false;
		this.cmbMemRegBldg.FormattingEnabled = true;
		this.cmbMemRegBldg.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox47 = this.cmbMemRegBldg;
		location = new System.Drawing.Point(93, 37);
		comboBox47.Location = location;
		this.cmbMemRegBldg.Name = "cmbMemRegBldg";
		System.Windows.Forms.ComboBox comboBox48 = this.cmbMemRegBldg;
		size = new System.Drawing.Size(56, 21);
		comboBox48.Size = size;
		this.cmbMemRegBldg.TabIndex = 54;
		this.cmbMemRegBldg.Text = "No";
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label24;
		location = new System.Drawing.Point(10, 39);
		label59.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label60 = this.Label24;
		size = new System.Drawing.Size(58, 13);
		label60.Size = size;
		this.Label24.TabIndex = 55;
		this.Label24.Text = "Bldg/Wing";
		this.rb21.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb21;
		location = new System.Drawing.Point(153, 14);
		radioButton5.Location = location;
		this.rb21.Name = "rb21";
		System.Windows.Forms.RadioButton radioButton6 = this.rb21;
		size = new System.Drawing.Size(66, 17);
		radioButton6.Size = size;
		this.rb21.TabIndex = 53;
		this.rb21.TabStop = true;
		this.rb21.Text = "21 Head";
		this.rb21.UseVisualStyleBackColor = true;
		this.rb14.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb14;
		location = new System.Drawing.Point(76, 14);
		radioButton7.Location = location;
		this.rb14.Name = "rb14";
		System.Windows.Forms.RadioButton radioButton8 = this.rb14;
		size = new System.Drawing.Size(66, 17);
		radioButton8.Size = size;
		this.rb14.TabIndex = 52;
		this.rb14.TabStop = true;
		this.rb14.Text = "14 Head";
		this.rb14.UseVisualStyleBackColor = true;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label61 = this.Label25;
		location = new System.Drawing.Point(11, 15);
		label61.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label62 = this.Label25;
		size = new System.Drawing.Size(66, 13);
		label62.Size = size;
		this.Label25.TabIndex = 51;
		this.Label25.Text = "Report Type";
		this.cmbPageBreak.FormattingEnabled = true;
		this.cmbPageBreak.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox49 = this.cmbPageBreak;
		location = new System.Drawing.Point(270, 37);
		comboBox49.Location = location;
		this.cmbPageBreak.Name = "cmbPageBreak";
		System.Windows.Forms.ComboBox comboBox50 = this.cmbPageBreak;
		size = new System.Drawing.Size(56, 21);
		comboBox50.Size = size;
		this.cmbPageBreak.TabIndex = 13;
		this.cmbPageBreak.Text = "No";
		System.Windows.Forms.Label label63 = this.Label26;
		location = new System.Drawing.Point(167, 34);
		label63.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label64 = this.Label26;
		size = new System.Drawing.Size(94, 28);
		label64.Size = size;
		this.Label26.TabIndex = 49;
		this.Label26.Text = "New Page for Each member";
		this.cmbMemregNarration.FormattingEnabled = true;
		this.cmbMemregNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox51 = this.cmbMemregNarration;
		location = new System.Drawing.Point(327, 12);
		comboBox51.Location = location;
		this.cmbMemregNarration.Name = "cmbMemregNarration";
		System.Windows.Forms.ComboBox comboBox52 = this.cmbMemregNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox52.Size = size;
		this.cmbMemregNarration.TabIndex = 12;
		this.cmbMemregNarration.Text = "No";
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label27;
		location = new System.Drawing.Point(243, 15);
		label65.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label66 = this.Label27;
		size = new System.Drawing.Size(80, 13);
		label66.Size = size;
		this.Label27.TabIndex = 47;
		this.Label27.Text = "Show Narration";
		this.grpMemOs.Controls.Add(this.ChkShowLine);
		this.grpMemOs.Controls.Add(this.cmbMemOsType);
		this.grpMemOs.Controls.Add(this.Label30);
		this.grpMemOs.Controls.Add(this.cmbListType);
		this.grpMemOs.Controls.Add(this.Label28);
		this.grpMemOs.Controls.Add(this.cmbMemOsZero);
		this.grpMemOs.Controls.Add(this.Label29);
		System.Windows.Forms.GroupBox groupBox17 = this.grpMemOs;
		location = new System.Drawing.Point(486, 190);
		groupBox17.Location = location;
		this.grpMemOs.Name = "grpMemOs";
		System.Windows.Forms.GroupBox groupBox18 = this.grpMemOs;
		size = new System.Drawing.Size(392, 72);
		groupBox18.Size = size;
		this.grpMemOs.TabIndex = 97;
		this.grpMemOs.TabStop = false;
		this.ChkShowLine.AutoSize = true;
		this.ChkShowLine.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox chkShowLine = this.ChkShowLine;
		location = new System.Drawing.Point(199, 48);
		chkShowLine.Location = location;
		this.ChkShowLine.Name = "ChkShowLine";
		System.Windows.Forms.CheckBox chkShowLine2 = this.ChkShowLine;
		size = new System.Drawing.Size(76, 17);
		chkShowLine2.Size = size;
		this.ChkShowLine.TabIndex = 103;
		this.ChkShowLine.Text = "Show Line";
		this.ChkShowLine.UseVisualStyleBackColor = true;
		this.cmbMemOsType.FormattingEnabled = true;
		this.cmbMemOsType.Items.AddRange(new object[4] { "Summary", "Detail", "O/s Letter", "Excel Export" });
		System.Windows.Forms.ComboBox comboBox53 = this.cmbMemOsType;
		location = new System.Drawing.Point(103, 46);
		comboBox53.Location = location;
		this.cmbMemOsType.Name = "cmbMemOsType";
		System.Windows.Forms.ComboBox comboBox54 = this.cmbMemOsType;
		size = new System.Drawing.Size(68, 21);
		comboBox54.Size = size;
		this.cmbMemOsType.TabIndex = 101;
		this.cmbMemOsType.Text = "Summary";
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label30;
		location = new System.Drawing.Point(24, 50);
		label67.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label68 = this.Label30;
		size = new System.Drawing.Size(66, 13);
		label68.Size = size;
		this.Label30.TabIndex = 102;
		this.Label30.Text = "Report Type";
		this.cmbListType.FormattingEnabled = true;
		this.cmbListType.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox55 = this.cmbListType;
		location = new System.Drawing.Point(290, 19);
		comboBox55.Location = location;
		this.cmbListType.Name = "cmbListType";
		System.Windows.Forms.ComboBox comboBox56 = this.cmbListType;
		size = new System.Drawing.Size(53, 21);
		comboBox56.Size = size;
		this.cmbListType.TabIndex = 14;
		this.cmbListType.Text = "No";
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label28;
		location = new System.Drawing.Point(196, 22);
		label69.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label70 = this.Label28;
		size = new System.Drawing.Size(88, 13);
		label70.Size = size;
		this.Label28.TabIndex = 45;
		this.Label28.Text = "Show Bldg/Wing";
		this.cmbMemOsZero.FormattingEnabled = true;
		this.cmbMemOsZero.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox57 = this.cmbMemOsZero;
		location = new System.Drawing.Point(115, 19);
		comboBox57.Location = location;
		this.cmbMemOsZero.Name = "cmbMemOsZero";
		System.Windows.Forms.ComboBox comboBox58 = this.cmbMemOsZero;
		size = new System.Drawing.Size(53, 21);
		comboBox58.Size = size;
		this.cmbMemOsZero.TabIndex = 13;
		this.cmbMemOsZero.Text = "No";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label29;
		location = new System.Drawing.Point(6, 23);
		label71.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label72 = this.Label29;
		size = new System.Drawing.Size(101, 13);
		label72.Size = size;
		this.Label29.TabIndex = 47;
		this.Label29.Text = "Show Zero Balance";
		this.grpBillRegister.Controls.Add(this.chkArrBifurcation);
		this.grpBillRegister.Controls.Add(this.Label38);
		this.grpBillRegister.Controls.Add(this.cmbSortType);
		this.grpBillRegister.Controls.Add(this.cmbShowGrid);
		this.grpBillRegister.Controls.Add(this.Label31);
		this.grpBillRegister.Controls.Add(this.cmbArea);
		this.grpBillRegister.Controls.Add(this.Label32);
		this.grpBillRegister.Controls.Add(this.cmbVertical);
		this.grpBillRegister.Controls.Add(this.Label33);
		this.grpBillRegister.Controls.Add(this.cmbBillRegNarration);
		this.grpBillRegister.Controls.Add(this.Label34);
		this.grpBillRegister.Controls.Add(this.cmbShowName);
		this.grpBillRegister.Controls.Add(this.Label35);
		this.grpBillRegister.Controls.Add(this.cmbShowArrears);
		this.grpBillRegister.Controls.Add(this.Label36);
		this.grpBillRegister.Controls.Add(this.cmbReportType);
		this.grpBillRegister.Controls.Add(this.Label37);
		System.Windows.Forms.GroupBox groupBox19 = this.grpBillRegister;
		location = new System.Drawing.Point(486, 267);
		groupBox19.Location = location;
		this.grpBillRegister.Name = "grpBillRegister";
		System.Windows.Forms.GroupBox groupBox20 = this.grpBillRegister;
		size = new System.Drawing.Size(392, 122);
		groupBox20.Size = size;
		this.grpBillRegister.TabIndex = 98;
		this.grpBillRegister.TabStop = false;
		this.chkArrBifurcation.AutoSize = true;
		this.chkArrBifurcation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox11 = this.chkArrBifurcation;
		location = new System.Drawing.Point(174, 14);
		checkBox11.Location = location;
		this.chkArrBifurcation.Name = "chkArrBifurcation";
		System.Windows.Forms.CheckBox checkBox12 = this.chkArrBifurcation;
		size = new System.Drawing.Size(142, 17);
		checkBox12.Size = size;
		this.chkArrBifurcation.TabIndex = 56;
		this.chkArrBifurcation.Text = "Show Arrears Bifurcation";
		this.chkArrBifurcation.UseVisualStyleBackColor = true;
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label38;
		location = new System.Drawing.Point(14, 15);
		label73.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label74 = this.Label38;
		size = new System.Drawing.Size(41, 13);
		label74.Size = size;
		this.Label38.TabIndex = 55;
		this.Label38.Text = "Sort By";
		this.cmbSortType.FormattingEnabled = true;
		this.cmbSortType.Items.AddRange(new object[3] { "No", "Date", "Code" });
		System.Windows.Forms.ComboBox comboBox59 = this.cmbSortType;
		location = new System.Drawing.Point(89, 12);
		comboBox59.Location = location;
		this.cmbSortType.Name = "cmbSortType";
		System.Windows.Forms.ComboBox comboBox60 = this.cmbSortType;
		size = new System.Drawing.Size(79, 21);
		comboBox60.Size = size;
		this.cmbSortType.TabIndex = 54;
		this.cmbSortType.Text = "No";
		this.cmbShowGrid.FormattingEnabled = true;
		this.cmbShowGrid.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox61 = this.cmbShowGrid;
		location = new System.Drawing.Point(268, 94);
		comboBox61.Location = location;
		this.cmbShowGrid.Name = "cmbShowGrid";
		System.Windows.Forms.ComboBox comboBox62 = this.cmbShowGrid;
		size = new System.Drawing.Size(57, 21);
		comboBox62.Size = size;
		this.cmbShowGrid.TabIndex = 52;
		this.cmbShowGrid.Text = "No";
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label31;
		location = new System.Drawing.Point(178, 101);
		label75.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label76 = this.Label31;
		size = new System.Drawing.Size(56, 13);
		label76.Size = size;
		this.Label31.TabIndex = 53;
		this.Label31.Text = "Show Grid";
		this.cmbArea.FormattingEnabled = true;
		this.cmbArea.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox63 = this.cmbArea;
		location = new System.Drawing.Point(262, 77);
		comboBox63.Location = location;
		this.cmbArea.Name = "cmbArea";
		System.Windows.Forms.ComboBox comboBox64 = this.cmbArea;
		size = new System.Drawing.Size(57, 21);
		comboBox64.Size = size;
		this.cmbArea.TabIndex = 50;
		this.cmbArea.Text = "No";
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label77 = this.Label32;
		location = new System.Drawing.Point(172, 80);
		label77.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label78 = this.Label32;
		size = new System.Drawing.Size(59, 13);
		label78.Size = size;
		this.Label32.TabIndex = 51;
		this.Label32.Text = "Show Area";
		this.cmbVertical.FormattingEnabled = true;
		this.cmbVertical.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox65 = this.cmbVertical;
		location = new System.Drawing.Point(103, 94);
		comboBox65.Location = location;
		this.cmbVertical.Name = "cmbVertical";
		System.Windows.Forms.ComboBox comboBox66 = this.cmbVertical;
		size = new System.Drawing.Size(57, 21);
		comboBox66.Size = size;
		this.cmbVertical.TabIndex = 22;
		this.cmbVertical.Text = "No";
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label79 = this.Label33;
		location = new System.Drawing.Point(13, 97);
		label79.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label80 = this.Label33;
		size = new System.Drawing.Size(42, 13);
		label80.Size = size;
		this.Label33.TabIndex = 49;
		this.Label33.Text = "Vertical";
		this.cmbBillRegNarration.FormattingEnabled = true;
		this.cmbBillRegNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox67 = this.cmbBillRegNarration;
		location = new System.Drawing.Point(103, 74);
		comboBox67.Location = location;
		this.cmbBillRegNarration.Name = "cmbBillRegNarration";
		System.Windows.Forms.ComboBox comboBox68 = this.cmbBillRegNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox68.Size = size;
		this.cmbBillRegNarration.TabIndex = 21;
		this.cmbBillRegNarration.Text = "No";
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label81 = this.Label34;
		location = new System.Drawing.Point(13, 77);
		label81.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label82 = this.Label34;
		size = new System.Drawing.Size(80, 13);
		label82.Size = size;
		this.Label34.TabIndex = 47;
		this.Label34.Text = "Show Narration";
		this.cmbShowName.FormattingEnabled = true;
		this.cmbShowName.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox69 = this.cmbShowName;
		location = new System.Drawing.Point(262, 54);
		comboBox69.Location = location;
		this.cmbShowName.Name = "cmbShowName";
		System.Windows.Forms.ComboBox comboBox70 = this.cmbShowName;
		size = new System.Drawing.Size(57, 21);
		comboBox70.Size = size;
		this.cmbShowName.TabIndex = 20;
		this.cmbShowName.Text = "No";
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label83 = this.Label35;
		location = new System.Drawing.Point(172, 57);
		label83.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label84 = this.Label35;
		size = new System.Drawing.Size(65, 13);
		label84.Size = size;
		this.Label35.TabIndex = 45;
		this.Label35.Text = "Show Name";
		this.cmbShowArrears.FormattingEnabled = true;
		this.cmbShowArrears.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox71 = this.cmbShowArrears;
		location = new System.Drawing.Point(103, 53);
		comboBox71.Location = location;
		this.cmbShowArrears.Name = "cmbShowArrears";
		System.Windows.Forms.ComboBox comboBox72 = this.cmbShowArrears;
		size = new System.Drawing.Size(57, 21);
		comboBox72.Size = size;
		this.cmbShowArrears.TabIndex = 19;
		this.cmbShowArrears.Text = "Yes";
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label85 = this.Label36;
		location = new System.Drawing.Point(13, 57);
		label85.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label86 = this.Label36;
		size = new System.Drawing.Size(70, 13);
		label86.Size = size;
		this.Label36.TabIndex = 26;
		this.Label36.Text = "Show Arrears";
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[4] { "14 Head", "21 Head", "Data Sheet", "Excel Export" });
		System.Windows.Forms.ComboBox comboBox73 = this.cmbReportType;
		location = new System.Drawing.Point(92, 32);
		comboBox73.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox74 = this.cmbReportType;
		size = new System.Drawing.Size(68, 21);
		comboBox74.Size = size;
		this.cmbReportType.TabIndex = 18;
		this.cmbReportType.Text = "14 Head";
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label87 = this.Label37;
		location = new System.Drawing.Point(13, 36);
		label87.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label88 = this.Label37;
		size = new System.Drawing.Size(66, 13);
		label88.Size = size;
		this.Label37.TabIndex = 34;
		this.Label37.Text = "Report Type";
		this.grpMemRecReg.Controls.Add(this.cmbRecRegType);
		this.grpMemRecReg.Controls.Add(this.cmbSubTranType);
		this.grpMemRecReg.Controls.Add(this.Label40);
		this.grpMemRecReg.Controls.Add(this.cmbRecRegNarration);
		this.grpMemRecReg.Controls.Add(this.cmbRecRegSort);
		this.grpMemRecReg.Controls.Add(this.Label39);
		System.Windows.Forms.GroupBox groupBox21 = this.grpMemRecReg;
		location = new System.Drawing.Point(488, 395);
		groupBox21.Location = location;
		this.grpMemRecReg.Name = "grpMemRecReg";
		System.Windows.Forms.GroupBox groupBox22 = this.grpMemRecReg;
		size = new System.Drawing.Size(392, 35);
		groupBox22.Size = size;
		this.grpMemRecReg.TabIndex = 104;
		this.grpMemRecReg.TabStop = false;
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox75 = this.cmbSubTranType;
		location = new System.Drawing.Point(244, 9);
		comboBox75.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox76 = this.cmbSubTranType;
		size = new System.Drawing.Size(75, 21);
		comboBox76.Size = size;
		this.cmbSubTranType.TabIndex = 26;
		this.Label40.AutoSize = true;
		System.Windows.Forms.Label label89 = this.Label40;
		location = new System.Drawing.Point(129, 14);
		label89.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label90 = this.Label40;
		size = new System.Drawing.Size(50, 13);
		label90.Size = size;
		this.Label40.TabIndex = 24;
		this.Label40.Text = "Narration";
		this.cmbRecRegNarration.FormattingEnabled = true;
		this.cmbRecRegNarration.Items.AddRange(new object[2] { "NO", "YES" });
		System.Windows.Forms.ComboBox comboBox77 = this.cmbRecRegNarration;
		location = new System.Drawing.Point(180, 9);
		comboBox77.Location = location;
		this.cmbRecRegNarration.Name = "cmbRecRegNarration";
		System.Windows.Forms.ComboBox comboBox78 = this.cmbRecRegNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox78.Size = size;
		this.cmbRecRegNarration.TabIndex = 25;
		this.cmbRecRegNarration.Text = "NO";
		this.cmbRecRegSort.FormattingEnabled = true;
		this.cmbRecRegSort.Items.AddRange(new object[2] { "No.", "Date" });
		System.Windows.Forms.ComboBox comboBox79 = this.cmbRecRegSort;
		location = new System.Drawing.Point(62, 9);
		comboBox79.Location = location;
		this.cmbRecRegSort.Name = "cmbRecRegSort";
		System.Windows.Forms.ComboBox comboBox80 = this.cmbRecRegSort;
		size = new System.Drawing.Size(61, 21);
		comboBox80.Size = size;
		this.cmbRecRegSort.TabIndex = 9;
		this.cmbRecRegSort.Text = "No.";
		this.Label39.AutoSize = true;
		System.Windows.Forms.Label label91 = this.Label39;
		location = new System.Drawing.Point(11, 12);
		label91.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label92 = this.Label39;
		size = new System.Drawing.Size(41, 13);
		label92.Size = size;
		this.Label39.TabIndex = 10;
		this.Label39.Text = "Sort By";
		this.grpBankReco.Controls.Add(this.Label43);
		this.grpBankReco.Controls.Add(this.cmbBrNarration);
		this.grpBankReco.Controls.Add(this.Label42);
		this.grpBankReco.Controls.Add(this.cmbCashbank);
		System.Windows.Forms.GroupBox groupBox23 = this.grpBankReco;
		location = new System.Drawing.Point(490, 431);
		groupBox23.Location = location;
		this.grpBankReco.Name = "grpBankReco";
		System.Windows.Forms.GroupBox groupBox24 = this.grpBankReco;
		size = new System.Drawing.Size(392, 37);
		groupBox24.Size = size;
		this.grpBankReco.TabIndex = 105;
		this.grpBankReco.TabStop = false;
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label93 = this.Label43;
		location = new System.Drawing.Point(293, 14);
		label93.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label94 = this.Label43;
		size = new System.Drawing.Size(50, 13);
		label94.Size = size;
		this.Label43.TabIndex = 25;
		this.Label43.Text = "Narration";
		this.cmbBrNarration.FormattingEnabled = true;
		this.cmbBrNarration.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox81 = this.cmbBrNarration;
		location = new System.Drawing.Point(345, 10);
		comboBox81.Location = location;
		this.cmbBrNarration.Name = "cmbBrNarration";
		System.Windows.Forms.ComboBox comboBox82 = this.cmbBrNarration;
		size = new System.Drawing.Size(43, 21);
		comboBox82.Size = size;
		this.cmbBrNarration.TabIndex = 24;
		this.cmbBrNarration.Text = "No";
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label95 = this.Label42;
		location = new System.Drawing.Point(4, 14);
		label95.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label96 = this.Label42;
		size = new System.Drawing.Size(65, 13);
		label96.Size = size;
		this.Label42.TabIndex = 21;
		this.Label42.Text = "Select Bank";
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox83 = this.cmbCashbank;
		location = new System.Drawing.Point(70, 9);
		comboBox83.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox84 = this.cmbCashbank;
		size = new System.Drawing.Size(221, 24);
		comboBox84.Size = size;
		this.cmbCashbank.TabIndex = 20;
		this.cmbRecRegType.FormattingEnabled = true;
		this.cmbRecRegType.Items.AddRange(new object[3] { "Register", "Int. Bifurcation", "With Name" });
		System.Windows.Forms.ComboBox comboBox85 = this.cmbRecRegType;
		location = new System.Drawing.Point(251, 9);
		comboBox85.Location = location;
		this.cmbRecRegType.Name = "cmbRecRegType";
		System.Windows.Forms.ComboBox comboBox86 = this.cmbRecRegType;
		size = new System.Drawing.Size(123, 21);
		comboBox86.Size = size;
		this.cmbRecRegType.TabIndex = 27;
		this.cmbRecRegType.Text = "Register";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(890, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpBankReco);
		this.Controls.Add(this.grpMemRecReg);
		this.Controls.Add(this.grpBillRegister);
		this.Controls.Add(this.grpMemOs);
		this.Controls.Add(this.grpMemReg);
		this.Controls.Add(this.grpMemAc);
		this.Controls.Add(this.grpLE);
		this.Controls.Add(this.grpCB);
		this.Controls.Add(this.grptb);
		this.Controls.Add(this.grpRP);
		this.Controls.Add(this.grpIE);
		this.Controls.Add(this.txtReportTitle);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbReportName);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtSrNo);
		this.Controls.Add(this.lblNo1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBOADetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Report Details";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpIE.ResumeLayout(false);
		this.grpIE.PerformLayout();
		this.grpRP.ResumeLayout(false);
		this.grpRP.PerformLayout();
		this.grptb.ResumeLayout(false);
		this.grptb.PerformLayout();
		this.grpCB.ResumeLayout(false);
		this.grpCB.PerformLayout();
		this.grpLE.ResumeLayout(false);
		this.grpLE.PerformLayout();
		this.grpMemAc.ResumeLayout(false);
		this.grpMemAc.PerformLayout();
		this.grpMemReg.ResumeLayout(false);
		this.grpMemReg.PerformLayout();
		this.grpMemOs.ResumeLayout(false);
		this.grpMemOs.PerformLayout();
		this.grpBillRegister.ResumeLayout(false);
		this.grpBillRegister.PerformLayout();
		this.grpMemRecReg.ResumeLayout(false);
		this.grpMemRecReg.PerformLayout();
		this.grpBankReco.ResumeLayout(false);
		this.grpBankReco.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmBOADetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmBOADetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		rb3.Checked = true;
		Hideall();
	}

	public DataSet Hideall()
	{
		txtReportTitle.Text = "";
		txtReportTitle.Visible = false;
		txtSrNo.Text = "0";
		grpIE.Visible = false;
		grpRP.Visible = false;
		grptb.Visible = false;
		grpCB.Visible = false;
		grpLE.Visible = false;
		grpMemAc.Visible = false;
		grpMemReg.Visible = false;
		grpMemOs.Visible = false;
		grpBillRegister.Visible = false;
		grpMemRecReg.Visible = false;
		grpBankReco.Visible = false;
		checked
		{
			if (Operators.CompareString(btnSave.Text.Trim(), "&Save", false) != 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM Booksofaccount order by ID asc", oleDbConnection);
				DataTable dataTable = new DataTable("Booksofaccount");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView1.DataSource = dataTable;
				DataGridView1.ReadOnly = true;
				DataGridView1.RowHeadersVisible = false;
				DataGridView1.AllowUserToAddRows = false;
				oleDbConnection.Close();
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
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[0].Value.ToString().Trim(), lblID.Text.Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Income & Expenditure", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Balance Sheet", false) == 0))
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpIE.Visible = true;
							chkHeaderDate.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[7].Value);
							txtStartYear.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
							txtEndYear.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							chkPrintFooter.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[11].Value);
							grpIE.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Receipt & Payment", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpRP.Visible = true;
							chkSignPrint.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[7].Value);
							txtFooter1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
							txtFooter2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							grpRP.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Trial Balance", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grptb.Visible = true;
							cmbType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							cmbIndex.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							cmbZeroBalance.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
							grptb.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Cash /Bank Book", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpCB.Visible = true;
							if (Operators.CompareString(DataGridView1.Rows[num2].Cells[6].Value.ToString(), "Selected", false) == 0)
							{
								rb4.Checked = true;
							}
							if (Operators.CompareString(DataGridView1.Rows[num2].Cells[6].Value.ToString(), "All", false) == 0)
							{
								rb3.Checked = true;
							}
							txtAccCodeFrom.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							cmbNarrationType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
							cmbMonthlyBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
							cmbBalance.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
							grpCB.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Ledger", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpLE.Visible = true;
							cmbLedtype.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							cmbBillingSummary.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							cmbJVDetail.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
							cmbPVDetail.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
							cmbBlank.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
							cmbledNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[17].Value);
							cmbLedNarType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[19].Value);
							cmbLedMBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[21].Value);
							cmbLedBaleachtran.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[23].Value);
							grpLE.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member A/c", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpMemAc.Visible = true;
							cmbZero.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							cmbMemacReptype.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							cmbBldg.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
							cmbMemacNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
							cmbShowCashBank.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
							cmbMemacNewpage.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[17].Value);
							grpMemAc.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member Register", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpMemReg.Visible = true;
							chkReceiptBifurcation.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[7].Value);
							if (Operators.CompareString(DataGridView1.Rows[num2].Cells[9].Value.ToString(), "14 Head", false) == 0)
							{
								rb14.Checked = true;
							}
							if (Operators.CompareString(DataGridView1.Rows[num2].Cells[9].Value.ToString(), "21 Head", false) == 0)
							{
								rb21.Checked = true;
							}
							cmbMemregNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
							cmbMemRegBldg.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
							cmbPageBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
							grpMemReg.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Outstanding List", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpMemOs.Visible = true;
							cmbMemOsZero.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							cmbListType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							chkShowBifurcation.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[11].Value);
							cmbMemOsType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
							ChkShowLine.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[15].Value);
							grpMemOs.Enabled = false;
						}
						if ((Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Bill Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Debit Note Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Credit Note Register", false) == 0))
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpBillRegister.Visible = true;
							cmbSortType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							chkArrBifurcation.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[9].Value);
							cmbReportType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
							cmbShowArrears.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
							cmbShowName.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
							cmbBillRegNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[17].Value);
							cmbArea.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[19].Value);
							cmbVertical.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[21].Value);
							cmbShowGrid.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[23].Value);
							grpBillRegister.Enabled = false;
						}
						if ((Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member Receipt Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Adjustment Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member JV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "JV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "RV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "PV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "CONTRA Register", false) == 0))
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpMemRecReg.Visible = true;
							cmbRecRegSort.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							cmbRecRegNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							grpMemRecReg.Enabled = false;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Bank Reco", false) == 0)
						{
							cmbReportName.Text = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
							txtSrNo.Text = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
							grpBankReco.Visible = true;
							cmbCashbank.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
							cmbBrNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
							grpBankReco.Enabled = false;
						}
					}
					num2++;
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
		{
			if (!Versioned.IsNumeric((object)txtSrNo.Text))
			{
				Interaction.MsgBox((object)"Invalid Input", (MsgBoxStyle)0, (object)null);
				txtSrNo.Focus();
				return;
			}
			txtReportTitle.Text = txtReportTitle.Text.ToString().Replace("'", "''");
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				string cmdText = default(string);
				if ((Operators.CompareString(cmbReportName.Text.Trim(), "Income & Expenditure", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Balance Sheet", false) == 0))
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Show Date in Title','" + chkHeaderDate.Checked + "','" + txtStartYear.Text + "','" + txtEndYear.Text + "','Print Footer','" + chkPrintFooter.Checked + "','','','','','','','','','','','','','','')";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Receipt & Payment", false) == 0)
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Print footer sign','" + chkSignPrint.Checked + "','" + txtFooter1.Text + "','" + txtFooter2.Text + "','','','','','','','','','','','','','','','','')";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Trial Balance", false) == 0)
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Trial Balance','" + cmbType.Text.Trim() + "','Type','" + cmbIndex.Text.Trim() + "','Show Zero Balance','" + cmbZeroBalance.Text.Trim() + "','','','','','','','','','','','','','','')";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Cash /Bank Book", false) == 0)
				{
					string text = default(string);
					if (rb3.Checked)
					{
						text = "All";
					}
					if (rb4.Checked)
					{
						text = "Selected";
					}
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','" + text.Trim() + "','" + txtAccCodeFrom.Text.Trim() + "','Narration','" + cmbNarration.Text.Trim() + "','Type','" + cmbNarrationType.Text.Trim() + "','Monthly Break','" + cmbMonthlyBreak.Text.Trim() + "','Balance after Each Transaction','" + cmbBalance.Text.Trim() + "','','','','','','','','','','')";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Ledger", false) == 0)
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Ledger Type','" + cmbLedtype.Text.Trim() + "','Billing Account','" + cmbBillingSummary.Text.Trim() + "','Print JV Detail','" + cmbJVDetail.Text.Trim() + "','Print PV Detail','" + cmbPVDetail.Text.Trim() + "','Print Blank A/c','" + cmbBlank.Text.Trim() + "','Narration','" + cmbledNarration.Text.Trim() + "','Type','" + cmbLedNarType.Text.Trim() + "','Monthly Break','" + cmbLedMBreak.Text.Trim() + "','Balance after Each Transaction','" + cmbLedBaleachtran.Text.Trim() + "','','')";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Member A/c", false) == 0)
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Show Zero Bal Mem.','" + cmbZero.Text.Trim() + "','Report Type','" + cmbMemacReptype.Text.Trim() + "','Bldg/Wing','" + cmbBldg.Text.Trim() + "','Narration','" + cmbMemacNarration.Text.Trim() + "','Show Cash/Bank','" + cmbShowCashBank.Text.Trim() + "','New Page for Each member','" + cmbMemacNewpage.Text.Trim() + "','','','','','','','','')";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Member Register", false) == 0)
				{
					string text2 = default(string);
					if (rb14.Checked)
					{
						text2 = "14 Head";
					}
					if (rb21.Checked)
					{
						text2 = "21 Head";
					}
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Show Receipt Bifurcation','" + chkReceiptBifurcation.Checked + "','Report Type','" + text2.Trim() + "','Show Narration','" + cmbMemregNarration.Text.Trim() + "','Bldg/Wing','" + cmbMemRegBldg.Text.Trim() + "','New Page for Each member','" + cmbPageBreak.Text.Trim() + "','','','','','','','','','','')";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Outstanding List", false) == 0)
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Show Zero Balance','" + cmbMemOsZero.Text.Trim() + "','Show Bldg/Wing','" + cmbListType.Text.Trim() + "','Show O/s Bifurcation','" + chkShowBifurcation.Checked + "','Report Type','" + cmbMemOsType.Text.Trim() + "','Show Line','" + ChkShowLine.Checked + "','','','','','','','','','','')";
				}
				if ((Operators.CompareString(cmbReportName.Text.Trim(), "Bill Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Debit Note Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Credit Note Register", false) == 0))
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Sort By','" + cmbSortType.Text.Trim() + "','Show Arrears Bifurcation','" + chkArrBifurcation.Checked + "','Report Type','" + cmbReportType.Text.Trim() + "','Show Arrears','" + cmbShowArrears.Text.Trim() + "','Show Name','" + cmbShowName.Text.Trim() + "','Show Narration','" + cmbBillRegNarration.Text.Trim() + "','Show Area','" + cmbArea.Text.Trim() + "','Vertical','" + cmbVertical.Text.Trim() + "','Show Grid','" + cmbShowGrid.Text.Trim() + "','','')";
				}
				if ((Operators.CompareString(cmbReportName.Text.Trim(), "Member Receipt Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Adjustment Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Member JV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "JV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "RV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "PV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "CONTRA Register", false) == 0))
				{
					if ((Operators.CompareString(cmbReportName.Text.Trim(), "RV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "PV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "CONTRA Register", false) == 0))
					{
						lblType.Text = cmbSubTranType.Text.Trim();
					}
					else
					{
						lblType.Text = "";
					}
					cmdText = ((Operators.CompareString(cmbReportName.Text.Trim(), "Member Receipt Register", false) != 0) ? ("Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Sort By','" + cmbRecRegSort.Text.Trim() + "','Narration','" + cmbRecRegNarration.Text.Trim() + "','SubTranType','" + lblType.Text.Trim() + "','','','','','','','','','','','','','','')") : ("Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Sort By','" + cmbRecRegSort.Text.Trim() + "','Narration','" + cmbRecRegNarration.Text.Trim() + "','ReportType','" + cmbRecRegType.Text.Trim() + "','','','','','','','','','','','','','','')"));
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Bank Reco", false) == 0)
				{
					cmdText = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(txtSrNo.Text.Trim()), 0)) + " ,'" + cmbReportName.Text.Trim() + "','" + txtReportTitle.Text.Trim() + "','','','Bank Name','" + cmbCashbank.Text.Trim() + "','Narration','" + cmbBrNarration.Text.Trim() + "','" + cmbCashbank.SelectedValue.ToString().Trim() + "','','','','','','','','','','','','','','','')";
				}
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				string cmdText2 = "Delete From Booksofaccount where ID =" + Conversions.ToString(Conversion.Val(lblID.Text.Trim())) + "";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
			}
		}
		Close();
	}

	public DataSet CommaConvert()
	{
		txtSrNo.Text = txtSrNo.Text.ToString().Replace("'", "''");
		DataSet result = default(DataSet);
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void cmbReportName_SelectedIndexChanged(object sender, EventArgs e)
	{
		Hideall();
		if ((Operators.CompareString(cmbReportName.Text.Trim(), "Income & Expenditure", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Balance Sheet", false) == 0))
		{
			grpIE.Visible = true;
			txtReportTitle.Visible = true;
			if (Operators.CompareString(cmbReportName.Text.Trim(), "Income & Expenditure", false) == 0)
			{
				txtReportTitle.Text = "Income & Expenditure A/c. for the period ended";
			}
			if (Operators.CompareString(cmbReportName.Text.Trim(), "Balance Sheet", false) == 0)
			{
				txtReportTitle.Text = "Balance Sheet As On";
			}
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Receipt & Payment", false) == 0)
		{
			grpRP.Visible = true;
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Trial Balance", false) == 0)
		{
			grptb.Visible = true;
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Cash /Bank Book", false) == 0)
		{
			txtReportTitle.Visible = true;
			txtReportTitle.Text = "Cash/Bank Book from ";
			grpCB.Visible = true;
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Ledger", false) == 0)
		{
			txtReportTitle.Visible = true;
			txtReportTitle.Text = "Account Ledger from ";
			grpLE.Visible = true;
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Member A/c", false) == 0)
		{
			grpMemAc.Visible = true;
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Member Register", false) == 0)
		{
			grpMemReg.Visible = true;
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Outstanding List", false) == 0)
		{
			grpMemOs.Visible = true;
		}
		if ((Operators.CompareString(cmbReportName.Text.Trim(), "Bill Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Debit Note Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Credit Note Register", false) == 0))
		{
			grpBillRegister.Visible = true;
		}
		if ((Operators.CompareString(cmbReportName.Text.Trim(), "Member Receipt Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Adjustment Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "Member JV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "JV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "PV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "RV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "CONTRA Register", false) == 0))
		{
			grpMemRecReg.Visible = true;
			if ((Operators.CompareString(cmbReportName.Text.Trim(), "PV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "RV Register", false) == 0) | (Operators.CompareString(cmbReportName.Text.Trim(), "CONTRA Register", false) == 0))
			{
				if (Operators.CompareString(cmbReportName.Text.Trim(), "PV Register", false) == 0)
				{
					lblType.Text = "Pymt";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "RV Register", false) == 0)
				{
					lblType.Text = "Rcpt";
				}
				if (Operators.CompareString(cmbReportName.Text.Trim(), "CONTRA Register", false) == 0)
				{
					lblType.Text = "Ctra";
				}
				cmbRecRegType.Visible = false;
				cmbSubTranType.Visible = false;
				if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
				{
					cmbSubTranType.Visible = true;
					OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= '" + lblType.Text + "' ) order by Sub_Abr asc", selectConnection);
					DataTable dataTable = new DataTable("SocTranType");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView3.DataSource = dataTable;
					DataGridView3.ReadOnly = true;
					DataGridView3.RowHeadersVisible = false;
					DataGridView3.AllowUserToAddRows = false;
					DataGridView3.Rows[0].Selected = true;
					cmbSubTranType.DataSource = dataTable;
					cmbSubTranType.DisplayMember = "Sub_Abr";
					cmbSubTranType.ValueMember = "ID";
					if (DataGridView3.RowCount == 1)
					{
						cmbSubTranType.Enabled = false;
					}
					else
					{
						cmbSubTranType.Enabled = true;
					}
				}
				else
				{
					cmbSubTranType.Visible = false;
				}
			}
			else
			{
				if (Operators.CompareString(cmbReportName.Text.Trim(), "Member Receipt Register", false) == 0)
				{
					cmbRecRegType.Visible = true;
				}
				else
				{
					cmbRecRegType.Visible = false;
				}
				cmbSubTranType.Visible = false;
			}
		}
		if (Operators.CompareString(cmbReportName.Text.Trim(), "Bank Reco", false) == 0)
		{
			grpBankReco.Visible = true;
			GetFillCashCmb();
			cmbBrNarration.Text = "No";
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

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}
}
