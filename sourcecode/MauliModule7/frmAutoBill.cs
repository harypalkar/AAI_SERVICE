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
public class frmAutoBill : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("mtxtBillDate")]
	private MaskedTextBox _mtxtBillDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtMonthNo")]
	private TextBox _txtMonthNo;

	[AccessedThroughProperty("txtPart")]
	private TextBox _txtPart;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbInterest")]
	private ComboBox _cmbInterest;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtDueDate")]
	private TextBox _txtDueDate;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtPeriod")]
	private TextBox _txtPeriod;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtBillNo")]
	private TextBox _txtBillNo;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("btnMessage")]
	private Button _btnMessage;

	[AccessedThroughProperty("txtNoIncrease")]
	private TextBox _txtNoIncrease;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("lblMessage")]
	private Label _lblMessage;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	private int rk;

	private int drowcount;

	private int flag;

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

	internal virtual MaskedTextBox mtxtBillDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtBillDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtBillDate_KeyDown;
			EventHandler value3 = mtxtBillDate_Validated;
			EventHandler value4 = mtxtBillDate_GotFocus;
			if (_mtxtBillDate != null)
			{
				_mtxtBillDate.KeyDown -= value2;
				_mtxtBillDate.Validated -= value3;
				_mtxtBillDate.GotFocus -= value4;
			}
			_mtxtBillDate = value;
			if (_mtxtBillDate != null)
			{
				_mtxtBillDate.KeyDown += value2;
				_mtxtBillDate.Validated += value3;
				_mtxtBillDate.GotFocus += value4;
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

	internal virtual TextBox txtMonthNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMonthNo_KeyDown;
			if (_txtMonthNo != null)
			{
				_txtMonthNo.KeyDown -= value2;
			}
			_txtMonthNo = value;
			if (_txtMonthNo != null)
			{
				_txtMonthNo.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPart
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPart_KeyDown;
			if (_txtPart != null)
			{
				_txtPart.KeyDown -= value2;
			}
			_txtPart = value;
			if (_txtPart != null)
			{
				_txtPart.KeyDown += value2;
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

	internal virtual ComboBox cmbInterest
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbInterest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbInterest_KeyDown;
			if (_cmbInterest != null)
			{
				_cmbInterest.KeyDown -= value2;
			}
			_cmbInterest = value;
			if (_cmbInterest != null)
			{
				_cmbInterest.KeyDown += value2;
			}
		}
	}

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerate_Click;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click -= value2;
			}
			_btnGenerate = value;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click += value2;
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

	internal virtual TextBox txtDueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDueDate_KeyDown;
			if (_txtDueDate != null)
			{
				_txtDueDate.KeyDown -= value2;
			}
			_txtDueDate = value;
			if (_txtDueDate != null)
			{
				_txtDueDate.KeyDown += value2;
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
			_DataGridView2 = value;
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

	internal virtual TextBox txtPeriod
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPeriod_KeyDown;
			if (_txtPeriod != null)
			{
				_txtPeriod.KeyDown -= value2;
			}
			_txtPeriod = value;
			if (_txtPeriod != null)
			{
				_txtPeriod.KeyDown += value2;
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

	internal virtual TextBox txtBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBillNo_KeyDown;
			if (_txtBillNo != null)
			{
				_txtBillNo.KeyDown -= value2;
			}
			_txtBillNo = value;
			if (_txtBillNo != null)
			{
				_txtBillNo.KeyDown += value2;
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

	internal virtual Button btnMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnMessage = value;
		}
	}

	internal virtual TextBox txtNoIncrease
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoIncrease;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNoIncrease_KeyDown;
			if (_txtNoIncrease != null)
			{
				_txtNoIncrease.KeyDown -= value2;
			}
			_txtNoIncrease = value;
			if (_txtNoIncrease != null)
			{
				_txtNoIncrease.KeyDown += value2;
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

	internal virtual Label lblMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMessage = value;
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

	[DebuggerNonUserCode]
	public frmAutoBill()
	{
		base.KeyDown += frmAutoBill_KeyDown;
		base.Load += frmAutoBill_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmAutoBill));
		this.Label1 = new System.Windows.Forms.Label();
		this.mtxtBillDate = new System.Windows.Forms.MaskedTextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMonthNo = new System.Windows.Forms.TextBox();
		this.txtPart = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbInterest = new System.Windows.Forms.ComboBox();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtDueDate = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtPeriod = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.btnMessage = new System.Windows.Forms.Button();
		this.txtNoIncrease = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.lblMessage = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(32, 63);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(46, 13);
		label2.Size = size;
		this.Label1.TabIndex = 67;
		this.Label1.Text = "Bill Date";
		this.mtxtBillDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtBillDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtBillDate;
		location = new System.Drawing.Point(125, 60);
		maskedTextBox.Location = location;
		this.mtxtBillDate.Mask = "00/00/0000";
		this.mtxtBillDate.Name = "mtxtBillDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtBillDate;
		size = new System.Drawing.Size(66, 20);
		maskedTextBox2.Size = size;
		this.mtxtBillDate.TabIndex = 1;
		this.mtxtBillDate.ValidatingType = typeof(System.DateTime);
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(32, 173);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(53, 13);
		label4.Size = size;
		this.Label2.TabIndex = 69;
		this.Label2.Text = "Due Date";
		this.txtMonthNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMonthNo;
		location = new System.Drawing.Point(125, 113);
		textBox.Location = location;
		this.txtMonthNo.MaxLength = 80;
		this.txtMonthNo.Name = "txtMonthNo";
		System.Windows.Forms.TextBox textBox2 = this.txtMonthNo;
		size = new System.Drawing.Size(171, 20);
		textBox2.Size = size;
		this.txtMonthNo.TabIndex = 3;
		this.txtMonthNo.Text = "1";
		this.txtPart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtPart;
		location = new System.Drawing.Point(125, 141);
		textBox3.Location = location;
		this.txtPart.MaxLength = 80;
		this.txtPart.Name = "txtPart";
		System.Windows.Forms.TextBox textBox4 = this.txtPart;
		size = new System.Drawing.Size(171, 20);
		textBox4.Size = size;
		this.txtPart.TabIndex = 4;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(32, 229);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(79, 13);
		label6.Size = size;
		this.Label3.TabIndex = 73;
		this.Label3.Text = "Charge Interest";
		this.cmbInterest.FormattingEnabled = true;
		this.cmbInterest.ItemHeight = 13;
		this.cmbInterest.Items.AddRange(new object[2] { "YES", "NO" });
		System.Windows.Forms.ComboBox comboBox = this.cmbInterest;
		location = new System.Drawing.Point(125, 226);
		comboBox.Location = location;
		this.cmbInterest.Name = "cmbInterest";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbInterest;
		size = new System.Drawing.Size(66, 21);
		comboBox2.Size = size;
		this.cmbInterest.TabIndex = 7;
		this.cmbInterest.Text = "YES";
		System.Windows.Forms.Button button = this.btnGenerate;
		location = new System.Drawing.Point(56, 322);
		button.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button2 = this.btnGenerate;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnGenerate.TabIndex = 13;
		this.btnGenerate.Text = "&Generate";
		this.btnGenerate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(161, 322);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 14;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(32, 116);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(69, 13);
		label8.Size = size;
		this.Label4.TabIndex = 76;
		this.Label4.Text = "No. of Month";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(32, 144);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(51, 13);
		label10.Size = size;
		this.Label5.TabIndex = 77;
		this.Label5.Text = "Particular";
		this.txtDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtDueDate;
		location = new System.Drawing.Point(125, 170);
		textBox5.Location = location;
		this.txtDueDate.MaxLength = 80;
		this.txtDueDate.Name = "txtDueDate";
		System.Windows.Forms.TextBox textBox6 = this.txtDueDate;
		size = new System.Drawing.Size(171, 20);
		textBox6.Size = size;
		this.txtDueDate.TabIndex = 5;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(13, 9);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 78;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle5;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(12, 25);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 12);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 79;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(32, 90);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(37, 13);
		label12.Size = size;
		this.Label6.TabIndex = 81;
		this.Label6.Text = "Period";
		this.txtPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtPeriod;
		location = new System.Drawing.Point(125, 87);
		textBox7.Location = location;
		this.txtPeriod.MaxLength = 80;
		this.txtPeriod.Name = "txtPeriod";
		System.Windows.Forms.TextBox textBox8 = this.txtPeriod;
		size = new System.Drawing.Size(171, 20);
		textBox8.Size = size;
		this.txtPeriod.TabIndex = 2;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(32, 37);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(63, 13);
		label14.Size = size;
		this.Label7.TabIndex = 83;
		this.Label7.Text = "Starting No.";
		this.txtBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtBillNo;
		location = new System.Drawing.Point(125, 34);
		textBox9.Location = location;
		this.txtBillNo.MaxLength = 80;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox10 = this.txtBillNo;
		size = new System.Drawing.Size(66, 20);
		textBox10.Size = size;
		this.txtBillNo.TabIndex = 0;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView3.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(13, 66);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 84;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView4.DefaultCellStyle = dataGridViewCellStyle11;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(13, 50);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 85;
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView4);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(0, 200);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(29, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 86;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView7.DefaultCellStyle = dataGridViewCellStyle14;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView7;
		location = new System.Drawing.Point(13, 83);
		dataGridView9.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView7;
		size = new System.Drawing.Size(10, 13);
		dataGridView10.Size = size;
		this.DataGridView7.TabIndex = 91;
		this.btnMessage.FlatAppearance.BorderSize = 0;
		this.btnMessage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnMessage.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button5 = this.btnMessage;
		location = new System.Drawing.Point(-1, 372);
		button5.Location = location;
		this.btnMessage.Name = "btnMessage";
		System.Windows.Forms.Button button6 = this.btnMessage;
		size = new System.Drawing.Size(320, 23);
		button6.Size = size;
		this.btnMessage.TabIndex = 87;
		this.btnMessage.UseVisualStyleBackColor = true;
		this.txtNoIncrease.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtNoIncrease;
		location = new System.Drawing.Point(125, 197);
		textBox11.Location = location;
		this.txtNoIncrease.MaxLength = 80;
		this.txtNoIncrease.Name = "txtNoIncrease";
		System.Windows.Forms.TextBox textBox12 = this.txtNoIncrease;
		size = new System.Drawing.Size(171, 20);
		textBox12.Size = size;
		this.txtNoIncrease.TabIndex = 6;
		this.txtNoIncrease.Text = "1";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(32, 200);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(83, 13);
		label16.Size = size;
		this.Label8.TabIndex = 89;
		this.Label8.Text = "Increase By No.";
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(-1, 372);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(320, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 90;
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox1.Controls.Add(this.Label10);
		this.GroupBox1.Controls.Add(this.btnListTo);
		this.GroupBox1.Controls.Add(this.txtMemCodeTo);
		this.GroupBox1.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(35, 253);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(261, 52);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label17 = this.Label9;
		location = new System.Drawing.Point(139, 22);
		label17.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label18 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label18.Size = size;
		this.Label9.TabIndex = 97;
		this.Label9.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(47, 19);
		textBox13.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox14 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(70, 20);
		textBox14.Size = size;
		this.txtMemCodeFrom.TabIndex = 9;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.Label10;
		location = new System.Drawing.Point(10, 22);
		label19.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label20 = this.Label10;
		size = new System.Drawing.Size(30, 13);
		label20.Size = size;
		this.Label10.TabIndex = 96;
		this.Label10.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListTo;
		location = new System.Drawing.Point(231, 17);
		button7.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button8 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button8.Size = size;
		this.btnListTo.TabIndex = 12;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtMemCodeTo;
		location = new System.Drawing.Point(162, 19);
		textBox15.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox16 = this.txtMemCodeTo;
		size = new System.Drawing.Size(70, 20);
		textBox16.Size = size;
		this.txtMemCodeTo.TabIndex = 11;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnListFrom;
		location = new System.Drawing.Point(116, 17);
		button9.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button10 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button10.Size = size;
		this.btnListFrom.TabIndex = 10;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.lblMessage.AutoSize = true;
		this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMessage.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label21 = this.lblMessage;
		location = new System.Drawing.Point(40, 356);
		label21.Location = location;
		this.lblMessage.Name = "lblMessage";
		System.Windows.Forms.Label label22 = this.lblMessage;
		size = new System.Drawing.Size(0, 16);
		label22.Size = size;
		this.lblMessage.TabIndex = 91;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(230, 332);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button12.Size = size;
		this.Button2.TabIndex = 92;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.cmbSubTranType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbSubTranType;
		location = new System.Drawing.Point(123, 4);
		comboBox3.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbSubTranType;
		size = new System.Drawing.Size(69, 24);
		comboBox4.Size = size;
		this.cmbSubTranType.TabIndex = 97;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label11;
		location = new System.Drawing.Point(32, 9);
		label23.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label24 = this.Label11;
		size = new System.Drawing.Size(88, 13);
		label24.Size = size;
		this.Label11.TabIndex = 98;
		this.Label11.Text = "Select Bill Master";
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView5.DefaultCellStyle = dataGridViewCellStyle17;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView5;
		location = new System.Drawing.Point(9, 44);
		dataGridView11.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView5;
		size = new System.Drawing.Size(10, 13);
		dataGridView12.Size = size;
		this.DataGridView5.TabIndex = 92;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 391);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.cmbSubTranType);
		this.Controls.Add(this.lblMessage);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.txtNoIncrease);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.btnMessage);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtBillNo);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtPeriod);
		this.Controls.Add(this.txtDueDate);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnGenerate);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.cmbInterest);
		this.Controls.Add(this.txtPart);
		this.Controls.Add(this.txtMonthNo);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.mtxtBillDate);
		this.Controls.Add(this.Button2);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAutoBill";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Auto Bill Generate";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmAutoBill_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAutoBill_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= 'Bill' ) order by Sub_Abr asc", selectConnection);
		DataTable dataTable = new DataTable("SocTranType");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView5.DataSource = dataTable;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.Rows[0].Selected = true;
		cmbSubTranType.DataSource = dataTable;
		cmbSubTranType.DisplayMember = "Sub_Abr";
		cmbSubTranType.ValueMember = "ID";
		if (DataGridView5.RowCount == 1)
		{
			cmbSubTranType.Enabled = false;
		}
		else
		{
			cmbSubTranType.Enabled = true;
		}
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		checked
		{
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			txtMemCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			txtMemCodeTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			btnMessage.Enabled = false;
			cmbInterest.Text = "Yes";
			pb1.Visible = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void mtxtBillDate_GotFocus(object sender, EventArgs e)
	{
		mtxtBillDate.Select(0, 0);
	}

	private void mtxtBillDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPeriod.Focus();
		}
	}

	private void mtxtBillDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtBillDate.Text.ToString()))
		{
			mtxtBillDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtBillDate.Text)))
		{
			mtxtBillDate.Focus();
		}
	}

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		lblMessage.Visible = true;
		lblMessage.Enabled = true;
		lblMessage.Text = "";
		lblMessage.Enabled = false;
		lblMessage.Enabled = true;
		pb1.Visible = true;
		pb1.Value = 0;
		btnGenerate.Text = "Please Wait";
		btnGenerate.Enabled = false;
		btnExit.Enabled = false;
		GetFillGrid();
		if (Operators.CompareString(mtxtBillDate.Text.ToString(), "  /  /", false) == 0)
		{
			Interaction.MsgBox((object)"Blank Date", (MsgBoxStyle)0, (object)null);
			mtxtBillDate.Focus();
			return;
		}
		mtxtBillDate.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtBillDate.Text);
		if (!Versioned.IsNumeric((object)txtBillNo.Text) | (Conversion.Val(txtBillNo.Text) == 0.0))
		{
			Interaction.MsgBox((object)"Transaction No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtBillNo.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtNoIncrease.Text) | (Conversion.Val(txtNoIncrease.Text) == 0.0))
		{
			Interaction.MsgBox((object)"Transaction No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtNoIncrease.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtMonthNo.Text) | (Conversion.Val(txtMonthNo.Text) == 0.0))
		{
			Interaction.MsgBox((object)"Transaction No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtMonthNo.Focus();
			return;
		}
		txtDueDate.Text = txtDueDate.Text.ToString().Replace("'", "''");
		txtPeriod.Text = txtPeriod.Text.ToString().Replace("'", "''");
		txtPart.Text = txtPart.Text.ToString().Replace("'", "''");
		checked
		{
			if (Operators.CompareString(cmbInterest.Text, "NO", false) == 0)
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
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[27].Value)))
					{
						DataGridView1.Rows[num2].Cells[27].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[30].Value)))
					{
						DataGridView1.Rows[num2].Cells[30].Value = 0;
					}
					DataGridView1.Rows[num2].Cells[30].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[30].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[27].Value));
					DataGridView1.Rows[num2].Cells[27].Value = 0;
					num2++;
				}
			}
			int num5 = DataGridView1.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[30].Value)))
				{
					DataGridView1.Rows[num6].Cells[30].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[30].Value)) * Conversion.Val(txtMonthNo.Text);
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[27].Value)))
				{
					DataGridView1.Rows[num6].Cells[27].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[27].Value)) * Conversion.Val(txtMonthNo.Text);
				}
				int num8 = 6;
				int num9;
				do
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[num8].Value)))
					{
						DataGridView1.Rows[num6].Cells[num8].Value = Operators.MultiplyObject(DataGridView1.Rows[num6].Cells[num8].Value, (object)Conversion.Val(txtMonthNo.Text));
					}
					num8++;
					num9 = num8;
					num4 = 26;
				}
				while (num9 <= num4);
				num6++;
			}
			int num10 = 0;
			int num11 = 1;
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			int num12 = 0;
			oleDbConnection.Open();
			try
			{
				int num13 = DataGridView1.RowCount - 1;
				int num14 = 0;
				long num24 = default(long);
				while (true)
				{
					int num15 = num14;
					int num4 = num13;
					if (num15 > num4)
					{
						break;
					}
					int num16 = MyProject.Forms.frmMemBilling.DataGridView1.RowCount - 1;
					int num17 = 0;
					while (true)
					{
						int num18 = num17;
						num4 = num16;
						if (num18 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(txtBillNo.Text), MyProject.Forms.frmMemBilling.DataGridView1.Rows[num17].Cells[7].Value, false))
						{
							flag = 1;
						}
						num17++;
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(DataGridView1.Rows[num14].Cells[27].Value, (object)0, false), Operators.CompareObjectNotEqual(DataGridView1.Rows[num14].Cells[30].Value, (object)0, false))))
					{
						if (flag == 1)
						{
							txtBillNo.Text = Conversions.ToString(Conversion.Val(txtBillNo.Text) + 1.0);
							num14--;
							num12 = (int)Math.Round((double)num12 - Conversion.Val(txtNoIncrease.Text));
							flag = 0;
						}
						else
						{
							DataGridView1.Rows[num14].Cells[4].Value = DataGridView1.Rows[num14].Cells[4].Value.ToString().Replace("'", "''");
							DataGridView1.Rows[num14].Cells[5].Value = DataGridView1.Rows[num14].Cells[5].Value.ToString().Replace("'", "''");
							string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, DueDate, AccName, AccName1, MainAccount ) values (2,'", DataGridView1.Rows[num14].Cells[0].Value), (object)" ','"), (object)""), DataGridView1.Rows[num14].Cells[1].Value), (object)"','"), (object)""), DataGridView1.Rows[num14].Cells[2].Value), (object)"','"), (object)""), DataGridView1.Rows[num14].Cells[3].Value), (object)"','"), (object)"MBil','"), (object)""), (object)(Conversion.Val(txtBillNo.Text) + (double)num12)), (object)"','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(Operators.SubtractObject(DataGridView1.Rows[num14].Cells[30].Value, DataGridView1.Rows[num14].Cells[27].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[30].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)txtPeriod.Text), (object)"','"), (object)""), (object)txtPart.Text), (object)"','"), (object)"','"), (object)""), (object)txtDueDate.Text), (object)"','"), (object)""), (object)DataGridView1.Rows[num14].Cells[4].Value.ToString()), (object)"','"), (object)""), (object)DataGridView1.Rows[num14].Cells[5].Value.ToString()), (object)" ','"), (object)"Y')"));
							OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand.ExecuteNonQuery();
							cmdText = "update SocMember set Cl_Prin = Cl_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(Operators.SubtractObject(DataGridView1.Rows[num14].Cells[30].Value, DataGridView1.Rows[num14].Cells[27].Value)), 2)) + ", Cl_Int = Cl_Int + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)) + ", DrTR_Prin = DrTR_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(Operators.SubtractObject(DataGridView1.Rows[num14].Cells[30].Value, DataGridView1.Rows[num14].Cells[27].Value)), 2)) + ", DrTR_Int = DrTR_Int + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[0].Value))) + "";
							OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand2.ExecuteNonQuery();
							int num19 = 0;
							double[] array = new double[22];
							int num20 = 1;
							int num25;
							DateTime dateTime;
							do
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num20 + 5].Value)))
								{
									DataGridView1.Rows[num14].Cells[num20 + 5].Value = 0;
								}
								array[num20 - 1] = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num20 + 5].Value));
								if (Operators.ConditionalCompareObjectNotEqual(DataGridView1.Rows[num14].Cells[num20 + 5].Value, (object)0, false))
								{
									rk = num20 - 1;
									if (num20 <= DataGridView2.RowCount)
									{
										cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, DueDate, AccIndex, MainAccount ) values (2,'", DataGridView2.Rows[rk].Cells[1].Value), (object)"','"), (object)""), DataGridView2.Rows[rk].Cells[5].Value), (object)"','"), (object)""), DataGridView2.Rows[rk].Cells[6].Value), (object)"','"), (object)""), DataGridView2.Rows[rk].Cells[7].Value), (object)"','"), (object)"MBil','"), (object)""), (object)(Conversion.Val(txtBillNo.Text) + (double)num12)), (object)"','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(Operators.NegateObject(DataGridView1.Rows[num14].Cells[num20 + 5].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)txtPeriod.Text), (object)"','"), (object)""), (object)txtPart.Text), (object)"','"), (object)"','"), (object)""), (object)txtDueDate.Text), (object)"','"), (object)""), DataGridView2.Rows[rk].Cells[2].Value), (object)"','"), (object)"N')"));
										OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
										oleDbCommand3.ExecuteNonQuery();
										cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num20 + 5].Value)), 2)), ", Tr_Cr = Tr_Cr + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num20 + 5].Value)), 2))), " where SocAccountMainId ="), DataGridView2.Rows[rk].Cells[1].Value), (object)""));
										OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection);
										oleDbCommand4.ExecuteNonQuery();
										cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[rk].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num10)), (object)"','"), (object)""), (object)(Conversion.Val(txtBillNo.Text) + (double)num12)), (object)"','"), (object)""), (object)Conversion.Val((object)num11)), (object)"','"), (object)"B','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)"MBil','"), (object)""), (object)(Conversion.Val(txtBillNo.Text) + (double)num12)), (object)"','"), (object)""), (object)DataGridView1.Rows[num14].Cells[5].Value.ToString()), (object)"','"), (object)""), (object)DataGridView1.Rows[num14].Cells[4].Value.ToString()), (object)"','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num20 + 5].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
										oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
										oleDbCommand3.ExecuteNonQuery();
										num11++;
										string selectCommandText = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='MBil')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
										OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection);
										DataTable dataTable = new DataTable("SocCashBook");
										oleDbDataAdapter.Fill(dataTable);
										DataGridView7.DataSource = dataTable;
										DataGridView7.RowHeadersVisible = false;
										DataGridView7.AllowUserToAddRows = false;
										dateTime = Conversions.ToDate(mtxtBillDate.Text);
										num19 = 0;
										int num21 = DataGridView7.RowCount - 1;
										int num22 = 0;
										while (true)
										{
											int num23 = num22;
											num4 = num21;
											if (num23 > num4)
											{
												break;
											}
											if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject((object)(Operators.CompareString(DataGridView7.Rows[num22].Cells[1].Value.ToString().Trim(), DataGridView2.Rows[rk].Cells[1].Value.ToString().Trim(), false) == 0), Operators.CompareObjectEqual(DataGridView7.Rows[num22].Cells[8].Value, (object)"MBil", false)), Operators.CompareObjectEqual(DataGridView7.Rows[num22].Cells[2].Value, (object)dateTime, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num22].Cells[6].Value, (object)"S", false))))
											{
												num19 = 1;
												num24 = Conversions.ToLong(DataGridView7.Rows[num22].Cells[0].Value);
											}
											num22++;
										}
										if (num19 == 1)
										{
											cmdText = "update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num20 + 5].Value)), 2)) + " where ID =" + Conversions.ToString(num24) + "";
											oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection);
											oleDbCommand4.ExecuteNonQuery();
										}
										else
										{
											cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[rk].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num10)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num11)), (object)"','"), (object)"S','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)"MBil','"), (object)"000','"), (object)"MBil','"), (object)"Summary','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num20 + 5].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
											oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection);
											oleDbCommand4.ExecuteNonQuery();
											num11++;
										}
									}
								}
								num20++;
								num25 = num20;
								num4 = 21;
							}
							while (num25 <= num4);
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, DueDate, AccIndex, MainAccount ) values (2,'", DataGridView4.Rows[0].Cells[1].Value), (object)"','"), (object)""), DataGridView4.Rows[0].Cells[2].Value), (object)"','"), (object)""), DataGridView4.Rows[0].Cells[3].Value), (object)"','"), (object)""), DataGridView4.Rows[0].Cells[4].Value), (object)"','"), (object)"MBil','"), (object)""), (object)(Conversion.Val(txtBillNo.Text) + (double)num12)), (object)"','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(Operators.NegateObject(DataGridView1.Rows[num14].Cells[27].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)txtPeriod.Text), (object)"','"), (object)""), (object)txtPart.Text), (object)"','"), (object)"','"), (object)""), (object)txtDueDate.Text), (object)"','"), (object)"22','"), (object)"N')"));
							OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand5.ExecuteNonQuery();
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)), ", Tr_Cr = Tr_Cr + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2))), " where SocAccountMainId ="), DataGridView4.Rows[0].Cells[2].Value), (object)""));
							OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand6.ExecuteNonQuery();
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView4.Rows[0].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num10)), (object)"','"), (object)""), (object)(Conversion.Val(txtBillNo.Text) + (double)num12)), (object)"','"), (object)""), (object)Conversion.Val((object)num11)), (object)"','"), (object)"B','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)"MBil','"), (object)""), (object)(Conversion.Val(txtBillNo.Text) + (double)num12)), (object)"','"), (object)""), (object)DataGridView1.Rows[num14].Cells[5].Value.ToString()), (object)"','"), (object)""), (object)DataGridView1.Rows[num14].Cells[4].Value.ToString()), (object)"','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
							OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand7.ExecuteNonQuery();
							num11++;
							string selectCommandText2 = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='MBil')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
							OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(selectCommandText2, oleDbConnection);
							DataTable dataTable2 = new DataTable("SocCashBook");
							oleDbDataAdapter2.Fill(dataTable2);
							DataGridView7.DataSource = dataTable2;
							DataGridView7.RowHeadersVisible = false;
							DataGridView7.AllowUserToAddRows = false;
							dateTime = Conversions.ToDate(mtxtBillDate.Text);
							num19 = 0;
							int num26 = DataGridView7.RowCount - 1;
							int num27 = 0;
							while (true)
							{
								int num28 = num27;
								num4 = num26;
								if (num28 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num27].Cells[1].Value, DataGridView4.Rows[0].Cells[1].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num27].Cells[8].Value, (object)"MBil", false)), Operators.CompareObjectEqual(DataGridView7.Rows[num27].Cells[2].Value, (object)dateTime, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num27].Cells[6].Value, (object)"S", false))))
								{
									num19 = 1;
									num24 = Conversions.ToLong(DataGridView7.Rows[num27].Cells[0].Value);
								}
								num27++;
							}
							if (num19 == 1)
							{
								cmdText = "update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)) + " where ID =" + Conversions.ToString(num24) + "";
								OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText, oleDbConnection);
								oleDbCommand8.ExecuteNonQuery();
							}
							else
							{
								cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView4.Rows[0].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num10)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num11)), (object)"','"), (object)"S','"), (object)""), (object)mtxtBillDate.Text), (object)"','"), (object)"MBil','"), (object)"000','"), (object)"MBil','"), (object)"Summary','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
								OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText, oleDbConnection);
								oleDbCommand9.ExecuteNonQuery();
								num11++;
							}
							cmdText = "Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_DueDate, Tran_Narration1, Tran_Narration2, Tran_Narration3, Tran_Amt1, Tran_Amt2,Tran_Amt3,Tran_Amt4, Tran_Amt5, Tran_Amt6, Tran_Amt7, Tran_Amt8, Tran_Amt9, Tran_Amt10, Tran_Amt11, Tran_Amt12, Tran_Amt13, Tran_Amt14, Tran_Amt15, Tran_Amt16, Tran_Amt17, Tran_Amt18, Tran_Amt19, Tran_Amt20, Tran_Amt21) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[0].Value))) + " ','" + mtxtBillDate.Text + "','" + Conversions.ToString(Conversion.Val((object)num10)) + "','" + Conversions.ToString(Conversion.Val(txtBillNo.Text) + (double)num12) + "','" + mtxtBillDate.Text + "','MBil','" + Conversions.ToString(Conversion.Val(txtBillNo.Text) + (double)num12) + "','','','" + Conversions.ToString(Math.Round(Conversion.Val(Operators.SubtractObject(DataGridView1.Rows[num14].Cells[30].Value, DataGridView1.Rows[num14].Cells[27].Value)), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[27].Value)), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[30].Value)), 2)) + "','0','','','','" + txtPeriod.Text + "','" + txtDueDate.Text + "','','','','" + Conversions.ToString(Math.Round(array[0], 2)) + "','" + Conversions.ToString(Math.Round(array[1], 2)) + "','" + Conversions.ToString(Math.Round(array[2], 2)) + "','" + Conversions.ToString(Math.Round(array[3], 2)) + "','" + Conversions.ToString(Math.Round(array[4], 2)) + "','" + Conversions.ToString(Math.Round(array[5], 2)) + "','" + Conversions.ToString(Math.Round(array[6], 2)) + "','" + Conversions.ToString(Math.Round(array[7], 2)) + "','" + Conversions.ToString(Math.Round(array[8], 2)) + "','" + Conversions.ToString(Math.Round(array[9], 2)) + "','" + Conversions.ToString(Math.Round(array[10], 2)) + "','" + Conversions.ToString(Math.Round(array[11], 2)) + "','" + Conversions.ToString(Math.Round(array[12], 2)) + "','" + Conversions.ToString(Math.Round(array[13], 2)) + "','" + Conversions.ToString(Math.Round(array[14], 2)) + "','" + Conversions.ToString(Math.Round(array[15], 2)) + "','" + Conversions.ToString(Math.Round(array[16], 2)) + "','" + Conversions.ToString(Math.Round(array[17], 2)) + "','" + Conversions.ToString(Math.Round(array[18], 2)) + "','" + Conversions.ToString(Math.Round(array[19], 2)) + "','" + Conversions.ToString(Math.Round(array[20], 2)) + "')";
							OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText, oleDbConnection);
							oleDbCommand10.ExecuteNonQuery();
						}
					}
					else
					{
						num12--;
					}
					lblMessage.Enabled = true;
					lblMessage.Text = "Generating Bill No. : " + (Conversion.Val(txtBillNo.Text) + (double)num12);
					lblMessage.Enabled = false;
					lblMessage.Enabled = true;
					num12 = (int)Math.Round((double)num12 + Conversion.Val(txtNoIncrease.Text));
					pb1.Value = (int)Math.Round((double)num14 / (double)(DataGridView1.RowCount + 1) * 100.0);
					num14++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			oleDbConnection.Close();
			Close();
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocMember.MemName, SocMember.MemCode, SocBillMaster.Amt01, SocBillMaster.Amt02, SocBillMaster.Amt03, SocBillMaster.Amt04, SocBillMaster.Amt05, SocBillMaster.Amt06, SocBillMaster.Amt07, SocBillMaster.Amt08, SocBillMaster.Amt09, SocBillMaster.Amt10, SocBillMaster.Amt11, SocBillMaster.Amt12, SocBillMaster.Amt13, SocBillMaster.Amt14, SocBillMaster.Amt15, SocBillMaster.Amt16, SocBillMaster.Amt17, SocBillMaster.Amt18, SocBillMaster.Amt19, SocBillMaster.Amt20, SocBillMaster.Amt21, SocBillMaster.AmtInt, SocBillMaster.AmtSTax, SocBillMaster.AmtTotal FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (SocMember.MemCode >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocMember.MemCode <= '" + Constant.MemberCodeRangeto.Trim() + "') AND (SocBillMaster.BMasterNo)='" + cmbSubTranType.Text.Trim() + "' AND ( (SocMember.IsTransfer) Is Null OR (SocMember.IsTransfer <>'Y'))ORDER BY SocMember.MemCode", oleDbConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns.Add("Closing", "Closing");
		double num = 0.0;
		checked
		{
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
				int num6 = 6;
				int num7;
				do
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[num6].Value)))
					{
						num = Conversions.ToDouble(Operators.AddObject((object)num, DataGridView1.Rows[num3].Cells[num6].Value));
					}
					num6++;
					num7 = num6;
					num5 = 27;
				}
				while (num7 <= num5);
				DataGridView1.Rows[num3].Cells[30].Value = num;
				num = 0.0;
				num3++;
			}
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountType, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId FROM SocBillSetting INNER JOIN SocAccountMain ON SocBillSetting.SocAccountMainId = SocAccountMain.SocAccountMainId", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocBillSetting");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			drowcount = DataGridView2.RowCount;
			string selectCommandText = "SELECT SocAccount.SocAccId, SocAccount.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId FROM SocInfo, SocAccount INNER JOIN SocAccountMain ON SocAccount.SocAccountMainId = SocAccountMain.SocAccountMainId WHERE (((SocAccount.SocAccountMainId)=[SocInfo].[Defaint]))";
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter(selectCommandText, oleDbConnection);
			DataTable dataTable3 = new DataTable("SocAccountMain");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView4.DataSource = dataTable3;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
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
			btnGenerate.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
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
			btnGenerate.Focus();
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

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtBillNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtBillDate.Focus();
		}
	}

	private void txtPeriod_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMonthNo.Focus();
		}
	}

	private void txtMonthNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPart.Focus();
		}
	}

	private void txtPart_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDueDate.Focus();
		}
	}

	private void txtDueDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNoIncrease.Focus();
		}
	}

	private void cmbInterest_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeFrom.Focus();
		}
	}

	private void txtNoIncrease_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbInterest.Focus();
		}
	}
}
