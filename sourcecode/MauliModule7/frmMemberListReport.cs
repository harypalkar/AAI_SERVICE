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
public class frmMemberListReport : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnShowReport")]
	private Button _btnShowReport;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("chkFirstName")]
	private CheckBox _chkFirstName;

	[AccessedThroughProperty("grpShowReport")]
	private GroupBox _grpShowReport;

	[AccessedThroughProperty("grpReport")]
	private GroupBox _grpReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("rb9")]
	private RadioButton _rb9;

	[AccessedThroughProperty("rb7")]
	private RadioButton _rb7;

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

	internal virtual Button btnShowReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowReport_Click;
			if (_btnShowReport != null)
			{
				_btnShowReport.Click -= value2;
			}
			_btnShowReport = value;
			if (_btnShowReport != null)
			{
				_btnShowReport.Click += value2;
			}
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
			_mtxtDateFrom = value;
		}
	}

	internal virtual CheckBox chkFirstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkFirstName = value;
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

	internal virtual GroupBox grpReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpReport = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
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
			_mtxtDateTo = value;
		}
	}

	internal virtual RadioButton rb9
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb9_Click;
			if (_rb9 != null)
			{
				_rb9.Click -= value2;
			}
			_rb9 = value;
			if (_rb9 != null)
			{
				_rb9.Click += value2;
			}
		}
	}

	internal virtual RadioButton rb7
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb7_Click;
			if (_rb7 != null)
			{
				_rb7.Click -= value2;
			}
			_rb7 = value;
			if (_rb7 != null)
			{
				_rb7.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMemberListReport()
	{
		base.Load += frmMemberListReport_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemberListReport));
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnShowReport = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.chkFirstName = new System.Windows.Forms.CheckBox();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.rb9 = new System.Windows.Forms.RadioButton();
		this.rb7 = new System.Windows.Forms.RadioButton();
		this.grpReport = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpShowReport.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpReport.SuspendLayout();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		System.Drawing.Point location = new System.Drawing.Point(0, 3);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		System.Drawing.Size size = new System.Drawing.Size(792, 559);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 32;
		this.DataGridView2.TabStop = false;
		this.GroupBox1.Controls.Add(this.rb3);
		this.GroupBox1.Controls.Add(this.rb2);
		this.GroupBox1.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 19);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(180, 94);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "GroupBox1";
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb3;
		location = new System.Drawing.Point(27, 65);
		radioButton.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton2 = this.rb3;
		size = new System.Drawing.Size(119, 17);
		radioButton2.Size = size;
		this.rb3.TabIndex = 4;
		this.rb3.TabStop = true;
		this.rb3.Text = "Non Active Member";
		this.rb3.UseVisualStyleBackColor = true;
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb2;
		location = new System.Drawing.Point(27, 42);
		radioButton3.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton4 = this.rb2;
		size = new System.Drawing.Size(96, 17);
		radioButton4.Size = size;
		this.rb2.TabIndex = 3;
		this.rb2.TabStop = true;
		this.rb2.Text = "Active Member";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb1;
		location = new System.Drawing.Point(27, 19);
		radioButton5.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton6 = this.rb1;
		size = new System.Drawing.Size(77, 17);
		radioButton6.Size = size;
		this.rb1.TabIndex = 2;
		this.rb1.TabStop = true;
		this.rb1.Text = "All Member";
		this.rb1.UseVisualStyleBackColor = true;
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(14, 42);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 8;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle5;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(917, 517);
		dataGridView3.Location = location;
		this.DataGridView1.MultiSelect = false;
		this.DataGridView1.Name = "DataGridView1";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 38;
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(46, 61);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnCancel;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		button2.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button3 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button3.Size = size;
		this.btnCancel.TabIndex = 14;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button4 = this.btnShowReport;
		location = new System.Drawing.Point(46, 236);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnShowReport;
		margin = new System.Windows.Forms.Padding(4);
		button5.Margin = margin;
		this.btnShowReport.Name = "btnShowReport";
		System.Windows.Forms.Button button6 = this.btnShowReport;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnShowReport.TabIndex = 11;
		this.btnShowReport.Text = "Show Report";
		this.btnShowReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrint;
		location = new System.Drawing.Point(46, 20);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnPrint;
		margin = new System.Windows.Forms.Padding(4);
		button8.Margin = margin;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button9 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button9.Size = size;
		this.btnPrint.TabIndex = 13;
		this.btnPrint.Text = "Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.chkFirstName.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkFirstName;
		location = new System.Drawing.Point(33, 212);
		checkBox.Location = location;
		this.chkFirstName.Name = "chkFirstName";
		System.Windows.Forms.CheckBox checkBox2 = this.chkFirstName;
		size = new System.Drawing.Size(130, 17);
		checkBox2.Size = size;
		this.chkFirstName.TabIndex = 10;
		this.chkFirstName.Text = "Show First Name Only";
		this.chkFirstName.UseVisualStyleBackColor = true;
		this.grpShowReport.Controls.Add(this.GroupBox3);
		this.grpShowReport.Controls.Add(this.GroupBox1);
		this.grpShowReport.Controls.Add(this.chkFirstName);
		this.grpShowReport.Controls.Add(this.btnShowReport);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShowReport;
		location = new System.Drawing.Point(798, 2);
		groupBox3.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShowReport;
		size = new System.Drawing.Size(191, 276);
		groupBox4.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.GroupBox3.Controls.Add(this.mtxtDateFrom);
		this.GroupBox3.Controls.Add(this.mtxtDateTo);
		this.GroupBox3.Controls.Add(this.rb9);
		this.GroupBox3.Controls.Add(this.rb7);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(5, 121);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(180, 85);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 5;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Period";
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateTo;
		location = new System.Drawing.Point(97, 42);
		maskedTextBox3.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateTo.TabIndex = 9;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.rb9.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb9;
		location = new System.Drawing.Point(100, 19);
		radioButton7.Location = location;
		this.rb9.Name = "rb9";
		System.Windows.Forms.RadioButton radioButton8 = this.rb9;
		size = new System.Drawing.Size(57, 17);
		radioButton8.Size = size;
		this.rb9.TabIndex = 7;
		this.rb9.TabStop = true;
		this.rb9.Text = "Range";
		this.rb9.UseVisualStyleBackColor = true;
		this.rb7.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb7;
		location = new System.Drawing.Point(27, 19);
		radioButton9.Location = location;
		this.rb7.Name = "rb7";
		System.Windows.Forms.RadioButton radioButton10 = this.rb7;
		size = new System.Drawing.Size(36, 17);
		radioButton10.Size = size;
		this.rb7.TabIndex = 6;
		this.rb7.TabStop = true;
		this.rb7.Text = "All";
		this.rb7.UseVisualStyleBackColor = true;
		this.grpReport.Controls.Add(this.btnPrint);
		this.grpReport.Controls.Add(this.btnCancel);
		System.Windows.Forms.GroupBox groupBox7 = this.grpReport;
		location = new System.Drawing.Point(798, 325);
		groupBox7.Location = location;
		this.grpReport.Name = "grpReport";
		System.Windows.Forms.GroupBox groupBox8 = this.grpReport;
		size = new System.Drawing.Size(191, 109);
		groupBox8.Size = size;
		this.grpReport.TabIndex = 12;
		this.grpReport.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.grpReport);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.DataGridView2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberListReport";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmMemberListReport";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpReport.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmMemberListReport_Load(object sender, EventArgs e)
	{
		DataGridView1.Visible = false;
		rb1.Checked = true;
		rb7.Checked = true;
		mtxtDateFrom.Enabled = false;
		mtxtDateTo.Enabled = false;
		chkFirstName.Checked = false;
		grpShowReport.Enabled = true;
		grpReport.Enabled = false;
	}

	private void btnShowReport_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		string text = default(string);
		string text2 = default(string);
		if (rb9.Checked)
		{
			if (!Information.IsDate((object)mtxtDateFrom.Text))
			{
				Interaction.MsgBox((object)"Invalid Date", (MsgBoxStyle)0, (object)null);
				mtxtDateFrom.Focus();
				return;
			}
			if (!Information.IsDate((object)mtxtDateTo.Text))
			{
				Interaction.MsgBox((object)"Invalid Date", (MsgBoxStyle)0, (object)null);
				mtxtDateTo.Focus();
				return;
			}
			text = MyProject.Forms.frmMemberElectionListReport.Chdate(mtxtDateFrom.Text);
			text2 = MyProject.Forms.frmMemberElectionListReport.Chdate(mtxtDateTo.Text);
		}
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (rb1.Checked)
		{
			if (rb7.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member ORDER BY Member.MemRegn", oleDbConnection);
			}
			if (rb9.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member WHERE (((Member.DOA)>=#" + text + "# And (Member.DOA)<=#" + text2 + "#)) ORDER BY Member.MemRegn", oleDbConnection);
			}
		}
		if (rb2.Checked)
		{
			if (rb7.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member WHERE (((Member.IsActive)='Y' Or (Member.IsActive) Is Null)) ORDER BY Member.MemRegn", oleDbConnection);
			}
			if (rb9.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member WHERE (((Member.IsActive)='Y' Or (Member.IsActive) Is Null) AND ((Member.DOA)>=#" + text + "# And (Member.DOA)<=#" + text2 + "#)) ORDER BY Member.MemRegn", oleDbConnection);
			}
		}
		if (rb3.Checked)
		{
			if (rb7.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member WHERE(((Member.IsActive) = 'N')) ORDER BY Member.MemRegn", oleDbConnection);
			}
			if (rb9.Checked)
			{
				oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member WHERE (((Member.IsActive)='N') AND ((Member.DOA)>=#" + text + "# And (Member.DOA)<=#" + text2 + "#)) ORDER BY Member.MemRegn", oleDbConnection);
			}
		}
		DataTable dataTable = new DataTable("Member");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 9;
		DataGridView2.RowCount = 0;
		checked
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
				string text3 = "";
				DataGridView2.Rows.Add();
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[0].Value = num2 + 1;
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value);
				if (!chkFirstName.Checked)
				{
					text3 = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
					if (Strings.Len(DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim()) > 0)
					{
						text3 = text3 + ", " + DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim();
					}
					if (Strings.Len(DataGridView1.Rows[num2].Cells[4].Value.ToString().Trim()) > 0)
					{
						text3 = text3 + ", " + DataGridView1.Rows[num2].Cells[4].Value.ToString().Trim();
					}
					if (Strings.Len(DataGridView1.Rows[num2].Cells[5].Value.ToString().Trim()) > 0)
					{
						text3 = text3 + ", " + DataGridView1.Rows[num2].Cells[5].Value.ToString().Trim();
					}
				}
				else
				{
					text3 = DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim();
				}
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = text3;
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[6].Value);
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[14].Value.ToString().Trim(), "Y", false) == 0)
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = "Yes";
				}
				else
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = "No";
				}
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[15].Value.ToString().Trim(), "N", false) == 0)
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = "No";
				}
				else
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = "Yes";
				}
				if (Information.IsDate(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value)))
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[7].Value = DataGridView1.Rows[num2].Cells[12].Value.ToString().Substring(0, 10);
				}
				if (Information.IsDate(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value)))
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[8].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString().Substring(0, 10);
				}
				num2++;
			}
			DataGridView2.Columns[0].HeaderText = "Sr.No.";
			DataGridView2.Columns[1].HeaderText = "Member Regn.No.";
			DataGridView2.Columns[2].HeaderText = "Flat No.";
			DataGridView2.Columns[3].HeaderText = "Member Name";
			DataGridView2.Columns[4].HeaderText = "Address";
			DataGridView2.Columns[5].HeaderText = "Active";
			DataGridView2.Columns[6].HeaderText = "Transfer";
			DataGridView2.Columns[7].HeaderText = "Admission Date";
			DataGridView2.Columns[8].HeaderText = "Transfer Date";
			DataGridView2.Columns[0].Width = 70;
			DataGridView2.Columns[1].Width = 100;
			DataGridView2.Columns[2].Width = 100;
			DataGridView2.Columns[3].Width = 200;
			DataGridView2.Columns[4].Width = 200;
			DataGridView2.Columns[5].Width = 100;
			DataGridView2.Columns[6].Width = 100;
			DataGridView2.Columns[7].Width = 100;
			DataGridView2.Columns[8].Width = 100;
			DataGridView2.Columns[0].Name = "DC1";
			DataGridView2.Columns[1].Name = "DC2";
			DataGridView2.Columns[2].Name = "DC3";
			DataGridView2.Columns[3].Name = "DC4";
			DataGridView2.Columns[4].Name = "DC5";
			DataGridView2.Columns[5].Name = "DC6";
			DataGridView2.Columns[6].Name = "DC7";
			DataGridView2.Columns[7].Name = "DC8";
			DataGridView2.Columns[8].Name = "DC9";
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			grpShowReport.Enabled = false;
			grpReport.Enabled = true;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grpReport.Enabled = false;
		grpShowReport.Enabled = true;
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView2.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["DC1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC9"].Value));
		}
		string text = default(string);
		if (rb1.Checked)
		{
			text = "All";
		}
		if (rb2.Checked)
		{
			text = "Active";
		}
		if (rb3.Checked)
		{
			text = "Non-Active";
		}
		string text2 = default(string);
		if (rb7.Checked)
		{
			text2 = text + " Member List ";
		}
		if (rb9.Checked)
		{
			text2 = text + " Member List for period " + mtxtDateFrom.Text + " to " + mtxtDateTo.Text;
		}
		MemberListReport memberListReport = new MemberListReport();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)memberListReport).SetDataSource(dataTable);
		((ReportDocument)memberListReport).SetParameterValue("societyname", (object)Constant.societyname);
		((ReportDocument)memberListReport).SetParameterValue("t1", (object)text2);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = memberListReport;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void rb7_Click(object sender, EventArgs e)
	{
		if (rb7.Checked)
		{
			mtxtDateFrom.Enabled = false;
			mtxtDateTo.Enabled = false;
		}
		else
		{
			mtxtDateFrom.Enabled = true;
			mtxtDateTo.Enabled = true;
		}
	}

	private void rb9_Click(object sender, EventArgs e)
	{
		if (rb7.Checked)
		{
			mtxtDateFrom.Enabled = false;
			mtxtDateTo.Enabled = false;
		}
		else
		{
			mtxtDateFrom.Enabled = true;
			mtxtDateTo.Enabled = true;
		}
	}
}
