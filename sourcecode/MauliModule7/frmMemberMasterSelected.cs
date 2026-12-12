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
public class frmMemberMasterSelected : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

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

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("Column1")]
	private DataGridViewCheckBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("chkBillselect")]
	private CheckBox _chkBillselect;

	[AccessedThroughProperty("chkOtherSelect")]
	private CheckBox _chkOtherSelect;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	private int i;

	private int j;

	private int vlcell;

	private int rk;

	private double htot;

	private double vtot;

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

	internal virtual DataGridViewCheckBoxColumn Column1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column2 = value;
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

	internal virtual CheckBox chkBillselect
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBillselect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkBillselect_CheckedChanged;
			if (_chkBillselect != null)
			{
				_chkBillselect.CheckedChanged -= value2;
			}
			_chkBillselect = value;
			if (_chkBillselect != null)
			{
				_chkBillselect.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkOtherSelect
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOtherSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkOtherSelect_CheckedChanged;
			if (_chkOtherSelect != null)
			{
				_chkOtherSelect.CheckedChanged -= value2;
			}
			_chkOtherSelect = value;
			if (_chkOtherSelect != null)
			{
				_chkOtherSelect.CheckedChanged += value2;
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

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
			}
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox2 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmMemberMasterSelected()
	{
		base.KeyDown += frmMemberMasterSelected_KeyDown;
		base.Load += frmMemberMasterSelected_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemberMasterSelected));
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.chkBillselect = new System.Windows.Forms.CheckBox();
		this.chkOtherSelect = new System.Windows.Forms.CheckBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnOk = new System.Windows.Forms.Button();
		this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.SuspendLayout();
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		System.Drawing.Point location = new System.Drawing.Point(852, 332);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		System.Drawing.Size size = new System.Drawing.Size(19, 156);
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
		this.DataGridView2.AllowDrop = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		location = new System.Drawing.Point(702, 112);
		dataGridView5.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(203, 291);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 10;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(215, 18);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(162, 20);
		label2.Size = size;
		this.Label4.TabIndex = 28;
		this.Label4.Text = "Member Bill Master";
		this.GroupBox2.Controls.Add(this.Label9);
		this.GroupBox2.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.btnListTo);
		this.GroupBox2.Controls.Add(this.txtMemCodeTo);
		this.GroupBox2.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(31, 41);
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
		System.Windows.Forms.Label label3 = this.Label9;
		location = new System.Drawing.Point(155, 22);
		label3.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label4 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label9.TabIndex = 97;
		this.Label9.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMemCodeFrom;
		location = new System.Drawing.Point(47, 19);
		textBox.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(80, 20);
		textBox2.Size = size;
		this.txtMemCodeFrom.TabIndex = 1;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.Label10;
		location = new System.Drawing.Point(10, 22);
		label5.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label6 = this.Label10;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label10.TabIndex = 96;
		this.Label10.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnListTo;
		location = new System.Drawing.Point(257, 17);
		button.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button2 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button2.Size = size;
		this.btnListTo.TabIndex = 4;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeTo;
		location = new System.Drawing.Point(178, 19);
		textBox3.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeTo;
		size = new System.Drawing.Size(80, 20);
		textBox4.Size = size;
		this.txtMemCodeTo.TabIndex = 3;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListFrom;
		location = new System.Drawing.Point(126, 17);
		button3.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button4 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button4.Size = size;
		this.btnListFrom.TabIndex = 2;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(213, 442);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button6.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.DataGridView4.AllowDrop = true;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView4.Columns.AddRange(this.Column1, this.Column2);
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(366, 112);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(330, 324);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 85;
		this.Column1.HeaderText = "Column1";
		this.Column1.Name = "Column1";
		this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.Column2.HeaderText = "Column2";
		this.Column2.Name = "Column2";
		this.DataGridView5.AllowDrop = true;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(31, 112);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(329, 324);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 86;
		this.chkBillselect.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkBillselect;
		location = new System.Drawing.Point(425, 63);
		checkBox.Location = location;
		this.chkBillselect.Name = "chkBillselect";
		System.Windows.Forms.CheckBox checkBox2 = this.chkBillselect;
		size = new System.Drawing.Size(95, 17);
		checkBox2.Size = size;
		this.chkBillselect.TabIndex = 87;
		this.chkBillselect.Text = "All Billing Items";
		this.chkBillselect.UseVisualStyleBackColor = true;
		this.chkOtherSelect.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkOtherSelect;
		location = new System.Drawing.Point(557, 63);
		checkBox3.Location = location;
		this.chkOtherSelect.Name = "chkOtherSelect";
		System.Windows.Forms.CheckBox checkBox4 = this.chkOtherSelect;
		size = new System.Drawing.Size(94, 17);
		checkBox4.Size = size;
		this.chkOtherSelect.TabIndex = 88;
		this.chkOtherSelect.Text = "All Other Items";
		this.chkOtherSelect.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(244, 492);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnExit.TabIndex = 90;
		this.btnExit.Text = "&Cancel";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnOk;
		location = new System.Drawing.Point(139, 492);
		button9.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button10 = this.btnOk;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnOk.TabIndex = 89;
		this.btnOk.Text = "O&k";
		this.btnOk.UseVisualStyleBackColor = true;
		this.DataGridViewTextBoxColumn1.HeaderText = "Column2";
		this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox1;
		location = new System.Drawing.Point(503, 22);
		checkBox5.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox1;
		size = new System.Drawing.Size(81, 17);
		checkBox6.Size = size;
		this.CheckBox1.TabIndex = 91;
		this.CheckBox1.Text = "CheckBox1";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.CheckBox2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox2;
		location = new System.Drawing.Point(615, 22);
		checkBox7.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox2;
		size = new System.Drawing.Size(81, 17);
		checkBox8.Size = size;
		this.CheckBox2.TabIndex = 92;
		this.CheckBox2.Text = "CheckBox2";
		this.CheckBox2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(883, 566);
		this.ClientSize = size;
		this.Controls.Add(this.CheckBox2);
		this.Controls.Add(this.CheckBox1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.chkOtherSelect);
		this.Controls.Add(this.chkBillselect);
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberMasterSelected";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Bill Master List";
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmMemberMasterSelected_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMemberMasterSelected_Load(object sender, EventArgs e)
	{
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		checked
		{
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			txtMemCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			txtMemCodeTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			grpVisible.Visible = false;
			GetHeadGrid();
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
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			DataGridViewCheckBoxColumn dataGridViewColumn2 = new DataGridViewCheckBoxColumn();
			DataGridView5.Columns.Add(dataGridViewColumn2);
			DataGridView5.RowCount = 0;
			DataGridView5.ColumnCount = 8;
			DataGridView5.Columns[0].HeaderText = "Select";
			DataGridView5.Columns[7].HeaderText = "Short Name";
			int num4 = DataGridView2.RowCount - 1;
			i = 0;
			while (true)
			{
				int num5 = i;
				int num3 = num4;
				if (num5 > num3)
				{
					break;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[i].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[0].Value);
				DataGridView5.Rows[i].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[1].Value);
				DataGridView5.Rows[i].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[2].Value);
				DataGridView5.Rows[i].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[3].Value);
				DataGridView5.Rows[i].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[4].Value);
				DataGridView5.Rows[i].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[5].Value);
				DataGridView5.Rows[i].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[6].Value);
				DataGridView5.Rows[i].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[7].Value);
				i++;
			}
			DataGridView5.Rows.Add();
			DataGridView5.Rows[i].Cells[0].Value = true;
			DataGridView5.Rows[i].Cells[7].Value = "Interest";
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			DataGridView4.RowCount = 0;
			DataGridView4.Columns[0].HeaderText = "Select";
			DataGridView4.Columns[1].HeaderText = "Short Name";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Name 1";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Name 2";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Name 3";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Name 4";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Address";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Bldg";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Wing";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Type";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "No";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Floor";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Sq.ft.";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Op.Prin.";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Op.Int.";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Contact No.";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Contact No.2";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Email Id";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Email Id2";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Email Id3";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "GSTIN";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "NOC Detail";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Loan Detail";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Parking Detail";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Default Remark";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Default Remark1";
			DataGridView4.Rows.Add();
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = true;
			DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = "Bank Name";
			chkBillselect.Checked = true;
			chkOtherSelect.Checked = true;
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
		if (e.KeyCode != Keys.Return)
		{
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

	private void chkBillselect_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (chkBillselect.Checked)
			{
				int num = DataGridView5.RowCount - 1;
				i = 0;
				while (true)
				{
					int num2 = i;
					int num3 = num;
					if (num2 > num3)
					{
						break;
					}
					DataGridView5.Rows[i].Cells[0].Value = true;
					i++;
				}
			}
			if (chkBillselect.Checked)
			{
				return;
			}
			int num4 = DataGridView5.RowCount - 1;
			i = 0;
			while (true)
			{
				int num5 = i;
				int num3 = num4;
				if (num5 <= num3)
				{
					DataGridView5.Rows[i].Cells[0].Value = false;
					i++;
					continue;
				}
				break;
			}
		}
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmMemberMaster.lblType.Text = "1";
		MyProject.Forms.frmMemberMaster.lblMemForm.Text = txtMemCodeFrom.Text;
		MyProject.Forms.frmMemberMaster.lblMemTo.Text = txtMemCodeTo.Text;
		MyProject.Forms.frmMemberMaster.ShowDialog();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void chkOtherSelect_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (chkOtherSelect.Checked)
			{
				int num = DataGridView4.RowCount - 1;
				i = 0;
				while (true)
				{
					int num2 = i;
					int num3 = num;
					if (num2 > num3)
					{
						break;
					}
					DataGridView4.Rows[i].Cells[0].Value = true;
					i++;
				}
			}
			if (chkOtherSelect.Checked)
			{
				return;
			}
			int num4 = DataGridView4.RowCount - 1;
			i = 0;
			while (true)
			{
				int num5 = i;
				int num3 = num4;
				if (num5 <= num3)
				{
					DataGridView4.Rows[i].Cells[0].Value = false;
					i++;
					continue;
				}
				break;
			}
		}
	}
}
