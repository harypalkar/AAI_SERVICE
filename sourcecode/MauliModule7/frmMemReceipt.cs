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
public class frmMemReceipt : Form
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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("btnPrintRegister")]
	private Button _btnPrintRegister;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblTrType")]
	private Label _lblTrType;

	[AccessedThroughProperty("btnPrintVoucher")]
	private Button _btnPrintVoucher;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("btnMultiDelete")]
	private Button _btnMultiDelete;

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

	internal virtual Button btnMultiDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMultiDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMultiDelete_Click;
			if (_btnMultiDelete != null)
			{
				_btnMultiDelete.Click -= value2;
			}
			_btnMultiDelete = value;
			if (_btnMultiDelete != null)
			{
				_btnMultiDelete.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMemReceipt()
	{
		base.KeyDown += frmMemReceipt_KeyDown;
		base.Load += frmMemReceipt_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemReceipt));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblTrType = new System.Windows.Forms.Label();
		this.btnPrintVoucher = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnMultiDelete = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(884, 497);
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
		location = new System.Drawing.Point(6, 97);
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
		location = new System.Drawing.Point(6, 58);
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
		location = new System.Drawing.Point(6, 19);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(0, 0);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(856, 196);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 18;
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		this.GroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(877, 233);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(110, 90);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[8] { "Amount", "Cheque No.", "Bank Name", "Member Name", "Flat No.", "Particular", "Cash/Bank", "Receipt No." });
		System.Windows.Forms.ComboBox comboBox = this.cmbSearch;
		location = new System.Drawing.Point(6, 19);
		comboBox.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSearch;
		size = new System.Drawing.Size(102, 21);
		comboBox2.Size = size;
		this.cmbSearch.TabIndex = 5;
		System.Windows.Forms.TextBox textBox = this.txtSearch;
		location = new System.Drawing.Point(6, 54);
		textBox.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox2 = this.txtSearch;
		size = new System.Drawing.Size(102, 20);
		textBox2.Size = size;
		this.txtSearch.TabIndex = 6;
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
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
		dataGridViewCellStyle.Padding = padding;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(0, 0);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(871, 566);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 11;
		this.lblTrType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTrType;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.lblTrType.Name = "lblTrType";
		System.Windows.Forms.Label label2 = this.lblTrType;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblTrType.TabIndex = 32;
		this.lblTrType.Text = "Label1";
		this.btnPrintVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnPrintVoucher;
		location = new System.Drawing.Point(5, 86);
		button11.Location = location;
		this.btnPrintVoucher.Name = "btnPrintVoucher";
		System.Windows.Forms.Button button12 = this.btnPrintVoucher;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnPrintVoucher.TabIndex = 9;
		this.btnPrintVoucher.Text = "Print &Receipt";
		this.btnPrintVoucher.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnMultiDelete);
		this.GroupBox2.Controls.Add(this.btnAdd);
		this.GroupBox2.Controls.Add(this.btnUpdate);
		this.GroupBox2.Controls.Add(this.btnDelete);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(878, 12);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(110, 184);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.btnMultiDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnMultiDelete;
		location = new System.Drawing.Point(6, 136);
		button13.Location = location;
		this.btnMultiDelete.Name = "btnMultiDelete";
		System.Windows.Forms.Button button14 = this.btnMultiDelete;
		size = new System.Drawing.Size(99, 33);
		button14.Size = size;
		this.btnMultiDelete.TabIndex = 4;
		this.btnMultiDelete.Text = "&Multi Delete";
		this.btnMultiDelete.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.btnPrintRegister);
		this.GroupBox3.Controls.Add(this.btnPrintVoucher);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(878, 330);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(110, 140);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 7;
		this.GroupBox3.TabStop = false;
		this.grpVisible.Controls.Add(this.lblTrType);
		System.Windows.Forms.GroupBox groupBox7 = this.grpVisible;
		location = new System.Drawing.Point(908, 530);
		groupBox7.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox8 = this.grpVisible;
		size = new System.Drawing.Size(55, 36);
		groupBox8.Size = size;
		this.grpVisible.TabIndex = 36;
		this.grpVisible.TabStop = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button2;
		location = new System.Drawing.Point(749, 271);
		button15.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button16 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button16.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemReceipt";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Receipt List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public DataSet GetFillGrid()
	{
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = ((Operators.CompareString(lblTrType.Text, "MJnl", false) != 0) ? new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='" + lblTrType.Text + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", oleDbConnection) : new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranType)='" + lblTrType.Text + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", oleDbConnection));
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridView2.ColumnCount = 14;
		DataGridView2.Columns[5].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[5].ValueType = typeof(double);
		DataGridView2.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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
				DataGridView2.Rows.Add();
				DataGridView2.Rows[num2].Cells[0].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
				if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString().Trim();
				}
				else
				{
					DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
				}
				DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString().Trim();
				if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[5].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim());
				}
				if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[5].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value));
				}
				if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value));
				}
				DataGridView2.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[11].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[12].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[13].Value = DataGridView1.Rows[num2].Cells[15].Value.ToString().Trim();
				num2++;
			}
			DataGridView2.Columns[0].HeaderText = "No.";
			DataGridView2.Columns[1].HeaderText = "Date";
			DataGridView2.Columns[2].HeaderText = "Cash/Bank";
			DataGridView2.Columns[3].HeaderText = "Flat No";
			DataGridView2.Columns[4].HeaderText = "Mem.Name";
			DataGridView2.Columns[5].HeaderText = "Amount";
			DataGridView2.Columns[6].HeaderText = "Chq. No.";
			DataGridView2.Columns[7].HeaderText = "Chq.Date";
			DataGridView2.Columns[8].HeaderText = "Bank";
			DataGridView2.Columns[9].HeaderText = "Bill No.";
			DataGridView2.Columns[10].HeaderText = "Particular1";
			DataGridView2.Columns[11].HeaderText = "Particular2";
			DataGridView2.Columns[12].HeaderText = "Particular3";
			DataGridView2.Columns[13].HeaderText = "Clear Date";
			DataGridView2.Columns[0].Width = 70;
			DataGridView2.Columns[1].Width = 70;
			DataGridView2.Columns[2].Width = 200;
			DataGridView2.Columns[3].Width = 100;
			DataGridView2.Columns[4].Width = 200;
			DataGridView2.Columns[5].Width = 100;
			DataGridView2.Columns[6].Width = 100;
			DataGridView2.Columns[13].Width = 110;
			if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
			{
				DataGridView2.Columns[2].Visible = false;
			}
			DataGridView2.ClearSelection();
			if (DataGridView2.RowCount == 0)
			{
				Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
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
				btnMultiDelete.Enabled = false;
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void frmMemReceipt_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMemReceipt_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		txtSearch.Text = "";
		GetFillGrid();
		if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
		{
			btnPrintVoucher.Visible = false;
		}
		else if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
		{
			btnMultiDelete.Visible = false;
			btnPrintRegister.Visible = false;
			btnPrintVoucher.Visible = false;
			GroupBox1.Visible = false;
		}
		else
		{
			btnMultiDelete.Visible = true;
			btnPrintRegister.Visible = true;
			btnPrintVoucher.Visible = true;
			GroupBox1.Visible = true;
		}
		btnAdd.Focus();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
		{
			frmMemReceiptDetailBif frmMemReceiptDetailBif2 = new frmMemReceiptDetailBif();
			if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
			{
				frmMemReceiptDetailBif2.lblType.Text = "MRct";
				frmMemReceiptDetailBif2.Text = " Member Receipt (Bifurcation) Add ";
				frmMemReceiptDetailBif2.lblTranStat.Text = "No";
			}
			if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
			{
				frmMemReceiptDetailBif2.lblType.Text = "MAdj";
				frmMemReceiptDetailBif2.Text = " Member Adjustment Add ";
				frmMemReceiptDetailBif2.lblTranStat.Text = "Yes";
			}
			frmMemReceiptDetailBif2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmMemReceiptDetailBif2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
			}
			else
			{
				frmMemReceiptDetailBif2.txtNo.Text = Conversions.ToString(0);
			}
			frmMemReceiptDetailBif2.ShowDialog();
			frmMemReceiptDetailBif2 = null;
		}
		else if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
		{
			frmMemberJournalDetail frmMemberJournalDetail2 = new frmMemberJournalDetail();
			frmMemberJournalDetail2.Text = " Member Journal Add ";
			frmMemberJournalDetail2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmMemberJournalDetail2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
			}
			else
			{
				frmMemberJournalDetail2.txtNo.Text = Conversions.ToString(0);
			}
			frmMemberJournalDetail2.btnAddGrid.Visible = true;
			frmMemberJournalDetail2.btnUpdateGrid.Visible = false;
			frmMemberJournalDetail2.btnDeleteGrid.Visible = false;
			frmMemberJournalDetail2.ShowDialog();
			frmMemberJournalDetail2 = null;
		}
		else
		{
			frmMemReceiptDetail frmMemReceiptDetail2 = new frmMemReceiptDetail();
			if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
			{
				frmMemReceiptDetail2.lblType.Text = "MRct";
				frmMemReceiptDetail2.Text = " Member Receipt Add ";
				frmMemReceiptDetail2.lblTranStat.Text = "No";
			}
			if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
			{
				frmMemReceiptDetail2.lblType.Text = "MAdj";
				frmMemReceiptDetail2.Text = " Member Adjustment Add ";
				frmMemReceiptDetail2.lblTranStat.Text = "Yes";
			}
			frmMemReceiptDetail2.btnSave.Text = "&Save";
			if (DataGridView1.RowCount > 0)
			{
				frmMemReceiptDetail2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
			}
			else
			{
				frmMemReceiptDetail2.txtNo.Text = Conversions.ToString(0);
			}
			frmMemReceiptDetail2.ShowDialog();
			frmMemReceiptDetail2 = null;
		}
		GetFillGrid();
		btnAdd.Focus();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Member Receipt No.";
		}
		if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Member Adjustment No.";
		}
		if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Member Journal No.";
		}
		MyProject.Forms.frmAlterNo.ShowDialog();
		checked
		{
			if (Operators.CompareString(MyProject.Forms.frmAlterNo.lblBtnStatus.Text, "Y", false) == 0)
			{
				int num = -1;
				if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
				{
					frmMemReceiptDetailBif frmMemReceiptDetailBif2 = new frmMemReceiptDetailBif();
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num3].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
						{
							num = num3;
						}
						num3++;
					}
					if (num != -1)
					{
						DataGridView1.Rows[num].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num];
						if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
						{
							frmMemReceiptDetailBif2.lblType.Text = "MRct";
							frmMemReceiptDetailBif2.Text = " Member Receipt Update ";
							frmMemReceiptDetailBif2.lblTranStat.Text = "No";
						}
						if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
						{
							frmMemReceiptDetailBif2.lblType.Text = "MAdj";
							frmMemReceiptDetailBif2.Text = " Member Adjustment Update ";
							frmMemReceiptDetailBif2.lblTranStat.Text = "No";
						}
						frmMemReceiptDetailBif2.btnSave.Text = "&Update";
						frmMemReceiptDetailBif2.ShowDialog();
						frmMemReceiptDetailBif2 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				else if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
				{
					frmMemberJournalDetail frmMemberJournalDetail2 = new frmMemberJournalDetail();
					int num6 = DataGridView1.RowCount - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num5 = num6;
						if (num8 > num5)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
						{
							num = num7;
						}
						num7++;
					}
					if (num != -1)
					{
						DataGridView1.Rows[num].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num];
						frmMemberJournalDetail2.Text = " Member Journal Update ";
						frmMemberJournalDetail2.btnSave.Text = "&Update";
						frmMemberJournalDetail2.ShowDialog();
						frmMemberJournalDetail2 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				else
				{
					frmMemReceiptDetail frmMemReceiptDetail2 = new frmMemReceiptDetail();
					int num9 = DataGridView1.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num5 = num9;
						if (num11 > num5)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
						{
							num = num10;
						}
						num10++;
					}
					if (num != -1)
					{
						DataGridView1.Rows[num].Selected = true;
						DataGridView1.CurrentCell = DataGridView1[7, num];
						if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
						{
							frmMemReceiptDetail2.lblType.Text = "MRct";
							frmMemReceiptDetail2.Text = " Member Receipt Update ";
							frmMemReceiptDetail2.lblTranStat.Text = "No";
						}
						if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
						{
							frmMemReceiptDetail2.lblType.Text = "MAdj";
							frmMemReceiptDetail2.Text = " Member Adjustment Update ";
							frmMemReceiptDetail2.lblTranStat.Text = "No";
						}
						frmMemReceiptDetail2.btnSave.Text = "&Update";
						frmMemReceiptDetail2.ShowDialog();
						frmMemReceiptDetail2 = null;
					}
					else
					{
						Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
					}
				}
				GetFillGrid();
			}
			MyProject.Forms.frmAlterNo = null;
			btnUpdate.Focus();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (DataGridView2.SelectedRows.Count != 1)
			{
				if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
				{
					MyProject.Forms.frmAlterNo.Text = "Enter Member Receipt No.";
				}
				if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
				{
					MyProject.Forms.frmAlterNo.Text = "Enter Member Adjustment No.";
				}
				if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
				{
					MyProject.Forms.frmAlterNo.Text = "Enter Member Journal No.";
				}
				MyProject.Forms.frmAlterNo.ShowDialog();
				if (Operators.CompareString(MyProject.Forms.frmAlterNo.lblBtnStatus.Text, "Y", false) == 0)
				{
					int num = -1;
					if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
					{
						frmMemReceiptDetailBif frmMemReceiptDetailBif2 = new frmMemReceiptDetailBif();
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
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num3].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
							{
								num = num3;
							}
							num3++;
						}
						if (num != -1)
						{
							DataGridView1.Rows[num].Selected = true;
							DataGridView1.CurrentCell = DataGridView1[7, num];
							if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
							{
								frmMemReceiptDetailBif2.lblType.Text = "MRct";
								frmMemReceiptDetailBif2.Text = " Member Receipt Delete ";
								frmMemReceiptDetailBif2.lblTranStat.Text = "No";
							}
							if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
							{
								frmMemReceiptDetailBif2.lblType.Text = "MAdj";
								frmMemReceiptDetailBif2.Text = " Member Adjustment Delete ";
								frmMemReceiptDetailBif2.lblTranStat.Text = "No";
							}
							frmMemReceiptDetailBif2.btnSave.Text = "&Delete";
							frmMemReceiptDetailBif2.ShowDialog();
							frmMemReceiptDetailBif2 = null;
						}
						else
						{
							Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
						}
					}
					else if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
					{
						frmMemberJournalDetail frmMemberJournalDetail2 = new frmMemberJournalDetail();
						int num6 = DataGridView1.RowCount - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							int num5 = num6;
							if (num8 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
							{
								num = num7;
							}
							num7++;
						}
						if (num != -1)
						{
							DataGridView1.Rows[num].Selected = true;
							DataGridView1.CurrentCell = DataGridView1[7, num];
							frmMemberJournalDetail2.Text = " Member Journal Update ";
							frmMemberJournalDetail2.btnSave.Text = "&Delete";
							frmMemberJournalDetail2.ShowDialog();
							frmMemberJournalDetail2 = null;
						}
						else
						{
							Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
						}
					}
					else
					{
						frmMemReceiptDetail frmMemReceiptDetail2 = new frmMemReceiptDetail();
						int num9 = DataGridView1.RowCount - 1;
						int num10 = 0;
						while (true)
						{
							int num11 = num10;
							int num5 = num9;
							if (num11 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmAlterNo.txtNo.Text.ToString()), false))
							{
								num = num10;
							}
							num10++;
						}
						if (num != -1)
						{
							DataGridView1.Rows[num].Selected = true;
							DataGridView1.CurrentCell = DataGridView1[7, num];
							if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
							{
								frmMemReceiptDetail2.lblType.Text = "MRct";
								frmMemReceiptDetail2.Text = " Member Receipt Delete ";
								frmMemReceiptDetail2.lblTranStat.Text = "No";
							}
							if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
							{
								frmMemReceiptDetail2.lblType.Text = "MAdj";
								frmMemReceiptDetail2.Text = " Member Adjustment Delete ";
								frmMemReceiptDetail2.lblTranStat.Text = "No";
							}
							frmMemReceiptDetail2.btnSave.Text = "&Delete";
							frmMemReceiptDetail2.ShowDialog();
							frmMemReceiptDetail2 = null;
						}
						else
						{
							Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
						}
					}
					GetFillGrid();
				}
				MyProject.Forms.frmAlterNo = null;
				btnDelete.Focus();
			}
			if (DataGridView2.SelectedRows.Count != 1)
			{
				return;
			}
			int rowIndex = DataGridView2.CurrentCell.RowIndex;
			int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
			int num15 = default(int);
			if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
			{
				frmMemReceiptDetailBif frmMemReceiptDetailBif3 = new frmMemReceiptDetailBif();
				int num12 = DataGridView1.RowCount - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					int num5 = num12;
					if (num14 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num13].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
					{
						num15 = num13;
					}
					num13++;
				}
				DataGridView1.Rows[num15].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num15];
				if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
				{
					frmMemReceiptDetailBif3.lblType.Text = "MRct";
					frmMemReceiptDetailBif3.Text = " Member Receipt Delete ";
					frmMemReceiptDetailBif3.lblTranStat.Text = "No";
				}
				if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
				{
					frmMemReceiptDetailBif3.lblType.Text = "MAdj";
					frmMemReceiptDetailBif3.Text = " Member Adjustment Delete ";
					frmMemReceiptDetailBif3.lblTranStat.Text = "No";
				}
				frmMemReceiptDetailBif3.btnSave.Text = "&Delete";
				frmMemReceiptDetailBif3.ShowDialog();
				frmMemReceiptDetailBif3 = null;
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
			if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
			{
				frmMemberJournalDetail frmMemberJournalDetail3 = new frmMemberJournalDetail();
				int num16 = DataGridView1.RowCount - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					int num5 = num16;
					if (num18 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num17].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
					{
						num15 = num17;
					}
					num17++;
				}
				DataGridView1.Rows[num15].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num15];
				frmMemberJournalDetail3.Text = " Member Journal Delete ";
				frmMemberJournalDetail3.btnSave.Text = "&Delete";
				frmMemberJournalDetail3.ShowDialog();
				frmMemberJournalDetail3 = null;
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
			frmMemReceiptDetail frmMemReceiptDetail3 = new frmMemReceiptDetail();
			int num19 = DataGridView1.RowCount - 1;
			int num20 = 0;
			while (true)
			{
				int num21 = num20;
				int num5 = num19;
				if (num21 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num20].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
				{
					num15 = num20;
				}
				num20++;
			}
			DataGridView1.Rows[num15].Selected = true;
			DataGridView1.CurrentCell = DataGridView1[7, num15];
			if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
			{
				frmMemReceiptDetail3.lblType.Text = "MRct";
				frmMemReceiptDetail3.Text = " Member Receipt Delete ";
				frmMemReceiptDetail3.lblTranStat.Text = "No";
			}
			if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
			{
				frmMemReceiptDetail3.lblType.Text = "MAdj";
				frmMemReceiptDetail3.Text = " Member Adjustment Delete ";
				frmMemReceiptDetail3.lblTranStat.Text = "No";
			}
			frmMemReceiptDetail3.btnSave.Text = "&Delete";
			frmMemReceiptDetail3.ShowDialog();
			frmMemReceiptDetail3 = null;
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
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 13;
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
			cmpColumnNo = 38;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 10;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 20;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 9;
		}
		if (cmbSearch.SelectedIndex == 7)
		{
			cmpColumnNo = 7;
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 14;
		DataGridView2.RowCount = 0;
		DataGridView2.Columns[5].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[5].ValueType = typeof(double);
		DataGridView2.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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
					if (num3 <= num4)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[num2].Cells[0].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
						DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[5].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim());
						DataGridView2.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[11].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[12].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[13].Value = DataGridView1.Rows[num2].Cells[15].Value.ToString().Trim();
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
					int num9 = Strings.Len(DataGridView1.Rows[num7].Cells[cmpColumnNo].Value.ToString().Trim());
					int num10 = 1;
					while (true)
					{
						int num11 = num10;
						num4 = num9;
						if (num11 > num4)
						{
							break;
						}
						if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView1.Rows[num7].Cells[cmpColumnNo].Value.ToString().Trim(), num10, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num5].Cells[0].Value = DataGridView1.Rows[num7].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[1].Value = DataGridView1.Rows[num7].Cells[8].Value.ToString().Substring(0, 10);
							DataGridView2.Rows[num5].Cells[2].Value = DataGridView1.Rows[num7].Cells[9].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[3].Value = DataGridView1.Rows[num7].Cells[10].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[4].Value = DataGridView1.Rows[num7].Cells[38].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[5].Value = Conversion.Val(DataGridView1.Rows[num7].Cells[13].Value.ToString().Trim());
							DataGridView2.Rows[num5].Cells[6].Value = DataGridView1.Rows[num7].Cells[16].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[7].Value = DataGridView1.Rows[num7].Cells[17].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[8].Value = DataGridView1.Rows[num7].Cells[18].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[9].Value = DataGridView1.Rows[num7].Cells[19].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[10].Value = DataGridView1.Rows[num7].Cells[20].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[11].Value = DataGridView1.Rows[num7].Cells[21].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[12].Value = DataGridView1.Rows[num7].Cells[22].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[13].Value = DataGridView1.Rows[num7].Cells[15].Value.ToString().Trim();
							num5++;
						}
						num10++;
					}
					num7++;
				}
			}
			DataGridView2.Columns[0].HeaderText = "No.";
			DataGridView2.Columns[1].HeaderText = "Date";
			DataGridView2.Columns[2].HeaderText = "Cash/Bank";
			DataGridView2.Columns[3].HeaderText = "Flat No";
			DataGridView2.Columns[4].HeaderText = "Mem.Name";
			DataGridView2.Columns[5].HeaderText = "Amount";
			DataGridView2.Columns[6].HeaderText = "Chq. No.";
			DataGridView2.Columns[7].HeaderText = "Chq.Date";
			DataGridView2.Columns[8].HeaderText = "Bank";
			DataGridView2.Columns[9].HeaderText = "Bill No.";
			DataGridView2.Columns[10].HeaderText = "Particular1";
			DataGridView2.Columns[11].HeaderText = "Particular2";
			DataGridView2.Columns[12].HeaderText = "Particular3";
			DataGridView2.Columns[13].HeaderText = "Clear Date";
			DataGridView2.Columns[0].Width = 70;
			DataGridView2.Columns[1].Width = 70;
			DataGridView2.Columns[2].Width = 200;
			DataGridView2.Columns[3].Width = 100;
			DataGridView2.Columns[4].Width = 200;
			DataGridView2.Columns[5].Width = 100;
			DataGridView2.Columns[6].Width = 100;
			DataGridView2.Columns[13].Width = 110;
			DataGridView2.ClearSelection();
		}
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportPVRegister.lblType.Text = lblTrType.Text;
		MyProject.Forms.frmReportPVRegister.ShowDialog();
		MyProject.Forms.frmReportPVRegister = null;
	}

	private void btnPrintVoucher_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberReceiptPrint.lblType.Text = "MRct";
		MyProject.Forms.frmReportMemberReceiptPrint.ShowDialog();
		MyProject.Forms.frmReportMemberReceiptPrint = null;
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			int num5 = default(int);
			if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
			{
				frmMemReceiptDetailBif frmMemReceiptDetailBif2 = new frmMemReceiptDetailBif();
				if (DataGridView2.SelectedRows.Count == 1)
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
						{
							num5 = num2;
						}
						num2++;
					}
					DataGridView1.Rows[num5].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num5];
					if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
					{
						frmMemReceiptDetailBif2.lblType.Text = "MRct";
						frmMemReceiptDetailBif2.Text = " Member Receipt Update ";
						frmMemReceiptDetailBif2.lblTranStat.Text = "No";
					}
					if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
					{
						frmMemReceiptDetailBif2.lblType.Text = "MAdj";
						frmMemReceiptDetailBif2.Text = " Member Adjustment Update ";
						frmMemReceiptDetailBif2.lblTranStat.Text = "No";
					}
					frmMemReceiptDetailBif2.btnSave.Text = "&Update";
					frmMemReceiptDetailBif2.ShowDialog();
					frmMemReceiptDetailBif2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
			}
			else if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
			{
				frmMemberJournalDetail frmMemberJournalDetail2 = new frmMemberJournalDetail();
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
					{
						num5 = num7;
					}
					num7++;
				}
				if (num5 != -1)
				{
					DataGridView1.Rows[num5].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num5];
					frmMemberJournalDetail2.Text = " Member Journal Update ";
					frmMemberJournalDetail2.btnSave.Text = "&Update";
					frmMemberJournalDetail2.ShowDialog();
					frmMemberJournalDetail2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
			}
			else
			{
				frmMemReceiptDetail frmMemReceiptDetail2 = new frmMemReceiptDetail();
				if (DataGridView2.SelectedRows.Count == 1)
				{
					int num9 = DataGridView1.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num4 = num9;
						if (num11 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
						{
							num5 = num10;
						}
						num10++;
					}
					DataGridView1.Rows[num5].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num5];
					if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
					{
						frmMemReceiptDetail2.lblType.Text = "MRct";
						frmMemReceiptDetail2.Text = " Member Receipt Update ";
						frmMemReceiptDetail2.lblTranStat.Text = "No";
					}
					if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
					{
						frmMemReceiptDetail2.lblType.Text = "MAdj";
						frmMemReceiptDetail2.Text = " Member Adjustment Update ";
						frmMemReceiptDetail2.lblTranStat.Text = "No";
					}
					frmMemReceiptDetail2.btnSave.Text = "&Update";
					frmMemReceiptDetail2.ShowDialog();
					frmMemReceiptDetail2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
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
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			int num5 = default(int);
			if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
			{
				frmMemReceiptDetailBif frmMemReceiptDetailBif2 = new frmMemReceiptDetailBif();
				if (DataGridView2.SelectedRows.Count == 1)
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
						{
							num5 = num2;
						}
						num2++;
					}
					DataGridView1.Rows[num5].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num5];
					if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
					{
						frmMemReceiptDetailBif2.lblType.Text = "MRct";
						frmMemReceiptDetailBif2.Text = " Member Receipt Update ";
						frmMemReceiptDetailBif2.lblTranStat.Text = "No";
					}
					if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
					{
						frmMemReceiptDetailBif2.lblType.Text = "MAdj";
						frmMemReceiptDetailBif2.Text = " Member Adjustment Update ";
						frmMemReceiptDetailBif2.lblTranStat.Text = "No";
					}
					frmMemReceiptDetailBif2.btnSave.Text = "&Update";
					frmMemReceiptDetailBif2.ShowDialog();
					frmMemReceiptDetailBif2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
			}
			else if (Operators.CompareString(lblTrType.Text, "MJnl", false) == 0)
			{
				frmMemberJournalDetail frmMemberJournalDetail2 = new frmMemberJournalDetail();
				if (DataGridView2.SelectedRows.Count == 1)
				{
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
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num7].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
						{
							num5 = num7;
						}
						num7++;
					}
					DataGridView1.Rows[num5].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num5];
					frmMemberJournalDetail2.Text = " Member Journal Update ";
					frmMemberJournalDetail2.btnSave.Text = "&Update";
					frmMemberJournalDetail2.ShowDialog();
					frmMemberJournalDetail2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
			}
			else
			{
				frmMemReceiptDetail frmMemReceiptDetail2 = new frmMemReceiptDetail();
				if (DataGridView2.SelectedRows.Count == 1)
				{
					int num9 = DataGridView1.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num4 = num9;
						if (num11 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
						{
							num5 = num10;
						}
						num10++;
					}
					DataGridView1.Rows[num5].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num5];
					if (Operators.CompareString(lblTrType.Text, "MRct", false) == 0)
					{
						frmMemReceiptDetail2.lblType.Text = "MRct";
						frmMemReceiptDetail2.Text = " Member Receipt Update ";
						frmMemReceiptDetail2.lblTranStat.Text = "No";
					}
					if (Operators.CompareString(lblTrType.Text, "MAdj", false) == 0)
					{
						frmMemReceiptDetail2.lblType.Text = "MAdj";
						frmMemReceiptDetail2.Text = " Member Adjustment Update ";
						frmMemReceiptDetail2.lblTranStat.Text = "No";
					}
					frmMemReceiptDetail2.btnSave.Text = "&Update";
					frmMemReceiptDetail2.ShowDialog();
					frmMemReceiptDetail2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
			}
			GetFillGrid();
			DataGridView2.Focus();
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
		}
	}

	private void btnMultiDelete_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAutoBillDelete.lblTitle.Text = "Auto Receipt Delete";
		MyProject.Forms.frmAutoBillDelete.lblType.Text = "MRct";
		MyProject.Forms.frmAutoBillDelete.ShowDialog();
		MyProject.Forms.frmAutoBillDelete = null;
		GetFillGrid();
	}
}
