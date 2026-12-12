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
public class frmReportMemberBillRegisterNewGST : Form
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
	private System.Windows.Forms.GroupBox _grpShowReport;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("btnPrint")]
	private System.Windows.Forms.Button _btnPrint;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("lblDateFrom")]
	private System.Windows.Forms.Label _lblDateFrom;

	[AccessedThroughProperty("lblDateTo")]
	private System.Windows.Forms.Label _lblDateTo;

	[AccessedThroughProperty("lblMemNameFrom")]
	private System.Windows.Forms.Label _lblMemNameFrom;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private System.Windows.Forms.TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("btnListFrom")]
	private System.Windows.Forms.Button _btnListFrom;

	[AccessedThroughProperty("lblMemNameTo")]
	private System.Windows.Forms.Label _lblMemNameTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private System.Windows.Forms.TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListTo")]
	private System.Windows.Forms.Button _btnListTo;

	[AccessedThroughProperty("lblMemCodeFrom")]
	private System.Windows.Forms.Label _lblMemCodeFrom;

	[AccessedThroughProperty("lblMemIdFrom")]
	private System.Windows.Forms.Label _lblMemIdFrom;

	[AccessedThroughProperty("lblMemCodeTo")]
	private System.Windows.Forms.Label _lblMemCodeTo;

	[AccessedThroughProperty("lblMemIdTo")]
	private System.Windows.Forms.Label _lblMemIdTo;

	[AccessedThroughProperty("GroupBox2")]
	private System.Windows.Forms.GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox1")]
	private System.Windows.Forms.GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("grpSearch")]
	private System.Windows.Forms.GroupBox _grpSearch;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private System.Windows.Forms.TextBox _txtSearch;

	[AccessedThroughProperty("grpPrint")]
	private System.Windows.Forms.GroupBox _grpPrint;

	[AccessedThroughProperty("btnCancel")]
	private System.Windows.Forms.Button _btnCancel;

	[AccessedThroughProperty("btnPrintRegister")]
	private System.Windows.Forms.Button _btnPrintRegister;

	[AccessedThroughProperty("cmbShowArrears")]
	private ComboBox _cmbShowArrears;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("cmbShowName")]
	private ComboBox _cmbShowName;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("grpVisible")]
	private System.Windows.Forms.GroupBox _grpVisible;

	[AccessedThroughProperty("GroupBox3")]
	private System.Windows.Forms.GroupBox _GroupBox3;

	[AccessedThroughProperty("txtNoTo")]
	private System.Windows.Forms.TextBox _txtNoTo;

	[AccessedThroughProperty("txtNoFrom")]
	private System.Windows.Forms.TextBox _txtNoFrom;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("cmbSortType")]
	private ComboBox _cmbSortType;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("lblType")]
	private System.Windows.Forms.Label _lblType;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("cmbVertical")]
	private ComboBox _cmbVertical;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("cmbArea")]
	private ComboBox _cmbArea;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("btnExport")]
	private System.Windows.Forms.Button _btnExport;

	[AccessedThroughProperty("grpExport")]
	private System.Windows.Forms.GroupBox _grpExport;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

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

	internal virtual System.Windows.Forms.Label lblMemNameFrom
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

	internal virtual System.Windows.Forms.TextBox txtMemCodeFrom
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

	internal virtual System.Windows.Forms.Button btnListFrom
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

	internal virtual System.Windows.Forms.Label lblMemNameTo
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

	internal virtual System.Windows.Forms.TextBox txtMemCodeTo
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

	internal virtual System.Windows.Forms.Button btnListTo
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

	internal virtual System.Windows.Forms.Label lblMemCodeFrom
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

	internal virtual System.Windows.Forms.Label lblMemIdFrom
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

	internal virtual System.Windows.Forms.Label lblMemCodeTo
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

	internal virtual System.Windows.Forms.Label lblMemIdTo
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

	internal virtual System.Windows.Forms.GroupBox GroupBox2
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

	internal virtual System.Windows.Forms.GroupBox GroupBox1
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

	internal virtual System.Windows.Forms.GroupBox grpSearch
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
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged -= value2;
			}
			_cmbSearch = value;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox txtSearch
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
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged -= value2;
			}
			_txtSearch = value;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged += value2;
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

	internal virtual System.Windows.Forms.Button btnCancel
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

	internal virtual System.Windows.Forms.Button btnPrintRegister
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
			KeyEventHandler value2 = cmbShowArrears_KeyDown;
			if (_cmbShowArrears != null)
			{
				_cmbShowArrears.KeyDown -= value2;
			}
			_cmbShowArrears = value;
			if (_cmbShowArrears != null)
			{
				_cmbShowArrears.KeyDown += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label3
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
			KeyEventHandler value2 = cmbReportType_KeyDown;
			EventHandler value3 = cmbReportType_SelectedIndexChanged;
			EventHandler value4 = cmbReportType_Validated;
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown -= value2;
				_cmbReportType.SelectedIndexChanged -= value3;
				_cmbReportType.Validated -= value4;
			}
			_cmbReportType = value;
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown += value2;
				_cmbReportType.SelectedIndexChanged += value3;
				_cmbReportType.Validated += value4;
			}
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
			KeyEventHandler value2 = cmbShowName_KeyDown;
			if (_cmbShowName != null)
			{
				_cmbShowName.KeyDown -= value2;
			}
			_cmbShowName = value;
			if (_cmbShowName != null)
			{
				_cmbShowName.KeyDown += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label6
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

	internal virtual System.Windows.Forms.GroupBox GroupBox3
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

	internal virtual System.Windows.Forms.TextBox txtNoTo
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
			EventHandler value2 = txtNoTo_LostFocus;
			KeyEventHandler value3 = txtNoTo_KeyDown;
			if (_txtNoTo != null)
			{
				_txtNoTo.LostFocus -= value2;
				_txtNoTo.KeyDown -= value3;
			}
			_txtNoTo = value;
			if (_txtNoTo != null)
			{
				_txtNoTo.LostFocus += value2;
				_txtNoTo.KeyDown += value3;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox txtNoFrom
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
			EventHandler value2 = txtNoFrom_LostFocus;
			KeyEventHandler value3 = txtNoFrom_KeyDown;
			if (_txtNoFrom != null)
			{
				_txtNoFrom.LostFocus -= value2;
				_txtNoFrom.KeyDown -= value3;
			}
			_txtNoFrom = value;
			if (_txtNoFrom != null)
			{
				_txtNoFrom.LostFocus += value2;
				_txtNoFrom.KeyDown += value3;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label5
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

	internal virtual System.Windows.Forms.Label Label7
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

	internal virtual System.Windows.Forms.Label Label8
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
			KeyEventHandler value2 = cmbSortType_KeyDown;
			if (_cmbSortType != null)
			{
				_cmbSortType.KeyDown -= value2;
			}
			_cmbSortType = value;
			if (_cmbSortType != null)
			{
				_cmbSortType.KeyDown += value2;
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

	internal virtual System.Windows.Forms.Label lblType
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

	internal virtual System.Windows.Forms.Label Label9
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
			KeyEventHandler value2 = cmbVertical_KeyDown;
			if (_cmbVertical != null)
			{
				_cmbVertical.KeyDown -= value2;
			}
			_cmbVertical = value;
			if (_cmbVertical != null)
			{
				_cmbVertical.KeyDown += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label10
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

	internal virtual System.Windows.Forms.Label Label11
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

	internal virtual System.Windows.Forms.GroupBox grpExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpExport = value;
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

	[DebuggerNonUserCode]
	public frmReportMemberBillRegisterNewGST()
	{
		base.KeyDown += frmReportMemberBillRegisterNewGST_KeyDown;
		base.Load += frmReportMemberBillRegisterNewGST_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemberBillRegisterNewGST));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.cmbSortType = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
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
		this.grpSearch = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.cmbArea = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.cmbVertical = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.cmbShowName = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.cmbShowArrears = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.btnExport = new System.Windows.Forms.Button();
		this.grpExport = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpShowReport.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpSearch.SuspendLayout();
		this.grpPrint.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.grpExport.SuspendLayout();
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
		location = new System.Drawing.Point(22, 19);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 3;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(89, 11);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 24;
		this.grpShowReport.Controls.Add(this.Label8);
		this.grpShowReport.Controls.Add(this.cmbSortType);
		this.grpShowReport.Controls.Add(this.GroupBox3);
		this.grpShowReport.Controls.Add(this.GroupBox2);
		this.grpShowReport.Controls.Add(this.GroupBox1);
		this.grpShowReport.Controls.Add(this.btnPrint);
		System.Windows.Forms.GroupBox groupBox = this.grpShowReport;
		location = new System.Drawing.Point(806, 5);
		groupBox.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShowReport;
		size = new System.Drawing.Size(174, 281);
		groupBox2.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(14, 207);
		label.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label2 = this.Label8;
		size = new System.Drawing.Size(41, 13);
		label2.Size = size;
		this.Label8.TabIndex = 46;
		this.Label8.Text = "Sort By";
		this.cmbSortType.FormattingEnabled = true;
		this.cmbSortType.Items.AddRange(new object[3] { "No", "Date", "Code" });
		System.Windows.Forms.ComboBox comboBox = this.cmbSortType;
		location = new System.Drawing.Point(89, 204);
		comboBox.Location = location;
		this.cmbSortType.Name = "cmbSortType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSortType;
		size = new System.Drawing.Size(79, 21);
		comboBox2.Size = size;
		this.cmbSortType.TabIndex = 12;
		this.cmbSortType.Text = "No";
		this.GroupBox3.Controls.Add(this.txtNoTo);
		this.GroupBox3.Controls.Add(this.txtNoFrom);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(1, 136);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(171, 61);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "No. Range";
		System.Windows.Forms.TextBox textBox = this.txtNoTo;
		location = new System.Drawing.Point(88, 38);
		textBox.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox2 = this.txtNoTo;
		size = new System.Drawing.Size(78, 20);
		textBox2.Size = size;
		this.txtNoTo.TabIndex = 11;
		this.txtNoTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox3 = this.txtNoFrom;
		location = new System.Drawing.Point(88, 15);
		textBox3.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox4.Size = size;
		this.txtNoFrom.TabIndex = 10;
		this.txtNoFrom.Text = "1";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(13, 40);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label5.TabIndex = 43;
		this.Label5.Text = "To";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label7;
		location = new System.Drawing.Point(13, 17);
		label5.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label6 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label7.TabIndex = 42;
		this.Label7.Text = "From";
		this.GroupBox2.Controls.Add(this.mtxtDateFrom);
		this.GroupBox2.Controls.Add(this.mtxtDateTo);
		this.GroupBox2.Controls.Add(this.lblDateTo);
		this.GroupBox2.Controls.Add(this.lblDateFrom);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(1, 73);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(171, 62);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 6;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Period Range";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(89, 12);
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
		location = new System.Drawing.Point(89, 37);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 8;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDateTo;
		location = new System.Drawing.Point(13, 42);
		label7.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label8 = this.lblDateTo;
		size = new System.Drawing.Size(20, 13);
		label8.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "To";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateFrom;
		location = new System.Drawing.Point(13, 17);
		label9.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label10 = this.lblDateFrom;
		size = new System.Drawing.Size(30, 13);
		label10.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "From";
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btnListTo);
		this.GroupBox1.Controls.Add(this.txtMemCodeTo);
		this.GroupBox1.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(172, 77);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(13, 51);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label12.Size = size;
		this.Label2.TabIndex = 97;
		this.Label2.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(64, 19);
		textBox5.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox6.Size = size;
		this.txtMemCodeFrom.TabIndex = 2;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(13, 25);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label14.Size = size;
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
		System.Windows.Forms.TextBox textBox7 = this.txtMemCodeTo;
		location = new System.Drawing.Point(64, 48);
		textBox7.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox8 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox8.Size = size;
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
		location = new System.Drawing.Point(44, 234);
		button5.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button6 = this.btnPrint;
		size = new System.Drawing.Size(100, 39);
		button6.Size = size;
		this.btnPrint.TabIndex = 13;
		this.btnPrint.Text = "&Show Report";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.lblMemCodeTo.AutoSize = true;
		this.lblMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label15 = this.lblMemCodeTo;
		location = new System.Drawing.Point(96, 11);
		label15.Location = location;
		this.lblMemCodeTo.Name = "lblMemCodeTo";
		System.Windows.Forms.Label label16 = this.lblMemCodeTo;
		size = new System.Drawing.Size(45, 16);
		label16.Size = size;
		this.lblMemCodeTo.TabIndex = 99;
		this.lblMemCodeTo.Text = "Code";
		this.lblMemIdTo.AutoSize = true;
		this.lblMemIdTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label17 = this.lblMemIdTo;
		location = new System.Drawing.Point(126, 16);
		label17.Location = location;
		this.lblMemIdTo.Name = "lblMemIdTo";
		System.Windows.Forms.Label label18 = this.lblMemIdTo;
		size = new System.Drawing.Size(45, 16);
		label18.Size = size;
		this.lblMemIdTo.TabIndex = 98;
		this.lblMemIdTo.Text = "Code";
		this.lblMemIdFrom.AutoSize = true;
		this.lblMemIdFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.lblMemIdFrom;
		location = new System.Drawing.Point(126, 11);
		label19.Location = location;
		this.lblMemIdFrom.Name = "lblMemIdFrom";
		System.Windows.Forms.Label label20 = this.lblMemIdFrom;
		size = new System.Drawing.Size(45, 16);
		label20.Size = size;
		this.lblMemIdFrom.TabIndex = 97;
		this.lblMemIdFrom.Text = "Code";
		this.lblMemCodeFrom.AutoSize = true;
		this.lblMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label21 = this.lblMemCodeFrom;
		location = new System.Drawing.Point(22, 14);
		label21.Location = location;
		this.lblMemCodeFrom.Name = "lblMemCodeFrom";
		System.Windows.Forms.Label label22 = this.lblMemCodeFrom;
		size = new System.Drawing.Size(45, 16);
		label22.Size = size;
		this.lblMemCodeFrom.TabIndex = 96;
		this.lblMemCodeFrom.Text = "Code";
		this.lblMemNameFrom.AutoSize = true;
		this.lblMemNameFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label23 = this.lblMemNameFrom;
		location = new System.Drawing.Point(22, 13);
		label23.Location = location;
		this.lblMemNameFrom.Name = "lblMemNameFrom";
		System.Windows.Forms.Label label24 = this.lblMemNameFrom;
		size = new System.Drawing.Size(10, 13);
		label24.Size = size;
		this.lblMemNameFrom.TabIndex = 95;
		this.lblMemNameFrom.Text = ".";
		this.lblMemNameTo.AutoSize = true;
		this.lblMemNameTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label25 = this.lblMemNameTo;
		location = new System.Drawing.Point(73, 13);
		label25.Location = location;
		this.lblMemNameTo.Name = "lblMemNameTo";
		System.Windows.Forms.Label label26 = this.lblMemNameTo;
		size = new System.Drawing.Size(10, 13);
		label26.Size = size;
		this.lblMemNameTo.TabIndex = 92;
		this.lblMemNameTo.Text = ".";
		this.grpSearch.Controls.Add(this.cmbSearch);
		this.grpSearch.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSearch;
		location = new System.Drawing.Point(17, 11);
		groupBox9.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearch;
		size = new System.Drawing.Size(13, 10);
		groupBox10.Size = size;
		this.grpSearch.TabIndex = 14;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[12]
		{
			"Code1", "Name", "Type-No", "Principal Amount", "Interest Amount", "Debit Amount", "Credit Amount", "Balance Amount", "Cheque No.", "Bank Name",
			"Narration1", "Narration2"
		});
		System.Windows.Forms.ComboBox comboBox3 = this.cmbSearch;
		location = new System.Drawing.Point(10, 19);
		comboBox3.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbSearch;
		size = new System.Drawing.Size(153, 21);
		comboBox4.Size = size;
		this.cmbSearch.TabIndex = 15;
		System.Windows.Forms.TextBox textBox9 = this.txtSearch;
		location = new System.Drawing.Point(10, 54);
		textBox9.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox10 = this.txtSearch;
		size = new System.Drawing.Size(153, 20);
		textBox10.Size = size;
		this.txtSearch.TabIndex = 16;
		this.grpPrint.Controls.Add(this.cmbArea);
		this.grpPrint.Controls.Add(this.Label11);
		this.grpPrint.Controls.Add(this.cmbVertical);
		this.grpPrint.Controls.Add(this.Label10);
		this.grpPrint.Controls.Add(this.cmbNarration);
		this.grpPrint.Controls.Add(this.Label9);
		this.grpPrint.Controls.Add(this.cmbShowName);
		this.grpPrint.Controls.Add(this.Label6);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.cmbShowArrears);
		this.grpPrint.Controls.Add(this.Label3);
		this.grpPrint.Controls.Add(this.cmbReportType);
		this.grpPrint.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox11 = this.grpPrint;
		location = new System.Drawing.Point(17, 33);
		groupBox11.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox12 = this.grpPrint;
		size = new System.Drawing.Size(18, 29);
		groupBox12.Size = size;
		this.grpPrint.TabIndex = 17;
		this.grpPrint.TabStop = false;
		this.cmbArea.FormattingEnabled = true;
		this.cmbArea.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbArea;
		location = new System.Drawing.Point(102, 103);
		comboBox5.Location = location;
		this.cmbArea.Name = "cmbArea";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbArea;
		size = new System.Drawing.Size(57, 21);
		comboBox6.Size = size;
		this.cmbArea.TabIndex = 50;
		this.cmbArea.Text = "No";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label11;
		location = new System.Drawing.Point(12, 106);
		label27.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label28 = this.Label11;
		size = new System.Drawing.Size(59, 13);
		label28.Size = size;
		this.Label11.TabIndex = 51;
		this.Label11.Text = "Show Area";
		this.cmbVertical.FormattingEnabled = true;
		this.cmbVertical.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbVertical;
		location = new System.Drawing.Point(103, 124);
		comboBox7.Location = location;
		this.cmbVertical.Name = "cmbVertical";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbVertical;
		size = new System.Drawing.Size(57, 21);
		comboBox8.Size = size;
		this.cmbVertical.TabIndex = 22;
		this.cmbVertical.Text = "No";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label10;
		location = new System.Drawing.Point(13, 127);
		label29.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label30 = this.Label10;
		size = new System.Drawing.Size(42, 13);
		label30.Size = size;
		this.Label10.TabIndex = 49;
		this.Label10.Text = "Vertical";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbNarration;
		location = new System.Drawing.Point(103, 82);
		comboBox9.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox10.Size = size;
		this.cmbNarration.TabIndex = 21;
		this.cmbNarration.Text = "No";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label9;
		location = new System.Drawing.Point(13, 85);
		label31.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label32 = this.Label9;
		size = new System.Drawing.Size(80, 13);
		label32.Size = size;
		this.Label9.TabIndex = 47;
		this.Label9.Text = "Show Narration";
		this.cmbShowName.FormattingEnabled = true;
		this.cmbShowName.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbShowName;
		location = new System.Drawing.Point(103, 59);
		comboBox11.Location = location;
		this.cmbShowName.Name = "cmbShowName";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbShowName;
		size = new System.Drawing.Size(57, 21);
		comboBox12.Size = size;
		this.cmbShowName.TabIndex = 20;
		this.cmbShowName.Text = "No";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label6;
		location = new System.Drawing.Point(13, 62);
		label33.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label34 = this.Label6;
		size = new System.Drawing.Size(65, 13);
		label34.Size = size;
		this.Label6.TabIndex = 45;
		this.Label6.Text = "Show Name";
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnPrintRegister;
		location = new System.Drawing.Point(17, 147);
		button7.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button8 = this.btnPrintRegister;
		size = new System.Drawing.Size(64, 33);
		button8.Size = size;
		this.btnPrintRegister.TabIndex = 23;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.cmbShowArrears.FormattingEnabled = true;
		this.cmbShowArrears.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbShowArrears;
		location = new System.Drawing.Point(103, 36);
		comboBox13.Location = location;
		this.cmbShowArrears.Name = "cmbShowArrears";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbShowArrears;
		size = new System.Drawing.Size(57, 21);
		comboBox14.Size = size;
		this.cmbShowArrears.TabIndex = 19;
		this.cmbShowArrears.Text = "Yes";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label3;
		location = new System.Drawing.Point(13, 40);
		label35.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label36 = this.Label3;
		size = new System.Drawing.Size(70, 13);
		label36.Size = size;
		this.Label3.TabIndex = 26;
		this.Label3.Text = "Show Arrears";
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[3] { "14 Head", "21 Head", "Data Sheet" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbReportType;
		location = new System.Drawing.Point(92, 13);
		comboBox15.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbReportType;
		size = new System.Drawing.Size(68, 21);
		comboBox16.Size = size;
		this.cmbReportType.TabIndex = 18;
		this.cmbReportType.Text = "14 Head";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label4;
		location = new System.Drawing.Point(13, 17);
		label37.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label38 = this.Label4;
		size = new System.Drawing.Size(66, 13);
		label38.Size = size;
		this.Label4.TabIndex = 34;
		this.Label4.Text = "Report Type";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(39, 66);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnCancel.TabIndex = 24;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(563, 471);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 32);
		button12.Size = size;
		this.Button2.TabIndex = 101;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView10);
		this.grpVisible.Controls.Add(this.DataGridView11);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.grpPrint);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.grpSearch);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblMemIdTo);
		this.grpVisible.Controls.Add(this.lblMemCodeTo);
		this.grpVisible.Controls.Add(this.lblMemIdFrom);
		this.grpVisible.Controls.Add(this.lblMemCodeFrom);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.lblMemNameTo);
		this.grpVisible.Controls.Add(this.lblMemNameFrom);
		System.Windows.Forms.GroupBox groupBox13 = this.grpVisible;
		location = new System.Drawing.Point(809, 311);
		groupBox13.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox14 = this.grpVisible;
		size = new System.Drawing.Size(171, 63);
		groupBox14.Size = size;
		this.grpVisible.TabIndex = 100;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView10;
		location = new System.Drawing.Point(74, 41);
		dataGridView11.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView10;
		size = new System.Drawing.Size(14, 10);
		dataGridView12.Size = size;
		this.DataGridView10.TabIndex = 105;
		this.DataGridView11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView11;
		location = new System.Drawing.Point(99, 44);
		dataGridView13.Location = location;
		this.DataGridView11.Name = "DataGridView11";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView11;
		size = new System.Drawing.Size(11, 15);
		dataGridView14.Size = size;
		this.DataGridView11.TabIndex = 106;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView7;
		location = new System.Drawing.Point(80, 16);
		dataGridView15.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView7.TabIndex = 102;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView8;
		location = new System.Drawing.Point(54, 16);
		dataGridView17.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView18.Size = size;
		this.DataGridView8.TabIndex = 103;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView6;
		location = new System.Drawing.Point(67, 16);
		dataGridView19.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView20.Size = size;
		this.DataGridView6.TabIndex = 101;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label39 = this.lblType;
		location = new System.Drawing.Point(93, 17);
		label39.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label40 = this.lblType;
		size = new System.Drawing.Size(27, 13);
		label40.Size = size;
		this.lblType.TabIndex = 47;
		this.lblType.Text = "MBil";
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView21 = this.DataGridView9;
		location = new System.Drawing.Point(-2, 0);
		dataGridView21.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView22 = this.DataGridView9;
		size = new System.Drawing.Size(805, 576);
		dataGridView22.Size = size;
		this.DataGridView9.TabIndex = 102;
		System.Windows.Forms.Button button13 = this.btnExport;
		location = new System.Drawing.Point(38, 21);
		button13.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button14 = this.btnExport;
		size = new System.Drawing.Size(100, 39);
		button14.Size = size;
		this.btnExport.TabIndex = 103;
		this.btnExport.Text = "&Export to Excel";
		this.btnExport.UseVisualStyleBackColor = true;
		this.grpExport.Controls.Add(this.btnExport);
		this.grpExport.Controls.Add(this.btnCancel);
		System.Windows.Forms.GroupBox groupBox15 = this.grpExport;
		location = new System.Drawing.Point(809, 395);
		groupBox15.Location = location;
		this.grpExport.Name = "grpExport";
		System.Windows.Forms.GroupBox groupBox16 = this.grpExport;
		size = new System.Drawing.Size(171, 117);
		groupBox16.Size = size;
		this.grpExport.TabIndex = 104;
		this.grpExport.TabStop = false;
		this.grpExport.Text = "GroupBox4";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 573);
		this.ClientSize = size;
		this.Controls.Add(this.grpExport);
		this.Controls.Add(this.DataGridView9);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemberBillRegisterNewGST";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Account";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpSearch.ResumeLayout(false);
		this.grpSearch.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.grpExport.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmReportMemberBillRegisterNewGST_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemberBillRegisterNewGST_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpSearch.Visible = false;
		grpExport.Visible = false;
		grpShowReport.Enabled = true;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		if ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
		{
			cmbShowArrears.Text = "No";
		}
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
		txtSearch.Text = "";
		GetFillGrid();
		grpExport.Visible = true;
		grpPrint.Visible = false;
		grpSearch.Visible = false;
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
		System.Data.DataTable dataTable = new System.Data.DataTable("SocMemberLedger");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocMember.* FROM SocMember WHERE (SocMember.MemCode>='" + lblMemCodeFrom.Text + "' AND SocMember.MemCode<='" + lblMemCodeTo.Text + "' ) ORDER BY SocMember.MemCode asc", oleDbConnection);
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) < #" + Constant.dateRangeFrom + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", oleDbConnection);
		System.Data.DataTable dataTable3 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView3.DataSource = dataTable3;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
		System.Data.DataTable dataTable4 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView6.DataSource = dataTable4;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		System.Data.DataTable dataTable5 = new System.Data.DataTable("SocInfo");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView11.DataSource = dataTable5;
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 42;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 42;
		DataGridView5.Columns[0].HeaderText = "No";
		DataGridView5.Columns[1].HeaderText = "Date";
		DataGridView5.Columns[2].HeaderText = "Code";
		DataGridView5.Columns[3].HeaderText = "Name";
		DataGridView5.Columns[4].HeaderText = "Area";
		DataGridView5.Columns[5].HeaderText = "GST No.";
		DataGridView5.Columns[6].HeaderText = "Period";
		checked
		{
			int num = DataGridView6.RowCount - 1;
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
				DataGridView5.Columns[num2 + 7].HeaderText = Conversions.ToString(DataGridView6.Rows[num2].Cells[3].Value);
				DataGridView5.Columns[num2 + 7].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[num2 + 7].ValueType = typeof(double);
				DataGridView5.Columns[num2 + 7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				num2++;
			}
			DataGridView5.Columns[7 + DataGridView6.RowCount].HeaderText = "Priniciple";
			DataGridView5.Columns[8 + DataGridView6.RowCount].HeaderText = "Interest";
			DataGridView5.Columns[9 + DataGridView6.RowCount].HeaderText = "Total";
			DataGridView5.Columns[10 + DataGridView6.RowCount].HeaderText = "Arrears";
			DataGridView5.Columns[11 + DataGridView6.RowCount].HeaderText = "Total Bill";
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[9 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[10 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[11 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[7 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[8 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[9 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[10 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[11 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[9 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[10 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[11 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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
			DataGridView5.Columns[16].Width = 100;
			DataGridView5.Columns[17].Width = 100;
			DataGridView5.Columns[0].Frozen = true;
			DataGridView5.Columns[1].Frozen = true;
			int num5 = 17 + DataGridView6.RowCount;
			while (true)
			{
				int num6 = num5;
				num4 = 40;
				if (num6 > num4)
				{
					break;
				}
				DataGridView5.Columns[num5].Visible = false;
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
				num4 = num11;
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
						if ((Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString().Trim(), lblType.Text, false) == 0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[7].Value)) >= Conversion.Val(txtNoFrom.Text)) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[7].Value)) <= Conversion.Val(txtNoTo.Text)))
						{
							num7++;
							DataGridView4.Rows.Add();
							DataGridView4.Rows[(int)num7].Cells[2].Value = DataGridView2.Rows[num12].Cells[2].Value.ToString().Trim();
							DataGridView4.Rows[(int)num7].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[9].Value);
							DataGridView4.Rows[(int)num7].Cells[1].Value = DataGridView1.Rows[num18].Cells[5].Value.ToString().Substring(0, 10);
							DataGridView4.Rows[(int)num7].Cells[0].Value = Conversion.Val(DataGridView1.Rows[num18].Cells[7].Value.ToString());
							DataGridView4.Rows[(int)num7].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[18].Value);
							DataGridView4.Rows[(int)num7].Cells[40].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[8].Value);
							DataGridView4.Rows[(int)num7].Cells[41].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[34].Value);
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
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView4.Rows[(int)num7].Cells[5 + num21].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num21 + 22].Value));
									array[5 + num21] = Conversion.Val((object)array[5 + num21]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num21 + 22].Value));
								}
								else
								{
									DataGridView4.Rows[(int)num7].Cells[5 + num21].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num21 + 22].Value));
									array[5 + num21] = Conversion.Val((object)array[5 + num21]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[num21 + 22].Value));
								}
								num21++;
							}
							if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
							{
								DataGridView4.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[10].Value));
								DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
								DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10);
								DataGridView4.Rows[(int)num7].Cells[9 + DataGridView6.RowCount].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								num10 = num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							else
							{
								DataGridView4.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[10].Value));
								DataGridView4.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
								DataGridView4.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								DataGridView4.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10);
								DataGridView4.Rows[(int)num7].Cells[9 + DataGridView6.RowCount].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								num10 = num10 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
							}
							DataGridView4.Rows[(int)num7].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[14].Value);
							DataGridView4.Rows[(int)num7].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[15].Value);
							DataGridView4.Rows[(int)num7].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[16].Value);
							DataGridView4.Rows[(int)num7].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[19].Value);
							DataGridView4.Rows[(int)num7].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[20].Value);
							DataGridView4.Rows[(int)num7].Cells[15 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[21].Value);
							DateTime dateTime = Conversions.ToDate(DataGridView1.Rows[num18].Cells[5].Value);
							DataGridView4.Rows[(int)num7].Cells[16 + DataGridView6.RowCount].Value = dateTime;
							if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
							{
								array[5 + DataGridView6.RowCount] = Conversion.Val((object)array[5 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[10].Value));
								array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num10) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value));
								array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val((object)num10);
							}
							else
							{
								array[5 + DataGridView6.RowCount] = Conversion.Val((object)array[5 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[10].Value));
								array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[11].Value));
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value));
								array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val((object)num10);
							}
							array[10 + DataGridView6.RowCount] = Conversion.Val((object)array[10 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[14].Value));
						}
						else
						{
							num10 = ((Operators.CompareString(DataGridView1.Rows[num18].Cells[6].Value.ToString(), "MCrn", false) == 0) ? (num10 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value))) : (num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num18].Cells[13].Value))));
						}
					}
					num18++;
				}
				num12++;
			}
			if (Operators.CompareString(cmbSortType.Text, "No", false) == 0)
			{
				DataGridView4.Sort(DataGridView4.Columns[0], ListSortDirection.Ascending);
			}
			if (Operators.CompareString(cmbSortType.Text, "Date", false) == 0)
			{
				DataGridView4.Sort(DataGridView4.Columns[16 + DataGridView6.RowCount], ListSortDirection.Ascending);
			}
			if (Operators.CompareString(cmbSortType.Text, "Code", false) == 0)
			{
				DataGridView4.Sort(DataGridView4.Columns[2], ListSortDirection.Ascending);
			}
			num7++;
			DataGridView4.Rows.Add();
			int num23 = DataGridView6.RowCount + 4;
			int num24 = 0;
			while (true)
			{
				int num25 = num24;
				num4 = num23;
				if (num25 > num4)
				{
					break;
				}
				DataGridView4.Rows[(int)num7].Cells[5 + num24].Value = array[5 + num24];
				num24++;
			}
			DataGridView4.Rows[(int)num7].Cells[3].Value = "TOTAL";
			DataGridView4.Rows[(int)num7].Cells[17 + DataGridView6.RowCount].Value = "C";
			DataGridView4.Rows[(int)num7].Cells[41].Value = "";
			int num26 = 0;
			int num27;
			do
			{
				array[num26] = 0.0;
				num26++;
				num27 = num26;
				num4 = 39;
			}
			while (num27 <= num4);
			int num28 = DataGridView4.RowCount - 1;
			int num29 = 0;
			while (true)
			{
				int num30 = num29;
				num4 = num28;
				if (num30 > num4)
				{
					break;
				}
				if (Operators.CompareString(DataGridView4.Rows[num29].Cells[41].Value.ToString(), "", false) != 0)
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[40].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[41].Value);
					int num31 = 5;
					int num32;
					do
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num31 + 1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[num31 - 1].Value);
						array[num31] = Conversion.Val((object)array[num31]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[num31 - 1].Value));
						num31++;
						num32 = num31;
						num4 = 40;
					}
					while (num32 <= num4);
				}
				num29++;
			}
			DataGridView5.Rows.Add();
			int num33 = DataGridView6.RowCount + 10;
			int num34 = 6;
			while (true)
			{
				int num35 = num34;
				num4 = num33;
				if (num35 > num4)
				{
					break;
				}
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num34 + 1].Value = array[num34];
				num34++;
			}
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "TOTAL-GST";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17 + DataGridView6.RowCount].Value = "C";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[41].Value = "";
			int num36 = 0;
			int num37;
			do
			{
				array[num36] = 0.0;
				num36++;
				num37 = num36;
				num4 = 39;
			}
			while (num37 <= num4);
			int num38 = DataGridView4.RowCount - 1;
			int num39 = 0;
			while (true)
			{
				int num40 = num39;
				num4 = num38;
				if (num40 > num4)
				{
					break;
				}
				if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView4.Rows[num39].Cells[41].Value.ToString(), "", false) == 0), Operators.CompareObjectNotEqual(DataGridView4.Rows[num39].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))))
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[40].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[41].Value);
					int num41 = 5;
					int num42;
					do
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num41 + 1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[num41 - 1].Value);
						array[num41] = Conversion.Val((object)array[num41]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num39].Cells[num41 - 1].Value));
						num41++;
						num42 = num41;
						num4 = 40;
					}
					while (num42 <= num4);
				}
				num39++;
			}
			DataGridView5.Rows.Add();
			int num43 = DataGridView6.RowCount + 10;
			int num44 = 6;
			while (true)
			{
				int num45 = num44;
				num4 = num43;
				if (num45 > num4)
				{
					break;
				}
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num44 + 1].Value = array[num44];
				num44++;
			}
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "TOTAL-NON GST";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17 + DataGridView6.RowCount].Value = "C";
			DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[41].Value = "";
			int num46 = DataGridView4.RowCount - 1;
			int num47 = 0;
			while (true)
			{
				int num48 = num47;
				num4 = num46;
				if (num48 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num47].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num47].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num47].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num47].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num47].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num47].Cells[41].Value);
					int num49 = 5;
					int num50;
					do
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num49 + 1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num47].Cells[num49 - 1].Value);
						num49++;
						num50 = num49;
						num4 = 40;
					}
					while (num50 <= num4);
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
				}
				num47++;
			}
			DataGridView9.ReadOnly = true;
			DataGridView9.RowHeadersVisible = false;
			DataGridView9.AllowUserToAddRows = false;
			DataGridView9.RowCount = 0;
			DataGridView9.ColumnCount = 42;
			DataGridView9.Columns[0].HeaderText = "No";
			DataGridView9.Columns[1].HeaderText = "Date";
			DataGridView9.Columns[2].HeaderText = "Code";
			DataGridView9.Columns[3].HeaderText = "Name";
			DataGridView9.Columns[4].HeaderText = "Area";
			DataGridView9.Columns[5].HeaderText = "GST No.";
			DataGridView9.Columns[6].HeaderText = "Period";
			int num51 = 0;
			int num52 = DataGridView6.RowCount - 3;
			int num53 = 0;
			while (true)
			{
				int num54 = num53;
				num4 = num52;
				if (num54 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView6.Rows[num53].Cells[4].Value, (object)false, false))
				{
					DataGridView9.Columns[num51 + 7].HeaderText = Conversions.ToString(DataGridView6.Rows[num53].Cells[3].Value);
					num51++;
				}
				num53++;
			}
			DataGridView9.Columns[num51 + 7].HeaderText = "Total GST EXAMPT";
			int num55 = num51 + 1;
			int num56 = DataGridView6.RowCount - 3;
			int num57 = 0;
			while (true)
			{
				int num58 = num57;
				num4 = num56;
				if (num58 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView6.Rows[num57].Cells[4].Value, (object)true, false))
				{
					DataGridView9.Columns[num55 + 7].HeaderText = Conversions.ToString(DataGridView6.Rows[num57].Cells[3].Value);
					num55++;
				}
				num57++;
			}
			DataGridView9.Columns[num55 + 7].HeaderText = "Interest";
			num55++;
			DataGridView9.Columns[num55 + 7].HeaderText = "Total GST APPLY";
			int num59 = num55 + 1;
			int num60 = DataGridView6.RowCount - 2;
			int num61 = DataGridView6.RowCount - 1;
			int num62 = num60;
			while (true)
			{
				int num63 = num62;
				num4 = num61;
				if (num63 > num4)
				{
					break;
				}
				DataGridView9.Columns[num59 + 7].HeaderText = Conversions.ToString(DataGridView6.Rows[num62].Cells[3].Value);
				num59++;
				num62++;
			}
			DataGridView9.Columns[num59 + 7].HeaderText = "Total GST";
			num59++;
			DataGridView9.Columns[num59 + 7].HeaderText = "Total Bill";
			int num64 = DataGridView6.RowCount + 2;
			int num65 = 0;
			while (true)
			{
				int num66 = num65;
				num4 = num64;
				if (num66 > num4)
				{
					break;
				}
				DataGridView9.Columns[num65 + 7].DefaultCellStyle.Format = "N2";
				DataGridView9.Columns[num65 + 7].ValueType = typeof(double);
				DataGridView9.Columns[num65 + 7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				num65++;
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
				DataGridView9.Rows.Add();
				int num70 = 0;
				int num71;
				do
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[num70].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num68].Cells[num70].Value);
					num70++;
					num71 = num70;
					num4 = 6;
				}
				while (num71 <= num4);
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[17 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num68].Cells[17 + DataGridView6.RowCount].Value);
				int num72 = 7;
				int num73 = DataGridView6.RowCount + 9;
				int num74 = 7;
				while (true)
				{
					int num75 = num74;
					num4 = num73;
					if (num75 > num4)
					{
						break;
					}
					int num76 = DataGridView6.RowCount + 9;
					int num77 = 7;
					while (true)
					{
						int num78 = num77;
						num4 = num76;
						if (num78 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView9.Columns[num74].HeaderText.ToString(), DataGridView5.Columns[num77].HeaderText.ToString(), false) == 0)
						{
							DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[num74].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num68].Cells[num77].Value);
						}
						num77++;
					}
					num74++;
				}
				num68++;
			}
			int num79 = DataGridView9.RowCount - 1;
			int num80 = 0;
			while (true)
			{
				int num81 = num80;
				num4 = num79;
				if (num81 > num4)
				{
					break;
				}
				double num82 = 0.0;
				double value = 0.0;
				int num83 = num51 + 7 - 1;
				int num84 = 7;
				while (true)
				{
					int num85 = num84;
					num4 = num83;
					if (num85 > num4)
					{
						break;
					}
					num82 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num80].Cells[num84].Value));
					num84++;
				}
				DataGridView9.Rows[num80].Cells[num51 + 7].Value = Math.Round(num82, 2);
				value = Math.Round(value, 2) + Math.Round(num82, 2);
				num82 = 0.0;
				int num86 = num51 + 7 + 1;
				int num87 = num55 + 7 - 1;
				int num88 = num86;
				while (true)
				{
					int num89 = num88;
					num4 = num87;
					if (num89 > num4)
					{
						break;
					}
					num82 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num80].Cells[num88].Value));
					num88++;
				}
				DataGridView9.Rows[num80].Cells[num55 + 7].Value = Math.Round(num82, 2);
				value = Math.Round(value, 2) + Math.Round(num82, 2);
				num82 = 0.0;
				int num90 = num55 + 7 + 1;
				int num91 = num59 + 7 - 1;
				int num92 = num90;
				while (true)
				{
					int num93 = num92;
					num4 = num91;
					if (num93 > num4)
					{
						break;
					}
					num82 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num80].Cells[num92].Value));
					num92++;
				}
				DataGridView9.Rows[num80].Cells[num59 + 7 - 1].Value = Math.Round(num82, 2);
				value = Math.Round(value, 2) + Math.Round(num82, 2);
				DataGridView9.Rows[num80].Cells[num59 + 7].Value = Math.Round(value, 2);
				num80++;
			}
			int num94 = DataGridView9.RowCount - 1;
			int num95 = 0;
			while (true)
			{
				int num96 = num95;
				num4 = num94;
				if (num96 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView9.Rows[num95].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
				{
					DataGridView9.Rows[num95].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView9.Rows[num95].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView9.Rows[num95].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
				}
				num95++;
			}
			DataGridView9.Rows[DataGridView9.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
			DataGridView9.Rows[DataGridView9.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
			DataGridView9.Rows[DataGridView9.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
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
		if ((e.Control && e.KeyCode == Keys.Tab) ? true : false)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Name";
			Constant.SearchStr = "";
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
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
		if (Operators.CompareString(txtMemCodeFrom.Text.Trim(), "", false) != 0)
		{
			Constant.SearchStr = txtMemCodeFrom.Text;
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
		MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
		if (Operators.CompareString(txtMemCodeTo.Text.Trim(), "", false) != 0)
		{
			Constant.SearchStr = txtMemCodeTo.Text;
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

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
		if ((e.Control && e.KeyCode == Keys.Tab) ? true : false)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Name";
			Constant.SearchStr = "";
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
			txtNoFrom.Focus();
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
		grpSearch.Visible = false;
		grpShowReport.Enabled = true;
		grpExport.Visible = false;
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 0;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 1;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 3;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 5;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 6;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 7;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 8;
		}
		if (cmbSearch.SelectedIndex == 7)
		{
			cmpColumnNo = 9;
		}
		if (cmbSearch.SelectedIndex == 8)
		{
			cmpColumnNo = 10;
		}
		if (cmbSearch.SelectedIndex == 9)
		{
			cmpColumnNo = 12;
		}
		if (cmbSearch.SelectedIndex == 10)
		{
			cmpColumnNo = 13;
		}
		if (cmbSearch.SelectedIndex == 11)
		{
			cmpColumnNo = 14;
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 40;
		checked
		{
			if (Operators.CompareString(txtSearch.Text, "", false) == 0)
			{
				int num = DataGridView4.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataGridView5.Rows.Add();
						int num5 = 0;
						int num6;
						do
						{
							DataGridView5.Rows[num2].Cells[num5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[num5].Value);
							num5++;
							num6 = num5;
							num4 = 39;
						}
						while (num6 <= num4);
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num2].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
							DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
						}
						num2++;
						continue;
					}
					break;
				}
				return;
			}
			int num7 = 0;
			int num8 = DataGridView4.RowCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView4.Rows[num9].Cells[cmpColumnNo].Value.ToString().Trim(), 1, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
				{
					DataGridView5.Rows.Add();
					int num11 = 0;
					int num12;
					do
					{
						DataGridView5.Rows[num7].Cells[num11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[num11].Value);
						num11++;
						num12 = num11;
						num4 = 39;
					}
					while (num12 <= num4);
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num9].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
					{
						DataGridView5.Rows[num7].DefaultCellStyle.BackColor = Color.Brown;
						DataGridView5.Rows[num7].DefaultCellStyle.ForeColor = Color.Yellow;
						DataGridView5.Rows[num7].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
					}
					num7++;
				}
				num9++;
			}
		}
	}

	private void txtNoFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNoTo.Focus();
		}
	}

	private void txtNoFrom_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtNoFrom.Text) | (Conversion.Val(txtNoFrom.Text) <= 0.0))
		{
			txtNoFrom.Focus();
		}
	}

	private void txtNoTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbSortType.Focus();
		}
	}

	private void txtNoTo_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtNoTo.Text) | (Conversion.Val(txtNoTo.Text) <= 0.0))
		{
			txtNoTo.Focus();
		}
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 41;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView8.RowCount = 0;
		DataGridView8.ColumnCount = 41;
		int num = 0;
		int num2 = 0;
		checked
		{
			if (Operators.CompareString(cmbReportType.Text, "Data Sheet", false) != 0)
			{
				int num3 = 0;
				int num4;
				int num5;
				do
				{
					DataGridView8.Columns[num3].HeaderText = "";
					num3++;
					num4 = num3;
					num5 = 39;
				}
				while (num4 <= num5);
				int num6 = DataGridView6.RowCount + 4;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					DataGridView4.Columns[5 + num7].HeaderText = "";
					num7++;
				}
				int num9 = DataGridView4.RowCount - 1;
				int num10 = 0;
				while (true)
				{
					int num11 = num10;
					num5 = num9;
					if (num11 > num5)
					{
						break;
					}
					int num12 = DataGridView6.RowCount - 1;
					int num13 = 0;
					while (true)
					{
						int num14 = num13;
						num5 = num12;
						if (num14 > num5)
						{
							break;
						}
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num10].Cells[5 + num13].Value)) != 0.0)
						{
							DataGridView4.Columns[5 + num13].HeaderText = Conversions.ToString(DataGridView6.Rows[num13].Cells[3].Value);
						}
						num13++;
					}
					num10++;
				}
				int num15 = DataGridView4.RowCount - 1;
				int num16 = 0;
				while (true)
				{
					int num17 = num16;
					num5 = num15;
					if (num17 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView4.Rows[num16].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
					{
						DataGridView7.Rows.Add();
						DataGridView7.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[0].Value);
						DataGridView7.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[1].Value);
						DataGridView7.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[2].Value);
						DataGridView7.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[3].Value);
						DataGridView7.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[4].Value);
						DataGridView7.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[6 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[num].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[5 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[num].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[7 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[num].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[13 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[num].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[14 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[num].Cells[40].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[40].Value);
						num2 = 0;
						int num18 = DataGridView6.RowCount - 1;
						int num19 = 0;
						while (true)
						{
							int num20 = num19;
							num5 = num18;
							if (num20 > num5)
							{
								break;
							}
							if (Operators.CompareString(DataGridView4.Columns[5 + num19].HeaderText, "", false) != 0)
							{
								DataGridView8.Rows.Add();
								DataGridView8.Columns[num2].HeaderText = Conversions.ToString(DataGridView6.Rows[num19].Cells[3].Value);
								DataGridView7.Rows[num].Cells[11 + num2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[5 + num19].Value);
								num2++;
							}
							num19++;
						}
						DataGridView8.Columns[num2].HeaderText = "Interest";
						DataGridView8.Columns[num2 + 1].HeaderText = "Total Bill";
						if (Operators.CompareString(cmbShowArrears.Text, "Yes", false) == 0)
						{
							DataGridView8.Columns[num2 + 2].HeaderText = "Arrears";
							DataGridView8.Columns[num2 + 3].HeaderText = "Total Dues";
						}
						DataGridView7.Rows[num].Cells[11 + num2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[6 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[num].Cells[12 + num2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[7 + DataGridView6.RowCount].Value);
						DataGridViewCell dataGridViewCell = DataGridView7.Rows[num].Cells[13 + num2];
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2];
						object[] array2 = array;
						DataGridViewCell dataGridViewCell2 = DataGridView4.Rows[num16].Cells[8 + DataGridView6.RowCount];
						array2[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
						array[1] = 2;
						object[] array3 = array;
						object[] array4 = array3;
						bool[] array5 = new bool[2] { true, false };
						object obj = NewLateBinding.LateGet((object)null, typeFromHandle, "Round", array4, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(obj);
						DataGridViewCell dataGridViewCell3 = DataGridView7.Rows[num].Cells[14 + num2];
						Type typeFromHandle2 = typeof(Math);
						array3 = new object[2];
						object[] array6 = array3;
						dataGridViewCell2 = DataGridView4.Rows[num16].Cells[9 + DataGridView6.RowCount];
						array6[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
						array3[1] = 2;
						array = array3;
						object[] array7 = array;
						array5 = new bool[2] { true, false };
						object obj2 = NewLateBinding.LateGet((object)null, typeFromHandle2, "Round", array7, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dataGridViewCell3.Value = RuntimeHelpers.GetObjectValue(obj2);
						num++;
					}
					num16++;
				}
			}
			else
			{
				int num21 = DataGridView4.RowCount - 1;
				int num22 = 0;
				while (true)
				{
					int num23 = num22;
					int num5 = num21;
					if (num23 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView4.Rows[num22].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
					{
						DataGridView7.Rows.Add();
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num22].Cells[0].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num22].Cells[1].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num22].Cells[2].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num22].Cells[3].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num22].Cells[5 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num22].Cells[6 + DataGridView6.RowCount].Value);
						DataGridViewCell dataGridViewCell4 = DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[13];
						Type typeFromHandle3 = typeof(Math);
						object[] array3 = new object[2];
						object[] array8 = array3;
						DataGridViewCell dataGridViewCell2 = DataGridView4.Rows[num22].Cells[8 + DataGridView6.RowCount];
						array8[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
						array3[1] = 2;
						object[] array = array3;
						object[] array9 = array;
						bool[] array5 = new bool[2] { true, false };
						object obj3 = NewLateBinding.LateGet((object)null, typeFromHandle3, "Round", array9, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dataGridViewCell4.Value = RuntimeHelpers.GetObjectValue(obj3);
						DataGridViewCell dataGridViewCell5 = DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[14];
						Type typeFromHandle4 = typeof(Math);
						array3 = new object[2];
						object[] array10 = array3;
						dataGridViewCell2 = DataGridView4.Rows[num22].Cells[9 + DataGridView6.RowCount];
						array10[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
						array3[1] = 2;
						array = array3;
						object[] array11 = array;
						array5 = new bool[2] { true, false };
						object obj4 = NewLateBinding.LateGet((object)null, typeFromHandle4, "Round", array11, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dataGridViewCell5.Value = RuntimeHelpers.GetObjectValue(obj4);
					}
					num22++;
				}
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
			dataTable2 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView7.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C39"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C40"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C41"].Value));
			}
			if (Operators.CompareString(cmbReportType.Text, "14 Head", false) != 0)
			{
				cmbVertical.Text = "No";
			}
			string text = default(string);
			if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
			{
				text = "Bill Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
			{
				text = "Debit Note Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
			{
				text = "Credit Note Register from ";
			}
			ReportDocument val = default(ReportDocument);
			if (Operators.CompareString(cmbArea.Text, "No", false) == 0)
			{
				if (Operators.CompareString(cmbReportType.Text, "14 Head", false) == 0)
				{
					if (Operators.CompareString(cmbVertical.Text, "No", false) == 0)
					{
						if (Operators.CompareString(cmbShowName.Text, "No", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14head();
						}
						if (Operators.CompareString(cmbShowName.Text, "Yes", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14headWithName();
						}
					}
					else
					{
						if (Operators.CompareString(cmbShowName.Text, "No", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14headVertical();
						}
						if (Operators.CompareString(cmbShowName.Text, "Yes", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14headWithNameVertical();
						}
					}
				}
				if ((Operators.CompareString(cmbReportType.Text, "21 Head", false) == 0) & (Operators.CompareString(cmbShowName.Text, "Yes", false) == 0))
				{
					val = (ReportDocument)(object)new CReportBillRegister21headWithName();
				}
				if ((Operators.CompareString(cmbReportType.Text, "21 Head", false) == 0) & (Operators.CompareString(cmbShowName.Text, "No", false) == 0))
				{
					val = (ReportDocument)(object)new CReportBillRegister();
				}
			}
			else
			{
				if (Operators.CompareString(cmbReportType.Text, "14 Head", false) == 0)
				{
					if (Operators.CompareString(cmbVertical.Text, "No", false) == 0)
					{
						if (Operators.CompareString(cmbShowName.Text, "No", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14headsqft();
						}
						if (Operators.CompareString(cmbShowName.Text, "Yes", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14headWithNamesqft();
						}
					}
					else
					{
						if (Operators.CompareString(cmbShowName.Text, "No", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14headVerticalsqft();
						}
						if (Operators.CompareString(cmbShowName.Text, "Yes", false) == 0)
						{
							val = (ReportDocument)(object)new CReportBillRegister14headWithNameVerticalSqft();
						}
					}
				}
				if ((Operators.CompareString(cmbReportType.Text, "21 Head", false) == 0) & (Operators.CompareString(cmbShowName.Text, "Yes", false) == 0))
				{
					val = (ReportDocument)(object)new CReportBillRegister21headWithName();
				}
				if ((Operators.CompareString(cmbReportType.Text, "21 Head", false) == 0) & (Operators.CompareString(cmbShowName.Text, "No", false) == 0))
				{
					val = (ReportDocument)(object)new CReportBillRegister();
				}
			}
			if (Operators.CompareString(cmbReportType.Text, "Data Sheet", false) == 0)
			{
				text = "Bill & Collection Register from ";
				val = (ReportDocument)(object)new CReportDataSheet();
			}
			val.SetDataSource(dataTable);
			if (Operators.CompareString(cmbArea.Text, "No", false) != 0)
			{
				val.SetParameterValue("vArea", (object)"Area");
			}
			if (Operators.CompareString(cmbReportType.Text, "21 Head", false) == 0)
			{
				if (Operators.CompareString(cmbArea.Text, "No", false) != 0)
				{
					val.SetParameterValue("vArea", (object)"Area");
				}
				if (Operators.CompareString(cmbArea.Text, "No", false) == 0)
				{
					val.SetParameterValue("vArea", (object)"");
				}
			}
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)mtxtDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
			if (Operators.CompareString(cmbReportType.Text, "Data Sheet", false) != 0)
			{
				int num24 = 1;
				int num25;
				int num5;
				do
				{
					val.SetParameterValue("H" + num24.ToString().Trim() + "", (object)"");
					val.SetParameterValue("H" + Conversion.Val((object)num24).ToString().Trim() + "", (object)DataGridView8.Columns[num24 - 1].HeaderText);
					num24++;
					num25 = num24;
					num5 = 27;
				}
				while (num25 <= num5);
			}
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
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
			if (Operators.CompareString(txtMemCodeFrom.Text.Trim(), "", false) != 0)
			{
				Constant.SearchStr = txtMemCodeFrom.Text;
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
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
			if (Operators.CompareString(txtMemCodeTo.Text.Trim(), "", false) != 0)
			{
				Constant.SearchStr = txtMemCodeTo.Text;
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
			cmbShowArrears.Focus();
		}
	}

	private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbReportType.Text, "14 Head", false) == 0)
		{
			cmbVertical.Enabled = true;
		}
		if (Operators.CompareString(cmbReportType.Text, "14 Head", false) != 0)
		{
			cmbVertical.Enabled = false;
		}
	}

	private void cmbReportType_Validated(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbReportType.Text, "14 Head", false) == 0)
		{
			cmbVertical.Enabled = true;
		}
		if (Operators.CompareString(cmbReportType.Text, "14 Head", false) != 0)
		{
			cmbVertical.Enabled = false;
		}
	}

	private void cmbSortType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void cmbShowArrears_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbShowName.Focus();
		}
	}

	private void cmbShowName_KeyDown(object sender, KeyEventArgs e)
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
			if (Operators.CompareString(cmbReportType.Text, "14 Head", false) == 0)
			{
				cmbVertical.Focus();
			}
			else
			{
				btnPrintRegister.Focus();
			}
		}
	}

	private void cmbVertical_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrintRegister.Focus();
		}
	}

	private void btnExport_Click(object sender, EventArgs e)
	{
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Unknown result type (might be due to invalid IL or missing references)
		DataGridView10.ReadOnly = true;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.AllowUserToAddRows = false;
		DataGridView10.RowCount = 0;
		DataGridView10.ColumnCount = 42;
		DataGridView10.Rows.Add();
		DataGridView10.Rows[0].Cells[0].Value = Constant.societyname;
		DataGridView10.Rows.Add();
		DataGridView10.Rows[1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView11.Rows[0].Cells[18].Value);
		DataGridView10.Rows.Add();
		DataGridView10.Rows[2].Cells[0].Value = Operators.AddObject((object)"GSTIN : ", DataGridView11.Rows[0].Cells[21].Value);
		DataGridView10.Rows.Add();
		DataGridView10.Rows[3].Cells[0].Value = "Bill Register for Period : " + mtxtDateFrom.Text + " to " + mtxtDateTo.Text;
		DataGridView10.Rows.Add();
		checked
		{
			int num = DataGridView9.ColumnCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[num2].Value = DataGridView9.Columns[num2].HeaderText;
				num2++;
			}
			int num5 = DataGridView9.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView10.Rows.Add();
				int num8 = DataGridView9.ColumnCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[num9].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[num9].Value);
					num9++;
				}
				num6++;
			}
			short num11 = 0;
			int num12 = DataGridView10.RowCount - 1;
			int num13 = 0;
			while (true)
			{
				int num14 = num13;
				int num4 = num12;
				if (num14 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView10.Rows[num13].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
				{
					num11 = (short)num13;
					break;
				}
				num13++;
			}
			Cursor.Current = Cursors.WaitCursor;
			Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
			try
			{
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				application.Visible = true;
				short num15 = (short)(DataGridView10.RowCount - 1);
				short num16 = (short)(DataGridView10.Columns.Count - 1);
				Worksheet worksheet2 = worksheet;
				worksheet2.Cells.Select();
				worksheet2.Cells.Delete(Missing.Value);
				short num17 = num15;
				short num18 = 0;
				while (true)
				{
					short num19 = num18;
					short num20 = num17;
					if (num19 > num20)
					{
						break;
					}
					short num21 = num16;
					short num22 = 0;
					while (true)
					{
						short num23 = num22;
						num20 = num21;
						if (num23 > num20)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet2.Cells[num18 + 1, num22 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num18].Cells[num22].Value) }, (string[])null, (Type[])null, false, true);
						num22 = (short)unchecked(num22 + 1);
					}
					num18 = (short)unchecked(num18 + 1);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num11 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num15 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num15 + 2, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				worksheet2.Cells.Select();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, DataGridView6.RowCount + 12])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, DataGridView6.RowCount + 12])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 12])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[4, DataGridView6.RowCount + 12])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[5, DataGridView6.RowCount + 12])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[5, DataGridView6.RowCount + 12])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[5, DataGridView6.RowCount + 12])).Font.Size = 10;
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 30 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 8 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 20 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 7], (Type)null, "ColumnWidth", new object[1] { 20 }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 8]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, DataGridView6.RowCount + 12])).ColumnWidth = 10;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[5, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[5, DataGridView6.RowCount + 12])).WrapText = true;
				worksheet2 = null;
				Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[5, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeBottom];
				border.LineStyle = XlLineStyle.xlContinuous;
				border.Weight = XlBorderWeight.xlThin;
				border = null;
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[5, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlInsideHorizontal];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeTop];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeBottom];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				Border border5 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeTop];
				border5.LineStyle = XlLineStyle.xlContinuous;
				border5.Weight = XlBorderWeight.xlThin;
				border5 = null;
				Border border6 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeBottom];
				border6.LineStyle = XlLineStyle.xlContinuous;
				border6.Weight = XlBorderWeight.xlThin;
				border6 = null;
				Border border7 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeTop];
				border7.LineStyle = XlLineStyle.xlContinuous;
				border7.Weight = XlBorderWeight.xlThin;
				border7 = null;
				Border border8 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeBottom];
				border8.LineStyle = XlLineStyle.xlContinuous;
				border8.Weight = XlBorderWeight.xlThin;
				border8 = null;
				Border border9 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeLeft];
				border9.LineStyle = XlLineStyle.xlContinuous;
				border9.Weight = XlBorderWeight.xlThin;
				border9 = null;
				Border border10 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, DataGridView6.RowCount + 12])).Borders[XlBordersIndex.xlEdgeRight];
				border10.LineStyle = XlLineStyle.xlContinuous;
				border10.Weight = XlBorderWeight.xlThin;
				border10 = null;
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
