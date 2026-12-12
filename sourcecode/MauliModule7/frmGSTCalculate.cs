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
public class frmGSTCalculate : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCalculate")]
	private Button _btnCalculate;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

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

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	private double vCGSTrate;

	private double varrprin;

	private double varrint;

	private double vint;

	private double vSGSTrate;

	private double vGSTLimitAmt;

	private int vCGSTround;

	private int vSGSTround;

	private string vinttype;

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

	[DebuggerNonUserCode]
	public frmGSTCalculate()
	{
		base.KeyDown += frmGSTCalculate_KeyDown;
		base.Load += frmGSTCalculate_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmGSTCalculate));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCalculate = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.Label4 = new System.Windows.Forms.Label();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.grpMemberList = new System.Windows.Forms.GroupBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpMemberList.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(843, 496);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 7;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCalculate;
		location = new System.Drawing.Point(843, 138);
		button3.Location = location;
		this.btnCalculate.Name = "btnCalculate";
		System.Windows.Forms.Button button4 = this.btnCalculate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnCalculate.TabIndex = 6;
		this.btnCalculate.Text = "&Calculate";
		this.btnCalculate.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(5, 72);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 15;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 53);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 70;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 18);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 13);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 71;
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(948, 443);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(24, 107);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 72;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(6, 37);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 84;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(833, 9);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(139, 20);
		label2.Size = size;
		this.Label4.TabIndex = 73;
		this.Label4.Text = "GST Calculation";
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(805, 177);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(178, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 74;
		this.grpMemberList.Controls.Add(this.Label15);
		this.grpMemberList.Controls.Add(this.txtMemCodeFrom);
		this.grpMemberList.Controls.Add(this.Label16);
		this.grpMemberList.Controls.Add(this.btnListTo);
		this.grpMemberList.Controls.Add(this.txtMemCodeTo);
		this.grpMemberList.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.grpMemberList;
		location = new System.Drawing.Point(814, 43);
		groupBox3.Location = location;
		this.grpMemberList.Name = "grpMemberList";
		System.Windows.Forms.GroupBox groupBox4 = this.grpMemberList;
		size = new System.Drawing.Size(158, 89);
		groupBox4.Size = size;
		this.grpMemberList.TabIndex = 1;
		this.grpMemberList.TabStop = false;
		this.grpMemberList.Text = "Member Range";
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label15.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label3 = this.Label15;
		location = new System.Drawing.Point(17, 55);
		label3.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label4 = this.Label15;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label15.TabIndex = 97;
		this.Label15.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMemCodeFrom;
		location = new System.Drawing.Point(43, 20);
		textBox.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(76, 22);
		textBox2.Size = size;
		this.txtMemCodeFrom.TabIndex = 2;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label16.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.Label16;
		location = new System.Drawing.Point(7, 25);
		label5.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label6 = this.Label16;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label16.TabIndex = 96;
		this.Label16.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListTo;
		location = new System.Drawing.Point(118, 49);
		button5.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button6 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button6.Size = size;
		this.btnListTo.TabIndex = 5;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeTo;
		location = new System.Drawing.Point(43, 50);
		textBox3.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeTo;
		size = new System.Drawing.Size(76, 22);
		textBox4.Size = size;
		this.txtMemCodeTo.TabIndex = 4;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListFrom;
		location = new System.Drawing.Point(118, 19);
		button7.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button8 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button8.Size = size;
		this.btnListFrom.TabIndex = 3;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(916, 497);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(0, 0);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(805, 563);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 84;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(984, 562);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.grpMemberList);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnCalculate);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmGSTCalculate";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpMemberList.ResumeLayout(false);
		this.grpMemberList.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmGSTCalculate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmGSTCalculate_Load(object sender, EventArgs e)
	{
		btnCalculate.Enabled = true;
		grpVisible.Visible = false;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		checked
		{
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
			txtMemCodeFrom.Focus();
			pb1.Visible = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnCalculate_Click(object sender, EventArgs e)
	{
		btnCalculate.Enabled = false;
		pb1.Visible = true;
		pb1.Value = 0;
		GetFillGrid();
		vCGSTrate = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[112].Value));
		checked
		{
			vCGSTround = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[113].Value)));
			vSGSTrate = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[118].Value));
			vSGSTround = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[119].Value)));
			vGSTLimitAmt = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[120].Value));
			string text = "00";
			string text2 = "00";
			int rowCount = DataGridView2.RowCount;
			if (rowCount <= 9)
			{
				text2 = "AMT0" + rowCount.ToString().Trim();
				text = "AMT0" + (rowCount - 1).ToString().Trim();
			}
			else
			{
				text2 = "AMT" + rowCount.ToString().Trim();
				text = ((rowCount != 10) ? ("AMT" + (rowCount - 1).ToString().Trim()) : ("AMT0" + (rowCount - 1).ToString().Trim()));
			}
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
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
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocBillMaster set " + text, " = 0 where SocBillMasteId ="), DataGridView1.Rows[num2].Cells[1].Value), (object)""));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocBillMaster set " + text2, " = 0 where SocBillMasteId ="), DataGridView1.Rows[num2].Cells[1].Value), (object)""));
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				int num10 = rowCount - 3;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					num4 = num10;
					if (num12 > num4)
					{
						break;
					}
					num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num11 + 3].Value));
					if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num11].Cells[4].Value, (object)true, false))
					{
						num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num11 + 3].Value));
						if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num11].Cells[9].Value, (object)true, false))
						{
							num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num11 + 3].Value));
						}
					}
					num11++;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[0].Cells[108].Value, (object)true, false))
				{
					num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[24].Value));
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[0].Cells[121].Value, (object)true, false))
					{
						num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[24].Value));
					}
				}
				num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[24].Value));
				if (vGSTLimitAmt >= num8)
				{
					num5 -= num8;
				}
				if (Math.Round(Conversion.Val((object)num5), 2) > 0.0)
				{
					num6 = Math.Round(num5 * vCGSTrate / 100.0, vCGSTround);
					num7 = Math.Round(num5 * vSGSTrate / 100.0, vSGSTround);
				}
				else
				{
					num6 = 0.0;
					num7 = 0.0;
				}
				cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocBillMaster set " + text, " = "), Conversions.ToString(Conversion.Val((object)num6))), " where SocBillMasteId ="), DataGridView1.Rows[num2].Cells[1].Value), (object)""));
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocBillMaster set " + text2, " = "), Conversions.ToString(Conversion.Val((object)num7))), " where SocBillMasteId ="), DataGridView1.Rows[num2].Cells[1].Value), (object)""));
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				DataGridView5.Rows.Add();
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value);
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[28].Value);
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[27].Value);
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = num5;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = num6;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = num7;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = num5 + num6 + num7;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = num9 - num5;
				DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[8].Value = num5 + num6 + num7 + (num9 - num5);
				pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView1.RowCount + 1) * 100.0);
				num2++;
			}
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemCode, SocBillMaster.SocBillMasteId, SocBillMaster.SocMemId, SocBillMaster.Amt01, SocBillMaster.Amt02, SocBillMaster.Amt03, SocBillMaster.Amt04, SocBillMaster.Amt05, SocBillMaster.Amt06, SocBillMaster.Amt07, SocBillMaster.Amt08, SocBillMaster.Amt09, SocBillMaster.Amt10, SocBillMaster.Amt11, SocBillMaster.Amt12, SocBillMaster.Amt13, SocBillMaster.Amt14, SocBillMaster.Amt15, SocBillMaster.Amt16, SocBillMaster.Amt17, SocBillMaster.Amt18, SocBillMaster.Amt19, SocBillMaster.Amt20, SocBillMaster.Amt21, SocBillMaster.AmtInt, SocBillMaster.AmtSTax, SocBillMaster.AmtTotal FROM SocBillMaster INNER JOIN SocMember ON SocBillMaster.SocMemId = SocMember.SocMemId WHERE(((SocMember.MemCode) >= '" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocMember.MemCode) <= '" + Constant.MemberCodeRangeto.Trim() + "')) ORDER BY SocMember.MemCode", oleDbConnection);
			DataTable dataTable = new DataTable("SocMember");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView4.DataSource = dataTable;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			int num13 = DataGridView1.RowCount - 1;
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				int num4 = num13;
				if (num15 > num4)
				{
					break;
				}
				double num5 = 0.0;
				int num16 = rowCount - 1;
				int num17 = 1;
				while (true)
				{
					int num18 = num17;
					num4 = num16;
					if (num18 > num4)
					{
						break;
					}
					num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[num17 + 2].Value));
					num17++;
				}
				num5 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num14].Cells[24].Value));
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocBillMaster set AmtTotal = " + Conversions.ToString(Conversion.Val((object)num5)), " where SocBillMasteId ="), DataGridView1.Rows[num14].Cells[1].Value), (object)""));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				pb1.Value = (int)Math.Round((double)num14 / (double)(DataGridView1.RowCount + 1) * 100.0);
				num14++;
			}
			pb1.Visible = false;
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemCode, SocBillMaster.SocBillMasteId, SocBillMaster.SocMemId, SocBillMaster.Amt01, SocBillMaster.Amt02, SocBillMaster.Amt03, SocBillMaster.Amt04, SocBillMaster.Amt05, SocBillMaster.Amt06, SocBillMaster.Amt07, SocBillMaster.Amt08, SocBillMaster.Amt09, SocBillMaster.Amt10, SocBillMaster.Amt11, SocBillMaster.Amt12, SocBillMaster.Amt13, SocBillMaster.Amt14, SocBillMaster.Amt15, SocBillMaster.Amt16, SocBillMaster.Amt17, SocBillMaster.Amt18, SocBillMaster.Amt19, SocBillMaster.Amt20, SocBillMaster.Amt21, SocBillMaster.AmtInt, SocBillMaster.AmtSTax, SocBillMaster.AmtTotal, SocMember.MemMobile2, SocMember.MemName FROM SocBillMaster INNER JOIN SocMember ON SocBillMaster.SocMemId = SocMember.SocMemId WHERE(((SocMember.MemCode) >= '" + Constant.MemberCodeRangeFrom.Trim() + "' And (SocMember.MemCode) <= '" + Constant.MemberCodeRangeto.Trim() + "')) ORDER BY SocMember.MemCode", selectConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocBillSetting.IsGST, SocBillSetting.GSTRate, SocBillSetting.GSTRoundedupto, SocBillSetting.GSTRate0, SocBillSetting.GSTRoundedupto0, SocBillSetting.IsGSTLimit FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", selectConnection);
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
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 12;
		DataGridView5.Columns[0].HeaderText = "Code";
		DataGridView5.Columns[1].HeaderText = "Member Name";
		DataGridView5.Columns[2].HeaderText = "GST No.";
		DataGridView5.Columns[3].HeaderText = "Taxable Amount";
		DataGridView5.Columns[4].HeaderText = "CGST";
		DataGridView5.Columns[5].HeaderText = "SGST";
		DataGridView5.Columns[6].HeaderText = "TAX Inovice";
		DataGridView5.Columns[7].HeaderText = "Non Taxbale Total";
		DataGridView5.Columns[8].HeaderText = "TOTAL";
		DataGridView5.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView5.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataSet result = default(DataSet);
		return result;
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
}
