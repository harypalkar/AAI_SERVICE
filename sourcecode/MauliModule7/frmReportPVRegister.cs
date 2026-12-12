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
public class frmReportPVRegister : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblType")]
	private System.Windows.Forms.Label _lblType;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("cmbIndex")]
	private ComboBox _cmbIndex;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("grpCashBankList")]
	private System.Windows.Forms.GroupBox _grpCashBankList;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("grpVisible")]
	private System.Windows.Forms.GroupBox _grpVisible;

	[AccessedThroughProperty("lblReprotType")]
	private System.Windows.Forms.Label _lblReprotType;

	[AccessedThroughProperty("lblDateTo")]
	private System.Windows.Forms.Label _lblDateTo;

	[AccessedThroughProperty("lblDateFrom")]
	private System.Windows.Forms.Label _lblDateFrom;

	[AccessedThroughProperty("txtDepositDate")]
	private System.Windows.Forms.TextBox _txtDepositDate;

	[AccessedThroughProperty("txtBranch")]
	private System.Windows.Forms.TextBox _txtBranch;

	[AccessedThroughProperty("txtAccountNo")]
	private System.Windows.Forms.TextBox _txtAccountNo;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("grpDList")]
	private System.Windows.Forms.GroupBox _grpDList;

	[AccessedThroughProperty("grpPrint")]
	private System.Windows.Forms.GroupBox _grpPrint;

	[AccessedThroughProperty("cmbRctNoYesNo")]
	private ComboBox _cmbRctNoYesNo;

	[AccessedThroughProperty("lblRctNoYesNo")]
	private System.Windows.Forms.Label _lblRctNoYesNo;

	[AccessedThroughProperty("btnCancel")]
	private System.Windows.Forms.Button _btnCancel;

	[AccessedThroughProperty("btnPrintRegister")]
	private System.Windows.Forms.Button _btnPrintRegister;

	[AccessedThroughProperty("grpSearch")]
	private System.Windows.Forms.GroupBox _grpSearch;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private System.Windows.Forms.TextBox _txtSearch;

	[AccessedThroughProperty("grpShowReport")]
	private System.Windows.Forms.GroupBox _grpShowReport;

	[AccessedThroughProperty("GroupBox5")]
	private System.Windows.Forms.GroupBox _GroupBox5;

	[AccessedThroughProperty("txtNoTo")]
	private System.Windows.Forms.TextBox _txtNoTo;

	[AccessedThroughProperty("txtNoFrom")]
	private System.Windows.Forms.TextBox _txtNoFrom;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("grpDateRange")]
	private System.Windows.Forms.GroupBox _grpDateRange;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("grpMemberList")]
	private System.Windows.Forms.GroupBox _grpMemberList;

	[AccessedThroughProperty("Label15")]
	private System.Windows.Forms.Label _Label15;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private System.Windows.Forms.TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[AccessedThroughProperty("btnListTo")]
	private System.Windows.Forms.Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private System.Windows.Forms.TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private System.Windows.Forms.Button _btnListFrom;

	[AccessedThroughProperty("btnShowReport")]
	private System.Windows.Forms.Button _btnShowReport;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("chkShowBifurcation")]
	private System.Windows.Forms.CheckBox _chkShowBifurcation;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("grpAmountRange")]
	private System.Windows.Forms.GroupBox _grpAmountRange;

	[AccessedThroughProperty("txtAmountTo")]
	private System.Windows.Forms.TextBox _txtAmountTo;

	[AccessedThroughProperty("txtAmountFrom")]
	private System.Windows.Forms.TextBox _txtAmountFrom;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("lblBOA")]
	private System.Windows.Forms.Label _lblBOA;

	[AccessedThroughProperty("lblFileName")]
	private System.Windows.Forms.Label _lblFileName;

	private int cmpColumnNo;

	private double rectotal;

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
			KeyEventHandler value2 = cmbIndex_KeyDown;
			if (_cmbIndex != null)
			{
				_cmbIndex.KeyDown -= value2;
			}
			_cmbIndex = value;
			if (_cmbIndex != null)
			{
				_cmbIndex.KeyDown += value2;
			}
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
			KeyEventHandler value2 = cmbCashbank_KeyDown;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown -= value2;
			}
			_cmbCashbank = value;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox grpCashBankList
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCashBankList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCashBankList = value;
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
			EventHandler value3 = rb4_CheckedChanged;
			if (_rb4 != null)
			{
				_rb4.KeyDown -= value2;
				_rb4.CheckedChanged -= value3;
			}
			_rb4 = value;
			if (_rb4 != null)
			{
				_rb4.KeyDown += value2;
				_rb4.CheckedChanged += value3;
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
			EventHandler value3 = rb3_CheckedChanged;
			if (_rb3 != null)
			{
				_rb3.KeyDown -= value2;
				_rb3.CheckedChanged -= value3;
			}
			_rb3 = value;
			if (_rb3 != null)
			{
				_rb3.KeyDown += value2;
				_rb3.CheckedChanged += value3;
			}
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
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown -= value2;
				_cmbReportType.SelectedIndexChanged -= value3;
			}
			_cmbReportType = value;
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown += value2;
				_cmbReportType.SelectedIndexChanged += value3;
			}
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

	internal virtual System.Windows.Forms.Label lblReprotType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReprotType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReprotType = value;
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

	internal virtual System.Windows.Forms.TextBox txtDepositDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDepositDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDepositDate_KeyDown;
			if (_txtDepositDate != null)
			{
				_txtDepositDate.KeyDown -= value2;
			}
			_txtDepositDate = value;
			if (_txtDepositDate != null)
			{
				_txtDepositDate.KeyDown += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox txtBranch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBranch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBranch_KeyDown;
			if (_txtBranch != null)
			{
				_txtBranch.KeyDown -= value2;
			}
			_txtBranch = value;
			if (_txtBranch != null)
			{
				_txtBranch.KeyDown += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox txtAccountNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccountNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccountNo_KeyDown;
			if (_txtAccountNo != null)
			{
				_txtAccountNo.KeyDown -= value2;
			}
			_txtAccountNo = value;
			if (_txtAccountNo != null)
			{
				_txtAccountNo.KeyDown += value2;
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

	internal virtual System.Windows.Forms.GroupBox grpDList
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDList = value;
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

	internal virtual ComboBox cmbRctNoYesNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRctNoYesNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbRctNoYesNo_KeyDown;
			if (_cmbRctNoYesNo != null)
			{
				_cmbRctNoYesNo.KeyDown -= value2;
			}
			_cmbRctNoYesNo = value;
			if (_cmbRctNoYesNo != null)
			{
				_cmbRctNoYesNo.KeyDown += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label lblRctNoYesNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRctNoYesNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRctNoYesNo = value;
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

	internal virtual System.Windows.Forms.GroupBox GroupBox5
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

	internal virtual System.Windows.Forms.GroupBox grpDateRange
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

	internal virtual System.Windows.Forms.Label Label13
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

	internal virtual System.Windows.Forms.Label Label14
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

	internal virtual System.Windows.Forms.GroupBox grpMemberList
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemberList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemberList = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label15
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

	internal virtual System.Windows.Forms.Label Label16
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

	internal virtual System.Windows.Forms.Button btnShowReport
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

	internal virtual System.Windows.Forms.CheckBox chkShowBifurcation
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
			KeyEventHandler value2 = chkShowBifurcation_KeyDown;
			if (_chkShowBifurcation != null)
			{
				_chkShowBifurcation.KeyDown -= value2;
			}
			_chkShowBifurcation = value;
			if (_chkShowBifurcation != null)
			{
				_chkShowBifurcation.KeyDown += value2;
			}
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

	internal virtual System.Windows.Forms.GroupBox grpAmountRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAmountRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAmountRange = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox txtAmountTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmountTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAmountTo = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox txtAmountFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmountFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAmountFrom = value;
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
	public frmReportPVRegister()
	{
		base.KeyDown += frmReportPVRegister_KeyDown;
		base.Load += frmReportPVRegister_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportPVRegister));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.cmbIndex = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.grpCashBankList = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.lblReprotType = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtAccountNo = new System.Windows.Forms.TextBox();
		this.txtBranch = new System.Windows.Forms.TextBox();
		this.txtDepositDate = new System.Windows.Forms.TextBox();
		this.grpDList = new System.Windows.Forms.GroupBox();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.cmbRctNoYesNo = new System.Windows.Forms.ComboBox();
		this.lblRctNoYesNo = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.grpSearch = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.grpAmountRange = new System.Windows.Forms.GroupBox();
		this.txtAmountTo = new System.Windows.Forms.TextBox();
		this.txtAmountFrom = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnShowReport = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.grpMemberList = new System.Windows.Forms.GroupBox();
		this.chkShowBifurcation = new System.Windows.Forms.CheckBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.Button2 = new System.Windows.Forms.Button();
		this.lblBOA = new System.Windows.Forms.Label();
		this.lblFileName = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpCashBankList.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpDList.SuspendLayout();
		this.grpPrint.SuspendLayout();
		this.grpSearch.SuspendLayout();
		this.grpShowReport.SuspendLayout();
		this.grpAmountRange.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grpMemberList.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(133, 7);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView1.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(109, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		this.DataGridView2.TabStop = false;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(41, 16);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(31, 13);
		label2.Size = size;
		this.lblType.TabIndex = 3;
		this.lblType.Text = "Type";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "NO", "YES" });
		System.Windows.Forms.ComboBox comboBox = this.cmbNarration;
		location = new System.Drawing.Point(64, 54);
		comboBox.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbNarration;
		size = new System.Drawing.Size(57, 21);
		comboBox2.Size = size;
		this.cmbNarration.TabIndex = 23;
		this.cmbNarration.Text = "NO";
		this.cmbIndex.FormattingEnabled = true;
		this.cmbIndex.Items.AddRange(new object[2] { "No.", "Date" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbIndex;
		location = new System.Drawing.Point(64, 96);
		comboBox3.Location = location;
		this.cmbIndex.Name = "cmbIndex";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbIndex;
		size = new System.Drawing.Size(98, 21);
		comboBox4.Size = size;
		this.cmbIndex.TabIndex = 7;
		this.cmbIndex.Text = "No.";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(13, 59);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label1.TabIndex = 7;
		this.Label1.Text = "Narration";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(1, 99);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(41, 13);
		label6.Size = size;
		this.Label2.TabIndex = 8;
		this.Label2.Text = "Sort By";
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbCashbank;
		location = new System.Drawing.Point(132, 12);
		comboBox5.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbCashbank;
		size = new System.Drawing.Size(153, 24);
		comboBox6.Size = size;
		this.cmbCashbank.TabIndex = 11;
		this.grpCashBankList.Controls.Add(this.rb4);
		this.grpCashBankList.Controls.Add(this.cmbCashbank);
		this.grpCashBankList.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox = this.grpCashBankList;
		location = new System.Drawing.Point(0, 116);
		groupBox.Location = location;
		this.grpCashBankList.Name = "grpCashBankList";
		System.Windows.Forms.GroupBox groupBox2 = this.grpCashBankList;
		size = new System.Drawing.Size(304, 41);
		groupBox2.Size = size;
		this.grpCashBankList.TabIndex = 8;
		this.grpCashBankList.TabStop = false;
		this.grpCashBankList.Text = "Cash / Bank";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(64, 15);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 10;
		this.rb4.TabStop = true;
		this.rb4.Text = "Selected";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb3;
		location = new System.Drawing.Point(13, 15);
		radioButton3.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton4 = this.rb3;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rb3.TabIndex = 9;
		this.rb3.TabStop = true;
		this.rb3.Text = "All";
		this.rb3.UseVisualStyleBackColor = true;
		this.cmbReportType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[5] { "Register", "Register with Interest Bifurcation", "Register with Name", "Cheque Deposit List", "Excel Export" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbReportType;
		location = new System.Drawing.Point(9, 28);
		comboBox7.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbReportType;
		size = new System.Drawing.Size(295, 24);
		comboBox8.Size = size;
		this.cmbReportType.TabIndex = 22;
		this.cmbReportType.Text = "Register";
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpVisible;
		location = new System.Drawing.Point(734, 562);
		groupBox3.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox4 = this.grpVisible;
		size = new System.Drawing.Size(162, 35);
		groupBox4.Size = size;
		this.grpVisible.TabIndex = 12;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView7;
		location = new System.Drawing.Point(73, 8);
		dataGridView5.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView7;
		size = new System.Drawing.Size(17, 18);
		dataGridView6.Size = size;
		this.DataGridView7.TabIndex = 9;
		this.DataGridView7.TabStop = false;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView6;
		location = new System.Drawing.Point(88, 7);
		dataGridView7.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView6;
		size = new System.Drawing.Size(17, 18);
		dataGridView8.Size = size;
		this.DataGridView6.TabIndex = 8;
		this.DataGridView6.TabStop = false;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView4;
		location = new System.Drawing.Point(111, 10);
		dataGridView9.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView4;
		size = new System.Drawing.Size(10, 11);
		dataGridView10.Size = size;
		this.DataGridView4.TabIndex = 7;
		this.DataGridView4.TabStop = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView3;
		location = new System.Drawing.Point(76, 12);
		dataGridView11.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView12.Size = size;
		this.DataGridView3.TabIndex = 6;
		this.DataGridView3.TabStop = false;
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDateTo;
		location = new System.Drawing.Point(6, 16);
		label7.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label8 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.lblDateTo.TabIndex = 5;
		this.lblDateTo.Text = "Label5";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateFrom;
		location = new System.Drawing.Point(67, 16);
		label9.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label10 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.lblDateFrom.TabIndex = 4;
		this.lblDateFrom.Text = "Label4";
		this.lblReprotType.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblReprotType;
		location = new System.Drawing.Point(6, 12);
		label11.Location = location;
		this.lblReprotType.Name = "lblReprotType";
		System.Windows.Forms.Label label12 = this.lblReprotType;
		size = new System.Drawing.Size(66, 13);
		label12.Size = size;
		this.lblReprotType.TabIndex = 13;
		this.lblReprotType.Text = "Report Type";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(12, 38);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(41, 13);
		label14.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Text = "Branch";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(14, 19);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(67, 13);
		label16.Size = size;
		this.Label4.TabIndex = 20;
		this.Label4.Text = "Account No.";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label5;
		location = new System.Drawing.Point(12, 60);
		label17.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label18 = this.Label5;
		size = new System.Drawing.Size(30, 13);
		label18.Size = size;
		this.Label5.TabIndex = 21;
		this.Label5.Text = "Date";
		System.Windows.Forms.TextBox textBox = this.txtAccountNo;
		location = new System.Drawing.Point(85, 16);
		textBox.Location = location;
		this.txtAccountNo.MaxLength = 25;
		this.txtAccountNo.Name = "txtAccountNo";
		System.Windows.Forms.TextBox textBox2 = this.txtAccountNo;
		size = new System.Drawing.Size(165, 20);
		textBox2.Size = size;
		this.txtAccountNo.TabIndex = 26;
		System.Windows.Forms.TextBox textBox3 = this.txtBranch;
		location = new System.Drawing.Point(85, 38);
		textBox3.Location = location;
		this.txtBranch.MaxLength = 50;
		this.txtBranch.Name = "txtBranch";
		System.Windows.Forms.TextBox textBox4 = this.txtBranch;
		size = new System.Drawing.Size(165, 20);
		textBox4.Size = size;
		this.txtBranch.TabIndex = 27;
		System.Windows.Forms.TextBox textBox5 = this.txtDepositDate;
		location = new System.Drawing.Point(85, 60);
		textBox5.Location = location;
		this.txtDepositDate.MaxLength = 25;
		this.txtDepositDate.Name = "txtDepositDate";
		System.Windows.Forms.TextBox textBox6 = this.txtDepositDate;
		size = new System.Drawing.Size(165, 20);
		textBox6.Size = size;
		this.txtDepositDate.TabIndex = 28;
		this.grpDList.Controls.Add(this.txtDepositDate);
		this.grpDList.Controls.Add(this.txtBranch);
		this.grpDList.Controls.Add(this.Label3);
		this.grpDList.Controls.Add(this.txtAccountNo);
		this.grpDList.Controls.Add(this.Label4);
		this.grpDList.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDList;
		location = new System.Drawing.Point(32, 81);
		groupBox5.Location = location;
		this.grpDList.Name = "grpDList";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDList;
		size = new System.Drawing.Size(259, 84);
		groupBox6.Size = size;
		this.grpDList.TabIndex = 25;
		this.grpDList.TabStop = false;
		this.grpDList.Text = "Deposit List Details";
		this.grpPrint.Controls.Add(this.cmbRctNoYesNo);
		this.grpPrint.Controls.Add(this.lblRctNoYesNo);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.grpDList);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.lblReprotType);
		this.grpPrint.Controls.Add(this.cmbReportType);
		this.grpPrint.Controls.Add(this.Label1);
		this.grpPrint.Controls.Add(this.cmbNarration);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(670, 351);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(311, 205);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 21;
		this.grpPrint.TabStop = false;
		this.cmbRctNoYesNo.FormattingEnabled = true;
		this.cmbRctNoYesNo.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbRctNoYesNo;
		location = new System.Drawing.Point(247, 56);
		comboBox9.Location = location;
		this.cmbRctNoYesNo.Name = "cmbRctNoYesNo";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbRctNoYesNo;
		size = new System.Drawing.Size(57, 21);
		comboBox10.Size = size;
		this.cmbRctNoYesNo.TabIndex = 24;
		this.cmbRctNoYesNo.Text = "No";
		this.lblRctNoYesNo.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblRctNoYesNo;
		location = new System.Drawing.Point(170, 59);
		label19.Location = location;
		this.lblRctNoYesNo.Name = "lblRctNoYesNo";
		System.Windows.Forms.Label label20 = this.lblRctNoYesNo;
		size = new System.Drawing.Size(74, 13);
		label20.Size = size;
		this.lblRctNoYesNo.TabIndex = 45;
		this.lblRctNoYesNo.Text = "Show Rct.No.";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(177, 164);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(64, 33);
		button2.Size = size;
		this.btnCancel.TabIndex = 30;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnPrintRegister;
		location = new System.Drawing.Point(96, 164);
		button3.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button4 = this.btnPrintRegister;
		size = new System.Drawing.Size(64, 33);
		button4.Size = size;
		this.btnPrintRegister.TabIndex = 29;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.grpSearch.Controls.Add(this.cmbSearch);
		this.grpSearch.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSearch;
		location = new System.Drawing.Point(668, 304);
		groupBox9.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearch;
		size = new System.Drawing.Size(313, 51);
		groupBox10.Size = size;
		this.grpSearch.TabIndex = 18;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[11]
		{
			"Mem.Code", "Name", "Principal", "Interest", "Total", "Chq.No.", "Chq.Date", "Bank Name", "Narration1", "Acc. Code",
			"Cash/Bank Name"
		});
		System.Windows.Forms.ComboBox comboBox11 = this.cmbSearch;
		location = new System.Drawing.Point(10, 19);
		comboBox11.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbSearch;
		size = new System.Drawing.Size(135, 21);
		comboBox12.Size = size;
		this.cmbSearch.TabIndex = 19;
		System.Windows.Forms.TextBox textBox7 = this.txtSearch;
		location = new System.Drawing.Point(151, 19);
		textBox7.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox8 = this.txtSearch;
		size = new System.Drawing.Size(156, 20);
		textBox8.Size = size;
		this.txtSearch.TabIndex = 20;
		this.grpShowReport.Controls.Add(this.grpAmountRange);
		this.grpShowReport.Controls.Add(this.btnShowReport);
		this.grpShowReport.Controls.Add(this.GroupBox5);
		this.grpShowReport.Controls.Add(this.grpMemberList);
		this.grpShowReport.Controls.Add(this.cmbIndex);
		this.grpShowReport.Controls.Add(this.grpDateRange);
		this.grpShowReport.Controls.Add(this.Label2);
		this.grpShowReport.Controls.Add(this.grpCashBankList);
		System.Windows.Forms.GroupBox groupBox11 = this.grpShowReport;
		location = new System.Drawing.Point(670, 4);
		groupBox11.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox12 = this.grpShowReport;
		size = new System.Drawing.Size(310, 302);
		groupBox12.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.grpAmountRange.Controls.Add(this.txtAmountTo);
		this.grpAmountRange.Controls.Add(this.txtAmountFrom);
		this.grpAmountRange.Controls.Add(this.Label6);
		this.grpAmountRange.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox13 = this.grpAmountRange;
		location = new System.Drawing.Point(3, 156);
		groupBox13.Location = location;
		this.grpAmountRange.Name = "grpAmountRange";
		System.Windows.Forms.GroupBox groupBox14 = this.grpAmountRange;
		size = new System.Drawing.Size(304, 45);
		groupBox14.Size = size;
		this.grpAmountRange.TabIndex = 44;
		this.grpAmountRange.TabStop = false;
		this.grpAmountRange.Text = "Amount Range";
		System.Windows.Forms.TextBox textBox9 = this.txtAmountTo;
		location = new System.Drawing.Point(187, 15);
		textBox9.Location = location;
		this.txtAmountTo.Name = "txtAmountTo";
		System.Windows.Forms.TextBox textBox10 = this.txtAmountTo;
		size = new System.Drawing.Size(99, 20);
		textBox10.Size = size;
		this.txtAmountTo.TabIndex = 3;
		this.txtAmountTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox11 = this.txtAmountFrom;
		location = new System.Drawing.Point(61, 14);
		textBox11.Location = location;
		this.txtAmountFrom.Name = "txtAmountFrom";
		System.Windows.Forms.TextBox textBox12 = this.txtAmountFrom;
		size = new System.Drawing.Size(98, 20);
		textBox12.Size = size;
		this.txtAmountFrom.TabIndex = 2;
		this.txtAmountFrom.Text = "1";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label6;
		location = new System.Drawing.Point(161, 18);
		label21.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label22 = this.Label6;
		size = new System.Drawing.Size(20, 13);
		label22.Size = size;
		this.Label6.TabIndex = 43;
		this.Label6.Text = "To";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label7;
		location = new System.Drawing.Point(9, 17);
		label23.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label24 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label24.Size = size;
		this.Label7.TabIndex = 42;
		this.Label7.Text = "From";
		System.Windows.Forms.Button button5 = this.btnShowReport;
		location = new System.Drawing.Point(117, 262);
		button5.Location = location;
		this.btnShowReport.Name = "btnShowReport";
		System.Windows.Forms.Button button6 = this.btnShowReport;
		size = new System.Drawing.Size(100, 39);
		button6.Size = size;
		this.btnShowReport.TabIndex = 17;
		this.btnShowReport.Text = "&Show Report";
		this.btnShowReport.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.cmbSubTranType);
		this.GroupBox5.Controls.Add(this.txtNoTo);
		this.GroupBox5.Controls.Add(this.txtNoFrom);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox5;
		location = new System.Drawing.Point(0, 4);
		groupBox15.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox5;
		size = new System.Drawing.Size(304, 45);
		groupBox16.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "No. Range";
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cmbSubTranType;
		location = new System.Drawing.Point(10, 14);
		comboBox13.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbSubTranType;
		size = new System.Drawing.Size(75, 21);
		comboBox14.Size = size;
		this.cmbSubTranType.TabIndex = 18;
		System.Windows.Forms.TextBox textBox13 = this.txtNoTo;
		location = new System.Drawing.Point(223, 12);
		textBox13.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox14 = this.txtNoTo;
		size = new System.Drawing.Size(78, 20);
		textBox14.Size = size;
		this.txtNoTo.TabIndex = 3;
		this.txtNoTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox15 = this.txtNoFrom;
		location = new System.Drawing.Point(120, 13);
		textBox15.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox16 = this.txtNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox16.Size = size;
		this.txtNoFrom.TabIndex = 2;
		this.txtNoFrom.Text = "1";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label11;
		location = new System.Drawing.Point(200, 15);
		label25.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label26 = this.Label11;
		size = new System.Drawing.Size(20, 13);
		label26.Size = size;
		this.Label11.TabIndex = 43;
		this.Label11.Text = "To";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label12;
		location = new System.Drawing.Point(85, 17);
		label27.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label28 = this.Label12;
		size = new System.Drawing.Size(30, 13);
		label28.Size = size;
		this.Label12.TabIndex = 42;
		this.Label12.Text = "From";
		this.grpMemberList.Controls.Add(this.chkShowBifurcation);
		this.grpMemberList.Controls.Add(this.Label15);
		this.grpMemberList.Controls.Add(this.txtMemCodeFrom);
		this.grpMemberList.Controls.Add(this.Label16);
		this.grpMemberList.Controls.Add(this.btnListTo);
		this.grpMemberList.Controls.Add(this.txtMemCodeTo);
		this.grpMemberList.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox17 = this.grpMemberList;
		location = new System.Drawing.Point(0, 201);
		groupBox17.Location = location;
		this.grpMemberList.Name = "grpMemberList";
		System.Windows.Forms.GroupBox groupBox18 = this.grpMemberList;
		size = new System.Drawing.Size(304, 63);
		groupBox18.Size = size;
		this.grpMemberList.TabIndex = 12;
		this.grpMemberList.TabStop = false;
		this.grpMemberList.Text = "Member Range";
		this.chkShowBifurcation.AutoSize = true;
		this.chkShowBifurcation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkShowBifurcation;
		location = new System.Drawing.Point(10, 43);
		checkBox.Location = location;
		this.chkShowBifurcation.Name = "chkShowBifurcation";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowBifurcation;
		size = new System.Drawing.Size(146, 17);
		checkBox2.Size = size;
		this.chkShowBifurcation.TabIndex = 98;
		this.chkShowBifurcation.Text = "Show Receipt Bifurcation";
		this.chkShowBifurcation.UseVisualStyleBackColor = true;
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label15.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label29 = this.Label15;
		location = new System.Drawing.Point(165, 19);
		label29.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label30 = this.Label15;
		size = new System.Drawing.Size(20, 13);
		label30.Size = size;
		this.Label15.TabIndex = 97;
		this.Label15.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(64, 15);
		textBox17.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox18 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox18.Size = size;
		this.txtMemCodeFrom.TabIndex = 13;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label16.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label31 = this.Label16;
		location = new System.Drawing.Point(13, 21);
		label31.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label32 = this.Label16;
		size = new System.Drawing.Size(30, 13);
		label32.Size = size;
		this.Label16.TabIndex = 96;
		this.Label16.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListTo;
		location = new System.Drawing.Point(266, 11);
		button7.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button8 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button8.Size = size;
		this.btnListTo.TabIndex = 16;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtMemCodeTo;
		location = new System.Drawing.Point(191, 12);
		textBox19.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox20 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox20.Size = size;
		this.txtMemCodeTo.TabIndex = 15;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnListFrom;
		location = new System.Drawing.Point(139, 14);
		button9.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button10 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button10.Size = size;
		this.btnListFrom.TabIndex = 14;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.grpDateRange.Controls.Add(this.mtxtDateFrom);
		this.grpDateRange.Controls.Add(this.mtxtDateTo);
		this.grpDateRange.Controls.Add(this.Label13);
		this.grpDateRange.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox19 = this.grpDateRange;
		location = new System.Drawing.Point(0, 48);
		groupBox19.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox20 = this.grpDateRange;
		size = new System.Drawing.Size(304, 45);
		groupBox20.Size = size;
		this.grpDateRange.TabIndex = 4;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Period Range";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(64, 14);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 5;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateTo;
		location = new System.Drawing.Point(191, 14);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 6;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label13;
		location = new System.Drawing.Point(165, 19);
		label33.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label34 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label34.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "To";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label14;
		location = new System.Drawing.Point(13, 19);
		label35.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label36 = this.Label14;
		size = new System.Drawing.Size(30, 13);
		label36.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "From";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView5;
		location = new System.Drawing.Point(0, 0);
		dataGridView13.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView5;
		size = new System.Drawing.Size(662, 572);
		dataGridView14.Size = size;
		this.DataGridView5.TabIndex = 25;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(483, 271);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button12.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.lblBOA.AutoSize = true;
		System.Windows.Forms.Label label37 = this.lblBOA;
		location = new System.Drawing.Point(62, 11);
		label37.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label38 = this.lblBOA;
		size = new System.Drawing.Size(28, 13);
		label38.Size = size;
		this.lblBOA.TabIndex = 10;
		this.lblBOA.Text = "Print";
		this.lblFileName.AutoSize = true;
		System.Windows.Forms.Label label39 = this.lblFileName;
		location = new System.Drawing.Point(99, 10);
		label39.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label40 = this.lblFileName;
		size = new System.Drawing.Size(51, 13);
		label40.Size = size;
		this.lblFileName.TabIndex = 11;
		this.lblFileName.Text = "FileName";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 573);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.grpSearch);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportPVRegister";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Register Printing";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpCashBankList.ResumeLayout(false);
		this.grpCashBankList.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpDList.ResumeLayout(false);
		this.grpDList.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		this.grpSearch.ResumeLayout(false);
		this.grpSearch.PerformLayout();
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.grpAmountRange.ResumeLayout(false);
		this.grpAmountRange.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grpMemberList.ResumeLayout(false);
		this.grpMemberList.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.ResumeLayout(false);
	}

	private void frmReportPVRegister_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportPVRegister_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpSearch.Visible = false;
		grpShowReport.Enabled = true;
		chkShowBifurcation.Checked = false;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
		checked
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				chkShowBifurcation.Checked = false;
				chkShowBifurcation.Visible = false;
			}
			else if ((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0))
			{
				chkShowBifurcation.Checked = true;
				chkShowBifurcation.Visible = true;
			}
			else
			{
				chkShowBifurcation.Checked = false;
				chkShowBifurcation.Visible = false;
			}
			Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			Constant.dateRangeto = Constant.socFYEND.ToString();
			Constant.NumberRangeFrom = 1;
			Constant.NumberRangeto = 999999;
			Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			GetFillCashCmb();
			cmbNarration.Text = "NO";
			rb3.Checked = true;
			cmbCashbank.Enabled = false;
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				cmbSubTranType.Visible = true;
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= '" + lblType.Text + "' ) order by Sub_Abr asc", selectConnection);
				System.Data.DataTable dataTable = new System.Data.DataTable("SocTranType");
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
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
			{
				cmbReportType.Visible = false;
				lblReprotType.Visible = false;
				grpMemberList.Visible = false;
				lblRctNoYesNo.Visible = false;
				cmbRctNoYesNo.Visible = false;
				grpAmountRange.Visible = true;
				grpDList.Visible = false;
				grpSearch.Visible = false;
			}
			if ((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0) | (Operators.CompareString(lblType.Text, "MJnl", false) == 0))
			{
				cmbReportType.Visible = true;
				lblReprotType.Visible = true;
				grpAmountRange.Visible = false;
				grpSearch.Visible = false;
				if (Operators.CompareString(cmbReportType.Text, "Cheque Deposit List", false) == 0)
				{
					grpDList.Visible = true;
					lblRctNoYesNo.Visible = true;
					cmbRctNoYesNo.Visible = true;
				}
				else
				{
					grpDList.Visible = false;
					lblRctNoYesNo.Visible = false;
					cmbRctNoYesNo.Visible = false;
				}
				if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
				{
					cmbIndex.Items.Clear();
					cmbIndex.Items.Add("No.");
					cmbIndex.Items.Add("Date");
					grpMemberList.Visible = false;
					cmbReportType.Visible = false;
				}
				else
				{
					cmbIndex.Items.Clear();
					cmbIndex.Items.Add("No.");
					cmbIndex.Items.Add("Date");
					cmbIndex.Items.Add("Member Code");
					grpMemberList.Visible = true;
				}
			}
			if ((Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "MJnl", false) == 0))
			{
				grpCashBankList.Visible = false;
				grpAmountRange.Visible = false;
			}
			else
			{
				grpCashBankList.Visible = true;
			}
			if (Operators.CompareString(lblType.Text, "OpBR", false) == 0)
			{
				grpDateRange.Visible = false;
			}
			else
			{
				grpDateRange.Visible = true;
			}
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			DataGridView5.ColumnCount = 37;
			DataGridView5.RowCount = 0;
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		if (!Versioned.IsNumeric((object)txtNoFrom.Text))
		{
			txtNoFrom.Text = Conversions.ToString(0);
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
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
			double[] array = new double[23];
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				oleDbDataAdapter = ((Operators.CompareString(cmbIndex.Text, "No.", false) != 0) ? new OleDbDataAdapter("SELECT SocTran.SubTranType, SocTran.SocTranDate, SocTran.SubTranNo, SocAccount.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode  FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' AND SocTran.SubTranType = '" + cmbSubTranType.Text + "' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + "  ) ORDER BY SocTran.SocTranDate, SocTran.SocTranNo, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SubTranType, SocTran.SocTranDate, SocTran.SubTranNo, SocAccount.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode  FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' AND SocTran.SubTranType = '" + cmbSubTranType.Text + "' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + "  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection));
			}
			if (Operators.CompareString(lblType.Text, "Jrnl", false) == 0)
			{
				oleDbDataAdapter = ((Operators.CompareString(cmbIndex.Text, "No.", false) != 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranDate, SocTran.SocTranNo, SocAccount.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode  FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + "  ) ORDER BY SocTran.SocTranDate, SocTran.SocTranNo, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranDate, SocTran.SocTranNo, SocAccount.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode  FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + "  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection));
			}
			if (Operators.CompareString(lblType.Text, "OpBR", false) == 0)
			{
				oleDbDataAdapter = ((Operators.CompareString(cmbIndex.Text, "No.", false) != 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranDate, SocTran.SocTranNo, SocAccount.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode  FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " ) ORDER BY SocTran.SocTranDate, SocTran.SocTranNo, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranDate, SocTran.SocTranNo, SocAccount.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode  FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection));
			}
			if ((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0))
			{
				oleDbDataAdapter = (chkShowBifurcation.Checked ? ((Operators.CompareString(cmbIndex.Text, "No.", false) == 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName, SocTran.AccName1, SocMember.MemName, SocTran.SocTranPrin, SocTran.SocTranInt, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.MainAccount, SocAccount.AccCode, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM ((SocMember INNER JOIN SocTran ON SocMember.MemCode = SocTran.AccName1) INNER JOIN SocAccount ON SocTran.AccName = SocAccount.AccName) INNER JOIN RctBif ON (SocTran.SocTranNo = RctBif.Tran_No) AND (SocTran.SocTranType = RctBif.Tran_Type) WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ") AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.AccName1)>='" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocTran.AccName1)<='" + Constant.MemberCodeRangeto.Trim() + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate", oleDbConnection) : ((Operators.CompareString(cmbIndex.Text, "Member Code", false) != 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName, SocTran.AccName1, SocMember.MemName, SocTran.SocTranPrin, SocTran.SocTranInt, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.MainAccount, SocAccount.AccCode, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM ((SocMember INNER JOIN SocTran ON SocMember.MemCode = SocTran.AccName1) INNER JOIN SocAccount ON SocTran.AccName = SocAccount.AccName) INNER JOIN RctBif ON (SocTran.SocTranNo = RctBif.Tran_No) AND (SocTran.SocTranType = RctBif.Tran_Type) WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ") AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.AccName1)>='" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocTran.AccName1)<='" + Constant.MemberCodeRangeto.Trim() + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranDate, SocTran.SocTranNo", oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName, SocTran.AccName1, SocMember.MemName, SocTran.SocTranPrin, SocTran.SocTranInt, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.MainAccount, SocAccount.AccCode, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM ((SocMember INNER JOIN SocTran ON SocMember.MemCode = SocTran.AccName1) INNER JOIN SocAccount ON SocTran.AccName = SocAccount.AccName) INNER JOIN RctBif ON (SocTran.SocTranNo = RctBif.Tran_No) AND (SocTran.SocTranType = RctBif.Tran_Type) WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ") AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.AccName1)>='" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocTran.AccName1)<='" + Constant.MemberCodeRangeto.Trim() + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.AccName1, SocTran.SocTranDate, SocTran.SocTranNo", oleDbConnection))) : ((Operators.CompareString(cmbIndex.Text, "No.", false) == 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName, SocTran.AccName1, SocMember.MemName, SocTran.SocTranPrin, SocTran.SocTranInt, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.MainAccount, SocAccount.AccCode FROM (SocMember INNER JOIN SocTran ON SocMember.MemCode = SocTran.AccName1) INNER JOIN SocAccount ON SocTran.AccName = SocAccount.AccName WHERE(SocTran.SocTranType = '" + lblType.Text + "' AND SocTran.MainAccount ='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate", oleDbConnection) : ((Operators.CompareString(cmbIndex.Text, "Member Code", false) != 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName, SocTran.AccName1, SocMember.MemName, SocTran.SocTranPrin, SocTran.SocTranInt, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.MainAccount, SocAccount.AccCode FROM (SocMember INNER JOIN SocTran ON SocMember.MemCode = SocTran.AccName1) INNER JOIN SocAccount ON SocTran.AccName = SocAccount.AccName WHERE(SocTran.SocTranType = '" + lblType.Text + "' AND SocTran.MainAccount ='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' ) ORDER BY SocTran.SocTranDate, SocTran.SocTranNo", oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName, SocTran.AccName1, SocMember.MemName, SocTran.SocTranPrin, SocTran.SocTranInt, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.MainAccount, SocAccount.AccCode FROM (SocMember INNER JOIN SocTran ON SocMember.MemCode = SocTran.AccName1) INNER JOIN SocAccount ON SocTran.AccName = SocAccount.AccName WHERE(SocTran.SocTranType = '" + lblType.Text + "' AND SocTran.MainAccount ='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' ) ORDER BY SocTran.AccName1, SocTran.SocTranDate, SocTran.SocTranNo", oleDbConnection))));
			}
			if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
			{
				oleDbDataAdapter = ((Operators.CompareString(cmbIndex.Text, "No.", false) != 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranDate, SocTran.SocTranNo, SocMember.MemName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocMember.MemCode, SocTran.SocTranPrin, SocTran.SocTranInt,  SocMember.SocAccountMainId,  SocMember.MemName1, SocMember.MemName2, SocMember.MemName3  FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranType)='MJnl') AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ")) ORDER BY SocTran.SocTranDate, SocTran.SocTranNo, SocTran.SocTranId", oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranDate, SocTran.SocTranNo, SocMember.MemName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocMember.MemCode, SocTran.SocTranPrin, SocTran.SocTranInt,  SocMember.SocAccountMainId,  SocMember.MemName1, SocMember.MemName2, SocMember.MemName3  FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranType)='MJnl') AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ")) ORDER BY SocTran.SocTranNo, SocTran.SocTranId, SocTran.SocTranDate", oleDbConnection));
			}
			System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView2.DataSource = dataTable;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
			System.Data.DataTable dataTable2 = new System.Data.DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView4.DataSource = dataTable2;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			oleDbConnection.Close();
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
				if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
				{
					oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SubTranType, SocTran.SocTranDate, SocTran.SubTranNo, SocAccount.AccName, SocTran.SocTranAmountR, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode, SocTran.MainAccount FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE (((SocTran.SubTranType)='" + cmbSubTranType.Text + "') AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranAmountR)>=" + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)) + "  And (SocTran.SocTranAmountR)<=" + Conversions.ToString(Conversion.Val(txtAmountTo.Text)) + ") AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ") AND ((SocTran.MainAccount)='Y') AND ((SocTran.SocTranType)='" + lblType.Text + "')) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection);
				}
				if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
				{
					oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SubTranType, SocTran.SocTranDate, SocTran.SubTranNo, SocAccount.AccName, SocTran.SocTranAmount, SocTran.SocTranAmountR, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocAccount.AccCode, SocTran.MainAccount FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocTran ON SocAccount.SocAccountMainId = SocTran.SocAccountMainId WHERE (((SocTran.SubTranType)='" + cmbSubTranType.Text + "') AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranAmount)>=" + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)) + "  And (SocTran.SocTranAmount)<=" + Conversions.ToString(Conversion.Val(txtAmountTo.Text)) + ") AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ") AND ((SocTran.MainAccount)='Y') AND ((SocTran.SocTranType)='" + lblType.Text + "')) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC , SocTran.SocTranId", oleDbConnection);
				}
				System.Data.DataTable dataTable3 = new System.Data.DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView6.DataSource = dataTable3;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				oleDbConnection.Close();
			}
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			DataGridView5.ColumnCount = 37;
			DataGridView5.RowCount = 0;
			int num;
			int num3;
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
			{
				DataGridView5.Columns[0].HeaderText = "No";
				DataGridView5.Columns[1].HeaderText = "Date";
				DataGridView5.Columns[2].HeaderText = "Code";
				DataGridView5.Columns[3].HeaderText = "Name";
				DataGridView5.Columns[4].HeaderText = "Chq.No.";
				DataGridView5.Columns[5].HeaderText = "Debit";
				DataGridView5.Columns[6].HeaderText = "Credit";
				DataGridView5.Columns[7].HeaderText = "Chq.Dt";
				DataGridView5.Columns[8].HeaderText = "Bill No.";
				DataGridView5.Columns[9].HeaderText = "Narration1";
				DataGridView5.Columns[10].HeaderText = "Narration2";
				DataGridView5.Columns[11].HeaderText = "Narration3";
				DataGridView5.Columns[5].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[5].ValueType = typeof(double);
				DataGridView5.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView5.Columns[6].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[6].ValueType = typeof(double);
				DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView5.Columns[0].Width = 70;
				DataGridView5.Columns[1].Width = 70;
				DataGridView5.Columns[2].Width = 70;
				DataGridView5.Columns[3].Width = 160;
				DataGridView5.Columns[4].Width = 70;
				DataGridView5.Columns[5].Width = 100;
				DataGridView5.Columns[6].Width = 100;
				num = 12;
				int num2;
				do
				{
					DataGridView5.Columns[num].Visible = false;
					num++;
					num2 = num;
					num3 = 36;
				}
				while (num2 <= num3);
			}
			if ((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0) | (Operators.CompareString(lblType.Text, "MJnl", false) == 0))
			{
				DataGridView5.Columns[0].HeaderText = "No";
				DataGridView5.Columns[1].HeaderText = "Date";
				DataGridView5.Columns[2].HeaderText = "Mem.Code";
				DataGridView5.Columns[3].HeaderText = "Name";
				DataGridView5.Columns[4].HeaderText = "Principal";
				DataGridView5.Columns[5].HeaderText = "Interest";
				if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
				{
					DataGridView5.Columns[6].HeaderText = "Debit";
					DataGridView5.Columns[7].HeaderText = "Credit";
					DataGridView5.Columns[8].HeaderText = "Chq.Dt";
					DataGridView5.Columns[9].HeaderText = "Bill No.";
					DataGridView5.Columns[10].HeaderText = "Narration1";
					DataGridView5.Columns[11].HeaderText = "Narration2";
					DataGridView5.Columns[12].HeaderText = "Narration3";
				}
				else
				{
					DataGridView5.Columns[6].HeaderText = "Total";
					DataGridView5.Columns[7].HeaderText = "Acc. Code";
					DataGridView5.Columns[8].HeaderText = "Chq.No.";
					DataGridView5.Columns[9].HeaderText = "Chq.Date";
					DataGridView5.Columns[10].HeaderText = "Bank Name";
					DataGridView5.Columns[11].HeaderText = "Narration1";
					DataGridView5.Columns[12].HeaderText = "Cash/Bank Name";
				}
				DataGridView5.Columns[4].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[4].ValueType = typeof(double);
				DataGridView5.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView5.Columns[5].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[5].ValueType = typeof(double);
				DataGridView5.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView5.Columns[6].DefaultCellStyle.Format = "N2";
				DataGridView5.Columns[6].ValueType = typeof(double);
				DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
				{
					DataGridView5.Columns[7].DefaultCellStyle.Format = "N2";
					DataGridView5.Columns[7].ValueType = typeof(double);
					DataGridView5.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				}
				DataGridView5.Columns[0].Width = 70;
				DataGridView5.Columns[1].Width = 70;
				DataGridView5.Columns[2].Width = 70;
				DataGridView5.Columns[3].Width = 100;
				DataGridView5.Columns[4].Width = 100;
				DataGridView5.Columns[5].Width = 100;
				DataGridView5.Columns[6].Width = 100;
				DataGridView5.Columns[7].Width = 100;
				DataGridView5.Columns[8].Width = 100;
				if (!chkShowBifurcation.Checked)
				{
					num = 13;
					int num4;
					do
					{
						DataGridView5.Columns[num].Visible = false;
						num++;
						num4 = num;
						num3 = 36;
					}
					while (num4 <= num3);
				}
				else
				{
					num = 13;
					int num5;
					do
					{
						DataGridView5.Columns[num].Visible = true;
						num++;
						num5 = num;
						num3 = 36;
					}
					while (num5 <= num3);
					int num6 = DataGridView4.RowCount - 1;
					num = 0;
					while (true)
					{
						int num7 = num;
						num3 = num6;
						if (num7 > num3)
						{
							break;
						}
						DataGridView5.Columns[num + 13].HeaderText = Conversions.ToString(DataGridView4.Rows[num].Cells[3].Value);
						num++;
					}
					num = DataGridView4.RowCount + 13;
					while (true)
					{
						int num8 = num;
						num3 = 33;
						if (num8 > num3)
						{
							break;
						}
						DataGridView5.Columns[num].Visible = false;
						num++;
					}
					DataGridView5.Columns[34].HeaderText = "Interest";
					DataGridView5.Columns[35].HeaderText = "Total";
					num = 0;
					int num9;
					do
					{
						array[num] = Conversions.ToDouble("0");
						num++;
						num9 = num;
						num3 = 22;
					}
					while (num9 <= num3);
				}
			}
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			DataGridView1.ColumnCount = 38;
			DataGridView1.RowCount = 0;
			num = 0;
			int num10;
			do
			{
				DataGridView1.Columns[num].Name = "C" + (num + 1).ToString().Trim();
				num++;
				num10 = num;
				num3 = 37;
			}
			while (num10 <= num3);
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
			{
				if (rb3.Checked)
				{
					int num11 = DataGridView2.RowCount - 1;
					num = 0;
					while (true)
					{
						int num12 = num;
						num3 = num11;
						if (num12 > num3)
						{
							break;
						}
						int num13 = 0;
						if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
						{
							int num14 = DataGridView6.RowCount - 1;
							int num15 = 0;
							while (true)
							{
								int num16 = num15;
								num3 = num14;
								if (num16 > num3)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView2.Rows[num].Cells[0].Value, DataGridView6.Rows[num15].Cells[0].Value, false), Operators.CompareObjectEqual(DataGridView2.Rows[num].Cells[2].Value, DataGridView6.Rows[num15].Cells[2].Value, false))))
								{
									num13 = 1;
								}
								num15++;
							}
						}
						if ((Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
						{
							num13 = 1;
						}
						if (num13 == 1)
						{
							DataGridView1.Rows.Add();
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[1].Value);
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[0].Value);
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[2].Value);
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[3].Value);
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[12].Value);
							if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num].Cells[4].Value, (object)0, false))
							{
								DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[4].Value);
							}
							else
							{
								DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].Value = Operators.NegateObject(DataGridView2.Rows[num].Cells[4].Value);
							}
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[5].Value);
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[6].Value)))
							{
								DataGridView2.Rows[num].Cells[6].Value = "Chq. Dt. " + DataGridView2.Rows[num].Cells[6].Value.ToString().Trim();
							}
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[7].Value)))
							{
								DataGridView2.Rows[num].Cells[7].Value = "Bill No. " + DataGridView2.Rows[num].Cells[7].Value.ToString().Trim();
							}
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[6].Value);
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[7].Value);
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[8].Value);
							if (Operators.CompareString(DataGridView2.Rows[num].Cells[6].Value.ToString(), "Chq. Dt. ", false) == 0)
							{
								DataGridView2.Rows[num].Cells[6].Value = "";
							}
							if (Operators.CompareString(DataGridView2.Rows[num].Cells[7].Value.ToString(), "Bill No. ", false) == 0)
							{
								DataGridView2.Rows[num].Cells[7].Value = "";
							}
							DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[9].Value = Strings.Trim(DataGridView2.Rows[num].Cells[5].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[6].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[7].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[9].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[10].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[11].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[8].Value.ToString().Trim());
						}
						num13 = 0;
						num++;
					}
				}
				if (rb4.Checked)
				{
					int num17 = 0;
					int num18 = 0;
					int num19 = DataGridView2.RowCount - 1;
					num = 0;
					while (true)
					{
						int num20 = num;
						num3 = num19;
						if (num20 > num3)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num].Cells[3].Value, (object)cmbCashbank.Text, false))
						{
							num17 = Conversions.ToInteger(DataGridView2.Rows[num].Cells[2].Value);
							int num21 = DataGridView2.RowCount - 1;
							int num22 = 0;
							while (true)
							{
								int num23 = num22;
								num3 = num21;
								if (num23 > num3)
								{
									break;
								}
								if (Operators.ConditionalCompareObjectEqual((object)num17, DataGridView2.Rows[num22].Cells[2].Value, false))
								{
									int num24 = 0;
									int num25 = DataGridView6.RowCount - 1;
									int num26 = 0;
									while (true)
									{
										int num27 = num26;
										num3 = num25;
										if (num27 > num3)
										{
											break;
										}
										if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView2.Rows[num].Cells[0].Value, DataGridView6.Rows[num26].Cells[0].Value, false), Operators.CompareObjectEqual(DataGridView2.Rows[num].Cells[2].Value, DataGridView6.Rows[num26].Cells[2].Value, false))))
										{
											num24 = 1;
										}
										num26++;
									}
									if (num24 == 1)
									{
										DataGridView1.Rows.Add();
										DataGridView1.Rows[num18].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[1].Value);
										DataGridView1.Rows[num18].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[2].Value);
										DataGridView1.Rows[num18].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[0].Value);
										DataGridView1.Rows[num18].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[3].Value);
										DataGridView1.Rows[num18].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[12].Value);
										if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num22].Cells[4].Value, (object)0, false))
										{
											DataGridView1.Rows[num18].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[4].Value);
										}
										else
										{
											DataGridView1.Rows[num18].Cells[4].Value = Operators.NegateObject(DataGridView2.Rows[num22].Cells[4].Value);
										}
										DataGridView1.Rows[num18].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[5].Value);
										if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[6].Value)))
										{
											DataGridView2.Rows[num22].Cells[6].Value = "Chq. Dt. " + DataGridView2.Rows[num22].Cells[6].Value.ToString().Trim();
										}
										if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[7].Value)))
										{
											DataGridView2.Rows[num22].Cells[7].Value = "Bill No. " + DataGridView2.Rows[num22].Cells[7].Value.ToString().Trim();
										}
										DataGridView1.Rows[num18].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[6].Value);
										DataGridView1.Rows[num18].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[7].Value);
										DataGridView1.Rows[num18].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num22].Cells[8].Value);
										if (Operators.CompareString(DataGridView2.Rows[num22].Cells[6].Value.ToString(), "Chq. Dt. ", false) == 0)
										{
											DataGridView2.Rows[num22].Cells[6].Value = "";
										}
										if (Operators.CompareString(DataGridView2.Rows[num22].Cells[7].Value.ToString(), "Bill No. ", false) == 0)
										{
											DataGridView2.Rows[num22].Cells[7].Value = "";
										}
										DataGridView1.Rows[num18].Cells[9].Value = Strings.Trim(DataGridView2.Rows[num22].Cells[5].Value.ToString().Trim() + " " + DataGridView2.Rows[num22].Cells[6].Value.ToString().Trim() + " " + DataGridView2.Rows[num22].Cells[7].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[8].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[9].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[10].Value.ToString().Trim() + " " + DataGridView2.Rows[num22].Cells[11].Value.ToString().Trim());
										num18++;
									}
									num24 = 0;
								}
								num22++;
							}
							num17 = 0;
						}
						num++;
					}
				}
			}
			if ((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0))
			{
				if (rb3.Checked)
				{
					int num28 = DataGridView2.RowCount - 1;
					num = 0;
					while (true)
					{
						int num29 = num;
						num3 = num28;
						if (num29 > num3)
						{
							break;
						}
						DataGridView1.Rows.Add();
						DataGridView1.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[1].Value);
						DataGridView1.Rows[num].Cells[1].Value = DataGridView2.Rows[num].Cells[2].Value.ToString().Substring(0, 10);
						DataGridView1.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[3].Value);
						DataGridView1.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[4].Value);
						DataGridView1.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[5].Value);
						DataGridView1.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[6].Value);
						DataGridView1.Rows[num].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[7].Value);
						if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
						{
							DataGridView1.Rows[num].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[8].Value);
						}
						if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
						{
							DataGridView1.Rows[num].Cells[7].Value = Operators.NegateObject(DataGridView2.Rows[num].Cells[8].Value);
						}
						DataGridView1.Rows[num].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[9].Value);
						DataGridView1.Rows[num].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[10].Value);
						DataGridView1.Rows[num].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[11].Value);
						DataGridView1.Rows[num].Cells[11].Value = DataGridView2.Rows[num].Cells[12].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[13].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[14].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[15].Value.ToString().Trim();
						DataGridView1.Rows[num].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[17].Value);
						if (chkShowBifurcation.Checked)
						{
							int num30 = 15;
							int num31;
							do
							{
								DataGridView1.Rows[num].Cells[num30].Value = Operators.NegateObject(DataGridView2.Rows[num].Cells[num30 + 3].Value);
								num30++;
								num31 = num30;
								num3 = 37;
							}
							while (num31 <= num3);
						}
						num++;
					}
				}
				if (rb4.Checked)
				{
					int num32 = 0;
					int num33 = 0;
					int num34 = DataGridView2.RowCount - 1;
					num = 0;
					while (true)
					{
						int num35 = num;
						num3 = num34;
						if (num35 > num3)
						{
							break;
						}
						if (Operators.CompareString(DataGridView2.Rows[num].Cells[3].Value.ToString().Trim(), cmbCashbank.Text.Trim(), false) == 0)
						{
							DataGridView1.Rows.Add();
							DataGridView1.Rows[num33].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[1].Value);
							DataGridView1.Rows[num33].Cells[1].Value = DataGridView2.Rows[num].Cells[2].Value.ToString().Substring(0, 10);
							DataGridView1.Rows[num33].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[3].Value);
							DataGridView1.Rows[num33].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[4].Value);
							DataGridView1.Rows[num33].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[5].Value);
							DataGridView1.Rows[num33].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[6].Value);
							DataGridView1.Rows[num33].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[7].Value);
							if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
							{
								DataGridView1.Rows[num33].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[8].Value);
							}
							if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
							{
								DataGridView1.Rows[num33].Cells[7].Value = Operators.NegateObject(DataGridView2.Rows[num].Cells[8].Value);
							}
							DataGridView1.Rows[num33].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[9].Value);
							DataGridView1.Rows[num33].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[10].Value);
							DataGridView1.Rows[num33].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[11].Value);
							DataGridView1.Rows[num33].Cells[11].Value = DataGridView2.Rows[num].Cells[12].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[13].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[14].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[15].Value.ToString().Trim();
							DataGridView1.Rows[num33].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[17].Value);
							if (chkShowBifurcation.Checked)
							{
								int num36 = 15;
								int num37;
								do
								{
									DataGridView1.Rows[num33].Cells[num36].Value = Operators.NegateObject(DataGridView2.Rows[num].Cells[num36 + 3].Value);
									num36++;
									num37 = num36;
									num3 = 37;
								}
								while (num37 <= num3);
							}
							num33++;
						}
						num++;
					}
				}
			}
			if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
			{
				int num38 = DataGridView2.RowCount - 1;
				num = 0;
				while (true)
				{
					int num39 = num;
					num3 = num38;
					if (num39 > num3)
					{
						break;
					}
					DataGridView1.Rows.Add();
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[1].Value);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[0].Value);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[2].Value);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[3].Value);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[12].Value);
					if (Operators.ConditionalCompareObjectGreaterEqual(DataGridView2.Rows[num].Cells[4].Value, (object)0, false))
					{
						DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[4].Value);
					}
					else
					{
						DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].Value = Operators.NegateObject(DataGridView2.Rows[num].Cells[4].Value);
					}
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[13].Value);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[14].Value);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[6].Value)))
					{
						DataGridView2.Rows[num].Cells[6].Value = "Chq. Dt. " + DataGridView2.Rows[num].Cells[6].Value.ToString().Trim();
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[7].Value)))
					{
						DataGridView2.Rows[num].Cells[7].Value = "Bill No. " + DataGridView2.Rows[num].Cells[7].Value.ToString().Trim();
					}
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[6].Value);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[7].Value);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num].Cells[8].Value);
					if (Operators.CompareString(DataGridView2.Rows[num].Cells[6].Value.ToString(), "Chq. Dt. ", false) == 0)
					{
						DataGridView2.Rows[num].Cells[6].Value = "";
					}
					if (Operators.CompareString(DataGridView2.Rows[num].Cells[7].Value.ToString(), "Bill No. ", false) == 0)
					{
						DataGridView2.Rows[num].Cells[7].Value = "";
					}
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[9].Value = Strings.Trim(DataGridView2.Rows[num].Cells[5].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[6].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[7].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[9].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[10].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[11].Value.ToString().Trim() + " " + DataGridView2.Rows[num].Cells[8].Value.ToString().Trim());
					num++;
				}
			}
			int num40 = 0;
			int num41 = 0;
			double num42 = 0.0;
			double num43 = 0.0;
			double num44 = 0.0;
			double num45 = 0.0;
			double num46 = 0.0;
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0) | (Operators.CompareString(lblType.Text, "MJnl", false) == 0))
			{
				int num47 = DataGridView1.RowCount - 1;
				num = 0;
				while (true)
				{
					int num48 = num;
					num3 = num47;
					if (num48 > num3)
					{
						break;
					}
					num40 = Conversions.ToInteger(DataGridView1.Rows[num].Cells[1].Value);
					if (num != 0)
					{
						num41 = Conversions.ToInteger(DataGridView1.Rows[num - 1].Cells[1].Value);
					}
					DataGridView5.Rows.Add();
					if (num40 == num41)
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
					}
					else
					{
						if (num != 0)
						{
							DataGridView5.Rows.Add();
							DataGridView5.Rows[DataGridView5.RowCount - 2].DefaultCellStyle.BackColor = Color.LightGray;
						}
						if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = DataGridView1.Rows[num].Cells[14].Value.ToString().Trim() + "-" + DataGridView1.Rows[num].Cells[1].Value.ToString().Trim();
						}
						else
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[1].Value);
						}
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView1.Rows[num].Cells[0].Value.ToString().Substring(0, 10);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[5].Value);
					}
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[2].Value);
					if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[12].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[13].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[4].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[5].Value);
						num45 = Conversions.ToDouble(Operators.AddObject((object)num45, DataGridView1.Rows[num].Cells[12].Value));
						num46 = Conversions.ToDouble(Operators.AddObject((object)num46, DataGridView1.Rows[num].Cells[13].Value));
						num42 = Conversions.ToDouble(Operators.AddObject((object)num42, DataGridView1.Rows[num].Cells[4].Value));
						num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView1.Rows[num].Cells[5].Value));
					}
					else
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[3].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[4].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[6].Value);
						num42 = Conversions.ToDouble(Operators.AddObject((object)num42, DataGridView1.Rows[num].Cells[3].Value));
						num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView1.Rows[num].Cells[4].Value));
					}
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[9].Value);
					num++;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "Total";
				if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = num45;
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = num46;
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = num42;
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = num43;
				}
				else
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = num42;
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = num43;
				}
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
			}
			if ((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0))
			{
				int num49 = DataGridView1.RowCount - 1;
				num = 0;
				while (true)
				{
					int num50 = num;
					num3 = num49;
					if (num50 > num3)
					{
						break;
					}
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView1.Rows[num].Cells[1].Value.ToString().Substring(0, 10);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[2].Value);
					if (chkShowBifurcation.Checked)
					{
						int num51 = 13;
						int num52;
						do
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num51].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num].Cells[num51 + 2].Value);
							array[num51 - 13] = Conversions.ToDouble(Operators.AddObject((object)array[num51 - 13], DataGridView1.Rows[num].Cells[num51 + 2].Value));
							num51++;
							num52 = num51;
							num3 = 35;
						}
						while (num52 <= num3);
					}
					num42 = Conversions.ToDouble(Operators.AddObject((object)num42, DataGridView1.Rows[num].Cells[5].Value));
					num43 = Conversions.ToDouble(Operators.AddObject((object)num43, DataGridView1.Rows[num].Cells[6].Value));
					num44 = Conversions.ToDouble(Operators.AddObject((object)num44, DataGridView1.Rows[num].Cells[7].Value));
					num++;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "Total";
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = num42;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = num43;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = num44;
				if (chkShowBifurcation.Checked)
				{
					num = 0;
					int num53;
					do
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num + 13].Value = array[num];
						num++;
						num53 = num;
						num3 = 22;
					}
					while (num53 <= num3);
				}
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void rb3_CheckedChanged(object sender, EventArgs e)
	{
		cmbCashbank.Enabled = false;
		txtAccountNo.Enabled = false;
		txtBranch.Enabled = false;
		txtDepositDate.Enabled = false;
	}

	private void rb4_CheckedChanged(object sender, EventArgs e)
	{
		cmbCashbank.Enabled = true;
		txtAccountNo.Enabled = true;
		txtBranch.Enabled = true;
		txtDepositDate.Enabled = true;
	}

	private void cmbReportType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbNarration.Focus();
		}
	}

	private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbReportType.Text, "Cheque Deposit List", false) == 0)
		{
			lblRctNoYesNo.Visible = true;
			cmbRctNoYesNo.Visible = true;
			grpDList.Visible = true;
		}
		else
		{
			lblRctNoYesNo.Visible = false;
			cmbRctNoYesNo.Visible = false;
			grpDList.Visible = false;
		}
	}

	private void btnShowReport_Click(object sender, EventArgs e)
	{
		txtSearch.Text = "";
		GetFillGrid();
		grpPrint.Visible = true;
		if ((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0))
		{
			grpSearch.Visible = true;
		}
		else
		{
			grpSearch.Visible = false;
		}
		grpShowReport.Enabled = false;
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbReportType.Text, "Excel Export", false) == 0)
		{
			GetExport();
		}
		else
		{
			PrintBOAjvr();
		}
	}

	public DataSet GetExport()
	{
		//IL_0cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfa: Unknown result type (might be due to invalid IL or missing references)
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 50;
		DataGridView7.Rows.Add();
		DataGridView7.Rows[0].Cells[0].Value = Constant.societyname;
		DataGridView7.Rows.Add();
		DataGridView7.Rows[1].Cells[0].Value = "Receipt Register for period : " + mtxtDateFrom.Text + " - " + mtxtDateTo.Text;
		DataGridView7.Rows.Add();
		checked
		{
			int num = DataGridView5.ColumnCount - 1;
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
			int num5 = DataGridView5.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView7.Rows.Add();
				int num8 = DataGridView5.ColumnCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[num9].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[num9].Value);
					num9++;
				}
				num6++;
			}
			short num11 = 0;
			int num12 = DataGridView7.RowCount - 1;
			int num13 = 0;
			while (true)
			{
				int num14 = num13;
				int num4 = num12;
				if (num14 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[num13].Cells[19 + DataGridView6.RowCount].Value, (object)"C", false))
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
				short num15 = (short)(DataGridView7.RowCount - 1);
				short num16 = (short)(DataGridView7.Columns.Count - 1);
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
						NewLateBinding.LateSetComplex(worksheet2.Cells[num18 + 1, num22 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num18].Cells[num22].Value) }, (string[])null, (Type[])null, false, true);
						num22 = (short)unchecked(num22 + 1);
					}
					num18 = (short)unchecked(num18 + 1);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num11 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num15 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num15 + 2, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				worksheet2.Cells.Select();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 13])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 13])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 13])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 13])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 13])).Font.Size = 10;
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 20 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 13])).ColumnWidth = 10;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 11]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 13])).ColumnWidth = 25;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 13])).WrapText = true;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, DataGridView6.RowCount + 10]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, 13])).WrapText = true;
				worksheet2 = null;
				Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border.LineStyle = XlLineStyle.xlContinuous;
				border.Weight = XlBorderWeight.xlThin;
				border = null;
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, 13])).Borders[XlBordersIndex.xlEdgeTop];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 1, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				Border border5 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, 13])).Borders[XlBordersIndex.xlEdgeTop];
				border5.LineStyle = XlLineStyle.xlContinuous;
				border5.Weight = XlBorderWeight.xlThin;
				border5 = null;
				Border border6 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border6.LineStyle = XlLineStyle.xlContinuous;
				border6.Weight = XlBorderWeight.xlThin;
				border6 = null;
				Border border7 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, 13])).Borders[XlBordersIndex.xlEdgeLeft];
				border7.LineStyle = XlLineStyle.xlContinuous;
				border7.Weight = XlBorderWeight.xlThin;
				border7 = null;
				Border border8 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num15 + 2, 13])).Borders[XlBordersIndex.xlEdgeRight];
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
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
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
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
			Constant.SearchStr = txtMemCodeFrom.Text;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				MyProject.Forms.frmMember.Visible = false;
				MyProject.Forms.frmMember.Close();
			}
			else
			{
				MyProject.Forms.frmMember.Visible = false;
				MyProject.Forms.frmMember.Close();
				txtMemCodeFrom.Focus();
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (chkShowBifurcation.Visible)
			{
				chkShowBifurcation.Focus();
			}
			else
			{
				btnShowReport.Focus();
			}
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
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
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
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
			Constant.SearchStr = txtMemCodeTo.Text;
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				MyProject.Forms.frmMember.Visible = false;
				MyProject.Forms.frmMember.Close();
			}
			else
			{
				MyProject.Forms.frmMember.Visible = false;
				MyProject.Forms.frmMember.Close();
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
		Constant.SearchStr = txtMemCodeFrom.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnListTo_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
		Constant.SearchStr = txtMemCodeTo.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grpPrint.Visible = false;
		grpSearch.Visible = false;
		grpShowReport.Enabled = true;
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
			cmpColumnNo = 3;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 4;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 5;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 6;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 7;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 8;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 9;
		}
		if (cmbSearch.SelectedIndex == 7)
		{
			cmpColumnNo = 10;
		}
		if (cmbSearch.SelectedIndex == 8)
		{
			cmpColumnNo = 11;
		}
		if (cmbSearch.SelectedIndex == 9)
		{
			cmpColumnNo = 13;
		}
		if (cmbSearch.SelectedIndex == 10)
		{
			cmpColumnNo = 2;
		}
	}

	private void txtSearch_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
			{
				cmbNarration.Focus();
			}
			else
			{
				cmbReportType.Focus();
			}
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		double[] array = new double[23];
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 37;
		checked
		{
			if (Operators.CompareString(txtSearch.Text, "", false) == 0)
			{
				int num = 0;
				int num2 = 0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				int num9;
				if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
				{
					int num6 = DataGridView1.RowCount - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						num9 = num6;
						if (num8 > num9)
						{
							break;
						}
						num = Conversions.ToInteger(DataGridView1.Rows[num7].Cells[1].Value);
						if (num7 != 0)
						{
							num2 = Conversions.ToInteger(DataGridView1.Rows[num7 - 1].Cells[1].Value);
						}
						DataGridView5.Rows.Add();
						if (num == num2)
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
						}
						else
						{
							if (num7 != 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 2].DefaultCellStyle.BackColor = Color.LightGray;
							}
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[1].Value);
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView1.Rows[num7].Cells[0].Value.ToString().Substring(0, 10);
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[5].Value);
						}
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[11].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[2].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[3].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[4].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[6].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[7].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[8].Value);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[9].Value);
						num3 = Conversions.ToDouble(Operators.AddObject((object)num3, DataGridView1.Rows[num7].Cells[3].Value));
						num4 = Conversions.ToDouble(Operators.AddObject((object)num4, DataGridView1.Rows[num7].Cells[4].Value));
						num7++;
					}
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "Total";
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = num3;
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = num4;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
				}
				if (!((Operators.CompareString(lblType.Text, "MRct", false) == 0) | (Operators.CompareString(lblType.Text, "MAdj", false) == 0)))
				{
					return;
				}
				int num10 = 0;
				int num11;
				do
				{
					array[num10] = Conversions.ToDouble("0");
					num10++;
					num11 = num10;
					num9 = 22;
				}
				while (num11 <= num9);
				int num12 = DataGridView1.RowCount - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num9 = num12;
					if (num14 > num9)
					{
						break;
					}
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView1.Rows[num13].Cells[1].Value.ToString().Substring(0, 10);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[2].Value);
					if (chkShowBifurcation.Checked)
					{
						int num15 = 13;
						int num16;
						do
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num15].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[num15 + 2].Value);
							array[num15 - 13] = Conversions.ToDouble(Operators.AddObject((object)array[num15 - 13], DataGridView1.Rows[num13].Cells[num15 + 2].Value));
							num15++;
							num16 = num15;
							num9 = 35;
						}
						while (num16 <= num9);
					}
					num3 = Conversions.ToDouble(Operators.AddObject((object)num3, DataGridView1.Rows[num13].Cells[5].Value));
					num4 = Conversions.ToDouble(Operators.AddObject((object)num4, DataGridView1.Rows[num13].Cells[6].Value));
					num5 = Conversions.ToDouble(Operators.AddObject((object)num5, DataGridView1.Rows[num13].Cells[7].Value));
					num13++;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "Total";
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = num3;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = num4;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = num5;
				if (chkShowBifurcation.Checked)
				{
					int num17 = 0;
					int num18;
					do
					{
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num17 + 13].Value = array[num17];
						num17++;
						num18 = num17;
						num9 = 22;
					}
					while (num18 <= num9);
				}
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
				DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10f, FontStyle.Bold);
				return;
			}
			int num19 = 0;
			int num20 = DataGridView1.RowCount - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				int num9 = num20;
				if (num22 > num9)
				{
					break;
				}
				if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView1.Rows[num21].Cells[cmpColumnNo].Value.ToString().Trim(), 1, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[0].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView1.Rows[num21].Cells[1].Value.ToString().Substring(0, 10);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[2].Value);
					if (chkShowBifurcation.Checked)
					{
						int num23 = 13;
						int num24;
						do
						{
							DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[num23].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num21].Cells[num23 + 2].Value);
							num23++;
							num24 = num23;
							num9 = 35;
						}
						while (num24 <= num9);
					}
					num19++;
				}
				num21++;
			}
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
			cmbIndex.Focus();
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
		if (Operators.CompareString(lblType.Text, "OpBR", false) == 0)
		{
			if (e.KeyCode == Keys.Return)
			{
				cmbIndex.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
	}

	private void cmbIndex_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(lblType.Text, "Jrnl", false) == 0)
		{
			if (e.KeyCode == Keys.Return)
			{
				btnShowReport.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			rb3.Focus();
		}
	}

	private void rb3_KeyDown(object sender, KeyEventArgs e)
	{
		if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
		{
			if (e.KeyCode == Keys.Return)
			{
				btnShowReport.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			txtMemCodeFrom.Focus();
		}
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
		{
			if (e.KeyCode == Keys.Return)
			{
				btnShowReport.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			txtMemCodeFrom.Focus();
		}
	}

	private void rb4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbCashbank.Focus();
		}
	}

	private void cmbNarration_KeyDown(object sender, KeyEventArgs e)
	{
		if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
		{
			if (e.KeyCode == Keys.Return)
			{
				btnPrintRegister.Focus();
			}
		}
		else if (Operators.CompareString(cmbReportType.Text, "Cheque Deposit List", false) == 0)
		{
			if (e.KeyCode == Keys.Return)
			{
				cmbRctNoYesNo.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			btnPrintRegister.Focus();
		}
	}

	private void cmbRctNoYesNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (rb4.Checked)
			{
				txtAccountNo.Focus();
			}
			else
			{
				btnPrintRegister.Focus();
			}
		}
	}

	private void txtAccountNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtBranch.Focus();
		}
	}

	private void txtBranch_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDepositDate.Focus();
		}
	}

	private void txtDepositDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrintRegister.Focus();
		}
	}

	private void chkShowBifurcation_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnShowReport.Focus();
		}
	}

	public DataSet PrintBOAjvr()
	{
		//IL_1111: Unknown result type (might be due to invalid IL or missing references)
		//IL_1080: Unknown result type (might be due to invalid IL or missing references)
		//IL_1087: Expected O, but got Unknown
		//IL_1087: Unknown result type (might be due to invalid IL or missing references)
		//IL_108e: Expected O, but got Unknown
		checked
		{
			if (Operators.CompareString(lblBOA.Text, "BOA", false) == 0)
			{
				mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
				mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
				Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
				Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
				GetFillCashCmb();
				rb3.Checked = true;
				GetFillGrid();
			}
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
			dataTable2 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value));
			}
			ReportDocument val = default(ReportDocument);
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0) | (Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0))
			{
				val = (ReportDocument)(object)new CReportPVReg();
			}
			else
			{
				if (Operators.CompareString(cmbReportType.Text, "Register", false) == 0)
				{
					if (chkShowBifurcation.Checked)
					{
						if (DataGridView4.RowCount <= 14)
						{
							val = (ReportDocument)(object)new CReportReceiptRegister14head();
						}
						if (DataGridView4.RowCount > 14)
						{
							val = (ReportDocument)(object)new CReportReceiptRegister21head();
						}
					}
					else
					{
						val = (ReportDocument)(object)new CReportMRecRegister();
					}
				}
				if (Operators.CompareString(cmbReportType.Text, "Register with Name", false) == 0)
				{
					val = (ReportDocument)(object)new CReportMRecRegisterName();
				}
				if (Operators.CompareString(cmbReportType.Text, "Cheque Deposit List", false) == 0)
				{
					if (Operators.CompareString(cmbRctNoYesNo.Text, "No", false) == 0)
					{
						val = (ReportDocument)(object)new CReportBankDepositList();
					}
					if (Operators.CompareString(cmbRctNoYesNo.Text, "Yes", false) == 0)
					{
						val = (ReportDocument)(object)new CReportBankDepositList1();
					}
					rectotal = 0.0;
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
						rectotal += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value));
						num2++;
					}
				}
				if (Operators.CompareString(cmbReportType.Text, "Register with Interest Bifurcation", false) == 0)
				{
					val = (ReportDocument)(object)new CReportMRecRegisterBifurcation();
				}
				if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
				{
					val = (ReportDocument)(object)new CReportMJVReg();
				}
			}
			string text = default(string);
			if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
			{
				text = "Receipt Voucher Register from ";
			}
			if (Operators.CompareString(lblType.Text, "Pymt", false) == 0)
			{
				text = "Payment Voucher Register from ";
			}
			if (Operators.CompareString(lblType.Text, "Ctra", false) == 0)
			{
				text = "Contra Voucher Register from ";
			}
			if (Operators.CompareString(lblType.Text, "Jrnl", false) == 0)
			{
				text = "Journal Voucher Register from ";
			}
			if (Operators.CompareString(lblType.Text, "OpBR", false) == 0)
			{
				text = "Bank Opening Reco Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
			{
				text = "Member's Receipt Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
			{
				text = "Member's Adjustment Register from ";
			}
			if (Operators.CompareString(lblType.Text, "MJnl", false) == 0)
			{
				text = "Member's JV Register from ";
			}
			lblDateFrom.Text = mtxtDateFrom.Text;
			lblDateTo.Text = mtxtDateTo.Text;
			val.SetDataSource(dataTable);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)lblDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)lblDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				val.SetParameterValue("PTranType", (object)cmbSubTranType.Text.Trim());
			}
			if ((Operators.CompareString(lblType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblType.Text, "OpBR", false) == 0) | (Operators.CompareString(lblType.Text, "MJnl", false) == 0))
			{
				val.SetParameterValue("PTranType", (object)"");
			}
			if (chkShowBifurcation.Checked)
			{
				int num5 = 1;
				int num6;
				int num4;
				do
				{
					val.SetParameterValue("H" + num5.ToString().Trim() + "", (object)"");
					val.SetParameterValue("H" + Conversion.Val((object)num5).ToString().Trim() + "", (object)DataGridView5.Columns[num5 + 12].HeaderText);
					num5++;
					num6 = num5;
					num4 = 23;
				}
				while (num6 <= num4);
			}
			if (Operators.CompareString(cmbReportType.Text, "Cheque Deposit List", false) == 0)
			{
				if (rb4.Checked)
				{
					val.SetParameterValue("PBankName", (object)cmbCashbank.Text.Trim());
					val.SetParameterValue("PBankBranch", (object)txtBranch.Text.Trim());
					val.SetParameterValue("PDepositDate", (object)txtDepositDate.Text.Trim());
					val.SetParameterValue("PAccountNo", (object)txtAccountNo.Text.Trim());
				}
				else
				{
					val.SetParameterValue("PBankName", (object)"");
					val.SetParameterValue("PBankBranch", (object)"");
					val.SetParameterValue("PDepositDate", (object)"");
					val.SetParameterValue("PAccountNo", (object)"");
				}
				val.SetParameterValue("Ptotal", (object)GeneralValidation.CRupees(Conversions.ToString(Conversion.Val((object)rectotal))));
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
