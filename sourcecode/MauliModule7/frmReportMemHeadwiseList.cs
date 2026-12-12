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
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportMemHeadwiseList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtTitle")]
	private TextBox _txtTitle;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("cmbInterest")]
	private ComboBox _cmbInterest;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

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

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	private int i;

	private int j;

	private int vlcell;

	private int rk;

	private double htot;

	private double vtot;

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

	internal virtual TextBox txtTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtTitle_KeyDown;
			if (_txtTitle != null)
			{
				_txtTitle.KeyDown -= value2;
			}
			_txtTitle = value;
			if (_txtTitle != null)
			{
				_txtTitle.KeyDown += value2;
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

	internal virtual GroupBox GroupBox2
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
	public frmReportMemHeadwiseList()
	{
		base.KeyDown += frmReportMemHeadwiseList_KeyDown;
		base.Load += frmReportMemHeadwiseList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemHeadwiseList));
		this.btnPrint = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.cmbInterest = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnPrint;
		System.Drawing.Point location = new System.Drawing.Point(139, 442);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 9;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(561, 376);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(19, 156);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 7;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 16);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView3;
		location = new System.Drawing.Point(6, 41);
		dataGridView3.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView3;
		size = new System.Drawing.Size(10, 18);
		dataGridView4.Size = size;
		this.DataGridView3.TabIndex = 15;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(66, 335);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "Title Line";
		System.Windows.Forms.TextBox textBox = this.txtTitle;
		location = new System.Drawing.Point(139, 332);
		textBox.Location = location;
		this.txtTitle.MaxLength = 60;
		this.txtTitle.Name = "txtTitle";
		System.Windows.Forms.TextBox textBox2 = this.txtTitle;
		size = new System.Drawing.Size(124, 20);
		textBox2.Size = size;
		this.txtTitle.TabIndex = 7;
		this.DataGridView2.AllowDrop = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		location = new System.Drawing.Point(338, 97);
		dataGridView5.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(203, 375);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 10;
		this.cmbInterest.FormattingEnabled = true;
		this.cmbInterest.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbInterest;
		location = new System.Drawing.Point(139, 214);
		comboBox.Location = location;
		this.cmbInterest.Name = "cmbInterest";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbInterest;
		size = new System.Drawing.Size(81, 21);
		comboBox2.Size = size;
		this.cmbInterest.TabIndex = 5;
		this.cmbInterest.Text = "Yes";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(66, 217);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(72, 13);
		label4.Size = size;
		this.Label1.TabIndex = 17;
		this.Label1.Text = "Show Interest";
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[2] { "Code Wise", "Bldg. Wise" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbType;
		location = new System.Drawing.Point(139, 271);
		comboBox3.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbType;
		size = new System.Drawing.Size(81, 21);
		comboBox4.Size = size;
		this.cmbType.TabIndex = 6;
		this.cmbType.Text = "Code Wise";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(66, 274);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(31, 13);
		label6.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Text = "Type";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(215, 18);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(162, 20);
		label8.Size = size;
		this.Label4.TabIndex = 28;
		this.Label4.Text = "Member Bill Master";
		this.GroupBox2.Controls.Add(this.Label9);
		this.GroupBox2.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.btnListTo);
		this.GroupBox2.Controls.Add(this.txtMemCodeTo);
		this.GroupBox2.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(22, 109);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(292, 52);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Member Range";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label9 = this.Label9;
		location = new System.Drawing.Point(155, 22);
		label9.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label10 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label9.TabIndex = 97;
		this.Label9.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(47, 19);
		textBox3.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(80, 20);
		textBox4.Size = size;
		this.txtMemCodeFrom.TabIndex = 1;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label11 = this.Label10;
		location = new System.Drawing.Point(10, 22);
		label11.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label12 = this.Label10;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.Label10.TabIndex = 96;
		this.Label10.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListTo;
		location = new System.Drawing.Point(257, 17);
		button3.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button4 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button4.Size = size;
		this.btnListTo.TabIndex = 4;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeTo;
		location = new System.Drawing.Point(178, 19);
		textBox5.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeTo;
		size = new System.Drawing.Size(80, 20);
		textBox6.Size = size;
		this.txtMemCodeTo.TabIndex = 3;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListFrom;
		location = new System.Drawing.Point(126, 17);
		button5.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button6 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button6.Size = size;
		this.btnListFrom.TabIndex = 2;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(66, 379);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(59, 13);
		label14.Size = size;
		this.Label5.TabIndex = 31;
		this.Label5.Text = "Show Zero";
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbZero;
		location = new System.Drawing.Point(139, 376);
		comboBox5.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbZero;
		size = new System.Drawing.Size(81, 21);
		comboBox6.Size = size;
		this.cmbZero.TabIndex = 8;
		this.cmbZero.Text = "Yes";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(213, 442);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button8.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.cmbZero);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.cmbType);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbInterest);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtTitle);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemHeadwiseList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Bill Master List";
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportMemHeadwiseList_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemHeadwiseList_Load(object sender, EventArgs e)
	{
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		checked
		{
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			txtMemCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			txtMemCodeTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			txtTitle.Text = "Members Headwise List";
			grpVisible.Visible = false;
			GetHeadGrid();
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		GetFillGrid();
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView3.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value));
		}
		ReportDocument val = (ReportDocument)((Operators.CompareString(cmbType.Text.Trim(), "Code Wise", false) != 0) ? ((object)new CReportMemberHeadwiseListBldgwise()) : ((object)new CReportMemberHeadwiseList()));
		string text = txtTitle.Text.Trim();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		i = 1;
		checked
		{
			int num;
			int num2;
			do
			{
				val.SetParameterValue("H" + i.ToString().Trim() + "", (object)"");
				i++;
				num = i;
				num2 = 27;
			}
			while (num <= num2);
			rk = 0;
			int num3 = DataGridView2.RowCount - 1;
			i = 0;
			while (true)
			{
				int num4 = i;
				num2 = num3;
				if (num4 > num2)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[i].Cells[0].Value, (object)true, false))
				{
					rk++;
				}
				i++;
			}
			if (Operators.CompareString(cmbInterest.Text.Trim(), "Yes", false) != 0)
			{
				rk--;
			}
			int num5 = rk + 1;
			i = 0;
			while (true)
			{
				int num6 = i;
				num2 = num5;
				if (num6 > num2)
				{
					break;
				}
				val.SetParameterValue("H" + Conversion.Val((object)(i + 1)).ToString().Trim() + "", (object)DataGridView3.Columns[i + 8].HeaderText.Trim());
				rk = i;
				i++;
			}
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			MyProject.Forms.frmCRShow.ShowDialog();
			MyProject.Forms.frmCRShow.Dispose();
		}
	}

	public DataSet GetHeadGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId,SocAccount.AccCode,SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", oleDbConnection);
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView2.Columns.Add(dataGridViewColumn);
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		checked
		{
			int num = DataGridView2.RowCount - 1;
			i = 0;
			while (true)
			{
				int num2 = i;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				DataGridView2.Rows[i].Cells[0].Value = true;
				i++;
			}
			DataGridView2.Columns[0].HeaderText = "Select";
			DataGridView2.Columns[1].Visible = false;
			DataGridView2.Columns[2].Visible = false;
			DataGridView2.Columns[3].Visible = false;
			DataGridView2.Columns[4].Visible = false;
			DataGridView2.Columns[5].Visible = false;
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].HeaderText = "Short Name";
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.SocMemId,SocMember.MemCode,SocMember.Bldg,SocMember.Wing,SocMember.FlatType,SocMember.FlatNo,SocMember.MemName,SocMember.Sqft, SocBillMaster.* FROM SocBillMaster INNER JOIN SocMember ON SocBillMaster.SocMemId = SocMember.SocMemId WHERE (((SocMember.MemCode)>= '" + Constant.MemberCodeRangeFrom + "' AND (SocMember.MemCode)<='" + Constant.MemberCodeRangeto + "')) order by SocMember.MemCode asc", selectConnection);
		DataTable dataTable = new DataTable("SocBillMaster");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView3.ColumnCount = 0;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.ColumnCount = 38;
		if (Operators.CompareString(cmbZero.Text, "Yes", false) == 0)
		{
			DataGridView3.RowCount = DataGridView1.RowCount;
		}
		if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
		{
			DataGridView3.RowCount = 0;
		}
		DataGridView3.Columns[0].Name = "C1";
		DataGridView3.Columns[1].Name = "C2";
		DataGridView3.Columns[2].Name = "C3";
		DataGridView3.Columns[3].Name = "C4";
		DataGridView3.Columns[4].Name = "C5";
		DataGridView3.Columns[5].Name = "C6";
		DataGridView3.Columns[6].Name = "C7";
		DataGridView3.Columns[7].Name = "C8";
		DataGridView3.Columns[8].Name = "C9";
		DataGridView3.Columns[9].Name = "C10";
		DataGridView3.Columns[10].Name = "C11";
		DataGridView3.Columns[11].Name = "C12";
		DataGridView3.Columns[12].Name = "C13";
		DataGridView3.Columns[13].Name = "C14";
		DataGridView3.Columns[14].Name = "C15";
		DataGridView3.Columns[15].Name = "C16";
		DataGridView3.Columns[16].Name = "C17";
		DataGridView3.Columns[17].Name = "C18";
		DataGridView3.Columns[18].Name = "C19";
		DataGridView3.Columns[19].Name = "C20";
		DataGridView3.Columns[20].Name = "C21";
		DataGridView3.Columns[21].Name = "C22";
		DataGridView3.Columns[22].Name = "C23";
		DataGridView3.Columns[23].Name = "C24";
		DataGridView3.Columns[24].Name = "C25";
		DataGridView3.Columns[25].Name = "C26";
		DataGridView3.Columns[26].Name = "C27";
		DataGridView3.Columns[27].Name = "C28";
		DataGridView3.Columns[28].Name = "C29";
		DataGridView3.Columns[29].Name = "C30";
		DataGridView3.Columns[30].Name = "C31";
		DataGridView3.Columns[31].Name = "C32";
		DataGridView3.Columns[32].Name = "C33";
		DataGridView3.Columns[33].Name = "C34";
		DataGridView3.Columns[34].Name = "C35";
		DataGridView3.Columns[35].Name = "C36";
		DataGridView3.Columns[36].Name = "C37";
		DataGridView3.Columns[37].Name = "C38";
		DataGridView3.Columns[0].Visible = false;
		DataGridView3.Columns[1].HeaderText = " Code ";
		DataGridView3.Columns[1].Width = 70;
		DataGridView3.Columns[6].HeaderText = " Name ";
		DataGridView3.Columns[7].HeaderText = " Sq.ft. ";
		rk = 0;
		checked
		{
			int num = DataGridView2.RowCount - 1;
			i = 0;
			while (true)
			{
				int num2 = i;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[i].Cells[0].Value, (object)true, false))
				{
					DataGridView3.Columns[rk + 8].HeaderText = DataGridView2.Rows[i].Cells[7].Value.ToString();
					DataGridView3.Columns[rk + 8].Width = 70;
					rk++;
				}
				i++;
			}
			if (Operators.CompareString(cmbInterest.Text, "Yes", false) == 0)
			{
				DataGridView3.Columns[rk + 8].HeaderText = " Interest ";
				DataGridView3.Columns[rk + 9].HeaderText = " Total ";
			}
			else
			{
				DataGridView3.Columns[rk + 8].HeaderText = " Total ";
			}
			if (Operators.CompareString(cmbZero.Text, "Yes", false) == 0)
			{
				int num4 = DataGridView1.RowCount - 1;
				i = 0;
				while (true)
				{
					int num5 = i;
					int num3 = num4;
					if (num5 > num3)
					{
						break;
					}
					htot = 0.0;
					DataGridView3.Rows[i].Cells[0].Value = DataGridView1.Rows[i].Cells[0].Value.ToString();
					DataGridView3.Rows[i].Cells[1].Value = DataGridView1.Rows[i].Cells[1].Value.ToString();
					DataGridView3.Rows[i].Cells[2].Value = DataGridView1.Rows[i].Cells[2].Value.ToString();
					DataGridView3.Rows[i].Cells[3].Value = DataGridView1.Rows[i].Cells[3].Value.ToString();
					DataGridView3.Rows[i].Cells[4].Value = DataGridView1.Rows[i].Cells[4].Value.ToString();
					DataGridView3.Rows[i].Cells[5].Value = DataGridView1.Rows[i].Cells[5].Value.ToString();
					DataGridView3.Rows[i].Cells[6].Value = DataGridView1.Rows[i].Cells[6].Value.ToString();
					DataGridView3.Rows[i].Cells[7].Value = DataGridView1.Rows[i].Cells[7].Value.ToString();
					rk = 3;
					int num6 = DataGridView2.RowCount - 1;
					j = 0;
					while (true)
					{
						int num7 = j;
						num3 = num6;
						if (num7 > num3)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[j].Cells[0].Value, (object)true, false))
						{
							if (Operators.CompareString(DataGridView1.Rows[i].Cells[j + 10].Value.ToString(), "", false) == 0)
							{
								DataGridView1.Rows[i].Cells[j + 10].Value = 0;
							}
							DataGridView3.Rows[i].Cells[rk + 8].Value = DataGridView1.Rows[i].Cells[j + 10].Value.ToString();
							htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[j + 10].Value));
							rk++;
						}
						j++;
					}
					if (Operators.CompareString(cmbInterest.Text, "Yes", false) == 0)
					{
						if (Operators.CompareString(DataGridView1.Rows[i].Cells[31].Value.ToString(), "", false) == 0)
						{
							DataGridView1.Rows[i].Cells[31].Value = 0;
						}
						DataGridView3.Rows[i].Cells[rk + 8].Value = DataGridView1.Rows[i].Cells[31].Value.ToString();
						htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[31].Value));
						DataGridView3.Rows[i].Cells[rk + 9].Value = htot.ToString();
						DataGridView3.Columns[rk + 9].ReadOnly = true;
					}
					else
					{
						DataGridView3.Rows[i].Cells[rk + 8].Value = htot.ToString();
						DataGridView3.Columns[rk + 8].ReadOnly = true;
					}
					i++;
				}
			}
			if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
			{
				int num8 = DataGridView1.RowCount - 1;
				i = 0;
				while (true)
				{
					int num9 = i;
					int num3 = num8;
					if (num9 > num3)
					{
						break;
					}
					string text = "0";
					htot = 0.0;
					int num10 = DataGridView2.RowCount - 1;
					j = 0;
					while (true)
					{
						int num11 = j;
						num3 = num10;
						if (num11 > num3)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[j].Cells[0].Value, (object)true, false))
						{
							if (Operators.CompareString(DataGridView1.Rows[i].Cells[j + 10].Value.ToString(), "", false) == 0)
							{
								DataGridView1.Rows[i].Cells[j + 10].Value = 0;
							}
							htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[j + 10].Value));
							rk++;
						}
						j++;
					}
					if (Operators.CompareString(cmbInterest.Text, "Yes", false) == 0)
					{
						if (Operators.CompareString(DataGridView1.Rows[i].Cells[31].Value.ToString(), "", false) == 0)
						{
							DataGridView1.Rows[i].Cells[31].Value = 0;
						}
						htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[31].Value));
					}
					if (htot == 0.0)
					{
						text = "1";
					}
					if (Operators.CompareString(text, "0", false) == 0)
					{
						htot = 0.0;
						DataGridView3.Rows.Add();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = DataGridView1.Rows[i].Cells[0].Value.ToString();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = DataGridView1.Rows[i].Cells[1].Value.ToString();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = DataGridView1.Rows[i].Cells[2].Value.ToString();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = DataGridView1.Rows[i].Cells[3].Value.ToString();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = DataGridView1.Rows[i].Cells[4].Value.ToString();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = DataGridView1.Rows[i].Cells[5].Value.ToString();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = DataGridView1.Rows[i].Cells[6].Value.ToString();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = DataGridView1.Rows[i].Cells[7].Value.ToString();
						rk = 3;
						int num12 = DataGridView2.RowCount - 1;
						j = 0;
						while (true)
						{
							int num13 = j;
							num3 = num12;
							if (num13 > num3)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[j].Cells[0].Value, (object)true, false))
							{
								if (Operators.CompareString(DataGridView1.Rows[i].Cells[j + 10].Value.ToString(), "", false) == 0)
								{
									DataGridView1.Rows[i].Cells[j + 10].Value = 0;
								}
								DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[rk + 8].Value = DataGridView1.Rows[i].Cells[j + 10].Value.ToString();
								htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[j + 10].Value));
								rk++;
							}
							j++;
						}
						if (Operators.CompareString(cmbInterest.Text, "Yes", false) == 0)
						{
							if (Operators.CompareString(DataGridView1.Rows[i].Cells[31].Value.ToString(), "", false) == 0)
							{
								DataGridView1.Rows[i].Cells[31].Value = 0;
							}
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[rk + 8].Value = DataGridView1.Rows[i].Cells[31].Value.ToString();
							htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[31].Value));
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[rk + 9].Value = htot.ToString();
							DataGridView3.Columns[rk + 9].ReadOnly = true;
						}
						else
						{
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[rk + 8].Value = htot.ToString();
							DataGridView3.Columns[rk + 8].ReadOnly = true;
						}
					}
					i++;
				}
			}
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
			i = 0;
			while (true)
			{
				int num3 = i;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeFrom.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = i;
				}
				i++;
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
			cmbInterest.Focus();
		}
	}

	private void txtMemCodeTo_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			i = 0;
			while (true)
			{
				int num3 = i;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeTo.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = i;
				}
				i++;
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

	private void cmbInterest_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbType.Focus();
		}
	}

	private void cmbType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtTitle.Focus();
		}
	}

	private void txtTitle_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbZero.Focus();
		}
	}

	private void cmbZero_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}
}
