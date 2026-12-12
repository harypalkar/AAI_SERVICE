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
public class frmPartList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnSelect")]
	private Button _btnSelect;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("lblParType")]
	private Label _lblParType;

	[AccessedThroughProperty("lblPart")]
	private Label _lblPart;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("txtSearchbox")]
	private TextBox _txtSearchbox;

	internal virtual Button btnSelect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect_Click;
			if (_btnSelect != null)
			{
				_btnSelect.Click -= value2;
			}
			_btnSelect = value;
			if (_btnSelect != null)
			{
				_btnSelect.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Label lblParType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblParType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblParType = value;
		}
	}

	internal virtual Label lblPart
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPart = value;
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
			KeyEventHandler value2 = DataGridView1_KeyDown;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown -= value2;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown += value2;
			}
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

	internal virtual TextBox txtSearchbox
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchbox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSearchbox_TextChanged;
			KeyEventHandler value3 = txtSearchbox_KeyDown;
			if (_txtSearchbox != null)
			{
				_txtSearchbox.TextChanged -= value2;
				_txtSearchbox.KeyDown -= value3;
			}
			_txtSearchbox = value;
			if (_txtSearchbox != null)
			{
				_txtSearchbox.TextChanged += value2;
				_txtSearchbox.KeyDown += value3;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmPartList()
	{
		base.Load += frmPartList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmPartList));
		this.btnSelect = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.lblParType = new System.Windows.Forms.Label();
		this.lblPart = new System.Windows.Forms.Label();
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.txtSearchbox = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnSelect;
		System.Drawing.Point location = new System.Drawing.Point(11, 490);
		button.Location = location;
		this.btnSelect.Name = "btnSelect";
		System.Windows.Forms.Button button2 = this.btnSelect;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnSelect.TabIndex = 2;
		this.btnSelect.Text = "&Select";
		this.btnSelect.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(330, 490);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnCancel.TabIndex = 5;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.lblParType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblParType;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.lblParType.Name = "lblParType";
		System.Windows.Forms.Label label2 = this.lblParType;
		size = new System.Drawing.Size(27, 13);
		label2.Size = size;
		this.lblParType.TabIndex = 3;
		this.lblParType.Text = "type";
		this.lblPart.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblPart;
		location = new System.Drawing.Point(36, 16);
		label3.Location = location;
		this.lblPart.Name = "lblPart";
		System.Windows.Forms.Label label4 = this.lblPart;
		size = new System.Drawing.Size(26, 13);
		label4.Size = size;
		this.lblPart.TabIndex = 4;
		this.lblPart.Text = "Part";
		System.Windows.Forms.Button button5 = this.btnAdd;
		location = new System.Drawing.Point(117, 490);
		button5.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button6 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnAdd.TabIndex = 3;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(222, 490);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnDelete.TabIndex = 4;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(0, 39);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(442, 445);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 1;
		this.grpVisible.Controls.Add(this.lblParType);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblPart);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(117, 513);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(99, 31);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 8;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(68, 11);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 9;
		System.Windows.Forms.TextBox textBox = this.txtSearchbox;
		location = new System.Drawing.Point(0, 13);
		textBox.Location = location;
		this.txtSearchbox.Name = "txtSearchbox";
		System.Windows.Forms.TextBox textBox2 = this.txtSearchbox;
		size = new System.Drawing.Size(442, 20);
		textBox2.Size = size;
		this.txtSearchbox.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(442, 546);
		this.ClientSize = size;
		this.Controls.Add(this.txtSearchbox);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnSelect);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPartList";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "List Form";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmPartList_Load(object sender, EventArgs e)
	{
		lblPart.Text = "Part";
		grpVisible.Visible = false;
		GetFillGrid();
		GetFillSearchBox();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocDesc WHERE SocDesc.ParType='" + lblParType.Text + "' order by SocDesc.Particular asc", selectConnection);
		DataTable dataTable = new DataTable("SocDesc");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		Text = lblParType.Text + " List ";
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.RowCount = 0;
		DataGridView1.ColumnCount = 3;
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[2].Visible = false;
		DataGridView1.Columns[1].Width = 450;
		DataGridView1.ColumnHeadersVisible = false;
		DataGridView1.ClearSelection();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillSearchBox()
	{
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.RowCount = 0;
		DataGridView1.ColumnCount = 3;
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[2].Visible = false;
		DataGridView1.Columns[1].Width = 450;
		DataGridView1.ColumnHeadersVisible = false;
		checked
		{
			if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
			{
				int num = DataGridView2.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataGridView1.Rows.Add();
					DataGridView1.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
					DataGridView1.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
					DataGridView1.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
					num2++;
				}
				DataGridView1.ClearSelection();
			}
			else
			{
				int num5 = DataGridView2.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(DataGridView2.Rows[num6].Cells[1].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
					{
						DataGridView1.Rows.Add();
						DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num6].Cells[0].Value);
						DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num6].Cells[1].Value);
						DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num6].Cells[2].Value);
					}
					num6++;
				}
			}
			if (DataGridView1.RowCount == 1)
			{
				DataGridView1.Rows[0].Selected = true;
			}
			else
			{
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
					DataGridView1.Rows[num9].Selected = false;
					num9++;
				}
				DataGridView1.ClearSelection();
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnSelect_Click(object sender, EventArgs e)
	{
		if (DataGridView1.SelectedRows.Count == 1)
		{
			lblPart.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			DataGridView1.ClearSelection();
		}
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		lblPart.Text = "Part";
		Close();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		if (DataGridView1.SelectedRows.Count == 1)
		{
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocDesc where Id =", DataGridView1.CurrentRow.Cells[0].Value), (object)""));
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		lblPart.Text = "Part";
		GetFillGrid();
		GetFillSearchBox();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmPathListAdd.ShowDialog();
		lblPart.Text = "Part";
		GetFillGrid();
		GetFillSearchBox();
	}

	private void txtSearchbox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Down && DataGridView1.RowCount > 0)
		{
			DataGridView1.Focus();
			DataGridView1.Rows[0].Selected = true;
		}
		if (e.KeyCode == Keys.Return)
		{
			Constant.SearchStat = true;
			if (DataGridView1.RowCount > 0)
			{
				txtSearchbox.Focus();
			}
			if (DataGridView1.SelectedRows.Count == 1)
			{
				lblPart.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
				DataGridView1.ClearSelection();
				Close();
			}
		}
	}

	private void txtSearchbox_TextChanged(object sender, EventArgs e)
	{
		GetFillSearchBox();
	}

	private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			e.SuppressKeyPress = true;
			lblPart.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			DataGridView1.ClearSelection();
			Close();
		}
	}
}
