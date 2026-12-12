using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using ADOX;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;

namespace MauliModule7;

[DesignerGenerated]
public class frmSocSelection : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnSocietyDelete")]
	private Button _btnSocietyDelete;

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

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

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("DataGridView12")]
	private DataGridView _DataGridView12;

	[AccessedThroughProperty("DataGridView13")]
	private DataGridView _DataGridView13;

	[AccessedThroughProperty("DataGridView14")]
	private DataGridView _DataGridView14;

	[AccessedThroughProperty("DataGridView15")]
	private DataGridView _DataGridView15;

	[AccessedThroughProperty("DataGridView16")]
	private DataGridView _DataGridView16;

	[AccessedThroughProperty("LogoPictureBox")]
	private PictureBox _LogoPictureBox;

	[AccessedThroughProperty("DataGridView17")]
	private DataGridView _DataGridView17;

	[AccessedThroughProperty("DataGridView18")]
	private DataGridView _DataGridView18;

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
			DataGridViewCellEventHandler value2 = DataGridView1_CellContentClick;
			DataGridViewCellEventHandler value3 = DataGridView1_CellDoubleClick;
			KeyEventHandler value4 = DataGridView1_KeyDown;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellContentClick -= value2;
				_DataGridView1.CellDoubleClick -= value3;
				_DataGridView1.KeyDown -= value4;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellContentClick += value2;
				_DataGridView1.CellDoubleClick += value3;
				_DataGridView1.KeyDown += value4;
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

	internal virtual Button btnSocietyDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSocietyDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSocietyDelete_Click;
			if (_btnSocietyDelete != null)
			{
				_btnSocietyDelete.Click -= value2;
			}
			_btnSocietyDelete = value;
			if (_btnSocietyDelete != null)
			{
				_btnSocietyDelete.Click += value2;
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

	internal virtual DataGridView DataGridView10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView10 = value;
		}
	}

	internal virtual DataGridView DataGridView11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView11 = value;
		}
	}

	internal virtual DataGridView DataGridView12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView12 = value;
		}
	}

	internal virtual DataGridView DataGridView13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView13 = value;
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

	internal virtual PictureBox LogoPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _LogoPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LogoPictureBox_Click;
			if (_LogoPictureBox != null)
			{
				_LogoPictureBox.Click -= value2;
			}
			_LogoPictureBox = value;
			if (_LogoPictureBox != null)
			{
				_LogoPictureBox.Click += value2;
			}
		}
	}

	internal virtual DataGridView DataGridView17
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView17 = value;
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

	[DebuggerNonUserCode]
	public frmSocSelection()
	{
		base.KeyDown += frmSocSelection_KeyDown;
		base.Load += frmSocSelection_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle31 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle32 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocSelection));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle33 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle34 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle35 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle36 = new System.Windows.Forms.DataGridViewCellStyle();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.btnSocietyDelete = new System.Windows.Forms.Button();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.DataGridView12 = new System.Windows.Forms.DataGridView();
		this.DataGridView13 = new System.Windows.Forms.DataGridView();
		this.DataGridView14 = new System.Windows.Forms.DataGridView();
		this.DataGridView15 = new System.Windows.Forms.DataGridView();
		this.DataGridView16 = new System.Windows.Forms.DataGridView();
		this.LogoPictureBox = new System.Windows.Forms.PictureBox();
		this.DataGridView17 = new System.Windows.Forms.DataGridView();
		this.DataGridView18 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView13).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView14).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView15).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView16).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView17).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView18).BeginInit();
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
		System.Drawing.Size size = new System.Drawing.Size(500, 502);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnNext;
		location = new System.Drawing.Point(436, 530);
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
		location = new System.Drawing.Point(47, 530);
		button3.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button4 = this.btnPrevious;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnPrevious.TabIndex = 3;
		this.btnPrevious.Text = "<< &Previous";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(241, 530);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 6;
		this.btnDelete.Text = "A&lter";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(144, 530);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 5;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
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
		this.btnSocietyDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnSocietyDelete;
		location = new System.Drawing.Point(338, 530);
		button9.Location = location;
		this.btnSocietyDelete.Name = "btnSocietyDelete";
		System.Windows.Forms.Button button10 = this.btnSocietyDelete;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnSocietyDelete.TabIndex = 8;
		this.btnSocietyDelete.Text = "&Delete";
		this.btnSocietyDelete.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(559, 92);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(21, 64);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 9;
		this.DataGridView3.Visible = false;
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
		location = new System.Drawing.Point(559, 162);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(21, 64);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 10;
		this.DataGridView4.Visible = false;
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
		location = new System.Drawing.Point(558, 232);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		this.DataGridView5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(22, 81);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 11;
		this.DataGridView5.Visible = false;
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
		location = new System.Drawing.Point(559, 319);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		this.DataGridView6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(15, 70);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 12;
		this.DataGridView6.Visible = false;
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
		location = new System.Drawing.Point(580, 319);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		this.DataGridView7.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(16, 72);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 13;
		this.DataGridView7.Visible = false;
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
		location = new System.Drawing.Point(559, 397);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		this.DataGridView8.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(22, 64);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 14;
		this.DataGridView8.Visible = false;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView9.DefaultCellStyle = dataGridViewCellStyle18;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(559, 467);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		this.DataGridView9.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(22, 64);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 15;
		this.DataGridView9.Visible = false;
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView10.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView10.DefaultCellStyle = dataGridViewCellStyle20;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView10;
		location = new System.Drawing.Point(559, 499);
		dataGridView19.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		this.DataGridView10.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView10;
		size = new System.Drawing.Size(22, 64);
		dataGridView20.Size = size;
		this.DataGridView10.TabIndex = 16;
		this.DataGridView10.Visible = false;
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView11.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle21;
		this.DataGridView11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView11.DefaultCellStyle = dataGridViewCellStyle22;
		System.Windows.Forms.DataGridView dataGridView21 = this.DataGridView11;
		location = new System.Drawing.Point(559, 442);
		dataGridView21.Location = location;
		this.DataGridView11.Name = "DataGridView11";
		this.DataGridView11.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView22 = this.DataGridView11;
		size = new System.Drawing.Size(22, 64);
		dataGridView22.Size = size;
		this.DataGridView11.TabIndex = 17;
		this.DataGridView11.Visible = false;
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView12.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
		this.DataGridView12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView12.DefaultCellStyle = dataGridViewCellStyle24;
		System.Windows.Forms.DataGridView dataGridView23 = this.DataGridView12;
		location = new System.Drawing.Point(559, 386);
		dataGridView23.Location = location;
		this.DataGridView12.Name = "DataGridView12";
		this.DataGridView12.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView24 = this.DataGridView12;
		size = new System.Drawing.Size(22, 64);
		dataGridView24.Size = size;
		this.DataGridView12.TabIndex = 18;
		this.DataGridView12.Visible = false;
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle25.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle25.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView13.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle25;
		this.DataGridView13.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle26.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle26.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle26.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle26.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView13.DefaultCellStyle = dataGridViewCellStyle26;
		System.Windows.Forms.DataGridView dataGridView25 = this.DataGridView13;
		location = new System.Drawing.Point(574, 397);
		dataGridView25.Location = location;
		this.DataGridView13.Name = "DataGridView13";
		this.DataGridView13.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView26 = this.DataGridView13;
		size = new System.Drawing.Size(22, 64);
		dataGridView26.Size = size;
		this.DataGridView13.TabIndex = 19;
		this.DataGridView13.Visible = false;
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle27.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle27.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle27.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle27.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle27.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView14.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle27;
		this.DataGridView14.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle28.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle28.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle28.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle28.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle28.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle28.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView14.DefaultCellStyle = dataGridViewCellStyle28;
		System.Windows.Forms.DataGridView dataGridView27 = this.DataGridView14;
		location = new System.Drawing.Point(574, 467);
		dataGridView27.Location = location;
		this.DataGridView14.Name = "DataGridView14";
		this.DataGridView14.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView28 = this.DataGridView14;
		size = new System.Drawing.Size(22, 64);
		dataGridView28.Size = size;
		this.DataGridView14.TabIndex = 20;
		this.DataGridView14.Visible = false;
		dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle29.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle29.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle29.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle29.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView15.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle29;
		this.DataGridView15.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle30.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle30.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle30.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle30.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle30.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView15.DefaultCellStyle = dataGridViewCellStyle30;
		System.Windows.Forms.DataGridView dataGridView29 = this.DataGridView15;
		location = new System.Drawing.Point(574, 481);
		dataGridView29.Location = location;
		this.DataGridView15.Name = "DataGridView15";
		this.DataGridView15.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView30 = this.DataGridView15;
		size = new System.Drawing.Size(22, 64);
		dataGridView30.Size = size;
		this.DataGridView15.TabIndex = 21;
		this.DataGridView15.Visible = false;
		dataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle31.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle31.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle31.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle31.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView16.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle31;
		this.DataGridView16.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle32.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle32.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle32.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle32.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView16.DefaultCellStyle = dataGridViewCellStyle32;
		System.Windows.Forms.DataGridView dataGridView31 = this.DataGridView16;
		location = new System.Drawing.Point(574, 249);
		dataGridView31.Location = location;
		this.DataGridView16.Name = "DataGridView16";
		this.DataGridView16.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView32 = this.DataGridView16;
		size = new System.Drawing.Size(22, 64);
		dataGridView32.Size = size;
		this.DataGridView16.TabIndex = 22;
		this.DataGridView16.Visible = false;
		this.LogoPictureBox.Image = (System.Drawing.Image)resources.GetObject("LogoPictureBox.Image");
		System.Windows.Forms.PictureBox logoPictureBox = this.LogoPictureBox;
		location = new System.Drawing.Point(-2, 533);
		logoPictureBox.Location = location;
		this.LogoPictureBox.Name = "LogoPictureBox";
		System.Windows.Forms.PictureBox logoPictureBox2 = this.LogoPictureBox;
		size = new System.Drawing.Size(47, 29);
		logoPictureBox2.Size = size;
		this.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.LogoPictureBox.TabIndex = 23;
		this.LogoPictureBox.TabStop = false;
		dataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle33.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle33.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle33.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle33.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle33.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView17.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle33;
		this.DataGridView17.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle34.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle34.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle34.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle34.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle34.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView17.DefaultCellStyle = dataGridViewCellStyle34;
		System.Windows.Forms.DataGridView dataGridView33 = this.DataGridView17;
		location = new System.Drawing.Point(574, 198);
		dataGridView33.Location = location;
		this.DataGridView17.Name = "DataGridView17";
		this.DataGridView17.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView34 = this.DataGridView17;
		size = new System.Drawing.Size(22, 81);
		dataGridView34.Size = size;
		this.DataGridView17.TabIndex = 24;
		this.DataGridView17.Visible = false;
		dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle35.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle35.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle35.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle35.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle35.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView18.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle35;
		this.DataGridView18.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle36.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle36.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle36.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle36.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle36.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle36.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView18.DefaultCellStyle = dataGridViewCellStyle36;
		System.Windows.Forms.DataGridView dataGridView35 = this.DataGridView18;
		location = new System.Drawing.Point(565, 492);
		dataGridView35.Location = location;
		this.DataGridView18.Name = "DataGridView18";
		this.DataGridView18.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView36 = this.DataGridView18;
		size = new System.Drawing.Size(22, 62);
		dataGridView36.Size = size;
		this.DataGridView18.TabIndex = 25;
		this.DataGridView18.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.DataGridView18);
		this.Controls.Add(this.DataGridView17);
		this.Controls.Add(this.LogoPictureBox);
		this.Controls.Add(this.DataGridView16);
		this.Controls.Add(this.DataGridView15);
		this.Controls.Add(this.DataGridView14);
		this.Controls.Add(this.DataGridView13);
		this.Controls.Add(this.DataGridView12);
		this.Controls.Add(this.DataGridView11);
		this.Controls.Add(this.DataGridView10);
		this.Controls.Add(this.DataGridView9);
		this.Controls.Add(this.DataGridView8);
		this.Controls.Add(this.DataGridView7);
		this.Controls.Add(this.DataGridView6);
		this.Controls.Add(this.DataGridView5);
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.DataGridView3);
		this.Controls.Add(this.btnSocietyDelete);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.btnPrevious);
		this.Controls.Add(this.btnNext);
		this.Controls.Add(this.DataGridView1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmSocSelection";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView13).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView14).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView15).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView16).EndInit();
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView17).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView18).EndInit();
		this.ResumeLayout(false);
	}

	private void frmSocSelection_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == System.Windows.Forms.Keys.Escape)
		{
			Close();
			MyProject.Forms.frmPath.MdiParent = MyProject.Forms.frmMenu;
			MyProject.Forms.frmPath.StartPosition = FormStartPosition.CenterScreen;
			MyProject.Forms.frmPath.Show();
		}
	}

	private void frmSocSelection_Load(object sender, EventArgs e)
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
			btnDelete.Enabled = false;
			btnSocietyDelete.Enabled = false;
			btnNext.Enabled = false;
			LogoPictureBox.Enabled = false;
			oleDbConnection.Close();
		}
		else
		{
			btnDelete.Enabled = true;
			btnSocietyDelete.Enabled = true;
			btnNext.Enabled = true;
			LogoPictureBox.Enabled = true;
		}
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			btnAdd.Enabled = true;
			btnDelete.Enabled = true;
			btnSocietyDelete.Enabled = true;
			LogoPictureBox.Enabled = true;
		}
		else
		{
			btnAdd.Enabled = false;
			btnDelete.Enabled = false;
			btnSocietyDelete.Enabled = false;
			LogoPictureBox.Enabled = false;
		}
		if (DataGridView1.RowCount >= 1)
		{
			DataGridView1.Rows[0].Selected = true;
			DataGridView1.CurrentCell = DataGridView1[2, 0];
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnPrevious_Click(object sender, EventArgs e)
	{
		Close();
		MyProject.Forms.frmPath.MdiParent = MyProject.Forms.frmMenu;
		MyProject.Forms.frmPath.StartPosition = FormStartPosition.CenterScreen;
		MyProject.Forms.frmPath.Show();
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		//IL_1cbd: Unknown result type (might be due to invalid IL or missing references)
		Constant.societyId = DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
		Constant.societycode = DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
		Constant.societyname = DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
		string text = Constant.societyname.ToString();
		text = text.ToString().Replace("'", "''");
		Constant.socFYSTART = Conversions.ToDate(DataGridView1.CurrentRow.Cells[3].Value);
		Constant.socFYEND = Conversions.ToDate(DataGridView1.CurrentRow.Cells[4].Value);
		Constant.RecBifurcation = Conversions.ToString(DataGridView1.CurrentRow.Cells[7].Value);
		Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocOtherMaster = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocStatMaster = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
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
		string text2 = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb";
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text2))
		{
			Catalog catalog = new CatalogClass();
			try
			{
				catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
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
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			oleDbConnection.Open();
			string cmdText = "CREATE TABLE vendor (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,vendor_code varchar(25),vendor_name varchar(150),Address varchar(255),Contact_no varchar(100),email varchar(100),Period varchar(100),Contract_Details varchar(255),Amount Double,Payment_detail varchar(150),PAN_No varchar(25),TAN_No varchar(25),S_TAX_No varchar(25),VAT_No varchar(25),P_T_No varchar(25),Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE servant (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,servant_code varchar(25),servant_name varchar(150),flat_code varchar(150),owner_name varchar(150),Address varchar(255),Native_Address varchar(255),Contact_no varchar(100),PAN_No varchar(25),referby varchar(100),old_work_add varchar(255),photo_Loc varchar(255),Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE fixedDeposit (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,fdrsrno Double,fdrNo varchar(25),recNo varchar(25),face_date TIMESTAMP,fdr_amount Double,mature_date TIMESTAMP,mature_amount Double,ROI Double,earmarked varchar(100),bankName varchar(100),fdr_status varchar(25),fdr_status1 varchar(25),fdr_showreminder varchar(25),accrued_int Double,earned_int Double,Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE SocCommittee (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,C_MemberName varchar(160),C_MemberDesignation varchar(25),C_FlatNo varchar(25),C_ContactNo varchar(80),C_EmailId varchar(80),C_Period varchar(80),C_Address varchar(255),C_Remark varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		else
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			oleDbConnection2.Open();
			DataTable oleDbSchemaTable = oleDbConnection2.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocCommittee", "TABLE" });
			oleDbConnection2.Close();
			if (oleDbSchemaTable.Rows.Count <= 0)
			{
				string cmdText2 = "CREATE TABLE SocCommittee (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,C_MemberName varchar(160),C_MemberDesignation varchar(25),C_FlatNo varchar(25),C_ContactNo varchar(80),C_EmailId varchar(80),C_Period varchar(80),C_Address varchar(255),C_Remark varchar(255))";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection2.Close();
			}
		}
		text2 = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb";
		checked
		{
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text2))
			{
				Catalog catalog2 = new CatalogClass();
				try
				{
					catalog2.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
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
					catalog2 = null;
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				oleDbConnection3.Open();
				string cmdText3 = "CREATE TABLE Member (MemID Integer NOT NULL PRIMARY KEY NONCLUSTERED,MemRegn varchar(80),MemName varchar(255),MemName1 varchar(255),MemName2 varchar(255),MemName3 varchar(255),Raddress varchar(255),Paddress varchar(255),FlatNo varchar(25),CostofFlat varchar(25),Constcost varchar(25),SFCont varchar(25),DOA TIMESTAMP,DOT TIMESTAMP,IsTransfer varchar(1),IsActive varchar(1),MemElecName varchar(255),Gender varchar(10),DOB TIMESTAMP,MemElecName1 varchar(255),MemElecName2 varchar(255),MemElecName3 varchar(255))";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE JReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Jsrno Long,Mclass varchar(40));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE IReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Isrno Long,DTENTPAY varchar(25),ENTAMT varchar(25),OCCUPATION varchar(80),Age varchar(25),DOC varchar(25),CReason varchar(255),remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE NReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Nsrno Long,NDOR varchar(25),NName varchar(255),Naddress varchar(255),Nage varchar(25),NDOP varchar(25),NDOC varchar(25),NDOE varchar(25),NPART varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE PReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Psrno Long,surveyno varchar(40),citySurveno varchar(40),Tenure varchar(40),rentpaidyear varchar(25),Annualgrrent varchar(25),DisNo varchar(25),DisFloor varchar(25),Occupancy varchar(40),TitalOccupancy varchar(40),AnnualRent varchar(25),costbldg varchar(25),costsize varchar(25),DOC varchar(25),DOM varchar(25),Remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE SFLed (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,SFDate varchar(25),Costofflat varchar(25),Constcost varchar(25),contamt Double,SFno varchar(25),Cont Double,SFTotal Double,CDOI varchar(25),CSRNO varchar(25),Camount Double,Remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE SReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Ssrno Long,Scertno varchar(25),SDOI varchar(25),Sharefrom Long,Shareto Long,Sdop varchar(25),Samount Double,Sharetrf varchar(25),samountbal Double,srnotrf Long,spart varchar(255),sdot varchar(25));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE InvReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,InvSrno Long,PurDate varchar(25),PurNo varchar(25),PurPart varchar(50),PurPrice varchar(25),PurTotal Double,SaleDate varchar(25),SaleNo varchar(25),SalePart varchar(50),SalePrice varchar(25),SaleTotal Double,IntDate varchar(25),IntEarned Double,IntAccrued Double,IntTax Double,IntTotal Double);";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE Society (SocCode Integer NOT NULL PRIMARY KEY NONCLUSTERED,SocName varchar(80),SocAdd varchar(255),RegNo varchar(80),RegDate varchar(255),ShCapital Double);";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection3.Close();
			}
			else
			{
				OleDbConnection oleDbConnection4 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM Member", oleDbConnection4);
				DataTable dataTable = new DataTable("Member");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView8.DataSource = dataTable;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int num = 0;
				int num2 = DataGridView8.ColumnCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView8.Columns[num3].HeaderText.ToString(), "DOA", false) == 0)
					{
						num = 1;
					}
					num3++;
				}
				if (num == 0)
				{
					string cmdText4 = "ALTER TABLE Member ADD COLUMN DOA TIMESTAMP,DOT TIMESTAMP,IsTransfer varchar(1),IsActive varchar(1),MemElecName varchar(255),Gender varchar(10),DOB TIMESTAMP,MemElecName1 varchar(255),MemElecName2 varchar(255),MemElecName3 varchar(255))";
					oleDbConnection4.Open();
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection4.Close();
				}
			}
			OleDbConnection oleDbConnection5 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection5);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			int num6 = 0;
			int num7 = 0;
			int num8 = DataGridView2.ColumnCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num5 = num8;
				if (num10 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num9].HeaderText.ToString(), "Remarks9", false) == 0)
				{
					num6 = 1;
				}
				num9++;
			}
			int num11 = DataGridView2.ColumnCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num5 = num11;
				if (num13 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num12].HeaderText.ToString(), "BillingFormat1", false) == 0)
				{
					num7 = 1;
				}
				num12++;
			}
			if (num6 == 1)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[68].Value)))
				{
					string cmdText5 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
					OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand5.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
				if (Operators.CompareString(DataGridView2.Rows[0].Cells[68].Value.ToString(), "", false) == 0)
				{
					string cmdText6 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand6.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
				{
					string cmdText7 = "update SocInfo Set BillingFormat1 = '0'";
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
			}
			else if (num7 == 1 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
			{
				string cmdText8 = "update SocInfo Set BillingFormat1 = '0'";
				OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText8, oleDbConnection5);
				oleDbConnection5.Open();
				oleDbCommand8.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM Society", selectConnection);
			DataTable dataTable3 = new DataTable("Society");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView4.DataSource = dataTable3;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			if (DataGridView4.RowCount <= 0)
			{
				selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				DataGridView2.Rows[0].Cells[18].Value = DataGridView2.Rows[0].Cells[18].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[0].Cells[2].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Replace("'", "''");
				string cmdText9 = "Insert Into Society (SocCode, SocName, SocAdd, RegNo, RegDate, ShCapital) values ('" + Constant.societycode.ToString() + "','" + text.ToString() + "','" + DataGridView2.Rows[0].Cells[18].Value.ToString() + "','" + DataGridView2.Rows[0].Cells[2].Value.ToString() + "','','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[17].Value))) + "')";
				OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText9, selectConnection);
				selectConnection.Open();
				oleDbCommand9.ExecuteNonQuery();
				selectConnection.Close();
			}
			Constant.SocCashBank = Conversions.ToLong(DataGridView2.Rows[0].Cells[3].Value);
			Constant.SocInterest = Conversions.ToLong(DataGridView2.Rows[0].Cells[4].Value);
			Constant.SocDebtor = Conversions.ToLong(DataGridView2.Rows[0].Cells[5].Value);
			Constant.SocCreditor = Conversions.ToLong(DataGridView2.Rows[0].Cells[6].Value);
			Constant.SocIntprio = DataGridView2.Rows[0].Cells[9].Value.ToString();
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			OleDbConnection oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			DataTable oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocDescRep", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE SocDescRep (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,AccId Long,ChqNo varchar(25),ChqDt varchar(20),BankName varchar(80),PartyName varchar(80),AccPart varchar(80),AccPart1 varchar(80),AccPart2 varchar(80),InstName varchar(20))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocAccountMain ORDER BY SocAccountMain.SocAccountMainId", oleDbConnection6);
				DataTable dataTable4 = new DataTable("SocAccountMain");
				oleDbDataAdapter4.Fill(dataTable4);
				DataGridView5.DataSource = dataTable4;
				DataGridView5.ReadOnly = true;
				DataGridView5.RowHeadersVisible = false;
				DataGridView5.AllowUserToAddRows = false;
				int num14 = DataGridView5.RowCount - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num5 = num14;
					if (num16 > num5)
					{
						break;
					}
					cmdText10 = "Insert Into SocDescRep (AccId) values (" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num15].Cells[0].Value))) + ")";
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num15++;
				}
				OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocDescRep ORDER BY SocDescRep.AccId", oleDbConnection6);
				DataTable dataTable5 = new DataTable("SocAccountMain");
				oleDbDataAdapter5.Fill(dataTable5);
				DataGridView7.DataSource = dataTable5;
				DataGridView7.ReadOnly = true;
				DataGridView7.RowHeadersVisible = false;
				DataGridView7.AllowUserToAddRows = false;
				OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, SocTran.MainAccount, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.InstName FROM SocTran WHERE(((SocTran.MainAccount) = 'N') And ((SocTran.SocTranType) = 'MRct' Or (SocTran.SocTranType) = 'Pymt')) ORDER BY SocTran.SocAccountMainId, SocTran.SocTranType, SocTran.SocTranNo", oleDbConnection6);
				DataTable dataTable6 = new DataTable("SocTran");
				oleDbDataAdapter6.Fill(dataTable6);
				DataGridView6.DataSource = dataTable6;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int num17 = DataGridView6.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					int num5 = num17;
					if (num19 > num5)
					{
						break;
					}
					DataGridView6.Rows[num18].Cells[5].Value = DataGridView6.Rows[num18].Cells[5].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[6].Value = DataGridView6.Rows[num18].Cells[6].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[7].Value = DataGridView6.Rows[num18].Cells[7].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[8].Value = DataGridView6.Rows[num18].Cells[8].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[9].Value = DataGridView6.Rows[num18].Cells[9].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[10].Value = DataGridView6.Rows[num18].Cells[10].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[11].Value = DataGridView6.Rows[num18].Cells[11].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[12].Value = DataGridView6.Rows[num18].Cells[12].Value.ToString().Replace("'", "''");
					num18++;
				}
				int num20 = DataGridView7.RowCount - 1;
				int num21 = 0;
				while (true)
				{
					int num22 = num21;
					int num5 = num20;
					if (num22 > num5)
					{
						break;
					}
					int num23 = DataGridView6.RowCount - 1;
					int num24 = 0;
					while (true)
					{
						int num25 = num24;
						num5 = num23;
						if (num25 > num5)
						{
							break;
						}
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[1].Value)) == Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[0].Value)))
						{
							string cmdText11 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocDescRep set ChqNo = '", DataGridView6.Rows[num24].Cells[5].Value), (object)"',"), (object)"ChqDt = '"), DataGridView6.Rows[num24].Cells[6].Value), (object)"',"), (object)"BankName = '"), DataGridView6.Rows[num24].Cells[7].Value), (object)"',"), (object)"PartyName = '"), DataGridView6.Rows[num24].Cells[8].Value), (object)"',"), (object)"AccPart = '"), DataGridView6.Rows[num24].Cells[9].Value), (object)"',"), (object)"AccPart1 = '"), DataGridView6.Rows[num24].Cells[10].Value), (object)"',"), (object)"AccPart2 = '"), DataGridView6.Rows[num24].Cells[11].Value), (object)"',"), (object)"InstName = '"), DataGridView6.Rows[num24].Cells[12].Value), (object)"'"), (object)" where AccId ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[1].Value))), (object)""));
							oleDbCommand10 = new OleDbCommand(cmdText11, oleDbConnection6);
							oleDbConnection6.Open();
							oleDbCommand10.ExecuteNonQuery();
							oleDbConnection6.Close();
						}
						num24++;
					}
					num21++;
				}
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "RecRek", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE RecRek (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,Remarks1 varchar(255),Remarks2 varchar(255),Remarks3 varchar(255),Remarks4 varchar(255),Remarks5 varchar(255),Remarks6 varchar(255),Remarks7 varchar(255),Remarks8 varchar(255),Remarks9 varchar(255),Remarks10 varchar(255),Remarks11 varchar(255),Remarks12 varchar(255),Remarks1Bold BIT NULL,Remarks2Bold BIT NULL,Remarks3Bold BIT NULL,Remarks4Bold BIT NULL,Remarks5Bold BIT NULL,Remarks6Bold BIT NULL,Remarks7Bold BIT NULL,Remarks8Bold BIT NULL,Remarks9Bold BIT NULL,Remarks10Bold BIT NULL,Remarks11Bold BIT NULL,Remarks12Bold BIT NULL)";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				cmdText10 = "Insert Into RecRek (Remarks1, Remarks2, Remarks3, Remarks4, Remarks5, Remarks6, Remarks7, Remarks8, Remarks9, Remarks10, Remarks11, Remarks12, Remarks1Bold, Remarks2Bold, Remarks3Bold, Remarks4Bold, Remarks5Bold, Remarks6Bold, Remarks7Bold, Remarks8Bold, Remarks9Bold, Remarks10Bold, Remarks11Bold, Remarks12Bold) values ('', '', '', '', '', '', '', '', '', '', '', '', False, False, False, False, False, False, False, False, False, False, False, False) ";
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
			}
			OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection5);
			DataTable dataTable7 = new DataTable("SocMember");
			oleDbDataAdapter7.Fill(dataTable7);
			DataGridView9.DataSource = dataTable7;
			DataGridView9.ReadOnly = true;
			DataGridView9.RowHeadersVisible = false;
			DataGridView9.AllowUserToAddRows = false;
			int num26 = 0;
			int num27 = DataGridView9.ColumnCount - 1;
			int num28 = 0;
			while (true)
			{
				int num29 = num28;
				int num5 = num27;
				if (num29 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView9.Columns[num28].HeaderText.ToString(), "MemMobile1", false) == 0)
				{
					num26 = 1;
				}
				num28++;
			}
			if (num26 == 0)
			{
				string cmdText12 = "ALTER TABLE SocMember ADD COLUMN MemMobile1 varchar(25),MemMobile2 varchar(25),MemEmail1 varchar(40),MemEmail2 varchar(40))";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText12, oleDbConnection5);
				oleDbCommand11.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			if (num6 == 0)
			{
				Interaction.MsgBox((object)("Please take Backup of '" + (Constant.socDataPath + Constant.SocDataFileWOPassword).ToString().ToUpper() + "' and use rebuild facility"), (MsgBoxStyle)0, (object)null);
				MyProject.Forms.frmRebuild.ShowDialog();
				MyProject.Forms.frmRebuild = null;
				MyProject.Forms.frmMenu.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "RctBif", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE RctBif (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Tran_Type varchar(10),Tran_No Long,Tran_Date TIMESTAMP,BAmt1 Double,BAmt2 Double,BAmt3 Double,BAmt4 Double,BAmt5 Double,BAmt6 Double,BAmt7 Double,BAmt8 Double,BAmt9 Double,BAmt10 Double,BAmt11 Double,BAmt12 Double,BAmt13 Double,BAmt14 Double,BAmt15 Double,BAmt16 Double,BAmt17 Double,BAmt18 Double,BAmt19 Double,BAmt20 Double,BAmt21 Double,BAmt22 Double,BTotal Double,IsAllocate Long)";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				int num30 = DataGridView9.RowCount - 1;
				int num31 = 0;
				while (true)
				{
					int num32 = num31;
					int num5 = num30;
					if (num32 > num5)
					{
						break;
					}
					cmdText10 = "Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[1].Value))) + "','(Opening)', '0', '" + Conversions.ToString(Constant.socFYSTART) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[23].Value)), 2)) + "', '0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[24].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[23].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[24].Value)), 2)) + "', '0') ";
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num31++;
				}
				oleDbDataAdapter7 = new OleDbDataAdapter("SELECT * FROM SocMemberLedger", oleDbConnection5);
				dataTable7 = new DataTable("SocMember");
				oleDbDataAdapter7.Fill(dataTable7);
				DataGridView10.DataSource = dataTable7;
				DataGridView10.ReadOnly = true;
				DataGridView10.RowHeadersVisible = false;
				DataGridView10.AllowUserToAddRows = false;
				int num33 = DataGridView10.RowCount - 1;
				int num34 = 0;
				while (true)
				{
					int num35 = num34;
					int num5 = num33;
					if (num35 > num5)
					{
						break;
					}
					cmdText10 = ((!((Operators.CompareString(DataGridView10.Rows[num34].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView10.Rows[num34].Cells[6].Value.ToString(), "MAdj", false) == 0))) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[1].Value))), "',"), "'"), DataGridView10.Rows[num34].Cells[6].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[7].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[5].Value), (object)"',"), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[22].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[23].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[24].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[25].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[26].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[27].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[28].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[29].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[30].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[31].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[32].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[33].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[34].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[35].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[36].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[37].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[38].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[39].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[40].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[41].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[42].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'0')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[1].Value))), "',"), "'"), DataGridView10.Rows[num34].Cells[6].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[7].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[5].Value), (object)"',"), (object)"'"), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)), 2)), (object)"', "), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'"), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(0.0 - (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value))), 2)), (object)"', "), (object)"'0')")));
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num34++;
				}
			}
			OleDbDataAdapter oleDbDataAdapter8 = new OleDbDataAdapter("SELECT * FROM SocBillSetting", oleDbConnection5);
			DataTable dataTable8 = new DataTable("SocBillSetting");
			oleDbDataAdapter8.Fill(dataTable8);
			DataGridView11.DataSource = dataTable8;
			DataGridView11.ReadOnly = true;
			DataGridView11.RowHeadersVisible = false;
			DataGridView11.AllowUserToAddRows = false;
			int num36 = 0;
			int num37 = DataGridView11.ColumnCount - 1;
			int num38 = 0;
			while (true)
			{
				int num39 = num38;
				int num5 = num37;
				if (num39 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView11.Columns[num38].HeaderText.ToString(), "IsGST", false) == 0)
				{
					num36 = 1;
				}
				num38++;
			}
			string cmdText13;
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocBillSetting ADD COLUMN IsGST BIT NULL,GSTRate Double,GSTRoundedupto Long,GSTRate0 Double,GSTRoundedupto0 Long,IsGSTLimit BIT NULL";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocBillSetting set IsGST = False,GSTRate = '0',GSTRoundedupto = '0',GSTRate0 = '0',GSTRoundedupto0 = '0',IsGSTLimit = False";
				oleDbConnection5.Open();
				oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "ALTER TABLE SocInfo ADD COLUMN IsGSTINT BIT NULL,INTGSTRate Double,INTGSTRoundedupto Long,IsGSTsameallaccount BIT NULL,GSTRateallaccount Double,GSTRoundedupto Long,DefaGST Long,DefaGST0 Long,INTGSTRate0 Long,INTGSTRoundedupto0 Long,GSTRateallaccount0 Long,GSTRoundedupto0 Long,GstExamptLimit Double,IsGSTINTGSTLimit BIT NULL";
				oleDbConnection5.Open();
				oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set IsGSTINT = False,INTGSTRate = '0',INTGSTRoundedupto = '0',IsGSTsameallaccount = False,GSTRateallaccount = '0',GSTRoundedupto = '0',DefaGST = '0',DefaGST0 = '0',INTGSTRate0 = '0',INTGSTRoundedupto0 = '0',GSTRateallaccount0 = '0',GSTRoundedupto0  = '0',GstExamptLimit = '0',IsGSTINTGSTLimit = False";
				oleDbConnection5.Open();
				oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			num36 = 0;
			oleDbDataAdapter8 = new OleDbDataAdapter("SELECT * FROM SocBillMaster", oleDbConnection5);
			dataTable8 = new DataTable("SocBillMaster");
			oleDbDataAdapter8.Fill(dataTable8);
			DataGridView17.DataSource = dataTable8;
			DataGridView17.ReadOnly = true;
			DataGridView17.RowHeadersVisible = false;
			DataGridView17.AllowUserToAddRows = false;
			int num40 = DataGridView17.ColumnCount - 1;
			int num41 = 0;
			while (true)
			{
				int num42 = num41;
				int num5 = num40;
				if (num42 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView17.Columns[num41].HeaderText.ToString(), "BMasterNo", false) == 0)
				{
					num36 = 1;
				}
				num41++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocBillMaster ADD COLUMN BMasterNo varchar(10)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocBillMaster set BMasterNo = 'MB01'";
				oleDbConnection5.Open();
				oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Bill','Bill','MB01', 'M')";
				oleDbConnection5.Open();
				oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set DefaRecPrintRemark = 'No'";
				oleDbConnection5.Open();
				oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set DefaRecPrintBillSign = 'No'";
				oleDbConnection5.Open();
				oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "Booksofaccount", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE Booksofaccount (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,ReportName varchar(40),Title1 varchar(80),Title2 varchar(80),Title3 varchar(80),Opt1 varchar(40),Opt2 varchar(40),Opt3 varchar(40),Opt4 varchar(40),Opt5 varchar(40),Opt6 varchar(40),Opt7 varchar(40),Opt8 varchar(40),Opt9 varchar(40),Opt10 varchar(40),Opt11 varchar(40),Opt12 varchar(40),Opt13 varchar(40),Opt14 varchar(40),Opt15 varchar(40),Opt16 varchar(40),Opt17 varchar(40),Opt18 varchar(40),Opt19 varchar(40),Opt20 varchar(40))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "DeleteFolder", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE DeleteFolder (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,FolderName varchar(40),Opt1 varchar(10),Opt2 varchar(10))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				cmdText10 = "Insert Into DeleteFolder (SrNo, FolderName, Opt1, Opt2) values ('1','pdfemail','False', '')";
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				cmdText10 = "Insert Into DeleteFolder (SrNo, FolderName, Opt1, Opt2) values ('2','pdfBillFile','False', '')";
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				cmdText10 = "Insert Into DeleteFolder (SrNo, FolderName, Opt1, Opt2) values ('3','pdfReceiptFile','False', '')";
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "VendorDetail", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE VendorDetail (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,VendorName varchar(150),VendorAdd varchar(255),VendorContact varchar(100),VendorEmail varchar(100),ContractPeriod varchar(100),ContractAmount Double,ContractDetails varchar(255),VendorPAN varchar(12),VendorTAN varchar(12),VendorGSTIN varchar(15),REMARK1 varchar(255),REMARK2 varchar(255))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				OleDbDataAdapter oleDbDataAdapter9 = new OleDbDataAdapter("SELECT First(SocTran.PartyName) AS [PartyName Field], Count(SocTran.PartyName) AS NumberOfDups FROM SocTran WHERE ((SocTran.MainAccount='Y') AND (SocTran.SocTranType='Pymt' Or SocTran.SocTranType='Rcpt' Or SocTran.SocTranType='Jrnl' Or SocTran.SocTranType='Ctra')) GROUP BY SocTran.PartyName HAVING(((Count(SocTran.PartyName)) >= 1)) ORDER BY SocTran.PartyName", oleDbConnection5);
				DataTable dataTable9 = new DataTable("SocTran");
				oleDbDataAdapter9.Fill(dataTable9);
				DataGridView18.DataSource = dataTable9;
				DataGridView18.ReadOnly = true;
				DataGridView18.RowHeadersVisible = false;
				DataGridView18.AllowUserToAddRows = false;
				cmdText10 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('0','','','','','','0','','','','','','')";
				oleDbConnection5.Open();
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection5);
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection5.Close();
				int num43 = DataGridView18.RowCount - 1;
				int num44 = 0;
				while (true)
				{
					int num45 = num44;
					int num5 = num43;
					if (num45 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView18.Rows[num44].Cells[0].Value.ToString(), "", false) != 0)
					{
						DataGridView18.Rows[num44].Cells[0].Value = DataGridView18.Rows[num44].Cells[0].Value.ToString().Replace("'", "''");
						cmdText10 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('" + Conversions.ToString(Conversion.Val(num44.ToString()) + 1.0) + " ','" + DataGridView18.Rows[num44].Cells[0].Value.ToString() + " ','','','','','0','','','','','','')";
						oleDbConnection5.Open();
						oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection5);
						oleDbCommand10.ExecuteNonQuery();
						oleDbConnection5.Close();
					}
					num44++;
				}
			}
			num36 = 0;
			int num46 = DataGridView2.ColumnCount - 1;
			int num47 = 0;
			while (true)
			{
				int num48 = num47;
				int num5 = num46;
				if (num48 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num47].HeaderText.ToString(), "Socmarname", false) == 0)
				{
					num36 = 1;
				}
				num47++;
			}
			OleDbCommand oleDbCommand14 = new OleDbCommand();
			cmdText13 = "update SocInfo set SocName = '" + text.Trim() + "'";
			oleDbConnection5.Open();
			oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
			oleDbCommand14.ExecuteNonQuery();
			oleDbConnection5.Close();
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocInfo ADD COLUMN Socmarname varchar(150)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set Socmarname = SocInfo.SocName";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			OleDbDataAdapter oleDbDataAdapter10 = new OleDbDataAdapter("SELECT * FROM SocGroup", oleDbConnection5);
			DataTable dataTable10 = new DataTable("SocGroup");
			oleDbDataAdapter10.Fill(dataTable10);
			DataGridView14.DataSource = dataTable10;
			DataGridView14.ReadOnly = true;
			DataGridView14.RowHeadersVisible = false;
			DataGridView14.AllowUserToAddRows = false;
			num36 = 0;
			int num49 = DataGridView14.ColumnCount - 1;
			int num50 = 0;
			while (true)
			{
				int num51 = num50;
				int num5 = num49;
				if (num51 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num50].HeaderText.ToString(), "Grpmarname", false) == 0)
				{
					num36 = 1;
				}
				num50++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocGroup ADD COLUMN Grpmarname varchar(80)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand16 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand16.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocGroup set Grpmarname = SocGroup.GrpName";
				oleDbConnection5.Open();
				oleDbCommand16 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand16.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			num36 = 0;
			int num52 = DataGridView14.ColumnCount - 1;
			int num53 = 0;
			while (true)
			{
				int num54 = num53;
				int num5 = num52;
				if (num54 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num53].HeaderText.ToString(), "Grpsubtotal", false) == 0)
				{
					num36 = 1;
				}
				num53++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocGroup ADD COLUMN Grpsubtotal varchar(10)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand17 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand17.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocGroup set Grpsubtotal = 'False'";
				oleDbConnection5.Open();
				oleDbCommand17 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand17.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			OleDbDataAdapter oleDbDataAdapter11 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection5);
			DataTable dataTable11 = new DataTable("SocMember");
			oleDbDataAdapter11.Fill(dataTable11);
			DataGridView15.DataSource = dataTable11;
			DataGridView15.ReadOnly = true;
			DataGridView15.RowHeadersVisible = false;
			DataGridView15.AllowUserToAddRows = false;
			num36 = 0;
			int num55 = DataGridView15.ColumnCount - 1;
			int num56 = 0;
			while (true)
			{
				int num57 = num56;
				int num5 = num55;
				if (num57 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView15.Columns[num56].HeaderText.ToString(), "memmarn1", false) == 0)
				{
					num36 = 1;
				}
				num56++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocMember ADD COLUMN memmarn1 varchar(80),memmarn2 varchar(80),memmarn3 varchar(80),memmarn4 varchar(80)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand18 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand18.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocMember set memmarn1 = SocMember.MemName,memmarn2 = SocMember.MemName1,memmarn3 = SocMember.MemName2,memmarn4 = SocMember.MemName3";
				oleDbConnection5.Open();
				oleDbCommand18 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand18.ExecuteNonQuery();
				oleDbConnection5.Close();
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
			ShowFDR();
			if (Operators.CompareString(Constant.Clientcode, "00000", false) != 0)
			{
				MyProject.Forms.frmAboutUsMenu.MdiParent = MyProject.Forms.frmMenu;
				MyProject.Forms.frmAboutUsMenu.Show();
			}
			GetMenuOnOff();
			Close();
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

	public DataSet MasterAcclogadd()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccount.SocAccId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal, SocAccount.Pr_Bal FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocAccountMain.SocAccountType) = 1)) ORDER BY SocAccountMain.SocAccountMainId", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView16.DataSource = dataTable;
		DataGridView16.ReadOnly = true;
		DataGridView16.RowHeadersVisible = false;
		DataGridView16.AllowUserToAddRows = false;
		checked
		{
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
					string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into SocTranLog (Ldate, LUser, LUserType, LUserLevel, AccId, AccType, AccCode, AccName, TranType, TranSubType, TranNo, TranDate, TranAmount, TranAAD, TranAlterRem, TranAlterRem1, TranAuditAlterRek) values ('" + DateAndTime.Now.ToString(), "' ,'"), ""), Constant.loginUser), "','"), ""), Constant.loginStatus), "','"), ""), Constant.loginLevel), "','"), ""), DataGridView16.Rows[num2].Cells[0].Value), (object)"','"), (object)""), DataGridView16.Rows[num2].Cells[1].Value), (object)"','"), (object)""), DataGridView16.Rows[num2].Cells[3].Value), (object)"','"), (object)""), DataGridView16.Rows[num2].Cells[4].Value), (object)"','"), (object)"Open','"), (object)"OAcc','"), (object)"0','"), (object)""), (object)Constant.socFYSTART.Date.ToString()), (object)"' ,'"), (object)""), DataGridView16.Rows[num2].Cells[5].Value), (object)"','"), (object)"Add','"), (object)"','"), (object)"','"), (object)"')"));
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					num2++;
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MasterMemlogadd()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocMember.SocMemId, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocAccountMain.SocAccountType) = 2)) ORDER BY SocAccountMain.SocAccountMainId", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView16.DataSource = dataTable;
		DataGridView16.ReadOnly = true;
		DataGridView16.RowHeadersVisible = false;
		DataGridView16.AllowUserToAddRows = false;
		checked
		{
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
					string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into SocTranLog (Ldate, LUser, LUserType, LUserLevel, AccId, AccType, AccCode, AccName, TranType, TranSubType, TranNo, TranDate, TranAmount, TranAAD, TranAlterRem, TranAlterRem1, TranAuditAlterRek) values ('" + DateAndTime.Now.ToString(), "' ,'"), ""), Constant.loginUser), "','"), ""), Constant.loginStatus), "','"), ""), Constant.loginLevel), "','"), ""), DataGridView16.Rows[num2].Cells[0].Value), (object)"','"), (object)""), DataGridView16.Rows[num2].Cells[1].Value), (object)"','"), (object)""), DataGridView16.Rows[num2].Cells[3].Value), (object)"','"), (object)""), DataGridView16.Rows[num2].Cells[4].Value), (object)"','"), (object)"Open','"), (object)"OMem','"), (object)"0','"), (object)""), (object)Constant.socFYSTART.Date.ToString()), (object)"' ,'"), (object)""), (object)(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView16.Rows[num2].Cells[5].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView16.Rows[num2].Cells[5].Value)), 2))), (object)"','"), (object)"Add','"), (object)"','"), (object)"','"), (object)"')"));
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					num2++;
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		frmSocietyDetail frmSocietyDetail2 = new frmSocietyDetail();
		frmSocietyDetail2.Text = " New Society Creation ";
		frmSocietyDetail2.btnSave.Text = "&Save";
		frmSocietyDetail2.ShowDialog();
		frmSocietyDetail2 = null;
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		frmSocietyDetail frmSocietyDetail2 = new frmSocietyDetail();
		frmSocietyDetail2.Text = " New Society Update ";
		frmSocietyDetail2.btnSave.Text = "&Update";
		frmSocietyDetail2.ShowDialog();
		frmSocietyDetail2 = null;
		GetFillGrid();
	}

	private void btnSocietyDelete_Click(object sender, EventArgs e)
	{
		string text = "MSC";
		MyProject.Forms.SocietyDeleteDialog.OK_Button.Text = "&Delete";
		MyProject.Forms.SocietyDeleteDialog.ShowDialog();
		if ((Conversions.ToDouble(MyProject.Forms.SocietyDeleteDialog.lblResult.Text) == 1.0) & (Operators.CompareString(MyProject.Forms.SocietyDeleteDialog.txtDeletePassword.Text, "MSC", false) == 0))
		{
			Constant.societyId = DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
			Constant.societycode = DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
			Constant.societyname = DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
			Constant.socFYSTART = Conversions.ToDate(DataGridView1.CurrentRow.Cells[3].Value);
			Constant.socFYEND = Conversions.ToDate(DataGridView1.CurrentRow.Cells[4].Value);
			Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb";
			string text2 = "\\Delete" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb";
			if (File.Exists(Constant.socDataPath + Constant.SocDataFile))
			{
				File.Copy(Constant.socDataPath + Constant.SocDataFile, Constant.socDataPath + text2, overwrite: true);
				File.Delete(Constant.socDataPath + Constant.SocDataFile);
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocietyInfo set IsDeleted = true where Id =", DataGridView1.CurrentRow.Cells[0].Value), (object)""));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			GetFillGrid();
		}
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_1b7a: Unknown result type (might be due to invalid IL or missing references)
		Constant.societyId = DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
		Constant.societycode = DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
		Constant.societyname = DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
		string text = Constant.societyname.ToString();
		text = text.ToString().Replace("'", "''");
		Constant.socFYSTART = Conversions.ToDate(DataGridView1.CurrentRow.Cells[3].Value);
		Constant.socFYEND = Conversions.ToDate(DataGridView1.CurrentRow.Cells[4].Value);
		Constant.RecBifurcation = Conversions.ToString(DataGridView1.CurrentRow.Cells[7].Value);
		Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocOtherMaster = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocStatMaster = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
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
		string text2 = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb";
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text2))
		{
			Catalog catalog = new CatalogClass();
			try
			{
				catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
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
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			oleDbConnection.Open();
			string cmdText = "CREATE TABLE vendor (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,vendor_code varchar(25),vendor_name varchar(150),Address varchar(255),Contact_no varchar(100),email varchar(100),Period varchar(100),Contract_Details varchar(255),Amount Double,Payment_detail varchar(150),PAN_No varchar(25),TAN_No varchar(25),S_TAX_No varchar(25),VAT_No varchar(25),P_T_No varchar(25),Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE servant (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,servant_code varchar(25),servant_name varchar(150),flat_code varchar(150),owner_name varchar(150),Address varchar(255),Native_Address varchar(255),Contact_no varchar(100),PAN_No varchar(25),referby varchar(100),old_work_add varchar(255),photo_Loc varchar(255),Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE fixedDeposit (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,fdrsrno Double,fdrNo varchar(25),recNo varchar(25),face_date TIMESTAMP,fdr_amount Double,mature_date TIMESTAMP,mature_amount Double,ROI Double,earmarked varchar(100),bankName varchar(100),fdr_status varchar(25),fdr_status1 varchar(25),fdr_showreminder varchar(25),accrued_int Double,earned_int Double,Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		else
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			oleDbConnection2.Open();
			DataTable oleDbSchemaTable = oleDbConnection2.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocCommittee", "TABLE" });
			oleDbConnection2.Close();
			if (oleDbSchemaTable.Rows.Count <= 0)
			{
				string cmdText2 = "CREATE TABLE SocCommittee (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,C_MemberName varchar(160),C_MemberDesignation varchar(25),C_FlatNo varchar(25),C_ContactNo varchar(80),C_EmailId varchar(80),C_Period varchar(80),C_Address varchar(255),C_Remark varchar(255))";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection2.Close();
			}
		}
		text2 = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb";
		checked
		{
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text2))
			{
				Catalog catalog2 = new CatalogClass();
				try
				{
					catalog2.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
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
					catalog2 = null;
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				oleDbConnection3.Open();
				string cmdText3 = "CREATE TABLE Member (MemID Integer NOT NULL PRIMARY KEY NONCLUSTERED,MemRegn varchar(80),MemName varchar(255),MemName1 varchar(255),MemName2 varchar(255),MemName3 varchar(255),Raddress varchar(255),Paddress varchar(255),FlatNo varchar(25),CostofFlat varchar(25),Constcost varchar(25),SFCont varchar(25),DOA TIMESTAMP,DOT TIMESTAMP,IsTransfer varchar(1),IsActive varchar(1),MemElecName varchar(255),Gender varchar(10),DOB TIMESTAMP,MemElecName1 varchar(255),MemElecName2 varchar(255),MemElecName3 varchar(255))";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE JReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Jsrno Long,Mclass varchar(40));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE IReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Isrno Long,DTENTPAY varchar(25),ENTAMT varchar(25),OCCUPATION varchar(80),Age varchar(25),DOC varchar(25),CReason varchar(255),remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE NReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Nsrno Long,NDOR varchar(25),NName varchar(255),Naddress varchar(255),Nage varchar(25),NDOP varchar(25),NDOC varchar(25),NDOE varchar(25),NPART varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE PReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Psrno Long,surveyno varchar(40),citySurveno varchar(40),Tenure varchar(40),rentpaidyear varchar(25),Annualgrrent varchar(25),DisNo varchar(25),DisFloor varchar(25),Occupancy varchar(40),TitalOccupancy varchar(40),AnnualRent varchar(25),costbldg varchar(25),costsize varchar(25),DOC varchar(25),DOM varchar(25),Remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE SFLed (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,SFDate varchar(25),Costofflat varchar(25),Constcost varchar(25),contamt Double,SFno varchar(25),Cont Double,SFTotal Double,CDOI varchar(25),CSRNO varchar(25),Camount Double,Remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE SReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Ssrno Long,Scertno varchar(25),SDOI varchar(25),Sharefrom Long,Shareto Long,Sdop varchar(25),Samount Double,Sharetrf varchar(25),samountbal Double,srnotrf Long,spart varchar(255),sdot varchar(25));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE InvReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,InvSrno Long,PurDate varchar(25),PurNo varchar(25),PurPart varchar(50),PurPrice varchar(25),PurTotal Double,SaleDate varchar(25),SaleNo varchar(25),SalePart varchar(50),SalePrice varchar(25),SaleTotal Double,IntDate varchar(25),IntEarned Double,IntAccrued Double,IntTax Double,IntTotal Double);";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE Society (SocCode Integer NOT NULL PRIMARY KEY NONCLUSTERED,SocName varchar(80),SocAdd varchar(255),RegNo varchar(80),RegDate varchar(255),ShCapital Double);";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection3.Close();
			}
			else
			{
				OleDbConnection oleDbConnection4 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM Member", oleDbConnection4);
				DataTable dataTable = new DataTable("Member");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView8.DataSource = dataTable;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int num = 0;
				int num2 = DataGridView8.ColumnCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView8.Columns[num3].HeaderText.ToString(), "DOA", false) == 0)
					{
						num = 1;
					}
					num3++;
				}
				if (num == 0)
				{
					string cmdText4 = "ALTER TABLE Member ADD COLUMN DOA TIMESTAMP,DOT TIMESTAMP,IsTransfer varchar(1),IsActive varchar(1),MemElecName varchar(255),Gender varchar(10),DOB TIMESTAMP,MemElecName1 varchar(255),MemElecName2 varchar(255),MemElecName3 varchar(255))";
					oleDbConnection4.Open();
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection4.Close();
				}
			}
			OleDbConnection oleDbConnection5 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection5);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			int num6 = 0;
			int num7 = 0;
			int num8 = DataGridView2.ColumnCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num5 = num8;
				if (num10 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num9].HeaderText.ToString(), "Remarks9", false) == 0)
				{
					num6 = 1;
				}
				num9++;
			}
			int num11 = DataGridView2.ColumnCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num5 = num11;
				if (num13 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num12].HeaderText.ToString(), "BillingFormat1", false) == 0)
				{
					num7 = 1;
				}
				num12++;
			}
			if (num6 == 1)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[68].Value)))
				{
					string cmdText5 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
					OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand5.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
				if (Operators.CompareString(DataGridView2.Rows[0].Cells[68].Value.ToString(), "", false) == 0)
				{
					string cmdText6 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand6.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
				{
					string cmdText7 = "update SocInfo Set BillingFormat1 = '0'";
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
			}
			else if (num7 == 1 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
			{
				string cmdText8 = "update SocInfo Set BillingFormat1 = '0'";
				OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText8, oleDbConnection5);
				oleDbConnection5.Open();
				oleDbCommand8.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM Society", selectConnection);
			DataTable dataTable3 = new DataTable("Society");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView4.DataSource = dataTable3;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			if (DataGridView4.RowCount <= 0)
			{
				selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				DataGridView2.Rows[0].Cells[18].Value = DataGridView2.Rows[0].Cells[18].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[0].Cells[2].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Replace("'", "''");
				string cmdText9 = "Insert Into Society (SocCode, SocName, SocAdd, RegNo, RegDate, ShCapital) values ('" + Constant.societycode.ToString() + "','" + text.ToString() + "','" + DataGridView2.Rows[0].Cells[18].Value.ToString() + "','" + DataGridView2.Rows[0].Cells[2].Value.ToString() + "','','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[17].Value))) + "')";
				OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText9, selectConnection);
				selectConnection.Open();
				oleDbCommand9.ExecuteNonQuery();
				selectConnection.Close();
			}
			Constant.SocCashBank = Conversions.ToLong(DataGridView2.Rows[0].Cells[3].Value);
			Constant.SocInterest = Conversions.ToLong(DataGridView2.Rows[0].Cells[4].Value);
			Constant.SocDebtor = Conversions.ToLong(DataGridView2.Rows[0].Cells[5].Value);
			Constant.SocCreditor = Conversions.ToLong(DataGridView2.Rows[0].Cells[6].Value);
			Constant.SocIntprio = DataGridView2.Rows[0].Cells[9].Value.ToString();
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			OleDbConnection oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			DataTable oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocDescRep", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE SocDescRep (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,AccId Long,ChqNo varchar(25),ChqDt varchar(20),BankName varchar(80),PartyName varchar(80),AccPart varchar(80),AccPart1 varchar(80),AccPart2 varchar(80),InstName varchar(20))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocAccountMain ORDER BY SocAccountMain.SocAccountMainId", oleDbConnection6);
				DataTable dataTable4 = new DataTable("SocAccountMain");
				oleDbDataAdapter4.Fill(dataTable4);
				DataGridView5.DataSource = dataTable4;
				DataGridView5.ReadOnly = true;
				DataGridView5.RowHeadersVisible = false;
				DataGridView5.AllowUserToAddRows = false;
				int num14 = DataGridView5.RowCount - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num5 = num14;
					if (num16 > num5)
					{
						break;
					}
					cmdText10 = "Insert Into SocDescRep (AccId) values (" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num15].Cells[0].Value))) + ")";
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num15++;
				}
				OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocDescRep ORDER BY SocDescRep.AccId", oleDbConnection6);
				DataTable dataTable5 = new DataTable("SocAccountMain");
				oleDbDataAdapter5.Fill(dataTable5);
				DataGridView7.DataSource = dataTable5;
				DataGridView7.ReadOnly = true;
				DataGridView7.RowHeadersVisible = false;
				DataGridView7.AllowUserToAddRows = false;
				OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, SocTran.MainAccount, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.InstName FROM SocTran WHERE(((SocTran.MainAccount) = 'N') And ((SocTran.SocTranType) = 'MRct' Or (SocTran.SocTranType) = 'Pymt')) ORDER BY SocTran.SocAccountMainId, SocTran.SocTranType, SocTran.SocTranNo", oleDbConnection6);
				DataTable dataTable6 = new DataTable("SocTran");
				oleDbDataAdapter6.Fill(dataTable6);
				DataGridView6.DataSource = dataTable6;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int num17 = DataGridView6.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					int num5 = num17;
					if (num19 > num5)
					{
						break;
					}
					DataGridView6.Rows[num18].Cells[6].Value = DataGridView6.Rows[num18].Cells[6].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[7].Value = DataGridView6.Rows[num18].Cells[7].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[8].Value = DataGridView6.Rows[num18].Cells[8].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[9].Value = DataGridView6.Rows[num18].Cells[9].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[10].Value = DataGridView6.Rows[num18].Cells[10].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[11].Value = DataGridView6.Rows[num18].Cells[11].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[12].Value = DataGridView6.Rows[num18].Cells[12].Value.ToString().Replace("'", "''");
					num18++;
				}
				int num20 = DataGridView7.RowCount - 1;
				int num21 = 0;
				while (true)
				{
					int num22 = num21;
					int num5 = num20;
					if (num22 > num5)
					{
						break;
					}
					int num23 = DataGridView6.RowCount - 1;
					int num24 = 0;
					while (true)
					{
						int num25 = num24;
						num5 = num23;
						if (num25 > num5)
						{
							break;
						}
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[1].Value)) == Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[0].Value)))
						{
							string cmdText11 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocDescRep set ChqNo = '", DataGridView6.Rows[num24].Cells[5].Value), (object)"',"), (object)"ChqDt = '"), DataGridView6.Rows[num24].Cells[6].Value), (object)"',"), (object)"BankName = '"), DataGridView6.Rows[num24].Cells[7].Value), (object)"',"), (object)"PartyName = '"), DataGridView6.Rows[num24].Cells[8].Value), (object)"',"), (object)"AccPart = '"), DataGridView6.Rows[num24].Cells[9].Value), (object)"',"), (object)"AccPart1 = '"), DataGridView6.Rows[num24].Cells[10].Value), (object)"',"), (object)"AccPart2 = '"), DataGridView6.Rows[num24].Cells[11].Value), (object)"',"), (object)"InstName = '"), DataGridView6.Rows[num24].Cells[12].Value), (object)"'"), (object)" where AccId ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[1].Value))), (object)""));
							oleDbCommand10 = new OleDbCommand(cmdText11, oleDbConnection6);
							oleDbConnection6.Open();
							oleDbCommand10.ExecuteNonQuery();
							oleDbConnection6.Close();
						}
						num24++;
					}
					num21++;
				}
			}
			OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection5);
			DataTable dataTable7 = new DataTable("SocMember");
			oleDbDataAdapter7.Fill(dataTable7);
			DataGridView9.DataSource = dataTable7;
			DataGridView9.ReadOnly = true;
			DataGridView9.RowHeadersVisible = false;
			DataGridView9.AllowUserToAddRows = false;
			int num26 = 0;
			int num27 = DataGridView9.ColumnCount - 1;
			int num28 = 0;
			while (true)
			{
				int num29 = num28;
				int num5 = num27;
				if (num29 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView9.Columns[num28].HeaderText.ToString(), "MemMobile1", false) == 0)
				{
					num26 = 1;
				}
				num28++;
			}
			if (num26 == 0)
			{
				string cmdText12 = "ALTER TABLE SocMember ADD COLUMN MemMobile1 varchar(25),MemMobile2 varchar(25),MemEmail1 varchar(40),MemEmail2 varchar(40))";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText12, oleDbConnection5);
				oleDbCommand11.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			if (num6 == 0)
			{
				Interaction.MsgBox((object)("Please take Backup of '" + (Constant.socDataPath + Constant.SocDataFileWOPassword).ToString().ToUpper() + "' and use rebuild facility"), (MsgBoxStyle)0, (object)null);
				MyProject.Forms.frmRebuild.ShowDialog();
				MyProject.Forms.frmRebuild = null;
				MyProject.Forms.frmMenu.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "RctBif", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE RctBif (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Tran_Type varchar(10),Tran_No Long,Tran_Date TIMESTAMP,BAmt1 Double,BAmt2 Double,BAmt3 Double,BAmt4 Double,BAmt5 Double,BAmt6 Double,BAmt7 Double,BAmt8 Double,BAmt9 Double,BAmt10 Double,BAmt11 Double,BAmt12 Double,BAmt13 Double,BAmt14 Double,BAmt15 Double,BAmt16 Double,BAmt17 Double,BAmt18 Double,BAmt19 Double,BAmt20 Double,BAmt21 Double,BAmt22 Double,BTotal Double,IsAllocate Long)";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				int num30 = DataGridView9.RowCount - 1;
				int num31 = 0;
				while (true)
				{
					int num32 = num31;
					int num5 = num30;
					if (num32 > num5)
					{
						break;
					}
					cmdText10 = "Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[1].Value))) + "','(Opening)', '0', '" + Conversions.ToString(Constant.socFYSTART) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[23].Value)), 2)) + "', '0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[24].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[23].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[24].Value)), 2)) + "', '0') ";
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num31++;
				}
				oleDbDataAdapter7 = new OleDbDataAdapter("SELECT * FROM SocMemberLedger", oleDbConnection5);
				dataTable7 = new DataTable("SocMember");
				oleDbDataAdapter7.Fill(dataTable7);
				DataGridView10.DataSource = dataTable7;
				DataGridView10.ReadOnly = true;
				DataGridView10.RowHeadersVisible = false;
				DataGridView10.AllowUserToAddRows = false;
				int num33 = DataGridView10.RowCount - 1;
				int num34 = 0;
				while (true)
				{
					int num35 = num34;
					int num5 = num33;
					if (num35 > num5)
					{
						break;
					}
					cmdText10 = ((!((Operators.CompareString(DataGridView10.Rows[num34].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView10.Rows[num34].Cells[6].Value.ToString(), "MAdj", false) == 0))) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[1].Value))), "',"), "'"), DataGridView10.Rows[num34].Cells[6].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[7].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[5].Value), (object)"',"), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[22].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[23].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[24].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[25].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[26].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[27].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[28].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[29].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[30].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[31].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[32].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[33].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[34].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[35].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[36].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[37].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[38].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[39].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[40].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[41].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[42].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'0')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[1].Value))), "',"), "'"), DataGridView10.Rows[num34].Cells[6].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[7].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[5].Value), (object)"',"), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)), 2)), (object)"', "), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'0')")));
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num34++;
				}
			}
			OleDbDataAdapter oleDbDataAdapter8 = new OleDbDataAdapter("SELECT * FROM SocBillSetting", oleDbConnection5);
			DataTable dataTable8 = new DataTable("SocBillSetting");
			oleDbDataAdapter8.Fill(dataTable8);
			DataGridView11.DataSource = dataTable8;
			DataGridView11.ReadOnly = true;
			DataGridView11.RowHeadersVisible = false;
			DataGridView11.AllowUserToAddRows = false;
			OleDbCommand oleDbCommand12 = new OleDbCommand();
			string cmdText13 = "update SocInfo set SocName = '" + text.Trim() + "'";
			oleDbConnection5.Open();
			oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
			oleDbCommand12.ExecuteNonQuery();
			oleDbConnection5.Close();
			int num36 = 0;
			int num37 = DataGridView11.ColumnCount - 1;
			int num38 = 0;
			while (true)
			{
				int num39 = num38;
				int num5 = num37;
				if (num39 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView11.Columns[num38].HeaderText.ToString(), "IsGST", false) == 0)
				{
					num36 = 1;
				}
				num38++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocBillSetting ADD COLUMN IsGST BIT NULL,GSTRate Double,GSTRoundedupto Long,GSTRate0 Double,GSTRoundedupto0 Long,IsGSTLimit BIT NULL";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocBillSetting set IsGST = False,GSTRate = '0',GSTRoundedupto = '0',GSTRate0 = '0',GSTRoundedupto0 = '0',IsGSTLimit = False";
				oleDbConnection5.Open();
				oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "ALTER TABLE SocInfo ADD COLUMN IsGSTINT BIT NULL,INTGSTRate Double,INTGSTRoundedupto Long,IsGSTsameallaccount BIT NULL,GSTRateallaccount Double,GSTRoundedupto Long,DefaGST Long,DefaGST0 Long,INTGSTRate0 Long,INTGSTRoundedupto0 Long,GSTRateallaccount0 Long,GSTRoundedupto0 Long,GstExamptLimit Double,IsGSTINTGSTLimit BIT NULL";
				oleDbConnection5.Open();
				oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set IsGSTINT = False,INTGSTRate = '0',INTGSTRoundedupto = '0',IsGSTsameallaccount = False,GSTRateallaccount = '0',GSTRoundedupto = '0',DefaGST = '0',DefaGST0 = '0',INTGSTRate0 = '0',INTGSTRoundedupto0 = '0',GSTRateallaccount0 = '0',GSTRoundedupto0  = '0',GstExamptLimit = '0',IsGSTINTGSTLimit = False";
				oleDbConnection5.Open();
				oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			num36 = 0;
			oleDbDataAdapter8 = new OleDbDataAdapter("SELECT * FROM SocBillMaster", oleDbConnection5);
			dataTable8 = new DataTable("SocBillMaster");
			oleDbDataAdapter8.Fill(dataTable8);
			DataGridView17.DataSource = dataTable8;
			DataGridView17.ReadOnly = true;
			DataGridView17.RowHeadersVisible = false;
			DataGridView17.AllowUserToAddRows = false;
			int num40 = DataGridView17.ColumnCount - 1;
			int num41 = 0;
			while (true)
			{
				int num42 = num41;
				int num5 = num40;
				if (num42 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView17.Columns[num41].HeaderText.ToString(), "BMasterNo", false) == 0)
				{
					num36 = 1;
				}
				num41++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocBillMaster ADD COLUMN BMasterNo varchar(10)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocBillMaster set BMasterNo = 'MB01'";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Bill','Bill','MB01', 'M')";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set DefaRecPrintRemark = 'No'";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set DefaRecPrintBillSign = 'No'";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "Booksofaccount", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE Booksofaccount (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,ReportName varchar(40),Title1 varchar(80),Title2 varchar(80),Title3 varchar(80),Opt1 varchar(40),Opt2 varchar(40),Opt3 varchar(40),Opt4 varchar(40),Opt5 varchar(40),Opt6 varchar(40),Opt7 varchar(40),Opt8 varchar(40),Opt9 varchar(40),Opt10 varchar(40),Opt11 varchar(40),Opt12 varchar(40),Opt13 varchar(40),Opt14 varchar(40),Opt15 varchar(40),Opt16 varchar(40),Opt17 varchar(40),Opt18 varchar(40),Opt19 varchar(40),Opt20 varchar(40))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "DeleteFolder", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE DeleteFolder (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,FolderName varchar(40),Opt1 varchar(10),Opt2 varchar(10))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				cmdText10 = "Insert Into DeleteFolder (SrNo, FolderName, Opt1, Opt2) values ('1','pdfemail','False', '')";
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				cmdText10 = "Insert Into DeleteFolder (SrNo, FolderName, Opt1, Opt2) values ('2','pdfBillFile','False', '')";
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				cmdText10 = "Insert Into DeleteFolder (SrNo, FolderName, Opt1, Opt2) values ('3','pdfReceiptFile','False', '')";
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "VendorDetail", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE VendorDetail (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,VendorName varchar(150),VendorAdd varchar(255),VendorContact varchar(100),VendorEmail varchar(100),ContractPeriod varchar(100),ContractAmount Double,ContractDetails varchar(255),VendorPAN varchar(12),VendorTAN varchar(12),VendorGSTIN varchar(15),REMARK1 varchar(255),REMARK2 varchar(255))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				OleDbDataAdapter oleDbDataAdapter9 = new OleDbDataAdapter("SELECT First(SocTran.PartyName) AS [PartyName Field], Count(SocTran.PartyName) AS NumberOfDups FROM SocTran WHERE ((SocTran.MainAccount='Y') AND (SocTran.SocTranType='Pymt' Or SocTran.SocTranType='Rcpt' Or SocTran.SocTranType='Jrnl' Or SocTran.SocTranType='Ctra')) GROUP BY SocTran.PartyName HAVING(((Count(SocTran.PartyName)) >= 1)) ORDER BY SocTran.PartyName", oleDbConnection5);
				DataTable dataTable9 = new DataTable("SocTran");
				oleDbDataAdapter9.Fill(dataTable9);
				DataGridView18.DataSource = dataTable9;
				DataGridView18.ReadOnly = true;
				DataGridView18.RowHeadersVisible = false;
				DataGridView18.AllowUserToAddRows = false;
				cmdText10 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('0','','','','','','0','','','','','','')";
				oleDbConnection5.Open();
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection5);
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection5.Close();
				int num43 = DataGridView18.RowCount - 1;
				int num44 = 0;
				while (true)
				{
					int num45 = num44;
					int num5 = num43;
					if (num45 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView18.Rows[num44].Cells[0].Value.ToString(), "", false) != 0)
					{
						DataGridView18.Rows[num44].Cells[0].Value = DataGridView18.Rows[num44].Cells[0].Value.ToString().Replace("'", "''");
						cmdText10 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('" + Conversions.ToString(Conversion.Val(num44.ToString()) + 1.0) + " ','" + DataGridView18.Rows[num44].Cells[0].Value.ToString() + " ','','','','','0','','','','','','')";
						oleDbConnection5.Open();
						oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection5);
						oleDbCommand10.ExecuteNonQuery();
						oleDbConnection5.Close();
					}
					num44++;
				}
			}
			num36 = 0;
			int num46 = DataGridView2.ColumnCount - 1;
			int num47 = 0;
			while (true)
			{
				int num48 = num47;
				int num5 = num46;
				if (num48 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num47].HeaderText.ToString(), "Socmarname", false) == 0)
				{
					num36 = 1;
				}
				num47++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocInfo ADD COLUMN Socmarname varchar(150)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set Socmarname = SocInfo.SocName";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "ALTER TABLE SocGroup ADD COLUMN Grpmarname varchar(80)";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocGroup set Grpmarname = SocGroup.GrpName";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "ALTER TABLE SocMember ADD COLUMN memmarn1 varchar(80),memmarn2 varchar(80),memmarn3 varchar(80),memmarn4 varchar(80)";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocMember set memmarn1 = SocMember.MemName,memmarn2 = SocMember.MemName1,memmarn3 = SocMember.MemName2,memmarn4 = SocMember.MemName3";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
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
			OleDbDataAdapter oleDbDataAdapter10 = new OleDbDataAdapter("SELECT * FROM SocGroup", oleDbConnection5);
			DataTable dataTable10 = new DataTable("SocGroup");
			oleDbDataAdapter10.Fill(dataTable10);
			DataGridView14.DataSource = dataTable10;
			DataGridView14.ReadOnly = true;
			DataGridView14.RowHeadersVisible = false;
			DataGridView14.AllowUserToAddRows = false;
			num36 = 0;
			int num49 = DataGridView14.ColumnCount - 1;
			int num50 = 0;
			while (true)
			{
				int num51 = num50;
				int num5 = num49;
				if (num51 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num50].HeaderText.ToString(), "Grpsubtotal", false) == 0)
				{
					num36 = 1;
				}
				num50++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocGroup ADD COLUMN Grpsubtotal varchar(10)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand16 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand16.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocGroup set Grpsubtotal = 'False'";
				oleDbConnection5.Open();
				oleDbCommand16 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand16.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			AddAuditLogTable();
			ShowFDR();
			if (Operators.CompareString(Constant.Clientcode, "00000", false) != 0)
			{
				MyProject.Forms.frmAboutUsMenu.MdiParent = MyProject.Forms.frmMenu;
				MyProject.Forms.frmAboutUsMenu.Show();
			}
			GetMenuOnOff();
			Close();
		}
	}

	public DataSet ShowFDR()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM fixedDeposit WHERE (((fixedDeposit.mature_date)<=Date()+15) AND ((fixedDeposit.fdr_showreminder)='Yes')) ORDER BY fixedDeposit.mature_date asc", selectConnection);
		DataTable dataTable = new DataTable("fixedDeposit");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		if (DataGridView3.RowCount > 0)
		{
			MyProject.Forms.frmFDRReminder.ShowDialog();
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_1baf: Unknown result type (might be due to invalid IL or missing references)
		if (e.KeyCode != System.Windows.Forms.Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		Constant.societyId = DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
		Constant.societycode = DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
		Constant.societyname = DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
		string text = Constant.societyname.ToString();
		text = text.ToString().Replace("'", "''");
		Constant.socFYSTART = Conversions.ToDate(DataGridView1.CurrentRow.Cells[3].Value);
		Constant.socFYEND = Conversions.ToDate(DataGridView1.CurrentRow.Cells[4].Value);
		Constant.RecBifurcation = Conversions.ToString(DataGridView1.CurrentRow.Cells[7].Value);
		Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocOtherMaster = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocStatMaster = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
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
		string text2 = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb";
		if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text2))
		{
			Catalog catalog = new CatalogClass();
			try
			{
				catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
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
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			oleDbConnection.Open();
			string cmdText = "CREATE TABLE vendor (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,vendor_code varchar(25),vendor_name varchar(150),Address varchar(255),Contact_no varchar(100),email varchar(100),Period varchar(100),Contract_Details varchar(255),Amount Double,Payment_detail varchar(150),PAN_No varchar(25),TAN_No varchar(25),S_TAX_No varchar(25),VAT_No varchar(25),P_T_No varchar(25),Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE servant (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,servant_code varchar(25),servant_name varchar(150),flat_code varchar(150),owner_name varchar(150),Address varchar(255),Native_Address varchar(255),Contact_no varchar(100),PAN_No varchar(25),referby varchar(100),old_work_add varchar(255),photo_Loc varchar(255),Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE fixedDeposit (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,fdrsrno Double,fdrNo varchar(25),recNo varchar(25),face_date TIMESTAMP,fdr_amount Double,mature_date TIMESTAMP,mature_amount Double,ROI Double,earmarked varchar(100),bankName varchar(100),fdr_status varchar(25),fdr_status1 varchar(25),fdr_showreminder varchar(25),accrued_int Double,earned_int Double,Remark1 varchar(255),Remark2 varchar(255),Remark3 varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "CREATE TABLE SocCommittee (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,C_MemberName varchar(160),C_MemberDesignation varchar(25),C_FlatNo varchar(25),C_ContactNo varchar(80),C_EmailId varchar(80),C_Period varchar(80),C_Address varchar(255),C_Remark varchar(255))";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		else
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_othermaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			oleDbConnection2.Open();
			DataTable oleDbSchemaTable = oleDbConnection2.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocCommittee", "TABLE" });
			oleDbConnection2.Close();
			if (oleDbSchemaTable.Rows.Count <= 0)
			{
				string cmdText2 = "CREATE TABLE SocCommittee (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,C_MemberName varchar(160),C_MemberDesignation varchar(25),C_FlatNo varchar(25),C_ContactNo varchar(80),C_EmailId varchar(80),C_Period varchar(80),C_Address varchar(255),C_Remark varchar(255))";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection2.Close();
			}
		}
		text2 = Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb";
		checked
		{
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text2))
			{
				Catalog catalog2 = new CatalogClass();
				try
				{
					catalog2.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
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
					catalog2 = null;
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				oleDbConnection3.Open();
				string cmdText3 = "CREATE TABLE Member (MemID Integer NOT NULL PRIMARY KEY NONCLUSTERED,MemRegn varchar(80),MemName varchar(255),MemName1 varchar(255),MemName2 varchar(255),MemName3 varchar(255),Raddress varchar(255),Paddress varchar(255),FlatNo varchar(25),CostofFlat varchar(25),Constcost varchar(25),SFCont varchar(25),DOA TIMESTAMP,DOT TIMESTAMP,IsTransfer varchar(1),IsActive varchar(1),MemElecName varchar(255),Gender varchar(10),DOB TIMESTAMP,MemElecName1 varchar(255),MemElecName2 varchar(255),MemElecName3 varchar(255))";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE JReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Jsrno Long,Mclass varchar(40));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE IReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Isrno Long,DTENTPAY varchar(25),ENTAMT varchar(25),OCCUPATION varchar(80),Age varchar(25),DOC varchar(25),CReason varchar(255),remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE NReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Nsrno Long,NDOR varchar(25),NName varchar(255),Naddress varchar(255),Nage varchar(25),NDOP varchar(25),NDOC varchar(25),NDOE varchar(25),NPART varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE PReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Psrno Long,surveyno varchar(40),citySurveno varchar(40),Tenure varchar(40),rentpaidyear varchar(25),Annualgrrent varchar(25),DisNo varchar(25),DisFloor varchar(25),Occupancy varchar(40),TitalOccupancy varchar(40),AnnualRent varchar(25),costbldg varchar(25),costsize varchar(25),DOC varchar(25),DOM varchar(25),Remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE SFLed (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,SFDate varchar(25),Costofflat varchar(25),Constcost varchar(25),contamt Double,SFno varchar(25),Cont Double,SFTotal Double,CDOI varchar(25),CSRNO varchar(25),Camount Double,Remark varchar(255));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE SReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Ssrno Long,Scertno varchar(25),SDOI varchar(25),Sharefrom Long,Shareto Long,Sdop varchar(25),Samount Double,Sharetrf varchar(25),samountbal Double,srnotrf Long,spart varchar(255),sdot varchar(25));";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE InvReg (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,InvSrno Long,PurDate varchar(25),PurNo varchar(25),PurPart varchar(50),PurPrice varchar(25),PurTotal Double,SaleDate varchar(25),SaleNo varchar(25),SalePart varchar(50),SalePrice varchar(25),SaleTotal Double,IntDate varchar(25),IntEarned Double,IntAccrued Double,IntTax Double,IntTotal Double);";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				cmdText3 = "CREATE TABLE Society (SocCode Integer NOT NULL PRIMARY KEY NONCLUSTERED,SocName varchar(80),SocAdd varchar(255),RegNo varchar(80),RegDate varchar(255),ShCapital Double);";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection3.Close();
			}
			else
			{
				OleDbConnection oleDbConnection4 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM Member", oleDbConnection4);
				DataTable dataTable = new DataTable("Member");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView8.DataSource = dataTable;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int num = 0;
				int num2 = DataGridView8.ColumnCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView8.Columns[num3].HeaderText.ToString(), "DOA", false) == 0)
					{
						num = 1;
					}
					num3++;
				}
				if (num == 0)
				{
					string cmdText4 = "ALTER TABLE Member ADD COLUMN DOA TIMESTAMP,DOT TIMESTAMP,IsTransfer varchar(1),IsActive varchar(1),MemElecName varchar(255),Gender varchar(10),DOB TIMESTAMP,MemElecName1 varchar(255),MemElecName2 varchar(255),MemElecName3 varchar(255))";
					oleDbConnection4.Open();
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection4.Close();
				}
			}
			OleDbConnection oleDbConnection5 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection5);
			DataTable dataTable2 = new DataTable("SocInfo");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView2.DataSource = dataTable2;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			int num6 = 0;
			int num7 = 0;
			int num8 = DataGridView2.ColumnCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num5 = num8;
				if (num10 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num9].HeaderText.ToString(), "Remarks9", false) == 0)
				{
					num6 = 1;
				}
				num9++;
			}
			int num11 = DataGridView2.ColumnCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num5 = num11;
				if (num13 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num12].HeaderText.ToString(), "BillingFormat1", false) == 0)
				{
					num7 = 1;
				}
				num12++;
			}
			if (num6 == 1)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[68].Value)))
				{
					string cmdText5 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
					OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand5.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
				if (Operators.CompareString(DataGridView2.Rows[0].Cells[68].Value.ToString(), "", false) == 0)
				{
					string cmdText6 = "update SocInfo Set DefaShowArr = 'No', DefaRecPrintBldgWing = 'No'";
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand6.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
				{
					string cmdText7 = "update SocInfo Set BillingFormat1 = '0'";
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection5);
					oleDbConnection5.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection5.Close();
				}
			}
			else if (num7 == 1 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
			{
				string cmdText8 = "update SocInfo Set BillingFormat1 = '0'";
				OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText8, oleDbConnection5);
				oleDbConnection5.Open();
				oleDbCommand8.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM Society", selectConnection);
			DataTable dataTable3 = new DataTable("Society");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView4.DataSource = dataTable3;
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			if (DataGridView4.RowCount <= 0)
			{
				selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				DataGridView2.Rows[0].Cells[18].Value = DataGridView2.Rows[0].Cells[18].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[0].Cells[2].Value = DataGridView2.Rows[0].Cells[2].Value.ToString().Replace("'", "''");
				string cmdText9 = "Insert Into Society (SocCode, SocName, SocAdd, RegNo, RegDate, ShCapital) values ('" + Constant.societycode.ToString() + "','" + text.ToString() + "','" + DataGridView2.Rows[0].Cells[18].Value.ToString() + "','" + DataGridView2.Rows[0].Cells[2].Value.ToString() + "','','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[17].Value))) + "')";
				OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText9, selectConnection);
				selectConnection.Open();
				oleDbCommand9.ExecuteNonQuery();
				selectConnection.Close();
			}
			Constant.SocCashBank = Conversions.ToLong(DataGridView2.Rows[0].Cells[3].Value);
			Constant.SocInterest = Conversions.ToLong(DataGridView2.Rows[0].Cells[4].Value);
			Constant.SocDebtor = Conversions.ToLong(DataGridView2.Rows[0].Cells[5].Value);
			Constant.SocCreditor = Conversions.ToLong(DataGridView2.Rows[0].Cells[6].Value);
			Constant.SocIntprio = DataGridView2.Rows[0].Cells[9].Value.ToString();
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(-10);
			OleDbConnection oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			DataTable oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocDescRep", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE SocDescRep (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,AccId Long,ChqNo varchar(25),ChqDt varchar(20),BankName varchar(80),PartyName varchar(80),AccPart varchar(80),AccPart1 varchar(80),AccPart2 varchar(80),InstName varchar(20))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocAccountMain ORDER BY SocAccountMain.SocAccountMainId", oleDbConnection6);
				DataTable dataTable4 = new DataTable("SocAccountMain");
				oleDbDataAdapter4.Fill(dataTable4);
				DataGridView5.DataSource = dataTable4;
				DataGridView5.ReadOnly = true;
				DataGridView5.RowHeadersVisible = false;
				DataGridView5.AllowUserToAddRows = false;
				int num14 = DataGridView5.RowCount - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num5 = num14;
					if (num16 > num5)
					{
						break;
					}
					cmdText10 = "Insert Into SocDescRep (AccId) values (" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num15].Cells[0].Value))) + ")";
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num15++;
				}
				OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocDescRep ORDER BY SocDescRep.AccId", oleDbConnection6);
				DataTable dataTable5 = new DataTable("SocAccountMain");
				oleDbDataAdapter5.Fill(dataTable5);
				DataGridView7.DataSource = dataTable5;
				DataGridView7.ReadOnly = true;
				DataGridView7.RowHeadersVisible = false;
				DataGridView7.AllowUserToAddRows = false;
				OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, SocTran.MainAccount, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccPart2, SocTran.InstName FROM SocTran WHERE(((SocTran.MainAccount) = 'N') And ((SocTran.SocTranType) = 'MRct' Or (SocTran.SocTranType) = 'Pymt')) ORDER BY SocTran.SocAccountMainId, SocTran.SocTranType, SocTran.SocTranNo", oleDbConnection6);
				DataTable dataTable6 = new DataTable("SocTran");
				oleDbDataAdapter6.Fill(dataTable6);
				DataGridView6.DataSource = dataTable6;
				DataGridView6.ReadOnly = true;
				DataGridView6.RowHeadersVisible = false;
				DataGridView6.AllowUserToAddRows = false;
				int num17 = DataGridView6.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					int num5 = num17;
					if (num19 > num5)
					{
						break;
					}
					DataGridView6.Rows[num18].Cells[6].Value = DataGridView6.Rows[num18].Cells[6].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[7].Value = DataGridView6.Rows[num18].Cells[7].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[8].Value = DataGridView6.Rows[num18].Cells[8].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[9].Value = DataGridView6.Rows[num18].Cells[9].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[10].Value = DataGridView6.Rows[num18].Cells[10].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[11].Value = DataGridView6.Rows[num18].Cells[11].Value.ToString().Replace("'", "''");
					DataGridView6.Rows[num18].Cells[12].Value = DataGridView6.Rows[num18].Cells[12].Value.ToString().Replace("'", "''");
					num18++;
				}
				int num20 = DataGridView7.RowCount - 1;
				int num21 = 0;
				while (true)
				{
					int num22 = num21;
					int num5 = num20;
					if (num22 > num5)
					{
						break;
					}
					int num23 = DataGridView6.RowCount - 1;
					int num24 = 0;
					while (true)
					{
						int num25 = num24;
						num5 = num23;
						if (num25 > num5)
						{
							break;
						}
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[1].Value)) == Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num24].Cells[0].Value)))
						{
							string cmdText11 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocDescRep set ChqNo = '", DataGridView6.Rows[num24].Cells[5].Value), (object)"',"), (object)"ChqDt = '"), DataGridView6.Rows[num24].Cells[6].Value), (object)"',"), (object)"BankName = '"), DataGridView6.Rows[num24].Cells[7].Value), (object)"',"), (object)"PartyName = '"), DataGridView6.Rows[num24].Cells[8].Value), (object)"',"), (object)"AccPart = '"), DataGridView6.Rows[num24].Cells[9].Value), (object)"',"), (object)"AccPart1 = '"), DataGridView6.Rows[num24].Cells[10].Value), (object)"',"), (object)"AccPart2 = '"), DataGridView6.Rows[num24].Cells[11].Value), (object)"',"), (object)"InstName = '"), DataGridView6.Rows[num24].Cells[12].Value), (object)"'"), (object)" where AccId ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num21].Cells[1].Value))), (object)""));
							oleDbCommand10 = new OleDbCommand(cmdText11, oleDbConnection6);
							oleDbConnection6.Open();
							oleDbCommand10.ExecuteNonQuery();
							oleDbConnection6.Close();
						}
						num24++;
					}
					num21++;
				}
			}
			OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter("SELECT * FROM SocMember", oleDbConnection5);
			DataTable dataTable7 = new DataTable("SocMember");
			oleDbDataAdapter7.Fill(dataTable7);
			DataGridView9.DataSource = dataTable7;
			DataGridView9.ReadOnly = true;
			DataGridView9.RowHeadersVisible = false;
			DataGridView9.AllowUserToAddRows = false;
			int num26 = 0;
			int num27 = DataGridView9.ColumnCount - 1;
			int num28 = 0;
			while (true)
			{
				int num29 = num28;
				int num5 = num27;
				if (num29 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView9.Columns[num28].HeaderText.ToString(), "MemMobile1", false) == 0)
				{
					num26 = 1;
				}
				num28++;
			}
			if (num26 == 0)
			{
				string cmdText12 = "ALTER TABLE SocMember ADD COLUMN MemMobile1 varchar(25),MemMobile2 varchar(25),MemEmail1 varchar(40),MemEmail2 varchar(40))";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText12, oleDbConnection5);
				oleDbCommand11.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			if (num6 == 0)
			{
				Interaction.MsgBox((object)("Please take Backup of '" + (Constant.socDataPath + Constant.SocDataFileWOPassword).ToString().ToUpper() + "' and use rebuild facility"), (MsgBoxStyle)0, (object)null);
				MyProject.Forms.frmRebuild.ShowDialog();
				MyProject.Forms.frmRebuild = null;
				MyProject.Forms.frmMenu.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "RctBif", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE RctBif (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MemId Long,Tran_Type varchar(10),Tran_No Long,Tran_Date TIMESTAMP,BAmt1 Double,BAmt2 Double,BAmt3 Double,BAmt4 Double,BAmt5 Double,BAmt6 Double,BAmt7 Double,BAmt8 Double,BAmt9 Double,BAmt10 Double,BAmt11 Double,BAmt12 Double,BAmt13 Double,BAmt14 Double,BAmt15 Double,BAmt16 Double,BAmt17 Double,BAmt18 Double,BAmt19 Double,BAmt20 Double,BAmt21 Double,BAmt22 Double,BTotal Double,IsAllocate Long)";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				int num30 = DataGridView9.RowCount - 1;
				int num31 = 0;
				while (true)
				{
					int num32 = num31;
					int num5 = num30;
					if (num32 > num5)
					{
						break;
					}
					cmdText10 = "Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[1].Value))) + "','(Opening)', '0', '" + Conversions.ToString(Constant.socFYSTART) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[23].Value)), 2)) + "', '0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[24].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[23].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num31].Cells[24].Value)), 2)) + "', '0') ";
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num31++;
				}
				oleDbDataAdapter7 = new OleDbDataAdapter("SELECT * FROM SocMemberLedger", oleDbConnection5);
				dataTable7 = new DataTable("SocMember");
				oleDbDataAdapter7.Fill(dataTable7);
				DataGridView10.DataSource = dataTable7;
				DataGridView10.ReadOnly = true;
				DataGridView10.RowHeadersVisible = false;
				DataGridView10.AllowUserToAddRows = false;
				int num33 = DataGridView10.RowCount - 1;
				int num34 = 0;
				while (true)
				{
					int num35 = num34;
					int num5 = num33;
					if (num35 > num5)
					{
						break;
					}
					cmdText10 = ((!((Operators.CompareString(DataGridView10.Rows[num34].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView10.Rows[num34].Cells[6].Value.ToString(), "MAdj", false) == 0))) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[1].Value))), "',"), "'"), DataGridView10.Rows[num34].Cells[6].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[7].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[5].Value), (object)"',"), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[22].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[23].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[24].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[25].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[26].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[27].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[28].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[29].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[30].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[31].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[32].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[33].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[34].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[35].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[36].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[37].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[38].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[39].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[40].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[41].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[42].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'0')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[1].Value))), "',"), "'"), DataGridView10.Rows[num34].Cells[6].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[7].Value), (object)"',"), (object)"'"), DataGridView10.Rows[num34].Cells[5].Value), (object)"',"), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)), 2)), (object)"', "), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'0',"), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'"), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[10].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[num34].Cells[11].Value)), 2)), (object)"', "), (object)"'0')")));
					oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
					oleDbConnection6.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection6.Close();
					num34++;
				}
			}
			OleDbDataAdapter oleDbDataAdapter8 = new OleDbDataAdapter("SELECT * FROM SocBillSetting", oleDbConnection5);
			DataTable dataTable8 = new DataTable("SocBillSetting");
			oleDbDataAdapter8.Fill(dataTable8);
			DataGridView11.DataSource = dataTable8;
			DataGridView11.ReadOnly = true;
			DataGridView11.RowHeadersVisible = false;
			DataGridView11.AllowUserToAddRows = false;
			int num36 = 0;
			int num37 = DataGridView11.ColumnCount - 1;
			int num38 = 0;
			while (true)
			{
				int num39 = num38;
				int num5 = num37;
				if (num39 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView11.Columns[num38].HeaderText.ToString(), "IsGST", false) == 0)
				{
					num36 = 1;
				}
				num38++;
			}
			string cmdText13;
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocBillSetting ADD COLUMN IsGST BIT NULL,GSTRate Double,GSTRoundedupto Long,GSTRate0 Double,GSTRoundedupto0 Long,IsGSTLimit BIT NULL";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocBillSetting set IsGST = False,GSTRate = '0',GSTRoundedupto = '0',GSTRate0 = '0',GSTRoundedupto0 = '0',IsGSTLimit = False";
				oleDbConnection5.Open();
				oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "ALTER TABLE SocInfo ADD COLUMN IsGSTINT BIT NULL,INTGSTRate Double,INTGSTRoundedupto Long,IsGSTsameallaccount BIT NULL,GSTRateallaccount Double,GSTRoundedupto Long,DefaGST Long,DefaGST0 Long,INTGSTRate0 Long,INTGSTRoundedupto0 Long,GSTRateallaccount0 Long,GSTRoundedupto0 Long,GstExamptLimit Double,IsGSTINTGSTLimit BIT NULL";
				oleDbConnection5.Open();
				oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set IsGSTINT = False,INTGSTRate = '0',INTGSTRoundedupto = '0',IsGSTsameallaccount = False,GSTRateallaccount = '0',GSTRoundedupto = '0',DefaGST = '0',DefaGST0 = '0',INTGSTRate0 = '0',INTGSTRoundedupto0 = '0',GSTRateallaccount0 = '0',GSTRoundedupto0  = '0',GstExamptLimit = '0',IsGSTINTGSTLimit = False";
				oleDbConnection5.Open();
				oleDbCommand12 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			OleDbCommand oleDbCommand13 = new OleDbCommand();
			cmdText13 = "update SocInfo set SocName = '" + text.Trim() + "'";
			oleDbConnection5.Open();
			oleDbCommand13 = new OleDbCommand(cmdText13, oleDbConnection5);
			oleDbCommand13.ExecuteNonQuery();
			oleDbConnection5.Close();
			num36 = 0;
			oleDbDataAdapter8 = new OleDbDataAdapter("SELECT * FROM SocBillMaster", oleDbConnection5);
			dataTable8 = new DataTable("SocBillMaster");
			oleDbDataAdapter8.Fill(dataTable8);
			DataGridView17.DataSource = dataTable8;
			DataGridView17.ReadOnly = true;
			DataGridView17.RowHeadersVisible = false;
			DataGridView17.AllowUserToAddRows = false;
			int num40 = DataGridView17.ColumnCount - 1;
			int num41 = 0;
			while (true)
			{
				int num42 = num41;
				int num5 = num40;
				if (num42 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView17.Columns[num41].HeaderText.ToString(), "BMasterNo", false) == 0)
				{
					num36 = 1;
				}
				num41++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocBillMaster ADD COLUMN BMasterNo varchar(10)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocBillMaster set BMasterNo = 'MB01'";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Bill','Bill','MB01', 'M')";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set DefaRecPrintRemark = 'No'";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set DefaRecPrintBillSign = 'No'";
				oleDbConnection5.Open();
				oleDbCommand14 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "Booksofaccount", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE Booksofaccount (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,ReportName varchar(40),Title1 varchar(80),Title2 varchar(80),Title3 varchar(80),Opt1 varchar(40),Opt2 varchar(40),Opt3 varchar(40),Opt4 varchar(40),Opt5 varchar(40),Opt6 varchar(40),Opt7 varchar(40),Opt8 varchar(40),Opt9 varchar(40),Opt10 varchar(40),Opt11 varchar(40),Opt12 varchar(40),Opt13 varchar(40),Opt14 varchar(40),Opt15 varchar(40),Opt16 varchar(40),Opt17 varchar(40),Opt18 varchar(40),Opt19 varchar(40),Opt20 varchar(40))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
			}
			oleDbConnection6 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			oleDbConnection6.Open();
			oleDbSchemaTable2 = oleDbConnection6.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "VendorDetail", "TABLE" });
			oleDbConnection6.Close();
			if (oleDbSchemaTable2.Rows.Count <= 0)
			{
				string cmdText10 = "CREATE TABLE VendorDetail (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SrNo Long,VendorName varchar(150),VendorAdd varchar(255),VendorContact varchar(100),VendorEmail varchar(100),ContractPeriod varchar(100),ContractAmount Double,ContractDetails varchar(255),VendorPAN varchar(12),VendorTAN varchar(12),VendorGSTIN varchar(15),REMARK1 varchar(255),REMARK2 varchar(255))";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection6);
				oleDbConnection6.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection6.Close();
				OleDbDataAdapter oleDbDataAdapter9 = new OleDbDataAdapter("SELECT First(SocTran.PartyName) AS [PartyName Field], Count(SocTran.PartyName) AS NumberOfDups FROM SocTran WHERE ((SocTran.MainAccount='Y') AND (SocTran.SocTranType='Pymt' Or SocTran.SocTranType='Rcpt' Or SocTran.SocTranType='Jrnl' Or SocTran.SocTranType='Ctra')) GROUP BY SocTran.PartyName HAVING(((Count(SocTran.PartyName)) >= 1)) ORDER BY SocTran.PartyName", oleDbConnection5);
				DataTable dataTable9 = new DataTable("SocTran");
				oleDbDataAdapter9.Fill(dataTable9);
				DataGridView18.DataSource = dataTable9;
				DataGridView18.ReadOnly = true;
				DataGridView18.RowHeadersVisible = false;
				DataGridView18.AllowUserToAddRows = false;
				cmdText10 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('0','','','','','','0','','','','','','')";
				oleDbConnection5.Open();
				oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection5);
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection5.Close();
				int num43 = DataGridView18.RowCount - 1;
				int num44 = 0;
				while (true)
				{
					int num45 = num44;
					int num5 = num43;
					if (num45 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView18.Rows[num44].Cells[0].Value.ToString(), "", false) != 0)
					{
						DataGridView18.Rows[num44].Cells[0].Value = DataGridView18.Rows[num44].Cells[0].Value.ToString().Replace("'", "''");
						cmdText10 = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('" + Conversions.ToString(Conversion.Val(num44.ToString()) + 1.0) + " ','" + DataGridView18.Rows[num44].Cells[0].Value.ToString() + " ','','','','','0','','','','','','')";
						oleDbConnection5.Open();
						oleDbCommand10 = new OleDbCommand(cmdText10, oleDbConnection5);
						oleDbCommand10.ExecuteNonQuery();
						oleDbConnection5.Close();
					}
					num44++;
				}
			}
			num36 = 0;
			int num46 = DataGridView2.ColumnCount - 1;
			int num47 = 0;
			while (true)
			{
				int num48 = num47;
				int num5 = num46;
				if (num48 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView2.Columns[num47].HeaderText.ToString(), "Socmarname", false) == 0)
				{
					num36 = 1;
				}
				num47++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocInfo ADD COLUMN Socmarname varchar(150)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocInfo set Socmarname = SocInfo.SocName";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "ALTER TABLE SocGroup ADD COLUMN Grpmarname varchar(80)";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocGroup set Grpmarname = SocGroup.GrpName";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "ALTER TABLE SocMember ADD COLUMN memmarn1 varchar(80),memmarn2 varchar(80),memmarn3 varchar(80),memmarn4 varchar(80)";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocMember set memmarn1 = SocMember.MemName,memmarn2 = SocMember.MemName1,memmarn3 = SocMember.MemName2,memmarn4 = SocMember.MemName3";
				oleDbConnection5.Open();
				oleDbCommand15 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection5.Close();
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
			OleDbDataAdapter oleDbDataAdapter10 = new OleDbDataAdapter("SELECT * FROM SocGroup", oleDbConnection5);
			DataTable dataTable10 = new DataTable("SocGroup");
			oleDbDataAdapter10.Fill(dataTable10);
			DataGridView14.DataSource = dataTable10;
			DataGridView14.ReadOnly = true;
			DataGridView14.RowHeadersVisible = false;
			DataGridView14.AllowUserToAddRows = false;
			num36 = 0;
			int num49 = DataGridView14.ColumnCount - 1;
			int num50 = 0;
			while (true)
			{
				int num51 = num50;
				int num5 = num49;
				if (num51 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView14.Columns[num50].HeaderText.ToString(), "Grpsubtotal", false) == 0)
				{
					num36 = 1;
				}
				num50++;
			}
			if (num36 == 0)
			{
				cmdText13 = "ALTER TABLE SocGroup ADD COLUMN Grpsubtotal varchar(10)";
				oleDbConnection5.Open();
				OleDbCommand oleDbCommand16 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand16.ExecuteNonQuery();
				oleDbConnection5.Close();
				cmdText13 = "update SocGroup set Grpsubtotal = 'False'";
				oleDbConnection5.Open();
				oleDbCommand16 = new OleDbCommand(cmdText13, oleDbConnection5);
				oleDbCommand16.ExecuteNonQuery();
				oleDbConnection5.Close();
			}
			AddAuditLogTable();
			ShowFDR();
			if (Operators.CompareString(Constant.Clientcode, "00000", false) != 0)
			{
				MyProject.Forms.frmAboutUsMenu.MdiParent = MyProject.Forms.frmMenu;
				MyProject.Forms.frmAboutUsMenu.Show();
			}
			GetMenuOnOff();
			Close();
		}
	}

	public DataSet GetMenuOnOff()
	{
		MyProject.Forms.frmMenu.TS.Visible = true;
		MyProject.Forms.frmMenu.MS.Visible = true;
		if (Operators.CompareString(Constant.loginLevel, "4", false) == 0)
		{
			MyProject.Forms.frmMenu.StatutoryToolStripMenuItem.Visible = false;
		}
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
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Clear();
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("1. Half Page (Bill)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("2. Half Page Vertical (Bill)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("3. Half Page Vertical Double (Bill)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("4. Full Page (Bill)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("5. Full Page New (Bill)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("6. Half Page (Bill with Receipt)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("7. Full Page - 21 Head (Bill with Receipt)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("8. Full Page - 14 Head New (Bill with Receipt)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("9. Full Page - 14 Head Old (Bill with Receipt)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("10. Full Page - 21 Head New (Bill with Receipt)");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("11.Full Page - 21 Head (Bill with Receipt) Format-1");
		MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("12.Full Page - 21 Head (Bill with Receipt) Format-2");
		if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(15, 3), "777", false) == 0)
		{
			MyProject.Forms.frmMenu.GSTBillRegisterToolStripMenuItem1.Visible = true;
			MyProject.Forms.frmMenu.GSTMasterToolStripMenuItem.Visible = true;
			MyProject.Forms.frmMenu.GSTCalculateToolStripMenuItem.Visible = true;
			MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("G01.Full Page - GST (Bill with Receipt)");
			MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("G02.Full Page - GST1 (Bill with Receipt)");
			MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("G03.Full Page - GST (Bill with Receipt)(With address)");
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
			{
				DataGridView2.Rows[0].Cells[66].Value = 0;
			}
			if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)) == 2.0)
			{
				MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("G04.Half Page - GST Vertical Double (Bill)");
			}
			if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)) == 4.0)
			{
				MyProject.Forms.frmMenu.SocietyMasterReceiptRemarkToolStripMenuItem1.Visible = true;
			}
			else
			{
				MyProject.Forms.frmMenu.SocietyMasterReceiptRemarkToolStripMenuItem1.Visible = false;
			}
		}
		else
		{
			MyProject.Forms.frmMenu.GSTBillRegisterToolStripMenuItem1.Visible = false;
			MyProject.Forms.frmMenu.GSTMasterToolStripMenuItem.Visible = false;
			MyProject.Forms.frmMenu.GSTCalculateToolStripMenuItem.Visible = false;
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)))
			{
				DataGridView2.Rows[0].Cells[66].Value = 0;
			}
			if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[66].Value)) == 4.0)
			{
				MyProject.Forms.frmMenu.SocietyMasterReceiptRemarkToolStripMenuItem1.Visible = true;
			}
			else
			{
				MyProject.Forms.frmMenu.SocietyMasterReceiptRemarkToolStripMenuItem1.Visible = false;
			}
		}
		if (Operators.CompareString(Constant.SocMarathi, "Y", false) == 0)
		{
			MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("M01. Half Page - vertical (Marathi)");
			MyProject.Forms.frmSocietyMasterBillPrintSet.cmbFormatName.Items.Add("M02. Full Page - 21 Head New (Bill with Receipt)(Marathi)");
		}
		else
		{
			MyProject.Forms.frmMenu.IncomeExpenditureAcMarathiToolStripMenuItem.Visible = false;
			MyProject.Forms.frmMenu.BalanceSheetMarathiToolStripMenuItem.Visible = false;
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
			if (Operators.CompareString(Constant.SocMarathi, "Y", false) == 0)
			{
				MyProject.Forms.frmMenu.HalfPageVerticalMarathiToolStripMenuItem2.Enabled = true;
			}
			else
			{
				MyProject.Forms.frmMenu.HalfPageVerticalMarathiToolStripMenuItem2.Visible = false;
			}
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
			MyProject.Forms.frmMenu.HalfPageVerticalMarathiToolStripMenuItem2.Enabled = false;
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void LogoPictureBox_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmSocLockInfo.ShowDialog();
		MyProject.Forms.frmSocLockInfo = null;
	}

	private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}
}
