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
public class frmSocietyMasterGST : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtGSTRateAll")]
	private TextBox _txtGSTRateAll;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("chk1")]
	private CheckBox _chk1;

	[AccessedThroughProperty("Chk2")]
	private CheckBox _Chk2;

	[AccessedThroughProperty("txtRateGSTInt")]
	private TextBox _txtRateGSTInt;

	[AccessedThroughProperty("txtRoundedInt")]
	private TextBox _txtRoundedInt;

	[AccessedThroughProperty("txtRoundedAll")]
	private TextBox _txtRoundedAll;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtAccCode")]
	private TextBox _txtAccCode;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("lblAccountName")]
	private Label _lblAccountName;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lblAccCode")]
	private Label _lblAccCode;

	[AccessedThroughProperty("txtCashBank")]
	private TextBox _txtCashBank;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtAccCode0")]
	private TextBox _txtAccCode0;

	[AccessedThroughProperty("btnList0")]
	private Button _btnList0;

	[AccessedThroughProperty("lblAccountName0")]
	private Label _lblAccountName0;

	[AccessedThroughProperty("lblAccCode0")]
	private Label _lblAccCode0;

	[AccessedThroughProperty("txtCashBank0")]
	private TextBox _txtCashBank0;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("txtRoundedAll0")]
	private TextBox _txtRoundedAll0;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtGSTRateAll0")]
	private TextBox _txtGSTRateAll0;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtRoundedInt0")]
	private TextBox _txtRoundedInt0;

	[AccessedThroughProperty("txtRateGSTInt0")]
	private TextBox _txtRateGSTInt0;

	[AccessedThroughProperty("txtGSTExamptLimit")]
	private TextBox _txtGSTExamptLimit;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chk3")]
	private CheckBox _chk3;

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

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual TextBox txtGSTRateAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGSTRateAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGSTRateAll = value;
		}
	}

	internal virtual Label Label4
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

	internal virtual Label lblId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblId = value;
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

	internal virtual CheckBox chk1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk1 = value;
		}
	}

	internal virtual CheckBox Chk2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Chk2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Chk2 = value;
		}
	}

	internal virtual TextBox txtRateGSTInt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRateGSTInt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRateGSTInt = value;
		}
	}

	internal virtual TextBox txtRoundedInt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRoundedInt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRoundedInt = value;
		}
	}

	internal virtual TextBox txtRoundedAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRoundedAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRoundedAll = value;
		}
	}

	internal virtual Label Label3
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

	internal virtual TextBox txtAccCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAccCode_Validated;
			if (_txtAccCode != null)
			{
				_txtAccCode.Validated -= value2;
			}
			_txtAccCode = value;
			if (_txtAccCode != null)
			{
				_txtAccCode.Validated += value2;
			}
		}
	}

	internal virtual Button btnList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnList_Click;
			if (_btnList != null)
			{
				_btnList.Click -= value2;
			}
			_btnList = value;
			if (_btnList != null)
			{
				_btnList.Click += value2;
			}
		}
	}

	internal virtual Label lblAccountName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountName = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label lblAccCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode = value;
		}
	}

	internal virtual TextBox txtCashBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashBank = value;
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

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual TextBox txtAccCode0
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccCode0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAccCode0_Validated;
			if (_txtAccCode0 != null)
			{
				_txtAccCode0.Validated -= value2;
			}
			_txtAccCode0 = value;
			if (_txtAccCode0 != null)
			{
				_txtAccCode0.Validated += value2;
			}
		}
	}

	internal virtual Button btnList0
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnList0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnList0_Click;
			if (_btnList0 != null)
			{
				_btnList0.Click -= value2;
			}
			_btnList0 = value;
			if (_btnList0 != null)
			{
				_btnList0.Click += value2;
			}
		}
	}

	internal virtual Label lblAccountName0
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountName0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountName0 = value;
		}
	}

	internal virtual Label lblAccCode0
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode0 = value;
		}
	}

	internal virtual TextBox txtCashBank0
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashBank0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashBank0 = value;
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

	internal virtual TextBox txtRoundedAll0
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRoundedAll0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRoundedAll0 = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual TextBox txtGSTRateAll0
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGSTRateAll0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGSTRateAll0 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtRoundedInt0
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRoundedInt0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRoundedInt0 = value;
		}
	}

	internal virtual TextBox txtRateGSTInt0
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRateGSTInt0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRateGSTInt0 = value;
		}
	}

	internal virtual TextBox txtGSTExamptLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGSTExamptLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGSTExamptLimit = value;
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

	internal virtual CheckBox chk3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk3 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSocietyMasterGST()
	{
		base.KeyDown += frmSocietyMasterGST_KeyDown;
		base.Load += frmSocietyMasterGST_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocietyMasterGST));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtGSTRateAll = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblId = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.txtRoundedInt0 = new System.Windows.Forms.TextBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.txtRateGSTInt0 = new System.Windows.Forms.TextBox();
		this.txtCashBank0 = new System.Windows.Forms.TextBox();
		this.lblAccCode0 = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.txtCashBank = new System.Windows.Forms.TextBox();
		this.lblAccCode = new System.Windows.Forms.Label();
		this.Chk2 = new System.Windows.Forms.CheckBox();
		this.txtRateGSTInt = new System.Windows.Forms.TextBox();
		this.txtRoundedInt = new System.Windows.Forms.TextBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.chk1 = new System.Windows.Forms.CheckBox();
		this.txtRoundedAll = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtAccCode = new System.Windows.Forms.TextBox();
		this.btnList = new System.Windows.Forms.Button();
		this.lblAccountName = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtAccCode0 = new System.Windows.Forms.TextBox();
		this.btnList0 = new System.Windows.Forms.Button();
		this.lblAccountName0 = new System.Windows.Forms.Label();
		this.txtRoundedAll0 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtGSTRateAll0 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtGSTExamptLimit = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.chk3 = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(495, 521);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 29;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(373, 521);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 28;
		this.btnSave.Text = "&Update";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtGSTRateAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtGSTRateAll;
		location = new System.Drawing.Point(268, 183);
		textBox.Location = location;
		this.txtGSTRateAll.MaxLength = 255;
		this.txtGSTRateAll.Name = "txtGSTRateAll";
		System.Windows.Forms.TextBox textBox2 = this.txtGSTRateAll;
		size = new System.Drawing.Size(54, 22);
		textBox2.Size = size;
		this.txtGSTRateAll.TabIndex = 1;
		this.txtGSTRateAll.Text = "0";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(83, 186);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(91, 16);
		label2.Size = size;
		this.Label4.TabIndex = 38;
		this.Label4.Text = "Rate of CGST";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(75, 10);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 54;
		this.lblId.AutoSize = true;
		this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblId;
		location = new System.Drawing.Point(8, 16);
		label3.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label4 = this.lblId;
		size = new System.Drawing.Size(15, 16);
		label4.Size = size;
		this.lblId.TabIndex = 59;
		this.lblId.Text = "0";
		this.lblId.Visible = false;
		this.grpVisible.Controls.Add(this.txtRoundedInt0);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.txtRateGSTInt0);
		this.grpVisible.Controls.Add(this.txtCashBank0);
		this.grpVisible.Controls.Add(this.lblAccCode0);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.txtCashBank);
		this.grpVisible.Controls.Add(this.lblAccCode);
		this.grpVisible.Controls.Add(this.lblId);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.Chk2);
		this.grpVisible.Controls.Add(this.txtRateGSTInt);
		this.grpVisible.Controls.Add(this.txtRoundedInt);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(33, 349);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(460, 83);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 60;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.txtRoundedInt0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtRoundedInt0;
		location = new System.Drawing.Point(14, 46);
		textBox3.Location = location;
		this.txtRoundedInt0.MaxLength = 255;
		this.txtRoundedInt0.Name = "txtRoundedInt0";
		System.Windows.Forms.TextBox textBox4 = this.txtRoundedInt0;
		size = new System.Drawing.Size(54, 22);
		textBox4.Size = size;
		this.txtRoundedInt0.TabIndex = 115;
		this.txtRoundedInt0.Text = "0";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView3;
		location = new System.Drawing.Point(34, 22);
		dataGridView3.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView3;
		size = new System.Drawing.Size(23, 18);
		dataGridView4.Size = size;
		this.DataGridView3.TabIndex = 106;
		this.DataGridView3.Visible = false;
		this.txtRateGSTInt0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtRateGSTInt0;
		location = new System.Drawing.Point(14, 13);
		textBox5.Location = location;
		this.txtRateGSTInt0.MaxLength = 255;
		this.txtRateGSTInt0.Name = "txtRateGSTInt0";
		System.Windows.Forms.TextBox textBox6 = this.txtRateGSTInt0;
		size = new System.Drawing.Size(54, 22);
		textBox6.Size = size;
		this.txtRateGSTInt0.TabIndex = 113;
		this.txtRateGSTInt0.Text = "0";
		this.txtCashBank0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtCashBank0;
		location = new System.Drawing.Point(34, 20);
		textBox7.Location = location;
		this.txtCashBank0.Name = "txtCashBank0";
		System.Windows.Forms.TextBox textBox8 = this.txtCashBank0;
		size = new System.Drawing.Size(23, 22);
		textBox8.Size = size;
		this.txtCashBank0.TabIndex = 105;
		this.txtCashBank0.Text = "0";
		this.lblAccCode0.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblAccCode0;
		location = new System.Drawing.Point(68, 44);
		label5.Location = location;
		this.lblAccCode0.Name = "lblAccCode0";
		System.Windows.Forms.Label label6 = this.lblAccCode0;
		size = new System.Drawing.Size(0, 13);
		label6.Size = size;
		this.lblAccCode0.TabIndex = 104;
		this.lblAccCode0.Visible = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		location = new System.Drawing.Point(39, 26);
		dataGridView5.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(23, 18);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 103;
		this.DataGridView2.Visible = false;
		this.txtCashBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtCashBank;
		location = new System.Drawing.Point(51, 19);
		textBox9.Location = location;
		this.txtCashBank.Name = "txtCashBank";
		System.Windows.Forms.TextBox textBox10 = this.txtCashBank;
		size = new System.Drawing.Size(23, 22);
		textBox10.Size = size;
		this.txtCashBank.TabIndex = 102;
		this.txtCashBank.Text = "0";
		this.lblAccCode.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblAccCode;
		location = new System.Drawing.Point(62, 47);
		label7.Location = location;
		this.lblAccCode.Name = "lblAccCode";
		System.Windows.Forms.Label label8 = this.lblAccCode;
		size = new System.Drawing.Size(0, 13);
		label8.Size = size;
		this.lblAccCode.TabIndex = 101;
		this.lblAccCode.Visible = false;
		this.Chk2.AutoSize = true;
		this.Chk2.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Chk2.Checked = true;
		this.Chk2.CheckState = System.Windows.Forms.CheckState.Checked;
		this.Chk2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox chk = this.Chk2;
		location = new System.Drawing.Point(162, 37);
		chk.Location = location;
		this.Chk2.Name = "Chk2";
		System.Windows.Forms.CheckBox chk2 = this.Chk2;
		size = new System.Drawing.Size(232, 20);
		chk2.Size = size;
		this.Chk2.TabIndex = 82;
		this.Chk2.Text = "GST Rate Same for all bill Account";
		this.Chk2.UseVisualStyleBackColor = true;
		this.txtRateGSTInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtRateGSTInt;
		location = new System.Drawing.Point(20, 16);
		textBox11.Location = location;
		this.txtRateGSTInt.MaxLength = 255;
		this.txtRateGSTInt.Name = "txtRateGSTInt";
		System.Windows.Forms.TextBox textBox12 = this.txtRateGSTInt;
		size = new System.Drawing.Size(54, 22);
		textBox12.Size = size;
		this.txtRateGSTInt.TabIndex = 84;
		this.txtRateGSTInt.Text = "0";
		this.txtRoundedInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtRoundedInt;
		location = new System.Drawing.Point(20, 49);
		textBox13.Location = location;
		this.txtRoundedInt.MaxLength = 255;
		this.txtRoundedInt.Name = "txtRoundedInt";
		System.Windows.Forms.TextBox textBox14 = this.txtRoundedInt;
		size = new System.Drawing.Size(54, 22);
		textBox14.Size = size;
		this.txtRoundedInt.TabIndex = 88;
		this.txtRoundedInt.Text = "0";
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button1;
		location = new System.Drawing.Point(568, 523);
		button5.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button6 = this.Button1;
		size = new System.Drawing.Size(23, 30);
		button6.Size = size;
		this.Button1.TabIndex = 81;
		this.Button1.TabStop = false;
		this.Button1.Text = "&Calculator";
		this.Button1.UseVisualStyleBackColor = true;
		this.chk1.AutoSize = true;
		this.chk1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chk1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.chk1;
		location = new System.Drawing.Point(82, 125);
		checkBox.Location = location;
		this.chk1.Name = "chk1";
		System.Windows.Forms.CheckBox checkBox2 = this.chk1;
		size = new System.Drawing.Size(215, 20);
		checkBox2.Size = size;
		this.chk1.TabIndex = 2;
		this.chk1.Text = "Interest on Dues Apply For GST";
		this.chk1.UseVisualStyleBackColor = true;
		this.txtRoundedAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtRoundedAll;
		location = new System.Drawing.Point(268, 216);
		textBox15.Location = location;
		this.txtRoundedAll.MaxLength = 255;
		this.txtRoundedAll.Name = "txtRoundedAll";
		System.Windows.Forms.TextBox textBox16 = this.txtRoundedAll;
		size = new System.Drawing.Size(54, 22);
		textBox16.Size = size;
		this.txtRoundedAll.TabIndex = 85;
		this.txtRoundedAll.Text = "0";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(83, 219);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(96, 16);
		label10.Size = size;
		this.Label3.TabIndex = 86;
		this.Label3.Text = "Rounded Upto";
		this.txtAccCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAccCode;
		location = new System.Drawing.Point(667, 63);
		textBox17.Location = location;
		this.txtAccCode.Name = "txtAccCode";
		System.Windows.Forms.TextBox textBox18 = this.txtAccCode;
		size = new System.Drawing.Size(56, 22);
		textBox18.Size = size;
		this.txtAccCode.TabIndex = 100;
		this.btnList.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnList;
		location = new System.Drawing.Point(721, 62);
		button7.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button8 = this.btnList;
		size = new System.Drawing.Size(21, 24);
		button8.Size = size;
		this.btnList.TabIndex = 101;
		this.btnList.Text = "&V";
		this.btnList.UseVisualStyleBackColor = false;
		this.lblAccountName.AutoSize = true;
		this.lblAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblAccountName;
		location = new System.Drawing.Point(744, 67);
		label11.Location = location;
		this.lblAccountName.Name = "lblAccountName";
		System.Windows.Forms.Label label12 = this.lblAccountName;
		size = new System.Drawing.Size(148, 16);
		label12.Size = size;
		this.lblAccountName.TabIndex = 102;
		this.lblAccountName.Text = "<- Click For Account List";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(507, 66);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(132, 16);
		label14.Size = size;
		this.Label6.TabIndex = 103;
		this.Label6.Text = "SGST Account Code";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(83, 66);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(132, 16);
		label16.Size = size;
		this.Label5.TabIndex = 107;
		this.Label5.Text = "CGST Account Code";
		this.txtAccCode0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtAccCode0;
		location = new System.Drawing.Point(243, 64);
		textBox19.Location = location;
		this.txtAccCode0.Name = "txtAccCode0";
		System.Windows.Forms.TextBox textBox20 = this.txtAccCode0;
		size = new System.Drawing.Size(56, 22);
		textBox20.Size = size;
		this.txtAccCode0.TabIndex = 104;
		this.btnList0.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnList0.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnList0;
		location = new System.Drawing.Point(297, 63);
		button9.Location = location;
		this.btnList0.Name = "btnList0";
		System.Windows.Forms.Button button10 = this.btnList0;
		size = new System.Drawing.Size(21, 24);
		button10.Size = size;
		this.btnList0.TabIndex = 105;
		this.btnList0.Text = "&V";
		this.btnList0.UseVisualStyleBackColor = false;
		this.lblAccountName0.AutoSize = true;
		this.lblAccountName0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.lblAccountName0;
		location = new System.Drawing.Point(320, 68);
		label17.Location = location;
		this.lblAccountName0.Name = "lblAccountName0";
		System.Windows.Forms.Label label18 = this.lblAccountName0;
		size = new System.Drawing.Size(148, 16);
		label18.Size = size;
		this.lblAccountName0.TabIndex = 106;
		this.lblAccountName0.Text = "<- Click For Account List";
		this.txtRoundedAll0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtRoundedAll0;
		location = new System.Drawing.Point(688, 213);
		textBox21.Location = location;
		this.txtRoundedAll0.MaxLength = 255;
		this.txtRoundedAll0.Name = "txtRoundedAll0";
		System.Windows.Forms.TextBox textBox22 = this.txtRoundedAll0;
		size = new System.Drawing.Size(54, 22);
		textBox22.Size = size;
		this.txtRoundedAll0.TabIndex = 110;
		this.txtRoundedAll0.Text = "0";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label7;
		location = new System.Drawing.Point(507, 216);
		label19.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label20 = this.Label7;
		size = new System.Drawing.Size(96, 16);
		label20.Size = size;
		this.Label7.TabIndex = 111;
		this.Label7.Text = "Rounded Upto";
		this.txtGSTRateAll0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtGSTRateAll0;
		location = new System.Drawing.Point(688, 180);
		textBox23.Location = location;
		this.txtGSTRateAll0.MaxLength = 255;
		this.txtGSTRateAll0.Name = "txtGSTRateAll0";
		System.Windows.Forms.TextBox textBox24 = this.txtGSTRateAll0;
		size = new System.Drawing.Size(54, 22);
		textBox24.Size = size;
		this.txtGSTRateAll0.TabIndex = 108;
		this.txtGSTRateAll0.Text = "0";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(507, 183);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(91, 16);
		label22.Size = size;
		this.Label8.TabIndex = 109;
		this.Label8.Text = "Rate of SGST";
		this.txtGSTExamptLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtGSTExamptLimit;
		location = new System.Drawing.Point(268, 259);
		textBox25.Location = location;
		this.txtGSTExamptLimit.MaxLength = 255;
		this.txtGSTExamptLimit.Name = "txtGSTExamptLimit";
		System.Windows.Forms.TextBox textBox26 = this.txtGSTExamptLimit;
		size = new System.Drawing.Size(54, 22);
		textBox26.Size = size;
		this.txtGSTExamptLimit.TabIndex = 112;
		this.txtGSTExamptLimit.Text = "0";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label1;
		location = new System.Drawing.Point(83, 262);
		label23.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label24 = this.Label1;
		size = new System.Drawing.Size(128, 16);
		label24.Size = size;
		this.Label1.TabIndex = 113;
		this.Label1.Text = "Limit of GST Exampt";
		this.chk3.AutoSize = true;
		this.chk3.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chk3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox3 = this.chk3;
		location = new System.Drawing.Point(510, 125);
		checkBox3.Location = location;
		this.chk3.Name = "chk3";
		System.Windows.Forms.CheckBox checkBox4 = this.chk3;
		size = new System.Drawing.Size(318, 20);
		checkBox4.Size = size;
		this.chk3.TabIndex = 114;
		this.chk3.Text = "Interest on Dues Apply GST Exampt Amount Limit";
		this.chk3.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(984, 566);
		this.ClientSize = size;
		this.Controls.Add(this.chk3);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtGSTExamptLimit);
		this.Controls.Add(this.txtRoundedAll0);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtGSTRateAll0);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtAccCode0);
		this.Controls.Add(this.btnList0);
		this.Controls.Add(this.lblAccountName0);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtAccCode);
		this.Controls.Add(this.btnList);
		this.Controls.Add(this.lblAccountName);
		this.Controls.Add(this.txtRoundedAll);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.txtGSTRateAll);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.chk1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocietyMasterGST";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society Master Update";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSocietyMasterGST_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSocietyMasterGST_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
		lblId.Text = DataGridView1.Rows[0].Cells[0].Value.ToString();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		chk1.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[108].Value);
		txtRateGSTInt.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[109].Value);
		txtRoundedInt.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[110].Value);
		Chk2.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[111].Value);
		txtGSTRateAll.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[112].Value);
		txtRoundedAll.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[113].Value);
		txtCashBank.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[0].Cells[114].Value)));
		txtCashBank0.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[0].Cells[115].Value)));
		txtRateGSTInt0.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[116].Value);
		txtRoundedInt0.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[117].Value);
		txtGSTRateAll0.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[118].Value);
		txtRoundedAll0.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[119].Value);
		txtGSTExamptLimit.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[120].Value);
		chk3.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[121].Value);
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num3].Cells[0].Value, (object)Conversion.Val(txtCashBank.Text), false))
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtCashBank.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
				lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				txtAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
			}
			num = 0;
			index = -1;
			int num6 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[0].Value, (object)Conversion.Val(txtCashBank0.Text), false))
				{
					num++;
					index = num7;
				}
				num7++;
			}
			if (num == 1)
			{
				txtCashBank0.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccountName0.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
				lblAccCode0.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				txtAccCode0.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		txtGSTRateAll.Text = txtGSTRateAll.Text.ToString().Replace("'", "''");
		if (!chk1.Checked)
		{
			chk3.Checked = false;
		}
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string cmdText = "update SocInfo set IsGSTINT = " + Conversions.ToString(chk1.Checked) + ",INTGSTRate = " + Conversions.ToString(Conversion.Val(txtRateGSTInt.Text)) + ",INTGSTRoundedupto = " + Conversions.ToString(Conversion.Val(txtRoundedInt.Text)) + ",IsGSTsameallaccount = " + Conversions.ToString(Chk2.Checked) + ",GSTRateallaccount = " + Conversions.ToString(Conversion.Val(txtGSTRateAll.Text)) + ",GSTRoundedupto = " + Conversions.ToString(Conversion.Val(txtRoundedAll.Text)) + ",DefaGST = " + Conversions.ToString(Conversion.Val(txtCashBank.Text)) + ",DefaGST0 = " + Conversions.ToString(Conversion.Val(txtCashBank0.Text)) + ",INTGSTRate0 = " + Conversions.ToString(Conversion.Val(txtRateGSTInt0.Text)) + ",INTGSTRoundedupto0 = " + Conversions.ToString(Conversion.Val(txtRoundedInt0.Text)) + ",GSTRateallaccount0 = " + Conversions.ToString(Conversion.Val(txtGSTRateAll0.Text)) + ",GSTRoundedupto0 = " + Conversions.ToString(Conversion.Val(txtRoundedAll0.Text)) + ",GstExamptLimit = " + Conversions.ToString(Conversion.Val(txtGSTExamptLimit.Text)) + ",IsGSTINTGSTLimit = " + Conversions.ToString(chk3.Checked) + " where SId =" + Conversions.ToString(Conversion.Val(lblId.Text)) + "";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		if (Conversion.Val(txtCashBank.Text) != 0.0)
		{
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocBillSetting.IsGST, SocBillSetting.GSTRate, SocBillSetting.GSTRoundedupto FROM SocBillSetting WHERE (((SocBillSetting.AccIndex)=21))", oleDbConnection);
			DataTable dataTable = new DataTable("SocBillSetting");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView2.DataSource = dataTable;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			oleDbConnection.Close();
			if (DataGridView2.RowCount == 1)
			{
				cmdText = "update SocBillSetting set SocAccountMainId = " + Conversions.ToString(Conversion.Val(txtCashBank.Text)) + " where SocBSAccId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[0].Cells[0].Value))) + "";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			else
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0  ) values ('" + Conversions.ToString(Conversion.Val(txtCashBank.Text)) + "',21,'" + lblAccountName.Text.Substring(0, 1) + "',FALSE,0,0,0,0)";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
		}
		if (Conversion.Val(txtCashBank0.Text) != 0.0)
		{
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocBillSetting.IsGST, SocBillSetting.GSTRate, SocBillSetting.GSTRoundedupto FROM SocBillSetting WHERE (((SocBillSetting.AccIndex)=20))", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocBillSetting");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView3.DataSource = dataTable2;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			oleDbConnection.Close();
			if (DataGridView3.RowCount == 1)
			{
				cmdText = "update SocBillSetting set SocAccountMainId = " + Conversions.ToString(Conversion.Val(txtCashBank0.Text)) + " where SocBSAccId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[0].Value))) + "";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			else
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0  ) values ('" + Conversions.ToString(Conversion.Val(txtCashBank0.Text)) + "',20,'" + lblAccountName0.Text.Substring(0, 1) + "',FALSE,0,0,0,0)";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
		}
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		MyProject.Forms.frmAccount.lblAccountType.Text = "All";
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Code";
		if (Operators.CompareString(lblAccountName.Text, "<- Click For Account List", false) != 0)
		{
			Constant.SearchStr = lblAccCode.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCashBank.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblAccountName.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
			txtAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
		}
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtAccCode_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num3].Cells[7].Value.ToString().Trim(), txtAccCode.Text.Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtCashBank.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
				lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				return;
			}
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "Q";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Code";
			Constant.SearchStr = txtAccCode.Text.Trim();
			MyProject.Forms.frmAccount.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
			{
				txtCashBank.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
				lblAccountName.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
				lblAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				txtAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
		}
	}

	private void btnList0_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		MyProject.Forms.frmAccount.lblAccountType.Text = "All";
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Code";
		if (Operators.CompareString(lblAccountName.Text, "<- Click For Account List", false) != 0)
		{
			Constant.SearchStr = lblAccCode0.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCashBank0.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblAccountName0.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
			txtAccCode0.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
		}
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtAccCode0_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num3].Cells[7].Value.ToString().Trim(), txtAccCode0.Text.Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtCashBank0.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccountName0.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
				lblAccCode0.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				return;
			}
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "Q";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Code";
			Constant.SearchStr = txtAccCode0.Text.Trim();
			MyProject.Forms.frmAccount.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
			{
				txtCashBank0.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
				lblAccountName0.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
				lblAccCode0.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				txtAccCode0.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
		}
	}
}
