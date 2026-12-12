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
public class frmCommittee : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnPrintRegister")]
	private Button _btnPrintRegister;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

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

	[DebuggerNonUserCode]
	public frmCommittee()
	{
		base.KeyDown += frmCommittee_KeyDown;
		base.Load += frmCommittee_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmCommittee));
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.btnPrintRegister = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnAdd;
		System.Drawing.Point location = new System.Drawing.Point(883, 34);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(883, 81);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Text = "A&lter";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(883, 128);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, -2);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(875, 572);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 6;
		this.btnPrintRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnPrintRegister;
		location = new System.Drawing.Point(883, 177);
		button7.Location = location;
		this.btnPrintRegister.Name = "btnPrintRegister";
		System.Windows.Forms.Button button8 = this.btnPrintRegister;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnPrintRegister.TabIndex = 4;
		this.btnPrintRegister.Text = "&Print List";
		this.btnPrintRegister.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(883, 499);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(958, 186);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 16;
		this.DataGridView1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnPrintRegister);
		this.Controls.Add(this.DataGridView1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCommittee";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Committee List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
	}

	private void frmCommittee_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmCommittee_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocCommittee");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocCommittee order by SocCommittee.C_MemberName asc", oleDbConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 9;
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
				DataGridView2.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value);
				DataGridView2.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
				DataGridView2.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value);
				DataGridView2.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value);
				DataGridView2.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[4].Value);
				DataGridView2.Rows[num2].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[5].Value);
				DataGridView2.Rows[num2].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[6].Value);
				DataGridView2.Rows[num2].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value);
				DataGridView2.Rows[num2].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value);
				num2++;
			}
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[1].Width = 150;
			DataGridView2.Columns[2].Width = 150;
			DataGridView2.Columns[3].Width = 150;
			DataGridView2.Columns[4].Width = 150;
			DataGridView2.Columns[5].Width = 150;
			DataGridView2.Columns[6].Width = 150;
			DataGridView2.Columns[7].Width = 150;
			DataGridView2.Columns[8].Width = 150;
			DataGridView2.Columns[0].HeaderText = "Id";
			DataGridView2.Columns[1].HeaderText = "Name";
			DataGridView2.Columns[2].HeaderText = "Designation";
			DataGridView2.Columns[3].HeaderText = "Flat No.";
			DataGridView2.Columns[4].HeaderText = "Contact";
			DataGridView2.Columns[5].HeaderText = "Email";
			DataGridView2.Columns[6].HeaderText = "Period";
			DataGridView2.Columns[7].HeaderText = "Address";
			DataGridView2.Columns[8].HeaderText = "Remark";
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
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		frmCommitteeDetail frmCommitteeDetail2 = new frmCommitteeDetail();
		frmCommitteeDetail2.Text = " Committee Member Add ";
		frmCommitteeDetail2.btnSave.Text = "&Save";
		if (DataGridView1.RowCount > 0)
		{
			frmCommitteeDetail2.txtNo.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView1.Rows
				select Conversions.ToInteger(T.Cells["ID"].Value)).Max() + 1));
		}
		else
		{
			frmCommitteeDetail2.txtNo.Text = Conversions.ToString(1);
		}
		frmCommitteeDetail2.ShowDialog();
		frmCommitteeDetail2 = null;
		GetFillGrid();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (DataGridView2.SelectedRows.Count == 1)
		{
			frmCommitteeDetail frmCommitteeDetail2 = new frmCommitteeDetail();
			frmCommitteeDetail2.Text = " Committee Member Add ";
			frmCommitteeDetail2.btnSave.Text = "&Update";
			frmCommitteeDetail2.ShowDialog();
			frmCommitteeDetail2 = null;
		}
		else
		{
			Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
		}
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (DataGridView2.SelectedRows.Count == 1)
		{
			frmCommitteeDetail frmCommitteeDetail2 = new frmCommitteeDetail();
			frmCommitteeDetail2.Text = " Committee Member Delete ";
			frmCommitteeDetail2.btnSave.Text = "&Delete";
			frmCommitteeDetail2.ShowDialog();
			frmCommitteeDetail2 = null;
		}
		else
		{
			Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
		}
		GetFillGrid();
		if (DataGridView2.RowCount > 0)
		{
			btnDelete.Focus();
		}
		else
		{
			btnAdd.Focus();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnPrintRegister_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmCommitteeList.ShowDialog();
		MyProject.Forms.frmCommitteeList = null;
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
		if (DataGridView2.SelectedRows.Count == 1)
		{
			frmCommitteeDetail frmCommitteeDetail2 = new frmCommitteeDetail();
			frmCommitteeDetail2.Text = " Committee Member Add ";
			frmCommitteeDetail2.btnSave.Text = "&Update";
			frmCommitteeDetail2.ShowDialog();
			frmCommitteeDetail2 = null;
		}
		GetFillGrid();
		DataGridView2.Focus();
		DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
		DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
	}

	private void DataGridView2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			e.SuppressKeyPress = true;
			int rowIndex = DataGridView2.CurrentCell.RowIndex;
			int columnIndex = DataGridView2.CurrentCell.ColumnIndex;
			if (DataGridView2.SelectedRows.Count == 1)
			{
				frmCommitteeDetail frmCommitteeDetail2 = new frmCommitteeDetail();
				frmCommitteeDetail2.Text = " Committee Member Add ";
				frmCommitteeDetail2.btnSave.Text = "&Update";
				frmCommitteeDetail2.ShowDialog();
				frmCommitteeDetail2 = null;
			}
			GetFillGrid();
			DataGridView2.Focus();
			DataGridView2.Rows[rowIndex].Cells[columnIndex].Selected = true;
			DataGridView2.CurrentCell = DataGridView2[columnIndex, rowIndex];
		}
	}
}
