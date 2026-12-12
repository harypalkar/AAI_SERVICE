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
public class frmPayment : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnPrintRegister")]
	private Button _btnPrintRegister;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblTrType")]
	private Label _lblTrType;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnPrintVoucher")]
	private Button _btnPrintVoucher;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	private int cmpColumnNo;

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

	internal virtual Button btnUpdate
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

	internal virtual ComboBox cmbSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbSearch_SelectedIndexChanged;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged -= value2;
			}
			_cmbSearch = value;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox txtSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSearch_TextChanged;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged -= value2;
			}
			_txtSearch = value;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged += value2;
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
			KeyEventHandler value2 = DataGridView2_KeyDown;
			DataGridViewCellEventHandler value3 = DataGridView2_CellDoubleClick;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown -= value2;
				_DataGridView2.CellDoubleClick -= value3;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown += value2;
				_DataGridView2.CellDoubleClick += value3;
			}
		}
	}

	internal virtual Button btnPrintRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintRegister_Click;
			if (_btnPrintRegister != null)
			{
				_btnPrintRegister.Click -= value2;
			}
			_btnPrintRegister = value;
			if (_btnPrintRegister != null)
			{
				_btnPrintRegister.Click += value2;
			}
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

	internal virtual Label lblTrType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrType = value;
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

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual Button btnPrintVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintVoucher_Click;
			if (_btnPrintVoucher != null)
			{
				_btnPrintVoucher.Click -= value2;
			}
			_btnPrintVoucher = value;
			if (_btnPrintVoucher != null)
			{
				_btnPrintVoucher.Click += value2;
			}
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

	[DebuggerNonUserCode]
	public frmPayment()
	{
		base.KeyDown += frmPayment_KeyDown;
		base.Load += frmPayment_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmPayment));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblTrType = new System.Windows.Forms.Label();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnPrintVoucher = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(885, 522);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(6, 117);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(6, 70);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Text = "A&lter";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(6, 23);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 17);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 13;
		this.DataGridView1.TabStop = false;
		this.GroupBox2.Controls.Add(this.lblTrType);
		this.GroupBox2.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(894, 476);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(86, 40);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 23;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "    Alter Voucher ";
		this.GroupBox2.Visible = false;
		this.lblTrType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTrType;
		location = new System.Drawing.Point(25, 19);
		label.Location = location;
		this.lblTrType.Name = "lblTrType";
		System.Windows.Forms.Label label2 = this.lblTrType;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.lblTrType.TabIndex = 29;
		this.lblTrType.Text = "Pymt";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[8] { "Amount", "Cheque No.", "Bill No.", "Person Name", "Particular", "Particular1", "Cash/Bank", "Voucher No." });
		System.Windows.Forms.ComboBox comboBox = this.cmbSearch;
		location = new System.Drawing.Point(4, 19);
		comboBox.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSearch;
		size = new System.Drawing.Size(102, 21);
		comboBox2.Size = size;
		this.cmbSearch.TabIndex = 5;
		System.Windows.Forms.TextBox textBox = this.txtSearch;
		location = new System.Drawing.Point(4, 54);
		textBox.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox2 = this.txtSearch;
		size = new System.Drawing.Size(102, 20);
		textBox2.Size = size;
		this.txtSearch.TabIndex = 6;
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
		location = new System.Drawing.Point(0, 1);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(875, 570);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 11;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnPrintRegister;
		location = new System.Drawing.Point(6, 32);
		button9.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button10 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnPrintRegister.TabIndex = 8;
		this.btnPrintRegister.Text = "&Print Register";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(877, 211);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(110, 90);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		this.GroupBox3.Controls.Add(this.btnAdd);
		this.GroupBox3.Controls.Add(this.btnUpdate);
		this.GroupBox3.Controls.Add(this.btnDelete);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(878, 12);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(110, 170);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.Controls.Add(this.btnPrintVoucher);
		this.GroupBox4.Controls.Add(this.btnPrintRegister);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(878, 330);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(110, 140);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 7;
		this.GroupBox4.TabStop = false;
		this.btnPrintVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnPrintVoucher;
		location = new System.Drawing.Point(6, 84);
		button11.Location = location;
		this.btnPrintVoucher.Name = "btnPrintVoucher";
		System.Windows.Forms.Button button12 = this.btnPrintVoucher;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnPrintVoucher.TabIndex = 9;
		this.btnPrintVoucher.Text = "Print &Voucher";
		this.btnPrintVoucher.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button2;
		location = new System.Drawing.Point(954, 523);
		button13.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button14 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button14.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPayment";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Payment Voucher List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter = ((!((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))) ? new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblTrType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", oleDbConnection) : new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblTrType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SubTranType,SocTran.SubTranNo asc", oleDbConnection));
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 30;
		DataGridView2.RowCount = 0;
		DataGridView2.Columns[14].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[14].ValueType = typeof(double);
		DataGridView2.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		double num = 0.0;
		checked
		{
			int num2 = DataGridView1.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				DataGridView2.Rows.Add();
				if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
				{
					int num6 = 0;
					int num7;
					do
					{
						DataGridView2.Rows[num3].Cells[num6].Value = DataGridView1.Rows[num3].Cells[num6].Value.ToString().Trim();
						num6++;
						num7 = num6;
						num5 = 6;
					}
					while (num7 <= num5);
					DataGridView2.Rows[num3].Cells[7].Value = DataGridView1.Rows[num3].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num3].Cells[28].Value.ToString().Trim();
					DataGridView2.Rows[num3].Cells[8].Value = DataGridView1.Rows[num3].Cells[8].Value.ToString().Substring(0, 10);
					DataGridView2.Rows[num3].Cells[29].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[7].Value);
					num6 = 9;
					int num8;
					do
					{
						if (num6 == 14)
						{
							if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
							{
								DataGridView2.Rows[num3].Cells[num6].Value = Conversion.Val(DataGridView1.Rows[num3].Cells[num6 - 1].Value.ToString().Trim());
							}
							else
							{
								DataGridView2.Rows[num3].Cells[num6].Value = Conversion.Val(DataGridView1.Rows[num3].Cells[num6].Value.ToString().Trim());
							}
						}
						else
						{
							DataGridView2.Rows[num3].Cells[num6].Value = DataGridView1.Rows[num3].Cells[num6].Value.ToString().Trim();
						}
						num6++;
						num8 = num6;
						num5 = 27;
					}
					while (num8 <= num5);
				}
				else
				{
					int num6 = 0;
					int num9;
					do
					{
						if (num6 != 8)
						{
							DataGridView2.Rows[num3].Cells[num6].Value = DataGridView1.Rows[num3].Cells[num6].Value.ToString().Trim();
						}
						else
						{
							DataGridView2.Rows[num3].Cells[num6].Value = DataGridView1.Rows[num3].Cells[num6].Value.ToString().Substring(0, 10);
						}
						if (num6 == 14)
						{
							if ((Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0))
							{
								DataGridView2.Rows[num3].Cells[num6].Value = Conversion.Val(DataGridView1.Rows[num3].Cells[num6 - 1].Value.ToString().Trim());
							}
							else
							{
								DataGridView2.Rows[num3].Cells[num6].Value = Conversion.Val(DataGridView1.Rows[num3].Cells[num6].Value.ToString().Trim());
							}
						}
						num6++;
						num9 = num6;
						num5 = 27;
					}
					while (num9 <= num5);
				}
				num3++;
			}
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[1].Visible = false;
			DataGridView2.Columns[2].Visible = false;
			DataGridView2.Columns[3].Visible = false;
			DataGridView2.Columns[4].Visible = false;
			DataGridView2.Columns[5].Visible = false;
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].Width = 70;
			DataGridView2.Columns[8].Width = 75;
			DataGridView2.Columns[9].Width = 200;
			DataGridView2.Columns[10].Visible = false;
			DataGridView2.Columns[11].Visible = false;
			DataGridView2.Columns[12].Visible = false;
			DataGridView2.Columns[13].Visible = false;
			DataGridView2.Columns[14].Width = 100;
			DataGridView2.Columns[15].Visible = false;
			DataGridView2.Columns[16].Width = 70;
			DataGridView2.Columns[17].Width = 100;
			DataGridView2.Columns[18].Width = 100;
			DataGridView2.Columns[19].Width = 300;
			DataGridView2.Columns[20].Width = 300;
			DataGridView2.Columns[21].Width = 300;
			DataGridView2.Columns[22].Visible = false;
			DataGridView2.Columns[23].Visible = false;
			DataGridView2.Columns[24].Visible = false;
			DataGridView2.Columns[25].Visible = false;
			DataGridView2.Columns[6].HeaderText = "Type";
			DataGridView2.Columns[7].HeaderText = "Vou.No.";
			DataGridView2.Columns[8].HeaderText = "Vou.Date";
			DataGridView2.Columns[9].HeaderText = "Cash/Bank";
			DataGridView2.Columns[14].HeaderText = "Amount";
			DataGridView2.Columns[16].HeaderText = "Chq.No.";
			DataGridView2.Columns[17].HeaderText = "Chq.Date";
			DataGridView2.Columns[18].HeaderText = "Bill No.";
			DataGridView2.Columns[19].HeaderText = "Paid To";
			DataGridView2.Columns[20].HeaderText = "Particular1";
			DataGridView2.Columns[21].HeaderText = "Particular2";
			DataGridView2.ClearSelection();
			if (DataGridView2.RowCount == 0)
			{
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
				btnDelete.Enabled = true;
			}
			if (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "4", false) == 0)
			{
				btnDelete.Enabled = false;
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void frmPayment_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmPayment_Load(object sender, EventArgs e)
	{
		txtSearch.Text = "";
		GetFillGrid();
		if ((Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0) | (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0))
		{
			btnPrintVoucher.Visible = false;
		}
		else
		{
			btnPrintVoucher.Visible = true;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
		{
			frmPaymentDetails frmPaymentDetails2 = new frmPaymentDetails();
			if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
			{
				frmPaymentDetails2.lblType.Text = "Pymt";
				frmPaymentDetails2.Text = " Payment Voucher Add ";
			}
			if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
			{
				frmPaymentDetails2.lblType.Text = "Rcpt";
				frmPaymentDetails2.Text = " Receipt Voucher Add ";
			}
			if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
			{
				frmPaymentDetails2.lblType.Text = "Ctra";
				frmPaymentDetails2.Text = " Contra Voucher Add ";
			}
			frmPaymentDetails2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmPaymentDetails2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
			}
			else
			{
				frmPaymentDetails2.txtNo.Text = Conversions.ToString(0);
			}
			frmPaymentDetails2.btnAddGrid.Visible = true;
			frmPaymentDetails2.btnUpdateGrid.Visible = false;
			frmPaymentDetails2.btnDeleteGrid.Visible = false;
			frmPaymentDetails2.ShowDialog();
			frmPaymentDetails2 = null;
		}
		if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
		{
			frmJournalDetail frmJournalDetail2 = new frmJournalDetail();
			frmJournalDetail2.Text = " Journal Voucher Add ";
			frmJournalDetail2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmJournalDetail2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
			}
			else
			{
				frmJournalDetail2.txtNo.Text = Conversions.ToString(0);
			}
			frmJournalDetail2.btnAddGrid.Visible = true;
			frmJournalDetail2.btnUpdateGrid.Visible = false;
			frmJournalDetail2.btnDeleteGrid.Visible = false;
			frmJournalDetail2.ShowDialog();
			frmJournalDetail2 = null;
		}
		if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
		{
			frmOpeningRecoDetail frmOpeningRecoDetail2 = new frmOpeningRecoDetail();
			frmOpeningRecoDetail2.Text = " Opening Bank Reco Voucher Add ";
			frmOpeningRecoDetail2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmOpeningRecoDetail2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
			}
			else
			{
				frmOpeningRecoDetail2.txtNo.Text = Conversions.ToString(0);
			}
			frmOpeningRecoDetail2.ShowDialog();
			frmOpeningRecoDetail2 = null;
		}
		GetFillGrid();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Payment Voucher No.";
		}
		if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Receipt Voucher No.";
		}
		if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Contra Voucher No.";
		}
		if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Journal Voucher No.";
		}
		if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Op.Bank Reco Voucher No.";
		}
		MyProject.Forms.frmAlterNo.lblAlterTranType.Text = lblTrType.Text;
		MyProject.Forms.frmAlterNo.ShowDialog();
		checked
		{
			if (Operators.CompareString(MyProject.Forms.frmAlterNo.lblBtnStatus.Text, "Y", false) == 0)
			{
				if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
				{
					int num = -1;
					frmPaymentDetails frmPaymentDetails2 = new frmPaymentDetails();
					int num2 = DataGridView1.RowCount - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num3].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num3].Cells[28].Value.ToString().Trim(), MyProject.Forms.frmAlterNo.cmbSubTranType.Text.Trim() + "-" + MyProject.Forms.frmAlterNo.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num = num3;
						}
						num3++;
					}
					if (num != -1)
					{
						DataGridView1.Rows[num].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num];
						if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
						{
							frmPaymentDetails2.lblType.Text = "Pymt";
							frmPaymentDetails2.Text = " Payment Voucher Alter ";
						}
						if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
						{
							frmPaymentDetails2.lblType.Text = "Rcpt";
							frmPaymentDetails2.Text = " Receipt Voucher Alter ";
						}
						if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
						{
							frmPaymentDetails2.lblType.Text = "Ctra";
							frmPaymentDetails2.Text = " Contra Voucher Alter ";
						}
						frmPaymentDetails2.btnSave.Text = "&Update";
						frmPaymentDetails2.btnAddGrid.Visible = true;
						frmPaymentDetails2.btnUpdateGrid.Visible = false;
						frmPaymentDetails2.btnDeleteGrid.Visible = false;
						frmPaymentDetails2.ShowDialog();
						frmPaymentDetails2 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
				{
					int num6 = -1;
					frmJournalDetail frmJournalDetail2 = new frmJournalDetail();
					int num7 = DataGridView1.RowCount - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						int num5 = num7;
						if (num9 > num5)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num8].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
						{
							num6 = num8;
						}
						num8++;
					}
					if (num6 != -1)
					{
						DataGridView1.Rows[num6].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num6];
						frmJournalDetail2.Text = " Journal Voucher Alter ";
						frmJournalDetail2.btnSave.Text = "&Update";
						frmJournalDetail2.btnAddGrid.Visible = true;
						frmJournalDetail2.btnUpdateGrid.Visible = false;
						frmJournalDetail2.btnDeleteGrid.Visible = false;
						frmJournalDetail2.ShowDialog();
						frmJournalDetail2 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
				{
					int num10 = -1;
					frmOpeningRecoDetail frmOpeningRecoDetail2 = new frmOpeningRecoDetail();
					int num11 = DataGridView1.RowCount - 1;
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						int num5 = num11;
						if (num13 > num5)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num12].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
						{
							num10 = num12;
						}
						num12++;
					}
					if (num10 != -1)
					{
						DataGridView1.Rows[num10].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num10];
						frmOpeningRecoDetail2.Text = " Opening Bank Reco Voucher Alter ";
						frmOpeningRecoDetail2.btnSave.Text = "&Update";
						frmOpeningRecoDetail2.ShowDialog();
						frmOpeningRecoDetail2 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				GetFillGrid();
			}
			MyProject.Forms.frmAlterNo = null;
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd4: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				int rowIndex = DataGridView2.CurrentCell.RowIndex;
				int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
				if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
				{
					frmPaymentDetails frmPaymentDetails2 = new frmPaymentDetails();
					int num = DataGridView1.RowCount - 1;
					int num2 = 0;
					int num5 = default(int);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num2].Cells[28].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[7].Value.ToString().Trim(), false) == 0)
						{
							num5 = num2;
						}
						num2++;
					}
					DataGridView1.Rows[num5].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num5];
					if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
					{
						frmPaymentDetails2.lblType.Text = "Pymt";
						frmPaymentDetails2.Text = " Payment Voucher Delete ";
					}
					if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
					{
						frmPaymentDetails2.lblType.Text = "Rcpt";
						frmPaymentDetails2.Text = " Receipt Voucher Delete ";
					}
					if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
					{
						frmPaymentDetails2.lblType.Text = "Ctra";
						frmPaymentDetails2.Text = " Contra Voucher Delete ";
					}
					frmPaymentDetails2.btnSave.Text = "&Delete";
					frmPaymentDetails2.btnAddGrid.Visible = true;
					frmPaymentDetails2.btnUpdateGrid.Visible = false;
					frmPaymentDetails2.btnDeleteGrid.Visible = false;
					frmPaymentDetails2.ShowDialog();
					frmPaymentDetails2 = null;
				}
				if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
				{
					frmJournalDetail frmJournalDetail2 = new frmJournalDetail();
					int num6 = DataGridView1.RowCount - 1;
					int num7 = 0;
					int num9 = default(int);
					while (true)
					{
						int num8 = num7;
						int num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[7].Value, DataGridView2.CurrentRow.Cells[7].Value, false))
						{
							num9 = num7;
						}
						num7++;
					}
					DataGridView1.Rows[num9].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num9];
					frmJournalDetail2.Text = " Journal Voucher Delete ";
					frmJournalDetail2.btnSave.Text = "&Delete";
					frmJournalDetail2.btnAddGrid.Visible = true;
					frmJournalDetail2.btnUpdateGrid.Visible = false;
					frmJournalDetail2.btnDeleteGrid.Visible = false;
					frmJournalDetail2.ShowDialog();
					frmJournalDetail2 = null;
				}
				if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
				{
					frmOpeningRecoDetail frmOpeningRecoDetail2 = new frmOpeningRecoDetail();
					int num10 = DataGridView1.RowCount - 1;
					int num11 = 0;
					int num13 = default(int);
					while (true)
					{
						int num12 = num11;
						int num4 = num10;
						if (num12 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num11].Cells[7].Value, DataGridView2.CurrentRow.Cells[7].Value, false))
						{
							num13 = num11;
						}
						num11++;
					}
					DataGridView1.Rows[num13].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num13];
					frmOpeningRecoDetail2.Text = " Opening Bank Reco Voucher Delete ";
					frmOpeningRecoDetail2.btnSave.Text = "&Delete";
					frmOpeningRecoDetail2.ShowDialog();
					frmOpeningRecoDetail2 = null;
				}
				GetFillGrid();
				DataGridView2.Focus();
				if (rowIndex <= DataGridView2.RowCount - 1)
				{
					DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
					DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
				}
				else
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[columnIndex].Selected = true;
					DataGridView2.CurrentCell = DataGridView2[columnIndex, DataGridView2.RowCount - 1];
				}
				return;
			}
			if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Payment Voucher No.";
			}
			if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Receipt Voucher No.";
			}
			if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Contra Voucher No.";
			}
			if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Journal Voucher No.";
			}
			if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Op.Bank Reco Voucher No.";
			}
			MyProject.Forms.frmAlterNo.lblAlterTranType.Text = lblTrType.Text;
			MyProject.Forms.frmAlterNo.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmAlterNo.lblBtnStatus.Text, "Y", false) == 0)
			{
				if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
				{
					int num14 = -1;
					frmPaymentDetails frmPaymentDetails3 = new frmPaymentDetails();
					int num15 = DataGridView1.RowCount - 1;
					int num16 = 0;
					while (true)
					{
						int num17 = num16;
						int num4 = num15;
						if (num17 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num16].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num16].Cells[28].Value.ToString().Trim(), MyProject.Forms.frmAlterNo.cmbSubTranType.Text.Trim() + "-" + MyProject.Forms.frmAlterNo.txtNo.Text.ToString().Trim(), false) == 0)
						{
							num14 = num16;
						}
						num16++;
					}
					if (num14 != -1)
					{
						DataGridView1.Rows[num14].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num14];
						if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
						{
							frmPaymentDetails3.lblType.Text = "Pymt";
							frmPaymentDetails3.Text = " Payment Voucher Delete ";
						}
						if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
						{
							frmPaymentDetails3.lblType.Text = "Rcpt";
							frmPaymentDetails3.Text = " Receipt Voucher Delete ";
						}
						if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
						{
							frmPaymentDetails3.lblType.Text = "Ctra";
							frmPaymentDetails3.Text = " Contra Voucher Delete ";
						}
						frmPaymentDetails3.btnSave.Text = "&Delete";
						frmPaymentDetails3.btnAddGrid.Visible = false;
						frmPaymentDetails3.btnUpdateGrid.Visible = false;
						frmPaymentDetails3.btnDeleteGrid.Visible = false;
						frmPaymentDetails3.ShowDialog();
						frmPaymentDetails3 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
				{
					int num18 = -1;
					frmJournalDetail frmJournalDetail3 = new frmJournalDetail();
					int num19 = DataGridView1.RowCount - 1;
					int num20 = 0;
					while (true)
					{
						int num21 = num20;
						int num4 = num19;
						if (num21 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num20].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
						{
							num18 = num20;
						}
						num20++;
					}
					if (num18 != -1)
					{
						DataGridView1.Rows[num18].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num18];
						frmJournalDetail3.Text = " Journal Voucher Delete ";
						frmJournalDetail3.btnSave.Text = "&Delete";
						frmJournalDetail3.btnAddGrid.Visible = false;
						frmJournalDetail3.btnUpdateGrid.Visible = false;
						frmJournalDetail3.btnDeleteGrid.Visible = false;
						frmJournalDetail3.ShowDialog();
						frmJournalDetail3 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
				{
					int num22 = -1;
					frmOpeningRecoDetail frmOpeningRecoDetail3 = new frmOpeningRecoDetail();
					int num23 = DataGridView1.RowCount - 1;
					int num24 = 0;
					while (true)
					{
						int num25 = num24;
						int num4 = num23;
						if (num25 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num24].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
						{
							num22 = num24;
						}
						num24++;
					}
					if (num22 != -1)
					{
						DataGridView1.Rows[num22].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num22];
						frmOpeningRecoDetail3.Text = " Opening Bank Reco Voucher Delete ";
						frmOpeningRecoDetail3.btnSave.Text = "&Delete";
						frmOpeningRecoDetail3.ShowDialog();
						frmOpeningRecoDetail3 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				GetFillGrid();
			}
			MyProject.Forms.frmAlterNo = null;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 30;
		DataGridView2.RowCount = 0;
		DataGridView2.Columns[14].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[14].ValueType = typeof(double);
		DataGridView2.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		checked
		{
			if (Operators.CompareString(txtSearch.Text, "", false) == 0)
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
					DataGridView2.Rows.Add();
					if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
					{
						int num5 = 0;
						int num6;
						do
						{
							DataGridView2.Rows[num2].Cells[num5].Value = DataGridView1.Rows[num2].Cells[num5].Value.ToString().Trim();
							num5++;
							num6 = num5;
							num4 = 6;
						}
						while (num6 <= num4);
						DataGridView2.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num2].Cells[28].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
						DataGridView2.Rows[num2].Cells[29].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value);
						int num7 = 9;
						int num8;
						do
						{
							if (num7 == 14)
							{
								if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
								{
									DataGridView2.Rows[num2].Cells[num7].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[num7 - 1].Value.ToString().Trim());
								}
								else
								{
									DataGridView2.Rows[num2].Cells[num7].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[num7].Value.ToString().Trim());
								}
							}
							else
							{
								DataGridView2.Rows[num2].Cells[num7].Value = DataGridView1.Rows[num2].Cells[num7].Value.ToString().Trim();
							}
							num7++;
							num8 = num7;
							num4 = 27;
						}
						while (num8 <= num4);
					}
					else
					{
						int num9 = 0;
						int num10;
						do
						{
							if (num9 != 8)
							{
								DataGridView2.Rows[num2].Cells[num9].Value = DataGridView1.Rows[num2].Cells[num9].Value.ToString().Trim();
							}
							else
							{
								DataGridView2.Rows[num2].Cells[num9].Value = DataGridView1.Rows[num2].Cells[num9].Value.ToString().Substring(0, 10);
							}
							if (num9 == 14)
							{
								if ((Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0))
								{
									DataGridView2.Rows[num2].Cells[num9].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[num9 - 1].Value.ToString().Trim());
								}
								else
								{
									DataGridView2.Rows[num2].Cells[num9].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[num9].Value.ToString().Trim());
								}
							}
							num9++;
							num10 = num9;
							num4 = 27;
						}
						while (num10 <= num4);
					}
					num2++;
				}
			}
			else
			{
				int num11 = 0;
				int num12 = DataGridView1.RowCount - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					int num4 = num12;
					if (num14 > num4)
					{
						break;
					}
					int num15 = Strings.Len(DataGridView1.Rows[num13].Cells[cmpColumnNo].Value.ToString().Trim());
					int num16 = 1;
					while (true)
					{
						int num17 = num16;
						num4 = num15;
						if (num17 > num4)
						{
							break;
						}
						if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView1.Rows[num13].Cells[cmpColumnNo].Value.ToString().Trim(), num16, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
							{
								int num18 = 0;
								int num19;
								do
								{
									DataGridView2.Rows[num11].Cells[num18].Value = DataGridView1.Rows[num13].Cells[num18].Value.ToString().Trim();
									num18++;
									num19 = num18;
									num4 = 6;
								}
								while (num19 <= num4);
								DataGridView2.Rows[num11].Cells[7].Value = DataGridView1.Rows[num13].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num13].Cells[28].Value.ToString().Trim();
								DataGridView2.Rows[num11].Cells[8].Value = DataGridView1.Rows[num13].Cells[8].Value.ToString().Substring(0, 10);
								DataGridView2.Rows[num11].Cells[29].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num13].Cells[7].Value);
								int num20 = 9;
								int num21;
								do
								{
									if (num20 == 14)
									{
										if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
										{
											DataGridView2.Rows[num11].Cells[num20].Value = Conversion.Val(DataGridView1.Rows[num13].Cells[num20 - 1].Value.ToString().Trim());
										}
										else
										{
											DataGridView2.Rows[num11].Cells[num20].Value = Conversion.Val(DataGridView1.Rows[num13].Cells[num20].Value.ToString().Trim());
										}
									}
									else
									{
										DataGridView2.Rows[num11].Cells[num20].Value = DataGridView1.Rows[num13].Cells[num20].Value.ToString().Trim();
									}
									num20++;
									num21 = num20;
									num4 = 27;
								}
								while (num21 <= num4);
							}
							else
							{
								int num22 = 0;
								int num23;
								do
								{
									if (num22 != 8)
									{
										DataGridView2.Rows[num11].Cells[num22].Value = DataGridView1.Rows[num13].Cells[num22].Value.ToString().Trim();
									}
									else
									{
										DataGridView2.Rows[num11].Cells[num22].Value = DataGridView1.Rows[num13].Cells[num22].Value.ToString().Substring(0, 10);
									}
									if (num22 == 14)
									{
										if ((Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0))
										{
											DataGridView2.Rows[num11].Cells[num22].Value = Conversion.Val(DataGridView1.Rows[num13].Cells[num22 - 1].Value.ToString().Trim());
										}
										else
										{
											DataGridView2.Rows[num11].Cells[num22].Value = Conversion.Val(DataGridView1.Rows[num13].Cells[num22].Value.ToString().Trim());
										}
									}
									num22++;
									num23 = num22;
									num4 = 27;
								}
								while (num23 <= num4);
							}
							num11++;
						}
						num16++;
					}
					num13++;
				}
			}
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[1].Visible = false;
			DataGridView2.Columns[2].Visible = false;
			DataGridView2.Columns[3].Visible = false;
			DataGridView2.Columns[4].Visible = false;
			DataGridView2.Columns[5].Visible = false;
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].Width = 70;
			DataGridView2.Columns[8].Width = 75;
			DataGridView2.Columns[9].Width = 200;
			DataGridView2.Columns[10].Visible = false;
			DataGridView2.Columns[11].Visible = false;
			DataGridView2.Columns[12].Visible = false;
			DataGridView2.Columns[13].Visible = false;
			DataGridView2.Columns[14].Width = 100;
			DataGridView2.Columns[15].Visible = false;
			DataGridView2.Columns[16].Width = 70;
			DataGridView2.Columns[17].Width = 100;
			DataGridView2.Columns[18].Width = 100;
			DataGridView2.Columns[19].Width = 300;
			DataGridView2.Columns[20].Width = 300;
			DataGridView2.Columns[21].Width = 300;
			DataGridView2.Columns[22].Visible = false;
			DataGridView2.Columns[23].Visible = false;
			DataGridView2.Columns[24].Visible = false;
			DataGridView2.Columns[25].Visible = false;
			DataGridView2.Columns[6].HeaderText = "Type";
			DataGridView2.Columns[7].HeaderText = "Vou.No.";
			DataGridView2.Columns[8].HeaderText = "Vou.Date";
			DataGridView2.Columns[9].HeaderText = "Cash/Bank";
			DataGridView2.Columns[14].HeaderText = "Amount";
			DataGridView2.Columns[16].HeaderText = "Chq.No.";
			DataGridView2.Columns[17].HeaderText = "Chq.Date";
			DataGridView2.Columns[18].HeaderText = "Bill No.";
			DataGridView2.Columns[19].HeaderText = "Paid To";
			DataGridView2.Columns[20].HeaderText = "Particular1";
			DataGridView2.Columns[21].HeaderText = "Particular2";
			DataGridView2.ClearSelection();
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if ((cmbSearch.SelectedIndex == 0) & (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0))
		{
			cmpColumnNo = 14;
		}
		if ((cmbSearch.SelectedIndex == 0) & (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
		{
			cmpColumnNo = 14;
		}
		if ((cmbSearch.SelectedIndex == 0) & (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0))
		{
			cmpColumnNo = 13;
		}
		if ((cmbSearch.SelectedIndex == 0) & (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0))
		{
			cmpColumnNo = 13;
		}
		if ((cmbSearch.SelectedIndex == 0) & (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0))
		{
			cmpColumnNo = 14;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 16;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 18;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 19;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 20;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 21;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 9;
		}
		if (cmbSearch.SelectedIndex == 7)
		{
			cmpColumnNo = 28;
		}
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = lblTrType.Text;
		MyProject.Forms.frmReportPVRegister.ShowDialog();
	}

	private void btnPrintVoucher_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPayment.lblType.Text = lblTrType.Text;
		MyProject.Forms.frmReportPayment.ShowDialog();
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
			{
				frmPaymentDetails frmPaymentDetails2 = new frmPaymentDetails();
				int num = DataGridView1.RowCount - 1;
				int num2 = 0;
				int num5 = default(int);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num2].Cells[28].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[7].Value.ToString().Trim(), false) == 0)
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num5];
				if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
				{
					frmPaymentDetails2.lblType.Text = "Pymt";
					frmPaymentDetails2.Text = " Payment Voucher Alter ";
				}
				if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
				{
					frmPaymentDetails2.lblType.Text = "Rcpt";
					frmPaymentDetails2.Text = " Receipt Voucher Alter ";
				}
				if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
				{
					frmPaymentDetails2.lblType.Text = "Ctra";
					frmPaymentDetails2.Text = " Contra Voucher Alter ";
				}
				frmPaymentDetails2.btnSave.Text = "&Update";
				frmPaymentDetails2.btnAddGrid.Visible = true;
				frmPaymentDetails2.btnUpdateGrid.Visible = false;
				frmPaymentDetails2.btnDeleteGrid.Visible = false;
				frmPaymentDetails2.ShowDialog();
				frmPaymentDetails2 = null;
			}
			if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
			{
				frmJournalDetail frmJournalDetail2 = new frmJournalDetail();
				int num6 = DataGridView1.RowCount - 1;
				int num7 = 0;
				int num9 = default(int);
				while (true)
				{
					int num8 = num7;
					int num4 = num6;
					if (num8 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[7].Value, DataGridView2.CurrentRow.Cells[7].Value, false))
					{
						num9 = num7;
					}
					num7++;
				}
				DataGridView1.Rows[num9].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num9];
				frmJournalDetail2.Text = " Journal Voucher Alter ";
				frmJournalDetail2.btnSave.Text = "&Update";
				frmJournalDetail2.btnAddGrid.Visible = true;
				frmJournalDetail2.btnUpdateGrid.Visible = false;
				frmJournalDetail2.btnDeleteGrid.Visible = false;
				frmJournalDetail2.ShowDialog();
				frmJournalDetail2 = null;
			}
			if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
			{
				frmOpeningRecoDetail frmOpeningRecoDetail2 = new frmOpeningRecoDetail();
				int num10 = DataGridView1.RowCount - 1;
				int num11 = 0;
				int num13 = default(int);
				while (true)
				{
					int num12 = num11;
					int num4 = num10;
					if (num12 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num11].Cells[7].Value, DataGridView2.CurrentRow.Cells[7].Value, false))
					{
						num13 = num11;
					}
					num11++;
				}
				DataGridView1.Rows[num13].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num13];
				frmOpeningRecoDetail2.Text = " Opening Bank Reco Voucher Alter ";
				frmOpeningRecoDetail2.btnSave.Text = "&Update";
				frmOpeningRecoDetail2.ShowDialog();
				frmOpeningRecoDetail2 = null;
			}
			GetFillGrid();
			DataGridView2.Focus();
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void DataGridView2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			if ((Operators.CompareString(lblTrType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0))
			{
				frmPaymentDetails frmPaymentDetails2 = new frmPaymentDetails();
				int num = DataGridView1.RowCount - 1;
				int num2 = 0;
				int num5 = default(int);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[27].Value.ToString().Trim() + "-" + DataGridView1.Rows[num2].Cells[28].Value.ToString().Trim(), DataGridView2.CurrentRow.Cells[7].Value.ToString().Trim(), false) == 0)
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num5];
				if (Operators.CompareString(lblTrType.Text, "Pymt", false) == 0)
				{
					frmPaymentDetails2.lblType.Text = "Pymt";
					frmPaymentDetails2.Text = " Payment Voucher Alter ";
				}
				if (Operators.CompareString(lblTrType.Text, "Rcpt", false) == 0)
				{
					frmPaymentDetails2.lblType.Text = "Rcpt";
					frmPaymentDetails2.Text = " Receipt Voucher Alter ";
				}
				if (Operators.CompareString(lblTrType.Text, "Ctra", false) == 0)
				{
					frmPaymentDetails2.lblType.Text = "Ctra";
					frmPaymentDetails2.Text = " Contra Voucher Alter ";
				}
				frmPaymentDetails2.btnSave.Text = "&Update";
				frmPaymentDetails2.btnAddGrid.Visible = true;
				frmPaymentDetails2.btnUpdateGrid.Visible = false;
				frmPaymentDetails2.btnDeleteGrid.Visible = false;
				frmPaymentDetails2.ShowDialog();
				frmPaymentDetails2 = null;
			}
			if (Operators.CompareString(lblTrType.Text, "Jrnl", false) == 0)
			{
				frmJournalDetail frmJournalDetail2 = new frmJournalDetail();
				int num6 = DataGridView1.RowCount - 1;
				int num7 = 0;
				int num9 = default(int);
				while (true)
				{
					int num8 = num7;
					int num4 = num6;
					if (num8 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[7].Value, DataGridView2.CurrentRow.Cells[7].Value, false))
					{
						num9 = num7;
					}
					num7++;
				}
				DataGridView1.Rows[num9].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num9];
				frmJournalDetail2.Text = " Journal Voucher Alter ";
				frmJournalDetail2.btnSave.Text = "&Update";
				frmJournalDetail2.btnAddGrid.Visible = true;
				frmJournalDetail2.btnUpdateGrid.Visible = false;
				frmJournalDetail2.btnDeleteGrid.Visible = false;
				frmJournalDetail2.ShowDialog();
				frmJournalDetail2 = null;
			}
			if (Operators.CompareString(lblTrType.Text, "OpBR", false) == 0)
			{
				frmOpeningRecoDetail frmOpeningRecoDetail2 = new frmOpeningRecoDetail();
				int num10 = DataGridView1.RowCount - 1;
				int num11 = 0;
				int num13 = default(int);
				while (true)
				{
					int num12 = num11;
					int num4 = num10;
					if (num12 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num11].Cells[7].Value, DataGridView2.CurrentRow.Cells[7].Value, false))
					{
						num13 = num11;
					}
					num11++;
				}
				DataGridView1.Rows[num13].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num13];
				frmOpeningRecoDetail2.Text = " Opening Bank Reco Voucher Alter ";
				frmOpeningRecoDetail2.btnSave.Text = "&Update";
				frmOpeningRecoDetail2.ShowDialog();
				frmOpeningRecoDetail2 = null;
			}
			GetFillGrid();
			DataGridView2.Focus();
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
		}
	}
}
