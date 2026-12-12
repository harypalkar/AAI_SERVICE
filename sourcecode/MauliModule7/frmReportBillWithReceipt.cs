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
public class frmReportBillWithReceipt : Form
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

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbArrears")]
	private ComboBox _cmbArrears;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtBillHeading")]
	private TextBox _txtBillHeading;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbArrearsBifurcation")]
	private ComboBox _cmbArrearsBifurcation;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbBldg")]
	private ComboBox _cmbBldg;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("rb11")]
	private RadioButton _rb11;

	[AccessedThroughProperty("lblNewPage")]
	private Label _lblNewPage;

	[AccessedThroughProperty("cmbNewPage")]
	private ComboBox _cmbNewPage;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("mtxtRecDateFrom")]
	private MaskedTextBox _mtxtRecDateFrom;

	[AccessedThroughProperty("mtxtRecDateTo")]
	private MaskedTextBox _mtxtRecDateTo;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("chkServiceTax")]
	private CheckBox _chkServiceTax;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("chkPANNo")]
	private CheckBox _chkPANNo;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	[AccessedThroughProperty("rb6")]
	private RadioButton _rb6;

	[AccessedThroughProperty("rb7")]
	private RadioButton _rb7;

	[AccessedThroughProperty("rb8")]
	private RadioButton _rb8;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("rb23")]
	private RadioButton _rb23;

	[AccessedThroughProperty("rb22")]
	private RadioButton _rb22;

	[AccessedThroughProperty("rb21")]
	private RadioButton _rb21;

	[AccessedThroughProperty("btnPdfFile")]
	private Button _btnPdfFile;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("lblBlankReceipt")]
	private Label _lblBlankReceipt;

	[AccessedThroughProperty("cmbshowblankreceipt")]
	private ComboBox _cmbshowblankreceipt;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cmbSrNo")]
	private ComboBox _cmbSrNo;

	[AccessedThroughProperty("lblSrNo")]
	private Label _lblSrNo;

	[AccessedThroughProperty("rb9")]
	private RadioButton _rb9;

	[AccessedThroughProperty("rb12")]
	private RadioButton _rb12;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("rb13")]
	private RadioButton _rb13;

	[AccessedThroughProperty("lblPBillNo")]
	private Label _lblPBillNo;

	[AccessedThroughProperty("txtPBillNo")]
	private TextBox _txtPBillNo;

	[AccessedThroughProperty("txtPrintReceiptName")]
	private TextBox _txtPrintReceiptName;

	[AccessedThroughProperty("DataGridView12")]
	private DataGridView _DataGridView12;

	[AccessedThroughProperty("rb10")]
	private RadioButton _rb10;

	[AccessedThroughProperty("rb14")]
	private RadioButton _rb14;

	[AccessedThroughProperty("cmbQRcode")]
	private ComboBox _cmbQRcode;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("cmbSign")]
	private ComboBox _cmbSign;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtName2")]
	private TextBox _txtName2;

	[AccessedThroughProperty("chkName2")]
	private CheckBox _chkName2;

	[AccessedThroughProperty("txtHeadNo")]
	private TextBox _txtHeadNo;

	[AccessedThroughProperty("txtPercentage")]
	private TextBox _txtPercentage;

	[AccessedThroughProperty("mtxtdisdate")]
	private MaskedTextBox _mtxtdisdate;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("grpdiscount")]
	private GroupBox _grpdiscount;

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
			KeyEventHandler value2 = cmbArrears_KeyDown;
			if (_cmbArrears != null)
			{
				_cmbArrears.KeyDown -= value2;
			}
			_cmbArrears = value;
			if (_cmbArrears != null)
			{
				_cmbArrears.KeyDown += value2;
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
			KeyEventHandler value2 = txtBillHeading_KeyDown;
			if (_txtBillHeading != null)
			{
				_txtBillHeading.KeyDown -= value2;
			}
			_txtBillHeading = value;
			if (_txtBillHeading != null)
			{
				_txtBillHeading.KeyDown += value2;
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
			KeyEventHandler value2 = cmbArrearsBifurcation_KeyDown;
			if (_cmbArrearsBifurcation != null)
			{
				_cmbArrearsBifurcation.KeyDown -= value2;
			}
			_cmbArrearsBifurcation = value;
			if (_cmbArrearsBifurcation != null)
			{
				_cmbArrearsBifurcation.KeyDown += value2;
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
			KeyEventHandler value2 = cmbBldg_KeyDown;
			if (_cmbBldg != null)
			{
				_cmbBldg.KeyDown -= value2;
			}
			_cmbBldg = value;
			if (_cmbBldg != null)
			{
				_cmbBldg.KeyDown += value2;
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
			KeyEventHandler value2 = cmbZero_KeyDown;
			if (_cmbZero != null)
			{
				_cmbZero.KeyDown -= value2;
			}
			_cmbZero = value;
			if (_cmbZero != null)
			{
				_cmbZero.KeyDown += value2;
			}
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
			KeyEventHandler value2 = cmbNewPage_KeyDown;
			if (_cmbNewPage != null)
			{
				_cmbNewPage.KeyDown -= value2;
			}
			_cmbNewPage = value;
			if (_cmbNewPage != null)
			{
				_cmbNewPage.KeyDown += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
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
			KeyEventHandler value3 = txtMemCodeFrom_KeyDown;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated -= value2;
				_txtMemCodeFrom.KeyDown -= value3;
			}
			_txtMemCodeFrom = value;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated += value2;
				_txtMemCodeFrom.KeyDown += value3;
			}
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

	internal virtual GroupBox grpDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDateRange = value;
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
			KeyEventHandler value3 = mtxtRecDateTo_KeyDown;
			EventHandler value4 = mtxtRecDateTo_GotFocus;
			if (_mtxtRecDateTo != null)
			{
				_mtxtRecDateTo.Validated -= value2;
				_mtxtRecDateTo.KeyDown -= value3;
				_mtxtRecDateTo.GotFocus -= value4;
			}
			_mtxtRecDateTo = value;
			if (_mtxtRecDateTo != null)
			{
				_mtxtRecDateTo.Validated += value2;
				_mtxtRecDateTo.KeyDown += value3;
				_mtxtRecDateTo.GotFocus += value4;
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

	internal virtual RadioButton rb23
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb23 = value;
		}
	}

	internal virtual RadioButton rb22
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb22 = value;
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

	internal virtual Button btnPdfFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPdfFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPdfFile_Click;
			if (_btnPdfFile != null)
			{
				_btnPdfFile.Click -= value2;
			}
			_btnPdfFile = value;
			if (_btnPdfFile != null)
			{
				_btnPdfFile.Click += value2;
			}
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

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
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

	internal virtual TextBox txtPrintReceiptName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrintReceiptName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrintReceiptName = value;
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

	internal virtual TextBox txtHeadNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHeadNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHeadNo = value;
		}
	}

	internal virtual TextBox txtPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPercentage = value;
		}
	}

	internal virtual MaskedTextBox mtxtdisdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtdisdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtdisdate = value;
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

	internal virtual GroupBox grpdiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpdiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpdiscount = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportBillWithReceipt()
	{
		base.KeyDown += frmReportBillWithReceipt_KeyDown;
		base.Load += frmReportBillWithReceipt_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportBillWithReceipt));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.lblType = new System.Windows.Forms.Label();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView12 = new System.Windows.Forms.DataGridView();
		this.txtPrintReceiptName = new System.Windows.Forms.TextBox();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rb14 = new System.Windows.Forms.RadioButton();
		this.rb10 = new System.Windows.Forms.RadioButton();
		this.rb13 = new System.Windows.Forms.RadioButton();
		this.rb12 = new System.Windows.Forms.RadioButton();
		this.rb9 = new System.Windows.Forms.RadioButton();
		this.rb8 = new System.Windows.Forms.RadioButton();
		this.rb7 = new System.Windows.Forms.RadioButton();
		this.rb6 = new System.Windows.Forms.RadioButton();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.rb11 = new System.Windows.Forms.RadioButton();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbArrears = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtBillHeading = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbArrearsBifurcation = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbBldg = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.lblNewPage = new System.Windows.Forms.Label();
		this.cmbNewPage = new System.Windows.Forms.ComboBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.mtxtRecDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtRecDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label27 = new System.Windows.Forms.Label();
		this.chkServiceTax = new System.Windows.Forms.CheckBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.chkPANNo = new System.Windows.Forms.CheckBox();
		this.rb23 = new System.Windows.Forms.RadioButton();
		this.rb22 = new System.Windows.Forms.RadioButton();
		this.rb21 = new System.Windows.Forms.RadioButton();
		this.btnPdfFile = new System.Windows.Forms.Button();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.lblBlankReceipt = new System.Windows.Forms.Label();
		this.cmbshowblankreceipt = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkName2 = new System.Windows.Forms.CheckBox();
		this.txtName2 = new System.Windows.Forms.TextBox();
		this.cmbSign = new System.Windows.Forms.ComboBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.cmbQRcode = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.lblPBillNo = new System.Windows.Forms.Label();
		this.txtPBillNo = new System.Windows.Forms.TextBox();
		this.cmbSrNo = new System.Windows.Forms.ComboBox();
		this.lblSrNo = new System.Windows.Forms.Label();
		this.txtHeadNo = new System.Windows.Forms.TextBox();
		this.txtPercentage = new System.Windows.Forms.TextBox();
		this.mtxtdisdate = new System.Windows.Forms.MaskedTextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.grpdiscount = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpdiscount.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(10, 120);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 15);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView1.TabStop = false;
		this.DataGridView2.AllowUserToAddRows = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(3, 89);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 11);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		this.DataGridView2.TabStop = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(10, 61);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(12, 17);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 3;
		this.DataGridView3.TabStop = false;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(10, 101);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 17);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 4;
		this.DataGridView4.TabStop = false;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(12, 52);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 5;
		this.DataGridView5.TabStop = false;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(50, 379);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(100, 39);
		button2.Size = size;
		this.btnPrint.TabIndex = 20;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(1, 131);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(27, 13);
		label2.Size = size;
		this.lblType.TabIndex = 19;
		this.lblType.Text = "MBil";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDateTo;
		location = new System.Drawing.Point(0, 164);
		label3.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label4 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblDateTo.TabIndex = 21;
		this.lblDateTo.Text = "Label5";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDateFrom;
		location = new System.Drawing.Point(0, 145);
		label5.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label6 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.lblDateFrom.TabIndex = 20;
		this.lblDateFrom.Text = "Label4";
		this.grpVisible.Controls.Add(this.DataGridView12);
		this.grpVisible.Controls.Add(this.txtPrintReceiptName);
		this.grpVisible.Controls.Add(this.ComboBox1);
		this.grpVisible.Controls.Add(this.DataGridView11);
		this.grpVisible.Controls.Add(this.DataGridView10);
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.GroupBox2);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(352, 39);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(504, 339);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 27;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView12;
		location = new System.Drawing.Point(14, 19);
		dataGridView11.Location = location;
		this.DataGridView12.Name = "DataGridView12";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView12;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView12.TabIndex = 108;
		this.DataGridView12.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtPrintReceiptName;
		location = new System.Drawing.Point(2, 189);
		textBox.Location = location;
		this.txtPrintReceiptName.Name = "txtPrintReceiptName";
		System.Windows.Forms.TextBox textBox2 = this.txtPrintReceiptName;
		size = new System.Drawing.Size(37, 20);
		textBox2.Size = size;
		this.txtPrintReceiptName.TabIndex = 107;
		this.txtPrintReceiptName.Text = "N";
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[3] { "None", "Prefix", "Suffix" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(9, 29);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(19, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 106;
		this.ComboBox1.Text = "None";
		this.DataGridView11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView11;
		location = new System.Drawing.Point(21, 15);
		dataGridView13.Location = location;
		this.DataGridView11.Name = "DataGridView11";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView11;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView11.TabIndex = 52;
		this.DataGridView11.TabStop = false;
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView10;
		location = new System.Drawing.Point(30, 97);
		dataGridView15.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView10;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView10.TabIndex = 51;
		this.DataGridView10.TabStop = false;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(22, 89);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(10, 10);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 50;
		this.DataGridView9.TabStop = false;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView8;
		location = new System.Drawing.Point(14, 81);
		dataGridView19.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView20.Size = size;
		this.DataGridView8.TabIndex = 49;
		this.DataGridView8.TabStop = false;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView21 = this.DataGridView7;
		location = new System.Drawing.Point(10, 83);
		dataGridView21.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView22 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView22.Size = size;
		this.DataGridView7.TabIndex = 48;
		this.DataGridView7.TabStop = false;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView23 = this.DataGridView6;
		location = new System.Drawing.Point(12, 36);
		dataGridView23.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView24 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView24.Size = size;
		this.DataGridView6.TabIndex = 22;
		this.DataGridView6.TabStop = false;
		this.GroupBox2.Controls.Add(this.rb14);
		this.GroupBox2.Controls.Add(this.rb10);
		this.GroupBox2.Controls.Add(this.rb13);
		this.GroupBox2.Controls.Add(this.rb12);
		this.GroupBox2.Controls.Add(this.rb9);
		this.GroupBox2.Controls.Add(this.rb8);
		this.GroupBox2.Controls.Add(this.rb7);
		this.GroupBox2.Controls.Add(this.rb6);
		this.GroupBox2.Controls.Add(this.rb5);
		this.GroupBox2.Controls.Add(this.rb11);
		this.GroupBox2.Controls.Add(this.rb4);
		this.GroupBox2.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(98, 24);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(288, 278);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 11;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Type";
		this.rb14.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb14;
		location = new System.Drawing.Point(10, 252);
		radioButton.Location = location;
		this.rb14.Name = "rb14";
		System.Windows.Forms.RadioButton radioButton2 = this.rb14;
		size = new System.Drawing.Size(249, 17);
		radioButton2.Size = size;
		this.rb14.TabIndex = 56;
		this.rb14.TabStop = true;
		this.rb14.Text = "Deepak Kadam CANCEL TRF TO FORMAT 10";
		this.rb14.UseVisualStyleBackColor = true;
		this.rb10.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb10;
		location = new System.Drawing.Point(10, 229);
		radioButton3.Location = location;
		this.rb10.Name = "rb10";
		System.Windows.Forms.RadioButton radioButton4 = this.rb10;
		size = new System.Drawing.Size(155, 17);
		radioButton4.Size = size;
		this.rb10.TabIndex = 55;
		this.rb10.TabStop = true;
		this.rb10.Text = "Full Page 21 Heads (New1)";
		this.rb10.UseVisualStyleBackColor = true;
		this.rb13.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb13;
		location = new System.Drawing.Point(10, 166);
		radioButton5.Location = location;
		this.rb13.Name = "rb13";
		System.Windows.Forms.RadioButton radioButton6 = this.rb13;
		size = new System.Drawing.Size(257, 17);
		radioButton6.Size = size;
		this.rb13.TabIndex = 54;
		this.rb13.TabStop = true;
		this.rb13.Text = "Full Page 21 Heads Bill with receipt GST Address";
		this.rb13.UseVisualStyleBackColor = true;
		this.rb12.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb12;
		location = new System.Drawing.Point(10, 143);
		radioButton7.Location = location;
		this.rb12.Name = "rb12";
		System.Windows.Forms.RadioButton radioButton8 = this.rb12;
		size = new System.Drawing.Size(229, 17);
		radioButton8.Size = size;
		this.rb12.TabIndex = 53;
		this.rb12.TabStop = true;
		this.rb12.Text = "Full Page 21 Heads Bill with receipt Marathi";
		this.rb12.UseVisualStyleBackColor = true;
		this.rb9.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb9;
		location = new System.Drawing.Point(10, 57);
		radioButton9.Location = location;
		this.rb9.Name = "rb9";
		System.Windows.Forms.RadioButton radioButton10 = this.rb9;
		size = new System.Drawing.Size(121, 17);
		radioButton10.Size = size;
		this.rb9.TabIndex = 18;
		this.rb9.TabStop = true;
		this.rb9.Text = "Half Page 14 Heads";
		this.rb9.UseVisualStyleBackColor = true;
		this.rb8.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rb8;
		location = new System.Drawing.Point(10, 37);
		radioButton11.Location = location;
		this.rb8.Name = "rb8";
		System.Windows.Forms.RadioButton radioButton12 = this.rb8;
		size = new System.Drawing.Size(121, 17);
		radioButton12.Size = size;
		this.rb8.TabIndex = 17;
		this.rb8.TabStop = true;
		this.rb8.Text = "Half Page 14 Heads";
		this.rb8.UseVisualStyleBackColor = true;
		this.rb7.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rb7;
		location = new System.Drawing.Point(10, 189);
		radioButton13.Location = location;
		this.rb7.Name = "rb7";
		System.Windows.Forms.RadioButton radioButton14 = this.rb7;
		size = new System.Drawing.Size(121, 17);
		radioButton14.Size = size;
		this.rb7.TabIndex = 16;
		this.rb7.TabStop = true;
		this.rb7.Text = "Half Page 14 Heads";
		this.rb7.UseVisualStyleBackColor = true;
		this.rb6.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rb6;
		location = new System.Drawing.Point(10, 212);
		radioButton15.Location = location;
		this.rb6.Name = "rb6";
		System.Windows.Forms.RadioButton radioButton16 = this.rb6;
		size = new System.Drawing.Size(149, 17);
		radioButton16.Size = size;
		this.rb6.TabIndex = 15;
		this.rb6.TabStop = true;
		this.rb6.Text = "Full Page 21 Heads (New)";
		this.rb6.UseVisualStyleBackColor = true;
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.rb5;
		location = new System.Drawing.Point(10, 82);
		radioButton17.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton18 = this.rb5;
		size = new System.Drawing.Size(149, 17);
		radioButton18.Size = size;
		this.rb5.TabIndex = 14;
		this.rb5.TabStop = true;
		this.rb5.Text = "Full Page 14 Heads (New)";
		this.rb5.UseVisualStyleBackColor = true;
		this.rb11.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.rb11;
		location = new System.Drawing.Point(10, 121);
		radioButton19.Location = location;
		this.rb11.Name = "rb11";
		System.Windows.Forms.RadioButton radioButton20 = this.rb11;
		size = new System.Drawing.Size(118, 17);
		radioButton20.Size = size;
		this.rb11.TabIndex = 2;
		this.rb11.TabStop = true;
		this.rb11.Text = "Full Page 21 Heads";
		this.rb11.UseVisualStyleBackColor = true;
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.rb4;
		location = new System.Drawing.Point(10, 105);
		radioButton21.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton22 = this.rb4;
		size = new System.Drawing.Size(118, 17);
		radioButton22.Size = size;
		this.rb4.TabIndex = 13;
		this.rb4.TabStop = true;
		this.rb4.Text = "Full Page 14 Heads";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton23 = this.rb3;
		location = new System.Drawing.Point(10, 15);
		radioButton23.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton24 = this.rb3;
		size = new System.Drawing.Size(121, 17);
		radioButton24.Size = size;
		this.rb3.TabIndex = 12;
		this.rb3.TabStop = true;
		this.rb3.Text = "Half Page 14 Heads";
		this.rb3.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(6, 43);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(40, 13);
		label8.Size = size;
		this.Label5.TabIndex = 47;
		this.Label5.Text = "Arrears";
		this.cmbArrears.FormattingEnabled = true;
		this.cmbArrears.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbArrears;
		location = new System.Drawing.Point(63, 40);
		comboBox3.Location = location;
		this.cmbArrears.Name = "cmbArrears";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbArrears;
		size = new System.Drawing.Size(47, 21);
		comboBox4.Size = size;
		this.cmbArrears.TabIndex = 16;
		this.cmbArrears.Text = "Yes";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(6, 130);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(47, 13);
		label10.Size = size;
		this.Label3.TabIndex = 45;
		this.Label3.Text = "Heading";
		System.Windows.Forms.TextBox textBox3 = this.txtBillHeading;
		location = new System.Drawing.Point(63, 128);
		textBox3.Location = location;
		this.txtBillHeading.MaxLength = 60;
		this.txtBillHeading.Name = "txtBillHeading";
		System.Windows.Forms.TextBox textBox4 = this.txtBillHeading;
		size = new System.Drawing.Size(47, 20);
		textBox4.Size = size;
		this.txtBillHeading.TabIndex = 18;
		this.txtBillHeading.Text = "Bill";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(113, 43);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(93, 13);
		label12.Size = size;
		this.Label4.TabIndex = 43;
		this.Label4.Text = "Arrears Bifurcation";
		this.cmbArrearsBifurcation.FormattingEnabled = true;
		this.cmbArrearsBifurcation.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbArrearsBifurcation;
		location = new System.Drawing.Point(204, 41);
		comboBox5.Location = location;
		this.cmbArrearsBifurcation.Name = "cmbArrearsBifurcation";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbArrearsBifurcation;
		size = new System.Drawing.Size(47, 21);
		comboBox6.Size = size;
		this.cmbArrearsBifurcation.TabIndex = 17;
		this.cmbArrearsBifurcation.Text = "Yes";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(114, 21);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(58, 13);
		label14.Size = size;
		this.Label2.TabIndex = 41;
		this.Label2.Text = "Bldg/Wing";
		this.cmbBldg.FormattingEnabled = true;
		this.cmbBldg.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbBldg;
		location = new System.Drawing.Point(203, 18);
		comboBox7.Location = location;
		this.cmbBldg.Name = "cmbBldg";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbBldg;
		size = new System.Drawing.Size(47, 21);
		comboBox8.Size = size;
		this.cmbBldg.TabIndex = 15;
		this.cmbBldg.Text = "No";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(6, 21);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(58, 13);
		label16.Size = size;
		this.Label1.TabIndex = 39;
		this.Label1.Text = "Blank A/c.";
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbZero;
		location = new System.Drawing.Point(62, 18);
		comboBox9.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbZero;
		size = new System.Drawing.Size(47, 21);
		comboBox10.Size = size;
		this.cmbZero.TabIndex = 14;
		this.cmbZero.Text = "Yes";
		this.lblNewPage.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblNewPage;
		location = new System.Drawing.Point(6, 90);
		label17.Location = location;
		this.lblNewPage.Name = "lblNewPage";
		System.Windows.Forms.Label label18 = this.lblNewPage;
		size = new System.Drawing.Size(116, 13);
		label18.Size = size;
		this.lblNewPage.TabIndex = 49;
		this.lblNewPage.Text = "New Page for Each Bill";
		this.cmbNewPage.FormattingEnabled = true;
		this.cmbNewPage.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbNewPage;
		location = new System.Drawing.Point(183, 87);
		comboBox11.Location = location;
		this.cmbNewPage.Name = "cmbNewPage";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbNewPage;
		size = new System.Drawing.Size(67, 21);
		comboBox12.Size = size;
		this.cmbNewPage.TabIndex = 19;
		this.cmbNewPage.Text = "Yes";
		this.GroupBox6.Controls.Add(this.Label7);
		this.GroupBox6.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox6.Controls.Add(this.Label8);
		this.GroupBox6.Controls.Add(this.btnListTo);
		this.GroupBox6.Controls.Add(this.txtMemCodeTo);
		this.GroupBox6.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(34, 6);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(253, 51);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Member Range";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label7.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.Label7;
		location = new System.Drawing.Point(138, 23);
		label19.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label20 = this.Label7;
		size = new System.Drawing.Size(20, 13);
		label20.Size = size;
		this.Label7.TabIndex = 97;
		this.Label7.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(44, 19);
		textBox5.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(70, 20);
		textBox6.Size = size;
		this.txtMemCodeFrom.TabIndex = 1;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label8.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(10, 23);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(30, 13);
		label22.Size = size;
		this.Label8.TabIndex = 96;
		this.Label8.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListTo;
		location = new System.Drawing.Point(228, 20);
		button3.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button4 = this.btnListTo;
		size = new System.Drawing.Size(23, 21);
		button4.Size = size;
		this.btnListTo.TabIndex = 4;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtMemCodeTo;
		location = new System.Drawing.Point(159, 21);
		textBox7.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox8 = this.txtMemCodeTo;
		size = new System.Drawing.Size(70, 20);
		textBox8.Size = size;
		this.txtMemCodeTo.TabIndex = 3;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListFrom;
		location = new System.Drawing.Point(113, 18);
		button5.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button6 = this.btnListFrom;
		size = new System.Drawing.Size(23, 21);
		button6.Size = size;
		this.btnListFrom.TabIndex = 2;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.grpDateRange.Controls.Add(this.mtxtDateFrom);
		this.grpDateRange.Controls.Add(this.mtxtDateTo);
		this.grpDateRange.Controls.Add(this.Label13);
		this.grpDateRange.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox7 = this.grpDateRange;
		location = new System.Drawing.Point(31, 56);
		groupBox7.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox8 = this.grpDateRange;
		size = new System.Drawing.Size(253, 45);
		groupBox8.Size = size;
		this.grpDateRange.TabIndex = 5;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Bill Period Range";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(49, 14);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 6;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateTo;
		location = new System.Drawing.Point(165, 14);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 7;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label13;
		location = new System.Drawing.Point(139, 19);
		label23.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label24 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label24.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "To";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label14;
		location = new System.Drawing.Point(13, 19);
		label25.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label26 = this.Label14;
		size = new System.Drawing.Size(30, 13);
		label26.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "From";
		this.GroupBox1.Controls.Add(this.mtxtRecDateFrom);
		this.GroupBox1.Controls.Add(this.mtxtRecDateTo);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.Label10);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(31, 105);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(253, 45);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Receipt Period Range";
		this.mtxtRecDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtRecDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox5 = this.mtxtRecDateFrom;
		location = new System.Drawing.Point(49, 14);
		maskedTextBox5.Location = location;
		this.mtxtRecDateFrom.Mask = "00/00/0000";
		this.mtxtRecDateFrom.Name = "mtxtRecDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox6 = this.mtxtRecDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox6.Size = size;
		this.mtxtRecDateFrom.TabIndex = 9;
		this.mtxtRecDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtRecDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtRecDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox7 = this.mtxtRecDateTo;
		location = new System.Drawing.Point(165, 14);
		maskedTextBox7.Location = location;
		this.mtxtRecDateTo.Mask = "00/00/0000";
		this.mtxtRecDateTo.Name = "mtxtRecDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox8 = this.mtxtRecDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox8.Size = size;
		this.mtxtRecDateTo.TabIndex = 10;
		this.mtxtRecDateTo.ValidatingType = typeof(System.DateTime);
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label9;
		location = new System.Drawing.Point(139, 19);
		label27.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label28 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label28.Size = size;
		this.Label9.TabIndex = 43;
		this.Label9.Text = "To";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label10;
		location = new System.Drawing.Point(13, 19);
		label29.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label30 = this.Label10;
		size = new System.Drawing.Size(30, 13);
		label30.Size = size;
		this.Label10.TabIndex = 42;
		this.Label10.Text = "From";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(177, 382);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button8.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label27;
		location = new System.Drawing.Point(118, 110);
		label31.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label32 = this.Label27;
		size = new System.Drawing.Size(73, 13);
		label32.Size = size;
		this.Label27.TabIndex = 91;
		this.Label27.Text = "Print GST No.";
		this.chkServiceTax.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkServiceTax;
		location = new System.Drawing.Point(204, 111);
		checkBox.Location = location;
		this.chkServiceTax.Name = "chkServiceTax";
		System.Windows.Forms.CheckBox checkBox2 = this.chkServiceTax;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkServiceTax.TabIndex = 90;
		this.chkServiceTax.UseVisualStyleBackColor = true;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label11;
		location = new System.Drawing.Point(6, 110);
		label33.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label34 = this.Label11;
		size = new System.Drawing.Size(73, 13);
		label34.Size = size;
		this.Label11.TabIndex = 89;
		this.Label11.Text = "Print PAN No.";
		this.chkPANNo.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPANNo;
		location = new System.Drawing.Point(93, 110);
		checkBox3.Location = location;
		this.chkPANNo.Name = "chkPANNo";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPANNo;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkPANNo.TabIndex = 88;
		this.chkPANNo.UseVisualStyleBackColor = true;
		this.rb23.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton25 = this.rb23;
		location = new System.Drawing.Point(171, 358);
		radioButton25.Location = location;
		this.rb23.Name = "rb23";
		System.Windows.Forms.RadioButton radioButton26 = this.rb23;
		size = new System.Drawing.Size(109, 17);
		radioButton26.Size = size;
		this.rb23.TabIndex = 101;
		this.rb23.Text = "Non Blank Mail Id";
		this.rb23.UseVisualStyleBackColor = true;
		this.rb22.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton27 = this.rb22;
		location = new System.Drawing.Point(75, 358);
		radioButton27.Location = location;
		this.rb22.Name = "rb22";
		System.Windows.Forms.RadioButton radioButton28 = this.rb22;
		size = new System.Drawing.Size(86, 17);
		radioButton28.Size = size;
		this.rb22.TabIndex = 100;
		this.rb22.Text = "Blank Mail Id";
		this.rb22.UseVisualStyleBackColor = true;
		this.rb21.AutoSize = true;
		this.rb21.Checked = true;
		System.Windows.Forms.RadioButton radioButton29 = this.rb21;
		location = new System.Drawing.Point(29, 357);
		radioButton29.Location = location;
		this.rb21.Name = "rb21";
		System.Windows.Forms.RadioButton radioButton30 = this.rb21;
		size = new System.Drawing.Size(36, 17);
		radioButton30.Size = size;
		this.rb21.TabIndex = 99;
		this.rb21.TabStop = true;
		this.rb21.Text = "All";
		this.rb21.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPdfFile;
		location = new System.Drawing.Point(163, 379);
		button9.Location = location;
		this.btnPdfFile.Name = "btnPdfFile";
		System.Windows.Forms.Button button10 = this.btnPdfFile;
		size = new System.Drawing.Size(100, 39);
		button10.Size = size;
		this.btnPdfFile.TabIndex = 102;
		this.btnPdfFile.Text = "Create P&df file";
		this.btnPdfFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(-4, 419);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(331, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 103;
		this.lblBlankReceipt.AutoSize = true;
		System.Windows.Forms.Label label35 = this.lblBlankReceipt;
		location = new System.Drawing.Point(114, 65);
		label35.Location = location;
		this.lblBlankReceipt.Name = "lblBlankReceipt";
		System.Windows.Forms.Label label36 = this.lblBlankReceipt;
		size = new System.Drawing.Size(74, 13);
		label36.Size = size;
		this.lblBlankReceipt.TabIndex = 105;
		this.lblBlankReceipt.Text = "Blank Receipt";
		this.cmbshowblankreceipt.FormattingEnabled = true;
		this.cmbshowblankreceipt.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbshowblankreceipt;
		location = new System.Drawing.Point(203, 63);
		comboBox13.Location = location;
		this.cmbshowblankreceipt.Name = "cmbshowblankreceipt";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbshowblankreceipt;
		size = new System.Drawing.Size(47, 21);
		comboBox14.Size = size;
		this.cmbshowblankreceipt.TabIndex = 104;
		this.cmbshowblankreceipt.Text = "Yes";
		this.GroupBox3.Controls.Add(this.chkName2);
		this.GroupBox3.Controls.Add(this.txtName2);
		this.GroupBox3.Controls.Add(this.cmbSign);
		this.GroupBox3.Controls.Add(this.Label15);
		this.GroupBox3.Controls.Add(this.cmbQRcode);
		this.GroupBox3.Controls.Add(this.Label12);
		this.GroupBox3.Controls.Add(this.lblPBillNo);
		this.GroupBox3.Controls.Add(this.txtPBillNo);
		this.GroupBox3.Controls.Add(this.cmbSrNo);
		this.GroupBox3.Controls.Add(this.lblBlankReceipt);
		this.GroupBox3.Controls.Add(this.lblSrNo);
		this.GroupBox3.Controls.Add(this.cmbshowblankreceipt);
		this.GroupBox3.Controls.Add(this.cmbZero);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.Label27);
		this.GroupBox3.Controls.Add(this.chkServiceTax);
		this.GroupBox3.Controls.Add(this.cmbBldg);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.Label11);
		this.GroupBox3.Controls.Add(this.txtBillHeading);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.chkPANNo);
		this.GroupBox3.Controls.Add(this.cmbArrears);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.cmbArrearsBifurcation);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.cmbNewPage);
		this.GroupBox3.Controls.Add(this.lblNewPage);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(28, 150);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(256, 173);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 106;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Show On / Off";
		this.chkName2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkName2;
		location = new System.Drawing.Point(234, 90);
		checkBox5.Location = location;
		this.chkName2.Name = "chkName2";
		System.Windows.Forms.CheckBox checkBox6 = this.chkName2;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkName2.TabIndex = 118;
		this.chkName2.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox9 = this.txtName2;
		location = new System.Drawing.Point(98, 87);
		textBox9.Location = location;
		this.txtName2.MaxLength = 60;
		this.txtName2.Name = "txtName2";
		System.Windows.Forms.TextBox textBox10 = this.txtName2;
		size = new System.Drawing.Size(130, 20);
		textBox10.Size = size;
		this.txtName2.TabIndex = 117;
		this.cmbSign.FormattingEnabled = true;
		this.cmbSign.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbSign;
		location = new System.Drawing.Point(204, 149);
		comboBox15.Location = location;
		this.cmbSign.Name = "cmbSign";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbSign;
		size = new System.Drawing.Size(47, 21);
		comboBox16.Size = size;
		this.cmbSign.TabIndex = 116;
		this.cmbSign.Text = "No";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label15;
		location = new System.Drawing.Point(134, 153);
		label37.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label38 = this.Label15;
		size = new System.Drawing.Size(52, 13);
		label38.Size = size;
		this.Label15.TabIndex = 115;
		this.Label15.Text = "Print Sign";
		this.cmbQRcode.Enabled = false;
		this.cmbQRcode.FormattingEnabled = true;
		this.cmbQRcode.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox17 = this.cmbQRcode;
		location = new System.Drawing.Point(82, 149);
		comboBox17.Location = location;
		this.cmbQRcode.Name = "cmbQRcode";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbQRcode;
		size = new System.Drawing.Size(47, 21);
		comboBox18.Size = size;
		this.cmbQRcode.TabIndex = 110;
		this.cmbQRcode.Text = "No";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label12;
		location = new System.Drawing.Point(6, 153);
		label39.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label40 = this.Label12;
		size = new System.Drawing.Size(74, 13);
		label40.Size = size;
		this.Label12.TabIndex = 109;
		this.Label12.Text = "Print QR code";
		this.lblPBillNo.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblPBillNo;
		location = new System.Drawing.Point(111, 130);
		label41.Location = location;
		this.lblPBillNo.Name = "lblPBillNo";
		System.Windows.Forms.Label label42 = this.lblPBillNo;
		size = new System.Drawing.Size(69, 13);
		label42.Size = size;
		this.lblPBillNo.TabIndex = 107;
		this.lblPBillNo.Text = "Prefix Bill No.";
		System.Windows.Forms.TextBox textBox11 = this.txtPBillNo;
		location = new System.Drawing.Point(183, 127);
		textBox11.Location = location;
		this.txtPBillNo.MaxLength = 60;
		this.txtPBillNo.Name = "txtPBillNo";
		System.Windows.Forms.TextBox textBox12 = this.txtPBillNo;
		size = new System.Drawing.Size(67, 20);
		textBox12.Size = size;
		this.txtPBillNo.TabIndex = 106;
		this.cmbSrNo.FormattingEnabled = true;
		this.cmbSrNo.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox19 = this.cmbSrNo;
		location = new System.Drawing.Point(62, 62);
		comboBox19.Location = location;
		this.cmbSrNo.Name = "cmbSrNo";
		System.Windows.Forms.ComboBox comboBox20 = this.cmbSrNo;
		size = new System.Drawing.Size(47, 21);
		comboBox20.Size = size;
		this.cmbSrNo.TabIndex = 103;
		this.cmbSrNo.Text = "No";
		this.lblSrNo.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblSrNo;
		location = new System.Drawing.Point(6, 66);
		label43.Location = location;
		this.lblSrNo.Name = "lblSrNo";
		System.Windows.Forms.Label label44 = this.lblSrNo;
		size = new System.Drawing.Size(40, 13);
		label44.Size = size;
		this.lblSrNo.TabIndex = 104;
		this.lblSrNo.Text = "Sr. No.";
		System.Windows.Forms.TextBox textBox13 = this.txtHeadNo;
		location = new System.Drawing.Point(55, 11);
		textBox13.Location = location;
		this.txtHeadNo.MaxLength = 60;
		this.txtHeadNo.Name = "txtHeadNo";
		System.Windows.Forms.TextBox textBox14 = this.txtHeadNo;
		size = new System.Drawing.Size(22, 20);
		textBox14.Size = size;
		this.txtHeadNo.TabIndex = 119;
		System.Windows.Forms.TextBox textBox15 = this.txtPercentage;
		location = new System.Drawing.Point(144, 9);
		textBox15.Location = location;
		this.txtPercentage.MaxLength = 60;
		this.txtPercentage.Name = "txtPercentage";
		System.Windows.Forms.TextBox textBox16 = this.txtPercentage;
		size = new System.Drawing.Size(22, 20);
		textBox16.Size = size;
		this.txtPercentage.TabIndex = 120;
		this.mtxtdisdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtdisdate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox9 = this.mtxtdisdate;
		location = new System.Drawing.Point(241, 8);
		maskedTextBox9.Location = location;
		this.mtxtdisdate.Mask = "00/00/0000";
		this.mtxtdisdate.Name = "mtxtdisdate";
		System.Windows.Forms.MaskedTextBox maskedTextBox10 = this.mtxtdisdate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox10.Size = size;
		this.mtxtdisdate.TabIndex = 44;
		this.mtxtdisdate.ValidatingType = typeof(System.DateTime);
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label6;
		location = new System.Drawing.Point(4, 14);
		label45.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label46 = this.Label6;
		size = new System.Drawing.Size(50, 13);
		label46.Size = size;
		this.Label6.TabIndex = 119;
		this.Label6.Text = "Head No";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label16;
		location = new System.Drawing.Point(82, 14);
		label47.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label48 = this.Label16;
		size = new System.Drawing.Size(60, 13);
		label48.Size = size;
		this.Label16.TabIndex = 121;
		this.Label16.Text = "Discount %";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label17;
		location = new System.Drawing.Point(165, 14);
		label49.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label50 = this.Label17;
		size = new System.Drawing.Size(75, 13);
		label50.Size = size;
		this.Label17.TabIndex = 122;
		this.Label17.Text = "Discount Date";
		this.grpdiscount.Controls.Add(this.mtxtdisdate);
		this.grpdiscount.Controls.Add(this.Label17);
		this.grpdiscount.Controls.Add(this.txtHeadNo);
		this.grpdiscount.Controls.Add(this.Label16);
		this.grpdiscount.Controls.Add(this.txtPercentage);
		this.grpdiscount.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox13 = this.grpdiscount;
		location = new System.Drawing.Point(1, 322);
		groupBox13.Location = location;
		this.grpdiscount.Name = "grpdiscount";
		System.Windows.Forms.GroupBox groupBox14 = this.grpdiscount;
		size = new System.Drawing.Size(317, 35);
		groupBox14.Size = size;
		this.grpdiscount.TabIndex = 123;
		this.grpdiscount.TabStop = false;
		this.grpdiscount.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(323, 444);
		this.ClientSize = size;
		this.Controls.Add(this.grpdiscount);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.btnPdfFile);
		this.Controls.Add(this.rb23);
		this.Controls.Add(this.rb22);
		this.Controls.Add(this.rb21);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox6);
		this.Controls.Add(this.grpDateRange);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportBillWithReceipt";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Document Printing";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpdiscount.ResumeLayout(false);
		this.grpdiscount.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportBillWithReceipt_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportBillWithReceipt_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpdiscount.Visible = false;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		mtxtRecDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtRecDateTo.Text = Conversions.ToString(Constant.socFYEND);
		txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
		checked
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
			Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			Constant.dateRangeto = Constant.socFYEND.ToString();
			Constant.recdateRangeFrom = Constant.socFYSTART.ToString();
			Constant.recdateRangeto = Constant.socFYEND.ToString();
			Constant.NumberRangeFrom = 1;
			Constant.NumberRangeto = 999999999;
			Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			if (rb14.Checked)
			{
				lblNewPage.Text = "Print Coloumwise Receipt";
			}
			else
			{
				lblNewPage.Text = "New Page for Each Bill";
			}
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
			DataTable dataTable = new DataTable("SocInfo");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView6.DataSource = dataTable;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[19].Value)))
			{
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[19].Value.ToString().Trim(), "", false) != 0)
				{
					chkPANNo.Checked = true;
				}
				else
				{
					chkPANNo.Checked = false;
				}
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[21].Value)))
			{
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[21].Value.ToString().Trim(), "", false) != 0)
				{
					chkServiceTax.Checked = true;
				}
				else
				{
					chkServiceTax.Checked = false;
				}
			}
			cmbZero.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[67].Value);
			cmbBldg.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[70].Value);
			cmbArrearsBifurcation.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[69].Value);
			cmbSrNo.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[68].Value);
			cmbshowblankreceipt.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[72].Value);
			txtBillHeading.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[71].Value);
			cmbQRcode.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[74].Value);
			cmbSign.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[75].Value);
			cmbNewPage.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[76].Value);
			cmbQRcode.Enabled = false;
			if (!rb3.Checked && !rb4.Checked && !rb9.Checked && Operators.CompareString(DataGridView6.Rows[0].Cells[77].Value.ToString(), "No", false) == 0)
			{
				cmbQRcode.Enabled = true;
			}
			if (rb5.Checked | rb6.Checked | rb7.Checked | rb8.Checked | rb13.Checked | rb10.Checked | rb10.Checked | rb14.Checked)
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
			if (rb7.Checked | rb8.Checked | rb13.Checked)
			{
				lblSrNo.Visible = false;
				cmbSrNo.Visible = false;
				cmbSrNo.Text = "No";
				lblPBillNo.Visible = true;
				txtPBillNo.Visible = true;
			}
			else
			{
				lblSrNo.Visible = true;
				cmbSrNo.Visible = true;
				lblPBillNo.Visible = false;
				txtPBillNo.Visible = false;
			}
			txtName2.Visible = false;
			chkName2.Visible = false;
			if (rb9.Checked)
			{
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
				{
					txtName2.Visible = true;
					chkName2.Visible = true;
					cmbSrNo.Text = "No";
					cmbSrNo.Enabled = false;
					lblNewPage.Text = "Enter Name";
					txtName2.Text = "Jeevika Accounting";
					chkName2.Checked = false;
				}
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "12", false) == 0)
				{
					grpdiscount.Visible = true;
				}
			}
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (rb12.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName2, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
			Constant.societyname = DataGridView6.Rows[0].Cells[122].Value.ToString().Trim();
		}
		else
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
			Constant.societyname = Conversions.ToString(DataGridView6.Rows[0].Cells[1].Value);
		}
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		if (rb21.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		}
		if (rb22.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND (SocMember.MemEmail='' Or (SocMember.MemEmail) Is Null)) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		}
		if (rb23.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocMember.MemEmail<>'' ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		}
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView1.DataSource = dataTable2;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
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
		DataGridView12.DataSource = dataTable5;
		DataGridView12.ReadOnly = true;
		DataGridView12.RowHeadersVisible = false;
		DataGridView12.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridView2.ColumnCount = 101;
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
				DataGridView2.Rows.Add();
				DataGridView2.Rows[num2].Cells[0].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[59].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[60].Value = DataGridView1.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[61].Value = DataGridView1.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[62].Value = DataGridView1.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[63].Value = DataGridView1.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[64].Value = DataGridView1.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[65].Value = DataGridView1.Rows[num2].Cells[37].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[66].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[67].Value = DataGridView1.Rows[num2].Cells[39].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[68].Value = DataGridView1.Rows[num2].Cells[40].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[69].Value = DataGridView1.Rows[num2].Cells[41].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[71].Value = DataGridView1.Rows[num2].Cells[51].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[72].Value = "B";
				DataGridView2.Rows[num2].Cells[73].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[63].Value);
				DataGridView2.Rows[num2].Cells[98].Value = DataGridView1.Rows[num2].Cells[42].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[99].Value = DataGridView1.Rows[num2].Cells[43].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[100].Value = DataGridView1.Rows[num2].Cells[44].Value.ToString().Trim();
				if (rb7.Checked | rb13.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Operators.SubtractObject(Operators.NegateObject(DataGridView1.Rows[num2].Cells[11].Value), DataGridView1.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Operators.AddObject(DataGridView1.Rows[num2].Cells[11].Value, DataGridView1.Rows[num2].Cells[12].Value);
					}
				}
				else if (!rb8.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[32].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[32].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value);
					}
				}
				int num5 = 0;
				int num6;
				do
				{
					DataGridView2.Rows[num2].Cells[num5 + 75].Value = "0";
					num5++;
					num6 = num5;
					num4 = 20;
				}
				while (num6 <= num4);
				num2++;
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
			DataGridView2.Columns[15].Name = "C16";
			DataGridView2.Columns[16].Name = "C17";
			DataGridView2.Columns[17].Name = "C18";
			DataGridView2.Columns[18].Name = "C19";
			DataGridView2.Columns[19].Name = "C20";
			DataGridView2.Columns[20].Name = "C21";
			DataGridView2.Columns[21].Name = "C22";
			DataGridView2.Columns[22].Name = "C23";
			DataGridView2.Columns[23].Name = "C24";
			DataGridView2.Columns[24].Name = "C25";
			DataGridView2.Columns[25].Name = "C26";
			DataGridView2.Columns[26].Name = "C27";
			DataGridView2.Columns[27].Name = "C28";
			DataGridView2.Columns[28].Name = "C29";
			DataGridView2.Columns[29].Name = "C30";
			DataGridView2.Columns[30].Name = "C31";
			DataGridView2.Columns[31].Name = "C32";
			DataGridView2.Columns[32].Name = "C33";
			DataGridView2.Columns[33].Name = "C34";
			DataGridView2.Columns[34].Name = "C35";
			DataGridView2.Columns[35].Name = "C36";
			DataGridView2.Columns[36].Name = "C37";
			DataGridView2.Columns[37].Name = "C38";
			DataGridView2.Columns[38].Name = "H1";
			DataGridView2.Columns[39].Name = "H2";
			DataGridView2.Columns[40].Name = "H3";
			DataGridView2.Columns[41].Name = "H4";
			DataGridView2.Columns[42].Name = "H5";
			DataGridView2.Columns[43].Name = "H6";
			DataGridView2.Columns[44].Name = "H7";
			DataGridView2.Columns[45].Name = "H8";
			DataGridView2.Columns[46].Name = "H9";
			DataGridView2.Columns[47].Name = "H10";
			DataGridView2.Columns[48].Name = "H11";
			DataGridView2.Columns[49].Name = "H12";
			DataGridView2.Columns[50].Name = "H13";
			DataGridView2.Columns[51].Name = "H14";
			DataGridView2.Columns[52].Name = "H15";
			DataGridView2.Columns[53].Name = "H16";
			DataGridView2.Columns[54].Name = "H17";
			DataGridView2.Columns[55].Name = "H18";
			DataGridView2.Columns[56].Name = "H19";
			DataGridView2.Columns[57].Name = "H20";
			DataGridView2.Columns[58].Name = "H21";
			DataGridView2.Columns[59].Name = "C60";
			DataGridView2.Columns[60].Name = "C61";
			DataGridView2.Columns[61].Name = "C62";
			DataGridView2.Columns[62].Name = "C63";
			DataGridView2.Columns[63].Name = "C64";
			DataGridView2.Columns[64].Name = "C65";
			DataGridView2.Columns[65].Name = "C66";
			DataGridView2.Columns[66].Name = "C67";
			DataGridView2.Columns[67].Name = "C68";
			DataGridView2.Columns[68].Name = "C69";
			DataGridView2.Columns[69].Name = "C70";
			DataGridView2.Columns[70].Name = "C71";
			DataGridView2.Columns[71].Name = "C72";
			DataGridView2.Columns[72].Name = "C73";
			DataGridView2.Columns[73].Name = "C74";
			DataGridView2.Columns[74].Name = "H22";
			DataGridView2.Columns[75].Name = "K1";
			DataGridView2.Columns[76].Name = "K2";
			DataGridView2.Columns[77].Name = "K3";
			DataGridView2.Columns[78].Name = "K4";
			DataGridView2.Columns[79].Name = "K5";
			DataGridView2.Columns[80].Name = "K6";
			DataGridView2.Columns[81].Name = "K7";
			DataGridView2.Columns[82].Name = "K8";
			DataGridView2.Columns[83].Name = "K9";
			DataGridView2.Columns[84].Name = "K10";
			DataGridView2.Columns[85].Name = "K11";
			DataGridView2.Columns[86].Name = "K12";
			DataGridView2.Columns[87].Name = "K13";
			DataGridView2.Columns[88].Name = "K14";
			DataGridView2.Columns[89].Name = "K15";
			DataGridView2.Columns[90].Name = "K16";
			DataGridView2.Columns[91].Name = "K17";
			DataGridView2.Columns[92].Name = "K18";
			DataGridView2.Columns[93].Name = "K19";
			DataGridView2.Columns[94].Name = "K20";
			DataGridView2.Columns[95].Name = "K21";
			DataGridView2.Columns[96].Name = "K22";
			DataGridView2.Columns[97].Name = "K23";
			DataGridView2.Columns[98].Name = "C39";
			DataGridView2.Columns[99].Name = "C40";
			DataGridView2.Columns[100].Name = "C41";
			DataGridView2.Columns[0].HeaderText = "Bill No.";
			DataGridView2.Columns[1].HeaderText = "Bill Date";
			DataGridView2.Columns[2].HeaderText = "Mem Code";
			DataGridView2.Columns[3].HeaderText = "Mem.Name";
			DataGridView2.Columns[4].HeaderText = "Period";
			DataGridView2.Columns[5].HeaderText = "Interest";
			DataGridView2.Columns[6].HeaderText = "Principal";
			DataGridView2.Columns[7].HeaderText = "Total";
			DataGridView2.Columns[8].HeaderText = "Due Date";
			DataGridView2.Columns[9].HeaderText = "Particular1";
			DataGridView2.Columns[10].HeaderText = "Particular2";
			DataGridView2.ClearSelection();
			DataGridView2.Columns[32].HeaderText = "Interest";
			DataGridView2.Columns[33].HeaderText = "Total Bill";
			DataGridView2.Columns[34].HeaderText = "Arr. Principle";
			DataGridView2.Columns[35].HeaderText = "Arr. Interest";
			DataGridView2.Columns[36].HeaderText = "Arr. Total";
			DataGridView2.Columns[37].HeaderText = "Total Dues";
			int num7 = DataGridView2.RowCount - 1;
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
				int num11 = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[0].Value);
				if (rb7.Checked | rb13.Checked)
				{
					DataGridView2.Rows[num2].Cells[30].Value = 0;
					DataGridView2.Rows[num2].Cells[31].Value = 0;
					DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[DataGridView3.RowCount - 2].Cells[2].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value.ToString().Trim();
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
											DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false)), (object)rb13.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false))
										{
											DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										DataGridView2.Rows[num2].Cells[num12 + 27].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
										DataGridView2.Rows[num2].Cells[num12 + 64].Value = DataGridView3.Rows[num17].Cells[11].Value.ToString();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num12].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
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
							DataGridView2.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView2.Rows[num2].Cells[num12 + 64].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb13.Checked)))
						{
							DataGridView2.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView2.Rows[num2].Cells[num12 + 64].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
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
										DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb13.Checked)))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
									{
										DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else
								{
									DataGridView2.Rows[num2].Cells[num24 + 38].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									DataGridView2.Rows[num2].Cells[num24 + 75].Value = DataGridView3.Rows[num24].Cells[11].Value.ToString();
								}
								if (Operators.CompareString(DataGridView4.Rows[num14].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num24].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb13.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num24 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num24 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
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
						if (rb7.Checked | rb13.Checked)
						{
							int num26 = DataGridView3.RowCount - 3;
							int num27 = 0;
							while (true)
							{
								int num28 = num27;
								num4 = num26;
								if (num28 <= num4)
								{
									if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView2.Rows[num2].Cells[num27 + 11].Value, (object)0, false))))
									{
										DataGridView2.Rows[num2].Cells[num27 + 11].Value = 0;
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
								if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView2.Rows[num2].Cells[num30 + 11].Value, (object)0, false))))
								{
									DataGridView2.Rows[num2].Cells[num30 + 11].Value = 0;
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
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb13.Checked)))
						{
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						num14++;
					}
				}
				DataGridView2.Rows[num2].Cells[95].Value = Conversion.Val((object)num10);
				DataGridView2.Rows[num2].Cells[96].Value = Conversion.Val((object)num9);
				num10 = 0.0;
				num9 = 0.0;
				num2++;
			}
			int num34 = DataGridView2.RowCount - 1;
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
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[7].Value, DataGridView2.Rows[num2].Cells[2].Value, false))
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
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num46].Cells[8].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num46].Cells[7].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num46].Cells[10].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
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
				int num48 = DataGridView12.RowCount - 1;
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
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView12.Rows[num49].Cells[9].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView12.Rows[num49].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView12.Rows[num49].Cells[8].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView12.Rows[num49].Cells[0].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView12.Rows[num49].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num36 = Conversions.ToDouble(Operators.AddObject((object)num36, DataGridView12.Rows[num49].Cells[12].Value));
						num37 = Conversions.ToDouble(Operators.AddObject((object)num37, DataGridView12.Rows[num49].Cells[13].Value));
						num44 = Conversions.ToDouble(Operators.AddObject((object)num44, DataGridView12.Rows[num49].Cells[12].Value));
						num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView12.Rows[num49].Cells[13].Value));
					}
					num49++;
				}
				DataGridView2.Rows[num2].Cells[34].Value = Math.Round(num43, 2);
				DataGridView2.Rows[num2].Cells[35].Value = Math.Round(num44, 2);
				DataGridView2.Rows[num2].Cells[36].Value = Math.Round(num42 + num41 + num37 + num36, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[36].Value = 0;
				}
				if (rb12.Checked)
				{
					DataGridView2.Rows[num2].Cells[70].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[32].Value, DataGridView2.Rows[num2].Cells[33].Value), DataGridView2.Rows[num2].Cells[36].Value).ToString());
				}
				else
				{
					DataGridView2.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[32].Value, DataGridView2.Rows[num2].Cells[33].Value), DataGridView2.Rows[num2].Cells[36].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView2.Rows[num2].Cells[37].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num43 + num44));
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[37].Value = Operators.AddObject(Operators.NegateObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num43 + num44));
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
					DataGridView8.DataSource = dataTable;
					DataGridView8.ReadOnly = true;
					DataGridView8.RowHeadersVisible = false;
					DataGridView8.AllowUserToAddRows = false;
				}
			}
			OleDbConnection selectConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
			if (rb21.Checked)
			{
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='MRct'  and SocTran.SocTranDate >= #" + Constant.recdateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.recdateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.AccName1, SocTran.SocTranNo", selectConnection2);
			}
			if (rb22.Checked)
			{
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='MRct'  and SocTran.SocTranDate >= #" + Constant.recdateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.recdateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND (SocMember.MemEmail = ''  Or (SocMember.MemEmail) Is Null)) ORDER BY SocTran.AccName1, SocTran.SocTranNo", selectConnection2);
			}
			if (rb23.Checked)
			{
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='MRct'  and SocTran.SocTranDate >= #" + Constant.recdateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.recdateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail <> '' ) ORDER BY SocTran.AccName1, SocTran.SocTranNo", selectConnection2);
			}
			DataTable dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView7.DataSource = dataTable2;
			DataGridView7.ReadOnly = true;
			DataGridView7.RowHeadersVisible = false;
			DataGridView7.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocMember.SocMemId, SocMember.SocAccountMainId, SocMember.MemCode FROM SocMember WHERE(((SocMember.MemCode) >= '" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocMember.MemCode) <= '" + Constant.MemberCodeRangeto.Trim() + "')) ORDER BY SocMember.MemCode", selectConnection2);
			DataTable dataTable3 = new DataTable("SocMember");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView9.DataSource = dataTable3;
			DataGridView9.ReadOnly = true;
			DataGridView9.RowHeadersVisible = false;
			DataGridView9.AllowUserToAddRows = false;
			int num = 0;
			int num2 = DataGridView9.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				int num6 = DataGridView8.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView9.Rows[num3].Cells[2].Value.ToString().Trim(), DataGridView8.Rows[num7].Cells[31].Value.ToString().Trim(), false) == 0)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[0].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = DataGridView6.Rows[0].Cells[11].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[2].Value = DataGridView8.Rows[num7].Cells[10].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = DataGridView6.Rows[0].Cells[23].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[4].Value = DataGridView6.Rows[0].Cells[24].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = DataGridView8.Rows[num7].Cells[7].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = DataGridView8.Rows[num7].Cells[8].Value.ToString().Substring(0, 10);
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[7].Value = DataGridView8.Rows[num7].Cells[9].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[8].Value = DataGridView8.Rows[num7].Cells[10].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[9].Value = DataGridView8.Rows[num7].Cells[13].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[10].Value = DataGridView8.Rows[num7].Cells[16].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[11].Value = DataGridView8.Rows[num7].Cells[17].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[12].Value = DataGridView8.Rows[num7].Cells[18].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[13].Value = DataGridView8.Rows[num7].Cells[19].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = DataGridView8.Rows[num7].Cells[20].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[15].Value = DataGridView8.Rows[num7].Cells[21].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[16].Value = DataGridView8.Rows[num7].Cells[22].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[17].Value = DataGridView8.Rows[num7].Cells[31].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[18].Value = DataGridView8.Rows[num7].Cells[32].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[19].Value = DataGridView8.Rows[num7].Cells[33].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[20].Value = DataGridView8.Rows[num7].Cells[34].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[21].Value = DataGridView8.Rows[num7].Cells[35].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[74].Value = DataGridView8.Rows[num7].Cells[38].Value.ToString().Trim();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[75].Value = DataGridView8.Rows[num7].Cells[39].Value.ToString().Trim();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[76].Value = DataGridView8.Rows[num7].Cells[40].Value.ToString().Trim();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[77].Value = DataGridView8.Rows[num7].Cells[41].Value.ToString().Trim();
						if (rb12.Checked)
						{
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[22].Value = DataGridView8.Rows[num7].Cells[66].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[23].Value = DataGridView8.Rows[num7].Cells[67].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[24].Value = DataGridView8.Rows[num7].Cells[68].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[25].Value = GeneralValidation.MARCRupees(DataGridView8.Rows[num7].Cells[13].Value.ToString());
						}
						else
						{
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[22].Value = DataGridView8.Rows[num7].Cells[38].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[23].Value = DataGridView8.Rows[num7].Cells[39].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[24].Value = DataGridView8.Rows[num7].Cells[40].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[25].Value = GeneralValidation.CRupees(DataGridView8.Rows[num7].Cells[13].Value.ToString());
						}
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[26].Value = DataGridView8.Rows[num7].Cells[26].Value.ToString();
						if (num7 > 0)
						{
							if (Operators.CompareString(DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[17].Value.ToString().Trim(), DataGridView2.Rows[DataGridView2.RowCount - 2].Cells[17].Value.ToString().Trim(), false) == 0)
							{
								if (!rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[72].Value = "R1";
								}
								if (rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[80].Value = "R1";
								}
							}
							else
							{
								if (!rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[72].Value = "R";
								}
								if (rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[80].Value = "R";
								}
							}
						}
						else
						{
							if (!rb8.Checked)
							{
								DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[72].Value = "R";
							}
							if (rb8.Checked)
							{
								DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[80].Value = "R";
							}
						}
					}
					num7++;
				}
				int num9 = DataGridView7.RowCount - 1;
				int num10 = 0;
				while (true)
				{
					int num11 = num10;
					num5 = num9;
					if (num11 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView9.Rows[num3].Cells[2].Value.ToString().Trim(), DataGridView7.Rows[num10].Cells[31].Value.ToString().Trim(), false) == 0)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[0].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = DataGridView6.Rows[0].Cells[11].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[2].Value = DataGridView7.Rows[num10].Cells[10].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = DataGridView6.Rows[0].Cells[23].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[4].Value = DataGridView6.Rows[0].Cells[24].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = DataGridView7.Rows[num10].Cells[7].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = DataGridView7.Rows[num10].Cells[8].Value.ToString().Substring(0, 10);
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[7].Value = DataGridView7.Rows[num10].Cells[9].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[8].Value = DataGridView7.Rows[num10].Cells[10].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[9].Value = DataGridView7.Rows[num10].Cells[13].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[10].Value = DataGridView7.Rows[num10].Cells[16].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[11].Value = DataGridView7.Rows[num10].Cells[17].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[12].Value = DataGridView7.Rows[num10].Cells[18].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[13].Value = DataGridView7.Rows[num10].Cells[19].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = DataGridView7.Rows[num10].Cells[20].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[15].Value = DataGridView7.Rows[num10].Cells[21].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[16].Value = DataGridView7.Rows[num10].Cells[22].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[17].Value = DataGridView7.Rows[num10].Cells[31].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[18].Value = DataGridView7.Rows[num10].Cells[32].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[19].Value = DataGridView7.Rows[num10].Cells[33].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[20].Value = DataGridView7.Rows[num10].Cells[34].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[21].Value = DataGridView7.Rows[num10].Cells[35].Value.ToString();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[74].Value = DataGridView7.Rows[num10].Cells[38].Value.ToString().Trim();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[75].Value = DataGridView7.Rows[num10].Cells[39].Value.ToString().Trim();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[76].Value = DataGridView7.Rows[num10].Cells[40].Value.ToString().Trim();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[77].Value = DataGridView7.Rows[num10].Cells[41].Value.ToString().Trim();
						if (rb12.Checked)
						{
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[22].Value = DataGridView7.Rows[num10].Cells[66].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[23].Value = DataGridView7.Rows[num10].Cells[67].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[24].Value = DataGridView7.Rows[num10].Cells[68].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[25].Value = GeneralValidation.MARCRupees(DataGridView7.Rows[num10].Cells[13].Value.ToString());
						}
						else
						{
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[22].Value = DataGridView7.Rows[num10].Cells[38].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[23].Value = DataGridView7.Rows[num10].Cells[39].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[24].Value = DataGridView7.Rows[num10].Cells[40].Value.ToString();
							DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[25].Value = GeneralValidation.CRupees(DataGridView7.Rows[num10].Cells[13].Value.ToString());
						}
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[26].Value = DataGridView7.Rows[num10].Cells[26].Value.ToString();
						if (num10 > 0)
						{
							if (Operators.CompareString(DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[17].Value.ToString().Trim(), DataGridView2.Rows[DataGridView2.RowCount - 2].Cells[17].Value.ToString().Trim(), false) == 0)
							{
								if (!rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[72].Value = "R1";
								}
								if (rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[80].Value = "R1";
								}
							}
							else
							{
								if (!rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[72].Value = "R";
								}
								if (rb8.Checked)
								{
									DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[80].Value = "R";
								}
							}
						}
						else
						{
							if (!rb8.Checked)
							{
								DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[72].Value = "R";
							}
							if (rb8.Checked)
							{
								DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[80].Value = "R";
							}
						}
					}
					num10++;
				}
				num3++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridGSTLIMIT()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView1.DataSource = dataTable2;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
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
		DataGridView12.DataSource = dataTable5;
		DataGridView12.ReadOnly = true;
		DataGridView12.RowHeadersVisible = false;
		DataGridView12.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridView2.ColumnCount = 108;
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
				DataGridView2.Rows.Add();
				DataGridView2.Rows[num2].Cells[0].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[67].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[68].Value = DataGridView1.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[69].Value = DataGridView1.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[70].Value = DataGridView1.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[71].Value = DataGridView1.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[72].Value = DataGridView1.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[73].Value = DataGridView1.Rows[num2].Cells[37].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[74].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[75].Value = DataGridView1.Rows[num2].Cells[39].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[76].Value = DataGridView1.Rows[num2].Cells[40].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[77].Value = DataGridView1.Rows[num2].Cells[41].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[79].Value = DataGridView1.Rows[num2].Cells[51].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[80].Value = "B";
				DataGridView2.Rows[num2].Cells[81].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[63].Value);
				int num5 = 0;
				int num6;
				do
				{
					DataGridView2.Rows[num2].Cells[num5 + 84].Value = "";
					num5++;
					num6 = num5;
					num4 = 23;
				}
				while (num6 <= num4);
				num2++;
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
			DataGridView2.Columns[15].Name = "C16";
			DataGridView2.Columns[16].Name = "C17";
			DataGridView2.Columns[17].Name = "C18";
			DataGridView2.Columns[18].Name = "C19";
			DataGridView2.Columns[19].Name = "C20";
			DataGridView2.Columns[20].Name = "C21";
			DataGridView2.Columns[21].Name = "C22";
			DataGridView2.Columns[22].Name = "C23";
			DataGridView2.Columns[23].Name = "C24";
			DataGridView2.Columns[24].Name = "C25";
			DataGridView2.Columns[25].Name = "C26";
			DataGridView2.Columns[26].Name = "C27";
			DataGridView2.Columns[27].Name = "C28";
			DataGridView2.Columns[28].Name = "C29";
			DataGridView2.Columns[29].Name = "C30";
			DataGridView2.Columns[30].Name = "C31";
			DataGridView2.Columns[31].Name = "C32";
			DataGridView2.Columns[32].Name = "C33";
			DataGridView2.Columns[33].Name = "C34";
			DataGridView2.Columns[34].Name = "C35";
			DataGridView2.Columns[35].Name = "C36";
			DataGridView2.Columns[36].Name = "C37";
			DataGridView2.Columns[37].Name = "C38";
			DataGridView2.Columns[38].Name = "C39";
			DataGridView2.Columns[39].Name = "C40";
			DataGridView2.Columns[40].Name = "C41";
			DataGridView2.Columns[42].Name = "H1";
			DataGridView2.Columns[43].Name = "H2";
			DataGridView2.Columns[44].Name = "H3";
			DataGridView2.Columns[45].Name = "H4";
			DataGridView2.Columns[46].Name = "H5";
			DataGridView2.Columns[47].Name = "H6";
			DataGridView2.Columns[48].Name = "H7";
			DataGridView2.Columns[49].Name = "H8";
			DataGridView2.Columns[50].Name = "H9";
			DataGridView2.Columns[51].Name = "H10";
			DataGridView2.Columns[52].Name = "H11";
			DataGridView2.Columns[53].Name = "H12";
			DataGridView2.Columns[54].Name = "H13";
			DataGridView2.Columns[55].Name = "H14";
			DataGridView2.Columns[56].Name = "H15";
			DataGridView2.Columns[57].Name = "H16";
			DataGridView2.Columns[58].Name = "H17";
			DataGridView2.Columns[59].Name = "H18";
			DataGridView2.Columns[60].Name = "H19";
			DataGridView2.Columns[61].Name = "H20";
			DataGridView2.Columns[62].Name = "H21";
			DataGridView2.Columns[63].Name = "H22";
			DataGridView2.Columns[64].Name = "H23";
			DataGridView2.Columns[65].Name = "H24";
			DataGridView2.Columns[66].Name = "H25";
			DataGridView2.Columns[67].Name = "C60";
			DataGridView2.Columns[68].Name = "C61";
			DataGridView2.Columns[69].Name = "C62";
			DataGridView2.Columns[70].Name = "C63";
			DataGridView2.Columns[71].Name = "C64";
			DataGridView2.Columns[72].Name = "C65";
			DataGridView2.Columns[73].Name = "C66";
			DataGridView2.Columns[74].Name = "C67";
			DataGridView2.Columns[75].Name = "C68";
			DataGridView2.Columns[76].Name = "C69";
			DataGridView2.Columns[77].Name = "C70";
			DataGridView2.Columns[78].Name = "C71";
			DataGridView2.Columns[79].Name = "C72";
			DataGridView2.Columns[80].Name = "C73";
			DataGridView2.Columns[81].Name = "C74";
			DataGridView2.Columns[82].Name = "C42";
			DataGridView2.Columns[83].Name = "C43";
			DataGridView2.Columns[84].Name = "K1";
			DataGridView2.Columns[85].Name = "K2";
			DataGridView2.Columns[86].Name = "K3";
			DataGridView2.Columns[87].Name = "K4";
			DataGridView2.Columns[88].Name = "K5";
			DataGridView2.Columns[89].Name = "K6";
			DataGridView2.Columns[90].Name = "K7";
			DataGridView2.Columns[91].Name = "K8";
			DataGridView2.Columns[92].Name = "K9";
			DataGridView2.Columns[93].Name = "K10";
			DataGridView2.Columns[94].Name = "K11";
			DataGridView2.Columns[95].Name = "K12";
			DataGridView2.Columns[96].Name = "K13";
			DataGridView2.Columns[97].Name = "K14";
			DataGridView2.Columns[98].Name = "K15";
			DataGridView2.Columns[99].Name = "K16";
			DataGridView2.Columns[100].Name = "K17";
			DataGridView2.Columns[101].Name = "K18";
			DataGridView2.Columns[102].Name = "K19";
			DataGridView2.Columns[103].Name = "K20";
			DataGridView2.Columns[104].Name = "K21";
			DataGridView2.Columns[105].Name = "K22";
			DataGridView2.Columns[106].Name = "K23";
			DataGridView2.Columns[107].Name = "K24";
			DataGridView2.Columns[0].HeaderText = "Bill No.";
			DataGridView2.Columns[1].HeaderText = "Bill Date";
			DataGridView2.Columns[2].HeaderText = "Mem Code";
			DataGridView2.Columns[3].HeaderText = "Mem.Name";
			DataGridView2.Columns[4].HeaderText = "Period";
			DataGridView2.Columns[5].HeaderText = "Interest";
			DataGridView2.Columns[6].HeaderText = "Principal";
			DataGridView2.Columns[7].HeaderText = "Total";
			DataGridView2.Columns[8].HeaderText = "Due Date";
			DataGridView2.Columns[9].HeaderText = "Particular1";
			DataGridView2.Columns[10].HeaderText = "Particular2";
			DataGridView2.Columns[32].HeaderText = "Interest";
			DataGridView2.Columns[33].HeaderText = "Total Bill";
			DataGridView2.Columns[34].HeaderText = "Arr. Principle";
			DataGridView2.Columns[35].HeaderText = "Arr. Interest";
			DataGridView2.Columns[36].HeaderText = "Arr. Total";
			DataGridView2.Columns[37].HeaderText = "Total Dues";
			DataGridView2.ClearSelection();
			int num7 = DataGridView2.RowCount - 1;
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
				int num11 = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[0].Value);
				DataGridView2.Rows[num2].Cells[34].Value = 0;
				DataGridView2.Rows[num2].Cells[35].Value = 0;
				DataGridView2.Rows[num2].Cells[36].Value = 0;
				DataGridView2.Rows[num2].Cells[107].Value = 0;
				DataGridView2.Rows[num2].Cells[65].Value = DataGridView3.Rows[DataGridView3.RowCount - 2].Cells[2].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[66].Value = DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value.ToString().Trim();
				int num12 = 11;
				int num13 = DataGridView3.RowCount - 1;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					num4 = num13;
					if (num15 > num4)
					{
						break;
					}
					DataGridView2.Rows[num2].Cells[num14 + 11].Value = 0;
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
								DataGridView2.Rows[num2].Cells[num26 + 42].Value = "NON-GST APPLICABLE ACCOUNT :";
								DataGridView2.Rows[num2].Cells[num26 + 84].Value = "B";
								DataGridView2.Rows[num2].Cells[num26 + 11].Value = "0";
								DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0;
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
										DataGridView2.Rows[num2].Cells[num26 + 42].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num26 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num26 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										DataGridView2.Rows[num2].Cells[num26 + 84].Value = "";
									}
									else
									{
										DataGridView2.Rows[num2].Cells[num26 + 42].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
									}
									num26++;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false))
									{
										DataGridView2.Rows[num2].Cells[65].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))
									{
										DataGridView2.Rows[num2].Cells[66].Value = DataGridView3.Rows[num31].Cells[2].Value.ToString().Trim();
									}
								}
								if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num31].Cells[0].Value.ToString().Trim(), false) == 0 && Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)20, false))
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[34].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[34].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
										}
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num31].Cells[5].Value, (object)21, false))
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[35].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[35].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
										}
									}
								}
								num31++;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0))))
							{
								DataGridView2.Rows[num2].Cells[num26 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num26 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num26 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView2.Rows[num2].Cells[num26 + 84].Value = "";
								num26++;
							}
							num20 = num26;
						}
						num24++;
					}
					if (unchecked(num17 == 1 && num20 > 1))
					{
						DataGridView2.Rows[num2].Cells[num20 + 83].Value = Math.Round(Conversion.Val((object)num16), 2).ToString("0.00");
						DataGridView2.Rows[num2].Cells[36].Value = num16;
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
							int num35 = DataGridView3.RowCount - 1;
							int num36 = 0;
							while (true)
							{
								int num37 = num36;
								num4 = num35;
								if (num37 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num36].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num36].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num36].Cells[5].Value, (object)20, false))))
								{
									num17 = 1;
								}
								num36++;
							}
							if (num17 == 1)
							{
								int num38 = DataGridView3.RowCount - 1;
								int num39 = 0;
								while (true)
								{
									int num40 = num39;
									num4 = num38;
									if (num40 > num4)
									{
										break;
									}
									if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView3.Rows[num39].Cells[11].Value.ToString(), "True", false) == 0), Operators.CompareObjectLess(DataGridView3.Rows[num39].Cells[5].Value, (object)20, false))) && Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num39].Cells[0].Value.ToString().Trim(), false) == 0)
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
									num39++;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0))))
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
						}
						num24++;
					}
					int num41 = DataGridView4.RowCount - 1;
					num24 = 0;
					while (true)
					{
						int num42 = num24;
						num4 = num41;
						if (num42 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num24].Cells[8].Value, (object)num11, false))
						{
							int num43 = 0;
							if (Conversions.ToBoolean(Operators.AndObject((object)(num17 == 1), Operators.CompareObjectLessEqual((object)num19, NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
							{
								RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[120].Value),
								2
							}, (string[])null, (Type[])null, (bool[])null), false))))
							{
								DataGridView2.Rows[num2].Cells[num20 + num43 + 42].Value = "EXEMPT-GST ACCOUNT :";
								DataGridView2.Rows[num2].Cells[num20 + num43 + 84].Value = "B";
								DataGridView2.Rows[num2].Cells[num20 + num43 + 11].Value = "0";
								num43++;
								int num44 = DataGridView3.RowCount - 1;
								int num45 = 0;
								while (true)
								{
									int num46 = num45;
									num4 = num44;
									if (num46 > num4)
									{
										break;
									}
									if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num45].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num45].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num45].Cells[5].Value, (object)20, false))))
									{
										if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num45].Cells[0].Value.ToString().Trim(), false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num20 + num43 + 42].Value = DataGridView3.Rows[num45].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[num20 + num43 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
												num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[num20 + num43 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
												num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
											}
											DataGridView2.Rows[num2].Cells[num20 + num43 + 84].Value = "";
										}
										else
										{
											DataGridView2.Rows[num2].Cells[num20 + num43 + 42].Value = DataGridView3.Rows[num45].Cells[2].Value.ToString().Trim();
										}
										num43++;
									}
									num45++;
								}
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[121].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLessEqual((object)num19, NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
							{
								RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[120].Value),
								2
							}, (string[])null, (Type[])null, (bool[])null), false))))
							{
								DataGridView2.Rows[num2].Cells[num20 + num43 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num20 + num43 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num20 + num43 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView2.Rows[num2].Cells[num20 + num43 + 84].Value = "";
								num43++;
							}
							num21 = num43;
						}
						num24++;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)unchecked(num17 == 1 && num21 > 1), Operators.CompareObjectLessEqual((object)num19, NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[120].Value),
						2
					}, (string[])null, (Type[])null, (bool[])null), false))))
					{
						DataGridView2.Rows[num2].Cells[num21 + num20 + 83].Value = Math.Round(Conversion.Val((object)num16), 2).ToString("0.00");
						DataGridView2.Rows[num2].Cells[36].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[36].Value)) + num16;
					}
					num17 = 0;
					num16 = 0.0;
					int num47 = DataGridView4.RowCount - 1;
					num24 = 0;
					while (true)
					{
						int num48 = num24;
						num4 = num47;
						if (num48 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num24].Cells[8].Value, (object)num11, false))
						{
							int num49 = 0;
							int num50 = DataGridView3.RowCount - 1;
							int num51 = 0;
							while (true)
							{
								int num52 = num51;
								num4 = num50;
								if (num52 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num51].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num51].Cells[12].Value.ToString(), "False", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num51].Cells[5].Value, (object)20, false))))
								{
									num17 = 1;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num51].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num51].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num51].Cells[5].Value, (object)20, false)), Operators.CompareObjectGreater((object)num19, NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
								{
									RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[120].Value),
									2
								}, (string[])null, (Type[])null, (bool[])null), false))))
								{
									num17 = 2;
								}
								num51++;
							}
							if (num17 >= 1)
							{
								DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 42].Value = "GST APPLICABLE ACCOUNT : ";
								DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 84].Value = "B";
								DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = "0";
								num49++;
							}
							int num53 = DataGridView3.RowCount - 1;
							int num54 = 0;
							while (true)
							{
								int num55 = num54;
								num4 = num53;
								if (num55 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num54].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num54].Cells[12].Value.ToString(), "False", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num54].Cells[5].Value, (object)20, false))))
								{
									if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num54].Cells[0].Value.ToString().Trim(), false) == 0)
									{
										DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 42].Value = DataGridView3.Rows[num54].Cells[2].Value.ToString().Trim();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 84].Value = "";
									}
									else
									{
										DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 42].Value = DataGridView3.Rows[num54].Cells[2].Value.ToString().Trim();
									}
									num49++;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)((Operators.CompareString(DataGridView3.Rows[num54].Cells[11].Value.ToString(), "True", false) == 0) & (Operators.CompareString(DataGridView3.Rows[num54].Cells[12].Value.ToString(), "True", false) == 0)), Operators.CompareObjectLess(DataGridView3.Rows[num54].Cells[5].Value, (object)20, false)), Operators.CompareObjectGreater((object)num19, NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
								{
									RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[120].Value),
									2
								}, (string[])null, (Type[])null, (bool[])null), false))))
								{
									if (Operators.CompareString(DataGridView4.Rows[num24].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num54].Cells[0].Value.ToString().Trim(), false) == 0)
									{
										DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 42].Value = DataGridView3.Rows[num54].Cells[2].Value.ToString().Trim();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
											num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
										}
										DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 84].Value = "";
									}
									else
									{
										DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 42].Value = DataGridView3.Rows[num54].Cells[2].Value.ToString().Trim();
									}
									num49++;
								}
								num54++;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[121].Value.ToString(), "False", false) == 0))))
							{
								DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 84].Value = "";
								num49++;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num24].Cells[26].Value, (object)22, false), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)), (object)(Operators.CompareString(DataGridView6.Rows[0].Cells[121].Value.ToString(), "True", false) == 0)), Operators.CompareObjectGreater((object)num19, NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
							{
								RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[120].Value),
								2
							}, (string[])null, (Type[])null, (bool[])null), false))))
							{
								DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 42].Value = "Interest";
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.SubtractObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num24].Cells[14].Value);
									num16 = Conversions.ToDouble(Operators.AddObject((object)num16, DataGridView4.Rows[num24].Cells[14].Value));
								}
								DataGridView2.Rows[num2].Cells[num21 + num20 + num49 + 84].Value = "";
								num49++;
							}
							num22 = num49;
						}
						num24++;
					}
					if (unchecked(num17 >= 1 && num22 > 1))
					{
						DataGridView2.Rows[num2].Cells[num22 + num21 + num20 + 83].Value = Math.Round(Conversion.Val((object)num16), 2).ToString("0.00");
						DataGridView2.Rows[num2].Cells[107].Value = num16;
					}
					num17 = 0;
				}
				num10 = 0.0;
				num9 = 0.0;
				num2++;
			}
			int num56 = DataGridView2.RowCount - 1;
			num2 = 0;
			double num63 = default(double);
			double num64 = default(double);
			double num65 = default(double);
			double num66 = default(double);
			while (true)
			{
				int num57 = num2;
				int num4 = num56;
				if (num57 > num4)
				{
					break;
				}
				double num58 = 0.0;
				double num59 = 0.0;
				int num60 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num61 = 0;
				while (true)
				{
					int num62 = num61;
					num4 = num60;
					if (num62 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num61].Cells[7].Value, DataGridView2.Rows[num2].Cells[2].Value, false))
					{
						num63 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num61].Cells[28].Value);
						num64 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num61].Cells[29].Value);
						num65 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num61].Cells[28].Value);
						num66 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num61].Cells[29].Value);
					}
					num61++;
				}
				int num67 = DataGridView5.RowCount - 1;
				int num68 = 0;
				while (true)
				{
					int num69 = num68;
					num4 = num67;
					if (num69 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num68].Cells[8].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num68].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num68].Cells[7].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num68].Cells[10].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num68].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num68].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num68].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num58 = Conversions.ToDouble(Operators.AddObject((object)num58, DataGridView5.Rows[num68].Cells[11].Value));
							num59 = Conversions.ToDouble(Operators.AddObject((object)num59, DataGridView5.Rows[num68].Cells[12].Value));
							num66 = Conversions.ToDouble(Operators.AddObject((object)num66, DataGridView5.Rows[num68].Cells[11].Value));
							num65 = Conversions.ToDouble(Operators.AddObject((object)num65, DataGridView5.Rows[num68].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num68].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num68].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num58 = Conversions.ToDouble(Operators.SubtractObject((object)num58, DataGridView5.Rows[num68].Cells[11].Value));
							num59 = Conversions.ToDouble(Operators.SubtractObject((object)num59, DataGridView5.Rows[num68].Cells[12].Value));
							num66 = Conversions.ToDouble(Operators.SubtractObject((object)num66, DataGridView5.Rows[num68].Cells[11].Value));
							num65 = Conversions.ToDouble(Operators.SubtractObject((object)num65, DataGridView5.Rows[num68].Cells[12].Value));
						}
					}
					num68++;
				}
				int num70 = DataGridView12.RowCount - 1;
				int num71 = 0;
				while (true)
				{
					int num72 = num71;
					num4 = num70;
					if (num72 > num4)
					{
						break;
					}
					GeneralValidation generalValidation2 = new GeneralValidation();
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView12.Rows[num71].Cells[9].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView12.Rows[num71].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView12.Rows[num71].Cells[8].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView12.Rows[num71].Cells[0].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView12.Rows[num71].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num58 = Conversions.ToDouble(Operators.AddObject((object)num58, DataGridView12.Rows[num71].Cells[12].Value));
						num59 = Conversions.ToDouble(Operators.AddObject((object)num59, DataGridView12.Rows[num71].Cells[13].Value));
						num66 = Conversions.ToDouble(Operators.AddObject((object)num66, DataGridView12.Rows[num71].Cells[12].Value));
						num65 = Conversions.ToDouble(Operators.AddObject((object)num65, DataGridView12.Rows[num71].Cells[13].Value));
					}
					num71++;
				}
				DataGridView2.Rows[num2].Cells[37].Value = Math.Round(num65, 2);
				DataGridView2.Rows[num2].Cells[38].Value = Math.Round(num66, 2);
				DataGridView2.Rows[num2].Cells[39].Value = Math.Round(num64 + num63 + num59 + num58, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[39].Value = 0;
				}
				if (rb12.Checked)
				{
					DataGridView2.Rows[num2].Cells[78].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[34].Value, DataGridView2.Rows[num2].Cells[35].Value), DataGridView2.Rows[num2].Cells[36].Value), DataGridView2.Rows[num2].Cells[107].Value), DataGridView2.Rows[num2].Cells[39].Value).ToString());
				}
				else
				{
					DataGridView2.Rows[num2].Cells[78].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[34].Value, DataGridView2.Rows[num2].Cells[35].Value), DataGridView2.Rows[num2].Cells[36].Value), DataGridView2.Rows[num2].Cells[107].Value), DataGridView2.Rows[num2].Cells[39].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView2.Rows[num2].Cells[40].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[34].Value, DataGridView2.Rows[num2].Cells[35].Value), DataGridView2.Rows[num2].Cells[36].Value), DataGridView2.Rows[num2].Cells[107].Value), DataGridView2.Rows[num2].Cells[39].Value);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[40].Value = Operators.NegateObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[34].Value, DataGridView2.Rows[num2].Cells[35].Value), DataGridView2.Rows[num2].Cells[36].Value), DataGridView2.Rows[num2].Cells[107].Value), DataGridView2.Rows[num2].Cells[39].Value));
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
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (rb12.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName2, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
			Constant.societyname = DataGridView6.Rows[0].Cells[122].Value.ToString().Trim();
		}
		else
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
			Constant.societyname = Conversions.ToString(DataGridView6.Rows[0].Cells[1].Value);
		}
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		if (rb21.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		}
		if (rb22.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND (SocMember.MemEmail='' Or (SocMember.MemEmail) Is Null)) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		}
		if (rb23.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocMember.MemEmail<>'' ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		}
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView1.DataSource = dataTable2;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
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
		DataGridView12.DataSource = dataTable5;
		DataGridView12.ReadOnly = true;
		DataGridView12.RowHeadersVisible = false;
		DataGridView12.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridView2.ColumnCount = 111;
		string text = "";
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
				DataGridView2.Rows.Add();
				DataGridView2.Rows[num2].Cells[0].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[59].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[60].Value = DataGridView1.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[61].Value = DataGridView1.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[62].Value = DataGridView1.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[63].Value = DataGridView1.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[64].Value = DataGridView1.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[65].Value = DataGridView1.Rows[num2].Cells[37].Value.ToString().Trim();
				if (rb12.Checked)
				{
					DataGridView2.Rows[num2].Cells[66].Value = DataGridView1.Rows[num2].Cells[66].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[67].Value = DataGridView1.Rows[num2].Cells[67].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[68].Value = DataGridView1.Rows[num2].Cells[68].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[69].Value = DataGridView1.Rows[num2].Cells[69].Value.ToString().Trim();
				}
				else
				{
					DataGridView2.Rows[num2].Cells[66].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[67].Value = DataGridView1.Rows[num2].Cells[39].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[68].Value = DataGridView1.Rows[num2].Cells[40].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[69].Value = DataGridView1.Rows[num2].Cells[41].Value.ToString().Trim();
				}
				DataGridView2.Rows[num2].Cells[71].Value = DataGridView1.Rows[num2].Cells[51].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[72].Value = "B";
				DataGridView2.Rows[num2].Cells[73].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[63].Value);
				DataGridView2.Rows[num2].Cells[98].Value = DataGridView1.Rows[num2].Cells[42].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[99].Value = DataGridView1.Rows[num2].Cells[43].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[100].Value = DataGridView1.Rows[num2].Cells[44].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[101].Value = DataGridView1.Rows[num2].Cells[64].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[102].Value = DataGridView1.Rows[num2].Cells[65].Value.ToString().Trim();
				if (Strings.Len(DataGridView1.Rows[num2].Cells[62].Value.ToString().Trim()) >= 10)
				{
					DataGridView2.Rows[num2].Cells[103].Value = "XXXXXXXX" + DataGridView1.Rows[num2].Cells[62].Value.ToString().Substring(Strings.Len(DataGridView1.Rows[num2].Cells[62].Value.ToString()) - 4, 4);
				}
				DataGridView2.Rows[num2].Cells[104].Value = DataGridView1.Rows[num2].Cells[61].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[105].Value = DataGridView1.Rows[num2].Cells[45].Value.ToString().Trim();
				if (Strings.Len(DataGridView1.Rows[num2].Cells[46].Value.ToString().Trim()) >= 7)
				{
					DataGridView2.Rows[num2].Cells[106].Value = DataGridView1.Rows[num2].Cells[46].Value.ToString().Substring(0, 1) + "XXXXXXX" + DataGridView1.Rows[num2].Cells[46].Value.ToString().Substring(8, Strings.Len(DataGridView1.Rows[num2].Cells[46].Value.ToString().Trim()) - 8);
				}
				if (Strings.Len(DataGridView1.Rows[num2].Cells[47].Value.ToString().Trim()) >= 10)
				{
					DataGridView2.Rows[num2].Cells[107].Value = "XXXXXXXX" + DataGridView1.Rows[num2].Cells[47].Value.ToString().Substring(Strings.Len(DataGridView1.Rows[num2].Cells[47].Value.ToString()) - 4, 4);
				}
				DataGridView2.Rows[num2].Cells[108].Value = DataGridView1.Rows[num2].Cells[48].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[109].Value = DataGridView1.Rows[num2].Cells[49].Value.ToString().Trim();
				if (rb7.Checked | rb13.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Operators.SubtractObject(Operators.NegateObject(DataGridView1.Rows[num2].Cells[11].Value), DataGridView1.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Operators.AddObject(DataGridView1.Rows[num2].Cells[11].Value, DataGridView1.Rows[num2].Cells[12].Value);
					}
				}
				else if (!rb8.Checked)
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[32].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[12].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[32].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value);
					}
				}
				int num5 = 0;
				int num6;
				do
				{
					DataGridView2.Rows[num2].Cells[num5 + 75].Value = "0";
					num5++;
					num6 = num5;
					num4 = 20;
				}
				while (num6 <= num4);
				num2++;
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
			DataGridView2.Columns[15].Name = "C16";
			DataGridView2.Columns[16].Name = "C17";
			DataGridView2.Columns[17].Name = "C18";
			DataGridView2.Columns[18].Name = "C19";
			DataGridView2.Columns[19].Name = "C20";
			DataGridView2.Columns[20].Name = "C21";
			DataGridView2.Columns[21].Name = "C22";
			DataGridView2.Columns[22].Name = "C23";
			DataGridView2.Columns[23].Name = "C24";
			DataGridView2.Columns[24].Name = "C25";
			DataGridView2.Columns[25].Name = "C26";
			DataGridView2.Columns[26].Name = "C27";
			DataGridView2.Columns[27].Name = "C28";
			DataGridView2.Columns[28].Name = "C29";
			DataGridView2.Columns[29].Name = "C30";
			DataGridView2.Columns[30].Name = "C31";
			DataGridView2.Columns[31].Name = "C32";
			DataGridView2.Columns[32].Name = "C33";
			DataGridView2.Columns[33].Name = "C34";
			DataGridView2.Columns[34].Name = "C35";
			DataGridView2.Columns[35].Name = "C36";
			DataGridView2.Columns[36].Name = "C37";
			DataGridView2.Columns[37].Name = "C38";
			DataGridView2.Columns[38].Name = "H1";
			DataGridView2.Columns[39].Name = "H2";
			DataGridView2.Columns[40].Name = "H3";
			DataGridView2.Columns[41].Name = "H4";
			DataGridView2.Columns[42].Name = "H5";
			DataGridView2.Columns[43].Name = "H6";
			DataGridView2.Columns[44].Name = "H7";
			DataGridView2.Columns[45].Name = "H8";
			DataGridView2.Columns[46].Name = "H9";
			DataGridView2.Columns[47].Name = "H10";
			DataGridView2.Columns[48].Name = "H11";
			DataGridView2.Columns[49].Name = "H12";
			DataGridView2.Columns[50].Name = "H13";
			DataGridView2.Columns[51].Name = "H14";
			DataGridView2.Columns[52].Name = "H15";
			DataGridView2.Columns[53].Name = "H16";
			DataGridView2.Columns[54].Name = "H17";
			DataGridView2.Columns[55].Name = "H18";
			DataGridView2.Columns[56].Name = "H19";
			DataGridView2.Columns[57].Name = "H20";
			DataGridView2.Columns[58].Name = "H21";
			DataGridView2.Columns[59].Name = "C60";
			DataGridView2.Columns[60].Name = "C61";
			DataGridView2.Columns[61].Name = "C62";
			DataGridView2.Columns[62].Name = "C63";
			DataGridView2.Columns[63].Name = "C64";
			DataGridView2.Columns[64].Name = "C65";
			DataGridView2.Columns[65].Name = "C66";
			DataGridView2.Columns[66].Name = "C67";
			DataGridView2.Columns[67].Name = "C68";
			DataGridView2.Columns[68].Name = "C69";
			DataGridView2.Columns[69].Name = "C70";
			DataGridView2.Columns[70].Name = "C71";
			DataGridView2.Columns[71].Name = "C72";
			DataGridView2.Columns[72].Name = "C73";
			DataGridView2.Columns[73].Name = "C74";
			DataGridView2.Columns[74].Name = "H22";
			DataGridView2.Columns[75].Name = "K1";
			DataGridView2.Columns[76].Name = "K2";
			DataGridView2.Columns[77].Name = "K3";
			DataGridView2.Columns[78].Name = "K4";
			DataGridView2.Columns[79].Name = "K5";
			DataGridView2.Columns[80].Name = "K6";
			DataGridView2.Columns[81].Name = "K7";
			DataGridView2.Columns[82].Name = "K8";
			DataGridView2.Columns[83].Name = "K9";
			DataGridView2.Columns[84].Name = "K10";
			DataGridView2.Columns[85].Name = "K11";
			DataGridView2.Columns[86].Name = "K12";
			DataGridView2.Columns[87].Name = "K13";
			DataGridView2.Columns[88].Name = "K14";
			DataGridView2.Columns[89].Name = "K15";
			DataGridView2.Columns[90].Name = "K16";
			DataGridView2.Columns[91].Name = "K17";
			DataGridView2.Columns[92].Name = "K18";
			DataGridView2.Columns[93].Name = "K19";
			DataGridView2.Columns[94].Name = "K20";
			DataGridView2.Columns[95].Name = "K21";
			DataGridView2.Columns[96].Name = "K22";
			DataGridView2.Columns[97].Name = "K23";
			DataGridView2.Columns[98].Name = "C39";
			DataGridView2.Columns[99].Name = "C40";
			DataGridView2.Columns[100].Name = "C41";
			DataGridView2.Columns[101].Name = "K24";
			DataGridView2.Columns[102].Name = "K25";
			DataGridView2.Columns[103].Name = "K26";
			DataGridView2.Columns[104].Name = "K27";
			DataGridView2.Columns[105].Name = "K28";
			DataGridView2.Columns[106].Name = "K29";
			DataGridView2.Columns[107].Name = "K30";
			DataGridView2.Columns[108].Name = "K31";
			DataGridView2.Columns[109].Name = "K32";
			DataGridView2.Columns[110].Name = "K33";
			DataGridView2.Columns[0].HeaderText = "Bill No.";
			DataGridView2.Columns[1].HeaderText = "Bill Date";
			DataGridView2.Columns[2].HeaderText = "Mem Code";
			DataGridView2.Columns[3].HeaderText = "Mem.Name";
			DataGridView2.Columns[4].HeaderText = "Period";
			DataGridView2.Columns[5].HeaderText = "Interest";
			DataGridView2.Columns[6].HeaderText = "Principal";
			DataGridView2.Columns[7].HeaderText = "Total";
			DataGridView2.Columns[8].HeaderText = "Due Date";
			DataGridView2.Columns[9].HeaderText = "Particular1";
			DataGridView2.Columns[10].HeaderText = "Particular2";
			DataGridView2.ClearSelection();
			DataGridView2.Columns[32].HeaderText = "Interest";
			DataGridView2.Columns[33].HeaderText = "Total Bill";
			DataGridView2.Columns[34].HeaderText = "Arr. Principle";
			DataGridView2.Columns[35].HeaderText = "Arr. Interest";
			DataGridView2.Columns[36].HeaderText = "Arr. Total";
			DataGridView2.Columns[37].HeaderText = "Total Dues";
			int num7 = DataGridView2.RowCount - 1;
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
				int num11 = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[0].Value);
				if (rb7.Checked | rb13.Checked)
				{
					DataGridView2.Rows[num2].Cells[30].Value = 0;
					DataGridView2.Rows[num2].Cells[31].Value = 0;
					DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[DataGridView3.RowCount - 2].Cells[2].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value.ToString().Trim();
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
											DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false)), (object)rb13.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)20, false))
										{
											DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[5].Value, (object)21, false))
										{
											DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										DataGridView2.Rows[num2].Cells[num12 + 27].Value = DataGridView3.Rows[num17].Cells[2].Value.ToString().Trim();
										DataGridView2.Rows[num2].Cells[num12 + 64].Value = DataGridView3.Rows[num17].Cells[11].Value.ToString();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num12].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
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
							DataGridView2.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView2.Rows[num2].Cells[num12 + 64].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb13.Checked)))
						{
							DataGridView2.Rows[num2].Cells[num12 + 27].Value = "Interest";
							DataGridView2.Rows[num2].Cells[num12 + 64].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (num12 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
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
										DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb13.Checked)))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
									{
										DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
									{
										DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									}
								}
								else
								{
									DataGridView2.Rows[num2].Cells[num24 + 38].Value = DataGridView3.Rows[num24].Cells[2].Value.ToString().Trim();
									DataGridView2.Rows[num2].Cells[num24 + 75].Value = DataGridView3.Rows[num24].Cells[11].Value.ToString();
								}
								if (Operators.CompareString(DataGridView4.Rows[num14].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num24].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false)), (object)rb13.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num24].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
											}
										}
									}
									else
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num24 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num14].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num24 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value);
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
						if (rb7.Checked | rb13.Checked)
						{
							int num26 = DataGridView3.RowCount - 3;
							int num27 = 0;
							while (true)
							{
								int num28 = num27;
								num4 = num26;
								if (num28 <= num4)
								{
									if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView2.Rows[num2].Cells[num27 + 11].Value, (object)0, false))))
									{
										DataGridView2.Rows[num2].Cells[num27 + 11].Value = 0;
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
								if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView2.Rows[num2].Cells[num30 + 11].Value, (object)0, false))))
								{
									DataGridView2.Rows[num2].Cells[num30 + 11].Value = 0;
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
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)22, false)), (object)rb13.Checked)))
						{
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num10 = Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num9 = Conversion.Val((object)num9) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value));
							}
						}
						num14++;
					}
				}
				DataGridView2.Rows[num2].Cells[95].Value = Conversion.Val((object)num10);
				DataGridView2.Rows[num2].Cells[96].Value = Conversion.Val((object)num9);
				num10 = 0.0;
				num9 = 0.0;
				num2++;
			}
			int num34 = DataGridView2.RowCount - 1;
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
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num39].Cells[7].Value, DataGridView2.Rows[num2].Cells[2].Value, false))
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
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num46].Cells[8].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num46].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num46].Cells[7].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num46].Cells[10].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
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
				int num48 = DataGridView12.RowCount - 1;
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
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView12.Rows[num49].Cells[9].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView12.Rows[num49].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView12.Rows[num49].Cells[8].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView12.Rows[num49].Cells[0].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView12.Rows[num49].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num36 = Conversions.ToDouble(Operators.AddObject((object)num36, DataGridView12.Rows[num49].Cells[12].Value));
						num37 = Conversions.ToDouble(Operators.AddObject((object)num37, DataGridView12.Rows[num49].Cells[13].Value));
						num44 = Conversions.ToDouble(Operators.AddObject((object)num44, DataGridView12.Rows[num49].Cells[12].Value));
						num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView12.Rows[num49].Cells[13].Value));
					}
					num49++;
				}
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "12", false) == 0)
				{
					int num11 = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[0].Value);
					double num51 = 0.0;
					double num52 = 0.0;
					int num53 = DataGridView4.RowCount - 1;
					int num14 = 0;
					while (true)
					{
						int num54 = num14;
						num4 = num53;
						if (num54 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[8].Value, (object)num11, false), Operators.CompareObjectEqual(DataGridView4.Rows[num14].Cells[26].Value, (object)Conversion.Val(txtHeadNo.Text.Trim()), false))))
						{
							num51 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[14].Value)) * (0.0 - Conversion.Val(txtPercentage.Text.Trim())) / 100.0, 0);
							num52 = Conversions.ToDouble(NewLateBinding.LateGet((object)null, typeof(Math), "Round", new object[2]
							{
								Operators.SubtractObject(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[32].Value, DataGridView2.Rows[num2].Cells[33].Value), (object)(num42 + num41 + num37 + num36)), (object)num51),
								0
							}, (string[])null, (Type[])null, (bool[])null));
							text = "To avail " + txtPercentage.Text.Trim() + "% discount of Rs." + Conversions.ToString(Conversion.Val((object)num51)) + " Please pay Rs." + Conversions.ToString(Conversion.Val((object)num52)) + " before " + mtxtdisdate.Text + ".";
							DataGridView2.Rows[num2].Cells[7].Value = text;
							text = "";
						}
						num14++;
					}
				}
				DataGridView2.Rows[num2].Cells[34].Value = Math.Round(num43, 2);
				DataGridView2.Rows[num2].Cells[35].Value = Math.Round(num44, 2);
				DataGridView2.Rows[num2].Cells[36].Value = Math.Round(num42 + num41 + num37 + num36, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[36].Value = 0;
				}
				if (rb12.Checked)
				{
					DataGridView2.Rows[num2].Cells[70].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[32].Value, DataGridView2.Rows[num2].Cells[33].Value), DataGridView2.Rows[num2].Cells[36].Value).ToString());
				}
				else
				{
					DataGridView2.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[32].Value, DataGridView2.Rows[num2].Cells[33].Value), DataGridView2.Rows[num2].Cells[36].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView2.Rows[num2].Cells[37].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num43 + num44));
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[37].Value = Operators.AddObject(Operators.NegateObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num43 + num44));
				}
				num2++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		if (!rb8.Checked)
		{
			if (rb9.Checked | rb12.Checked | rb13.Checked | rb14.Checked)
			{
				GetFillGridContact();
			}
			else
			{
				GetFillGrid();
			}
			GetFillGridReeceipt();
			if (rb9.Checked | rb12.Checked | rb13.Checked | rb14.Checked)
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
				foreach (DataGridViewRow item in (IEnumerable)DataGridView2.Rows)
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
				foreach (DataGridViewRow item2 in (IEnumerable)DataGridView2.Rows)
				{
					dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item2.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C74"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["H22"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K1"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K2"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K3"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K4"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K5"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K6"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K7"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K8"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K9"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K10"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K11"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K12"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K13"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K14"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K15"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K16"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K17"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K18"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K19"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K20"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K21"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K22"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["K23"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item2.Cells["C41"].Value));
				}
			}
		}
		if (rb8.Checked)
		{
			GetFillGridGSTLIMIT();
			GetFillGridReeceipt();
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
			foreach (DataGridViewRow item3 in (IEnumerable)DataGridView2.Rows)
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
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14Head();
			}
			if (rb5.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadNew1();
			}
			if (rb6.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew3();
			}
			if (rb12.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8Mar();
			}
			if (rb13.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew10();
			}
			if (rb10.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew11();
			}
			if (rb14.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew12();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "1", false) == 0)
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
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew9();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "10", false) == 0)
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
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "7", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew807();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew811();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "12", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR12();
				}
			}
			else if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8();
			}
		}
		else
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)((Operators.CompareString(cmbNewPage.Text.Trim(), "No", false) != 0) ? ((object)new CReportBillHalfPageWithReceiptPBSR()) : ((object)new CReportBillHalfPageWithReceiptSR()));
			}
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadSR();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "8", false) == 0)
			{
				if (rb5.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadNew1SR08();
				}
			}
			else if (rb5.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadNew1SR();
			}
			if (rb6.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew3SR();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "5", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR05();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "6", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR06();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "12", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR12();
				}
			}
			else if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR();
			}
			if (rb12.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8Mar();
			}
			if (rb13.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew10();
			}
			if (rb10.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew11SR();
			}
			if (rb14.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew12();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "1", false) == 0)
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
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew9();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "10", false) == 0)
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
		}
		lblDateFrom.Text = mtxtDateFrom.Text;
		lblDateTo.Text = mtxtDateTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "11", false) == 0 && rb9.Checked)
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
		val.SetParameterValue("t1", (object)DataGridView6.Rows[0].Cells[2].Value.ToString().Trim());
		val.SetParameterValue("t2", (object)DataGridView6.Rows[0].Cells[18].Value.ToString().Trim());
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb12.Checked)
			{
				val.SetParameterValue("t3", (object)("ईम\u0947ल आयड\u0940: " + DataGridView6.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "5", false) == 0)
			{
				val.SetParameterValue("t3", (object)("E-mail ID " + DataGridView6.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t3", (object)("email Id: " + DataGridView6.Rows[0].Cells[23].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t3", (object)"");
		}
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb12.Checked)
			{
				val.SetParameterValue("t4", (object)("स\u0902पर\u094dक क\u094dर.: " + DataGridView6.Rows[0].Cells[24].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView6.Rows[0].Cells[24].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t4", (object)"");
		}
		val.SetParameterValue("t5", (object)DataGridView6.Rows[0].Cells[11].Value.ToString().Trim());
		val.SetParameterValue("t6", (object)DataGridView6.Rows[0].Cells[13].Value.ToString().Trim());
		val.SetParameterValue("t7", (object)DataGridView6.Rows[0].Cells[14].Value.ToString().Trim());
		val.SetParameterValue("t8", (object)DataGridView6.Rows[0].Cells[26].Value.ToString().Trim());
		val.SetParameterValue("t9", (object)DataGridView6.Rows[0].Cells[27].Value.ToString().Trim());
		val.SetParameterValue("t10", (object)txtBillHeading.Text.Trim());
		if (rb7.Checked | rb8.Checked | rb13.Checked)
		{
			val.SetParameterValue("t11", (object)txtPBillNo.Text);
		}
		else
		{
			val.SetParameterValue("t11", (object)cmbArrearsBifurcation.Text.Trim());
		}
		val.SetParameterValue("t12", (object)cmbArrears.Text.Trim());
		val.SetParameterValue("t13", (object)DataGridView6.Rows[0].Cells[28].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView6.Rows[0].Cells[29].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView6.Rows[0].Cells[30].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView6.Rows[0].Cells[31].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView6.Rows[0].Cells[33].Value.ToString().Trim());
		val.SetParameterValue("PrintSign", (object)cmbSign.Text.Trim());
		val.SetParameterValue("Signpath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "SIGN.JPG"));
		if (rb14.Checked)
		{
			val.SetParameterValue("PrintColRec", (object)cmbNewPage.Text.Trim());
		}
		if (chkPANNo.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[19].Value)))
			{
				val.SetParameterValue("t19", (object)"");
			}
			else
			{
				val.SetParameterValue("t19", (object)("PAN No.: " + DataGridView6.Rows[0].Cells[19].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t19", (object)"");
		}
		if (chkServiceTax.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[21].Value)))
			{
				val.SetParameterValue("t20", (object)"");
			}
			else
			{
				val.SetParameterValue("t20", (object)("GSTIN: " + DataGridView6.Rows[0].Cells[21].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t20", (object)"");
		}
		if (rb5.Checked | rb6.Checked | rb7.Checked | rb8.Checked | rb9.Checked | rb12.Checked | rb13.Checked | rb10.Checked | rb14.Checked)
		{
			val.SetParameterValue("t21", (object)DataGridView6.Rows[0].Cells[34].Value.ToString().Trim());
			val.SetParameterValue("t22", (object)DataGridView6.Rows[0].Cells[35].Value.ToString().Trim());
			val.SetParameterValue("t23", (object)DataGridView6.Rows[0].Cells[36].Value.ToString().Trim());
			val.SetParameterValue("t24", (object)DataGridView6.Rows[0].Cells[37].Value.ToString().Trim());
			val.SetParameterValue("t25", (object)DataGridView6.Rows[0].Cells[38].Value.ToString().Trim());
			val.SetParameterValue("t26", (object)DataGridView6.Rows[0].Cells[39].Value.ToString().Trim());
			val.SetParameterValue("t27", (object)DataGridView6.Rows[0].Cells[79].Value.ToString().Trim());
			val.SetParameterValue("t28", (object)DataGridView6.Rows[0].Cells[77].Value.ToString().Trim());
			val.SetParameterValue("tbold7", (object)DataGridView6.Rows[0].Cells[47].Value.ToString().Trim());
			val.SetParameterValue("tbold8", (object)DataGridView6.Rows[0].Cells[48].Value.ToString().Trim());
			val.SetParameterValue("tbold9", (object)DataGridView6.Rows[0].Cells[49].Value.ToString().Trim());
			val.SetParameterValue("tbold10", (object)DataGridView6.Rows[0].Cells[50].Value.ToString().Trim());
			val.SetParameterValue("tbold11", (object)DataGridView6.Rows[0].Cells[51].Value.ToString().Trim());
			val.SetParameterValue("tbold12", (object)DataGridView6.Rows[0].Cells[52].Value.ToString().Trim());
			val.SetParameterValue("printbreceipt", (object)cmbshowblankreceipt.Text.Trim());
			if (rb6.Checked)
			{
				val.SetParameterValue("ReceiptName", (object)txtPrintReceiptName.Text.Trim());
			}
		}
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
		if (rb5.Checked | rb6.Checked | rb7.Checked | rb9.Checked | rb12.Checked | rb13.Checked)
		{
			if (rb12.Checked)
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
		if (rb3.Checked | rb5.Checked | rb6.Checked | rb7.Checked | rb8.Checked | rb9.Checked | rb12.Checked | rb13.Checked | rb10.Checked | rb14.Checked)
		{
			val.SetParameterValue("tbold1", (object)DataGridView6.Rows[0].Cells[40].Value.ToString().Trim());
			val.SetParameterValue("tbold2", (object)DataGridView6.Rows[0].Cells[41].Value.ToString().Trim());
			val.SetParameterValue("tbold3", (object)DataGridView6.Rows[0].Cells[42].Value.ToString().Trim());
			val.SetParameterValue("tbold4", (object)DataGridView6.Rows[0].Cells[43].Value.ToString().Trim());
			val.SetParameterValue("tbold5", (object)DataGridView6.Rows[0].Cells[44].Value.ToString().Trim());
			val.SetParameterValue("tbold6", (object)DataGridView6.Rows[0].Cells[45].Value.ToString().Trim());
		}
		if (rb4.Checked)
		{
			val.SetParameterValue("PB", (object)"Y");
		}
		if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Dr.Note No.");
		}
		if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Cr.Note No.");
		}
		if (!rb3.Checked && !rb4.Checked && !rb12.Checked)
		{
			if (!rb9.Checked)
			{
				val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
				val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
			{
				val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
				val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
				if (chkName2.Checked)
				{
					val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode2.jpg"));
				}
			}
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.recdateRangeFrom = Constant.socFYSTART.ToString();
		Constant.recdateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999999;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
	}

	private void rb9_Click(object sender, EventArgs e)
	{
		Constant.recdateRangeFrom = Constant.socFYSTART.ToString();
		Constant.recdateRangeto = Constant.socFYEND.ToString();
	}

	private void rb10_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigPeriodRange.ShowDialog();
		if (MyProject.Forms.frmDigPeriodRange.DialogResult == DialogResult.OK)
		{
			Constant.recdateRangeFrom = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
			Constant.recdateRangeto = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text.Length < 10)
			{
				Constant.recdateRangeFrom = Constant.socFYSTART.ToString();
			}
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text.Length < 10)
			{
				Constant.recdateRangeto = Constant.socFYEND.ToString();
			}
			Constant.recdateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.recdateRangeFrom);
			Constant.recdateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.recdateRangeto);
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
			mtxtRecDateFrom.Focus();
		}
	}

	private void mtxtDateTo_Validated(object sender, EventArgs e)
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
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			Constant.SearchStr = txtMemCodeFrom.Text;
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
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
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			Constant.SearchStr = txtMemCodeTo.Text;
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		Constant.SearchStr = txtMemCodeFrom.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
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
		Constant.SearchStr = txtMemCodeTo.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			mtxtDateFrom.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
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

	private void mtxtRecDateTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbZero.Focus();
		}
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

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbZero_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbBldg.Focus();
		}
	}

	private void cmbBldg_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbArrears.Focus();
		}
	}

	private void cmbArrears_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbArrearsBifurcation.Focus();
		}
	}

	private void cmbArrearsBifurcation_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtBillHeading.Focus();
		}
	}

	private void txtBillHeading_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbNewPage.Focus();
		}
	}

	private void cmbNewPage_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void btnPdfFile_Click(object sender, EventArgs e)
	{
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.SocMemId, SocMember.SocAccountMainId, SocMember.MemCode, SocMember.MemEmail FROM SocMember WHERE (((SocMember.MemCode)>='" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocMember.MemCode)<='" + Constant.MemberCodeRangeto.Trim() + "')) ORDER BY SocMember.MemCode", selectConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView11.DataSource = dataTable;
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.AllowUserToAddRows = false;
		DataTable dataTable2 = new DataTable();
		checked
		{
			if (!rb8.Checked)
			{
				if (rb9.Checked | rb12.Checked | rb13.Checked | rb14.Checked)
				{
					GetFillGridContact();
				}
				else
				{
					GetFillGrid();
				}
				GetFillGridReeceipt();
				if (rb9.Checked | rb12.Checked | rb13.Checked | rb14.Checked)
				{
					DataGridView10.ReadOnly = true;
					DataGridView10.RowHeadersVisible = false;
					DataGridView10.AllowUserToAddRows = false;
					DataGridView10.RowCount = 0;
					DataGridView10.ColumnCount = 110;
					DataGridView10.Columns[0].Name = "C1";
					DataGridView10.Columns[1].Name = "C2";
					DataGridView10.Columns[2].Name = "C3";
					DataGridView10.Columns[3].Name = "C4";
					DataGridView10.Columns[4].Name = "C5";
					DataGridView10.Columns[5].Name = "C6";
					DataGridView10.Columns[6].Name = "C7";
					DataGridView10.Columns[7].Name = "C8";
					DataGridView10.Columns[8].Name = "C9";
					DataGridView10.Columns[9].Name = "C10";
					DataGridView10.Columns[10].Name = "C11";
					DataGridView10.Columns[11].Name = "C12";
					DataGridView10.Columns[12].Name = "C13";
					DataGridView10.Columns[13].Name = "C14";
					DataGridView10.Columns[14].Name = "C15";
					DataGridView10.Columns[15].Name = "C16";
					DataGridView10.Columns[16].Name = "C17";
					DataGridView10.Columns[17].Name = "C18";
					DataGridView10.Columns[18].Name = "C19";
					DataGridView10.Columns[19].Name = "C20";
					DataGridView10.Columns[20].Name = "C21";
					DataGridView10.Columns[21].Name = "C22";
					DataGridView10.Columns[22].Name = "C23";
					DataGridView10.Columns[23].Name = "C24";
					DataGridView10.Columns[24].Name = "C25";
					DataGridView10.Columns[25].Name = "C26";
					DataGridView10.Columns[26].Name = "C27";
					DataGridView10.Columns[27].Name = "C28";
					DataGridView10.Columns[28].Name = "C29";
					DataGridView10.Columns[29].Name = "C30";
					DataGridView10.Columns[30].Name = "C31";
					DataGridView10.Columns[31].Name = "C32";
					DataGridView10.Columns[32].Name = "C33";
					DataGridView10.Columns[33].Name = "C34";
					DataGridView10.Columns[34].Name = "C35";
					DataGridView10.Columns[35].Name = "C36";
					DataGridView10.Columns[36].Name = "C37";
					DataGridView10.Columns[37].Name = "C38";
					DataGridView10.Columns[38].Name = "H1";
					DataGridView10.Columns[39].Name = "H2";
					DataGridView10.Columns[40].Name = "H3";
					DataGridView10.Columns[41].Name = "H4";
					DataGridView10.Columns[42].Name = "H5";
					DataGridView10.Columns[43].Name = "H6";
					DataGridView10.Columns[44].Name = "H7";
					DataGridView10.Columns[45].Name = "H8";
					DataGridView10.Columns[46].Name = "H9";
					DataGridView10.Columns[47].Name = "H10";
					DataGridView10.Columns[48].Name = "H11";
					DataGridView10.Columns[49].Name = "H12";
					DataGridView10.Columns[50].Name = "H13";
					DataGridView10.Columns[51].Name = "H14";
					DataGridView10.Columns[52].Name = "H15";
					DataGridView10.Columns[53].Name = "H16";
					DataGridView10.Columns[54].Name = "H17";
					DataGridView10.Columns[55].Name = "H18";
					DataGridView10.Columns[56].Name = "H19";
					DataGridView10.Columns[57].Name = "H20";
					DataGridView10.Columns[58].Name = "H21";
					DataGridView10.Columns[59].Name = "C60";
					DataGridView10.Columns[60].Name = "C61";
					DataGridView10.Columns[61].Name = "C62";
					DataGridView10.Columns[62].Name = "C63";
					DataGridView10.Columns[63].Name = "C64";
					DataGridView10.Columns[64].Name = "C65";
					DataGridView10.Columns[65].Name = "C66";
					DataGridView10.Columns[66].Name = "C67";
					DataGridView10.Columns[67].Name = "C68";
					DataGridView10.Columns[68].Name = "C69";
					DataGridView10.Columns[69].Name = "C70";
					DataGridView10.Columns[70].Name = "C71";
					DataGridView10.Columns[71].Name = "C72";
					DataGridView10.Columns[72].Name = "C73";
					DataGridView10.Columns[73].Name = "C74";
					DataGridView10.Columns[74].Name = "H22";
					DataGridView10.Columns[75].Name = "K1";
					DataGridView10.Columns[76].Name = "K2";
					DataGridView10.Columns[77].Name = "K3";
					DataGridView10.Columns[78].Name = "K4";
					DataGridView10.Columns[79].Name = "K5";
					DataGridView10.Columns[80].Name = "K6";
					DataGridView10.Columns[81].Name = "K7";
					DataGridView10.Columns[82].Name = "K8";
					DataGridView10.Columns[83].Name = "K9";
					DataGridView10.Columns[84].Name = "K10";
					DataGridView10.Columns[85].Name = "K11";
					DataGridView10.Columns[86].Name = "K12";
					DataGridView10.Columns[87].Name = "K13";
					DataGridView10.Columns[88].Name = "K14";
					DataGridView10.Columns[89].Name = "K15";
					DataGridView10.Columns[90].Name = "K16";
					DataGridView10.Columns[91].Name = "K17";
					DataGridView10.Columns[92].Name = "K18";
					DataGridView10.Columns[93].Name = "K19";
					DataGridView10.Columns[94].Name = "K20";
					DataGridView10.Columns[95].Name = "K21";
					DataGridView10.Columns[96].Name = "K22";
					DataGridView10.Columns[97].Name = "K23";
					DataGridView10.Columns[98].Name = "C39";
					DataGridView10.Columns[99].Name = "C40";
					DataGridView10.Columns[100].Name = "C41";
					DataGridView10.Columns[101].Name = "K24";
					DataGridView10.Columns[102].Name = "K25";
					DataGridView10.Columns[103].Name = "K26";
					DataGridView10.Columns[104].Name = "K27";
					DataGridView10.Columns[105].Name = "K28";
					DataGridView10.Columns[106].Name = "K29";
					DataGridView10.Columns[107].Name = "K30";
					DataGridView10.Columns[108].Name = "K31";
					DataGridView10.Columns[109].Name = "K32";
				}
				else
				{
					DataGridView10.ReadOnly = true;
					DataGridView10.RowHeadersVisible = false;
					DataGridView10.AllowUserToAddRows = false;
					DataGridView10.RowCount = 0;
					DataGridView10.ColumnCount = 101;
					DataGridView10.Columns[0].Name = "C1";
					DataGridView10.Columns[1].Name = "C2";
					DataGridView10.Columns[2].Name = "C3";
					DataGridView10.Columns[3].Name = "C4";
					DataGridView10.Columns[4].Name = "C5";
					DataGridView10.Columns[5].Name = "C6";
					DataGridView10.Columns[6].Name = "C7";
					DataGridView10.Columns[7].Name = "C8";
					DataGridView10.Columns[8].Name = "C9";
					DataGridView10.Columns[9].Name = "C10";
					DataGridView10.Columns[10].Name = "C11";
					DataGridView10.Columns[11].Name = "C12";
					DataGridView10.Columns[12].Name = "C13";
					DataGridView10.Columns[13].Name = "C14";
					DataGridView10.Columns[14].Name = "C15";
					DataGridView10.Columns[15].Name = "C16";
					DataGridView10.Columns[16].Name = "C17";
					DataGridView10.Columns[17].Name = "C18";
					DataGridView10.Columns[18].Name = "C19";
					DataGridView10.Columns[19].Name = "C20";
					DataGridView10.Columns[20].Name = "C21";
					DataGridView10.Columns[21].Name = "C22";
					DataGridView10.Columns[22].Name = "C23";
					DataGridView10.Columns[23].Name = "C24";
					DataGridView10.Columns[24].Name = "C25";
					DataGridView10.Columns[25].Name = "C26";
					DataGridView10.Columns[26].Name = "C27";
					DataGridView10.Columns[27].Name = "C28";
					DataGridView10.Columns[28].Name = "C29";
					DataGridView10.Columns[29].Name = "C30";
					DataGridView10.Columns[30].Name = "C31";
					DataGridView10.Columns[31].Name = "C32";
					DataGridView10.Columns[32].Name = "C33";
					DataGridView10.Columns[33].Name = "C34";
					DataGridView10.Columns[34].Name = "C35";
					DataGridView10.Columns[35].Name = "C36";
					DataGridView10.Columns[36].Name = "C37";
					DataGridView10.Columns[37].Name = "C38";
					DataGridView10.Columns[38].Name = "H1";
					DataGridView10.Columns[39].Name = "H2";
					DataGridView10.Columns[40].Name = "H3";
					DataGridView10.Columns[41].Name = "H4";
					DataGridView10.Columns[42].Name = "H5";
					DataGridView10.Columns[43].Name = "H6";
					DataGridView10.Columns[44].Name = "H7";
					DataGridView10.Columns[45].Name = "H8";
					DataGridView10.Columns[46].Name = "H9";
					DataGridView10.Columns[47].Name = "H10";
					DataGridView10.Columns[48].Name = "H11";
					DataGridView10.Columns[49].Name = "H12";
					DataGridView10.Columns[50].Name = "H13";
					DataGridView10.Columns[51].Name = "H14";
					DataGridView10.Columns[52].Name = "H15";
					DataGridView10.Columns[53].Name = "H16";
					DataGridView10.Columns[54].Name = "H17";
					DataGridView10.Columns[55].Name = "H18";
					DataGridView10.Columns[56].Name = "H19";
					DataGridView10.Columns[57].Name = "H20";
					DataGridView10.Columns[58].Name = "H21";
					DataGridView10.Columns[59].Name = "C60";
					DataGridView10.Columns[60].Name = "C61";
					DataGridView10.Columns[61].Name = "C62";
					DataGridView10.Columns[62].Name = "C63";
					DataGridView10.Columns[63].Name = "C64";
					DataGridView10.Columns[64].Name = "C65";
					DataGridView10.Columns[65].Name = "C66";
					DataGridView10.Columns[66].Name = "C67";
					DataGridView10.Columns[67].Name = "C68";
					DataGridView10.Columns[68].Name = "C69";
					DataGridView10.Columns[69].Name = "C70";
					DataGridView10.Columns[70].Name = "C71";
					DataGridView10.Columns[71].Name = "C72";
					DataGridView10.Columns[72].Name = "C73";
					DataGridView10.Columns[73].Name = "C74";
					DataGridView10.Columns[74].Name = "H22";
					DataGridView10.Columns[75].Name = "K1";
					DataGridView10.Columns[76].Name = "K2";
					DataGridView10.Columns[77].Name = "K3";
					DataGridView10.Columns[78].Name = "K4";
					DataGridView10.Columns[79].Name = "K5";
					DataGridView10.Columns[80].Name = "K6";
					DataGridView10.Columns[81].Name = "K7";
					DataGridView10.Columns[82].Name = "K8";
					DataGridView10.Columns[83].Name = "K9";
					DataGridView10.Columns[84].Name = "K10";
					DataGridView10.Columns[85].Name = "K11";
					DataGridView10.Columns[86].Name = "K12";
					DataGridView10.Columns[87].Name = "K13";
					DataGridView10.Columns[88].Name = "K14";
					DataGridView10.Columns[89].Name = "K15";
					DataGridView10.Columns[90].Name = "K16";
					DataGridView10.Columns[91].Name = "K17";
					DataGridView10.Columns[92].Name = "K18";
					DataGridView10.Columns[93].Name = "K19";
					DataGridView10.Columns[94].Name = "K20";
					DataGridView10.Columns[95].Name = "K21";
					DataGridView10.Columns[96].Name = "K22";
					DataGridView10.Columns[97].Name = "K23";
					DataGridView10.Columns[98].Name = "C39";
					DataGridView10.Columns[99].Name = "C40";
					DataGridView10.Columns[100].Name = "C41";
					DataGridView10.ClearSelection();
				}
				int num = DataGridView11.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int num5 = DataGridView2.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView11.Rows[num2].Cells[2].Value.ToString().Trim(), DataGridView2.Rows[num6].Cells[2].Value.ToString().Trim(), false) == 0)
						{
							DataGridView10.Rows.Add();
							int num8 = DataGridView10.ColumnCount - 1;
							int num9 = 0;
							while (true)
							{
								int num10 = num9;
								num4 = num8;
								if (num10 > num4)
								{
									break;
								}
								DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[num9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num6].Cells[num9].Value);
								num9++;
							}
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("/", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("\\", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("*", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace(":", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("?", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("<", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace(">", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("|", "__");
						}
						num6++;
					}
					if (DataGridView10.RowCount > 0)
					{
						PrintBill();
					}
					DataGridView10.RowCount = 0;
					pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView11.RowCount + 1) * 100.0);
					num2++;
				}
			}
			if (rb8.Checked)
			{
				GetFillGridGSTLIMIT();
				GetFillGridReeceipt();
				DataGridView10.ReadOnly = true;
				DataGridView10.RowHeadersVisible = false;
				DataGridView10.AllowUserToAddRows = false;
				DataGridView10.RowCount = 0;
				DataGridView10.ColumnCount = 108;
				DataGridView10.Columns[0].Name = "C1";
				DataGridView10.Columns[1].Name = "C2";
				DataGridView10.Columns[2].Name = "C3";
				DataGridView10.Columns[3].Name = "C4";
				DataGridView10.Columns[4].Name = "C5";
				DataGridView10.Columns[5].Name = "C6";
				DataGridView10.Columns[6].Name = "C7";
				DataGridView10.Columns[7].Name = "C8";
				DataGridView10.Columns[8].Name = "C9";
				DataGridView10.Columns[9].Name = "C10";
				DataGridView10.Columns[10].Name = "C11";
				DataGridView10.Columns[11].Name = "C12";
				DataGridView10.Columns[12].Name = "C13";
				DataGridView10.Columns[13].Name = "C14";
				DataGridView10.Columns[14].Name = "C15";
				DataGridView10.Columns[15].Name = "C16";
				DataGridView10.Columns[16].Name = "C17";
				DataGridView10.Columns[17].Name = "C18";
				DataGridView10.Columns[18].Name = "C19";
				DataGridView10.Columns[19].Name = "C20";
				DataGridView10.Columns[20].Name = "C21";
				DataGridView10.Columns[21].Name = "C22";
				DataGridView10.Columns[22].Name = "C23";
				DataGridView10.Columns[23].Name = "C24";
				DataGridView10.Columns[24].Name = "C25";
				DataGridView10.Columns[25].Name = "C26";
				DataGridView10.Columns[26].Name = "C27";
				DataGridView10.Columns[27].Name = "C28";
				DataGridView10.Columns[28].Name = "C29";
				DataGridView10.Columns[29].Name = "C30";
				DataGridView10.Columns[30].Name = "C31";
				DataGridView10.Columns[31].Name = "C32";
				DataGridView10.Columns[32].Name = "C33";
				DataGridView10.Columns[33].Name = "C34";
				DataGridView10.Columns[34].Name = "C35";
				DataGridView10.Columns[35].Name = "C36";
				DataGridView10.Columns[36].Name = "C37";
				DataGridView10.Columns[37].Name = "C38";
				DataGridView10.Columns[38].Name = "C39";
				DataGridView10.Columns[39].Name = "C40";
				DataGridView10.Columns[40].Name = "C41";
				DataGridView10.Columns[42].Name = "H1";
				DataGridView10.Columns[43].Name = "H2";
				DataGridView10.Columns[44].Name = "H3";
				DataGridView10.Columns[45].Name = "H4";
				DataGridView10.Columns[46].Name = "H5";
				DataGridView10.Columns[47].Name = "H6";
				DataGridView10.Columns[48].Name = "H7";
				DataGridView10.Columns[49].Name = "H8";
				DataGridView10.Columns[50].Name = "H9";
				DataGridView10.Columns[51].Name = "H10";
				DataGridView10.Columns[52].Name = "H11";
				DataGridView10.Columns[53].Name = "H12";
				DataGridView10.Columns[54].Name = "H13";
				DataGridView10.Columns[55].Name = "H14";
				DataGridView10.Columns[56].Name = "H15";
				DataGridView10.Columns[57].Name = "H16";
				DataGridView10.Columns[58].Name = "H17";
				DataGridView10.Columns[59].Name = "H18";
				DataGridView10.Columns[60].Name = "H19";
				DataGridView10.Columns[61].Name = "H20";
				DataGridView10.Columns[62].Name = "H21";
				DataGridView10.Columns[63].Name = "H22";
				DataGridView10.Columns[64].Name = "H23";
				DataGridView10.Columns[65].Name = "H24";
				DataGridView10.Columns[66].Name = "H25";
				DataGridView10.Columns[67].Name = "C60";
				DataGridView10.Columns[68].Name = "C61";
				DataGridView10.Columns[69].Name = "C62";
				DataGridView10.Columns[70].Name = "C63";
				DataGridView10.Columns[71].Name = "C64";
				DataGridView10.Columns[72].Name = "C65";
				DataGridView10.Columns[73].Name = "C66";
				DataGridView10.Columns[74].Name = "C67";
				DataGridView10.Columns[75].Name = "C68";
				DataGridView10.Columns[76].Name = "C69";
				DataGridView10.Columns[77].Name = "C70";
				DataGridView10.Columns[78].Name = "C71";
				DataGridView10.Columns[79].Name = "C72";
				DataGridView10.Columns[80].Name = "C73";
				DataGridView10.Columns[81].Name = "C74";
				DataGridView10.Columns[82].Name = "C42";
				DataGridView10.Columns[83].Name = "C43";
				DataGridView10.Columns[84].Name = "K1";
				DataGridView10.Columns[85].Name = "K2";
				DataGridView10.Columns[86].Name = "K3";
				DataGridView10.Columns[87].Name = "K4";
				DataGridView10.Columns[88].Name = "K5";
				DataGridView10.Columns[89].Name = "K6";
				DataGridView10.Columns[90].Name = "K7";
				DataGridView10.Columns[91].Name = "K8";
				DataGridView10.Columns[92].Name = "K9";
				DataGridView10.Columns[93].Name = "K10";
				DataGridView10.Columns[94].Name = "K11";
				DataGridView10.Columns[95].Name = "K12";
				DataGridView10.Columns[96].Name = "K13";
				DataGridView10.Columns[97].Name = "K14";
				DataGridView10.Columns[98].Name = "K15";
				DataGridView10.Columns[99].Name = "K16";
				DataGridView10.Columns[100].Name = "K17";
				DataGridView10.Columns[101].Name = "K18";
				DataGridView10.Columns[102].Name = "K19";
				DataGridView10.Columns[103].Name = "K20";
				DataGridView10.Columns[104].Name = "K21";
				DataGridView10.Columns[105].Name = "K22";
				DataGridView10.Columns[106].Name = "K23";
				DataGridView10.Columns[107].Name = "K24";
				DataGridView10.ClearSelection();
				int num11 = DataGridView11.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					int num14 = DataGridView2.RowCount - 1;
					int num15 = 0;
					while (true)
					{
						int num16 = num15;
						num4 = num14;
						if (num16 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView11.Rows[num12].Cells[2].Value.ToString().Trim(), DataGridView2.Rows[num15].Cells[2].Value.ToString().Trim(), false) == 0)
						{
							DataGridView10.Rows.Add();
							int num17 = 0;
							int num18;
							do
							{
								DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[num17].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num15].Cells[num17].Value);
								num17++;
								num18 = num17;
								num4 = 107;
							}
							while (num18 <= num4);
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("/", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("\\", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("*", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace(":", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("?", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("<", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace(">", "__");
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value.ToString().Replace("|", "__");
						}
						num15++;
					}
					if (DataGridView10.RowCount > 0)
					{
						PrintBill();
					}
					DataGridView10.RowCount = 0;
					pb1.Value = (int)Math.Round((double)num12 / (double)(DataGridView11.RowCount + 1) * 100.0);
					num12++;
				}
			}
			Close();
		}
	}

	public DataSet PrintBill()
	{
		//IL_57d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_56d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_56d8: Expected O, but got Unknown
		//IL_56d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_56df: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		if (!rb8.Checked)
		{
			if (rb9.Checked | rb12.Checked | rb13.Checked | rb14.Checked)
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
				foreach (DataGridViewRow item in (IEnumerable)DataGridView10.Rows)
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
				foreach (DataGridViewRow item2 in (IEnumerable)DataGridView10.Rows)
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
			foreach (DataGridViewRow item3 in (IEnumerable)DataGridView10.Rows)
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
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14Head();
			}
			if (rb5.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadNew1();
			}
			if (rb6.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew3();
			}
			if (rb12.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8Mar();
			}
			if (rb13.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew10();
			}
			if (rb10.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew11();
			}
			if (rb14.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew12();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "1", false) == 0)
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
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew9();
				}
			}
			else if (rb8.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew6();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "7", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew807();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew811();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "12", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR12();
				}
			}
			else if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8();
			}
		}
		else
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)((Operators.CompareString(cmbNewPage.Text.Trim(), "No", false) != 0) ? ((object)new CReportBillHalfPageWithReceiptPBSR()) : ((object)new CReportBillHalfPageWithReceiptSR()));
			}
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadSR();
			}
			if (rb5.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt14HeadNew1SR();
			}
			if (rb6.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew3SR();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "5", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR05();
				}
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "12", false) == 0)
			{
				if (rb9.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR12();
				}
			}
			else if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR();
			}
			if (rb12.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew8SR();
			}
			if (rb13.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew10();
			}
			if (rb10.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew11SR();
			}
			if (rb14.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew12();
			}
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "1", false) == 0)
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
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "3", false) == 0)
			{
				if (rb8.Checked)
				{
					val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew9();
				}
			}
			else if (rb8.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPageWithReceipt21HeadNew6();
			}
		}
		lblDateFrom.Text = mtxtDateFrom.Text;
		lblDateTo.Text = mtxtDateTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "11", false) == 0 && rb9.Checked)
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
		val.SetParameterValue("t1", (object)DataGridView6.Rows[0].Cells[2].Value.ToString().Trim());
		val.SetParameterValue("t2", (object)DataGridView6.Rows[0].Cells[18].Value.ToString().Trim());
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb12.Checked)
			{
				val.SetParameterValue("t3", (object)("ईम\u0947ल आयड\u0940: " + DataGridView6.Rows[0].Cells[23].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t3", (object)("email Id: " + DataGridView6.Rows[0].Cells[23].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t3", (object)"");
		}
		if (Operators.CompareString(DataGridView6.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
		{
			if (rb12.Checked)
			{
				val.SetParameterValue("t4", (object)("स\u0902पर\u094dक क\u094dर.: " + DataGridView6.Rows[0].Cells[24].Value.ToString().Trim()));
			}
			else
			{
				val.SetParameterValue("t4", (object)("Tel.No.: " + DataGridView6.Rows[0].Cells[24].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t4", (object)"");
		}
		val.SetParameterValue("t5", (object)DataGridView6.Rows[0].Cells[11].Value.ToString().Trim());
		val.SetParameterValue("t6", (object)DataGridView6.Rows[0].Cells[13].Value.ToString().Trim());
		val.SetParameterValue("t7", (object)DataGridView6.Rows[0].Cells[14].Value.ToString().Trim());
		val.SetParameterValue("t8", (object)DataGridView6.Rows[0].Cells[26].Value.ToString().Trim());
		val.SetParameterValue("t9", (object)DataGridView6.Rows[0].Cells[27].Value.ToString().Trim());
		val.SetParameterValue("t10", (object)txtBillHeading.Text.Trim());
		if (rb7.Checked | rb8.Checked | rb13.Checked)
		{
			val.SetParameterValue("t11", (object)txtPBillNo.Text);
		}
		else
		{
			val.SetParameterValue("t11", (object)cmbArrearsBifurcation.Text.Trim());
		}
		val.SetParameterValue("t12", (object)cmbArrears.Text.Trim());
		val.SetParameterValue("t13", (object)DataGridView6.Rows[0].Cells[28].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView6.Rows[0].Cells[29].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView6.Rows[0].Cells[30].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView6.Rows[0].Cells[31].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView6.Rows[0].Cells[33].Value.ToString().Trim());
		val.SetParameterValue("PrintSign", (object)cmbSign.Text.Trim());
		val.SetParameterValue("Signpath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "SIGN.JPG"));
		if (rb14.Checked)
		{
			val.SetParameterValue("PrintColRec", (object)cmbNewPage.Text.Trim());
		}
		if (chkPANNo.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[19].Value)))
			{
				val.SetParameterValue("t19", (object)"");
			}
			else
			{
				val.SetParameterValue("t19", (object)("PAN No.: " + DataGridView6.Rows[0].Cells[19].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t19", (object)"");
		}
		if (chkServiceTax.Checked)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[21].Value)))
			{
				val.SetParameterValue("t20", (object)"");
			}
			else
			{
				val.SetParameterValue("t20", (object)("GSTIN: " + DataGridView6.Rows[0].Cells[21].Value.ToString().Trim()));
			}
		}
		else
		{
			val.SetParameterValue("t20", (object)"");
		}
		if (rb5.Checked | rb6.Checked | rb7.Checked | rb8.Checked | rb9.Checked | rb12.Checked | rb13.Checked | rb10.Checked | rb14.Checked)
		{
			val.SetParameterValue("t21", (object)DataGridView6.Rows[0].Cells[34].Value.ToString().Trim());
			val.SetParameterValue("t22", (object)DataGridView6.Rows[0].Cells[35].Value.ToString().Trim());
			val.SetParameterValue("t23", (object)DataGridView6.Rows[0].Cells[36].Value.ToString().Trim());
			val.SetParameterValue("t24", (object)DataGridView6.Rows[0].Cells[37].Value.ToString().Trim());
			val.SetParameterValue("t25", (object)DataGridView6.Rows[0].Cells[38].Value.ToString().Trim());
			val.SetParameterValue("t26", (object)DataGridView6.Rows[0].Cells[39].Value.ToString().Trim());
			val.SetParameterValue("t27", (object)DataGridView6.Rows[0].Cells[79].Value.ToString().Trim());
			val.SetParameterValue("t28", (object)DataGridView6.Rows[0].Cells[77].Value.ToString().Trim());
			val.SetParameterValue("tbold7", (object)DataGridView6.Rows[0].Cells[47].Value.ToString().Trim());
			val.SetParameterValue("tbold8", (object)DataGridView6.Rows[0].Cells[48].Value.ToString().Trim());
			val.SetParameterValue("tbold9", (object)DataGridView6.Rows[0].Cells[49].Value.ToString().Trim());
			val.SetParameterValue("tbold10", (object)DataGridView6.Rows[0].Cells[50].Value.ToString().Trim());
			val.SetParameterValue("tbold11", (object)DataGridView6.Rows[0].Cells[51].Value.ToString().Trim());
			val.SetParameterValue("tbold12", (object)DataGridView6.Rows[0].Cells[52].Value.ToString().Trim());
			val.SetParameterValue("printbreceipt", (object)cmbshowblankreceipt.Text.Trim());
			if (rb6.Checked)
			{
				val.SetParameterValue("ReceiptName", (object)txtPrintReceiptName.Text.Trim());
			}
		}
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
		if (rb5.Checked | rb6.Checked | rb7.Checked | rb9.Checked | rb12.Checked | rb13.Checked | rb14.Checked)
		{
			if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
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
		if (rb3.Checked | rb5.Checked | rb6.Checked | rb7.Checked | rb8.Checked | rb9.Checked | rb12.Checked | rb13.Checked | rb10.Checked | rb14.Checked)
		{
			val.SetParameterValue("tbold1", (object)DataGridView6.Rows[0].Cells[40].Value.ToString().Trim());
			val.SetParameterValue("tbold2", (object)DataGridView6.Rows[0].Cells[41].Value.ToString().Trim());
			val.SetParameterValue("tbold3", (object)DataGridView6.Rows[0].Cells[42].Value.ToString().Trim());
			val.SetParameterValue("tbold4", (object)DataGridView6.Rows[0].Cells[43].Value.ToString().Trim());
			val.SetParameterValue("tbold5", (object)DataGridView6.Rows[0].Cells[44].Value.ToString().Trim());
			val.SetParameterValue("tbold6", (object)DataGridView6.Rows[0].Cells[45].Value.ToString().Trim());
		}
		if (rb4.Checked)
		{
			val.SetParameterValue("PB", (object)"Y");
		}
		if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Dr.Note No.");
		}
		if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Cr.Note No.");
		}
		if (!rb3.Checked && !rb4.Checked && !rb12.Checked)
		{
			if (!rb9.Checked)
			{
				val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
				val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
			}
			else if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "11", false) == 0)
			{
				val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
				val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
				if (chkName2.Checked)
				{
					val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode2.jpg"));
				}
			}
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfFile\\Bill\\" + DataGridView10.Rows[0].Cells[2].Value.ToString().Trim() + "_" + DataGridView10.Rows[0].Cells[0].Value.ToString().Trim() + "_Bill.pdf";
			ExportOptions exportOptions = val.ExportOptions;
			ExportOptions val3 = exportOptions;
			val3.ExportDestinationType = (ExportDestinationType)1;
			val3.ExportFormatType = (ExportFormatType)5;
			val3.DestinationOptions = val2;
			val3.FormatOptions = formatOptions;
			val3 = null;
			val.Export();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		val.Close();
		MyProject.Forms.frmCRShow.Dispose();
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
		DataSet result = default(DataSet);
		return result;
	}
}
