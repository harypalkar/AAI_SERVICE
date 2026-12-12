using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmOpeningBalance : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpBalanceType")]
	private GroupBox _grpBalanceType;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("txtOpDebit")]
	private TextBox _txtOpDebit;

	[AccessedThroughProperty("txtOpCredit")]
	private TextBox _txtOpCredit;

	[AccessedThroughProperty("txtOpMemCredit")]
	private TextBox _txtOpMemCredit;

	[AccessedThroughProperty("txtOpMemDebit")]
	private TextBox _txtOpMemDebit;

	[AccessedThroughProperty("txtOpCreditDiff")]
	private TextBox _txtOpCreditDiff;

	[AccessedThroughProperty("txtOpDebitDiff")]
	private TextBox _txtOpDebitDiff;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("grpOpening")]
	private GroupBox _grpOpening;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("grpPrevious")]
	private GroupBox _grpPrevious;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtPrCredit")]
	private TextBox _txtPrCredit;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtPrDebit")]
	private TextBox _txtPrDebit;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("txtPrDebitDiff")]
	private TextBox _txtPrDebitDiff;

	[AccessedThroughProperty("txtPrCreditDiff")]
	private TextBox _txtPrCreditDiff;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("grpShowReport")]
	private GroupBox _grpShowReport;

	[AccessedThroughProperty("grpMember")]
	private GroupBox _grpMember;

	[AccessedThroughProperty("txtMemberInt")]
	private TextBox _txtMemberInt;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtMemberPrin")]
	private TextBox _txtMemberPrin;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtMemBalTotal")]
	private TextBox _txtMemBalTotal;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("btnAlter")]
	private Button _btnAlter;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("grpAccount")]
	private GroupBox _grpAccount;

	internal virtual GroupBox grpBalanceType
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBalanceType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBalanceType = value;
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual Button btnExit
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
			DataGridViewCellValidatingEventHandler value2 = DataGridView2_CellValidating;
			DataGridViewCellEventHandler value3 = DataGridView2_CellEndEdit;
			if (_DataGridView2 != null)
			{
				_DataGridView2.CellValidating -= value2;
				_DataGridView2.CellEndEdit -= value3;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.CellValidating += value2;
				_DataGridView2.CellEndEdit += value3;
			}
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

	internal virtual TextBox txtOpDebit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpDebit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpDebit = value;
		}
	}

	internal virtual TextBox txtOpCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpCredit = value;
		}
	}

	internal virtual TextBox txtOpMemCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpMemCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpMemCredit = value;
		}
	}

	internal virtual TextBox txtOpMemDebit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpMemDebit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpMemDebit = value;
		}
	}

	internal virtual TextBox txtOpCreditDiff
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpCreditDiff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpCreditDiff = value;
		}
	}

	internal virtual TextBox txtOpDebitDiff
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpDebitDiff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpDebitDiff = value;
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

	internal virtual GroupBox grpOpening
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOpening;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOpening = value;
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

	internal virtual GroupBox grpPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrevious = value;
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

	internal virtual TextBox txtPrCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrCredit = value;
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

	internal virtual TextBox txtPrDebit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrDebit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrDebit = value;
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

	internal virtual TextBox txtPrDebitDiff
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrDebitDiff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrDebitDiff = value;
		}
	}

	internal virtual TextBox txtPrCreditDiff
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrCreditDiff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrCreditDiff = value;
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

	internal virtual Button btnUpdate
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

	internal virtual GroupBox grpShowReport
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

	internal virtual GroupBox grpMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMember = value;
		}
	}

	internal virtual TextBox txtMemberInt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemberInt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemberInt = value;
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

	internal virtual TextBox txtMemberPrin
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemberPrin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemberPrin = value;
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

	internal virtual TextBox txtMemBalTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemBalTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemBalTotal = value;
		}
	}

	internal virtual Button btnAdd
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

	internal virtual Button btnAlter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAlter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAlter_Click;
			if (_btnAlter != null)
			{
				_btnAlter.Click -= value2;
			}
			_btnAlter = value;
			if (_btnAlter != null)
			{
				_btnAlter.Click += value2;
			}
		}
	}

	internal virtual Button btnDelete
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

	internal virtual GroupBox grpAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAccount = value;
		}
	}

	[DebuggerNonUserCode]
	public frmOpeningBalance()
	{
		base.KeyDown += frmOpeningBalance_KeyDown;
		base.Load += frmOpeningBalance_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmOpeningBalance));
		this.grpBalanceType = new System.Windows.Forms.GroupBox();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.txtOpDebit = new System.Windows.Forms.TextBox();
		this.txtOpCredit = new System.Windows.Forms.TextBox();
		this.txtOpMemCredit = new System.Windows.Forms.TextBox();
		this.txtOpMemDebit = new System.Windows.Forms.TextBox();
		this.txtOpCreditDiff = new System.Windows.Forms.TextBox();
		this.txtOpDebitDiff = new System.Windows.Forms.TextBox();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.grpOpening = new System.Windows.Forms.GroupBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.grpPrevious = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtPrCredit = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtPrDebit = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.txtPrDebitDiff = new System.Windows.Forms.TextBox();
		this.txtPrCreditDiff = new System.Windows.Forms.TextBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.grpMember = new System.Windows.Forms.GroupBox();
		this.txtMemBalTotal = new System.Windows.Forms.TextBox();
		this.txtMemberInt = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMemberPrin = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnAlter = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.grpAccount = new System.Windows.Forms.GroupBox();
		this.grpBalanceType.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpOpening.SuspendLayout();
		this.grpPrevious.SuspendLayout();
		this.grpVisible.SuspendLayout();
		this.grpShowReport.SuspendLayout();
		this.grpMember.SuspendLayout();
		this.grpAccount.SuspendLayout();
		this.SuspendLayout();
		this.grpBalanceType.Controls.Add(this.rb3);
		this.grpBalanceType.Controls.Add(this.rb2);
		this.grpBalanceType.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox = this.grpBalanceType;
		System.Drawing.Point location = new System.Drawing.Point(835, 25);
		groupBox.Location = location;
		this.grpBalanceType.Name = "grpBalanceType";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBalanceType;
		System.Drawing.Size size = new System.Drawing.Size(145, 139);
		groupBox2.Size = size;
		this.grpBalanceType.TabIndex = 3;
		this.grpBalanceType.TabStop = false;
		this.grpBalanceType.Text = "Balance Type";
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb3;
		location = new System.Drawing.Point(17, 97);
		radioButton.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton2 = this.rb3;
		size = new System.Drawing.Size(105, 17);
		radioButton2.Size = size;
		this.rb3.TabIndex = 10;
		this.rb3.TabStop = true;
		this.rb3.Text = "Member Balance";
		this.rb3.UseVisualStyleBackColor = true;
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb2;
		location = new System.Drawing.Point(17, 61);
		radioButton3.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton4 = this.rb2;
		size = new System.Drawing.Size(105, 17);
		radioButton4.Size = size;
		this.rb2.TabIndex = 9;
		this.rb2.TabStop = true;
		this.rb2.Text = "Income && Expen.";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb1;
		location = new System.Drawing.Point(17, 28);
		radioButton5.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton6 = this.rb1;
		size = new System.Drawing.Size(95, 17);
		radioButton6.Size = size;
		this.rb1.TabIndex = 8;
		this.rb1.TabStop = true;
		this.rb1.Text = "Balance Sheet";
		this.rb1.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnSave;
		location = new System.Drawing.Point(24, 19);
		button.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button2 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnSave.TabIndex = 14;
		this.btnSave.Text = "&Ok";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(24, 67);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 15;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(23, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 16;
		this.DataGridView1.TabStop = false;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(1, 1);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(828, 410);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 17;
		this.DataGridView2.TabStop = false;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(39, 19);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 18;
		this.DataGridView3.TabStop = false;
		this.txtOpDebit.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtOpDebit;
		location = new System.Drawing.Point(122, 26);
		textBox.Location = location;
		this.txtOpDebit.MaxLength = 80;
		this.txtOpDebit.Name = "txtOpDebit";
		System.Windows.Forms.TextBox textBox2 = this.txtOpDebit;
		size = new System.Drawing.Size(69, 20);
		textBox2.Size = size;
		this.txtOpDebit.TabIndex = 19;
		this.txtOpDebit.TabStop = false;
		this.txtOpDebit.Text = "0.00";
		this.txtOpDebit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOpCredit.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtOpCredit;
		location = new System.Drawing.Point(219, 26);
		textBox3.Location = location;
		this.txtOpCredit.MaxLength = 80;
		this.txtOpCredit.Name = "txtOpCredit";
		System.Windows.Forms.TextBox textBox4 = this.txtOpCredit;
		size = new System.Drawing.Size(69, 20);
		textBox4.Size = size;
		this.txtOpCredit.TabIndex = 20;
		this.txtOpCredit.TabStop = false;
		this.txtOpCredit.Text = "0.00";
		this.txtOpCredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOpMemCredit.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtOpMemCredit;
		location = new System.Drawing.Point(219, 52);
		textBox5.Location = location;
		this.txtOpMemCredit.MaxLength = 80;
		this.txtOpMemCredit.Name = "txtOpMemCredit";
		System.Windows.Forms.TextBox textBox6 = this.txtOpMemCredit;
		size = new System.Drawing.Size(69, 20);
		textBox6.Size = size;
		this.txtOpMemCredit.TabIndex = 22;
		this.txtOpMemCredit.TabStop = false;
		this.txtOpMemCredit.Text = "0.00";
		this.txtOpMemCredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOpMemDebit.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtOpMemDebit;
		location = new System.Drawing.Point(122, 52);
		textBox7.Location = location;
		this.txtOpMemDebit.MaxLength = 80;
		this.txtOpMemDebit.Name = "txtOpMemDebit";
		System.Windows.Forms.TextBox textBox8 = this.txtOpMemDebit;
		size = new System.Drawing.Size(69, 20);
		textBox8.Size = size;
		this.txtOpMemDebit.TabIndex = 21;
		this.txtOpMemDebit.TabStop = false;
		this.txtOpMemDebit.Text = "0.00";
		this.txtOpMemDebit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOpCreditDiff.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtOpCreditDiff;
		location = new System.Drawing.Point(219, 78);
		textBox9.Location = location;
		this.txtOpCreditDiff.MaxLength = 80;
		this.txtOpCreditDiff.Name = "txtOpCreditDiff";
		System.Windows.Forms.TextBox textBox10 = this.txtOpCreditDiff;
		size = new System.Drawing.Size(69, 20);
		textBox10.Size = size;
		this.txtOpCreditDiff.TabIndex = 24;
		this.txtOpCreditDiff.TabStop = false;
		this.txtOpCreditDiff.Text = "0.00";
		this.txtOpCreditDiff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOpDebitDiff.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtOpDebitDiff;
		location = new System.Drawing.Point(122, 78);
		textBox11.Location = location;
		this.txtOpDebitDiff.MaxLength = 80;
		this.txtOpDebitDiff.Name = "txtOpDebitDiff";
		System.Windows.Forms.TextBox textBox12 = this.txtOpDebitDiff;
		size = new System.Drawing.Size(69, 20);
		textBox12.Size = size;
		this.txtOpDebitDiff.TabIndex = 23;
		this.txtOpDebitDiff.TabStop = false;
		this.txtOpDebitDiff.Text = "0.00";
		this.txtOpDebitDiff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(55, 19);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 29;
		this.DataGridView4.TabStop = false;
		this.grpOpening.Controls.Add(this.Label13);
		this.grpOpening.Controls.Add(this.Label9);
		this.grpOpening.Controls.Add(this.txtOpCredit);
		this.grpOpening.Controls.Add(this.Label10);
		this.grpOpening.Controls.Add(this.txtOpDebit);
		this.grpOpening.Controls.Add(this.Label11);
		this.grpOpening.Controls.Add(this.Label12);
		this.grpOpening.Controls.Add(this.txtOpMemDebit);
		this.grpOpening.Controls.Add(this.txtOpMemCredit);
		this.grpOpening.Controls.Add(this.txtOpDebitDiff);
		this.grpOpening.Controls.Add(this.txtOpCreditDiff);
		System.Windows.Forms.GroupBox groupBox3 = this.grpOpening;
		location = new System.Drawing.Point(381, 427);
		groupBox3.Location = location;
		this.grpOpening.Name = "grpOpening";
		System.Windows.Forms.GroupBox groupBox4 = this.grpOpening;
		size = new System.Drawing.Size(310, 113);
		groupBox4.Size = size;
		this.grpOpening.TabIndex = 30;
		this.grpOpening.TabStop = false;
		this.grpOpening.Text = "Opening Balance";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label = this.Label13;
		location = new System.Drawing.Point(16, 55);
		label.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label2 = this.Label13;
		size = new System.Drawing.Size(87, 13);
		label2.Size = size;
		this.Label13.TabIndex = 37;
		this.Label13.Text = "Member Balance";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label9;
		location = new System.Drawing.Point(16, 81);
		label3.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label4 = this.Label9;
		size = new System.Drawing.Size(56, 13);
		label4.Size = size;
		this.Label9.TabIndex = 36;
		this.Label9.Text = "Difference";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label10;
		location = new System.Drawing.Point(16, 32);
		label5.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label6 = this.Label10;
		size = new System.Drawing.Size(31, 13);
		label6.Size = size;
		this.Label10.TabIndex = 35;
		this.Label10.Text = "Total";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label11;
		location = new System.Drawing.Point(238, 0);
		label7.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label8 = this.Label11;
		size = new System.Drawing.Size(34, 13);
		label8.Size = size;
		this.Label11.TabIndex = 34;
		this.Label11.Text = "Credit";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label12;
		location = new System.Drawing.Point(159, 0);
		label9.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label10 = this.Label12;
		size = new System.Drawing.Size(32, 13);
		label10.Size = size;
		this.Label12.TabIndex = 33;
		this.Label12.Text = "Debit";
		this.grpPrevious.Controls.Add(this.Label6);
		this.grpPrevious.Controls.Add(this.txtPrCredit);
		this.grpPrevious.Controls.Add(this.Label7);
		this.grpPrevious.Controls.Add(this.txtPrDebit);
		this.grpPrevious.Controls.Add(this.Label8);
		this.grpPrevious.Controls.Add(this.Label14);
		this.grpPrevious.Controls.Add(this.txtPrDebitDiff);
		this.grpPrevious.Controls.Add(this.txtPrCreditDiff);
		System.Windows.Forms.GroupBox groupBox5 = this.grpPrevious;
		location = new System.Drawing.Point(381, 427);
		groupBox5.Location = location;
		this.grpPrevious.Name = "grpPrevious";
		System.Windows.Forms.GroupBox groupBox6 = this.grpPrevious;
		size = new System.Drawing.Size(310, 113);
		groupBox6.Size = size;
		this.grpPrevious.TabIndex = 38;
		this.grpPrevious.TabStop = false;
		this.grpPrevious.Text = "Previous Balance";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(16, 81);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(56, 13);
		label12.Size = size;
		this.Label6.TabIndex = 36;
		this.Label6.Text = "Difference";
		this.txtPrCredit.Enabled = false;
		System.Windows.Forms.TextBox textBox13 = this.txtPrCredit;
		location = new System.Drawing.Point(219, 26);
		textBox13.Location = location;
		this.txtPrCredit.MaxLength = 80;
		this.txtPrCredit.Name = "txtPrCredit";
		System.Windows.Forms.TextBox textBox14 = this.txtPrCredit;
		size = new System.Drawing.Size(69, 20);
		textBox14.Size = size;
		this.txtPrCredit.TabIndex = 20;
		this.txtPrCredit.TabStop = false;
		this.txtPrCredit.Text = "0.00";
		this.txtPrCredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(16, 32);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(31, 13);
		label14.Size = size;
		this.Label7.TabIndex = 35;
		this.Label7.Text = "Total";
		this.txtPrDebit.Enabled = false;
		System.Windows.Forms.TextBox textBox15 = this.txtPrDebit;
		location = new System.Drawing.Point(122, 26);
		textBox15.Location = location;
		this.txtPrDebit.MaxLength = 80;
		this.txtPrDebit.Name = "txtPrDebit";
		System.Windows.Forms.TextBox textBox16 = this.txtPrDebit;
		size = new System.Drawing.Size(69, 20);
		textBox16.Size = size;
		this.txtPrDebit.TabIndex = 19;
		this.txtPrDebit.TabStop = false;
		this.txtPrDebit.Text = "0.00";
		this.txtPrDebit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(238, 0);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(34, 13);
		label16.Size = size;
		this.Label8.TabIndex = 34;
		this.Label8.Text = "Credit";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label14;
		location = new System.Drawing.Point(159, 0);
		label17.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label18 = this.Label14;
		size = new System.Drawing.Size(32, 13);
		label18.Size = size;
		this.Label14.TabIndex = 33;
		this.Label14.Text = "Debit";
		System.Windows.Forms.TextBox textBox17 = this.txtPrDebitDiff;
		location = new System.Drawing.Point(122, 78);
		textBox17.Location = location;
		this.txtPrDebitDiff.MaxLength = 80;
		this.txtPrDebitDiff.Name = "txtPrDebitDiff";
		System.Windows.Forms.TextBox textBox18 = this.txtPrDebitDiff;
		size = new System.Drawing.Size(69, 20);
		textBox18.Size = size;
		this.txtPrDebitDiff.TabIndex = 23;
		this.txtPrDebitDiff.TabStop = false;
		this.txtPrDebitDiff.Text = "0.00";
		this.txtPrDebitDiff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPrCreditDiff.Enabled = false;
		System.Windows.Forms.TextBox textBox19 = this.txtPrCreditDiff;
		location = new System.Drawing.Point(219, 78);
		textBox19.Location = location;
		this.txtPrCreditDiff.MaxLength = 80;
		this.txtPrCreditDiff.Name = "txtPrCreditDiff";
		System.Windows.Forms.TextBox textBox20 = this.txtPrCreditDiff;
		size = new System.Drawing.Size(69, 20);
		textBox20.Size = size;
		this.txtPrCreditDiff.TabIndex = 24;
		this.txtPrCreditDiff.TabStop = false;
		this.txtPrCreditDiff.Text = "0.00";
		this.txtPrCreditDiff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView4);
		System.Windows.Forms.GroupBox groupBox7 = this.grpVisible;
		location = new System.Drawing.Point(12, 417);
		groupBox7.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox8 = this.grpVisible;
		size = new System.Drawing.Size(18, 10);
		groupBox8.Size = size;
		this.grpVisible.TabIndex = 39;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(859, 459);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnUpdate.TabIndex = 40;
		this.btnUpdate.Text = "&Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(859, 498);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnCancel.TabIndex = 41;
		this.btnCancel.Text = "Cance&l";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.grpShowReport.Controls.Add(this.btnSave);
		this.grpShowReport.Controls.Add(this.btnExit);
		System.Windows.Forms.GroupBox groupBox9 = this.grpShowReport;
		location = new System.Drawing.Point(835, 170);
		groupBox9.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox10 = this.grpShowReport;
		size = new System.Drawing.Size(145, 115);
		groupBox10.Size = size;
		this.grpShowReport.TabIndex = 42;
		this.grpShowReport.TabStop = false;
		this.grpMember.Controls.Add(this.txtMemBalTotal);
		this.grpMember.Controls.Add(this.txtMemberInt);
		this.grpMember.Controls.Add(this.Label2);
		this.grpMember.Controls.Add(this.txtMemberPrin);
		this.grpMember.Controls.Add(this.Label3);
		this.grpMember.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox11 = this.grpMember;
		location = new System.Drawing.Point(381, 427);
		groupBox11.Location = location;
		this.grpMember.Name = "grpMember";
		System.Windows.Forms.GroupBox groupBox12 = this.grpMember;
		size = new System.Drawing.Size(417, 53);
		groupBox12.Size = size;
		this.grpMember.TabIndex = 39;
		this.grpMember.TabStop = false;
		this.grpMember.Text = "Member Balance Balance";
		this.txtMemBalTotal.Enabled = false;
		this.txtMemBalTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMemBalTotal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.TextBox textBox21 = this.txtMemBalTotal;
		location = new System.Drawing.Point(316, 26);
		textBox21.Location = location;
		this.txtMemBalTotal.MaxLength = 80;
		this.txtMemBalTotal.Name = "txtMemBalTotal";
		System.Windows.Forms.TextBox textBox22 = this.txtMemBalTotal;
		size = new System.Drawing.Size(69, 20);
		textBox22.Size = size;
		this.txtMemBalTotal.TabIndex = 36;
		this.txtMemBalTotal.TabStop = false;
		this.txtMemBalTotal.Text = "0.00";
		this.txtMemBalTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtMemberInt.Enabled = false;
		this.txtMemberInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMemberInt.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.TextBox textBox23 = this.txtMemberInt;
		location = new System.Drawing.Point(219, 26);
		textBox23.Location = location;
		this.txtMemberInt.MaxLength = 80;
		this.txtMemberInt.Name = "txtMemberInt";
		System.Windows.Forms.TextBox textBox24 = this.txtMemberInt;
		size = new System.Drawing.Size(69, 20);
		textBox24.Size = size;
		this.txtMemberInt.TabIndex = 20;
		this.txtMemberInt.TabStop = false;
		this.txtMemberInt.Text = "0.00";
		this.txtMemberInt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(16, 32);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(31, 13);
		label20.Size = size;
		this.Label2.TabIndex = 35;
		this.Label2.Text = "Total";
		this.txtMemberPrin.Enabled = false;
		this.txtMemberPrin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMemberPrin.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.TextBox textBox25 = this.txtMemberPrin;
		location = new System.Drawing.Point(122, 26);
		textBox25.Location = location;
		this.txtMemberPrin.MaxLength = 80;
		this.txtMemberPrin.Name = "txtMemberPrin";
		System.Windows.Forms.TextBox textBox26 = this.txtMemberPrin;
		size = new System.Drawing.Size(69, 20);
		textBox26.Size = size;
		this.txtMemberPrin.TabIndex = 19;
		this.txtMemberPrin.TabStop = false;
		this.txtMemberPrin.Text = "0.00";
		this.txtMemberPrin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label3;
		location = new System.Drawing.Point(238, 0);
		label21.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label22 = this.Label3;
		size = new System.Drawing.Size(42, 13);
		label22.Size = size;
		this.Label3.TabIndex = 34;
		this.Label3.Text = "Interest";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label4;
		location = new System.Drawing.Point(144, 0);
		label23.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label24 = this.Label4;
		size = new System.Drawing.Size(47, 13);
		label24.Size = size;
		this.Label4.TabIndex = 33;
		this.Label4.Text = "Principle";
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnAdd;
		location = new System.Drawing.Point(26, 19);
		button9.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button10 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnAdd.TabIndex = 43;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnAlter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnAlter;
		location = new System.Drawing.Point(26, 58);
		button11.Location = location;
		this.btnAlter.Name = "btnAlter";
		System.Windows.Forms.Button button12 = this.btnAlter;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnAlter.TabIndex = 44;
		this.btnAlter.Text = "&Alter";
		this.btnAlter.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(26, 97);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button14.Size = size;
		this.btnDelete.TabIndex = 45;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.grpAccount.Controls.Add(this.btnAdd);
		this.grpAccount.Controls.Add(this.btnDelete);
		this.grpAccount.Controls.Add(this.btnAlter);
		System.Windows.Forms.GroupBox groupBox13 = this.grpAccount;
		location = new System.Drawing.Point(835, 291);
		groupBox13.Location = location;
		this.grpAccount.Name = "grpAccount";
		System.Windows.Forms.GroupBox groupBox14 = this.grpAccount;
		size = new System.Drawing.Size(145, 149);
		groupBox14.Size = size;
		this.grpAccount.TabIndex = 46;
		this.grpAccount.TabStop = false;
		this.grpAccount.Text = "Account";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpAccount);
		this.Controls.Add(this.grpMember);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.grpPrevious);
		this.Controls.Add(this.grpOpening);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.grpBalanceType);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmOpeningBalance";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Opening Balance";
		this.grpBalanceType.ResumeLayout(false);
		this.grpBalanceType.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpOpening.ResumeLayout(false);
		this.grpOpening.PerformLayout();
		this.grpPrevious.ResumeLayout(false);
		this.grpPrevious.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpShowReport.ResumeLayout(false);
		this.grpMember.ResumeLayout(false);
		this.grpMember.PerformLayout();
		this.grpAccount.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmOpeningBalance_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void frmOpeningBalance_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		rb1.Checked = true;
		if (rb1.Checked)
		{
			grpOpening.Visible = true;
			grpPrevious.Visible = false;
			grpMember.Visible = false;
		}
		if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
		{
			rb3.Visible = false;
		}
		else
		{
			rb3.Visible = true;
		}
		btnExit.Enabled = true;
		btnSave.Enabled = true;
		grpBalanceType.Enabled = true;
		btnAdd.Enabled = false;
		btnAlter.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnCancel.Enabled = false;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		GetFillGrid();
		GetTotal();
		if (rb1.Checked)
		{
			grpOpening.Visible = true;
			grpPrevious.Visible = false;
			grpMember.Visible = false;
		}
		if (rb2.Checked)
		{
			grpOpening.Visible = false;
			grpPrevious.Visible = true;
			grpMember.Visible = false;
		}
		if (rb3.Checked)
		{
			grpOpening.Visible = false;
			grpPrevious.Visible = false;
			grpMember.Visible = true;
		}
		btnExit.Enabled = false;
		btnSave.Enabled = false;
		grpBalanceType.Enabled = false;
		if (rb1.Checked | rb2.Checked)
		{
			btnAdd.Enabled = true;
			btnAlter.Enabled = true;
			btnDelete.Enabled = true;
		}
		btnUpdate.Enabled = true;
		btnCancel.Enabled = true;
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (rb1.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.GrpMainId, SocMainGroup.MainGroupName, SocAccountMain.SocGroupId, SocGroup.GrpName, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal, SocAccount.Pr_Bal, SocAccount.Cl_Bal FROM ((SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocGroup ON SocAccountMain.SocGroupId = SocGroup.SocGroupId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId WHERE (((SocAccountMain.GrpMainId)=1 Or (SocAccountMain.GrpMainId)=2)) ORDER BY SocAccountMain.GrpMainId, SocGroup.GrpName, SocAccount.AccCode", oleDbConnection);
		}
		if (rb2.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.GrpMainId, SocMainGroup.MainGroupName, SocAccountMain.SocGroupId, SocGroup.GrpName, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal, SocAccount.Pr_Bal, SocAccount.Cl_Bal FROM ((SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocGroup ON SocAccountMain.SocGroupId = SocGroup.SocGroupId) INNER JOIN SocMainGroup ON SocAccountMain.GrpMainId = SocMainGroup.GrpMainId WHERE (((SocAccountMain.GrpMainId)=3 Or (SocAccountMain.GrpMainId)=4)) ORDER BY SocAccountMain.GrpMainId, SocGroup.GrpName, SocAccount.AccCode", oleDbConnection);
		}
		if (rb3.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.SocMemId, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocMember.Op_Prin+SocMember.Op_Int AS Expr1, SocMember.Cl_Prin, SocMember.Cl_Int FROM SocMember ORDER BY SocMember.MemCode", oleDbConnection);
		}
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT Sum(SocMember.Op_Prin+SocMember.Op_Int) AS SumOfOp_Prin FROM SocMember WHERE (((SocMember.Op_Prin+SocMember.Op_Int)>=0))", oleDbConnection);
		dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[0].Value)))
		{
			txtOpMemDebit.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[0].Value)));
		}
		else
		{
			txtOpMemDebit.Text = "0.00";
		}
		oleDbDataAdapter = new OleDbDataAdapter("SELECT Sum(SocMember.Op_Prin+SocMember.Op_Int) AS SumOfOp_Prin FROM SocMember WHERE (((SocMember.Op_Prin+SocMember.Op_Int)<0))", oleDbConnection);
		dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView4.DataSource = dataTable;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		oleDbConnection.Close();
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[0].Cells[0].Value)))
		{
			txtOpMemCredit.Text = Conversions.ToString(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[0].Cells[0].Value)));
		}
		else
		{
			txtOpMemCredit.Text = "0.00";
		}
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 15;
		DataGridView2.RowCount = 0;
		DataGridView2.Columns[5].HeaderText = "Code";
		DataGridView2.Columns[6].HeaderText = "Name";
		if (rb1.Checked | rb2.Checked)
		{
			DataGridView2.Columns[10].HeaderText = "Op.Debit";
			DataGridView2.Columns[11].HeaderText = "Op.Credit";
			DataGridView2.Columns[12].HeaderText = "Prev.Debit";
			DataGridView2.Columns[13].HeaderText = "Prev.Credit";
		}
		if (rb3.Checked)
		{
			DataGridView2.Columns[10].HeaderText = "Op.Prin.";
			DataGridView2.Columns[11].HeaderText = "Op.Int.";
			DataGridView2.Columns[12].HeaderText = "Total";
		}
		DataGridView2.Columns[10].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[11].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[12].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[13].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[10].ValueType = typeof(double);
		DataGridView2.Columns[11].ValueType = typeof(double);
		DataGridView2.Columns[12].ValueType = typeof(double);
		DataGridView2.Columns[13].ValueType = typeof(double);
		DataGridView2.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[0].Visible = false;
		DataGridView2.Columns[1].Visible = false;
		DataGridView2.Columns[2].Visible = false;
		DataGridView2.Columns[3].Visible = false;
		DataGridView2.Columns[4].Visible = false;
		DataGridView2.Columns[7].Visible = false;
		DataGridView2.Columns[8].Visible = false;
		DataGridView2.Columns[9].Visible = false;
		DataGridView2.Columns[14].Visible = false;
		DataGridView2.Columns[5].ReadOnly = true;
		DataGridView2.Columns[6].ReadOnly = true;
		if (rb1.Checked)
		{
			DataGridView2.Columns[12].ReadOnly = false;
			DataGridView2.Columns[10].Visible = true;
			DataGridView2.Columns[11].Visible = true;
			DataGridView2.Columns[12].Visible = false;
			DataGridView2.Columns[13].Visible = false;
		}
		if (rb2.Checked)
		{
			DataGridView2.Columns[12].ReadOnly = false;
			DataGridView2.Columns[10].Visible = false;
			DataGridView2.Columns[11].Visible = false;
			DataGridView2.Columns[12].Visible = true;
			DataGridView2.Columns[13].Visible = true;
		}
		if (rb3.Checked)
		{
			DataGridView2.Columns[12].ReadOnly = true;
			DataGridView2.Columns[10].Visible = true;
			DataGridView2.Columns[11].Visible = true;
			DataGridView2.Columns[12].Visible = true;
			DataGridView2.Columns[13].Visible = false;
		}
		DataGridView2.Columns[5].Width = 50;
		DataGridView2.Columns[6].Width = 450;
		if (rb3.Checked)
		{
			DataGridView2.Columns[10].Width = 100;
			DataGridView2.Columns[11].Width = 100;
			DataGridView2.Columns[12].Width = 100;
			DataGridView2.Columns[13].Width = 100;
		}
		else
		{
			DataGridView2.Columns[10].Width = 150;
			DataGridView2.Columns[11].Width = 150;
			DataGridView2.Columns[12].Width = 150;
			DataGridView2.Columns[13].Width = 150;
		}
		int num = 0;
		checked
		{
			if (rb1.Checked | rb2.Checked)
			{
				if (DataGridView1.RowCount >= 0)
				{
					num = Conversions.ToInteger(DataGridView1.Rows[0].Cells[3].Value);
					DataGridView2.Rows.Add();
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = "O";
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[0].Cells[3].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject((object)" ( ", DataGridView1.Rows[0].Cells[2].Value), (object)" ) "), DataGridView1.Rows[0].Cells[4].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
					DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
					DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
					DataGridView2.Rows[DataGridView2.RowCount - 1].ReadOnly = true;
				}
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
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView1.Rows[num3].Cells[3].Value, (object)num, false) && num3 != 0)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = "C";
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3 - 1].Cells[3].Value);
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = "Group Total";
						DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
						DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
						DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
						DataGridView2.Rows[DataGridView2.RowCount - 1].ReadOnly = true;
						DataGridView2.Rows.Add();
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = "O";
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[3].Value);
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject((object)" ( ", DataGridView1.Rows[num3].Cells[2].Value), (object)" ) "), DataGridView1.Rows[num3].Cells[4].Value);
						DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
						DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
						DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
						DataGridView2.Rows[DataGridView2.RowCount - 1].ReadOnly = true;
					}
					DataGridView2.Rows.Add();
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = "T";
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[0].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[1].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[2].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[3].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[4].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[5].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[6].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[7].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[8].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[9].Value);
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[7].Value)) >= 0.0)
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[7].Value);
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[11].Value = 0;
					}
					else
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[10].Value = 0;
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[11].Value = Operators.NegateObject(DataGridView1.Rows[num3].Cells[7].Value);
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[8].Value)) >= 0.0)
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[8].Value);
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[13].Value = 0;
					}
					else
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[13].Value = Operators.NegateObject(DataGridView1.Rows[num3].Cells[8].Value);
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[12].Value = 0;
					}
					num = Conversions.ToInteger(DataGridView1.Rows[num3].Cells[3].Value);
					num3++;
				}
				DataGridView2.Rows.Add();
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = "C";
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = "Group Total";
				DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
				DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
				DataGridView2.Rows[DataGridView2.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
				DataGridView2.Rows[DataGridView2.RowCount - 1].ReadOnly = true;
			}
			if (rb3.Checked)
			{
				int num6 = DataGridView1.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					DataGridView2.Rows.Add();
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = "T";
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[1].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[2].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[3].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[4].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[6].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[7].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[3].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[4].Value);
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[5].Value);
					num7++;
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetTotal()
	{
		checked
		{
			if (rb3.Checked)
			{
				double num = 0.0;
				double num2 = 0.0;
				int num3 = DataGridView2.RowCount - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num4].Cells[10].Value));
					num2 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num4].Cells[11].Value));
					DataGridView2.Rows[num4].Cells[12].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num4].Cells[10].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num4].Cells[11].Value));
					num4++;
				}
				txtMemberPrin.Text = Conversions.ToString(num);
				txtMemberInt.Text = Conversions.ToString(num2);
				txtMemBalTotal.Text = Conversions.ToString(Conversion.Val((object)num) + Conversion.Val((object)num2));
			}
			if (rb1.Checked | rb2.Checked)
			{
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = 0.0;
				double num14 = 0.0;
				int num15 = DataGridView2.RowCount - 1;
				int num16 = 0;
				while (true)
				{
					int num17 = num16;
					int num6 = num15;
					if (num17 > num6)
					{
						break;
					}
					if (Operators.CompareString(DataGridView2.Rows[num16].Cells[14].Value.ToString(), "O", false) == 0)
					{
						num7 = 0.0;
						num8 = 0.0;
						num9 = 0.0;
						num10 = 0.0;
					}
					if (Operators.CompareString(DataGridView2.Rows[num16].Cells[14].Value.ToString(), "T", false) == 0)
					{
						num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[10].Value));
						num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[11].Value));
						num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[12].Value));
						num10 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[13].Value));
						num11 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[10].Value));
						num12 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[11].Value));
						num13 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[12].Value));
						num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[13].Value));
					}
					if (Operators.CompareString(DataGridView2.Rows[num16].Cells[14].Value.ToString(), "C", false) == 0)
					{
						DataGridView2.Rows[num16].Cells[10].Value = num7;
						DataGridView2.Rows[num16].Cells[11].Value = num8;
						DataGridView2.Rows[num16].Cells[12].Value = num9;
						DataGridView2.Rows[num16].Cells[13].Value = num10;
					}
					num16++;
				}
				txtOpDebit.Text = Conversions.ToString(num11);
				txtOpCredit.Text = Conversions.ToString(num12);
				txtPrDebit.Text = Conversions.ToString(num13);
				txtPrCredit.Text = Conversions.ToString(num14);
				double num18 = Conversion.Val(txtOpDebit.Text) - Conversion.Val(txtOpCredit.Text) + Conversion.Val(txtOpMemDebit.Text) - Conversion.Val(txtOpMemCredit.Text);
				double num19 = Conversion.Val(txtPrDebit.Text) - Conversion.Val(txtPrCredit.Text);
				if (num18 >= 0.0)
				{
					txtOpDebitDiff.Text = Conversions.ToString(0);
					txtOpCreditDiff.Text = Conversions.ToString(num18);
				}
				else
				{
					txtOpDebitDiff.Text = Conversions.ToString(0.0 - num18);
					txtOpCreditDiff.Text = Conversions.ToString(0);
				}
				if (num19 >= 0.0)
				{
					txtPrDebitDiff.Text = Conversions.ToString(0);
					txtPrCreditDiff.Text = Conversions.ToString(num19);
				}
				else
				{
					txtPrDebitDiff.Text = Conversions.ToString(0.0 - num19);
					txtPrCreditDiff.Text = Conversions.ToString(0);
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string cmdText = "";
		OleDbCommand oleDbCommand = new OleDbCommand();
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
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value)) != 0.0)
				{
					if (rb1.Checked)
					{
						cmdText = "update SocAccount set Op_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
					}
					if (rb2.Checked)
					{
						cmdText = "update SocAccount set Pr_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[13].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
					}
					if (rb3.Checked)
					{
						cmdText = "update SocMember set Op_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2)) + "', Op_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value)), 2)) + "', Cl_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value)), 2)) + "' where SocMemId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
					}
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				num2++;
			}
			Close();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		rb1.Checked = true;
		if (rb1.Checked)
		{
			grpOpening.Visible = true;
			grpPrevious.Visible = false;
			grpMember.Visible = false;
		}
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 15;
		DataGridView2.RowCount = 0;
		btnExit.Enabled = true;
		btnSave.Enabled = true;
		grpBalanceType.Enabled = true;
		btnAdd.Enabled = false;
		btnAlter.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnCancel.Enabled = false;
	}

	private void DataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		GetTotal();
	}

	private void DataGridView2_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		if (!Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[e.RowIndex].Cells[14].Value, (object)"T", false) || !((e.ColumnIndex >= 10) & (e.ColumnIndex <= 13)))
		{
			return;
		}
		if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.FormattedValue)))
		{
			DataGridView2.Rows[e.RowIndex].ErrorText = "only numeric value.";
			btnAdd.Enabled = false;
			btnAlter.Enabled = false;
			btnDelete.Enabled = false;
			btnUpdate.Enabled = false;
			btnCancel.Enabled = false;
			e.Cancel = true;
		}
		else
		{
			if (rb1.Checked | rb2.Checked)
			{
				btnAdd.Enabled = true;
				btnAlter.Enabled = true;
				btnDelete.Enabled = true;
			}
			btnUpdate.Enabled = true;
			btnCancel.Enabled = true;
		}
	}

	private void btnAlter_Click(object sender, EventArgs e)
	{
		if (DataGridView2.SelectedCells.Count != 1)
		{
			return;
		}
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		MyProject.Forms.UpdateChangesDialog.ShowDialog();
		checked
		{
			if (Operators.CompareString(MyProject.Forms.UpdateChangesDialog.lblResult.Text, "1", false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = "";
				OleDbCommand oleDbCommand = new OleDbCommand();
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
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value)) != 0.0)
					{
						if (rb1.Checked)
						{
							cmdText = "update SocAccount set Op_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						if (rb2.Checked)
						{
							cmdText = "update SocAccount set Pr_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[13].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						if (rb3.Checked)
						{
							cmdText = "update SocMember set Op_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2)) + "', Op_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value)), 2)) + "', Cl_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value)), 2)) + "' where SocMemId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num2++;
				}
			}
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
			if (Operators.CompareString(DataGridView2.CurrentRow.Cells[14].Value.ToString().Trim(), "T", false) == 0)
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView2.CurrentRow.Cells[5].Value.ToString().Trim();
				frmAccountDetailDirect2.Text = " Account Update ";
				frmAccountDetailDirect2.btnSave.Text = "&Update";
				frmAccountDetailDirect2.ShowDialog();
				frmAccountDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.Refresh();
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				GetFillGrid();
				GetTotal();
				DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
				DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
			}
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		MyProject.Forms.UpdateChangesDialog.ShowDialog();
		checked
		{
			if (Operators.CompareString(MyProject.Forms.UpdateChangesDialog.lblResult.Text, "1", false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = "";
				OleDbCommand oleDbCommand = new OleDbCommand();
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
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value)) != 0.0)
					{
						if (rb1.Checked)
						{
							cmdText = "update SocAccount set Op_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						if (rb2.Checked)
						{
							cmdText = "update SocAccount set Pr_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[13].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						if (rb3.Checked)
						{
							cmdText = "update SocMember set Op_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2)) + "', Op_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value)), 2)) + "', Cl_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value)), 2)) + "' where SocMemId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num2++;
				}
			}
			frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
			frmAccountDetailDirect2.Text = " New Account Creation ";
			frmAccountDetailDirect2.btnSave.Text = "&Save";
			frmAccountDetailDirect2.ShowDialog();
			frmAccountDetailDirect2 = null;
			MyProject.Forms.frmConstantGrid.Refresh();
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			GetFillGrid();
			GetTotal();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		if (DataGridView2.SelectedCells.Count != 1)
		{
			return;
		}
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		MyProject.Forms.UpdateChangesDialog.ShowDialog();
		checked
		{
			if (Operators.CompareString(MyProject.Forms.UpdateChangesDialog.lblResult.Text, "1", false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = "";
				OleDbCommand oleDbCommand = new OleDbCommand();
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
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value)) != 0.0)
					{
						if (rb1.Checked)
						{
							cmdText = "update SocAccount set Op_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						if (rb2.Checked)
						{
							cmdText = "update SocAccount set Pr_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[13].Value)), 2)) + "' where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						if (rb3.Checked)
						{
							cmdText = "update SocMember set Op_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2)) + "', Op_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2)) + "', Cl_Prin = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value)), 2)) + "', Cl_Int = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value)), 2)) + "' where SocMemId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))) + "";
						}
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num2++;
				}
			}
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
			if (Operators.CompareString(DataGridView2.CurrentRow.Cells[14].Value.ToString().Trim(), "T", false) == 0)
			{
				frmAccountDetailDirect frmAccountDetailDirect2 = new frmAccountDetailDirect();
				frmAccountDetailDirect2.lblAccountCode.Text = DataGridView2.CurrentRow.Cells[5].Value.ToString().Trim();
				frmAccountDetailDirect2.Text = " Account Delete ";
				frmAccountDetailDirect2.btnSave.Text = "&Delete";
				frmAccountDetailDirect2.ShowDialog();
				frmAccountDetailDirect2 = null;
				MyProject.Forms.frmConstantGrid.Refresh();
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				GetFillGrid();
				GetTotal();
			}
		}
	}
}
