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
public class frmReportMemberReceiptPrint : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("btnPdfFile")]
	private Button _btnPdfFile;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbIndexType")]
	private ComboBox _cmbIndexType;

	[AccessedThroughProperty("lblReportType")]
	private Label _lblReportType;

	[AccessedThroughProperty("chkShowBifrucation")]
	private CheckBox _chkShowBifrucation;

	[AccessedThroughProperty("chkDouble")]
	private CheckBox _chkDouble;

	[AccessedThroughProperty("grpBifurcation")]
	private GroupBox _grpBifurcation;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("chkServiceTax")]
	private CheckBox _chkServiceTax;

	[AccessedThroughProperty("chkPANNo")]
	private CheckBox _chkPANNo;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("rb23")]
	private RadioButton _rb23;

	[AccessedThroughProperty("rb22")]
	private RadioButton _rb22;

	[AccessedThroughProperty("rb21")]
	private RadioButton _rb21;

	[AccessedThroughProperty("chksplformat")]
	private CheckBox _chksplformat;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("cmbNewPage")]
	private ComboBox _cmbNewPage;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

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
			KeyEventHandler value2 = cmbType_KeyDown;
			if (_cmbType != null)
			{
				_cmbType.KeyDown -= value2;
			}
			_cmbType = value;
			if (_cmbType != null)
			{
				_cmbType.KeyDown += value2;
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
			EventHandler value2 = mtxtDateFrom_GotFocus;
			EventHandler value3 = mtxtDateFrom_Validated;
			KeyEventHandler value4 = mtxtDateFrom_KeyDown;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.GotFocus -= value2;
				_mtxtDateFrom.Validated -= value3;
				_mtxtDateFrom.KeyDown -= value4;
			}
			_mtxtDateFrom = value;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.GotFocus += value2;
				_mtxtDateFrom.Validated += value3;
				_mtxtDateFrom.KeyDown += value4;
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

	internal virtual ComboBox cmbIndexType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbIndexType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbIndexType = value;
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

	internal virtual GroupBox grpBifurcation
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBifurcation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBifurcation = value;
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
			EventHandler value2 = rb2_CheckedChanged;
			if (_rb2 != null)
			{
				_rb2.CheckedChanged -= value2;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.CheckedChanged += value2;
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
			EventHandler value2 = rb1_CheckedChanged;
			if (_rb1 != null)
			{
				_rb1.CheckedChanged -= value2;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.CheckedChanged += value2;
			}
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

	internal virtual CheckBox chksplformat
	{
		[DebuggerNonUserCode]
		get
		{
			return _chksplformat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chksplformat = value;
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

	[DebuggerNonUserCode]
	public frmReportMemberReceiptPrint()
	{
		base.KeyDown += frmReportMemberReceiptPrint_KeyDown;
		base.Load += frmReportMemberReceiptPrint_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemberReceiptPrint));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.lblType = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.lblReportType = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.grpBifurcation = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.chkServiceTax = new System.Windows.Forms.CheckBox();
		this.chkShowBifrucation = new System.Windows.Forms.CheckBox();
		this.chkDouble = new System.Windows.Forms.CheckBox();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.chkPANNo = new System.Windows.Forms.CheckBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnPdfFile = new System.Windows.Forms.Button();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbIndexType = new System.Windows.Forms.ComboBox();
		this.rb23 = new System.Windows.Forms.RadioButton();
		this.rb22 = new System.Windows.Forms.RadioButton();
		this.rb21 = new System.Windows.Forms.RadioButton();
		this.chksplformat = new System.Windows.Forms.CheckBox();
		this.cmbNewPage = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpBifurcation.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(6, 14);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 19);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 1;
		this.DataGridView1.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 39);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 16);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		this.DataGridView2.TabStop = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 61);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 20);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 3;
		this.DataGridView3.TabStop = false;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(50, 292);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 19;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(3, 84);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblType.TabIndex = 11;
		this.lblType.Text = "Label1";
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.lblReportType);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.grpBifurcation);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(0, 181);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(30, 123);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 12;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView7;
		location = new System.Drawing.Point(10, 24);
		dataGridView7.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView7;
		size = new System.Drawing.Size(10, 20);
		dataGridView8.Size = size;
		this.DataGridView7.TabIndex = 15;
		this.DataGridView7.TabStop = false;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView6;
		location = new System.Drawing.Point(18, 59);
		dataGridView9.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView6;
		size = new System.Drawing.Size(10, 20);
		dataGridView10.Size = size;
		this.DataGridView6.TabIndex = 14;
		this.DataGridView6.TabStop = false;
		this.lblReportType.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblReportType;
		location = new System.Drawing.Point(13, 104);
		label3.Location = location;
		this.lblReportType.Name = "lblReportType";
		System.Windows.Forms.Label label4 = this.lblReportType;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblReportType.TabIndex = 13;
		this.lblReportType.Text = "0";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView5;
		location = new System.Drawing.Point(10, 51);
		dataGridView11.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView5;
		size = new System.Drawing.Size(10, 20);
		dataGridView12.Size = size;
		this.DataGridView5.TabIndex = 13;
		this.DataGridView5.TabStop = false;
		this.grpBifurcation.Controls.Add(this.rb2);
		this.grpBifurcation.Controls.Add(this.rb1);
		this.grpBifurcation.Controls.Add(this.chkServiceTax);
		this.grpBifurcation.Controls.Add(this.chkShowBifrucation);
		this.grpBifurcation.Controls.Add(this.chkDouble);
		this.grpBifurcation.Controls.Add(this.cmbZero);
		this.grpBifurcation.Controls.Add(this.chkPANNo);
		this.grpBifurcation.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBifurcation;
		location = new System.Drawing.Point(8, 37);
		groupBox3.Location = location;
		this.grpBifurcation.Name = "grpBifurcation";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBifurcation;
		size = new System.Drawing.Size(16, 27);
		groupBox4.Size = size;
		this.grpBifurcation.TabIndex = 13;
		this.grpBifurcation.TabStop = false;
		this.rb2.AutoSize = true;
		this.rb2.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton = this.rb2;
		location = new System.Drawing.Point(85, 34);
		radioButton.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton2 = this.rb2;
		size = new System.Drawing.Size(69, 17);
		radioButton2.Size = size;
		this.rb2.TabIndex = 47;
		this.rb2.TabStop = true;
		this.rb2.Text = "Full Page";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		this.rb1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton3 = this.rb1;
		location = new System.Drawing.Point(5, 32);
		radioButton3.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton4 = this.rb1;
		size = new System.Drawing.Size(72, 17);
		radioButton4.Size = size;
		this.rb1.TabIndex = 46;
		this.rb1.TabStop = true;
		this.rb1.Text = "Half Page";
		this.rb1.UseVisualStyleBackColor = true;
		this.chkServiceTax.AutoSize = true;
		this.chkServiceTax.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkServiceTax;
		location = new System.Drawing.Point(170, 56);
		checkBox.Location = location;
		this.chkServiceTax.Name = "chkServiceTax";
		System.Windows.Forms.CheckBox checkBox2 = this.chkServiceTax;
		size = new System.Drawing.Size(77, 17);
		checkBox2.Size = size;
		this.chkServiceTax.TabIndex = 17;
		this.chkServiceTax.Text = "S.TAX No.";
		this.chkServiceTax.UseVisualStyleBackColor = true;
		this.chkShowBifrucation.AutoSize = true;
		this.chkShowBifrucation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowBifrucation;
		location = new System.Drawing.Point(5, 13);
		checkBox3.Location = location;
		this.chkShowBifrucation.Name = "chkShowBifrucation";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowBifrucation;
		size = new System.Drawing.Size(106, 17);
		checkBox4.Size = size;
		this.chkShowBifrucation.TabIndex = 14;
		this.chkShowBifrucation.Text = "Show Bifurcation";
		this.chkShowBifrucation.UseVisualStyleBackColor = true;
		this.chkDouble.AutoSize = true;
		this.chkDouble.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkDouble;
		location = new System.Drawing.Point(163, 38);
		checkBox5.Location = location;
		this.chkDouble.Name = "chkDouble";
		System.Windows.Forms.CheckBox checkBox6 = this.chkDouble;
		size = new System.Drawing.Size(84, 17);
		checkBox6.Size = size;
		this.chkDouble.TabIndex = 18;
		this.chkDouble.Text = "Double Print";
		this.chkDouble.UseVisualStyleBackColor = true;
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbZero;
		location = new System.Drawing.Point(180, 11);
		comboBox.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbZero;
		size = new System.Drawing.Size(67, 21);
		comboBox2.Size = size;
		this.cmbZero.TabIndex = 15;
		this.cmbZero.Text = "Yes";
		this.chkPANNo.AutoSize = true;
		this.chkPANNo.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkPANNo;
		location = new System.Drawing.Point(5, 52);
		checkBox7.Location = location;
		this.chkPANNo.Name = "chkPANNo";
		System.Windows.Forms.CheckBox checkBox8 = this.chkPANNo;
		size = new System.Drawing.Size(68, 17);
		checkBox8.Size = size;
		this.chkPANNo.TabIndex = 16;
		this.chkPANNo.Text = "PAN No.";
		this.chkPANNo.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(117, 14);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(58, 13);
		label6.Size = size;
		this.Label5.TabIndex = 45;
		this.Label5.Text = "Blank A/c.";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView4;
		location = new System.Drawing.Point(6, 90);
		dataGridView13.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView4;
		size = new System.Drawing.Size(10, 20);
		dataGridView14.Size = size;
		this.DataGridView4.TabIndex = 12;
		this.DataGridView4.TabStop = false;
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbType;
		location = new System.Drawing.Point(178, 178);
		comboBox3.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbType;
		size = new System.Drawing.Size(90, 21);
		comboBox4.Size = size;
		this.cmbType.TabIndex = 11;
		this.cmbType.Text = "No";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(41, 181);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(112, 13);
		label8.Size = size;
		this.Label1.TabIndex = 14;
		this.Label1.Text = "Print Bldg/Wing Detail";
		System.Windows.Forms.Button button3 = this.btnPdfFile;
		location = new System.Drawing.Point(168, 292);
		button3.Location = location;
		this.btnPdfFile.Name = "btnPdfFile";
		System.Windows.Forms.Button button4 = this.btnPdfFile;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnPdfFile.TabIndex = 20;
		this.btnPdfFile.Text = "Create P&df file";
		this.btnPdfFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(0, 337);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(318, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 21;
		this.GroupBox5.Controls.Add(this.txtNoTo);
		this.GroupBox5.Controls.Add(this.txtNoFrom);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(26, 18);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(253, 45);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "No. Range";
		System.Windows.Forms.TextBox textBox = this.txtNoTo;
		location = new System.Drawing.Point(165, 16);
		textBox.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox2 = this.txtNoTo;
		size = new System.Drawing.Size(78, 20);
		textBox2.Size = size;
		this.txtNoTo.TabIndex = 2;
		this.txtNoTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox3 = this.txtNoFrom;
		location = new System.Drawing.Point(49, 16);
		textBox3.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox4.Size = size;
		this.txtNoFrom.TabIndex = 1;
		this.txtNoFrom.Text = "1";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label11;
		location = new System.Drawing.Point(139, 19);
		label9.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label10 = this.Label11;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label11.TabIndex = 43;
		this.Label11.Text = "To";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label12;
		location = new System.Drawing.Point(13, 19);
		label11.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label12 = this.Label12;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.Label12.TabIndex = 42;
		this.Label12.Text = "From";
		this.grpDateRange.Controls.Add(this.mtxtDateFrom);
		this.grpDateRange.Controls.Add(this.mtxtDateTo);
		this.grpDateRange.Controls.Add(this.Label13);
		this.grpDateRange.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox7 = this.grpDateRange;
		location = new System.Drawing.Point(26, 73);
		groupBox7.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox8 = this.grpDateRange;
		size = new System.Drawing.Size(253, 45);
		groupBox8.Size = size;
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
		location = new System.Drawing.Point(165, 14);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 5;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label13;
		location = new System.Drawing.Point(139, 19);
		label13.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label14 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label14.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "To";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label14;
		location = new System.Drawing.Point(13, 19);
		label15.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label16 = this.Label14;
		size = new System.Drawing.Size(30, 13);
		label16.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "From";
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.btnListTo);
		this.GroupBox1.Controls.Add(this.txtMemCodeTo);
		this.GroupBox1.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(26, 123);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(253, 51);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 6;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(135, 25);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label18.Size = size;
		this.Label2.TabIndex = 97;
		this.Label2.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(44, 20);
		textBox5.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(70, 20);
		textBox6.Size = size;
		this.txtMemCodeFrom.TabIndex = 7;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.Label3;
		location = new System.Drawing.Point(10, 25);
		label19.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label20 = this.Label3;
		size = new System.Drawing.Size(30, 13);
		label20.Size = size;
		this.Label3.TabIndex = 96;
		this.Label3.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListTo;
		location = new System.Drawing.Point(230, 21);
		button5.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button6 = this.btnListTo;
		size = new System.Drawing.Size(23, 21);
		button6.Size = size;
		this.btnListTo.TabIndex = 10;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtMemCodeTo;
		location = new System.Drawing.Point(161, 22);
		textBox7.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox8 = this.txtMemCodeTo;
		size = new System.Drawing.Size(70, 20);
		textBox8.Size = size;
		this.txtMemCodeTo.TabIndex = 9;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListFrom;
		location = new System.Drawing.Point(112, 19);
		button7.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button8 = this.btnListFrom;
		size = new System.Drawing.Size(23, 21);
		button8.Size = size;
		this.btnListFrom.TabIndex = 8;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(119, 294);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(41, 202);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(48, 13);
		label22.Size = size;
		this.Label4.TabIndex = 85;
		this.Label4.Text = "Index By";
		this.cmbIndexType.FormattingEnabled = true;
		this.cmbIndexType.Items.AddRange(new object[2] { "Numberwise", "Flatwise" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbIndexType;
		location = new System.Drawing.Point(178, 199);
		comboBox5.Location = location;
		this.cmbIndexType.Name = "cmbIndexType";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbIndexType;
		size = new System.Drawing.Size(90, 21);
		comboBox6.Size = size;
		this.cmbIndexType.TabIndex = 12;
		this.cmbIndexType.Text = "Numberwise";
		this.rb23.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb23;
		location = new System.Drawing.Point(178, 259);
		radioButton5.Location = location;
		this.rb23.Name = "rb23";
		System.Windows.Forms.RadioButton radioButton6 = this.rb23;
		size = new System.Drawing.Size(109, 17);
		radioButton6.Size = size;
		this.rb23.TabIndex = 101;
		this.rb23.Text = "Non Blank Mail Id";
		this.rb23.UseVisualStyleBackColor = true;
		this.rb22.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb22;
		location = new System.Drawing.Point(82, 259);
		radioButton7.Location = location;
		this.rb22.Name = "rb22";
		System.Windows.Forms.RadioButton radioButton8 = this.rb22;
		size = new System.Drawing.Size(86, 17);
		radioButton8.Size = size;
		this.rb22.TabIndex = 100;
		this.rb22.Text = "Blank Mail Id";
		this.rb22.UseVisualStyleBackColor = true;
		this.rb21.AutoSize = true;
		this.rb21.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb21;
		location = new System.Drawing.Point(36, 260);
		radioButton9.Location = location;
		this.rb21.Name = "rb21";
		System.Windows.Forms.RadioButton radioButton10 = this.rb21;
		size = new System.Drawing.Size(36, 17);
		radioButton10.Size = size;
		this.rb21.TabIndex = 99;
		this.rb21.TabStop = true;
		this.rb21.Text = "All";
		this.rb21.UseVisualStyleBackColor = true;
		this.chksplformat.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chksplformat;
		location = new System.Drawing.Point(47, 241);
		checkBox9.Location = location;
		this.chksplformat.Name = "chksplformat";
		System.Windows.Forms.CheckBox checkBox10 = this.chksplformat;
		size = new System.Drawing.Size(96, 17);
		checkBox10.Size = size;
		this.chksplformat.TabIndex = 102;
		this.chksplformat.Text = "Special Format";
		this.chksplformat.UseVisualStyleBackColor = true;
		this.cmbNewPage.FormattingEnabled = true;
		this.cmbNewPage.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbNewPage;
		location = new System.Drawing.Point(179, 220);
		comboBox7.Location = location;
		this.cmbNewPage.Name = "cmbNewPage";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbNewPage;
		size = new System.Drawing.Size(90, 21);
		comboBox8.Size = size;
		this.cmbNewPage.TabIndex = 103;
		this.cmbNewPage.Text = "No";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(41, 222);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(134, 13);
		label24.Size = size;
		this.Label6.TabIndex = 104;
		this.Label6.Text = "New Page for each receipt";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(318, 362);
		this.ClientSize = size;
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.cmbNewPage);
		this.Controls.Add(this.chksplformat);
		this.Controls.Add(this.rb23);
		this.Controls.Add(this.rb22);
		this.Controls.Add(this.rb21);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.cmbIndexType);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.grpDateRange);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.btnPdfFile);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbType);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemberReceiptPrint";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Receipt Print";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpBifurcation.ResumeLayout(false);
		this.grpBifurcation.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportMemberReceiptPrint_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemberReceiptPrint_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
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
			pb1.Visible = false;
			chksplformat.Checked = false;
			if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
			{
				btnPdfFile.Visible = true;
			}
			else
			{
				btnPdfFile.Visible = false;
			}
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			if (Operators.CompareString(Constant.RecBifurcation, "N", false) == 0)
			{
				chkShowBifrucation.Checked = false;
				chkDouble.Checked = false;
				grpBifurcation.Visible = false;
			}
			else
			{
				grpBifurcation.Visible = true;
				chkShowBifrucation.Checked = true;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId,SocAccount.AccCode,SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
				DataTable dataTable = new DataTable("SocInfo");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView5.DataSource = dataTable;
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
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView6.DataSource = dataTable2;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[66].Value)) == 4.0)
			{
				chksplformat.Visible = true;
			}
			else
			{
				chksplformat.Visible = false;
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
			if (Operators.CompareString(cmbIndexType.Text, "Numberwise", false) == 0)
			{
				if (rb21.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.SocTranNo", selectConnection);
				}
				if (rb22.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail = '') ORDER BY SocTran.SocTranNo", selectConnection);
				}
				if (rb23.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail <> '' ) ORDER BY SocTran.SocTranNo", selectConnection);
				}
			}
			else
			{
				if (rb21.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocMember.MemCode", selectConnection);
				}
				if (rb22.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail = '') ORDER BY SocMember.MemCode", selectConnection);
				}
				if (rb23.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail <> '') ORDER BY SocMember.MemCode", selectConnection);
				}
			}
			DataTable dataTable = new DataTable("SocTran");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView1.DataSource = dataTable;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView6.DataSource = dataTable2;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.RowCount = 0;
			DataGridView3.ColumnCount = 74;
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
				DataGridView3.Rows.Add();
				DataGridView3.Rows[num2].Cells[0].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
				DataGridView3.Rows[num2].Cells[1].Value = DataGridView6.Rows[0].Cells[11].Value.ToString();
				DataGridView3.Rows[num2].Cells[2].Value = DataGridView6.Rows[0].Cells[18].Value.ToString();
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView3.Rows[num2].Cells[3].Value = "Email Id: " + DataGridView6.Rows[0].Cells[23].Value.ToString();
				}
				else
				{
					DataGridView3.Rows[num2].Cells[3].Value = "";
				}
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView3.Rows[num2].Cells[4].Value = "Tel No.: " + DataGridView6.Rows[0].Cells[24].Value.ToString();
				}
				else
				{
					DataGridView3.Rows[num2].Cells[4].Value = "";
				}
				DataGridView3.Rows[num2].Cells[5].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString();
				DataGridView3.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView3.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				DataGridView3.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString();
				DataGridView3.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString();
				DataGridView3.Rows[num2].Cells[11].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString();
				DataGridView3.Rows[num2].Cells[12].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString();
				DataGridView3.Rows[num2].Cells[13].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString();
				DataGridView3.Rows[num2].Cells[14].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString();
				DataGridView3.Rows[num2].Cells[15].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString();
				DataGridView3.Rows[num2].Cells[16].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString();
				DataGridView3.Rows[num2].Cells[17].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString();
				DataGridView3.Rows[num2].Cells[18].Value = DataGridView1.Rows[num2].Cells[32].Value.ToString();
				DataGridView3.Rows[num2].Cells[19].Value = DataGridView1.Rows[num2].Cells[33].Value.ToString();
				DataGridView3.Rows[num2].Cells[20].Value = DataGridView1.Rows[num2].Cells[34].Value.ToString();
				DataGridView3.Rows[num2].Cells[21].Value = DataGridView1.Rows[num2].Cells[35].Value.ToString();
				DataGridView3.Rows[num2].Cells[22].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString();
				DataGridView3.Rows[num2].Cells[23].Value = DataGridView1.Rows[num2].Cells[39].Value.ToString();
				DataGridView3.Rows[num2].Cells[24].Value = DataGridView1.Rows[num2].Cells[40].Value.ToString();
				DataGridView3.Rows[num2].Cells[25].Value = GeneralValidation.CRupees(DataGridView1.Rows[num2].Cells[13].Value.ToString());
				DataGridView3.Rows[num2].Cells[26].Value = DataGridView1.Rows[num2].Cells[26].Value.ToString();
				num2++;
			}
			int num5 = 0;
			int num6;
			do
			{
				DataGridView3.Columns[num5].Name = "C" + (num5 + 1).ToString().Trim();
				num5++;
				num6 = num5;
				num4 = 37;
			}
			while (num6 <= num4);
			int num7 = 0;
			int num8;
			do
			{
				DataGridView3.Columns[num7 + 38].Name = "H" + (num7 + 1).ToString().Trim();
				num7++;
				num8 = num7;
				num4 = 20;
			}
			while (num8 <= num4);
			int num9 = 0;
			int num10;
			do
			{
				DataGridView3.Columns[num9 + 59].Name = "C" + (num9 + 60).ToString().Trim();
				num9++;
				num10 = num9;
				num4 = 14;
			}
			while (num10 <= num4);
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridRecRek()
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
			if (Operators.CompareString(cmbIndexType.Text, "Numberwise", false) == 0)
			{
				if (rb21.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.SocTranNo", selectConnection);
				}
				if (rb22.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail = '') ORDER BY SocTran.SocTranNo", selectConnection);
				}
				if (rb23.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail <> '' ) ORDER BY SocTran.SocTranNo", selectConnection);
				}
			}
			else
			{
				if (rb21.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocMember.MemCode", selectConnection);
				}
				if (rb22.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail = '') ORDER BY SocMember.MemCode", selectConnection);
				}
				if (rb23.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y' AND SocMember.MemEmail <> '') ORDER BY SocMember.MemCode", selectConnection);
				}
			}
			DataTable dataTable = new DataTable("SocTran");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView1.DataSource = dataTable;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView6.DataSource = dataTable2;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM RecRek", selectConnection);
			DataTable dataTable3 = new DataTable("RecRek");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView7.DataSource = dataTable3;
			DataGridView7.ReadOnly = true;
			DataGridView7.RowHeadersVisible = false;
			DataGridView7.AllowUserToAddRows = false;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.RowCount = 0;
			DataGridView3.ColumnCount = 74;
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
				DataGridView3.Rows.Add();
				DataGridView3.Rows[num2].Cells[0].Value = DataGridView6.Rows[0].Cells[2].Value.ToString();
				DataGridView3.Rows[num2].Cells[1].Value = DataGridView6.Rows[0].Cells[11].Value.ToString();
				DataGridView3.Rows[num2].Cells[2].Value = DataGridView6.Rows[0].Cells[18].Value.ToString();
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView3.Rows[num2].Cells[3].Value = "Email Id: " + DataGridView6.Rows[0].Cells[23].Value.ToString();
				}
				else
				{
					DataGridView3.Rows[num2].Cells[3].Value = "";
				}
				if (Operators.CompareString(DataGridView6.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView3.Rows[num2].Cells[4].Value = "Tel No.: " + DataGridView6.Rows[0].Cells[24].Value.ToString();
				}
				else
				{
					DataGridView3.Rows[num2].Cells[4].Value = "";
				}
				DataGridView3.Rows[num2].Cells[5].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString();
				DataGridView3.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView3.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				DataGridView3.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString();
				DataGridView3.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString();
				DataGridView3.Rows[num2].Cells[11].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString();
				DataGridView3.Rows[num2].Cells[12].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString();
				DataGridView3.Rows[num2].Cells[13].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString();
				DataGridView3.Rows[num2].Cells[14].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString();
				DataGridView3.Rows[num2].Cells[15].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString();
				DataGridView3.Rows[num2].Cells[16].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString();
				DataGridView3.Rows[num2].Cells[17].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString();
				DataGridView3.Rows[num2].Cells[18].Value = DataGridView1.Rows[num2].Cells[32].Value.ToString();
				DataGridView3.Rows[num2].Cells[19].Value = DataGridView1.Rows[num2].Cells[33].Value.ToString();
				DataGridView3.Rows[num2].Cells[20].Value = DataGridView1.Rows[num2].Cells[34].Value.ToString();
				DataGridView3.Rows[num2].Cells[21].Value = DataGridView1.Rows[num2].Cells[35].Value.ToString();
				DataGridView3.Rows[num2].Cells[22].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString();
				DataGridView3.Rows[num2].Cells[23].Value = DataGridView1.Rows[num2].Cells[39].Value.ToString();
				DataGridView3.Rows[num2].Cells[24].Value = DataGridView1.Rows[num2].Cells[40].Value.ToString();
				DataGridView3.Rows[num2].Cells[25].Value = GeneralValidation.CRupees(DataGridView1.Rows[num2].Cells[13].Value.ToString());
				DataGridView3.Rows[num2].Cells[26].Value = DataGridView1.Rows[num2].Cells[26].Value.ToString();
				DataGridView3.Rows[num2].Cells[27].Value = DataGridView7.Rows[0].Cells[1].Value.ToString();
				DataGridView3.Rows[num2].Cells[28].Value = DataGridView7.Rows[0].Cells[2].Value.ToString();
				DataGridView3.Rows[num2].Cells[29].Value = DataGridView7.Rows[0].Cells[3].Value.ToString();
				DataGridView3.Rows[num2].Cells[30].Value = DataGridView7.Rows[0].Cells[4].Value.ToString();
				DataGridView3.Rows[num2].Cells[31].Value = DataGridView7.Rows[0].Cells[5].Value.ToString();
				DataGridView3.Rows[num2].Cells[32].Value = DataGridView7.Rows[0].Cells[6].Value.ToString();
				DataGridView3.Rows[num2].Cells[33].Value = DataGridView7.Rows[0].Cells[7].Value.ToString();
				DataGridView3.Rows[num2].Cells[34].Value = DataGridView7.Rows[0].Cells[8].Value.ToString();
				DataGridView3.Rows[num2].Cells[35].Value = DataGridView7.Rows[0].Cells[9].Value.ToString();
				DataGridView3.Rows[num2].Cells[36].Value = DataGridView7.Rows[0].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[37].Value = DataGridView7.Rows[0].Cells[11].Value.ToString();
				DataGridView3.Rows[num2].Cells[38].Value = DataGridView7.Rows[0].Cells[12].Value.ToString();
				num2++;
			}
			int num5 = 0;
			int num6;
			do
			{
				DataGridView3.Columns[num5].Name = "C" + (num5 + 1).ToString().Trim();
				num5++;
				num6 = num5;
				num4 = 37;
			}
			while (num6 <= num4);
			int num7 = 0;
			int num8;
			do
			{
				DataGridView3.Columns[num7 + 38].Name = "H" + (num7 + 1).ToString().Trim();
				num7++;
				num8 = num7;
				num4 = 20;
			}
			while (num8 <= num4);
			int num9 = 0;
			int num10;
			do
			{
				DataGridView3.Columns[num9 + 59].Name = "C" + (num9 + 60).ToString().Trim();
				num9++;
				num10 = num9;
				num4 = 14;
			}
			while (num10 <= num4);
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		if (!chkShowBifrucation.Checked)
		{
			if (!chksplformat.Checked)
			{
				GetFillGrid();
			}
			else
			{
				GetFillGridRecRek();
			}
		}
		else
		{
			GetFillGridBif();
		}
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
		foreach (DataGridViewRow item in (IEnumerable)DataGridView3.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C74"].Value));
		}
		ReportDocument val = (ReportDocument)((!chkShowBifrucation.Checked) ? ((Operators.CompareString(DataGridView6.Rows[0].Cells[66].Value.ToString(), "3", false) == 0) ? new CReportMemberReceiptResi() : (chksplformat.Checked ? ((object)new CReportMemberReceiptRecRek()) : ((object)new CReportMemberReceipt()))) : ((!rb1.Checked) ? new CReportReceiptFullPage21headNew() : ((!chkDouble.Checked) ? ((object)new CReportReceiptHalfPageVertical()) : ((object)new CReportReceiptBifDouble()))));
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbType.Text.Trim());
		val.SetParameterValue("Newpage", (object)cmbNewPage.Text);
		if (chkShowBifrucation.Checked)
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
			val.SetParameterValue("t8", (object)DataGridView6.Rows[0].Cells[26].Value.ToString().Trim());
			val.SetParameterValue("t9", (object)DataGridView6.Rows[0].Cells[27].Value.ToString().Trim());
			val.SetParameterValue("t10", (object)"R E C E I P T");
			val.SetParameterValue("t11", (object)"No");
			val.SetParameterValue("t12", (object)"No");
			val.SetParameterValue("t6", (object)DataGridView6.Rows[0].Cells[80].Value.ToString().Trim());
			val.SetParameterValue("t7", (object)DataGridView6.Rows[0].Cells[81].Value.ToString().Trim());
			val.SetParameterValue("t13", (object)DataGridView6.Rows[0].Cells[82].Value.ToString().Trim());
			val.SetParameterValue("t14", (object)DataGridView6.Rows[0].Cells[83].Value.ToString().Trim());
			val.SetParameterValue("t15", (object)DataGridView6.Rows[0].Cells[84].Value.ToString().Trim());
			val.SetParameterValue("t16", (object)DataGridView6.Rows[0].Cells[85].Value.ToString().Trim());
			val.SetParameterValue("t18", (object)DataGridView6.Rows[0].Cells[105].Value.ToString().Trim());
			if (chkPANNo.Checked)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[19].Value)))
				{
					val.SetParameterValue("t19", (object)"");
				}
				else
				{
					val.SetParameterValue("t19", (object)DataGridView6.Rows[0].Cells[19].Value.ToString().Trim());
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
					val.SetParameterValue("t20", (object)DataGridView6.Rows[0].Cells[21].Value.ToString().Trim());
				}
			}
			else
			{
				val.SetParameterValue("t20", (object)"");
			}
			if (rb2.Checked)
			{
				val.SetParameterValue("t21", (object)DataGridView6.Rows[0].Cells[86].Value.ToString().Trim());
				val.SetParameterValue("t22", (object)DataGridView6.Rows[0].Cells[87].Value.ToString().Trim());
				val.SetParameterValue("t23", (object)DataGridView6.Rows[0].Cells[88].Value.ToString().Trim());
				val.SetParameterValue("t24", (object)DataGridView6.Rows[0].Cells[89].Value.ToString().Trim());
				val.SetParameterValue("t25", (object)DataGridView6.Rows[0].Cells[90].Value.ToString().Trim());
				val.SetParameterValue("t26", (object)DataGridView6.Rows[0].Cells[91].Value.ToString().Trim());
				val.SetParameterValue("t27", (object)DataGridView6.Rows[0].Cells[106].Value.ToString().Trim());
				val.SetParameterValue("t28", (object)DataGridView6.Rows[0].Cells[104].Value.ToString().Trim());
				val.SetParameterValue("tbold7", (object)DataGridView6.Rows[0].Cells[98].Value.ToString().Trim());
				val.SetParameterValue("tbold8", (object)DataGridView6.Rows[0].Cells[99].Value.ToString().Trim());
				val.SetParameterValue("tbold9", (object)DataGridView6.Rows[0].Cells[100].Value.ToString().Trim());
				val.SetParameterValue("tbold10", (object)DataGridView6.Rows[0].Cells[101].Value.ToString().Trim());
				val.SetParameterValue("tbold11", (object)DataGridView6.Rows[0].Cells[102].Value.ToString().Trim());
				val.SetParameterValue("tbold12", (object)DataGridView6.Rows[0].Cells[103].Value.ToString().Trim());
			}
			if (rb1.Checked | rb2.Checked)
			{
				val.SetParameterValue("tbold1", (object)DataGridView6.Rows[0].Cells[92].Value.ToString().Trim());
				val.SetParameterValue("tbold2", (object)DataGridView6.Rows[0].Cells[93].Value.ToString().Trim());
				val.SetParameterValue("tbold3", (object)DataGridView6.Rows[0].Cells[94].Value.ToString().Trim());
				val.SetParameterValue("tbold4", (object)DataGridView6.Rows[0].Cells[95].Value.ToString().Trim());
				val.SetParameterValue("tbold5", (object)DataGridView6.Rows[0].Cells[96].Value.ToString().Trim());
				val.SetParameterValue("tbold6", (object)DataGridView6.Rows[0].Cells[97].Value.ToString().Trim());
			}
			val.SetParameterValue("PType", (object)"Receipt No. ");
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	public DataSet PrintReceipt()
	{
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Expected O, but got Unknown
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Expected O, but got Unknown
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView4.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value));
		}
		ReportDocument val = (ReportDocument)((Operators.CompareString(lblReportType.Text, "0", false) != 0) ? ((object)new CReportMemberReceiptBifurcation()) : ((object)new CReportMemberReceipt()));
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbType.Text.Trim());
		val.SetParameterValue("Newpage", (object)cmbNewPage.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfFile\\Receipt\\" + DataGridView4.Rows[0].Cells[8].Value.ToString().Trim() + "_" + DataGridView4.Rows[0].Cells[5].Value.ToString().Trim() + "_RECEIPT.pdf";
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

	private void btnPdfFile_Click(object sender, EventArgs e)
	{
		pb1.Visible = true;
		pb1.Value = 0;
		GetFillGrid();
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 27;
		DataGridView4.Rows.Add();
		DataGridView4.Columns[0].Name = "C1";
		DataGridView4.Columns[1].Name = "C2";
		DataGridView4.Columns[2].Name = "C3";
		DataGridView4.Columns[3].Name = "C4";
		DataGridView4.Columns[4].Name = "C5";
		DataGridView4.Columns[5].Name = "C6";
		DataGridView4.Columns[6].Name = "C7";
		DataGridView4.Columns[7].Name = "C8";
		DataGridView4.Columns[8].Name = "C9";
		DataGridView4.Columns[9].Name = "C10";
		DataGridView4.Columns[10].Name = "C11";
		DataGridView4.Columns[11].Name = "C12";
		DataGridView4.Columns[12].Name = "C13";
		DataGridView4.Columns[13].Name = "C14";
		DataGridView4.Columns[14].Name = "C15";
		DataGridView4.Columns[15].Name = "C16";
		DataGridView4.Columns[16].Name = "C17";
		DataGridView4.Columns[17].Name = "C18";
		DataGridView4.Columns[18].Name = "C19";
		DataGridView4.Columns[19].Name = "C20";
		DataGridView4.Columns[20].Name = "C21";
		DataGridView4.Columns[21].Name = "C22";
		DataGridView4.Columns[22].Name = "C23";
		DataGridView4.Columns[23].Name = "C24";
		DataGridView4.Columns[24].Name = "C25";
		DataGridView4.Columns[25].Name = "C26";
		DataGridView4.Columns[26].Name = "C27";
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
				int num5 = 0;
				int num6;
				do
				{
					DataGridView4.Rows[0].Cells[num5].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[num5].Value);
					num5++;
					num6 = num5;
					num4 = 26;
				}
				while (num6 <= num4);
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("/", "__");
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("\\", "__");
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("*", "__");
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace(":", "__");
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("?", "__");
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("<", "__");
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace(">", "__");
				DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("|", "__");
				PrintReceipt();
				pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView3.RowCount + 1) * 100.0);
				num2++;
			}
			Close();
		}
	}

	private void mtxtDateFrom_GotFocus(object sender, EventArgs e)
	{
		mtxtDateFrom.Select(0, 0);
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
				txtMemCodeTo.Focus();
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
			cmbType.Focus();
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
				cmbType.Focus();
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
		Constant.SearchStr = txtMemCodeTo.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			cmbType.Focus();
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

	private void mtxtDateFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateTo.Focus();
		}
	}

	private void cmbType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	public DataSet GetFillGridBif()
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
			oleDbDataAdapter = ((Operators.CompareString(cmbIndexType.Text, "Numberwise", false) != 0) ? new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName1, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocTran.SocTranInt, SocTran.SocTranPrin, SocTran.SocTranAmount, SocTran.InstName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.Floor, SocMember.Sqft FROM (SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode) INNER JOIN RctBif ON (SocTran.SocTranType = RctBif.Tran_Type) AND (SocTran.SocTranNo = RctBif.Tran_No) WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ") AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.AccName1)>='" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocTran.AccName1)<='" + Constant.MemberCodeRangeto.Trim() + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocMember.MemCode", selectConnection) : new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.AccName1, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocTran.SocTranInt, SocTran.SocTranPrin, SocTran.SocTranAmount, SocTran.InstName, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.Floor, SocMember.Sqft FROM (SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode) INNER JOIN RctBif ON (SocTran.SocTranType = RctBif.Tran_Type) AND (SocTran.SocTranNo = RctBif.Tran_No) WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ") AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.AccName1)>='" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocTran.AccName1)<='" + Constant.MemberCodeRangeto.Trim() + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection));
			DataTable dataTable = new DataTable("SocTran");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView1.DataSource = dataTable;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName FROM SocAccount INNER JOIN SocInfo ON SocAccount.SocAccountMainId = SocInfo.Defaint", selectConnection);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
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
			DataGridView6.DataSource = dataTable4;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.RowCount = 0;
			DataGridView3.ColumnCount = 74;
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
				DataGridView3.Rows.Add();
				DataGridView3.Rows[num2].Cells[0].Value = DataGridView1.Rows[num2].Cells[1].Value.ToString();
				DataGridView3.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[2].Value.ToString().Substring(0, 10);
				DataGridView3.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[3].Value.ToString();
				DataGridView3.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[4].Value.ToString();
				DataGridView3.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[15].Value.ToString();
				DataGridView3.Rows[num2].Cells[5].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString();
				DataGridView3.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				DataGridView3.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[8].Value = "";
				DataGridView3.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[11].Value.ToString() + " " + DataGridView1.Rows[num2].Cells[12].Value.ToString() + " " + DataGridView1.Rows[num2].Cells[13].Value.ToString() + " " + DataGridView1.Rows[num2].Cells[14].Value.ToString() + " " + DataGridView1.Rows[num2].Cells[15].Value.ToString();
				DataGridView3.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString() + " " + DataGridView1.Rows[num2].Cells[17].Value.ToString();
				DataGridView3.Rows[num2].Cells[33].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[35].Value = "0";
				DataGridView3.Rows[num2].Cells[36].Value = "0";
				DataGridView3.Rows[num2].Cells[37].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[59].Value = DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[60].Value = DataGridView1.Rows[num2].Cells[41].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[61].Value = DataGridView1.Rows[num2].Cells[42].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[62].Value = DataGridView1.Rows[num2].Cells[43].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[63].Value = DataGridView1.Rows[num2].Cells[44].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[64].Value = DataGridView1.Rows[num2].Cells[45].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[65].Value = DataGridView1.Rows[num2].Cells[46].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[66].Value = DataGridView1.Rows[num2].Cells[4].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[67].Value = DataGridView1.Rows[num2].Cells[5].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[68].Value = DataGridView1.Rows[num2].Cells[6].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[69].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView3.Rows[num2].Cells[71].Value = "";
				DataGridView3.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value)).ToString());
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
						DataGridView3.Rows[num2].Cells[num6 + 11].Value = 0.0 - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num6 + 18].Value)), 2);
						DataGridView3.Rows[num2].Cells[num6 + 38].Value = DataGridView5.Rows[num6].Cells[2].Value.ToString();
						num6++;
					}
					DataGridView3.Rows[num2].Cells[DataGridView5.RowCount + 11].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value)), 2);
					if (DataGridView5.RowCount == 21)
					{
						DataGridView3.Rows[num2].Cells[34].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
					}
					else
					{
						DataGridView3.Rows[num2].Cells[DataGridView5.RowCount + 38].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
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
						if (Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num10 + 18].Value)), 2) != 0.0)
						{
							DataGridView3.Rows[num2].Cells[num8].Value = 0.0 - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num10 + 18].Value)), 2);
							DataGridView3.Rows[num2].Cells[num8 + 27].Value = DataGridView5.Rows[num10].Cells[2].Value.ToString();
							num8++;
						}
						DataGridView3.Rows[num2].Cells[num8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value)), 2);
						if (num8 == 32)
						{
							DataGridView3.Rows[num2].Cells[34].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
						}
						else
						{
							DataGridView3.Rows[num2].Cells[num8 + 27].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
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
				DataGridView3.Columns[num12].Name = "C" + (num12 + 1).ToString().Trim();
				num12++;
				num13 = num12;
				num4 = 37;
			}
			while (num13 <= num4);
			int num14 = 0;
			int num15;
			do
			{
				DataGridView3.Columns[num14 + 38].Name = "H" + (num14 + 1).ToString().Trim();
				num14++;
				num15 = num14;
				num4 = 20;
			}
			while (num15 <= num4);
			int num16 = 0;
			int num17;
			do
			{
				DataGridView3.Columns[num16 + 59].Name = "C" + (num16 + 60).ToString().Trim();
				num16++;
				num17 = num16;
				num4 = 14;
			}
			while (num17 <= num4);
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void rb2_CheckedChanged(object sender, EventArgs e)
	{
		if (rb1.Checked)
		{
			chkDouble.Visible = true;
		}
		if (rb2.Checked)
		{
			chkDouble.Visible = false;
		}
	}

	private void rb1_CheckedChanged(object sender, EventArgs e)
	{
		if (rb1.Checked)
		{
			chkDouble.Visible = true;
		}
		if (rb2.Checked)
		{
			chkDouble.Visible = false;
		}
	}
}
