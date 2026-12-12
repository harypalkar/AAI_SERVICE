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
public class frmGroup : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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
	public frmGroup()
	{
		base.KeyDown += frmGroup_KeyDown;
		base.Load += frmGroup_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmGroup));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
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
		this.DataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(46, 48);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(900, 475);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(701, 531);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(447, 531);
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
		location = new System.Drawing.Point(320, 531);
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
		location = new System.Drawing.Point(193, 531);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button1;
		location = new System.Drawing.Point(574, 531);
		button9.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button10 = this.Button1;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.Button1.TabIndex = 4;
		this.Button1.Text = "&Print List";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(773, 532);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button12.Size = size;
		this.Button2.TabIndex = 82;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmGroup";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Group Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmGroup_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmGroup_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpMainId, SocGroup.GrpPrimaryId, SocGroup.GrpType, SocGroup.GrpPrimaryName, SocGroup.Grpmarname, SocGroup.Grpsubtotal, SocMainGroup.MainGroupName FROM SocGroup INNER JOIN SocMainGroup ON SocGroup.GrpMainId = SocMainGroup.GrpMainId WHERE (((SocGroup.GrpType)=1)) order by SocGroupId asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocGroup");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 400;
		DataGridView1.Columns[7].Width = 150;
		DataGridView1.Columns[8].Width = 150;
		DataGridView1.Columns[2].Visible = false;
		DataGridView1.Columns[3].Visible = false;
		DataGridView1.Columns[4].Visible = false;
		DataGridView1.Columns[5].Visible = false;
		DataGridView1.Columns[6].Width = 400;
		if (Operators.CompareString(Constant.SocMarathi, "Y", false) == 0)
		{
			DataGridView1.Columns[6].Visible = true;
			DataGridView1.Columns[0].Width = 70;
			DataGridView1.Columns[1].Width = 300;
			DataGridView1.Columns[6].Width = 300;
			DataGridView1.Columns[7].Width = 100;
			DataGridView1.Columns[8].Width = 100;
		}
		else
		{
			DataGridView1.Columns[6].Visible = false;
		}
		DataGridView1.Columns[0].HeaderText = " Code ";
		DataGridView1.Columns[1].HeaderText = " Group Name ";
		DataGridView1.Columns[6].HeaderText = " Group Marathi Name ";
		DataGridView1.Columns[7].HeaderText = " Group Sub Total ";
		DataGridView1.Columns[8].HeaderText = " Main Group ";
		if (DataGridView1.RowCount == 0)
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
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		frmGroupDetail frmGroupDetail2 = new frmGroupDetail();
		frmGroupDetail2.Text = " New Group Creation ";
		frmGroupDetail2.btnSave.Text = "&Save";
		frmGroupDetail2.ShowDialog();
		frmGroupDetail2 = null;
		GetFillGrid();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		frmGroupDetail frmGroupDetail2 = new frmGroupDetail();
		frmGroupDetail2.Text = " Update Group";
		frmGroupDetail2.btnSave.Text = "&Update";
		frmGroupDetail2.txtGrpName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmGroupDetail2.txtMarName.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
		frmGroupDetail2.lblGroupId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmGroupDetail2.chkGroupTotal.Checked = Conversions.ToBoolean(DataGridView1.CurrentRow.Cells[7].Value.ToString());
		if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)1, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Assets";
		}
		else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)2, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Liabilities";
		}
		else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)3, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Income";
		}
		else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)4, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Expenditure";
		}
		frmGroupDetail2.ShowDialog();
		frmGroupDetail2 = null;
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		frmGroupDetail frmGroupDetail2 = new frmGroupDetail();
		frmGroupDetail2.Text = " Delete Group";
		frmGroupDetail2.btnSave.Text = "&Delete";
		frmGroupDetail2.txtGrpName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmGroupDetail2.lblGroupId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)1, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Assets";
		}
		else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)2, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Liabilities";
		}
		else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)3, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Income";
		}
		else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)4, false))
		{
			frmGroupDetail2.cmbMainGroup.Text = "Expenditure";
		}
		frmGroupDetail2.txtGrpName.Enabled = false;
		frmGroupDetail2.cmbMainGroup.Enabled = false;
		frmGroupDetail2.ShowDialog();
		frmGroupDetail2 = null;
		GetFillGrid();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportGroupList.rb2.Checked = true;
		MyProject.Forms.frmReportGroupList.ShowDialog();
		MyProject.Forms.frmReportGroupList = null;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (DataGridView1.SelectedRows.Count == 1)
		{
			frmGroupDetail frmGroupDetail2 = new frmGroupDetail();
			frmGroupDetail2.Text = " Update Group";
			frmGroupDetail2.btnSave.Text = "&Update";
			frmGroupDetail2.txtGrpName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			frmGroupDetail2.txtMarName.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
			frmGroupDetail2.lblGroupId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			frmGroupDetail2.chkGroupTotal.Checked = Conversions.ToBoolean(DataGridView1.CurrentRow.Cells[7].Value.ToString());
			if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)1, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Assets";
			}
			else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)2, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Liabilities";
			}
			else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)3, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Income";
			}
			else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)4, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Expenditure";
			}
			frmGroupDetail2.ShowDialog();
			frmGroupDetail2 = null;
			GetFillGrid();
		}
	}

	private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		if (DataGridView1.SelectedRows.Count == 1)
		{
			frmGroupDetail frmGroupDetail2 = new frmGroupDetail();
			frmGroupDetail2.Text = " Update Group";
			frmGroupDetail2.btnSave.Text = "&Update";
			frmGroupDetail2.txtGrpName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			frmGroupDetail2.txtMarName.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
			frmGroupDetail2.lblGroupId.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			frmGroupDetail2.chkGroupTotal.Checked = Conversions.ToBoolean(DataGridView1.CurrentRow.Cells[7].Value.ToString());
			if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)1, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Assets";
			}
			else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)2, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Liabilities";
			}
			else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)3, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Income";
			}
			else if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[2].Value, (object)4, false))
			{
				frmGroupDetail2.cmbMainGroup.Text = "Expenditure";
			}
			frmGroupDetail2.ShowDialog();
			frmGroupDetail2 = null;
			GetFillGrid();
		}
	}
}
