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
public class frmReportBillFullPage : Form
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

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbBldg")]
	private ComboBox _cmbBldg;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbArrearsBifurcation")]
	private ComboBox _cmbArrearsBifurcation;

	[AccessedThroughProperty("txtBillHeading")]
	private TextBox _txtBillHeading;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbArrears")]
	private ComboBox _cmbArrears;

	[AccessedThroughProperty("rb9")]
	private RadioButton _rb9;

	[AccessedThroughProperty("btnPdfFile")]
	private Button _btnPdfFile;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtNoTo")]
	private TextBox _txtNoTo;

	[AccessedThroughProperty("txtNoFrom")]
	private TextBox _txtNoFrom;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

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

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkPANNo")]
	private CheckBox _chkPANNo;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("chkServiceTax")]
	private CheckBox _chkServiceTax;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	[AccessedThroughProperty("rb6")]
	private RadioButton _rb6;

	[AccessedThroughProperty("rb10")]
	private RadioButton _rb10;

	[AccessedThroughProperty("rb11")]
	private RadioButton _rb11;

	[AccessedThroughProperty("rb7")]
	private RadioButton _rb7;

	[AccessedThroughProperty("txtHeading1")]
	private TextBox _txtHeading1;

	[AccessedThroughProperty("txtHeading2")]
	private TextBox _txtHeading2;

	[AccessedThroughProperty("rb21")]
	private RadioButton _rb21;

	[AccessedThroughProperty("rb22")]
	private RadioButton _rb22;

	[AccessedThroughProperty("rb23")]
	private RadioButton _rb23;

	[AccessedThroughProperty("lblBlankReceipt")]
	private Label _lblBlankReceipt;

	[AccessedThroughProperty("cmbshowblankreceipt")]
	private ComboBox _cmbshowblankreceipt;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbSrNo")]
	private ComboBox _cmbSrNo;

	[AccessedThroughProperty("lblSrNo")]
	private Label _lblSrNo;

	[AccessedThroughProperty("rb12")]
	private RadioButton _rb12;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("cmbQRcode")]
	private ComboBox _cmbQRcode;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("cmbSign")]
	private ComboBox _cmbSign;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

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

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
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
			KeyEventHandler value2 = txtNoTo_KeyDown;
			if (_txtNoTo != null)
			{
				_txtNoTo.KeyDown -= value2;
			}
			_txtNoTo = value;
			if (_txtNoTo != null)
			{
				_txtNoTo.KeyDown += value2;
			}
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
			KeyEventHandler value2 = txtNoFrom_KeyDown;
			if (_txtNoFrom != null)
			{
				_txtNoFrom.KeyDown -= value2;
			}
			_txtNoFrom = value;
			if (_txtNoFrom != null)
			{
				_txtNoFrom.KeyDown += value2;
			}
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

	internal virtual TextBox txtHeading1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHeading1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHeading1 = value;
		}
	}

	internal virtual TextBox txtHeading2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHeading2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHeading2 = value;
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

	[DebuggerNonUserCode]
	public frmReportBillFullPage()
	{
		base.KeyDown += frmReportBillFullPage_KeyDown;
		base.Load += frmReportBillFullPage_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportBillFullPage));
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
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.rb7 = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rb12 = new System.Windows.Forms.RadioButton();
		this.rb11 = new System.Windows.Forms.RadioButton();
		this.rb10 = new System.Windows.Forms.RadioButton();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.rb9 = new System.Windows.Forms.RadioButton();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.rb6 = new System.Windows.Forms.RadioButton();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.btnPdfFile = new System.Windows.Forms.Button();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbBldg = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbArrearsBifurcation = new System.Windows.Forms.ComboBox();
		this.txtBillHeading = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbArrears = new System.Windows.Forms.ComboBox();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label8 = new System.Windows.Forms.Label();
		this.chkPANNo = new System.Windows.Forms.CheckBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.chkServiceTax = new System.Windows.Forms.CheckBox();
		this.txtHeading1 = new System.Windows.Forms.TextBox();
		this.txtHeading2 = new System.Windows.Forms.TextBox();
		this.rb21 = new System.Windows.Forms.RadioButton();
		this.rb22 = new System.Windows.Forms.RadioButton();
		this.rb23 = new System.Windows.Forms.RadioButton();
		this.lblBlankReceipt = new System.Windows.Forms.Label();
		this.cmbshowblankreceipt = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbQRcode = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.cmbSrNo = new System.Windows.Forms.ComboBox();
		this.lblSrNo = new System.Windows.Forms.Label();
		this.cmbSign = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(9, 118);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView1.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(8, 18);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(11, 12);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		this.DataGridView2.TabStop = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(9, 38);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 3;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(6, 55);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 4;
		this.DataGridView4.TabStop = false;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(9, 74);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 13);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 5;
		this.DataGridView5.TabStop = false;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(59, 346);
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
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.rb7);
		this.grpVisible.Controls.Add(this.GroupBox3);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.rb6);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(277, 267);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(25, 34);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 27;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView8;
		location = new System.Drawing.Point(7, 11);
		dataGridView11.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView8;
		size = new System.Drawing.Size(11, 12);
		dataGridView12.Size = size;
		this.DataGridView8.TabIndex = 25;
		this.DataGridView8.TabStop = false;
		this.rb7.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb7;
		location = new System.Drawing.Point(79, 118);
		radioButton.Location = location;
		this.rb7.Name = "rb7";
		System.Windows.Forms.RadioButton radioButton2 = this.rb7;
		size = new System.Drawing.Size(179, 17);
		radioButton2.Size = size;
		this.rb7.TabIndex = 24;
		this.rb7.TabStop = true;
		this.rb7.Text = "Half Page 14 Head Vertical GST";
		this.rb7.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.rb12);
		this.GroupBox3.Controls.Add(this.rb11);
		this.GroupBox3.Controls.Add(this.rb10);
		this.GroupBox3.Controls.Add(this.rb5);
		this.GroupBox3.Controls.Add(this.rb9);
		this.GroupBox3.Controls.Add(this.rb4);
		this.GroupBox3.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(12, 52);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(10, 13);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 11;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = " Type";
		this.rb12.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb12;
		location = new System.Drawing.Point(-54, -2);
		radioButton3.Location = location;
		this.rb12.Name = "rb12";
		System.Windows.Forms.RadioButton radioButton4 = this.rb12;
		size = new System.Drawing.Size(118, 17);
		radioButton4.Size = size;
		this.rb12.TabIndex = 19;
		this.rb12.TabStop = true;
		this.rb12.Text = "Full Page 21 Heads";
		this.rb12.UseVisualStyleBackColor = true;
		this.rb11.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb11;
		location = new System.Drawing.Point(112, 79);
		radioButton5.Location = location;
		this.rb11.Name = "rb11";
		System.Windows.Forms.RadioButton radioButton6 = this.rb11;
		size = new System.Drawing.Size(118, 17);
		radioButton6.Size = size;
		this.rb11.TabIndex = 18;
		this.rb11.TabStop = true;
		this.rb11.Text = "Full Page 21 Heads";
		this.rb11.UseVisualStyleBackColor = true;
		this.rb10.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb10;
		location = new System.Drawing.Point(135, 61);
		radioButton7.Location = location;
		this.rb10.Name = "rb10";
		System.Windows.Forms.RadioButton radioButton8 = this.rb10;
		size = new System.Drawing.Size(118, 17);
		radioButton8.Size = size;
		this.rb10.TabIndex = 17;
		this.rb10.TabStop = true;
		this.rb10.Text = "Full Page 21 Heads";
		this.rb10.UseVisualStyleBackColor = true;
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb5;
		location = new System.Drawing.Point(136, 15);
		radioButton9.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton10 = this.rb5;
		size = new System.Drawing.Size(154, 17);
		radioButton10.Size = size;
		this.rb5.TabIndex = 15;
		this.rb5.TabStop = true;
		this.rb5.Text = "Half Page 14 Head Vertical";
		this.rb5.UseVisualStyleBackColor = true;
		this.rb9.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rb9;
		location = new System.Drawing.Point(16, 61);
		radioButton11.Location = location;
		this.rb9.Name = "rb9";
		System.Windows.Forms.RadioButton radioButton12 = this.rb9;
		size = new System.Drawing.Size(118, 17);
		radioButton12.Size = size;
		this.rb9.TabIndex = 14;
		this.rb9.TabStop = true;
		this.rb9.Text = "Full Page 21 Heads";
		this.rb9.UseVisualStyleBackColor = true;
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rb4;
		location = new System.Drawing.Point(16, 38);
		radioButton13.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton14 = this.rb4;
		size = new System.Drawing.Size(118, 17);
		radioButton14.Size = size;
		this.rb4.TabIndex = 13;
		this.rb4.TabStop = true;
		this.rb4.Text = "Full Page 14 Heads";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rb3;
		location = new System.Drawing.Point(17, 15);
		radioButton15.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton16 = this.rb3;
		size = new System.Drawing.Size(121, 17);
		radioButton16.Size = size;
		this.rb3.TabIndex = 12;
		this.rb3.TabStop = true;
		this.rb3.Text = "Half Page 14 Heads";
		this.rb3.UseVisualStyleBackColor = true;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(9, 36);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 13);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 23;
		this.DataGridView7.TabStop = false;
		this.rb6.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.rb6;
		location = new System.Drawing.Point(124, 90);
		radioButton17.Location = location;
		this.rb6.Name = "rb6";
		System.Windows.Forms.RadioButton radioButton18 = this.rb6;
		size = new System.Drawing.Size(154, 17);
		radioButton18.Size = size;
		this.rb6.TabIndex = 16;
		this.rb6.TabStop = true;
		this.rb6.Text = "Half Page 14 Head Vertical";
		this.rb6.UseVisualStyleBackColor = true;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView6;
		location = new System.Drawing.Point(9, 98);
		dataGridView15.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView6;
		size = new System.Drawing.Size(10, 13);
		dataGridView16.Size = size;
		this.DataGridView6.TabIndex = 22;
		this.DataGridView6.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnPdfFile;
		location = new System.Drawing.Point(166, 346);
		button3.Location = location;
		this.btnPdfFile.Name = "btnPdfFile";
		System.Windows.Forms.Button button4 = this.btnPdfFile;
		size = new System.Drawing.Size(100, 39);
		button4.Size = size;
		this.btnPdfFile.TabIndex = 21;
		this.btnPdfFile.Text = "Create P&df file";
		this.btnPdfFile.UseVisualStyleBackColor = true;
		this.btnPdfFile.Visible = false;
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbZero;
		location = new System.Drawing.Point(85, 19);
		comboBox.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbZero;
		size = new System.Drawing.Size(47, 21);
		comboBox2.Size = size;
		this.cmbZero.TabIndex = 15;
		this.cmbZero.Text = "Yes";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(7, 22);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(58, 13);
		label8.Size = size;
		this.Label1.TabIndex = 29;
		this.Label1.Text = "Blank A/c.";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(136, 22);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(58, 13);
		label10.Size = size;
		this.Label2.TabIndex = 31;
		this.Label2.Text = "Bldg/Wing";
		this.cmbBldg.FormattingEnabled = true;
		this.cmbBldg.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbBldg;
		location = new System.Drawing.Point(229, 19);
		comboBox3.Location = location;
		this.cmbBldg.Name = "cmbBldg";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbBldg;
		size = new System.Drawing.Size(47, 21);
		comboBox4.Size = size;
		this.cmbBldg.TabIndex = 16;
		this.cmbBldg.Text = "No";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(136, 46);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(93, 13);
		label12.Size = size;
		this.Label4.TabIndex = 33;
		this.Label4.Text = "Arrears Bifurcation";
		this.cmbArrearsBifurcation.FormattingEnabled = true;
		this.cmbArrearsBifurcation.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbArrearsBifurcation;
		location = new System.Drawing.Point(229, 43);
		comboBox5.Location = location;
		this.cmbArrearsBifurcation.Name = "cmbArrearsBifurcation";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbArrearsBifurcation;
		size = new System.Drawing.Size(47, 21);
		comboBox6.Size = size;
		this.cmbArrearsBifurcation.TabIndex = 18;
		this.cmbArrearsBifurcation.Text = "Yes";
		System.Windows.Forms.TextBox textBox = this.txtBillHeading;
		location = new System.Drawing.Point(207, 90);
		textBox.Location = location;
		this.txtBillHeading.MaxLength = 60;
		this.txtBillHeading.Name = "txtBillHeading";
		System.Windows.Forms.TextBox textBox2 = this.txtBillHeading;
		size = new System.Drawing.Size(67, 20);
		textBox2.Size = size;
		this.txtBillHeading.TabIndex = 19;
		this.txtBillHeading.Text = "Bill";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(137, 94);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(47, 13);
		label14.Size = size;
		this.Label3.TabIndex = 35;
		this.Label3.Text = "Heading";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(7, 46);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(40, 13);
		label16.Size = size;
		this.Label5.TabIndex = 37;
		this.Label5.Text = "Arrears";
		this.cmbArrears.FormattingEnabled = true;
		this.cmbArrears.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbArrears;
		location = new System.Drawing.Point(85, 43);
		comboBox7.Location = location;
		this.cmbArrears.Name = "cmbArrears";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbArrears;
		size = new System.Drawing.Size(47, 21);
		comboBox8.Size = size;
		this.cmbArrears.TabIndex = 17;
		this.cmbArrears.Text = "Yes";
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(0, 385);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(317, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 39;
		this.GroupBox5.Controls.Add(this.Label6);
		this.GroupBox5.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox5.Controls.Add(this.Label7);
		this.GroupBox5.Controls.Add(this.btnListTo);
		this.GroupBox5.Controls.Add(this.txtMemCodeTo);
		this.GroupBox5.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(10, 92);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(285, 51);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 6;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Member Range";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(144, 25);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(20, 13);
		label18.Size = size;
		this.Label6.TabIndex = 97;
		this.Label6.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(49, 20);
		textBox3.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(68, 20);
		textBox4.Size = size;
		this.txtMemCodeFrom.TabIndex = 7;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label7.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.Label7;
		location = new System.Drawing.Point(10, 25);
		label19.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label20 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label20.Size = size;
		this.Label7.TabIndex = 96;
		this.Label7.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListTo;
		location = new System.Drawing.Point(253, 21);
		button5.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button6 = this.btnListTo;
		size = new System.Drawing.Size(22, 21);
		button6.Size = size;
		this.btnListTo.TabIndex = 10;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeTo;
		location = new System.Drawing.Point(184, 22);
		textBox5.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeTo;
		size = new System.Drawing.Size(70, 20);
		textBox6.Size = size;
		this.txtMemCodeTo.TabIndex = 9;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListFrom;
		location = new System.Drawing.Point(116, 19);
		button7.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button8 = this.btnListFrom;
		size = new System.Drawing.Size(23, 21);
		button8.Size = size;
		this.btnListFrom.TabIndex = 8;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.GroupBox6.Controls.Add(this.txtNoTo);
		this.GroupBox6.Controls.Add(this.txtNoFrom);
		this.GroupBox6.Controls.Add(this.Label11);
		this.GroupBox6.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(10, 4);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(285, 45);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "No. Range";
		System.Windows.Forms.TextBox textBox7 = this.txtNoTo;
		location = new System.Drawing.Point(198, 16);
		textBox7.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox8 = this.txtNoTo;
		size = new System.Drawing.Size(78, 20);
		textBox8.Size = size;
		this.txtNoTo.TabIndex = 2;
		this.txtNoTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox9 = this.txtNoFrom;
		location = new System.Drawing.Point(49, 16);
		textBox9.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox10 = this.txtNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox10.Size = size;
		this.txtNoFrom.TabIndex = 1;
		this.txtNoFrom.Text = "1";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label11;
		location = new System.Drawing.Point(144, 19);
		label21.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label22 = this.Label11;
		size = new System.Drawing.Size(20, 13);
		label22.Size = size;
		this.Label11.TabIndex = 43;
		this.Label11.Text = "To";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label12;
		location = new System.Drawing.Point(13, 19);
		label23.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label24 = this.Label12;
		size = new System.Drawing.Size(30, 13);
		label24.Size = size;
		this.Label12.TabIndex = 42;
		this.Label12.Text = "From";
		this.grpDateRange.Controls.Add(this.mtxtDateFrom);
		this.grpDateRange.Controls.Add(this.mtxtDateTo);
		this.grpDateRange.Controls.Add(this.Label13);
		this.grpDateRange.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox9 = this.grpDateRange;
		location = new System.Drawing.Point(10, 47);
		groupBox9.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox10 = this.grpDateRange;
		size = new System.Drawing.Size(285, 45);
		groupBox10.Size = size;
		this.grpDateRange.TabIndex = 3;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Period Range";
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
		this.mtxtDateFrom.TabIndex = 4;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateTo;
		location = new System.Drawing.Point(198, 14);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 5;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label13;
		location = new System.Drawing.Point(144, 19);
		label25.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label26 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label26.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "To";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label14;
		location = new System.Drawing.Point(13, 19);
		label27.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label28 = this.Label14;
		size = new System.Drawing.Size(30, 13);
		label28.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "From";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(136, 349);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(24, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label8;
		location = new System.Drawing.Point(136, 117);
		label29.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label30 = this.Label8;
		size = new System.Drawing.Size(49, 13);
		label30.Size = size;
		this.Label8.TabIndex = 85;
		this.Label8.Text = "PAN No.";
		this.chkPANNo.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkPANNo;
		location = new System.Drawing.Point(186, 117);
		checkBox.Location = location;
		this.chkPANNo.Name = "chkPANNo";
		System.Windows.Forms.CheckBox checkBox2 = this.chkPANNo;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkPANNo.TabIndex = 84;
		this.chkPANNo.UseVisualStyleBackColor = true;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label27;
		location = new System.Drawing.Point(203, 117);
		label31.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label32 = this.Label27;
		size = new System.Drawing.Size(49, 13);
		label32.Size = size;
		this.Label27.TabIndex = 87;
		this.Label27.Text = "GST No.";
		this.chkServiceTax.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkServiceTax;
		location = new System.Drawing.Point(258, 117);
		checkBox3.Location = location;
		this.chkServiceTax.Name = "chkServiceTax";
		System.Windows.Forms.CheckBox checkBox4 = this.chkServiceTax;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkServiceTax.TabIndex = 86;
		this.chkServiceTax.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtHeading1;
		location = new System.Drawing.Point(2, 309);
		textBox11.Location = location;
		this.txtHeading1.MaxLength = 255;
		this.txtHeading1.Name = "txtHeading1";
		System.Windows.Forms.TextBox textBox12 = this.txtHeading1;
		size = new System.Drawing.Size(304, 20);
		textBox12.Size = size;
		this.txtHeading1.TabIndex = 95;
		this.txtHeading1.Text = "Total Water Charges of the Society Rs. ";
		System.Windows.Forms.TextBox textBox13 = this.txtHeading2;
		location = new System.Drawing.Point(3, 327);
		textBox13.Location = location;
		this.txtHeading2.MaxLength = 255;
		this.txtHeading2.Name = "txtHeading2";
		System.Windows.Forms.TextBox textBox14 = this.txtHeading2;
		size = new System.Drawing.Size(302, 20);
		textBox14.Size = size;
		this.txtHeading2.TabIndex = 94;
		this.txtHeading2.Text = "Electricity Bill for the previous month for  Bldg No.";
		this.rb21.AutoSize = true;
		this.rb21.Checked = true;
		System.Windows.Forms.RadioButton radioButton19 = this.rb21;
		location = new System.Drawing.Point(33, 291);
		radioButton19.Location = location;
		this.rb21.Name = "rb21";
		System.Windows.Forms.RadioButton radioButton20 = this.rb21;
		size = new System.Drawing.Size(36, 17);
		radioButton20.Size = size;
		this.rb21.TabIndex = 96;
		this.rb21.TabStop = true;
		this.rb21.Text = "All";
		this.rb21.UseVisualStyleBackColor = true;
		this.rb22.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.rb22;
		location = new System.Drawing.Point(79, 291);
		radioButton21.Location = location;
		this.rb22.Name = "rb22";
		System.Windows.Forms.RadioButton radioButton22 = this.rb22;
		size = new System.Drawing.Size(86, 17);
		radioButton22.Size = size;
		this.rb22.TabIndex = 97;
		this.rb22.Text = "Blank Mail Id";
		this.rb22.UseVisualStyleBackColor = true;
		this.rb23.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton23 = this.rb23;
		location = new System.Drawing.Point(175, 291);
		radioButton23.Location = location;
		this.rb23.Name = "rb23";
		System.Windows.Forms.RadioButton radioButton24 = this.rb23;
		size = new System.Drawing.Size(109, 17);
		radioButton24.Size = size;
		this.rb23.TabIndex = 98;
		this.rb23.Text = "Non Blank Mail Id";
		this.rb23.UseVisualStyleBackColor = true;
		this.lblBlankReceipt.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblBlankReceipt;
		location = new System.Drawing.Point(136, 69);
		label33.Location = location;
		this.lblBlankReceipt.Name = "lblBlankReceipt";
		System.Windows.Forms.Label label34 = this.lblBlankReceipt;
		size = new System.Drawing.Size(74, 13);
		label34.Size = size;
		this.lblBlankReceipt.TabIndex = 100;
		this.lblBlankReceipt.Text = "Blank Receipt";
		this.cmbshowblankreceipt.FormattingEnabled = true;
		this.cmbshowblankreceipt.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbshowblankreceipt;
		location = new System.Drawing.Point(229, 66);
		comboBox9.Location = location;
		this.cmbshowblankreceipt.Name = "cmbshowblankreceipt";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbshowblankreceipt;
		size = new System.Drawing.Size(47, 21);
		comboBox10.Size = size;
		this.cmbshowblankreceipt.TabIndex = 99;
		this.cmbshowblankreceipt.Text = "No";
		this.GroupBox1.Controls.Add(this.cmbSign);
		this.GroupBox1.Controls.Add(this.Label10);
		this.GroupBox1.Controls.Add(this.cmbQRcode);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.cmbSrNo);
		this.GroupBox1.Controls.Add(this.lblSrNo);
		this.GroupBox1.Controls.Add(this.cmbZero);
		this.GroupBox1.Controls.Add(this.lblBlankReceipt);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.cmbshowblankreceipt);
		this.GroupBox1.Controls.Add(this.cmbBldg);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label27);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.chkServiceTax);
		this.GroupBox1.Controls.Add(this.txtBillHeading);
		this.GroupBox1.Controls.Add(this.cmbArrears);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.chkPANNo);
		this.GroupBox1.Controls.Add(this.cmbArrearsBifurcation);
		this.GroupBox1.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(11, 145);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(284, 140);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 101;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Show On / Off";
		this.cmbQRcode.FormattingEnabled = true;
		this.cmbQRcode.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbQRcode;
		location = new System.Drawing.Point(84, 89);
		comboBox11.Location = location;
		this.cmbQRcode.Name = "cmbQRcode";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbQRcode;
		size = new System.Drawing.Size(47, 21);
		comboBox12.Size = size;
		this.cmbQRcode.TabIndex = 112;
		this.cmbQRcode.Text = "No";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label9;
		location = new System.Drawing.Point(8, 93);
		label35.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label36 = this.Label9;
		size = new System.Drawing.Size(74, 13);
		label36.Size = size;
		this.Label9.TabIndex = 111;
		this.Label9.Text = "Print QR code";
		this.cmbSrNo.FormattingEnabled = true;
		this.cmbSrNo.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbSrNo;
		location = new System.Drawing.Point(85, 66);
		comboBox13.Location = location;
		this.cmbSrNo.Name = "cmbSrNo";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbSrNo;
		size = new System.Drawing.Size(47, 21);
		comboBox14.Size = size;
		this.cmbSrNo.TabIndex = 101;
		this.cmbSrNo.Text = "No";
		this.lblSrNo.AutoSize = true;
		System.Windows.Forms.Label label37 = this.lblSrNo;
		location = new System.Drawing.Point(7, 69);
		label37.Location = location;
		this.lblSrNo.Name = "lblSrNo";
		System.Windows.Forms.Label label38 = this.lblSrNo;
		size = new System.Drawing.Size(40, 13);
		label38.Size = size;
		this.lblSrNo.TabIndex = 102;
		this.lblSrNo.Text = "Sr. No.";
		this.cmbSign.FormattingEnabled = true;
		this.cmbSign.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbSign;
		location = new System.Drawing.Point(84, 111);
		comboBox15.Location = location;
		this.cmbSign.Name = "cmbSign";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbSign;
		size = new System.Drawing.Size(47, 21);
		comboBox16.Size = size;
		this.cmbSign.TabIndex = 114;
		this.cmbSign.Text = "No";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label10;
		location = new System.Drawing.Point(8, 115);
		label39.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label40 = this.Label10;
		size = new System.Drawing.Size(52, 13);
		label40.Size = size;
		this.Label10.TabIndex = 113;
		this.Label10.Text = "Print Sign";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(309, 412);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.rb23);
		this.Controls.Add(this.rb22);
		this.Controls.Add(this.rb21);
		this.Controls.Add(this.txtHeading1);
		this.Controls.Add(this.txtHeading2);
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.GroupBox6);
		this.Controls.Add(this.grpDateRange);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.btnPdfFile);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportBillFullPage";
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportBillFullPage_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportBillFullPage_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
		{
			cmbArrears.Text = "Yes";
		}
		else
		{
			cmbArrears.Text = "No";
		}
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
		checked
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
			Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			Constant.dateRangeto = Constant.socFYEND.ToString();
			Constant.NumberRangeFrom = 1;
			Constant.NumberRangeto = 999999;
			Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
			DataTable dataTable = new DataTable("SocBillSetting");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView3.DataSource = dataTable;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView6.DataSource = dataTable2;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			if (Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "2", false) == 0)
			{
				txtHeading1.Visible = true;
				txtHeading2.Visible = true;
			}
			else
			{
				txtHeading1.Visible = false;
				txtHeading2.Visible = false;
			}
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
			cmbQRcode.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[74].Value);
			cmbSign.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[75].Value);
			cmbQRcode.Enabled = false;
			if (rb10.Checked | rb11.Checked)
			{
				cmbQRcode.Enabled = true;
			}
			if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
			{
				txtBillHeading.Text = Conversions.ToString(DataGridView6.Rows[0].Cells[71].Value);
			}
			if (DataGridView3.RowCount >= 16)
			{
				rb3.Enabled = false;
				rb4.Enabled = false;
			}
			else
			{
				rb4.Enabled = true;
				rb3.Enabled = true;
			}
			pb1.Visible = false;
			if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
			{
				btnPdfFile.Visible = true;
			}
			else
			{
				btnPdfFile.Visible = false;
				pb1.Visible = false;
			}
			if (rb11.Checked)
			{
				lblBlankReceipt.Visible = true;
				cmbshowblankreceipt.Visible = true;
			}
			else
			{
				lblBlankReceipt.Visible = false;
				cmbshowblankreceipt.Visible = false;
			}
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		if (!Versioned.IsNumeric((object)txtNoFrom.Text))
		{
			txtNoFrom.Text = Conversions.ToString(1);
		}
		if (!Versioned.IsNumeric((object)txtNoTo.Text))
		{
			txtNoTo.Text = Conversions.ToString(999999);
		}
		checked
		{
			Constant.NumberRangeFrom = (int)Math.Round(Conversion.Val(txtNoFrom.Text));
			Constant.NumberRangeto = (int)Math.Round(Conversion.Val(txtNoTo.Text));
			Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
			Constant.MemberCodeRangeto = txtMemCodeTo.Text;
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
			if (rb12.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName2, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
				Constant.societyname = Conversions.ToString(DataGridView6.Rows[0].Cells[122].Value);
			}
			else
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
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
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocMember.MemEmail<>'') ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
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
			DataGridView8.DataSource = dataTable5;
			DataGridView8.ReadOnly = true;
			DataGridView8.RowHeadersVisible = false;
			DataGridView8.AllowUserToAddRows = false;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			DataGridView2.RowCount = 0;
			DataGridView2.ColumnCount = 98;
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
				DataGridView2.Rows[num2].Cells[73].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[63].Value);
				if (rb7.Checked)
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
				else
				{
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[32].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView1.Rows[num2].Cells[11].Value)), 2);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView1.Rows[num2].Cells[12].Value)), 2);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[32].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value)), 2);
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
					{
						DataGridView2.Rows[num2].Cells[33].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value)), 2);
					}
				}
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
			int num5 = DataGridView2.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num6 = num2;
				int num4 = num5;
				if (num6 > num4)
				{
					break;
				}
				double num7 = 0.0;
				double num8 = 0.0;
				int num9 = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[0].Value);
				if (rb7.Checked)
				{
					DataGridView2.Rows[num2].Cells[30].Value = 0;
					DataGridView2.Rows[num2].Cells[31].Value = 0;
					DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[DataGridView3.RowCount - 2].Cells[2].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value.ToString().Trim();
				}
				int num10 = 11;
				if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
				{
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num12].Cells[8].Value, (object)num9, false))
						{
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
								if (Operators.CompareString(DataGridView4.Rows[num12].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num15].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num15].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num15].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num15].Cells[5].Value, (object)20, false))
										{
											DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num15].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num12].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num15].Cells[5].Value, (object)21, false))
										{
											DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num15].Cells[2].Value.ToString().Trim();
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num12].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value);
											}
										}
									}
									else
									{
										DataGridView2.Rows[num2].Cells[num10 + 27].Value = DataGridView3.Rows[num15].Cells[2].Value.ToString().Trim();
										DataGridView2.Rows[num2].Cells[num10 + 64].Value = DataGridView3.Rows[num15].Cells[11].Value.ToString();
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num10].Value = Operators.NegateObject(DataGridView4.Rows[num12].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value);
										}
										if (Operators.CompareString(DataGridView3.Rows[num15].Cells[11].Value.ToString(), "True", false) == 0)
										{
											num8 = Conversion.Val((object)num8) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
										}
										if (Operators.CompareString(DataGridView3.Rows[num15].Cells[11].Value.ToString(), "False", false) == 0)
										{
											num7 = Conversion.Val((object)num7) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
										}
										num10++;
									}
								}
								num15++;
							}
						}
						num12++;
					}
					int num17 = DataGridView4.RowCount - 1;
					num12 = 0;
					while (true)
					{
						int num18 = num12;
						num4 = num17;
						if (num18 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num12].Cells[8].Value, (object)num9, false), Operators.CompareObjectEqual(DataGridView4.Rows[num12].Cells[26].Value, (object)22, false)), (object)rb7.Checked)))
						{
							DataGridView2.Rows[num2].Cells[num10 + 27].Value = "Interest";
							DataGridView2.Rows[num2].Cells[num10 + 64].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (num10 == 30)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num10 + 2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num10 + 2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[num10].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num10].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num8 = Conversion.Val((object)num8) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num7 = Conversion.Val((object)num7) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
							}
						}
						num12++;
					}
				}
				if (Operators.CompareString(cmbZero.Text, "No", false) != 0)
				{
					int num19 = DataGridView4.RowCount - 1;
					int num12 = 0;
					while (true)
					{
						int num20 = num12;
						num4 = num19;
						if (num20 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num12].Cells[8].Value, (object)num9, false))
						{
							int num21 = DataGridView3.RowCount - 1;
							int num22 = 0;
							while (true)
							{
								int num23 = num22;
								num4 = num21;
								if (num23 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)20, false))
									{
										DataGridView2.Rows[num2].Cells[58].Value = DataGridView3.Rows[num22].Cells[2].Value.ToString().Trim();
									}
									if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)21, false))
									{
										DataGridView2.Rows[num2].Cells[74].Value = DataGridView3.Rows[num22].Cells[2].Value.ToString().Trim();
									}
								}
								else
								{
									DataGridView2.Rows[num2].Cells[num22 + 38].Value = DataGridView3.Rows[num22].Cells[2].Value.ToString().Trim();
									DataGridView2.Rows[num2].Cells[num22 + 75].Value = DataGridView3.Rows[num22].Cells[11].Value.ToString();
								}
								if (Operators.CompareString(DataGridView4.Rows[num12].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num22].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)20, false), Operators.CompareObjectLessEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)21, false)), (object)rb7.Checked)))
									{
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)20, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = Operators.NegateObject(DataGridView4.Rows[num12].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[30].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value);
											}
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num22].Cells[5].Value, (object)21, false))
										{
											if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = Operators.NegateObject(DataGridView4.Rows[num12].Cells[14].Value);
											}
											if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
											{
												DataGridView2.Rows[num2].Cells[31].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value);
											}
										}
									}
									else
									{
										if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
										{
											DataGridView2.Rows[num2].Cells[num22 + 11].Value = Operators.NegateObject(DataGridView4.Rows[num12].Cells[14].Value);
										}
										if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
										{
											DataGridView2.Rows[num2].Cells[num22 + 11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value);
										}
										if (Operators.CompareString(DataGridView3.Rows[num22].Cells[11].Value.ToString(), "True", false) == 0)
										{
											num8 = Conversion.Val((object)num8) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
										}
										if (Operators.CompareString(DataGridView3.Rows[num22].Cells[11].Value.ToString(), "False", false) == 0)
										{
											num7 = Conversion.Val((object)num7) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
										}
									}
								}
								num22++;
							}
						}
						if (rb7.Checked)
						{
							int num24 = DataGridView3.RowCount - 3;
							int num25 = 0;
							while (true)
							{
								int num26 = num25;
								num4 = num24;
								if (num26 <= num4)
								{
									if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView2.Rows[num2].Cells[num25 + 11].Value, (object)0, false))))
									{
										DataGridView2.Rows[num2].Cells[num25 + 11].Value = 0;
									}
									num25++;
									continue;
								}
								break;
							}
						}
						else
						{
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
								if (Conversions.ToBoolean(Operators.OrObject((object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 74].Value)), Operators.CompareObjectEqual(DataGridView2.Rows[num2].Cells[num28 + 11].Value, (object)0, false))))
								{
									DataGridView2.Rows[num2].Cells[num28 + 11].Value = 0;
								}
								num28++;
							}
						}
						num12++;
					}
					int num30 = DataGridView4.RowCount - 1;
					num12 = 0;
					while (true)
					{
						int num31 = num12;
						num4 = num30;
						if (num31 > num4)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num12].Cells[8].Value, (object)num9, false), Operators.CompareObjectEqual(DataGridView4.Rows[num12].Cells[26].Value, (object)22, false)), (object)rb7.Checked)))
						{
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 38].Value = "Interest";
							DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 75].Value = DataGridView6.Rows[0].Cells[108].Value.ToString();
							if (DataGridView3.RowCount == 21)
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
							}
							else
							{
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[DataGridView3.RowCount - 2 + 11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
								}
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "True", false) == 0)
							{
								num8 = Conversion.Val((object)num8) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
							}
							if (Operators.CompareString(DataGridView6.Rows[0].Cells[108].Value.ToString(), "False", false) == 0)
							{
								num7 = Conversion.Val((object)num7) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[14].Value));
							}
						}
						num12++;
					}
				}
				DataGridView2.Rows[num2].Cells[95].Value = Conversion.Val((object)num8);
				DataGridView2.Rows[num2].Cells[96].Value = Conversion.Val((object)num7);
				num8 = 0.0;
				num7 = 0.0;
				num2++;
			}
			int num32 = DataGridView2.RowCount - 1;
			num2 = 0;
			double num39 = default(double);
			double num40 = default(double);
			double num41 = default(double);
			double num42 = default(double);
			while (true)
			{
				int num33 = num2;
				int num4 = num32;
				if (num33 > num4)
				{
					break;
				}
				double num34 = 0.0;
				double num35 = 0.0;
				int num36 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num37 = 0;
				while (true)
				{
					int num38 = num37;
					num4 = num36;
					if (num38 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num37].Cells[7].Value, DataGridView2.Rows[num2].Cells[2].Value, false))
					{
						num39 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num37].Cells[28].Value);
						num40 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num37].Cells[29].Value);
						num41 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num37].Cells[28].Value);
						num42 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num37].Cells[29].Value);
					}
					num37++;
				}
				int num43 = DataGridView5.RowCount - 1;
				int num44 = 0;
				while (true)
				{
					int num45 = num44;
					num4 = num43;
					if (num45 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num44].Cells[8].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num44].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num44].Cells[7].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num44].Cells[10].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num44].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num44].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num44].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num34 = Conversions.ToDouble(Operators.AddObject((object)num34, DataGridView5.Rows[num44].Cells[11].Value));
							num35 = Conversions.ToDouble(Operators.AddObject((object)num35, DataGridView5.Rows[num44].Cells[12].Value));
							num42 = Conversions.ToDouble(Operators.AddObject((object)num42, DataGridView5.Rows[num44].Cells[11].Value));
							num41 = Conversions.ToDouble(Operators.AddObject((object)num41, DataGridView5.Rows[num44].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num44].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num44].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num34 = Conversions.ToDouble(Operators.SubtractObject((object)num34, DataGridView5.Rows[num44].Cells[11].Value));
							num35 = Conversions.ToDouble(Operators.SubtractObject((object)num35, DataGridView5.Rows[num44].Cells[12].Value));
							num42 = Conversions.ToDouble(Operators.SubtractObject((object)num42, DataGridView5.Rows[num44].Cells[11].Value));
							num41 = Conversions.ToDouble(Operators.SubtractObject((object)num41, DataGridView5.Rows[num44].Cells[12].Value));
						}
					}
					num44++;
				}
				int num46 = DataGridView8.RowCount - 1;
				int num47 = 0;
				while (true)
				{
					int num48 = num47;
					num4 = num46;
					if (num48 > num4)
					{
						break;
					}
					GeneralValidation generalValidation2 = new GeneralValidation();
					if (!generalValidation2.VdateLower(Conversions.ToDate(DataGridView8.Rows[num47].Cells[9].Value), Conversions.ToDate(DataGridView2.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView8.Rows[num47].Cells[7].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView8.Rows[num47].Cells[8].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView8.Rows[num47].Cells[0].Value.ToString().Trim(), DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(DataGridView8.Rows[num47].Cells[7].Value.ToString().Trim(), "MJnl", false) == 0)
					{
						num34 = Conversions.ToDouble(Operators.AddObject((object)num34, DataGridView8.Rows[num47].Cells[12].Value));
						num35 = Conversions.ToDouble(Operators.AddObject((object)num35, DataGridView8.Rows[num47].Cells[13].Value));
						num42 = Conversions.ToDouble(Operators.AddObject((object)num42, DataGridView8.Rows[num47].Cells[12].Value));
						num41 = Conversions.ToDouble(Operators.AddObject((object)num41, DataGridView8.Rows[num47].Cells[13].Value));
					}
					num47++;
				}
				DataGridView2.Rows[num2].Cells[34].Value = Math.Round(num41, 2);
				DataGridView2.Rows[num2].Cells[35].Value = Math.Round(num42, 2);
				DataGridView2.Rows[num2].Cells[36].Value = Math.Round(num40 + num39 + num35 + num34, 2);
				if (Operators.CompareString(cmbArrears.Text, "No", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[36].Value = 0;
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.SubtractObject(Operators.NegateObject(DataGridView2.Rows[num2].Cells[32].Value), DataGridView2.Rows[num2].Cells[33].Value), DataGridView2.Rows[num2].Cells[36].Value).ToString());
				}
				else if (rb12.Checked)
				{
					DataGridView2.Rows[num2].Cells[70].Value = GeneralValidation.MARCRupees(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[32].Value, DataGridView2.Rows[num2].Cells[33].Value), DataGridView2.Rows[num2].Cells[36].Value).ToString());
				}
				else
				{
					DataGridView2.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[32].Value, DataGridView2.Rows[num2].Cells[33].Value), DataGridView2.Rows[num2].Cells[36].Value).ToString());
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView2.Rows[num2].Cells[37].Value = Math.Round(Conversion.Val(Operators.AddObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num41 + num42))), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[37].Value = Operators.AddObject(Operators.NegateObject(DataGridView2.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num41 + num42));
				}
				num2++;
			}
			DataSet result = default(DataSet);
			return result;
		}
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView2.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C74"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K23"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbSrNo.Text, "No", false) == 0)
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPage();
			}
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage14head();
			}
			if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21head();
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
			if (rb7.Checked)
			{
				val = (ReportDocument)(object)new CReportBillBifDoubleGSTTAXIMAN();
			}
			if (rb12.Checked)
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
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage14headSR();
			}
			if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21headSR();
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
			if (rb7.Checked)
			{
				val = (ReportDocument)(object)new CReportBillBifDoubleGSTTAXIMAN();
			}
			if (rb12.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPageVerticalMar();
			}
		}
		lblDateFrom.Text = txtMemCodeFrom.Text;
		lblDateTo.Text = txtMemCodeTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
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
		val.SetParameterValue("t11", (object)cmbArrearsBifurcation.Text.Trim());
		val.SetParameterValue("t12", (object)cmbArrears.Text.Trim());
		val.SetParameterValue("t13", (object)DataGridView6.Rows[0].Cells[28].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView6.Rows[0].Cells[29].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView6.Rows[0].Cells[30].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView6.Rows[0].Cells[31].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView6.Rows[0].Cells[33].Value.ToString().Trim());
		val.SetParameterValue("PrintSign", (object)cmbSign.Text.Trim());
		val.SetParameterValue("Signpath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "Sign.jpg"));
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
		if (rb10.Checked | rb11.Checked)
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
			val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
			val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
		}
		if (rb6.Checked | rb5.Checked | rb3.Checked | rb10.Checked | rb11.Checked | rb7.Checked | rb12.Checked)
		{
			val.SetParameterValue("tbold1", (object)DataGridView6.Rows[0].Cells[40].Value.ToString().Trim());
			val.SetParameterValue("tbold2", (object)DataGridView6.Rows[0].Cells[41].Value.ToString().Trim());
			val.SetParameterValue("tbold3", (object)DataGridView6.Rows[0].Cells[42].Value.ToString().Trim());
			val.SetParameterValue("tbold4", (object)DataGridView6.Rows[0].Cells[43].Value.ToString().Trim());
			val.SetParameterValue("tbold5", (object)DataGridView6.Rows[0].Cells[44].Value.ToString().Trim());
			val.SetParameterValue("tbold6", (object)DataGridView6.Rows[0].Cells[45].Value.ToString().Trim());
			if (rb7.Checked)
			{
				val.SetParameterValue("t21", (object)txtHeading1.Text.Trim());
				val.SetParameterValue("t22", (object)txtHeading2.Text.Trim());
			}
		}
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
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
			val.SetParameterValue("PType", (object)"No.");
		}
		if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"No.");
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigPeriodRange.ShowDialog();
		if (MyProject.Forms.frmDigPeriodRange.DialogResult == DialogResult.OK)
		{
			Constant.dateRangeFrom = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
			Constant.dateRangeto = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text.Length < 10)
			{
				Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			}
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text.Length < 10)
			{
				Constant.dateRangeto = Constant.socFYEND.ToString();
			}
			Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeFrom);
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		}
	}

	private void rb1_Click(object sender, EventArgs e)
	{
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
	}

	private void btnPdfFile_Click(object sender, EventArgs e)
	{
		pb1.Visible = true;
		pb1.Value = 0;
		GetFillGrid();
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 98;
		DataGridView7.Rows.Add();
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
		DataGridView7.Columns[38].Name = "H1";
		DataGridView7.Columns[39].Name = "H2";
		DataGridView7.Columns[40].Name = "H3";
		DataGridView7.Columns[41].Name = "H4";
		DataGridView7.Columns[42].Name = "H5";
		DataGridView7.Columns[43].Name = "H6";
		DataGridView7.Columns[44].Name = "H7";
		DataGridView7.Columns[45].Name = "H8";
		DataGridView7.Columns[46].Name = "H9";
		DataGridView7.Columns[47].Name = "H10";
		DataGridView7.Columns[48].Name = "H11";
		DataGridView7.Columns[49].Name = "H12";
		DataGridView7.Columns[50].Name = "H13";
		DataGridView7.Columns[51].Name = "H14";
		DataGridView7.Columns[52].Name = "H15";
		DataGridView7.Columns[53].Name = "H16";
		DataGridView7.Columns[54].Name = "H17";
		DataGridView7.Columns[55].Name = "H18";
		DataGridView7.Columns[56].Name = "H19";
		DataGridView7.Columns[57].Name = "H20";
		DataGridView7.Columns[58].Name = "H21";
		DataGridView7.Columns[59].Name = "C60";
		DataGridView7.Columns[60].Name = "C61";
		DataGridView7.Columns[61].Name = "C62";
		DataGridView7.Columns[62].Name = "C63";
		DataGridView7.Columns[63].Name = "C64";
		DataGridView7.Columns[64].Name = "C65";
		DataGridView7.Columns[65].Name = "C66";
		DataGridView7.Columns[66].Name = "C67";
		DataGridView7.Columns[67].Name = "C68";
		DataGridView7.Columns[68].Name = "C69";
		DataGridView7.Columns[69].Name = "C70";
		DataGridView7.Columns[70].Name = "C71";
		DataGridView7.Columns[71].Name = "C72";
		DataGridView7.Columns[72].Name = "C73";
		DataGridView7.Columns[73].Name = "C74";
		DataGridView7.Columns[74].Name = "H22";
		DataGridView7.Columns[75].Name = "K1";
		DataGridView7.Columns[76].Name = "K2";
		DataGridView7.Columns[77].Name = "K3";
		DataGridView7.Columns[78].Name = "K4";
		DataGridView7.Columns[79].Name = "K5";
		DataGridView7.Columns[80].Name = "K6";
		DataGridView7.Columns[81].Name = "K7";
		DataGridView7.Columns[82].Name = "K8";
		DataGridView7.Columns[83].Name = "K9";
		DataGridView7.Columns[84].Name = "K10";
		DataGridView7.Columns[85].Name = "K11";
		DataGridView7.Columns[86].Name = "K12";
		DataGridView7.Columns[87].Name = "K13";
		DataGridView7.Columns[88].Name = "K14";
		DataGridView7.Columns[89].Name = "K15";
		DataGridView7.Columns[90].Name = "K16";
		DataGridView7.Columns[91].Name = "K17";
		DataGridView7.Columns[92].Name = "K18";
		DataGridView7.Columns[93].Name = "K19";
		DataGridView7.Columns[94].Name = "K20";
		DataGridView7.Columns[95].Name = "K21";
		DataGridView7.Columns[96].Name = "K22";
		DataGridView7.Columns[97].Name = "K23";
		DataGridView7.Columns[0].HeaderText = "Bill No.";
		DataGridView7.Columns[1].HeaderText = "Bill Date";
		DataGridView7.Columns[2].HeaderText = "Mem Code";
		DataGridView7.Columns[3].HeaderText = "Mem.Name";
		DataGridView7.Columns[4].HeaderText = "Period";
		DataGridView7.Columns[5].HeaderText = "Interest";
		DataGridView7.Columns[6].HeaderText = "Principal";
		DataGridView7.Columns[7].HeaderText = "Total";
		DataGridView7.Columns[8].HeaderText = "Due Date";
		DataGridView7.Columns[9].HeaderText = "Particular1";
		DataGridView7.Columns[10].HeaderText = "Particular2";
		DataGridView7.ClearSelection();
		DataGridView7.Columns[32].HeaderText = "Interest";
		DataGridView7.Columns[33].HeaderText = "Total Bill";
		DataGridView7.Columns[34].HeaderText = "Arr. Principle";
		DataGridView7.Columns[35].HeaderText = "Arr. Interest";
		DataGridView7.Columns[36].HeaderText = "Arr. Total";
		DataGridView7.Columns[37].HeaderText = "Total Dues";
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
				int num5 = 0;
				int num6;
				do
				{
					DataGridView7.Rows[0].Cells[num5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[num5].Value);
					num5++;
					num6 = num5;
					num4 = 97;
				}
				while (num6 <= num4);
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace("/", "__");
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace("\\", "__");
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace("*", "__");
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace(":", "__");
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace("?", "__");
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace("<", "__");
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace(">", "__");
				DataGridView7.Rows[0].Cells[2].Value = DataGridView7.Rows[0].Cells[2].Value.ToString().Replace("|", "__");
				PrintBill();
				pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView2.RowCount + 1) * 100.0);
				num2++;
			}
			Close();
		}
	}

	public DataSet PrintBill()
	{
		//IL_2385: Unknown result type (might be due to invalid IL or missing references)
		//IL_2283: Unknown result type (might be due to invalid IL or missing references)
		//IL_228a: Expected O, but got Unknown
		//IL_228a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2291: Expected O, but got Unknown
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView7.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C74"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["K23"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbSrNo.Text, "No", false) == 0)
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPage();
			}
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage14head();
			}
			if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21head();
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
			if (rb7.Checked)
			{
				val = (ReportDocument)(object)new CReportBillBifDoubleGSTTAXIMAN();
			}
		}
		else
		{
			if (rb3.Checked)
			{
				val = (ReportDocument)(object)new CReportBillHalfPageSR();
			}
			if (rb4.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage14headSR();
			}
			if (rb9.Checked)
			{
				val = (ReportDocument)(object)new CReportBillFullPage21headSR();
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
			if (rb7.Checked)
			{
				val = (ReportDocument)(object)new CReportBillBifDoubleGSTTAXIMAN();
			}
		}
		lblDateFrom.Text = mtxtDateFrom.Text;
		lblDateTo.Text = mtxtDateTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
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
		val.SetParameterValue("t11", (object)cmbArrearsBifurcation.Text.Trim());
		val.SetParameterValue("t12", (object)cmbArrears.Text.Trim());
		val.SetParameterValue("t13", (object)DataGridView6.Rows[0].Cells[28].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView6.Rows[0].Cells[29].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView6.Rows[0].Cells[30].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView6.Rows[0].Cells[31].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView6.Rows[0].Cells[33].Value.ToString().Trim());
		val.SetParameterValue("PrintSign", (object)cmbSign.Text.Trim());
		val.SetParameterValue("Signpath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "Sign.jpg"));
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
		if (rb10.Checked | rb11.Checked)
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
			val.SetParameterValue("PrintQRcode", (object)cmbQRcode.Text.Trim());
			val.SetParameterValue("QRcodepath", (object)(Constant.socDataPath + "\\" + Constant.Clientcode.ToString().Trim() + "QRcode.jpg"));
		}
		if (rb6.Checked | rb5.Checked | rb3.Checked | rb10.Checked | rb11.Checked | rb7.Checked)
		{
			val.SetParameterValue("tbold1", (object)DataGridView6.Rows[0].Cells[40].Value.ToString().Trim());
			val.SetParameterValue("tbold2", (object)DataGridView6.Rows[0].Cells[41].Value.ToString().Trim());
			val.SetParameterValue("tbold3", (object)DataGridView6.Rows[0].Cells[42].Value.ToString().Trim());
			val.SetParameterValue("tbold4", (object)DataGridView6.Rows[0].Cells[43].Value.ToString().Trim());
			val.SetParameterValue("tbold5", (object)DataGridView6.Rows[0].Cells[44].Value.ToString().Trim());
			val.SetParameterValue("tbold6", (object)DataGridView6.Rows[0].Cells[45].Value.ToString().Trim());
			if (rb7.Checked)
			{
				val.SetParameterValue("t21", (object)txtHeading1.Text.Trim());
				val.SetParameterValue("t22", (object)txtHeading2.Text.Trim());
			}
		}
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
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
			if (rb11.Checked)
			{
				val.SetParameterValue("printbreceipt", (object)cmbshowblankreceipt.Text.Trim());
			}
		}
		if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"No.");
		}
		if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"No.");
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfFile\\Bill\\" + DataGridView7.Rows[0].Cells[2].Value.ToString().Trim() + "_" + DataGridView7.Rows[0].Cells[0].Value.ToString().Trim() + "_Bill.pdf";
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
			txtMemCodeFrom.Focus();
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
			cmbZero.Focus();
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
			rb3.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtNoFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNoTo.Focus();
		}
	}

	private void txtNoTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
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
			btnPrint.Focus();
		}
	}
}
