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
public class frmImportBankList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[AccessedThroughProperty("txtDataPath")]
	private TextBox _txtDataPath;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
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

	internal virtual TextBox txtDataPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDataPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDataPath = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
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

	internal virtual DataGridView DataGridView9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView9 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmImportBankList()
	{
		base.Load += frmImportBankList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmImportBankList));
		this.btnAdd = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.txtDataPath = new System.Windows.Forms.TextBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnCancel = new System.Windows.Forms.Button();
		this.lblType = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.SuspendLayout();
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnAdd;
		System.Drawing.Point location = new System.Drawing.Point(826, 168);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		System.Drawing.Size size = new System.Drawing.Size(99, 98);
		button2.Size = size;
		this.btnAdd.TabIndex = 4;
		this.btnAdd.Text = "&Import";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.txtDataPath.Enabled = false;
		this.txtDataPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtDataPath;
		location = new System.Drawing.Point(125, 26);
		textBox.Location = location;
		this.txtDataPath.Name = "txtDataPath";
		this.txtDataPath.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtDataPath;
		size = new System.Drawing.Size(667, 22);
		textBox2.Size = size;
		this.txtDataPath.TabIndex = 5;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(826, 16);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(99, 89);
		button4.Size = size;
		this.Button1.TabIndex = 6;
		this.Button1.Text = "&Open File";
		this.Button1.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(12, 64);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(793, 503);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 14;
		this.DataGridView1.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(826, 492);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(13, 60);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(32, 13);
		label2.Size = size;
		this.lblType.TabIndex = 16;
		this.lblType.Text = "Bank";
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(16, 31);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 17;
		this.DataGridView2.TabStop = false;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(0, 30);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 18;
		this.DataGridView3.TabStop = false;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(64, 31);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 19;
		this.DataGridView4.TabStop = false;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(12, 64);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		this.DataGridView5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(398, 503);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 20;
		this.DataGridView5.TabStop = false;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView6.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(411, 64);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		this.DataGridView6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(394, 503);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 21;
		this.DataGridView6.TabStop = false;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(48, 29);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		this.DataGridView7.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 11);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 22;
		this.DataGridView7.TabStop = false;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView8.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(32, 30);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		this.DataGridView8.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 23;
		this.DataGridView8.TabStop = false;
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(826, 308);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(66, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 24;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(37, 31);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(67, 13);
		label4.Size = size;
		this.Label1.TabIndex = 25;
		this.Label1.Text = "File Location";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(12, 54);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		this.DataGridView9.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(793, 477);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 24;
		this.DataGridView9.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView9);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.DataGridView6);
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.txtDataPath);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmImportBankList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmImportBankList";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (Operators.CompareString(lblType.Text.Trim(), "Account", false) == 0)
			{
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
				DataTable dataTable = new DataTable("SocTran");
				oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran", selectConnection);
				oleDbDataAdapter.Fill(dataTable);
				DataGridView2.DataSource = dataTable;
				DataGridView2.ReadOnly = true;
				DataGridView2.RowHeadersVisible = false;
				DataGridView2.AllowUserToAddRows = false;
				if (DataGridView2.RowCount - 1 >= 1)
				{
					Interaction.MsgBox((object)"Cannot Import as Transaction is already exist", (MsgBoxStyle)0, (object)null);
					return;
				}
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
				DataTable dataTable2 = new DataTable("SocTran");
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran", selectConnection);
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView3.DataSource = dataTable2;
				DataGridView3.ReadOnly = true;
				DataGridView3.RowHeadersVisible = false;
				DataGridView3.AllowUserToAddRows = false;
				if (DataGridView3.RowCount - 1 >= 1)
				{
					Interaction.MsgBox((object)"Cannot Import as Bill Setting is already exist", (MsgBoxStyle)0, (object)null);
					return;
				}
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
				DataTable dataTable3 = new DataTable("SocMember");
				oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocMember", selectConnection);
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView8.DataSource = dataTable3;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				if (DataGridView8.RowCount - 1 >= 1)
				{
					Interaction.MsgBox((object)"Cannot Import as Member is already exist", (MsgBoxStyle)0, (object)null);
					return;
				}
			}
			OpenFileDialog1.Filter = "Access File (*.accdb)|*.accdb";
			OpenFileDialog1.ShowDialog();
			string fileName = OpenFileDialog1.FileName;
			if (Operators.CompareString(fileName, "OpenFileDialog1", false) != 0)
			{
				txtDataPath.Text = fileName;
			}
			else
			{
				txtDataPath.Text = "";
			}
			if ((Operators.CompareString(txtDataPath.Text, "OpenFileDialog1", false) == 0) | (Operators.CompareString(txtDataPath.Text, "", false) == 0))
			{
				Interaction.MsgBox((object)"Incorrect File", (MsgBoxStyle)0, (object)null);
				return;
			}
			OleDbConnection selectConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtDataPath.Text.Trim() + ";Jet OLEDB:Database Password=MSC");
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter();
			DataTable dataTable4 = new DataTable("SocDesc");
			oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocDesc WHERE SocDesc.ParType='" + lblType.Text.Trim() + "' order by SocDesc.Particular asc", selectConnection2);
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView1.DataSource = dataTable4;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter();
			DataTable dataTable5 = new DataTable("SocAccount");
			oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocAccount", selectConnection2);
			oleDbDataAdapter5.Fill(dataTable5);
			DataGridView5.DataSource = dataTable5;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter();
			DataTable dataTable6 = new DataTable("SocGroup");
			oleDbDataAdapter6 = new OleDbDataAdapter("SELECT * FROM SocGroup", selectConnection2);
			oleDbDataAdapter6.Fill(dataTable6);
			DataGridView6.DataSource = dataTable6;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter();
			DataTable dataTable7 = new DataTable("Booksofaccount");
			oleDbDataAdapter7 = new OleDbDataAdapter("SELECT * FROM Booksofaccount", selectConnection2);
			oleDbDataAdapter7.Fill(dataTable7);
			DataGridView9.DataSource = dataTable7;
			DataGridView9.ReadOnly = true;
			DataGridView9.RowHeadersVisible = false;
			DataGridView9.AllowUserToAddRows = false;
			btnAdd.Enabled = true;
			Button1.Enabled = false;
			if (Operators.CompareString(lblType.Text.Trim(), "Account", false) == 0)
			{
				DataGridView5.Visible = true;
				DataGridView6.Visible = true;
				DataGridView1.Visible = false;
				DataGridView9.Visible = false;
			}
			else if (Operators.CompareString(lblType.Text.Trim(), "BOA", false) == 0)
			{
				DataGridView5.Visible = false;
				DataGridView6.Visible = false;
				DataGridView1.Visible = false;
				DataGridView9.Visible = true;
			}
			else
			{
				DataGridView5.Visible = false;
				DataGridView6.Visible = false;
				DataGridView1.Visible = true;
				DataGridView9.Visible = false;
			}
		}
	}

	private void frmImportBankList_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		txtDataPath.Text = "";
		btnAdd.Enabled = false;
		Button1.Enabled = true;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		btnAdd.Enabled = false;
		checked
		{
			if (Operators.CompareString(lblType.Text.Trim(), "Account", false) == 0)
			{
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtDataPath.Text.Trim() + ";Jet OLEDB:Database Password=MSC");
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
				DataTable dataTable = new DataTable("SocAccountMain");
				oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocAccountMain WHERE (((SocAccountMain.SocAccountType)=1))", selectConnection);
				oleDbDataAdapter.Fill(dataTable);
				DataGridView4.DataSource = dataTable;
				DataGridView4.ReadOnly = true;
				DataGridView4.RowHeadersVisible = false;
				DataGridView4.AllowUserToAddRows = false;
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
				DataTable dataTable2 = new DataTable("SocInfo");
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView7.DataSource = dataTable2;
				DataGridView7.ReadOnly = true;
				DataGridView7.RowHeadersVisible = false;
				DataGridView7.AllowUserToAddRows = false;
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = "DROP TABLE SocGroup";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "DROP TABLE SocAccount";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "DROP TABLE SocAccountMain";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				oleDbConnection.Open();
				cmdText = "CREATE TABLE SocGroup (SocGroupId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,GrpName varchar(80),GrpMainId Integer,GrpPrimaryId Long,GrpType Integer,GrpPrimaryName varchar(80));";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "CREATE TABLE SocAccount (SocAccId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocAccountMainId Long,AccCode varchar(10),AccName varchar(80),AccName1 varchar(80),AccName2 varchar(80),Op_Bal Double,Tr_Db Double,Tr_Cr Double,Cl_Bal Double,Pr_Bal Double,AccAdd varchar(255),AccPAN varchar(20),AccTAN varchar(20),AccSTAX varchar(25),AccVAT varchar(25),AccContact varchar(80),AccEmail varchar(80));";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "CREATE TABLE SocAccountMain (SocAccountMainId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocAccountType Integer,SocSubGroupId Long,SocGroupId Long,GrpMainId Long);";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				int num = DataGridView4.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocAccountMain (SocAccountMainId, SocAccountType, SocSubGroupId, SocGroupId, GrpMainId) values ('", DataGridView4.Rows[num2].Cells[0].Value), (object)"','"), DataGridView4.Rows[num2].Cells[1].Value), (object)"','"), DataGridView4.Rows[num2].Cells[2].Value), (object)"','"), DataGridView4.Rows[num2].Cells[3].Value), (object)"','"), DataGridView4.Rows[num2].Cells[4].Value), (object)"')"));
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
					num2++;
				}
				int num5 = DataGridView5.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[2].Value)))
					{
						DataGridView5.Rows[num6].Cells[2].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[3].Value)))
					{
						DataGridView5.Rows[num6].Cells[3].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[4].Value)))
					{
						DataGridView5.Rows[num6].Cells[4].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[5].Value)))
					{
						DataGridView5.Rows[num6].Cells[5].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[11].Value)))
					{
						DataGridView5.Rows[num6].Cells[11].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[12].Value)))
					{
						DataGridView5.Rows[num6].Cells[12].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[13].Value)))
					{
						DataGridView5.Rows[num6].Cells[13].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[14].Value)))
					{
						DataGridView5.Rows[num6].Cells[14].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[15].Value)))
					{
						DataGridView5.Rows[num6].Cells[15].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[16].Value)))
					{
						DataGridView5.Rows[num6].Cells[16].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num6].Cells[17].Value)))
					{
						DataGridView5.Rows[num6].Cells[17].Value = "";
					}
					DataGridView5.Rows[num6].Cells[2].Value = DataGridView5.Rows[num6].Cells[2].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[3].Value = DataGridView5.Rows[num6].Cells[3].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[4].Value = DataGridView5.Rows[num6].Cells[4].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[5].Value = DataGridView5.Rows[num6].Cells[5].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[11].Value = DataGridView5.Rows[num6].Cells[11].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[12].Value = DataGridView5.Rows[num6].Cells[12].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[13].Value = DataGridView5.Rows[num6].Cells[13].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[14].Value = DataGridView5.Rows[num6].Cells[14].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[15].Value = DataGridView5.Rows[num6].Cells[15].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[16].Value = DataGridView5.Rows[num6].Cells[16].Value.ToString().Replace("'", "''");
					DataGridView5.Rows[num6].Cells[17].Value = DataGridView5.Rows[num6].Cells[17].Value.ToString().Replace("'", "''");
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocAccount (SocAccId, SocAccountMainId, AccCode, AccName, AccName1, AccName2, Op_Bal, Tr_Db, Tr_Cr, Cl_Bal, Pr_Bal, AccAdd, AccPAN, AccTAN, AccSTAX, AccVAT, AccContact, AccEmail) values ('", DataGridView5.Rows[num6].Cells[0].Value), (object)"','"), DataGridView5.Rows[num6].Cells[1].Value), (object)"','"), DataGridView5.Rows[num6].Cells[2].Value), (object)"','"), DataGridView5.Rows[num6].Cells[3].Value), (object)"','"), DataGridView5.Rows[num6].Cells[4].Value), (object)"','"), DataGridView5.Rows[num6].Cells[5].Value), (object)"','0','0','0','0','0','"), DataGridView5.Rows[num6].Cells[11].Value), (object)"','"), DataGridView5.Rows[num6].Cells[12].Value), (object)"','"), DataGridView5.Rows[num6].Cells[13].Value), (object)"','"), DataGridView5.Rows[num6].Cells[14].Value), (object)"','"), DataGridView5.Rows[num6].Cells[15].Value), (object)"','"), DataGridView5.Rows[num6].Cells[16].Value), (object)"','"), DataGridView5.Rows[num6].Cells[17].Value), (object)"')"));
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection.Close();
					num6++;
				}
				int num8 = DataGridView6.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num9].Cells[1].Value)))
					{
						DataGridView6.Rows[num9].Cells[1].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num9].Cells[5].Value)))
					{
						DataGridView6.Rows[num9].Cells[5].Value = "";
					}
					DataGridView6.Rows[num9].Cells[1].Value = DataGridView6.Rows[num9].Cells[1].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num9].Cells[5].Value = DataGridView6.Rows[num9].Cells[5].Value.ToString().Replace("'", "''");
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocGroup (SocGroupId, GrpName, GrpMainId, GrpPrimaryId, GrpType, GrpPrimaryName) values ('", DataGridView6.Rows[num9].Cells[0].Value), (object)"','"), DataGridView6.Rows[num9].Cells[1].Value), (object)"','"), DataGridView6.Rows[num9].Cells[2].Value), (object)"','"), DataGridView6.Rows[num9].Cells[3].Value), (object)"','"), DataGridView6.Rows[num9].Cells[4].Value), (object)"','"), DataGridView6.Rows[num9].Cells[5].Value), (object)"')"));
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection.Close();
					num9++;
				}
				cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocInfo set DefaCash = '", DataGridView7.Rows[0].Cells[3].Value), (object)"',DefaDebtor = '"), (object)""), DataGridView7.Rows[0].Cells[5].Value), (object)"',DefaCreditor = '"), (object)""), DataGridView7.Rows[0].Cells[6].Value), (object)"',Defaint = '"), (object)""), DataGridView7.Rows[0].Cells[4].Value), (object)"'"));
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			else if (Operators.CompareString(lblType.Text.Trim(), "BOA", false) == 0)
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				int num11 = DataGridView9.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num4 = num11;
					if (num13 <= num4)
					{
						DataGridView9.Rows[num12].Cells[1].Value = DataGridView9.Rows[num12].Cells[1].Value.ToString().Replace("'", "''");
						string cmdText2 = "Insert Into Booksofaccount (SrNo, ReportName, Title1, Title2, Title3, Opt1, Opt2, Opt3, Opt4, Opt5, Opt6, Opt7, Opt8, Opt9, Opt10, Opt11, Opt12, Opt13, Opt14, Opt15, Opt16, Opt17, Opt18, Opt19, Opt20) values (" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num12].Cells[1].Value)), 0)) + " ,'" + DataGridView9.Rows[num12].Cells[2].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[3].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[4].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[5].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[6].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[7].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[8].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[9].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[10].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[11].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[12].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[13].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[14].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[15].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[16].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[17].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[18].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[19].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[20].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[21].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[22].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[23].Value.ToString() + "','" + DataGridView9.Rows[num12].Cells[24].Value.ToString() + "','')";
						OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand6.ExecuteNonQuery();
						oleDbConnection2.Close();
						num12++;
						continue;
					}
					break;
				}
			}
			else
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				int num14 = DataGridView1.RowCount - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num4 = num14;
					if (num16 > num4)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num15].Cells[1].Value.ToString().Trim(), "", false) != 0)
					{
						DataGridView1.Rows[num15].Cells[1].Value = DataGridView1.Rows[num15].Cells[1].Value.ToString().Replace("'", "''");
						string cmdText3 = "Insert Into SocDesc (Particular, ParType) values ('" + DataGridView1.Rows[num15].Cells[1].Value.ToString().Trim() + "','" + lblType.Text.Trim() + "')";
						OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand7.ExecuteNonQuery();
						oleDbConnection3.Close();
					}
					num15++;
				}
			}
			Close();
			MyProject.Forms.frmMenu.Close();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}
}
