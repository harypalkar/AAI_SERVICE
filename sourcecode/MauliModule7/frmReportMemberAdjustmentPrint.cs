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
public class frmReportMemberAdjustmentPrint : Form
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
	public frmReportMemberAdjustmentPrint()
	{
		base.Load += frmReportMemberAdjustmentPrint_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemberAdjustmentPrint));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.lblType = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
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
		location = new System.Drawing.Point(50, 300);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 12;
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
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(0, 177);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(20, 123);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 12;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(6, 90);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 20);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 12;
		this.DataGridView4.TabStop = false;
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbType;
		location = new System.Drawing.Point(178, 251);
		comboBox.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbType;
		size = new System.Drawing.Size(90, 21);
		comboBox2.Size = size;
		this.cmbType.TabIndex = 11;
		this.cmbType.Text = "No";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(48, 254);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(112, 13);
		label4.Size = size;
		this.Label1.TabIndex = 14;
		this.Label1.Text = "Print Bldg/Wing Detail";
		System.Windows.Forms.Button button3 = this.btnPdfFile;
		location = new System.Drawing.Point(168, 300);
		button3.Location = location;
		this.btnPdfFile.Name = "btnPdfFile";
		System.Windows.Forms.Button button4 = this.btnPdfFile;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnPdfFile.TabIndex = 13;
		this.btnPdfFile.Text = "Create P&df file";
		this.btnPdfFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(0, 344);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(318, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 16;
		this.GroupBox5.Controls.Add(this.txtNoTo);
		this.GroupBox5.Controls.Add(this.txtNoFrom);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(26, 29);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(253, 45);
		groupBox4.Size = size;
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
		System.Windows.Forms.Label label5 = this.Label11;
		location = new System.Drawing.Point(139, 19);
		label5.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label6 = this.Label11;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.Label11.TabIndex = 43;
		this.Label11.Text = "To";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label12;
		location = new System.Drawing.Point(13, 19);
		label7.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label8 = this.Label12;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label12.TabIndex = 42;
		this.Label12.Text = "From";
		this.grpDateRange.Controls.Add(this.mtxtDateFrom);
		this.grpDateRange.Controls.Add(this.mtxtDateTo);
		this.grpDateRange.Controls.Add(this.Label13);
		this.grpDateRange.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateRange;
		location = new System.Drawing.Point(26, 105);
		groupBox5.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateRange;
		size = new System.Drawing.Size(253, 45);
		groupBox6.Size = size;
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
		System.Windows.Forms.Label label9 = this.Label13;
		location = new System.Drawing.Point(139, 19);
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
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.btnListTo);
		this.GroupBox1.Controls.Add(this.txtMemCodeTo);
		this.GroupBox1.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(26, 173);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(253, 51);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 6;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Range";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(135, 25);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label14.Size = size;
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
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(10, 25);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(30, 13);
		label16.Size = size;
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
		location = new System.Drawing.Point(119, 300);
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
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemberAdjustmentPrint";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Receipt Print";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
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

	private void frmReportMemberAdjustmentPrint_Load(object sender, EventArgs e)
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
			btnPdfFile.Visible = false;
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
			oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.SocTranNo", selectConnection);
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
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.RowCount = 0;
			DataGridView3.ColumnCount = 27;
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
				DataGridView3.Rows.Add();
				DataGridView3.Rows[num2].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
				DataGridView3.Rows[num2].Cells[1].Value = DataGridView2.Rows[0].Cells[11].Value.ToString();
				DataGridView3.Rows[num2].Cells[2].Value = DataGridView2.Rows[0].Cells[18].Value.ToString();
				if (Operators.CompareString(DataGridView2.Rows[0].Cells[23].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView3.Rows[num2].Cells[3].Value = "Email Id: " + DataGridView2.Rows[0].Cells[23].Value.ToString();
				}
				else
				{
					DataGridView3.Rows[num2].Cells[3].Value = "";
				}
				if (Operators.CompareString(DataGridView2.Rows[0].Cells[24].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView3.Rows[num2].Cells[4].Value = "Tel No.: " + DataGridView2.Rows[0].Cells[24].Value.ToString();
				}
				else
				{
					DataGridView3.Rows[num2].Cells[4].Value = "";
				}
				DataGridView3.Rows[num2].Cells[5].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString();
				DataGridView3.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView3.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				DataGridView3.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[9].Value = 0.0 - Conversions.ToDouble(DataGridView1.Rows[num2].Cells[13].Value.ToString());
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
				DataGridView3.Rows[num2].Cells[25].Value = GeneralValidation.CRupees(Conversions.ToString(0.0 - Conversions.ToDouble(DataGridView1.Rows[num2].Cells[13].Value.ToString())));
				DataGridView3.Rows[num2].Cells[26].Value = DataGridView1.Rows[num2].Cells[26].Value.ToString();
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
			DataSet result = default(DataSet);
			return result;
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView3.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportMemberAdjustment();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbType.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	public DataSet PrintReceipt()
	{
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Expected O, but got Unknown
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected O, but got Unknown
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
		ReportDocument val = (ReportDocument)(object)new CReportMemberReceipt();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbType.Text.Trim());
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
			cmbType.Focus();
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
}
