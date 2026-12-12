using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmImportMemberMaster : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnAdd")]
	private System.Windows.Forms.Button _btnAdd;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Button1")]
	private System.Windows.Forms.Button _Button1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("btnUpdate")]
	private System.Windows.Forms.Button _btnUpdate;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("cmbGroup")]
	private ComboBox _cmbGroup;

	[AccessedThroughProperty("lblAccountMainId")]
	private System.Windows.Forms.Label _lblAccountMainId;

	[AccessedThroughProperty("lblAccountId")]
	private System.Windows.Forms.Label _lblAccountId;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("grpVisible")]
	private System.Windows.Forms.GroupBox _grpVisible;

	[AccessedThroughProperty("btnExit")]
	private System.Windows.Forms.Button _btnExit;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("lblcashbank")]
	private System.Windows.Forms.Label _lblcashbank;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	private int vbtnaddclick;

	private string Excel03ConString;

	private string Excel07ConString;

	internal virtual System.Windows.Forms.Button btnAdd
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

	internal virtual System.Windows.Forms.Button Button1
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
			DataGridViewCellEventHandler value2 = DataGridView4_CellEndEdit;
			if (_DataGridView4 != null)
			{
				_DataGridView4.CellEndEdit -= value2;
			}
			_DataGridView4 = value;
			if (_DataGridView4 != null)
			{
				_DataGridView4.CellEndEdit += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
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

	internal virtual ComboBox cmbGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbGroup = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblAccountMainId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountMainId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountMainId = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblAccountId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountId = value;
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

	internal virtual System.Windows.Forms.GroupBox grpVisible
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

	internal virtual System.Windows.Forms.Button btnExit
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

	internal virtual System.Windows.Forms.Label Label1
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

	internal virtual ComboBox cmbSubTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSubTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSubTranType = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblcashbank
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblcashbank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblcashbank = value;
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

	public frmImportMemberMaster()
	{
		base.Load += frmImportMemberMaster_Load;
		__ENCAddToList(this);
		vbtnaddclick = 0;
		Excel03ConString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties='Excel 8.0;HDR={1}'";
		Excel07ConString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties='Excel 8.0;HDR={1}'";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmImportMemberMaster));
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Button1 = new System.Windows.Forms.Button();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.cmbGroup = new System.Windows.Forms.ComboBox();
		this.lblAccountMainId = new System.Windows.Forms.Label();
		this.lblAccountId = new System.Windows.Forms.Label();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.lblcashbank = new System.Windows.Forms.Label();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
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
		System.Drawing.Point location = new System.Drawing.Point(850, 81);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		System.Drawing.Size size = new System.Drawing.Size(130, 60);
		button2.Size = size;
		this.btnAdd.TabIndex = 2;
		this.btnAdd.Text = "Verify Data";
		this.btnAdd.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		location = new System.Drawing.Point(18, 41);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 12;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(34, 22);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 13;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(850, 15);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(130, 60);
		button4.Size = size;
		this.Button1.TabIndex = 14;
		this.Button1.Text = "Create Excel File";
		this.Button1.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(18, 22);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 18;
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
		location = new System.Drawing.Point(1, 45);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(843, 526);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 20;
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(850, 147);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(130, 60);
		button6.Size = size;
		this.btnUpdate.TabIndex = 21;
		this.btnUpdate.Text = "Update ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView5.DefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(93, 19);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 71;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView6.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView6.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(77, 19);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 70;
		this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbGroup;
		location = new System.Drawing.Point(134, 15);
		comboBox.Location = location;
		this.cmbGroup.Name = "cmbGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbGroup;
		size = new System.Drawing.Size(428, 24);
		comboBox2.Size = size;
		this.cmbGroup.TabIndex = 72;
		this.lblAccountMainId.AutoSize = true;
		System.Windows.Forms.Label label = this.lblAccountMainId;
		location = new System.Drawing.Point(134, 22);
		label.Location = location;
		this.lblAccountMainId.Name = "lblAccountMainId";
		System.Windows.Forms.Label label2 = this.lblAccountMainId;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblAccountMainId.TabIndex = 73;
		this.lblAccountMainId.Text = "0";
		this.lblAccountId.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblAccountId;
		location = new System.Drawing.Point(148, 52);
		label3.Location = location;
		this.lblAccountId.Name = "lblAccountId";
		System.Windows.Forms.Label label4 = this.lblAccountId;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblAccountId.TabIndex = 74;
		this.lblAccountId.Text = "0";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(50, 19);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		this.DataGridView7.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 13);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 75;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView8.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(66, 19);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		this.DataGridView8.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 76;
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.lblAccountId);
		this.grpVisible.Controls.Add(this.lblAccountMainId);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView5);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(857, 246);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(123, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 77;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(850, 454);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(130, 60);
		button8.Size = size;
		this.btnExit.TabIndex = 78;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(45, 20);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(67, 13);
		label6.Size = size;
		this.Label1.TabIndex = 79;
		this.Label1.Text = "Group Name";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.cmbSubTranType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbSubTranType;
		location = new System.Drawing.Point(697, 15);
		comboBox3.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbSubTranType;
		size = new System.Drawing.Size(112, 24);
		comboBox4.Size = size;
		this.cmbSubTranType.TabIndex = 97;
		this.lblcashbank.AutoSize = true;
		this.lblcashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblcashbank;
		location = new System.Drawing.Point(579, 18);
		label7.Location = location;
		this.lblcashbank.Name = "lblcashbank";
		System.Windows.Forms.Label label8 = this.lblcashbank;
		size = new System.Drawing.Size(111, 16);
		label8.Size = size;
		this.lblcashbank.TabIndex = 98;
		this.lblcashbank.Text = "Select Bill Master";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(34, 41);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		this.DataGridView9.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(10, 10);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 77;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.cmbSubTranType);
		this.Controls.Add(this.lblcashbank);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.cmbGroup);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmImportMemberMaster";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmImportMemberMaster";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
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
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		System.Data.DataTable dataTable = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.SocMemId, SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.Floor, SocMember.Sqft, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.NocDetail, SocMember.ParkDetail, SocMember.LaonDetail, SocMember.Poss_Date, SocMember.MemEmail, SocMember.MemMobile, SocMember.FamilyDetail, SocMember.ServantDetail, SocMember.BankName, SocMember.DefaPart, SocMember.Op_Prin, SocMember.Op_Int, SocMember.DrTR_Prin, SocMember.DrTR_Int, SocMember.CrTR_Prin, SocMember.CrTR_Int, SocMember.Cl_Prin, SocMember.Cl_Int, SocMember.IsTransfer, SocMember.MemAddress, SocMember.MemMobile1, SocMember.MemMobile2, SocMember.MemEmail1, SocMember.MemEmail2 FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId ORDER BY SocMember.MemCode", selectConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		object value = Missing.Value;
		Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
		Workbook workbook = application.Workbooks.Add(RuntimeHelpers.GetObjectValue(value));
		Worksheet worksheet = (Worksheet)workbook.Sheets["sheet1"];
		worksheet.Cells[1, 1] = "ACC_ID";
		worksheet.Cells[1, 2] = "MEM_ID";
		worksheet.Cells[1, 3] = "MEMBER CODE";
		worksheet.Cells[1, 4] = "BLDG";
		worksheet.Cells[1, 5] = "WING";
		worksheet.Cells[1, 6] = "FLAT TYPE";
		worksheet.Cells[1, 7] = "FLAT NO";
		worksheet.Cells[1, 8] = "FLOOR";
		worksheet.Cells[1, 9] = "SQ.FT";
		worksheet.Cells[1, 10] = "NAME 1";
		worksheet.Cells[1, 11] = "NAME 2";
		worksheet.Cells[1, 12] = "NAME 3";
		worksheet.Cells[1, 13] = "NAME 4";
		worksheet.Cells[1, 14] = "NOC DETAIL";
		worksheet.Cells[1, 15] = "PARK DETAIL";
		worksheet.Cells[1, 16] = "LOAN DETAIL";
		worksheet.Cells[1, 17] = "POSS DATE";
		worksheet.Cells[1, 18] = "EMAIL ID 1";
		worksheet.Cells[1, 19] = "CONTACT 1";
		worksheet.Cells[1, 20] = "FAMILY DETAIL";
		worksheet.Cells[1, 21] = "SERVANT DETAIL";
		worksheet.Cells[1, 22] = "BANK NAME";
		worksheet.Cells[1, 23] = "DEFA PART";
		worksheet.Cells[1, 24] = "OPENING PRIN";
		worksheet.Cells[1, 25] = "OPENING INT.";
		worksheet.Cells[1, 26] = "DEBIT PRIN";
		worksheet.Cells[1, 27] = "DEBIT INT";
		worksheet.Cells[1, 28] = "CREDIT PRIN";
		worksheet.Cells[1, 29] = "CREDIT INT";
		worksheet.Cells[1, 30] = "CLOSING PRIN";
		worksheet.Cells[1, 31] = "CLOSING INT.";
		worksheet.Cells[1, 32] = "TRANSFER";
		worksheet.Cells[1, 33] = "ADDRESS";
		worksheet.Cells[1, 34] = "CONTACT 2";
		worksheet.Cells[1, 35] = "CONTACT 3";
		worksheet.Cells[1, 36] = "EMAIL ID 2";
		worksheet.Cells[1, 37] = "EMAIL ID 3";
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
				int num5 = DataGridView1.ColumnCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					worksheet.Cells[num2 + 2, num6 + 1] = "'" + DataGridView1[num6, num2].Value.ToString();
					worksheet.Cells.Select();
					num6++;
				}
				num2++;
			}
			Range range = (Range)worksheet.Cells[1, 1];
			application.DisplayAlerts = false;
			workbook.SaveAs(Constant.socDataPath + "\\MemberExcel.xls", XlFileFormat.xlWorkbookNormal, RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), XlSaveAsAccessMode.xlExclusive, RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value));
			workbook.Close(true, RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value));
			application.DisplayAlerts = true;
			application.Quit();
			releaseObject(worksheet);
			releaseObject(workbook);
			releaseObject(application);
			OpenExcelFile();
		}
	}

	private void releaseObject(object obj)
	{
		try
		{
			Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
			obj = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			obj = null;
			MessageBox.Show("Exception Occured while releasing object " + ex2.ToString());
			ProjectData.ClearProjectError();
		}
		finally
		{
			GC.Collect();
		}
	}

	public DataSet OpenExcelFile()
	{
		object value = Missing.Value;
		Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
		Workbook workbook = application.Workbooks.Open(Constant.socDataPath + "\\MemberExcel.xls", Missing.Value, false, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Sheets["sheet1"];
		Worksheet worksheet2 = worksheet;
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Size", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		worksheet2.Cells.Columns.AutoFit();
		worksheet2.Cells.Select();
		worksheet2.Cells.EntireColumn.AutoFit();
		worksheet2.Cells.EntireColumn.NumberFormat = "@";
		NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["A:B", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["T:W", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["Z:AF", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
		worksheet2 = null;
		Worksheet worksheet3 = worksheet;
		worksheet3.Cells.Locked = false;
		NewLateBinding.LateSetComplex(worksheet3.Columns[1, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[2, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[20, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[21, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[22, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[23, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[26, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[27, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[28, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[29, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[30, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[31, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[32, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		worksheet.Protect(Missing.Value, false, true, false, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		worksheet3 = null;
		application.Visible = true;
		Button1.Enabled = false;
		btnAdd.Enabled = true;
		DataSet result = default(DataSet);
		return result;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		checked
		{
			if (vbtnaddclick == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source='" + Constant.socDataPath + "\\MemberExcel.xls';Extended Properties=Excel 8.0;");
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select * from [Sheet1$]", oleDbConnection);
				oleDbDataAdapter.TableMappings.Add("Table", "Net-informations.com");
				DataSet dataSet = new DataSet();
				oleDbDataAdapter.Fill(dataSet);
				DataGridView3.DataSource = dataSet.Tables[0];
				oleDbConnection.Close();
				DataGridView3.ReadOnly = true;
				DataGridView3.RowHeadersVisible = false;
				DataGridView3.AllowUserToAddRows = false;
				DataGridView4.RowHeadersVisible = false;
				DataGridView4.AllowUserToAddRows = false;
				DataGridView4.ColumnCount = DataGridView3.ColumnCount + 7;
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
					DataGridView4.Rows.Add();
					int num5 = DataGridView3.ColumnCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[num6 + 3].Value = DataGridView3.Rows[num2].Cells[num6].Value.ToString();
						num6++;
					}
					num2++;
				}
				vbtnaddclick = 1;
			}
			DataGridView4.Columns[0].Visible = false;
			DataGridView4.Columns[1].Visible = false;
			DataGridView4.Columns[2].Visible = false;
			DataGridView4.Columns[3].Visible = false;
			DataGridView4.Columns[4].Visible = false;
			DataGridView4.Columns[5].HeaderText = "Code";
			DataGridView4.Columns[6].HeaderText = "Bldg";
			DataGridView4.Columns[7].HeaderText = "Wing";
			DataGridView4.Columns[8].HeaderText = "Flat Type";
			DataGridView4.Columns[9].HeaderText = "Flat No";
			DataGridView4.Columns[10].HeaderText = "Floor";
			DataGridView4.Columns[11].HeaderText = "Sq.Ft";
			DataGridView4.Columns[12].HeaderText = "Name 1";
			DataGridView4.Columns[13].HeaderText = "Name 2";
			DataGridView4.Columns[14].HeaderText = "Name 3";
			DataGridView4.Columns[15].HeaderText = "Name 4";
			DataGridView4.Columns[16].HeaderText = "NOC Detail";
			DataGridView4.Columns[17].HeaderText = "Park Detail";
			DataGridView4.Columns[18].HeaderText = "Loan Detail";
			DataGridView4.Columns[19].HeaderText = "Poss Date";
			DataGridView4.Columns[20].HeaderText = "Email_id 1";
			DataGridView4.Columns[21].HeaderText = "Contact 1";
			DataGridView4.Columns[22].Visible = false;
			DataGridView4.Columns[23].Visible = false;
			DataGridView4.Columns[24].Visible = false;
			DataGridView4.Columns[25].Visible = false;
			DataGridView4.Columns[26].HeaderText = "Opening Prin";
			DataGridView4.Columns[27].HeaderText = "Opening Int.";
			DataGridView4.Columns[28].Visible = false;
			DataGridView4.Columns[29].Visible = false;
			DataGridView4.Columns[30].Visible = false;
			DataGridView4.Columns[31].Visible = false;
			DataGridView4.Columns[32].Visible = false;
			DataGridView4.Columns[33].Visible = false;
			DataGridView4.Columns[34].Visible = false;
			DataGridView4.Columns[35].HeaderText = "Address";
			DataGridView4.Columns[36].HeaderText = "Contact 2";
			DataGridView4.Columns[37].HeaderText = "Contact 3";
			DataGridView4.Columns[38].HeaderText = "Email_id 2";
			DataGridView4.Columns[39].HeaderText = "Email_id 3";
			DataGridView4.Columns[40].Visible = false;
			DataGridView4.Columns[41].Visible = false;
			DataGridView4.Columns[42].Visible = false;
			DataGridView4.Columns[43].Visible = false;
			VerifyData();
		}
	}

	public DataSet VerifyData()
	{
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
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
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[3].Value)) != 0.0)
				{
					DataGridView4.Rows[num2].Cells[0].Value = "Update";
					int num5 = DataGridView1.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 <= num4)
						{
							if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num2].Cells[3].Value, DataGridView1.Rows[num6].Cells[0].Value, false))
							{
								DataGridView4.Rows[num2].Cells[40].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[2].Value);
								DataGridView4.Rows[num2].Cells[41].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[9].Value);
								DataGridView4.Rows[num2].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[23].Value);
								DataGridView4.Rows[num2].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[24].Value);
							}
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					DataGridView4.Rows[num2].Cells[0].Value = "Add";
					DataGridView4.Rows[num2].Cells[40].Value = "";
					DataGridView4.Rows[num2].Cells[41].Value = "";
					DataGridView4.Rows[num2].Cells[42].Value = 0;
					DataGridView4.Rows[num2].Cells[43].Value = 0;
				}
				num2++;
			}
			int num8 = DataGridView4.RowCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 <= num4)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[5].Value)))
					{
						DataGridView4.Rows[num9].Cells[5].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[8].Value)))
					{
						DataGridView4.Rows[num9].Cells[8].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[9].Value)))
					{
						DataGridView4.Rows[num9].Cells[9].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[12].Value)))
					{
						DataGridView4.Rows[num9].Cells[12].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[11].Value)))
					{
						DataGridView4.Rows[num9].Cells[11].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[26].Value)))
					{
						DataGridView4.Rows[num9].Cells[26].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[27].Value)))
					{
						DataGridView4.Rows[num9].Cells[27].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[42].Value)))
					{
						DataGridView4.Rows[num9].Cells[42].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[43].Value)))
					{
						DataGridView4.Rows[num9].Cells[43].Value = 0;
					}
					if (Operators.CompareString(DataGridView4.Rows[num9].Cells[5].Value.ToString().Trim(), "", false) == 0)
					{
						Interaction.MsgBox((object)Constant.SMsgBlankValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num9].Cells[5].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[5, num9];
						break;
					}
					if (Operators.CompareString(DataGridView4.Rows[num9].Cells[8].Value.ToString().Trim(), "", false) == 0)
					{
						Interaction.MsgBox((object)Constant.SMsgBlankValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num9].Cells[8].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[8, num9];
						break;
					}
					if (Operators.CompareString(DataGridView4.Rows[num9].Cells[9].Value.ToString().Trim(), "", false) == 0)
					{
						Interaction.MsgBox((object)Constant.SMsgBlankValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num9].Cells[9].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[9, num9];
						break;
					}
					if (Operators.CompareString(DataGridView4.Rows[num9].Cells[12].Value.ToString().Trim(), "", false) == 0)
					{
						Interaction.MsgBox((object)Constant.SMsgBlankValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num9].Cells[12].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[12, num9];
						break;
					}
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[26].Value)))
					{
						Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num9].Cells[26].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[26, num9];
						break;
					}
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[27].Value)))
					{
						Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num9].Cells[27].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[27, num9];
						break;
					}
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num9].Cells[11].Value)))
					{
						Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num9].Cells[11].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[11, num9];
						break;
					}
					num9++;
					continue;
				}
				int num11 = DataGridView4.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					num4 = num11;
					if (num13 <= num4)
					{
						int num14 = DataGridView4.RowCount - 1;
						int num15 = 0;
						while (true)
						{
							int num16 = num15;
							num4 = num14;
							if (num16 > num4)
							{
								break;
							}
							if (!Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView4.Rows[num15].Cells[5].Value, DataGridView4.Rows[num12].Cells[5].Value, false), (object)(num12 != num15))))
							{
								num15++;
								continue;
							}
							goto IL_0b74;
						}
						num12++;
						continue;
					}
					int num17 = DataGridView4.RowCount - 1;
					int num18 = 0;
					while (true)
					{
						int num19 = num18;
						num4 = num17;
						int num20;
						unchecked
						{
							if (num19 <= num4)
							{
								num20 = 5;
								while (!(num20 == 5 || num20 == 9) || Information.IsDBNull((object)DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) || Strings.Len(DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) <= 10)
								{
									if (num20 == 8 && !Information.IsDBNull((object)DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) && Strings.Len(DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) > 15)
									{
										goto IL_0d91;
									}
									if ((num20 == 6 || num20 == 7 || num20 == 10) && !Information.IsDBNull((object)DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) && Strings.Len(DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) > 20)
									{
										goto IL_0e8c;
									}
									if ((num20 == 19 || num20 == 21) && !Information.IsDBNull((object)DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) && Strings.Len(DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) > 25)
									{
										goto IL_0f82;
									}
									if (num20 == 20 && !Information.IsDBNull((object)DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) && Strings.Len(DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) > 40)
									{
										goto IL_1071;
									}
									if ((num20 == 12 || num20 == 13 || num20 == 14 || num20 == 15 || num20 == 16 || num20 == 17 || num20 == 18 || num20 == 24 || num20 == 25) && !Information.IsDBNull((object)DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) && Strings.Len(DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) > 80)
									{
										goto IL_1198;
									}
									if (!(num20 == 22 || num20 == 23 || num20 == 35) || Information.IsDBNull((object)DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) || Strings.Len(DataGridView4.Rows[num18].Cells[num20].Value.ToString().Trim()) <= 254)
									{
										num20 = checked(num20 + 1);
										int num21 = num20;
										num4 = 20;
										if (num21 <= num4)
										{
											continue;
										}
										goto IL_1312;
									}
									goto IL_1298;
								}
								Interaction.MsgBox((object)"Invalid Text Length", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
								DataGridView4.Focus();
								DataGridView4.Rows[num18].Cells[num20].Selected = true;
								DataGridView4.CurrentCell = DataGridView4[num20, num18];
							}
							else
							{
								OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
								OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo ", oleDbConnection);
								System.Data.DataTable dataTable = new System.Data.DataTable("SocInfo");
								oleDbDataAdapter.Fill(dataTable);
								DataGridView5.DataSource = dataTable;
								DataGridView5.RowHeadersVisible = false;
								OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SocGroup WHERE ((SocGroup.GrpPrimaryId=", DataGridView5.Rows[0].Cells[5].Value), (object)")) order by GrpName asc")), oleDbConnection);
								System.Data.DataTable dataTable2 = new System.Data.DataTable("SocGroup");
								oleDbDataAdapter2.Fill(dataTable2);
								DataGridView6.DataSource = dataTable2;
								DataGridView6.ReadOnly = true;
								DataGridView6.RowHeadersVisible = false;
								DataGridView6.AllowUserToAddRows = false;
								cmbGroup.DataSource = dataTable2;
								cmbGroup.DisplayMember = "GrpName";
								cmbGroup.ValueMember = "SocGroupId";
								oleDbConnection.Close();
								cmbGroup.Enabled = true;
								DataGridView4.ReadOnly = true;
								btnAdd.Enabled = false;
								btnUpdate.Enabled = true;
							}
							break;
						}
						IL_1071:
						Interaction.MsgBox((object)"Invalid Text Length", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num18].Cells[num20].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[num20, num18];
						break;
						IL_1198:
						Interaction.MsgBox((object)"Invalid Text Length", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num18].Cells[num20].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[num20, num18];
						break;
						IL_1298:
						Interaction.MsgBox((object)"Invalid Text Length", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num18].Cells[num20].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[num20, num18];
						break;
						IL_1312:
						num18++;
						continue;
						IL_0d91:
						Interaction.MsgBox((object)"Invalid Text Length", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num18].Cells[num20].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[num20, num18];
						break;
						IL_0e8c:
						Interaction.MsgBox((object)"Invalid Text Length", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num18].Cells[num20].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[num20, num18];
						break;
						IL_0f82:
						Interaction.MsgBox((object)"Invalid Text Length", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num18].Cells[num20].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[num20, num18];
						break;
					}
					break;
					IL_0b74:
					Interaction.MsgBox((object)"Duplicate Code", (MsgBoxStyle)0, (object)null);
					DataGridView4.Focus();
					DataGridView4.Rows[num12].Cells[5].Selected = true;
					DataGridView4.CurrentCell = DataGridView4[5, num12];
					break;
				}
				break;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		checked
		{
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
				DataGridView4.Rows[num2].Cells[5].Value = DataGridView4.Rows[num2].Cells[5].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[40].Value = DataGridView4.Rows[num2].Cells[40].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[6].Value = DataGridView4.Rows[num2].Cells[6].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[7].Value = DataGridView4.Rows[num2].Cells[7].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[8].Value = DataGridView4.Rows[num2].Cells[8].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[9].Value = DataGridView4.Rows[num2].Cells[9].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[10].Value = DataGridView4.Rows[num2].Cells[10].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[12].Value = DataGridView4.Rows[num2].Cells[12].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[41].Value = DataGridView4.Rows[num2].Cells[41].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[13].Value = DataGridView4.Rows[num2].Cells[13].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[14].Value = DataGridView4.Rows[num2].Cells[14].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[15].Value = DataGridView4.Rows[num2].Cells[15].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[16].Value = DataGridView4.Rows[num2].Cells[16].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[17].Value = DataGridView4.Rows[num2].Cells[17].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[18].Value = DataGridView4.Rows[num2].Cells[18].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[19].Value = DataGridView4.Rows[num2].Cells[19].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[20].Value = DataGridView4.Rows[num2].Cells[20].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[38].Value = DataGridView4.Rows[num2].Cells[38].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[39].Value = DataGridView4.Rows[num2].Cells[39].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[21].Value = DataGridView4.Rows[num2].Cells[21].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[36].Value = DataGridView4.Rows[num2].Cells[36].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[37].Value = DataGridView4.Rows[num2].Cells[37].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[22].Value = DataGridView4.Rows[num2].Cells[22].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[23].Value = DataGridView4.Rows[num2].Cells[23].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[24].Value = DataGridView4.Rows[num2].Cells[24].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[25].Value = DataGridView4.Rows[num2].Cells[25].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[35].Value = DataGridView4.Rows[num2].Cells[35].Value.ToString().Replace("'", "''");
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num2].Cells[0].Value, (object)"Add", false))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocAccountMain (SocAccountType, SocSubGroupId, SocGroupId, GrpMainId) values (2,'", DataGridView6.CurrentRow.Cells[0].Value), (object)" ','"), (object)""), DataGridView6.CurrentRow.Cells[3].Value), (object)"','"), (object)""), DataGridView6.CurrentRow.Cells[2].Value), (object)"')"));
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Insert Into SocMember (MemCode, Bldg, Wing, FlatType, FlatNo, Floor, Sqft, MemName, MemName1, MemName2, MemName3, NocDetail, ParkDetail, LaonDetail, Poss_Date, MemEmail, MemEmail1, MemEmail2, MemMobile, MemMobile1, MemMobile2, FamilyDetail, ServantDetail, BankName, DefaPart, Op_Prin, Op_Int, DrTR_Prin, DrTR_Int, CrTR_Prin, CrTR_Int, Cl_Prin, Cl_Int, IsTransfer, MemAddress ) values ('" + DataGridView4.Rows[num2].Cells[5].Value.ToString().Trim() + "','" + DataGridView4.Rows[num2].Cells[6].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[7].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[8].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[9].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[10].Value.ToString().Trim() + "','" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[11].Value)), 2)) + "', '" + DataGridView4.Rows[num2].Cells[12].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[13].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[14].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[15].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[16].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[17].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[18].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[19].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[20].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[38].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[39].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[21].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[36].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[37].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[22].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[23].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[24].Value.ToString().Trim() + "', '" + DataGridView4.Rows[num2].Cells[25].Value.ToString().Trim() + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[26].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[27].Value)), 2)) + "', 0, 0, 0, 0, '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[26].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[27].Value)), 2)) + "', '', '" + DataGridView4.Rows[num2].Cells[35].Value.ToString().Trim() + "') ";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocAccountMain order by SocAccountMainId asc", oleDbConnection);
					System.Data.DataTable dataTable = new System.Data.DataTable("SocAccountMain");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView7.DataSource = dataTable;
					lblAccountMainId.Text = Conversions.ToString((from DataGridViewRow T in DataGridView7.Rows
						select Conversions.ToInteger(T.Cells["SocAccountMainId"].Value)).Max());
					OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocMember order by SocMemId asc", oleDbConnection);
					System.Data.DataTable dataTable2 = new System.Data.DataTable("SocMember");
					oleDbDataAdapter2.Fill(dataTable2);
					DataGridView8.DataSource = dataTable2;
					lblAccountId.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
						select Conversions.ToInteger(T.Cells["SocMemId"].Value)).Max());
					cmdText = "update SocMember set SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + " where SocMemId =" + Conversions.ToString(Conversion.Val(lblAccountId.Text.Trim())) + "";
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Insert Into SocDescRep (AccId) values (" + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + ")";
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Insert Into SocBillMaster (SocMemId,BMasterNo) values ('" + lblAccountId.Text.Trim() + "','" + cmbSubTranType.Text.Trim() + "')";
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num2].Cells[0].Value, (object)"Update", false))
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					OleDbCommand oleDbCommand5 = new OleDbCommand();
					string cmdText2 = "update SocMember set MemCode = '" + DataGridView4.Rows[num2].Cells[5].Value.ToString().Trim() + "',Bldg = '" + DataGridView4.Rows[num2].Cells[6].Value.ToString().Trim() + "',Wing = '" + DataGridView4.Rows[num2].Cells[7].Value.ToString().Trim() + "',FlatType = '" + DataGridView4.Rows[num2].Cells[8].Value.ToString().Trim() + "',FlatNo = '" + DataGridView4.Rows[num2].Cells[9].Value.ToString().Trim() + "',Floor = '" + DataGridView4.Rows[num2].Cells[10].Value.ToString().Trim() + "',Sqft = " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[11].Value)), 2)) + ",MemName = '" + DataGridView4.Rows[num2].Cells[12].Value.ToString().Trim() + "',MemName1 = '" + DataGridView4.Rows[num2].Cells[13].Value.ToString().Trim() + "',MemName2 = '" + DataGridView4.Rows[num2].Cells[14].Value.ToString().Trim() + "',MemName3 = '" + DataGridView4.Rows[num2].Cells[15].Value.ToString().Trim() + "',NocDetail = '" + DataGridView4.Rows[num2].Cells[16].Value.ToString().Trim() + "',ParkDetail = '" + DataGridView4.Rows[num2].Cells[17].Value.ToString().Trim() + "',LaonDetail = '" + DataGridView4.Rows[num2].Cells[18].Value.ToString().Trim() + "',Poss_Date = '" + DataGridView4.Rows[num2].Cells[19].Value.ToString().Trim() + "',MemEmail = '" + DataGridView4.Rows[num2].Cells[20].Value.ToString().Trim() + "',MemEmail1 = '" + DataGridView4.Rows[num2].Cells[38].Value.ToString().Trim() + "',MemEmail2 = '" + DataGridView4.Rows[num2].Cells[39].Value.ToString().Trim() + "',MemMobile = '" + DataGridView4.Rows[num2].Cells[21].Value.ToString().Trim() + "',MemMobile1 = '" + DataGridView4.Rows[num2].Cells[36].Value.ToString().Trim() + "',MemMobile2 = '" + DataGridView4.Rows[num2].Cells[37].Value.ToString().Trim() + "',FamilyDetail = '" + DataGridView4.Rows[num2].Cells[22].Value.ToString().Trim() + "',ServantDetail = '" + DataGridView4.Rows[num2].Cells[23].Value.ToString().Trim() + "',BankName = '" + DataGridView4.Rows[num2].Cells[24].Value.ToString().Trim() + "',DefaPart = '" + DataGridView4.Rows[num2].Cells[25].Value.ToString().Trim() + "',Op_Prin = " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[26].Value)), 2)) + ",Op_Int = " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[27].Value)), 2)) + ",Cl_Prin = " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[32].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[26].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[42].Value)), 2)) + ",Cl_Int = " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[33].Value)), 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[27].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[43].Value)), 2)) + ",MemAddress = '" + DataGridView4.Rows[num2].Cells[35].Value.ToString().Trim() + "'where SocMemId =" + Conversions.ToString(Conversion.Val(DataGridView4.Rows[num2].Cells[4].Value.ToString().Trim())) + "";
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand6.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = "update SocTran set AccName = '" + DataGridView4.Rows[num2].Cells[12].Value.ToString().Trim() + "' where AccName = '" + DataGridView4.Rows[num2].Cells[41].Value.ToString().Trim() + "' and SocTranClass = 2";
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = "update SocTran set AccName1 = '" + DataGridView4.Rows[num2].Cells[5].Value.ToString().Trim() + "' where AccName1 = '" + DataGridView4.Rows[num2].Cells[40].Value.ToString().Trim() + "' and SocTranClass = 2";
					OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand8.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				num2++;
			}
			Close();
		}
	}

	private void DataGridView4_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[e.RowIndex].Cells[e.ColumnIndex].Value, (object)"", false))
		{
			DataGridView4.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "";
		}
	}

	private void frmImportMemberMaster_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		Button1.Enabled = true;
		btnAdd.Enabled = false;
		btnUpdate.Enabled = false;
		vbtnaddclick = 0;
		cmbGroup.Enabled = false;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= 'Bill' ) order by Sub_Abr asc", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocTranType");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView9.DataSource = dataTable;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.Rows[0].Selected = true;
		cmbSubTranType.DataSource = dataTable;
		cmbSubTranType.DisplayMember = "Sub_Abr";
		cmbSubTranType.ValueMember = "ID";
		if (DataGridView9.RowCount == 1)
		{
			cmbSubTranType.Enabled = false;
		}
		else
		{
			cmbSubTranType.Enabled = true;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
