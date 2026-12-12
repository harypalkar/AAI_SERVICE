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
public class frmReportMemberBillRegisterNew : Form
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

	[AccessedThroughProperty("chkArrBifurcation")]
	private System.Windows.Forms.CheckBox _chkArrBifurcation;

	[AccessedThroughProperty("cmbShowGrid")]
	private ComboBox _cmbShowGrid;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("lblBOA")]
	private System.Windows.Forms.Label _lblBOA;

	[AccessedThroughProperty("lblFileName")]
	private System.Windows.Forms.Label _lblFileName;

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
			EventHandler value2 = cmbReportType_SelectedIndexChanged;
			EventHandler value3 = cmbReportType_Validated;
			KeyEventHandler value4 = cmbReportType_KeyDown;
			if (_cmbReportType != null)
			{
				_cmbReportType.SelectedIndexChanged -= value2;
				_cmbReportType.Validated -= value3;
				_cmbReportType.KeyDown -= value4;
			}
			_cmbReportType = value;
			if (_cmbReportType != null)
			{
				_cmbReportType.SelectedIndexChanged += value2;
				_cmbReportType.Validated += value3;
				_cmbReportType.KeyDown += value4;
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

	internal virtual System.Windows.Forms.CheckBox chkArrBifurcation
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
			EventHandler value2 = cmbShowGrid_SelectedIndexChanged;
			if (_cmbShowGrid != null)
			{
				_cmbShowGrid.SelectedIndexChanged -= value2;
			}
			_cmbShowGrid = value;
			if (_cmbShowGrid != null)
			{
				_cmbShowGrid.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label12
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

	[DebuggerNonUserCode]
	public frmReportMemberBillRegisterNew()
	{
		base.KeyDown += frmReportMemberBillRegisterNew_KeyDown;
		base.Load += frmReportMemberBillRegisterNew_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemberBillRegisterNew));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.chkArrBifurcation = new System.Windows.Forms.CheckBox();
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
		this.cmbShowGrid = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.cmbArea = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.cmbVertical = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.cmbShowName = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.cmbShowArrears = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.lblBOA = new System.Windows.Forms.Label();
		this.lblFileName = new System.Windows.Forms.Label();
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
		location = new System.Drawing.Point(126, 11);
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
		size = new System.Drawing.Size(805, 574);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 24;
		this.grpShowReport.Controls.Add(this.chkArrBifurcation);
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
		size = new System.Drawing.Size(174, 275);
		groupBox2.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.chkArrBifurcation.AutoSize = true;
		this.chkArrBifurcation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkArrBifurcation;
		location = new System.Drawing.Point(14, 221);
		checkBox.Location = location;
		this.chkArrBifurcation.Name = "chkArrBifurcation";
		System.Windows.Forms.CheckBox checkBox2 = this.chkArrBifurcation;
		size = new System.Drawing.Size(142, 17);
		checkBox2.Size = size;
		this.chkArrBifurcation.TabIndex = 48;
		this.chkArrBifurcation.Text = "Show Arrears Bifurcation";
		this.chkArrBifurcation.UseVisualStyleBackColor = true;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(14, 199);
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
		location = new System.Drawing.Point(89, 196);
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
		location = new System.Drawing.Point(1, 132);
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
		location = new System.Drawing.Point(44, 238);
		button5.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button6 = this.btnPrint;
		size = new System.Drawing.Size(100, 31);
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
		location = new System.Drawing.Point(809, 285);
		groupBox9.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearch;
		size = new System.Drawing.Size(168, 90);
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
		this.grpPrint.Controls.Add(this.cmbShowGrid);
		this.grpPrint.Controls.Add(this.Label12);
		this.grpPrint.Controls.Add(this.cmbArea);
		this.grpPrint.Controls.Add(this.Label11);
		this.grpPrint.Controls.Add(this.cmbVertical);
		this.grpPrint.Controls.Add(this.Label10);
		this.grpPrint.Controls.Add(this.cmbNarration);
		this.grpPrint.Controls.Add(this.Label9);
		this.grpPrint.Controls.Add(this.cmbShowName);
		this.grpPrint.Controls.Add(this.Label6);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.cmbShowArrears);
		this.grpPrint.Controls.Add(this.Label3);
		this.grpPrint.Controls.Add(this.cmbReportType);
		this.grpPrint.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox11 = this.grpPrint;
		location = new System.Drawing.Point(806, 365);
		groupBox11.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox12 = this.grpPrint;
		size = new System.Drawing.Size(172, 190);
		groupBox12.Size = size;
		this.grpPrint.TabIndex = 17;
		this.grpPrint.TabStop = false;
		this.cmbShowGrid.FormattingEnabled = true;
		this.cmbShowGrid.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbShowGrid;
		location = new System.Drawing.Point(103, 128);
		comboBox5.Location = location;
		this.cmbShowGrid.Name = "cmbShowGrid";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbShowGrid;
		size = new System.Drawing.Size(57, 21);
		comboBox6.Size = size;
		this.cmbShowGrid.TabIndex = 52;
		this.cmbShowGrid.Text = "No";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label12;
		location = new System.Drawing.Point(13, 135);
		label27.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label28 = this.Label12;
		size = new System.Drawing.Size(56, 13);
		label28.Size = size;
		this.Label12.TabIndex = 53;
		this.Label12.Text = "Show Grid";
		this.cmbArea.FormattingEnabled = true;
		this.cmbArea.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbArea;
		location = new System.Drawing.Point(102, 94);
		comboBox7.Location = location;
		this.cmbArea.Name = "cmbArea";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbArea;
		size = new System.Drawing.Size(57, 21);
		comboBox8.Size = size;
		this.cmbArea.TabIndex = 50;
		this.cmbArea.Text = "No";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label11;
		location = new System.Drawing.Point(12, 97);
		label29.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label30 = this.Label11;
		size = new System.Drawing.Size(59, 13);
		label30.Size = size;
		this.Label11.TabIndex = 51;
		this.Label11.Text = "Show Area";
		this.cmbVertical.FormattingEnabled = true;
		this.cmbVertical.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbVertical;
		location = new System.Drawing.Point(103, 114);
		comboBox9.Location = location;
		this.cmbVertical.Name = "cmbVertical";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbVertical;
		size = new System.Drawing.Size(57, 21);
		comboBox10.Size = size;
		this.cmbVertical.TabIndex = 22;
		this.cmbVertical.Text = "No";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label10;
		location = new System.Drawing.Point(13, 117);
		label31.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label32 = this.Label10;
		size = new System.Drawing.Size(42, 13);
		label32.Size = size;
		this.Label10.TabIndex = 49;
		this.Label10.Text = "Vertical";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbNarration;
		location = new System.Drawing.Point(103, 74);
		comboBox11.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox12.Size = size;
		this.cmbNarration.TabIndex = 21;
		this.cmbNarration.Text = "No";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label9;
		location = new System.Drawing.Point(13, 77);
		label33.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label34 = this.Label9;
		size = new System.Drawing.Size(80, 13);
		label34.Size = size;
		this.Label9.TabIndex = 47;
		this.Label9.Text = "Show Narration";
		this.cmbShowName.FormattingEnabled = true;
		this.cmbShowName.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbShowName;
		location = new System.Drawing.Point(103, 54);
		comboBox13.Location = location;
		this.cmbShowName.Name = "cmbShowName";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbShowName;
		size = new System.Drawing.Size(57, 21);
		comboBox14.Size = size;
		this.cmbShowName.TabIndex = 20;
		this.cmbShowName.Text = "No";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label6;
		location = new System.Drawing.Point(13, 57);
		label35.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label36 = this.Label6;
		size = new System.Drawing.Size(65, 13);
		label36.Size = size;
		this.Label6.TabIndex = 45;
		this.Label6.Text = "Show Name";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(98, 150);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(64, 33);
		button8.Size = size;
		this.btnCancel.TabIndex = 24;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnPrintRegister;
		location = new System.Drawing.Point(17, 150);
		button9.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button10 = this.btnPrintRegister;
		size = new System.Drawing.Size(64, 33);
		button10.Size = size;
		this.btnPrintRegister.TabIndex = 23;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.cmbShowArrears.FormattingEnabled = true;
		this.cmbShowArrears.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbShowArrears;
		location = new System.Drawing.Point(103, 34);
		comboBox15.Location = location;
		this.cmbShowArrears.Name = "cmbShowArrears";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbShowArrears;
		size = new System.Drawing.Size(57, 21);
		comboBox16.Size = size;
		this.cmbShowArrears.TabIndex = 19;
		this.cmbShowArrears.Text = "Yes";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label3;
		location = new System.Drawing.Point(13, 38);
		label37.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label38 = this.Label3;
		size = new System.Drawing.Size(70, 13);
		label38.Size = size;
		this.Label3.TabIndex = 26;
		this.Label3.Text = "Show Arrears";
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[4] { "14 Head", "21 Head", "Data Sheet", "Excel Export" });
		System.Windows.Forms.ComboBox comboBox17 = this.cmbReportType;
		location = new System.Drawing.Point(92, 13);
		comboBox17.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbReportType;
		size = new System.Drawing.Size(68, 21);
		comboBox18.Size = size;
		this.cmbReportType.TabIndex = 18;
		this.cmbReportType.Text = "14 Head";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label4;
		location = new System.Drawing.Point(13, 17);
		label39.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label40 = this.Label4;
		size = new System.Drawing.Size(66, 13);
		label40.Size = size;
		this.Label4.TabIndex = 34;
		this.Label4.Text = "Report Type";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(758, 481);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 32);
		button12.Size = size;
		this.Button2.TabIndex = 101;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblMemIdTo);
		this.grpVisible.Controls.Add(this.lblMemCodeTo);
		this.grpVisible.Controls.Add(this.lblMemIdFrom);
		this.grpVisible.Controls.Add(this.lblMemCodeFrom);
		this.grpVisible.Controls.Add(this.lblMemNameTo);
		this.grpVisible.Controls.Add(this.lblMemNameFrom);
		System.Windows.Forms.GroupBox groupBox13 = this.grpVisible;
		location = new System.Drawing.Point(809, 559);
		groupBox13.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox14 = this.grpVisible;
		size = new System.Drawing.Size(171, 46);
		groupBox14.Size = size;
		this.grpVisible.TabIndex = 100;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView7;
		location = new System.Drawing.Point(80, 16);
		dataGridView11.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView7.TabIndex = 102;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView8;
		location = new System.Drawing.Point(54, 16);
		dataGridView13.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView8.TabIndex = 103;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView6;
		location = new System.Drawing.Point(67, 16);
		dataGridView15.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView6.TabIndex = 101;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblType;
		location = new System.Drawing.Point(93, 17);
		label41.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label42 = this.lblType;
		size = new System.Drawing.Size(27, 13);
		label42.Size = size;
		this.lblType.TabIndex = 47;
		this.lblType.Text = "MBil";
		this.lblBOA.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblBOA;
		location = new System.Drawing.Point(77, 13);
		label43.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label44 = this.lblBOA;
		size = new System.Drawing.Size(28, 13);
		label44.Size = size;
		this.lblBOA.TabIndex = 104;
		this.lblBOA.Text = "Print";
		this.lblFileName.AutoSize = true;
		System.Windows.Forms.Label label45 = this.lblFileName;
		location = new System.Drawing.Point(108, 13);
		label45.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label46 = this.lblFileName;
		size = new System.Drawing.Size(51, 13);
		label46.Size = size;
		this.lblFileName.TabIndex = 105;
		this.lblFileName.Text = "FileName";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 573);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.grpSearch);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemberBillRegisterNew";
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.ResumeLayout(false);
	}

	private void frmReportMemberBillRegisterNew_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemberBillRegisterNew_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpSearch.Visible = false;
		grpShowReport.Enabled = true;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		if ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
		{
			cmbShowArrears.Text = "No";
		}
		cmbShowGrid.Text = "No";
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
		grpPrint.Visible = true;
		grpSearch.Visible = false;
		grpShowReport.Enabled = false;
		if ((Operators.CompareString(cmbReportType.Text, "Data Sheet", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Excel Export", false) == 0))
		{
			cmbShowArrears.Enabled = false;
			cmbShowName.Enabled = false;
			cmbNarration.Enabled = false;
			cmbArea.Text = "No";
			cmbArea.Enabled = false;
			cmbVertical.Enabled = false;
			cmbShowGrid.Enabled = false;
		}
		else
		{
			cmbShowArrears.Enabled = true;
			if (Operators.CompareString(cmbShowGrid.Text, "No", false) == 0)
			{
				cmbShowName.Enabled = true;
				cmbNarration.Enabled = true;
			}
			cmbArea.Enabled = true;
			cmbVertical.Enabled = true;
			cmbShowGrid.Enabled = true;
		}
		if (Operators.CompareString(cmbReportType.Text, "14 Head", false) == 0)
		{
			cmbVertical.Enabled = true;
		}
		if (Operators.CompareString(cmbReportType.Text, "14 Head", false) != 0)
		{
			cmbVertical.Enabled = false;
		}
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
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocBillSetting.IsGST, SocBillSetting.IsGSTLimit, SocAccount.AccName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", oleDbConnection);
		System.Data.DataTable dataTable4 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView6.DataSource = dataTable4;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 43;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 43;
		DataGridView5.Columns[0].HeaderText = "No";
		DataGridView5.Columns[1].HeaderText = "Date";
		DataGridView5.Columns[2].HeaderText = "Code";
		DataGridView5.Columns[3].HeaderText = "Name";
		DataGridView5.Columns[4].HeaderText = "Area";
		DataGridView5.Columns[5].HeaderText = "Period";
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
				DataGridView5.Columns[num2 + 6].HeaderText = Conversions.ToString(DataGridView6.Rows[num2].Cells[3].Value);
				DataGridView5.Columns[num2 + 6].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[num2 + 6].ValueType = typeof(double);
				DataGridView5.Columns[num2 + 6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				num2++;
			}
			DataGridView5.Columns[6 + DataGridView6.RowCount].HeaderText = "Priniciple";
			DataGridView5.Columns[7 + DataGridView6.RowCount].HeaderText = "Interest";
			DataGridView5.Columns[8 + DataGridView6.RowCount].HeaderText = "Total";
			if (chkArrBifurcation.Checked)
			{
				DataGridView5.Columns[9 + DataGridView6.RowCount].HeaderText = "Arrears Prin";
				DataGridView5.Columns[10 + DataGridView6.RowCount].HeaderText = "Arrears Int";
				DataGridView5.Columns[11 + DataGridView6.RowCount].HeaderText = "Total Bill";
			}
			else
			{
				DataGridView5.Columns[9 + DataGridView6.RowCount].HeaderText = "Arrears";
				DataGridView5.Columns[10 + DataGridView6.RowCount].HeaderText = "Total Bill";
				DataGridView5.Columns[11 + DataGridView6.RowCount].HeaderText = "";
			}
			DataGridView5.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[9 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[10 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[6 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[7 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[8 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[9 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[10 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView5.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[9 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[10 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			if (chkArrBifurcation.Checked)
			{
				DataGridView5.Columns[11 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[11 + DataGridView6.RowCount].ValueType = typeof(double);
				DataGridView5.Columns[11 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView5.Columns[17].Width = 100;
			}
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
			DataGridView5.Columns[0].Frozen = true;
			DataGridView5.Columns[1].Frozen = true;
			if (chkArrBifurcation.Checked)
			{
				int num5 = 17 + DataGridView6.RowCount;
				while (true)
				{
					int num6 = num5;
					int num4 = 41;
					if (num6 <= num4)
					{
						DataGridView5.Columns[num5].Visible = false;
						num5++;
						continue;
					}
					break;
				}
			}
			else
			{
				int num7 = 16 + DataGridView6.RowCount;
				while (true)
				{
					int num8 = num7;
					int num4 = 40;
					if (num8 > num4)
					{
						break;
					}
					DataGridView5.Columns[num7].Visible = false;
					num7++;
				}
			}
			long num9 = -1L;
			double num10 = 0.0;
			double num11 = 0.0;
			double num12 = 0.0;
			double[] array = new double[43];
			int num13 = DataGridView2.RowCount - 1;
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				int num4 = num13;
				if (num15 > num4)
				{
					break;
				}
				num10 = 0.0;
				num11 = 0.0;
				num10 = Conversions.ToDouble(DataGridView2.Rows[num14].Cells[23].Value);
				num11 = Conversions.ToDouble(DataGridView2.Rows[num14].Cells[24].Value);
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num17].Cells[0].Value, DataGridView2.Rows[num14].Cells[1].Value, false))
					{
						num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num17].Cells[3].Value));
						num11 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num17].Cells[2].Value));
					}
					num17++;
				}
				num12 = num10 + num11;
				int num19 = DataGridView1.RowCount - 1;
				int num20 = 0;
				while (true)
				{
					int num21 = num20;
					num4 = num19;
					if (num21 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num20].Cells[1].Value, DataGridView2.Rows[num14].Cells[1].Value, false))
					{
						if ((Operators.CompareString(DataGridView1.Rows[num20].Cells[6].Value.ToString().Trim(), lblType.Text, false) == 0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[7].Value)) >= Conversion.Val(txtNoFrom.Text)) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[7].Value)) <= Conversion.Val(txtNoTo.Text)))
						{
							num9++;
							DataGridView4.Rows.Add();
							DataGridView4.Rows[(int)num9].Cells[2].Value = DataGridView2.Rows[num14].Cells[2].Value.ToString().Trim();
							DataGridView4.Rows[(int)num9].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num14].Cells[9].Value);
							DataGridView4.Rows[(int)num9].Cells[1].Value = DataGridView1.Rows[num20].Cells[5].Value.ToString().Substring(0, 10);
							DataGridView4.Rows[(int)num9].Cells[0].Value = Conversion.Val(DataGridView1.Rows[num20].Cells[7].Value.ToString());
							DataGridView4.Rows[(int)num9].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[18].Value);
							DataGridView4.Rows[(int)num9].Cells[40].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num14].Cells[8].Value);
							int num22 = DataGridView6.RowCount - 1;
							int num23 = 0;
							while (true)
							{
								int num24 = num23;
								num4 = num22;
								if (num24 > num4)
								{
									break;
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView4.Rows[(int)num9].Cells[5 + num23].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[num23 + 22].Value));
									array[5 + num23] = Conversion.Val((object)array[5 + num23]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[num23 + 22].Value));
								}
								else
								{
									DataGridView4.Rows[(int)num9].Cells[5 + num23].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[num23 + 22].Value));
									array[5 + num23] = Conversion.Val((object)array[5 + num23]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[num23 + 22].Value));
								}
								num23++;
							}
							if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
							{
								DataGridView4.Rows[(int)num9].Cells[5 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								DataGridView4.Rows[(int)num9].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
								DataGridView4.Rows[(int)num9].Cells[7 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value));
								DataGridView4.Rows[(int)num9].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num12);
								DataGridView4.Rows[(int)num9].Cells[9 + DataGridView6.RowCount].Value = Conversion.Val((object)num12) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value));
								DataGridView4.Rows[(int)num9].Cells[41].Value = Conversion.Val((object)num10);
								DataGridView4.Rows[(int)num9].Cells[42].Value = Conversion.Val((object)num11);
								array[41] = Conversion.Val((object)array[41]) + Conversion.Val((object)num10);
								array[42] = Conversion.Val((object)array[42]) + Conversion.Val((object)num11);
								num12 = num12 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value));
								num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								num11 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
							}
							else
							{
								DataGridView4.Rows[(int)num9].Cells[5 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								DataGridView4.Rows[(int)num9].Cells[6 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
								DataGridView4.Rows[(int)num9].Cells[7 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value));
								DataGridView4.Rows[(int)num9].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num12);
								DataGridView4.Rows[(int)num9].Cells[9 + DataGridView6.RowCount].Value = Conversion.Val((object)num12) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value));
								DataGridView4.Rows[(int)num9].Cells[41].Value = Conversion.Val((object)num10);
								DataGridView4.Rows[(int)num9].Cells[42].Value = Conversion.Val((object)num11);
								array[41] = Conversion.Val((object)array[41]) + Conversion.Val((object)num10);
								array[42] = Conversion.Val((object)array[42]) + Conversion.Val((object)num11);
								num12 = num12 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value));
								num10 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								num11 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
							}
							DataGridView4.Rows[(int)num9].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[14].Value);
							DataGridView4.Rows[(int)num9].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[15].Value);
							DataGridView4.Rows[(int)num9].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[16].Value);
							DataGridView4.Rows[(int)num9].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[19].Value);
							DataGridView4.Rows[(int)num9].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[20].Value);
							DataGridView4.Rows[(int)num9].Cells[15 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[21].Value);
							DateTime dateTime = Conversions.ToDate(DataGridView1.Rows[num20].Cells[5].Value);
							DataGridView4.Rows[(int)num9].Cells[16 + DataGridView6.RowCount].Value = dateTime;
							if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
							{
								array[5 + DataGridView6.RowCount] = Conversion.Val((object)array[5 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value));
								array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num12) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value));
								array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val((object)num12);
							}
							else
							{
								array[5 + DataGridView6.RowCount] = Conversion.Val((object)array[5 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
								array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value));
								array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num12) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value));
								array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val((object)num12);
							}
							if (chkArrBifurcation.Checked)
							{
								array[12 + DataGridView6.RowCount] = Conversion.Val((object)array[12 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[14].Value));
							}
							else
							{
								array[10 + DataGridView6.RowCount] = Conversion.Val((object)array[10 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[14].Value));
							}
						}
						else
						{
							num12 = ((Operators.CompareString(DataGridView1.Rows[num20].Cells[6].Value.ToString(), "MCrn", false) == 0) ? (num12 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value))) : (num12 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[13].Value))));
							if ((Operators.CompareString(DataGridView1.Rows[num20].Cells[6].Value.ToString(), "MBil", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num20].Cells[6].Value.ToString(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num20].Cells[6].Value.ToString(), "MCrn", false) == 0))
							{
								num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								num11 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
							}
							else
							{
								num10 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[10].Value));
								num11 -= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num20].Cells[11].Value));
							}
						}
					}
					num20++;
				}
				num14++;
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
			num9++;
			DataGridView4.Rows.Add();
			int num25 = DataGridView6.RowCount + 4;
			int num26 = 0;
			while (true)
			{
				int num27 = num26;
				int num4 = num25;
				if (num27 > num4)
				{
					break;
				}
				DataGridView4.Rows[(int)num9].Cells[5 + num26].Value = array[5 + num26];
				num26++;
			}
			DataGridView4.Rows[(int)num9].Cells[3].Value = "TOTAL";
			DataGridView4.Rows[(int)num9].Cells[17 + DataGridView6.RowCount].Value = "C";
			DataGridView4.Rows[(int)num9].Cells[41].Value = array[41];
			DataGridView4.Rows[(int)num9].Cells[42].Value = array[42];
			int num28 = DataGridView4.RowCount - 1;
			int num29 = 0;
			while (true)
			{
				int num30 = num29;
				int num4 = num28;
				if (num30 > num4)
				{
					break;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[num29].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[0].Value);
				DataGridView5.Rows[num29].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[1].Value);
				DataGridView5.Rows[num29].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[2].Value);
				DataGridView5.Rows[num29].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[3].Value);
				DataGridView5.Rows[num29].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[40].Value);
				if (chkArrBifurcation.Checked)
				{
					int num31 = 8 + DataGridView6.RowCount;
					int num32 = 5;
					while (true)
					{
						int num33 = num32;
						num4 = num31;
						if (num33 > num4)
						{
							break;
						}
						DataGridView5.Rows[num29].Cells[num32].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[num32 - 1].Value);
						num32++;
					}
					DataGridView5.Rows[num29].Cells[9 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[41].Value);
					DataGridView5.Rows[num29].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[42].Value);
					int num34 = 11 + DataGridView6.RowCount;
					while (true)
					{
						int num35 = num34;
						num4 = 40;
						if (num35 > num4)
						{
							break;
						}
						DataGridView5.Rows[num29].Cells[num34].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[num34 - 2].Value);
						num34++;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num29].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
					}
				}
				else
				{
					int num36 = 5;
					int num37;
					do
					{
						DataGridView5.Rows[num29].Cells[num36].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[num36 - 1].Value);
						num36++;
						num37 = num36;
						num4 = 40;
					}
					while (num37 <= num4);
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num29].Cells[17 + DataGridView6.RowCount].Value, (object)"C", false))
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
						DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
					}
				}
				num29++;
			}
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
		DataGridView7.ColumnCount = 43;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView8.RowCount = 0;
		DataGridView8.ColumnCount = 43;
		int num = 0;
		int num2 = 0;
		if (Operators.CompareString(cmbReportType.Text, "Excel Export", false) == 0)
		{
			GetExport();
		}
		else
		{
			PrintBOAmbr();
		}
	}

	public DataSet GetExport()
	{
		//IL_0e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 50;
		DataGridView7.Rows.Add();
		DataGridView7.Rows[0].Cells[0].Value = Constant.societyname;
		DataGridView7.Rows.Add();
		DataGridView7.Rows[1].Cells[0].Value = "Bill Register for period : " + mtxtDateFrom.Text + " - " + mtxtDateTo.Text;
		DataGridView7.Rows.Add();
		checked
		{
			int num = DataGridView6.RowCount + 16;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[num2].Value = DataGridView5.Columns[num2].HeaderText;
				num2++;
			}
			int rowCount = DataGridView6.RowCount;
			int num5 = 6;
			while (true)
			{
				int num6 = num5;
				int num4 = rowCount;
				if (num6 > num4)
				{
					break;
				}
				DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[num5].Value = DataGridView6.Rows[num5 - 6].Cells[6].Value.ToString().Trim();
				num5++;
			}
			int num7 = DataGridView5.RowCount - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num4 = num7;
				if (num9 > num4)
				{
					break;
				}
				DataGridView7.Rows.Add();
				int num10 = DataGridView6.RowCount + 16;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					num4 = num10;
					if (num12 > num4)
					{
						break;
					}
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[num11].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num8].Cells[num11].Value);
					num11++;
				}
				num8++;
			}
			short num13 = 0;
			int num14 = DataGridView7.RowCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[num15].Cells[19 + DataGridView6.RowCount].Value, (object)"C", false))
				{
					num13 = (short)num15;
					break;
				}
				num15++;
			}
			Cursor.Current = Cursors.WaitCursor;
			Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
			try
			{
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				application.Visible = true;
				short num17 = (short)(DataGridView7.RowCount - 1);
				short num18 = (short)(DataGridView7.Columns.Count - 1);
				Worksheet worksheet2 = worksheet;
				worksheet2.Cells.Select();
				worksheet2.Cells.Delete(Missing.Value);
				short num19 = num17;
				short num20 = 0;
				while (true)
				{
					short num21 = num20;
					short num22 = num19;
					if (num21 > num22)
					{
						break;
					}
					short num23 = num18;
					short num24 = 0;
					while (true)
					{
						short num25 = num24;
						num22 = num23;
						if (num25 > num22)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet2.Cells[num20 + 1, num24 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num20].Cells[num24].Value) }, (string[])null, (Type[])null, false, true);
						num24 = (short)unchecked(num24 + 1);
					}
					num20 = (short)unchecked(num20 + 1);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num13 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num17 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num17 + 2, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				worksheet2.Cells.Select();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, DataGridView6.RowCount + 16])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, DataGridView6.RowCount + 16])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 16])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 16])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 16])).Font.Size = 10;
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 30 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 8 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 20 }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, DataGridView6.RowCount + 16])).ColumnWidth = 10;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, DataGridView6.RowCount + 13]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, DataGridView6.RowCount + 16])).ColumnWidth = 25;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 16])).WrapText = true;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 11]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 1, DataGridView6.RowCount + 16])).WrapText = true;
				worksheet2 = null;
				Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeBottom];
				border.LineStyle = XlLineStyle.xlContinuous;
				border.Weight = XlBorderWeight.xlThin;
				border = null;
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num13 + 2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num13 + 1, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeBottom];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 1, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeTop];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 1, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeBottom];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				Border border5 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 2, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeTop];
				border5.LineStyle = XlLineStyle.xlContinuous;
				border5.Weight = XlBorderWeight.xlThin;
				border5 = null;
				Border border6 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 2, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeBottom];
				border6.LineStyle = XlLineStyle.xlContinuous;
				border6.Weight = XlBorderWeight.xlThin;
				border6 = null;
				Border border7 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 2, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeLeft];
				border7.LineStyle = XlLineStyle.xlContinuous;
				border7.Weight = XlBorderWeight.xlThin;
				border7 = null;
				Border border8 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num17 + 2, DataGridView6.RowCount + 16])).Borders[XlBordersIndex.xlEdgeRight];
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
			DataSet result = default(DataSet);
			return result;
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
		if ((Operators.CompareString(cmbReportType.Text, "Data Sheet", false) == 0) | (Operators.CompareString(cmbReportType.Text, "Excel Export", false) == 0))
		{
			cmbShowArrears.Enabled = false;
			cmbShowName.Enabled = false;
			cmbNarration.Enabled = false;
			cmbArea.Text = "No";
			cmbArea.Enabled = false;
			cmbVertical.Enabled = false;
			cmbShowGrid.Enabled = false;
		}
		else
		{
			cmbShowArrears.Enabled = true;
			if (Operators.CompareString(cmbShowGrid.Text, "No", false) == 0)
			{
				cmbShowName.Enabled = true;
				cmbNarration.Enabled = true;
			}
			cmbArea.Enabled = true;
			cmbVertical.Enabled = true;
			cmbShowGrid.Enabled = true;
		}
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

	private void cmbShowGrid_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbShowGrid.Text, "No", false) == 0)
		{
			cmbNarration.Enabled = true;
			return;
		}
		cmbNarration.Text = "No";
		cmbNarration.Enabled = false;
	}

	public DataSet PrintBOAmbr()
	{
		//IL_284a: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c0: Expected O, but got Unknown
		//IL_27c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c7: Expected O, but got Unknown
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
				GetFillGrid();
			}
			DataGridView7.ReadOnly = true;
			DataGridView7.RowHeadersVisible = false;
			DataGridView7.AllowUserToAddRows = false;
			DataGridView7.RowCount = 0;
			DataGridView7.ColumnCount = 43;
			DataGridView8.ReadOnly = true;
			DataGridView8.RowHeadersVisible = false;
			DataGridView8.AllowUserToAddRows = false;
			DataGridView8.RowCount = 0;
			DataGridView8.ColumnCount = 43;
			int num = 0;
			int num2 = 0;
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
					num5 = 41;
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
							if (chkArrBifurcation.Checked)
							{
								DataGridView8.Columns[num2 + 2].HeaderText = "Arr. Prin.";
								DataGridView8.Columns[num2 + 3].HeaderText = "Arr. Int.";
								DataGridView8.Columns[num2 + 4].HeaderText = "Total Dues";
							}
							else
							{
								DataGridView8.Columns[num2 + 2].HeaderText = "Arrears";
								DataGridView8.Columns[num2 + 3].HeaderText = "Total Dues";
								DataGridView8.Columns[num2 + 4].HeaderText = "";
							}
						}
						DataGridView7.Rows[num].Cells[11 + num2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[6 + DataGridView6.RowCount].Value);
						DataGridView7.Rows[num].Cells[12 + num2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[7 + DataGridView6.RowCount].Value);
						if (chkArrBifurcation.Checked)
						{
							DataGridViewCell dataGridViewCell = DataGridView7.Rows[num].Cells[13 + num2];
							Type typeFromHandle = typeof(Math);
							object[] array = new object[2];
							object[] array2 = array;
							DataGridViewCell dataGridViewCell2 = DataGridView4.Rows[num16].Cells[41];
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
							dataGridViewCell2 = DataGridView4.Rows[num16].Cells[42];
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
							DataGridViewCell dataGridViewCell4 = DataGridView7.Rows[num].Cells[15 + num2];
							Type typeFromHandle3 = typeof(Math);
							array3 = new object[2];
							object[] array8 = array3;
							dataGridViewCell2 = DataGridView4.Rows[num16].Cells[9 + DataGridView6.RowCount];
							array8[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
							array3[1] = 2;
							array = array3;
							object[] array9 = array;
							array5 = new bool[2] { true, false };
							object obj3 = NewLateBinding.LateGet((object)null, typeFromHandle3, "Round", array9, (string[])null, (Type[])null, array5);
							if (array5[0])
							{
								dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
							}
							dataGridViewCell4.Value = RuntimeHelpers.GetObjectValue(obj3);
						}
						else
						{
							DataGridViewCell dataGridViewCell5 = DataGridView7.Rows[num].Cells[13 + num2];
							Type typeFromHandle4 = typeof(Math);
							object[] array3 = new object[2];
							object[] array10 = array3;
							DataGridViewCell dataGridViewCell2 = DataGridView4.Rows[num16].Cells[8 + DataGridView6.RowCount];
							array10[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
							array3[1] = 2;
							object[] array = array3;
							object[] array11 = array;
							bool[] array5 = new bool[2] { true, false };
							object obj4 = NewLateBinding.LateGet((object)null, typeFromHandle4, "Round", array11, (string[])null, (Type[])null, array5);
							if (array5[0])
							{
								dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
							}
							dataGridViewCell5.Value = RuntimeHelpers.GetObjectValue(obj4);
							DataGridViewCell dataGridViewCell6 = DataGridView7.Rows[num].Cells[14 + num2];
							Type typeFromHandle5 = typeof(Math);
							array3 = new object[2];
							object[] array12 = array3;
							dataGridViewCell2 = DataGridView4.Rows[num16].Cells[9 + DataGridView6.RowCount];
							array12[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
							array3[1] = 2;
							array = array3;
							object[] array13 = array;
							array5 = new bool[2] { true, false };
							object obj5 = NewLateBinding.LateGet((object)null, typeFromHandle5, "Round", array13, (string[])null, (Type[])null, array5);
							if (array5[0])
							{
								dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
							}
							dataGridViewCell6.Value = RuntimeHelpers.GetObjectValue(obj5);
						}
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
						DataGridViewCell dataGridViewCell7 = DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[13];
						Type typeFromHandle6 = typeof(Math);
						object[] array3 = new object[2];
						object[] array14 = array3;
						DataGridViewCell dataGridViewCell2 = DataGridView4.Rows[num22].Cells[8 + DataGridView6.RowCount];
						array14[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
						array3[1] = 2;
						object[] array = array3;
						object[] array15 = array;
						bool[] array5 = new bool[2] { true, false };
						object obj6 = NewLateBinding.LateGet((object)null, typeFromHandle6, "Round", array15, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dataGridViewCell7.Value = RuntimeHelpers.GetObjectValue(obj6);
						DataGridViewCell dataGridViewCell8 = DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[14];
						Type typeFromHandle7 = typeof(Math);
						array3 = new object[2];
						object[] array16 = array3;
						dataGridViewCell2 = DataGridView4.Rows[num22].Cells[9 + DataGridView6.RowCount];
						array16[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
						array3[1] = 2;
						array = array3;
						object[] array17 = array;
						array5 = new bool[2] { true, false };
						object obj7 = NewLateBinding.LateGet((object)null, typeFromHandle7, "Round", array17, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dataGridViewCell8.Value = RuntimeHelpers.GetObjectValue(obj7);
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
							val = (ReportDocument)((Operators.CompareString(cmbShowGrid.Text, "No", false) != 0) ? ((object)new CReportBillRegister14headLine()) : ((object)new CReportBillRegister14head()));
						}
						if (Operators.CompareString(cmbShowName.Text, "Yes", false) == 0)
						{
							val = (ReportDocument)((Operators.CompareString(cmbShowGrid.Text, "No", false) != 0) ? ((object)new CReportBillRegister14headWithNameLine()) : ((object)new CReportBillRegister14headWithName()));
						}
					}
					else
					{
						if (Operators.CompareString(cmbShowName.Text, "No", false) == 0)
						{
							val = (ReportDocument)((Operators.CompareString(cmbShowGrid.Text, "No", false) != 0) ? ((object)new CReportBillRegister14headVerticalLine()) : ((object)new CReportBillRegister14headVertical()));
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
					val = (ReportDocument)((Operators.CompareString(cmbShowGrid.Text, "No", false) != 0) ? ((object)new CReportBillRegisterLine()) : ((object)new CReportBillRegister()));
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
							val = (ReportDocument)((Operators.CompareString(cmbShowGrid.Text, "No", false) != 0) ? ((object)new CReportBillRegister14headsqftLine()) : ((object)new CReportBillRegister14headsqft()));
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
							val = (ReportDocument)((Operators.CompareString(cmbShowGrid.Text, "No", false) != 0) ? ((object)new CReportBillRegister14headVerticalsqftLine()) : ((object)new CReportBillRegister14headVerticalsqft()));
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
					val = (ReportDocument)((Operators.CompareString(cmbShowGrid.Text, "No", false) != 0) ? ((object)new CReportBillRegisterLine()) : ((object)new CReportBillRegister()));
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
