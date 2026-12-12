using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmCheckDiff : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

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

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDelete_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPassword = value;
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

	internal virtual DataGridView DataGridView8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView8 = value;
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

	[DebuggerNonUserCode]
	public frmCheckDiff()
	{
		base.KeyDown += frmCheckDiff_KeyDown;
		base.Load += frmCheckDiff_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmCheckDiff));
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		System.Drawing.Point location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 2;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(22, 19);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 3;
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
		location = new System.Drawing.Point(38, 19);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 4;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView4.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(54, 19);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 5;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView5.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(-1, 0);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		this.DataGridView5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(854, 238);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 6;
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(904, 180);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(76, 66);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 7;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(869, 494);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(111, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(869, 107);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(113, 48);
		button4.Size = size;
		this.btnDelete.TabIndex = 10;
		this.btnDelete.Text = "Delete Selected Transaction";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtPassword;
		location = new System.Drawing.Point(869, 71);
		textBox.Location = location;
		this.txtPassword.MaxLength = 200;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtPassword;
		size = new System.Drawing.Size(111, 20);
		textBox2.Size = size;
		this.txtPassword.TabIndex = 12;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(899, 55);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label2.TabIndex = 40;
		this.Label2.Text = "Password";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView6.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView6.DefaultCellStyle = dataGridViewCellStyle12;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(-1, 271);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		this.DataGridView6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(854, 238);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 41;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView7.DefaultCellStyle = dataGridViewCellStyle14;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(6, 35);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		this.DataGridView7.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 6;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView8.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView8.DefaultCellStyle = dataGridViewCellStyle16;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(22, 35);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		this.DataGridView8.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 7;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView6);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtPassword);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.DataGridView5);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCheckDiff";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Check Difference";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmCheckDiff_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmCheckDiff_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		txtPassword.Visible = false;
		Label2.Visible = false;
		btnDelete.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.MainAccount) = 'Y')) GROUP BY SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo ORDER BY SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo", selectConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.MainAccount) = 'N')) GROUP BY SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo ORDER BY SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo", selectConnection);
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.ColumnCount = 10;
		DataGridView3.RowCount = 0;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.ColumnCount = 10;
		DataGridView4.RowCount = 0;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView5.Columns.Add(dataGridViewColumn);
		DataGridView5.ColumnCount = 10;
		DataGridView5.RowCount = 0;
		DataGridView5.Columns[0].Visible = false;
		DataGridView5.Columns[1].HeaderText = "Type";
		DataGridView5.Columns[2].HeaderText = "No.";
		DataGridView5.Columns[3].HeaderText = "Sub Tpye";
		DataGridView5.Columns[4].HeaderText = "Sub No.";
		DataGridView5.Columns[5].HeaderText = "Amount";
		DataGridView5.Columns[6].HeaderText = "Main";
		DataGridView5.Columns[7].Visible = false;
		DataGridView5.Columns[8].Visible = false;
		DataGridView5.Columns[9].Visible = false;
		checked
		{
			int num = DataGridView2.RowCount - 1;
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
				DataGridView3.Rows[num2].Cells[0].Value = 0;
				DataGridView3.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
				DataGridView3.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[2].Value.ToString(), "", false) == 0)
				{
					DataGridView3.Rows[num2].Cells[3].Value = "Blank";
				}
				else
				{
					DataGridView3.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
				}
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[3].Value.ToString(), "", false) == 0)
				{
					DataGridView3.Rows[num2].Cells[4].Value = "0";
				}
				else
				{
					DataGridView3.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
				}
				DataGridView3.Rows[num2].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
				DataGridView3.Rows[num2].Cells[6].Value = 0;
				num2++;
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
				DataGridView4.Rows.Add();
				DataGridView4.Rows[num6].Cells[0].Value = 0;
				DataGridView4.Rows[num6].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[0].Value);
				DataGridView4.Rows[num6].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[1].Value);
				if (Operators.CompareString(DataGridView1.Rows[num6].Cells[2].Value.ToString(), "", false) == 0)
				{
					DataGridView4.Rows[num6].Cells[3].Value = "Blank";
				}
				else
				{
					DataGridView4.Rows[num6].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[2].Value);
				}
				if (Operators.CompareString(DataGridView1.Rows[num6].Cells[3].Value.ToString(), "", false) == 0)
				{
					DataGridView4.Rows[num6].Cells[4].Value = "0";
				}
				else
				{
					DataGridView4.Rows[num6].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[3].Value);
				}
				DataGridView4.Rows[num6].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[4].Value);
				DataGridView4.Rows[num6].Cells[6].Value = 0;
				num6++;
			}
			int num8 = DataGridView4.RowCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				int num11 = DataGridView3.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num9].Cells[1].Value, DataGridView3.Rows[num12].Cells[1].Value, false), Operators.CompareObjectEqual(DataGridView4.Rows[num9].Cells[2].Value, DataGridView3.Rows[num12].Cells[2].Value, false)), Operators.CompareObjectEqual(DataGridView4.Rows[num9].Cells[3].Value, DataGridView3.Rows[num12].Cells[3].Value, false)), Operators.CompareObjectEqual(DataGridView4.Rows[num9].Cells[4].Value, DataGridView3.Rows[num12].Cells[4].Value, false)), (object)(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[5].Value)) == 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num12].Cells[5].Value))))))
					{
						DataGridView4.Rows[num9].Cells[0].Value = 1;
						DataGridView3.Rows[num12].Cells[0].Value = 1;
					}
					num12++;
				}
				num9++;
			}
			int num14 = DataGridView3.RowCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num15].Cells[0].Value, (object)"0", false) && Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[num15].Cells[1].Value, (object)"OpBR", false))
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num15].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = "N";
				}
				num15++;
			}
			int num17 = DataGridView4.RowCount - 1;
			int num18 = 0;
			while (true)
			{
				int num19 = num18;
				int num4 = num17;
				if (num19 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num18].Cells[0].Value, (object)"0", false) && Operators.ConditionalCompareObjectNotEqual(DataGridView4.Rows[num18].Cells[1].Value, (object)"OpBR", false))
				{
					DataGridView5.Rows.Add();
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[1].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[2].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[3].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[4].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[5].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num18].Cells[6].Value);
					DataGridView5.Rows[DataGridView5.RowCount - 1].Cells[7].Value = "Y";
				}
				num18++;
			}
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
			DataTable dataTable3 = new DataTable("SocTran");
			oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.SocAccountMainId, SocAccount.AccName, SocTran.AccIndex, SocTran.SocTranAmount, SocTran.MainAccount FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='MBil' Or (SocTran.SocTranType)='MDbn' Or (SocTran.SocTranType)='MCrn')) ORDER BY SocTran.SocTranType, SocTran.SocTranNo", selectConnection);
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView8.DataSource = dataTable3;
			DataGridView8.ReadOnly = true;
			DataGridView8.RowHeadersVisible = false;
			DataGridView8.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter();
			DataTable dataTable4 = new DataTable("SocTran");
			oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocAccount.AccName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView7.DataSource = dataTable4;
			DataGridView7.ReadOnly = true;
			DataGridView7.RowHeadersVisible = false;
			DataGridView7.AllowUserToAddRows = false;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			DataGridView6.ColumnCount = 10;
			DataGridView6.RowCount = 0;
			DataGridView6.Columns[0].HeaderText = "Type";
			DataGridView6.Columns[1].HeaderText = "No.";
			DataGridView6.Columns[2].HeaderText = "Date";
			DataGridView6.Columns[3].HeaderText = "account id";
			DataGridView6.Columns[4].HeaderText = "Account Name";
			DataGridView6.Columns[5].HeaderText = "account id";
			DataGridView6.Columns[6].HeaderText = "Account Name";
			DataGridView6.Columns[7].HeaderText = "Index";
			DataGridView6.Columns[8].HeaderText = "Amount";
			DataGridView6.Columns[9].Visible = false;
			int num20 = DataGridView7.RowCount - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				int num4 = num20;
				if (num22 > num4)
				{
					break;
				}
				int num23 = DataGridView8.RowCount - 1;
				int num24 = 0;
				while (true)
				{
					int num25 = num24;
					num4 = num23;
					if (num25 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[num21].Cells[1].Value, DataGridView8.Rows[num24].Cells[5].Value, false) && Operators.ConditionalCompareObjectNotEqual(DataGridView7.Rows[num21].Cells[0].Value, DataGridView8.Rows[num24].Cells[3].Value, false))
					{
						DataGridView6.Rows.Add();
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num24].Cells[0].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num24].Cells[1].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num24].Cells[2].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num24].Cells[3].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num24].Cells[4].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[0].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[2].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num24].Cells[5].Value);
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num24].Cells[6].Value);
					}
					num24++;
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

	private void btnDelete_Click(object sender, EventArgs e)
	{
	}
}
