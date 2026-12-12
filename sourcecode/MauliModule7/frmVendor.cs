using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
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
public class frmVendor : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private System.Windows.Forms.Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private System.Windows.Forms.Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private System.Windows.Forms.Button _btnUpdate;

	[AccessedThroughProperty("btnAdd")]
	private System.Windows.Forms.Button _btnAdd;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("GroupBox2")]
	private System.Windows.Forms.GroupBox _GroupBox2;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnPrintRegister")]
	private System.Windows.Forms.Button _btnPrintRegister;

	[AccessedThroughProperty("lblTrType")]
	private System.Windows.Forms.Label _lblTrType;

	[AccessedThroughProperty("grpTransaction")]
	private System.Windows.Forms.GroupBox _grpTransaction;

	[AccessedThroughProperty("cmbStatus1")]
	private ComboBox _cmbStatus1;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpFDRExportStatus")]
	private System.Windows.Forms.GroupBox _grpFDRExportStatus;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("GrpVendorDetailExport")]
	private System.Windows.Forms.GroupBox _GrpVendorDetailExport;

	[AccessedThroughProperty("rbSelected")]
	private RadioButton _rbSelected;

	[AccessedThroughProperty("rball")]
	private RadioButton _rball;

	[AccessedThroughProperty("chkBlankVendor")]
	private System.Windows.Forms.CheckBox _chkBlankVendor;

	[AccessedThroughProperty("chkContractDetails")]
	private System.Windows.Forms.CheckBox _chkContractDetails;

	[AccessedThroughProperty("chkContactDetails")]
	private System.Windows.Forms.CheckBox _chkContactDetails;

	[AccessedThroughProperty("Button3")]
	private System.Windows.Forms.Button _Button3;

	[AccessedThroughProperty("Button1")]
	private System.Windows.Forms.Button _Button1;

	[AccessedThroughProperty("chkNarration")]
	private System.Windows.Forms.CheckBox _chkNarration;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("chkJV")]
	private System.Windows.Forms.CheckBox _chkJV;

	[AccessedThroughProperty("chkContra")]
	private System.Windows.Forms.CheckBox _chkContra;

	[AccessedThroughProperty("chkReceipt")]
	private System.Windows.Forms.CheckBox _chkReceipt;

	[AccessedThroughProperty("chkPayment")]
	private System.Windows.Forms.CheckBox _chkPayment;

	[AccessedThroughProperty("chkShowBank")]
	private System.Windows.Forms.CheckBox _chkShowBank;

	private int cmpColumnNo;

	internal virtual System.Windows.Forms.Button btnExit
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

	internal virtual System.Windows.Forms.Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDelete_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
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
			KeyEventHandler value2 = DataGridView2_KeyDown;
			DataGridViewCellEventHandler value3 = DataGridView2_CellDoubleClick;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown -= value2;
				_DataGridView2.CellDoubleClick -= value3;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown += value2;
				_DataGridView2.CellDoubleClick += value3;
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

	internal virtual System.Windows.Forms.Label lblTrType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrType = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox grpTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTransaction = value;
		}
	}

	internal virtual ComboBox cmbStatus1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbStatus1 = value;
		}
	}

	internal virtual ComboBox cmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbStatus = value;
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

	internal virtual System.Windows.Forms.GroupBox grpFDRExportStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFDRExportStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFDRExportStatus = value;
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

	internal virtual System.Windows.Forms.GroupBox GrpVendorDetailExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpVendorDetailExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpVendorDetailExport = value;
		}
	}

	internal virtual RadioButton rbSelected
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbSelected;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rbSelected_CheckedChanged;
			if (_rbSelected != null)
			{
				_rbSelected.CheckedChanged -= value2;
			}
			_rbSelected = value;
			if (_rbSelected != null)
			{
				_rbSelected.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rball
	{
		[DebuggerNonUserCode]
		get
		{
			return _rball;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rball_CheckedChanged;
			if (_rball != null)
			{
				_rball.CheckedChanged -= value2;
			}
			_rball = value;
			if (_rball != null)
			{
				_rball.CheckedChanged += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkBlankVendor
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBlankVendor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkBlankVendor = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkContractDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkContractDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkContractDetails = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkContactDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkContactDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkContactDetails = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_Button3 != null)
			{
				_Button3.Click -= value2;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNarration = value;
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

	internal virtual System.Windows.Forms.CheckBox chkJV
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkJV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkJV = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkContra
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkContra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkContra = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkReceipt = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPayment = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkShowBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowBank = value;
		}
	}

	[DebuggerNonUserCode]
	public frmVendor()
	{
		base.KeyDown += frmVendor_KeyDown;
		base.Load += frmVendor_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmVendor));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblTrType = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.grpTransaction = new System.Windows.Forms.GroupBox();
		this.cmbStatus1 = new System.Windows.Forms.ComboBox();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.grpFDRExportStatus = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.GrpVendorDetailExport = new System.Windows.Forms.GroupBox();
		this.chkShowBank = new System.Windows.Forms.CheckBox();
		this.chkJV = new System.Windows.Forms.CheckBox();
		this.chkContra = new System.Windows.Forms.CheckBox();
		this.chkReceipt = new System.Windows.Forms.CheckBox();
		this.chkPayment = new System.Windows.Forms.CheckBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.chkNarration = new System.Windows.Forms.CheckBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.rbSelected = new System.Windows.Forms.RadioButton();
		this.rball = new System.Windows.Forms.RadioButton();
		this.chkBlankVendor = new System.Windows.Forms.CheckBox();
		this.chkContractDetails = new System.Windows.Forms.CheckBox();
		this.chkContactDetails = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpTransaction.SuspendLayout();
		this.grpFDRExportStatus.SuspendLayout();
		this.GrpVendorDetailExport.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(885, 522);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(6, 91);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(6, 51);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Text = "A&lter";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(6, 14);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 17);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 13;
		this.DataGridView1.TabStop = false;
		this.GroupBox2.Controls.Add(this.DataGridView5);
		this.GroupBox2.Controls.Add(this.DataGridView4);
		this.GroupBox2.Controls.Add(this.DataGridView3);
		this.GroupBox2.Controls.Add(this.lblTrType);
		this.GroupBox2.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(517, 391);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(86, 40);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 23;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "    Alter Voucher ";
		this.GroupBox2.Visible = false;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView5;
		location = new System.Drawing.Point(70, 12);
		dataGridView3.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		this.DataGridView5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView5.TabIndex = 32;
		this.DataGridView5.TabStop = false;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView4;
		location = new System.Drawing.Point(37, 12);
		dataGridView5.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView4;
		size = new System.Drawing.Size(13, 17);
		dataGridView6.Size = size;
		this.DataGridView4.TabIndex = 31;
		this.DataGridView4.TabStop = false;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView3;
		location = new System.Drawing.Point(28, 19);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(10, 12);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 30;
		this.DataGridView3.TabStop = false;
		this.lblTrType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTrType;
		location = new System.Drawing.Point(25, 19);
		label.Location = location;
		this.lblTrType.Name = "lblTrType";
		System.Windows.Forms.Label label2 = this.lblTrType;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.lblTrType.TabIndex = 29;
		this.lblTrType.Text = "Pymt";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView2;
		location = new System.Drawing.Point(0, -2);
		dataGridView9.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView2;
		size = new System.Drawing.Size(872, 575);
		dataGridView10.Size = size;
		this.DataGridView2.TabIndex = 11;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnPrintRegister;
		location = new System.Drawing.Point(883, 458);
		button9.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button10 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 58);
		button10.Size = size;
		this.btnPrintRegister.TabIndex = 8;
		this.btnPrintRegister.Text = "&Export List to Excel";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.grpTransaction.Controls.Add(this.btnAdd);
		this.grpTransaction.Controls.Add(this.btnUpdate);
		this.grpTransaction.Controls.Add(this.btnDelete);
		System.Windows.Forms.GroupBox groupBox3 = this.grpTransaction;
		location = new System.Drawing.Point(878, 12);
		groupBox3.Location = location;
		this.grpTransaction.Name = "grpTransaction";
		System.Windows.Forms.GroupBox groupBox4 = this.grpTransaction;
		size = new System.Drawing.Size(110, 132);
		groupBox4.Size = size;
		this.grpTransaction.TabIndex = 0;
		this.grpTransaction.TabStop = false;
		this.cmbStatus1.FormattingEnabled = true;
		this.cmbStatus1.Items.AddRange(new object[3] { "All", "New", "Old Reinvested" });
		System.Windows.Forms.ComboBox comboBox = this.cmbStatus1;
		location = new System.Drawing.Point(6, 78);
		comboBox.Location = location;
		this.cmbStatus1.Name = "cmbStatus1";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbStatus1;
		size = new System.Drawing.Size(95, 21);
		comboBox2.Size = size;
		this.cmbStatus1.TabIndex = 87;
		this.cmbStatus1.Text = "All";
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[3] { "All", "Live", "Matured" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbStatus;
		location = new System.Drawing.Point(7, 35);
		comboBox3.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbStatus;
		size = new System.Drawing.Size(95, 21);
		comboBox4.Size = size;
		this.cmbStatus.TabIndex = 86;
		this.cmbStatus.Text = "All";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(30, 59);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(52, 16);
		label4.Size = size;
		this.Label2.TabIndex = 89;
		this.Label2.Text = "Status1";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(30, 16);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(48, 16);
		label6.Size = size;
		this.Label1.TabIndex = 88;
		this.Label1.Text = "Status ";
		this.grpFDRExportStatus.Controls.Add(this.cmbStatus);
		this.grpFDRExportStatus.Controls.Add(this.cmbStatus1);
		this.grpFDRExportStatus.Controls.Add(this.Label1);
		this.grpFDRExportStatus.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox5 = this.grpFDRExportStatus;
		location = new System.Drawing.Point(878, 150);
		groupBox5.Location = location;
		this.grpFDRExportStatus.Name = "grpFDRExportStatus";
		System.Windows.Forms.GroupBox groupBox6 = this.grpFDRExportStatus;
		size = new System.Drawing.Size(110, 121);
		groupBox6.Size = size;
		this.grpFDRExportStatus.TabIndex = 90;
		this.grpFDRExportStatus.TabStop = false;
		this.grpFDRExportStatus.Text = "Export Status";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(483, 270);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button12.Size = size;
		this.Button2.TabIndex = 91;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.GrpVendorDetailExport.Controls.Add(this.chkShowBank);
		this.GrpVendorDetailExport.Controls.Add(this.chkJV);
		this.GrpVendorDetailExport.Controls.Add(this.chkContra);
		this.GrpVendorDetailExport.Controls.Add(this.chkReceipt);
		this.GrpVendorDetailExport.Controls.Add(this.chkPayment);
		this.GrpVendorDetailExport.Controls.Add(this.mtxtDateFrom);
		this.GrpVendorDetailExport.Controls.Add(this.Label14);
		this.GrpVendorDetailExport.Controls.Add(this.chkNarration);
		this.GrpVendorDetailExport.Controls.Add(this.mtxtDateTo);
		this.GrpVendorDetailExport.Controls.Add(this.Label13);
		this.GrpVendorDetailExport.Controls.Add(this.Button3);
		this.GrpVendorDetailExport.Controls.Add(this.Button1);
		this.GrpVendorDetailExport.Controls.Add(this.rbSelected);
		this.GrpVendorDetailExport.Controls.Add(this.rball);
		this.GrpVendorDetailExport.Controls.Add(this.chkBlankVendor);
		this.GrpVendorDetailExport.Controls.Add(this.chkContractDetails);
		this.GrpVendorDetailExport.Controls.Add(this.chkContactDetails);
		System.Windows.Forms.GroupBox grpVendorDetailExport = this.GrpVendorDetailExport;
		location = new System.Drawing.Point(883, 163);
		grpVendorDetailExport.Location = location;
		this.GrpVendorDetailExport.Name = "GrpVendorDetailExport";
		System.Windows.Forms.GroupBox grpVendorDetailExport2 = this.GrpVendorDetailExport;
		size = new System.Drawing.Size(108, 294);
		grpVendorDetailExport2.Size = size;
		this.GrpVendorDetailExport.TabIndex = 92;
		this.GrpVendorDetailExport.TabStop = false;
		this.GrpVendorDetailExport.Text = "Vendor Details";
		this.chkShowBank.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkShowBank;
		location = new System.Drawing.Point(8, 152);
		checkBox.Location = location;
		this.chkShowBank.Name = "chkShowBank";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowBank;
		size = new System.Drawing.Size(81, 17);
		checkBox2.Size = size;
		this.chkShowBank.TabIndex = 100;
		this.chkShowBank.Text = "Show Bank";
		this.chkShowBank.UseVisualStyleBackColor = true;
		this.chkJV.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkJV;
		location = new System.Drawing.Point(8, 214);
		checkBox3.Location = location;
		this.chkJV.Name = "chkJV";
		System.Windows.Forms.CheckBox checkBox4 = this.chkJV;
		size = new System.Drawing.Size(60, 17);
		checkBox4.Size = size;
		this.chkJV.TabIndex = 99;
		this.chkJV.Text = "Journal";
		this.chkJV.UseVisualStyleBackColor = true;
		this.chkContra.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkContra;
		location = new System.Drawing.Point(8, 199);
		checkBox5.Location = location;
		this.chkContra.Name = "chkContra";
		System.Windows.Forms.CheckBox checkBox6 = this.chkContra;
		size = new System.Drawing.Size(57, 17);
		checkBox6.Size = size;
		this.chkContra.TabIndex = 98;
		this.chkContra.Text = "Contra";
		this.chkContra.UseVisualStyleBackColor = true;
		this.chkReceipt.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkReceipt;
		location = new System.Drawing.Point(8, 183);
		checkBox7.Location = location;
		this.chkReceipt.Name = "chkReceipt";
		System.Windows.Forms.CheckBox checkBox8 = this.chkReceipt;
		size = new System.Drawing.Size(63, 17);
		checkBox8.Size = size;
		this.chkReceipt.TabIndex = 97;
		this.chkReceipt.Text = "Receipt";
		this.chkReceipt.UseVisualStyleBackColor = true;
		this.chkPayment.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkPayment;
		location = new System.Drawing.Point(8, 168);
		checkBox9.Location = location;
		this.chkPayment.Name = "chkPayment";
		System.Windows.Forms.CheckBox checkBox10 = this.chkPayment;
		size = new System.Drawing.Size(67, 17);
		checkBox10.Size = size;
		this.chkPayment.TabIndex = 96;
		this.chkPayment.Text = "Payment";
		this.chkPayment.UseVisualStyleBackColor = true;
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(31, 14);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(76, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 5;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label14;
		location = new System.Drawing.Point(1, 19);
		label7.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label8 = this.Label14;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "From";
		this.chkNarration.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkNarration;
		location = new System.Drawing.Point(8, 121);
		checkBox11.Location = location;
		this.chkNarration.Name = "chkNarration";
		System.Windows.Forms.CheckBox checkBox12 = this.chkNarration;
		size = new System.Drawing.Size(69, 17);
		checkBox12.Size = size;
		this.chkNarration.TabIndex = 95;
		this.chkNarration.Text = "Narration";
		this.chkNarration.UseVisualStyleBackColor = true;
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateTo;
		location = new System.Drawing.Point(31, 40);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(76, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 6;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label13;
		location = new System.Drawing.Point(1, 45);
		label9.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label10 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "To";
		this.Button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button3;
		location = new System.Drawing.Point(0, 261);
		button13.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button14 = this.Button3;
		size = new System.Drawing.Size(99, 25);
		button14.Size = size;
		this.Button3.TabIndex = 94;
		this.Button3.Text = "Preview";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button1;
		location = new System.Drawing.Point(0, 235);
		button15.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button16 = this.Button1;
		size = new System.Drawing.Size(99, 26);
		button16.Size = size;
		this.Button1.TabIndex = 93;
		this.Button1.Text = "Ex&cel Export";
		this.Button1.UseVisualStyleBackColor = true;
		this.rbSelected.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rbSelected;
		location = new System.Drawing.Point(39, 66);
		radioButton.Location = location;
		this.rbSelected.Name = "rbSelected";
		System.Windows.Forms.RadioButton radioButton2 = this.rbSelected;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rbSelected.TabIndex = 5;
		this.rbSelected.TabStop = true;
		this.rbSelected.Text = "Selected";
		this.rbSelected.UseVisualStyleBackColor = true;
		this.rball.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rball;
		location = new System.Drawing.Point(4, 65);
		radioButton3.Location = location;
		this.rball.Name = "rball";
		System.Windows.Forms.RadioButton radioButton4 = this.rball;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rball.TabIndex = 4;
		this.rball.TabStop = true;
		this.rball.Text = "All";
		this.rball.UseVisualStyleBackColor = true;
		this.chkBlankVendor.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkBlankVendor;
		location = new System.Drawing.Point(8, 137);
		checkBox13.Location = location;
		this.chkBlankVendor.Name = "chkBlankVendor";
		System.Windows.Forms.CheckBox checkBox14 = this.chkBlankVendor;
		size = new System.Drawing.Size(90, 17);
		checkBox14.Size = size;
		this.chkBlankVendor.TabIndex = 3;
		this.chkBlankVendor.Text = "Blank Vendor";
		this.chkBlankVendor.UseVisualStyleBackColor = true;
		this.chkContractDetails.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkContractDetails;
		location = new System.Drawing.Point(8, 106);
		checkBox15.Location = location;
		this.chkContractDetails.Name = "chkContractDetails";
		System.Windows.Forms.CheckBox checkBox16 = this.chkContractDetails;
		size = new System.Drawing.Size(98, 17);
		checkBox16.Size = size;
		this.chkContractDetails.TabIndex = 1;
		this.chkContractDetails.Text = "ContractDetails";
		this.chkContractDetails.UseVisualStyleBackColor = true;
		this.chkContactDetails.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkContactDetails;
		location = new System.Drawing.Point(8, 90);
		checkBox17.Location = location;
		this.chkContactDetails.Name = "chkContactDetails";
		System.Windows.Forms.CheckBox checkBox18 = this.chkContactDetails;
		size = new System.Drawing.Size(98, 17);
		checkBox18.Size = size;
		this.chkContactDetails.TabIndex = 0;
		this.chkContactDetails.Text = "Contact Details";
		this.chkContactDetails.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.GrpVendorDetailExport);
		this.Controls.Add(this.grpFDRExportStatus);
		this.Controls.Add(this.btnPrintRegister);
		this.Controls.Add(this.grpTransaction);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmVendor";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Vendor List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpTransaction.ResumeLayout(false);
		this.grpFDRExportStatus.ResumeLayout(false);
		this.grpFDRExportStatus.PerformLayout();
		this.GrpVendorDetailExport.ResumeLayout(false);
		this.GrpVendorDetailExport.PerformLayout();
		this.ResumeLayout(false);
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT VendorDetail.ID, VendorDetail.SrNo, VendorDetail.VendorName, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM VendorDetail ORDER BY VendorDetail.VendorName", selectConnection);
			grpFDRExportStatus.Visible = false;
			GrpVendorDetailExport.Visible = true;
			rball.Checked = true;
			chkPayment.Checked = true;
			chkReceipt.Checked = true;
			chkContra.Checked = true;
			chkJV.Checked = true;
		}
		if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM Servant order by Servant_code asc", oleDbConnection);
			grpFDRExportStatus.Visible = false;
			GrpVendorDetailExport.Visible = false;
		}
		if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM fixedDeposit order by fdrsrno asc", oleDbConnection);
			grpFDRExportStatus.Visible = true;
			GrpVendorDetailExport.Visible = false;
		}
		System.Data.DataTable dataTable = new System.Data.DataTable("vendor");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 26;
		DataGridView2.RowCount = 0;
		checked
		{
			if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
			{
				DataGridView2.Columns[6].DefaultCellStyle.Format = "N2";
				DataGridView2.Columns[6].ValueType = typeof(double);
				DataGridView2.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				double num = 0.0;
				int num2 = DataGridView1.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					DataGridView2.Rows.Add();
					int num6 = 0;
					int num7;
					do
					{
						DataGridView2.Rows[num3].Cells[num6].Value = DataGridView1.Rows[num3].Cells[num6].Value.ToString().Trim();
						num6++;
						num7 = num6;
						num5 = 13;
					}
					while (num7 <= num5);
					num3++;
				}
				DataGridView2.Columns[0].HeaderText = "Id";
				DataGridView2.Columns[1].HeaderText = "SrNo";
				DataGridView2.Columns[2].HeaderText = "Name";
				DataGridView2.Columns[3].HeaderText = "address";
				DataGridView2.Columns[4].HeaderText = "Contact";
				DataGridView2.Columns[5].HeaderText = "Email";
				DataGridView2.Columns[6].HeaderText = "Contract Period";
				DataGridView2.Columns[7].HeaderText = "Contract Amount";
				DataGridView2.Columns[8].HeaderText = "Contract detail";
				DataGridView2.Columns[9].HeaderText = "PAN";
				DataGridView2.Columns[10].HeaderText = "TAN";
				DataGridView2.Columns[11].HeaderText = "GSTIN";
				DataGridView2.Columns[12].HeaderText = "Remark1";
				DataGridView2.Columns[13].HeaderText = "Remark2";
				DataGridView2.ClearSelection();
			}
			if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
			{
				int num8 = DataGridView1.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num5 = num8;
					if (num10 > num5)
					{
						break;
					}
					DataGridView2.Rows.Add();
					int num11 = 0;
					int num12;
					do
					{
						DataGridView2.Rows[num9].Cells[num11].Value = DataGridView1.Rows[num9].Cells[num11].Value.ToString().Trim();
						num11++;
						num12 = num11;
						num5 = 14;
					}
					while (num12 <= num5);
					num9++;
				}
				DataGridView2.Columns[0].HeaderText = "Id";
				DataGridView2.Columns[1].HeaderText = "Code";
				DataGridView2.Columns[2].HeaderText = "Servant Name";
				DataGridView2.Columns[3].HeaderText = "Flat No";
				DataGridView2.Columns[4].HeaderText = "Owner Name";
				DataGridView2.Columns[5].HeaderText = "address";
				DataGridView2.Columns[6].HeaderText = "Native address";
				DataGridView2.Columns[7].HeaderText = "Contact";
				DataGridView2.Columns[8].HeaderText = "PAN";
				DataGridView2.Columns[9].HeaderText = "Refer By";
				DataGridView2.Columns[10].HeaderText = "Old Work Place";
				DataGridView2.Columns[11].HeaderText = "Photo";
				DataGridView2.Columns[12].HeaderText = "Remark1";
				DataGridView2.Columns[13].HeaderText = "Remark2";
				DataGridView2.Columns[14].HeaderText = "Remark3";
				DataGridView2.ClearSelection();
			}
			if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
			{
				DataGridView2.Columns[5].DefaultCellStyle.Format = "N2";
				DataGridView2.Columns[5].ValueType = typeof(double);
				DataGridView2.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView2.Columns[7].DefaultCellStyle.Format = "N2";
				DataGridView2.Columns[7].ValueType = typeof(double);
				DataGridView2.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView2.Columns[8].DefaultCellStyle.Format = "N2";
				DataGridView2.Columns[8].ValueType = typeof(double);
				DataGridView2.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView2.Columns[14].DefaultCellStyle.Format = "N2";
				DataGridView2.Columns[14].ValueType = typeof(double);
				DataGridView2.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView2.Columns[15].DefaultCellStyle.Format = "N2";
				DataGridView2.Columns[15].ValueType = typeof(double);
				DataGridView2.Columns[15].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				int num13 = DataGridView1.RowCount - 1;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					int num5 = num13;
					if (num15 > num5)
					{
						break;
					}
					DataGridView2.Rows.Add();
					int num16 = 0;
					int num17;
					do
					{
						if (unchecked(num16 == 4 || num16 == 6))
						{
							DataGridView2.Rows[num14].Cells[num16].Value = DataGridView1.Rows[num14].Cells[num16].Value.ToString().Substring(0, 10);
						}
						else
						{
							DataGridView2.Rows[num14].Cells[num16].Value = DataGridView1.Rows[num14].Cells[num16].Value.ToString().Trim();
						}
						num16++;
						num17 = num16;
						num5 = 18;
					}
					while (num17 <= num5);
					num14++;
				}
				DataGridView2.Columns[0].HeaderText = "Id";
				DataGridView2.Columns[1].HeaderText = "Sr.No.";
				DataGridView2.Columns[2].HeaderText = "No";
				DataGridView2.Columns[3].HeaderText = "Rec. No.";
				DataGridView2.Columns[4].HeaderText = "Date";
				DataGridView2.Columns[5].HeaderText = "Amount";
				DataGridView2.Columns[6].HeaderText = "Maturity Date";
				DataGridView2.Columns[7].HeaderText = "Maturity Amount";
				DataGridView2.Columns[8].HeaderText = "Rate of Int.";
				DataGridView2.Columns[9].HeaderText = "Earmarked";
				DataGridView2.Columns[10].HeaderText = "Bank Name";
				DataGridView2.Columns[11].HeaderText = "FDR Status";
				DataGridView2.Columns[12].HeaderText = "FDR Status1";
				DataGridView2.Columns[13].HeaderText = "Show Reminder";
				DataGridView2.Columns[14].HeaderText = "Accured Interest";
				DataGridView2.Columns[15].HeaderText = "Earned Interest";
				DataGridView2.Columns[16].HeaderText = "Remark1";
				DataGridView2.Columns[17].HeaderText = "Remark2";
				DataGridView2.Columns[18].HeaderText = "Remark3";
				DataGridView2.ClearSelection();
			}
			DataGridView2.Columns[0].Visible = false;
			if (DataGridView2.RowCount == 0)
			{
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
				btnDelete.Enabled = true;
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void frmVendor_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmVendor_Load(object sender, EventArgs e)
	{
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		GetFillGrid();
		if ((Operators.CompareString(Constant.loginLevel, "3", false) == 0) | (Operators.CompareString(Constant.loginLevel, "4", false) == 0))
		{
			grpTransaction.Visible = false;
		}
		else
		{
			grpTransaction.Visible = true;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
		{
			frmVendorDetail frmVendorDetail2 = new frmVendorDetail();
			frmVendorDetail2.lblType.Text = "Vendor";
			frmVendorDetail2.Text = " Vendor Add ";
			frmVendorDetail2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmVendorDetail2.txtCode.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["SrNo"].Value)).Max() + 1));
			}
			else
			{
				frmVendorDetail2.txtCode.Text = Conversions.ToString(1);
			}
			frmVendorDetail2.ShowDialog();
			frmVendorDetail2 = null;
		}
		if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
		{
			frmServantDetail frmServantDetail2 = new frmServantDetail();
			frmServantDetail2.lblType.Text = "Servant";
			frmServantDetail2.Text = " Servant Add ";
			frmServantDetail2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmServantDetail2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["Id"].Value)).Max());
			}
			else
			{
				frmServantDetail2.txtNo.Text = Conversions.ToString(0);
			}
			frmServantDetail2.ShowDialog();
			frmServantDetail2 = null;
		}
		if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
		{
			frmFDRDetail frmFDRDetail2 = new frmFDRDetail();
			frmFDRDetail2.lblType.Text = "FDR";
			frmFDRDetail2.Text = " Fixed Deposit Add ";
			frmFDRDetail2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmFDRDetail2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["Id"].Value)).Max());
			}
			else
			{
				frmFDRDetail2.txtNo.Text = Conversions.ToString(0);
			}
			frmFDRDetail2.ShowDialog();
			frmFDRDetail2 = null;
		}
		GetFillGrid();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAlterNoVendor.ShowDialog();
		checked
		{
			if (Operators.CompareString(MyProject.Forms.frmAlterNoVendor.lblBtnStatus.Text, "Y", false) == 0)
			{
				if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
				{
					int num = -1;
					frmVendorDetail frmVendorDetail2 = new frmVendorDetail();
					int num2 = DataGridView1.RowCount - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num3].Cells[1].Value.ToString().Trim(), MyProject.Forms.frmAlterNoVendor.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num = num3;
						}
						num3++;
					}
					if (num != -1)
					{
						DataGridView1.Rows[num].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num];
						frmVendorDetail2.lblType.Text = "Vendor";
						frmVendorDetail2.Text = " Vendor Alter ";
						frmVendorDetail2.btnSave.Text = "&Update";
						frmVendorDetail2.ShowDialog();
						frmVendorDetail2 = null;
					}
				}
				if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
				{
					int num6 = -1;
					frmServantDetail frmServantDetail2 = new frmServantDetail();
					int num7 = DataGridView1.RowCount - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						int num5 = num7;
						if (num9 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num8].Cells[1].Value.ToString().Trim(), MyProject.Forms.frmAlterNoVendor.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num6 = num8;
						}
						num8++;
					}
					if (num6 != -1)
					{
						DataGridView1.Rows[num6].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num6];
						frmServantDetail2.lblType.Text = "Servant";
						frmServantDetail2.Text = " Servant Alter ";
						frmServantDetail2.btnSave.Text = "&Update";
						frmServantDetail2.ShowDialog();
						frmServantDetail2 = null;
					}
				}
				if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
				{
					int num10 = -1;
					frmFDRDetail frmFDRDetail2 = new frmFDRDetail();
					int num11 = DataGridView1.RowCount - 1;
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						int num5 = num11;
						if (num13 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num12].Cells[1].Value.ToString().Trim(), MyProject.Forms.frmAlterNoVendor.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num10 = num12;
						}
						num12++;
					}
					if (num10 != -1)
					{
						DataGridView1.Rows[num10].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num10];
						frmFDRDetail2.lblType.Text = "FDR";
						frmFDRDetail2.Text = " Fixed Deposit Alter ";
						frmFDRDetail2.btnSave.Text = "&Update";
						frmFDRDetail2.ShowDialog();
						frmFDRDetail2 = null;
					}
				}
				GetFillGrid();
			}
			MyProject.Forms.frmAlterNoVendor = null;
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
				{
					int num = -1;
					frmVendorDetail frmVendorDetail2 = new frmVendorDetail();
					int num2 = DataGridView1.RowCount - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num3].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
						{
							num = num3;
						}
						num3++;
					}
					if (num != -1)
					{
						DataGridView1.Rows[num].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num];
						frmVendorDetail2.lblType.Text = "Vendor";
						frmVendorDetail2.Text = " Vendor Delete ";
						frmVendorDetail2.btnSave.Text = "&Delete";
						frmVendorDetail2.ShowDialog();
						frmVendorDetail2 = null;
					}
				}
				if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
				{
					int num6 = -1;
					frmServantDetail frmServantDetail2 = new frmServantDetail();
					int num7 = DataGridView1.RowCount - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						int num5 = num7;
						if (num9 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num8].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
						{
							num6 = num8;
						}
						num8++;
					}
					if (num6 != -1)
					{
						DataGridView1.Rows[num6].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num6];
						frmServantDetail2.lblType.Text = "Servant";
						frmServantDetail2.Text = " Servant Delete ";
						frmServantDetail2.btnSave.Text = "&Delete";
						frmServantDetail2.ShowDialog();
						frmServantDetail2 = null;
					}
				}
				if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
				{
					int num10 = -1;
					frmFDRDetail frmFDRDetail2 = new frmFDRDetail();
					int num11 = DataGridView1.RowCount - 1;
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						int num5 = num11;
						if (num13 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num12].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
						{
							num10 = num12;
						}
						num12++;
					}
					if (num10 != -1)
					{
						DataGridView1.Rows[num10].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num10];
						frmFDRDetail2.lblType.Text = "FDR";
						frmFDRDetail2.Text = " Fixed Deposit Delete ";
						frmFDRDetail2.btnSave.Text = "&Delete";
						frmFDRDetail2.ShowDialog();
						frmFDRDetail2 = null;
					}
				}
				GetFillGrid();
				if (DataGridView2.RowCount > 0)
				{
					DataGridView2.Focus();
					if (rowIndex <= DataGridView2.RowCount - 1)
					{
						DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
						DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
					}
					else
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[columnIndex].Selected = true;
						DataGridView2.CurrentCell = DataGridView2[columnIndex, DataGridView2.RowCount - 1];
					}
				}
				else
				{
					btnAdd.Focus();
				}
				return;
			}
			MyProject.Forms.frmAlterNoVendor.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmAlterNoVendor.lblBtnStatus.Text, "Y", false) == 0)
			{
				if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
				{
					int num14 = -1;
					frmVendorDetail frmVendorDetail3 = new frmVendorDetail();
					int num15 = DataGridView1.RowCount - 1;
					int num16 = 0;
					while (true)
					{
						int num17 = num16;
						int num5 = num15;
						if (num17 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num16].Cells[1].Value.ToString().Trim(), MyProject.Forms.frmAlterNoVendor.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num14 = num16;
						}
						num16++;
					}
					if (num14 != -1)
					{
						DataGridView1.Rows[num14].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num14];
						frmVendorDetail3.lblType.Text = "Vendor";
						frmVendorDetail3.Text = " Vendor Delete ";
						frmVendorDetail3.btnSave.Text = "&Delete";
						frmVendorDetail3.ShowDialog();
						frmVendorDetail3 = null;
					}
				}
				if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
				{
					int num18 = -1;
					frmServantDetail frmServantDetail3 = new frmServantDetail();
					int num19 = DataGridView1.RowCount - 1;
					int num20 = 0;
					while (true)
					{
						int num21 = num20;
						int num5 = num19;
						if (num21 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num20].Cells[1].Value.ToString().Trim(), MyProject.Forms.frmAlterNoVendor.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num18 = num20;
						}
						num20++;
					}
					if (num18 != -1)
					{
						DataGridView1.Rows[num18].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num18];
						frmServantDetail3.lblType.Text = "Servant";
						frmServantDetail3.Text = " Servant Delete ";
						frmServantDetail3.btnSave.Text = "&Delete";
						frmServantDetail3.ShowDialog();
						frmServantDetail3 = null;
					}
				}
				if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
				{
					int num22 = -1;
					frmFDRDetail frmFDRDetail3 = new frmFDRDetail();
					int num23 = DataGridView1.RowCount - 1;
					int num24 = 0;
					while (true)
					{
						int num25 = num24;
						int num5 = num23;
						if (num25 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num24].Cells[1].Value.ToString().Trim(), MyProject.Forms.frmAlterNoVendor.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num22 = num24;
						}
						num24++;
					}
					if (num22 != -1)
					{
						DataGridView1.Rows[num22].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[1, num22];
						frmFDRDetail3.lblType.Text = "FDR";
						frmFDRDetail3.Text = " Fixed Deposit Delete ";
						frmFDRDetail3.btnSave.Text = "&Delete";
						frmFDRDetail3.ShowDialog();
						frmFDRDetail3 = null;
					}
				}
				GetFillGrid();
			}
			MyProject.Forms.frmAlterNoVendor = null;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2314: Unknown result type (might be due to invalid IL or missing references)
		Cursor.Current = Cursors.WaitCursor;
		Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
		checked
		{
			short num8;
			if (Operators.CompareString(lblTrType.Text, "FDR", false) != 0)
			{
				try
				{
					Workbook workbook = application.Workbooks.Add(Missing.Value);
					Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
					application.Visible = true;
					short num = (short)(DataGridView2.RowCount - 1);
					short num2 = (short)(DataGridView2.Columns.Count - 1);
					Worksheet worksheet2 = worksheet;
					worksheet2.Cells.Select();
					worksheet2.Cells.Delete(Missing.Value);
					short num3 = num2;
					short num4 = 0;
					while (true)
					{
						short num5 = num4;
						short num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet2.Cells[1, num4 + 1], (Type)null, "Value", new object[1] { DataGridView2.Columns[num4].HeaderText }, (string[])null, (Type[])null, false, true);
						num4 = (short)unchecked(num4 + 1);
					}
					short num7 = num;
					num8 = 0;
					while (true)
					{
						short num9 = num8;
						short num6 = num7;
						if (num9 > num6)
						{
							break;
						}
						short num10 = num2;
						short num11 = 0;
						while (true)
						{
							short num12 = num11;
							num6 = num10;
							if (num12 > num6)
							{
								break;
							}
							NewLateBinding.LateSetComplex(worksheet2.Cells[num8 + 2, num11 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[num11].Value) }, (string[])null, (Type[])null, false, true);
							num11 = (short)unchecked(num11 + 1);
						}
						num8 = (short)unchecked(num8 + 1);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Size", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
					worksheet2.Cells.Columns.AutoFit();
					worksheet2.Cells.Select();
					worksheet2.Cells.EntireColumn.AutoFit();
					NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
					worksheet2 = null;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Interaction.MsgBox((object)("Export Excel Error " + ex2.Message), (MsgBoxStyle)0, (object)null);
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
					Cursor.Current = Cursors.Default;
					application = null;
				}
			}
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.ColumnCount = 19;
			DataGridView3.RowCount = 0;
			DataGridView3.Columns[0].HeaderText = "Id";
			DataGridView3.Columns[1].HeaderText = "Sr.No.";
			DataGridView3.Columns[2].HeaderText = "No";
			DataGridView3.Columns[3].HeaderText = "Rec. No.";
			DataGridView3.Columns[4].HeaderText = "Date";
			DataGridView3.Columns[5].HeaderText = "Amount";
			DataGridView3.Columns[6].HeaderText = "Maturity Date";
			DataGridView3.Columns[7].HeaderText = "Maturity Amount";
			DataGridView3.Columns[8].HeaderText = "Rate of Int.";
			DataGridView3.Columns[9].HeaderText = "Earmarked";
			DataGridView3.Columns[10].HeaderText = "Bank Name";
			DataGridView3.Columns[11].HeaderText = "FDR Status";
			DataGridView3.Columns[12].HeaderText = "FDR Status1";
			DataGridView3.Columns[13].HeaderText = "Show Reminder";
			DataGridView3.Columns[14].HeaderText = "Accured Interest";
			DataGridView3.Columns[15].HeaderText = "Earned Interest";
			DataGridView3.Columns[16].HeaderText = "Remark1";
			DataGridView3.Columns[17].HeaderText = "Remark2";
			DataGridView3.Columns[18].HeaderText = "Remark3";
			short num13 = (short)(DataGridView2.RowCount - 1);
			num8 = 0;
			while (true)
			{
				short num14 = num8;
				short num6 = num13;
				if (num14 > num6)
				{
					break;
				}
				if ((Operators.CompareString(cmbStatus.Text, "All", false) == 0) & (Operators.CompareString(cmbStatus1.Text, "All", false) == 0))
				{
					DataGridView3.Rows.Add();
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[0].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[1].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[2].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[3].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[4].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[5].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[6].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[7].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[8].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[9].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[10].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[11].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[12].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[13].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[14].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[15].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[16].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[17].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[18].Value);
				}
				else if (Operators.CompareString(cmbStatus.Text, "All", false) == 0)
				{
					if (Operators.ConditionalCompareObjectEqual((object)cmbStatus1.Text, DataGridView2.Rows[num8].Cells[12].Value, false))
					{
						DataGridView3.Rows.Add();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[0].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[1].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[2].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[3].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[4].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[5].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[6].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[7].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[8].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[9].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[10].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[11].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[12].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[13].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[14].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[15].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[16].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[17].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[18].Value);
					}
				}
				else if (Operators.CompareString(cmbStatus1.Text, "All", false) == 0)
				{
					if (Operators.ConditionalCompareObjectEqual((object)cmbStatus.Text, DataGridView2.Rows[num8].Cells[11].Value, false))
					{
						DataGridView3.Rows.Add();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[0].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[1].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[2].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[3].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[4].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[5].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[6].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[7].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[8].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[9].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[10].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[11].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[12].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[13].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[14].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[15].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[16].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[17].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[18].Value);
					}
				}
				else if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual((object)cmbStatus.Text, DataGridView2.Rows[num8].Cells[11].Value, false), Operators.CompareObjectEqual((object)cmbStatus1.Text, DataGridView2.Rows[num8].Cells[12].Value, false))))
				{
					DataGridView3.Rows.Add();
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[0].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[1].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[2].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[3].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[4].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[5].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[6].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[7].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[8].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[9].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[10].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[11].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[12].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[13].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[14].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[15].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[16].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[17].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num8].Cells[18].Value);
				}
				num8 = (short)unchecked(num8 + 1);
			}
			try
			{
				Workbook workbook2 = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet3 = (Worksheet)workbook2.Worksheets[1];
				application.Visible = true;
				short num = (short)(DataGridView3.RowCount - 1);
				short num2 = (short)(DataGridView3.Columns.Count - 1);
				Worksheet worksheet4 = worksheet3;
				worksheet4.Cells.Select();
				worksheet4.Cells.Delete(Missing.Value);
				short num15 = num2;
				short num4 = 0;
				while (true)
				{
					short num16 = num4;
					short num6 = num15;
					if (num16 > num6)
					{
						break;
					}
					NewLateBinding.LateSetComplex(worksheet4.Cells[1, num4 + 1], (Type)null, "Value", new object[1] { DataGridView3.Columns[num4].HeaderText }, (string[])null, (Type[])null, false, true);
					num4 = (short)unchecked(num4 + 1);
				}
				short num17 = num;
				num8 = 0;
				while (true)
				{
					short num18 = num8;
					short num6 = num17;
					if (num18 > num6)
					{
						break;
					}
					short num19 = num2;
					short num11 = 0;
					while (true)
					{
						short num20 = num11;
						num6 = num19;
						if (num20 > num6)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet4.Cells[num8 + 2, num11 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num8].Cells[num11].Value) }, (string[])null, (Type[])null, false, true);
						num11 = (short)unchecked(num11 + 1);
					}
					num8 = (short)unchecked(num8 + 1);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet4.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet4.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Size", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				worksheet4.Cells.Columns.AutoFit();
				worksheet4.Cells.Select();
				worksheet4.Cells.EntireColumn.AutoFit();
				NewLateBinding.LateCall(worksheet4.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				worksheet4 = null;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Interaction.MsgBox((object)("Export Excel Error " + ex4.Message), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor.Current = Cursors.Default;
				application = null;
			}
		}
	}

	private void btnPrintVoucher_Click(object sender, EventArgs e)
	{
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
			{
				int num = -1;
				frmVendorDetail frmVendorDetail2 = new frmVendorDetail();
				int num2 = DataGridView1.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num3].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
					{
						num = num3;
					}
					num3++;
				}
				if (num != -1)
				{
					DataGridView1.Rows[num].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[1, num];
					frmVendorDetail2.lblType.Text = "Vendor";
					frmVendorDetail2.Text = " Vendor Alter ";
					frmVendorDetail2.btnSave.Text = "&Update";
					frmVendorDetail2.ShowDialog();
					frmVendorDetail2 = null;
				}
			}
			if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
			{
				int num6 = -1;
				frmServantDetail frmServantDetail2 = new frmServantDetail();
				int num7 = DataGridView1.RowCount - 1;
				int num8 = 0;
				while (true)
				{
					int num9 = num8;
					int num5 = num7;
					if (num9 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num8].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
					{
						num6 = num8;
					}
					num8++;
				}
				if (num6 != -1)
				{
					DataGridView1.Rows[num6].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[1, num6];
					frmServantDetail2.lblType.Text = "Servant";
					frmServantDetail2.Text = " Servant Alter ";
					frmServantDetail2.btnSave.Text = "&Update";
					frmServantDetail2.ShowDialog();
					frmServantDetail2 = null;
				}
			}
			if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
			{
				int num10 = -1;
				frmFDRDetail frmFDRDetail2 = new frmFDRDetail();
				int num11 = DataGridView1.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num5 = num11;
					if (num13 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num12].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
					{
						num10 = num12;
					}
					num12++;
				}
				if (num10 != -1)
				{
					DataGridView1.Rows[num10].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[1, num10];
					frmFDRDetail2.lblType.Text = "FDR";
					frmFDRDetail2.Text = " Fixed Deposit Alter ";
					frmFDRDetail2.btnSave.Text = "&Update";
					frmFDRDetail2.ShowDialog();
					frmFDRDetail2 = null;
				}
			}
			GetFillGrid();
			DataGridView2.Focus();
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
		}
	}

	private void DataGridView2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			if (Operators.CompareString(lblTrType.Text, "Vendor", false) == 0)
			{
				int num = -1;
				frmVendorDetail frmVendorDetail2 = new frmVendorDetail();
				int num2 = DataGridView1.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num3].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
					{
						num = num3;
					}
					num3++;
				}
				if (num != -1)
				{
					DataGridView1.Rows[num].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[1, num];
					frmVendorDetail2.lblType.Text = "Vendor";
					frmVendorDetail2.Text = " Vendor Alter ";
					frmVendorDetail2.btnSave.Text = "&Update";
					frmVendorDetail2.ShowDialog();
					frmVendorDetail2 = null;
				}
			}
			if (Operators.CompareString(lblTrType.Text, "Servant", false) == 0)
			{
				int num6 = -1;
				frmServantDetail frmServantDetail2 = new frmServantDetail();
				int num7 = DataGridView1.RowCount - 1;
				int num8 = 0;
				while (true)
				{
					int num9 = num8;
					int num5 = num7;
					if (num9 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num8].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
					{
						num6 = num8;
					}
					num8++;
				}
				if (num6 != -1)
				{
					DataGridView1.Rows[num6].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[1, num6];
					frmServantDetail2.lblType.Text = "Servant";
					frmServantDetail2.Text = " Servant Alter ";
					frmServantDetail2.btnSave.Text = "&Update";
					frmServantDetail2.ShowDialog();
					frmServantDetail2 = null;
				}
			}
			if (Operators.CompareString(lblTrType.Text, "FDR", false) == 0)
			{
				int num10 = -1;
				frmFDRDetail frmFDRDetail2 = new frmFDRDetail();
				int num11 = DataGridView1.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num5 = num11;
					if (num13 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num12].Cells[1].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim(), false) == 0)
					{
						num10 = num12;
					}
					num12++;
				}
				if (num10 != -1)
				{
					DataGridView1.Rows[num10].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[1, num10];
					frmFDRDetail2.lblType.Text = "FDR";
					frmFDRDetail2.Text = " Fixed Deposit Alter ";
					frmFDRDetail2.btnSave.Text = "&Update";
					frmFDRDetail2.ShowDialog();
					frmFDRDetail2 = null;
				}
			}
			GetFillGrid();
			DataGridView2.Focus();
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
		}
	}

	private void rball_CheckedChanged(object sender, EventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (rball.Checked)
		{
			chkBlankVendor.Enabled = true;
			return;
		}
		if (DataGridView2.SelectedRows.Count == 1)
		{
			chkBlankVendor.Enabled = false;
			return;
		}
		Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
		rball.Checked = true;
	}

	private void rbSelected_CheckedChanged(object sender, EventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (rball.Checked)
		{
			chkBlankVendor.Enabled = true;
			return;
		}
		if (DataGridView2.SelectedRows.Count == 1)
		{
			chkBlankVendor.Enabled = false;
			return;
		}
		Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
		rball.Checked = true;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		GetFillGridExcel();
		Cursor.Current = Cursors.WaitCursor;
		Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
		checked
		{
			try
			{
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				application.Visible = true;
				short num = (short)(DataGridView5.RowCount - 1);
				short num2 = (short)(DataGridView5.Columns.Count - 1);
				Worksheet worksheet2 = worksheet;
				worksheet2.Cells.Select();
				worksheet2.Cells.Delete(Missing.Value);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "Value", new object[1] { Constant.societyname }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[2, 1], (Type)null, "Value", new object[1] { "Vendor detail report for period : " + mtxtDateFrom.Text + " to " + mtxtDateTo.Text }, (string[])null, (Type[])null, false, true);
				short num3 = num2;
				short num4 = 0;
				while (true)
				{
					short num5 = num4;
					short num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					NewLateBinding.LateSetComplex(worksheet2.Cells[3, num4 + 1], (Type)null, "Value", new object[1] { DataGridView5.Columns[num4].HeaderText }, (string[])null, (Type[])null, false, true);
					num4 = (short)unchecked(num4 + 1);
				}
				short num7 = num;
				short num8 = 0;
				while (true)
				{
					short num9 = num8;
					short num6 = num7;
					if (num9 > num6)
					{
						break;
					}
					short num10 = num2;
					short num11 = 0;
					while (true)
					{
						short num12 = num11;
						num6 = num10;
						if (num12 > num6)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet2.Cells[num8 + 4, num11 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num8].Cells[num11].Value) }, (string[])null, (Type[])null, false, true);
						if (num11 == 7 && Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(worksheet2.Cells[num8 + 4, 7], (Type)null, "value", new object[0], (string[])null, (Type[])null, (bool[])null), (object)"B", false), Operators.CompareObjectEqual(NewLateBinding.LateGet(worksheet2.Cells[num8 + 4, 7], (Type)null, "value", new object[0], (string[])null, (Type[])null, (bool[])null), (object)"G", false))))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num8 + 4, 4], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num8 + 4, 5], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Cells[num8 + 4, 6], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
							Border border = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[num8 + 4, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[num8 + 4, 6])).Borders[XlBordersIndex.xlEdgeTop];
							border.LineStyle = XlLineStyle.xlContinuous;
							border.Weight = XlBorderWeight.xlThin;
							border = null;
						}
						num11 = (short)unchecked(num11 + 1);
					}
					num8 = (short)unchecked(num8 + 1);
				}
				worksheet2.Cells.Select();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 13 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 40 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 12 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(worksheet2.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 12 }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["G:G", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 5]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView5.RowCount + 4, 5])).NumberFormat = "###,##0.00";
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 6]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView5.RowCount + 4, 6])).NumberFormat = "###,##0.00";
				Border border2 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 6])).Borders[XlBordersIndex.xlEdgeTop];
				border2.LineStyle = XlLineStyle.xlContinuous;
				border2.Weight = XlBorderWeight.xlThin;
				border2 = null;
				Border border3 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 6])).Borders[XlBordersIndex.xlEdgeBottom];
				border3.LineStyle = XlLineStyle.xlContinuous;
				border3.Weight = XlBorderWeight.xlThin;
				border3 = null;
				Border border4 = ((_Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView5.RowCount + 3, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[DataGridView5.RowCount + 3, 6])).Borders[XlBordersIndex.xlEdgeBottom];
				border4.LineStyle = XlLineStyle.xlContinuous;
				border4.Weight = XlBorderWeight.xlThin;
				border4 = null;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 6])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[2, 6])).Merge(Missing.Value);
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 6])).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				((_Worksheet)worksheet2).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[1, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[3, 6])).Font.FontStyle = "Bold";
				worksheet2 = null;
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
			}
		}
	}

	public DataSet GetFillGridExcel()
	{
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateFrom.Text);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDateTo.Text);
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.ColumnCount = 25;
		DataGridView5.RowCount = 0;
		DataGridView5.Columns[0].HeaderText = "Type-No";
		DataGridView5.Columns[1].HeaderText = "Date";
		DataGridView5.Columns[2].HeaderText = "Code";
		DataGridView5.Columns[3].HeaderText = "Particular";
		DataGridView5.Columns[4].HeaderText = "Debit";
		DataGridView5.Columns[5].HeaderText = "Credit";
		DataGridView5.Columns[6].HeaderText = "Flag";
		int num = 0;
		int num2 = 0;
		if (chkPayment.Checked & chkReceipt.Checked & chkContra.Checked & chkJV.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
		}
		checked
		{
			if (!chkPayment.Checked & !chkReceipt.Checked & !chkContra.Checked & !chkJV.Checked)
			{
				Interaction.MsgBox((object)"Please Select one type of transaction", (MsgBoxStyle)0, (object)null);
			}
			else
			{
				if (chkPayment.Checked & chkReceipt.Checked & chkContra.Checked & !chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (chkPayment.Checked & chkReceipt.Checked & !chkContra.Checked & chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (chkPayment.Checked & chkReceipt.Checked & !chkContra.Checked & !chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (chkPayment.Checked & !chkReceipt.Checked & chkContra.Checked & chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (chkPayment.Checked & !chkReceipt.Checked & !chkContra.Checked & chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (chkPayment.Checked & !chkReceipt.Checked & chkContra.Checked & !chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Ctra') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (chkPayment.Checked & !chkReceipt.Checked & !chkContra.Checked & !chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Pymt') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (!chkPayment.Checked & chkReceipt.Checked & chkContra.Checked & chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (!chkPayment.Checked & chkReceipt.Checked & chkContra.Checked & !chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (!chkPayment.Checked & chkReceipt.Checked & !chkContra.Checked & chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (!chkPayment.Checked & chkReceipt.Checked & !chkContra.Checked & !chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Rcpt') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (!chkPayment.Checked & !chkReceipt.Checked & chkContra.Checked & chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (!chkPayment.Checked & !chkReceipt.Checked & chkContra.Checked & !chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Ctra') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				if (!chkPayment.Checked & !chkReceipt.Checked & !chkContra.Checked & chkJV.Checked)
				{
					oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Jrnl') and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
				}
				System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView4.DataSource = dataTable;
				DataGridView4.ReadOnly = true;
				DataGridView4.RowHeadersVisible = false;
				DataGridView4.AllowUserToAddRows = false;
				int num3 = 0;
				int num4 = DataGridView1.RowCount - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					num = 0;
					int num8 = DataGridView4.RowCount - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num7 = num8;
						if (num10 > num7)
						{
							break;
						}
						if (!(((Operators.CompareString(DataGridView4.Rows[num9].Cells[2].Value.ToString(), "Pymt", false) == 0) | (Operators.CompareString(DataGridView4.Rows[num9].Cells[2].Value.ToString(), "Rcpt", false) == 0)) & (Operators.CompareString(DataGridView4.Rows[num9].Cells[14].Value.ToString(), "Y", false) == 0) & !chkShowBank.Checked) || 1 == 0)
						{
							if (rbSelected.Checked)
							{
								num = (DataGridView2.Rows[num5].Selected ? (num + 1) : 0);
							}
							else
							{
								if (Operators.CompareString(DataGridView1.Rows[num5].Cells[2].Value.ToString().Trim(), DataGridView4.Rows[num9].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									num++;
								}
								if (chkBlankVendor.Checked && Strings.Len(DataGridView1.Rows[num5].Cells[0].Value.ToString().Trim()) == 0)
								{
									num = 0;
								}
							}
						}
						num9++;
					}
					if (num > 0)
					{
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[2].Value.ToString().Trim();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "B";
						if (chkContactDetails.Checked)
						{
							if (Strings.Len(DataGridView1.Rows[num5].Cells[3].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "Address";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[3].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "C";
							}
							if (Strings.Len(DataGridView1.Rows[num5].Cells[4].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "Contact";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[4].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "C";
							}
							if (Strings.Len(DataGridView1.Rows[num5].Cells[5].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "Email Id";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[5].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "C";
							}
							if (Strings.Len(DataGridView1.Rows[num5].Cells[9].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "PAN No";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[9].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "C";
							}
							if (Strings.Len(DataGridView1.Rows[num5].Cells[10].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "TAN No";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[10].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "C";
							}
							if (Strings.Len(DataGridView1.Rows[num5].Cells[11].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "GSTIN";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[11].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "C";
							}
						}
						if (chkContractDetails.Checked)
						{
							if (Strings.Len(DataGridView1.Rows[num5].Cells[6].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "Contract Period";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[6].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "D";
							}
							if (Conversion.Val(DataGridView1.Rows[num5].Cells[7].Value.ToString().Trim()) != 0.0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "Contract Value";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[7].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "D";
							}
							if (Strings.Len(DataGridView1.Rows[num5].Cells[8].Value.ToString().Trim()) > 0)
							{
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "Contract Detail";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView1.Rows[num5].Cells[8].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "D";
							}
						}
						string text = "";
						string text2 = "";
						double num11 = 0.0;
						double num12 = 0.0;
						int num13 = DataGridView4.RowCount - 1;
						int num14 = 0;
						while (true)
						{
							int num15 = num14;
							num7 = num13;
							if (num15 > num7)
							{
								break;
							}
							num3 = 0;
							num3 = ((((Operators.CompareString(DataGridView4.Rows[num14].Cells[2].Value.ToString(), "Pymt", false) == 0) | (Operators.CompareString(DataGridView4.Rows[num14].Cells[2].Value.ToString(), "Rcpt", false) == 0)) & (Operators.CompareString(DataGridView4.Rows[num14].Cells[14].Value.ToString(), "Y", false) == 0) & !chkShowBank.Checked) ? 1 : 0);
							if (num3 == 0 && Operators.CompareString(DataGridView1.Rows[num5].Cells[2].Value.ToString().Trim(), DataGridView4.Rows[num14].Cells[0].Value.ToString().Trim(), false) == 0)
							{
								DataGridView5.Rows.Add();
								if (Operators.CompareString(DataGridView4.Rows[num14].Cells[2].Value.ToString().Trim(), "Jrnl", false) == 0)
								{
									DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = DataGridView4.Rows[num14].Cells[2].Value.ToString().Trim() + "-" + DataGridView4.Rows[num14].Cells[3].Value.ToString().Trim();
								}
								else
								{
									DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = DataGridView4.Rows[num14].Cells[4].Value.ToString().Trim() + "-" + DataGridView4.Rows[num14].Cells[5].Value.ToString().Trim();
								}
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = DataGridView4.Rows[num14].Cells[1].Value.ToString().Trim().Substring(0, 10);
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = DataGridView4.Rows[num14].Cells[6].Value.ToString().Trim();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView4.Rows[num14].Cells[7].Value.ToString().Trim();
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[8].Value)) > 0.0)
								{
									DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[8].Value)), 2);
									num11 += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[8].Value)), 2);
								}
								else
								{
									DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[8].Value)), 2);
									num12 += Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num14].Cells[8].Value)), 2);
								}
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "E";
								if (chkNarration.Checked)
								{
									if (num14 > 0)
									{
										if (num14 == DataGridView4.RowCount - 1)
										{
											text = "";
											text2 = DataGridView4.Rows[num14].Cells[4].Value.ToString().Trim() + "-" + DataGridView4.Rows[num14].Cells[5].Value.ToString().Trim();
										}
										else
										{
											text = DataGridView4.Rows[num14 + 1].Cells[4].Value.ToString().Trim() + "-" + DataGridView4.Rows[num14 + 1].Cells[5].Value.ToString().Trim();
											text2 = DataGridView4.Rows[num14].Cells[4].Value.ToString().Trim() + "-" + DataGridView4.Rows[num14].Cells[5].Value.ToString().Trim();
										}
									}
									if (Operators.CompareString(text, text2, false) != 0)
									{
										if (Strings.Len(DataGridView4.Rows[num14].Cells[9].Value.ToString().Trim() + "," + DataGridView4.Rows[num14].Cells[10].Value.ToString().Trim() + "," + DataGridView4.Rows[num14].Cells[11].Value.ToString().Trim()) > 2)
										{
											DataGridView5.Rows.Add();
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView4.Rows[num14].Cells[9].Value.ToString().Trim() + "," + DataGridView4.Rows[num14].Cells[10].Value.ToString().Trim() + "," + DataGridView4.Rows[num14].Cells[11].Value.ToString().Trim();
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "F";
										}
										if (Strings.Len(DataGridView4.Rows[num14].Cells[12].Value.ToString().Trim() + "," + DataGridView4.Rows[num14].Cells[13].Value.ToString().Trim()) > 2)
										{
											DataGridView5.Rows.Add();
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = DataGridView4.Rows[num14].Cells[12].Value.ToString().Trim() + "," + DataGridView4.Rows[num14].Cells[13].Value.ToString().Trim();
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = "";
											DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "F";
										}
									}
								}
							}
							num14++;
						}
						DataGridView5.Rows.Add();
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = "";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = "Total";
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = Math.Round(Conversion.Val((object)num11), 2);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = Math.Round(Conversion.Val((object)num12), 2);
						DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = "G";
					}
					num5++;
				}
				DataGridView5.Columns[0].Name = "C1";
				DataGridView5.Columns[1].Name = "C2";
				DataGridView5.Columns[2].Name = "C3";
				DataGridView5.Columns[3].Name = "C4";
				DataGridView5.Columns[4].Name = "C5";
				DataGridView5.Columns[5].Name = "C6";
				DataGridView5.Columns[6].Name = "C7";
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		GetFillGridExcel();
		System.Data.DataTable dataTable = new System.Data.DataTable();
		System.Data.DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2.Columns.Add("C7");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportVendorDetail();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)("Vendor detail report for period : " + mtxtDateFrom.Text + " to " + mtxtDateTo.Text));
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}
}
