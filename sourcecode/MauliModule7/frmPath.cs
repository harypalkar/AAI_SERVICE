using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ADOX;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;

namespace MauliModule7;

[DesignerGenerated]
public class frmPath : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("btnImportData")]
	private Button _btnImportData;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("txtDataPath")]
	private TextBox _txtDataPath;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnDeletefolder")]
	private Button _btnDeletefolder;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView16")]
	private DataGridView _DataGridView16;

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

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PictureBox1_Click;
			if (_PictureBox1 != null)
			{
				_PictureBox1.Click -= value2;
			}
			_PictureBox1 = value;
			if (_PictureBox1 != null)
			{
				_PictureBox1.Click += value2;
			}
		}
	}

	internal virtual Button btnImportData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImportData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnImportData_Click;
			if (_btnImportData != null)
			{
				_btnImportData.Click -= value2;
			}
			_btnImportData = value;
			if (_btnImportData != null)
			{
				_btnImportData.Click += value2;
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
			EventHandler value2 = txtDataPath_TextChanged;
			KeyEventHandler value3 = txtDataPath_KeyDown;
			if (_txtDataPath != null)
			{
				_txtDataPath.TextChanged -= value2;
				_txtDataPath.KeyDown -= value3;
			}
			_txtDataPath = value;
			if (_txtDataPath != null)
			{
				_txtDataPath.TextChanged += value2;
				_txtDataPath.KeyDown += value3;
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
			DataGridViewCellEventHandler value2 = DataGridView3_CellContentClick;
			KeyEventHandler value3 = DataGridView3_KeyDown;
			DataGridViewCellEventHandler value4 = DataGridView3_CellDoubleClick;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellContentClick -= value2;
				_DataGridView3.KeyDown -= value3;
				_DataGridView3.CellDoubleClick -= value4;
			}
			_DataGridView3 = value;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellContentClick += value2;
				_DataGridView3.KeyDown += value3;
				_DataGridView3.CellDoubleClick += value4;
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

	internal virtual Button btnDeletefolder
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeletefolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeletefolder_Click;
			if (_btnDeletefolder != null)
			{
				_btnDeletefolder.Click -= value2;
			}
			_btnDeletefolder = value;
			if (_btnDeletefolder != null)
			{
				_btnDeletefolder.Click += value2;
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

	[DebuggerNonUserCode]
	public frmPath()
	{
		base.KeyDown += frmPath_KeyDown;
		base.Load += frmPath_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmPath));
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
		this.btnNext = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.btnDelete = new System.Windows.Forms.Button();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.btnImportData = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.txtDataPath = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnDeletefolder = new System.Windows.Forms.Button();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView16 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView16).BeginInit();
		this.SuspendLayout();
		this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnNext;
		System.Drawing.Point location = new System.Drawing.Point(404, 479);
		button.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button2 = this.btnNext;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Text = "&Next >>>";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnAdd;
		location = new System.Drawing.Point(202, 479);
		button3.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button4 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnAdd.TabIndex = 3;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(102, 479);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.Text = "E&xit  ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(302, 479);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnDelete.TabIndex = 5;
		this.btnDelete.Text = "&Remove";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.PictureBox1.BackgroundImage = (System.Drawing.Image)resources.GetObject("PictureBox1.BackgroundImage");
		this.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.PictureBox1.ErrorImage = null;
		this.PictureBox1.InitialImage = (System.Drawing.Image)resources.GetObject("PictureBox1.InitialImage");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(509, 462);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(80, 50);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 5;
		this.PictureBox1.TabStop = false;
		this.btnImportData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnImportData;
		location = new System.Drawing.Point(2, 462);
		button9.Location = location;
		this.btnImportData.Name = "btnImportData";
		System.Windows.Forms.Button button10 = this.btnImportData;
		size = new System.Drawing.Size(94, 50);
		button10.Size = size;
		this.btnImportData.TabIndex = 7;
		this.btnImportData.Text = "&Import Data Of Other PC";
		this.btnImportData.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(46, 479);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 7;
		this.txtDataPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtDataPath;
		location = new System.Drawing.Point(46, 32);
		textBox.Location = location;
		this.txtDataPath.Name = "txtDataPath";
		System.Windows.Forms.TextBox textBox2 = this.txtDataPath;
		size = new System.Drawing.Size(490, 22);
		textBox2.Size = size;
		this.txtDataPath.TabIndex = 0;
		this.DataGridView2.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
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
		location = new System.Drawing.Point(30, 479);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 9;
		this.DataGridView3.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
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
		location = new System.Drawing.Point(46, 60);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(490, 387);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 1;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(230, 11);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(122, 16);
		label2.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "Enter && Select Path";
		this.btnDeletefolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnDeletefolder;
		location = new System.Drawing.Point(2, 518);
		button11.Location = location;
		this.btnDeletefolder.Name = "btnDeletefolder";
		System.Windows.Forms.Button button12 = this.btnDeletefolder;
		size = new System.Drawing.Size(199, 33);
		button12.Size = size;
		this.btnDeletefolder.TabIndex = 12;
		this.btnDeletefolder.Text = "Clean Folder Setting";
		this.btnDeletefolder.UseVisualStyleBackColor = true;
		this.DataGridView4.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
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
		location = new System.Drawing.Point(62, 479);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 13);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 13;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView16.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView16.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView16.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView16;
		location = new System.Drawing.Point(542, 238);
		dataGridView9.Location = location;
		this.DataGridView16.Name = "DataGridView16";
		this.DataGridView16.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView16;
		size = new System.Drawing.Size(15, 30);
		dataGridView10.Size = size;
		this.DataGridView16.TabIndex = 23;
		this.DataGridView16.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(594, 571);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.DataGridView16);
		this.Controls.Add(this.btnDeletefolder);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.DataGridView3);
		this.Controls.Add(this.txtDataPath);
		this.Controls.Add(this.btnImportData);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.btnNext);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.DataGridView4);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmPath";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Society Data Path";
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView16).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmPath_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == System.Windows.Forms.Keys.Escape)
		{
			Close();
			MyProject.Forms.frmMenu.Close();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void frmPath_Load(object sender, EventArgs e)
	{
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(Constant.loginLevel.ToString().Trim(), "4", false) == 0) | (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "3", false) == 0))
		{
			btnAdd.Enabled = false;
			btnDelete.Enabled = false;
			btnImportData.Enabled = false;
			btnDeletefolder.Enabled = false;
		}
		else
		{
			btnAdd.Enabled = true;
			btnDelete.Enabled = true;
			btnImportData.Enabled = true;
			btnDeletefolder.Enabled = true;
		}
		checked
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(FileSystem.CurDir().Substring(0, Strings.Len(FileSystem.CurDir()) - 9) + "data");
			try
			{
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Console.WriteLine("The process failed: {0}", e.ToString());
				ProjectData.ClearProjectError();
			}
			Constant.socAppDataPath = Constant.CnString2 + "\\data\\";
			string text = Constant.CnString2 + "\\data";
			if (Operators.CompareString(FileSystem.Dir(Constant.socAppDataPath + "SocGeneral.accdb", (FileAttribute)0), "", false) == 0)
			{
				Catalog catalog = new CatalogClass();
				try
				{
					catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
				}
				catch (COMException ex3)
				{
					ProjectData.SetProjectError((Exception)ex3);
					COMException ex4 = ex3;
					MessageBox.Show(ex4.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					ProjectData.ClearProjectError();
				}
				finally
				{
					catalog = null;
				}
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
				oleDbConnection.Open();
				string cmdText = "CREATE TABLE SocPath (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,Particular varchar(200),Type varchar(10),CheckDate TIMESTAMP)";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "Insert Into SocPath (Particular, Type, CheckDate ) values ('" + text.Trim() + "' ,'PAT','13/12/2012')";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
				oleDbConnection.Open();
				cmdText = "CREATE TABLE SocDefaPath (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,Particular varchar(200))";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "Insert Into SocDefaPath (Particular) values ('C:\\MAULIMODULE7\\DATA')";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "CREATE TABLE DeleteFolder (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,FolderName varchar(40),PathName varchar(200),Opt1 varchar(10),Opt2 varchar(10))";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				Interaction.MsgBox((object)" Create Path File ", (MsgBoxStyle)0, (object)"Information");
			}
			else
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
				oleDbConnection2.Open();
				DataTable oleDbSchemaTable = oleDbConnection2.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocDefaPath", "TABLE" });
				oleDbConnection2.Close();
				if (oleDbSchemaTable.Rows.Count <= 0)
				{
					oleDbConnection2.Open();
					string cmdText2 = "CREATE TABLE SocDefaPath (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,Particular varchar(200))";
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = "Insert Into SocDefaPath (Particular) values ('C:\\MAULIMODULE7\\DATA')";
					OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand5.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
				oleDbConnection2.Open();
				oleDbSchemaTable = oleDbConnection2.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "DeleteFolder", "TABLE" });
				oleDbConnection2.Close();
				if (oleDbSchemaTable.Rows.Count <= 0)
				{
					string cmdText2 = "CREATE TABLE DeleteFolder (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,FolderName varchar(40),PathName varchar(200),Opt1 varchar(10),Opt2 varchar(10))";
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
			}
			GetFillGrid();
			txtDataPath.Text = "";
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			DataGridView3.ColumnCount = 4;
			DataGridView3.RowCount = 0;
			DataGridView3.Columns[1].HeaderText = " Data Path Name ";
			DataGridView3.Columns[1].Width = 600;
			DataGridView3.Columns[0].Visible = false;
			DataGridView3.Columns[2].Visible = false;
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DataGridView3.Rows.Add();
					DataGridView3.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value);
					DataGridView3.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
					DataGridView3.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value);
					DataGridView3.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value);
					DataGridView3.Rows[num2].Selected = false;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public DataSet GetFillGrid()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocPath order by Particular asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocPath");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[1].HeaderText = " Data Path Name ";
		DataGridView1.Columns[1].Width = 600;
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[2].Visible = false;
		if (DataGridView1.RowCount == 0)
		{
			Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			oleDbConnection.Close();
			btnNext.Enabled = false;
			btnDelete.Enabled = false;
		}
		else
		{
			btnNext.Enabled = true;
			if ((Operators.CompareString(Constant.loginLevel.ToString().Trim(), "4", false) == 0) | (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "3", false) == 0))
			{
				btnDelete.Enabled = false;
			}
			else
			{
				btnDelete.Enabled = true;
			}
		}
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocDefaPath order by Particular asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocDefaPath");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.ColumnCount = 4;
		DataGridView3.RowCount = 0;
		DataGridView3.Columns[1].HeaderText = " Data Path Name ";
		DataGridView3.Columns[1].Width = 600;
		DataGridView3.Columns[0].Visible = false;
		DataGridView3.Columns[2].Visible = false;
		checked
		{
			if (Operators.CompareString(txtDataPath.Text, "", false) == 0)
			{
				int num = DataGridView1.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataGridView3.Rows.Add();
						DataGridView3.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value);
						DataGridView3.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
						DataGridView3.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value);
						DataGridView3.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value);
						DataGridView3.Rows[num2].Selected = false;
						num2++;
						continue;
					}
					break;
				}
			}
			else
			{
				int num5 = 0;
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
					if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView1.Rows[num7].Cells[1].Value.ToString().Trim(), 1, Strings.Len(txtDataPath.Text.Trim()))), Strings.UCase(Strings.Trim(txtDataPath.Text.Trim())), (CompareMethod)0) == 1)
					{
						DataGridView3.Rows.Add();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[1].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[2].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[3].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Selected = true;
					}
					num7++;
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog1.ShowDialog();
		string selectedPath = FolderBrowserDialog1.SelectedPath;
		if (Operators.CompareString(selectedPath, "", false) != 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
			string cmdText = "Insert Into SocPath (Particular, Type, CheckDate ) values ('" + selectedPath.Trim() + "','PAT','13/12/2012')";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		txtDataPath.Text = "";
		GetFillGrid();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
		MyProject.Forms.frmMenu.Close();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
		string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocPath where Id =", DataGridView3.CurrentRow.Cells[0].Value), (object)""));
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		txtDataPath.Text = "";
		GetFillGrid();
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void btnNext_Click(object sender, EventArgs e)
	{
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Expected O, but got Unknown
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Expected O, but got Unknown
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Expected I4, but got Unknown
		checked
		{
			if (DataGridView3.SelectedRows.Count == 1)
			{
				Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DeleteFolder.ID, DeleteFolder.SrNo, DeleteFolder.FolderName, DeleteFolder.PathName, DeleteFolder.Opt1, DeleteFolder.Opt2 FROM DeleteFolder WHERE (DeleteFolder.PathName ='" + DataGridView3.CurrentRow.Cells[1].Value.ToString() + "') ORDER BY DeleteFolder.SrNo", selectConnection);
				DataTable dataTable = new DataTable("DeleteFolder");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView16.DataSource = dataTable;
				DataGridView16.ReadOnly = true;
				DataGridView16.RowHeadersVisible = false;
				DataGridView16.AllowUserToAddRows = false;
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
					if (Operators.CompareString(DataGridView16.Rows[num2].Cells[2].Value.ToString(), "pdfemail", false) == 0)
					{
						string text = Constant.socDataPath + "\\pdfemail";
						if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
						{
							((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
						}
						else if (Conversions.ToBoolean(DataGridView16.Rows[num2].Cells[4].Value.ToString()))
						{
							((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, (DeleteDirectoryOption)5);
							((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
						}
					}
					if (Operators.CompareString(DataGridView16.Rows[num2].Cells[2].Value.ToString(), "pdfBillFile", false) == 0)
					{
						string text = Constant.socDataPath + "\\pdfFile\\Bill";
						if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
						{
							((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
						}
						else if (Conversions.ToBoolean(DataGridView16.Rows[num2].Cells[4].Value.ToString()))
						{
							((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, (DeleteDirectoryOption)5);
							((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
						}
					}
					if (Operators.CompareString(DataGridView16.Rows[num2].Cells[2].Value.ToString(), "pdfReceiptFile", false) == 0)
					{
						string text = Constant.socDataPath + "\\pdfFile\\Receipt";
						if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
						{
							((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
						}
						else if (Conversions.ToBoolean(DataGridView16.Rows[num2].Cells[4].Value.ToString()))
						{
							((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, (DeleteDirectoryOption)5);
							((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
						}
					}
					num2++;
				}
			}
			DataGridView1.Columns[0].Name = "C1";
			DataGridView1.Columns[1].Name = "C2";
			DataGridView1.Columns[2].Name = "C3";
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = dataTable2;
			dataTable3.Columns.Add("C1");
			dataTable3.Columns.Add("C2");
			dataTable3.Columns.Add("C3");
			dataTable3 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
			{
				dataTable2.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value));
			}
			ReportDocument val = (ReportDocument)(object)new CReportPathList();
			val.SetDataSource(dataTable2);
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			val2.DiskFileName = Constant.CnString2 + "\\datapath.doc";
			ExportOptions exportOptions = val.ExportOptions;
			ExportOptions val3 = exportOptions;
			val3.ExportDestinationType = (ExportDestinationType)1;
			val3.ExportFormatType = (ExportFormatType)3;
			val3.DestinationOptions = val2;
			val3.FormatOptions = formatOptions;
			val3 = null;
			val.Export();
			MyProject.Forms.frmCRShow.Dispose();
		}
		if (DataGridView3.SelectedRows.Count == 1)
		{
			if (Operators.CompareString(FileSystem.Dir(DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\Society.accdb", (FileAttribute)0), "", false) != 0)
			{
				Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
				Constant.defaDate = DataGridView3.CurrentRow.Cells[3].Value.ToString();
				MyProject.Forms.frmSocSelection.Text = "Society Data Path : " + Constant.socDataPath;
				MyProject.Forms.frmSocSelection.MdiParent = MyProject.Forms.frmMenu;
				if (((ServerComputer)MyProject.Computer).FileSystem.FileExists(Constant.CnString2 + "\\data\\samsys.accdb"))
				{
					string text2 = (Constant.CnString2 + "\\data").Trim().ToUpper();
					string text3 = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim().ToUpper();
					if (Operators.CompareString(text3.Trim(), text2.Trim(), false) != 0)
					{
						File.Copy(Constant.CnString2 + "\\data\\samsys.accdb", DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\samsys.accdb", overwrite: true);
					}
				}
				Close();
				MyProject.Forms.frmSocSelection.Show();
			}
			else
			{
				DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Create File ", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
				if (dialogResult == DialogResult.Yes)
				{
					Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
					Catalog catalog = new CatalogClass();
					try
					{
						catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					}
					catch (COMException ex)
					{
						ProjectData.SetProjectError((Exception)ex);
						COMException ex2 = ex;
						MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
					}
					finally
					{
						catalog = null;
					}
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					oleDbConnection.Open();
					string cmdText = "CREATE TABLE SocietyInfo (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocietyCode varchar(10),SocietyName varchar(150),FYYearStart TIMESTAMP,FYYearEnd TIMESTAMP,ClientID varchar(10),IsDeleted BIT,IsOnline varchar(10),OnlineSrNo varchar(20))";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					Interaction.MsgBox((object)" File Created Sucessfully", (MsgBoxStyle)0, (object)"Information");
				}
			}
			string text = Constant.socDataPath + "\\pdfemail";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
			}
			text = Constant.socDataPath + "\\pdfFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
			}
			text = Constant.socDataPath + "\\pdfFile\\Bill";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
			}
			text = Constant.socDataPath + "\\pdfFile\\Receipt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
			}
			text = Constant.socDataPath + "\\societyInfo.txt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
			{
				File.Create(text);
			}
			text = Constant.socDataPath + "\\PictFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
			}
			text = Constant.socDataPath + "\\PictFile\\office_building.ico";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
			{
				File.Copy(Constant.CnString2 + "\\Data\\office_building.ico", text, overwrite: true);
			}
		}
		else
		{
			Interaction.MsgBox((object)"Please Select the Single Path", (MsgBoxStyle)0, (object)null);
		}
	}

	private void PictureBox1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmSocLoginInfo.ShowDialog();
		MyProject.Forms.frmSocLoginInfo = null;
	}

	private void btnImportData_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmBackUp.ShowDialog();
		MyProject.Forms.frmBackUp = null;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void txtDataPath_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected O, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected O, but got Unknown
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Expected I4, but got Unknown
		if ((e.Control && e.KeyCode == System.Windows.Forms.Keys.R) ? true : false)
		{
			txtDataPath.Text = Conversions.ToString(DataGridView2.Rows[0].Cells[1].Value);
			txtDataPath.Select(Strings.Len(txtDataPath.Text), 0);
		}
		if ((e.Alt && e.KeyCode == System.Windows.Forms.Keys.Insert) ? true : false)
		{
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
			OleDbCommand oleDbCommand = new OleDbCommand();
			string cmdText = "update SocDefaPath set Particular = '" + txtDataPath.Text.Trim() + "'";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		if (e.KeyCode == System.Windows.Forms.Keys.Down && DataGridView3.RowCount > 0)
		{
			DataGridView3.Focus();
			DataGridView3.Rows[0].Selected = true;
		}
		if (e.KeyCode != System.Windows.Forms.Keys.Return)
		{
			return;
		}
		DataGridView1.Columns[0].Name = "C1";
		DataGridView1.Columns[1].Name = "C2";
		DataGridView1.Columns[2].Name = "C3";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportPathList();
		val.SetDataSource(dataTable);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
		PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
		val2.DiskFileName = Constant.CnString2 + "\\datapath.doc";
		ExportOptions exportOptions = val.ExportOptions;
		ExportOptions val3 = exportOptions;
		val3.ExportDestinationType = (ExportDestinationType)1;
		val3.ExportFormatType = (ExportFormatType)3;
		val3.DestinationOptions = val2;
		val3.FormatOptions = formatOptions;
		val3 = null;
		val.Export();
		MyProject.Forms.frmCRShow.Dispose();
		if (DataGridView3.SelectedRows.Count == 1)
		{
			if (Operators.CompareString(FileSystem.Dir(DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\Society.accdb", (FileAttribute)0), "", false) != 0)
			{
				Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
				Constant.defaDate = DataGridView3.CurrentRow.Cells[3].Value.ToString();
				MyProject.Forms.frmSocSelection.Text = "Society Data Path : " + Constant.socDataPath;
				MyProject.Forms.frmSocSelection.MdiParent = MyProject.Forms.frmMenu;
				if (((ServerComputer)MyProject.Computer).FileSystem.FileExists(Constant.CnString2 + "\\data\\samsys.accdb"))
				{
					string text = (Constant.CnString2 + "\\data").Trim().ToUpper();
					string text2 = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim().ToUpper();
					if (Operators.CompareString(text2.Trim(), text.Trim(), false) != 0)
					{
						File.Copy(Constant.CnString2 + "\\data\\samsys.accdb", DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\samsys.accdb", overwrite: true);
					}
				}
				Close();
				MyProject.Forms.frmSocSelection.Show();
			}
			else
			{
				DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Create File ", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
				if (dialogResult == DialogResult.Yes)
				{
					Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
					Catalog catalog = new CatalogClass();
					try
					{
						catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					}
					catch (COMException ex)
					{
						ProjectData.SetProjectError((Exception)ex);
						COMException ex2 = ex;
						MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
					}
					finally
					{
						catalog = null;
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					oleDbConnection2.Open();
					string cmdText2 = "CREATE TABLE SocietyInfo (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocietyCode varchar(10),SocietyName varchar(150),FYYearStart TIMESTAMP,FYYearEnd TIMESTAMP,ClientID varchar(10),IsDeleted BIT,IsOnline varchar(10),OnlineSrNo varchar(20))";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
					Interaction.MsgBox((object)" File Created Sucessfully", (MsgBoxStyle)0, (object)"Information");
				}
			}
			string text3 = Constant.socDataPath + "\\pdfemail";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile\\Bill";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile\\Receipt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\societyInfo.txt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text3))
			{
				File.Create(text3);
			}
			text3 = Constant.socDataPath + "\\PictFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\PictFile\\office_building.ico";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text3))
			{
				File.Copy(Constant.CnString2 + "\\Data\\office_building.ico", text3, overwrite: true);
			}
		}
		else
		{
			Interaction.MsgBox((object)"Please Select the Single Path", (MsgBoxStyle)0, (object)null);
		}
	}

	private void txtDataPath_TextChanged(object sender, EventArgs e)
	{
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.ColumnCount = 4;
		DataGridView3.RowCount = 0;
		DataGridView3.Columns[1].HeaderText = " Data Path Name ";
		DataGridView3.Columns[1].Width = 600;
		DataGridView3.Columns[0].Visible = false;
		DataGridView3.Columns[2].Visible = false;
		checked
		{
			if (Operators.CompareString(txtDataPath.Text, "", false) == 0)
			{
				int num = DataGridView1.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataGridView3.Rows.Add();
						DataGridView3.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value);
						DataGridView3.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
						DataGridView3.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value);
						DataGridView3.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value);
						DataGridView3.Rows[num2].Selected = false;
						num2++;
						continue;
					}
					break;
				}
				return;
			}
			int num5 = 0;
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
				int num9 = Strings.Len(DataGridView1.Rows[num7].Cells[1].Value.ToString().Trim()) - 1;
				int num10 = 1;
				while (true)
				{
					int num11 = num10;
					num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					if (Strings.InStr(Strings.UCase(Strings.Trim(txtDataPath.Text.Trim())), Strings.UCase(Strings.Mid(DataGridView1.Rows[num7].Cells[1].Value.ToString().Trim(), num10, Strings.Len(txtDataPath.Text.Trim()))), (CompareMethod)0) == 1)
					{
						DataGridView3.Rows.Add();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[0].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[1].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[2].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[3].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Selected = true;
					}
					num10++;
				}
				num7++;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void DataGridView3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Expected I4, but got Unknown
		DataGridView1.Columns[0].Name = "C1";
		DataGridView1.Columns[1].Name = "C2";
		DataGridView1.Columns[2].Name = "C3";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportPathList();
		val.SetDataSource(dataTable);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
		PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
		val2.DiskFileName = Constant.CnString2 + "\\datapath.doc";
		ExportOptions exportOptions = val.ExportOptions;
		ExportOptions val3 = exportOptions;
		val3.ExportDestinationType = (ExportDestinationType)1;
		val3.ExportFormatType = (ExportFormatType)3;
		val3.DestinationOptions = val2;
		val3.FormatOptions = formatOptions;
		val3 = null;
		val.Export();
		MyProject.Forms.frmCRShow.Dispose();
		if (DataGridView3.SelectedRows.Count == 1)
		{
			if (Operators.CompareString(FileSystem.Dir(DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\Society.accdb", (FileAttribute)0), "", false) != 0)
			{
				Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
				Constant.defaDate = DataGridView3.CurrentRow.Cells[3].Value.ToString();
				MyProject.Forms.frmSocSelection.Text = "Society Data Path : " + Constant.socDataPath;
				MyProject.Forms.frmSocSelection.MdiParent = MyProject.Forms.frmMenu;
				if (((ServerComputer)MyProject.Computer).FileSystem.FileExists(Constant.CnString2 + "\\data\\samsys.accdb"))
				{
					string text = (Constant.CnString2 + "\\data").Trim().ToUpper();
					string text2 = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim().ToUpper();
					if (Operators.CompareString(text2.Trim(), text.Trim(), false) != 0)
					{
						File.Copy(Constant.CnString2 + "\\data\\samsys.accdb", DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\samsys.accdb", overwrite: true);
					}
				}
				Close();
				MyProject.Forms.frmSocSelection.Show();
			}
			else
			{
				DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Create File ", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
				if (dialogResult == DialogResult.Yes)
				{
					Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
					Catalog catalog = new CatalogClass();
					try
					{
						catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					}
					catch (COMException ex)
					{
						ProjectData.SetProjectError((Exception)ex);
						COMException ex2 = ex;
						MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
					}
					finally
					{
						catalog = null;
					}
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					oleDbConnection.Open();
					string cmdText = "CREATE TABLE SocietyInfo (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocietyCode varchar(10),SocietyName varchar(150),FYYearStart TIMESTAMP,FYYearEnd TIMESTAMP,ClientID varchar(10),IsDeleted BIT,IsOnline varchar(10),OnlineSrNo varchar(20))";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					Interaction.MsgBox((object)" File Created Sucessfully", (MsgBoxStyle)0, (object)"Information");
				}
			}
			string text3 = Constant.socDataPath + "\\pdfemail";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile\\Bill";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile\\Receipt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\societyInfo.txt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text3))
			{
				File.Create(text3);
			}
			text3 = Constant.socDataPath + "\\PictFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\PictFile\\office_building.ico";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text3))
			{
				File.Copy(Constant.CnString2 + "\\Data\\office_building.ico", text3, overwrite: true);
			}
		}
		else
		{
			Interaction.MsgBox((object)"Please Select the Single Path", (MsgBoxStyle)0, (object)null);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void DataGridView3_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Expected I4, but got Unknown
		if (e.KeyCode != System.Windows.Forms.Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		DataGridView1.Columns[0].Name = "C1";
		DataGridView1.Columns[1].Name = "C2";
		DataGridView1.Columns[2].Name = "C3";
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportPathList();
		val.SetDataSource(dataTable);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
		PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
		val2.DiskFileName = Constant.CnString2 + "\\datapath.doc";
		ExportOptions exportOptions = val.ExportOptions;
		ExportOptions val3 = exportOptions;
		val3.ExportDestinationType = (ExportDestinationType)1;
		val3.ExportFormatType = (ExportFormatType)3;
		val3.DestinationOptions = val2;
		val3.FormatOptions = formatOptions;
		val3 = null;
		val.Export();
		MyProject.Forms.frmCRShow.Dispose();
		if (DataGridView3.SelectedRows.Count == 1)
		{
			if (Operators.CompareString(FileSystem.Dir(DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\Society.accdb", (FileAttribute)0), "", false) != 0)
			{
				Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
				Constant.defaDate = DataGridView3.CurrentRow.Cells[3].Value.ToString();
				MyProject.Forms.frmSocSelection.Text = "Society Data Path : " + Constant.socDataPath;
				MyProject.Forms.frmSocSelection.MdiParent = MyProject.Forms.frmMenu;
				if (((ServerComputer)MyProject.Computer).FileSystem.FileExists(Constant.CnString2 + "\\data\\samsys.accdb"))
				{
					string text = (Constant.CnString2 + "\\data").Trim().ToUpper();
					string text2 = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim().ToUpper();
					if (Operators.CompareString(text2.Trim(), text.Trim(), false) != 0)
					{
						File.Copy(Constant.CnString2 + "\\data\\samsys.accdb", DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim() + "\\samsys.accdb", overwrite: true);
					}
				}
				Close();
				MyProject.Forms.frmSocSelection.Show();
			}
			else
			{
				DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Create File ", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
				if (dialogResult == DialogResult.Yes)
				{
					Constant.socDataPath = DataGridView3.CurrentRow.Cells[1].Value.ToString().Trim();
					Catalog catalog = new CatalogClass();
					try
					{
						catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					}
					catch (COMException ex)
					{
						ProjectData.SetProjectError((Exception)ex);
						COMException ex2 = ex;
						MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
					}
					finally
					{
						catalog = null;
					}
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					oleDbConnection.Open();
					string cmdText = "CREATE TABLE SocietyInfo (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocietyCode varchar(10),SocietyName varchar(150),FYYearStart TIMESTAMP,FYYearEnd TIMESTAMP,ClientID varchar(10),IsDeleted BIT,IsOnline varchar(10),OnlineSrNo varchar(20))";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					Interaction.MsgBox((object)" File Created Sucessfully", (MsgBoxStyle)0, (object)"Information");
				}
			}
			string text3 = Constant.socDataPath + "\\pdfemail";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile\\Bill";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile\\Receipt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\pdfFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\societyInfo.txt";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text3))
			{
				File.Create(text3);
			}
			text3 = Constant.socDataPath + "\\PictFile";
			if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text3))
			{
				((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text3);
			}
			text3 = Constant.socDataPath + "\\PictFile\\office_building.ico";
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text3))
			{
				File.Copy(Constant.CnString2 + "\\Data\\office_building.ico", text3, overwrite: true);
			}
		}
		else
		{
			Interaction.MsgBox((object)"Please Select the Single Path", (MsgBoxStyle)0, (object)null);
		}
	}

	private void btnDeletefolder_Click(object sender, EventArgs e)
	{
		if (DataGridView3.SelectedRows.Count == 1)
		{
			frmDeleteFolder frmDeleteFolder2 = new frmDeleteFolder();
			frmDeleteFolder2.Text = " Folder Clear ";
			frmDeleteFolder2.lblDataPath.Text = DataGridView3.CurrentRow.Cells[1].Value.ToString();
			frmDeleteFolder2.btnUpdate.Text = "Update";
			frmDeleteFolder2.ShowDialog();
			frmDeleteFolder2 = null;
			GetFillGrid();
		}
	}

	private void DataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}
}
