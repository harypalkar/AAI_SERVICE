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
public class frmMemBilling : Form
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

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("btnPrintRegister")]
	private Button _btnPrintRegister;

	[AccessedThroughProperty("lblTrType")]
	private Label _lblTrType;

	[AccessedThroughProperty("btnAutoBill")]
	private Button _btnAutoBill;

	[AccessedThroughProperty("btnMultiDelete")]
	private Button _btnMultiDelete;

	[AccessedThroughProperty("btnMultiChange")]
	private Button _btnMultiChange;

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
			DataGridViewCellEventHandler value4 = DataGridView2_CellContentClick;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown -= value2;
				_DataGridView2.CellDoubleClick -= value3;
				_DataGridView2.CellContentClick -= value4;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown += value2;
				_DataGridView2.CellDoubleClick += value3;
				_DataGridView2.CellContentClick += value4;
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

	internal virtual Button btnAutoBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAutoBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAutoBill_Click;
			if (_btnAutoBill != null)
			{
				_btnAutoBill.Click -= value2;
			}
			_btnAutoBill = value;
			if (_btnAutoBill != null)
			{
				_btnAutoBill.Click += value2;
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

	internal virtual Button btnMultiChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMultiChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMultiChange_Click;
			if (_btnMultiChange != null)
			{
				_btnMultiChange.Click -= value2;
			}
			_btnMultiChange = value;
			if (_btnMultiChange != null)
			{
				_btnMultiChange.Click += value2;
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
	public frmMemBilling()
	{
		base.KeyDown += frmMemBilling_KeyDown;
		base.Load += frmMemBilling_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemBilling));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.lblTrType = new System.Windows.Forms.Label();
		this.btnAutoBill = new System.Windows.Forms.Button();
		this.btnMultiDelete = new System.Windows.Forms.Button();
		this.btnMultiChange = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(885, 522);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(885, 138);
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
		location = new System.Drawing.Point(885, 81);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Text = "A&lter";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(885, 24);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 0;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(887, 149);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 11);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 18;
		this.DataGridView1.TabStop = false;
		this.DataGridView2.AllowDrop = true;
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
		size = new System.Drawing.Size(875, 570);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 12;
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(879, 208);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(113, 90);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[7] { "Amount", "Member Code", "Member Name", "Period", "Particular1", "Particular2", "Bill No." });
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
		location = new System.Drawing.Point(885, 483);
		button9.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button10 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnPrintRegister.TabIndex = 10;
		this.btnPrintRegister.Text = "&Print Register";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.lblTrType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTrType;
		location = new System.Drawing.Point(930, 148);
		label.Location = location;
		this.lblTrType.Name = "lblTrType";
		System.Windows.Forms.Label label2 = this.lblTrType;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblTrType.TabIndex = 33;
		this.lblTrType.Text = "Label1";
		this.btnAutoBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnAutoBill;
		location = new System.Drawing.Point(885, 317);
		button11.Location = location;
		this.btnAutoBill.Name = "btnAutoBill";
		System.Windows.Forms.Button button12 = this.btnAutoBill;
		size = new System.Drawing.Size(99, 53);
		button12.Size = size;
		this.btnAutoBill.TabIndex = 7;
		this.btnAutoBill.Text = "A&uto Generate Bill";
		this.btnAutoBill.UseVisualStyleBackColor = true;
		this.btnMultiDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnMultiDelete;
		location = new System.Drawing.Point(887, 376);
		button13.Location = location;
		this.btnMultiDelete.Name = "btnMultiDelete";
		System.Windows.Forms.Button button14 = this.btnMultiDelete;
		size = new System.Drawing.Size(99, 35);
		button14.Size = size;
		this.btnMultiDelete.TabIndex = 8;
		this.btnMultiDelete.Text = "&Multi Delete";
		this.btnMultiDelete.UseVisualStyleBackColor = true;
		this.btnMultiChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnMultiChange;
		location = new System.Drawing.Point(887, 417);
		button15.Location = location;
		this.btnMultiChange.Name = "btnMultiChange";
		System.Windows.Forms.Button button16 = this.btnMultiChange;
		size = new System.Drawing.Size(99, 35);
		button16.Size = size;
		this.btnMultiChange.TabIndex = 9;
		this.btnMultiChange.Text = "Multi C&hange";
		this.btnMultiChange.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.Button2;
		location = new System.Drawing.Point(954, 523);
		button17.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button18 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button18.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.btnMultiChange);
		this.Controls.Add(this.btnMultiDelete);
		this.Controls.Add(this.btnAutoBill);
		this.Controls.Add(this.btnPrintRegister);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.lblTrType);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemBilling";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Bill List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmMemBilling_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMemBilling_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
		{
			btnAutoBill.Visible = true;
			btnMultiDelete.Visible = true;
			btnMultiChange.Visible = true;
		}
		else
		{
			btnAutoBill.Visible = false;
			btnMultiDelete.Visible = false;
			btnMultiChange.Visible = false;
		}
		txtSearch.Text = "";
		GetFillGrid();
		btnAdd.Focus();
	}

	public DataSet GetFillGrid()
	{
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblTrType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 400;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridView2.ColumnCount = 11;
		DataGridView2.Columns[5].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[6].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[7].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[5].ValueType = typeof(double);
		DataGridView2.Columns[6].ValueType = typeof(double);
		DataGridView2.Columns[7].ValueType = typeof(double);
		DataGridView2.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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
				DataGridView2.Rows[num2].Cells[1].Value = Strings.Mid(DataGridView1.Rows[num2].Cells[8].Value.ToString().Trim(), 1, 10);
				DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
				if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
				{
					DataGridView2.Rows[num2].Cells[5].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[12].Value.ToString().Trim());
				}
				if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
				{
					DataGridView2.Rows[num2].Cells[6].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim());
				}
				if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
				{
					DataGridView2.Rows[num2].Cells[7].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim());
				}
				if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[5].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num2].Cells[12].Value.ToString().Trim());
				}
				if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[6].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim());
				}
				if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
				{
					DataGridView2.Rows[num2].Cells[7].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim());
				}
				DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
				num2++;
			}
			DataGridView2.Columns[0].HeaderText = "No.";
			DataGridView2.Columns[1].HeaderText = "Date";
			DataGridView2.Columns[2].HeaderText = "Mem Code";
			DataGridView2.Columns[3].HeaderText = "Mem.Name";
			DataGridView2.Columns[4].HeaderText = "Period";
			DataGridView2.Columns[5].HeaderText = "Principal";
			DataGridView2.Columns[6].HeaderText = "Interest";
			DataGridView2.Columns[7].HeaderText = "Total";
			DataGridView2.Columns[8].HeaderText = "Due Date";
			DataGridView2.Columns[9].HeaderText = "Particular1";
			DataGridView2.Columns[10].HeaderText = "Particular2";
			DataGridView2.ClearSelection();
			DataGridView2.Columns[0].Width = 70;
			DataGridView2.Columns[1].Width = 70;
			DataGridView2.Columns[2].Width = 70;
			DataGridView2.Columns[3].Width = 200;
			DataGridView2.Columns[4].Width = 150;
			DataGridView2.Columns[5].Width = 70;
			DataGridView2.Columns[6].Width = 70;
			DataGridView2.Columns[7].Width = 70;
			DataGridView2.Columns[8].Width = 70;
			DataGridView2.Columns[9].Width = 200;
			DataGridView2.Columns[10].Width = 200;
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
				btnMultiChange.Enabled = false;
				btnMultiDelete.Enabled = false;
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		frmMemBilldetail frmMemBilldetail2 = new frmMemBilldetail();
		if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
		{
			frmMemBilldetail2.lblType.Text = "MBil";
			frmMemBilldetail2.Text = " Member Bill Add ";
		}
		if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
		{
			frmMemBilldetail2.lblType.Text = "MDbn";
			frmMemBilldetail2.Text = " Member Debit Note Add ";
		}
		if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
		{
			frmMemBilldetail2.lblType.Text = "MCrn";
			frmMemBilldetail2.Text = " Member Credit Note Add ";
		}
		frmMemBilldetail2.btnSave.Text = "&Save";
		if (DataGridView1.RowCount > 0)
		{
			frmMemBilldetail2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
				select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
		}
		else
		{
			frmMemBilldetail2.txtNo.Text = Conversions.ToString(0);
		}
		frmMemBilldetail2.ShowDialog();
		frmMemBilldetail2 = null;
		GetFillGrid();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Member Bill No.";
		}
		if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Member Debit Note No.";
		}
		if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
		{
			MyProject.Forms.frmAlterNo.Text = "Enter Member Credit Note No.";
		}
		MyProject.Forms.frmAlterNo.ShowDialog();
		checked
		{
			if (Operators.CompareString(MyProject.Forms.frmAlterNo.lblBtnStatus.Text, "Y", false) == 0)
			{
				int num = -1;
				frmMemBilldetail frmMemBilldetail2 = new frmMemBilldetail();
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
					if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
					{
						frmMemBilldetail2.lblType.Text = "MBil";
						frmMemBilldetail2.Text = " Member Bill Update";
					}
					if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
					{
						frmMemBilldetail2.lblType.Text = "MDbn";
						frmMemBilldetail2.Text = " Member Debit Note Update";
					}
					if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
					{
						frmMemBilldetail2.lblType.Text = "MCrn";
						frmMemBilldetail2.Text = " Member Credit Note Update";
					}
					frmMemBilldetail2.btnSave.Text = "&Update";
					frmMemBilldetail2.ShowDialog();
					frmMemBilldetail2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
				GetFillGrid();
			}
			MyProject.Forms.frmAlterNo = null;
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				frmMemBilldetail frmMemBilldetail2 = new frmMemBilldetail();
				int rowIndex = DataGridView2.CurrentCell.RowIndex;
				int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
				int num = -1;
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num3].Cells[7].Value, (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.CurrentRow.Cells[0].Value)), false))
					{
						num = num3;
					}
					num3++;
				}
				if (num != -1)
				{
					DataGridView1.Rows[num].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[7, num];
					if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
					{
						frmMemBilldetail2.lblType.Text = "MBil";
						frmMemBilldetail2.Text = " Member Bill Delete";
					}
					if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
					{
						frmMemBilldetail2.lblType.Text = "MDbn";
						frmMemBilldetail2.Text = " Member Debit Note Delete";
					}
					if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
					{
						frmMemBilldetail2.lblType.Text = "MCrn";
						frmMemBilldetail2.Text = " Member Credit Note Delete";
					}
					frmMemBilldetail2.btnSave.Text = "&Delete";
					frmMemBilldetail2.ShowDialog();
					frmMemBilldetail2 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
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
			if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Member Bill No.";
			}
			if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Member Debit Note No.";
			}
			if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
			{
				MyProject.Forms.frmAlterNo.Text = "Enter Member Credit Note No.";
			}
			MyProject.Forms.frmAlterNo.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmAlterNo.lblBtnStatus.Text, "Y", false) == 0)
			{
				frmMemBilldetail frmMemBilldetail3 = new frmMemBilldetail();
				int num6 = -1;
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
					if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
					{
						frmMemBilldetail3.lblType.Text = "MBil";
						frmMemBilldetail3.Text = " Member Bill Delete";
					}
					if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
					{
						frmMemBilldetail3.lblType.Text = "MDbn";
						frmMemBilldetail3.Text = " Member Debit Note Delete";
					}
					if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
					{
						frmMemBilldetail3.lblType.Text = "MCrn";
						frmMemBilldetail3.Text = " Member Credit Note Delete";
					}
					frmMemBilldetail3.btnSave.Text = "&Delete";
					frmMemBilldetail3.ShowDialog();
					frmMemBilldetail3 = null;
				}
				else
				{
					Interaction.MsgBox((object)"Document No. Does not exist", (MsgBoxStyle)0, (object)null);
				}
				GetFillGrid();
			}
			MyProject.Forms.frmAlterNo = null;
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
			cmpColumnNo = 10;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 9;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 20;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 21;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 22;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 7;
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 11;
		DataGridView2.RowCount = 0;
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
						DataGridView2.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value);
						DataGridView2.Rows[num2].Cells[2].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[3].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[4].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim();
						if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
						{
							DataGridView2.Rows[num2].Cells[5].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[12].Value.ToString().Trim());
						}
						if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
						{
							DataGridView2.Rows[num2].Cells[6].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim());
						}
						if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
						{
							DataGridView2.Rows[num2].Cells[7].Value = Conversion.Val(DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim());
						}
						if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
						{
							DataGridView2.Rows[num2].Cells[5].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num2].Cells[12].Value.ToString().Trim());
						}
						if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
						{
							DataGridView2.Rows[num2].Cells[6].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim());
						}
						if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
						{
							DataGridView2.Rows[num2].Cells[7].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num2].Cells[13].Value.ToString().Trim());
						}
						DataGridView2.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[24].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim();
						DataGridView2.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString().Trim();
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
							DataGridView2.Rows[num5].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num7].Cells[8].Value);
							DataGridView2.Rows[num5].Cells[2].Value = DataGridView1.Rows[num7].Cells[10].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[3].Value = DataGridView1.Rows[num7].Cells[9].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[4].Value = DataGridView1.Rows[num7].Cells[20].Value.ToString().Trim();
							if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
							{
								DataGridView2.Rows[num5].Cells[5].Value = Conversion.Val(DataGridView1.Rows[num7].Cells[12].Value.ToString().Trim());
							}
							if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
							{
								DataGridView2.Rows[num5].Cells[6].Value = Conversion.Val(DataGridView1.Rows[num7].Cells[11].Value.ToString().Trim());
							}
							if ((Operators.CompareString(lblTrType.Text, "MBil", false) == 0) | (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0))
							{
								DataGridView2.Rows[num5].Cells[7].Value = Conversion.Val(DataGridView1.Rows[num7].Cells[13].Value.ToString().Trim());
							}
							if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
							{
								DataGridView2.Rows[num5].Cells[5].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num7].Cells[12].Value.ToString().Trim());
							}
							if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
							{
								DataGridView2.Rows[num5].Cells[6].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num7].Cells[11].Value.ToString().Trim());
							}
							if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
							{
								DataGridView2.Rows[num5].Cells[7].Value = 0.0 - Conversion.Val(DataGridView1.Rows[num7].Cells[13].Value.ToString().Trim());
							}
							DataGridView2.Rows[num5].Cells[8].Value = DataGridView1.Rows[num7].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[9].Value = DataGridView1.Rows[num7].Cells[21].Value.ToString().Trim();
							DataGridView2.Rows[num5].Cells[10].Value = DataGridView1.Rows[num7].Cells[22].Value.ToString().Trim();
							num5++;
						}
						num10++;
					}
					num7++;
				}
			}
			DataGridView2.Columns[0].HeaderText = "No.";
			DataGridView2.Columns[1].HeaderText = "Date";
			DataGridView2.Columns[2].HeaderText = "Mem Code";
			DataGridView2.Columns[3].HeaderText = "Mem.Name";
			DataGridView2.Columns[4].HeaderText = "Period";
			DataGridView2.Columns[5].HeaderText = "Principal";
			DataGridView2.Columns[6].HeaderText = "Interest";
			DataGridView2.Columns[7].HeaderText = "Total";
			DataGridView2.Columns[8].HeaderText = "Due Date";
			DataGridView2.Columns[9].HeaderText = "Particular1";
			DataGridView2.Columns[10].HeaderText = "Particular2";
			DataGridView2.ClearSelection();
		}
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = lblTrType.Text;
		MyProject.Forms.frmReportMemberBillRegisterNew.ShowDialog();
		MyProject.Forms.frmReportMemberBillRegisterNew = null;
	}

	private void btnAutoBill_Click(object sender, EventArgs e)
	{
		if (DataGridView1.RowCount > 0)
		{
			MyProject.Forms.frmAutoBill.txtBillNo.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView1.Rows
				select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max() + 1));
		}
		else
		{
			MyProject.Forms.frmAutoBill.txtBillNo.Text = Conversions.ToString(1);
		}
		MyProject.Forms.frmAutoBill.ShowDialog();
		MyProject.Forms.frmAutoBill = null;
		GetFillGrid();
	}

	private void btnMultiDelete_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAutoBillDelete.lblTitle.Text = "Auto Bill Delete";
		MyProject.Forms.frmAutoBillDelete.lblType.Text = "MBil";
		MyProject.Forms.frmAutoBillDelete.ShowDialog();
		MyProject.Forms.frmAutoBillDelete = null;
		GetFillGrid();
	}

	private void btnMultiChange_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAutoBillChange.ShowDialog();
		MyProject.Forms.frmAutoBillChange = null;
		GetFillGrid();
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		frmMemBilldetail frmMemBilldetail2 = new frmMemBilldetail();
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num5];
				if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
				{
					frmMemBilldetail2.lblType.Text = "MBil";
					frmMemBilldetail2.Text = " Member Bill Update";
				}
				if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
				{
					frmMemBilldetail2.lblType.Text = "MDbn";
					frmMemBilldetail2.Text = " Member Debit Note Update";
				}
				if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
				{
					frmMemBilldetail2.lblType.Text = "MCrn";
					frmMemBilldetail2.Text = " Member Credit Note Update";
				}
				frmMemBilldetail2.btnSave.Text = "&Update";
				frmMemBilldetail2.ShowDialog();
				frmMemBilldetail2 = null;
			}
			else
			{
				Interaction.MsgBox((object)"Please Select the record", (MsgBoxStyle)0, (object)null);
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
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		frmMemBilldetail frmMemBilldetail2 = new frmMemBilldetail();
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		checked
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[7].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[7, num5];
				if (Operators.CompareString(lblTrType.Text, "MBil", false) == 0)
				{
					frmMemBilldetail2.lblType.Text = "MBil";
					frmMemBilldetail2.Text = " Member Bill Update";
				}
				if (Operators.CompareString(lblTrType.Text, "MDbn", false) == 0)
				{
					frmMemBilldetail2.lblType.Text = "MDbn";
					frmMemBilldetail2.Text = " Member Debit Note Update";
				}
				if (Operators.CompareString(lblTrType.Text, "MCrn", false) == 0)
				{
					frmMemBilldetail2.lblType.Text = "MCrn";
					frmMemBilldetail2.Text = " Member Credit Note Update";
				}
				frmMemBilldetail2.btnSave.Text = "&Update";
				frmMemBilldetail2.ShowDialog();
				frmMemBilldetail2 = null;
			}
			else
			{
				Interaction.MsgBox((object)"Please Select the record", (MsgBoxStyle)0, (object)null);
			}
			GetFillGrid();
			DataGridView2.Focus();
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
		}
	}

	private void DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}
}
