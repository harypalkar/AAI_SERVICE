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
public class frmStatIList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnWord")]
	private Button _btnWord;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnModify")]
	private Button _btnModify;

	[AccessedThroughProperty("txtMaxMemCode")]
	private TextBox _txtMaxMemCode;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	internal virtual Button btnWord
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnWord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnWord_Click;
			if (_btnWord != null)
			{
				_btnWord.Click -= value2;
			}
			_btnWord = value;
			if (_btnWord != null)
			{
				_btnWord.Click += value2;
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

	internal virtual Button btnModify
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnModify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnModify_Click;
			if (_btnModify != null)
			{
				_btnModify.Click -= value2;
			}
			_btnModify = value;
			if (_btnModify != null)
			{
				_btnModify.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMaxMemCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaxMemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaxMemCode = value;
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
			DataGridViewCellEventHandler value2 = DataGridView1_CellDoubleClick;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick -= value2;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick += value2;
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

	[DebuggerNonUserCode]
	public frmStatIList()
	{
		base.Load += frmStatIList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatIList));
		this.btnWord = new System.Windows.Forms.Button();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxMemCode = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnWord;
		System.Drawing.Point location = new System.Drawing.Point(556, 531);
		button.Location = location;
		this.btnWord.Name = "btnWord";
		System.Windows.Forms.Button button2 = this.btnWord;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnWord.TabIndex = 33;
		this.btnWord.Text = "&Print Preview";
		this.btnWord.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView5.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView5;
		location = new System.Drawing.Point(231, 12);
		dataGridView.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		this.DataGridView5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView5;
		size = new System.Drawing.Size(36, 38);
		dataGridView2.Size = size;
		this.DataGridView5.TabIndex = 26;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView4.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView4;
		location = new System.Drawing.Point(111, 12);
		dataGridView3.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView4;
		size = new System.Drawing.Size(35, 38);
		dataGridView4.Size = size;
		this.DataGridView4.TabIndex = 25;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView6.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView6.DefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView6;
		location = new System.Drawing.Point(193, 12);
		dataGridView5.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		this.DataGridView6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView6;
		size = new System.Drawing.Size(32, 38);
		dataGridView6.Size = size;
		this.DataGridView6.TabIndex = 27;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView3.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView3;
		location = new System.Drawing.Point(152, 12);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(35, 38);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 24;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView2;
		location = new System.Drawing.Point(69, 12);
		dataGridView9.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView2;
		size = new System.Drawing.Size(36, 36);
		dataGridView10.Size = size;
		this.DataGridView2.TabIndex = 23;
		System.Windows.Forms.Button button3 = this.btnModify;
		location = new System.Drawing.Point(346, 530);
		button3.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button4 = this.btnModify;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnModify.TabIndex = 29;
		this.btnModify.Text = "&Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMaxMemCode;
		location = new System.Drawing.Point(104, 537);
		textBox.Location = location;
		this.txtMaxMemCode.Name = "txtMaxMemCode";
		System.Windows.Forms.TextBox textBox2 = this.txtMaxMemCode;
		size = new System.Drawing.Size(56, 20);
		textBox2.Size = size;
		this.txtMaxMemCode.TabIndex = 32;
		this.txtMaxMemCode.Text = "0";
		this.txtMaxMemCode.Visible = false;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle12;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView1;
		location = new System.Drawing.Point(-1, 3);
		dataGridView11.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView1;
		size = new System.Drawing.Size(995, 511);
		dataGridView12.Size = size;
		this.DataGridView1.TabIndex = 31;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(451, 531);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnExit.TabIndex = 30;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.DataGridView5);
		this.GroupBox1.Controls.Add(this.DataGridView4);
		this.GroupBox1.Controls.Add(this.DataGridView6);
		this.GroupBox1.Controls.Add(this.DataGridView3);
		this.GroupBox1.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(11, 374);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(273, 128);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 34;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "GroupBox1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.btnWord);
		this.Controls.Add(this.btnModify);
		this.Controls.Add(this.txtMaxMemCode);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.GroupBox1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatIList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "\"I\" Register";
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatIList_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT IReg.Isrno,Member.MemRegn,Member.FlatNo,Member.MemName,Ireg.*,Member.Raddress,Member.Paddress FROM Member INNER JOIN IReg ON Member.MemID = IReg.MemId order by IReg.Isrno asc", oleDbConnection);
		DataTable dataTable = new DataTable("IReg");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[0].HeaderText = "'I' Sr.No.";
		DataGridView1.Columns[0].Width = 150;
		DataGridView1.Columns[1].Width = 150;
		DataGridView1.Columns[2].Width = 150;
		DataGridView1.Columns[3].Width = 500;
		DataGridView1.AllowUserToAddRows = false;
		if (DataGridView1.RowCount == 0)
		{
			Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			oleDbConnection.Close();
			Close();
		}
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGridforRegister()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT IReg.MemId,Member.* FROM Member INNER JOIN IReg ON Member.MemID = IReg.MemId order by IReg.Isrno asc", oleDbConnection);
		DataTable dataTable = new DataTable("Member");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.ColumnHeadersVisible = true;
		DataGridView2.RowHeadersVisible = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT IReg.MemId,SReg.* FROM SReg INNER JOIN IReg ON SReg.MemID = IReg.MemId order by SReg.MemId asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SReg");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.ColumnHeadersVisible = true;
		DataGridView3.RowHeadersVisible = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT IReg.MemId,NReg.* FROM NReg INNER JOIN IReg ON NReg.MemID = IReg.MemId order by NReg.MemId asc", oleDbConnection);
		DataTable dataTable3 = new DataTable("NReg");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.ColumnHeadersVisible = true;
		DataGridView4.RowHeadersVisible = false;
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT Ireg.* FROM Member INNER JOIN IReg ON Member.MemID = IReg.MemId order by IReg.Isrno asc", oleDbConnection);
		DataTable dataTable4 = new DataTable("IReg");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView5.DataSource = dataTable4;
		DataGridView5.ReadOnly = true;
		DataGridView5.ColumnHeadersVisible = true;
		DataGridView5.RowHeadersVisible = false;
		oleDbConnection.Close();
		DataGridView6.ColumnCount = 0;
		DataGridView6.Rows.Clear();
		DataGridView6.ColumnHeadersVisible = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView dataGridView = DataGridView6;
		dataGridView.Columns.Add("DC1", "DC1");
		dataGridView.Columns.Add("DC2", "DC2");
		dataGridView.Columns.Add("DC3", "DC3");
		dataGridView.Columns.Add("DC4", "DC4");
		dataGridView.Columns.Add("DC5", "DC5");
		dataGridView.Columns.Add("DC6", "DC6");
		dataGridView.Columns.Add("DC7", "DC7");
		dataGridView.Columns.Add("DC8", "DC8");
		dataGridView.Columns.Add("DC9", "DC9");
		dataGridView.Columns.Add("DC10", "DC10");
		dataGridView.Columns.Add("DC11", "DC11");
		dataGridView.Columns.Add("DC12", "DC12");
		dataGridView.Columns.Add("DC13", "DC13");
		dataGridView.Columns.Add("DC14", "DC14");
		dataGridView.Columns.Add("DC15", "DC15");
		dataGridView.Columns.Add("DC16", "DC16");
		dataGridView.Columns.Add("DC17", "DC17");
		dataGridView.Columns.Add("DC18", "DC18");
		dataGridView.Columns.Add("DC19", "DC19");
		dataGridView.Columns.Add("DC20", "DC20");
		dataGridView.Columns.Add("DC21", "DC21");
		dataGridView.Columns.Add("DC22", "DC22");
		dataGridView.Columns.Add("DC23", "DC23");
		dataGridView.Columns.Add("DC24", "DC24");
		dataGridView = null;
		checked
		{
			if (MyProject.Forms.frmDigNumberStat.rb2.Checked)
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
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value)))
					{
						DataGridView1.Rows[num2].Cells[0].Value = 0;
					}
					num2++;
				}
			}
			int num5 = -1;
			int num6 = DataGridView1.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num4 = num6;
				if (num8 > num4)
				{
					break;
				}
				int num9 = 0;
				if (MyProject.Forms.frmDigNumberStat.Rb1.Checked)
				{
					num9 = 1;
				}
				else if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectGreaterEqual(DataGridView1.Rows[num7].Cells[0].Value, (object)Conversion.Val(MyProject.Forms.frmDigNumberStat.txtNoFrom.Text.Trim()), false), Operators.CompareObjectLessEqual(DataGridView1.Rows[num7].Cells[0].Value, (object)Conversion.Val(MyProject.Forms.frmDigNumberStat.txtNoTo.Text.Trim()), false))))
				{
					num9 = 1;
				}
				if (num9 == 1)
				{
					int num10 = 0;
					DataGridView6.Rows.Add();
					num5++;
					DataGridView6.Rows[num5].Cells[0].Value = "1";
					DataGridView6.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[5].Value);
					DataGridView6.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
					DataGridView6.Rows[num5].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[7].Value);
					DataGridView6.Rows[num5].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[8].Value);
					DataGridView6.Rows[num5].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[3].Value);
					DataGridView6.Rows[num5].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[14].Value);
					DataGridView6.Rows[num5].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[15].Value);
					DataGridView6.Rows[num5].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[9].Value);
					DataGridView6.Rows[num5].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[10].Value);
					int num11 = DataGridView4.RowCount - 1;
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						num4 = num11;
						if (num13 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num12].Cells[2].Value, DataGridView1.Rows[num7].Cells[5].Value, false))
						{
							DataGridView6.Rows.Add();
							num5++;
							num10++;
							if (num10 == 1)
							{
								DataGridView6.Rows[num5].Cells[0].Value = "3";
							}
							else
							{
								DataGridView6.Rows[num5].Cells[0].Value = "4";
							}
							DataGridView6.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[2].Value);
							DataGridView6.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
							DataGridView6.Rows[num5].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[5].Value);
							DataGridView6.Rows[num5].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[6].Value);
							DataGridView6.Rows[num5].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num12].Cells[4].Value);
						}
						num12++;
					}
					if (num10 == 0)
					{
						DataGridView6.Rows.Add();
						num5++;
						DataGridView6.Rows[num5].Cells[0].Value = "2";
						DataGridView6.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[5].Value);
						DataGridView6.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
					}
					DataGridView6.Rows.Add();
					num5++;
					DataGridView6.Rows[num5].Cells[0].Value = "5";
					DataGridView6.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[5].Value);
					DataGridView6.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
					DataGridView6.Rows[num5].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[11].Value);
					DataGridView6.Rows[num5].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[12].Value);
					DataGridView6.Rows[num5].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[13].Value);
					int num14 = DataGridView3.RowCount - 1;
					int num15 = 0;
					while (true)
					{
						int num16 = num15;
						num4 = num14;
						if (num16 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num15].Cells[2].Value, DataGridView1.Rows[num7].Cells[5].Value, false))
						{
							DataGridView6.Rows.Add();
							num5++;
							DataGridView6.Rows[num5].Cells[0].Value = "6";
							DataGridView6.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[2].Value);
							DataGridView6.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
							DataGridView6.Rows[num5].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[5].Value);
							DataGridView6.Rows[num5].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[9].Value);
							if (Operators.CompareString(DataGridView3.Rows[num15].Cells[6].Value.ToString(), "", false) == 0)
							{
								DataGridView3.Rows[num15].Cells[6].Value = 0;
							}
							if (Operators.CompareString(DataGridView3.Rows[num15].Cells[7].Value.ToString(), "", false) == 0)
							{
								DataGridView3.Rows[num15].Cells[7].Value = 0;
							}
							DataGridView6.Rows[num5].Cells[18].Value = Operators.AddObject(Operators.SubtractObject(DataGridView3.Rows[num15].Cells[7].Value, DataGridView3.Rows[num15].Cells[6].Value), (object)1);
							DataGridView6.Rows[num5].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[4].Value);
						}
						num15++;
					}
					DataGridView6.Rows.Add();
					num5++;
					DataGridView6.Rows[num5].Cells[0].Value = "7";
					DataGridView6.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[5].Value);
					DataGridView6.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
					int num17 = DataGridView3.RowCount - 1;
					int num18 = 0;
					while (true)
					{
						int num19 = num18;
						num4 = num17;
						if (num19 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num18].Cells[2].Value, DataGridView1.Rows[num7].Cells[5].Value, false) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num18].Cells[10].Value)) && Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[num18].Cells[10].Value, (object)"", false))
						{
							DataGridView6.Rows.Add();
							num5++;
							DataGridView6.Rows[num5].Cells[0].Value = "8";
							DataGridView6.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num18].Cells[2].Value);
							DataGridView6.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
							DataGridView6.Rows[num5].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num18].Cells[9].Value);
							DataGridView6.Rows[num5].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num18].Cells[10].Value);
							DataGridView6.Rows[num5].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num18].Cells[4].Value);
							DataGridView6.Rows[num5].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num18].Cells[14].Value);
						}
						num18++;
					}
				}
				num7++;
			}
			DataGridView6.AllowUserToAddRows = false;
			int num20 = DataGridView6.RowCount - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				int num4 = num20;
				if (num22 > num4)
				{
					break;
				}
				if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView6.Rows[num21].Cells[0].Value, (object)" ", false), (object)Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num21].Cells[0].Value)))))
				{
					DataGridView6.Rows.RemoveAt(num21);
				}
				num21++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex != -1)
		{
			frmStatIDetail frmStatIDetail2 = new frmStatIDetail();
			frmStatIDetail2.Text = " Update I Register Member Master ";
			frmStatIDetail2.lblId.Text = DataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
			frmStatIDetail2.lblMno.Text = DataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
			frmStatIDetail2.lblMname.Text = DataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
			frmStatIDetail2.txtMemId.Text = DataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
			frmStatIDetail2.txtIsrno.Text = DataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
			frmStatIDetail2.txtDTENTPAY.Text = DataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
			frmStatIDetail2.txtDOA.Text = DataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
			frmStatIDetail2.TxtOCCUPATION.Text = DataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
			frmStatIDetail2.txtAge.Text = DataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
			frmStatIDetail2.txtDOC.Text = DataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
			frmStatIDetail2.txtCReason.Text = DataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
			frmStatIDetail2.txtremark.Text = DataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();
			frmStatIDetail2.ShowDialog();
			frmStatIDetail2 = null;
			GetFillGrid();
		}
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		frmStatIDetail frmStatIDetail2 = new frmStatIDetail();
		frmStatIDetail2.Text = " Update I Register Member Master";
		frmStatIDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		frmStatIDetail2.lblMno.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmStatIDetail2.lblMname.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		frmStatIDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
		frmStatIDetail2.txtIsrno.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
		frmStatIDetail2.txtDTENTPAY.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
		frmStatIDetail2.txtDOA.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
		frmStatIDetail2.TxtOCCUPATION.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
		frmStatIDetail2.txtAge.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
		frmStatIDetail2.txtDOC.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
		frmStatIDetail2.txtCReason.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
		frmStatIDetail2.txtremark.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
		frmStatIDetail2.ShowDialog();
		frmStatIDetail2 = null;
		GetFillGrid();
	}

	private void btnWord_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigNumberStat.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmDigNumberStat.lblStatus.Text, "ok", false) != 0)
		{
			return;
		}
		GetFillGridforRegister();
		DataSet1 dataSet = new DataSet1();
		DataTable dataTable = new DataTable("IR");
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("DC1");
		dataTable2.Columns.Add("DC2");
		dataTable2.Columns.Add("DC3");
		dataTable2.Columns.Add("DC4");
		dataTable2.Columns.Add("DC5");
		dataTable2.Columns.Add("DC6");
		dataTable2.Columns.Add("DC7");
		dataTable2.Columns.Add("DC8");
		dataTable2.Columns.Add("DC9");
		dataTable2.Columns.Add("DC10");
		dataTable2.Columns.Add("DC11");
		dataTable2.Columns.Add("DC12");
		dataTable2.Columns.Add("DC13");
		dataTable2.Columns.Add("DC14");
		dataTable2.Columns.Add("DC15");
		dataTable2.Columns.Add("DC16");
		dataTable2.Columns.Add("DC17");
		dataTable2.Columns.Add("DC18");
		dataTable2.Columns.Add("DC19");
		dataTable2.Columns.Add("DC20");
		dataTable2.Columns.Add("DC21");
		dataTable2.Columns.Add("DC22");
		dataTable2.Columns.Add("DC23");
		dataTable2.Columns.Add("DC24");
		dataTable2.Columns.Add("DC25");
		dataTable2.Columns.Add("DC26");
		dataTable2.Columns.Add("DC27");
		dataTable2.Columns.Add("DC28");
		dataTable2.Columns.Add("DC29");
		dataTable2.Columns.Add("DC30");
		dataTable2.Columns.Add("DC31");
		dataTable2.Columns.Add("DC32");
		dataTable2.Columns.Add("DC33");
		dataTable2.Columns.Add("DC34");
		dataTable2.Columns.Add("DC35");
		dataTable2.Columns.Add("DC36");
		dataTable2.Columns.Add("DC37");
		dataTable2.Columns.Add("DC38");
		dataTable2.Columns.Add("DC39");
		dataTable2.Columns.Add("DC40");
		dataTable2.Columns.Add("DC41");
		dataTable2.Columns.Add("DC42");
		dataTable2.Columns.Add("DC43");
		dataTable2.Columns.Add("DC44");
		dataTable2.Columns.Add("DC45");
		dataTable2.Columns.Add("DC46");
		dataTable2.Columns.Add("DC47");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView6.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["DC1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC24"].Value));
		}
		frmCRShow frmCRShow2 = new frmCRShow();
		ReportDocument val = default(ReportDocument);
		if (MyProject.Forms.frmDigNumberStat.rb5.Checked)
		{
			val = (ReportDocument)(object)new Iregister();
		}
		if (MyProject.Forms.frmDigNumberStat.rb6.Checked)
		{
			val = (ReportDocument)(object)new IregisterLegal();
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}
}
