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
using MauliModule7.My;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmImportMemberReceipt : Form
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

	[AccessedThroughProperty("txtStartNo")]
	private System.Windows.Forms.TextBox _txtStartNo;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("btnBackVerify")]
	private System.Windows.Forms.Button _btnBackVerify;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("mtxtBillDate")]
	private MaskedTextBox _mtxtBillDate;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("txtDateRange")]
	private System.Windows.Forms.TextBox _txtDateRange;

	[AccessedThroughProperty("txtDateRangeTo")]
	private System.Windows.Forms.TextBox _txtDateRangeTo;

	[AccessedThroughProperty("chkOtherLedger")]
	private System.Windows.Forms.CheckBox _chkOtherLedger;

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

	internal virtual System.Windows.Forms.TextBox txtStartNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStartNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStartNo = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label2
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

	internal virtual MaskedTextBox mtxtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtDate_Validated;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated -= value2;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Button btnBackVerify
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBackVerify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBackVerify_Click;
			if (_btnBackVerify != null)
			{
				_btnBackVerify.Click -= value2;
			}
			_btnBackVerify = value;
			if (_btnBackVerify != null)
			{
				_btnBackVerify.Click += value2;
			}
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

	internal virtual MaskedTextBox mtxtBillDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtBillDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtBillDate_Validated;
			if (_mtxtBillDate != null)
			{
				_mtxtBillDate.Validated -= value2;
			}
			_mtxtBillDate = value;
			if (_mtxtBillDate != null)
			{
				_mtxtBillDate.Validated += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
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

	internal virtual System.Windows.Forms.TextBox txtDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDateRange = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox txtDateRangeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDateRangeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDateRangeTo = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox chkOtherLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOtherLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkOtherLedger = value;
		}
	}

	public frmImportMemberReceipt()
	{
		base.Load += frmImportMemberReceipt_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmImportMemberReceipt));
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Button1 = new System.Windows.Forms.Button();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.lblAccountMainId = new System.Windows.Forms.Label();
		this.lblAccountId = new System.Windows.Forms.Label();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.txtDateRangeTo = new System.Windows.Forms.TextBox();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.txtDateRange = new System.Windows.Forms.TextBox();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.txtStartNo = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.btnBackVerify = new System.Windows.Forms.Button();
		this.mtxtBillDate = new System.Windows.Forms.MaskedTextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.chkOtherLedger = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).BeginInit();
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
		location = new System.Drawing.Point(1, 39);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(843, 527);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 20;
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(850, 217);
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
		this.grpVisible.Controls.Add(this.txtDateRangeTo);
		this.grpVisible.Controls.Add(this.DataGridView10);
		this.grpVisible.Controls.Add(this.txtDateRange);
		this.grpVisible.Controls.Add(this.DataGridView11);
		this.grpVisible.Controls.Add(this.lblAccountId);
		this.grpVisible.Controls.Add(this.lblAccountMainId);
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView5);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(857, 364);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(123, 59);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 77;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Windows.Forms.TextBox textBox = this.txtDateRangeTo;
		location = new System.Drawing.Point(82, 35);
		textBox.Location = location;
		this.txtDateRangeTo.Name = "txtDateRangeTo";
		System.Windows.Forms.TextBox textBox2 = this.txtDateRangeTo;
		size = new System.Drawing.Size(32, 20);
		textBox2.Size = size;
		this.txtDateRangeTo.TabIndex = 87;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView10.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView10;
		location = new System.Drawing.Point(66, 37);
		dataGridView17.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		this.DataGridView10.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView10;
		size = new System.Drawing.Size(10, 10);
		dataGridView18.Size = size;
		this.DataGridView10.TabIndex = 86;
		System.Windows.Forms.TextBox textBox3 = this.txtDateRange;
		location = new System.Drawing.Point(85, 9);
		textBox3.Location = location;
		this.txtDateRange.Name = "txtDateRange";
		System.Windows.Forms.TextBox textBox4 = this.txtDateRange;
		size = new System.Drawing.Size(32, 20);
		textBox4.Size = size;
		this.txtDateRange.TabIndex = 86;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView11.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
		this.DataGridView11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView11;
		location = new System.Drawing.Point(34, 38);
		dataGridView19.Location = location;
		this.DataGridView11.Name = "DataGridView11";
		this.DataGridView11.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView11;
		size = new System.Drawing.Size(10, 10);
		dataGridView20.Size = size;
		this.DataGridView11.TabIndex = 87;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView21 = this.DataGridView9;
		location = new System.Drawing.Point(50, 37);
		dataGridView21.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		this.DataGridView9.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView22 = this.DataGridView9;
		size = new System.Drawing.Size(10, 11);
		dataGridView22.Size = size;
		this.DataGridView9.TabIndex = 77;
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
		location = new System.Drawing.Point(10, 17);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(106, 13);
		label6.Size = size;
		this.Label1.TabIndex = 79;
		this.Label1.Text = "Starting Receipt  No.";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Windows.Forms.TextBox textBox5 = this.txtStartNo;
		location = new System.Drawing.Point(118, 13);
		textBox5.Location = location;
		this.txtStartNo.Name = "txtStartNo";
		System.Windows.Forms.TextBox textBox6 = this.txtStartNo;
		size = new System.Drawing.Size(94, 20);
		textBox6.Size = size;
		this.txtStartNo.TabIndex = 80;
		this.txtStartNo.Text = "1";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(220, 17);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label2.TabIndex = 81;
		this.Label2.Text = "Date";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(269, 12);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(85, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 82;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.btnBackVerify.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnBackVerify;
		location = new System.Drawing.Point(850, 147);
		button9.Location = location;
		this.btnBackVerify.Name = "btnBackVerify";
		System.Windows.Forms.Button button10 = this.btnBackVerify;
		size = new System.Drawing.Size(130, 60);
		button10.Size = size;
		this.btnBackVerify.TabIndex = 83;
		this.btnBackVerify.Text = "Back to Verify Data";
		this.btnBackVerify.UseVisualStyleBackColor = true;
		this.mtxtBillDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtBillDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtBillDate;
		location = new System.Drawing.Point(453, 12);
		maskedTextBox3.Location = location;
		this.mtxtBillDate.Mask = "00/00/0000";
		this.mtxtBillDate.Name = "mtxtBillDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtBillDate;
		size = new System.Drawing.Size(85, 22);
		maskedTextBox4.Size = size;
		this.mtxtBillDate.TabIndex = 85;
		this.mtxtBillDate.ValidatingType = typeof(System.DateTime);
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(378, 17);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(69, 13);
		label10.Size = size;
		this.Label3.TabIndex = 84;
		this.Label3.Text = "Last Bill Date";
		this.chkOtherLedger.AutoSize = true;
		this.chkOtherLedger.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkOtherLedger;
		location = new System.Drawing.Point(596, 15);
		checkBox.Location = location;
		this.chkOtherLedger.Name = "chkOtherLedger";
		System.Windows.Forms.CheckBox checkBox2 = this.chkOtherLedger;
		size = new System.Drawing.Size(88, 17);
		checkBox2.Size = size;
		this.chkOtherLedger.TabIndex = 86;
		this.chkOtherLedger.Text = "Other Ledger";
		this.chkOtherLedger.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.chkOtherLedger);
		this.Controls.Add(this.mtxtBillDate);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.btnBackVerify);
		this.Controls.Add(this.mtxtDate);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtStartNo);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmImportMemberReceipt";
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		txtDateRange.Text = "DATE(" + Constant.socFYSTART.Year + "," + Constant.socFYSTART.Month + "," + Constant.socFYSTART.Day + ")";
		txtDateRangeTo.Text = "DATE(" + Constant.socFYEND.Year + "," + Constant.socFYEND.Month + "," + Constant.socFYEND.Day + ")";
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		System.Data.DataTable dataTable = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.SocMemId, SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.Floor, SocMember.Sqft, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocMember.NocDetail, SocMember.ParkDetail, SocMember.LaonDetail, SocMember.Poss_Date, SocMember.MemEmail, SocMember.MemMobile, SocMember.FamilyDetail, SocMember.ServantDetail, SocMember.BankName, SocMember.DefaPart, SocMember.Op_Prin, SocMember.Op_Int, SocMember.DrTR_Prin, SocMember.DrTR_Int, SocMember.CrTR_Prin, SocMember.CrTR_Int, SocMember.Cl_Prin, SocMember.Cl_Int, SocMember.IsTransfer, SocMember.MemAddress, SocMember.MemMobile1, SocMember.MemMobile2, SocMember.MemEmail1, SocMember.MemEmail2 FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId ORDER BY SocMember.MemCode", oleDbConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter2 = (chkOtherLedger.Checked ? new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId<>" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection) : new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection));
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		checked
		{
			int num2;
			int num4;
			if (Operators.CompareString(mtxtBillDate.Text.ToString(), "  /  /", false) != 0)
			{
				Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtBillDate.Text);
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
				System.Data.DataTable dataTable3 = new System.Data.DataTable("SocTran");
				oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MBil') AND ((SocTran.SocTranDate)=#" + Constant.dateRangeto + "#) AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", oleDbConnection);
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView9.DataSource = dataTable3;
				DataGridView9.ReadOnly = true;
				DataGridView9.RowHeadersVisible = false;
				DataGridView9.AllowUserToAddRows = false;
				oleDbConnection.Close();
				OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter();
				System.Data.DataTable dataTable4 = new System.Data.DataTable("SocTran");
				oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", oleDbConnection);
				oleDbDataAdapter4.Fill(dataTable4);
				DataGridView11.DataSource = dataTable4;
				DataGridView11.ReadOnly = true;
				DataGridView11.RowHeadersVisible = false;
				DataGridView11.AllowUserToAddRows = false;
				oleDbConnection.Close();
				DataGridView10.RowHeadersVisible = false;
				DataGridView10.AllowUserToAddRows = false;
				DataGridView10.ColumnCount = 10;
				DataGridView10.RowCount = 0;
				int num = DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num3 = num2;
					num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataGridView10.Rows.Add();
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value);
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[9].Value);
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = "0";
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[3].Value = "0";
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[4].Value = "0";
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[5].Value = "0";
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[6].Value = "0";
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[23].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[24].Value)), 2);
					int num5 = DataGridView9.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), DataGridView9.Rows[num6].Cells[10].Value.ToString().Trim(), false) == 0)
						{
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[7].Value);
							DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num6].Cells[13].Value);
						}
						num6++;
					}
					double num8 = 0.0;
					double num9 = 0.0;
					num8 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[23].Value)), 2);
					num9 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[24].Value)), 2);
					int num10 = DataGridView11.RowCount - 1;
					int num11 = 0;
					while (true)
					{
						int num12 = num11;
						num4 = num10;
						if (num12 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), DataGridView11.Rows[num11].Cells[1].Value.ToString().Trim(), false) == 0)
						{
							num8 = Math.Round(num8, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView11.Rows[num11].Cells[3].Value)), 2);
							num9 = Math.Round(num9, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView11.Rows[num11].Cells[2].Value)), 2);
						}
						num11++;
					}
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[5].Value = num8 + num9;
					DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[6].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[DataGridView10.RowCount - 1].Cells[2].Value)) + Conversion.Val((object)(num8 + num9)), 2);
					num2++;
				}
			}
			object value = Missing.Value;
			Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
			Workbook workbook = application.Workbooks.Add(RuntimeHelpers.GetObjectValue(value));
			Worksheet worksheet = (Worksheet)workbook.Sheets["sheet1"];
			worksheet.Cells[1, 1] = "REC NO.      ";
			worksheet.Cells[1, 2] = "DATE         ";
			worksheet.Cells[1, 3] = "MEMBER CODE  ";
			worksheet.Cells[1, 4] = "MEMBER NAME  ";
			worksheet.Cells[1, 5] = "CASH/BANK CODE";
			worksheet.Cells[1, 6] = "AMOUNT       ";
			worksheet.Cells[1, 7] = "INST.TYPE    ";
			worksheet.Cells[1, 8] = "CHQ NO       ";
			worksheet.Cells[1, 9] = "CHQ. DATE    ";
			worksheet.Cells[1, 10] = "DRAWN ON                         ";
			worksheet.Cells[1, 11] = "AGST.BILL NO                     ";
			worksheet.Cells[1, 12] = "PARTICULAR 1                     ";
			worksheet.Cells[1, 13] = "PARTICULAR 2                     ";
			if (Operators.CompareString(mtxtBillDate.Text, "  /  /", false) != 0)
			{
				worksheet.Cells[1, 14] = "BILL NO. ";
				worksheet.Cells[1, 15] = "BILL AMOUNT";
				worksheet.Cells[1, 16] = "TOTAL DUES";
			}
			worksheet.Cells[1, 17] = "CASH/BANK";
			worksheet.Cells[1, 18] = "MEMBER CODE RANGE";
			worksheet.Cells[1, 19] = "MEMBER NAME";
			int num13 = DataGridView1.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num14 = num2;
				num4 = num13;
				if (num14 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 2, 18] = "'" + DataGridView1[2, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 19] = "'" + DataGridView1[9, num2].Value.ToString();
				worksheet.Cells.Select();
				num2++;
			}
			int num15 = DataGridView2.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num16 = num2;
				num4 = num15;
				if (num16 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 2, 17] = "'" + DataGridView2[3, num2].Value.ToString();
				worksheet.Cells.Select();
				num2++;
			}
			int num17 = DataGridView10.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num18 = num2;
				num4 = num17;
				if (num18 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 2, 25] = "'" + DataGridView10[0, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 26] = "'" + DataGridView10[1, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 27] = mtxtBillDate.Text;
				worksheet.Cells[num2 + 2, 28] = DataGridView10[3, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 29] = DataGridView10[4, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 30] = DataGridView10[5, num2].Value.ToString();
				worksheet.Cells.Select();
				num2++;
			}
			num2 = 0;
			int num19;
			do
			{
				worksheet.Cells[num2 + 2, 1] = Conversion.Val(txtStartNo.Text) + (double)num2;
				if (Operators.CompareString(mtxtDate.Text, "  /  /", false) != 0)
				{
					worksheet.Cells[num2 + 2, 2] = mtxtDate.Text;
				}
				NewLateBinding.LateSetComplex(worksheet.Cells[num2 + 2, 4], (Type)null, "Formula", new object[1] { "=VLOOKUP(C" + (num2 + 2).ToString().Trim() + ",$R$1:$S$600,2,FALSE" }, (string[])null, (Type[])null, false, true);
				worksheet.Cells[num2 + 2, 5] = "'" + DataGridView2[3, 0].Value.ToString();
				worksheet.Cells[num2 + 2, 6] = 0;
				worksheet.Cells[num2 + 2, 7] = "Cheque No.";
				if (Operators.CompareString(mtxtBillDate.Text.ToString(), "  /  /", false) != 0)
				{
					NewLateBinding.LateSetComplex(worksheet.Cells[num2 + 2, 14], (Type)null, "Formula", new object[1] { "=VLOOKUP(C" + (num2 + 2).ToString().Trim() + ",$Y$1:$AD$700,4,FALSE" }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num2 + 2, 15], (Type)null, "Formula", new object[1] { "=VLOOKUP(C" + (num2 + 2).ToString().Trim() + ",$Y$1:$AD$700,5,FALSE" }, (string[])null, (Type[])null, false, true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num2 + 2, 16], (Type)null, "Formula", new object[1] { "=VLOOKUP(C" + (num2 + 2).ToString().Trim() + ",$Y$1:$AD$700,6,FALSE" }, (string[])null, (Type[])null, false, true);
					worksheet.Cells[num2 + 2, 20] = "Bill No. : ";
					worksheet.Cells[num2 + 2, 21] = " - Dated " + mtxtBillDate.Text;
					worksheet.Cells[num2 + 2, 22] = "On A/c.";
					NewLateBinding.LateSetComplex(worksheet.Cells[num2 + 2, 23], (Type)null, "Formula", new object[1] { "=T" + (num2 + 2) + " & N" + (num2 + 2) + " & U" + (num2 + 2) }, (string[])null, (Type[])null, false, true);
				}
				worksheet.Cells.Select();
				num2++;
				num19 = num2;
				num4 = 99;
			}
			while (num19 <= num4);
			Range range = (Range)worksheet.Cells[1, 1];
			Validation validation = ((_Worksheet)worksheet).get_Range((object)"E2", (object)"E101").Validation;
			validation.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET($Q$2:$Q$600,0,0," + Conversions.ToString(DataGridView2.RowCount) + ")", Missing.Value);
			validation = null;
			Validation validation2 = ((_Worksheet)worksheet).get_Range((object)"C2", (object)"C101").Validation;
			validation2.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET($R$2:$R$600,0,0," + Conversions.ToString(DataGridView1.RowCount) + ")", Missing.Value);
			validation2 = null;
			Validation validation3 = ((_Worksheet)worksheet).get_Range((object)"B2", (object)"B101").Validation;
			validation3.Add(XlDVType.xlValidateCustom, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=AND(B2>=" + txtDateRange.Text.ToString().Trim() + ",B2<=" + txtDateRangeTo.Text.ToString().Trim() + ")", Missing.Value);
			validation3 = null;
			if (Operators.CompareString(mtxtBillDate.Text.ToString(), "  /  /", false) != 0)
			{
				Validation validation4 = ((_Worksheet)worksheet).get_Range((object)"K2", (object)"K101").Validation;
				validation4.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=$V2:$W2", Missing.Value);
				validation4 = null;
			}
			application.DisplayAlerts = false;
			workbook.SaveAs(Constant.socDataPath + "\\MemberReceipt.xls", XlFileFormat.xlWorkbookNormal, RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), XlSaveAsAccessMode.xlExclusive, RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value));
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
		Workbook workbook = application.Workbooks.Open(Constant.socDataPath + "\\MemberReceipt.xls", Missing.Value, false, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Sheets["sheet1"];
		Worksheet worksheet2 = worksheet;
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Size", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		worksheet2.Cells.Select();
		worksheet2.Cells.EntireColumn.NumberFormat = "@";
		NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["B:B", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "NumberFormat", new object[1] { "dd/mm/yyyy" }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["G:M", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "NumberFormat", new object[1] { "@" }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["Q:AE", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Hidden", new object[1] { true }, (string[])null, (Type[])null, false, true);
		worksheet2 = null;
		Worksheet worksheet3 = worksheet;
		worksheet3.Cells.Locked = false;
		NewLateBinding.LateSetComplex(worksheet3.Columns[1, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 5 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[4, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 7], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 8], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 9], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 10], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 11], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 12], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 13], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 14], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 15], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 16], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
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
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source='" + Constant.socDataPath + "\\MemberReceipt.xls';Extended Properties=Excel 8.0;");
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
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[0].Value)))
					{
						DataGridView3.Rows[num2].Cells[0].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[1].Value)))
					{
						DataGridView3.Rows[num2].Cells[1].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[2].Value)))
					{
						DataGridView3.Rows[num2].Cells[2].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[3].Value)))
					{
						DataGridView3.Rows[num2].Cells[3].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[4].Value)))
					{
						DataGridView3.Rows[num2].Cells[4].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[5].Value)))
					{
						DataGridView3.Rows[num2].Cells[5].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[6].Value)))
					{
						DataGridView3.Rows[num2].Cells[6].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[7].Value)))
					{
						DataGridView3.Rows[num2].Cells[7].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[8].Value)))
					{
						DataGridView3.Rows[num2].Cells[8].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[9].Value)))
					{
						DataGridView3.Rows[num2].Cells[9].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[10].Value)))
					{
						DataGridView3.Rows[num2].Cells[10].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[11].Value)))
					{
						DataGridView3.Rows[num2].Cells[11].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[12].Value)))
					{
						DataGridView3.Rows[num2].Cells[12].Value = "";
					}
					if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[5].Value)) > 0.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[0].Value)) > 0.0))
					{
						DataGridView4.Rows.Add();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = DataGridView3.Rows[num2].Cells[0].Value.ToString();
						if (Strings.Len(DataGridView3.Rows[num2].Cells[1].Value.ToString()) >= 10)
						{
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = DataGridView3.Rows[num2].Cells[1].Value.ToString().Trim().Substring(0, 10);
						}
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = DataGridView3.Rows[num2].Cells[2].Value.ToString();
						int num5 = 0;
						string value = "";
						int num6 = DataGridView2.RowCount - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							num4 = num6;
							if (num8 > num4)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num2].Cells[4].Value, DataGridView2.Rows[num7].Cells[3].Value, false))
							{
								num5++;
								value = Conversions.ToString(DataGridView2.Rows[num7].Cells[2].Value);
							}
							num7++;
						}
						if (num5 != 1)
						{
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = DataGridView2.Rows[0].Cells[3].Value.ToString();
						}
						else
						{
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = value;
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = DataGridView3.Rows[num2].Cells[4].Value.ToString();
						}
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[6].Value = DataGridView3.Rows[num2].Cells[5].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[7].Value = DataGridView3.Rows[num2].Cells[6].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[8].Value = DataGridView3.Rows[num2].Cells[7].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[9].Value = DataGridView3.Rows[num2].Cells[8].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[10].Value = DataGridView3.Rows[num2].Cells[9].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[11].Value = DataGridView3.Rows[num2].Cells[10].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[12].Value = DataGridView3.Rows[num2].Cells[11].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[13].Value = DataGridView3.Rows[num2].Cells[12].Value.ToString();
					}
					num2++;
				}
				vbtnaddclick = 1;
			}
			DataGridView4.Columns[0].HeaderText = "Rct.No.";
			DataGridView4.Columns[1].HeaderText = "Date";
			DataGridView4.Columns[2].HeaderText = "Member Code";
			DataGridView4.Columns[3].HeaderText = "Member Name";
			DataGridView4.Columns[4].HeaderText = "Cash/Bank Code";
			DataGridView4.Columns[5].HeaderText = "Cash/Bank Name";
			DataGridView4.Columns[6].HeaderText = "Amount";
			DataGridView4.Columns[7].HeaderText = "Inst.Type";
			DataGridView4.Columns[8].HeaderText = "Chq. No.";
			DataGridView4.Columns[9].HeaderText = "Chq. Date";
			DataGridView4.Columns[10].HeaderText = "Drawn on";
			DataGridView4.Columns[11].HeaderText = "Agst Bill No";
			DataGridView4.Columns[12].HeaderText = "Particular 1";
			DataGridView4.Columns[13].HeaderText = "Particular 2";
			DataGridView4.Columns[14].Visible = false;
			DataGridView4.Columns[3].ReadOnly = true;
			DataGridView4.Columns[5].ReadOnly = true;
			VerifyData();
		}
	}

	public DataSet VerifyData()
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MRct') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView5.DataSource = dataTable;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		checked
		{
			int num2 = DataGridView4.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 <= num5)
				{
					num = 0;
					int num6 = DataGridView4.RowCount - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						num5 = num6;
						if (num8 > num5)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num3].Cells[0].Value, DataGridView4.Rows[num7].Cells[0].Value, false))
						{
							num++;
						}
						num7++;
					}
					if (num > 1)
					{
						Interaction.MsgBox((object)"Duplicate Receipt No.", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
						DataGridView4.Focus();
						DataGridView4.Rows[num3].Cells[0].Selected = true;
						DataGridView4.CurrentCell = DataGridView4[0, num3];
						break;
					}
					num3++;
					continue;
				}
				int num9 = DataGridView4.RowCount - 1;
				int num10 = 0;
				while (true)
				{
					int num11 = num10;
					num5 = num9;
					if (num11 <= num5)
					{
						num = 0;
						int num12 = DataGridView5.RowCount - 1;
						int num13 = 0;
						while (true)
						{
							int num14 = num13;
							num5 = num12;
							if (num14 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num10].Cells[0].Value, DataGridView5.Rows[num13].Cells[7].Value, false))
							{
								num++;
							}
							num13++;
						}
						if (num > 0)
						{
							Interaction.MsgBox((object)"Duplicate Receipt No.", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
							DataGridView4.Focus();
							DataGridView4.Rows[num10].Cells[0].Selected = true;
							DataGridView4.CurrentCell = DataGridView4[0, num10];
							break;
						}
						num10++;
						continue;
					}
					int num15 = DataGridView4.RowCount - 1;
					int num16 = 0;
					while (true)
					{
						int num17 = num16;
						num5 = num15;
						if (num17 <= num5)
						{
							num = 0;
							if (!Information.IsDate(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num16].Cells[1].Value)))
							{
								num = 1;
							}
							if (num > 0)
							{
								Interaction.MsgBox((object)"Invalid Date", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
								DataGridView4.Focus();
								DataGridView4.Rows[num16].Cells[1].Selected = true;
								DataGridView4.CurrentCell = DataGridView4[1, num16];
								break;
							}
							GeneralValidation generalValidation = new GeneralValidation();
							if (!generalValidation.Vdate(DataGridView4.Rows[num16].Cells[1].Value.ToString()))
							{
								DataGridView4.Focus();
								DataGridView4.Rows[num16].Cells[1].Selected = true;
								DataGridView4.CurrentCell = DataGridView4[1, num16];
								break;
							}
							if (!generalValidation.VdateRange(Conversions.ToDate(DataGridView4.Rows[num16].Cells[1].Value)))
							{
								DataGridView4.Focus();
								DataGridView4.Rows[num16].Cells[1].Selected = true;
								DataGridView4.CurrentCell = DataGridView4[1, num16];
								break;
							}
							num16++;
							continue;
						}
						int num18 = DataGridView4.RowCount - 1;
						int num19 = 0;
						while (true)
						{
							int num20 = num19;
							num5 = num18;
							if (num20 <= num5)
							{
								int num21 = 0;
								string value = "";
								int num22 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
								int num23 = 0;
								while (true)
								{
									int num24 = num23;
									num5 = num22;
									if (num24 > num5)
									{
										break;
									}
									if (Operators.CompareString(DataGridView4.Rows[num19].Cells[2].Value.ToString().Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num23].Cells[7].Value.ToString().Trim(), false) == 0)
									{
										value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num23].Cells[14].Value.ToString().Trim();
										num21++;
									}
									num23++;
								}
								if (num21 != 1)
								{
									Interaction.MsgBox((object)"Invalid Member Code", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
									DataGridView4.Focus();
									DataGridView4.Rows[num19].Cells[2].Selected = true;
									DataGridView4.CurrentCell = DataGridView4[2, num19];
									break;
								}
								DataGridView4.Rows[num19].Cells[3].Value = value;
								num19++;
								continue;
							}
							int num25 = DataGridView4.RowCount - 1;
							int num26 = 0;
							while (true)
							{
								int num27 = num26;
								num5 = num25;
								if (num27 <= num5)
								{
									num = 0;
									string value2 = "";
									int num28 = DataGridView2.RowCount - 1;
									int num29 = 0;
									while (true)
									{
										int num30 = num29;
										num5 = num28;
										if (num30 > num5)
										{
											break;
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num26].Cells[4].Value, DataGridView2.Rows[num29].Cells[2].Value, false))
										{
											num++;
											value2 = Conversions.ToString(DataGridView2.Rows[num29].Cells[3].Value);
										}
										num29++;
									}
									if (num != 1)
									{
										Interaction.MsgBox((object)"Invalid Cash/Bank", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
										DataGridView4.Focus();
										DataGridView4.Rows[num26].Cells[4].Selected = true;
										DataGridView4.CurrentCell = DataGridView4[4, num26];
										break;
									}
									DataGridView4.Rows[num26].Cells[5].Value = value2;
									num26++;
									continue;
								}
								int num31 = DataGridView4.RowCount - 1;
								int num32 = 0;
								while (true)
								{
									int num33 = num32;
									num5 = num31;
									if (num33 <= num5)
									{
										if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num32].Cells[6].Value)))
										{
											Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
											DataGridView4.Focus();
											DataGridView4.Rows[num32].Cells[6].Selected = true;
											DataGridView4.CurrentCell = DataGridView4[6, num32];
											break;
										}
										num32++;
										continue;
									}
									DataGridView4.ReadOnly = true;
									btnAdd.Enabled = false;
									btnUpdate.Enabled = true;
									btnBackVerify.Enabled = true;
									break;
								}
								break;
							}
							break;
						}
						break;
					}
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
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		checked
		{
			int num = DataGridView4.RowCount - 1;
			int num2 = 0;
			int num8 = default(int);
			int num9 = default(int);
			int num10 = default(int);
			int num11 = default(int);
			double num12 = default(double);
			double num13 = default(double);
			int num21 = default(int);
			int num22 = default(int);
			int num23 = default(int);
			int num24 = default(int);
			int num25 = default(int);
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView4.Rows[num2].Cells[3].Value = DataGridView4.Rows[num2].Cells[3].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[5].Value = DataGridView4.Rows[num2].Cells[5].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[7].Value = DataGridView4.Rows[num2].Cells[7].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[8].Value = DataGridView4.Rows[num2].Cells[8].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[9].Value = DataGridView4.Rows[num2].Cells[9].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[10].Value = DataGridView4.Rows[num2].Cells[10].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[11].Value = DataGridView4.Rows[num2].Cells[11].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[12].Value = DataGridView4.Rows[num2].Cells[12].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num2].Cells[13].Value = DataGridView4.Rows[num2].Cells[13].Value.ToString().Replace("'", "''");
				int num5 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.CompareString(DataGridView4.Rows[num2].Cells[2].Value.ToString().Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[7].Value.ToString().Trim(), false) == 0)
					{
						num8 = Conversions.ToInteger(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[0].Value.ToString().Trim());
						num9 = Conversions.ToInteger(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[2].Value.ToString().Trim());
						num10 = Conversions.ToInteger(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[3].Value.ToString().Trim());
						num11 = Conversions.ToInteger(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[4].Value.ToString().Trim());
						num12 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[28].Value);
						num13 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[29].Value);
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) <= #" + Constant.dateRangeto + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode HAVING (((SocMember.MemCode)='" + DataGridView4.Rows[num2].Cells[2].Value.ToString().Trim() + "')) ORDER BY SocMember.MemCode asc", oleDbConnection);
						System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
						oleDbDataAdapter.Fill(dataTable);
						DataGridView6.DataSource = dataTable;
						DataGridView6.ReadOnly = true;
						DataGridView6.RowHeadersVisible = false;
						DataGridView6.AllowUserToAddRows = false;
						oleDbConnection.Close();
						int num14 = DataGridView6.RowCount - 1;
						int num15 = 0;
						while (true)
						{
							int num16 = num15;
							num4 = num14;
							if (num16 > num4)
							{
								break;
							}
							num12 = Math.Round(num12, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num15].Cells[3].Value)), 2);
							num13 = Math.Round(num13, 2) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[num15].Cells[2].Value)), 2);
							num15++;
						}
					}
					num6++;
				}
				double value;
				double value2;
				if (Operators.CompareString(Constant.SocIntprio, "Interest First", false) == 0)
				{
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value)) <= num13)
					{
						value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value)), 2);
						value2 = 0.0;
					}
					else
					{
						value = Math.Round(Conversion.Val((object)num13), 2);
						value2 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value)) - num13, 2);
					}
				}
				else if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value)) <= num12)
				{
					value = 0.0;
					value2 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value)), 2);
				}
				else if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[4].Value)) - num12 <= num13)
				{
					value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value)) - num12, 2);
					value2 = Math.Round(num12, 2);
				}
				else
				{
					value = Math.Round(num13, 2);
					value2 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value)) - num13, 2);
				}
				value = Math.Round(value, 2);
				value2 = Math.Round(value2, 2);
				double num17 = Math.Round(Conversion.Val((object)value), 2) + Math.Round(Conversion.Val((object)value2), 2);
				int num18 = DataGridView2.RowCount - 1;
				int num19 = 0;
				while (true)
				{
					int num20 = num19;
					num4 = num18;
					if (num20 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num2].Cells[4].Value, DataGridView2.Rows[num19].Cells[2].Value, false))
					{
						num21 = Conversions.ToInteger(DataGridView2.Rows[num19].Cells[0].Value);
						num22 = Conversions.ToInteger(DataGridView2.Rows[num19].Cells[1].Value);
						num23 = Conversions.ToInteger(DataGridView2.Rows[num19].Cells[18].Value);
						num24 = Conversions.ToInteger(DataGridView2.Rows[num19].Cells[19].Value);
						num25 = Conversions.ToInteger(DataGridView2.Rows[num19].Cells[20].Value);
					}
					num19++;
				}
				DataGridView4.Rows[num2].Cells[1].Value = MyProject.Forms.frmSocietyDetail.Chdate(DataGridView4.Rows[num2].Cells[1].Value.ToString());
				string text = "";
				int num26 = 1;
				string text2 = DataGridView4.Rows[num2].Cells[9].Value.ToString().Trim();
				string text3 = DataGridView4.Rows[num2].Cells[12].Value.ToString().Trim();
				if (Operators.CompareString(DataGridView4.Rows[num2].Cells[10].Value.ToString().Trim(), "", false) != 0)
				{
					text2 = text2 + "-" + DataGridView4.Rows[num2].Cells[10].Value.ToString().Trim();
				}
				if (Operators.CompareString(DataGridView4.Rows[num2].Cells[11].Value.ToString().Trim(), "", false) != 0)
				{
					text2 = text2 + "-" + DataGridView4.Rows[num2].Cells[11].Value.ToString().Trim();
				}
				if (Operators.CompareString(DataGridView4.Rows[num2].Cells[13].Value.ToString().Trim(), "", false) != 0)
				{
					text3 = text3 + " " + DataGridView4.Rows[num2].Cells[13].Value.ToString().Trim();
				}
				text = "Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName, Accname1, MainAccount, InstName ) values (2,'" + num22 + " ','" + num23 + "','" + num24 + "','" + num25 + "','MRct','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[0].Value))) + "','" + DataGridView4.Rows[num2].Cells[1].Value.ToString() + "','" + Conversions.ToString(Math.Round(Conversion.Val(value.ToString()), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(value2.ToString()), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(num17.ToString()), 2)) + "','" + DataGridView4.Rows[num2].Cells[8].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[9].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[10].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[11].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[12].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[13].Value.ToString() + "','','" + DataGridView4.Rows[num2].Cells[5].Value.ToString() + " ','" + DataGridView4.Rows[num2].Cells[2].Value.ToString() + " ','Y','" + DataGridView4.Rows[num2].Cells[7].Value.ToString() + " ')";
				OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				text = "update SocAccount set Cl_Bal = Cl_Bal+ " + Conversions.ToString(Conversion.Val(num17.ToString().Trim())) + ", Tr_Db = Tr_Db + " + Conversions.ToString(Conversion.Val(num17.ToString().Trim())) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(num21.ToString())) + "";
				OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
				text = "Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, MainAccount, InstName ) values (2,'" + Conversions.ToString(Conversion.Val(num8.ToString())) + " ','" + Conversions.ToString(Conversion.Val(num9.ToString())) + "','" + Conversions.ToString(Conversion.Val(num10.ToString())) + "','" + Conversions.ToString(Conversion.Val(num11.ToString())) + "','MRct','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[0].Value))) + "','" + DataGridView4.Rows[num2].Cells[1].Value.ToString() + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(value.ToString()), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(value2.ToString()), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(num17.ToString()), 2)) + "','" + DataGridView4.Rows[num2].Cells[8].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[9].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[10].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[11].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[12].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[13].Value.ToString() + "','','N','" + DataGridView4.Rows[num2].Cells[7].Value.ToString() + " ')";
				OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
				text = "update SocDescRep set ChqNo = '" + DataGridView4.Rows[num2].Cells[8].Value.ToString() + "',ChqDt = '" + DataGridView4.Rows[num2].Cells[9].Value.ToString() + "',BankName = '" + DataGridView4.Rows[num2].Cells[10].Value.ToString() + "',PartyName = '" + DataGridView4.Rows[num2].Cells[11].Value.ToString() + "',AccPart = '" + DataGridView4.Rows[num2].Cells[12].Value.ToString() + "',AccPart1 = '" + DataGridView4.Rows[num2].Cells[13].Value.ToString() + "',InstName = '" + DataGridView4.Rows[num2].Cells[7].Value.ToString() + "' where AccId =" + Conversions.ToString(Conversion.Val(num8.ToString())) + "";
				OleDbCommand oleDbCommand4 = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
				text = "update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(value2.ToString()), 2)) + ", Cl_Int = Cl_Int - " + Conversions.ToString(Math.Round(Conversion.Val(value.ToString()), 2)) + ", CrTR_Prin = CrTR_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(value2.ToString()), 2)) + ", CrTR_Int = CrTR_Int + " + Conversions.ToString(Math.Round(Conversion.Val(value.ToString()), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(num8.ToString())) + "";
				OleDbCommand oleDbCommand5 = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
				text = "Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + num22.ToString().Trim() + " ','" + DataGridView4.Rows[num2].Cells[1].Value.ToString() + "','2','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[0].Value))) + "','1','N','" + DataGridView4.Rows[num2].Cells[1].Value.ToString() + "','MRct','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[0].Value))) + "','" + DataGridView4.Rows[num2].Cells[2].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[3].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[8].Value.ToString() + "','" + Conversions.ToString(Math.Round(Conversion.Val(num17.ToString()), 2)) + "','0','" + text2 + "','" + text3 + "','')";
				oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
				num26++;
				text = "Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(Conversion.Val(num8.ToString())) + " ','" + DataGridView4.Rows[num2].Cells[1].Value.ToString() + "','2','" + Conversions.ToString(Conversion.Val(DataGridView4.Rows[num2].Cells[0].Value.ToString())) + "','" + DataGridView4.Rows[num2].Cells[1].Value.ToString() + "','MRct','" + Conversions.ToString(Conversion.Val(DataGridView4.Rows[num2].Cells[0].Value.ToString())) + "','" + DataGridView4.Rows[num2].Cells[4].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[5].Value.ToString() + "','" + Conversions.ToString(Math.Round(Conversion.Val(value2.ToString()), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(value.ToString()), 2)) + "','0','" + Conversions.ToString(Math.Round(Conversion.Val(num17.ToString()), 2)) + "','" + DataGridView4.Rows[num2].Cells[8].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[9].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[10].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[11].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[12].Value.ToString() + "','" + DataGridView4.Rows[num2].Cells[13].Value.ToString() + "','')";
				oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
				text = "Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(num8.ToString())) + " ','MRct','" + Conversions.ToString(Conversion.Val(DataGridView4.Rows[num2].Cells[0].Value.ToString())) + "','" + DataGridView4.Rows[num2].Cells[1].Value.ToString() + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(value2.ToString()), 2)) + "','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(value.ToString()), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(num17.ToString()), 2)) + "','0')";
				oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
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

	private void frmImportMemberReceipt_Load(object sender, EventArgs e)
	{
		Constant.dateRangeto = Constant.socFYEND.ToString();
		grpVisible.Visible = false;
		Button1.Enabled = true;
		btnAdd.Enabled = false;
		btnUpdate.Enabled = false;
		btnBackVerify.Enabled = false;
		vbtnaddclick = 0;
		chkOtherLedger.Checked = false;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MRct') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView7.DataSource = dataTable;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		if (DataGridView7.RowCount > 0)
		{
			txtStartNo.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView7.Rows
				select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max() + 1));
		}
		else
		{
			txtStartNo.Text = Conversions.ToString(1);
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void mtxtDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (Operators.CompareString(mtxtDate.Text.ToString(), "  /  /", false) != 0 && !generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
		{
			mtxtDate.Focus();
		}
	}

	private void btnBackVerify_Click(object sender, EventArgs e)
	{
		DataGridView4.ReadOnly = false;
		DataGridView4.Columns[13].Visible = false;
		DataGridView4.Columns[14].Visible = false;
		DataGridView4.Columns[3].ReadOnly = true;
		DataGridView4.Columns[5].ReadOnly = true;
		btnAdd.Enabled = true;
		btnUpdate.Enabled = false;
		btnBackVerify.Enabled = false;
	}

	private void mtxtBillDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (Operators.CompareString(mtxtBillDate.Text.ToString(), "  /  /", false) != 0 && !generalValidation.VdateRange(Conversions.ToDate(mtxtBillDate.Text)))
		{
			mtxtBillDate.Focus();
		}
	}
}
