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
public class frmReportMemberOutstandingNew : Form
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

	[AccessedThroughProperty("cmbMonthlyBreak")]
	private ComboBox _cmbMonthlyBreak;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("cmbListType")]
	private ComboBox _cmbListType;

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

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("chkShowBifurcation")]
	private System.Windows.Forms.CheckBox _chkShowBifurcation;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("ChkShowLine")]
	private System.Windows.Forms.CheckBox _ChkShowLine;

	[AccessedThroughProperty("lblBOA")]
	private System.Windows.Forms.Label _lblBOA;

	[AccessedThroughProperty("lblFileName")]
	private System.Windows.Forms.Label _lblFileName;

	[AccessedThroughProperty("lblContact")]
	private System.Windows.Forms.Label _lblContact;

	[AccessedThroughProperty("cmbContact")]
	private ComboBox _cmbContact;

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
			KeyEventHandler value2 = cmbMonthlyBreak_KeyDown;
			if (_cmbMonthlyBreak != null)
			{
				_cmbMonthlyBreak.KeyDown -= value2;
			}
			_cmbMonthlyBreak = value;
			if (_cmbMonthlyBreak != null)
			{
				_cmbMonthlyBreak.KeyDown += value2;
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
			KeyEventHandler value2 = cmbListType_KeyDown;
			if (_cmbListType != null)
			{
				_cmbListType.KeyDown -= value2;
			}
			_cmbListType = value;
			if (_cmbListType != null)
			{
				_cmbListType.KeyDown += value2;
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
			KeyEventHandler value2 = rb2_KeyDown;
			EventHandler value3 = rb2_Click;
			if (_rb2 != null)
			{
				_rb2.KeyDown -= value2;
				_rb2.Click -= value3;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.KeyDown += value2;
				_rb2.Click += value3;
			}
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
			KeyEventHandler value2 = rb1_KeyDown;
			EventHandler value3 = rb1_Click;
			if (_rb1 != null)
			{
				_rb1.KeyDown -= value2;
				_rb1.Click -= value3;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.KeyDown += value2;
				_rb1.Click += value3;
			}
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

	internal virtual System.Windows.Forms.CheckBox ChkShowLine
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

	internal virtual System.Windows.Forms.Label lblContact
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblContact = value;
		}
	}

	internal virtual ComboBox cmbContact
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbContact = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportMemberOutstandingNew()
	{
		base.KeyDown += frmReportMemberOutstandingNew_KeyDown;
		base.Load += frmReportMemberOutstandingNew_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemberOutstandingNew));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.chkShowBifurcation = new System.Windows.Forms.CheckBox();
		this.cmbListType = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.ChkShowLine = new System.Windows.Forms.CheckBox();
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
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.cmbMonthlyBreak = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.lblFileName = new System.Windows.Forms.Label();
		this.lblBOA = new System.Windows.Forms.Label();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.Button2 = new System.Windows.Forms.Button();
		this.cmbContact = new System.Windows.Forms.ComboBox();
		this.lblContact = new System.Windows.Forms.Label();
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(33, 13);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView1.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 11);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 1;
		this.DataGridView2.TabStop = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(38, 19);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 2;
		this.DataGridView3.TabStop = false;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(54, 13);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 3;
		this.DataGridView4.TabStop = false;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(-2, -1);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(805, 572);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 24;
		this.grpShowReport.Controls.Add(this.chkShowBifurcation);
		this.grpShowReport.Controls.Add(this.cmbListType);
		this.grpShowReport.Controls.Add(this.Label6);
		this.grpShowReport.Controls.Add(this.cmbZero);
		this.grpShowReport.Controls.Add(this.Label8);
		this.grpShowReport.Controls.Add(this.GroupBox3);
		this.grpShowReport.Controls.Add(this.GroupBox2);
		this.grpShowReport.Controls.Add(this.GroupBox1);
		this.grpShowReport.Controls.Add(this.btnPrint);
		System.Windows.Forms.GroupBox groupBox = this.grpShowReport;
		location = new System.Drawing.Point(806, 5);
		groupBox.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShowReport;
		size = new System.Drawing.Size(174, 302);
		groupBox2.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.chkShowBifurcation.AutoSize = true;
		this.chkShowBifurcation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkShowBifurcation;
		location = new System.Drawing.Point(-3, 246);
		checkBox.Location = location;
		this.chkShowBifurcation.Name = "chkShowBifurcation";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowBifurcation;
		size = new System.Drawing.Size(127, 17);
		checkBox2.Size = size;
		this.chkShowBifurcation.TabIndex = 99;
		this.chkShowBifurcation.Text = "Show O/s Bifurcation";
		this.chkShowBifurcation.UseVisualStyleBackColor = true;
		this.cmbListType.FormattingEnabled = true;
		this.cmbListType.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbListType;
		location = new System.Drawing.Point(111, 222);
		comboBox.Location = location;
		this.cmbListType.Name = "cmbListType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbListType;
		size = new System.Drawing.Size(53, 21);
		comboBox2.Size = size;
		this.cmbListType.TabIndex = 14;
		this.cmbListType.Text = "No";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(17, 225);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(88, 13);
		label2.Size = size;
		this.Label6.TabIndex = 45;
		this.Label6.Text = "Show Bldg/Wing";
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbZero;
		location = new System.Drawing.Point(111, 197);
		comboBox3.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbZero;
		size = new System.Drawing.Size(53, 21);
		comboBox4.Size = size;
		this.cmbZero.TabIndex = 13;
		this.cmbZero.Text = "No";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label8;
		location = new System.Drawing.Point(2, 201);
		label3.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label4 = this.Label8;
		size = new System.Drawing.Size(101, 13);
		label4.Size = size;
		this.Label8.TabIndex = 47;
		this.Label8.Text = "Show Zero Balance";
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
		this.GroupBox3.TabIndex = 10;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Amount Range";
		System.Windows.Forms.TextBox textBox = this.txtNoTo;
		location = new System.Drawing.Point(88, 35);
		textBox.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox2 = this.txtNoTo;
		size = new System.Drawing.Size(78, 20);
		textBox2.Size = size;
		this.txtNoTo.TabIndex = 12;
		this.txtNoTo.Text = "9999999999";
		System.Windows.Forms.TextBox textBox3 = this.txtNoFrom;
		location = new System.Drawing.Point(88, 14);
		textBox3.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox4.Size = size;
		this.txtNoFrom.TabIndex = 11;
		this.txtNoFrom.Text = "-9999999999";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(13, 37);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.Label5.TabIndex = 43;
		this.Label5.Text = "To";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(13, 14);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label7.TabIndex = 42;
		this.Label7.Text = "From";
		this.GroupBox2.Controls.Add(this.rb2);
		this.GroupBox2.Controls.Add(this.rb1);
		this.GroupBox2.Controls.Add(this.mtxtDateTo);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(1, 71);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(171, 57);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 6;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Period Range";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb2;
		location = new System.Drawing.Point(10, 37);
		radioButton.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton2 = this.rb2;
		size = new System.Drawing.Size(54, 17);
		radioButton2.Size = size;
		this.rb2.TabIndex = 8;
		this.rb2.TabStop = true;
		this.rb2.Text = "As On";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb1;
		location = new System.Drawing.Point(10, 18);
		radioButton3.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton4 = this.rb1;
		size = new System.Drawing.Size(65, 17);
		radioButton4.Size = size;
		this.rb1.TabIndex = 7;
		this.rb1.TabStop = true;
		this.rb1.Text = "Opening";
		this.rb1.UseVisualStyleBackColor = true;
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateTo;
		location = new System.Drawing.Point(83, 35);
		maskedTextBox.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateTo.TabIndex = 9;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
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
		size = new System.Drawing.Size(172, 69);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(13, 46);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label2.TabIndex = 97;
		this.Label2.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(66, 19);
		textBox5.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox6.Size = size;
		this.txtMemCodeFrom.TabIndex = 2;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(13, 25);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.Label1.TabIndex = 96;
		this.Label1.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnListTo;
		location = new System.Drawing.Point(140, 42);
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
		location = new System.Drawing.Point(66, 43);
		textBox7.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox8 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox8.Size = size;
		this.txtMemCodeTo.TabIndex = 4;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListFrom;
		location = new System.Drawing.Point(140, 18);
		button3.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button4 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button4.Size = size;
		this.btnListFrom.TabIndex = 3;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button button5 = this.btnPrint;
		location = new System.Drawing.Point(43, 269);
		button5.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button6 = this.btnPrint;
		size = new System.Drawing.Size(100, 25);
		button6.Size = size;
		this.btnPrint.TabIndex = 15;
		this.btnPrint.Text = "&Show Report";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.ChkShowLine.AutoSize = true;
		this.ChkShowLine.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox chkShowLine = this.ChkShowLine;
		location = new System.Drawing.Point(11, 59);
		chkShowLine.Location = location;
		this.ChkShowLine.Name = "ChkShowLine";
		System.Windows.Forms.CheckBox chkShowLine2 = this.ChkShowLine;
		size = new System.Drawing.Size(76, 17);
		chkShowLine2.Size = size;
		this.ChkShowLine.TabIndex = 100;
		this.ChkShowLine.Text = "Show Line";
		this.ChkShowLine.UseVisualStyleBackColor = true;
		this.lblMemCodeTo.AutoSize = true;
		this.lblMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label13 = this.lblMemCodeTo;
		location = new System.Drawing.Point(86, 16);
		label13.Location = location;
		this.lblMemCodeTo.Name = "lblMemCodeTo";
		System.Windows.Forms.Label label14 = this.lblMemCodeTo;
		size = new System.Drawing.Size(45, 16);
		label14.Size = size;
		this.lblMemCodeTo.TabIndex = 99;
		this.lblMemCodeTo.Text = "Code";
		this.lblMemIdTo.AutoSize = true;
		this.lblMemIdTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label15 = this.lblMemIdTo;
		location = new System.Drawing.Point(126, 16);
		label15.Location = location;
		this.lblMemIdTo.Name = "lblMemIdTo";
		System.Windows.Forms.Label label16 = this.lblMemIdTo;
		size = new System.Drawing.Size(45, 16);
		label16.Size = size;
		this.lblMemIdTo.TabIndex = 98;
		this.lblMemIdTo.Text = "Code";
		this.lblMemIdFrom.AutoSize = true;
		this.lblMemIdFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemIdFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label17 = this.lblMemIdFrom;
		location = new System.Drawing.Point(54, 20);
		label17.Location = location;
		this.lblMemIdFrom.Name = "lblMemIdFrom";
		System.Windows.Forms.Label label18 = this.lblMemIdFrom;
		size = new System.Drawing.Size(45, 16);
		label18.Size = size;
		this.lblMemIdFrom.TabIndex = 97;
		this.lblMemIdFrom.Text = "Code";
		this.lblMemCodeFrom.AutoSize = true;
		this.lblMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCodeFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.lblMemCodeFrom;
		location = new System.Drawing.Point(22, 14);
		label19.Location = location;
		this.lblMemCodeFrom.Name = "lblMemCodeFrom";
		System.Windows.Forms.Label label20 = this.lblMemCodeFrom;
		size = new System.Drawing.Size(45, 16);
		label20.Size = size;
		this.lblMemCodeFrom.TabIndex = 96;
		this.lblMemCodeFrom.Text = "Code";
		this.lblMemNameFrom.AutoSize = true;
		this.lblMemNameFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameFrom.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label21 = this.lblMemNameFrom;
		location = new System.Drawing.Point(22, 13);
		label21.Location = location;
		this.lblMemNameFrom.Name = "lblMemNameFrom";
		System.Windows.Forms.Label label22 = this.lblMemNameFrom;
		size = new System.Drawing.Size(10, 13);
		label22.Size = size;
		this.lblMemNameFrom.TabIndex = 95;
		this.lblMemNameFrom.Text = ".";
		this.lblMemNameTo.AutoSize = true;
		this.lblMemNameTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemNameTo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label23 = this.lblMemNameTo;
		location = new System.Drawing.Point(73, 13);
		label23.Location = location;
		this.lblMemNameTo.Name = "lblMemNameTo";
		System.Windows.Forms.Label label24 = this.lblMemNameTo;
		size = new System.Drawing.Size(10, 13);
		label24.Size = size;
		this.lblMemNameTo.TabIndex = 92;
		this.lblMemNameTo.Text = ".";
		this.grpSearch.Controls.Add(this.cmbSearch);
		this.grpSearch.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSearch;
		location = new System.Drawing.Point(811, 313);
		groupBox9.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearch;
		size = new System.Drawing.Size(172, 90);
		groupBox10.Size = size;
		this.grpSearch.TabIndex = 16;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[6] { "Code1", "Name", "Principal Amount", "Interest Amount", "Debit Amount", "Credit Amount" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbSearch;
		location = new System.Drawing.Point(10, 19);
		comboBox5.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbSearch;
		size = new System.Drawing.Size(153, 21);
		comboBox6.Size = size;
		this.cmbSearch.TabIndex = 17;
		System.Windows.Forms.TextBox textBox9 = this.txtSearch;
		location = new System.Drawing.Point(10, 54);
		textBox9.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox10 = this.txtSearch;
		size = new System.Drawing.Size(153, 20);
		textBox10.Size = size;
		this.txtSearch.TabIndex = 18;
		this.grpPrint.Controls.Add(this.lblContact);
		this.grpPrint.Controls.Add(this.cmbContact);
		this.grpPrint.Controls.Add(this.ChkShowLine);
		this.grpPrint.Controls.Add(this.btnCancel);
		this.grpPrint.Controls.Add(this.btnPrintRegister);
		this.grpPrint.Controls.Add(this.cmbMonthlyBreak);
		this.grpPrint.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox11 = this.grpPrint;
		location = new System.Drawing.Point(806, 409);
		groupBox11.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox12 = this.grpPrint;
		size = new System.Drawing.Size(172, 155);
		groupBox12.Size = size;
		this.grpPrint.TabIndex = 19;
		this.grpPrint.TabStop = false;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(38, 116);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnCancel.TabIndex = 22;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnPrintRegister;
		location = new System.Drawing.Point(38, 77);
		button9.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button10 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnPrintRegister.TabIndex = 21;
		this.btnPrintRegister.Text = "&Preview";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.cmbMonthlyBreak.FormattingEnabled = true;
		this.cmbMonthlyBreak.Items.AddRange(new object[4] { "Summary", "Detail", "O/s Letter", "Excel Export" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbMonthlyBreak;
		location = new System.Drawing.Point(92, 11);
		comboBox7.Location = location;
		this.cmbMonthlyBreak.Name = "cmbMonthlyBreak";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbMonthlyBreak;
		size = new System.Drawing.Size(68, 21);
		comboBox8.Size = size;
		this.cmbMonthlyBreak.TabIndex = 20;
		this.cmbMonthlyBreak.Text = "Summary";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label4;
		location = new System.Drawing.Point(13, 15);
		label25.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label26 = this.Label4;
		size = new System.Drawing.Size(66, 13);
		label26.Size = size;
		this.Label4.TabIndex = 34;
		this.Label4.Text = "Report Type";
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblMemIdTo);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.lblMemCodeTo);
		this.grpVisible.Controls.Add(this.lblMemIdFrom);
		this.grpVisible.Controls.Add(this.lblMemCodeFrom);
		this.grpVisible.Controls.Add(this.lblMemNameTo);
		this.grpVisible.Controls.Add(this.lblMemNameFrom);
		System.Windows.Forms.GroupBox groupBox13 = this.grpVisible;
		location = new System.Drawing.Point(547, 369);
		groupBox13.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox14 = this.grpVisible;
		size = new System.Drawing.Size(171, 34);
		groupBox14.Size = size;
		this.grpVisible.TabIndex = 100;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.lblFileName.AutoSize = true;
		this.lblFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFileName.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label27 = this.lblFileName;
		location = new System.Drawing.Point(66, 9);
		label27.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label28 = this.lblFileName;
		size = new System.Drawing.Size(75, 16);
		label28.Size = size;
		this.lblFileName.TabIndex = 104;
		this.lblFileName.Text = "FileName";
		this.lblBOA.AutoSize = true;
		this.lblBOA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBOA.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label29 = this.lblBOA;
		location = new System.Drawing.Point(96, 7);
		label29.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label30 = this.lblBOA;
		size = new System.Drawing.Size(39, 16);
		label30.Size = size;
		this.lblBOA.TabIndex = 103;
		this.lblBOA.Text = "Print";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView7;
		location = new System.Drawing.Point(80, 12);
		dataGridView11.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView7.TabIndex = 102;
		this.DataGridView7.TabStop = false;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView6;
		location = new System.Drawing.Point(73, 7);
		dataGridView13.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView6.TabIndex = 101;
		this.DataGridView6.TabStop = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(705, 409);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button12.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.cmbContact.FormattingEnabled = true;
		this.cmbContact.Items.AddRange(new object[3] { "NO", "ONLY FIRST", "ALL" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbContact;
		location = new System.Drawing.Point(92, 34);
		comboBox9.Location = location;
		this.cmbContact.Name = "cmbContact";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbContact;
		size = new System.Drawing.Size(68, 21);
		comboBox10.Size = size;
		this.cmbContact.TabIndex = 101;
		this.cmbContact.Text = "NO";
		this.lblContact.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblContact;
		location = new System.Drawing.Point(12, 38);
		label31.Location = location;
		this.lblContact.Name = "lblContact";
		System.Windows.Forms.Label label32 = this.lblContact;
		size = new System.Drawing.Size(74, 13);
		label32.Size = size;
		this.lblContact.TabIndex = 102;
		this.lblContact.Text = "Show Contact";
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
		this.Name = "frmReportMemberOutstandingNew";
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.ResumeLayout(false);
	}

	private void frmReportMemberOutstandingNew_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemberOutstandingNew_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPrint.Visible = false;
		grpSearch.Visible = false;
		grpShowReport.Enabled = true;
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		rb2.Checked = true;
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
				chkShowBifurcation.Checked = false;
				chkShowBifurcation.Visible = false;
			}
			else
			{
				chkShowBifurcation.Checked = true;
				chkShowBifurcation.Visible = true;
			}
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		txtSearch.Text = "";
		if (chkShowBifurcation.Checked)
		{
			cmbMonthlyBreak.Visible = false;
			GetFillGridBifurcation();
		}
		else
		{
			cmbMonthlyBreak.Visible = true;
			GetFillGrid();
		}
		grpPrint.Visible = true;
		grpSearch.Visible = true;
		grpShowReport.Enabled = false;
		if (chkShowBifurcation.Checked)
		{
			cmbMonthlyBreak.Enabled = false;
		}
		else
		{
			cmbMonthlyBreak.Enabled = true;
		}
		DataGridView4.Focus();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = ((Operators.CompareString(cmbListType.Text, "No", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Op_Prin, SocMember.Op_Int, SocMember.SocAccountMainId, SocMember.MemMobile, SocMember.MemMobile1  FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocMember.MemCode)>= '" + lblMemCodeFrom.Text + "' AND (SocMember.MemCode)<='" + lblMemCodeTo.Text + "')) ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", selectConnection) : new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Op_Prin, SocMember.Op_Int, SocMember.SocAccountMainId, SocMember.MemMobile, SocMember.MemMobile1  FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocMember.MemCode)>= '" + lblMemCodeFrom.Text + "' AND (SocMember.MemCode)<='" + lblMemCodeTo.Text + "')) ORDER BY SocMember.MemCode", selectConnection));
		System.Data.DataTable dataTable = new System.Data.DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		Constant.dateRangeto = mtxtDateTo.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", selectConnection);
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		System.Data.DataTable dataTable3 = new System.Data.DataTable("SocInfo");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView6.DataSource = dataTable3;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.ColumnCount = 34;
		DataGridView4.RowCount = 0;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.ColumnCount = 34;
		DataGridView5.RowCount = 0;
		int num = 0;
		checked
		{
			int num5;
			if (rb1.Checked)
			{
				int num2 = DataGridView2.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) >= Conversions.ToDouble(txtNoFrom.Text)) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) <= Conversions.ToDouble(txtNoTo.Text)))
					{
						if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
						{
							if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) != 0.0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) != 0.0))
							{
								DataGridView4.Rows.Add();
								DataGridView4.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[0].Value);
								DataGridView4.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[1].Value);
								DataGridView4.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[2].Value);
								DataGridView4.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[3].Value);
								DataGridView4.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[4].Value);
								DataGridView4.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[5].Value);
								DataGridView4.Rows[num].Cells[6].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)), 2);
								DataGridView4.Rows[num].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
								DataGridView4.Rows[num].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[12].Value);
								DataGridView4.Rows[num].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[13].Value);
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) >= 0.0)
								{
									DataGridView4.Rows[num].Cells[8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
									DataGridView4.Rows[num].Cells[9].Value = "";
								}
								else
								{
									DataGridView4.Rows[num].Cells[9].Value = Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value))), 2);
									DataGridView4.Rows[num].Cells[8].Value = "";
								}
								DataGridView4.Rows[num].Cells[10].Value = "P";
								num++;
							}
						}
						else
						{
							DataGridView4.Rows.Add();
							DataGridView4.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[0].Value);
							DataGridView4.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[1].Value);
							DataGridView4.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[2].Value);
							DataGridView4.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[3].Value);
							DataGridView4.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[4].Value);
							DataGridView4.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[5].Value);
							DataGridView4.Rows[num].Cells[6].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)), 2);
							DataGridView4.Rows[num].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
							DataGridView4.Rows[num].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[12].Value);
							DataGridView4.Rows[num].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[13].Value);
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) >= 0.0)
							{
								DataGridView4.Rows[num].Cells[8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
								DataGridView4.Rows[num].Cells[9].Value = "";
							}
							else
							{
								DataGridView4.Rows[num].Cells[9].Value = 0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)));
								DataGridView4.Rows[num].Cells[8].Value = "";
							}
							DataGridView4.Rows[num].Cells[10].Value = "P";
							num++;
						}
					}
					num3++;
				}
			}
			if (rb2.Checked)
			{
				double num6 = 0.0;
				double num7 = 0.0;
				int num8 = DataGridView2.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num5 = num8;
					if (num10 > num5)
					{
						break;
					}
					num6 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[9].Value)), 2);
					num7 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[10].Value)), 2);
					int num11 = DataGridView3.RowCount - 1;
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						num5 = num11;
						if (num13 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView2.Rows[num9].Cells[0].Value.ToString().Trim(), DataGridView3.Rows[num12].Cells[1].Value.ToString().Trim(), false) == 0)
						{
							num6 = Math.Round(num6, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num12].Cells[3].Value)), 2);
							num7 = Math.Round(num7, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num12].Cells[2].Value)), 2);
						}
						num12++;
					}
					if ((Conversion.Val((object)num6) + Conversion.Val((object)num7) >= Conversions.ToDouble(txtNoFrom.Text)) & (Conversion.Val((object)num6) + Conversion.Val((object)num7) <= Conversions.ToDouble(txtNoTo.Text)))
					{
						if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
						{
							if ((Conversion.Val((object)num6) != 0.0) | (Conversion.Val((object)num7) != 0.0))
							{
								DataGridView4.Rows.Add();
								DataGridView4.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[0].Value);
								DataGridView4.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[1].Value);
								DataGridView4.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[2].Value);
								DataGridView4.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[3].Value);
								DataGridView4.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[4].Value);
								DataGridView4.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[5].Value);
								DataGridView4.Rows[num].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[12].Value);
								DataGridView4.Rows[num].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[13].Value);
								DataGridView4.Rows[num].Cells[6].Value = Conversion.Val((object)num6);
								DataGridView4.Rows[num].Cells[7].Value = Conversion.Val((object)num7);
								if (Conversion.Val((object)num6) + Conversion.Val((object)num7) >= 0.0)
								{
									DataGridView4.Rows[num].Cells[8].Value = Math.Round(Conversion.Val((object)num6) + Conversion.Val((object)num7), 2);
									DataGridView4.Rows[num].Cells[9].Value = "";
								}
								else
								{
									DataGridView4.Rows[num].Cells[9].Value = Math.Round(0.0 - (Conversion.Val((object)num6) + Conversion.Val((object)num7)), 2);
									DataGridView4.Rows[num].Cells[8].Value = "";
								}
								DataGridView4.Rows[num].Cells[10].Value = "P";
								num++;
							}
						}
						else
						{
							DataGridView4.Rows.Add();
							DataGridView4.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[0].Value);
							DataGridView4.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[1].Value);
							DataGridView4.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[2].Value);
							DataGridView4.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[3].Value);
							DataGridView4.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[4].Value);
							DataGridView4.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[5].Value);
							DataGridView4.Rows[num].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[12].Value);
							DataGridView4.Rows[num].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[13].Value);
							DataGridView4.Rows[num].Cells[6].Value = Conversion.Val((object)num6);
							DataGridView4.Rows[num].Cells[7].Value = Conversion.Val((object)num7);
							if (Conversion.Val((object)num6) + Conversion.Val((object)num7) >= 0.0)
							{
								DataGridView4.Rows[num].Cells[8].Value = Math.Round(Conversion.Val((object)num6) + Conversion.Val((object)num7), 2);
								DataGridView4.Rows[num].Cells[9].Value = "";
							}
							else
							{
								DataGridView4.Rows[num].Cells[9].Value = Math.Round(0.0 - (Conversion.Val((object)num6) + Conversion.Val((object)num7)), 2);
								DataGridView4.Rows[num].Cells[8].Value = "";
							}
							DataGridView4.Rows[num].Cells[10].Value = "P";
							num++;
						}
					}
					num9++;
				}
			}
			DataGridView4.Columns[6].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[7].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[8].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[9].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[6].ValueType = typeof(double);
			DataGridView4.Columns[7].ValueType = typeof(double);
			DataGridView4.Columns[8].ValueType = typeof(double);
			DataGridView4.Columns[9].ValueType = typeof(double);
			double num14 = 0.0;
			double num15 = 0.0;
			double num16 = 0.0;
			double num17 = 0.0;
			int num18 = DataGridView4.RowCount - 1;
			int num19 = 0;
			while (true)
			{
				int num20 = num19;
				num5 = num18;
				if (num20 > num5)
				{
					break;
				}
				num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[6].Value));
				num15 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[7].Value));
				num16 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[8].Value));
				num17 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num19].Cells[9].Value));
				num19++;
			}
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = "";
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = "Total :";
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[6].Value = num14;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[7].Value = num15;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[8].Value = num16;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[9].Value = num17;
			DataGridView4.Rows[num].Cells[10].Value = "N";
			int num21 = DataGridView4.RowCount - 1;
			int num22 = 0;
			while (true)
			{
				int num23 = num22;
				num5 = num21;
				if (num23 > num5)
				{
					break;
				}
				DataGridView5.Rows.Add();
				int num24 = 0;
				int num25;
				do
				{
					DataGridView5.Rows[num22].Cells[num24].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num22].Cells[num24].Value);
					num24++;
					num25 = num24;
					num5 = 14;
				}
				while (num25 <= num5);
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num22].Cells[10].Value, (object)"N", false))
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
				}
				num22++;
			}
			int num26 = 10;
			int num27;
			do
			{
				DataGridView5.Columns[num26].Visible = false;
				num26++;
				num27 = num26;
				num5 = 14;
			}
			while (num27 <= num5);
			DataGridView5.Columns[0].HeaderText = "Code1";
			DataGridView5.Columns[1].HeaderText = "Bldg.";
			DataGridView5.Columns[2].HeaderText = "Wing";
			DataGridView5.Columns[3].HeaderText = "Type";
			DataGridView5.Columns[4].HeaderText = "No";
			DataGridView5.Columns[5].HeaderText = "Name";
			DataGridView5.Columns[6].HeaderText = "Principal";
			DataGridView5.Columns[7].HeaderText = "Interest";
			DataGridView5.Columns[8].HeaderText = "Debit";
			DataGridView5.Columns[9].HeaderText = "Credit";
			DataGridView5.Columns[5].Width = 250;
			DataGridView5.Columns[6].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[7].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[8].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[9].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[6].ValueType = typeof(double);
			DataGridView5.Columns[7].ValueType = typeof(double);
			DataGridView5.Columns[8].ValueType = typeof(double);
			DataGridView5.Columns[9].ValueType = typeof(double);
			DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			if (Operators.CompareString(cmbListType.Text, "No", false) == 0)
			{
				DataGridView5.Columns[1].Visible = false;
				DataGridView5.Columns[2].Visible = false;
				DataGridView5.Columns[3].Visible = false;
				DataGridView5.Columns[4].Visible = false;
			}
			else
			{
				DataGridView5.Columns[1].Visible = true;
				DataGridView5.Columns[2].Visible = true;
				DataGridView5.Columns[3].Visible = true;
				DataGridView5.Columns[4].Visible = true;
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
			rb2.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			rb2.Focus();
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
			cmpColumnNo = 0;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 5;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 6;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 7;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 8;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 9;
		}
	}

	private void txtSearch_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbMonthlyBreak.Focus();
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 34;
		DataGridView5.Columns[0].HeaderText = "Code1";
		DataGridView5.Columns[1].HeaderText = "Bldg.";
		DataGridView5.Columns[2].HeaderText = "Wing";
		DataGridView5.Columns[3].HeaderText = "Type";
		DataGridView5.Columns[4].HeaderText = "No";
		DataGridView5.Columns[5].HeaderText = "Name";
		DataGridView5.Columns[6].HeaderText = "Principal";
		DataGridView5.Columns[7].HeaderText = "Interest";
		DataGridView5.Columns[8].HeaderText = "Debit";
		DataGridView5.Columns[9].HeaderText = "Credit";
		DataGridView5.Columns[0].Width = 80;
		DataGridView5.Columns[1].Width = 80;
		DataGridView5.Columns[2].Width = 80;
		DataGridView5.Columns[3].Width = 80;
		DataGridView5.Columns[4].Width = 80;
		DataGridView5.Columns[5].Width = 250;
		DataGridView5.Columns[6].Width = 100;
		DataGridView5.Columns[7].Width = 100;
		DataGridView5.Columns[8].Width = 100;
		DataGridView5.Columns[9].Width = 100;
		DataGridView5.Columns[0].Frozen = true;
		DataGridView5.Columns[6].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[7].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[8].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[9].DefaultCellStyle.Format = "N2";
		DataGridView5.Columns[6].ValueType = typeof(double);
		DataGridView5.Columns[7].ValueType = typeof(double);
		DataGridView5.Columns[8].ValueType = typeof(double);
		DataGridView5.Columns[9].ValueType = typeof(double);
		DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		checked
		{
			if (chkShowBifurcation.Checked)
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
					DataGridView5.Columns[num2 + 11].HeaderText = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					num2++;
				}
				int num5 = 0;
				int num6;
				do
				{
					DataGridView5.Columns[num5].Visible = true;
					num5++;
					num6 = num5;
					num4 = 33;
				}
				while (num6 <= num4);
				int num7 = DataGridView1.RowCount;
				while (true)
				{
					int num8 = num7;
					num4 = 20;
					if (num8 > num4)
					{
						break;
					}
					DataGridView5.Columns[num7 + 11].Visible = false;
					num7++;
				}
				DataGridView5.Columns[32].HeaderText = "Interest";
				DataGridView5.Columns[33].HeaderText = "Total";
			}
			else
			{
				int num9 = 10;
				int num10;
				int num4;
				do
				{
					DataGridView5.Columns[num9].Visible = false;
					num9++;
					num10 = num9;
					num4 = 33;
				}
				while (num10 <= num4);
			}
			if (Operators.CompareString(txtSearch.Text, "", false) == 0)
			{
				int num11 = DataGridView4.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num4 = num11;
					if (num13 <= num4)
					{
						DataGridView5.Rows.Add();
						int num14 = 0;
						int num15;
						do
						{
							DataGridView5.Rows[num12].Cells[num14].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[num14].Value);
							num14++;
							num15 = num14;
							num4 = 33;
						}
						while (num15 <= num4);
						num12++;
						continue;
					}
					break;
				}
				return;
			}
			int num16 = 0;
			int num17 = DataGridView4.RowCount - 1;
			int num18 = 0;
			while (true)
			{
				int num19 = num18;
				int num4 = num17;
				if (num19 > num4)
				{
					break;
				}
				if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView4.Rows[num18].Cells[cmpColumnNo].Value.ToString().Trim(), 1, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
				{
					DataGridView5.Rows.Add();
					int num20 = 0;
					int num21;
					do
					{
						DataGridView5.Rows[num16].Cells[num20].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[num20].Value);
						num20++;
						num21 = num20;
						num4 = 33;
					}
					while (num21 <= num4);
					num16++;
				}
				num18++;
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
		if (!Versioned.IsNumeric((object)txtNoFrom.Text))
		{
			txtNoFrom.Focus();
		}
	}

	private void txtNoTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbZero.Focus();
		}
	}

	private void txtNoTo_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtNoTo.Text))
		{
			txtNoTo.Focus();
		}
	}

	private void rb1_Click(object sender, EventArgs e)
	{
		mtxtDateTo.Enabled = false;
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		mtxtDateTo.Enabled = true;
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbMonthlyBreak.Text, "Excel Export", false) == 0)
		{
			GetExport();
		}
		else
		{
			PrintBOAmos();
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

	private void rb2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateTo.Focus();
		}
	}

	private void rb1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNoFrom.Focus();
		}
	}

	private void cmbZero_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbListType.Focus();
		}
	}

	private void cmbListType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				btnPrint.Focus();
			}
			else
			{
				chkShowBifurcation.Focus();
			}
		}
	}

	private void cmbMonthlyBreak_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrintRegister.Focus();
		}
	}

	public DataSet GetFillGridBifurcation()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		double[] array = new double[24];
		Constant.dateRangeto = mtxtDateTo.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		OleDbDataAdapter oleDbDataAdapter = default(OleDbDataAdapter);
		if (Operators.CompareString(cmbListType.Text, "No", false) == 0)
		{
			if (rb1.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Op_Prin, SocMember.Op_Int, SocMember.SocAccountMainId, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN RctBif ON SocAccountMain.SocAccountMainId = RctBif.MemId WHERE (((SocMember.MemCode)>='" + lblMemCodeFrom.Text + "' And (SocMember.MemCode)<='" + lblMemCodeTo.Text + "') AND ((RctBif.Tran_Type)='(Opening)')) ORDER BY SocMember.MemCode", oleDbConnection);
			}
			if (rb2.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, Sum(RctBif.BTotal-RctBif.BAmt22) AS SumOfBTotal1, Sum(RctBif.BAmt22) AS SumOfBAmt221, SocMember.SocAccountMainId, Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif INNER JOIN SocMember ON RctBif.MemId = SocMember.SocAccountMainId WHERE(((RctBif.Tran_Date) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.SocAccountMainId HAVING(((SocMember.MemCode) >= '" + lblMemCodeFrom.Text + "' And (SocMember.MemCode) <= '" + lblMemCodeTo.Text + "')) ORDER BY SocMember.MemCode", oleDbConnection);
			}
		}
		else
		{
			if (rb1.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.Op_Prin, SocMember.Op_Int, SocMember.SocAccountMainId, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN RctBif ON SocAccountMain.SocAccountMainId = RctBif.MemId WHERE (((SocMember.MemCode)>='" + lblMemCodeFrom.Text + "' And (SocMember.MemCode)<='" + lblMemCodeTo.Text + "') AND ((RctBif.Tran_Type)='(Opening)')) ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", oleDbConnection);
			}
			if (rb2.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, Sum(RctBif.BTotal-RctBif.BAmt22) AS SumOfBTotal1, Sum(RctBif.BAmt22) AS SumOfBAmt221, SocMember.SocAccountMainId, Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif INNER JOIN SocMember ON RctBif.MemId = SocMember.SocAccountMainId WHERE(((RctBif.Tran_Date) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.SocAccountMainId HAVING(((SocMember.MemCode) >= '" + lblMemCodeFrom.Text + "' And (SocMember.MemCode) <= '" + lblMemCodeTo.Text + "')) ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", oleDbConnection);
			}
		}
		System.Data.DataTable dataTable = new System.Data.DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocInfo");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
		System.Data.DataTable dataTable3 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView1.DataSource = dataTable3;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.ColumnCount = 34;
		DataGridView4.RowCount = 0;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.ColumnCount = 34;
		DataGridView5.RowCount = 0;
		int num = 0;
		checked
		{
			int num2 = DataGridView2.RowCount - 1;
			int num3 = 0;
			int num5;
			while (true)
			{
				int num4 = num3;
				num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) >= Conversions.ToDouble(txtNoFrom.Text)) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) <= Conversions.ToDouble(txtNoTo.Text)))
				{
					if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
					{
						int num6 = 0;
						int num7 = 0;
						int num8;
						do
						{
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[num7 + 12].Value)) != 0.0)
							{
								num6 = 1;
							}
							num7++;
							num8 = num7;
							num5 = 21;
						}
						while (num8 <= num5);
						if (num6 == 1)
						{
							DataGridView4.Rows.Add();
							DataGridView4.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[0].Value);
							DataGridView4.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[1].Value);
							DataGridView4.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[2].Value);
							DataGridView4.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[3].Value);
							DataGridView4.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[4].Value);
							DataGridView4.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[5].Value);
							DataGridView4.Rows[num].Cells[6].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)), 2);
							DataGridView4.Rows[num].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) >= 0.0)
							{
								DataGridView4.Rows[num].Cells[8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
								DataGridView4.Rows[num].Cells[9].Value = "";
							}
							else
							{
								DataGridView4.Rows[num].Cells[9].Value = Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value))), 2);
								DataGridView4.Rows[num].Cells[8].Value = "";
							}
							DataGridView4.Rows[num].Cells[10].Value = "P";
							int num9 = 0;
							int num10;
							do
							{
								DataGridView4.Rows[num].Cells[num9 + 11].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[num9 + 12].Value)), 2);
								num9++;
								num10 = num9;
								num5 = 22;
							}
							while (num10 <= num5);
							num++;
							num6 = 0;
						}
					}
					else
					{
						DataGridView4.Rows.Add();
						DataGridView4.Rows[num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[0].Value);
						DataGridView4.Rows[num].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[1].Value);
						DataGridView4.Rows[num].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[2].Value);
						DataGridView4.Rows[num].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[3].Value);
						DataGridView4.Rows[num].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[4].Value);
						DataGridView4.Rows[num].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[5].Value);
						DataGridView4.Rows[num].Cells[6].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)), 2);
						DataGridView4.Rows[num].Cells[7].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)) >= 0.0)
						{
							DataGridView4.Rows[num].Cells[8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)), 2);
							DataGridView4.Rows[num].Cells[9].Value = "";
						}
						else
						{
							DataGridView4.Rows[num].Cells[9].Value = 0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[9].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[10].Value)));
							DataGridView4.Rows[num].Cells[8].Value = "";
						}
						DataGridView4.Rows[num].Cells[10].Value = "P";
						int num11 = 0;
						int num12;
						do
						{
							DataGridView4.Rows[num].Cells[num11 + 11].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num3].Cells[num11 + 12].Value)), 2);
							num11++;
							num12 = num11;
							num5 = 22;
						}
						while (num12 <= num5);
						num++;
					}
				}
				num3++;
			}
			DataGridView4.Columns[6].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[7].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[8].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[9].DefaultCellStyle.Format = "N2";
			DataGridView4.Columns[6].ValueType = typeof(double);
			DataGridView4.Columns[7].ValueType = typeof(double);
			DataGridView4.Columns[8].ValueType = typeof(double);
			DataGridView4.Columns[9].ValueType = typeof(double);
			double num13 = 0.0;
			double num14 = 0.0;
			double num15 = 0.0;
			double num16 = 0.0;
			int num17 = 0;
			int num18;
			do
			{
				array[num17] = Conversions.ToDouble("0");
				num17++;
				num18 = num17;
				num5 = 22;
			}
			while (num18 <= num5);
			int num19 = DataGridView4.RowCount - 1;
			int num20 = 0;
			while (true)
			{
				int num21 = num20;
				num5 = num19;
				if (num21 > num5)
				{
					break;
				}
				num13 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[6].Value));
				num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[7].Value));
				num15 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[8].Value));
				num16 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[9].Value));
				int num22 = 0;
				int num23;
				do
				{
					array[num22] += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[num22 + 11].Value));
					num22++;
					num23 = num22;
					num5 = 22;
				}
				while (num23 <= num5);
				num20++;
			}
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = "";
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = "Total :";
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[6].Value = num13;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[7].Value = num14;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[8].Value = num15;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[9].Value = num16;
			DataGridView4.Rows[num].Cells[10].Value = "N";
			int num24 = 0;
			int num25;
			do
			{
				DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[num24 + 11].Value = array[num24];
				num24++;
				num25 = num24;
				num5 = 22;
			}
			while (num25 <= num5);
			int num26 = DataGridView4.RowCount - 1;
			int num27 = 0;
			while (true)
			{
				int num28 = num27;
				num5 = num26;
				if (num28 > num5)
				{
					break;
				}
				DataGridView5.Rows.Add();
				int num29 = 0;
				int num30;
				do
				{
					DataGridView5.Rows[num27].Cells[num29].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num27].Cells[num29].Value);
					num29++;
					num30 = num29;
					num5 = 33;
				}
				while (num30 <= num5);
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num27].Cells[10].Value, (object)"N", false))
				{
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView5.Rows[DataGridView5.RowCount - 1].DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9f, FontStyle.Bold);
				}
				num27++;
			}
			DataGridView5.Columns[0].HeaderText = "Code1";
			DataGridView5.Columns[1].HeaderText = "Bldg.";
			DataGridView5.Columns[2].HeaderText = "Wing";
			DataGridView5.Columns[3].HeaderText = "Type";
			DataGridView5.Columns[4].HeaderText = "No";
			DataGridView5.Columns[5].HeaderText = "Name";
			DataGridView5.Columns[6].HeaderText = "Principal";
			DataGridView5.Columns[7].HeaderText = "Interest";
			DataGridView5.Columns[8].HeaderText = "Debit";
			DataGridView5.Columns[9].HeaderText = "Credit";
			DataGridView5.Columns[5].Width = 250;
			DataGridView5.Columns[6].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[7].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[8].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[9].DefaultCellStyle.Format = "N2";
			DataGridView5.Columns[6].ValueType = typeof(double);
			DataGridView5.Columns[7].ValueType = typeof(double);
			DataGridView5.Columns[8].ValueType = typeof(double);
			DataGridView5.Columns[9].ValueType = typeof(double);
			DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			int num31 = DataGridView1.RowCount - 1;
			int num32 = 0;
			while (true)
			{
				int num33 = num32;
				num5 = num31;
				if (num33 > num5)
				{
					break;
				}
				DataGridView5.Columns[num32 + 11].HeaderText = Conversions.ToString(DataGridView1.Rows[num32].Cells[3].Value);
				num32++;
			}
			int num34 = 0;
			int num35;
			do
			{
				DataGridView5.Columns[num34].Visible = true;
				num34++;
				num35 = num34;
				num5 = 33;
			}
			while (num35 <= num5);
			int num36 = DataGridView1.RowCount;
			while (true)
			{
				int num37 = num36;
				num5 = 20;
				if (num37 > num5)
				{
					break;
				}
				DataGridView5.Columns[num36 + 11].Visible = false;
				num36++;
			}
			DataGridView5.Columns[32].HeaderText = "Interest";
			DataGridView5.Columns[33].HeaderText = "Total";
			if (Operators.CompareString(cmbListType.Text, "No", false) == 0)
			{
				DataGridView5.Columns[1].Visible = false;
				DataGridView5.Columns[2].Visible = false;
				DataGridView5.Columns[3].Visible = false;
				DataGridView5.Columns[4].Visible = false;
			}
			else
			{
				DataGridView5.Columns[1].Visible = true;
				DataGridView5.Columns[2].Visible = true;
				DataGridView5.Columns[3].Visible = true;
				DataGridView5.Columns[4].Visible = true;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void chkShowBifurcation_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	public DataSet GetExport()
	{
		//IL_1408: Unknown result type (might be due to invalid IL or missing references)
		//IL_142b: Unknown result type (might be due to invalid IL or missing references)
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 50;
		DataGridView7.Rows.Add();
		DataGridView7.Rows[0].Cells[0].Value = Constant.societyname;
		DataGridView7.Rows.Add();
		if (rb1.Checked)
		{
			DataGridView7.Rows[1].Cells[0].Value = "Member's Opening Balance ";
		}
		if (rb2.Checked)
		{
			DataGridView7.Rows[1].Cells[0].Value = "Member's Balance As on " + mtxtDateTo.Text.ToString();
		}
		DataGridView7.Rows.Add();
		checked
		{
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[0].Value = "Code1";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[1].Value = "Bldg.";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[2].Value = "Wing";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[3].Value = "Type";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[4].Value = "No";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[5].Value = "Name";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[6].Value = "Principal";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[7].Value = "Interest";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[8].Value = "Debit";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[9].Value = "Credit";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[10].Value = "Flag";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[11].Value = "Contact 1";
			DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[12].Value = "Contact 2";
			int num = DataGridView4.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView7.Rows.Add();
				int num5 = 0;
				int num6;
				do
				{
					DataGridView7.Rows[DataGridView7.RowCount - 1].Cells[num5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[num5].Value);
					num5++;
					num6 = num5;
					num4 = 12;
				}
				while (num6 <= num4);
				num2++;
			}
			short num7 = 0;
			num7 = (short)(DataGridView4.RowCount + 2);
			Cursor.Current = Cursors.WaitCursor;
			Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
			try
			{
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				application.Visible = true;
				short num11 = (short)(DataGridView7.RowCount - 1);
				short num12 = (short)(DataGridView7.Columns.Count - 1);
				Worksheet worksheet2 = worksheet;
				worksheet2.Cells.Select();
				worksheet2.Cells.Delete(Missing.Value);
				short num13 = num11;
				short num14 = 0;
				while (true)
				{
					short num15 = num14;
					short num16 = num13;
					if (num15 > num16)
					{
						break;
					}
					short num17 = num12;
					short num18 = 0;
					while (true)
					{
						short num19 = num18;
						num16 = num17;
						if (num19 > num16)
						{
							break;
						}
						if (num18 == 0)
						{
							NewLateBinding.LateSetComplex(worksheet2.Cells[num14 + 1, num18 + 1], (Type)null, "value", new object[1] { Operators.ConcatenateObject((object)"'", DataGridView7.Rows[num14].Cells[num18].Value) }, (string[])null, (Type[])null, false, true);
						}
						else
						{
							if (unchecked(num14 > 2 && (num18 == 11 || num18 == 12)))
							{
								NewLateBinding.LateSetComplex(worksheet2.Cells[num14 + 1, num18 + 1], (Type)null, "value", new object[1] { Operators.ConcatenateObject((object)"'", DataGridView7.Rows[num14].Cells[num18].Value) }, (string[])null, (Type[])null, false, true);
							}
							else
							{
								NewLateBinding.LateSetComplex(worksheet2.Cells[num14 + 1, num18 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num14].Cells[num18].Value) }, (string[])null, (Type[])null, false, true);
							}
							if (num18 == 8)
							{
								num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num14].Cells[num18].Value));
							}
							if (num18 == 9)
							{
								num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num14].Cells[num18].Value));
							}
						}
						num18 = (short)unchecked(num18 + 1);
					}
					num14 = (short)unchecked(num14 + 1);
				}
				num8 = Math.Round(num9 / 2.0, 2) - Math.Round(num10 / 2.0, 2);
				NewLateBinding.LateSetComplex(worksheet2.Cells[num11 + 2, 6], (Type)null, "value", new object[1] { "Grand Total :" }, (string[])null, (Type[])null, false, true);
				if (num8 < 0.0)
				{
					NewLateBinding.LateSetComplex(worksheet2.Cells[num11 + 2, 10], (Type)null, "value", new object[1] { Math.Abs(num8) }, (string[])null, (Type[])null, false, true);
				}
				else
				{
					NewLateBinding.LateSetComplex(worksheet2.Cells[num11 + 2, 9], (Type)null, "value", new object[1] { num8 }, (string[])null, (Type[])null, false, true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num7 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num11 + 1, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows[num11 + 2, Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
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
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 30 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 7], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 8], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 9], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 10], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 11], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 12], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 13], (Type)null, "ColumnWidth", new object[1] { 15 }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView4.RowCount + 2, 7])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView4.RowCount + 2, 8])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView4.RowCount + 2, 9])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 7]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView4.RowCount + 2, 10])).NumberFormat = "###,##0.00";
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["K:K", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
				worksheet2 = null;
				Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border.LineStyle = XlLineStyle.xlContinuous;
				border.Weight = XlBorderWeight.xlThin;
				border = null;
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num7 + 2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num7 + 1, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, 13])).Borders[XlBordersIndex.xlEdgeTop];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				Border border5 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 1, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border5.LineStyle = XlLineStyle.xlContinuous;
				border5.Weight = XlBorderWeight.xlThin;
				border5 = null;
				Border border6 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 2, 13])).Borders[XlBordersIndex.xlEdgeTop];
				border6.LineStyle = XlLineStyle.xlContinuous;
				border6.Weight = XlBorderWeight.xlThin;
				border6 = null;
				Border border7 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 2, 13])).Borders[XlBordersIndex.xlEdgeBottom];
				border7.LineStyle = XlLineStyle.xlContinuous;
				border7.Weight = XlBorderWeight.xlThin;
				border7 = null;
				Border border8 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 2, 13])).Borders[XlBordersIndex.xlEdgeLeft];
				border8.LineStyle = XlLineStyle.xlContinuous;
				border8.Weight = XlBorderWeight.xlThin;
				border8 = null;
				Border border9 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num11 + 2, 13])).Borders[XlBordersIndex.xlEdgeRight];
				border9.LineStyle = XlLineStyle.xlContinuous;
				border9.Weight = XlBorderWeight.xlThin;
				border9 = null;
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

	public DataSet PrintBOAmos()
	{
		//IL_0f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb4: Expected O, but got Unknown
		//IL_0eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Expected O, but got Unknown
		checked
		{
			if (Operators.CompareString(lblBOA.Text, "BOA", false) == 0)
			{
				rb2.Checked = true;
				mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
				lblMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
				lblMemNameFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[14].Value);
				lblMemIdFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[0].Value);
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
				lblMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
				lblMemNameTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[14].Value);
				lblMemIdTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[0].Value);
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
				if (chkShowBifurcation.Checked)
				{
					cmbMonthlyBreak.Visible = false;
					GetFillGridBifurcation();
				}
				else
				{
					cmbMonthlyBreak.Visible = true;
					GetFillGrid();
				}
				grpPrint.Visible = true;
				grpSearch.Visible = true;
				grpShowReport.Enabled = false;
				if (chkShowBifurcation.Checked)
				{
					cmbMonthlyBreak.Enabled = false;
				}
				else
				{
					cmbMonthlyBreak.Enabled = true;
				}
			}
			int num = 0;
			int num2;
			int num3;
			do
			{
				DataGridView4.Columns[num].Name = "C" + (num + 1).ToString().Trim();
				num++;
				num2 = num;
				num3 = 33;
			}
			while (num2 <= num3);
			System.Data.DataTable dataTable = new System.Data.DataTable();
			System.Data.DataTable dataTable2 = dataTable;
			int num4 = 1;
			int num5;
			do
			{
				if (chkShowBifurcation.Checked)
				{
					dataTable2.Columns.Add("C" + (num4 + 1).ToString().Trim());
				}
				else
				{
					dataTable2.Columns.Add("C" + num4.ToString().Trim());
				}
				num4++;
				num5 = num4;
				num3 = 34;
			}
			while (num5 <= num3);
			dataTable2 = null;
			if (chkShowBifurcation.Checked)
			{
				int num6 = DataGridView4.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					num3 = num6;
					if (num8 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num7].Cells[10].Value, (object)"N", false))
					{
						int num9 = 0;
						int num10;
						do
						{
							DataGridView4.Rows[num7].Cells[num9 + 11].Value = "0";
							num9++;
							num10 = num9;
							num3 = 22;
						}
						while (num10 <= num3);
					}
					num7++;
				}
			}
			foreach (DataGridViewRow item in (IEnumerable)DataGridView4.Rows)
			{
				dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value));
			}
			if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) != 0)
			{
				cmbContact.Text = "NO";
			}
			ReportDocument val = default(ReportDocument);
			if (!chkShowBifurcation.Checked)
			{
				if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) == 0)
				{
					val = (ReportDocument)(object)new CReportMemberOsListNew();
				}
				if (Operators.CompareString(cmbMonthlyBreak.Text, "Detail", false) == 0)
				{
					val = (ReportDocument)(object)new CReportMemberOsListDetailNew();
				}
				if (Operators.CompareString(cmbMonthlyBreak.Text, "O/s Letter", false) == 0)
				{
					val = (ReportDocument)(object)new CReportMemberOsLetterNew();
				}
			}
			else
			{
				if (DataGridView1.RowCount <= 14)
				{
					val = (ReportDocument)(object)new CReportMemberOSList14head();
				}
				if (DataGridView1.RowCount > 14)
				{
					val = (ReportDocument)(object)new CReportMemberOsList21head();
				}
			}
			string text = default(string);
			if (rb1.Checked)
			{
				text = "Member's Opening Balance ";
			}
			if (rb2.Checked)
			{
				text = "Member's Balance As on ";
			}
			val.SetDataSource(dataTable);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			if (Operators.CompareString(cmbMonthlyBreak.Text, "O/s Letter", false) != 0)
			{
				val.SetParameterValue("TitleLine1", (object)text);
			}
			if (Operators.CompareString(cmbMonthlyBreak.Text, "O/s Letter", false) == 0)
			{
				val.SetParameterValue("t1", (object)DataGridView6.Rows[0].Cells[2].Value.ToString().Trim());
				val.SetParameterValue("t2", (object)DataGridView6.Rows[0].Cells[18].Value.ToString().Trim());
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
				val.SetParameterValue("t5", (object)DataGridView6.Rows[0].Cells[11].Value.ToString().Trim());
			}
			if (rb1.Checked)
			{
				val.SetParameterValue("PeriodDateTo", (object)"");
			}
			if (rb2.Checked)
			{
				val.SetParameterValue("PeriodDateTo", (object)mtxtDateTo.Text);
			}
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("ListType", (object)cmbListType.Text);
			val.SetParameterValue("ShowLine", (object)ChkShowLine.Checked.ToString());
			if (Operators.CompareString(cmbMonthlyBreak.Text, "Summary", false) == 0)
			{
				val.SetParameterValue("ShowContact", (object)cmbContact.Text.Trim());
			}
			if (chkShowBifurcation.Checked)
			{
				val.SetParameterValue("PeriodDateFrom", (object)"");
				val.SetParameterValue("PNarration", (object)"No");
				int num11 = 1;
				int num12;
				do
				{
					val.SetParameterValue("H" + num11.ToString().Trim() + "", (object)"");
					val.SetParameterValue("H" + Conversion.Val((object)num11).ToString().Trim() + "", (object)DataGridView5.Columns[num11 + 10].HeaderText);
					num11++;
					num12 = num11;
					num3 = 23;
				}
				while (num12 <= num3);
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
