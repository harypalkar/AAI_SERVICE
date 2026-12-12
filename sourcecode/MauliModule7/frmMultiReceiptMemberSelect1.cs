using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmMultiReceiptMemberSelect1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblHeading")]
	private Label _lblHeading;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpvisible")]
	private GroupBox _grpvisible;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblDateOk")]
	private Label _lblDateOk;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("mtxtRecDate")]
	private MaskedTextBox _mtxtRecDate;

	internal virtual Label lblHeading
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHeading;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHeading = value;
		}
	}

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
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

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual TextBox txtMemCodeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCodeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMemCodeFrom_Validated;
			KeyEventHandler value3 = txtMemCodeFrom_KeyDown;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated -= value2;
				_txtMemCodeFrom.KeyDown -= value3;
			}
			_txtMemCodeFrom = value;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated += value2;
				_txtMemCodeFrom.KeyDown += value3;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Button btnListTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnListTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnListTo_Click;
			if (_btnListTo != null)
			{
				_btnListTo.Click -= value2;
			}
			_btnListTo = value;
			if (_btnListTo != null)
			{
				_btnListTo.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMemCodeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCodeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemCodeTo_KeyDown;
			EventHandler value3 = txtMemCodeTo_Validated;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.KeyDown -= value2;
				_txtMemCodeTo.Validated -= value3;
			}
			_txtMemCodeTo = value;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.KeyDown += value2;
				_txtMemCodeTo.Validated += value3;
			}
		}
	}

	internal virtual Button btnListFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnListFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnListFrom_Click;
			if (_btnListFrom != null)
			{
				_btnListFrom.Click -= value2;
			}
			_btnListFrom = value;
			if (_btnListFrom != null)
			{
				_btnListFrom.Click += value2;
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

	internal virtual TextBox txtNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNo_KeyDown;
			if (_txtNo != null)
			{
				_txtNo.KeyDown -= value2;
			}
			_txtNo = value;
			if (_txtNo != null)
			{
				_txtNo.KeyDown += value2;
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

	internal virtual GroupBox grpvisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpvisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpvisible = value;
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

	internal virtual RadioButton rb4
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb4 = value;
		}
	}

	internal virtual ComboBox cmbCashbank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCashbank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbCashbank_KeyDown;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown -= value2;
			}
			_cmbCashbank = value;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown += value2;
			}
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
			KeyEventHandler value2 = mtxtDate_KeyDown;
			EventHandler value3 = mtxtDate_Validated;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown -= value2;
				_mtxtDate.Validated -= value3;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown += value2;
				_mtxtDate.Validated += value3;
			}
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

	internal virtual Label lblDateOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateOk = value;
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

	internal virtual MaskedTextBox mtxtRecDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtRecDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtRecDate_KeyDown;
			EventHandler value3 = mtxtRecDate_Validated;
			if (_mtxtRecDate != null)
			{
				_mtxtRecDate.KeyDown -= value2;
				_mtxtRecDate.Validated -= value3;
			}
			_mtxtRecDate = value;
			if (_mtxtRecDate != null)
			{
				_mtxtRecDate.KeyDown += value2;
				_mtxtRecDate.Validated += value3;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMultiReceiptMemberSelect1()
	{
		base.KeyDown += frmMultiReceiptMemberSelect1_KeyDown;
		base.Load += frmMultiReceiptMemberSelect1_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMultiReceiptMemberSelect1));
		this.lblHeading = new System.Windows.Forms.Label();
		this.btnOk = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpvisible = new System.Windows.Forms.GroupBox();
		this.lblDateOk = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.mtxtRecDate = new System.Windows.Forms.MaskedTextBox();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpvisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.lblHeading.AutoSize = true;
		this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblHeading.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label = this.lblHeading;
		System.Drawing.Point location = new System.Drawing.Point(26, 19);
		label.Location = location;
		this.lblHeading.Name = "lblHeading";
		System.Windows.Forms.Label label2 = this.lblHeading;
		System.Drawing.Size size = new System.Drawing.Size(273, 20);
		label2.Size = size;
		this.lblHeading.TabIndex = 30;
		this.lblHeading.Text = "Member Range For Multi Receipt";
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(49, 269);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnOk.TabIndex = 12;
		this.btnOk.Text = "O&k";
		this.btnOk.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(154, 269);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 13;
		this.btnExit.Text = "Ca&ncel";
		this.btnExit.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.Label9);
		this.GroupBox2.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.btnListTo);
		this.GroupBox2.Controls.Add(this.txtMemCodeTo);
		this.GroupBox2.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(30, 93);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(269, 52);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Member Range";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label3 = this.Label9;
		location = new System.Drawing.Point(151, 22);
		label3.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label4 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label9.TabIndex = 97;
		this.Label9.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMemCodeFrom;
		location = new System.Drawing.Point(41, 19);
		textBox.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(70, 20);
		textBox2.Size = size;
		this.txtMemCodeFrom.TabIndex = 2;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.Label10;
		location = new System.Drawing.Point(4, 22);
		label5.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label6 = this.Label10;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label10.TabIndex = 96;
		this.Label10.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListTo;
		location = new System.Drawing.Point(243, 17);
		button5.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button6 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button6.Size = size;
		this.btnListTo.TabIndex = 5;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeTo;
		location = new System.Drawing.Point(174, 19);
		textBox3.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeTo;
		size = new System.Drawing.Size(70, 20);
		textBox4.Size = size;
		this.txtMemCodeTo.TabIndex = 4;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnListFrom;
		location = new System.Drawing.Point(110, 17);
		button7.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button8 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button8.Size = size;
		this.btnListFrom.TabIndex = 3;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(27, 63);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(103, 13);
		label8.Size = size;
		this.Label1.TabIndex = 31;
		this.Label1.Text = "Starting Receipt No.";
		System.Windows.Forms.TextBox textBox5 = this.txtNo;
		location = new System.Drawing.Point(133, 60);
		textBox5.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox6 = this.txtNo;
		size = new System.Drawing.Size(153, 20);
		textBox6.Size = size;
		this.txtNo.TabIndex = 0;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(15, 22);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 33;
		this.grpvisible.Controls.Add(this.lblDateOk);
		this.grpvisible.Controls.Add(this.DataGridView2);
		this.grpvisible.Controls.Add(this.lblType);
		this.grpvisible.Controls.Add(this.DataGridView1);
		this.grpvisible.Controls.Add(this.GroupBox1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpvisible;
		location = new System.Drawing.Point(264, 316);
		groupBox3.Location = location;
		this.grpvisible.Name = "grpvisible";
		System.Windows.Forms.GroupBox groupBox4 = this.grpvisible;
		size = new System.Drawing.Size(41, 38);
		groupBox4.Size = size;
		this.grpvisible.TabIndex = 34;
		this.grpvisible.TabStop = false;
		this.grpvisible.Text = "GroupBox1";
		this.lblDateOk.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateOk;
		location = new System.Drawing.Point(74, 16);
		label9.Location = location;
		this.lblDateOk.Name = "lblDateOk";
		System.Windows.Forms.Label label10 = this.lblDateOk;
		size = new System.Drawing.Size(21, 13);
		label10.Size = size;
		this.lblDateOk.TabIndex = 37;
		this.lblDateOk.Text = "No";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(30, 22);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 36;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblType;
		location = new System.Drawing.Point(59, 19);
		label11.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label12 = this.lblType;
		size = new System.Drawing.Size(45, 13);
		label12.Size = size;
		this.lblType.TabIndex = 35;
		this.lblType.Text = "Format1";
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(15, 16);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(10, 13);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Cash / Bank";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(144, 15);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 10;
		this.rb4.TabStop = true;
		this.rb4.Text = "Selected";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb3;
		location = new System.Drawing.Point(55, 15);
		radioButton3.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton4 = this.rb3;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rb3.TabIndex = 9;
		this.rb3.TabStop = true;
		this.rb3.Text = "All";
		this.rb3.UseVisualStyleBackColor = true;
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCashbank;
		location = new System.Drawing.Point(133, 189);
		comboBox.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCashbank;
		size = new System.Drawing.Size(153, 24);
		comboBox2.Size = size;
		this.cmbCashbank.TabIndex = 7;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(27, 194);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(96, 13);
		label14.Size = size;
		this.Label2.TabIndex = 36;
		this.Label2.Text = "default Cash/Bank";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(133, 230);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 11;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(28, 235);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(69, 13);
		label16.Size = size;
		this.Label3.TabIndex = 38;
		this.Label3.Text = "Last Bill Date";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(227, 270);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(28, 156);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(70, 13);
		label18.Size = size;
		this.Label4.TabIndex = 85;
		this.Label4.Text = "Receipt Date";
		this.mtxtRecDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtRecDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtRecDate;
		location = new System.Drawing.Point(133, 151);
		maskedTextBox3.Location = location;
		this.mtxtRecDate.Mask = "00/00/0000";
		this.mtxtRecDate.Name = "mtxtRecDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtRecDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtRecDate.TabIndex = 6;
		this.mtxtRecDate.ValidatingType = typeof(System.DateTime);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.mtxtRecDate);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.mtxtDate);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbCashbank);
		this.Controls.Add(this.grpvisible);
		this.Controls.Add(this.txtNo);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.lblHeading);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMultiReceiptMemberSelect1";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Multi Receipt Member Select";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpvisible.ResumeLayout(false);
		this.grpvisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmMultiReceiptMemberSelect1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMultiReceiptMemberSelect1_Load(object sender, EventArgs e)
	{
		grpvisible.Visible = false;
		rb3.Checked = true;
		cmbCashbank.Enabled = true;
		GetFillCashCmb();
		GetFillGrid();
		checked
		{
			txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
				select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max() + 1);
			if (Operators.CompareString(lblType.Text, "Format1", false) == 0)
			{
				MyProject.Forms.frmMultiReceiptMaster.lblMemForm.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
				MyProject.Forms.frmMultiReceiptMaster.lblMemTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			}
			if (Operators.CompareString(lblType.Text, "Format2", false) == 0)
			{
				MyProject.Forms.frmMultiReceiptMaster1.lblMemForm.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
				MyProject.Forms.frmMultiReceiptMaster1.lblMemTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			}
			txtMemCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			txtMemCodeTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
		}
	}

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MRct') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataSet result = default(DataSet);
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtNo.Text))
		{
			Interaction.MsgBox((object)"Numeric Only", (MsgBoxStyle)0, (object)null);
			txtNo.Focus();
			return;
		}
		if (!Information.IsDate((object)mtxtRecDate.Text) | (Operators.CompareString(mtxtRecDate.Text, "  /  /", false) == 0))
		{
			mtxtRecDate.Focus();
			return;
		}
		if (Operators.CompareString(mtxtDate.Text, "  /  /", false) == 0)
		{
			lblDateOk.Text = "No";
		}
		else if (Information.IsDate((object)mtxtDate.Text))
		{
			GeneralValidation generalValidation = new GeneralValidation();
			if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
			{
				mtxtDate.Focus();
				return;
			}
			lblDateOk.Text = "Yes";
		}
		else
		{
			lblDateOk.Text = "No";
		}
		if (Operators.CompareString(lblType.Text, "Format1", false) == 0)
		{
			MyProject.Forms.frmMultiReceiptMaster.lblMemForm.Text = txtMemCodeFrom.Text;
			MyProject.Forms.frmMultiReceiptMaster.lblMemTo.Text = txtMemCodeTo.Text;
			MyProject.Forms.frmMultiReceiptMaster.ShowDialog();
			GetFillGrid();
			MyProject.Forms.frmMultiReceiptMaster = null;
		}
		if (Operators.CompareString(lblType.Text, "Format2", false) == 0)
		{
			MyProject.Forms.frmMultiReceiptMaster1.lblMemForm.Text = txtMemCodeFrom.Text;
			MyProject.Forms.frmMultiReceiptMaster1.lblMemTo.Text = txtMemCodeTo.Text;
			MyProject.Forms.frmMultiReceiptMaster1.ShowDialog();
			GetFillGrid();
			MyProject.Forms.frmMultiReceiptMaster1 = null;
		}
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		Constant.SearchStr = txtMemCodeFrom.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnListTo_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		Constant.SearchStr = txtMemCodeTo.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtMemCodeFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeTo.Focus();
		}
	}

	private void txtMemCodeFrom_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeFrom.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			Constant.SearchStr = txtMemCodeFrom.Text;
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtRecDate.Focus();
		}
	}

	private void txtMemCodeTo_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeTo.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			Constant.SearchStr = txtMemCodeTo.Text;
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}

	private void mtxtDate_Validated(object sender, EventArgs e)
	{
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void mtxtRecDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbCashbank.Focus();
		}
	}

	private void mtxtRecDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtRecDate.Text.ToString()))
		{
			mtxtRecDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtRecDate.Text)))
		{
			mtxtRecDate.Focus();
		}
	}

	private void txtNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeFrom.Focus();
		}
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}
}
