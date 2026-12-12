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
public class frmImportPayment : Form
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

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("DataGridView12")]
	private DataGridView _DataGridView12;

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

	internal virtual System.Windows.Forms.Label Label4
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
			EventHandler value2 = cmbSubTranType_SelectedIndexChanged;
			if (_cmbSubTranType != null)
			{
				_cmbSubTranType.SelectedIndexChanged -= value2;
			}
			_cmbSubTranType = value;
			if (_cmbSubTranType != null)
			{
				_cmbSubTranType.SelectedIndexChanged += value2;
			}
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

	public frmImportPayment()
	{
		base.Load += frmImportPayment_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmImportPayment));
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
		this.Label3 = new System.Windows.Forms.Label();
		this.mtxtBillDate = new System.Windows.Forms.MaskedTextBox();
		this.txtDateRange = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.txtStartNo = new System.Windows.Forms.TextBox();
		this.btnBackVerify = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.DataGridView12 = new System.Windows.Forms.DataGridView();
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).BeginInit();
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
		this.grpVisible.Controls.Add(this.DataGridView12);
		this.grpVisible.Controls.Add(this.txtDateRangeTo);
		this.grpVisible.Controls.Add(this.DataGridView10);
		this.grpVisible.Controls.Add(this.Label3);
		this.grpVisible.Controls.Add(this.mtxtBillDate);
		this.grpVisible.Controls.Add(this.txtDateRange);
		this.grpVisible.Controls.Add(this.Label2);
		this.grpVisible.Controls.Add(this.DataGridView11);
		this.grpVisible.Controls.Add(this.lblAccountId);
		this.grpVisible.Controls.Add(this.mtxtDate);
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
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(18, 47);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(69, 13);
		label6.Size = size;
		this.Label3.TabIndex = 84;
		this.Label3.Text = "Last Bill Date";
		this.mtxtBillDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtBillDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtBillDate;
		location = new System.Drawing.Point(77, 9);
		maskedTextBox.Location = location;
		this.mtxtBillDate.Mask = "00/00/0000";
		this.mtxtBillDate.Name = "mtxtBillDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtBillDate;
		size = new System.Drawing.Size(22, 22);
		maskedTextBox2.Size = size;
		this.mtxtBillDate.TabIndex = 85;
		this.mtxtBillDate.ValidatingType = typeof(System.DateTime);
		System.Windows.Forms.TextBox textBox3 = this.txtDateRange;
		location = new System.Drawing.Point(85, 9);
		textBox3.Location = location;
		this.txtDateRange.Name = "txtDateRange";
		System.Windows.Forms.TextBox textBox4 = this.txtDateRange;
		size = new System.Drawing.Size(32, 20);
		textBox4.Size = size;
		this.txtDateRange.TabIndex = 86;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(6, 19);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label2.TabIndex = 81;
		this.Label2.Text = "Date";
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
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDate;
		location = new System.Drawing.Point(34, 22);
		maskedTextBox3.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDate;
		size = new System.Drawing.Size(26, 22);
		maskedTextBox4.Size = size;
		this.mtxtDate.TabIndex = 82;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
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
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Windows.Forms.TextBox textBox5 = this.txtStartNo;
		location = new System.Drawing.Point(251, 9);
		textBox5.Location = location;
		this.txtStartNo.Name = "txtStartNo";
		System.Windows.Forms.TextBox textBox6 = this.txtStartNo;
		size = new System.Drawing.Size(147, 20);
		textBox6.Size = size;
		this.txtStartNo.TabIndex = 80;
		this.txtStartNo.Text = "1";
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
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(34, 11);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(130, 16);
		label10.Size = size;
		this.Label4.TabIndex = 109;
		this.Label4.Text = "Starting Voucher No.";
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSubTranType;
		location = new System.Drawing.Point(167, 8);
		comboBox.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSubTranType;
		size = new System.Drawing.Size(75, 21);
		comboBox2.Size = size;
		this.cmbSubTranType.TabIndex = 108;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView12.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
		this.DataGridView12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView23 = this.DataGridView12;
		location = new System.Drawing.Point(56, 24);
		dataGridView23.Location = location;
		this.DataGridView12.Name = "DataGridView12";
		this.DataGridView12.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView24 = this.DataGridView12;
		size = new System.Drawing.Size(10, 10);
		dataGridView24.Size = size;
		this.DataGridView12.TabIndex = 88;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.cmbSubTranType);
		this.Controls.Add(this.btnBackVerify);
		this.Controls.Add(this.txtStartNo);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmImportPayment";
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
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).EndInit();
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
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId,SocAccount.* FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1) order by SocAccount.AccCode asc", oleDbConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId,SocAccount.* FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1) order by SocAccount.AccName asc", oleDbConnection);
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
		System.Data.DataTable dataTable3 = new System.Data.DataTable("SocAccountMain");
		oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId,SocAccount.* FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by SocAccount.AccCode asc", oleDbConnection);
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView2.DataSource = dataTable3;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter();
		System.Data.DataTable dataTable4 = new System.Data.DataTable("VendorDetail");
		oleDbDataAdapter4 = new OleDbDataAdapter("SELECT VendorDetail.ID, VendorDetail.SrNo, VendorDetail.VendorName FROM VendorDetail ORDER BY VendorDetail.VendorName", oleDbConnection);
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView12.DataSource = dataTable4;
		DataGridView12.ReadOnly = true;
		DataGridView12.RowHeadersVisible = false;
		DataGridView12.AllowUserToAddRows = false;
		oleDbConnection.Close();
		object value = Missing.Value;
		Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
		Workbook workbook = application.Workbooks.Add(RuntimeHelpers.GetObjectValue(value));
		Worksheet worksheet = (Worksheet)workbook.Sheets["Sheet1"];
		worksheet.Cells[1, 1] = "VOU. NO.      ";
		worksheet.Cells[1, 2] = "DATE          ";
		worksheet.Cells[1, 3] = "CASH/BANK CODE/NAME (Cr.)";
		worksheet.Cells[1, 4] = "CHQ NO.";
		worksheet.Cells[1, 5] = "CHQ. DATE";
		worksheet.Cells[1, 6] = "BILL NO.";
		worksheet.Cells[1, 7] = "PERSON NAME                      ";
		worksheet.Cells[1, 8] = "PARTICULAR 1                     ";
		worksheet.Cells[1, 9] = "PARTICULAR 2                     ";
		worksheet.Cells[1, 10] = "TRAN. AMOUNT";
		worksheet.Cells[1, 11] = "SEARCH BY";
		worksheet.Cells[1, 12] = "ACCODE1";
		worksheet.Cells[1, 13] = "AMOUNT1";
		worksheet.Cells[1, 14] = "ACCODE2";
		worksheet.Cells[1, 15] = "AMOUNT2";
		worksheet.Cells[1, 16] = "ACCODE3";
		worksheet.Cells[1, 17] = "AMOUNT3";
		worksheet.Cells[1, 18] = "ACCODE4";
		worksheet.Cells[1, 19] = "AMOUNT4";
		worksheet.Cells[1, 20] = "ACCODE5";
		worksheet.Cells[1, 21] = "AMOUNT5";
		checked
		{
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 2, 26] = "'" + DataGridView1[5, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 27] = "'" + DataGridView1[5, num2].Value.ToString().Trim() + " - " + DataGridView1[6, num2].Value.ToString().Trim();
				worksheet.Cells.Select();
				num2++;
			}
			int num5 = DataGridView3.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num6 = num2;
				num4 = num5;
				if (num6 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 2, 28] = "'" + DataGridView3[5, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 29] = "'" + DataGridView3[6, num2].Value.ToString().Trim() + " - " + DataGridView3[5, num2].Value.ToString().Trim();
				worksheet.Cells.Select();
				num2++;
			}
			int num7 = DataGridView2.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num8 = num2;
				num4 = num7;
				if (num8 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 2, 30] = "'" + DataGridView2[5, num2].Value.ToString();
				worksheet.Cells[num2 + 2, 31] = "'" + DataGridView2[5, num2].Value.ToString().Trim() + " - " + DataGridView2[6, num2].Value.ToString().Trim();
				worksheet.Cells.Select();
				num2++;
			}
			int num9 = DataGridView12.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num10 = num2;
				num4 = num9;
				if (num10 > num4)
				{
					break;
				}
				worksheet.Cells[num2 + 2, 32] = "'" + DataGridView12[2, num2].Value.ToString();
				worksheet.Cells.Select();
				num2++;
			}
			num2 = 0;
			int num11;
			do
			{
				worksheet.Cells[num2 + 2, 1] = Conversion.Val(txtStartNo.Text) + (double)num2;
				NewLateBinding.LateSetComplex(worksheet.Cells[num2 + 2, 10], (Type)null, "Formula", new object[1] { "=M" + (num2 + 2) + "+O" + (num2 + 2) + "+Q" + (num2 + 2) + "+S" + (num2 + 2) + "+U" + (num2 + 2) }, (string[])null, (Type[])null, false, true);
				worksheet.Cells[num2 + 2, 11] = "Codewise";
				worksheet.Names.Add("Codewise", "=Sheet1!$AA$2:$AA$600", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				worksheet.Names.Add("Namewise", "=Sheet1!$AC$2:$AC$600", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				worksheet.Cells.Select();
				num2++;
				num11 = num2;
				num4 = 99;
			}
			while (num11 <= num4);
			Range range = (Range)worksheet.Cells[1, 1];
			Validation validation = ((_Worksheet)worksheet).get_Range((object)"B2", (object)"B101").Validation;
			validation.Add(XlDVType.xlValidateCustom, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=AND(B2>=" + txtDateRange.Text.ToString().Trim() + ",B2<=" + txtDateRangeTo.Text.ToString().Trim() + ")", Missing.Value);
			validation = null;
			Validation validation2 = ((_Worksheet)worksheet).get_Range((object)"C2", (object)"C101").Validation;
			validation2.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET($AE$2:$AE$600,0,0," + Conversions.ToString(DataGridView2.RowCount) + ")", Missing.Value);
			validation2 = null;
			Validation validation3 = ((_Worksheet)worksheet).get_Range((object)"L2", (object)"L101").Validation;
			validation3.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET(INDIRECT(K2),0,0," + Conversions.ToString(DataGridView1.RowCount) + ")", Missing.Value);
			validation3 = null;
			Validation validation4 = ((_Worksheet)worksheet).get_Range((object)"N2", (object)"N101").Validation;
			validation4.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET(INDIRECT(K2),0,0," + Conversions.ToString(DataGridView1.RowCount) + ")", Missing.Value);
			validation4 = null;
			Validation validation5 = ((_Worksheet)worksheet).get_Range((object)"P2", (object)"P101").Validation;
			validation5.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET(INDIRECT(K2),0,0," + Conversions.ToString(DataGridView1.RowCount) + ")", Missing.Value);
			validation5 = null;
			Validation validation6 = ((_Worksheet)worksheet).get_Range((object)"R2", (object)"R101").Validation;
			validation6.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET(INDIRECT(K2),0,0," + Conversions.ToString(DataGridView1.RowCount) + ")", Missing.Value);
			validation6 = null;
			Validation validation7 = ((_Worksheet)worksheet).get_Range((object)"T2", (object)"T101").Validation;
			validation7.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET(INDIRECT(K2),0,0," + Conversions.ToString(DataGridView1.RowCount) + ")", Missing.Value);
			validation7 = null;
			Validation validation8 = ((_Worksheet)worksheet).get_Range((object)"K2", (object)"K101").Validation;
			validation8.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "Codewise,Namewise", Missing.Value);
			validation8 = null;
			Validation validation9 = ((_Worksheet)worksheet).get_Range((object)"G2", (object)"G101").Validation;
			validation9.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=OFFSET($AF$2:$AF$600,0,0," + Conversions.ToString(DataGridView12.RowCount) + ")", Missing.Value);
			validation9 = null;
			application.DisplayAlerts = false;
			workbook.SaveAs(Constant.socDataPath + "\\Paymentxls.xls", XlFileFormat.xlWorkbookNormal, RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), XlSaveAsAccessMode.xlExclusive, RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value), RuntimeHelpers.GetObjectValue(value));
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
		Workbook workbook = application.Workbooks.Open(Constant.socDataPath + "\\Paymentxls.xls", Missing.Value, false, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Sheets["Sheet1"];
		Worksheet worksheet2 = worksheet;
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Size", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		worksheet2.Cells.Select();
		worksheet2.Cells.EntireColumn.NumberFormat = "@";
		NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["B:B", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "NumberFormat", new object[1] { "dd/mm/yyyy" }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Columns["G:M", Missing.Value], (Type)null, "EntireColumn", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "NumberFormat", new object[1] { "@" }, (string[])null, (Type[])null, false, true);
		worksheet2 = null;
		Worksheet worksheet3 = worksheet;
		worksheet3.Cells.Locked = false;
		NewLateBinding.LateSetComplex(worksheet3.Columns[1, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 1], (Type)null, "ColumnWidth", new object[1] { 12 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 2], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 3], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 4], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 5], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 6], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 7], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 8], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 9], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 10], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Columns[10, Missing.Value], (Type)null, "Locked", new object[1] { true }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 11], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 12], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 13], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 14], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 15], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 16], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 17], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 18], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 19], (Type)null, "ColumnWidth", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
		NewLateBinding.LateSetComplex(worksheet3.Cells[1, 20], (Type)null, "ColumnWidth", new object[1] { 25 }, (string[])null, (Type[])null, false, true);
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
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source='" + Constant.socDataPath + "\\Paymentxls.xls';Extended Properties=Excel 8.0;");
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select * from [Sheet1$]", oleDbConnection);
				oleDbDataAdapter.TableMappings.Add("Table", "Net-informations.com");
				DataSet dataSet = new DataSet();
				oleDbDataAdapter.Fill(dataSet);
				DataGridView7.DataSource = dataSet.Tables[0];
				oleDbConnection.Close();
				DataGridView7.ReadOnly = true;
				DataGridView7.RowHeadersVisible = false;
				DataGridView7.AllowUserToAddRows = false;
				DataGridView4.RowHeadersVisible = false;
				DataGridView4.AllowUserToAddRows = false;
				DataGridView4.ColumnCount = 26;
				int num = DataGridView7.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[0].Value)))
					{
						DataGridView7.Rows[num2].Cells[0].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[1].Value)))
					{
						DataGridView7.Rows[num2].Cells[1].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[2].Value)))
					{
						DataGridView7.Rows[num2].Cells[2].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[3].Value)))
					{
						DataGridView7.Rows[num2].Cells[3].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[4].Value)))
					{
						DataGridView7.Rows[num2].Cells[4].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[5].Value)))
					{
						DataGridView7.Rows[num2].Cells[5].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[6].Value)))
					{
						DataGridView7.Rows[num2].Cells[6].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[7].Value)))
					{
						DataGridView7.Rows[num2].Cells[7].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[8].Value)))
					{
						DataGridView7.Rows[num2].Cells[8].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[9].Value)))
					{
						DataGridView7.Rows[num2].Cells[9].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[10].Value)))
					{
						DataGridView7.Rows[num2].Cells[10].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[11].Value)))
					{
						DataGridView7.Rows[num2].Cells[11].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12].Value)))
					{
						DataGridView7.Rows[num2].Cells[12].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[13].Value)))
					{
						DataGridView7.Rows[num2].Cells[13].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[14].Value)))
					{
						DataGridView7.Rows[num2].Cells[14].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[15].Value)))
					{
						DataGridView7.Rows[num2].Cells[15].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[16].Value)))
					{
						DataGridView7.Rows[num2].Cells[16].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[17].Value)))
					{
						DataGridView7.Rows[num2].Cells[17].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[18].Value)))
					{
						DataGridView7.Rows[num2].Cells[18].Value = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[19].Value)))
					{
						DataGridView7.Rows[num2].Cells[19].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[20].Value)))
					{
						DataGridView7.Rows[num2].Cells[20].Value = 0;
					}
					if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[14].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[16].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[18].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[20].Value)) > 0.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[0].Value)) > 0.0))
					{
						DataGridView4.Rows.Add();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = DataGridView7.Rows[num2].Cells[0].Value.ToString();
						if (Strings.Len(DataGridView7.Rows[num2].Cells[1].Value.ToString()) >= 10)
						{
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = DataGridView7.Rows[num2].Cells[1].Value.ToString().Trim().Substring(0, 10);
						}
						int num5 = 0;
						string value = "";
						string value2 = "";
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
							if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[num2].Cells[2].Value, (object)(DataGridView2.Rows[num7].Cells[5].Value.ToString().Trim() + " - " + DataGridView2.Rows[num7].Cells[6].Value.ToString().Trim()), false))
							{
								num5++;
								value = Conversions.ToString(DataGridView2.Rows[num7].Cells[5].Value);
								value2 = Conversions.ToString(DataGridView2.Rows[num7].Cells[6].Value);
							}
							num7++;
						}
						if (num5 != 1)
						{
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = DataGridView2.Rows[0].Cells[5].Value.ToString();
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[3].Value = DataGridView2.Rows[0].Cells[6].Value.ToString();
						}
						else
						{
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = value;
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[3].Value = value2;
						}
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[4].Value = DataGridView7.Rows[num2].Cells[3].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[5].Value = DataGridView7.Rows[num2].Cells[4].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[6].Value = DataGridView7.Rows[num2].Cells[5].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[7].Value = DataGridView7.Rows[num2].Cells[6].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[8].Value = DataGridView7.Rows[num2].Cells[7].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[9].Value = DataGridView7.Rows[num2].Cells[8].Value.ToString();
						DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[9].Value);
						int num9 = 0;
						int num10;
						do
						{
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[11 + num9 * 3].Value = "";
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[12 + num9 * 3].Value = "";
							DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[13 + num9 * 3].Value = 0;
							num9++;
							num10 = num9;
							num4 = 4;
						}
						while (num10 <= num4);
						if (Operators.CompareString(DataGridView7.Rows[num2].Cells[10].Value.ToString(), "Codewise", false) == 0)
						{
							int num11 = 0;
							int num15;
							do
							{
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12 + 2 * num11].Value)) != 0.0)
								{
									value = "";
									value2 = "";
									num5 = 0;
									int num12 = DataGridView1.RowCount - 1;
									int num13 = 0;
									while (true)
									{
										int num14 = num13;
										num4 = num12;
										if (num14 > num4)
										{
											break;
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[num2].Cells[11 + 2 * num11].Value, (object)(DataGridView1.Rows[num13].Cells[5].Value.ToString().Trim() + " - " + DataGridView1.Rows[num13].Cells[6].Value.ToString().Trim()), false))
										{
											num5++;
											value = Conversions.ToString(DataGridView1.Rows[num13].Cells[5].Value);
											value2 = Conversions.ToString(DataGridView1.Rows[num13].Cells[6].Value);
										}
										num13++;
									}
									if (num5 != 1)
									{
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[11 + 3 * num11].Value = DataGridView1.Rows[0].Cells[5].Value.ToString();
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[12 + 3 * num11].Value = DataGridView1.Rows[0].Cells[6].Value.ToString();
									}
									else
									{
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[11 + 3 * num11].Value = value;
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[12 + 3 * num11].Value = value2;
									}
									DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[13 + 3 * num11].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12 + 2 * num11].Value);
								}
								num11++;
								num15 = num11;
								num4 = 4;
							}
							while (num15 <= num4);
						}
						else
						{
							int num16 = 0;
							int num20;
							do
							{
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12 + 2 * num16].Value)) != 0.0)
								{
									value = "";
									value2 = "";
									num5 = 0;
									int num17 = DataGridView1.RowCount - 1;
									int num18 = 0;
									while (true)
									{
										int num19 = num18;
										num4 = num17;
										if (num19 > num4)
										{
											break;
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[num2].Cells[11 + 2 * num16].Value, (object)(DataGridView3.Rows[num18].Cells[6].Value.ToString().Trim() + " - " + DataGridView3.Rows[num18].Cells[5].Value.ToString().Trim()), false))
										{
											num5++;
											value = Conversions.ToString(DataGridView3.Rows[num18].Cells[5].Value);
											value2 = Conversions.ToString(DataGridView3.Rows[num18].Cells[6].Value);
										}
										num18++;
									}
									if (num5 != 1)
									{
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[11 + 3 * num16].Value = DataGridView3.Rows[0].Cells[5].Value.ToString();
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[12 + 3 * num16].Value = DataGridView3.Rows[0].Cells[6].Value.ToString();
									}
									else
									{
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[11 + 3 * num16].Value = value;
										DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[12 + 3 * num16].Value = value2;
									}
									DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[13 + 3 * num16].Value = RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12 + 2 * num16].Value);
								}
								num16++;
								num20 = num16;
								num4 = 4;
							}
							while (num20 <= num4);
						}
					}
					num2++;
				}
				vbtnaddclick = 1;
			}
			DataGridView4.Columns[0].HeaderText = "Vou. No.";
			DataGridView4.Columns[1].HeaderText = "Date";
			DataGridView4.Columns[2].HeaderText = "Cash/Bank Code";
			DataGridView4.Columns[3].HeaderText = "Cash/Bank Name";
			DataGridView4.Columns[4].HeaderText = "Chq. No.";
			DataGridView4.Columns[5].HeaderText = "Chq. Date";
			DataGridView4.Columns[6].HeaderText = "Bill No.";
			DataGridView4.Columns[7].HeaderText = "Person Name";
			DataGridView4.Columns[8].HeaderText = "Particular 1";
			DataGridView4.Columns[9].HeaderText = "Particular 2";
			DataGridView4.Columns[10].HeaderText = "Tran. Amount";
			DataGridView4.Columns[11].HeaderText = "A/c Code1";
			DataGridView4.Columns[12].HeaderText = "Account Name1";
			DataGridView4.Columns[13].HeaderText = "Amount1";
			DataGridView4.Columns[14].HeaderText = "A/c Code2";
			DataGridView4.Columns[15].HeaderText = "Account Name2";
			DataGridView4.Columns[16].HeaderText = "Amount2";
			DataGridView4.Columns[17].HeaderText = "A/c Code3";
			DataGridView4.Columns[18].HeaderText = "Account Name3";
			DataGridView4.Columns[19].HeaderText = "Amount3";
			DataGridView4.Columns[20].HeaderText = "A/c Code4";
			DataGridView4.Columns[21].HeaderText = "Account Name4";
			DataGridView4.Columns[22].HeaderText = "Amount4";
			DataGridView4.Columns[23].HeaderText = "A/c Code5";
			DataGridView4.Columns[24].HeaderText = "Account Name5";
			DataGridView4.Columns[25].HeaderText = "Amount5";
			DataGridView4.Columns[3].ReadOnly = true;
			DataGridView4.Columns[10].ReadOnly = true;
			DataGridView4.Columns[12].ReadOnly = true;
			DataGridView4.Columns[15].ReadOnly = true;
			DataGridView4.Columns[18].ReadOnly = true;
			DataGridView4.Columns[21].ReadOnly = true;
			DataGridView4.Columns[24].ReadOnly = true;
			VerifyData();
		}
	}

	public DataSet VerifyData()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		checked
		{
			int num2 = DataGridView6.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(cmbSubTranType.Text.Trim(), DataGridView6.Rows[num3].Cells[3].Value.ToString().Trim(), false) == 0)
				{
					num++;
				}
				num3++;
			}
			if (num == 0)
			{
				Interaction.MsgBox((object)"Invalid Transaction Type", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
				cmbSubTranType.Focus();
			}
			else
			{
				int num6 = 0;
				OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (((SocTran.SocTranType)='Pymt') AND ((SocTran.SubTranType)='" + cmbSubTranType.Text.Trim() + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection);
				System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView8.DataSource = dataTable;
				DataGridView8.ReadOnly = true;
				DataGridView8.RowHeadersVisible = false;
				DataGridView8.AllowUserToAddRows = false;
				int num7 = DataGridView4.RowCount - 1;
				int num8 = 0;
				while (true)
				{
					int num9 = num8;
					int num5 = num7;
					if (num9 <= num5)
					{
						num6 = 0;
						int num10 = DataGridView4.RowCount - 1;
						int num11 = 0;
						while (true)
						{
							int num12 = num11;
							num5 = num10;
							if (num12 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num8].Cells[0].Value, DataGridView4.Rows[num11].Cells[0].Value, false))
							{
								num6++;
							}
							num11++;
						}
						if (num6 > 1)
						{
							Interaction.MsgBox((object)"Duplicate Payment No.", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
							DataGridView4.Focus();
							DataGridView4.Rows[num8].Cells[0].Selected = true;
							DataGridView4.CurrentCell = DataGridView4[0, num8];
							break;
						}
						num8++;
						continue;
					}
					int num13 = DataGridView4.RowCount - 1;
					int num14 = 0;
					while (true)
					{
						int num15 = num14;
						num5 = num13;
						if (num15 <= num5)
						{
							num6 = 0;
							int num16 = DataGridView8.RowCount - 1;
							int num17 = 0;
							while (true)
							{
								int num18 = num17;
								num5 = num16;
								if (num18 > num5)
								{
									break;
								}
								if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num14].Cells[0].Value, DataGridView8.Rows[num17].Cells[7].Value, false))
								{
									num6++;
								}
								num17++;
							}
							if (num6 > 0)
							{
								Interaction.MsgBox((object)"Duplicate Payment No.", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
								DataGridView4.Focus();
								DataGridView4.Rows[num14].Cells[0].Selected = true;
								DataGridView4.CurrentCell = DataGridView4[0, num14];
								break;
							}
							num14++;
							continue;
						}
						int num19 = DataGridView4.RowCount - 1;
						int num20 = 0;
						while (true)
						{
							int num21 = num20;
							num5 = num19;
							if (num21 <= num5)
							{
								num6 = 0;
								if (!Information.IsDate(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num20].Cells[1].Value)))
								{
									num6 = 1;
								}
								if (num6 > 0)
								{
									Interaction.MsgBox((object)"Invalid Date", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
									DataGridView4.Focus();
									DataGridView4.Rows[num20].Cells[1].Selected = true;
									DataGridView4.CurrentCell = DataGridView4[1, num20];
									break;
								}
								GeneralValidation generalValidation = new GeneralValidation();
								if (!generalValidation.Vdate(DataGridView4.Rows[num20].Cells[1].Value.ToString()))
								{
									DataGridView4.Focus();
									DataGridView4.Rows[num20].Cells[1].Selected = true;
									DataGridView4.CurrentCell = DataGridView4[1, num20];
									break;
								}
								if (!generalValidation.VdateRange(Conversions.ToDate(DataGridView4.Rows[num20].Cells[1].Value)))
								{
									DataGridView4.Focus();
									DataGridView4.Rows[num20].Cells[1].Selected = true;
									DataGridView4.CurrentCell = DataGridView4[1, num20];
									break;
								}
								num20++;
								continue;
							}
							int num22 = DataGridView4.RowCount - 1;
							int num23 = 0;
							while (true)
							{
								int num24 = num23;
								num5 = num22;
								if (num24 <= num5)
								{
									num6 = 0;
									string value = "";
									int num25 = DataGridView2.RowCount - 1;
									int num26 = 0;
									while (true)
									{
										int num27 = num26;
										num5 = num25;
										if (num27 > num5)
										{
											break;
										}
										if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num23].Cells[2].Value, DataGridView2.Rows[num26].Cells[5].Value, false))
										{
											num6++;
											value = Conversions.ToString(DataGridView2.Rows[num26].Cells[6].Value);
										}
										num26++;
									}
									if (num6 != 1)
									{
										Interaction.MsgBox((object)"Invalid Cash/Bank", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
										DataGridView4.Focus();
										DataGridView4.Rows[num23].Cells[2].Selected = true;
										DataGridView4.CurrentCell = DataGridView4[2, num23];
										break;
									}
									DataGridView4.Rows[num23].Cells[3].Value = value;
									num23++;
									continue;
								}
								int num28 = DataGridView4.RowCount - 1;
								int num29 = 0;
								while (true)
								{
									int num30 = num29;
									num5 = num28;
									if (num30 <= num5)
									{
										int num31 = 0;
										while (true)
										{
											num6 = 0;
											string value2 = "";
											if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num29].Cells[13 + 3 * num31].Value)) != 0.0)
											{
												int num32 = DataGridView1.RowCount - 1;
												int num33 = 0;
												while (true)
												{
													int num34 = num33;
													num5 = num32;
													if (num34 > num5)
													{
														break;
													}
													if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num29].Cells[11 + 3 * num31].Value, DataGridView1.Rows[num33].Cells[5].Value, false))
													{
														num6++;
														value2 = Conversions.ToString(DataGridView1.Rows[num33].Cells[6].Value);
													}
													num33++;
												}
												if (num6 != 1)
												{
													break;
												}
												DataGridView4.Rows[num29].Cells[12 + 3 * num31].Value = value2;
											}
											num31++;
											int num35 = num31;
											num5 = 4;
											if (num35 <= num5)
											{
												continue;
											}
											goto IL_089e;
										}
										Interaction.MsgBox((object)"Invalid Account Code", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
										DataGridView4.Focus();
										DataGridView4.Rows[num29].Cells[11 + 3 * num31].Selected = true;
										DataGridView4.CurrentCell = DataGridView4[11 + 3 * num31, num29];
										break;
									}
									int num36 = DataGridView4.RowCount - 1;
									int num37 = 0;
									while (true)
									{
										int num38 = num37;
										num5 = num36;
										if (num38 <= num5)
										{
											int num39 = 0;
											while (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num37].Cells[13 + 3 * num39].Value)))
											{
												num39++;
												int num40 = num39;
												num5 = 4;
												if (num40 <= num5)
												{
													continue;
												}
												goto IL_0988;
											}
											Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
											DataGridView4.Focus();
											DataGridView4.Rows[num37].Cells[13 + 3 * num39].Selected = true;
											DataGridView4.CurrentCell = DataGridView4[13 + 3 * num39, num37];
											break;
										}
										int num41 = DataGridView4.RowCount - 1;
										int num42 = 0;
										while (true)
										{
											int num43 = num42;
											num5 = num41;
											if (num43 > num5)
											{
												break;
											}
											num6 = 0;
											int num44 = DataGridView12.RowCount - 1;
											int num45 = 0;
											while (true)
											{
												int num46 = num45;
												num5 = num44;
												if (num46 > num5)
												{
													break;
												}
												if (Operators.CompareString(DataGridView4.Rows[num42].Cells[7].Value.ToString().Trim(), DataGridView12.Rows[num45].Cells[2].Value.ToString().Trim(), false) == 0)
												{
													num6++;
												}
												num45++;
											}
											if (num6 == 0)
											{
												Interaction.MsgBox((object)"Invalid Vendor Code", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
											}
											num42++;
										}
										DataGridView4.ReadOnly = true;
										cmbSubTranType.Enabled = false;
										btnAdd.Enabled = false;
										btnUpdate.Enabled = true;
										btnBackVerify.Enabled = true;
										break;
										IL_0988:
										DataGridView4.Rows[num37].Cells[10].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num37].Cells[13].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num37].Cells[16].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num37].Cells[19].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num37].Cells[22].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num37].Cells[25].Value));
										if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num37].Cells[10].Value)) < 0.0)
										{
											Interaction.MsgBox((object)"Invalid Amount", (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
											break;
										}
										num37++;
									}
									break;
									IL_089e:
									num29++;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= 'Pymt' ) order by Sub_Abr asc", oleDbConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocTranType");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView9.DataSource = dataTable;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.Rows[0].Selected = true;
		int num = 0;
		checked
		{
			int num2 = DataGridView9.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(cmbSubTranType.Text.Trim(), DataGridView9.Rows[num3].Cells[3].Value.ToString().Trim(), false) == 0)
				{
					num = 1;
				}
				num3++;
			}
			if (num == 0)
			{
				Interaction.MsgBox((object)"Voucher Type Not Match! Try again.", (MsgBoxStyle)0, (object)null);
				cmbSubTranType.Focus();
				return;
			}
			int num6 = DataGridView4.RowCount - 1;
			int num7 = 0;
			int num12 = default(int);
			int num13 = default(int);
			int num14 = default(int);
			int num15 = default(int);
			int num16 = default(int);
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				DataGridView4.Rows[num7].Cells[3].Value = DataGridView4.Rows[num7].Cells[3].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[4].Value = DataGridView4.Rows[num7].Cells[4].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[5].Value = DataGridView4.Rows[num7].Cells[5].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[6].Value = DataGridView4.Rows[num7].Cells[6].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[7].Value = DataGridView4.Rows[num7].Cells[7].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[8].Value = DataGridView4.Rows[num7].Cells[8].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[9].Value = DataGridView4.Rows[num7].Cells[9].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[12].Value = DataGridView4.Rows[num7].Cells[12].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[15].Value = DataGridView4.Rows[num7].Cells[15].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[18].Value = DataGridView4.Rows[num7].Cells[18].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[21].Value = DataGridView4.Rows[num7].Cells[21].Value.ToString().Replace("'", "''");
				DataGridView4.Rows[num7].Cells[24].Value = DataGridView4.Rows[num7].Cells[24].Value.ToString().Replace("'", "''");
				int num9 = DataGridView2.RowCount - 1;
				int num10 = 0;
				while (true)
				{
					int num11 = num10;
					num5 = num9;
					if (num11 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num7].Cells[2].Value, DataGridView2.Rows[num10].Cells[5].Value, false))
					{
						num12 = Conversions.ToInteger(DataGridView2.Rows[num10].Cells[4].Value);
						num13 = Conversions.ToInteger(DataGridView2.Rows[num10].Cells[4].Value);
						num14 = Conversions.ToInteger(DataGridView2.Rows[num10].Cells[0].Value);
						num15 = Conversions.ToInteger(DataGridView2.Rows[num10].Cells[1].Value);
						num16 = Conversions.ToInteger(DataGridView2.Rows[num10].Cells[2].Value);
					}
					num10++;
				}
				double num17 = 0.0;
				double num18 = 0.0;
				int num19 = 0;
				int num20;
				do
				{
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13 + 3 * num19].Value)) > 0.0)
					{
						num17 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13 + 3 * num19].Value));
					}
					else
					{
						num18 = Math.Abs(num18 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13 + 3 * num19].Value)));
					}
					num19++;
					num20 = num19;
					num5 = 4;
				}
				while (num20 <= num5);
				string cmdText = "Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, SubTranType, SubTranNo, MainAccount) values (1,'" + num12.ToString().Trim() + "','" + num14.ToString().Trim() + "','" + num15.ToString().Trim() + "','" + num16.ToString().Trim() + "','Pymt','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','" + DataGridView4.Rows[num7].Cells[1].Value.ToString().Substring(0, 10) + "','0','0','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[10].Value)), 2)) + "','" + DataGridView4.Rows[num7].Cells[4].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[5].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[6].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[7].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[8].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[9].Value.ToString() + "','','" + DataGridView4.Rows[num7].Cells[3].Value.ToString() + "','" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[10].Value)), 2)) + "','" + cmbSubTranType.Text + "','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','Y')";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "update SocAccount set Cl_Bal = Cl_Bal - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[10].Value))) + ", Tr_Db = Tr_Db + " + Conversions.ToString(Math.Abs(Conversion.Val(num18.ToString().Trim()))) + ", Tr_Cr = Tr_Cr + " + Conversions.ToString(Conversion.Val(num17.ToString().Trim())) + " where SocAccountMainId =" + num12.ToString().Trim() + "";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
				int num21 = 0;
				string text = DataGridView4.Rows[num7].Cells[5].Value.ToString();
				string text2 = DataGridView4.Rows[num7].Cells[8].Value.ToString();
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[6].Value.ToString().Trim(), "", false) != 0)
				{
					text = Strings.Trim(text + " Bill No." + DataGridView4.Rows[num7].Cells[6].Value.ToString().Trim());
				}
				if (Operators.CompareString(DataGridView4.Rows[num7].Cells[9].Value.ToString().Trim(), "", false) != 0)
				{
					text2 = Strings.Trim(text2 + " " + DataGridView4.Rows[num7].Cells[9].Value.ToString().Trim());
				}
				int num22 = 0;
				int num28;
				do
				{
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13 + 3 * num22].Value)) != 0.0)
					{
						num21++;
						double num23 = 0.0;
						double num24 = 0.0;
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13 + 3 * num22].Value)) > 0.0)
						{
							num23 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13 + 3 * num22].Value));
						}
						else
						{
							num24 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[13 + 3 * num22].Value));
						}
						int num25 = DataGridView1.RowCount - 1;
						int num26 = 0;
						while (true)
						{
							int num27 = num26;
							num5 = num25;
							if (num27 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num7].Cells[11 + 3 * num22].Value, DataGridView1.Rows[num26].Cells[5].Value, false))
							{
								num12 = Conversions.ToInteger(DataGridView1.Rows[num26].Cells[4].Value);
								num14 = Conversions.ToInteger(DataGridView1.Rows[num26].Cells[0].Value);
								num15 = Conversions.ToInteger(DataGridView1.Rows[num26].Cells[1].Value);
								num16 = Conversions.ToInteger(DataGridView1.Rows[num26].Cells[2].Value);
							}
							num26++;
						}
						cmdText = "Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, SubTranType, SubTranNo, MainAccount ) values (1,'" + num12.ToString().Trim() + "','" + num14.ToString().Trim() + "','" + num15.ToString().Trim() + "','" + num16.ToString().Trim() + "','Pymt','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','" + DataGridView4.Rows[num7].Cells[1].Value.ToString().Substring(0, 10) + "','0','0','" + Conversions.ToString(Math.Round(Conversion.Val(num23.ToString().Trim()) - Conversion.Val(num24.ToString().Trim()), 2)) + "','" + DataGridView4.Rows[num7].Cells[4].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[5].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[6].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[7].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[8].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[9].Value.ToString() + "','','" + DataGridView4.Rows[num7].Cells[12 + 3 * num22].Value.ToString() + "','" + Conversions.ToString(Math.Round(Conversion.Val(num24.ToString().Trim()) - Conversion.Val(num23.ToString().Trim()), 2)) + "','" + cmbSubTranType.Text + "','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','N')";
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
						cmdText = "update SocAccount set Cl_Bal = Cl_Bal + " + Conversions.ToString(Conversion.Val(num23.ToString().Trim()) - Conversion.Val(num24.ToString().Trim())) + ", Tr_Db = Tr_Db + " + Conversions.ToString(Conversion.Val(num23.ToString().Trim())) + ", Tr_Cr = Tr_Cr + " + Conversions.ToString(Conversion.Val(num23.ToString().Trim())) + " where SocAccountMainId =" + num12.ToString().Trim() + "";
						oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand2.ExecuteNonQuery();
						oleDbConnection.Close();
						cmdText = "Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3, SubTranType, SubTranNo) values ('" + num13.ToString().Trim() + " ','" + DataGridView4.Rows[num7].Cells[1].Value.ToString().Substring(0, 10) + "','4','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','" + Conversions.ToString(Conversion.Val((object)num21)) + "','N','" + DataGridView4.Rows[num7].Cells[1].Value.ToString().Substring(0, 10) + "','Pymt','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','" + DataGridView4.Rows[num7].Cells[11 + 3 * num22].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[12 + 3 * num22].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[4].Value.ToString() + "','" + Conversions.ToString(Math.Round(Conversion.Val(num24.ToString().Trim()), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(num23.ToString().Trim()), 2)) + "','" + text + "','" + text2 + "','" + DataGridView4.Rows[num7].Cells[7].Value.ToString() + "','" + cmbSubTranType.Text + "','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "')";
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
						cmdText = "Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3, SubTranType, SubTranNo) values ('" + num12.ToString().Trim() + " ','" + DataGridView4.Rows[num7].Cells[1].Value.ToString().Substring(0, 10) + "','4','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','" + Conversions.ToString(Conversion.Val((object)num21)) + "','N','" + DataGridView4.Rows[num7].Cells[1].Value.ToString().Substring(0, 10) + "','Pymt','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "','" + DataGridView4.Rows[num7].Cells[2].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[3].Value.ToString() + "','" + DataGridView4.Rows[num7].Cells[4].Value.ToString() + "','" + Conversions.ToString(Math.Round(Conversion.Val(num23.ToString().Trim()), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(num24.ToString().Trim()), 2)) + "','" + text + "','" + text2 + "','" + DataGridView4.Rows[num7].Cells[7].Value.ToString() + "','" + cmbSubTranType.Text + "','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num7].Cells[0].Value))) + "')";
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					num22++;
					num28 = num22;
					num5 = 4;
				}
				while (num28 <= num5);
				num7++;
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

	private void frmImportPayment_Load(object sender, EventArgs e)
	{
		Constant.dateRangeto = Constant.socFYEND.ToString();
		grpVisible.Visible = false;
		Button1.Enabled = true;
		btnAdd.Enabled = false;
		btnUpdate.Enabled = false;
		btnBackVerify.Enabled = false;
		vbtnaddclick = 0;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= 'Pymt' ) order by Sub_Abr asc", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocTranType");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView6.DataSource = dataTable;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		DataGridView6.Rows[0].Selected = true;
		cmbSubTranType.DataSource = dataTable;
		cmbSubTranType.DisplayMember = "Sub_Abr";
		cmbSubTranType.ValueMember = "ID";
		if (DataGridView6.RowCount == 1)
		{
			cmbSubTranType.Enabled = false;
		}
		else
		{
			cmbSubTranType.Enabled = true;
		}
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Pymt' and SubTranType='" + cmbSubTranType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView5.DataSource = dataTable2;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		if (DataGridView5.RowCount > 0)
		{
			txtStartNo.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView5.Rows
				select Conversions.ToInteger(T.Cells["SubTranNo"].Value)).Max() + 1));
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
	}

	private void btnBackVerify_Click(object sender, EventArgs e)
	{
		DataGridView4.ReadOnly = false;
		cmbSubTranType.Enabled = true;
		btnAdd.Enabled = true;
		btnUpdate.Enabled = false;
		btnBackVerify.Enabled = false;
	}

	private void mtxtBillDate_Validated(object sender, EventArgs e)
	{
	}

	private void cmbSubTranType_SelectedIndexChanged(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Pymt' and SubTranType='" + cmbSubTranType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		System.Data.DataTable dataTable = new System.Data.DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView5.DataSource = dataTable;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		if (DataGridView5.RowCount > 0)
		{
			txtStartNo.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView5.Rows
				select Conversions.ToInteger(T.Cells["SubTranNo"].Value)).Max() + 1));
		}
		else
		{
			txtStartNo.Text = Conversions.ToString(1);
		}
	}
}
