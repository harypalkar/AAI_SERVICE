using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmEmailMemberAccount : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("btnEmail")]
	private Button _btnEmail;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("lblMailError")]
	private Label _lblMailError;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbBldg")]
	private ComboBox _cmbBldg;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("txtbody")]
	private TextBox _txtbody;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSelectAll")]
	private Button _btnSelectAll;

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

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("grpPrintMemberAccount")]
	private GroupBox _grpPrintMemberAccount;

	[AccessedThroughProperty("cmbShowCashBank")]
	private ComboBox _cmbShowCashBank;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbMonthlyBreak")]
	private ComboBox _cmbMonthlyBreak;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("grpMain")]
	private GroupBox _grpMain;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("lblReportType")]
	private Label _lblReportType;

	[AccessedThroughProperty("grpPrintBldgReceipt")]
	private GroupBox _grpPrintBldgReceipt;

	[AccessedThroughProperty("grpBill")]
	private GroupBox _grpBill;

	[AccessedThroughProperty("rb9")]
	private RadioButton _rb9;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("chkServiceTax")]
	private CheckBox _chkServiceTax;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("chkPANNo")]
	private CheckBox _chkPANNo;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("cmbArrears")]
	private ComboBox _cmbArrears;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtBillHeading")]
	private TextBox _txtBillHeading;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("cmbArrearsBifurcation")]
	private ComboBox _cmbArrearsBifurcation;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("cmbBldgBill")]
	private ComboBox _cmbBldgBill;

	[AccessedThroughProperty("grpMemberRegister")]
	private GroupBox _grpMemberRegister;

	[AccessedThroughProperty("rb21")]
	private RadioButton _rb21;

	[AccessedThroughProperty("rb14")]
	private RadioButton _rb14;

	[AccessedThroughProperty("cmbNarrationMemberRegister")]
	private ComboBox _cmbNarrationMemberRegister;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("grpReceiptPeriod")]
	private GroupBox _grpReceiptPeriod;

	[AccessedThroughProperty("mtxtRecDateFrom")]
	private MaskedTextBox _mtxtRecDateFrom;

	[AccessedThroughProperty("mtxtRecDateTo")]
	private MaskedTextBox _mtxtRecDateTo;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("cmbNewPage")]
	private ComboBox _cmbNewPage;

	[AccessedThroughProperty("lblNewPage")]
	private Label _lblNewPage;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("cmbMailIdNo")]
	private ComboBox _cmbMailIdNo;

	[AccessedThroughProperty("btnShowReport")]
	private Button _btnShowReport;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("grpMail")]
	private GroupBox _grpMail;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	[AccessedThroughProperty("rb6")]
	private RadioButton _rb6;

	[AccessedThroughProperty("rb10")]
	private RadioButton _rb10;

	[AccessedThroughProperty("rb11")]
	private RadioButton _rb11;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("chkShowBifrucation")]
	private CheckBox _chkShowBifrucation;

	[AccessedThroughProperty("chkDouble")]
	private CheckBox _chkDouble;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("grpRecBifurcation")]
	private GroupBox _grpRecBifurcation;

	[AccessedThroughProperty("chkServiceTaxRec")]
	private CheckBox _chkServiceTaxRec;

	[AccessedThroughProperty("chkPanNoRec")]
	private CheckBox _chkPanNoRec;

	[AccessedThroughProperty("rb7")]
	private RadioButton _rb7;

	[AccessedThroughProperty("rb8")]
	private RadioButton _rb8;

	[AccessedThroughProperty("DataGridView12")]
	private DataGridView _DataGridView12;

	[AccessedThroughProperty("grpOutstanding")]
	private GroupBox _grpOutstanding;

	[AccessedThroughProperty("mtxtOsdate")]
	private MaskedTextBox _mtxtOsdate;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("txtNoTo")]
	private TextBox _txtNoTo;

	[AccessedThroughProperty("txtNoFrom")]
	private TextBox _txtNoFrom;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("txtBodyOs")]
	private TextBox _txtBodyOs;

	[AccessedThroughProperty("lblBlankReceipt")]
	private Label _lblBlankReceipt;

	[AccessedThroughProperty("cmbshowblankreceipt")]
	private ComboBox _cmbshowblankreceipt;

	[AccessedThroughProperty("rb12")]
	private RadioButton _rb12;

	[AccessedThroughProperty("lblSrNo")]
	private Label _lblSrNo;

	[AccessedThroughProperty("cmbSrNo")]
	private ComboBox _cmbSrNo;

	[AccessedThroughProperty("grpMemberConfirm")]
	private GroupBox _grpMemberConfirm;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("txtFooter")]
	private TextBox _txtFooter;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("txtDetail2")]
	private TextBox _txtDetail2;

	[AccessedThroughProperty("txtDetail1")]
	private TextBox _txtDetail1;

	[AccessedThroughProperty("txtSubjectLetter")]
	private TextBox _txtSubjectLetter;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("rb13")]
	private RadioButton _rb13;

	[AccessedThroughProperty("rb15")]
	private RadioButton _rb15;

	[AccessedThroughProperty("rb16")]
	private RadioButton _rb16;

	[AccessedThroughProperty("grpPdfMail")]
	private GroupBox _grpPdfMail;

	[AccessedThroughProperty("btnpdffileselect")]
	private Button _btnpdffileselect;

	[AccessedThroughProperty("txtDataPath")]
	private TextBox _txtDataPath;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("txtDate")]
	private TextBox _txtDate;

	[AccessedThroughProperty("grpOsLetter")]
	private GroupBox _grpOsLetter;

	[AccessedThroughProperty("txtLine5")]
	private TextBox _txtLine5;

	[AccessedThroughProperty("txtLine4")]
	private TextBox _txtLine4;

	[AccessedThroughProperty("txtLine3")]
	private TextBox _txtLine3;

	[AccessedThroughProperty("txtLine2")]
	private TextBox _txtLine2;

	[AccessedThroughProperty("txtLine1")]
	private TextBox _txtLine1;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("DataGridView13")]
	private DataGridView _DataGridView13;

	[AccessedThroughProperty("rb17")]
	private RadioButton _rb17;

	[AccessedThroughProperty("lblPBillNo")]
	private Label _lblPBillNo;

	[AccessedThroughProperty("txtPBillNo")]
	private TextBox _txtPBillNo;

	[AccessedThroughProperty("cmbQRcode")]
	private ComboBox _cmbQRcode;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("cmbSign")]
	private ComboBox _cmbSign;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("rb18")]
	private RadioButton _rb18;

	[AccessedThroughProperty("grpMemberCodeRange")]
	private GroupBox _grpMemberCodeRange;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("lblMemCodeFrom")]
	private Label _lblMemCodeFrom;

	[AccessedThroughProperty("lblMemNameFrom")]
	private Label _lblMemNameFrom;

	[AccessedThroughProperty("lblMemIdFrom")]
	private Label _lblMemIdFrom;

	[AccessedThroughProperty("lblMemCodeTo")]
	private Label _lblMemCodeTo;

	[AccessedThroughProperty("lblMemNameTo")]
	private Label _lblMemNameTo;

	[AccessedThroughProperty("lblMemIdTo")]
	private Label _lblMemIdTo;

	[AccessedThroughProperty("txtName2")]
	private TextBox _txtName2;

	[AccessedThroughProperty("chkName2")]
	private CheckBox _chkName2;

	private int rk;

	private string btext;

	private string mailidto;

	private string mailidfrom;

	private string mailidpassword;

	private string mailidto1;

	private string mailidto2;

	private DataTable dt1;

	private int VMemId;

	private int vRecCheck;

	private int vRowNo;

	private int vMailIdNo;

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

	internal virtual Button btnEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEmail_Click;
			if (_btnEmail != null)
			{
				_btnEmail.Click -= value2;
			}
			_btnEmail = value;
			if (_btnEmail != null)
			{
				_btnEmail.Click += value2;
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

	internal virtual Label lblMailError
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMailError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMailError = value;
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

	internal virtual ProgressBar pb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _pb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pb1 = value;
		}
	}

	internal virtual TextBox txtbody
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbody;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtbody = value;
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

	internal virtual Button btnSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectAll_Click;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click -= value2;
			}
			_btnSelectAll = value;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click += value2;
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
			EventHandler value2 = mtxtDateTo_Validated;
			EventHandler value3 = mtxtDateTo_GotFocus;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.Validated -= value2;
				_mtxtDateTo.GotFocus -= value3;
			}
			_mtxtDateTo = value;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.Validated += value2;
				_mtxtDateTo.GotFocus += value3;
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

	internal virtual GroupBox grpPrintMemberAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrintMemberAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrintMemberAccount = value;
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

	internal virtual GroupBox grpMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMain = value;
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

	internal virtual Label lblReportType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReportType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReportType = value;
		}
	}

	internal virtual GroupBox grpPrintBldgReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrintBldgReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrintBldgReceipt = value;
		}
	}

	internal virtual GroupBox grpBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBill = value;
		}
	}

	internal virtual RadioButton rb9
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb9 = value;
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
			_rb4 = value;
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
			_rb3 = value;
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

	internal virtual CheckBox chkServiceTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkServiceTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkServiceTax = value;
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

	internal virtual CheckBox chkPANNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPANNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPANNo = value;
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

	internal virtual ComboBox cmbArrears
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbArrears;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbArrears = value;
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

	internal virtual TextBox txtBillHeading
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillHeading;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBillHeading = value;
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

	internal virtual ComboBox cmbArrearsBifurcation
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbArrearsBifurcation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbArrearsBifurcation = value;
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

	internal virtual ComboBox cmbBldgBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBldgBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBldgBill = value;
		}
	}

	internal virtual GroupBox grpMemberRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemberRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemberRegister = value;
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

	internal virtual ComboBox cmbNarrationMemberRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNarrationMemberRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbNarrationMemberRegister = value;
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

	internal virtual GroupBox grpReceiptPeriod
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpReceiptPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpReceiptPeriod = value;
		}
	}

	internal virtual MaskedTextBox mtxtRecDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtRecDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtRecDateFrom_Validated;
			KeyEventHandler value3 = mtxtRecDateFrom_KeyDown;
			EventHandler value4 = mtxtRecDateFrom_GotFocus;
			if (_mtxtRecDateFrom != null)
			{
				_mtxtRecDateFrom.Validated -= value2;
				_mtxtRecDateFrom.KeyDown -= value3;
				_mtxtRecDateFrom.GotFocus -= value4;
			}
			_mtxtRecDateFrom = value;
			if (_mtxtRecDateFrom != null)
			{
				_mtxtRecDateFrom.Validated += value2;
				_mtxtRecDateFrom.KeyDown += value3;
				_mtxtRecDateFrom.GotFocus += value4;
			}
		}
	}

	internal virtual MaskedTextBox mtxtRecDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtRecDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtRecDateTo_Validated;
			EventHandler value3 = mtxtRecDateTo_GotFocus;
			if (_mtxtRecDateTo != null)
			{
				_mtxtRecDateTo.Validated -= value2;
				_mtxtRecDateTo.GotFocus -= value3;
			}
			_mtxtRecDateTo = value;
			if (_mtxtRecDateTo != null)
			{
				_mtxtRecDateTo.Validated += value2;
				_mtxtRecDateTo.GotFocus += value3;
			}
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

	internal virtual DataGridView DataGridView10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView10 = value;
		}
	}

	internal virtual ComboBox cmbNewPage
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNewPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbNewPage = value;
		}
	}

	internal virtual Label lblNewPage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewPage = value;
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

	internal virtual ComboBox cmbMailIdNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMailIdNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMailIdNo = value;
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

	internal virtual DataGridView DataGridView11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView11 = value;
		}
	}

	internal virtual GroupBox grpMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMail = value;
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
			_rb5 = value;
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
			_rb6 = value;
		}
	}

	internal virtual RadioButton rb10
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb10 = value;
		}
	}

	internal virtual RadioButton rb11
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb11 = value;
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
			_rb2 = value;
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
			_rb1 = value;
		}
	}

	internal virtual CheckBox chkShowBifrucation
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowBifrucation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowBifrucation = value;
		}
	}

	internal virtual CheckBox chkDouble
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDouble;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDouble = value;
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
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

	internal virtual GroupBox grpRecBifurcation
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpRecBifurcation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpRecBifurcation = value;
		}
	}

	internal virtual CheckBox chkServiceTaxRec
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkServiceTaxRec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkServiceTaxRec = value;
		}
	}

	internal virtual CheckBox chkPanNoRec
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPanNoRec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPanNoRec = value;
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
			_rb7 = value;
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
			_rb8 = value;
		}
	}

	internal virtual DataGridView DataGridView12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView12 = value;
		}
	}

	internal virtual GroupBox grpOutstanding
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOutstanding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOutstanding = value;
		}
	}

	internal virtual MaskedTextBox mtxtOsdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtOsdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtOsdate = value;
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

	internal virtual TextBox txtNoTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNoTo = value;
		}
	}

	internal virtual TextBox txtNoFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNoFrom = value;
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

	internal virtual TextBox txtBodyOs
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBodyOs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBodyOs = value;
		}
	}

	internal virtual Label lblBlankReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBlankReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBlankReceipt = value;
		}
	}

	internal virtual ComboBox cmbshowblankreceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbshowblankreceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbshowblankreceipt = value;
		}
	}

	internal virtual RadioButton rb12
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb12 = value;
		}
	}

	internal virtual Label lblSrNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSrNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSrNo = value;
		}
	}

	internal virtual ComboBox cmbSrNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSrNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSrNo = value;
		}
	}

	internal virtual GroupBox grpMemberConfirm
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemberConfirm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemberConfirm = value;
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
			_txtFooter = value;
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
			_txtDetail2 = value;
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
			_txtDetail1 = value;
		}
	}

	internal virtual TextBox txtSubjectLetter
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubjectLetter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSubjectLetter = value;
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

	internal virtual RadioButton rb13
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb13 = value;
		}
	}

	internal virtual RadioButton rb15
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb15 = value;
		}
	}

	internal virtual RadioButton rb16
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb16 = value;
		}
	}

	internal virtual GroupBox grpPdfMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPdfMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPdfMail = value;
		}
	}

	internal virtual Button btnpdffileselect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnpdffileselect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnpdffileselect_Click;
			if (_btnpdffileselect != null)
			{
				_btnpdffileselect.Click -= value2;
			}
			_btnpdffileselect = value;
			if (_btnpdffileselect != null)
			{
				_btnpdffileselect.Click += value2;
			}
		}
	}

	internal virtual TextBox txtDataPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDataPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDataPath = value;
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

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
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

	internal virtual GroupBox grpOsLetter
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOsLetter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOsLetter = value;
		}
	}

	internal virtual TextBox txtLine5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLine5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLine5 = value;
		}
	}

	internal virtual TextBox txtLine4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLine4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLine4 = value;
		}
	}

	internal virtual TextBox txtLine3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLine3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLine3 = value;
		}
	}

	internal virtual TextBox txtLine2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLine2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLine2 = value;
		}
	}

	internal virtual TextBox txtLine1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLine1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLine1 = value;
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

	internal virtual DataGridView DataGridView13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView13 = value;
		}
	}

	internal virtual RadioButton rb17
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb17 = value;
		}
	}

	internal virtual Label lblPBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPBillNo = value;
		}
	}

	internal virtual TextBox txtPBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPBillNo = value;
		}
	}

	internal virtual ComboBox cmbQRcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbQRcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbQRcode = value;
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

	internal virtual ComboBox cmbSign
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSign = value;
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

	internal virtual RadioButton rb18
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb18 = value;
		}
	}

	internal virtual GroupBox grpMemberCodeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemberCodeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemberCodeRange = value;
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
			EventHandler value2 = txtMemCodeFrom_Validated;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated -= value2;
			}
			_txtMemCodeFrom = value;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated += value2;
			}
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
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.Validated -= value2;
			}
			_txtMemCodeTo = value;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.Validated += value2;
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

	internal virtual TextBox txtName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName2 = value;
		}
	}

	internal virtual CheckBox chkName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkName2 = value;
		}
	}

	public frmEmailMemberAccount()
	{
		base.KeyDown += frmEmailMemberAccount_KeyDown;
		base.Load += frmEmailMemberAccount_Load;
		__ENCAddToList(this);
		dt1 = new DataTable();
		vRecCheck = 0;
		vMailIdNo = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmEmailMemberAccount));
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.btnEmail = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.lblMailError = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbBldg = new System.Windows.Forms.ComboBox();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.lblMemIdTo = new System.Windows.Forms.Label();
		this.rb18 = new System.Windows.Forms.RadioButton();
		this.lblMemNameTo = new System.Windows.Forms.Label();
		this.rb17 = new System.Windows.Forms.RadioButton();
		this.lblMemCodeTo = new System.Windows.Forms.Label();
		this.DataGridView13 = new System.Windows.Forms.DataGridView();
		this.lblMemIdFrom = new System.Windows.Forms.Label();
		this.rb16 = new System.Windows.Forms.RadioButton();
		this.lblMemNameFrom = new System.Windows.Forms.Label();
		this.rb15 = new System.Windows.Forms.RadioButton();
		this.lblMemCodeFrom = new System.Windows.Forms.Label();
		this.rb13 = new System.Windows.Forms.RadioButton();
		this.rb12 = new System.Windows.Forms.RadioButton();
		this.DataGridView12 = new System.Windows.Forms.DataGridView();
		this.rb8 = new System.Windows.Forms.RadioButton();
		this.rb7 = new System.Windows.Forms.RadioButton();
		this.rb10 = new System.Windows.Forms.RadioButton();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.lblReportType = new System.Windows.Forms.Label();
		this.rb11 = new System.Windows.Forms.RadioButton();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.Label6 = new System.Windows.Forms.Label();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.cmbShowCashBank = new System.Windows.Forms.ComboBox();
		this.rb6 = new System.Windows.Forms.RadioButton();
		this.rb9 = new System.Windows.Forms.RadioButton();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.txtbody = new System.Windows.Forms.TextBox();
		this.txtSubject = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnSelectAll = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpPeriod = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpMemberRegister = new System.Windows.Forms.GroupBox();
		this.rb21 = new System.Windows.Forms.RadioButton();
		this.rb14 = new System.Windows.Forms.RadioButton();
		this.cmbNarrationMemberRegister = new System.Windows.Forms.ComboBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.grpPrintMemberAccount = new System.Windows.Forms.GroupBox();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.cmbMonthlyBreak = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.grpMain = new System.Windows.Forms.GroupBox();
		this.grpOutstanding = new System.Windows.Forms.GroupBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.mtxtOsdate = new System.Windows.Forms.MaskedTextBox();
		this.btnShowReport = new System.Windows.Forms.Button();
		this.grpReceiptPeriod = new System.Windows.Forms.GroupBox();
		this.mtxtRecDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtRecDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.grpPrintBldgReceipt = new System.Windows.Forms.GroupBox();
		this.grpRecBifurcation = new System.Windows.Forms.GroupBox();
		this.chkServiceTaxRec = new System.Windows.Forms.CheckBox();
		this.chkPanNoRec = new System.Windows.Forms.CheckBox();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.Label21 = new System.Windows.Forms.Label();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.chkDouble = new System.Windows.Forms.CheckBox();
		this.chkShowBifrucation = new System.Windows.Forms.CheckBox();
		this.grpBill = new System.Windows.Forms.GroupBox();
		this.chkName2 = new System.Windows.Forms.CheckBox();
		this.txtName2 = new System.Windows.Forms.TextBox();
		this.cmbSign = new System.Windows.Forms.ComboBox();
		this.Label38 = new System.Windows.Forms.Label();
		this.cmbQRcode = new System.Windows.Forms.ComboBox();
		this.lblPBillNo = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.txtPBillNo = new System.Windows.Forms.TextBox();
		this.lblSrNo = new System.Windows.Forms.Label();
		this.cmbSrNo = new System.Windows.Forms.ComboBox();
		this.lblBlankReceipt = new System.Windows.Forms.Label();
		this.cmbshowblankreceipt = new System.Windows.Forms.ComboBox();
		this.cmbNewPage = new System.Windows.Forms.ComboBox();
		this.lblNewPage = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.chkServiceTax = new System.Windows.Forms.CheckBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.chkPANNo = new System.Windows.Forms.CheckBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.cmbArrears = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtBillHeading = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.cmbArrearsBifurcation = new System.Windows.Forms.ComboBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.cmbBldgBill = new System.Windows.Forms.ComboBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.grpPdfMail = new System.Windows.Forms.GroupBox();
		this.btnpdffileselect = new System.Windows.Forms.Button();
		this.txtDataPath = new System.Windows.Forms.TextBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.cmbMailIdNo = new System.Windows.Forms.ComboBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.grpMail = new System.Windows.Forms.GroupBox();
		this.grpOsLetter = new System.Windows.Forms.GroupBox();
		this.Label37 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.txtLine5 = new System.Windows.Forms.TextBox();
		this.txtLine4 = new System.Windows.Forms.TextBox();
		this.txtLine3 = new System.Windows.Forms.TextBox();
		this.txtLine2 = new System.Windows.Forms.TextBox();
		this.txtLine1 = new System.Windows.Forms.TextBox();
		this.txtBodyOs = new System.Windows.Forms.TextBox();
		this.grpMemberConfirm = new System.Windows.Forms.GroupBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.txtDate = new System.Windows.Forms.TextBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.txtFooter = new System.Windows.Forms.TextBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.txtDetail2 = new System.Windows.Forms.TextBox();
		this.txtDetail1 = new System.Windows.Forms.TextBox();
		this.txtSubjectLetter = new System.Windows.Forms.TextBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.grpMemberCodeRange = new System.Windows.Forms.GroupBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label39 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView13).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		this.grpPeriod.SuspendLayout();
		this.grpMemberRegister.SuspendLayout();
		this.grpPrintMemberAccount.SuspendLayout();
		this.grpMain.SuspendLayout();
		this.grpOutstanding.SuspendLayout();
		this.grpReceiptPeriod.SuspendLayout();
		this.grpPrintBldgReceipt.SuspendLayout();
		this.grpRecBifurcation.SuspendLayout();
		this.grpBill.SuspendLayout();
		this.grpPdfMail.SuspendLayout();
		this.grpMail.SuspendLayout();
		this.grpOsLetter.SuspendLayout();
		this.grpMemberConfirm.SuspendLayout();
		this.grpMemberCodeRange.SuspendLayout();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		System.Drawing.Point location = new System.Drawing.Point(0, 9);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		System.Drawing.Size size = new System.Drawing.Size(687, 572);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 7;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(10, 58);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(31, 13);
		label2.Size = size;
		this.lblType.TabIndex = 29;
		this.lblType.Text = "Type";
		this.btnEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnEmail;
		location = new System.Drawing.Point(25, 219);
		button.Location = location;
		this.btnEmail.Name = "btnEmail";
		System.Windows.Forms.Button button2 = this.btnEmail;
		size = new System.Drawing.Size(119, 33);
		button2.Size = size;
		this.btnEmail.TabIndex = 8;
		this.btnEmail.Text = "Send Mail";
		this.btnEmail.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(33, 45);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 33;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(31, 27);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 34;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(31, 12);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(12, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 35;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(43, 28);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 11);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 36;
		this.lblMailError.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMailError;
		location = new System.Drawing.Point(7, 32);
		label3.Location = location;
		this.lblMailError.Name = "lblMailError";
		System.Windows.Forms.Label label4 = this.lblMailError;
		size = new System.Drawing.Size(21, 13);
		label4.Size = size;
		this.lblMailError.TabIndex = 37;
		this.lblMailError.Text = "No";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(14, 20);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(82, 13);
		label6.Size = size;
		this.Label2.TabIndex = 39;
		this.Label2.Text = "Print Bldg/Wing";
		this.cmbBldg.FormattingEnabled = true;
		this.cmbBldg.ItemHeight = 13;
		this.cmbBldg.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbBldg;
		location = new System.Drawing.Point(116, 15);
		comboBox.Location = location;
		this.cmbBldg.Name = "cmbBldg";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbBldg;
		size = new System.Drawing.Size(130, 21);
		comboBox2.Size = size;
		this.cmbBldg.TabIndex = 4;
		this.cmbBldg.Text = "Yes";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(10, 28);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 40;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(10, 45);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 41;
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDateFrom;
		location = new System.Drawing.Point(10, 76);
		label7.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label8 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "Label4";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateTo;
		location = new System.Drawing.Point(6, 45);
		label9.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label10 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "Label4";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(10, 12);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 44;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(86, 68);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(10, 11);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 45;
		this.grpVisible.Controls.Add(this.lblMemIdTo);
		this.grpVisible.Controls.Add(this.rb18);
		this.grpVisible.Controls.Add(this.lblMemNameTo);
		this.grpVisible.Controls.Add(this.rb17);
		this.grpVisible.Controls.Add(this.lblMemCodeTo);
		this.grpVisible.Controls.Add(this.DataGridView13);
		this.grpVisible.Controls.Add(this.lblMemIdFrom);
		this.grpVisible.Controls.Add(this.rb16);
		this.grpVisible.Controls.Add(this.lblMemNameFrom);
		this.grpVisible.Controls.Add(this.rb15);
		this.grpVisible.Controls.Add(this.lblMemCodeFrom);
		this.grpVisible.Controls.Add(this.rb13);
		this.grpVisible.Controls.Add(this.rb12);
		this.grpVisible.Controls.Add(this.DataGridView12);
		this.grpVisible.Controls.Add(this.rb8);
		this.grpVisible.Controls.Add(this.rb7);
		this.grpVisible.Controls.Add(this.rb10);
		this.grpVisible.Controls.Add(this.DataGridView11);
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.lblReportType);
		this.grpVisible.Controls.Add(this.rb11);
		this.grpVisible.Controls.Add(this.DataGridView10);
		this.grpVisible.Controls.Add(this.Label6);
		this.grpVisible.Controls.Add(this.rb5);
		this.grpVisible.Controls.Add(this.cmbShowCashBank);
		this.grpVisible.Controls.Add(this.rb6);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.lblMailError);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.rb9);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.rb4);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.rb3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(33, 44);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(190, 515);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 46;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.lblMemIdTo.AutoSize = true;
		this.lblMemIdTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label11 = this.lblMemIdTo;
		location = new System.Drawing.Point(76, 122);
		label11.Location = location;
		this.lblMemIdTo.Name = "lblMemIdTo";
		System.Windows.Forms.Label label12 = this.lblMemIdTo;
		size = new System.Drawing.Size(45, 16);
		label12.Size = size;
		this.lblMemIdTo.TabIndex = 123;
		this.lblMemIdTo.Text = "Code";
		this.rb18.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb18;
		location = new System.Drawing.Point(6, 462);
		radioButton.Location = location;
		this.rb18.Name = "rb18";
		System.Windows.Forms.RadioButton radioButton2 = this.rb18;
		size = new System.Drawing.Size(262, 17);
		radioButton2.Size = size;
		this.rb18.TabIndex = 116;
		this.rb18.TabStop = true;
		this.rb18.Text = "12.Full Page - 21 Head (Bill with Receipt) Format-2";
		this.rb18.UseVisualStyleBackColor = true;
		this.lblMemNameTo.AutoSize = true;
		this.lblMemNameTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label13 = this.lblMemNameTo;
		location = new System.Drawing.Point(76, 104);
		label13.Location = location;
		this.lblMemNameTo.Name = "lblMemNameTo";
		System.Windows.Forms.Label label14 = this.lblMemNameTo;
		size = new System.Drawing.Size(12, 16);
		label14.Size = size;
		this.lblMemNameTo.TabIndex = 122;
		this.lblMemNameTo.Text = ".";
		this.rb17.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb17;
		location = new System.Drawing.Point(6, 444);
		radioButton3.Location = location;
		this.rb17.Name = "rb17";
		System.Windows.Forms.RadioButton radioButton4 = this.rb17;
		size = new System.Drawing.Size(262, 17);
		radioButton4.Size = size;
		this.rb17.TabIndex = 115;
		this.rb17.TabStop = true;
		this.rb17.Text = "11.Full Page - 21 Head (Bill with Receipt) Format-1";
		this.rb17.UseVisualStyleBackColor = true;
		this.lblMemCodeTo.AutoSize = true;
		this.lblMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label15 = this.lblMemCodeTo;
		location = new System.Drawing.Point(76, 88);
		label15.Location = location;
		this.lblMemCodeTo.Name = "lblMemCodeTo";
		System.Windows.Forms.Label label16 = this.lblMemCodeTo;
		size = new System.Drawing.Size(45, 16);
		label16.Size = size;
		this.lblMemCodeTo.TabIndex = 121;
		this.lblMemCodeTo.Text = "Code";
		this.DataGridView13.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView13;
		location = new System.Drawing.Point(123, 28);
		dataGridView19.Location = location;
		this.DataGridView13.Name = "DataGridView13";
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView13;
		size = new System.Drawing.Size(10, 10);
		dataGridView20.Size = size;
		this.DataGridView13.TabIndex = 114;
		this.lblMemIdFrom.AutoSize = true;
		this.lblMemIdFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label17 = this.lblMemIdFrom;
		location = new System.Drawing.Point(123, 123);
		label17.Location = location;
		this.lblMemIdFrom.Name = "lblMemIdFrom";
		System.Windows.Forms.Label label18 = this.lblMemIdFrom;
		size = new System.Drawing.Size(45, 16);
		label18.Size = size;
		this.lblMemIdFrom.TabIndex = 120;
		this.lblMemIdFrom.Text = "Code";
		this.rb16.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb16;
		location = new System.Drawing.Point(6, 421);
		radioButton5.Location = location;
		this.rb16.Name = "rb16";
		System.Windows.Forms.RadioButton radioButton6 = this.rb16;
		size = new System.Drawing.Size(274, 17);
		radioButton6.Size = size;
		this.rb16.TabIndex = 113;
		this.rb16.TabStop = true;
		this.rb16.Text = "12. Full Page - 21 Head New GST WITH ADDRESS";
		this.rb16.UseVisualStyleBackColor = true;
		this.lblMemNameFrom.AutoSize = true;
		this.lblMemNameFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.lblMemNameFrom;
		location = new System.Drawing.Point(123, 102);
		label19.Location = location;
		this.lblMemNameFrom.Name = "lblMemNameFrom";
		System.Windows.Forms.Label label20 = this.lblMemNameFrom;
		size = new System.Drawing.Size(12, 16);
		label20.Size = size;
		this.lblMemNameFrom.TabIndex = 119;
		this.lblMemNameFrom.Text = ".";
		this.rb15.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb15;
		location = new System.Drawing.Point(6, 399);
		radioButton7.Location = location;
		this.rb15.Name = "rb15";
		System.Windows.Forms.RadioButton radioButton8 = this.rb15;
		size = new System.Drawing.Size(287, 17);
		radioButton8.Size = size;
		this.rb15.TabIndex = 112;
		this.rb15.TabStop = true;
		this.rb15.Text = "12. Full Page - 21 Head New (Bill with Receipt)(Marathi)";
		this.rb15.UseVisualStyleBackColor = true;
		this.lblMemCodeFrom.AutoSize = true;
		this.lblMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label21 = this.lblMemCodeFrom;
		location = new System.Drawing.Point(123, 87);
		label21.Location = location;
		this.lblMemCodeFrom.Name = "lblMemCodeFrom";
		System.Windows.Forms.Label label22 = this.lblMemCodeFrom;
		size = new System.Drawing.Size(45, 16);
		label22.Size = size;
		this.lblMemCodeFrom.TabIndex = 98;
		this.lblMemCodeFrom.Text = "Code";
		this.rb13.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb13;
		location = new System.Drawing.Point(6, 376);
		radioButton9.Location = location;
		this.rb13.Name = "rb13";
		System.Windows.Forms.RadioButton radioButton10 = this.rb13;
		size = new System.Drawing.Size(162, 17);
		radioButton10.Size = size;
		this.rb13.TabIndex = 111;
		this.rb13.TabStop = true;
		this.rb13.Text = "Full Page 21 Heads (Marathi)";
		this.rb13.UseVisualStyleBackColor = true;
		this.rb12.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rb12;
		location = new System.Drawing.Point(6, 357);
		radioButton11.Location = location;
		this.rb12.Name = "rb12";
		System.Windows.Forms.RadioButton radioButton12 = this.rb12;
		size = new System.Drawing.Size(166, 17);
		radioButton12.Size = size;
		this.rb12.TabIndex = 110;
		this.rb12.TabStop = true;
		this.rb12.Text = "Full Page with receipt 21 New";
		this.rb12.UseVisualStyleBackColor = true;
		this.DataGridView12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView21 = this.DataGridView12;
		location = new System.Drawing.Point(107, 29);
		dataGridView21.Location = location;
		this.DataGridView12.Name = "DataGridView12";
		System.Windows.Forms.DataGridView dataGridView22 = this.DataGridView12;
		size = new System.Drawing.Size(10, 10);
		dataGridView22.Size = size;
		this.DataGridView12.TabIndex = 109;
		this.rb8.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rb8;
		location = new System.Drawing.Point(8, 334);
		radioButton13.Location = location;
		this.rb8.Name = "rb8";
		System.Windows.Forms.RadioButton radioButton14 = this.rb8;
		size = new System.Drawing.Size(104, 17);
		radioButton14.Size = size;
		this.rb8.TabIndex = 108;
		this.rb8.TabStop = true;
		this.rb8.Text = "GST1 Bill Format";
		this.rb8.UseVisualStyleBackColor = true;
		this.rb7.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rb7;
		location = new System.Drawing.Point(9, 311);
		radioButton15.Location = location;
		this.rb7.Name = "rb7";
		System.Windows.Forms.RadioButton radioButton16 = this.rb7;
		size = new System.Drawing.Size(98, 17);
		radioButton16.Size = size;
		this.rb7.TabIndex = 107;
		this.rb7.TabStop = true;
		this.rb7.Text = "GST Bill Format";
		this.rb7.UseVisualStyleBackColor = true;
		this.rb10.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.rb10;
		location = new System.Drawing.Point(10, 165);
		radioButton17.Location = location;
		this.rb10.Name = "rb10";
		System.Windows.Forms.RadioButton radioButton18 = this.rb10;
		size = new System.Drawing.Size(118, 17);
		radioButton18.Size = size;
		this.rb10.TabIndex = 105;
		this.rb10.TabStop = true;
		this.rb10.Text = "Full Page 21 Heads";
		this.rb10.UseVisualStyleBackColor = true;
		this.DataGridView11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView23 = this.DataGridView11;
		location = new System.Drawing.Point(32, 67);
		dataGridView23.Location = location;
		this.DataGridView11.Name = "DataGridView11";
		System.Windows.Forms.DataGridView dataGridView24 = this.DataGridView11;
		size = new System.Drawing.Size(11, 10);
		dataGridView24.Size = size;
		this.DataGridView11.TabIndex = 90;
		this.lblReportType.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblReportType;
		location = new System.Drawing.Point(-1, 59);
		label23.Location = location;
		this.lblReportType.Name = "lblReportType";
		System.Windows.Forms.Label label24 = this.lblReportType;
		size = new System.Drawing.Size(73, 13);
		label24.Size = size;
		this.lblReportType.TabIndex = 89;
		this.lblReportType.Text = "lblReportType";
		this.rb11.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.rb11;
		location = new System.Drawing.Point(9, 237);
		radioButton19.Location = location;
		this.rb11.Name = "rb11";
		System.Windows.Forms.RadioButton radioButton20 = this.rb11;
		size = new System.Drawing.Size(118, 17);
		radioButton20.Size = size;
		this.rb11.TabIndex = 106;
		this.rb11.TabStop = true;
		this.rb11.Text = "Full Page 21 Heads";
		this.rb11.UseVisualStyleBackColor = true;
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView25 = this.DataGridView10;
		location = new System.Drawing.Point(24, 59);
		dataGridView25.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		System.Windows.Forms.DataGridView dataGridView26 = this.DataGridView10;
		size = new System.Drawing.Size(11, 10);
		dataGridView26.Size = size;
		this.DataGridView10.TabIndex = 46;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label6;
		location = new System.Drawing.Point(-11, 58);
		label25.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label26 = this.Label6;
		size = new System.Drawing.Size(91, 13);
		label26.Size = size;
		this.Label6.TabIndex = 45;
		this.Label6.Text = "Show Cash/Bank";
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.rb5;
		location = new System.Drawing.Point(10, 191);
		radioButton21.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton22 = this.rb5;
		size = new System.Drawing.Size(154, 17);
		radioButton22.Size = size;
		this.rb5.TabIndex = 103;
		this.rb5.TabStop = true;
		this.rb5.Text = "Half Page 14 Head Vertical";
		this.rb5.UseVisualStyleBackColor = true;
		this.cmbShowCashBank.FormattingEnabled = true;
		this.cmbShowCashBank.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbShowCashBank;
		location = new System.Drawing.Point(2, 101);
		comboBox3.Location = location;
		this.cmbShowCashBank.Name = "cmbShowCashBank";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbShowCashBank;
		size = new System.Drawing.Size(57, 21);
		comboBox4.Size = size;
		this.cmbShowCashBank.TabIndex = 16;
		this.cmbShowCashBank.Text = "No";
		this.rb6.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton23 = this.rb6;
		location = new System.Drawing.Point(9, 214);
		radioButton23.Location = location;
		this.rb6.Name = "rb6";
		System.Windows.Forms.RadioButton radioButton24 = this.rb6;
		size = new System.Drawing.Size(154, 17);
		radioButton24.Size = size;
		this.rb6.TabIndex = 104;
		this.rb6.TabStop = true;
		this.rb6.Text = "Half Page 14 Head Vertical";
		this.rb6.UseVisualStyleBackColor = true;
		this.rb9.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton25 = this.rb9;
		location = new System.Drawing.Point(9, 288);
		radioButton25.Location = location;
		this.rb9.Name = "rb9";
		System.Windows.Forms.RadioButton radioButton26 = this.rb9;
		size = new System.Drawing.Size(118, 17);
		radioButton26.Size = size;
		this.rb9.TabIndex = 17;
		this.rb9.TabStop = true;
		this.rb9.Text = "Full Page 21 Heads";
		this.rb9.UseVisualStyleBackColor = true;
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton27 = this.rb4;
		location = new System.Drawing.Point(9, 260);
		radioButton27.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton28 = this.rb4;
		size = new System.Drawing.Size(118, 17);
		radioButton28.Size = size;
		this.rb4.TabIndex = 16;
		this.rb4.TabStop = true;
		this.rb4.Text = "Full Page 14 Heads";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton29 = this.rb3;
		location = new System.Drawing.Point(9, 137);
		radioButton29.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton30 = this.rb3;
		size = new System.Drawing.Size(121, 17);
		radioButton30.Size = size;
		this.rb3.TabIndex = 15;
		this.rb3.TabStop = true;
		this.rb3.Text = "Half Page 14 Heads";
		this.rb3.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(6, 250);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(279, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 47;
		System.Windows.Forms.TextBox textBox = this.txtbody;
		location = new System.Drawing.Point(9, 108);
		textBox.Location = location;
		this.txtbody.Multiline = true;
		this.txtbody.Name = "txtbody";
		System.Windows.Forms.TextBox textBox2 = this.txtbody;
		size = new System.Drawing.Size(277, 80);
		textBox2.Size = size;
		this.txtbody.TabIndex = 6;
		System.Windows.Forms.TextBox textBox3 = this.txtSubject;
		location = new System.Drawing.Point(10, 67);
		textBox3.Location = location;
		this.txtSubject.MaxLength = 200;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox4 = this.txtSubject;
		size = new System.Drawing.Size(276, 20);
		textBox4.Size = size;
		this.txtSubject.TabIndex = 5;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label1;
		location = new System.Drawing.Point(113, 49);
		label27.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label28 = this.Label1;
		size = new System.Drawing.Size(65, 13);
		label28.Size = size;
		this.Label1.TabIndex = 50;
		this.Label1.Text = "Mail Subject";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label3;
		location = new System.Drawing.Point(89, 90);
		label29.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label30 = this.Label3;
		size = new System.Drawing.Size(99, 13);
		label30.Size = size;
		this.Label3.TabIndex = 51;
		this.Label3.Text = "Mail Body Message";
		System.Windows.Forms.Button button3 = this.btnSelectAll;
		location = new System.Drawing.Point(38, 14);
		button3.Location = location;
		this.btnSelectAll.Name = "btnSelectAll";
		System.Windows.Forms.Button button4 = this.btnSelectAll;
		size = new System.Drawing.Size(222, 33);
		button4.Size = size;
		this.btnSelectAll.TabIndex = 7;
		this.btnSelectAll.Text = "Selecte All Member";
		this.btnSelectAll.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(483, 333);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpPeriod.Controls.Add(this.mtxtDateFrom);
		this.grpPeriod.Controls.Add(this.mtxtDateTo);
		this.grpPeriod.Controls.Add(this.Label4);
		this.grpPeriod.Controls.Add(this.grpMemberRegister);
		this.grpPeriod.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox3 = this.grpPeriod;
		location = new System.Drawing.Point(5, 8);
		groupBox3.Location = location;
		this.grpPeriod.Name = "grpPeriod";
		System.Windows.Forms.GroupBox groupBox4 = this.grpPeriod;
		size = new System.Drawing.Size(124, 71);
		groupBox4.Size = size;
		this.grpPeriod.TabIndex = 84;
		this.grpPeriod.TabStop = false;
		this.grpPeriod.Text = "Period Range";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(41, 14);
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
		location = new System.Drawing.Point(40, 42);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 8;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label4;
		location = new System.Drawing.Point(14, 47);
		label31.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label32 = this.Label4;
		size = new System.Drawing.Size(20, 13);
		label32.Size = size;
		this.Label4.TabIndex = 43;
		this.Label4.Text = "To";
		this.grpMemberRegister.Controls.Add(this.rb21);
		this.grpMemberRegister.Controls.Add(this.rb14);
		this.grpMemberRegister.Controls.Add(this.cmbNarrationMemberRegister);
		this.grpMemberRegister.Controls.Add(this.Label15);
		System.Windows.Forms.GroupBox groupBox5 = this.grpMemberRegister;
		location = new System.Drawing.Point(123, 0);
		groupBox5.Location = location;
		this.grpMemberRegister.Name = "grpMemberRegister";
		System.Windows.Forms.GroupBox groupBox6 = this.grpMemberRegister;
		size = new System.Drawing.Size(156, 84);
		groupBox6.Size = size;
		this.grpMemberRegister.TabIndex = 90;
		this.grpMemberRegister.TabStop = false;
		this.grpMemberRegister.Text = "GroupBox4";
		this.rb21.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton31 = this.rb21;
		location = new System.Drawing.Point(84, 24);
		radioButton31.Location = location;
		this.rb21.Name = "rb21";
		System.Windows.Forms.RadioButton radioButton32 = this.rb21;
		size = new System.Drawing.Size(66, 17);
		radioButton32.Size = size;
		this.rb21.TabIndex = 57;
		this.rb21.TabStop = true;
		this.rb21.Text = "21 Head";
		this.rb21.UseVisualStyleBackColor = true;
		this.rb14.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton33 = this.rb14;
		location = new System.Drawing.Point(8, 24);
		radioButton33.Location = location;
		this.rb14.Name = "rb14";
		System.Windows.Forms.RadioButton radioButton34 = this.rb14;
		size = new System.Drawing.Size(66, 17);
		radioButton34.Size = size;
		this.rb14.TabIndex = 56;
		this.rb14.TabStop = true;
		this.rb14.Text = "14 Head";
		this.rb14.UseVisualStyleBackColor = true;
		this.cmbNarrationMemberRegister.FormattingEnabled = true;
		this.cmbNarrationMemberRegister.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbNarrationMemberRegister;
		location = new System.Drawing.Point(96, 55);
		comboBox5.Location = location;
		this.cmbNarrationMemberRegister.Name = "cmbNarrationMemberRegister";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbNarrationMemberRegister;
		size = new System.Drawing.Size(57, 21);
		comboBox6.Size = size;
		this.cmbNarrationMemberRegister.TabIndex = 54;
		this.cmbNarrationMemberRegister.Text = "No";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label15;
		location = new System.Drawing.Point(6, 58);
		label33.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label34 = this.Label15;
		size = new System.Drawing.Size(80, 13);
		label34.Size = size;
		this.Label15.TabIndex = 55;
		this.Label15.Text = "Show Narration";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label5;
		location = new System.Drawing.Point(10, 19);
		label35.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label36 = this.Label5;
		size = new System.Drawing.Size(30, 13);
		label36.Size = size;
		this.Label5.TabIndex = 42;
		this.Label5.Text = "From";
		this.grpPrintMemberAccount.Controls.Add(this.cmbNarration);
		this.grpPrintMemberAccount.Controls.Add(this.Label7);
		this.grpPrintMemberAccount.Controls.Add(this.cmbMonthlyBreak);
		this.grpPrintMemberAccount.Controls.Add(this.Label8);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrintMemberAccount;
		location = new System.Drawing.Point(134, 10);
		groupBox7.Location = location;
		this.grpPrintMemberAccount.Name = "grpPrintMemberAccount";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrintMemberAccount;
		size = new System.Drawing.Size(154, 74);
		groupBox8.Size = size;
		this.grpPrintMemberAccount.TabIndex = 85;
		this.grpPrintMemberAccount.TabStop = false;
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbNarration;
		location = new System.Drawing.Point(87, 46);
		comboBox7.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox8.Size = size;
		this.cmbNarration.TabIndex = 15;
		this.cmbNarration.Text = "No";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label7;
		location = new System.Drawing.Point(11, 49);
		label37.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label38 = this.Label7;
		size = new System.Drawing.Size(50, 13);
		label38.Size = size;
		this.Label7.TabIndex = 26;
		this.Label7.Text = "Narration";
		this.cmbMonthlyBreak.FormattingEnabled = true;
		this.cmbMonthlyBreak.Items.AddRange(new object[2] { "Summary", "Detail" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbMonthlyBreak;
		location = new System.Drawing.Point(76, 18);
		comboBox9.Location = location;
		this.cmbMonthlyBreak.Name = "cmbMonthlyBreak";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbMonthlyBreak;
		size = new System.Drawing.Size(68, 21);
		comboBox10.Size = size;
		this.cmbMonthlyBreak.TabIndex = 14;
		this.cmbMonthlyBreak.Text = "Summary";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label8;
		location = new System.Drawing.Point(11, 21);
		label39.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label40 = this.Label8;
		size = new System.Drawing.Size(66, 13);
		label40.Size = size;
		this.Label8.TabIndex = 34;
		this.Label8.Text = "Report Type";
		this.grpMain.Controls.Add(this.grpOutstanding);
		this.grpMain.Controls.Add(this.btnShowReport);
		this.grpMain.Controls.Add(this.grpPrintMemberAccount);
		this.grpMain.Controls.Add(this.grpReceiptPeriod);
		this.grpMain.Controls.Add(this.grpPeriod);
		this.grpMain.Controls.Add(this.grpPrintBldgReceipt);
		System.Windows.Forms.GroupBox groupBox9 = this.grpMain;
		location = new System.Drawing.Point(697, 35);
		groupBox9.Location = location;
		this.grpMain.Name = "grpMain";
		System.Windows.Forms.GroupBox groupBox10 = this.grpMain;
		size = new System.Drawing.Size(289, 270);
		groupBox10.Size = size;
		this.grpMain.TabIndex = 87;
		this.grpMain.TabStop = false;
		this.grpOutstanding.Controls.Add(this.Label25);
		this.grpOutstanding.Controls.Add(this.Label24);
		this.grpOutstanding.Controls.Add(this.txtNoTo);
		this.grpOutstanding.Controls.Add(this.txtNoFrom);
		this.grpOutstanding.Controls.Add(this.Label22);
		this.grpOutstanding.Controls.Add(this.Label23);
		this.grpOutstanding.Controls.Add(this.mtxtOsdate);
		System.Windows.Forms.GroupBox groupBox11 = this.grpOutstanding;
		location = new System.Drawing.Point(88, 82);
		groupBox11.Location = location;
		this.grpOutstanding.Name = "grpOutstanding";
		System.Windows.Forms.GroupBox groupBox12 = this.grpOutstanding;
		size = new System.Drawing.Size(128, 126);
		groupBox12.Size = size;
		this.grpOutstanding.TabIndex = 85;
		this.grpOutstanding.TabStop = false;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label25;
		location = new System.Drawing.Point(18, 10);
		label41.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label42 = this.Label25;
		size = new System.Drawing.Size(96, 13);
		label42.Size = size;
		this.Label25.TabIndex = 49;
		this.Label25.Text = "Outstanding As On";
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label24;
		location = new System.Drawing.Point(26, 60);
		label43.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label44 = this.Label24;
		size = new System.Drawing.Size(78, 13);
		label44.Size = size;
		this.Label24.TabIndex = 48;
		this.Label24.Text = "Amount Range";
		System.Windows.Forms.TextBox textBox5 = this.txtNoTo;
		location = new System.Drawing.Point(44, 101);
		textBox5.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox6 = this.txtNoTo;
		size = new System.Drawing.Size(78, 20);
		textBox6.Size = size;
		this.txtNoTo.TabIndex = 45;
		this.txtNoTo.Text = "9999999999";
		System.Windows.Forms.TextBox textBox7 = this.txtNoFrom;
		location = new System.Drawing.Point(44, 77);
		textBox7.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox8 = this.txtNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox8.Size = size;
		this.txtNoFrom.TabIndex = 44;
		this.txtNoFrom.Text = "1";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label22;
		location = new System.Drawing.Point(6, 103);
		label45.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label46 = this.Label22;
		size = new System.Drawing.Size(20, 13);
		label46.Size = size;
		this.Label22.TabIndex = 47;
		this.Label22.Text = "To";
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label23;
		location = new System.Drawing.Point(6, 82);
		label47.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label48 = this.Label23;
		size = new System.Drawing.Size(30, 13);
		label48.Size = size;
		this.Label23.TabIndex = 46;
		this.Label23.Text = "From";
		this.mtxtOsdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtOsdate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox5 = this.mtxtOsdate;
		location = new System.Drawing.Point(29, 25);
		maskedTextBox5.Location = location;
		this.mtxtOsdate.Mask = "00/00/0000";
		this.mtxtOsdate.Name = "mtxtOsdate";
		System.Windows.Forms.MaskedTextBox maskedTextBox6 = this.mtxtOsdate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox6.Size = size;
		this.mtxtOsdate.TabIndex = 8;
		this.mtxtOsdate.ValidatingType = typeof(System.DateTime);
		System.Windows.Forms.Button button7 = this.btnShowReport;
		location = new System.Drawing.Point(110, 232);
		button7.Location = location;
		this.btnShowReport.Name = "btnShowReport";
		System.Windows.Forms.Button button8 = this.btnShowReport;
		size = new System.Drawing.Size(96, 33);
		button8.Size = size;
		this.btnShowReport.TabIndex = 105;
		this.btnShowReport.Text = "Show Report";
		this.btnShowReport.UseVisualStyleBackColor = true;
		this.grpReceiptPeriod.Controls.Add(this.mtxtRecDateFrom);
		this.grpReceiptPeriod.Controls.Add(this.mtxtRecDateTo);
		this.grpReceiptPeriod.Controls.Add(this.Label16);
		this.grpReceiptPeriod.Controls.Add(this.Label17);
		System.Windows.Forms.GroupBox groupBox13 = this.grpReceiptPeriod;
		location = new System.Drawing.Point(141, 14);
		groupBox13.Location = location;
		this.grpReceiptPeriod.Name = "grpReceiptPeriod";
		System.Windows.Forms.GroupBox groupBox14 = this.grpReceiptPeriod;
		size = new System.Drawing.Size(137, 69);
		groupBox14.Size = size;
		this.grpReceiptPeriod.TabIndex = 85;
		this.grpReceiptPeriod.TabStop = false;
		this.grpReceiptPeriod.Text = "Receipt Period Range";
		this.mtxtRecDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtRecDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox7 = this.mtxtRecDateFrom;
		location = new System.Drawing.Point(46, 14);
		maskedTextBox7.Location = location;
		this.mtxtRecDateFrom.Mask = "00/00/0000";
		this.mtxtRecDateFrom.Name = "mtxtRecDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox8 = this.mtxtRecDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox8.Size = size;
		this.mtxtRecDateFrom.TabIndex = 7;
		this.mtxtRecDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtRecDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtRecDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox9 = this.mtxtRecDateTo;
		location = new System.Drawing.Point(46, 42);
		maskedTextBox9.Location = location;
		this.mtxtRecDateTo.Mask = "00/00/0000";
		this.mtxtRecDateTo.Name = "mtxtRecDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox10 = this.mtxtRecDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox10.Size = size;
		this.mtxtRecDateTo.TabIndex = 8;
		this.mtxtRecDateTo.ValidatingType = typeof(System.DateTime);
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label16;
		location = new System.Drawing.Point(14, 47);
		label49.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label50 = this.Label16;
		size = new System.Drawing.Size(20, 13);
		label50.Size = size;
		this.Label16.TabIndex = 43;
		this.Label16.Text = "To";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label17;
		location = new System.Drawing.Point(10, 19);
		label51.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label52 = this.Label17;
		size = new System.Drawing.Size(30, 13);
		label52.Size = size;
		this.Label17.TabIndex = 42;
		this.Label17.Text = "From";
		this.grpPrintBldgReceipt.Controls.Add(this.grpRecBifurcation);
		this.grpPrintBldgReceipt.Controls.Add(this.Label2);
		this.grpPrintBldgReceipt.Controls.Add(this.cmbBldg);
		System.Windows.Forms.GroupBox groupBox15 = this.grpPrintBldgReceipt;
		location = new System.Drawing.Point(2, 83);
		groupBox15.Location = location;
		this.grpPrintBldgReceipt.Name = "grpPrintBldgReceipt";
		System.Windows.Forms.GroupBox groupBox16 = this.grpPrintBldgReceipt;
		size = new System.Drawing.Size(284, 139);
		groupBox16.Size = size;
		this.grpPrintBldgReceipt.TabIndex = 87;
		this.grpPrintBldgReceipt.TabStop = false;
		this.grpRecBifurcation.Controls.Add(this.chkServiceTaxRec);
		this.grpRecBifurcation.Controls.Add(this.chkPanNoRec);
		this.grpRecBifurcation.Controls.Add(this.ComboBox1);
		this.grpRecBifurcation.Controls.Add(this.rb2);
		this.grpRecBifurcation.Controls.Add(this.Label21);
		this.grpRecBifurcation.Controls.Add(this.rb1);
		this.grpRecBifurcation.Controls.Add(this.chkDouble);
		this.grpRecBifurcation.Controls.Add(this.chkShowBifrucation);
		System.Windows.Forms.GroupBox groupBox17 = this.grpRecBifurcation;
		location = new System.Drawing.Point(6, 36);
		groupBox17.Location = location;
		this.grpRecBifurcation.Name = "grpRecBifurcation";
		System.Windows.Forms.GroupBox groupBox18 = this.grpRecBifurcation;
		size = new System.Drawing.Size(274, 98);
		groupBox18.Size = size;
		this.grpRecBifurcation.TabIndex = 54;
		this.grpRecBifurcation.TabStop = false;
		this.chkServiceTaxRec.AutoSize = true;
		this.chkServiceTaxRec.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkServiceTaxRec;
		location = new System.Drawing.Point(134, 78);
		checkBox.Location = location;
		this.chkServiceTaxRec.Name = "chkServiceTaxRec";
		System.Windows.Forms.CheckBox checkBox2 = this.chkServiceTaxRec;
		size = new System.Drawing.Size(77, 17);
		checkBox2.Size = size;
		this.chkServiceTaxRec.TabIndex = 55;
		this.chkServiceTaxRec.Text = "S.TAX No.";
		this.chkServiceTaxRec.UseVisualStyleBackColor = true;
		this.chkPanNoRec.AutoSize = true;
		this.chkPanNoRec.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPanNoRec;
		location = new System.Drawing.Point(11, 81);
		checkBox3.Location = location;
		this.chkPanNoRec.Name = "chkPanNoRec";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPanNoRec;
		size = new System.Drawing.Size(68, 17);
		checkBox4.Size = size;
		this.chkPanNoRec.TabIndex = 54;
		this.chkPanNoRec.Text = "PAN No.";
		this.chkPanNoRec.UseVisualStyleBackColor = true;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox11 = this.ComboBox1;
		location = new System.Drawing.Point(113, 51);
		comboBox11.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox12 = this.ComboBox1;
		size = new System.Drawing.Size(130, 21);
		comboBox12.Size = size;
		this.ComboBox1.TabIndex = 49;
		this.ComboBox1.Text = "Yes";
		this.rb2.AutoSize = true;
		this.rb2.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton35 = this.rb2;
		location = new System.Drawing.Point(8, 35);
		radioButton35.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton36 = this.rb2;
		size = new System.Drawing.Size(69, 17);
		radioButton36.Size = size;
		this.rb2.TabIndex = 53;
		this.rb2.TabStop = true;
		this.rb2.Text = "Full Page";
		this.rb2.UseVisualStyleBackColor = true;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label21;
		location = new System.Drawing.Point(11, 57);
		label53.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label54 = this.Label21;
		size = new System.Drawing.Size(58, 13);
		label54.Size = size;
		this.Label21.TabIndex = 51;
		this.Label21.Text = "Blank A/c.";
		this.rb1.AutoSize = true;
		this.rb1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton37 = this.rb1;
		location = new System.Drawing.Point(139, 35);
		radioButton37.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton38 = this.rb1;
		size = new System.Drawing.Size(72, 17);
		radioButton38.Size = size;
		this.rb1.TabIndex = 52;
		this.rb1.TabStop = true;
		this.rb1.Text = "Half Page";
		this.rb1.UseVisualStyleBackColor = true;
		this.chkDouble.AutoSize = true;
		this.chkDouble.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkDouble;
		location = new System.Drawing.Point(127, 15);
		checkBox5.Location = location;
		this.chkDouble.Name = "chkDouble";
		System.Windows.Forms.CheckBox checkBox6 = this.chkDouble;
		size = new System.Drawing.Size(84, 17);
		checkBox6.Size = size;
		this.chkDouble.TabIndex = 50;
		this.chkDouble.Text = "Double Print";
		this.chkDouble.UseVisualStyleBackColor = true;
		this.chkShowBifrucation.AutoSize = true;
		this.chkShowBifrucation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkShowBifrucation;
		location = new System.Drawing.Point(8, 15);
		checkBox7.Location = location;
		this.chkShowBifrucation.Name = "chkShowBifrucation";
		System.Windows.Forms.CheckBox checkBox8 = this.chkShowBifrucation;
		size = new System.Drawing.Size(106, 17);
		checkBox8.Size = size;
		this.chkShowBifrucation.TabIndex = 48;
		this.chkShowBifrucation.Text = "Show Bifurcation";
		this.chkShowBifrucation.UseVisualStyleBackColor = true;
		this.grpBill.Controls.Add(this.chkName2);
		this.grpBill.Controls.Add(this.txtName2);
		this.grpBill.Controls.Add(this.cmbSign);
		this.grpBill.Controls.Add(this.Label38);
		this.grpBill.Controls.Add(this.cmbQRcode);
		this.grpBill.Controls.Add(this.lblPBillNo);
		this.grpBill.Controls.Add(this.Label19);
		this.grpBill.Controls.Add(this.txtPBillNo);
		this.grpBill.Controls.Add(this.lblSrNo);
		this.grpBill.Controls.Add(this.cmbSrNo);
		this.grpBill.Controls.Add(this.lblBlankReceipt);
		this.grpBill.Controls.Add(this.cmbshowblankreceipt);
		this.grpBill.Controls.Add(this.cmbNewPage);
		this.grpBill.Controls.Add(this.lblNewPage);
		this.grpBill.Controls.Add(this.Label27);
		this.grpBill.Controls.Add(this.chkServiceTax);
		this.grpBill.Controls.Add(this.Label9);
		this.grpBill.Controls.Add(this.chkPANNo);
		this.grpBill.Controls.Add(this.Label10);
		this.grpBill.Controls.Add(this.cmbArrears);
		this.grpBill.Controls.Add(this.Label11);
		this.grpBill.Controls.Add(this.txtBillHeading);
		this.grpBill.Controls.Add(this.Label12);
		this.grpBill.Controls.Add(this.cmbArrearsBifurcation);
		this.grpBill.Controls.Add(this.Label13);
		this.grpBill.Controls.Add(this.cmbBldgBill);
		this.grpBill.Controls.Add(this.Label14);
		this.grpBill.Controls.Add(this.cmbZero);
		System.Windows.Forms.GroupBox groupBox19 = this.grpBill;
		location = new System.Drawing.Point(704, 120);
		groupBox19.Location = location;
		this.grpBill.Name = "grpBill";
		System.Windows.Forms.GroupBox groupBox20 = this.grpBill;
		size = new System.Drawing.Size(280, 145);
		groupBox20.Size = size;
		this.grpBill.TabIndex = 87;
		this.grpBill.TabStop = false;
		this.chkName2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkName2;
		location = new System.Drawing.Point(148, 103);
		checkBox9.Location = location;
		this.chkName2.Name = "chkName2";
		System.Windows.Forms.CheckBox checkBox10 = this.chkName2;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chkName2.TabIndex = 122;
		this.chkName2.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox9 = this.txtName2;
		location = new System.Drawing.Point(103, 102);
		textBox9.Location = location;
		this.txtName2.MaxLength = 60;
		this.txtName2.Name = "txtName2";
		System.Windows.Forms.TextBox textBox10 = this.txtName2;
		size = new System.Drawing.Size(45, 20);
		textBox10.Size = size;
		this.txtName2.TabIndex = 120;
		this.cmbSign.FormattingEnabled = true;
		this.cmbSign.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbSign;
		location = new System.Drawing.Point(232, 120);
		comboBox13.Location = location;
		this.cmbSign.Name = "cmbSign";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbSign;
		size = new System.Drawing.Size(43, 21);
		comboBox14.Size = size;
		this.cmbSign.TabIndex = 121;
		this.cmbSign.Text = "No";
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label38;
		location = new System.Drawing.Point(160, 124);
		label55.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label56 = this.Label38;
		size = new System.Drawing.Size(52, 13);
		label56.Size = size;
		this.Label38.TabIndex = 120;
		this.Label38.Text = "Print Sign";
		this.cmbQRcode.FormattingEnabled = true;
		this.cmbQRcode.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbQRcode;
		location = new System.Drawing.Point(232, 78);
		comboBox15.Location = location;
		this.cmbQRcode.Name = "cmbQRcode";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbQRcode;
		size = new System.Drawing.Size(43, 21);
		comboBox16.Size = size;
		this.cmbQRcode.TabIndex = 119;
		this.cmbQRcode.Text = "No";
		this.lblPBillNo.AutoSize = true;
		System.Windows.Forms.Label label57 = this.lblPBillNo;
		location = new System.Drawing.Point(20, 124);
		label57.Location = location;
		this.lblPBillNo.Name = "lblPBillNo";
		System.Windows.Forms.Label label58 = this.lblPBillNo;
		size = new System.Drawing.Size(69, 13);
		label58.Size = size;
		this.lblPBillNo.TabIndex = 109;
		this.lblPBillNo.Text = "Prefix Bill No.";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label19;
		location = new System.Drawing.Point(163, 82);
		label59.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label60 = this.Label19;
		size = new System.Drawing.Size(50, 13);
		label60.Size = size;
		this.Label19.TabIndex = 118;
		this.Label19.Text = "QR code";
		System.Windows.Forms.TextBox textBox11 = this.txtPBillNo;
		location = new System.Drawing.Point(101, 121);
		textBox11.Location = location;
		this.txtPBillNo.MaxLength = 60;
		this.txtPBillNo.Name = "txtPBillNo";
		System.Windows.Forms.TextBox textBox12 = this.txtPBillNo;
		size = new System.Drawing.Size(56, 20);
		textBox12.Size = size;
		this.txtPBillNo.TabIndex = 108;
		this.lblSrNo.AutoSize = true;
		System.Windows.Forms.Label label61 = this.lblSrNo;
		location = new System.Drawing.Point(163, 60);
		label61.Location = location;
		this.lblSrNo.Name = "lblSrNo";
		System.Windows.Forms.Label label62 = this.lblSrNo;
		size = new System.Drawing.Size(59, 13);
		label62.Size = size;
		this.lblSrNo.TabIndex = 106;
		this.lblSrNo.Text = "Show Srno";
		this.cmbSrNo.FormattingEnabled = true;
		this.cmbSrNo.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox17 = this.cmbSrNo;
		location = new System.Drawing.Point(232, 57);
		comboBox17.Location = location;
		this.cmbSrNo.Name = "cmbSrNo";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbSrNo;
		size = new System.Drawing.Size(43, 21);
		comboBox18.Size = size;
		this.cmbSrNo.TabIndex = 105;
		this.cmbSrNo.Text = "Yes";
		this.lblBlankReceipt.AutoSize = true;
		System.Windows.Forms.Label label63 = this.lblBlankReceipt;
		location = new System.Drawing.Point(159, 102);
		label63.Location = location;
		this.lblBlankReceipt.Name = "lblBlankReceipt";
		System.Windows.Forms.Label label64 = this.lblBlankReceipt;
		size = new System.Drawing.Size(74, 13);
		label64.Size = size;
		this.lblBlankReceipt.TabIndex = 104;
		this.lblBlankReceipt.Text = "Blank Receipt";
		this.cmbshowblankreceipt.FormattingEnabled = true;
		this.cmbshowblankreceipt.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox19 = this.cmbshowblankreceipt;
		location = new System.Drawing.Point(232, 99);
		comboBox19.Location = location;
		this.cmbshowblankreceipt.Name = "cmbshowblankreceipt";
		System.Windows.Forms.ComboBox comboBox20 = this.cmbshowblankreceipt;
		size = new System.Drawing.Size(43, 21);
		comboBox20.Size = size;
		this.cmbshowblankreceipt.TabIndex = 103;
		this.cmbshowblankreceipt.Text = "No";
		this.cmbNewPage.FormattingEnabled = true;
		this.cmbNewPage.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox21 = this.cmbNewPage;
		location = new System.Drawing.Point(102, 103);
		comboBox21.Location = location;
		this.cmbNewPage.Name = "cmbNewPage";
		System.Windows.Forms.ComboBox comboBox22 = this.cmbNewPage;
		size = new System.Drawing.Size(56, 21);
		comboBox22.Size = size;
		this.cmbNewPage.TabIndex = 90;
		this.cmbNewPage.Text = "Yes";
		this.lblNewPage.AutoSize = true;
		System.Windows.Forms.Label label65 = this.lblNewPage;
		location = new System.Drawing.Point(3, 105);
		label65.Location = location;
		this.lblNewPage.Name = "lblNewPage";
		System.Windows.Forms.Label label66 = this.lblNewPage;
		size = new System.Drawing.Size(99, 13);
		label66.Size = size;
		this.lblNewPage.TabIndex = 91;
		this.lblNewPage.Text = "New page each Bill";
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label27;
		location = new System.Drawing.Point(216, 19);
		label67.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label68 = this.Label27;
		size = new System.Drawing.Size(38, 13);
		label68.Size = size;
		this.Label27.TabIndex = 101;
		this.Label27.Text = "G.S.T.";
		this.chkServiceTax.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkServiceTax;
		location = new System.Drawing.Point(259, 17);
		checkBox11.Location = location;
		this.chkServiceTax.Name = "chkServiceTax";
		System.Windows.Forms.CheckBox checkBox12 = this.chkServiceTax;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chkServiceTax.TabIndex = 100;
		this.chkServiceTax.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label9;
		location = new System.Drawing.Point(165, 19);
		label69.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label70 = this.Label9;
		size = new System.Drawing.Size(29, 13);
		label70.Size = size;
		this.Label9.TabIndex = 99;
		this.Label9.Text = "PAN";
		this.chkPANNo.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkPANNo;
		location = new System.Drawing.Point(196, 19);
		checkBox13.Location = location;
		this.chkPANNo.Name = "chkPANNo";
		System.Windows.Forms.CheckBox checkBox14 = this.chkPANNo;
		size = new System.Drawing.Size(15, 14);
		checkBox14.Size = size;
		this.chkPANNo.TabIndex = 98;
		this.chkPANNo.UseVisualStyleBackColor = true;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label10;
		location = new System.Drawing.Point(21, 62);
		label71.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label72 = this.Label10;
		size = new System.Drawing.Size(70, 13);
		label72.Size = size;
		this.Label10.TabIndex = 97;
		this.Label10.Text = "Show Arrears";
		this.cmbArrears.FormattingEnabled = true;
		this.cmbArrears.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox23 = this.cmbArrears;
		location = new System.Drawing.Point(102, 59);
		comboBox23.Location = location;
		this.cmbArrears.Name = "cmbArrears";
		System.Windows.Forms.ComboBox comboBox24 = this.cmbArrears;
		size = new System.Drawing.Size(56, 21);
		comboBox24.Size = size;
		this.cmbArrears.TabIndex = 90;
		this.cmbArrears.Text = "Yes";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label11;
		location = new System.Drawing.Point(163, 39);
		label73.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label74 = this.Label11;
		size = new System.Drawing.Size(47, 13);
		label74.Size = size;
		this.Label11.TabIndex = 96;
		this.Label11.Text = "Heading";
		System.Windows.Forms.TextBox textBox13 = this.txtBillHeading;
		location = new System.Drawing.Point(215, 36);
		textBox13.Location = location;
		this.txtBillHeading.MaxLength = 60;
		this.txtBillHeading.Name = "txtBillHeading";
		System.Windows.Forms.TextBox textBox14 = this.txtBillHeading;
		size = new System.Drawing.Size(61, 20);
		textBox14.Size = size;
		this.txtBillHeading.TabIndex = 92;
		this.txtBillHeading.Text = "Bill";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label12;
		location = new System.Drawing.Point(4, 85);
		label75.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label76 = this.Label12;
		size = new System.Drawing.Size(87, 13);
		label76.Size = size;
		this.Label12.TabIndex = 95;
		this.Label12.Text = "Show Bifurcation";
		this.cmbArrearsBifurcation.FormattingEnabled = true;
		this.cmbArrearsBifurcation.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox25 = this.cmbArrearsBifurcation;
		location = new System.Drawing.Point(102, 82);
		comboBox25.Location = location;
		this.cmbArrearsBifurcation.Name = "cmbArrearsBifurcation";
		System.Windows.Forms.ComboBox comboBox26 = this.cmbArrearsBifurcation;
		size = new System.Drawing.Size(56, 21);
		comboBox26.Size = size;
		this.cmbArrearsBifurcation.TabIndex = 91;
		this.cmbArrearsBifurcation.Text = "Yes";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label77 = this.Label13;
		location = new System.Drawing.Point(9, 41);
		label77.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label78 = this.Label13;
		size = new System.Drawing.Size(82, 13);
		label78.Size = size;
		this.Label13.TabIndex = 94;
		this.Label13.Text = "Print Bldg/Wing";
		this.cmbBldgBill.FormattingEnabled = true;
		this.cmbBldgBill.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox27 = this.cmbBldgBill;
		location = new System.Drawing.Point(102, 38);
		comboBox27.Location = location;
		this.cmbBldgBill.Name = "cmbBldgBill";
		System.Windows.Forms.ComboBox comboBox28 = this.cmbBldgBill;
		size = new System.Drawing.Size(56, 21);
		comboBox28.Size = size;
		this.cmbBldgBill.TabIndex = 89;
		this.cmbBldgBill.Text = "No";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label79 = this.Label14;
		location = new System.Drawing.Point(4, 19);
		label79.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label80 = this.Label14;
		size = new System.Drawing.Size(87, 13);
		label80.Size = size;
		this.Label14.TabIndex = 93;
		this.Label14.Text = "Blank A/c. Head";
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox29 = this.cmbZero;
		location = new System.Drawing.Point(102, 16);
		comboBox29.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox30 = this.cmbZero;
		size = new System.Drawing.Size(56, 21);
		comboBox30.Size = size;
		this.cmbZero.TabIndex = 88;
		this.cmbZero.Text = "Yes";
		this.grpPdfMail.Controls.Add(this.btnpdffileselect);
		this.grpPdfMail.Controls.Add(this.txtDataPath);
		this.grpPdfMail.Controls.Add(this.Label34);
		System.Windows.Forms.GroupBox groupBox21 = this.grpPdfMail;
		location = new System.Drawing.Point(693, 110);
		groupBox21.Location = location;
		this.grpPdfMail.Name = "grpPdfMail";
		System.Windows.Forms.GroupBox groupBox22 = this.grpPdfMail;
		size = new System.Drawing.Size(292, 145);
		groupBox22.Size = size;
		this.grpPdfMail.TabIndex = 117;
		this.grpPdfMail.TabStop = false;
		System.Windows.Forms.Button button9 = this.btnpdffileselect;
		location = new System.Drawing.Point(95, 24);
		button9.Location = location;
		this.btnpdffileselect.Name = "btnpdffileselect";
		System.Windows.Forms.Button button10 = this.btnpdffileselect;
		size = new System.Drawing.Size(96, 33);
		button10.Size = size;
		this.btnpdffileselect.TabIndex = 106;
		this.btnpdffileselect.Text = "Selecte Pdf File";
		this.btnpdffileselect.UseVisualStyleBackColor = true;
		this.txtDataPath.Enabled = false;
		System.Windows.Forms.TextBox textBox15 = this.txtDataPath;
		location = new System.Drawing.Point(6, 79);
		textBox15.Location = location;
		this.txtDataPath.Multiline = true;
		this.txtDataPath.Name = "txtDataPath";
		System.Windows.Forms.TextBox textBox16 = this.txtDataPath;
		size = new System.Drawing.Size(282, 59);
		textBox16.Size = size;
		this.txtDataPath.TabIndex = 110;
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label81 = this.Label34;
		location = new System.Drawing.Point(102, 63);
		label81.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label82 = this.Label34;
		size = new System.Drawing.Size(80, 13);
		label82.Size = size;
		this.Label34.TabIndex = 109;
		this.Label34.Text = "Seleted pdf File";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label83 = this.Label20;
		location = new System.Drawing.Point(7, 198);
		label83.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label84 = this.Label20;
		size = new System.Drawing.Size(76, 13);
		label84.Size = size;
		this.Label20.TabIndex = 104;
		this.Label20.Text = "Send Mail To :";
		this.cmbMailIdNo.FormattingEnabled = true;
		this.cmbMailIdNo.Items.AddRange(new object[3] { "All Three Mail Id", "Only 1st Mail Id", "1st and 2nd Mail Id" });
		System.Windows.Forms.ComboBox comboBox31 = this.cmbMailIdNo;
		location = new System.Drawing.Point(89, 195);
		comboBox31.Location = location;
		this.cmbMailIdNo.Name = "cmbMailIdNo";
		System.Windows.Forms.ComboBox comboBox32 = this.cmbMailIdNo;
		size = new System.Drawing.Size(196, 21);
		comboBox32.Size = size;
		this.cmbMailIdNo.TabIndex = 103;
		this.cmbMailIdNo.Text = "All Three Mail Id";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(163, 219);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(119, 33);
		button12.Size = size;
		this.btnCancel.TabIndex = 86;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.grpMail.Controls.Add(this.grpOsLetter);
		this.grpMail.Controls.Add(this.txtBodyOs);
		this.grpMail.Controls.Add(this.btnSelectAll);
		this.grpMail.Controls.Add(this.Label20);
		this.grpMail.Controls.Add(this.Label3);
		this.grpMail.Controls.Add(this.btnEmail);
		this.grpMail.Controls.Add(this.cmbMailIdNo);
		this.grpMail.Controls.Add(this.txtSubject);
		this.grpMail.Controls.Add(this.Label1);
		this.grpMail.Controls.Add(this.btnCancel);
		this.grpMail.Controls.Add(this.pb1);
		this.grpMail.Controls.Add(this.txtbody);
		System.Windows.Forms.GroupBox groupBox23 = this.grpMail;
		location = new System.Drawing.Point(700, 304);
		groupBox23.Location = location;
		this.grpMail.Name = "grpMail";
		System.Windows.Forms.GroupBox groupBox24 = this.grpMail;
		size = new System.Drawing.Size(289, 266);
		groupBox24.Size = size;
		this.grpMail.TabIndex = 88;
		this.grpMail.TabStop = false;
		this.grpOsLetter.Controls.Add(this.Label37);
		this.grpOsLetter.Controls.Add(this.Label36);
		this.grpOsLetter.Controls.Add(this.Label35);
		this.grpOsLetter.Controls.Add(this.Label33);
		this.grpOsLetter.Controls.Add(this.Label32);
		this.grpOsLetter.Controls.Add(this.txtLine5);
		this.grpOsLetter.Controls.Add(this.txtLine4);
		this.grpOsLetter.Controls.Add(this.txtLine3);
		this.grpOsLetter.Controls.Add(this.txtLine2);
		this.grpOsLetter.Controls.Add(this.txtLine1);
		System.Windows.Forms.GroupBox groupBox25 = this.grpOsLetter;
		location = new System.Drawing.Point(6, 68);
		groupBox25.Location = location;
		this.grpOsLetter.Name = "grpOsLetter";
		System.Windows.Forms.GroupBox groupBox26 = this.grpOsLetter;
		size = new System.Drawing.Size(276, 125);
		groupBox26.Size = size;
		this.grpOsLetter.TabIndex = 108;
		this.grpOsLetter.TabStop = false;
		this.grpOsLetter.Text = "Mail Body Message from Line2";
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label85 = this.Label37;
		location = new System.Drawing.Point(16, 100);
		label85.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label86 = this.Label37;
		size = new System.Drawing.Size(63, 13);
		label86.Size = size;
		this.Label37.TabIndex = 113;
		this.Label37.Text = "Letter Line5";
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label87 = this.Label36;
		location = new System.Drawing.Point(16, 79);
		label87.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label88 = this.Label36;
		size = new System.Drawing.Size(63, 13);
		label88.Size = size;
		this.Label36.TabIndex = 112;
		this.Label36.Text = "Letter Line4";
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label89 = this.Label35;
		location = new System.Drawing.Point(16, 58);
		label89.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label90 = this.Label35;
		size = new System.Drawing.Size(63, 13);
		label90.Size = size;
		this.Label35.TabIndex = 111;
		this.Label35.Text = "Letter Line3";
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label91 = this.Label33;
		location = new System.Drawing.Point(16, 37);
		label91.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label92 = this.Label33;
		size = new System.Drawing.Size(63, 13);
		label92.Size = size;
		this.Label33.TabIndex = 110;
		this.Label33.Text = "Letter Line2";
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label93 = this.Label32;
		location = new System.Drawing.Point(16, 16);
		label93.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label94 = this.Label32;
		size = new System.Drawing.Size(66, 13);
		label94.Size = size;
		this.Label32.TabIndex = 109;
		this.Label32.Text = "Letter Date :";
		System.Windows.Forms.TextBox textBox17 = this.txtLine5;
		location = new System.Drawing.Point(88, 96);
		textBox17.Location = location;
		this.txtLine5.Name = "txtLine5";
		System.Windows.Forms.TextBox textBox18 = this.txtLine5;
		size = new System.Drawing.Size(184, 20);
		textBox18.Size = size;
		this.txtLine5.TabIndex = 4;
		this.txtLine5.Text = "In view of the above, we hereby request you to kindly pay your outstanding dues at the earliest";
		System.Windows.Forms.TextBox textBox19 = this.txtLine4;
		location = new System.Drawing.Point(88, 76);
		textBox19.Location = location;
		this.txtLine4.Name = "txtLine4";
		System.Windows.Forms.TextBox textBox20 = this.txtLine4;
		size = new System.Drawing.Size(184, 20);
		textBox20.Size = size;
		this.txtLine4.TabIndex = 3;
		this.txtLine4.Text = "time to enable the Managing Committee to run the society smoothly without any financial hardship.";
		System.Windows.Forms.TextBox textBox21 = this.txtLine3;
		location = new System.Drawing.Point(88, 55);
		textBox21.Location = location;
		this.txtLine3.Name = "txtLine3";
		System.Windows.Forms.TextBox textBox22 = this.txtLine3;
		size = new System.Drawing.Size(184, 20);
		textBox22.Size = size;
		this.txtLine3.TabIndex = 2;
		this.txtLine3.Text = "It is responsibility of all the esteemed members of the society to pay their respective Society Dues in";
		System.Windows.Forms.TextBox textBox23 = this.txtLine2;
		location = new System.Drawing.Point(88, 35);
		textBox23.Location = location;
		this.txtLine2.Name = "txtLine2";
		System.Windows.Forms.TextBox textBox24 = this.txtLine2;
		size = new System.Drawing.Size(184, 20);
		textBox24.Size = size;
		this.txtLine2.TabIndex = 1;
		this.txtLine2.Text = "as per the society record.";
		System.Windows.Forms.TextBox textBox25 = this.txtLine1;
		location = new System.Drawing.Point(88, 16);
		textBox25.Location = location;
		this.txtLine1.Name = "txtLine1";
		System.Windows.Forms.TextBox textBox26 = this.txtLine1;
		size = new System.Drawing.Size(184, 20);
		textBox26.Size = size;
		this.txtLine1.TabIndex = 0;
		System.Windows.Forms.TextBox textBox27 = this.txtBodyOs;
		location = new System.Drawing.Point(10, 108);
		textBox27.Location = location;
		this.txtBodyOs.Multiline = true;
		this.txtBodyOs.Name = "txtBodyOs";
		System.Windows.Forms.TextBox textBox28 = this.txtBodyOs;
		size = new System.Drawing.Size(277, 77);
		textBox28.Size = size;
		this.txtBodyOs.TabIndex = 105;
		this.txtBodyOs.Text = resources.GetString("txtBodyOs.Text");
		this.grpMemberConfirm.Controls.Add(this.Label31);
		this.grpMemberConfirm.Controls.Add(this.txtDate);
		this.grpMemberConfirm.Controls.Add(this.Label26);
		this.grpMemberConfirm.Controls.Add(this.txtFooter);
		this.grpMemberConfirm.Controls.Add(this.Label28);
		this.grpMemberConfirm.Controls.Add(this.Label29);
		this.grpMemberConfirm.Controls.Add(this.txtDetail2);
		this.grpMemberConfirm.Controls.Add(this.txtDetail1);
		this.grpMemberConfirm.Controls.Add(this.txtSubjectLetter);
		this.grpMemberConfirm.Controls.Add(this.Label30);
		System.Windows.Forms.GroupBox groupBox27 = this.grpMemberConfirm;
		location = new System.Drawing.Point(699, 104);
		groupBox27.Location = location;
		this.grpMemberConfirm.Name = "grpMemberConfirm";
		System.Windows.Forms.GroupBox groupBox28 = this.grpMemberConfirm;
		size = new System.Drawing.Size(292, 145);
		groupBox28.Size = size;
		this.grpMemberConfirm.TabIndex = 107;
		this.grpMemberConfirm.TabStop = false;
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label95 = this.Label31;
		location = new System.Drawing.Point(21, 19);
		label95.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label96 = this.Label31;
		size = new System.Drawing.Size(30, 13);
		label96.Size = size;
		this.Label31.TabIndex = 118;
		this.Label31.Text = "Date";
		System.Windows.Forms.TextBox textBox29 = this.txtDate;
		location = new System.Drawing.Point(61, 16);
		textBox29.Location = location;
		this.txtDate.Name = "txtDate";
		System.Windows.Forms.TextBox textBox30 = this.txtDate;
		size = new System.Drawing.Size(206, 20);
		textBox30.Size = size;
		this.txtDate.TabIndex = 117;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label97 = this.Label26;
		location = new System.Drawing.Point(18, 114);
		label97.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label98 = this.Label26;
		size = new System.Drawing.Size(40, 13);
		label98.Size = size;
		this.Label26.TabIndex = 116;
		this.Label26.Text = "Footer ";
		System.Windows.Forms.TextBox textBox31 = this.txtFooter;
		location = new System.Drawing.Point(62, 111);
		textBox31.Location = location;
		this.txtFooter.Name = "txtFooter";
		System.Windows.Forms.TextBox textBox32 = this.txtFooter;
		size = new System.Drawing.Size(206, 20);
		textBox32.Size = size;
		this.txtFooter.TabIndex = 115;
		this.txtFooter.Text = "I / We hereby confirm that the above is correct";
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label99 = this.Label28;
		location = new System.Drawing.Point(18, 92);
		label99.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label100 = this.Label28;
		size = new System.Drawing.Size(40, 13);
		label100.Size = size;
		this.Label28.TabIndex = 114;
		this.Label28.Text = "Detail1";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label101 = this.Label29;
		location = new System.Drawing.Point(18, 68);
		label101.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label102 = this.Label29;
		size = new System.Drawing.Size(34, 13);
		label102.Size = size;
		this.Label29.TabIndex = 113;
		this.Label29.Text = "Detail";
		System.Windows.Forms.TextBox textBox33 = this.txtDetail2;
		location = new System.Drawing.Point(62, 89);
		textBox33.Location = location;
		this.txtDetail2.Name = "txtDetail2";
		System.Windows.Forms.TextBox textBox34 = this.txtDetail2;
		size = new System.Drawing.Size(206, 20);
		textBox34.Size = size;
		this.txtDetail2.TabIndex = 112;
		this.txtDetail2.Text = "Please Note that if copy is not received from you within 7 days from receipt of this confirmation, it will be assumed that balance shown below is correct.";
		System.Windows.Forms.TextBox textBox35 = this.txtDetail1;
		location = new System.Drawing.Point(62, 65);
		textBox35.Location = location;
		this.txtDetail1.Name = "txtDetail1";
		System.Windows.Forms.TextBox textBox36 = this.txtDetail1;
		size = new System.Drawing.Size(206, 20);
		textBox36.Size = size;
		this.txtDetail1.TabIndex = 111;
		this.txtDetail1.Text = resources.GetString("txtDetail1.Text");
		System.Windows.Forms.TextBox textBox37 = this.txtSubjectLetter;
		location = new System.Drawing.Point(62, 40);
		textBox37.Location = location;
		this.txtSubjectLetter.Name = "txtSubjectLetter";
		System.Windows.Forms.TextBox textBox38 = this.txtSubjectLetter;
		size = new System.Drawing.Size(206, 20);
		textBox38.Size = size;
		this.txtSubjectLetter.TabIndex = 110;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label103 = this.Label30;
		location = new System.Drawing.Point(18, 43);
		label103.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label104 = this.Label30;
		size = new System.Drawing.Size(43, 13);
		label104.Size = size;
		this.Label30.TabIndex = 109;
		this.Label30.Text = "Subject";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.grpMemberCodeRange.Controls.Add(this.Label18);
		this.grpMemberCodeRange.Controls.Add(this.txtMemCodeFrom);
		this.grpMemberCodeRange.Controls.Add(this.Label39);
		this.grpMemberCodeRange.Controls.Add(this.btnListTo);
		this.grpMemberCodeRange.Controls.Add(this.txtMemCodeTo);
		this.grpMemberCodeRange.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox29 = this.grpMemberCodeRange;
		location = new System.Drawing.Point(699, 2);
		groupBox29.Location = location;
		this.grpMemberCodeRange.Name = "grpMemberCodeRange";
		System.Windows.Forms.GroupBox groupBox30 = this.grpMemberCodeRange;
		size = new System.Drawing.Size(285, 35);
		groupBox30.Size = size;
		this.grpMemberCodeRange.TabIndex = 118;
		this.grpMemberCodeRange.TabStop = false;
		this.grpMemberCodeRange.Text = "Member Range";
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label18.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label105 = this.Label18;
		location = new System.Drawing.Point(145, 16);
		label105.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label106 = this.Label18;
		size = new System.Drawing.Size(27, 16);
		label106.Size = size;
		this.Label18.TabIndex = 97;
		this.Label18.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox39 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(46, 13);
		textBox39.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox40 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox40.Size = size;
		this.txtMemCodeFrom.TabIndex = 2;
		this.Label39.AutoSize = true;
		this.Label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label39.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label107 = this.Label39;
		location = new System.Drawing.Point(2, 16);
		label107.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label108 = this.Label39;
		size = new System.Drawing.Size(43, 16);
		label108.Size = size;
		this.Label39.TabIndex = 96;
		this.Label39.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnListTo;
		location = new System.Drawing.Point(243, 12);
		button13.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button14 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button14.Size = size;
		this.btnListTo.TabIndex = 5;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox41 = this.txtMemCodeTo;
		location = new System.Drawing.Point(168, 13);
		textBox41.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox42 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox42.Size = size;
		this.txtMemCodeTo.TabIndex = 4;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnListFrom;
		location = new System.Drawing.Point(121, 12);
		button15.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button16 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button16.Size = size;
		this.btnListFrom.TabIndex = 3;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.grpMemberCodeRange);
		this.Controls.Add(this.grpPdfMail);
		this.Controls.Add(this.grpMemberConfirm);
		this.Controls.Add(this.grpBill);
		this.Controls.Add(this.grpMail);
		this.Controls.Add(this.grpMain);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmEmailMemberAccount";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmEmailMember";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView13).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		this.grpPeriod.ResumeLayout(false);
		this.grpPeriod.PerformLayout();
		this.grpMemberRegister.ResumeLayout(false);
		this.grpMemberRegister.PerformLayout();
		this.grpPrintMemberAccount.ResumeLayout(false);
		this.grpPrintMemberAccount.PerformLayout();
		this.grpMain.ResumeLayout(false);
		this.grpOutstanding.ResumeLayout(false);
		this.grpOutstanding.PerformLayout();
		this.grpReceiptPeriod.ResumeLayout(false);
		this.grpReceiptPeriod.PerformLayout();
		this.grpPrintBldgReceipt.ResumeLayout(false);
		this.grpPrintBldgReceipt.PerformLayout();
		this.grpRecBifurcation.ResumeLayout(false);
		this.grpRecBifurcation.PerformLayout();
		this.grpBill.ResumeLayout(false);
		this.grpBill.PerformLayout();
		this.grpPdfMail.ResumeLayout(false);
		this.grpPdfMail.PerformLayout();
		this.grpMail.ResumeLayout(false);
		this.grpMail.PerformLayout();
		this.grpOsLetter.ResumeLayout(false);
		this.grpOsLetter.PerformLayout();
		this.grpMemberConfirm.ResumeLayout(false);
		this.grpMemberConfirm.PerformLayout();
		this.grpMemberCodeRange.ResumeLayout(false);
		this.grpMemberCodeRange.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmEmailMemberAccount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmEmailMemberAccount_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		mtxtRecDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtRecDateTo.Text = Conversions.ToString(Constant.socFYEND);
		mtxtOsdate.Text = Conversions.ToString(Constant.socFYEND);
		txtBodyOs.Visible = false;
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
			if ((Operators.CompareString(lblReportType.Text, "Bill", false) == 0) | (Operators.CompareString(lblReportType.Text, "Bill With Receipt", false) == 0) | (Operators.CompareString(lblReportType.Text, "Receipt", false) == 0) | (Operators.CompareString(lblReportType.Text, "Member Outstanding", false) == 0) | (Operators.CompareString(lblReportType.Text, "Outstanding Letter", false) == 0))
			{
				grpMemberCodeRange.Visible = true;
			}
			else
			{
				GetFillGrid();
				grpMemberCodeRange.Visible = false;
			}
			pb1.Visible = false;
			txtSubject.Text = Constant.societyname;
			btnShowReport.Visible = false;
			if ((Operators.CompareString(lblReportType.Text, "Bill", false) == 0) | (Operators.CompareString(lblReportType.Text, "Bill With Receipt", false) == 0))
			{
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
				DataTable dataTable = new DataTable("SocInfo");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView10.DataSource = dataTable;
				DataGridView10.ReadOnly = true;
				DataGridView10.RowHeadersVisible = false;
				DataGridView10.AllowUserToAddRows = false;
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[19].Value)))
				{
					if (Operators.CompareString(DataGridView10.Rows[0].Cells[19].Value.ToString().Trim(), "", false) != 0)
					{
						chkPANNo.Checked = true;
					}
					else
					{
						chkPANNo.Checked = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[21].Value)))
				{
					if (Operators.CompareString(DataGridView10.Rows[0].Cells[21].Value.ToString().Trim(), "", false) != 0)
					{
						chkServiceTax.Checked = true;
					}
					else
					{
						chkServiceTax.Checked = false;
					}
				}
				cmbZero.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[67].Value);
				cmbSrNo.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[68].Value);
				cmbBldgBill.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[70].Value);
				cmbArrearsBifurcation.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[69].Value);
				txtBillHeading.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[71].Value);
				grpPeriod.Text = "Bill Period Range";
				grpPeriod.Visible = true;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = false;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = true;
				btnShowReport.Visible = true;
				grpMain.Visible = true;
				grpMail.Visible = false;
				grpOutstanding.Visible = false;
				grpMemberConfirm.Visible = false;
				grpPdfMail.Visible = false;
				if (rb18.Checked)
				{
					lblNewPage.Text = "Coloumwise Receipt";
				}
				else
				{
					lblNewPage.Text = "New Page for Each Bill";
				}
			}
			if (Operators.CompareString(lblReportType.Text, "Bill", false) == 0)
			{
				grpReceiptPeriod.Visible = false;
				if (rb11.Checked)
				{
					lblBlankReceipt.Visible = true;
					cmbshowblankreceipt.Visible = true;
				}
				else
				{
					lblBlankReceipt.Visible = false;
					cmbshowblankreceipt.Visible = false;
					cmbshowblankreceipt.Text = "No";
				}
				if (rb7.Checked | rb8.Checked)
				{
					lblSrNo.Visible = false;
					cmbSrNo.Visible = false;
					cmbSrNo.Text = "No";
				}
				else
				{
					lblSrNo.Visible = true;
					cmbSrNo.Visible = true;
				}
				cmbQRcode.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[74].Value);
				cmbSign.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[75].Value);
				cmbQRcode.Enabled = false;
				if ((rb10.Checked | rb11.Checked) && Operators.CompareString(DataGridView10.Rows[0].Cells[77].Value.ToString(), "No", false) == 0)
				{
					cmbQRcode.Enabled = true;
				}
			}
			if (Operators.CompareString(lblReportType.Text, "Bill With Receipt", false) == 0)
			{
				grpReceiptPeriod.Visible = true;
				if (rb11.Checked | rb9.Checked | rb8.Checked | rb7.Checked | rb16.Checked)
				{
					lblBlankReceipt.Visible = true;
					cmbshowblankreceipt.Visible = true;
				}
				else
				{
					lblBlankReceipt.Visible = false;
					cmbshowblankreceipt.Visible = false;
					cmbshowblankreceipt.Text = "No";
				}
				if (rb7.Checked | rb8.Checked | rb16.Checked)
				{
					lblSrNo.Visible = false;
					cmbSrNo.Visible = false;
					cmbSrNo.Text = "No";
				}
				else
				{
					lblSrNo.Visible = true;
					cmbSrNo.Visible = true;
				}
				cmbQRcode.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[74].Value);
				cmbSign.Text = Conversions.ToString(DataGridView10.Rows[0].Cells[75].Value);
				cmbQRcode.Enabled = false;
				if (!rb3.Checked && !rb4.Checked && !rb12.Checked && Operators.CompareString(DataGridView10.Rows[0].Cells[77].Value.ToString(), "No", false) == 0)
				{
					cmbQRcode.Enabled = true;
				}
				txtName2.Visible = false;
				chkName2.Visible = false;
				if (rb12.Checked && Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
				{
					txtName2.Visible = true;
					chkName2.Visible = true;
					cmbSrNo.Text = "No";
					cmbSrNo.Enabled = false;
					lblNewPage.Text = "Enter Name";
					txtName2.Text = "Jeevika Accounting";
					chkName2.Checked = false;
				}
			}
			if (Operators.CompareString(lblReportType.Text, "Member Outstanding", false) == 0)
			{
				grpOutstanding.Visible = true;
				grpPeriod.Visible = false;
				grpReceiptPeriod.Visible = false;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = false;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = false;
				btnShowReport.Visible = true;
				grpMain.Visible = true;
				grpMail.Visible = false;
				grpMemberConfirm.Visible = false;
				grpPdfMail.Visible = false;
			}
			if (Operators.CompareString(lblReportType.Text, "Outstanding Letter", false) == 0)
			{
				grpOutstanding.Visible = true;
				grpPeriod.Visible = false;
				grpReceiptPeriod.Visible = false;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = false;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = false;
				btnShowReport.Visible = true;
				grpMain.Visible = true;
				grpMail.Visible = false;
				grpMemberConfirm.Visible = false;
				grpPdfMail.Visible = false;
			}
			if (Operators.CompareString(lblReportType.Text, "Receipt", false) == 0)
			{
				OleDbConnection selectConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection2);
				DataTable dataTable2 = new DataTable("SocInfo");
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView10.DataSource = dataTable2;
				DataGridView10.ReadOnly = true;
				DataGridView10.RowHeadersVisible = false;
				DataGridView10.AllowUserToAddRows = false;
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[19].Value)))
				{
					if (Operators.CompareString(DataGridView10.Rows[0].Cells[19].Value.ToString().Trim(), "", false) != 0)
					{
						chkPanNoRec.Checked = true;
					}
					else
					{
						chkPanNoRec.Checked = false;
					}
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[21].Value)))
				{
					if (Operators.CompareString(DataGridView10.Rows[0].Cells[21].Value.ToString().Trim(), "", false) != 0)
					{
						chkServiceTaxRec.Checked = true;
					}
					else
					{
						chkServiceTaxRec.Checked = false;
					}
				}
				grpOutstanding.Visible = false;
				grpPeriod.Text = "Period Range";
				grpPeriod.Visible = true;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = false;
				grpPrintBldgReceipt.Visible = true;
				grpBill.Visible = false;
				grpReceiptPeriod.Visible = false;
				grpMemberConfirm.Visible = false;
				btnShowReport.Visible = true;
				if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
				{
					chkDouble.Checked = false;
					chkShowBifrucation.Checked = false;
					grpRecBifurcation.Visible = false;
				}
				else
				{
					grpRecBifurcation.Visible = true;
					chkShowBifrucation.Checked = true;
					OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection2);
					DataTable dataTable3 = new DataTable("SocInfo");
					oleDbDataAdapter3.Fill(dataTable3);
					DataGridView5.DataSource = dataTable3;
					DataGridView5.ReadOnly = true;
					DataGridView5.RowHeadersVisible = false;
					DataGridView5.AllowUserToAddRows = false;
					if (DataGridView5.RowCount >= 15)
					{
						rb1.Enabled = false;
						rb2.Checked = true;
						chkDouble.Visible = false;
					}
					else
					{
						rb1.Enabled = true;
						rb1.Checked = true;
						chkDouble.Visible = true;
					}
				}
				grpMain.Visible = true;
				grpMail.Visible = false;
				grpPdfMail.Visible = false;
			}
			if (Operators.CompareString(lblReportType.Text, "Member Account", false) == 0)
			{
				grpOutstanding.Visible = false;
				grpPeriod.Text = "Period Range";
				grpPeriod.Visible = true;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = true;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = false;
				grpReceiptPeriod.Visible = false;
				grpMemberConfirm.Visible = false;
				grpPdfMail.Visible = false;
				grpOsLetter.Visible = false;
			}
			if (Operators.CompareString(lblReportType.Text, "Member Register", false) == 0)
			{
				grpOutstanding.Visible = false;
				rb14.Checked = true;
				grpPeriod.Text = "Period Range";
				grpPeriod.Visible = true;
				grpMemberRegister.Visible = true;
				grpPrintMemberAccount.Visible = false;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = false;
				grpReceiptPeriod.Visible = false;
				grpMemberConfirm.Visible = false;
				grpPdfMail.Visible = false;
				grpOsLetter.Visible = false;
			}
			if (Operators.CompareString(lblReportType.Text, "Balance Confirmation Letter", false) == 0)
			{
				grpOutstanding.Visible = false;
				grpPeriod.Text = "Period Range";
				grpPeriod.Visible = true;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = true;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = false;
				grpReceiptPeriod.Visible = false;
				txtSubjectLetter.Text = "Confirmation of Account for the period " + mtxtDateFrom.Text + " to " + mtxtDateTo.Text + ".";
				grpMemberConfirm.Visible = true;
				grpPdfMail.Visible = false;
				grpOsLetter.Visible = false;
				cmbMonthlyBreak.Enabled = false;
			}
			else
			{
				cmbMonthlyBreak.Enabled = true;
			}
			if (Operators.CompareString(lblReportType.Text, "Blank Mail", false) == 0)
			{
				grpOutstanding.Visible = false;
				grpPeriod.Visible = false;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = false;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = false;
				grpReceiptPeriod.Visible = false;
				grpMemberConfirm.Visible = false;
				grpPdfMail.Visible = false;
				grpOsLetter.Visible = false;
			}
			if (Operators.CompareString(lblReportType.Text, "Pdf Mail", false) == 0)
			{
				grpOutstanding.Visible = false;
				grpPeriod.Visible = false;
				grpMemberRegister.Visible = false;
				grpPrintMemberAccount.Visible = false;
				grpPrintBldgReceipt.Visible = false;
				grpBill.Visible = false;
				grpReceiptPeriod.Visible = false;
				grpMemberConfirm.Visible = false;
				grpPdfMail.Visible = true;
				grpOsLetter.Visible = false;
			}
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeFrom);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeto);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemEmail, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemMobile, SocMember.MemEmail1, SocMember.MemEmail2 FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId ORDER BY SocMember.MemCode", oleDbConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocEmail", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocEmail");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		if (DataGridView6.RowCount > 0)
		{
			mailidfrom = Conversions.ToString(DataGridView6.Rows[0].Cells[1].Value);
			mailidpassword = Conversions.ToString(DataGridView6.Rows[0].Cells[2].Value);
		}
		DataGridView2.ReadOnly = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView2.Columns.Add(dataGridViewColumn);
		DataGridView2.ColumnCount = 13;
		DataGridView2.Columns[0].HeaderText = "Select";
		DataGridView2.Columns[1].HeaderText = "Mail Status";
		DataGridView2.Columns[2].HeaderText = "Id";
		DataGridView2.Columns[3].HeaderText = "Member Code";
		DataGridView2.Columns[4].HeaderText = "Member Name";
		DataGridView2.Columns[5].HeaderText = "Email Id";
		DataGridView2.Columns[6].HeaderText = "Bldg.";
		DataGridView2.Columns[7].HeaderText = "Wing";
		DataGridView2.Columns[8].HeaderText = "Flat Type";
		DataGridView2.Columns[9].HeaderText = "Flat No.";
		DataGridView2.Columns[10].HeaderText = "Contact";
		DataGridView2.Columns[11].HeaderText = "Email Id1";
		DataGridView2.Columns[12].HeaderText = "Email Id2";
		rk = 0;
		checked
		{
			int num = DataGridView1.RowCount - 1;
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
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView2.Rows.Add();
					int num5 = 0;
					int num6;
					do
					{
						DataGridView2.Rows[rk].Cells[num5 + 2].Value = DataGridView1.Rows[num2].Cells[num5].Value.ToString().Trim();
						num5++;
						num6 = num5;
						num4 = 10;
					}
					while (num6 <= num4);
					rk++;
				}
				num2++;
			}
			int num7 = 1;
			int num8;
			do
			{
				DataGridView2.Columns[num7].ReadOnly = true;
				num7++;
				num8 = num7;
				num4 = 12;
			}
			while (num8 <= num4);
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnEmail_Click(object sender, EventArgs e)
	{
		pb1.Visible = true;
		pb1.Value = 10;
		DataTable dataTable = dt1;
		dataTable.Columns.Add("C1");
		dataTable.Columns.Add("C2");
		dataTable.Columns.Add("C3");
		dataTable = null;
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		checked
		{
			int num = DataGridView2.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num2].Cells[0].Value, (object)true, false))
				{
					Constant.MemberCodeRangeFrom = DataGridView2.Rows[num2].Cells[3].Value.ToString().Trim();
					VMemId = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim());
					lblMailError.Text = "NO";
					mailidto = DataGridView2.Rows[num2].Cells[5].Value.ToString().Trim();
					mailidto1 = DataGridView2.Rows[num2].Cells[11].Value.ToString().Trim();
					mailidto2 = DataGridView2.Rows[num2].Cells[12].Value.ToString().Trim();
					btext = txtbody.Text;
					if (Operators.CompareString(cmbMailIdNo.Text, "All Three Mail Id", false) == 0)
					{
						vMailIdNo = 3;
					}
					if (Operators.CompareString(cmbMailIdNo.Text, "Only 1st Mail Id", false) == 0)
					{
						vMailIdNo = 1;
					}
					if (Operators.CompareString(cmbMailIdNo.Text, "1st and 2nd Mail Id", false) == 0)
					{
						vMailIdNo = 2;
					}
					if (Operators.CompareString(lblReportType.Text, "Member Account", false) == 0)
					{
						GetFillGridMailMemberAccount();
					}
					if (Operators.CompareString(lblReportType.Text, "Member Register", false) == 0)
					{
						GetFillGridMailMemberRegister();
					}
					if (Operators.CompareString(lblReportType.Text, "Balance Confirmation Letter", false) == 0)
					{
						GetFillGridMailMemberConfirm();
					}
					if (Operators.CompareString(lblReportType.Text, "Bill", false) == 0)
					{
						lblType.Text = "MBil";
						GetFillGridMailBill();
						if (vRecCheck >= 0)
						{
							MailBill();
						}
					}
					if (Operators.CompareString(lblReportType.Text, "Receipt", false) == 0)
					{
						lblType.Text = "MRct";
						if (chkShowBifrucation.Checked)
						{
							GetFillGridMailRecBif();
							if (vRecCheck >= 0)
							{
								MailRecBif();
							}
						}
						else
						{
							GetFillGridMailReceipt();
							if (vRecCheck >= 0)
							{
								MailReceipt();
							}
						}
					}
					if (Operators.CompareString(lblReportType.Text, "Bill With Receipt", false) == 0)
					{
						lblType.Text = "MBil";
						if (rb8.Checked)
						{
							GetFillGridGSTLIMIT();
						}
						else if (rb12.Checked | rb15.Checked | rb16.Checked | rb18.Checked)
						{
							GetFillGridContact();
						}
						else
						{
							GetFillGridBill();
						}
						GetFillGridReeceipt();
						if (vRecCheck >= 0)
						{
							MailBillWithReceipt();
						}
					}
					if (Operators.CompareString(lblReportType.Text, "Member Outstanding", false) == 0)
					{
						vRowNo = num2;
						MailMemberOs();
					}
					if (Operators.CompareString(lblReportType.Text, "Blank Mail", false) == 0)
					{
						vRowNo = num2;
						GetFillGridOnlyMessage();
					}
					if (Operators.CompareString(lblReportType.Text, "Pdf Mail", false) == 0)
					{
						vRowNo = num2;
						GetFillGridpdffilesend();
					}
					if (Operators.CompareString(lblReportType.Text, "Outstanding Letter", false) == 0)
					{
						vRowNo = num2;
						MailMemberOsLetter();
					}
					if (Operators.CompareString(lblMailError.Text, "Yes", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[1].Value = "Sent";
					}
					else
					{
						DataGridView2.Rows[num2].Cells[1].Value = "Failed";
					}
				}
				pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView2.RowCount + 1) * 100.0);
				num2++;
			}
			ReportDocument val = (ReportDocument)(object)new CReportEmail();
			val.SetDataSource(dt1);
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			MyProject.Forms.frmCRShow.ShowDialog();
			MyProject.Forms.frmCRShow.Dispose();
			dt1 = null;
			Close();
		}
	}

	public DataSet GetFillGridBill()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		Constant.MemberCodeRangeFrom = Constant.MemberCodeRangeFrom;
		Constant.MemberCodeRangeto = Constant.MemberCodeRangeFrom;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (rb15.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName2, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex asc", selectConnection);
			Constant.societyname = Conversions.ToString(DataGridView10.Rows[0].Cells[122].Value);
		}
		else
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex asc", selectConnection);
			Constant.societyname = Conversions.ToString(DataGridView10.Rows[0].Cells[1].Value);
		}
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView8.DataSource = dataTable2;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.AccName, * FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.MainAccount)='N')) ORDER BY SocTran.SocTranNo, SocTran.AccIndex", selectConnection);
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
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocMember.MemCode, * FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranClass)=2) AND ((SocTran.SocTranType)='MJnl')) ORDER BY SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable5 = new DataTable("SocTran");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView13.DataSource = dataTable5;
		DataGridView13.ReadOnly = true;
		DataGridView13.RowHeadersVisible = false;
		DataGridView13.AllowUserToAddRows = false;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.RowCount = 0;
		DataGridView9.ColumnCount = 101;
		checked
		{
			int num = DataGridView8.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[num2].Cells[0].Value = DataGridView8.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[1].Value = DataGridView8.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView9.Rows[num2].Cells[2].Value = DataGridView8.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[3].Value = DataGridView8.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[4].Value = DataGridView8.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[8].Value = DataGridView8.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[9].Value = DataGridView8.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[10].Value = DataGridView8.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[59].Value = DataGridView8.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[60].Value = DataGridView8.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[61].Value = DataGridView8.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[62].Value = DataGridView8.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[63].Value = DataGridView8.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[64].Value = DataGridView8.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[65].Value = DataGridView8.Rows[num2].Cells[37].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[66].Value = DataGridView8.Rows[num2].Cells[38].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[67].Value = DataGridView8.Rows[num2].Cells[39].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[68].Value = DataGridView8.Rows[num2].Cells[40].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[69].Value = DataGridView8.Rows[num2].Cells[41].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[71].Value = DataGridView8.Rows[num2].Cells[51].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[72].Value = "B";
				DataGridView9.Rows[num2].Cells[73].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num2].Cells[63].Value);
				DataGridView9.Rows[num2].Cells[98].Value = DataGridView8.Rows[num2].Cells[42].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[99].Value = DataGridView8.Rows[num2].Cells[43].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[100].Value = DataGridView8.Rows[num2].Cells[44].Value.ToString().Trim();
				if (rb7.Checked | rb16.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = Operators.SubtractObject(Operators.NegateObject(DataGridView8.Rows[num2].Cells[11].Value), DataGridView8.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = Operators.AddObject(DataGridView8.Rows[num2].Cells[11].Value, DataGridView8.Rows[num2].Cells[12].Value);
					}
				}
				else if (!rb8.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView9.Rows[num2].Cells[32].Value = Operators.NegateObject(DataGridView8.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = Operators.NegateObject(DataGridView8.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView9.Rows[num2].Cells[32].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num2].Cells[12].Value);
					}
				}
				int num5 = 0;
				int num6;
				do
				{
					DataGridView9.Rows[num2].Cells[num5 + 75].Value = "0";
					num5++;
					num6 = num5;
					num4 = 20;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView9.Columns[0].Name = "C1";
			DataGridView9.Columns[1].Name = "C2";
			DataGridView9.Columns[2].Name = "C3";
			DataGridView9.Columns[3].Name = "C4";
			DataGridView9.Columns[4].Name = "C5";
			DataGridView9.Columns[5].Name = "C6";
			DataGridView9.Columns[6].Name = "C7";
			DataGridView9.Columns[7].Name = "C8";
			DataGridView9.Columns[8].Name = "C9";
			DataGridView9.Columns[9].Name = "C10";
			DataGridView9.Columns[10].Name = "C11";
			DataGridView9.Columns[11].Name = "C12";
			DataGridView9.Columns[12].Name = "C13";
			DataGridView9.Columns[13].Name = "C14";
			DataGridView9.Columns[14].Name = "C15";
			DataGridView9.Columns[15].Name = "C16";
			DataGridView9.Columns[16].Name = "C17";
			DataGridView9.Columns[17].Name = "C18";
			DataGridView9.Columns[18].Name = "C19";
			DataGridView9.Columns[19].Name = "C20";
			DataGridView9.Columns[20].Name = "C21";
			DataGridView9.Columns[21].Name = "C22";
			DataGridView9.Columns[22].Name = "C23";
			DataGridView9.Columns[23].Name = "C24";
			DataGridView9.Columns[24].Name = "C25";
			DataGridView9.Columns[25].Name = "C26";
			DataGridView9.Columns[26].Name = "C27";
			DataGridView9.Columns[27].Name = "C28";
			DataGridView9.Columns[28].Name = "C29";
			DataGridView9.Columns[29].Name = "C30";
			DataGridView9.Columns[30].Name = "C31";
			DataGridView9.Columns[31].Name = "C32";
			DataGridView9.Columns[32].Name = "C33";
			DataGridView9.Columns[33].Name = "C34";
			DataGridView9.Columns[34].Name = "C35";
			DataGridView9.Columns[35].Name = "C36";
			DataGridView9.Columns[36].Name = "C37";
			DataGridView9.Columns[37].Name = "C38";
			DataGridView9.Columns[38].Name = "H1";
			DataGridView9.Columns[39].Name = "H2";
			DataGridView9.Columns[40].Name = "H3";
			DataGridView9.Columns[41].Name = "H4";
			DataGridView9.Columns[42].Name = "H5";
			DataGridView9.Columns[43].Name = "H6";
			DataGridView9.Columns[44].Name = "H7";
			DataGridView9.Columns[45].Name = "H8";
			DataGridView9.Columns[46].Name = "H9";
			DataGridView9.Columns[47].Name = "H10";
			DataGridView9.Columns[48].Name = "H11";
			DataGridView9.Columns[49].Name = "H12";
			DataGridView9.Columns[50].Name = "H13";
			DataGridView9.Columns[51].Name = "H14";
			DataGridView9.Columns[52].Name = "H15";
			DataGridView9.Columns[53].Name = "H16";
			DataGridView9.Columns[54].Name = "H17";
			DataGridView9.Columns[55].Name = "H18";
			DataGridView9.Columns[56].Name = "H19";
			DataGridView9.Columns[57].Name = "H20";
			DataGridView9.Columns[58].Name = "H21";
			DataGridView9.Columns[59].Name = "C60";
			DataGridView9.Columns[60].Name = "C61";
			DataGridView9.Columns[61].Name = "C62";
			DataGridView9.Columns[62].Name = "C63";
			DataGridView9.Columns[63].Name = "C64";
			DataGridView9.Columns[64].Name = "C65";
			DataGridView9.Columns[65].Name = "C66";
			DataGridView9.Columns[66].Name = "C67";
			DataGridView9.Columns[67].Name = "C68";
			DataGridView9.Columns[68].Name = "C69";
			DataGridView9.Columns[69].Name = "C70";
			DataGridView9.Columns[70].Name = "C71";
			DataGridView9.Columns[71].Name = "C72";
			DataGridView9.Columns[72].Name = "C73";
			DataGridView9.Columns[73].Name = "C74";
			DataGridView9.Columns[74].Name = "H22";
			DataGridView9.Columns[75].Name = "K1";
			DataGridView9.Columns[76].Name = "K2";
			DataGridView9.Columns[77].Name = "K3";
			DataGridView9.Columns[78].Name = "K4";
			DataGridView9.Columns[79].Name = "K5";
			DataGridView9.Columns[80].Name = "K6";
			DataGridView9.Columns[81].Name = "K7";
			DataGridView9.Columns[82].Name = "K8";
			DataGridView9.Columns[83].Name = "K9";
			DataGridView9.Columns[84].Name = "K10";
			DataGridView9.Columns[85].Name = "K11";
			DataGridView9.Columns[86].Name = "K12";
			DataGridView9.Columns[87].Name = "K13";
			DataGridView9.Columns[88].Name = "K14";
			DataGridView9.Columns[89].Name = "K15";
			DataGridView9.Columns[90].Name = "K16";
			DataGridView9.Columns[91].Name = "K17";
			DataGridView9.Columns[92].Name = "K18";
			DataGridView9.Columns[93].Name = "K19";
			DataGridView9.Columns[94].Name = "K20";
			DataGridView9.Columns[95].Name = "K21";
			DataGridView9.Columns[96].Name = "K22";
			DataGridView9.Columns[97].Name = "K23";
			DataGridView9.Columns[98].Name = "C39";
			DataGridView9.Columns[99].Name = "C40";
			DataGridView9.Columns[100].Name = "C41";
			DataGridView9.Columns[0].HeaderText = "Bill No.";
			DataGridView9.Columns[1].HeaderText = "Bill Date";
			DataGridView9.Columns[2].HeaderText = "Mem Code";
			DataGridView9.Columns[3].HeaderText = "Mem.Name";
			DataGridView9.Columns[4].HeaderText = "Period";
			DataGridView9.Columns[5].HeaderText = "Interest";
			DataGridView9.Columns[6].HeaderText = "Principal";
			DataGridView9.Columns[7].HeaderText = "Total";
			DataGridView9.Columns[8].HeaderText = "Due Date";
			DataGridView9.Columns[9].HeaderText = "Particular1";
			DataGridView9.Columns[10].HeaderText = "Particular2";
			DataGridView9.ClearSelection();
			DataGridView9.Columns[32].HeaderText = "Interest";
			DataGridView9.Columns[33].HeaderText = "Total Bill";
			DataGridView9.Columns[34].HeaderText = "Arr. Principle";
			DataGridView9.Columns[35].HeaderText = "Arr. Interest";
			DataGridView9.Columns[36].HeaderText = "Arr. Total";
			DataGridView9.Columns[37].HeaderText = "Total Dues";
			int num7 = DataGridView9.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num8 = num2;
				int num4 = num7;
				if (num8 > num4)
				{
					break;
				}
				double num9 = 0.0;
				double num10 = 0.0;
				int num11 = Conversions.ToInteger(DataGridView9.Rows[num2].Cells[0].Value);
				if (rb7.Checked | rb16.Checked)
				{
					DataGridView9.Rows[num2].Cells[30].Value = 0;
					DataGridView9.Rows[num2].Cells[31].Value = 0;
					DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[DataGridView3.RowCount - 2].Cells[2].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value.ToString().Trim();
				}
				int num12 = 11;
				if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
				{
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false))
						{
							int num16 = DataGridView3.RowCount - 1;
							int num17 = 0;
							while (true)
							{
								int num18 = num17;
								num4 = num16;
								if (num18 > num4)
								{
									break;
								}
								if (Operators.CompareString(DataGridView4.Rows[num14].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num17].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false))
										{
											DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false)), (object)rb16.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false))
										{
											DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										DataGridView9.Rows[num2].Cells[num12 + 27].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
										DataGridView9.Rows[num2].Cells[num12 + 64].Value = DataGridView3.Rows[num17].Cells[11].Value.ToString();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[num12].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(DataGridView3.Rows[num17].Cells[11].Value.ToString(), "True", false) == 0)
										{
											num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
										if (Operators.CompareString(DataGridView3.Rows[num17].Cells[11].Value.ToString(), "False", false) == 0)
										{
											num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
										num12++;
									}
								}
								num17++;
							}
						}
						num14++;
					}
					int num19 = DataGridView4.RowCount - 1;
					num14 = 0;
					while (true)
					{
						int num20 = num14;
						num4 = num19;
						if (num20 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb7.Checked)))
						{
							DataGridView9.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView9.Rows[num2].Cells[num12 + 64].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb16.Checked)))
						{
							DataGridView9.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView9.Rows[num2].Cells[num12 + 64].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						num14++;
					}
				}
				if (Operators.CompareString(cmbZero.Text, "No", false) != 0)
				{
					int num21 = DataGridView4.RowCount - 1;
					int num14 = 0;
					while (true)
					{
						int num22 = num14;
						num4 = num21;
						if (num22 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false))
						{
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
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
									{
										DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb16.Checked)))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
									{
										DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else
								{
									DataGridView9.Rows[num2].Cells[num24 + 38].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									DataGridView9.Rows[num2].Cells[num24 + 75].Value = DataGridView3.Rows[num24].Cells[11].Value.ToString();
								}
								if (Operators.CompareString(DataGridView4.Rows[num14].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num24].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb16.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[num24 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num24 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(DataGridView3.Rows[num24].Cells[11].Value.ToString(), "True", false) == 0)
										{
											num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
										if (Operators.CompareString(DataGridView3.Rows[num24].Cells[11].Value.ToString(), "False", false) == 0)
										{
											num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
									}
								}
								num24++;
							}
						}
						if (rb7.Checked | rb16.Checked)
						{
							int num26 = DataGridView3.RowCount - 3;
							int num27 = 0;
							while (true)
							{
								int num28 = num27;
								num4 = num26;
								if (num28 <= num4)
								{
									if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView9.Rows[num2].Cells[num27 + 11].Value, (object)0, false))))
									{
										DataGridView9.Rows[num2].Cells[num27 + 11].Value = 0;
									}
									num27++;
									continue;
								}
								break;
							}
						}
						else
						{
							int num29 = DataGridView3.RowCount - 1;
							int num30 = 0;
							while (true)
							{
								int num31 = num30;
								num4 = num29;
								if (num31 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView9.Rows[num2].Cells[num30 + 11].Value, (object)0, false))))
								{
									DataGridView9.Rows[num2].Cells[num30 + 11].Value = 0;
								}
								num30++;
							}
						}
						num14++;
					}
					int num32 = DataGridView4.RowCount - 1;
					num14 = 0;
					while (true)
					{
						int num33 = num14;
						num4 = num32;
						if (num33 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb7.Checked)))
						{
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb16.Checked)))
						{
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						num14++;
					}
				}
				DataGridView9.Rows[num2].Cells[95].Value = Conversion.Val((object)num10);
				DataGridView9.Rows[num2].Cells[96].Value = Conversion.Val((object)num9);
				num10 = 0.0;
				num9 = 0.0;
				num2++;
			}
			int num34 = DataGridView9.RowCount - 1;
			num2 = 0;
			double num41 = default(double);
			double num42 = default(double);
			double num43 = default(double);
			double num44 = default(double);
			while (true)
			{
				int num35 = num2;
				int num4 = num34;
				if (num35 > num4)
				{
					break;
				}
				double num36 = 0.0;
				double num37 = 0.0;
				int num38 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num39 = 0;
				while (true)
				{
					int num40 = num39;
					num4 = num38;
					if (num40 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[7].Value, DataGridView9.Rows[num2].Cells[2].Value, false))
					{
						num41 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[28].Value);
						num42 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[29].Value);
						num43 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[28].Value);
						num44 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[29].Value);
					}
					num39++;
				}
				int num45 = DataGridView5.RowCount - 1;
				int num46 = 0;
				while (true)
				{
					int num47 = num46;
					num4 = num45;
					if (num47 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num46].Cells[8].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num46].Cells[7].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num46].Cells[10].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num36 = Conversions.ToDouble(Operators.AddObject((object)num36, DataGridView5.Rows[num46].Cells[11].Value));
							num37 = Conversions.ToDouble(Operators.AddObject((object)num37, DataGridView5.Rows[num46].Cells[12].Value));
							num44 = Conversions.ToDouble(Operators.AddObject((object)num44, DataGridView5.Rows[num46].Cells[11].Value));
							num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView5.Rows[num46].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num36 = Conversions.ToDouble(Operators.SubtractObject((object)num36, DataGridView5.Rows[num46].Cells[11].Value));
							num37 = Conversions.ToDouble(Operators.SubtractObject((object)num37, DataGridView5.Rows[num46].Cells[12].Value));
							num44 = Conversions.ToDouble(Operators.SubtractObject((object)num44, DataGridView5.Rows[num46].Cells[11].Value));
							num43 = Conversions.ToDouble(Operators.SubtractObject((object)num43, DataGridView5.Rows[num46].Cells[12].Value));
						}
					}
					num46++;
				}
				int num48 = DataGridView13.RowCount - 1;
				int num49 = 0;
				while (true)
				{
					int num50 = num49;
					num4 = num48;
					if (num50 > num4)
					{
						break;
					}
					GeneralValidation generalValidation2 = new GeneralValidation();
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView13.Rows[num49].Cells[9].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView13.Rows[num49].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView13.Rows[num49].Cells[8].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView13.Rows[num49].Cells[0].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView13.Rows[num49].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num36 = Conversions.ToDouble(Operators.AddObject((object)num36, DataGridView13.Rows[num49].Cells[12].Value));
						num37 = Conversions.ToDouble(Operators.AddObject((object)num37, DataGridView13.Rows[num49].Cells[13].Value));
						num44 = Conversions.ToDouble(Operators.AddObject((object)num44, DataGridView13.Rows[num49].Cells[12].Value));
						num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView13.Rows[num49].Cells[13].Value));
					}
					num49++;
				}
				DataGridView9.Rows[num2].Cells[34].Value = Math.Round(num43, 2);
				DataGridView9.Rows[num2].Cells[35].Value = Math.Round(num44, 2);
				DataGridView9.Rows[num2].Cells[36].Value = Math.Round(num42 + num41 + num37 + num36, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[36].Value = 0;
				}
				if (rb15.Checked)
				{
					DataGridView9.Rows[num2].Cells[70].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[32].Value, DataGridView9.Rows[num2].Cells[33].Value), DataGridView9.Rows[num2].Cells[36].Value).ToString());
				}
				else
				{
					DataGridView9.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[32].Value, DataGridView9.Rows[num2].Cells[33].Value), DataGridView9.Rows[num2].Cells[36].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Operators.AddObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num43 + num44));
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Operators.AddObject(Operators.NegateObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num43 + num44));
				}
				num2++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridContact()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		Constant.MemberCodeRangeFrom = Constant.MemberCodeRangeFrom;
		Constant.MemberCodeRangeto = Constant.MemberCodeRangeFrom;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (rb15.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName2, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex asc", selectConnection);
			Constant.societyname = DataGridView10.Rows[0].Cells[122].Value.ToString().Trim();
		}
		else
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex asc", selectConnection);
			Constant.societyname = Conversions.ToString(DataGridView10.Rows[0].Cells[1].Value);
		}
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView8.DataSource = dataTable2;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.AccName, * FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.MainAccount)='N')) ORDER BY SocTran.SocTranNo, SocTran.AccIndex", selectConnection);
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
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocMember.MemCode, * FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranClass)=2) AND ((SocTran.SocTranType)='MJnl')) ORDER BY SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable5 = new DataTable("SocTran");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView13.DataSource = dataTable5;
		DataGridView13.ReadOnly = true;
		DataGridView13.RowHeadersVisible = false;
		DataGridView13.AllowUserToAddRows = false;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.RowCount = 0;
		DataGridView9.ColumnCount = 110;
		checked
		{
			int num = DataGridView8.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[num2].Cells[0].Value = DataGridView8.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[1].Value = DataGridView8.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView9.Rows[num2].Cells[2].Value = DataGridView8.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[3].Value = DataGridView8.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[4].Value = DataGridView8.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[8].Value = DataGridView8.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[9].Value = DataGridView8.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[10].Value = DataGridView8.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[59].Value = DataGridView8.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[60].Value = DataGridView8.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[61].Value = DataGridView8.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[62].Value = DataGridView8.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[63].Value = DataGridView8.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[64].Value = DataGridView8.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[65].Value = DataGridView8.Rows[num2].Cells[37].Value.ToString().Trim();
				if (rb15.Checked)
				{
					DataGridView9.Rows[num2].Cells[66].Value = DataGridView8.Rows[num2].Cells[66].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[67].Value = DataGridView8.Rows[num2].Cells[67].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[68].Value = DataGridView8.Rows[num2].Cells[68].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[69].Value = DataGridView8.Rows[num2].Cells[69].Value.ToString().Trim();
				}
				else
				{
					DataGridView9.Rows[num2].Cells[66].Value = DataGridView8.Rows[num2].Cells[38].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[67].Value = DataGridView8.Rows[num2].Cells[39].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[68].Value = DataGridView8.Rows[num2].Cells[40].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[69].Value = DataGridView8.Rows[num2].Cells[41].Value.ToString().Trim();
				}
				DataGridView9.Rows[num2].Cells[71].Value = DataGridView8.Rows[num2].Cells[51].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[72].Value = "B";
				DataGridView9.Rows[num2].Cells[73].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num2].Cells[63].Value);
				DataGridView9.Rows[num2].Cells[98].Value = DataGridView8.Rows[num2].Cells[42].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[99].Value = DataGridView8.Rows[num2].Cells[43].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[100].Value = DataGridView8.Rows[num2].Cells[44].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[101].Value = DataGridView8.Rows[num2].Cells[64].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[102].Value = DataGridView8.Rows[num2].Cells[65].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[103].Value = DataGridView8.Rows[num2].Cells[62].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[104].Value = DataGridView8.Rows[num2].Cells[61].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[105].Value = DataGridView8.Rows[num2].Cells[45].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[106].Value = DataGridView8.Rows[num2].Cells[46].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[107].Value = DataGridView8.Rows[num2].Cells[47].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[108].Value = DataGridView8.Rows[num2].Cells[48].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[109].Value = DataGridView8.Rows[num2].Cells[49].Value.ToString().Trim();
				if (rb7.Checked | rb16.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = Operators.SubtractObject(Operators.NegateObject(DataGridView8.Rows[num2].Cells[11].Value), DataGridView8.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = Operators.AddObject(DataGridView8.Rows[num2].Cells[11].Value, DataGridView8.Rows[num2].Cells[12].Value);
					}
				}
				else if (!rb8.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView9.Rows[num2].Cells[32].Value = Operators.NegateObject(DataGridView8.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = Operators.NegateObject(DataGridView8.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView9.Rows[num2].Cells[32].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView9.Rows[num2].Cells[33].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num2].Cells[12].Value);
					}
				}
				int num5 = 0;
				int num6;
				do
				{
					DataGridView9.Rows[num2].Cells[num5 + 75].Value = "0";
					num5++;
					num6 = num5;
					num4 = 20;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView9.Columns[0].Name = "C1";
			DataGridView9.Columns[1].Name = "C2";
			DataGridView9.Columns[2].Name = "C3";
			DataGridView9.Columns[3].Name = "C4";
			DataGridView9.Columns[4].Name = "C5";
			DataGridView9.Columns[5].Name = "C6";
			DataGridView9.Columns[6].Name = "C7";
			DataGridView9.Columns[7].Name = "C8";
			DataGridView9.Columns[8].Name = "C9";
			DataGridView9.Columns[9].Name = "C10";
			DataGridView9.Columns[10].Name = "C11";
			DataGridView9.Columns[11].Name = "C12";
			DataGridView9.Columns[12].Name = "C13";
			DataGridView9.Columns[13].Name = "C14";
			DataGridView9.Columns[14].Name = "C15";
			DataGridView9.Columns[15].Name = "C16";
			DataGridView9.Columns[16].Name = "C17";
			DataGridView9.Columns[17].Name = "C18";
			DataGridView9.Columns[18].Name = "C19";
			DataGridView9.Columns[19].Name = "C20";
			DataGridView9.Columns[20].Name = "C21";
			DataGridView9.Columns[21].Name = "C22";
			DataGridView9.Columns[22].Name = "C23";
			DataGridView9.Columns[23].Name = "C24";
			DataGridView9.Columns[24].Name = "C25";
			DataGridView9.Columns[25].Name = "C26";
			DataGridView9.Columns[26].Name = "C27";
			DataGridView9.Columns[27].Name = "C28";
			DataGridView9.Columns[28].Name = "C29";
			DataGridView9.Columns[29].Name = "C30";
			DataGridView9.Columns[30].Name = "C31";
			DataGridView9.Columns[31].Name = "C32";
			DataGridView9.Columns[32].Name = "C33";
			DataGridView9.Columns[33].Name = "C34";
			DataGridView9.Columns[34].Name = "C35";
			DataGridView9.Columns[35].Name = "C36";
			DataGridView9.Columns[36].Name = "C37";
			DataGridView9.Columns[37].Name = "C38";
			DataGridView9.Columns[38].Name = "H1";
			DataGridView9.Columns[39].Name = "H2";
			DataGridView9.Columns[40].Name = "H3";
			DataGridView9.Columns[41].Name = "H4";
			DataGridView9.Columns[42].Name = "H5";
			DataGridView9.Columns[43].Name = "H6";
			DataGridView9.Columns[44].Name = "H7";
			DataGridView9.Columns[45].Name = "H8";
			DataGridView9.Columns[46].Name = "H9";
			DataGridView9.Columns[47].Name = "H10";
			DataGridView9.Columns[48].Name = "H11";
			DataGridView9.Columns[49].Name = "H12";
			DataGridView9.Columns[50].Name = "H13";
			DataGridView9.Columns[51].Name = "H14";
			DataGridView9.Columns[52].Name = "H15";
			DataGridView9.Columns[53].Name = "H16";
			DataGridView9.Columns[54].Name = "H17";
			DataGridView9.Columns[55].Name = "H18";
			DataGridView9.Columns[56].Name = "H19";
			DataGridView9.Columns[57].Name = "H20";
			DataGridView9.Columns[58].Name = "H21";
			DataGridView9.Columns[59].Name = "C60";
			DataGridView9.Columns[60].Name = "C61";
			DataGridView9.Columns[61].Name = "C62";
			DataGridView9.Columns[62].Name = "C63";
			DataGridView9.Columns[63].Name = "C64";
			DataGridView9.Columns[64].Name = "C65";
			DataGridView9.Columns[65].Name = "C66";
			DataGridView9.Columns[66].Name = "C67";
			DataGridView9.Columns[67].Name = "C68";
			DataGridView9.Columns[68].Name = "C69";
			DataGridView9.Columns[69].Name = "C70";
			DataGridView9.Columns[70].Name = "C71";
			DataGridView9.Columns[71].Name = "C72";
			DataGridView9.Columns[72].Name = "C73";
			DataGridView9.Columns[73].Name = "C74";
			DataGridView9.Columns[74].Name = "H22";
			DataGridView9.Columns[75].Name = "K1";
			DataGridView9.Columns[76].Name = "K2";
			DataGridView9.Columns[77].Name = "K3";
			DataGridView9.Columns[78].Name = "K4";
			DataGridView9.Columns[79].Name = "K5";
			DataGridView9.Columns[80].Name = "K6";
			DataGridView9.Columns[81].Name = "K7";
			DataGridView9.Columns[82].Name = "K8";
			DataGridView9.Columns[83].Name = "K9";
			DataGridView9.Columns[84].Name = "K10";
			DataGridView9.Columns[85].Name = "K11";
			DataGridView9.Columns[86].Name = "K12";
			DataGridView9.Columns[87].Name = "K13";
			DataGridView9.Columns[88].Name = "K14";
			DataGridView9.Columns[89].Name = "K15";
			DataGridView9.Columns[90].Name = "K16";
			DataGridView9.Columns[91].Name = "K17";
			DataGridView9.Columns[92].Name = "K18";
			DataGridView9.Columns[93].Name = "K19";
			DataGridView9.Columns[94].Name = "K20";
			DataGridView9.Columns[95].Name = "K21";
			DataGridView9.Columns[96].Name = "K22";
			DataGridView9.Columns[97].Name = "K23";
			DataGridView9.Columns[98].Name = "C39";
			DataGridView9.Columns[99].Name = "C40";
			DataGridView9.Columns[100].Name = "C41";
			DataGridView9.Columns[101].Name = "K24";
			DataGridView9.Columns[102].Name = "K25";
			DataGridView9.Columns[103].Name = "K26";
			DataGridView9.Columns[104].Name = "K27";
			DataGridView9.Columns[105].Name = "K28";
			DataGridView9.Columns[106].Name = "K29";
			DataGridView9.Columns[107].Name = "K30";
			DataGridView9.Columns[108].Name = "K31";
			DataGridView9.Columns[109].Name = "K32";
			DataGridView9.Columns[0].HeaderText = "Bill No.";
			DataGridView9.Columns[1].HeaderText = "Bill Date";
			DataGridView9.Columns[2].HeaderText = "Mem Code";
			DataGridView9.Columns[3].HeaderText = "Mem.Name";
			DataGridView9.Columns[4].HeaderText = "Period";
			DataGridView9.Columns[5].HeaderText = "Interest";
			DataGridView9.Columns[6].HeaderText = "Principal";
			DataGridView9.Columns[7].HeaderText = "Total";
			DataGridView9.Columns[8].HeaderText = "Due Date";
			DataGridView9.Columns[9].HeaderText = "Particular1";
			DataGridView9.Columns[10].HeaderText = "Particular2";
			DataGridView9.ClearSelection();
			DataGridView9.Columns[32].HeaderText = "Interest";
			DataGridView9.Columns[33].HeaderText = "Total Bill";
			DataGridView9.Columns[34].HeaderText = "Arr. Principle";
			DataGridView9.Columns[35].HeaderText = "Arr. Interest";
			DataGridView9.Columns[36].HeaderText = "Arr. Total";
			DataGridView9.Columns[37].HeaderText = "Total Dues";
			int num7 = DataGridView9.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num8 = num2;
				int num4 = num7;
				if (num8 > num4)
				{
					break;
				}
				double num9 = 0.0;
				double num10 = 0.0;
				int num11 = Conversions.ToInteger(DataGridView9.Rows[num2].Cells[0].Value);
				if (rb7.Checked)
				{
					DataGridView9.Rows[num2].Cells[30].Value = 0;
					DataGridView9.Rows[num2].Cells[31].Value = 0;
					DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[DataGridView3.RowCount - 2].Cells[2].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value.ToString().Trim();
				}
				int num12 = 11;
				if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
				{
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false))
						{
							int num16 = DataGridView3.RowCount - 1;
							int num17 = 0;
							while (true)
							{
								int num18 = num17;
								num4 = num16;
								if (num18 > num4)
								{
									break;
								}
								if (Operators.CompareString(DataGridView4.Rows[num14].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num17].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false))
										{
											DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false)), (object)rb16.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false))
										{
											DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										DataGridView9.Rows[num2].Cells[num12 + 27].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
										DataGridView9.Rows[num2].Cells[num12 + 64].Value = DataGridView3.Rows[num17].Cells[11].Value.ToString();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[num12].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(DataGridView3.Rows[num17].Cells[11].Value.ToString(), "True", false) == 0)
										{
											num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
										if (Operators.CompareString(DataGridView3.Rows[num17].Cells[11].Value.ToString(), "False", false) == 0)
										{
											num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
										num12++;
									}
								}
								num17++;
							}
						}
						num14++;
					}
					int num19 = DataGridView4.RowCount - 1;
					num14 = 0;
					while (true)
					{
						int num20 = num14;
						num4 = num19;
						if (num20 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb7.Checked)))
						{
							DataGridView9.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView9.Rows[num2].Cells[num12 + 64].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb16.Checked)))
						{
							DataGridView9.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView9.Rows[num2].Cells[num12 + 64].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						num14++;
					}
				}
				if (Operators.CompareString(cmbZero.Text, "No", false) != 0)
				{
					int num21 = DataGridView4.RowCount - 1;
					int num14 = 0;
					while (true)
					{
						int num22 = num14;
						num4 = num21;
						if (num22 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false))
						{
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
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
									{
										DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb16.Checked)))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
									{
										DataGridView9.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView9.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else
								{
									DataGridView9.Rows[num2].Cells[num24 + 38].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									DataGridView9.Rows[num2].Cells[num24 + 75].Value = DataGridView3.Rows[num24].Cells[11].Value.ToString();
								}
								if (Operators.CompareString(DataGridView4.Rows[num14].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num24].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb16.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[num24 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num24 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(DataGridView3.Rows[num24].Cells[11].Value.ToString(), "True", false) == 0)
										{
											num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
										if (Operators.CompareString(DataGridView3.Rows[num24].Cells[11].Value.ToString(), "False", false) == 0)
										{
											num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
										}
									}
								}
								num24++;
							}
						}
						if (rb7.Checked | rb16.Checked)
						{
							int num26 = DataGridView3.RowCount - 3;
							int num27 = 0;
							while (true)
							{
								int num28 = num27;
								num4 = num26;
								if (num28 <= num4)
								{
									if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView9.Rows[num2].Cells[num27 + 11].Value, (object)0, false))))
									{
										DataGridView9.Rows[num2].Cells[num27 + 11].Value = 0;
									}
									num27++;
									continue;
								}
								break;
							}
						}
						else
						{
							int num29 = DataGridView3.RowCount - 1;
							int num30 = 0;
							while (true)
							{
								int num31 = num30;
								num4 = num29;
								if (num31 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView9.Rows[num2].Cells[num30 + 11].Value, (object)0, false))))
								{
									DataGridView9.Rows[num2].Cells[num30 + 11].Value = 0;
								}
								num30++;
							}
						}
						num14++;
					}
					int num32 = DataGridView4.RowCount - 1;
					num14 = 0;
					while (true)
					{
						int num33 = num14;
						num4 = num32;
						if (num33 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb7.Checked)))
						{
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb16.Checked)))
						{
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView10.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						num14++;
					}
				}
				DataGridView9.Rows[num2].Cells[95].Value = Conversion.Val((object)num10);
				DataGridView9.Rows[num2].Cells[96].Value = Conversion.Val((object)num9);
				num10 = 0.0;
				num9 = 0.0;
				num2++;
			}
			int num34 = DataGridView9.RowCount - 1;
			num2 = 0;
			double num41 = default(double);
			double num42 = default(double);
			double num43 = default(double);
			double num44 = default(double);
			while (true)
			{
				int num35 = num2;
				int num4 = num34;
				if (num35 > num4)
				{
					break;
				}
				double num36 = 0.0;
				double num37 = 0.0;
				int num38 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num39 = 0;
				while (true)
				{
					int num40 = num39;
					num4 = num38;
					if (num40 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[7].Value, DataGridView9.Rows[num2].Cells[2].Value, false))
					{
						num41 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[28].Value);
						num42 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[29].Value);
						num43 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[28].Value);
						num44 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[29].Value);
					}
					num39++;
				}
				int num45 = DataGridView5.RowCount - 1;
				int num46 = 0;
				while (true)
				{
					int num47 = num46;
					num4 = num45;
					if (num47 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num46].Cells[8].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num46].Cells[7].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num46].Cells[10].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num36 = Conversions.ToDouble(Operators.AddObject((object)num36, DataGridView5.Rows[num46].Cells[11].Value));
							num37 = Conversions.ToDouble(Operators.AddObject((object)num37, DataGridView5.Rows[num46].Cells[12].Value));
							num44 = Conversions.ToDouble(Operators.AddObject((object)num44, DataGridView5.Rows[num46].Cells[11].Value));
							num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView5.Rows[num46].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num36 = Conversions.ToDouble(Operators.SubtractObject((object)num36, DataGridView5.Rows[num46].Cells[11].Value));
							num37 = Conversions.ToDouble(Operators.SubtractObject((object)num37, DataGridView5.Rows[num46].Cells[12].Value));
							num44 = Conversions.ToDouble(Operators.SubtractObject((object)num44, DataGridView5.Rows[num46].Cells[11].Value));
							num43 = Conversions.ToDouble(Operators.SubtractObject((object)num43, DataGridView5.Rows[num46].Cells[12].Value));
						}
					}
					num46++;
				}
				int num48 = DataGridView13.RowCount - 1;
				int num49 = 0;
				while (true)
				{
					int num50 = num49;
					num4 = num48;
					if (num50 > num4)
					{
						break;
					}
					GeneralValidation generalValidation2 = new GeneralValidation();
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView13.Rows[num49].Cells[9].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView13.Rows[num49].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView13.Rows[num49].Cells[8].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView13.Rows[num49].Cells[0].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView13.Rows[num49].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num36 = Conversions.ToDouble(Operators.AddObject((object)num36, DataGridView13.Rows[num49].Cells[12].Value));
						num37 = Conversions.ToDouble(Operators.AddObject((object)num37, DataGridView13.Rows[num49].Cells[13].Value));
						num44 = Conversions.ToDouble(Operators.AddObject((object)num44, DataGridView13.Rows[num49].Cells[12].Value));
						num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView13.Rows[num49].Cells[13].Value));
					}
					num49++;
				}
				DataGridView9.Rows[num2].Cells[34].Value = Math.Round(num43, 2);
				DataGridView9.Rows[num2].Cells[35].Value = Math.Round(num44, 2);
				DataGridView9.Rows[num2].Cells[36].Value = Math.Round(num42 + num41 + num37 + num36, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[36].Value = 0;
				}
				if (rb15.Checked)
				{
					DataGridView9.Rows[num2].Cells[70].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[32].Value, DataGridView9.Rows[num2].Cells[33].Value), DataGridView9.Rows[num2].Cells[36].Value).ToString());
				}
				else
				{
					DataGridView9.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[32].Value, DataGridView9.Rows[num2].Cells[33].Value), DataGridView9.Rows[num2].Cells[36].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Operators.AddObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num43 + num44));
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Operators.AddObject(Operators.NegateObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num43 + num44));
				}
				num2++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridGSTLIMIT()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		Constant.MemberCodeRangeFrom = Constant.MemberCodeRangeFrom;
		Constant.MemberCodeRangeto = Constant.MemberCodeRangeFrom;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView8.DataSource = dataTable2;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.AccName, * FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.MainAccount)='N')) ORDER BY SocTran.SocTranNo, SocTran.AccIndex", selectConnection);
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
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocMember.MemCode, * FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranClass)=2) AND ((SocTran.SocTranType)='MJnl')) ORDER BY SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable5 = new DataTable("SocTran");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView13.DataSource = dataTable5;
		DataGridView13.ReadOnly = true;
		DataGridView13.RowHeadersVisible = false;
		DataGridView13.AllowUserToAddRows = false;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.RowCount = 0;
		DataGridView9.ColumnCount = 108;
		checked
		{
			int num = DataGridView8.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[num2].Cells[0].Value = DataGridView8.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[1].Value = DataGridView8.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView9.Rows[num2].Cells[2].Value = DataGridView8.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[3].Value = DataGridView8.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[4].Value = DataGridView8.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[8].Value = DataGridView8.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[9].Value = DataGridView8.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[10].Value = DataGridView8.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[67].Value = DataGridView8.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[68].Value = DataGridView8.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[69].Value = DataGridView8.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[70].Value = DataGridView8.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[71].Value = DataGridView8.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[72].Value = DataGridView8.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[73].Value = DataGridView8.Rows[num2].Cells[37].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[74].Value = DataGridView8.Rows[num2].Cells[38].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[75].Value = DataGridView8.Rows[num2].Cells[39].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[76].Value = DataGridView8.Rows[num2].Cells[40].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[77].Value = DataGridView8.Rows[num2].Cells[41].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[79].Value = DataGridView8.Rows[num2].Cells[51].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[80].Value = "B";
				DataGridView9.Rows[num2].Cells[81].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num2].Cells[63].Value);
				int num5 = 0;
				int num6;
				do
				{
					DataGridView9.Rows[num2].Cells[num5 + 84].Value = "";
					num5++;
					num6 = num5;
					num4 = 23;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView9.Columns[0].Name = "C1";
			DataGridView9.Columns[1].Name = "C2";
			DataGridView9.Columns[2].Name = "C3";
			DataGridView9.Columns[3].Name = "C4";
			DataGridView9.Columns[4].Name = "C5";
			DataGridView9.Columns[5].Name = "C6";
			DataGridView9.Columns[6].Name = "C7";
			DataGridView9.Columns[7].Name = "C8";
			DataGridView9.Columns[8].Name = "C9";
			DataGridView9.Columns[9].Name = "C10";
			DataGridView9.Columns[10].Name = "C11";
			DataGridView9.Columns[11].Name = "C12";
			DataGridView9.Columns[12].Name = "C13";
			DataGridView9.Columns[13].Name = "C14";
			DataGridView9.Columns[14].Name = "C15";
			DataGridView9.Columns[15].Name = "C16";
			DataGridView9.Columns[16].Name = "C17";
			DataGridView9.Columns[17].Name = "C18";
			DataGridView9.Columns[18].Name = "C19";
			DataGridView9.Columns[19].Name = "C20";
			DataGridView9.Columns[20].Name = "C21";
			DataGridView9.Columns[21].Name = "C22";
			DataGridView9.Columns[22].Name = "C23";
			DataGridView9.Columns[23].Name = "C24";
			DataGridView9.Columns[24].Name = "C25";
			DataGridView9.Columns[25].Name = "C26";
			DataGridView9.Columns[26].Name = "C27";
			DataGridView9.Columns[27].Name = "C28";
			DataGridView9.Columns[28].Name = "C29";
			DataGridView9.Columns[29].Name = "C30";
			DataGridView9.Columns[30].Name = "C31";
			DataGridView9.Columns[31].Name = "C32";
			DataGridView9.Columns[32].Name = "C33";
			DataGridView9.Columns[33].Name = "C34";
			DataGridView9.Columns[34].Name = "C35";
			DataGridView9.Columns[35].Name = "C36";
			DataGridView9.Columns[36].Name = "C37";
			DataGridView9.Columns[37].Name = "C38";
			DataGridView9.Columns[38].Name = "C39";
			DataGridView9.Columns[39].Name = "C40";
			DataGridView9.Columns[40].Name = "C41";
			DataGridView9.Columns[42].Name = "H1";
			DataGridView9.Columns[43].Name = "H2";
			DataGridView9.Columns[44].Name = "H3";
			DataGridView9.Columns[45].Name = "H4";
			DataGridView9.Columns[46].Name = "H5";
			DataGridView9.Columns[47].Name = "H6";
			DataGridView9.Columns[48].Name = "H7";
			DataGridView9.Columns[49].Name = "H8";
			DataGridView9.Columns[50].Name = "H9";
			DataGridView9.Columns[51].Name = "H10";
			DataGridView9.Columns[52].Name = "H11";
			DataGridView9.Columns[53].Name = "H12";
			DataGridView9.Columns[54].Name = "H13";
			DataGridView9.Columns[55].Name = "H14";
			DataGridView9.Columns[56].Name = "H15";
			DataGridView9.Columns[57].Name = "H16";
			DataGridView9.Columns[58].Name = "H17";
			DataGridView9.Columns[59].Name = "H18";
			DataGridView9.Columns[60].Name = "H19";
			DataGridView9.Columns[61].Name = "H20";
			DataGridView9.Columns[62].Name = "H21";
			DataGridView9.Columns[63].Name = "H22";
			DataGridView9.Columns[64].Name = "H23";
			DataGridView9.Columns[65].Name = "H24";
			DataGridView9.Columns[66].Name = "H25";
			DataGridView9.Columns[67].Name = "C60";
			DataGridView9.Columns[68].Name = "C61";
			DataGridView9.Columns[69].Name = "C62";
			DataGridView9.Columns[70].Name = "C63";
			DataGridView9.Columns[71].Name = "C64";
			DataGridView9.Columns[72].Name = "C65";
			DataGridView9.Columns[73].Name = "C66";
			DataGridView9.Columns[74].Name = "C67";
			DataGridView9.Columns[75].Name = "C68";
			DataGridView9.Columns[76].Name = "C69";
			DataGridView9.Columns[77].Name = "C70";
			DataGridView9.Columns[78].Name = "C71";
			DataGridView9.Columns[79].Name = "C72";
			DataGridView9.Columns[80].Name = "C73";
			DataGridView9.Columns[81].Name = "C74";
			DataGridView9.Columns[82].Name = "C42";
			DataGridView9.Columns[83].Name = "C43";
			DataGridView9.Columns[84].Name = "K1";
			DataGridView9.Columns[85].Name = "K2";
			DataGridView9.Columns[86].Name = "K3";
			DataGridView9.Columns[87].Name = "K4";
			DataGridView9.Columns[88].Name = "K5";
			DataGridView9.Columns[89].Name = "K6";
			DataGridView9.Columns[90].Name = "K7";
			DataGridView9.Columns[91].Name = "K8";
			DataGridView9.Columns[92].Name = "K9";
			DataGridView9.Columns[93].Name = "K10";
			DataGridView9.Columns[94].Name = "K11";
			DataGridView9.Columns[95].Name = "K12";
			DataGridView9.Columns[96].Name = "K13";
			DataGridView9.Columns[97].Name = "K14";
			DataGridView9.Columns[98].Name = "K15";
			DataGridView9.Columns[99].Name = "K16";
			DataGridView9.Columns[100].Name = "K17";
			DataGridView9.Columns[101].Name = "K18";
			DataGridView9.Columns[102].Name = "K19";
			DataGridView9.Columns[103].Name = "K20";
			DataGridView9.Columns[104].Name = "K21";
			DataGridView9.Columns[105].Name = "K22";
			DataGridView9.Columns[106].Name = "K23";
			DataGridView9.Columns[107].Name = "K24";
			DataGridView9.Columns[0].HeaderText = "Bill No.";
			DataGridView9.Columns[1].HeaderText = "Bill Date";
			DataGridView9.Columns[2].HeaderText = "Mem Code";
			DataGridView9.Columns[3].HeaderText = "Mem.Name";
			DataGridView9.Columns[4].HeaderText = "Period";
			DataGridView9.Columns[5].HeaderText = "Interest";
			DataGridView9.Columns[6].HeaderText = "Principal";
			DataGridView9.Columns[7].HeaderText = "Total";
			DataGridView9.Columns[8].HeaderText = "Due Date";
			DataGridView9.Columns[9].HeaderText = "Particular1";
			DataGridView9.Columns[10].HeaderText = "Particular2";
			DataGridView9.Columns[32].HeaderText = "Interest";
			DataGridView9.Columns[33].HeaderText = "Total Bill";
			DataGridView9.Columns[34].HeaderText = "Arr. Principle";
			DataGridView9.Columns[35].HeaderText = "Arr. Interest";
			DataGridView9.Columns[36].HeaderText = "Arr. Total";
			DataGridView9.Columns[37].HeaderText = "Total Dues";
			DataGridView9.ClearSelection();
			int num7 = DataGridView9.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num8 = num2;
				int num4 = num7;
				if (num8 > num4)
				{
					break;
				}
				double num9 = 0.0;
				double num10 = 0.0;
				int num11 = Conversions.ToInteger(DataGridView9.Rows[num2].Cells[0].Value);
				DataGridView9.Rows[num2].Cells[34].Value = 0;
				DataGridView9.Rows[num2].Cells[35].Value = 0;
				DataGridView9.Rows[num2].Cells[36].Value = 0;
				DataGridView9.Rows[num2].Cells[107].Value = 0;
				DataGridView9.Rows[num2].Cells[65].Value = DataGridView3.Rows[DataGridView3.RowCount - 2].Cells[2].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[66].Value = DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value.ToString().Trim();
				int num12 = 11;
				int num13 = DataGridView3.RowCount - 3;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					num4 = num13;
					if (num15 > num4)
					{
						break;
					}
					DataGridView9.Rows[num2].Cells[num14 + 11].Value = 0;
					num14++;
				}
				cmbZero.Text = "Yes";
				if (Operators.CompareString(cmbZero.Text, "No", false) != 0)
				{
					double num16 = 0.0;
					int num17 = 0;
					int num18 = 0;
					double num19 = 0.0;
					int num20 = 0;
					int num21 = 0;
					int num22 = 0;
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num24].Cells[8].Value, (object)num11, false))
						{
							int num26 = 0;
							int num27 = DataGridView3.RowCount - 1;
							int num28 = 0;
							while (true)
							{
								int num29 = num28;
								num4 = num27;
								if (num29 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView3.Rows[num28].Cells[11].Value.ToString(), "False", false) == 0), Operators.CompareObjectLess(DataGridView3.Rows[num28].Cells[5].Value, (object)20, false))))
								{
									num17 = 1;
								}
								num28++;
							}
							if (num17 == 1)
							{
								DataGridView9.Rows[num2].Cells[num26 + 42].Value = "NON-GST APPLICABLE ACCOUNT :";
								DataGridView9.Rows[num2].Cells[num26 + 84].Value = "B";
								DataGridView9.Rows[num2].Cells[num26 + 11].Value = "0";
								DataGridView9.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0;
								num26++;
							}
							int num30 = DataGridView3.RowCount - 1;
							int num31 = 0;
							while (true)
							{
								int num32 = num31;
								num4 = num30;
								if (num32 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView3.Rows[num31].Cells[11].Value.ToString(), "False", false) == 0), Operators.CompareObjectLess(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false))))
								{
									if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num31].Cells[0].Value.ToString().Trim(), false) == 0)
									{
										DataGridView9.Rows[num2].Cells[num26 + 42].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[num26 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num26 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										DataGridView9.Rows[num2].Cells[num26 + 84].Value = "";
									}
									else
									{
										DataGridView9.Rows[num2].Cells[num26 + 42].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
									}
									num26++;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false))
									{
										DataGridView9.Rows[num2].Cells[65].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))
									{
										DataGridView9.Rows[num2].Cells[66].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
									}
								}
								if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num31].Cells[0].Value.ToString().Trim(), false) == 0 && Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false))
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[34].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[34].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
										}
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[35].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[35].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
										}
									}
								}
								num31++;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "False", false) == 0))))
							{
								DataGridView9.Rows[num2].Cells[num26 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num26 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num26 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView9.Rows[num2].Cells[num26 + 84].Value = "";
								num26++;
							}
							num20 = num26;
						}
						num24++;
					}
					if (unchecked(num17 == 1 && num20 > 1))
					{
						DataGridView9.Rows[num2].Cells[num20 + 83].Value = Math.Round(Conversion.Val((object)num16), 2).ToString("0.00");
						DataGridView9.Rows[num2].Cells[36].Value = num16;
					}
					num17 = 0;
					num16 = 0.0;
					num19 = 0.0;
					int num33 = DataGridView4.RowCount - 1;
					num24 = 0;
					while (true)
					{
						int num34 = num24;
						num4 = num33;
						if (num34 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num24].Cells[8].Value, (object)num11, false))
						{
							int num35 = 0;
							int num36 = DataGridView3.RowCount - 1;
							int num37 = 0;
							while (true)
							{
								int num38 = num37;
								num4 = num36;
								if (num38 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num37].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num37].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num37].Cells[5].Value, (object)20, false))))
								{
									num17 = 1;
								}
								num37++;
							}
							if (num17 == 1)
							{
								int num39 = DataGridView3.RowCount - 1;
								int num40 = 0;
								while (true)
								{
									int num41 = num40;
									num4 = num39;
									if (num41 > num4)
									{
										break;
									}
									if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView3.Rows[num40].Cells[11].Value.ToString(), "True", false) == 0), Operators.CompareObjectLess(DataGridView3.Rows[num40].Cells[5].Value, (object)20, false))) && Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num40].Cells[0].Value.ToString().Trim(), false) == 0)
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											num19 = Conversions.ToDouble(Operators.SubtractObject((object)num19, DataGridView4.Rows[num24].Cells[14].Value));
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											num19 = Conversions.ToDouble(Operators.AddObject((object)num19, DataGridView4.Rows[num24].Cells[14].Value));
										}
									}
									num40++;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0))))
								{
									if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
									{
										num19 = Conversions.ToDouble(Operators.SubtractObject((object)num19, DataGridView4.Rows[num24].Cells[14].Value));
									}
									if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
									{
										num19 = Conversions.ToDouble(Operators.AddObject((object)num19, DataGridView4.Rows[num24].Cells[14].Value));
									}
								}
							}
							if ((num17 == 1) & (num19 <= Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[120].Value)), 2)))
							{
								DataGridView9.Rows[num2].Cells[num20 + num35 + 42].Value = "EXAMPT-GST ACCOUNT :";
								DataGridView9.Rows[num2].Cells[num20 + num35 + 84].Value = "B";
								DataGridView9.Rows[num2].Cells[num20 + num35 + 11].Value = "0";
								num35++;
								int num42 = DataGridView3.RowCount - 1;
								int num43 = 0;
								while (true)
								{
									int num44 = num43;
									num4 = num42;
									if (num44 > num4)
									{
										break;
									}
									if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num43].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num43].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num43].Cells[5].Value, (object)20, false))))
									{
										if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num43].Cells[0].Value.ToString().Trim(), false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num20 + num35 + 42].Value = DataGridView3.Rows[num43].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView9.Rows[num2].Cells[num20 + num35 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
												num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView9.Rows[num2].Cells[num20 + num35 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
												num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
											}
											DataGridView9.Rows[num2].Cells[num20 + num35 + 84].Value = "";
										}
										else
										{
											DataGridView9.Rows[num2].Cells[num20 + num35 + 42].Value = DataGridView3.Rows[num43].Cells[2].Value.ToString().Trim();
										}
										num35++;
									}
									num43++;
								}
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[121].Value.ToString(), "True", false) == 0)), (object)(num19 <= Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[120].Value)), 2)))))
							{
								DataGridView9.Rows[num2].Cells[num20 + num35 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num20 + num35 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num20 + num35 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView9.Rows[num2].Cells[num20 + num35 + 84].Value = "";
								num35++;
							}
							num21 = num35;
						}
						num24++;
					}
					if (unchecked(num17 == 1 && num21 > 1) & (num19 <= Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[120].Value)), 2)))
					{
						DataGridView9.Rows[num2].Cells[num21 + num20 + 83].Value = Math.Round(Conversion.Val((object)num16), 2).ToString("0.00");
						DataGridView9.Rows[num2].Cells[36].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num2].Cells[36].Value)) + num16;
					}
					num17 = 0;
					num16 = 0.0;
					int num45 = DataGridView4.RowCount - 1;
					num24 = 0;
					while (true)
					{
						int num46 = num24;
						num4 = num45;
						if (num46 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num24].Cells[8].Value, (object)num11, false))
						{
							int num47 = 0;
							int num48 = DataGridView3.RowCount - 1;
							int num49 = 0;
							while (true)
							{
								int num50 = num49;
								num4 = num48;
								if (num50 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num49].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num49].Cells[12].Value.ToString(), "False", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num49].Cells[5].Value, (object)20, false))))
								{
									num17 = 1;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num49].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num49].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num49].Cells[5].Value, (object)20, false)), (object)(num19 > Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[120].Value)), 2)))))
								{
									num17 = 2;
								}
								num49++;
							}
							if (num17 >= 1)
							{
								DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 42].Value = "GST APPLICABLE ACCOUNT : ";
								DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 84].Value = "B";
								DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = "0";
								num47++;
							}
							int num51 = DataGridView3.RowCount - 1;
							int num52 = 0;
							while (true)
							{
								int num53 = num52;
								num4 = num51;
								if (num53 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num52].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num52].Cells[12].Value.ToString(), "False", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num52].Cells[5].Value, (object)20, false))))
								{
									if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num52].Cells[0].Value.ToString().Trim(), false) == 0)
									{
										DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 42].Value = DataGridView3.Rows[num52].Cells[2].Value.ToString().Trim();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 84].Value = "";
									}
									else
									{
										DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 42].Value = DataGridView3.Rows[num52].Cells[2].Value.ToString().Trim();
									}
									num47++;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num52].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num52].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num52].Cells[5].Value, (object)20, false)), (object)(num19 > Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[120].Value)), 2)))))
								{
									if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num52].Cells[0].Value.ToString().Trim(), false) == 0)
									{
										DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 42].Value = DataGridView3.Rows[num52].Cells[2].Value.ToString().Trim();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 84].Value = "";
									}
									else
									{
										DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 42].Value = DataGridView3.Rows[num52].Cells[2].Value.ToString().Trim();
									}
									num47++;
								}
								num52++;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[121].Value.ToString(), "False", false) == 0))))
							{
								DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 84].Value = "";
								num47++;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)), (object)(Operators.CompareString(DataGridView10.Rows[0].Cells[121].Value.ToString(), "True", false) == 0)), (object)(num19 > Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[120].Value)), 2)))))
							{
								DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView9.Rows[num2].Cells[num21 + num20 + num47 + 84].Value = "";
								num47++;
							}
							num22 = num47;
						}
						num24++;
					}
					if (unchecked(num17 >= 1 && num22 > 1))
					{
						DataGridView9.Rows[num2].Cells[num22 + num21 + num20 + 83].Value = Math.Round(Conversion.Val((object)num16), 2).ToString("0.00");
						DataGridView9.Rows[num2].Cells[107].Value = num16;
					}
					num17 = 0;
				}
				num10 = 0.0;
				num9 = 0.0;
				num2++;
			}
			int num54 = DataGridView9.RowCount - 1;
			num2 = 0;
			double num61 = default(double);
			double num62 = default(double);
			double num63 = default(double);
			double num64 = default(double);
			while (true)
			{
				int num55 = num2;
				int num4 = num54;
				if (num55 > num4)
				{
					break;
				}
				double num56 = 0.0;
				double num57 = 0.0;
				int num58 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num59 = 0;
				while (true)
				{
					int num60 = num59;
					num4 = num58;
					if (num60 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num59].Cells[7].Value, DataGridView9.Rows[num2].Cells[2].Value, false))
					{
						num61 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num59].Cells[28].Value);
						num62 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num59].Cells[29].Value);
						num63 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num59].Cells[28].Value);
						num64 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num59].Cells[29].Value);
					}
					num59++;
				}
				int num65 = DataGridView5.RowCount - 1;
				int num66 = 0;
				while (true)
				{
					int num67 = num66;
					num4 = num65;
					if (num67 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num66].Cells[8].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num66].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num66].Cells[7].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num66].Cells[10].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num66].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num66].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num66].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num56 = Conversions.ToDouble(Operators.AddObject((object)num56, DataGridView5.Rows[num66].Cells[11].Value));
							num57 = Conversions.ToDouble(Operators.AddObject((object)num57, DataGridView5.Rows[num66].Cells[12].Value));
							num64 = Conversions.ToDouble(Operators.AddObject((object)num64, DataGridView5.Rows[num66].Cells[11].Value));
							num63 = Conversions.ToDouble(Operators.AddObject((object)num63, DataGridView5.Rows[num66].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num66].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num66].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num56 = Conversions.ToDouble(Operators.SubtractObject((object)num56, DataGridView5.Rows[num66].Cells[11].Value));
							num57 = Conversions.ToDouble(Operators.SubtractObject((object)num57, DataGridView5.Rows[num66].Cells[12].Value));
							num64 = Conversions.ToDouble(Operators.SubtractObject((object)num64, DataGridView5.Rows[num66].Cells[11].Value));
							num63 = Conversions.ToDouble(Operators.SubtractObject((object)num63, DataGridView5.Rows[num66].Cells[12].Value));
						}
					}
					num66++;
				}
				int num68 = DataGridView13.RowCount - 1;
				int num69 = 0;
				while (true)
				{
					int num70 = num69;
					num4 = num68;
					if (num70 > num4)
					{
						break;
					}
					GeneralValidation generalValidation2 = new GeneralValidation();
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView13.Rows[num69].Cells[9].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView13.Rows[num69].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView13.Rows[num69].Cells[8].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView13.Rows[num69].Cells[0].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView13.Rows[num69].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num56 = Conversions.ToDouble(Operators.AddObject((object)num56, DataGridView13.Rows[num69].Cells[12].Value));
						num57 = Conversions.ToDouble(Operators.AddObject((object)num57, DataGridView13.Rows[num69].Cells[13].Value));
						num64 = Conversions.ToDouble(Operators.AddObject((object)num64, DataGridView13.Rows[num69].Cells[12].Value));
						num63 = Conversions.ToDouble(Operators.AddObject((object)num63, DataGridView13.Rows[num69].Cells[13].Value));
					}
					num69++;
				}
				DataGridView9.Rows[num2].Cells[37].Value = Math.Round(num63, 2);
				DataGridView9.Rows[num2].Cells[38].Value = Math.Round(num64, 2);
				DataGridView9.Rows[num2].Cells[39].Value = Math.Round(num62 + num61 + num57 + num56, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[39].Value = 0;
				}
				if (rb15.Checked)
				{
					DataGridView9.Rows[num2].Cells[78].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[34].Value, DataGridView9.Rows[num2].Cells[35].Value), DataGridView9.Rows[num2].Cells[36].Value), DataGridView9.Rows[num2].Cells[107].Value), DataGridView9.Rows[num2].Cells[39].Value).ToString());
				}
				else
				{
					DataGridView9.Rows[num2].Cells[78].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[34].Value, DataGridView9.Rows[num2].Cells[35].Value), DataGridView9.Rows[num2].Cells[36].Value), DataGridView9.Rows[num2].Cells[107].Value), DataGridView9.Rows[num2].Cells[39].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[40].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[34].Value, DataGridView9.Rows[num2].Cells[35].Value), DataGridView9.Rows[num2].Cells[36].Value), DataGridView9.Rows[num2].Cells[107].Value), DataGridView9.Rows[num2].Cells[39].Value);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[40].Value = Operators.NegateObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[34].Value, DataGridView9.Rows[num2].Cells[35].Value), DataGridView9.Rows[num2].Cells[36].Value), DataGridView9.Rows[num2].Cells[107].Value), DataGridView9.Rows[num2].Cells[39].Value));
				}
				num2++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridReeceipt()
	{
		Constant.recdateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtRecDateFrom.Text);
		Constant.recdateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtRecDateTo.Text);
		GeneralValidation generalValidation = new GeneralValidation();
		checked
		{
			if (!generalValidation.VdateLower(Conversions.ToDate(mtxtRecDateFrom.Text), Constant.socFYSTART))
			{
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				string path = Constant.socDataPath + Constant.SocDataFile.Trim().Substring(0, 11) + (Constant.socFYSTART.Year - 1) + (Constant.socFYEND.Year - 1) + ".accdb";
				if (File.Exists(path))
				{
					OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile.Trim().Substring(0, 11) + (Constant.socFYSTART.Year - 1) + (Constant.socFYEND.Year - 1) + ".accdb;Jet OLEDB:Database Password=MSC");
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='MRct'  and SocTran.SocTranDate >= #" + Constant.recdateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.recdateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.AccName1, SocTran.SocTranNo", selectConnection);
					DataTable dataTable = new DataTable("SocTran");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView12.DataSource = dataTable;
					DataGridView12.ReadOnly = true;
					DataGridView12.RowHeadersVisible = false;
					DataGridView12.AllowUserToAddRows = false;
				}
			}
			OleDbConnection selectConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='MRct'  and SocTran.SocTranDate >= #" + Constant.recdateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.recdateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.SocTranNo", selectConnection2);
			DataTable dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView7.DataSource = dataTable2;
			DataGridView7.ReadOnly = true;
			DataGridView7.RowHeadersVisible = false;
			DataGridView7.AllowUserToAddRows = false;
			int num = 0;
			int num2 = DataGridView12.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = DataGridView10.Rows[0].Cells[2].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = DataGridView10.Rows[0].Cells[11].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = DataGridView12.Rows[num3].Cells[10].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = DataGridView10.Rows[0].Cells[23].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = DataGridView10.Rows[0].Cells[24].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[5].Value = DataGridView12.Rows[num3].Cells[7].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[6].Value = DataGridView12.Rows[num3].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Value = DataGridView12.Rows[num3].Cells[9].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[8].Value = DataGridView12.Rows[num3].Cells[10].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[9].Value = DataGridView12.Rows[num3].Cells[13].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[10].Value = DataGridView12.Rows[num3].Cells[16].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[11].Value = DataGridView12.Rows[num3].Cells[17].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[12].Value = DataGridView12.Rows[num3].Cells[18].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[13].Value = DataGridView12.Rows[num3].Cells[19].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[14].Value = DataGridView12.Rows[num3].Cells[20].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[15].Value = DataGridView12.Rows[num3].Cells[21].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[16].Value = DataGridView12.Rows[num3].Cells[22].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[17].Value = DataGridView12.Rows[num3].Cells[31].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[18].Value = DataGridView12.Rows[num3].Cells[32].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[19].Value = DataGridView12.Rows[num3].Cells[33].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[20].Value = DataGridView12.Rows[num3].Cells[34].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[21].Value = DataGridView12.Rows[num3].Cells[35].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[74].Value = DataGridView12.Rows[num3].Cells[38].Value.ToString().Trim();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[75].Value = DataGridView12.Rows[num3].Cells[39].Value.ToString().Trim();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[76].Value = DataGridView12.Rows[num3].Cells[40].Value.ToString().Trim();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[77].Value = DataGridView12.Rows[num3].Cells[41].Value.ToString().Trim();
				if (rb15.Checked)
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[22].Value = DataGridView7.Rows[num3].Cells[66].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[23].Value = DataGridView7.Rows[num3].Cells[67].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[24].Value = DataGridView7.Rows[num3].Cells[68].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[25].Value = GeneralValidation.MARCRupees(DataGridView7.Rows[num3].Cells[13].Value.ToString());
				}
				else
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[22].Value = DataGridView12.Rows[num3].Cells[38].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[23].Value = DataGridView12.Rows[num3].Cells[39].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[24].Value = DataGridView12.Rows[num3].Cells[40].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[25].Value = GeneralValidation.CRupees(DataGridView12.Rows[num3].Cells[13].Value.ToString());
				}
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[26].Value = DataGridView12.Rows[num3].Cells[26].Value.ToString();
				if (num3 > 0)
				{
					if (Operators.CompareString(DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[17].Value.ToString().Trim(), DataGridView9.Rows[DataGridView9.RowCount - 2].Cells[17].Value.ToString().Trim(), false) == 0)
					{
						if (!rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[72].Value = "R1";
						}
						if (rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[80].Value = "R1";
						}
					}
					else
					{
						if (!rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[72].Value = "R";
						}
						if (rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[80].Value = "R";
						}
					}
				}
				else
				{
					if (!rb8.Checked)
					{
						DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[72].Value = "R";
					}
					if (rb8.Checked)
					{
						DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[80].Value = "R";
					}
				}
				num3++;
			}
			int num6 = DataGridView7.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = DataGridView10.Rows[0].Cells[2].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = DataGridView10.Rows[0].Cells[11].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = DataGridView7.Rows[num7].Cells[10].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[3].Value = DataGridView10.Rows[0].Cells[23].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[4].Value = DataGridView10.Rows[0].Cells[24].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[5].Value = DataGridView7.Rows[num7].Cells[7].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[6].Value = DataGridView7.Rows[num7].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[7].Value = DataGridView7.Rows[num7].Cells[9].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[8].Value = DataGridView7.Rows[num7].Cells[10].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[9].Value = DataGridView7.Rows[num7].Cells[13].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[10].Value = DataGridView7.Rows[num7].Cells[16].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[11].Value = DataGridView7.Rows[num7].Cells[17].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[12].Value = DataGridView7.Rows[num7].Cells[18].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[13].Value = DataGridView7.Rows[num7].Cells[19].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[14].Value = DataGridView7.Rows[num7].Cells[20].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[15].Value = DataGridView7.Rows[num7].Cells[21].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[16].Value = DataGridView7.Rows[num7].Cells[22].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[17].Value = DataGridView7.Rows[num7].Cells[31].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[18].Value = DataGridView7.Rows[num7].Cells[32].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[19].Value = DataGridView7.Rows[num7].Cells[33].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[20].Value = DataGridView7.Rows[num7].Cells[34].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[21].Value = DataGridView7.Rows[num7].Cells[35].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[74].Value = DataGridView7.Rows[num7].Cells[38].Value.ToString().Trim();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[75].Value = DataGridView7.Rows[num7].Cells[39].Value.ToString().Trim();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[76].Value = DataGridView7.Rows[num7].Cells[40].Value.ToString().Trim();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[77].Value = DataGridView7.Rows[num7].Cells[41].Value.ToString().Trim();
				if (rb15.Checked)
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[22].Value = DataGridView7.Rows[num7].Cells[66].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[23].Value = DataGridView7.Rows[num7].Cells[67].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[24].Value = DataGridView7.Rows[num7].Cells[68].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[25].Value = GeneralValidation.MARCRupees(DataGridView7.Rows[num7].Cells[13].Value.ToString());
				}
				else
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[22].Value = DataGridView7.Rows[num7].Cells[38].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[23].Value = DataGridView7.Rows[num7].Cells[39].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[24].Value = DataGridView7.Rows[num7].Cells[40].Value.ToString();
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[25].Value = GeneralValidation.CRupees(DataGridView7.Rows[num7].Cells[13].Value.ToString());
				}
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[26].Value = DataGridView7.Rows[num7].Cells[26].Value.ToString();
				if (num7 > 0)
				{
					if (Operators.CompareString(DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[17].Value.ToString().Trim(), DataGridView9.Rows[DataGridView9.RowCount - 2].Cells[17].Value.ToString().Trim(), false) == 0)
					{
						if (!rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[72].Value = "R1";
						}
						if (rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[80].Value = "R1";
						}
					}
					else
					{
						if (!rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[72].Value = "R";
						}
						if (rb8.Checked)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[80].Value = "R";
						}
					}
				}
				else
				{
					if (!rb8.Checked)
					{
						DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[72].Value = "R";
					}
					if (rb8.Checked)
					{
						DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[80].Value = "R";
					}
				}
				num7++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MailBillWithReceipt()
	{
		//IL_5d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_57c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_57cd: Expected O, but got Unknown
		//IL_57cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_57d4: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		if (!rb8.Checked)
		{
			if (rb12.Checked | rb15.Checked | rb16.Checked | rb18.Checked)
			{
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
				dataTable2.Columns.Add("H1");
				dataTable2.Columns.Add("H2");
				dataTable2.Columns.Add("H3");
				dataTable2.Columns.Add("H4");
				dataTable2.Columns.Add("H5");
				dataTable2.Columns.Add("H6");
				dataTable2.Columns.Add("H7");
				dataTable2.Columns.Add("H8");
				dataTable2.Columns.Add("H9");
				dataTable2.Columns.Add("H10");
				dataTable2.Columns.Add("H11");
				dataTable2.Columns.Add("H12");
				dataTable2.Columns.Add("H13");
				dataTable2.Columns.Add("H14");
				dataTable2.Columns.Add("H15");
				dataTable2.Columns.Add("H16");
				dataTable2.Columns.Add("H17");
				dataTable2.Columns.Add("H18");
				dataTable2.Columns.Add("H19");
				dataTable2.Columns.Add("H20");
				dataTable2.Columns.Add("H21");
				dataTable2.Columns.Add("C60");
				dataTable2.Columns.Add("C61");
				dataTable2.Columns.Add("C62");
				dataTable2.Columns.Add("C63");
				dataTable2.Columns.Add("C64");
				dataTable2.Columns.Add("C65");
				dataTable2.Columns.Add("C66");
				dataTable2.Columns.Add("C67");
				dataTable2.Columns.Add("C68");
				dataTable2.Columns.Add("C69");
				dataTable2.Columns.Add("C70");
				dataTable2.Columns.Add("C71");
				dataTable2.Columns.Add("C72");
				dataTable2.Columns.Add("C73");
				dataTable2.Columns.Add("C74");
				dataTable2.Columns.Add("H22");
				dataTable2.Columns.Add("K1");
				dataTable2.Columns.Add("K2");
				dataTable2.Columns.Add("K3");
				dataTable2.Columns.Add("K4");
				dataTable2.Columns.Add("K5");
				dataTable2.Columns.Add("K6");
				dataTable2.Columns.Add("K7");
				dataTable2.Columns.Add("K8");
				dataTable2.Columns.Add("K9");
				dataTable2.Columns.Add("K10");
				dataTable2.Columns.Add("K11");
				dataTable2.Columns.Add("K12");
				dataTable2.Columns.Add("K13");
				dataTable2.Columns.Add("K14");
				dataTable2.Columns.Add("K15");
				dataTable2.Columns.Add("K16");
				dataTable2.Columns.Add("K17");
				dataTable2.Columns.Add("K18");
				dataTable2.Columns.Add("K19");
				dataTable2.Columns.Add("K20");
				dataTable2.Columns.Add("K21");
				dataTable2.Columns.Add("K22");
				dataTable2.Columns.Add("K23");
				dataTable2.Columns.Add("C39");
				dataTable2.Columns.Add("C40");
				dataTable2.Columns.Add("C41");
				dataTable2.Columns.Add("K24");
				dataTable2.Columns.Add("K25");
				dataTable2.Columns.Add("K26");
				dataTable2.Columns.Add("K27");
				dataTable2.Columns.Add("K28");
				dataTable2.Columns.Add("K29");
				dataTable2.Columns.Add("K30");
				dataTable2.Columns.Add("K31");
				dataTable2.Columns.Add("K32");
				dataTable2 = null;
				foreach (DataGridViewRow item in (IEnumerable)DataGridView9.Rows)
				{
					dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C74"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C41"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K32"].Value));
				}
			}
			else
			{
				DataTable dataTable3 = dataTable;
				dataTable3.Columns.Add("C1");
				dataTable3.Columns.Add("C2");
				dataTable3.Columns.Add("C3");
				dataTable3.Columns.Add("C4");
				dataTable3.Columns.Add("C5");
				dataTable3.Columns.Add("C6");
				dataTable3.Columns.Add("C7");
				dataTable3.Columns.Add("C8");
				dataTable3.Columns.Add("C9");
				dataTable3.Columns.Add("C10");
				dataTable3.Columns.Add("C11");
				dataTable3.Columns.Add("C12");
				dataTable3.Columns.Add("C13");
				dataTable3.Columns.Add("C14");
				dataTable3.Columns.Add("C15");
				dataTable3.Columns.Add("C16");
				dataTable3.Columns.Add("C17");
				dataTable3.Columns.Add("C18");
				dataTable3.Columns.Add("C19");
				dataTable3.Columns.Add("C20");
				dataTable3.Columns.Add("C21");
				dataTable3.Columns.Add("C22");
				dataTable3.Columns.Add("C23");
				dataTable3.Columns.Add("C24");
				dataTable3.Columns.Add("C25");
				dataTable3.Columns.Add("C26");
				dataTable3.Columns.Add("C27");
				dataTable3.Columns.Add("C28");
				dataTable3.Columns.Add("C29");
				dataTable3.Columns.Add("C30");
				dataTable3.Columns.Add("C31");
				dataTable3.Columns.Add("C32");
				dataTable3.Columns.Add("C33");
				dataTable3.Columns.Add("C34");
				dataTable3.Columns.Add("C35");
				dataTable3.Columns.Add("C36");
				dataTable3.Columns.Add("C37");
				dataTable3.Columns.Add("C38");
				dataTable3.Columns.Add("H1");
				dataTable3.Columns.Add("H2");
				dataTable3.Columns.Add("H3");
				dataTable3.Columns.Add("H4");
				dataTable3.Columns.Add("H5");
				dataTable3.Columns.Add("H6");
				dataTable3.Columns.Add("H7");
				dataTable3.Columns.Add("H8");
				dataTable3.Columns.Add("H9");
				dataTable3.Columns.Add("H10");
				dataTable3.Columns.Add("H11");
				dataTable3.Columns.Add("H12");
				dataTable3.Columns.Add("H13");
				dataTable3.Columns.Add("H14");
				dataTable3.Columns.Add("H15");
				dataTable3.Columns.Add("H16");
				dataTable3.Columns.Add("H17");
				dataTable3.Columns.Add("H18");
				dataTable3.Columns.Add("H19");
				dataTable3.Columns.Add("H20");
				dataTable3.Columns.Add("H21");
				dataTable3.Columns.Add("C60");
				dataTable3.Columns.Add("C61");
				dataTable3.Columns.Add("C62");
				dataTable3.Columns.Add("C63");
				dataTable3.Columns.Add("C64");
				dataTable3.Columns.Add("C65");
				dataTable3.Columns.Add("C66");
				dataTable3.Columns.Add("C67");
				dataTable3.Columns.Add("C68");
				dataTable3.Columns.Add("C69");
				dataTable3.Columns.Add("C70");
				dataTable3.Columns.Add("C71");
				dataTable3.Columns.Add("C72");
				dataTable3.Columns.Add("C73");
				dataTable3.Columns.Add("C74");
				dataTable3.Columns.Add("H22");
				dataTable3.Columns.Add("K1");
				dataTable3.Columns.Add("K2");
				dataTable3.Columns.Add("K3");
				dataTable3.Columns.Add("K4");
				dataTable3.Columns.Add("K5");
				dataTable3.Columns.Add("K6");
				dataTable3.Columns.Add("K7");
				dataTable3.Columns.Add("K8");
				dataTable3.Columns.Add("K9");
				dataTable3.Columns.Add("K10");
				dataTable3.Columns.Add("K11");
				dataTable3.Columns.Add("K12");
				dataTable3.Columns.Add("K13");
				dataTable3.Columns.Add("K14");
				dataTable3.Columns.Add("K15");
				dataTable3.Columns.Add("K16");
				dataTable3.Columns.Add("K17");
				dataTable3.Columns.Add("K18");
				dataTable3.Columns.Add("K19");
				dataTable3.Columns.Add("K20");
				dataTable3.Columns.Add("K21");
				dataTable3.Columns.Add("K22");
				dataTable3.Columns.Add("K23");
				dataTable3.Columns.Add("C39");
				dataTable3.Columns.Add("C40");
				dataTable3.Columns.Add("C41");
				dataTable3 = null;
				foreach (DataGridViewRow item2 in (IEnumerable)DataGridView9.Rows)
				{
					dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item2.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C74"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H22"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K1"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K2"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K3"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K4"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K5"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K6"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K7"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K8"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K9"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K10"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K11"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K12"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K13"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K14"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K15"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K16"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K17"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K18"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K19"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K20"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K21"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K22"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K23"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C41"].Value));
				}
			}
		}
		if (rb8.Checked)
		{
			DataTable dataTable4 = dataTable;
			dataTable4.Columns.Add("C1");
			dataTable4.Columns.Add("C2");
			dataTable4.Columns.Add("C3");
			dataTable4.Columns.Add("C4");
			dataTable4.Columns.Add("C5");
			dataTable4.Columns.Add("C6");
			dataTable4.Columns.Add("C7");
			dataTable4.Columns.Add("C8");
			dataTable4.Columns.Add("C9");
			dataTable4.Columns.Add("C10");
			dataTable4.Columns.Add("C11");
			dataTable4.Columns.Add("C12");
			dataTable4.Columns.Add("C13");
			dataTable4.Columns.Add("C14");
			dataTable4.Columns.Add("C15");
			dataTable4.Columns.Add("C16");
			dataTable4.Columns.Add("C17");
			dataTable4.Columns.Add("C18");
			dataTable4.Columns.Add("C19");
			dataTable4.Columns.Add("C20");
			dataTable4.Columns.Add("C21");
			dataTable4.Columns.Add("C22");
			dataTable4.Columns.Add("C23");
			dataTable4.Columns.Add("C24");
			dataTable4.Columns.Add("C25");
			dataTable4.Columns.Add("C26");
			dataTable4.Columns.Add("C27");
			dataTable4.Columns.Add("C28");
			dataTable4.Columns.Add("C29");
			dataTable4.Columns.Add("C30");
			dataTable4.Columns.Add("C31");
			dataTable4.Columns.Add("C32");
			dataTable4.Columns.Add("C33");
			dataTable4.Columns.Add("C34");
			dataTable4.Columns.Add("C35");
			dataTable4.Columns.Add("C36");
			dataTable4.Columns.Add("C37");
			dataTable4.Columns.Add("C38");
			dataTable4.Columns.Add("C39");
			dataTable4.Columns.Add("C40");
			dataTable4.Columns.Add("C41");
			dataTable4.Columns.Add("H1");
			dataTable4.Columns.Add("H2");
			dataTable4.Columns.Add("H3");
			dataTable4.Columns.Add("H4");
			dataTable4.Columns.Add("H5");
			dataTable4.Columns.Add("H6");
			dataTable4.Columns.Add("H7");
			dataTable4.Columns.Add("H8");
			dataTable4.Columns.Add("H9");
			dataTable4.Columns.Add("H10");
			dataTable4.Columns.Add("H11");
			dataTable4.Columns.Add("H12");
			dataTable4.Columns.Add("H13");
			dataTable4.Columns.Add("H14");
			dataTable4.Columns.Add("H15");
			dataTable4.Columns.Add("H16");
			dataTable4.Columns.Add("H17");
			dataTable4.Columns.Add("H18");
			dataTable4.Columns.Add("H19");
			dataTable4.Columns.Add("H20");
			dataTable4.Columns.Add("H21");
			dataTable4.Columns.Add("H22");
			dataTable4.Columns.Add("H23");
			dataTable4.Columns.Add("H24");
			dataTable4.Columns.Add("H25");
			dataTable4.Columns.Add("C60");
			dataTable4.Columns.Add("C61");
			dataTable4.Columns.Add("C62");
			dataTable4.Columns.Add("C63");
			dataTable4.Columns.Add("C64");
			dataTable4.Columns.Add("C65");
			dataTable4.Columns.Add("C66");
			dataTable4.Columns.Add("C67");
			dataTable4.Columns.Add("C68");
			dataTable4.Columns.Add("C69");
			dataTable4.Columns.Add("C70");
			dataTable4.Columns.Add("C71");
			dataTable4.Columns.Add("C72");
			dataTable4.Columns.Add("C73");
			dataTable4.Columns.Add("C74");
			dataTable4.Columns.Add("C42");
			dataTable4.Columns.Add("C43");
			dataTable4.Columns.Add("K1");
			dataTable4.Columns.Add("K2");
			dataTable4.Columns.Add("K3");
			dataTable4.Columns.Add("K4");
			dataTable4.Columns.Add("K5");
			dataTable4.Columns.Add("K6");
			dataTable4.Columns.Add("K7");
			dataTable4.Columns.Add("K8");
			dataTable4.Columns.Add("K9");
			dataTable4.Columns.Add("K10");
			dataTable4.Columns.Add("K11");
			dataTable4.Columns.Add("K12");
			dataTable4.Columns.Add("K13");
			dataTable4.Columns.Add("K14");
			dataTable4.Columns.Add("K15");
			dataTable4.Columns.Add("K16");
			dataTable4.Columns.Add("K17");
			dataTable4.Columns.Add("K18");
			dataTable4.Columns.Add("K19");
			dataTable4.Columns.Add("K20");
			dataTable4.Columns.Add("K21");
			dataTable4.Columns.Add("K22");
			dataTable4.Columns.Add("K23");
			dataTable4.Columns.Add("K24");
			dataTable4 = null;
			foreach (DataGridViewRow item3 in (IEnumerable)DataGridView9.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item3.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C41"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H22"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H23"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H24"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["H25"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C74"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C42"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["C43"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K1"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K2"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K3"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K4"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K5"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K6"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K7"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K8"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K9"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K10"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K11"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K12"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K13"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K14"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K15"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K16"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K17"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K18"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K19"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K20"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K21"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K22"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K23"].Value), RuntimeHelpers.GetObjectValue(item3.Cells["K24"].Value));
			}
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbSrNo.Text, "No", false) == 0)
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)((Operators.CompareString(cmbNewPage.Text.Trim(), "No", false) != 0) ? ((object)new CReportBillHalfPageWithReceiptPB()) : ((object)new CReportBillHalfPageWithReceipt()));
			}
			if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew3();
			}
			if (rb11.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadNew1();
			}
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14Head();
			}
			if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "1", false) == 0)
			{
				if (rb7.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageESTATE1();
				}
			}
			else if (rb7.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew4();
			}
			if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew9();
				}
			}
			else if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "10", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew609();
				}
			}
			else if (rb8.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew6();
			}
			if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
			{
				if (rb12.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew811();
				}
			}
			else if (rb12.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8();
			}
			if (rb15.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8Mar();
			}
			if (rb16.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew10();
			}
			if (rb17.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew11();
			}
			if (rb18.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew12();
			}
		}
		else
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)((Operators.CompareString(cmbNewPage.Text.Trim(), "No", false) != 0) ? ((object)new CReportBillHalfPageWithReceiptPBSR()) : ((object)new CReportBillHalfPageWithReceiptSR()));
			}
			if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew3SR();
			}
			if (rb11.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadNew1SR();
			}
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadSR();
			}
			if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "1", false) == 0)
			{
				if (rb7.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageESTATE1();
				}
			}
			else if (rb7.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew4();
			}
			if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew9();
				}
			}
			else if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "10", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew609();
				}
			}
			else if (rb8.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew6();
			}
			if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "5", false) == 0)
			{
				if (rb12.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR05();
				}
			}
			else if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "6", false) == 0)
			{
				if (rb12.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR06();
				}
			}
			else if (rb12.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR();
			}
			if (rb15.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8Mar();
			}
			if (rb16.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew10();
			}
			if (rb17.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew11SR();
			}
			if (rb18.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew12();
			}
		}
		lblDateFrom.Text = mtxtDateFrom.Text;
		lblDateTo.Text = mtxtDateTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "11", false) == 0 && rb12.Checked)
		{
			if (chkName2.Checked)
			{
				val.SetParameterValue("SocietyName", (object)txtName2.Text);
				val.SetParameterValue("chkN2", (object)"True");
			}
			else
			{
				val.SetParameterValue("chkN2", (object)"False");
			}
		}
		val.SetParameterValue("t1", (object)DataGridView10.Rows[0].Cells[2].Value.ToString().Trim());
		val.SetParameterValue("t2", (object)DataGridView10.Rows[0].Cells[18].Value.ToString().Trim());
		if (Operators.CompareString(DataGridView10.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb15.Checked)
			{
				val.SetParameterValue("t3", (object)("ईम\u0947ल आयड\u0940: " + DataGridView10.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "5", false) == 0)
			{
				val.SetParameterValue("t3", (object)("E-mail ID " + DataGridView10.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t3", (object)("email Id: " + DataGridView10.Rows[0].Cells[23].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t3", (object)"");
		}
		if (Operators.CompareString(DataGridView10.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb15.Checked)
			{
				val.SetParameterValue("t4", (object)("स\u0902पर\u094dक क\u094dर.: " + DataGridView10.Rows[0].Cells[24].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView10.Rows[0].Cells[24].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t4", (object)"");
		}
		val.SetParameterValue("t5", (object)DataGridView10.Rows[0].Cells[11].Value.ToString().Trim());
		val.SetParameterValue("t6", (object)DataGridView10.Rows[0].Cells[13].Value.ToString().Trim());
		val.SetParameterValue("t7", (object)DataGridView10.Rows[0].Cells[14].Value.ToString().Trim());
		val.SetParameterValue("t8", (object)DataGridView10.Rows[0].Cells[26].Value.ToString().Trim());
		val.SetParameterValue("t9", (object)DataGridView10.Rows[0].Cells[27].Value.ToString().Trim());
		val.SetParameterValue("t10", (object)txtBillHeading.Text.Trim());
		if (rb7.Checked | rb8.Checked | rb16.Checked)
		{
			val.SetParameterValue("t11", (object)txtPBillNo.Text);
		}
		else
		{
			val.SetParameterValue("t11", (object)cmbArrearsBifurcation.Text.Trim());
		}
		val.SetParameterValue("t12", (object)cmbArrears.Text.Trim());
		val.SetParameterValue("t13", (object)DataGridView10.Rows[0].Cells[28].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView10.Rows[0].Cells[29].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView10.Rows[0].Cells[30].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView10.Rows[0].Cells[31].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView10.Rows[0].Cells[33].Value.ToString().Trim());
		val.SetParameterValue("PrintSign", (object)cmbSign.Text.Trim());
		val.SetParameterValue("Signpath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "Sign.jpg"));
		if (rb18.Checked)
		{
			val.SetParameterValue("PrintColRec", (object)cmbNewPage.Text.Trim());
		}
		if (chkPANNo.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[19].Value)))
			{
				val.SetParameterValue("t19", (object)"");
			}
			else
			{
				val.SetParameterValue("t19", (object)("PAN No.: " + DataGridView10.Rows[0].Cells[19].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t19", (object)"");
		}
		if (chkServiceTax.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[21].Value)))
			{
				val.SetParameterValue("t20", (object)"");
			}
			else
			{
				val.SetParameterValue("t20", (object)("GSTIN: " + DataGridView10.Rows[0].Cells[21].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t20", (object)"");
		}
		if (rb12.Checked | rb11.Checked | rb9.Checked | rb7.Checked | rb8.Checked | rb15.Checked | rb16.Checked | rb17.Checked | rb18.Checked)
		{
			val.SetParameterValue("t21", (object)DataGridView10.Rows[0].Cells[34].Value.ToString().Trim());
			val.SetParameterValue("t22", (object)DataGridView10.Rows[0].Cells[35].Value.ToString().Trim());
			val.SetParameterValue("t23", (object)DataGridView10.Rows[0].Cells[36].Value.ToString().Trim());
			val.SetParameterValue("t24", (object)DataGridView10.Rows[0].Cells[37].Value.ToString().Trim());
			val.SetParameterValue("t25", (object)DataGridView10.Rows[0].Cells[38].Value.ToString().Trim());
			val.SetParameterValue("t26", (object)DataGridView10.Rows[0].Cells[39].Value.ToString().Trim());
			val.SetParameterValue("t27", (object)DataGridView10.Rows[0].Cells[79].Value.ToString().Trim());
			val.SetParameterValue("t28", (object)DataGridView10.Rows[0].Cells[77].Value.ToString().Trim());
			val.SetParameterValue("tbold7", (object)DataGridView10.Rows[0].Cells[47].Value.ToString().Trim());
			val.SetParameterValue("tbold8", (object)DataGridView10.Rows[0].Cells[48].Value.ToString().Trim());
			val.SetParameterValue("tbold9", (object)DataGridView10.Rows[0].Cells[49].Value.ToString().Trim());
			val.SetParameterValue("tbold10", (object)DataGridView10.Rows[0].Cells[50].Value.ToString().Trim());
			val.SetParameterValue("tbold11", (object)DataGridView10.Rows[0].Cells[51].Value.ToString().Trim());
			val.SetParameterValue("tbold12", (object)DataGridView10.Rows[0].Cells[52].Value.ToString().Trim());
		}
		if (rb12.Checked | rb11.Checked | rb3.Checked | rb9.Checked | rb7.Checked | rb8.Checked | rb15.Checked | rb16.Checked | rb17.Checked | rb18.Checked)
		{
			val.SetParameterValue("tbold1", (object)DataGridView10.Rows[0].Cells[40].Value.ToString().Trim());
			val.SetParameterValue("tbold2", (object)DataGridView10.Rows[0].Cells[41].Value.ToString().Trim());
			val.SetParameterValue("tbold3", (object)DataGridView10.Rows[0].Cells[42].Value.ToString().Trim());
			val.SetParameterValue("tbold4", (object)DataGridView10.Rows[0].Cells[43].Value.ToString().Trim());
			val.SetParameterValue("tbold5", (object)DataGridView10.Rows[0].Cells[44].Value.ToString().Trim());
			val.SetParameterValue("tbold6", (object)DataGridView10.Rows[0].Cells[45].Value.ToString().Trim());
		}
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
		if (rb12.Checked | rb11.Checked | rb9.Checked | rb7.Checked | rb15.Checked | rb16.Checked | rb18.Checked)
		{
			if (rb15.Checked)
			{
				if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
				{
					val.SetParameterValue("PType", (object)"द\u0947यक ");
				}
			}
			else if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
			{
				val.SetParameterValue("PType", (object)"Bill ");
			}
			val.SetParameterValue("RctFrom", (object)mtxtDateFrom.Text);
			val.SetParameterValue("RctTo", (object)mtxtDateTo.Text);
		}
		else if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Bill No. ");
		}
		if (rb12.Checked | rb11.Checked | rb7.Checked | rb8.Checked | rb9.Checked | rb15.Checked | rb16.Checked | rb17.Checked | rb18.Checked)
		{
			val.SetParameterValue("printbreceipt", (object)cmbshowblankreceipt.Text.Trim());
		}
		if (rb4.Checked)
		{
			val.SetParameterValue("PB", (object)"N");
		}
		if (!rb3.Checked && !rb4.Checked)
		{
			if (!rb12.Checked)
			{
				val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
				val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
			}
			else if (Operators.CompareString(DataGridView10.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
			{
				val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
				val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
				if (chkName2.Checked)
				{
					val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode2.jpg"));
				}
			}
		}
		if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Dr.Note No.");
		}
		if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Cr.Note No.");
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace("/", "_");
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace("\\", "_");
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace("*", "_");
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace(":", "_");
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace("?", "_");
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace("<", "_");
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace(">", "_");
			DataGridView9.Rows[0].Cells[2].Value = DataGridView9.Rows[0].Cells[2].Value.ToString().Replace("|", "_");
			val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView9.Rows[0].Cells[2].Value.ToString().Trim() + "BillWithReceipt.pdf";
			ExportOptions exportOptions = val.ExportOptions;
			ExportOptions val3 = exportOptions;
			val3.ExportDestinationType = (ExportDestinationType)1;
			val3.ExportFormatType = (ExportFormatType)5;
			val3.DestinationOptions = val2;
			val3.FormatOptions = formatOptions;
			val3 = null;
			val.Export();
			string subText = ((!rb8.Checked) ? (DataGridView9.Rows[0].Cells[62].Value.ToString().Trim() + " : " + DataGridView9.Rows[0].Cells[2].Value.ToString().Trim() + " : Society Bill : " + txtSubject.Text) : (DataGridView9.Rows[0].Cells[70].Value.ToString().Trim() + " : " + DataGridView9.Rows[0].Cells[2].Value.ToString().Trim() + " : Society Bill : " + txtSubject.Text));
			cEmail cEmail2 = new cEmail();
			cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, subText);
			if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
			{
				dt1.Rows.Add(DataGridView9.Rows[0].Cells[2].Value.ToString().Trim(), mailidto, "Failed");
			}
			else
			{
				dt1.Rows.Add(DataGridView9.Rows[0].Cells[2].Value.ToString().Trim(), mailidto, "Sent");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGridMailMemberAccount()
	{
		//IL_3c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_3771: Unknown result type (might be due to invalid IL or missing references)
		//IL_3778: Expected O, but got Unknown
		//IL_3778: Unknown result type (might be due to invalid IL or missing references)
		//IL_377f: Expected O, but got Unknown
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocMember WHERE (SocMember.SocAccountMainId=" + Conversions.ToString(VMemId) + ") ORDER BY SocMember.SocAccountMainId", selectConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocAccountMainId=" + Conversions.ToString(VMemId) + "  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView4.DataSource = dataTable2;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Round(Sum(SocTran.SocTranAmount),2) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranDate) < #" + Constant.dateRangeFrom + "#) And ((SocTran.SocAccountMainId) = " + Conversions.ToString(VMemId) + ")) GROUP BY SocTran.SocAccountMainId", selectConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView7.DataSource = dataTable3;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 22;
		DataGridView5.Rows.Add();
		DataGridView5.Rows[0].Cells[0].Value = Constant.MemberCodeRangeFrom;
		DataGridView5.Rows[0].Cells[1].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString() + DataGridView3.Rows[0].Cells[12].Value.ToString();
		DataGridView5.Rows[0].Cells[5].Value = "Opening Balance";
		DataGridView5.Rows[0].Cells[21].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[8].Value);
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[23].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[24].Value)), 2);
		num2 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[23].Value)), 2);
		num3 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[24].Value)), 2);
		if (DataGridView7.RowCount > 0)
		{
			num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[0].Cells[1].Value)), 2);
		}
		DataGridView5.Rows[0].Cells[2].Value = "";
		DataGridView5.Rows[0].Cells[3].Value = "";
		DataGridView5.Rows[0].Cells[4].Value = "Opening Balance ..........";
		DataGridView5.Rows[0].Cells[6].Value = num3;
		DataGridView5.Rows[0].Cells[5].Value = num2;
		DataGridView5.Rows[0].Cells[9].Value = num;
		DataGridView5.Rows[0].Cells[7].Value = "";
		DataGridView5.Rows[0].Cells[8].Value = "";
		DataGridView5.Rows[0].Cells[21].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[8].Value);
		if (num < 0.0)
		{
			DataGridView5.Rows[0].Cells[8].Value = 0.0 - num;
			num5 += Math.Round(Conversion.Val((object)num), 2);
		}
		else
		{
			DataGridView5.Rows[0].Cells[7].Value = num;
			num4 += Math.Round(Conversion.Val((object)num), 2);
		}
		DataGridView5.Rows[0].Cells[10].Value = "";
		DataGridView5.Rows[0].Cells[11].Value = "";
		DataGridView5.Rows[0].Cells[12].Value = "";
		DataGridView5.Rows[0].Cells[13].Value = "";
		DataGridView5.Rows[0].Cells[14].Value = "";
		DataGridView5.Rows[0].Cells[15].Value = "";
		DataGridView5.Rows[0].Cells[16].Value = "O";
		checked
		{
			int num6 = DataGridView4.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num9 = num6;
				if (num8 > num9)
				{
					break;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[num7 + 1].Cells[0].Value = Constant.MemberCodeRangeFrom;
				DataGridView5.Rows[num7 + 1].Cells[1].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString() + DataGridView3.Rows[0].Cells[12].Value.ToString();
				DataGridView5.Rows[num7 + 1].Cells[2].Value = DataGridView4.Rows[num7].Cells[8].Value.ToString().Substring(0, 10);
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MRct", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Receipt-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[8].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[19].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num5 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MCrn", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Cr.Note-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[8].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[22].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num5 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MBil", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Bill-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[22].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num4 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MDbn", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Dr.Note-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[22].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num4 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MAdj", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Adjustment-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[19].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num4 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MJnl", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Mem.JV.-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)) > 0.0)
					{
						DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
						DataGridView5.Rows[num7 + 1].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
						DataGridView5.Rows[num7 + 1].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					}
					else
					{
						DataGridView5.Rows[num7 + 1].Cells[8].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
						DataGridView5.Rows[num7 + 1].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
						DataGridView5.Rows[num7 + 1].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					}
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[19].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num5 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				DataGridView5.Rows[num7 + 1].Cells[9].Value = num;
				DataGridView5.Rows[num7 + 1].Cells[16].Value = "T";
				num7++;
			}
			DataGridView5.Rows.Add();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = Constant.MemberCodeRangeFrom;
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString() + DataGridView3.Rows[0].Cells[12].Value.ToString();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "Closing Balance ..........";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = Math.Round(num3, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = Math.Round(num2, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = Math.Round(num4, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = 0.0 - Math.Round(num5, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = Math.Round(num, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[14].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[15].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = "C";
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
			DataGridView5.Columns[21].Name = "C22";
			DataTable dataTable4 = new DataTable();
			DataTable dataTable5 = dataTable4;
			dataTable5.Columns.Add("C1");
			dataTable5.Columns.Add("C2");
			dataTable5.Columns.Add("C3");
			dataTable5.Columns.Add("C4");
			dataTable5.Columns.Add("C5");
			dataTable5.Columns.Add("C6");
			dataTable5.Columns.Add("C7");
			dataTable5.Columns.Add("C8");
			dataTable5.Columns.Add("C9");
			dataTable5.Columns.Add("C10");
			dataTable5.Columns.Add("C11");
			dataTable5.Columns.Add("C12");
			dataTable5.Columns.Add("C13");
			dataTable5.Columns.Add("C14");
			dataTable5.Columns.Add("C15");
			dataTable5.Columns.Add("C16");
			dataTable5.Columns.Add("C17");
			dataTable5.Columns.Add("C18");
			dataTable5.Columns.Add("C19");
			dataTable5.Columns.Add("C20");
			dataTable5.Columns.Add("C21");
			dataTable5.Columns.Add("C22");
			dataTable5 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
			{
				dataTable4.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value));
			}
			string text = "Member Account from ";
			ReportDocument val = default(ReportDocument);
			if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) == 0)
			{
				val = (ReportDocument)(object)new CReprotMemAcNew();
			}
			if (Operators.CompareString(cmbMonthlyBreak.Text, "Detail", false) == 0)
			{
				val = (ReportDocument)(object)new CReprotMemAcDetailNew();
			}
			val.SetDataSource(dataTable4);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text);
			val.SetParameterValue("Pbreak", (object)"NO");
			val.SetParameterValue("PCashBank", (object)"No");
			val.SetParameterValue("Pbldg", (object)"No");
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			try
			{
				DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
				PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("/", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("\\", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("*", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace(":", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("?", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("<", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace(">", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("|", "_");
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView5.Rows[0].Cells[0].Value.ToString().Trim() + "MemberAccount.pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				cEmail cEmail2 = new cEmail();
				cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, txtSubject.Text);
				if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Failed");
				}
				else
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Sent");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillMailMemberRegister()
	{
		//IL_1d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_189f: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a6: Expected O, but got Unknown
		//IL_18a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ad: Expected O, but got Unknown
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
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[2].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[3].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[37].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[9].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView4.Rows[num2].Cells[9 + DataGridView8.RowCount].Value, (object)" "), DataGridView4.Rows[num2].Cells[10 + DataGridView8.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[11 + DataGridView8.RowCount].Value);
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[10].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView4.Rows[num2].Cells[12 + DataGridView8.RowCount].Value, (object)" "), DataGridView4.Rows[num2].Cells[13 + DataGridView8.RowCount].Value), (object)" "), DataGridView4.Rows[num2].Cells[14 + DataGridView8.RowCount].Value);
				int num5 = DataGridView8.RowCount - 1;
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
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[11 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5 + DataGridView8.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[12 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6 + DataGridView8.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[13 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[7 + DataGridView8.RowCount].Value));
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[14 + DataGridView8.RowCount].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[8 + DataGridView8.RowCount].Value)), 2);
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
			if (rb14.Checked)
			{
				val = (ReportDocument)(object)new CReportMemberRegister14head();
			}
			if (rb21.Checked)
			{
				val = (ReportDocument)(object)new CReportMemberRegister21head();
			}
			val.SetDataSource(dataTable);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
			val.SetParameterValue("P1", (object)"No");
			val.SetParameterValue("P2", (object)"No");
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
			int num10 = DataGridView8.RowCount - 1;
			int num11 = 0;
			while (true)
			{
				int num12 = num11;
				num4 = num10;
				if (num12 > num4)
				{
					break;
				}
				val.SetParameterValue("H" + Conversion.Val((object)(num11 + 1)).ToString().Trim() + "", RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num11].Cells[3].Value));
				num11++;
			}
			val.SetParameterValue("H" + Conversion.Val((object)(1 + DataGridView8.RowCount)).ToString().Trim() + "", (object)"Interest");
			val.SetParameterValue("H" + Conversion.Val((object)(2 + DataGridView8.RowCount)).ToString().Trim() + "", (object)"Debit");
			val.SetParameterValue("H" + Conversion.Val((object)(3 + DataGridView8.RowCount)).ToString().Trim() + "", (object)"Credit");
			val.SetParameterValue("H" + Conversion.Val((object)(4 + DataGridView8.RowCount)).ToString().Trim() + "", (object)"Balance");
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			try
			{
				DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
				PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
				if (DataGridView7.RowCount > 0)
				{
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace("/", "__");
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace("\\", "__");
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace("*", "__");
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace(":", "__");
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace("?", "__");
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace("<", "__");
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace(">", "__");
					DataGridView7.Rows[0].Cells[0].Value = DataGridView7.Rows[0].Cells[0].Value.ToString().Replace("|", "__");
					val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView7.Rows[0].Cells[0].Value.ToString().Trim() + "MemberRegister.pdf";
					ExportOptions exportOptions = val.ExportOptions;
					ExportOptions val3 = exportOptions;
					val3.ExportDestinationType = (ExportDestinationType)1;
					val3.ExportFormatType = (ExportFormatType)5;
					val3.DestinationOptions = val2;
					val3.FormatOptions = formatOptions;
					val3 = null;
					val.Export();
					cEmail cEmail2 = new cEmail();
					cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, txtSubject.Text);
					if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
					{
						dt1.Rows.Add(DataGridView7.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Failed");
					}
					else
					{
						dt1.Rows.Add(DataGridView7.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Sent");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridMailMemberRegister()
	{
		DataGridView5.DataSource = null;
		DataGridView5.ColumnCount = 0;
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocMemberLedger WHERE (((SocMemberLedger.DateIndex)>=#" + Constant.dateRangeFrom + "#)) and (((SocMemberLedger.DateIndex)<=#" + Constant.dateRangeto + "#)) ORDER BY SocMemberLedger.ledgerIndex, SocMemberLedger.DateIndex, SocMemberLedger.TranTypeIndex, SocMemberLedger.TranNoIndex", oleDbConnection);
		DataTable dataTable = new DataTable("SocMemberLedger");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView5.DataSource = dataTable;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocMember.* FROM SocMember WHERE (SocMember.MemCode>='" + Constant.MemberCodeRangeFrom + "' AND SocMember.MemCode<='" + Constant.MemberCodeRangeFrom + "' ) ORDER BY SocMember.MemCode asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView9.DataSource = dataTable2;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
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
		DataGridView8.DataSource = dataTable4;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 52;
		long num = -1L;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double[] array = new double[41];
		checked
		{
			int num5 = DataGridView9.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num8 = num5;
				if (num7 > num8)
				{
					break;
				}
				num2 = 0.0;
				num3 = 0.0;
				num2 = Conversions.ToDouble(DataGridView9.Rows[num6].Cells[23].Value);
				num3 = Conversions.ToDouble(DataGridView9.Rows[num6].Cells[24].Value);
				int num9 = DataGridView3.RowCount - 1;
				int num10 = 0;
				while (true)
				{
					int num11 = num10;
					num8 = num9;
					if (num11 > num8)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num10].Cells[0].Value, DataGridView9.Rows[num6].Cells[1].Value, false))
					{
						num2 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num10].Cells[3].Value));
						num3 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num10].Cells[2].Value));
					}
					num10++;
				}
				num4 = num2 + num3;
				num++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num].Cells[2].Value = "Opening";
				DataGridView4.Rows[(int)num].Cells[3].Value = "";
				DataGridView4.Rows[(int)num].Cells[0].Value = DataGridView9.Rows[num6].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num].Cells[1].Value = DataGridView9.Rows[num6].Cells[9].Value.ToString() + DataGridView9.Rows[num6].Cells[10].Value.ToString() + DataGridView9.Rows[num6].Cells[11].Value.ToString() + DataGridView9.Rows[num6].Cells[12].Value.ToString();
				DataGridView4.Rows[(int)num].Cells[8 + DataGridView8.RowCount].Value = Conversion.Val((object)num4);
				DataGridView4.Rows[(int)num].Cells[40].Value = Conversion.Val((object)num4);
				DataGridView4.Rows[(int)num].Cells[37].Value = "O";
				DataGridView4.Rows[(int)num].Cells[41].Value = "O";
				DataGridView4.Rows[(int)num].Cells[44].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[8].Value);
				int num12 = DataGridView5.RowCount - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num8 = num12;
					if (num14 > num8)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[num13].Cells[1].Value, DataGridView9.Rows[num6].Cells[1].Value, false))
					{
						if ((Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num++;
							DataGridView4.Rows.Add();
							DataGridView4.Rows[(int)num].Cells[2].Value = DataGridView5.Rows[num13].Cells[6].Value.ToString() + "-" + DataGridView5.Rows[num13].Cells[7].Value.ToString();
							DataGridView4.Rows[(int)num].Cells[41].Value = "T";
							DataGridView4.Rows[(int)num].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[6].Value);
							DataGridView4.Rows[(int)num].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[7].Value);
							DataGridView4.Rows[(int)num].Cells[3].Value = DataGridView5.Rows[num13].Cells[5].Value.ToString().Substring(0, 10);
							DataGridView4.Rows[(int)num].Cells[0].Value = DataGridView9.Rows[num6].Cells[2].Value.ToString().Trim();
							DataGridView4.Rows[(int)num].Cells[1].Value = DataGridView9.Rows[num6].Cells[9].Value.ToString() + DataGridView9.Rows[num6].Cells[10].Value.ToString() + DataGridView9.Rows[num6].Cells[11].Value.ToString() + DataGridView9.Rows[num6].Cells[12].Value.ToString();
							DataGridView4.Rows[(int)num].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[10].Value);
							DataGridView4.Rows[(int)num].Cells[46].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[11].Value);
							DataGridView4.Rows[(int)num].Cells[47].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[12].Value);
							DataGridView4.Rows[(int)num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[18].Value);
							DataGridView4.Rows[(int)num].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[6].Value);
							if ((Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0))
							{
								int num15 = DataGridView8.RowCount - 1;
								int num16 = 0;
								while (true)
								{
									int num17 = num16;
									num8 = num15;
									if (num17 > num8)
									{
										break;
									}
									DataGridView4.Rows[(int)num].Cells[5 + num16].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[num16 + 22].Value));
									array[5 + num16] = Conversion.Val((object)array[5 + num16]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[num16 + 22].Value));
									num16++;
								}
								DataGridView4.Rows[(int)num].Cells[5 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[11].Value));
								DataGridView4.Rows[(int)num].Cells[6 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								DataGridView4.Rows[(int)num].Cells[8 + DataGridView8.RowCount].Value = Conversion.Val((object)num4) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								DataGridView4.Rows[(int)num].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								DataGridView4.Rows[(int)num].Cells[40].Value = Conversion.Val((object)num4) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								num4 = num4 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							else
							{
								int num18 = DataGridView8.RowCount - 1;
								int num19 = 0;
								while (true)
								{
									int num20 = num19;
									num8 = num18;
									if (num20 > num8)
									{
										break;
									}
									DataGridView4.Rows[(int)num].Cells[5 + num19].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[num19 + 22].Value));
									array[5 + num19] = Conversion.Val((object)array[5 + num19]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[num19 + 22].Value));
									num19++;
								}
								DataGridView4.Rows[(int)num].Cells[5 + DataGridView8.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[11].Value));
								array[6 + DataGridView8.RowCount] = Conversion.Val((object)array[6 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[11].Value));
								DataGridView4.Rows[(int)num].Cells[7 + DataGridView8.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
								DataGridView4.Rows[(int)num].Cells[8 + DataGridView8.RowCount].Value = Conversion.Val((object)num4) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
								DataGridView4.Rows[(int)num].Cells[39].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
								DataGridView4.Rows[(int)num].Cells[40].Value = Conversion.Val((object)num4) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
								num4 = num4 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							DataGridView4.Rows[(int)num].Cells[9 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[14].Value);
							DataGridView4.Rows[(int)num].Cells[10 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[15].Value);
							DataGridView4.Rows[(int)num].Cells[11 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[16].Value);
							DataGridView4.Rows[(int)num].Cells[12 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[19].Value);
							DataGridView4.Rows[(int)num].Cells[13 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[20].Value);
							DataGridView4.Rows[(int)num].Cells[14 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[21].Value);
							DateTime dateTime = Conversions.ToDate(DataGridView5.Rows[num13].Cells[5].Value);
							DataGridView4.Rows[(int)num].Cells[15 + DataGridView8.RowCount].Value = dateTime;
							array[5 + DataGridView8.RowCount] = Conversion.Val((object)array[5 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[11].Value));
							array[6 + DataGridView8.RowCount] = Conversion.Val((object)array[6 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
							if ((Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0))
							{
								array[7 + DataGridView8.RowCount] = Conversion.Val((object)array[7 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							else
							{
								array[7 + DataGridView8.RowCount] = Conversion.Val((object)array[7 + DataGridView8.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							array[8 + DataGridView8.RowCount] = Conversion.Val((object)array[8 + DataGridView8.RowCount]) + Conversion.Val((object)num4);
							array[9 + DataGridView8.RowCount] = Conversion.Val((object)array[9 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[14].Value));
						}
						else
						{
							num++;
							DataGridView4.Rows.Add();
							DataGridView4.Rows[(int)num].Cells[2].Value = DataGridView5.Rows[num13].Cells[6].Value.ToString() + "-" + DataGridView5.Rows[num13].Cells[7].Value.ToString();
							DataGridView4.Rows[(int)num].Cells[41].Value = "T";
							DataGridView4.Rows[(int)num].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[6].Value);
							DataGridView4.Rows[(int)num].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[7].Value);
							DataGridView4.Rows[(int)num].Cells[3].Value = DataGridView5.Rows[num13].Cells[5].Value.ToString().Substring(0, 10);
							DataGridView4.Rows[(int)num].Cells[0].Value = DataGridView9.Rows[num6].Cells[2].Value.ToString().Trim();
							DataGridView4.Rows[(int)num].Cells[1].Value = DataGridView9.Rows[num6].Cells[9].Value.ToString() + DataGridView9.Rows[num6].Cells[10].Value.ToString() + DataGridView9.Rows[num6].Cells[11].Value.ToString() + DataGridView9.Rows[num6].Cells[12].Value.ToString();
							DataGridView4.Rows[(int)num].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[10].Value);
							DataGridView4.Rows[(int)num].Cells[46].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[11].Value);
							DataGridView4.Rows[(int)num].Cells[47].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[12].Value);
							DataGridView4.Rows[(int)num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[18].Value);
							DataGridView4.Rows[(int)num].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[6].Value);
							if (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MRct", false) == 0)
							{
								DataGridView4.Rows[(int)num].Cells[7 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
								DataGridView4.Rows[(int)num].Cells[39].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							else if (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MJnl", false) == 0)
							{
								DataGridView4.Rows[(int)num].Cells[6 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								DataGridView4.Rows[(int)num].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								DataGridView4.Rows[(int)num].Cells[7 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
								DataGridView4.Rows[(int)num].Cells[39].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							else
							{
								DataGridView4.Rows[(int)num].Cells[6 + DataGridView8.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								DataGridView4.Rows[(int)num].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
							}
							num4 = num4 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							DataGridView4.Rows[(int)num].Cells[8 + DataGridView8.RowCount].Value = Conversion.Val((object)num4);
							DataGridView4.Rows[(int)num].Cells[40].Value = Conversion.Val((object)num4);
							DataGridView4.Rows[(int)num].Cells[9 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[14].Value);
							DataGridView4.Rows[(int)num].Cells[10 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[15].Value);
							DataGridView4.Rows[(int)num].Cells[11 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[16].Value);
							DataGridView4.Rows[(int)num].Cells[12 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[19].Value);
							DataGridView4.Rows[(int)num].Cells[13 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[20].Value);
							DataGridView4.Rows[(int)num].Cells[14 + DataGridView8.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[21].Value);
							DateTime dateTime = Conversions.ToDate(DataGridView5.Rows[num13].Cells[5].Value);
							DataGridView4.Rows[(int)num].Cells[15 + DataGridView8.RowCount].Value = dateTime;
							if (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MRct", false) == 0)
							{
								array[7 + DataGridView8.RowCount] = Conversion.Val((object)array[7 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							else if (Operators.CompareString(DataGridView5.Rows[num13].Cells[6].Value.ToString().Trim(), "MJnl", false) == 0)
							{
								array[6 + DataGridView8.RowCount] = Conversion.Val((object)array[6 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
								array[7 + DataGridView8.RowCount] = Conversion.Val((object)array[7 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[13].Value));
							}
							else
							{
								array[6 + DataGridView8.RowCount] = Conversion.Val((object)array[6 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[12].Value));
							}
							array[8 + DataGridView8.RowCount] = Conversion.Val((object)array[8 + DataGridView8.RowCount]) + Conversion.Val((object)num4);
							array[9 + DataGridView8.RowCount] = Conversion.Val((object)array[9 + DataGridView8.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num13].Cells[14].Value));
						}
					}
					num13++;
				}
				num++;
				DataGridView4.Rows.Add();
				DataGridView4.Rows[(int)num].Cells[8 + DataGridView8.RowCount].Value = num4;
				DataGridView4.Rows[(int)num].Cells[40].Value = num4;
				int num21 = DataGridView8.RowCount + 2;
				int num22 = 0;
				while (true)
				{
					int num23 = num22;
					num8 = num21;
					if (num23 > num8)
					{
						break;
					}
					DataGridView4.Rows[(int)num].Cells[5 + num22].Value = array[5 + num22];
					array[5 + num22] = 0.0;
					num22++;
				}
				DataGridView4.Rows[(int)num].Cells[2].Value = "Closing";
				DataGridView4.Rows[(int)num].Cells[0].Value = DataGridView9.Rows[num6].Cells[2].Value.ToString().Trim();
				DataGridView4.Rows[(int)num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[9].Value);
				DataGridView4.Rows[(int)num].Cells[45].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[10].Value);
				DataGridView4.Rows[(int)num].Cells[46].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[11].Value);
				DataGridView4.Rows[(int)num].Cells[47].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[12].Value);
				DataGridView4.Rows[(int)num].Cells[37].Value = "C";
				DataGridView4.Rows[(int)num].Cells[41].Value = "C";
				num6++;
			}
			GetFillMailMemberRegister();
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridMailMemberConfirm()
	{
		//IL_3f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aad: Expected O, but got Unknown
		//IL_3aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab4: Expected O, but got Unknown
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocMember WHERE (SocMember.SocAccountMainId=" + Conversions.ToString(VMemId) + ") ORDER BY SocMember.SocAccountMainId", selectConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocAccountMainId=" + Conversions.ToString(VMemId) + "  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView4.DataSource = dataTable2;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Round(Sum(SocTran.SocTranAmount),2) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranDate) < #" + Constant.dateRangeFrom + "#) And ((SocTran.SocAccountMainId) = " + Conversions.ToString(VMemId) + ")) GROUP BY SocTran.SocAccountMainId", selectConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView7.DataSource = dataTable3;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable4 = new DataTable("SocInfo");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView8.DataSource = dataTable4;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 22;
		DataGridView5.Rows.Add();
		DataGridView5.Rows[0].Cells[0].Value = Constant.MemberCodeRangeFrom;
		DataGridView5.Rows[0].Cells[1].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString() + DataGridView3.Rows[0].Cells[12].Value.ToString();
		DataGridView5.Rows[0].Cells[5].Value = "Opening Balance";
		DataGridView5.Rows[0].Cells[21].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[8].Value);
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[23].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[24].Value)), 2);
		num2 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[23].Value)), 2);
		num3 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[24].Value)), 2);
		if (DataGridView7.RowCount > 0)
		{
			num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[0].Cells[1].Value)), 2);
		}
		DataGridView5.Rows[0].Cells[2].Value = "";
		DataGridView5.Rows[0].Cells[3].Value = "";
		DataGridView5.Rows[0].Cells[4].Value = "Opening Balance ..........";
		DataGridView5.Rows[0].Cells[6].Value = num3;
		DataGridView5.Rows[0].Cells[5].Value = num2;
		DataGridView5.Rows[0].Cells[9].Value = num;
		DataGridView5.Rows[0].Cells[7].Value = "";
		DataGridView5.Rows[0].Cells[8].Value = "";
		DataGridView5.Rows[0].Cells[21].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[8].Value);
		if (num < 0.0)
		{
			DataGridView5.Rows[0].Cells[8].Value = 0.0 - num;
			num5 += Math.Round(Conversion.Val((object)num), 2);
		}
		else
		{
			DataGridView5.Rows[0].Cells[7].Value = num;
			num4 += Math.Round(Conversion.Val((object)num), 2);
		}
		DataGridView5.Rows[0].Cells[10].Value = "";
		DataGridView5.Rows[0].Cells[11].Value = "";
		DataGridView5.Rows[0].Cells[12].Value = "";
		DataGridView5.Rows[0].Cells[13].Value = "";
		DataGridView5.Rows[0].Cells[14].Value = "";
		DataGridView5.Rows[0].Cells[15].Value = "";
		DataGridView5.Rows[0].Cells[16].Value = "O";
		checked
		{
			int num6 = DataGridView4.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num9 = num6;
				if (num8 > num9)
				{
					break;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[num7 + 1].Cells[0].Value = Constant.MemberCodeRangeFrom;
				DataGridView5.Rows[num7 + 1].Cells[1].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString() + DataGridView3.Rows[0].Cells[12].Value.ToString();
				DataGridView5.Rows[num7 + 1].Cells[2].Value = DataGridView4.Rows[num7].Cells[8].Value.ToString().Substring(0, 10);
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MRct", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Receipt-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[8].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[19].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num5 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MCrn", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Cr.Note-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[8].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[22].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num5 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MBil", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Bill-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[22].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num4 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MDbn", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Dr.Note-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[22].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num4 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MAdj", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Adjustment-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					DataGridView5.Rows[num7 + 1].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[19].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num4 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString(), "MJnl", false) == 0)
				{
					DataGridView5.Rows[num7 + 1].Cells[3].Value = "Mem.JV.-" + DataGridView4.Rows[num7].Cells[7].Value.ToString();
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)) < 0.0)
					{
						DataGridView5.Rows[num7 + 1].Cells[8].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					}
					else
					{
						DataGridView5.Rows[num7 + 1].Cells[7].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value));
					}
					DataGridView5.Rows[num7 + 1].Cells[6].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value));
					DataGridView5.Rows[num7 + 1].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value));
					DataGridView5.Rows[num7 + 1].Cells[10].Value = DataGridView4.Rows[num7].Cells[16].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[11].Value = DataGridView4.Rows[num7].Cells[17].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[12].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[13].Value = DataGridView4.Rows[num7].Cells[19].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[14].Value = DataGridView4.Rows[num7].Cells[20].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[15].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString();
					DataGridView5.Rows[num7 + 1].Cells[17].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[18].Value = "";
					DataGridView5.Rows[num7 + 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[6].Value);
					DataGridView5.Rows[num7 + 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[7].Value);
					num += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num5 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13].Value)), 2);
					num3 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[11].Value)), 2);
					num2 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[12].Value)), 2);
				}
				DataGridView5.Rows[num7 + 1].Cells[9].Value = num;
				DataGridView5.Rows[num7 + 1].Cells[16].Value = "T";
				num7++;
			}
			DataGridView5.Rows.Add();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = Constant.MemberCodeRangeFrom;
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString() + DataGridView3.Rows[0].Cells[12].Value.ToString();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "Closing Balance ..........";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = Math.Round(num3, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = Math.Round(num2, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = Math.Round(num4, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = 0.0 - Math.Round(num5, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = Math.Round(num, 2);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[14].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[15].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = "C";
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
			DataGridView5.Columns[21].Name = "C22";
			DataTable dataTable5 = new DataTable();
			DataTable dataTable6 = dataTable5;
			dataTable6.Columns.Add("C1");
			dataTable6.Columns.Add("C2");
			dataTable6.Columns.Add("C3");
			dataTable6.Columns.Add("C4");
			dataTable6.Columns.Add("C5");
			dataTable6.Columns.Add("C6");
			dataTable6.Columns.Add("C7");
			dataTable6.Columns.Add("C8");
			dataTable6.Columns.Add("C9");
			dataTable6.Columns.Add("C10");
			dataTable6.Columns.Add("C11");
			dataTable6.Columns.Add("C12");
			dataTable6.Columns.Add("C13");
			dataTable6.Columns.Add("C14");
			dataTable6.Columns.Add("C15");
			dataTable6.Columns.Add("C16");
			dataTable6.Columns.Add("C17");
			dataTable6.Columns.Add("C18");
			dataTable6.Columns.Add("C19");
			dataTable6.Columns.Add("C20");
			dataTable6.Columns.Add("C21");
			dataTable6.Columns.Add("C22");
			dataTable6 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
			{
				dataTable5.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value));
			}
			string text = "Member Account from ";
			ReportDocument val = default(ReportDocument);
			if (Operators.CompareString(DataGridView8.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) == 0)
				{
					val = (ReportDocument)(object)new CReprotMemAcConfNew03();
				}
			}
			else if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) == 0)
			{
				val = (ReportDocument)(object)new CReprotMemAcConfNew();
			}
			val.SetDataSource(dataTable5);
			val.SetParameterValue("t1", RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[2].Value));
			val.SetParameterValue("t2", RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[18].Value));
			if (Operators.CompareString(DataGridView8.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
			{
				val.SetParameterValue("t3", (object)("email Id: " + DataGridView8.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t3", (object)"");
			}
			if (Operators.CompareString(DataGridView8.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
			{
				val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView8.Rows[0].Cells[24].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t4", (object)"");
			}
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[11].Value));
			val.SetParameterValue("Ptext1", (object)txtDetail1.Text);
			val.SetParameterValue("Ptext2", (object)txtDetail2.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text);
			val.SetParameterValue("PSubject", (object)txtSubjectLetter.Text);
			val.SetParameterValue("Pbreak", (object)"NO");
			val.SetParameterValue("PCashBank", (object)"No");
			val.SetParameterValue("FooterText", (object)txtFooter.Text);
			val.SetParameterValue("t5", (object)txtDate.Text);
			if (Operators.CompareString(DataGridView8.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[19].Value)))
				{
					val.SetParameterValue("t19", (object)"");
				}
				else
				{
					val.SetParameterValue("t19", (object)("PAN No.: " + DataGridView8.Rows[0].Cells[19].Value.ToString().Trim()));
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[21].Value)))
				{
					val.SetParameterValue("t20", (object)"");
				}
				else
				{
					val.SetParameterValue("t20", (object)("GSTIN: " + DataGridView8.Rows[0].Cells[21].Value.ToString().Trim()));
				}
			}
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			try
			{
				DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
				PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("/", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("\\", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("*", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace(":", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("?", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("<", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace(">", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("|", "_");
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView5.Rows[0].Cells[0].Value.ToString().Trim() + "MemberConfirm.pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				cEmail cEmail2 = new cEmail();
				cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, txtSubject.Text);
				if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Failed");
				}
				else
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Sent");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridMailBill()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (rb13.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName2, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
			Constant.societyname = Conversions.ToString(DataGridView10.Rows[0].Cells[122].Value);
		}
		else
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
			Constant.societyname = Conversions.ToString(DataGridView10.Rows[0].Cells[1].Value);
		}
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeFrom.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView7.DataSource = dataTable2;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.AccName, * FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.MainAccount)='N')) ORDER BY SocTran.SocTranNo, SocTran.AccIndex", selectConnection);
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
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocMember.MemCode, * FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranClass)=2) AND ((SocTran.SocTranType)='MJnl')) ORDER BY SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable5 = new DataTable("SocTran");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView13.DataSource = dataTable5;
		DataGridView13.ReadOnly = true;
		DataGridView13.RowHeadersVisible = false;
		DataGridView13.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable6 = new DataTable("SocInfo");
		oleDbDataAdapter6.Fill(dataTable6);
		DataGridView8.DataSource = dataTable6;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.RowCount = 0;
		DataGridView9.ColumnCount = 74;
		checked
		{
			int num = DataGridView7.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView9.Rows.Add();
				DataGridView9.Rows[num2].Cells[0].Value = DataGridView7.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[1].Value = DataGridView7.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView9.Rows[num2].Cells[2].Value = DataGridView7.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[3].Value = DataGridView7.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[4].Value = DataGridView7.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[8].Value = DataGridView7.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[9].Value = DataGridView7.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[10].Value = DataGridView7.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[59].Value = DataGridView7.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[60].Value = DataGridView7.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[61].Value = DataGridView7.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[62].Value = DataGridView7.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[63].Value = DataGridView7.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[64].Value = DataGridView7.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[65].Value = DataGridView7.Rows[num2].Cells[37].Value.ToString().Trim();
				if (rb13.Checked)
				{
					DataGridView9.Rows[num2].Cells[66].Value = DataGridView7.Rows[num2].Cells[66].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[67].Value = DataGridView7.Rows[num2].Cells[67].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[68].Value = DataGridView7.Rows[num2].Cells[68].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[69].Value = DataGridView7.Rows[num2].Cells[69].Value.ToString().Trim();
				}
				else
				{
					DataGridView9.Rows[num2].Cells[66].Value = DataGridView7.Rows[num2].Cells[38].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[67].Value = DataGridView7.Rows[num2].Cells[39].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[68].Value = DataGridView7.Rows[num2].Cells[40].Value.ToString().Trim();
					DataGridView9.Rows[num2].Cells[69].Value = DataGridView7.Rows[num2].Cells[41].Value.ToString().Trim();
				}
				DataGridView9.Rows[num2].Cells[71].Value = DataGridView7.Rows[num2].Cells[51].Value.ToString().Trim();
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[32].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView7.Rows[num2].Cells[11].Value)), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[33].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView7.Rows[num2].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[32].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[11].Value)), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[33].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12].Value)), 2);
				}
				num2++;
			}
			DataGridView9.Columns[0].Name = "C1";
			DataGridView9.Columns[1].Name = "C2";
			DataGridView9.Columns[2].Name = "C3";
			DataGridView9.Columns[3].Name = "C4";
			DataGridView9.Columns[4].Name = "C5";
			DataGridView9.Columns[5].Name = "C6";
			DataGridView9.Columns[6].Name = "C7";
			DataGridView9.Columns[7].Name = "C8";
			DataGridView9.Columns[8].Name = "C9";
			DataGridView9.Columns[9].Name = "C10";
			DataGridView9.Columns[10].Name = "C11";
			DataGridView9.Columns[11].Name = "C12";
			DataGridView9.Columns[12].Name = "C13";
			DataGridView9.Columns[13].Name = "C14";
			DataGridView9.Columns[14].Name = "C15";
			DataGridView9.Columns[15].Name = "C16";
			DataGridView9.Columns[16].Name = "C17";
			DataGridView9.Columns[17].Name = "C18";
			DataGridView9.Columns[18].Name = "C19";
			DataGridView9.Columns[19].Name = "C20";
			DataGridView9.Columns[20].Name = "C21";
			DataGridView9.Columns[21].Name = "C22";
			DataGridView9.Columns[22].Name = "C23";
			DataGridView9.Columns[23].Name = "C24";
			DataGridView9.Columns[24].Name = "C25";
			DataGridView9.Columns[25].Name = "C26";
			DataGridView9.Columns[26].Name = "C27";
			DataGridView9.Columns[27].Name = "C28";
			DataGridView9.Columns[28].Name = "C29";
			DataGridView9.Columns[29].Name = "C30";
			DataGridView9.Columns[30].Name = "C31";
			DataGridView9.Columns[31].Name = "C32";
			DataGridView9.Columns[32].Name = "C33";
			DataGridView9.Columns[33].Name = "C34";
			DataGridView9.Columns[34].Name = "C35";
			DataGridView9.Columns[35].Name = "C36";
			DataGridView9.Columns[36].Name = "C37";
			DataGridView9.Columns[37].Name = "C38";
			DataGridView9.Columns[38].Name = "H1";
			DataGridView9.Columns[39].Name = "H2";
			DataGridView9.Columns[40].Name = "H3";
			DataGridView9.Columns[41].Name = "H4";
			DataGridView9.Columns[42].Name = "H5";
			DataGridView9.Columns[43].Name = "H6";
			DataGridView9.Columns[44].Name = "H7";
			DataGridView9.Columns[45].Name = "H8";
			DataGridView9.Columns[46].Name = "H9";
			DataGridView9.Columns[47].Name = "H10";
			DataGridView9.Columns[48].Name = "H11";
			DataGridView9.Columns[49].Name = "H12";
			DataGridView9.Columns[50].Name = "H13";
			DataGridView9.Columns[51].Name = "H14";
			DataGridView9.Columns[52].Name = "H15";
			DataGridView9.Columns[53].Name = "H16";
			DataGridView9.Columns[54].Name = "H17";
			DataGridView9.Columns[55].Name = "H18";
			DataGridView9.Columns[56].Name = "H19";
			DataGridView9.Columns[57].Name = "H20";
			DataGridView9.Columns[58].Name = "H21";
			DataGridView9.Columns[59].Name = "C60";
			DataGridView9.Columns[60].Name = "C61";
			DataGridView9.Columns[61].Name = "C62";
			DataGridView9.Columns[62].Name = "C63";
			DataGridView9.Columns[63].Name = "C64";
			DataGridView9.Columns[64].Name = "C65";
			DataGridView9.Columns[65].Name = "C66";
			DataGridView9.Columns[66].Name = "C67";
			DataGridView9.Columns[67].Name = "C68";
			DataGridView9.Columns[68].Name = "C69";
			DataGridView9.Columns[69].Name = "C70";
			DataGridView9.Columns[70].Name = "C71";
			DataGridView9.Columns[71].Name = "C72";
			DataGridView9.Columns[72].Name = "C73";
			DataGridView9.Columns[73].Name = "C74";
			DataGridView9.Columns[0].HeaderText = "Bill No.";
			DataGridView9.Columns[1].HeaderText = "Bill Date";
			DataGridView9.Columns[2].HeaderText = "Mem Code";
			DataGridView9.Columns[3].HeaderText = "Mem.Name";
			DataGridView9.Columns[4].HeaderText = "Period";
			DataGridView9.Columns[5].HeaderText = "Interest";
			DataGridView9.Columns[6].HeaderText = "Principal";
			DataGridView9.Columns[7].HeaderText = "Total";
			DataGridView9.Columns[8].HeaderText = "Due Date";
			DataGridView9.Columns[9].HeaderText = "Particular1";
			DataGridView9.Columns[10].HeaderText = "Particular2";
			DataGridView9.ClearSelection();
			DataGridView9.Columns[32].HeaderText = "Interest";
			DataGridView9.Columns[33].HeaderText = "Total Bill";
			DataGridView9.Columns[34].HeaderText = "Arr. Principle";
			DataGridView9.Columns[35].HeaderText = "Arr. Interest";
			DataGridView9.Columns[36].HeaderText = "Arr. Total";
			DataGridView9.Columns[37].HeaderText = "Total Dues";
			int num5 = DataGridView9.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num6 = num2;
				int num4 = num5;
				if (num6 > num4)
				{
					break;
				}
				int num7 = Conversions.ToInteger(DataGridView9.Rows[num2].Cells[0].Value);
				int num8 = 11;
				if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
				{
					int num9 = DataGridView4.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						num4 = num9;
						if (num11 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num10].Cells[8].Value, (object)num7, false))
						{
							int num12 = DataGridView3.RowCount - 1;
							int num13 = 0;
							while (true)
							{
								int num14 = num13;
								num4 = num12;
								if (num14 > num4)
								{
									break;
								}
								if (Operators.CompareString(DataGridView4.Rows[num10].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num13].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num8 + 27].Value = DataGridView3.Rows[num13].Cells[2].Value.ToString().Trim();
									if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
									{
										DataGridView9.Rows[num2].Cells[num8].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView4.Rows[num10].Cells[14].Value)), 2);
									}
									if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
									{
										DataGridView9.Rows[num2].Cells[num8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num10].Cells[14].Value)), 2);
									}
									num8++;
								}
								num13++;
							}
						}
						num10++;
					}
				}
				if (Operators.CompareString(cmbZero.Text, "No", false) != 0)
				{
					int num15 = DataGridView4.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num16 = num10;
						num4 = num15;
						if (num16 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num10].Cells[8].Value, (object)num7, false))
						{
							int num17 = DataGridView3.RowCount - 1;
							int num18 = 0;
							while (true)
							{
								int num19 = num18;
								num4 = num17;
								if (num19 > num4)
								{
									break;
								}
								DataGridView9.Rows[num2].Cells[num18 + 38].Value = DataGridView3.Rows[num18].Cells[2].Value.ToString().Trim();
								if (Operators.CompareString(DataGridView4.Rows[num10].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num18].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
									{
										DataGridView9.Rows[num2].Cells[num18 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num10].Cells[14].Value);
									}
									if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
									{
										DataGridView9.Rows[num2].Cells[num18 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num10].Cells[14].Value);
									}
								}
								num18++;
							}
						}
						int num20 = DataGridView3.RowCount - 1;
						int num21 = 0;
						while (true)
						{
							int num22 = num21;
							num4 = num20;
							if (num22 > num4)
							{
								break;
							}
							if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num2].Cells[num21 + 11].Value)), Operators.CompareObjectEqual(DataGridView9.Rows[num2].Cells[num21 + 11].Value, (object)0, false))))
							{
								DataGridView9.Rows[num2].Cells[num21 + 11].Value = 0;
							}
							num21++;
						}
						num10++;
					}
				}
				num2++;
			}
			int num23 = DataGridView9.RowCount - 1;
			num2 = 0;
			double num30 = default(double);
			double num31 = default(double);
			double num32 = default(double);
			double num33 = default(double);
			while (true)
			{
				int num24 = num2;
				int num4 = num23;
				if (num24 > num4)
				{
					break;
				}
				double num25 = 0.0;
				double num26 = 0.0;
				int num27 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num28 = 0;
				while (true)
				{
					int num29 = num28;
					num4 = num27;
					if (num29 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num28].Cells[7].Value, DataGridView9.Rows[num2].Cells[2].Value, false))
					{
						num30 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num28].Cells[28].Value);
						num31 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num28].Cells[29].Value);
						num32 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num28].Cells[28].Value);
						num33 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num28].Cells[29].Value);
					}
					num28++;
				}
				int num34 = DataGridView5.RowCount - 1;
				int num35 = 0;
				while (true)
				{
					int num36 = num35;
					num4 = num34;
					if (num36 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num35].Cells[8].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num35].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num35].Cells[7].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num35].Cells[10].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num35].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num35].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num35].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num25 = Conversions.ToDouble(Operators.AddObject((object)num25, DataGridView5.Rows[num35].Cells[11].Value));
							num26 = Conversions.ToDouble(Operators.AddObject((object)num26, DataGridView5.Rows[num35].Cells[12].Value));
							num33 = Conversions.ToDouble(Operators.AddObject((object)num33, DataGridView5.Rows[num35].Cells[11].Value));
							num32 = Conversions.ToDouble(Operators.AddObject((object)num32, DataGridView5.Rows[num35].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num35].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num35].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num25 = Conversions.ToDouble(Operators.SubtractObject((object)num25, DataGridView5.Rows[num35].Cells[11].Value));
							num26 = Conversions.ToDouble(Operators.SubtractObject((object)num26, DataGridView5.Rows[num35].Cells[12].Value));
							num33 = Conversions.ToDouble(Operators.SubtractObject((object)num33, DataGridView5.Rows[num35].Cells[11].Value));
							num32 = Conversions.ToDouble(Operators.SubtractObject((object)num32, DataGridView5.Rows[num35].Cells[12].Value));
						}
					}
					num35++;
				}
				int num37 = DataGridView13.RowCount - 1;
				int num38 = 0;
				while (true)
				{
					int num39 = num38;
					num4 = num37;
					if (num39 > num4)
					{
						break;
					}
					GeneralValidation generalValidation2 = new GeneralValidation();
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView13.Rows[num38].Cells[9].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView13.Rows[num38].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView13.Rows[num38].Cells[8].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView13.Rows[num38].Cells[0].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView13.Rows[num38].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num25 = Conversions.ToDouble(Operators.AddObject((object)num25, DataGridView13.Rows[num38].Cells[12].Value));
						num26 = Conversions.ToDouble(Operators.AddObject((object)num26, DataGridView13.Rows[num38].Cells[13].Value));
						num33 = Conversions.ToDouble(Operators.AddObject((object)num33, DataGridView13.Rows[num38].Cells[12].Value));
						num32 = Conversions.ToDouble(Operators.AddObject((object)num32, DataGridView13.Rows[num38].Cells[13].Value));
					}
					num38++;
				}
				DataGridView9.Rows[num2].Cells[34].Value = Math.Round(num32, 2);
				DataGridView9.Rows[num2].Cells[35].Value = Math.Round(num33, 2);
				DataGridView9.Rows[num2].Cells[36].Value = Math.Round(num31 + num30 + num26 + num25, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[36].Value = 0;
				}
				if (rb13.Checked)
				{
					DataGridView9.Rows[num2].Cells[70].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[32].Value, DataGridView9.Rows[num2].Cells[33].Value), DataGridView9.Rows[num2].Cells[36].Value).ToString());
				}
				else
				{
					DataGridView9.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[32].Value, DataGridView9.Rows[num2].Cells[33].Value), DataGridView9.Rows[num2].Cells[36].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Math.Round(Conversion.Val(Operators.AddObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num32 + num33))), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Operators.AddObject(Operators.NegateObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num32 + num33));
				}
				num2++;
			}
			vRecCheck = DataGridView9.RowCount - 1;
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MailBill()
	{
		//IL_2266: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d20: Expected O, but got Unknown
		//IL_1d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d27: Expected O, but got Unknown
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
		dataTable2.Columns.Add("H1");
		dataTable2.Columns.Add("H2");
		dataTable2.Columns.Add("H3");
		dataTable2.Columns.Add("H4");
		dataTable2.Columns.Add("H5");
		dataTable2.Columns.Add("H6");
		dataTable2.Columns.Add("H7");
		dataTable2.Columns.Add("H8");
		dataTable2.Columns.Add("H9");
		dataTable2.Columns.Add("H10");
		dataTable2.Columns.Add("H11");
		dataTable2.Columns.Add("H12");
		dataTable2.Columns.Add("H13");
		dataTable2.Columns.Add("H14");
		dataTable2.Columns.Add("H15");
		dataTable2.Columns.Add("H16");
		dataTable2.Columns.Add("H17");
		dataTable2.Columns.Add("H18");
		dataTable2.Columns.Add("H19");
		dataTable2.Columns.Add("H20");
		dataTable2.Columns.Add("H21");
		dataTable2.Columns.Add("C60");
		dataTable2.Columns.Add("C61");
		dataTable2.Columns.Add("C62");
		dataTable2.Columns.Add("C63");
		dataTable2.Columns.Add("C64");
		dataTable2.Columns.Add("C65");
		dataTable2.Columns.Add("C66");
		dataTable2.Columns.Add("C67");
		dataTable2.Columns.Add("C68");
		dataTable2.Columns.Add("C69");
		dataTable2.Columns.Add("C70");
		dataTable2.Columns.Add("C71");
		dataTable2.Columns.Add("C72");
		dataTable2.Columns.Add("C73");
		dataTable2.Columns.Add("C74");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView9.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C74"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbSrNo.Text, "No", false) == 0)
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPage();
			}
			if (rb5.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPageVertical();
			}
			if (rb6.Checked)
			{
				val = (ReportDocument)(object)new CReportBillBifDouble();
			}
			if (rb10.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21headNew();
			}
			if (rb11.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21headNew1();
			}
			if (rb13.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPageVerticalMar();
			}
		}
		else
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPageSR();
			}
			if (rb5.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPageVerticalSR();
			}
			if (rb6.Checked)
			{
				val = (ReportDocument)(object)new CReportBillBifDoubleSR();
			}
			if (rb10.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21headNewSR();
			}
			if (rb11.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21headNew1SR();
			}
			if (rb13.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPageVerticalMar();
			}
		}
		lblDateFrom.Text = mtxtDateFrom.Text;
		lblDateTo.Text = mtxtDateTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("t1", (object)DataGridView10.Rows[0].Cells[2].Value.ToString().Trim());
		val.SetParameterValue("t2", (object)DataGridView10.Rows[0].Cells[18].Value.ToString().Trim());
		if (Operators.CompareString(DataGridView10.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb13.Checked)
			{
				val.SetParameterValue("t3", (object)("ईम\u0947ल आयड\u0940: " + DataGridView10.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t3", (object)("email Id: " + DataGridView10.Rows[0].Cells[23].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t3", (object)"");
		}
		if (Operators.CompareString(DataGridView10.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb13.Checked)
			{
				val.SetParameterValue("t4", (object)("स\u0902पर\u094dक क\u094dर.: " + DataGridView10.Rows[0].Cells[24].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView10.Rows[0].Cells[24].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t4", (object)"");
		}
		val.SetParameterValue("t5", (object)DataGridView10.Rows[0].Cells[11].Value.ToString().Trim());
		val.SetParameterValue("t6", (object)DataGridView10.Rows[0].Cells[13].Value.ToString().Trim());
		val.SetParameterValue("t7", (object)DataGridView10.Rows[0].Cells[14].Value.ToString().Trim());
		val.SetParameterValue("t8", (object)DataGridView10.Rows[0].Cells[26].Value.ToString().Trim());
		val.SetParameterValue("t9", (object)DataGridView10.Rows[0].Cells[27].Value.ToString().Trim());
		val.SetParameterValue("t10", (object)txtBillHeading.Text.Trim());
		val.SetParameterValue("t11", (object)cmbArrearsBifurcation.Text.Trim());
		val.SetParameterValue("t12", (object)cmbArrears.Text.Trim());
		val.SetParameterValue("t13", (object)DataGridView10.Rows[0].Cells[28].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView10.Rows[0].Cells[29].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView10.Rows[0].Cells[30].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView10.Rows[0].Cells[31].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView10.Rows[0].Cells[33].Value.ToString().Trim());
		val.SetParameterValue("PrintSign", (object)cmbSign.Text.Trim());
		val.SetParameterValue("Signpath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "Sign.jpg"));
		if (chkPANNo.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[19].Value)))
			{
				val.SetParameterValue("t19", (object)"");
			}
			else
			{
				val.SetParameterValue("t19", (object)DataGridView10.Rows[0].Cells[19].Value.ToString().Trim());
			}
		}
		else
		{
			val.SetParameterValue("t19", (object)"");
		}
		if (chkServiceTax.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[21].Value)))
			{
				val.SetParameterValue("t20", (object)"");
			}
			else
			{
				val.SetParameterValue("t20", (object)DataGridView10.Rows[0].Cells[21].Value.ToString().Trim());
			}
		}
		else
		{
			val.SetParameterValue("t20", (object)"");
		}
		if (rb10.Checked | rb11.Checked)
		{
			val.SetParameterValue("t21", (object)DataGridView10.Rows[0].Cells[34].Value.ToString().Trim());
			val.SetParameterValue("t22", (object)DataGridView10.Rows[0].Cells[35].Value.ToString().Trim());
			val.SetParameterValue("t23", (object)DataGridView10.Rows[0].Cells[36].Value.ToString().Trim());
			val.SetParameterValue("t24", (object)DataGridView10.Rows[0].Cells[37].Value.ToString().Trim());
			val.SetParameterValue("t25", (object)DataGridView10.Rows[0].Cells[38].Value.ToString().Trim());
			val.SetParameterValue("t26", (object)DataGridView10.Rows[0].Cells[39].Value.ToString().Trim());
			val.SetParameterValue("t27", (object)DataGridView10.Rows[0].Cells[79].Value.ToString().Trim());
			val.SetParameterValue("t28", (object)DataGridView10.Rows[0].Cells[77].Value.ToString().Trim());
			val.SetParameterValue("tbold7", (object)DataGridView10.Rows[0].Cells[47].Value.ToString().Trim());
			val.SetParameterValue("tbold8", (object)DataGridView10.Rows[0].Cells[48].Value.ToString().Trim());
			val.SetParameterValue("tbold9", (object)DataGridView10.Rows[0].Cells[49].Value.ToString().Trim());
			val.SetParameterValue("tbold10", (object)DataGridView10.Rows[0].Cells[50].Value.ToString().Trim());
			val.SetParameterValue("tbold11", (object)DataGridView10.Rows[0].Cells[51].Value.ToString().Trim());
			val.SetParameterValue("tbold12", (object)DataGridView10.Rows[0].Cells[52].Value.ToString().Trim());
			val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
			val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
		}
		if (rb11.Checked | rb10.Checked | rb6.Checked | rb5.Checked | rb3.Checked | rb13.Checked)
		{
			val.SetParameterValue("tbold1", (object)DataGridView10.Rows[0].Cells[40].Value.ToString().Trim());
			val.SetParameterValue("tbold2", (object)DataGridView10.Rows[0].Cells[41].Value.ToString().Trim());
			val.SetParameterValue("tbold3", (object)DataGridView10.Rows[0].Cells[42].Value.ToString().Trim());
			val.SetParameterValue("tbold4", (object)DataGridView10.Rows[0].Cells[43].Value.ToString().Trim());
			val.SetParameterValue("tbold5", (object)DataGridView10.Rows[0].Cells[44].Value.ToString().Trim());
			val.SetParameterValue("tbold6", (object)DataGridView10.Rows[0].Cells[45].Value.ToString().Trim());
		}
		val.SetParameterValue("PBldg", (object)cmbBldgBill.Text.Trim());
		if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
		{
			if (rb11.Checked)
			{
				val.SetParameterValue("PType", (object)"Bill");
			}
			else
			{
				val.SetParameterValue("PType", (object)"Bill No. ");
			}
		}
		if (rb11.Checked)
		{
			val.SetParameterValue("printbreceipt", (object)cmbshowblankreceipt.Text.Trim());
		}
		if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Dr.Note No.");
		}
		if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Cr.Note No.");
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			if (DataGridView9.RowCount > 0)
			{
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("/", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("\\", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("*", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace(":", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("?", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("<", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace(">", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("|", "__");
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView9.Rows[0].Cells[59].Value.ToString().Trim() + "MemberBill.pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				string subText = DataGridView9.Rows[0].Cells[62].Value.ToString().Trim() + " : " + DataGridView9.Rows[0].Cells[2].Value.ToString().Trim() + " : Society Bill : " + txtSubject.Text;
				cEmail cEmail2 = new cEmail();
				cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, subText);
				if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
				{
					dt1.Rows.Add(DataGridView9.Rows[0].Cells[59].Value.ToString().Trim(), mailidto, "Failed");
				}
				else
				{
					dt1.Rows.Add(DataGridView9.Rows[0].Cells[59].Value.ToString().Trim(), mailidto, "Sent");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGridMailReceipt()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.AccName1 = '" + Constant.MemberCodeRangeFrom.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.SocTranNo", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable2 = new DataTable("SocInfo");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView4.DataSource = dataTable2;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 27;
		checked
		{
			int num = DataGridView3.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[num2].Cells[0].Value = DataGridView4.Rows[0].Cells[2].Value.ToString();
				DataGridView5.Rows[num2].Cells[1].Value = DataGridView4.Rows[0].Cells[11].Value.ToString();
				DataGridView5.Rows[num2].Cells[2].Value = DataGridView4.Rows[0].Cells[18].Value.ToString();
				DataGridView5.Rows[num2].Cells[3].Value = DataGridView4.Rows[0].Cells[23].Value.ToString();
				DataGridView5.Rows[num2].Cells[4].Value = DataGridView4.Rows[0].Cells[24].Value.ToString();
				DataGridView5.Rows[num2].Cells[5].Value = DataGridView3.Rows[num2].Cells[7].Value.ToString();
				DataGridView5.Rows[num2].Cells[6].Value = DataGridView3.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView5.Rows[num2].Cells[7].Value = DataGridView3.Rows[num2].Cells[9].Value.ToString();
				DataGridView5.Rows[num2].Cells[8].Value = DataGridView3.Rows[num2].Cells[10].Value.ToString();
				DataGridView5.Rows[num2].Cells[9].Value = DataGridView3.Rows[num2].Cells[13].Value.ToString();
				DataGridView5.Rows[num2].Cells[10].Value = DataGridView3.Rows[num2].Cells[16].Value.ToString();
				DataGridView5.Rows[num2].Cells[11].Value = DataGridView3.Rows[num2].Cells[17].Value.ToString();
				DataGridView5.Rows[num2].Cells[12].Value = DataGridView3.Rows[num2].Cells[18].Value.ToString();
				DataGridView5.Rows[num2].Cells[13].Value = DataGridView3.Rows[num2].Cells[19].Value.ToString();
				DataGridView5.Rows[num2].Cells[14].Value = DataGridView3.Rows[num2].Cells[20].Value.ToString();
				DataGridView5.Rows[num2].Cells[15].Value = DataGridView3.Rows[num2].Cells[21].Value.ToString();
				DataGridView5.Rows[num2].Cells[16].Value = DataGridView3.Rows[num2].Cells[22].Value.ToString();
				DataGridView5.Rows[num2].Cells[17].Value = DataGridView3.Rows[num2].Cells[31].Value.ToString();
				DataGridView5.Rows[num2].Cells[18].Value = DataGridView3.Rows[num2].Cells[32].Value.ToString();
				DataGridView5.Rows[num2].Cells[19].Value = DataGridView3.Rows[num2].Cells[33].Value.ToString();
				DataGridView5.Rows[num2].Cells[20].Value = DataGridView3.Rows[num2].Cells[34].Value.ToString();
				DataGridView5.Rows[num2].Cells[21].Value = DataGridView3.Rows[num2].Cells[35].Value.ToString();
				DataGridView5.Rows[num2].Cells[22].Value = DataGridView3.Rows[num2].Cells[38].Value.ToString();
				DataGridView5.Rows[num2].Cells[23].Value = DataGridView3.Rows[num2].Cells[39].Value.ToString();
				DataGridView5.Rows[num2].Cells[24].Value = DataGridView3.Rows[num2].Cells[40].Value.ToString();
				DataGridView5.Rows[num2].Cells[25].Value = GeneralValidation.CRupees(DataGridView3.Rows[num2].Cells[13].Value.ToString());
				DataGridView5.Rows[num2].Cells[26].Value = DataGridView3.Rows[num2].Cells[26].Value.ToString();
				num2++;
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
			DataGridView5.Columns[21].Name = "C22";
			DataGridView5.Columns[22].Name = "C23";
			DataGridView5.Columns[23].Name = "C24";
			DataGridView5.Columns[24].Name = "C25";
			DataGridView5.Columns[25].Name = "C26";
			DataGridView5.Columns[26].Name = "C27";
			vRecCheck = DataGridView5.RowCount - 1;
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MailReceipt()
	{
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Expected O, but got Unknown
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		dataTable = new DataTable();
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value));
		}
		ReportDocument val = (ReportDocument)((!chkShowBifrucation.Checked) ? new CReportMemberReceipt() : ((!rb1.Checked) ? new CReportReceiptFullPage21headNew() : ((!chkDouble.Checked) ? ((object)new CReportReceiptHalfPageVertical()) : ((object)new CReportReceiptBifDouble()))));
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
		val.SetParameterValue("Newpage", (object)"No");
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("/", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("\\", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("*", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace(":", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("?", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("<", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace(">", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("|", "__");
			val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView5.Rows[0].Cells[8].Value.ToString().Trim() + "RECEIPT.pdf";
			ExportOptions exportOptions = val.ExportOptions;
			ExportOptions val3 = exportOptions;
			val3.ExportDestinationType = (ExportDestinationType)1;
			val3.ExportFormatType = (ExportFormatType)5;
			val3.DestinationOptions = val2;
			val3.FormatOptions = formatOptions;
			val3 = null;
			string subText = DataGridView5.Rows[0].Cells[20].Value.ToString().Trim() + " : " + DataGridView5.Rows[0].Cells[8].Value.ToString().Trim() + " : Society Receipt : " + txtSubject.Text;
			val.Export();
			cEmail cEmail2 = new cEmail();
			cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, subText);
			if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
			{
				dt1.Rows.Add(DataGridView5.Rows[0].Cells[8].Value.ToString().Trim(), mailidto, "Failed");
			}
			else
			{
				dt1.Rows.Add(DataGridView5.Rows[0].Cells[8].Value.ToString().Trim(), mailidto, "Sent");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGridOnlyMessage()
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			cEmailBlank cEmailBlank2 = new cEmailBlank();
			btext = txtbody.Text;
			cEmailBlank2.Main(btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo);
			if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
			{
				dt1.Rows.Add(DataGridView2.Rows[vRowNo].Cells[3].Value.ToString().Trim(), mailidto, "Failed");
			}
			else
			{
				dt1.Rows.Add(DataGridView2.Rows[vRowNo].Cells[3].Value.ToString().Trim(), mailidto, "Sent");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGridpdffilesend()
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string subText = txtSubject.Text;
			cEmail cEmail2 = new cEmail();
			cEmail2.Main(txtDataPath.Text, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, subText);
			if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
			{
				dt1.Rows.Add(DataGridView2.Rows[0].Cells[3].Value.ToString().Trim(), mailidto, "Failed");
			}
			else
			{
				dt1.Rows.Add(DataGridView2.Rows[0].Cells[3].Value.ToString().Trim(), mailidto, "Sent");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSelectAll_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DataGridView2.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DataGridView2.Rows[num2].Cells[0].Value = true;
					num2++;
					continue;
				}
				break;
			}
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
			txtbody.Focus();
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

	private void mtxtRecDateFrom_GotFocus(object sender, EventArgs e)
	{
		mtxtRecDateFrom.Select(0, 0);
	}

	private void mtxtRecDateFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtRecDateTo.Focus();
		}
	}

	private void mtxtRecDateFrom_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtRecDateFrom.Text.ToString()))
		{
			mtxtRecDateFrom.Focus();
		}
	}

	private void mtxtRecDateTo_GotFocus(object sender, EventArgs e)
	{
		mtxtRecDateTo.Select(0, 0);
	}

	private void mtxtRecDateTo_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtRecDateTo.Text.ToString()))
		{
			mtxtRecDateTo.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtRecDateTo.Text)))
		{
			mtxtRecDateTo.Focus();
		}
	}

	public DataSet GetFillGridBillNo()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemEmail, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemMobile, SocMember.MemEmail1, SocMember.MemEmail2 FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE (SocMember.MemCode>='" + lblMemCodeFrom.Text + "' AND SocMember.MemCode<='" + lblMemCodeTo.Text + "' ) ORDER BY SocMember.MemCode", oleDbConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocEmail", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocEmail");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		if (DataGridView6.RowCount > 0)
		{
			mailidfrom = Conversions.ToString(DataGridView6.Rows[0].Cells[1].Value);
			mailidpassword = Conversions.ToString(DataGridView6.Rows[0].Cells[2].Value);
		}
		if (Operators.CompareString(lblReportType.Text, "Receipt", false) == 0)
		{
			lblType.Text = "MRct";
		}
		else
		{
			lblType.Text = "MBil";
		}
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
		oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView11.DataSource = dataTable3;
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView2.Columns.Add(dataGridViewColumn);
		DataGridView2.ColumnCount = 13;
		DataGridView2.Columns[0].HeaderText = "Select";
		DataGridView2.Columns[1].HeaderText = "Mail Status";
		DataGridView2.Columns[2].HeaderText = "Id";
		DataGridView2.Columns[3].HeaderText = "Member Code";
		DataGridView2.Columns[4].HeaderText = "Member Name";
		DataGridView2.Columns[5].HeaderText = "Email Id";
		DataGridView2.Columns[6].HeaderText = "Bill No.";
		DataGridView2.Columns[7].HeaderText = "";
		DataGridView2.Columns[8].HeaderText = "Flat Type";
		DataGridView2.Columns[9].HeaderText = "Flat No.";
		DataGridView2.Columns[10].HeaderText = "Contact";
		DataGridView2.Columns[11].HeaderText = "Email Id1";
		DataGridView2.Columns[12].HeaderText = "Email Id2";
		rk = 0;
		checked
		{
			int num = DataGridView1.RowCount - 1;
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
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim(), "", false) != 0)
				{
					int num5 = 0;
					string text = "";
					int num6 = DataGridView11.RowCount - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), DataGridView11.Rows[num7].Cells[10].Value.ToString().Trim(), false) == 0)
						{
							num5 = 1;
							text = text + "  " + DataGridView11.Rows[num7].Cells[7].Value.ToString().Trim();
						}
						num7++;
					}
					if (num5 == 1)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[rk].Cells[2].Value = DataGridView1.Rows[num2].Cells[0].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[3].Value = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[4].Value = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[5].Value = DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[6].Value = text;
						DataGridView2.Rows[rk].Cells[7].Value = DataGridView1.Rows[num2].Cells[5].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[8].Value = DataGridView1.Rows[num2].Cells[6].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[9].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[10].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[11].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[12].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
						rk++;
					}
				}
				num2++;
			}
			int num9 = 1;
			int num10;
			do
			{
				DataGridView2.Columns[num9].ReadOnly = true;
				num9++;
				num10 = num9;
				num4 = 12;
			}
			while (num10 <= num4);
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnShowReport_Click(object sender, EventArgs e)
	{
		GetFillGridBillNo();
		if (Operators.CompareString(lblReportType.Text, "Member Outstanding", false) == 0)
		{
			GetFillOutstanding();
		}
		if (Operators.CompareString(lblReportType.Text, "Outstanding Letter", false) == 0)
		{
			GetFillOutstandingLetter();
		}
		grpMail.Visible = true;
		grpMail.Enabled = true;
		grpMain.Enabled = false;
		if (Operators.CompareString(lblReportType.Text, "Member Outstanding", false) == 0)
		{
			txtSubject.Visible = false;
			txtbody.Visible = false;
			txtBodyOs.Visible = true;
			grpOutstanding.Visible = false;
			grpOsLetter.Visible = false;
		}
		else if (Operators.CompareString(lblReportType.Text, "Outstanding Letter", false) == 0)
		{
			grpOsLetter.Visible = true;
			txtSubject.Visible = false;
			txtbody.Visible = false;
			txtBodyOs.Visible = false;
		}
		else
		{
			grpOsLetter.Visible = false;
			txtSubject.Visible = true;
			txtbody.Visible = true;
			txtBodyOs.Visible = false;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	public DataSet GetFillGridMailRecBif()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName1, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocTran.SocTranInt, SocTran.SocTranPrin, SocTran.SocTranAmount, SocTran.InstName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.Floor, SocMember.Sqft FROM (SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode) INNER JOIN RctBif ON (SocTran.SocTranType = RctBif.Tran_Type) AND (SocTran.SocTranNo = RctBif.Tran_No) WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.AccName1)>='" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocTran.AccName1)<='" + Constant.MemberCodeRangeFrom.Trim() + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocMember.MemCode", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView4.DataSource = dataTable;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName FROM SocAccount INNER JOIN SocInfo ON SocAccount.SocAccountMainId = SocInfo.Defaint", selectConnection);
		DataTable dataTable2 = new DataTable("SocInfo");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId,SocAccount.AccCode,SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
		DataTable dataTable3 = new DataTable("SocInfo");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView5.DataSource = dataTable3;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable4 = new DataTable("SocInfo");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView10.DataSource = dataTable4;
		DataGridView10.ReadOnly = true;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.AllowUserToAddRows = false;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 74;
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
				DataGridView7.Rows[num2].Cells[0].Value = DataGridView4.Rows[num2].Cells[1].Value.ToString();
				DataGridView7.Rows[num2].Cells[1].Value = DataGridView4.Rows[num2].Cells[2].Value.ToString().Substring(0, 10);
				DataGridView7.Rows[num2].Cells[2].Value = DataGridView4.Rows[num2].Cells[3].Value.ToString();
				DataGridView7.Rows[num2].Cells[3].Value = DataGridView4.Rows[num2].Cells[4].Value.ToString();
				DataGridView7.Rows[num2].Cells[4].Value = DataGridView4.Rows[num2].Cells[15].Value.ToString();
				DataGridView7.Rows[num2].Cells[5].Value = DataGridView4.Rows[num2].Cells[8].Value.ToString();
				DataGridView7.Rows[num2].Cells[6].Value = DataGridView4.Rows[num2].Cells[9].Value.ToString();
				DataGridView7.Rows[num2].Cells[7].Value = DataGridView4.Rows[num2].Cells[10].Value.ToString();
				DataGridView7.Rows[num2].Cells[8].Value = "";
				DataGridView7.Rows[num2].Cells[9].Value = DataGridView4.Rows[num2].Cells[11].Value.ToString() + " " + DataGridView4.Rows[num2].Cells[12].Value.ToString() + " " + DataGridView4.Rows[num2].Cells[13].Value.ToString() + " " + DataGridView4.Rows[num2].Cells[14].Value.ToString() + " " + DataGridView4.Rows[num2].Cells[15].Value.ToString();
				DataGridView7.Rows[num2].Cells[10].Value = DataGridView4.Rows[num2].Cells[16].Value.ToString() + " " + DataGridView4.Rows[num2].Cells[17].Value.ToString();
				DataGridView7.Rows[num2].Cells[33].Value = DataGridView4.Rows[num2].Cells[10].Value.ToString();
				DataGridView7.Rows[num2].Cells[35].Value = "0";
				DataGridView7.Rows[num2].Cells[36].Value = "0";
				DataGridView7.Rows[num2].Cells[37].Value = DataGridView4.Rows[num2].Cells[10].Value.ToString();
				DataGridView7.Rows[num2].Cells[59].Value = DataGridView4.Rows[num2].Cells[3].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[60].Value = DataGridView4.Rows[num2].Cells[41].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[61].Value = DataGridView4.Rows[num2].Cells[42].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[62].Value = DataGridView4.Rows[num2].Cells[43].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[63].Value = DataGridView4.Rows[num2].Cells[44].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[64].Value = DataGridView4.Rows[num2].Cells[45].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[65].Value = DataGridView4.Rows[num2].Cells[46].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[66].Value = DataGridView4.Rows[num2].Cells[4].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[67].Value = DataGridView4.Rows[num2].Cells[5].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[68].Value = DataGridView4.Rows[num2].Cells[6].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[69].Value = DataGridView4.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView7.Rows[num2].Cells[71].Value = "";
				DataGridView7.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[10].Value)).ToString());
				if (Operators.CompareString(cmbZero.Text, "No", false) != 0)
				{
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
						DataGridView7.Rows[num2].Cells[num6 + 11].Value = 0.0 - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[num6 + 18].Value)), 2);
						DataGridView7.Rows[num2].Cells[num6 + 38].Value = DataGridView5.Rows[num6].Cells[2].Value.ToString();
						num6++;
					}
					DataGridView7.Rows[num2].Cells[DataGridView5.RowCount + 11].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[8].Value)), 2);
					if (DataGridView5.RowCount == 21)
					{
						DataGridView7.Rows[num2].Cells[34].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
					}
					else
					{
						DataGridView7.Rows[num2].Cells[DataGridView5.RowCount + 38].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
					}
				}
				int num8 = 11;
				if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
				{
					int num9 = DataGridView5.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						num4 = num9;
						if (num11 > num4)
						{
							break;
						}
						if (Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[num10 + 18].Value)), 2) != 0.0)
						{
							DataGridView7.Rows[num2].Cells[num8].Value = 0.0 - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[num10 + 18].Value)), 2);
							DataGridView7.Rows[num2].Cells[num8 + 27].Value = DataGridView5.Rows[num10].Cells[2].Value.ToString();
							num8++;
						}
						DataGridView7.Rows[num2].Cells[num8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[8].Value)), 2);
						if (num8 == 32)
						{
							DataGridView7.Rows[num2].Cells[34].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
						}
						else
						{
							DataGridView7.Rows[num2].Cells[num8 + 27].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
						}
						num10++;
					}
				}
				num2++;
			}
			int num12 = 0;
			int num13;
			do
			{
				DataGridView7.Columns[num12].Name = "C" + (num12 + 1).ToString().Trim();
				num12++;
				num13 = num12;
				num4 = 37;
			}
			while (num13 <= num4);
			int num14 = 0;
			int num15;
			do
			{
				DataGridView7.Columns[num14 + 38].Name = "H" + (num14 + 1).ToString().Trim();
				num14++;
				num15 = num14;
				num4 = 20;
			}
			while (num15 <= num4);
			int num16 = 0;
			int num17;
			do
			{
				DataGridView7.Columns[num16 + 59].Name = "C" + (num16 + 60).ToString().Trim();
				num16++;
				num17 = num16;
				num4 = 14;
			}
			while (num17 <= num4);
			vRecCheck = DataGridView7.RowCount - 1;
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MailRecBif()
	{
		//IL_1e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_199d: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a4: Expected O, but got Unknown
		//IL_19a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ab: Expected O, but got Unknown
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
		dataTable2.Columns.Add("H1");
		dataTable2.Columns.Add("H2");
		dataTable2.Columns.Add("H3");
		dataTable2.Columns.Add("H4");
		dataTable2.Columns.Add("H5");
		dataTable2.Columns.Add("H6");
		dataTable2.Columns.Add("H7");
		dataTable2.Columns.Add("H8");
		dataTable2.Columns.Add("H9");
		dataTable2.Columns.Add("H10");
		dataTable2.Columns.Add("H11");
		dataTable2.Columns.Add("H12");
		dataTable2.Columns.Add("H13");
		dataTable2.Columns.Add("H14");
		dataTable2.Columns.Add("H15");
		dataTable2.Columns.Add("H16");
		dataTable2.Columns.Add("H17");
		dataTable2.Columns.Add("H18");
		dataTable2.Columns.Add("H19");
		dataTable2.Columns.Add("H20");
		dataTable2.Columns.Add("H21");
		dataTable2.Columns.Add("C60");
		dataTable2.Columns.Add("C61");
		dataTable2.Columns.Add("C62");
		dataTable2.Columns.Add("C63");
		dataTable2.Columns.Add("C64");
		dataTable2.Columns.Add("C65");
		dataTable2.Columns.Add("C66");
		dataTable2.Columns.Add("C67");
		dataTable2.Columns.Add("C68");
		dataTable2.Columns.Add("C69");
		dataTable2.Columns.Add("C70");
		dataTable2.Columns.Add("C71");
		dataTable2.Columns.Add("C72");
		dataTable2.Columns.Add("C73");
		dataTable2.Columns.Add("C74");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView7.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C74"].Value));
		}
		ReportDocument val = (ReportDocument)((!rb1.Checked) ? new CReportReceiptFullPage21headNew() : ((!chkDouble.Checked) ? ((object)new CReportReceiptHalfPageVertical()) : ((object)new CReportReceiptBifDouble())));
		lblDateFrom.Text = mtxtDateFrom.Text;
		lblDateTo.Text = mtxtDateTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
		val.SetParameterValue("t1", (object)DataGridView10.Rows[0].Cells[2].Value.ToString().Trim());
		val.SetParameterValue("t2", (object)DataGridView10.Rows[0].Cells[18].Value.ToString().Trim());
		if (Operators.CompareString(DataGridView10.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
		{
			val.SetParameterValue("t3", (object)("email Id: " + DataGridView10.Rows[0].Cells[23].Value.ToString().Trim()));
		}
		else
		{
			val.SetParameterValue("t3", (object)"");
		}
		if (Operators.CompareString(DataGridView10.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
		{
			val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView10.Rows[0].Cells[24].Value.ToString().Trim()));
		}
		else
		{
			val.SetParameterValue("t4", (object)"");
		}
		val.SetParameterValue("t5", (object)DataGridView10.Rows[0].Cells[11].Value.ToString().Trim());
		val.SetParameterValue("t8", (object)DataGridView10.Rows[0].Cells[26].Value.ToString().Trim());
		val.SetParameterValue("t9", (object)DataGridView10.Rows[0].Cells[27].Value.ToString().Trim());
		val.SetParameterValue("t10", (object)"R E C E I P T");
		val.SetParameterValue("t11", (object)"No");
		val.SetParameterValue("t12", (object)"No");
		val.SetParameterValue("t6", (object)DataGridView10.Rows[0].Cells[80].Value.ToString().Trim());
		val.SetParameterValue("t7", (object)DataGridView10.Rows[0].Cells[81].Value.ToString().Trim());
		val.SetParameterValue("t13", (object)DataGridView10.Rows[0].Cells[82].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView10.Rows[0].Cells[83].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView10.Rows[0].Cells[84].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView10.Rows[0].Cells[85].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView10.Rows[0].Cells[105].Value.ToString().Trim());
		if (chkPanNoRec.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[19].Value)))
			{
				val.SetParameterValue("t19", (object)"");
			}
			else
			{
				val.SetParameterValue("t19", (object)DataGridView10.Rows[0].Cells[19].Value.ToString().Trim());
			}
		}
		else
		{
			val.SetParameterValue("t19", (object)"");
		}
		if (chkServiceTaxRec.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[21].Value)))
			{
				val.SetParameterValue("t20", (object)"");
			}
			else
			{
				val.SetParameterValue("t20", (object)DataGridView10.Rows[0].Cells[21].Value.ToString().Trim());
			}
		}
		else
		{
			val.SetParameterValue("t20", (object)"");
		}
		if (rb2.Checked)
		{
			val.SetParameterValue("t21", (object)DataGridView10.Rows[0].Cells[86].Value.ToString().Trim());
			val.SetParameterValue("t22", (object)DataGridView10.Rows[0].Cells[87].Value.ToString().Trim());
			val.SetParameterValue("t23", (object)DataGridView10.Rows[0].Cells[88].Value.ToString().Trim());
			val.SetParameterValue("t24", (object)DataGridView10.Rows[0].Cells[89].Value.ToString().Trim());
			val.SetParameterValue("t25", (object)DataGridView10.Rows[0].Cells[90].Value.ToString().Trim());
			val.SetParameterValue("t26", (object)DataGridView10.Rows[0].Cells[91].Value.ToString().Trim());
			val.SetParameterValue("t27", (object)DataGridView10.Rows[0].Cells[106].Value.ToString().Trim());
			val.SetParameterValue("t28", (object)DataGridView10.Rows[0].Cells[104].Value.ToString().Trim());
			val.SetParameterValue("tbold7", (object)DataGridView10.Rows[0].Cells[98].Value.ToString().Trim());
			val.SetParameterValue("tbold8", (object)DataGridView10.Rows[0].Cells[99].Value.ToString().Trim());
			val.SetParameterValue("tbold9", (object)DataGridView10.Rows[0].Cells[100].Value.ToString().Trim());
			val.SetParameterValue("tbold10", (object)DataGridView10.Rows[0].Cells[101].Value.ToString().Trim());
			val.SetParameterValue("tbold11", (object)DataGridView10.Rows[0].Cells[102].Value.ToString().Trim());
			val.SetParameterValue("tbold12", (object)DataGridView10.Rows[0].Cells[103].Value.ToString().Trim());
		}
		if (rb1.Checked | rb2.Checked)
		{
			val.SetParameterValue("tbold1", (object)DataGridView10.Rows[0].Cells[92].Value.ToString().Trim());
			val.SetParameterValue("tbold2", (object)DataGridView10.Rows[0].Cells[93].Value.ToString().Trim());
			val.SetParameterValue("tbold3", (object)DataGridView10.Rows[0].Cells[94].Value.ToString().Trim());
			val.SetParameterValue("tbold4", (object)DataGridView10.Rows[0].Cells[95].Value.ToString().Trim());
			val.SetParameterValue("tbold5", (object)DataGridView10.Rows[0].Cells[96].Value.ToString().Trim());
			val.SetParameterValue("tbold6", (object)DataGridView10.Rows[0].Cells[97].Value.ToString().Trim());
		}
		val.SetParameterValue("PType", (object)"Receipt No. ");
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			if (DataGridView7.RowCount > 0)
			{
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace("/", "__");
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace("\\", "__");
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace("*", "__");
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace(":", "__");
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace("?", "__");
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace("<", "__");
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace(">", "__");
				DataGridView7.Rows[0].Cells[59].Value = DataGridView7.Rows[0].Cells[59].Value.ToString().Replace("|", "__");
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView7.Rows[0].Cells[59].Value.ToString().Trim() + "RECEIPT.pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				string subText = "Flat No. : " + DataGridView7.Rows[0].Cells[2].Value.ToString().Trim() + " : Society Receipt : " + txtSubject.Text;
				cEmail cEmail2 = new cEmail();
				cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, subText);
				if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
				{
					dt1.Rows.Add(DataGridView7.Rows[0].Cells[59].Value.ToString().Trim(), mailidto, "Failed");
				}
				else
				{
					dt1.Rows.Add(DataGridView7.Rows[0].Cells[59].Value.ToString().Trim(), mailidto, "Sent");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillOutstanding()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtOsdate.Text);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemEmail, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemMobile, SocMember.MemEmail1, SocMember.MemEmail2, Op_Prin, Op_Int FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId ORDER BY SocMember.MemCode", oleDbConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocEmail", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocEmail");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		if (DataGridView6.RowCount > 0)
		{
			mailidfrom = Conversions.ToString(DataGridView6.Rows[0].Cells[1].Value);
			mailidpassword = Conversions.ToString(DataGridView6.Rows[0].Cells[2].Value);
		}
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
		oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView11.DataSource = dataTable3;
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView2.Columns.Add(dataGridViewColumn);
		DataGridView2.ColumnCount = 13;
		DataGridView2.Columns[0].HeaderText = "Select";
		DataGridView2.Columns[1].HeaderText = "Mail Status";
		DataGridView2.Columns[2].HeaderText = "Id";
		DataGridView2.Columns[3].HeaderText = "Member Code";
		DataGridView2.Columns[4].HeaderText = "Member Name";
		DataGridView2.Columns[5].HeaderText = "Email Id";
		DataGridView2.Columns[6].HeaderText = "Dues Amount";
		DataGridView2.Columns[7].HeaderText = "Subject";
		DataGridView2.Columns[8].HeaderText = "Flat Type";
		DataGridView2.Columns[9].HeaderText = "Flat No.";
		DataGridView2.Columns[10].HeaderText = "Contact";
		DataGridView2.Columns[11].HeaderText = "Email Id1";
		DataGridView2.Columns[12].HeaderText = "Email Id2";
		rk = 0;
		checked
		{
			int num = DataGridView1.RowCount - 1;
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
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim(), "", false) != 0)
				{
					double num5 = 0.0;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataGridViewCell dataGridViewCell = DataGridView1.Rows[num2].Cells[11];
					array[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
					array[1] = 2;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, false };
					object obj = NewLateBinding.LateGet((object)null, typeFromHandle, "Round", array2, (string[])null, (Type[])null, array3);
					if (array3[0])
					{
						dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					Type typeFromHandle2 = typeof(Math);
					object[] array4 = new object[2];
					DataGridViewCell dataGridViewCell2 = DataGridView1.Rows[num2].Cells[12];
					array4[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
					array4[1] = 2;
					object[] array5 = array4;
					bool[] array6 = new bool[2] { true, false };
					object obj2 = NewLateBinding.LateGet((object)null, typeFromHandle2, "Round", array5, (string[])null, (Type[])null, array6);
					if (array6[0])
					{
						dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array5[0]);
					}
					num5 = Conversions.ToDouble(Operators.AddObject(obj, obj2));
					int num6 = DataGridView11.RowCount - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[0].Value.ToString().Trim(), DataGridView11.Rows[num7].Cells[0].Value.ToString().Trim(), false) == 0)
						{
							num5 = Math.Round(num5, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView11.Rows[num7].Cells[4].Value)), 2);
						}
						num7++;
					}
					if ((num5 >= Conversion.Val(txtNoFrom.Text)) & (num5 <= Conversion.Val(txtNoTo.Text)))
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[rk].Cells[2].Value = DataGridView1.Rows[num2].Cells[0].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[3].Value = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[4].Value = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[5].Value = DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[6].Value = num5;
						DataGridView2.Rows[rk].Cells[7].Value = "Reminder : Dues Rs." + num5.ToString().Trim() + " as on " + mtxtOsdate.Text + " of " + DataGridView1.Rows[num2].Cells[6].Value.ToString().Trim() + " " + DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim() + " " + DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[8].Value = DataGridView1.Rows[num2].Cells[6].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[9].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[10].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[11].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[12].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
						rk++;
					}
				}
				num2++;
			}
			int num9 = 1;
			int num10;
			do
			{
				DataGridView2.Columns[num9].ReadOnly = true;
				num9++;
				num10 = num9;
				num4 = 12;
			}
			while (num10 <= num4);
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillOutstandingLetter()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtOsdate.Text);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemEmail, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemMobile, SocMember.MemEmail1, SocMember.MemEmail2, Op_Prin, Op_Int FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId ORDER BY SocMember.MemCode", oleDbConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocEmail", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocEmail");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		if (DataGridView6.RowCount > 0)
		{
			mailidfrom = Conversions.ToString(DataGridView6.Rows[0].Cells[1].Value);
			mailidpassword = Conversions.ToString(DataGridView6.Rows[0].Cells[2].Value);
		}
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
		oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView11.DataSource = dataTable3;
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView2.Columns.Add(dataGridViewColumn);
		DataGridView2.ColumnCount = 13;
		DataGridView2.Columns[0].HeaderText = "Select";
		DataGridView2.Columns[1].HeaderText = "Mail Status";
		DataGridView2.Columns[2].HeaderText = "Id";
		DataGridView2.Columns[3].HeaderText = "Member Code";
		DataGridView2.Columns[4].HeaderText = "Member Name";
		DataGridView2.Columns[5].HeaderText = "Email Id";
		DataGridView2.Columns[6].HeaderText = "Dues Amount";
		DataGridView2.Columns[7].HeaderText = "Subject";
		DataGridView2.Columns[8].HeaderText = "Flat Type";
		DataGridView2.Columns[9].HeaderText = "Flat No.";
		DataGridView2.Columns[10].HeaderText = "Contact";
		DataGridView2.Columns[11].HeaderText = "Email Id1";
		DataGridView2.Columns[12].HeaderText = "Email Id2";
		rk = 0;
		checked
		{
			int num = DataGridView1.RowCount - 1;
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
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim(), "", false) != 0)
				{
					double num5 = 0.0;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataGridViewCell dataGridViewCell = DataGridView1.Rows[num2].Cells[11];
					array[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
					array[1] = 2;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, false };
					object obj = NewLateBinding.LateGet((object)null, typeFromHandle, "Round", array2, (string[])null, (Type[])null, array3);
					if (array3[0])
					{
						dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					Type typeFromHandle2 = typeof(Math);
					object[] array4 = new object[2];
					DataGridViewCell dataGridViewCell2 = DataGridView1.Rows[num2].Cells[12];
					array4[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
					array4[1] = 2;
					object[] array5 = array4;
					bool[] array6 = new bool[2] { true, false };
					object obj2 = NewLateBinding.LateGet((object)null, typeFromHandle2, "Round", array5, (string[])null, (Type[])null, array6);
					if (array6[0])
					{
						dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array5[0]);
					}
					num5 = Conversions.ToDouble(Operators.AddObject(obj, obj2));
					int num6 = DataGridView11.RowCount - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[0].Value.ToString().Trim(), DataGridView11.Rows[num7].Cells[0].Value.ToString().Trim(), false) == 0)
						{
							num5 = Math.Round(num5, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView11.Rows[num7].Cells[4].Value)), 2);
						}
						num7++;
					}
					if ((num5 >= Conversion.Val(txtNoFrom.Text)) & (num5 <= Conversion.Val(txtNoTo.Text)))
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[rk].Cells[2].Value = DataGridView1.Rows[num2].Cells[0].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[3].Value = DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[4].Value = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[5].Value = DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[6].Value = num5;
						DataGridView2.Rows[rk].Cells[7].Value = DataGridView1.Rows[num2].Cells[4].Value.ToString().Trim() + " " + DataGridView1.Rows[num2].Cells[5].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[8].Value = DataGridView1.Rows[num2].Cells[6].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[9].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[10].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[11].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
						DataGridView2.Rows[rk].Cells[12].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
						rk++;
					}
				}
				num2++;
			}
			int num9 = 1;
			int num10;
			do
			{
				DataGridView2.Columns[num9].ReadOnly = true;
				num9++;
				num10 = num9;
				num4 = 12;
			}
			while (num10 <= num4);
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MailMemberOs()
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			cEmailOs cEmailOs2 = new cEmailOs();
			btext = DataGridView2.Rows[vRowNo].Cells[7].Value.ToString().Trim();
			cEmailOs2.Main(btext, mailidpassword, mailidfrom, mailidto);
			if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
			{
				dt1.Rows.Add(DataGridView2.Rows[vRowNo].Cells[3].Value.ToString().Trim(), mailidto, "Failed");
			}
			else
			{
				dt1.Rows.Add(DataGridView2.Rows[vRowNo].Cells[3].Value.ToString().Trim(), mailidto, "Sent");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnpdffileselect_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.Filter = "Adobe PDF Files (*.pdf)|*.pdf";
		OpenFileDialog1.ShowDialog();
		string fileName = OpenFileDialog1.FileName;
		if (Operators.CompareString(fileName, "OpenFileDialog1", false) != 0)
		{
			txtDataPath.Text = fileName;
		}
		else
		{
			txtDataPath.Text = "";
		}
	}

	public DataSet MailMemberOsLetter()
	{
		//IL_12e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e55: Expected O, but got Unknown
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Expected O, but got Unknown
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView8.DataSource = dataTable;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 22;
		DataGridView5.Rows.Add();
		checked
		{
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[vRowNo].Cells[3].Value);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[vRowNo].Cells[8].Value);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[vRowNo].Cells[9].Value);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[vRowNo].Cells[10].Value);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[vRowNo].Cells[4].Value);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[vRowNo].Cells[6].Value);
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = Math.Round(Conversion.Val("0"));
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = "Y";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = txtLine1.Text.Trim();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = txtLine2.Text.Trim();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = txtLine3.Text.Trim();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[14].Value = txtLine4.Text.Trim();
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[15].Value = txtLine5.Text.Trim();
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
			DataGridView5.Columns[21].Name = "C22";
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = dataTable2;
			dataTable3.Columns.Add("C1");
			dataTable3.Columns.Add("C2");
			dataTable3.Columns.Add("C3");
			dataTable3.Columns.Add("C4");
			dataTable3.Columns.Add("C5");
			dataTable3.Columns.Add("C6");
			dataTable3.Columns.Add("C7");
			dataTable3.Columns.Add("C8");
			dataTable3.Columns.Add("C9");
			dataTable3.Columns.Add("C10");
			dataTable3.Columns.Add("C11");
			dataTable3.Columns.Add("C12");
			dataTable3.Columns.Add("C13");
			dataTable3.Columns.Add("C14");
			dataTable3.Columns.Add("C15");
			dataTable3.Columns.Add("C16");
			dataTable3.Columns.Add("C17");
			dataTable3.Columns.Add("C18");
			dataTable3.Columns.Add("C19");
			dataTable3.Columns.Add("C20");
			dataTable3.Columns.Add("C21");
			dataTable3.Columns.Add("C22");
			dataTable3 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
			{
				dataTable2.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value));
			}
			string text = "Member Account from ";
			ReportDocument val = (ReportDocument)(object)new CReportMemberOsLetterNewEmail();
			val.SetDataSource(dataTable2);
			val.SetParameterValue("t1", RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[2].Value));
			val.SetParameterValue("t2", RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[18].Value));
			if (Operators.CompareString(DataGridView8.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
			{
				val.SetParameterValue("t3", (object)("email Id: " + DataGridView8.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t3", (object)"");
			}
			if (Operators.CompareString(DataGridView8.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
			{
				val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView8.Rows[0].Cells[24].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t4", (object)"");
			}
			val.SetParameterValue("t5", (object)DataGridView8.Rows[0].Cells[11].Value.ToString().Trim());
			val.SetParameterValue("ListType", (object)"No");
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("PeriodDateTo", (object)mtxtOsdate.Text);
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			try
			{
				DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
				PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("/", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("\\", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("*", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace(":", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("?", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("<", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace(">", "_");
				DataGridView5.Rows[0].Cells[0].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Replace("|", "_");
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView5.Rows[0].Cells[0].Value.ToString().Trim() + "MemberosLetter.pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				cEmail cEmail2 = new cEmail();
				cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, txtSubject.Text);
				if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Failed");
				}
				else
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[0].Value.ToString().Trim(), mailidto, "Sent");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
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
}
