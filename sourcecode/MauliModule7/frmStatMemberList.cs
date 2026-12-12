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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmStatMemberList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnModify")]
	private Button _btnModify;

	[AccessedThroughProperty("txtMaxMemCode")]
	private TextBox _txtMaxMemCode;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	private int cmpColumnNo;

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
			DataGridViewCellEventHandler value2 = DataGridView1_CellDoubleClick;
			KeyEventHandler value3 = DataGridView1_KeyDown;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick -= value2;
				_DataGridView1.KeyDown -= value3;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick += value2;
				_DataGridView1.KeyDown += value3;
			}
		}
	}

	internal virtual Button btnModify
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnModify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnModify_Click;
			if (_btnModify != null)
			{
				_btnModify.Click -= value2;
			}
			_btnModify = value;
			if (_btnModify != null)
			{
				_btnModify.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMaxMemCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaxMemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaxMemCode = value;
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

	[DebuggerNonUserCode]
	public frmStatMemberList()
	{
		base.Load += frmStatMemberList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatMemberList));
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxMemCode = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[3] { "Regn No.", "Member Name", "Flat No." });
		System.Windows.Forms.ComboBox comboBox = this.cmbSearch;
		System.Drawing.Point location = new System.Drawing.Point(4, 16);
		comboBox.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSearch;
		System.Drawing.Size size = new System.Drawing.Size(102, 21);
		comboBox2.Size = size;
		this.cmbSearch.TabIndex = 24;
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(21, 513);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(235, 43);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 37;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		System.Windows.Forms.TextBox textBox = this.txtSearch;
		location = new System.Drawing.Point(116, 16);
		textBox.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox2 = this.txtSearch;
		size = new System.Drawing.Size(102, 20);
		textBox2.Size = size;
		this.txtSearch.TabIndex = 25;
		this.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
		dataGridViewCellStyle.Padding = padding;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(830, 546);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(15, 14);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 31;
		System.Windows.Forms.Button button = this.btnModify;
		location = new System.Drawing.Point(392, 523);
		button.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button2 = this.btnModify;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnModify.TabIndex = 33;
		this.btnModify.Text = "Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtMaxMemCode;
		location = new System.Drawing.Point(756, 540);
		textBox3.Location = location;
		this.txtMaxMemCode.Name = "txtMaxMemCode";
		System.Windows.Forms.TextBox textBox4 = this.txtMaxMemCode;
		size = new System.Drawing.Size(56, 20);
		textBox4.Size = size;
		this.txtMaxMemCode.TabIndex = 36;
		this.txtMaxMemCode.Text = "0";
		this.txtMaxMemCode.Visible = false;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(608, 523);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 35;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.DataGridView2.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
		dataGridViewCellStyle3.Padding = padding;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(-1, 0);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(995, 504);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 38;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(500, 523);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 34;
		this.btnDelete.Text = "Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(284, 523);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 32;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnModify);
		this.Controls.Add(this.txtMaxMemCode);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatMemberList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Master (Stat)";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatMemberList_Load(object sender, EventArgs e)
	{
		DataGridView1.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select * from Member ORDER BY Member.MemRegn", oleDbConnection);
		DataTable dataTable = new DataTable("Member");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 22;
		DataGridView2.RowCount = 0;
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
				int num5 = 0;
				int num6;
				do
				{
					DataGridView2.Rows[num2].Cells[num5].Value = DataGridView1.Rows[num2].Cells[num5].Value.ToString().Trim();
					num5++;
					num6 = num5;
					num4 = 21;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[3].Visible = false;
			DataGridView2.Columns[4].Visible = false;
			DataGridView2.Columns[5].Visible = false;
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].Visible = false;
			DataGridView2.Columns[9].Visible = false;
			DataGridView2.Columns[10].Visible = false;
			DataGridView2.Columns[11].Visible = false;
			DataGridView2.Columns[12].Visible = false;
			DataGridView2.Columns[13].Visible = false;
			DataGridView2.Columns[14].Visible = false;
			DataGridView2.Columns[15].Visible = false;
			DataGridView2.Columns[16].Visible = false;
			DataGridView2.Columns[17].Visible = false;
			DataGridView2.Columns[18].Visible = false;
			DataGridView2.Columns[19].Visible = false;
			DataGridView2.Columns[20].Visible = false;
			DataGridView2.Columns[21].Visible = false;
			DataGridView2.Columns[1].Width = 100;
			DataGridView2.Columns[2].Width = 650;
			DataGridView2.Columns[8].Width = 250;
			DataGridView2.Columns[1].HeaderText = "Mem.Regn.No.";
			DataGridView2.Columns[2].HeaderText = "Member Name";
			DataGridView2.Columns[8].HeaderText = "Flat No.";
			DataGridView2.ClearSelection();
			int num7;
			if (DataGridView2.RowCount != 0)
			{
				num7 = (from DataGridViewRow T in DataGridView1.Rows
					select Conversions.ToInteger(T.Cells["MemId"].Value)).Max();
				if (Operators.CompareString(Constant.loginStatus, "A", false) == 0)
				{
					btnModify.Enabled = true;
					btnDelete.Enabled = true;
				}
				else
				{
					btnDelete.Enabled = false;
				}
			}
			else
			{
				num7 = 0;
				btnModify.Enabled = false;
				btnDelete.Enabled = false;
			}
			txtMaxMemCode.Text = Conversions.ToString(num7 + 1);
			if (num7 != 0)
			{
				DataGridView1.Rows[0].Selected = true;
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
		frmStatMemberDetail frmStatMemberDetail2 = new frmStatMemberDetail();
		frmStatMemberDetail2.Text = " New Member Creation ";
		frmStatMemberDetail2.lblId.Text = txtMaxMemCode.Text;
		frmStatMemberDetail2.btnDelete.Visible = false;
		frmStatMemberDetail2.btnSave.Visible = true;
		frmStatMemberDetail2.btnUpdate.Visible = false;
		frmStatMemberDetail2.ShowDialog();
		frmStatMemberDetail2 = null;
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		frmStatMemberDetail frmStatMemberDetail2 = new frmStatMemberDetail();
		frmStatMemberDetail2.Text = " Delete Member ";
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[0].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[0, num5];
				frmStatMemberDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
				frmStatMemberDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
				frmStatMemberDetail2.txtName.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
				frmStatMemberDetail2.txtName1.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
				frmStatMemberDetail2.txtName2.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
				frmStatMemberDetail2.txtName3.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
				frmStatMemberDetail2.txtRAdd.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
				frmStatMemberDetail2.txtPAdd.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
				frmStatMemberDetail2.txtFlatNo.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
				frmStatMemberDetail2.txtCostofFlat.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
				frmStatMemberDetail2.txtConstCost.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
				frmStatMemberDetail2.txtSFCont.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
				frmStatMemberDetail2.btnDelete.Visible = true;
				frmStatMemberDetail2.btnSave.Visible = false;
				frmStatMemberDetail2.btnUpdate.Visible = false;
				frmStatMemberDetail2.ShowDialog();
				frmStatMemberDetail2 = null;
				GetFillGrid();
			}
			else
			{
				Interaction.MsgBox((object)"Please Select the record", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		frmStatMemberDetail frmStatMemberDetail2 = new frmStatMemberDetail();
		frmStatMemberDetail2.Text = " Update Member ";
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[0].Value, DataGridView2.CurrentRow.Cells[0].Value, false))
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[0, num5];
				txtMaxMemCode.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
				frmStatMemberDetail2.lblId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
				frmStatMemberDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
				frmStatMemberDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
				frmStatMemberDetail2.txtName.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
				frmStatMemberDetail2.txtName1.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
				frmStatMemberDetail2.txtName2.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
				frmStatMemberDetail2.txtName3.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
				frmStatMemberDetail2.txtRAdd.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
				frmStatMemberDetail2.txtPAdd.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
				frmStatMemberDetail2.txtFlatNo.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
				frmStatMemberDetail2.txtCostofFlat.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
				frmStatMemberDetail2.txtConstCost.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
				frmStatMemberDetail2.txtSFCont.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
				frmStatMemberDetail2.mtxtDateFrom.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
				if (Operators.CompareString(DataGridView1.CurrentRow.Cells[15].Value.ToString(), "Y", false) == 0)
				{
					frmStatMemberDetail2.cmbActive.Text = "Active";
				}
				else
				{
					frmStatMemberDetail2.cmbActive.Text = "InActive";
				}
				frmStatMemberDetail2.txtElectionName.Text = DataGridView1.CurrentRow.Cells[16].Value.ToString();
				frmStatMemberDetail2.txtGender.Text = DataGridView1.CurrentRow.Cells[17].Value.ToString();
				frmStatMemberDetail2.mtxtDOB.Text = DataGridView1.CurrentRow.Cells[18].Value.ToString();
				frmStatMemberDetail2.txtElectionName1.Text = DataGridView1.CurrentRow.Cells[19].Value.ToString();
				frmStatMemberDetail2.txtElectionName2.Text = DataGridView1.CurrentRow.Cells[20].Value.ToString();
				frmStatMemberDetail2.txtElectionName3.Text = DataGridView1.CurrentRow.Cells[21].Value.ToString();
				frmStatMemberDetail2.btnDelete.Visible = false;
				frmStatMemberDetail2.btnSave.Visible = false;
				frmStatMemberDetail2.btnUpdate.Visible = true;
				frmStatMemberDetail2.ShowDialog();
				GetFillGrid();
				frmStatMemberDetail2 = null;
			}
			else
			{
				Interaction.MsgBox((object)"Please Select the record", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		frmStatMemberDetail frmStatMemberDetail2 = new frmStatMemberDetail();
		frmStatMemberDetail2.Text = " Update Member ";
		txtMaxMemCode.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmStatMemberDetail2.lblId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
		frmStatMemberDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmStatMemberDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmStatMemberDetail2.txtName.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		frmStatMemberDetail2.txtName1.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		frmStatMemberDetail2.txtName2.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		frmStatMemberDetail2.txtName3.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
		frmStatMemberDetail2.txtRAdd.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
		frmStatMemberDetail2.txtPAdd.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
		frmStatMemberDetail2.txtFlatNo.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
		frmStatMemberDetail2.txtCostofFlat.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
		frmStatMemberDetail2.txtConstCost.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
		frmStatMemberDetail2.txtSFCont.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
		frmStatMemberDetail2.btnDelete.Visible = false;
		frmStatMemberDetail2.btnSave.Visible = false;
		frmStatMemberDetail2.btnUpdate.Visible = true;
		frmStatMemberDetail2.ShowDialog();
		GetFillGrid();
		frmStatMemberDetail2 = null;
	}

	private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F2)
		{
			frmStatMemberDetail frmStatMemberDetail2 = new frmStatMemberDetail();
			frmStatMemberDetail2.Text = " Update Member ";
			txtMaxMemCode.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			frmStatMemberDetail2.lblId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
			frmStatMemberDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			frmStatMemberDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			frmStatMemberDetail2.txtName.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
			frmStatMemberDetail2.txtName1.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
			frmStatMemberDetail2.txtName2.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
			frmStatMemberDetail2.txtName3.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
			frmStatMemberDetail2.txtRAdd.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
			frmStatMemberDetail2.txtPAdd.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
			frmStatMemberDetail2.txtFlatNo.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
			frmStatMemberDetail2.txtCostofFlat.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
			frmStatMemberDetail2.txtConstCost.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
			frmStatMemberDetail2.txtSFCont.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
			frmStatMemberDetail2.btnDelete.Visible = false;
			frmStatMemberDetail2.btnSave.Visible = false;
			frmStatMemberDetail2.btnUpdate.Visible = true;
			frmStatMemberDetail2.ShowDialog();
			GetFillGrid();
			frmStatMemberDetail2 = null;
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 12;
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
						int num5 = 0;
						int num6;
						do
						{
							DataGridView2.Rows[num2].Cells[num5].Value = DataGridView1.Rows[num2].Cells[num5].Value.ToString().Trim();
							num5++;
							num6 = num5;
							num4 = 11;
						}
						while (num6 <= num4);
						num2++;
						continue;
					}
					break;
				}
			}
			else
			{
				int num7 = 0;
				int num8 = DataGridView1.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView1.Rows[num9].Cells[cmpColumnNo].Value.ToString().Trim(), 1, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
					{
						DataGridView2.Rows.Add();
						int num11 = 0;
						int num12;
						do
						{
							DataGridView2.Rows[num7].Cells[num11].Value = DataGridView1.Rows[num9].Cells[num11].Value.ToString().Trim();
							num11++;
							num12 = num11;
							num4 = 11;
						}
						while (num12 <= num4);
						num7++;
					}
					num9++;
				}
			}
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[3].Visible = false;
			DataGridView2.Columns[4].Visible = false;
			DataGridView2.Columns[5].Visible = false;
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].Visible = false;
			DataGridView2.Columns[9].Visible = false;
			DataGridView2.Columns[10].Visible = false;
			DataGridView2.Columns[11].Visible = false;
			DataGridView2.Columns[1].Width = 100;
			DataGridView2.Columns[2].Width = 650;
			DataGridView2.Columns[8].Width = 250;
			DataGridView2.Columns[1].HeaderText = "Mem.Regn.No.";
			DataGridView2.Columns[2].HeaderText = "Member Name";
			DataGridView2.Columns[8].HeaderText = "Flat No.";
			DataGridView2.ClearSelection();
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 1;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 2;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 8;
		}
	}
}
