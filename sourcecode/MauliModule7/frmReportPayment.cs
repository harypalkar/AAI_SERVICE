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
public class frmReportPayment : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("txttitle")]
	private TextBox _txttitle;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtNoTo")]
	private TextBox _txtNoTo;

	[AccessedThroughProperty("txtNoFrom")]
	private TextBox _txtNoFrom;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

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

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grpReporttype")]
	private GroupBox _grpReporttype;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	private int rk;

	private int ck;

	private int lk;

	private double vtotal;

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

	internal virtual TextBox txttitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txttitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txttitle_KeyDown;
			if (_txttitle != null)
			{
				_txttitle.KeyDown -= value2;
			}
			_txttitle = value;
			if (_txttitle != null)
			{
				_txttitle.KeyDown += value2;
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
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown -= value2;
			}
			_cmbReportType = value;
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown += value2;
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

	internal virtual GroupBox grpReporttype
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpReporttype;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpReporttype = value;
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
			KeyEventHandler value2 = cmbSubTranType_KeyDown;
			if (_cmbSubTranType != null)
			{
				_cmbSubTranType.KeyDown -= value2;
			}
			_cmbSubTranType = value;
			if (_cmbSubTranType != null)
			{
				_cmbSubTranType.KeyDown += value2;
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

	[DebuggerNonUserCode]
	public frmReportPayment()
	{
		base.KeyDown += frmReportPayment_KeyDown;
		base.Load += frmReportPayment_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportPayment));
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.btnPrint = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.txttitle = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.grpReporttype = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.grpReporttype.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView3;
		System.Drawing.Point location = new System.Drawing.Point(11, 63);
		dataGridView.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView3;
		System.Drawing.Size size = new System.Drawing.Size(10, 20);
		dataGridView2.Size = size;
		this.DataGridView3.TabIndex = 7;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(11, 89);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 19);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 6;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView1;
		location = new System.Drawing.Point(11, 19);
		dataGridView5.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView1;
		size = new System.Drawing.Size(10, 16);
		dataGridView6.Size = size;
		this.DataGridView1.TabIndex = 5;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(11, 41);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 16);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 8;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(6, 125);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.lblType.TabIndex = 9;
		this.lblType.Text = "Pymt";
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(109, 280);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 10;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblType);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(7, 12);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(19, 23);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 13;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(3, 156);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 19);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 10;
		System.Windows.Forms.TextBox textBox = this.txttitle;
		location = new System.Drawing.Point(109, 173);
		textBox.Location = location;
		this.txttitle.MaxLength = 80;
		this.txttitle.Name = "txttitle";
		System.Windows.Forms.TextBox textBox2 = this.txttitle;
		size = new System.Drawing.Size(141, 20);
		textBox2.Size = size;
		this.txttitle.TabIndex = 7;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(67, 176);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(27, 13);
		label4.Size = size;
		this.Label1.TabIndex = 15;
		this.Label1.Text = "Title";
		this.GroupBox2.Controls.Add(this.cmbSubTranType);
		this.GroupBox2.Controls.Add(this.txtNoTo);
		this.GroupBox2.Controls.Add(this.txtNoFrom);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(16, 41);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(289, 46);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "No. Range";
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSubTranType;
		location = new System.Drawing.Point(5, 16);
		comboBox.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSubTranType;
		size = new System.Drawing.Size(75, 21);
		comboBox2.Size = size;
		this.cmbSubTranType.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.txtNoTo;
		location = new System.Drawing.Point(217, 16);
		textBox3.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox4 = this.txtNoTo;
		size = new System.Drawing.Size(63, 20);
		textBox4.Size = size;
		this.txtNoTo.TabIndex = 3;
		this.txtNoTo.Text = "999999999";
		System.Windows.Forms.TextBox textBox5 = this.txtNoFrom;
		location = new System.Drawing.Point(124, 16);
		textBox5.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtNoFrom;
		size = new System.Drawing.Size(63, 20);
		textBox6.Size = size;
		this.txtNoFrom.TabIndex = 2;
		this.txtNoFrom.Text = "1";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(193, 19);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.Label5.TabIndex = 43;
		this.Label5.Text = "To";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(89, 19);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label7.TabIndex = 42;
		this.Label7.Text = "From";
		this.grpDateRange.Controls.Add(this.mtxtDateFrom);
		this.grpDateRange.Controls.Add(this.mtxtDateTo);
		this.grpDateRange.Controls.Add(this.Label13);
		this.grpDateRange.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateRange;
		location = new System.Drawing.Point(32, 108);
		groupBox5.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateRange;
		size = new System.Drawing.Size(253, 45);
		groupBox6.Size = size;
		this.grpDateRange.TabIndex = 4;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Period Range";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(50, 14);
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
		location = new System.Drawing.Point(161, 14);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 6;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label13;
		location = new System.Drawing.Point(136, 19);
		label9.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label10 = this.Label13;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label13.TabIndex = 43;
		this.Label13.Text = "To";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label14;
		location = new System.Drawing.Point(13, 19);
		label11.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label12 = this.Label14;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "From";
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[2] { "Member Receipt Voucher", "Normal Receipt Voucher" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbReportType;
		location = new System.Drawing.Point(91, 19);
		comboBox3.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbReportType;
		size = new System.Drawing.Size(141, 21);
		comboBox4.Size = size;
		this.cmbReportType.TabIndex = 9;
		this.cmbReportType.Text = "Member Receipt Voucher";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(10, 22);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(66, 13);
		label14.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "Report Type";
		this.grpReporttype.Controls.Add(this.Label2);
		this.grpReporttype.Controls.Add(this.cmbReportType);
		System.Windows.Forms.GroupBox groupBox7 = this.grpReporttype;
		location = new System.Drawing.Point(32, 204);
		groupBox7.Location = location;
		this.grpReporttype.Name = "grpReporttype";
		System.Windows.Forms.GroupBox groupBox8 = this.grpReporttype;
		size = new System.Drawing.Size(253, 50);
		groupBox8.Size = size;
		this.grpReporttype.TabIndex = 8;
		this.grpReporttype.TabStop = false;
		this.grpReporttype.Text = "Report Type";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(182, 280);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button4.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.grpReporttype);
		this.Controls.Add(this.grpDateRange);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txttitle);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportPayment";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Voucher Print";
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.grpReporttype.ResumeLayout(false);
		this.grpReporttype.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportPayment_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportPayment_Load(object sender, EventArgs e)
	{
		mtxtDateFrom.Text = Conversions.ToString(Constant.socFYSTART);
		mtxtDateTo.Text = Conversions.ToString(Constant.socFYEND);
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
		grpVisible.Visible = false;
		if (Operators.CompareString(lblType.Text.Trim(), "Pymt", false) == 0)
		{
			txttitle.Text = "Payment Voucher";
		}
		if (Operators.CompareString(lblType.Text.Trim(), "Rcpt", false) == 0)
		{
			txttitle.Text = "Receipt Voucher";
			grpReporttype.Visible = true;
		}
		else
		{
			grpReporttype.Visible = false;
		}
		if (Operators.CompareString(lblType.Text.Trim(), "Ctra", false) == 0)
		{
			txttitle.Text = "Contra Voucher";
		}
		if (Operators.CompareString(lblType.Text.Trim(), "Jrnl", false) != 0)
		{
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= '" + lblType.Text.Trim() + "' ) order by Sub_Abr asc", selectConnection);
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
		}
		else
		{
			cmbSubTranType.Enabled = false;
			txttitle.Text = "Journal Voucher";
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
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocTranType = '" + lblType.Text + "' AND SocTran.SubTranType='" + cmbSubTranType.Text + "' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SubTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SubTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " AND SocTran.MainAccount='Y' ) ORDER BY SocTran.SubTranNo", selectConnection);
			DataTable dataTable = new DataTable("SocTran");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView1.DataSource = dataTable;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocTranType = '" + lblType.Text + "' AND ((SocTran.SubTranType)='" + cmbSubTranType.Text + "') AND ((SocTran.MainAccount)='N')) ORDER BY SocTran.SubTranNo", selectConnection);
			DataTable dataTable3 = new DataTable("SocTran");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView4.DataSource = dataTable3;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.RowCount = 0;
			DataGridView3.ColumnCount = 33;
			rk = -1;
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
				lk = 1;
				DataGridView3.Rows.Add();
				rk++;
				DataGridView3.Rows[rk].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
				DataGridView3.Rows[rk].Cells[1].Value = DataGridView2.Rows[0].Cells[12].Value.ToString();
				DataGridView3.Rows[rk].Cells[32].Value = DataGridView2.Rows[0].Cells[11].Value.ToString();
				DataGridView3.Rows[rk].Cells[2].Value = DataGridView2.Rows[0].Cells[18].Value.ToString();
				DataGridView3.Rows[rk].Cells[3].Value = DataGridView2.Rows[0].Cells[23].Value.ToString();
				DataGridView3.Rows[rk].Cells[4].Value = DataGridView2.Rows[0].Cells[24].Value.ToString();
				DataGridView3.Rows[rk].Cells[5].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString();
				DataGridView3.Rows[rk].Cells[6].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView3.Rows[rk].Cells[7].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				DataGridView3.Rows[rk].Cells[9].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString();
				DataGridView3.Rows[rk].Cells[10].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString();
				DataGridView3.Rows[rk].Cells[11].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString();
				DataGridView3.Rows[rk].Cells[12].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString();
				DataGridView3.Rows[rk].Cells[13].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString();
				DataGridView3.Rows[rk].Cells[14].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString();
				DataGridView3.Rows[rk].Cells[15].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString();
				ck = 0;
				vtotal = 0.0;
				int num5 = DataGridView4.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[7].Value, DataGridView4.Rows[num6].Cells[7].Value, false))
					{
						if (ck == 14)
						{
							DataGridView3.Rows[rk].Cells[30].Value = vtotal;
							DataGridView3.Rows[rk].Cells[31].Value = GeneralValidation.CRupees(Conversions.ToString(Math.Abs(vtotal)));
							ck = 0;
							vtotal = 0.0;
							DataGridView3.Rows.Add();
							rk++;
							DataGridView3.Rows[rk].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
							DataGridView3.Rows[rk].Cells[1].Value = DataGridView2.Rows[0].Cells[12].Value.ToString();
							DataGridView3.Rows[rk].Cells[32].Value = DataGridView2.Rows[0].Cells[11].Value.ToString();
							DataGridView3.Rows[rk].Cells[2].Value = DataGridView2.Rows[0].Cells[18].Value.ToString();
							DataGridView3.Rows[rk].Cells[3].Value = DataGridView2.Rows[0].Cells[23].Value.ToString();
							DataGridView3.Rows[rk].Cells[4].Value = DataGridView2.Rows[0].Cells[24].Value.ToString();
							DataGridView3.Rows[rk].Cells[5].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString() + "_" + lk;
							DataGridView3.Rows[rk].Cells[6].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
							DataGridView3.Rows[rk].Cells[7].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
							DataGridView3.Rows[rk].Cells[9].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString();
							DataGridView3.Rows[rk].Cells[10].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString();
							DataGridView3.Rows[rk].Cells[11].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString();
							DataGridView3.Rows[rk].Cells[12].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString();
							DataGridView3.Rows[rk].Cells[13].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString();
							DataGridView3.Rows[rk].Cells[14].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString();
							DataGridView3.Rows[rk].Cells[15].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString();
							lk++;
						}
						DataGridView3.Rows[rk].Cells[16 + ck].Value = DataGridView4.Rows[num6].Cells[9].Value.ToString();
						DataGridView3.Rows[rk].Cells[17 + ck].Value = DataGridView4.Rows[num6].Cells[13].Value.ToString();
						vtotal += Conversions.ToDouble(DataGridView4.Rows[num6].Cells[13].Value.ToString());
						ck += 2;
					}
					num6++;
				}
				DataGridView3.Rows[rk].Cells[30].Value = vtotal;
				DataGridView3.Rows[rk].Cells[31].Value = GeneralValidation.CRupees(Conversions.ToString(Math.Abs(vtotal)));
				num2++;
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
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridJV()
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
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.*, SocAccount.AccCode FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranDate)>=#" + Constant.dateRangeFrom + "# And (SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranNo)>=" + Conversions.ToString(Constant.NumberRangeFrom) + " And (SocTran.SocTranNo)<=" + Conversions.ToString(Constant.NumberRangeto) + ")) ORDER BY SocTran.SocTranNo, SocTran.SocTranId", selectConnection);
			DataTable dataTable = new DataTable("SocTran");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView1.DataSource = dataTable;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocTranType = '" + lblType.Text + "' AND ((SocTran.MainAccount)='N')) ORDER BY SocTran.SubTranNo", selectConnection);
			DataTable dataTable3 = new DataTable("SocTran");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView4.DataSource = dataTable3;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.RowCount = 0;
			DataGridView3.ColumnCount = 33;
			rk = -1;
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
				lk = 1;
				DataGridView3.Rows.Add();
				rk++;
				DataGridView3.Rows[rk].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
				DataGridView3.Rows[rk].Cells[1].Value = DataGridView2.Rows[0].Cells[12].Value.ToString();
				DataGridView3.Rows[rk].Cells[32].Value = DataGridView2.Rows[0].Cells[11].Value.ToString();
				DataGridView3.Rows[rk].Cells[2].Value = DataGridView2.Rows[0].Cells[18].Value.ToString();
				DataGridView3.Rows[rk].Cells[3].Value = DataGridView2.Rows[0].Cells[23].Value.ToString();
				DataGridView3.Rows[rk].Cells[4].Value = DataGridView2.Rows[0].Cells[24].Value.ToString();
				DataGridView3.Rows[rk].Cells[5].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString();
				DataGridView3.Rows[rk].Cells[6].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView3.Rows[rk].Cells[7].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				DataGridView3.Rows[rk].Cells[8].Value = DataGridView1.Rows[num2].Cells[29].Value.ToString();
				DataGridView3.Rows[rk].Cells[9].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString();
				DataGridView3.Rows[rk].Cells[10].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString();
				DataGridView3.Rows[rk].Cells[11].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString();
				DataGridView3.Rows[rk].Cells[12].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString();
				DataGridView3.Rows[rk].Cells[13].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString();
				DataGridView3.Rows[rk].Cells[14].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString();
				DataGridView3.Rows[rk].Cells[15].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString();
				ck = 0;
				vtotal = 0.0;
				DataGridView3.Rows[rk].Cells[16].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				Type typeFromHandle = typeof(Math);
				object[] array = new object[2];
				DataGridViewCell dataGridViewCell = DataGridView1.Rows[num2].Cells[13];
				array[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
				array[1] = 2;
				object[] array2 = array;
				bool[] array3 = new bool[2] { true, false };
				object obj = NewLateBinding.LateGet((object)null, typeFromHandle, "Round", array2, (string[])null, (Type[])null, array3);
				if (array3[0])
				{
					dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array2[0]);
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(obj)) > 0.0)
				{
					DataGridViewCell dataGridViewCell2 = DataGridView3.Rows[rk].Cells[17];
					Type typeFromHandle2 = typeof(Math);
					object[] array4 = new object[2];
					object[] array5 = array4;
					DataGridViewCell dataGridViewCell3 = DataGridView1.Rows[num2].Cells[13];
					array5[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell3.Value);
					array4[1] = 2;
					object[] array6 = array4;
					object[] array7 = array6;
					bool[] array8 = new bool[2] { true, false };
					object obj2 = NewLateBinding.LateGet((object)null, typeFromHandle2, "Round", array7, (string[])null, (Type[])null, array8);
					if (array8[0])
					{
						dataGridViewCell3.Value = RuntimeHelpers.GetObjectValue(array6[0]);
					}
					dataGridViewCell2.Value = Conversion.Val(RuntimeHelpers.GetObjectValue(obj2));
					DataGridView3.Rows[rk].Cells[19].Value = "0";
				}
				else
				{
					DataGridView3.Rows[rk].Cells[17].Value = "0";
					DataGridViewCell dataGridViewCell4 = DataGridView3.Rows[rk].Cells[19];
					Type typeFromHandle3 = typeof(Math);
					object[] array6 = new object[2];
					object[] array9 = array6;
					DataGridViewCell dataGridViewCell3 = DataGridView1.Rows[num2].Cells[13];
					array9[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell3.Value);
					array6[1] = 2;
					object[] array4 = array6;
					object[] array10 = array4;
					bool[] array8 = new bool[2] { true, false };
					object obj3 = NewLateBinding.LateGet((object)null, typeFromHandle3, "Round", array10, (string[])null, (Type[])null, array8);
					if (array8[0])
					{
						dataGridViewCell3.Value = RuntimeHelpers.GetObjectValue(array4[0]);
					}
					dataGridViewCell4.Value = Math.Abs(Conversion.Val(RuntimeHelpers.GetObjectValue(obj3)));
				}
				num2++;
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
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(lblType.Text.Trim(), "Jrnl", false) != 0)
		{
			GetFillGrid();
		}
		else
		{
			GetFillGridJV();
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView3.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(lblType.Text.Trim(), "Rcpt", false) != 0)
		{
			val = (ReportDocument)((Operators.CompareString(lblType.Text.Trim(), "Jrnl", false) != 0) ? ((object)new CReportVoucher()) : ((object)new CReportVoucherJV()));
		}
		else
		{
			if (Operators.CompareString(cmbReportType.Text, "Normal Receipt Voucher", false) == 0)
			{
				val = (ReportDocument)(object)new CReportVoucher();
			}
			if (Operators.CompareString(cmbReportType.Text, "Member Receipt Voucher", false) == 0)
			{
				val = (ReportDocument)(object)new CReportVoucherMember();
			}
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("VouType", (object)lblType.Text.Trim());
		val.SetParameterValue("TitleLine1", (object)txttitle.Text.Trim());
		val.SetParameterValue("VouSubType", (object)cmbSubTranType.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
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
			txttitle.Focus();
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
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateFrom.Focus();
		}
	}

	private void txttitle_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (Operators.CompareString(lblType.Text.Trim(), "Rcpt", false) == 0)
			{
				cmbReportType.Focus();
			}
			else
			{
				btnPrint.Focus();
			}
		}
	}

	private void cmbReportType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void cmbSubTranType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNoFrom.Focus();
		}
	}
}
