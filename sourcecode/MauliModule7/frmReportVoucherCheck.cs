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
public class frmReportVoucherCheck : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblType")]
	private System.Windows.Forms.Label _lblType;

	[AccessedThroughProperty("cmbIndex")]
	private ComboBox _cmbIndex;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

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

	[AccessedThroughProperty("grpPrint")]
	private System.Windows.Forms.GroupBox _grpPrint;

	[AccessedThroughProperty("btnCancel")]
	private System.Windows.Forms.Button _btnCancel;

	[AccessedThroughProperty("btnPrintRegister")]
	private System.Windows.Forms.Button _btnPrintRegister;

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

	[AccessedThroughProperty("rbSelect")]
	private RadioButton _rbSelect;

	[AccessedThroughProperty("rbAll")]
	private RadioButton _rbAll;

	[AccessedThroughProperty("grpVouCheck")]
	private System.Windows.Forms.GroupBox _grpVouCheck;

	[AccessedThroughProperty("rbUncheck")]
	private RadioButton _rbUncheck;

	[AccessedThroughProperty("rbCheck")]
	private RadioButton _rbCheck;

	[AccessedThroughProperty("rbAllCheck")]
	private RadioButton _rbAllCheck;

	[AccessedThroughProperty("grpChkType")]
	private System.Windows.Forms.GroupBox _grpChkType;

	[AccessedThroughProperty("chkExcessCash")]
	private System.Windows.Forms.CheckBox _chkExcessCash;

	[AccessedThroughProperty("chkNoVoucher")]
	private System.Windows.Forms.CheckBox _chkNoVoucher;

	[AccessedThroughProperty("chkNoTDS")]
	private System.Windows.Forms.CheckBox _chkNoTDS;

	[AccessedThroughProperty("chkNoMeetingapprove")]
	private System.Windows.Forms.CheckBox _chkNoMeetingapprove;

	[AccessedThroughProperty("chkNoSupporting")]
	private System.Windows.Forms.CheckBox _chkNoSupporting;

	[AccessedThroughProperty("chkNoReceiverSign")]
	private System.Windows.Forms.CheckBox _chkNoReceiverSign;

	[AccessedThroughProperty("chkNoCommitteesign")]
	private System.Windows.Forms.CheckBox _chkNoCommitteesign;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("C1")]
	private DataGridViewTextBoxColumn _C1;

	[AccessedThroughProperty("C2")]
	private DataGridViewTextBoxColumn _C2;

	[AccessedThroughProperty("C3")]
	private DataGridViewTextBoxColumn _C3;

	[AccessedThroughProperty("C4")]
	private DataGridViewTextBoxColumn _C4;

	[AccessedThroughProperty("C5")]
	private DataGridViewCheckBoxColumn _C5;

	[AccessedThroughProperty("C6")]
	private DataGridViewCheckBoxColumn _C6;

	[AccessedThroughProperty("C7")]
	private DataGridViewCheckBoxColumn _C7;

	[AccessedThroughProperty("C8")]
	private DataGridViewCheckBoxColumn _C8;

	[AccessedThroughProperty("C9")]
	private DataGridViewCheckBoxColumn _C9;

	[AccessedThroughProperty("C10")]
	private DataGridViewCheckBoxColumn _C10;

	[AccessedThroughProperty("C11")]
	private DataGridViewCheckBoxColumn _C11;

	[AccessedThroughProperty("C12")]
	private DataGridViewCheckBoxColumn _C12;

	[AccessedThroughProperty("C13")]
	private DataGridViewTextBoxColumn _C13;

	[AccessedThroughProperty("C14")]
	private DataGridViewTextBoxColumn _C14;

	[AccessedThroughProperty("C15")]
	private DataGridViewTextBoxColumn _C15;

	[AccessedThroughProperty("C16")]
	private DataGridViewTextBoxColumn _C16;

	[AccessedThroughProperty("C17")]
	private DataGridViewTextBoxColumn _C17;

	[AccessedThroughProperty("C18")]
	private DataGridViewTextBoxColumn _C18;

	[AccessedThroughProperty("C19")]
	private DataGridViewTextBoxColumn _C19;

	[AccessedThroughProperty("C20")]
	private DataGridViewTextBoxColumn _C20;

	[AccessedThroughProperty("C21")]
	private DataGridViewTextBoxColumn _C21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

	[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("cmbCashBank")]
	private ComboBox _cmbCashBank;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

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
			_txtNoTo = value;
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
			_txtNoFrom = value;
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
			_mtxtDateFrom = value;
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
			_mtxtDateTo = value;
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
			_Button2 = value;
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

	internal virtual RadioButton rbSelect
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rbSelect_CheckedChanged;
			if (_rbSelect != null)
			{
				_rbSelect.CheckedChanged -= value2;
			}
			_rbSelect = value;
			if (_rbSelect != null)
			{
				_rbSelect.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rbAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rbAll_CheckedChanged;
			if (_rbAll != null)
			{
				_rbAll.CheckedChanged -= value2;
			}
			_rbAll = value;
			if (_rbAll != null)
			{
				_rbAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox grpVouCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpVouCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpVouCheck = value;
		}
	}

	internal virtual RadioButton rbUncheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbUncheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rbUncheck_CheckedChanged;
			if (_rbUncheck != null)
			{
				_rbUncheck.CheckedChanged -= value2;
			}
			_rbUncheck = value;
			if (_rbUncheck != null)
			{
				_rbUncheck.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rbCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rbCheck_CheckedChanged;
			if (_rbCheck != null)
			{
				_rbCheck.CheckedChanged -= value2;
			}
			_rbCheck = value;
			if (_rbCheck != null)
			{
				_rbCheck.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rbAllCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbAllCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rbAllCheck_CheckedChanged;
			if (_rbAllCheck != null)
			{
				_rbAllCheck.CheckedChanged -= value2;
			}
			_rbAllCheck = value;
			if (_rbAllCheck != null)
			{
				_rbAllCheck.CheckedChanged += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox grpChkType
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpChkType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpChkType = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkExcessCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkExcessCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkExcessCash = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkNoVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoVoucher = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkNoTDS
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoTDS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoTDS = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkNoMeetingapprove
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoMeetingapprove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoMeetingapprove = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkNoSupporting
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoSupporting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoSupporting = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkNoReceiverSign
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoReceiverSign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoReceiverSign = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkNoCommitteesign
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoCommitteesign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoCommitteesign = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C1
	{
		[DebuggerNonUserCode]
		get
		{
			return _C1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C2
	{
		[DebuggerNonUserCode]
		get
		{
			return _C2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C3
	{
		[DebuggerNonUserCode]
		get
		{
			return _C3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C4
	{
		[DebuggerNonUserCode]
		get
		{
			return _C4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C4 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C5
	{
		[DebuggerNonUserCode]
		get
		{
			return _C5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C5 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C6
	{
		[DebuggerNonUserCode]
		get
		{
			return _C6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C6 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C7
	{
		[DebuggerNonUserCode]
		get
		{
			return _C7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C7 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C8
	{
		[DebuggerNonUserCode]
		get
		{
			return _C8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C8 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C9
	{
		[DebuggerNonUserCode]
		get
		{
			return _C9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C9 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C10
	{
		[DebuggerNonUserCode]
		get
		{
			return _C10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C10 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C11
	{
		[DebuggerNonUserCode]
		get
		{
			return _C11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C11 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn C12
	{
		[DebuggerNonUserCode]
		get
		{
			return _C12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C13
	{
		[DebuggerNonUserCode]
		get
		{
			return _C13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C14
	{
		[DebuggerNonUserCode]
		get
		{
			return _C14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C15
	{
		[DebuggerNonUserCode]
		get
		{
			return _C15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C15 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C16
	{
		[DebuggerNonUserCode]
		get
		{
			return _C16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C16 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C17
	{
		[DebuggerNonUserCode]
		get
		{
			return _C17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C17 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C18
	{
		[DebuggerNonUserCode]
		get
		{
			return _C18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C18 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C19
	{
		[DebuggerNonUserCode]
		get
		{
			return _C19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C19 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C20
	{
		[DebuggerNonUserCode]
		get
		{
			return _C20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C20 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn C21
	{
		[DebuggerNonUserCode]
		get
		{
			return _C21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C21 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn8 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn9 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn10 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn13 = value;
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

	internal virtual ComboBox cmbCashBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCashBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCashBank = value;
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

	[DebuggerNonUserCode]
	public frmReportVoucherCheck()
	{
		base.KeyDown += frmReportVoucherCheck_KeyDown;
		base.Load += frmReportVoucherCheck_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportVoucherCheck));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.cmbIndex = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.lblReprotType = new System.Windows.Forms.Label();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.grpChkType = new System.Windows.Forms.GroupBox();
		this.chkExcessCash = new System.Windows.Forms.CheckBox();
		this.chkNoVoucher = new System.Windows.Forms.CheckBox();
		this.chkNoTDS = new System.Windows.Forms.CheckBox();
		this.chkNoMeetingapprove = new System.Windows.Forms.CheckBox();
		this.chkNoSupporting = new System.Windows.Forms.CheckBox();
		this.chkNoReceiverSign = new System.Windows.Forms.CheckBox();
		this.chkNoCommitteesign = new System.Windows.Forms.CheckBox();
		this.grpVouCheck = new System.Windows.Forms.GroupBox();
		this.rbUncheck = new System.Windows.Forms.RadioButton();
		this.rbCheck = new System.Windows.Forms.RadioButton();
		this.rbAllCheck = new System.Windows.Forms.RadioButton();
		this.grpAmountRange = new System.Windows.Forms.GroupBox();
		this.txtAmountTo = new System.Windows.Forms.TextBox();
		this.txtAmountFrom = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnShowReport = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.rbSelect = new System.Windows.Forms.RadioButton();
		this.rbAll = new System.Windows.Forms.RadioButton();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.C1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C5 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C6 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C7 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C8 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C9 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C10 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C11 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C12 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.C13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.C21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Button2 = new System.Windows.Forms.Button();
		this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbCashBank = new System.Windows.Forms.ComboBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpPrint.SuspendLayout();
		this.grpShowReport.SuspendLayout();
		this.grpChkType.SuspendLayout();
		this.grpVouCheck.SuspendLayout();
		this.grpAmountRange.SuspendLayout();
		this.GroupBox5.SuspendLayout();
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
		this.cmbIndex.FormattingEnabled = true;
		this.cmbIndex.Items.AddRange(new object[2] { "No.", "Date" });
		System.Windows.Forms.ComboBox comboBox = this.cmbIndex;
		location = new System.Drawing.Point(96, 7);
		comboBox.Location = location;
		this.cmbIndex.Name = "cmbIndex";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbIndex;
		size = new System.Drawing.Size(51, 21);
		comboBox2.Size = size;
		this.cmbIndex.TabIndex = 7;
		this.cmbIndex.Text = "No.";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(25, 10);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(41, 13);
		label4.Size = size;
		this.Label2.TabIndex = 8;
		this.Label2.Text = "Sort By";
		this.cmbReportType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[2] { "Register", "Excel Export" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbReportType;
		location = new System.Drawing.Point(9, 28);
		comboBox3.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbReportType;
		size = new System.Drawing.Size(295, 24);
		comboBox4.Size = size;
		this.cmbReportType.TabIndex = 22;
		this.cmbReportType.Text = "Register";
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.Label2);
		this.grpVisible.Controls.Add(this.cmbIndex);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(725, 555);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(162, 35);
		groupBox2.Size = size;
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
		System.Windows.Forms.Label label5 = this.lblDateTo;
		location = new System.Drawing.Point(6, 16);
		label5.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label6 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.lblDateTo.TabIndex = 5;
		this.lblDateTo.Text = "Label5";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDateFrom;
		location = new System.Drawing.Point(67, 16);
		label7.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label8 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.lblDateFrom.TabIndex = 4;
		this.lblDateFrom.Text = "Label4";
		this.lblReprotType.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblReprotType;
		location = new System.Drawing.Point(6, 12);
		label9.Location = location;
		this.lblReprotType.Name = "lblReprotType";
		System.Windows.Forms.Label label10 = this.lblReprotType;
		size = new System.Drawing.Size(66, 13);
		label10.Size = size;
		this.lblReprotType.TabIndex = 13;
		this.lblReprotType.Text = "Report Type";
		this.grpPrint.Controls.Add(this.cmbCashBank);
		this.grpPrint.Controls.Add(this.Label3);
		this.grpPrint.Controls.Add(this.cmbNarration);
		this.grpPrint.Controls.Add(this.Label1);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.lblReprotType);
		this.grpPrint.Controls.Add(this.cmbReportType);
		System.Windows.Forms.GroupBox groupBox3 = this.grpPrint;
		location = new System.Drawing.Point(670, 427);
		groupBox3.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox4 = this.grpPrint;
		size = new System.Drawing.Size(311, 125);
		groupBox4.Size = size;
		this.grpPrint.TabIndex = 21;
		this.grpPrint.TabStop = false;
		this.cmbNarration.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbNarration;
		location = new System.Drawing.Point(67, 54);
		comboBox5.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbNarration;
		size = new System.Drawing.Size(80, 24);
		comboBox6.Size = size;
		this.cmbNarration.TabIndex = 32;
		this.cmbNarration.Text = "No";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(11, 58);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label12.Size = size;
		this.Label1.TabIndex = 31;
		this.Label1.Text = "Narration";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(164, 81);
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
		location = new System.Drawing.Point(83, 81);
		button3.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button4 = this.btnPrintRegister;
		size = new System.Drawing.Size(64, 33);
		button4.Size = size;
		this.btnPrintRegister.TabIndex = 29;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.grpShowReport.Controls.Add(this.grpChkType);
		this.grpShowReport.Controls.Add(this.grpVouCheck);
		this.grpShowReport.Controls.Add(this.grpAmountRange);
		this.grpShowReport.Controls.Add(this.btnShowReport);
		this.grpShowReport.Controls.Add(this.GroupBox5);
		this.grpShowReport.Controls.Add(this.grpDateRange);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShowReport;
		location = new System.Drawing.Point(670, 12);
		groupBox5.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShowReport;
		size = new System.Drawing.Size(310, 409);
		groupBox6.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.grpChkType.Controls.Add(this.chkExcessCash);
		this.grpChkType.Controls.Add(this.chkNoVoucher);
		this.grpChkType.Controls.Add(this.chkNoTDS);
		this.grpChkType.Controls.Add(this.chkNoMeetingapprove);
		this.grpChkType.Controls.Add(this.chkNoSupporting);
		this.grpChkType.Controls.Add(this.chkNoReceiverSign);
		this.grpChkType.Controls.Add(this.chkNoCommitteesign);
		System.Windows.Forms.GroupBox groupBox7 = this.grpChkType;
		location = new System.Drawing.Point(4, 244);
		groupBox7.Location = location;
		this.grpChkType.Name = "grpChkType";
		System.Windows.Forms.GroupBox groupBox8 = this.grpChkType;
		size = new System.Drawing.Size(304, 110);
		groupBox8.Size = size;
		this.grpChkType.TabIndex = 45;
		this.grpChkType.TabStop = false;
		this.grpChkType.Text = "Check Type";
		this.chkExcessCash.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkExcessCash;
		location = new System.Drawing.Point(155, 64);
		checkBox.Location = location;
		this.chkExcessCash.Name = "chkExcessCash";
		System.Windows.Forms.CheckBox checkBox2 = this.chkExcessCash;
		size = new System.Drawing.Size(87, 17);
		checkBox2.Size = size;
		this.chkExcessCash.TabIndex = 7;
		this.chkExcessCash.Text = "Excess Cash";
		this.chkExcessCash.UseVisualStyleBackColor = true;
		this.chkNoVoucher.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkNoVoucher;
		location = new System.Drawing.Point(155, 42);
		checkBox3.Location = location;
		this.chkNoVoucher.Name = "chkNoVoucher";
		System.Windows.Forms.CheckBox checkBox4 = this.chkNoVoucher;
		size = new System.Drawing.Size(83, 17);
		checkBox4.Size = size;
		this.chkNoVoucher.TabIndex = 6;
		this.chkNoVoucher.Text = "No Voucher";
		this.chkNoVoucher.UseVisualStyleBackColor = true;
		this.chkNoTDS.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkNoTDS;
		location = new System.Drawing.Point(155, 19);
		checkBox5.Location = location;
		this.chkNoTDS.Name = "chkNoTDS";
		System.Windows.Forms.CheckBox checkBox6 = this.chkNoTDS;
		size = new System.Drawing.Size(113, 17);
		checkBox6.Size = size;
		this.chkNoTDS.TabIndex = 5;
		this.chkNoTDS.Text = "No TDS deducted";
		this.chkNoTDS.UseVisualStyleBackColor = true;
		this.chkNoMeetingapprove.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkNoMeetingapprove;
		location = new System.Drawing.Point(11, 88);
		checkBox7.Location = location;
		this.chkNoMeetingapprove.Name = "chkNoMeetingapprove";
		System.Windows.Forms.CheckBox checkBox8 = this.chkNoMeetingapprove;
		size = new System.Drawing.Size(118, 17);
		checkBox8.Size = size;
		this.chkNoMeetingapprove.TabIndex = 4;
		this.chkNoMeetingapprove.Text = "No Meeting Approv";
		this.chkNoMeetingapprove.UseVisualStyleBackColor = true;
		this.chkNoSupporting.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkNoSupporting;
		location = new System.Drawing.Point(11, 65);
		checkBox9.Location = location;
		this.chkNoSupporting.Name = "chkNoSupporting";
		System.Windows.Forms.CheckBox checkBox10 = this.chkNoSupporting;
		size = new System.Drawing.Size(94, 17);
		checkBox10.Size = size;
		this.chkNoSupporting.TabIndex = 3;
		this.chkNoSupporting.Text = "No Supporting";
		this.chkNoSupporting.UseVisualStyleBackColor = true;
		this.chkNoReceiverSign.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkNoReceiverSign;
		location = new System.Drawing.Point(11, 42);
		checkBox11.Location = location;
		this.chkNoReceiverSign.Name = "chkNoReceiverSign";
		System.Windows.Forms.CheckBox checkBox12 = this.chkNoReceiverSign;
		size = new System.Drawing.Size(110, 17);
		checkBox12.Size = size;
		this.chkNoReceiverSign.TabIndex = 2;
		this.chkNoReceiverSign.Text = "No Receiver Sign";
		this.chkNoReceiverSign.UseVisualStyleBackColor = true;
		this.chkNoCommitteesign.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkNoCommitteesign;
		location = new System.Drawing.Point(11, 19);
		checkBox13.Location = location;
		this.chkNoCommitteesign.Name = "chkNoCommitteesign";
		System.Windows.Forms.CheckBox checkBox14 = this.chkNoCommitteesign;
		size = new System.Drawing.Size(116, 17);
		checkBox14.Size = size;
		this.chkNoCommitteesign.TabIndex = 1;
		this.chkNoCommitteesign.Text = "No Committee Sign";
		this.chkNoCommitteesign.UseVisualStyleBackColor = true;
		this.grpVouCheck.Controls.Add(this.rbUncheck);
		this.grpVouCheck.Controls.Add(this.rbCheck);
		this.grpVouCheck.Controls.Add(this.rbAllCheck);
		System.Windows.Forms.GroupBox groupBox9 = this.grpVouCheck;
		location = new System.Drawing.Point(6, 10);
		groupBox9.Location = location;
		this.grpVouCheck.Name = "grpVouCheck";
		System.Windows.Forms.GroupBox groupBox10 = this.grpVouCheck;
		size = new System.Drawing.Size(302, 41);
		groupBox10.Size = size;
		this.grpVouCheck.TabIndex = 84;
		this.grpVouCheck.TabStop = false;
		this.grpVouCheck.Text = "Voucher Check Type";
		this.rbUncheck.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rbUncheck;
		location = new System.Drawing.Point(199, 18);
		radioButton.Location = location;
		this.rbUncheck.Name = "rbUncheck";
		System.Windows.Forms.RadioButton radioButton2 = this.rbUncheck;
		size = new System.Drawing.Size(69, 17);
		radioButton2.Size = size;
		this.rbUncheck.TabIndex = 48;
		this.rbUncheck.TabStop = true;
		this.rbUncheck.Text = "Uncheck";
		this.rbUncheck.UseVisualStyleBackColor = true;
		this.rbCheck.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rbCheck;
		location = new System.Drawing.Point(108, 18);
		radioButton3.Location = location;
		this.rbCheck.Name = "rbCheck";
		System.Windows.Forms.RadioButton radioButton4 = this.rbCheck;
		size = new System.Drawing.Size(56, 17);
		radioButton4.Size = size;
		this.rbCheck.TabIndex = 47;
		this.rbCheck.TabStop = true;
		this.rbCheck.Text = "Check";
		this.rbCheck.UseVisualStyleBackColor = true;
		this.rbAllCheck.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rbAllCheck;
		location = new System.Drawing.Point(20, 18);
		radioButton5.Location = location;
		this.rbAllCheck.Name = "rbAllCheck";
		System.Windows.Forms.RadioButton radioButton6 = this.rbAllCheck;
		size = new System.Drawing.Size(36, 17);
		radioButton6.Size = size;
		this.rbAllCheck.TabIndex = 46;
		this.rbAllCheck.TabStop = true;
		this.rbAllCheck.Text = "All";
		this.rbAllCheck.UseVisualStyleBackColor = true;
		this.grpAmountRange.Controls.Add(this.txtAmountTo);
		this.grpAmountRange.Controls.Add(this.txtAmountFrom);
		this.grpAmountRange.Controls.Add(this.Label6);
		this.grpAmountRange.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox11 = this.grpAmountRange;
		location = new System.Drawing.Point(4, 193);
		groupBox11.Location = location;
		this.grpAmountRange.Name = "grpAmountRange";
		System.Windows.Forms.GroupBox groupBox12 = this.grpAmountRange;
		size = new System.Drawing.Size(304, 45);
		groupBox12.Size = size;
		this.grpAmountRange.TabIndex = 44;
		this.grpAmountRange.TabStop = false;
		this.grpAmountRange.Text = "Amount Range";
		System.Windows.Forms.TextBox textBox = this.txtAmountTo;
		location = new System.Drawing.Point(187, 15);
		textBox.Location = location;
		this.txtAmountTo.Name = "txtAmountTo";
		System.Windows.Forms.TextBox textBox2 = this.txtAmountTo;
		size = new System.Drawing.Size(99, 20);
		textBox2.Size = size;
		this.txtAmountTo.TabIndex = 3;
		this.txtAmountTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox3 = this.txtAmountFrom;
		location = new System.Drawing.Point(61, 14);
		textBox3.Location = location;
		this.txtAmountFrom.Name = "txtAmountFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtAmountFrom;
		size = new System.Drawing.Size(98, 20);
		textBox4.Size = size;
		this.txtAmountFrom.TabIndex = 2;
		this.txtAmountFrom.Text = "1";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(161, 18);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(20, 13);
		label14.Size = size;
		this.Label6.TabIndex = 43;
		this.Label6.Text = "To";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label7;
		location = new System.Drawing.Point(9, 17);
		label15.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label16 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label16.Size = size;
		this.Label7.TabIndex = 42;
		this.Label7.Text = "From";
		System.Windows.Forms.Button button5 = this.btnShowReport;
		location = new System.Drawing.Point(117, 360);
		button5.Location = location;
		this.btnShowReport.Name = "btnShowReport";
		System.Windows.Forms.Button button6 = this.btnShowReport;
		size = new System.Drawing.Size(100, 39);
		button6.Size = size;
		this.btnShowReport.TabIndex = 17;
		this.btnShowReport.Text = "&Show Report";
		this.btnShowReport.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.rbSelect);
		this.GroupBox5.Controls.Add(this.rbAll);
		this.GroupBox5.Controls.Add(this.cmbSubTranType);
		this.GroupBox5.Controls.Add(this.txtNoTo);
		this.GroupBox5.Controls.Add(this.txtNoFrom);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(6, 57);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(303, 73);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "No. Range";
		this.rbSelect.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rbSelect;
		location = new System.Drawing.Point(108, 19);
		radioButton7.Location = location;
		this.rbSelect.Name = "rbSelect";
		System.Windows.Forms.RadioButton radioButton8 = this.rbSelect;
		size = new System.Drawing.Size(67, 17);
		radioButton8.Size = size;
		this.rbSelect.TabIndex = 45;
		this.rbSelect.TabStop = true;
		this.rbSelect.Text = "Selected";
		this.rbSelect.UseVisualStyleBackColor = true;
		this.rbAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rbAll;
		location = new System.Drawing.Point(20, 20);
		radioButton9.Location = location;
		this.rbAll.Name = "rbAll";
		System.Windows.Forms.RadioButton radioButton10 = this.rbAll;
		size = new System.Drawing.Size(36, 17);
		radioButton10.Size = size;
		this.rbAll.TabIndex = 44;
		this.rbAll.TabStop = true;
		this.rbAll.Text = "All";
		this.rbAll.UseVisualStyleBackColor = true;
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbSubTranType;
		location = new System.Drawing.Point(195, 15);
		comboBox7.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbSubTranType;
		size = new System.Drawing.Size(75, 21);
		comboBox8.Size = size;
		this.cmbSubTranType.TabIndex = 18;
		System.Windows.Forms.TextBox textBox5 = this.txtNoTo;
		location = new System.Drawing.Point(195, 42);
		textBox5.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox6 = this.txtNoTo;
		size = new System.Drawing.Size(78, 20);
		textBox6.Size = size;
		this.txtNoTo.TabIndex = 3;
		this.txtNoTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox7 = this.txtNoFrom;
		location = new System.Drawing.Point(52, 43);
		textBox7.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox8 = this.txtNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox8.Size = size;
		this.txtNoFrom.TabIndex = 2;
		this.txtNoFrom.Text = "1";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label11;
		location = new System.Drawing.Point(132, 45);
		label17.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label18 = this.Label11;
		size = new System.Drawing.Size(20, 13);
		label18.Size = size;
		this.Label11.TabIndex = 43;
		this.Label11.Text = "To";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label12;
		location = new System.Drawing.Point(17, 47);
		label19.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label20 = this.Label12;
		size = new System.Drawing.Size(30, 13);
		label20.Size = size;
		this.Label12.TabIndex = 42;
		this.Label12.Text = "From";
		this.grpDateRange.Controls.Add(this.mtxtDateFrom);
		this.grpDateRange.Controls.Add(this.mtxtDateTo);
		this.grpDateRange.Controls.Add(this.Label13);
		this.grpDateRange.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox15 = this.grpDateRange;
		location = new System.Drawing.Point(5, 136);
		groupBox15.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox16 = this.grpDateRange;
		size = new System.Drawing.Size(303, 45);
		groupBox16.Size = size;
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
		System.Windows.Forms.Label label21 = this.Label13;
		location = new System.Drawing.Point(165, 19);
		label21.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label22 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label22.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "To";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label14;
		location = new System.Drawing.Point(13, 19);
		label23.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label24 = this.Label14;
		size = new System.Drawing.Size(30, 13);
		label24.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "From";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView5.Columns.AddRange(this.C1, this.C2, this.C3, this.C4, this.C5, this.C6, this.C7, this.C8, this.C9, this.C10, this.C11, this.C12, this.C13, this.C14, this.C15, this.C16, this.C17, this.C18, this.C19, this.C20, this.C21);
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView5;
		location = new System.Drawing.Point(0, -2);
		dataGridView13.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView5;
		size = new System.Drawing.Size(664, 572);
		dataGridView14.Size = size;
		this.DataGridView5.TabIndex = 25;
		this.C1.HeaderText = "Type";
		this.C1.Name = "C1";
		this.C2.HeaderText = "No.";
		this.C2.Name = "C2";
		this.C3.HeaderText = "Date";
		this.C3.Name = "C3";
		this.C4.HeaderText = "Amount";
		this.C4.Name = "C4";
		this.C5.HeaderText = "All Ok";
		this.C5.Name = "C5";
		this.C6.HeaderText = "No Committee Sign";
		this.C6.Name = "C6";
		this.C7.HeaderText = "No Receiver Sign";
		this.C7.Name = "C7";
		this.C8.HeaderText = "No Supporting";
		this.C8.Name = "C8";
		this.C9.HeaderText = "No Meeting Approv";
		this.C9.Name = "C9";
		this.C10.HeaderText = "No TDS Deducted";
		this.C10.Name = "C10";
		this.C11.HeaderText = "No Voucher";
		this.C11.Name = "C11";
		this.C12.HeaderText = "Excess Cash";
		this.C12.Name = "C12";
		this.C13.HeaderText = "Remark";
		this.C13.Name = "C13";
		this.C14.HeaderText = "Remark1";
		this.C14.Name = "C14";
		this.C15.HeaderText = "Cash/Bank";
		this.C15.Name = "C15";
		this.C16.HeaderText = "Chq.No.";
		this.C16.Name = "C16";
		this.C17.HeaderText = "Chq. Dt.";
		this.C17.Name = "C17";
		this.C18.HeaderText = "Bill No.";
		this.C18.Name = "C18";
		this.C19.HeaderText = "Particular";
		this.C19.Name = "C19";
		this.C20.HeaderText = "Particular1";
		this.C20.Name = "C20";
		this.C21.HeaderText = "Person Name";
		this.C21.Name = "C21";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(483, 271);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button8.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.DataGridViewTextBoxColumn1.HeaderText = "Type";
		this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this.DataGridViewTextBoxColumn2.HeaderText = "No.";
		this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this.DataGridViewTextBoxColumn3.HeaderText = "Date";
		this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this.DataGridViewTextBoxColumn4.HeaderText = "Amount";
		this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this.DataGridViewTextBoxColumn5.HeaderText = "Remark";
		this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this.DataGridViewTextBoxColumn6.HeaderText = "Remark1";
		this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this.DataGridViewTextBoxColumn7.HeaderText = "Cash/Bank";
		this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this.DataGridViewTextBoxColumn8.HeaderText = "Chq.No.";
		this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this.DataGridViewTextBoxColumn9.HeaderText = "Chq. Dt.";
		this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
		this.DataGridViewTextBoxColumn10.HeaderText = "Bill No.";
		this.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
		this.DataGridViewTextBoxColumn11.HeaderText = "Particular";
		this.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
		this.DataGridViewTextBoxColumn12.HeaderText = "Particular1";
		this.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
		this.DataGridViewTextBoxColumn13.HeaderText = "Person Name";
		this.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label3;
		location = new System.Drawing.Point(156, 59);
		label25.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label26 = this.Label3;
		size = new System.Drawing.Size(61, 13);
		label26.Size = size;
		this.Label3.TabIndex = 33;
		this.Label3.Text = "Cash/Bank";
		this.cmbCashBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashBank.FormattingEnabled = true;
		this.cmbCashBank.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbCashBank;
		location = new System.Drawing.Point(221, 54);
		comboBox9.Location = location;
		this.cmbCashBank.Name = "cmbCashBank";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbCashBank;
		size = new System.Drawing.Size(80, 24);
		comboBox10.Size = size;
		this.cmbCashBank.TabIndex = 34;
		this.cmbCashBank.Text = "No";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 573);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.grpPrint);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportVoucherCheck";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Register Printing";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpPrint.ResumeLayout(false);
		this.grpPrint.PerformLayout();
		this.grpShowReport.ResumeLayout(false);
		this.grpChkType.ResumeLayout(false);
		this.grpChkType.PerformLayout();
		this.grpVouCheck.ResumeLayout(false);
		this.grpVouCheck.PerformLayout();
		this.grpAmountRange.ResumeLayout(false);
		this.grpAmountRange.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.ResumeLayout(false);
	}

	private void frmReportVoucherCheck_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportVoucherCheck_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpShowReport.Enabled = true;
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
		rbAll.Checked = true;
		rbSelect.Checked = false;
		cmbSubTranType.Enabled = false;
		rbAllCheck.Checked = true;
		chkNoCommitteesign.Checked = true;
		chkNoReceiverSign.Checked = true;
		chkNoSupporting.Checked = true;
		chkNoMeetingapprove.Checked = true;
		chkNoVoucher.Checked = true;
		chkNoTDS.Checked = true;
		chkExcessCash.Checked = true;
		grpAmountRange.Visible = true;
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
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
			System.Data.DataTable dataTable = new System.Data.DataTable("SocAccountMain");
			if (rbAll.Checked)
			{
				if (rbAllCheck.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.ID, SocAuditLog.TranType, SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.AccName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount FROM SocTran INNER JOIN SocAuditLog ON (SocTran.SubTranNo = SocAuditLog.TranNo) AND (SocTran.SubTranType = SocAuditLog.TranSubType) WHERE (SocAuditLog.TranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocAuditLog.TranNo <= " + Conversions.ToString(Constant.NumberRangeto) + ") and (SocAuditLog.TranDate >= #" + Constant.dateRangeFrom + "# and SocAuditLog.TranDate <= #" + Constant.dateRangeto + "#) And (SocAuditLog.TranAmount >= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountFrom.Text), 2)) + " And SocAuditLog.TranAmount <= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountTo.Text), 2)) + " ) And (SocTran.MainAccount = 'Y') ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
				}
				else if (rbCheck.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.ID, SocAuditLog.TranType, SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.AccName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount FROM SocTran INNER JOIN SocAuditLog ON (SocTran.SubTranNo = SocAuditLog.TranNo) AND (SocTran.SubTranType = SocAuditLog.TranSubType) WHERE (SocAuditLog.TranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocAuditLog.TranNo <= " + Conversions.ToString(Constant.NumberRangeto) + ") and (SocAuditLog.TranDate >= #" + Constant.dateRangeFrom + "# and SocAuditLog.TranDate <= #" + Constant.dateRangeto + "#) And (SocAuditLog.TranAmount >= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountFrom.Text), 2)) + " And SocAuditLog.TranAmount <= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountTo.Text), 2)) + " ) AND ( SocAuditLog.AllOk=True ) And ( SocTran.MainAccount = 'Y') ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
				}
				else if (rbUncheck.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.ID, SocAuditLog.TranType, SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.AccName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount FROM SocTran INNER JOIN SocAuditLog ON (SocTran.SubTranNo = SocAuditLog.TranNo) AND (SocTran.SubTranType = SocAuditLog.TranSubType) WHERE (SocAuditLog.TranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocAuditLog.TranNo <= " + Conversions.ToString(Constant.NumberRangeto) + ") and (SocAuditLog.TranDate >= #" + Constant.dateRangeFrom + "# and SocAuditLog.TranDate <= #" + Constant.dateRangeto + "#) And (SocAuditLog.TranAmount >= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountFrom.Text), 2)) + " And SocAuditLog.TranAmount <= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountTo.Text), 2)) + " ) AND ( SocAuditLog.AllOk=False ) And ( SocTran.MainAccount = 'Y') ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
				}
			}
			if (rbSelect.Checked)
			{
				if (rbAllCheck.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.ID, SocAuditLog.TranType, SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.AccName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount FROM SocTran INNER JOIN SocAuditLog ON (SocTran.SubTranNo = SocAuditLog.TranNo) AND (SocTran.SubTranType = SocAuditLog.TranSubType) WHERE (SocAuditLog.TranSubType='" + cmbSubTranType.Text.Trim() + "') And (SocAuditLog.TranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocAuditLog.TranNo <= " + Conversions.ToString(Constant.NumberRangeto) + ") and (SocAuditLog.TranDate >= #" + Constant.dateRangeFrom + "# and SocAuditLog.TranDate <= #" + Constant.dateRangeto + "#) And (SocAuditLog.TranAmount >= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountFrom.Text), 2)) + " And SocAuditLog.TranAmount <= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountTo.Text), 2)) + " ) And ( SocTran.MainAccount = 'Y') ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
				}
				else if (rbCheck.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.ID, SocAuditLog.TranType, SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.AccName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount FROM SocTran INNER JOIN SocAuditLog ON (SocTran.SubTranNo = SocAuditLog.TranNo) AND (SocTran.SubTranType = SocAuditLog.TranSubType) WHERE (SocAuditLog.TranSubType='" + cmbSubTranType.Text.Trim() + "') And (SocAuditLog.TranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocAuditLog.TranNo <= " + Conversions.ToString(Constant.NumberRangeto) + ") and (SocAuditLog.TranDate >= #" + Constant.dateRangeFrom + "# and SocAuditLog.TranDate <= #" + Constant.dateRangeto + "#) And (SocAuditLog.TranAmount >= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountFrom.Text), 2)) + " And SocAuditLog.TranAmount <= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountTo.Text), 2)) + " ) AND ( SocAuditLog.AllOk=True ) And ( SocTran.MainAccount = 'Y') ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
				}
				else if (rbUncheck.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.ID, SocAuditLog.TranType, SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.AccName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount FROM SocTran INNER JOIN SocAuditLog ON (SocTran.SubTranNo = SocAuditLog.TranNo) AND (SocTran.SubTranType = SocAuditLog.TranSubType) WHERE (SocAuditLog.TranSubType='" + cmbSubTranType.Text.Trim() + "') And (SocAuditLog.TranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocAuditLog.TranNo <= " + Conversions.ToString(Constant.NumberRangeto) + ") and (SocAuditLog.TranDate >= #" + Constant.dateRangeFrom + "# and SocAuditLog.TranDate <= #" + Constant.dateRangeto + "#) And (SocAuditLog.TranAmount >= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountFrom.Text), 2)) + " And SocAuditLog.TranAmount <= " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountTo.Text), 2)) + " ) AND ( SocAuditLog.AllOk=False ) And ( SocTran.MainAccount = 'Y') ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
				}
			}
			oleDbDataAdapter.Fill(dataTable);
			DataGridView3.DataSource = dataTable;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			oleDbConnection.Close();
			int num = 0;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			DataGridView5.ColumnCount = 21;
			DataGridView5.RowCount = 0;
			int num2 = 0;
			int num3;
			int num4;
			do
			{
				DataGridView5.Columns[num2].Name = "C" + (num2 + 1).ToString().Trim();
				num2++;
				num3 = num2;
				num4 = 20;
			}
			while (num3 <= num4);
			int num5 = DataGridView3.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				if (rbCheck.Checked)
				{
					if (Conversions.ToBoolean(Operators.AndObject((object)chkNoCommitteesign.Checked, Operators.CompareObjectEqual(DataGridView3.Rows[num6].Cells[7].Value, (object)true, false))))
					{
						num = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)chkNoReceiverSign.Checked, Operators.CompareObjectEqual(DataGridView3.Rows[num6].Cells[8].Value, (object)true, false))))
					{
						num = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)chkNoSupporting.Checked, Operators.CompareObjectEqual(DataGridView3.Rows[num6].Cells[9].Value, (object)true, false))))
					{
						num = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)chkNoMeetingapprove.Checked, Operators.CompareObjectEqual(DataGridView3.Rows[num6].Cells[10].Value, (object)true, false))))
					{
						num = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)chkNoTDS.Checked, Operators.CompareObjectEqual(DataGridView3.Rows[num6].Cells[11].Value, (object)true, false))))
					{
						num = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)chkNoVoucher.Checked, Operators.CompareObjectEqual(DataGridView3.Rows[num6].Cells[12].Value, (object)true, false))))
					{
						num = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)chkExcessCash.Checked, Operators.CompareObjectEqual(DataGridView3.Rows[num6].Cells[13].Value, (object)true, false))))
					{
						num = 1;
					}
				}
				else
				{
					num = 1;
				}
				if (num == 1)
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = DataGridView3.Rows[num6].Cells[4].Value.ToString().Substring(0, 10);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[7].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[8].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[9].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[10].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[11].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[12].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[13].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[14].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[15].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[16].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[17].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[18].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[19].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[21].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[22].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[20].Value);
				}
				num = 0;
				num6++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnShowReport_Click(object sender, EventArgs e)
	{
		GetFillGrid();
		grpShowReport.Enabled = false;
		grpPrint.Visible = true;
	}

	private void rbSelect_CheckedChanged(object sender, EventArgs e)
	{
		if (rbSelect.Checked)
		{
			cmbSubTranType.Enabled = true;
		}
	}

	private void rbAll_CheckedChanged(object sender, EventArgs e)
	{
		if (rbAll.Checked)
		{
			cmbSubTranType.Enabled = false;
		}
	}

	private void rbAllCheck_CheckedChanged(object sender, EventArgs e)
	{
		if (rbAllCheck.Checked)
		{
			grpChkType.Visible = false;
		}
		if (rbCheck.Checked)
		{
			grpChkType.Visible = true;
		}
		if (rbUncheck.Checked)
		{
			grpChkType.Visible = false;
		}
	}

	private void rbCheck_CheckedChanged(object sender, EventArgs e)
	{
		if (rbAllCheck.Checked)
		{
			grpChkType.Visible = false;
		}
		if (rbCheck.Checked)
		{
			grpChkType.Visible = true;
		}
		if (rbUncheck.Checked)
		{
			grpChkType.Visible = false;
		}
	}

	private void rbUncheck_CheckedChanged(object sender, EventArgs e)
	{
		if (rbAllCheck.Checked)
		{
			grpChkType.Visible = false;
		}
		if (rbCheck.Checked)
		{
			grpChkType.Visible = true;
		}
		if (rbUncheck.Checked)
		{
			grpChkType.Visible = false;
		}
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbReportType.Text, "Excel Export", false) == 0)
		{
			GetExport();
			return;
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportPVCheck();
		string text = "Payment Voucher Check Register from ";
		lblDateFrom.Text = mtxtDateFrom.Text;
		lblDateTo.Text = mtxtDateTo.Text;
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		val.SetParameterValue("PeriodDateFrom", (object)lblDateFrom.Text);
		val.SetParameterValue("PeriodDateTo", (object)lblDateTo.Text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PTranType", (object)cmbSubTranType.Text.Trim());
		val.SetParameterValue("PCashBank", (object)cmbCashBank.Text.Trim());
		val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	public DataSet GetExport()
	{
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 50;
		DataGridView7.Rows.Add();
		DataGridView7.Rows[0].Cells[0].Value = Constant.societyname;
		DataGridView7.Rows.Add();
		DataGridView7.Rows[1].Cells[0].Value = "Voucher Check Report for period : " + mtxtDateFrom.Text + " - " + mtxtDateTo.Text;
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
			Cursor.Current = Cursors.WaitCursor;
			Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
			try
			{
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				application.Visible = true;
				short num12 = (short)(DataGridView7.RowCount - 1);
				short num13 = (short)(DataGridView7.Columns.Count - 1);
				Worksheet worksheet2 = worksheet;
				worksheet2.Cells.Select();
				worksheet2.Cells.Delete(Missing.Value);
				short num14 = num12;
				short num15 = 0;
				while (true)
				{
					short num16 = num15;
					short num17 = num14;
					if (num16 > num17)
					{
						break;
					}
					short num18 = num13;
					short num19 = 0;
					while (true)
					{
						short num20 = num19;
						num17 = num18;
						if (num20 > num17)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet2.Cells[num15 + 1, num19 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num15].Cells[num19].Value) }, (string[])null, (Type[])null, false, true);
						num19 = (short)unchecked(num19 + 1);
					}
					num15 = (short)unchecked(num15 + 1);
				}
				worksheet2.Cells.Select();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 21])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 21])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 21])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 21])).Font.FontStyle = "Bold";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 21])).Font.Size = 10;
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 21])).ColumnWidth = 10;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 13]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 21])).ColumnWidth = 25;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 21])).WrapText = true;
				worksheet2 = null;
				Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 21])).Borders[XlBordersIndex.xlEdgeBottom];
				border.LineStyle = XlLineStyle.xlContinuous;
				border.Weight = XlBorderWeight.xlThin;
				border = null;
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num12 + 1, 21])).Borders[XlBordersIndex.xlEdgeTop];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num12 + 1, 21])).Borders[XlBordersIndex.xlEdgeBottom];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num12 + 1, 21])).Borders[XlBordersIndex.xlEdgeLeft];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				Border border5 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num12 + 1, 21])).Borders[XlBordersIndex.xlEdgeRight];
				border5.LineStyle = XlLineStyle.xlContinuous;
				border5.Weight = XlBorderWeight.xlThin;
				border5 = null;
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

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}
}
