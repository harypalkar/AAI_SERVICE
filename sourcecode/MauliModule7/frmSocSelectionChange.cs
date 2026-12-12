using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmSocSelectionChange : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView16")]
	private DataGridView _DataGridView16;

	[AccessedThroughProperty("DataGridView18")]
	private DataGridView _DataGridView18;

	[AccessedThroughProperty("DataGridView14")]
	private DataGridView _DataGridView14;

	[AccessedThroughProperty("DataGridView15")]
	private DataGridView _DataGridView15;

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
			KeyEventHandler value2 = DataGridView1_KeyDown;
			DataGridViewCellEventHandler value3 = DataGridView1_CellDoubleClick;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown -= value2;
				_DataGridView1.CellDoubleClick -= value3;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown += value2;
				_DataGridView1.CellDoubleClick += value3;
			}
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNext_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrevious_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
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

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog1 = value;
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

	internal virtual DataGridView DataGridView16
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView16 = value;
		}
	}

	internal virtual DataGridView DataGridView18
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView18 = value;
		}
	}

	internal virtual DataGridView DataGridView14
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView14 = value;
		}
	}

	internal virtual DataGridView DataGridView15
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView15 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSocSelectionChange()
	{
		base.KeyDown += frmSocSelectionChange_KeyDown;
		base.Load += frmSocSelectionChange_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocSelectionChange));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.Button2 = new System.Windows.Forms.Button();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView16 = new System.Windows.Forms.DataGridView();
		this.DataGridView18 = new System.Windows.Forms.DataGridView();
		this.DataGridView14 = new System.Windows.Forms.DataGridView();
		this.DataGridView15 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView16).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView18).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView14).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView15).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(46, 22);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(500, 500);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnNext;
		location = new System.Drawing.Point(295, 530);
		button.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button2 = this.btnNext;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Text = "&Next >>";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnPrevious.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnPrevious;
		location = new System.Drawing.Point(190, 530);
		button3.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button4 = this.btnPrevious;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnPrevious.TabIndex = 3;
		this.btnPrevious.Text = "<< &Previous";
		this.btnPrevious.UseVisualStyleBackColor = true;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(558, 22);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(22, 64);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 7;
		this.DataGridView2.Visible = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(358, 531);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView3.DefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(558, 108);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(22, 64);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 84;
		this.DataGridView3.Visible = false;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView16.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView16.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView16.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView16;
		location = new System.Drawing.Point(558, 194);
		dataGridView7.Location = location;
		this.DataGridView16.Name = "DataGridView16";
		this.DataGridView16.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView16;
		size = new System.Drawing.Size(22, 64);
		dataGridView8.Size = size;
		this.DataGridView16.TabIndex = 85;
		this.DataGridView16.Visible = false;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView18.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView18.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView18.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView18;
		location = new System.Drawing.Point(558, 264);
		dataGridView9.Location = location;
		this.DataGridView18.Name = "DataGridView18";
		this.DataGridView18.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView18;
		size = new System.Drawing.Size(22, 64);
		dataGridView10.Size = size;
		this.DataGridView18.TabIndex = 86;
		this.DataGridView18.Visible = false;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView14.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridView14.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView14.DefaultCellStyle = dataGridViewCellStyle12;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView14;
		location = new System.Drawing.Point(558, 334);
		dataGridView11.Location = location;
		this.DataGridView14.Name = "DataGridView14";
		this.DataGridView14.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView14;
		size = new System.Drawing.Size(22, 64);
		dataGridView12.Size = size;
		this.DataGridView14.TabIndex = 87;
		this.DataGridView14.Visible = false;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView15.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
		this.DataGridView15.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView15.DefaultCellStyle = dataGridViewCellStyle14;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView15;
		location = new System.Drawing.Point(558, 404);
		dataGridView13.Location = location;
		this.DataGridView15.Name = "DataGridView15";
		this.DataGridView15.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView15;
		size = new System.Drawing.Size(22, 64);
		dataGridView14.Size = size;
		this.DataGridView15.TabIndex = 88;
		this.DataGridView15.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.DataGridView15);
		this.Controls.Add(this.DataGridView14);
		this.Controls.Add(this.DataGridView18);
		this.Controls.Add(this.DataGridView16);
		this.Controls.Add(this.DataGridView3);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.btnPrevious);
		this.Controls.Add(this.btnNext);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmSocSelectionChange";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView16).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView18).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView14).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView15).EndInit();
		this.ResumeLayout(false);
	}

	private void frmSocSelectionChange_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSocSelectionChange_Load(object sender, EventArgs e)
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocietyInfo WHERE (SocietyInfo.IsDeleted <> true) order by Id DESC", oleDbConnection);
		DataTable dataTable = new DataTable("SocietyInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[5].Visible = false;
		DataGridView1.Columns[6].Visible = false;
		DataGridView1.Columns[1].Width = 50;
		DataGridView1.Columns[2].Width = 250;
		DataGridView1.Columns[3].Width = 100;
		DataGridView1.Columns[4].Width = 100;
		DataGridView1.Columns[1].HeaderText = "Code";
		DataGridView1.Columns[2].HeaderText = "Society Name";
		DataGridView1.Columns[3].HeaderText = "F.Y. Start";
		DataGridView1.Columns[4].HeaderText = "F.Y. End";
		if (DataGridView1.RowCount == 0)
		{
			btnNext.Enabled = false;
			oleDbConnection.Close();
		}
		else
		{
			btnNext.Enabled = true;
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnPrevious_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		Constant.societyId = DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
		Constant.societycode = DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
		Constant.societyname = DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
		Constant.socFYSTART = Conversions.ToDate(DataGridView1.CurrentRow.Cells[3].Value);
		Constant.socFYEND = Conversions.ToDate(DataGridView1.CurrentRow.Cells[4].Value);
		Constant.RecBifurcation = Conversions.ToString(DataGridView1.CurrentRow.Cells[7].Value);
		Constant.soconlinesrno = Conversions.ToString(DataGridView1.CurrentRow.Cells[8].Value);
		Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocDataFileWOPassword = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb";
		Constant.soconlinesrno = Conversions.ToString(DataGridView1.CurrentRow.Cells[8].Value);
		if (Operators.CompareString(Constant.soconlinesrno.ToString().Trim().Substring(10, 1), "7", false) == 0)
		{
			Constant.loginLevel = "3";
			Constant.SocLockStatus = "Y";
			MyProject.Forms.frmMenu.Text = Constant.societyname + " : F.Y. " + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + "-" + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "(Lock) Data Path : " + Constant.socDataPath;
		}
		else
		{
			MyProject.Forms.frmMenu.Text = Constant.societyname + " : F.Y. " + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + "-" + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + " Data Path : " + Constant.socDataPath;
		}
		MyProject.Forms.frmMenu.lblTS1.Text = "MAULI SOFTWARE - 9869045370 / 9969507742     ||     Version : 2024.25    ||     " + Constant.vCliName + "     ||     Serial No. - " + Constant.SoftSrno;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		int num = 0;
		checked
		{
			int num2 = DataGridView2.ColumnCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num3].HeaderText.ToString(), "Remarks9", false) == 0)
				{
					num = 1;
				}
				num3++;
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[68].Value)))
			{
				string cmdText = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(DataGridView2.Rows[0].Cells[68].Value.ToString(), "", false) == 0)
			{
				string cmdText2 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			Constant.SocCashBank = Conversions.ToLong(DataGridView2.Rows[0].Cells[3].Value);
			Constant.SocInterest = Conversions.ToLong(DataGridView2.Rows[0].Cells[4].Value);
			Constant.SocDebtor = Conversions.ToLong(DataGridView2.Rows[0].Cells[5].Value);
			Constant.SocCreditor = Conversions.ToLong(DataGridView2.Rows[0].Cells[6].Value);
			Constant.SocIntprio = DataGridView2.Rows[0].Cells[9].Value.ToString();
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocMember");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView3.DataSource = dataTable2;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			int num6 = 0;
			int num7 = DataGridView3.ColumnCount - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num5 = num7;
				if (num9 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView3.Columns[num8].HeaderText.ToString(), "MemMobile1", false) == 0)
				{
					num6 = 1;
				}
				num8++;
			}
			if (num6 == 0)
			{
				string cmdText3 = "ALTER TABLE SocMember ADD COLUMN MemMobile1 varchar(25),MemMobile2 varchar(25),MemEmail1 varchar(40),MemEmail2 varchar(40))";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "VendorDetail", "TABLE" });
			oleDbConnection.Close();
			if (oleDbSchemaTable.Rows.Count <= 0)
			{
				string cmdText3 = "CREATE TABLE VendorDetail (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,VendorName varchar(150),VendorAdd varchar(255),VendorContact varchar(100),VendorEmail varchar(100),ContractPeriod varchar(100),ContractAmount Double,ContractDetails varchar(255),VendorPAN varchar(12),VendorTAN varchar(12),VendorGSTIN varchar(15),REMARK1 varchar(255),REMARK2 varchar(255))";
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT First(SocTran.PartyName) AS [PartyName Field], Count(SocTran.PartyName) AS NumberOfDups FROM SocTran WHERE ((SocTran.MainAccount='Y') AND (SocTran.SocTranType='Pymt' Or SocTran.SocTranType='Rcpt' Or SocTran.SocTranType='Jrnl' Or SocTran.SocTranType='Ctra')) GROUP BY SocTran.PartyName HAVING(((Count(SocTran.PartyName)) >= 1)) ORDER BY SocTran.PartyName", oleDbConnection);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView18.DataSource = dataTable3;
				DataGridView18.ReadOnly = true;
				DataGridView18.RowHeadersVisible = false;
				DataGridView18.AllowUserToAddRows = false;
				cmdText3 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('0','','','','','','0','','','','','','')";
				oleDbConnection.Open();
				oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
				int num10 = DataGridView18.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num5 = num10;
					if (num12 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView18.Rows[num11].Cells[0].Value.ToString(), "", false) != 0)
					{
						DataGridView18.Rows[num11].Cells[0].Value = DataGridView18.Rows[num11].Cells[0].Value.ToString().Replace("'", "''");
						cmdText3 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('" + Conversions.ToString(Conversion.Val(num11.ToString()) + 1.0) + " ','" + DataGridView18.Rows[num11].Cells[0].Value.ToString() + " ','','','','','0','','','','','','')";
						oleDbConnection.Open();
						oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num11++;
				}
			}
			if (num == 0)
			{
				Interaction.MsgBox((object)("Please take Backup of '" + (Constant.socDataPath + Constant.SocDataFileWOPassword).ToString().ToUpper() + "' and use rebuild facility"), (MsgBoxStyle)0, (object)null);
				MyProject.Forms.frmRebuild.ShowDialog();
				MyProject.Forms.frmRebuild = null;
				MyProject.Forms.frmMenu.Close();
			}
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-11);
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			int num13 = 0;
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocGroup", oleDbConnection);
			DataTable dataTable4 = new DataTable("SocGroup");
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView14.DataSource = dataTable4;
			DataGridView14.ReadOnly = true;
			DataGridView14.RowHeadersVisible = false;
			DataGridView14.AllowUserToAddRows = false;
			num13 = 0;
			int num14 = DataGridView14.ColumnCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num5 = num14;
				if (num16 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num15].HeaderText.ToString(), "Grpmarname", false) == 0)
				{
					num13 = 1;
				}
				num15++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocGroup ADD COLUMN Grpmarname varchar(80)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocGroup set Grpmarname = SocGroup.GrpName";
				oleDbConnection.Open();
				oleDbCommand5 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			num13 = 0;
			int num17 = DataGridView14.ColumnCount - 1;
			int num18 = 0;
			while (true)
			{
				int num19 = num18;
				int num5 = num17;
				if (num19 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num18].HeaderText.ToString(), "Grpsubtotal", false) == 0)
				{
					num13 = 1;
				}
				num18++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocGroup ADD COLUMN Grpsubtotal varchar(10)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocGroup set Grpsubtotal = 'False'";
				oleDbConnection.Open();
				oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection);
			DataTable dataTable5 = new DataTable("SocMember");
			oleDbDataAdapter5.Fill(dataTable5);
			DataGridView15.DataSource = dataTable5;
			DataGridView15.ReadOnly = true;
			DataGridView15.RowHeadersVisible = false;
			DataGridView15.AllowUserToAddRows = false;
			num13 = 0;
			int num20 = DataGridView15.ColumnCount - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				int num5 = num20;
				if (num22 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView15.Columns[num21].HeaderText.ToString(), "memmarn1", false) == 0)
				{
					num13 = 1;
				}
				num21++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocMember ADD COLUMN memmarn1 varchar(80),memmarn2 varchar(80),memmarn3 varchar(80),memmarn4 varchar(80)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocMember set memmarn1 = SocMember.MemName,memmarn2 = SocMember.MemName1,memmarn3 = SocMember.MemName2,memmarn4 = SocMember.MemName3";
				oleDbConnection.Open();
				oleDbCommand7 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(14, 1), "7", false) == 0)
			{
				Constant.SocMarathi = "Y";
			}
			else
			{
				Constant.SocMarathi = "N";
			}
			if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(13, 1), "7", false) == 0)
			{
				Constant.SocWhatsup = "Y";
			}
			else
			{
				Constant.SocWhatsup = "N";
			}
			AddAuditLogTable();
			Close();
			GetMenuOnOff();
		}
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		Constant.societyId = DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
		Constant.societycode = DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
		Constant.societyname = DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
		Constant.socFYSTART = Conversions.ToDate(DataGridView1.CurrentRow.Cells[3].Value);
		Constant.socFYEND = Conversions.ToDate(DataGridView1.CurrentRow.Cells[4].Value);
		Constant.RecBifurcation = Conversions.ToString(DataGridView1.CurrentRow.Cells[7].Value);
		Constant.soconlinesrno = Conversions.ToString(DataGridView1.CurrentRow.Cells[8].Value);
		Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocDataFileWOPassword = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb";
		Constant.soconlinesrno = Conversions.ToString(DataGridView1.CurrentRow.Cells[8].Value);
		if (Operators.CompareString(Constant.soconlinesrno.ToString().Trim().Substring(10, 1), "7", false) == 0)
		{
			Constant.loginLevel = "3";
			Constant.SocLockStatus = "Y";
			MyProject.Forms.frmMenu.Text = Constant.societyname + " : F.Y. " + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + "-" + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "(Lock) Data Path : " + Constant.socDataPath;
		}
		else
		{
			MyProject.Forms.frmMenu.Text = Constant.societyname + " : F.Y. " + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + "-" + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + " Data Path : " + Constant.socDataPath;
		}
		MyProject.Forms.frmMenu.lblTS1.Text = "MAULI SOFTWARE - 9869045370 / 9969507742     ||     Version : 2024.25    ||     " + Constant.vCliName + "     ||     Serial No. - " + Constant.SoftSrno;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		int num = 0;
		checked
		{
			int num2 = DataGridView2.ColumnCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num3].HeaderText.ToString(), "Remarks9", false) == 0)
				{
					num = 1;
				}
				num3++;
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[68].Value)))
			{
				string cmdText = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(DataGridView2.Rows[0].Cells[68].Value.ToString(), "", false) == 0)
			{
				string cmdText2 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			Constant.SocCashBank = Conversions.ToLong(DataGridView2.Rows[0].Cells[3].Value);
			Constant.SocInterest = Conversions.ToLong(DataGridView2.Rows[0].Cells[4].Value);
			Constant.SocDebtor = Conversions.ToLong(DataGridView2.Rows[0].Cells[5].Value);
			Constant.SocCreditor = Conversions.ToLong(DataGridView2.Rows[0].Cells[6].Value);
			Constant.SocIntprio = DataGridView2.Rows[0].Cells[9].Value.ToString();
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocMember");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView3.DataSource = dataTable2;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			int num6 = 0;
			int num7 = DataGridView3.ColumnCount - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num5 = num7;
				if (num9 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView3.Columns[num8].HeaderText.ToString(), "MemMobile1", false) == 0)
				{
					num6 = 1;
				}
				num8++;
			}
			if (num6 == 0)
			{
				string cmdText3 = "ALTER TABLE SocMember ADD COLUMN MemMobile1 varchar(25),MemMobile2 varchar(25),MemEmail1 varchar(40),MemEmail2 varchar(40))";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "VendorDetail", "TABLE" });
			oleDbConnection.Close();
			if (oleDbSchemaTable.Rows.Count <= 0)
			{
				string cmdText3 = "CREATE TABLE VendorDetail (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,VendorName varchar(150),VendorAdd varchar(255),VendorContact varchar(100),VendorEmail varchar(100),ContractPeriod varchar(100),ContractAmount Double,ContractDetails varchar(255),VendorPAN varchar(12),VendorTAN varchar(12),VendorGSTIN varchar(15),REMARK1 varchar(255),REMARK2 varchar(255))";
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT First(SocTran.PartyName) AS [PartyName Field], Count(SocTran.PartyName) AS NumberOfDups FROM SocTran WHERE ((SocTran.MainAccount='Y') AND (SocTran.SocTranType='Pymt' Or SocTran.SocTranType='Rcpt' Or SocTran.SocTranType='Jrnl' Or SocTran.SocTranType='Ctra')) GROUP BY SocTran.PartyName HAVING(((Count(SocTran.PartyName)) >= 1)) ORDER BY SocTran.PartyName", oleDbConnection);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView18.DataSource = dataTable3;
				DataGridView18.ReadOnly = true;
				DataGridView18.RowHeadersVisible = false;
				DataGridView18.AllowUserToAddRows = false;
				cmdText3 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('0','','','','','','0','','','','','','')";
				oleDbConnection.Open();
				oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
				int num10 = DataGridView18.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num5 = num10;
					if (num12 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView18.Rows[num11].Cells[0].Value.ToString(), "", false) != 0)
					{
						DataGridView18.Rows[num11].Cells[0].Value = DataGridView18.Rows[num11].Cells[0].Value.ToString().Replace("'", "''");
						cmdText3 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('" + Conversions.ToString(Conversion.Val(num11.ToString()) + 1.0) + " ','" + DataGridView18.Rows[num11].Cells[0].Value.ToString() + " ','','','','','0','','','','','','')";
						oleDbConnection.Open();
						oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num11++;
				}
			}
			if (num == 0)
			{
				Interaction.MsgBox((object)("Please take Backup of '" + (Constant.socDataPath + Constant.SocDataFileWOPassword).ToString().ToUpper() + "' and use rebuild facility"), (MsgBoxStyle)0, (object)null);
				MyProject.Forms.frmRebuild.ShowDialog();
				MyProject.Forms.frmRebuild = null;
				MyProject.Forms.frmMenu.Close();
			}
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-11);
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			int num13 = 0;
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocGroup", oleDbConnection);
			DataTable dataTable4 = new DataTable("SocGroup");
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView14.DataSource = dataTable4;
			DataGridView14.ReadOnly = true;
			DataGridView14.RowHeadersVisible = false;
			DataGridView14.AllowUserToAddRows = false;
			num13 = 0;
			int num14 = DataGridView14.ColumnCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num5 = num14;
				if (num16 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num15].HeaderText.ToString(), "Grpmarname", false) == 0)
				{
					num13 = 1;
				}
				num15++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocGroup ADD COLUMN Grpmarname varchar(80)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocGroup set Grpmarname = SocGroup.GrpName";
				oleDbConnection.Open();
				oleDbCommand5 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			num13 = 0;
			int num17 = DataGridView14.ColumnCount - 1;
			int num18 = 0;
			while (true)
			{
				int num19 = num18;
				int num5 = num17;
				if (num19 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num18].HeaderText.ToString(), "Grpsubtotal", false) == 0)
				{
					num13 = 1;
				}
				num18++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocGroup ADD COLUMN Grpsubtotal varchar(10)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocGroup set Grpsubtotal = 'False'";
				oleDbConnection.Open();
				oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection);
			DataTable dataTable5 = new DataTable("SocMember");
			oleDbDataAdapter5.Fill(dataTable5);
			DataGridView15.DataSource = dataTable5;
			DataGridView15.ReadOnly = true;
			DataGridView15.RowHeadersVisible = false;
			DataGridView15.AllowUserToAddRows = false;
			num13 = 0;
			int num20 = DataGridView15.ColumnCount - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				int num5 = num20;
				if (num22 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView15.Columns[num21].HeaderText.ToString(), "memmarn1", false) == 0)
				{
					num13 = 1;
				}
				num21++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocMember ADD COLUMN memmarn1 varchar(80),memmarn2 varchar(80),memmarn3 varchar(80),memmarn4 varchar(80)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocMember set memmarn1 = SocMember.MemName,memmarn2 = SocMember.MemName1,memmarn3 = SocMember.MemName2,memmarn4 = SocMember.MemName3";
				oleDbConnection.Open();
				oleDbCommand7 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(14, 1), "7", false) == 0)
			{
				Constant.SocMarathi = "Y";
			}
			else
			{
				Constant.SocMarathi = "N";
			}
			if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(13, 1), "7", false) == 0)
			{
				Constant.SocWhatsup = "Y";
			}
			else
			{
				Constant.SocWhatsup = "N";
			}
			AddAuditLogTable();
			Close();
			GetMenuOnOff();
		}
	}

	public DataSet AddAuditLogTable()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		oleDbConnection.Open();
		DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocAuditLog", "TABLE" });
		oleDbConnection.Close();
		checked
		{
			if (oleDbSchemaTable.Rows.Count <= 0)
			{
				string cmdText = "CREATE TABLE SocAuditLog (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,TranType varchar(4),TranSubType varchar(4),TranNo Long,TranDate TIMESTAMP,TranAmount Double,AllOk  BIT NULL,NoCommitteeSign BIT NULL,NoReceiverSign BIT NULL,NoSupporting BIT NULL,NoMeetingApprov BIT NULL,NoTDS BIT NULL,NoVoucher BIT NULL,ExcessCash BIT NULL,AuditRem varchar(80),AuditRem1 varchar(80))";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
				oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.SocTranId, SocTran.SocTranType, SocTran.SubTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.SocTranAmountR, SocTran.MainAccount FROM SocTran WHERE(((SocTran.SocTranType) = 'Pymt') And ((SocTran.MainAccount) = 'Y')) ORDER BY SocTran.SubTranType, SocTran.SocTranNo", oleDbConnection2);
				DataTable dataTable = new DataTable("SocAccountMain");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView16.DataSource = dataTable;
				DataGridView16.ReadOnly = true;
				DataGridView16.RowHeadersVisible = false;
				DataGridView16.AllowUserToAddRows = false;
				if (DataGridView16.RowCount > 0)
				{
					int num = DataGridView16.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocAuditLog (TranType, TranSubType, TranNo, TranDate, TranAmount, AllOk, NoCommitteeSign, NoReceiverSign, NoSupporting, NoMeetingApprov, NoTDS, NoVoucher, ExcessCash, AuditRem, AuditRem1) values ('", DataGridView16.Rows[num2].Cells[1].Value), (object)"','"), (object)""), DataGridView16.Rows[num2].Cells[2].Value), (object)"',"), (object)""), DataGridView16.Rows[num2].Cells[3].Value), (object)",'"), (object)""), DataGridView16.Rows[num2].Cells[4].Value), (object)"',"), (object)""), DataGridView16.Rows[num2].Cells[5].Value), (object)","), (object)"FALSE,"), (object)"FALSE,"), (object)"FALSE,"), (object)"FALSE,"), (object)"FALSE,"), (object)"FALSE,"), (object)"FALSE,"), (object)"FALSE,'"), (object)"','"), (object)"')"));
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand2.ExecuteNonQuery();
						oleDbConnection2.Close();
						num2++;
					}
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		Constant.societyId = DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
		Constant.societycode = DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
		Constant.societyname = DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
		Constant.socFYSTART = Conversions.ToDate(DataGridView1.CurrentRow.Cells[3].Value);
		Constant.socFYEND = Conversions.ToDate(DataGridView1.CurrentRow.Cells[4].Value);
		Constant.RecBifurcation = Conversions.ToString(DataGridView1.CurrentRow.Cells[7].Value);
		Constant.soconlinesrno = Conversions.ToString(DataGridView1.CurrentRow.Cells[8].Value);
		Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocDataFileWOPassword = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb";
		Constant.soconlinesrno = Conversions.ToString(DataGridView1.CurrentRow.Cells[8].Value);
		if (Operators.CompareString(Constant.soconlinesrno.ToString().Trim().Substring(10, 1), "7", false) == 0)
		{
			Constant.loginLevel = "3";
			Constant.SocLockStatus = "Y";
			MyProject.Forms.frmMenu.Text = Constant.societyname + " : F.Y. " + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + "-" + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + "(Lock) Data Path : " + Constant.socDataPath;
		}
		else
		{
			MyProject.Forms.frmMenu.Text = Constant.societyname + " : F.Y. " + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + "-" + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + " Data Path : " + Constant.socDataPath;
		}
		MyProject.Forms.frmMenu.lblTS1.Text = "MAULI SOFTWARE - 9869045370 / 9969507742     ||     Version : 2024.25  ||     " + Constant.vCliName + "     ||     Serial No. - " + Constant.SoftSrno;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		int num = 0;
		checked
		{
			int num2 = DataGridView2.ColumnCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num3].HeaderText.ToString(), "Remarks9", false) == 0)
				{
					num = 1;
				}
				num3++;
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[68].Value)))
			{
				string cmdText = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(DataGridView2.Rows[0].Cells[68].Value.ToString(), "", false) == 0)
			{
				string cmdText2 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			Constant.SocCashBank = Conversions.ToLong(DataGridView2.Rows[0].Cells[3].Value);
			Constant.SocInterest = Conversions.ToLong(DataGridView2.Rows[0].Cells[4].Value);
			Constant.SocDebtor = Conversions.ToLong(DataGridView2.Rows[0].Cells[5].Value);
			Constant.SocCreditor = Conversions.ToLong(DataGridView2.Rows[0].Cells[6].Value);
			Constant.SocIntprio = DataGridView2.Rows[0].Cells[9].Value.ToString();
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocMember");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView3.DataSource = dataTable2;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			int num6 = 0;
			int num7 = DataGridView3.ColumnCount - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num5 = num7;
				if (num9 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView3.Columns[num8].HeaderText.ToString(), "MemMobile1", false) == 0)
				{
					num6 = 1;
				}
				num8++;
			}
			if (num6 == 0)
			{
				string cmdText3 = "ALTER TABLE SocMember ADD COLUMN MemMobile1 varchar(25),MemMobile2 varchar(25),MemEmail1 varchar(40),MemEmail2 varchar(40))";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "VendorDetail", "TABLE" });
			oleDbConnection.Close();
			if (oleDbSchemaTable.Rows.Count <= 0)
			{
				string cmdText3 = "CREATE TABLE VendorDetail (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,VendorName varchar(150),VendorAdd varchar(255),VendorContact varchar(100),VendorEmail varchar(100),ContractPeriod varchar(100),ContractAmount Double,ContractDetails varchar(255),VendorPAN varchar(12),VendorTAN varchar(12),VendorGSTIN varchar(15),REMARK1 varchar(255),REMARK2 varchar(255))";
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT First(SocTran.PartyName) AS [PartyName Field], Count(SocTran.PartyName) AS NumberOfDups FROM SocTran WHERE ((SocTran.MainAccount='Y') AND (SocTran.SocTranType='Pymt' Or SocTran.SocTranType='Rcpt' Or SocTran.SocTranType='Jrnl' Or SocTran.SocTranType='Ctra')) GROUP BY SocTran.PartyName HAVING(((Count(SocTran.PartyName)) >= 1)) ORDER BY SocTran.PartyName", oleDbConnection);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView18.DataSource = dataTable3;
				DataGridView18.ReadOnly = true;
				DataGridView18.RowHeadersVisible = false;
				DataGridView18.AllowUserToAddRows = false;
				cmdText3 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('0','','','','','','0','','','','','','')";
				oleDbConnection.Open();
				oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
				int num10 = DataGridView18.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num5 = num10;
					if (num12 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView18.Rows[num11].Cells[0].Value.ToString(), "", false) != 0)
					{
						DataGridView18.Rows[num11].Cells[0].Value = DataGridView18.Rows[num11].Cells[0].Value.ToString().Replace("'", "''");
						cmdText3 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('" + Conversions.ToString(Conversion.Val(num11.ToString()) + 1.0) + " ','" + DataGridView18.Rows[num11].Cells[0].Value.ToString() + " ','','','','','0','','','','','','')";
						oleDbConnection.Open();
						oleDbCommand4 = new OleDbCommand(cmdText3, oleDbConnection);
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num11++;
				}
			}
			if (num == 0)
			{
				Interaction.MsgBox((object)("Please take Backup of '" + (Constant.socDataPath + Constant.SocDataFileWOPassword).ToString().ToUpper() + "' and use rebuild facility"), (MsgBoxStyle)0, (object)null);
				MyProject.Forms.frmRebuild.ShowDialog();
				MyProject.Forms.frmRebuild = null;
				MyProject.Forms.frmMenu.Close();
			}
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-11);
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			int num13 = 0;
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocGroup", oleDbConnection);
			DataTable dataTable4 = new DataTable("SocGroup");
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView14.DataSource = dataTable4;
			DataGridView14.ReadOnly = true;
			DataGridView14.RowHeadersVisible = false;
			DataGridView14.AllowUserToAddRows = false;
			num13 = 0;
			int num14 = DataGridView14.ColumnCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num5 = num14;
				if (num16 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num15].HeaderText.ToString(), "Grpmarname", false) == 0)
				{
					num13 = 1;
				}
				num15++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocGroup ADD COLUMN Grpmarname varchar(80)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocGroup set Grpmarname = SocGroup.GrpName";
				oleDbConnection.Open();
				oleDbCommand5 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			num13 = 0;
			int num17 = DataGridView14.ColumnCount - 1;
			int num18 = 0;
			while (true)
			{
				int num19 = num18;
				int num5 = num17;
				if (num19 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num18].HeaderText.ToString(), "Grpsubtotal", false) == 0)
				{
					num13 = 1;
				}
				num18++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocGroup ADD COLUMN Grpsubtotal varchar(10)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocGroup set Grpsubtotal = 'False'";
				oleDbConnection.Open();
				oleDbCommand6 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection);
			DataTable dataTable5 = new DataTable("SocMember");
			oleDbDataAdapter5.Fill(dataTable5);
			DataGridView15.DataSource = dataTable5;
			DataGridView15.ReadOnly = true;
			DataGridView15.RowHeadersVisible = false;
			DataGridView15.AllowUserToAddRows = false;
			num13 = 0;
			int num20 = DataGridView15.ColumnCount - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				int num5 = num20;
				if (num22 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView15.Columns[num21].HeaderText.ToString(), "memmarn1", false) == 0)
				{
					num13 = 1;
				}
				num21++;
			}
			if (num13 == 0)
			{
				string cmdText4 = "ALTER TABLE SocMember ADD COLUMN memmarn1 varchar(80),memmarn2 varchar(80),memmarn3 varchar(80),memmarn4 varchar(80)";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText4 = "update SocMember set memmarn1 = SocMember.MemName,memmarn2 = SocMember.MemName1,memmarn3 = SocMember.MemName2,memmarn4 = SocMember.MemName3";
				oleDbConnection.Open();
				oleDbCommand7 = new OleDbCommand(cmdText4, oleDbConnection);
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(14, 1), "7", false) == 0)
			{
				Constant.SocMarathi = "Y";
			}
			else
			{
				Constant.SocMarathi = "N";
			}
			if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(13, 1), "7", false) == 0)
			{
				Constant.SocWhatsup = "Y";
			}
			else
			{
				Constant.SocWhatsup = "N";
			}
			AddAuditLogTable();
			Close();
			GetMenuOnOff();
		}
	}

	public DataSet GetMenuOnOff()
	{
		MyProject.Forms.frmMenu.TS.Visible = true;
		MyProject.Forms.frmMenu.MS.Visible = true;
		if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
		{
			MyProject.Forms.frmMenu.MemberOpeningBalanceBifurcationToolStripMenuItem.Visible = true;
			MyProject.Forms.frmMenu.MultiReceiptToolStripMenuItem.Visible = false;
			MyProject.Forms.frmMenu.MULToolStripMenuItem.Visible = false;
			MyProject.Forms.frmMenu.ToolStripSeparator12.Visible = false;
			MyProject.Forms.frmMenu.SocietyMasterReceiptRemarkToolStripMenuItem.Visible = true;
		}
		else
		{
			MyProject.Forms.frmMenu.MemberOpeningBalanceBifurcationToolStripMenuItem.Visible = false;
			MyProject.Forms.frmMenu.MultiReceiptToolStripMenuItem.Visible = true;
			MyProject.Forms.frmMenu.MULToolStripMenuItem.Visible = true;
			MyProject.Forms.frmMenu.ToolStripSeparator12.Visible = true;
			MyProject.Forms.frmMenu.SocietyMasterReceiptRemarkToolStripMenuItem.Visible = false;
		}
		if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(15, 3), "777", false) == 0)
		{
			MyProject.Forms.frmMenu.GSTBillRegisterToolStripMenuItem1.Visible = true;
			MyProject.Forms.frmMenu.GSTMasterToolStripMenuItem.Visible = true;
			MyProject.Forms.frmMenu.GSTCalculateToolStripMenuItem.Visible = true;
		}
		else
		{
			MyProject.Forms.frmMenu.GSTBillRegisterToolStripMenuItem1.Visible = false;
			MyProject.Forms.frmMenu.GSTMasterToolStripMenuItem.Visible = false;
			MyProject.Forms.frmMenu.GSTCalculateToolStripMenuItem.Visible = false;
		}
		if (Operators.CompareString(Constant.SocWhatsup, "Y", false) == 0)
		{
			MyProject.Forms.frmMenu.ToolStripMenuItem18.Enabled = true;
			MyProject.Forms.frmMenu.ToolStripMenuItem19.Enabled = true;
			MyProject.Forms.frmMenu.BillFormatToolStripMenuItem.Enabled = true;
			MyProject.Forms.frmMenu.ReceiptToolStripMenuItem2.Enabled = true;
			MyProject.Forms.frmMenu.MemberAccountToolStripMenuItem2.Enabled = true;
			MyProject.Forms.frmMenu.MemberRegisterToolStripMenuItem1.Enabled = true;
			MyProject.Forms.frmMenu.OutstandingReminderToolStripMenuItem.Enabled = true;
			MyProject.Forms.frmMenu.MessageToolStripMenuItem.Enabled = true;
			MyProject.Forms.frmMenu.BalanceConfirmationLetterToolStripMenuItem.Enabled = true;
			MyProject.Forms.frmMenu.MessageWithPdfToolStripMenuItem1.Enabled = true;
		}
		else
		{
			MyProject.Forms.frmMenu.ToolStripMenuItem18.Enabled = false;
			MyProject.Forms.frmMenu.ToolStripMenuItem19.Enabled = false;
			MyProject.Forms.frmMenu.BillFormatToolStripMenuItem.Enabled = false;
			MyProject.Forms.frmMenu.ReceiptToolStripMenuItem2.Enabled = false;
			MyProject.Forms.frmMenu.MemberAccountToolStripMenuItem2.Enabled = false;
			MyProject.Forms.frmMenu.MemberRegisterToolStripMenuItem1.Enabled = false;
			MyProject.Forms.frmMenu.OutstandingReminderToolStripMenuItem.Enabled = false;
			MyProject.Forms.frmMenu.MessageToolStripMenuItem.Enabled = false;
			MyProject.Forms.frmMenu.BalanceConfirmationLetterToolStripMenuItem.Enabled = false;
			MyProject.Forms.frmMenu.MessageWithPdfToolStripMenuItem1.Enabled = false;
		}
		DataSet result = default(DataSet);
		return result;
	}
}
