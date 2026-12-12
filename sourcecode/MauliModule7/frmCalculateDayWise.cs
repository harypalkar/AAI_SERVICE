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
public class frmCalculateDayWise : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCalculate")]
	private Button _btnCalculate;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("mtxtDueDate")]
	private MaskedTextBox _mtxtDueDate;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtDaysNo")]
	private TextBox _txtDaysNo;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("grpMemberList")]
	private GroupBox _grpMemberList;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	private double vintrate;

	private double varrprin;

	private double varrint;

	private double vint;

	private int vround;

	private int vdaysdiff;

	private string vinttype;

	private string vdatedue;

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

	internal virtual Button btnCalculate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCalculate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCalculate_Click;
			if (_btnCalculate != null)
			{
				_btnCalculate.Click -= value2;
			}
			_btnCalculate = value;
			if (_btnCalculate != null)
			{
				_btnCalculate.Click += value2;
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

	internal virtual MaskedTextBox mtxtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtDate_KeyDown;
			EventHandler value3 = mtxtDate_Validated;
			EventHandler value4 = mtxtDate_GotFocus;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown -= value2;
				_mtxtDate.Validated -= value3;
				_mtxtDate.GotFocus -= value4;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown += value2;
				_mtxtDate.Validated += value3;
				_mtxtDate.GotFocus += value4;
			}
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

	internal virtual MaskedTextBox mtxtDueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtDueDate_KeyDown;
			EventHandler value3 = mtxtDueDate_Validated;
			EventHandler value4 = mtxtDueDate_GotFocus;
			if (_mtxtDueDate != null)
			{
				_mtxtDueDate.KeyDown -= value2;
				_mtxtDueDate.Validated -= value3;
				_mtxtDueDate.GotFocus -= value4;
			}
			_mtxtDueDate = value;
			if (_mtxtDueDate != null)
			{
				_mtxtDueDate.KeyDown += value2;
				_mtxtDueDate.Validated += value3;
				_mtxtDueDate.GotFocus += value4;
			}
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

	internal virtual TextBox txtDaysNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDaysNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtDaysNo_TextChanged;
			KeyEventHandler value3 = txtDaysNo_KeyDown;
			if (_txtDaysNo != null)
			{
				_txtDaysNo.TextChanged -= value2;
				_txtDaysNo.KeyDown -= value3;
			}
			_txtDaysNo = value;
			if (_txtDaysNo != null)
			{
				_txtDaysNo.TextChanged += value2;
				_txtDaysNo.KeyDown += value3;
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

	internal virtual GroupBox grpMemberList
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

	internal virtual Label Label15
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

	internal virtual Label Label16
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

	[DebuggerNonUserCode]
	public frmCalculateDayWise()
	{
		base.KeyDown += frmCalculateDayWise_KeyDown;
		base.Load += frmCalculate_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmCalculateDayWise));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCalculate = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.mtxtDueDate = new System.Windows.Forms.MaskedTextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtDaysNo = new System.Windows.Forms.TextBox();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.grpMemberList = new System.Windows.Forms.GroupBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpMemberList.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(161, 290);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCalculate;
		location = new System.Drawing.Point(56, 290);
		button3.Location = location;
		this.btnCalculate.Name = "btnCalculate";
		System.Windows.Forms.Button button4 = this.btnCalculate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnCalculate.TabIndex = 8;
		this.btnCalculate.Text = "&Calculate";
		this.btnCalculate.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(16, 51);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 15;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(62, 118);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(123, 13);
		label2.Size = size;
		this.Label1.TabIndex = 69;
		this.Label1.Text = "Interest Calculation Date";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(197, 114);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(66, 20);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 1;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(16, 67);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 70;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(16, 35);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 71;
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(12, 1);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(34, 161);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 72;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView5;
		location = new System.Drawing.Point(16, 99);
		dataGridView7.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView5.TabIndex = 81;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView4;
		location = new System.Drawing.Point(16, 83);
		dataGridView9.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView4.TabIndex = 80;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(38, 43);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(241, 20);
		label4.Size = size;
		this.Label4.TabIndex = 73;
		this.Label4.Text = "DayWise Interest Calculation";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(62, 90);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(104, 13);
		label6.Size = size;
		this.Label3.TabIndex = 77;
		this.Label3.Text = "Due Date of Last Bill";
		this.mtxtDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDueDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDueDate;
		location = new System.Drawing.Point(197, 88);
		maskedTextBox3.Location = location;
		this.mtxtDueDate.Mask = "00/00/0000";
		this.mtxtDueDate.Name = "mtxtDueDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDueDate;
		size = new System.Drawing.Size(66, 20);
		maskedTextBox4.Size = size;
		this.mtxtDueDate.TabIndex = 0;
		this.mtxtDueDate.ValidatingType = typeof(System.DateTime);
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(58, 149);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(136, 13);
		label8.Size = size;
		this.Label5.TabIndex = 78;
		this.Label5.Text = "Days of Interest Calculation";
		System.Windows.Forms.TextBox textBox = this.txtDaysNo;
		location = new System.Drawing.Point(197, 145);
		textBox.Location = location;
		this.txtDaysNo.Name = "txtDaysNo";
		System.Windows.Forms.TextBox textBox2 = this.txtDaysNo;
		size = new System.Drawing.Size(66, 20);
		textBox2.Size = size;
		this.txtDaysNo.TabIndex = 2;
		this.txtDaysNo.Text = "30";
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(-2, 342);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(320, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 79;
		this.grpMemberList.Controls.Add(this.Label15);
		this.grpMemberList.Controls.Add(this.txtMemCodeFrom);
		this.grpMemberList.Controls.Add(this.Label16);
		this.grpMemberList.Controls.Add(this.btnListTo);
		this.grpMemberList.Controls.Add(this.txtMemCodeTo);
		this.grpMemberList.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.grpMemberList;
		location = new System.Drawing.Point(17, 195);
		groupBox3.Location = location;
		this.grpMemberList.Name = "grpMemberList";
		System.Windows.Forms.GroupBox groupBox4 = this.grpMemberList;
		size = new System.Drawing.Size(288, 50);
		groupBox4.Size = size;
		this.grpMemberList.TabIndex = 3;
		this.grpMemberList.TabStop = false;
		this.grpMemberList.Text = "Member Range";
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label15.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label9 = this.Label15;
		location = new System.Drawing.Point(151, 25);
		label9.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label10 = this.Label15;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label15.TabIndex = 97;
		this.Label15.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(50, 20);
		textBox3.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox4.Size = size;
		this.txtMemCodeFrom.TabIndex = 4;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label16.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label11 = this.Label16;
		location = new System.Drawing.Point(14, 25);
		label11.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label12 = this.Label16;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.Label16.TabIndex = 96;
		this.Label16.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListTo;
		location = new System.Drawing.Point(252, 19);
		button5.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button6 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button6.Size = size;
		this.btnListTo.TabIndex = 7;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeTo;
		location = new System.Drawing.Point(177, 20);
		textBox5.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox6.Size = size;
		this.txtMemCodeTo.TabIndex = 6;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListFrom;
		location = new System.Drawing.Point(125, 19);
		button7.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button8 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button8.Size = size;
		this.btnListFrom.TabIndex = 5;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(234, 291);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.grpMemberList);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.txtDaysNo);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.mtxtDueDate);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.mtxtDate);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnCalculate);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCalculateDayWise";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpMemberList.ResumeLayout(false);
		this.grpMemberList.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmCalculateDayWise_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmCalculate_Load(object sender, EventArgs e)
	{
		btnCalculate.Enabled = true;
		grpVisible.Visible = false;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		checked
		{
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
			mtxtDate.Focus();
			pb1.Visible = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnCalculate_Click(object sender, EventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		pb1.Visible = true;
		pb1.Value = 0;
		if (Operators.CompareString(mtxtDate.Text.ToString(), "  /  /", false) == 0)
		{
			Interaction.MsgBox((object)"Blank Date", (MsgBoxStyle)0, (object)null);
			mtxtDate.Focus();
			return;
		}
		if (Operators.CompareString(mtxtDueDate.Text.ToString(), "  /  /", false) == 0)
		{
			Interaction.MsgBox((object)"Blank Date", (MsgBoxStyle)0, (object)null);
			mtxtDueDate.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtDaysNo.Text) & (Operators.CompareString(txtDaysNo.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)null);
			txtDaysNo.Focus();
			return;
		}
		btnCalculate.Enabled = false;
		GetFillGrid();
		vinttype = DataGridView3.Rows[0].Cells[7].Value.ToString().Trim();
		vintrate = Conversions.ToDouble(DataGridView3.Rows[0].Cells[8].Value);
		vround = Conversions.ToInteger(DataGridView3.Rows[0].Cells[10].Value);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		long num = 0L;
		vdatedue = mtxtDueDate.Text;
		vdatedue = MyProject.Forms.frmSocietyDetail.Chdatesql(vdatedue);
		DateTime dateTime = Conversions.ToDate(mtxtDueDate.Text);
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
				DataGridView5.Rows.Add();
				DataGridView5.Rows[(int)num].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[1].Value);
				varrprin = 0.0;
				varrint = 0.0;
				vint = 0.0;
				varrint = Conversions.ToDouble(DataGridView1.Rows[num3].Cells[4].Value);
				varrprin = Conversions.ToDouble(DataGridView1.Rows[num3].Cells[3].Value);
				int num6 = DataGridView2.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num3].Cells[2].Value.ToString().Trim(), DataGridView2.Rows[num7].Cells[0].Value.ToString().Trim(), false) == 0)
					{
						varrint = Conversions.ToDouble(Operators.AddObject((object)varrint, DataGridView2.Rows[num7].Cells[1].Value));
						varrprin = Conversions.ToDouble(Operators.AddObject((object)varrprin, DataGridView2.Rows[num7].Cells[2].Value));
					}
					num7++;
				}
				DataGridView5.Rows[(int)num].Cells[1].Value = varrprin;
				DataGridView5.Rows[(int)num].Cells[2].Value = varrint;
				DataGridView5.Rows[(int)num].Cells[3].Value = 0;
				DataGridView5.Rows[(int)num].Cells[4].Value = 0;
				DataGridView5.Rows[(int)num].Cells[5].Value = varrprin;
				DataGridView5.Rows[(int)num].Cells[6].Value = varrint;
				DataGridView5.Rows[(int)num].Cells[7].Value = Conversion.Val(txtDaysNo.Text);
				DataGridView5.Rows[(int)num].Cells[8].Value = "0";
				DataGridView5.Rows[(int)num].Cells[9].Value = dateTime;
				num++;
				num3++;
			}
			int num9 = DataGridView1.RowCount - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num5 = num9;
				if (num11 > num5)
				{
					break;
				}
				int num12 = DataGridView4.RowCount - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					num5 = num12;
					if (num14 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[1].Value, DataGridView4.Rows[num13].Cells[2].Value, false))
					{
						int num15 = DataGridView5.RowCount - 1;
						int num16 = 0;
						while (true)
						{
							int num17 = num16;
							num5 = num15;
							if (num17 > num5)
							{
								break;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView5.Rows[num16].Cells[0].Value, DataGridView4.Rows[num13].Cells[2].Value, false), Operators.CompareObjectEqual(DataGridView5.Rows[num16].Cells[8].Value, (object)"0", false))))
							{
								if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(DataGridView5.Rows[num16].Cells[5].Value, DataGridView4.Rows[num13].Cells[12].Value), (object)0, false))
								{
									DataGridView5.Rows[num16].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num13].Cells[12].Value);
								}
								else
								{
									DataGridView5.Rows[num16].Cells[3].Value = Operators.NegateObject(DataGridView5.Rows[num16].Cells[5].Value);
								}
								if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(DataGridView5.Rows[num16].Cells[6].Value, DataGridView4.Rows[num13].Cells[11].Value), (object)0, false))
								{
									DataGridView5.Rows[num16].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num13].Cells[11].Value);
								}
								else
								{
									DataGridView5.Rows[num16].Cells[4].Value = Operators.NegateObject(DataGridView5.Rows[num16].Cells[6].Value);
								}
								DataGridView5.Rows[num16].Cells[5].Value = Operators.AddObject(DataGridView5.Rows[num16].Cells[5].Value, DataGridView4.Rows[num13].Cells[12].Value);
								DataGridView5.Rows[num16].Cells[6].Value = Operators.AddObject(DataGridView5.Rows[num16].Cells[6].Value, DataGridView4.Rows[num13].Cells[11].Value);
								object value = DataGridView4.Rows[num13].Cells[8].Value;
								object[] array = new object[1] { dateTime };
								bool[] array2 = new bool[1] { true };
								object obj = NewLateBinding.LateGet(value, (Type)null, "Subtract", array, (string[])null, (Type[])null, array2);
								if (array2[0])
								{
									dateTime = (DateTime)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DateTime));
								}
								vdaysdiff = Conversions.ToInteger(Conversions.ToString(NewLateBinding.LateGet(obj, (Type)null, "Days", new object[0], (string[])null, (Type[])null, (bool[])null)));
								DataGridView5.Rows[num16].Cells[7].Value = vdaysdiff;
								DataGridView5.Rows[num16].Cells[8].Value = "1";
								DataGridView5.Rows[num16].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num13].Cells[8].Value);
								DataGridView5.Rows.Add();
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num13].Cells[2].Value);
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num16].Cells[5].Value);
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num16].Cells[6].Value);
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = 0;
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = 0;
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num16].Cells[5].Value);
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num16].Cells[6].Value);
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = Conversion.Val(txtDaysNo.Text);
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = "0";
								DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[9].Value = dateTime;
							}
							num16++;
						}
					}
					num13++;
				}
				pb1.Value = (int)Math.Round((double)num10 / (double)(DataGridView1.RowCount + 1) * 100.0);
				num10++;
			}
			int num18 = DataGridView5.RowCount - 1;
			int num19 = 0;
			while (true)
			{
				int num20 = num19;
				int num5 = num18;
				if (num20 > num5)
				{
					break;
				}
				if (Operators.CompareString(vinttype, "Simple", false) == 0)
				{
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[num19].Cells[8].Value, (object)"0", false))
					{
						DataGridView5.Rows[num19].Cells[10].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[1].Value)) * vintrate / 36500.0 * Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[7].Value)), vround);
					}
					else
					{
						DataGridView5.Rows[num19].Cells[10].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView5.Rows[num19].Cells[3].Value)) * vintrate / 36500.0 * Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[7].Value)), vround);
					}
				}
				if (Operators.CompareString(vinttype, "Compound", false) == 0)
				{
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[num19].Cells[8].Value, (object)"0", false))
					{
						DataGridView5.Rows[num19].Cells[10].Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[1].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[2].Value))) * vintrate / 36500.0 * Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[7].Value)), vround);
					}
					else
					{
						DataGridView5.Rows[num19].Cells[10].Value = Math.Round((Conversion.Val(Operators.NegateObject(DataGridView5.Rows[num19].Cells[3].Value)) + Conversion.Val(Operators.NegateObject(DataGridView5.Rows[num19].Cells[4].Value))) * vintrate / 36500.0 * Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[7].Value)), vround);
					}
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num19].Cells[10].Value)) <= 0.0)
				{
					DataGridView5.Rows[num19].Cells[10].Value = 0;
				}
				num19++;
			}
			pb1.Value = 0;
			int num21 = DataGridView1.RowCount - 1;
			int num22 = 0;
			while (true)
			{
				int num23 = num22;
				int num5 = num21;
				if (num23 > num5)
				{
					break;
				}
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocBillMaster set AmtInt = 0 where SocBillMasteId =", DataGridView1.Rows[num22].Cells[0].Value), (object)""));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				int num24 = DataGridView5.RowCount - 1;
				int num25 = 0;
				while (true)
				{
					int num26 = num25;
					num5 = num24;
					if (num26 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView5.Rows[num25].Cells[0].Value, DataGridView1.Rows[num22].Cells[1].Value, false))
					{
						cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocBillMaster set AmtInt = AmtInt + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num25].Cells[10].Value))), " where SocBillMasteId ="), DataGridView1.Rows[num22].Cells[0].Value), (object)""));
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num25++;
				}
				pb1.Value = (int)Math.Round((double)num22 / (double)(DataGridView1.RowCount + 1) * 100.0);
				num22++;
			}
			Close();
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		Constant.dateRangeto = mtxtDate.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		vdatedue = mtxtDueDate.Text;
		vdatedue = MyProject.Forms.frmSocietyDetail.Chdatesql(vdatedue);
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocBillMaster.SocBillMasteId, SocMember.SocAccountMainId, SocMember.MemCode, SocMember.Op_Prin, SocMember.Op_Int, SocBillMaster.AmtInt FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (SocMember.MemCode >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocMember.MemCode <= '" + Constant.MemberCodeRangeto.Trim() + "') ORDER BY SocMember.MemCode", selectConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount, SocMember.SocAccountMainId FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) <= #" + vdatedue + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", selectConnection);
		DataTable dataTable2 = new DataTable("SocMember");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable3 = new DataTable("SocInfo");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView3.DataSource = dataTable3;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE((SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) AND (SocTran.SocTranDate > #" + vdatedue + "#) AND (SocTran.SocTranClass)=2 ) ORDER BY SocTran.SocAccountMainId", selectConnection);
		DataTable dataTable4 = new DataTable("SocTran");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView4.DataSource = dataTable4;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.ColumnCount = 25;
		DataGridView5.RowCount = 0;
		DataSet result = default(DataSet);
		return result;
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDaysNo.Focus();
		}
	}

	private void mtxtDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDate.Text.ToString()))
		{
			mtxtDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
		{
			mtxtDate.Focus();
		}
	}

	private void txtDaysNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeFrom.Focus();
		}
	}

	private void txtDaysNo_TextChanged(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtDaysNo.Text) & (Operators.CompareString(txtDaysNo.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)null);
			txtDaysNo.Focus();
		}
	}

	private void mtxtDueDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDueDate.Select(0, 0);
	}

	private void mtxtDueDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDueDate.Text.ToString()))
		{
			mtxtDueDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDueDate.Text)))
		{
			mtxtDueDate.Focus();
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
			btnCalculate.Focus();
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
		Constant.SearchStr = txtMemCodeTo.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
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

	private void mtxtDueDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}
}
