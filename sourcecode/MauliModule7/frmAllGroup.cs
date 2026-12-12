using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmAllGroup : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSelect")]
	private Button _btnSelect;

	[AccessedThroughProperty("lblSelectStat")]
	private Label _lblSelectStat;

	[AccessedThroughProperty("lblGroupId")]
	private Label _lblGroupId;

	[AccessedThroughProperty("lblGroupName")]
	private Label _lblGroupName;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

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
			DataGridViewCellEventHandler value3 = DataGridView1_CellDoubleClick;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown -= value2;
				_DataGridView1.CellDoubleClick -= value3;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown += value2;
				_DataGridView1.CellDoubleClick += value3;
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

	internal virtual Label lblSelectStat
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectStat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectStat = value;
		}
	}

	internal virtual Label lblGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroupId = value;
		}
	}

	internal virtual Label lblGroupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroupName = value;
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

	[DebuggerNonUserCode]
	public frmAllGroup()
	{
		base.KeyDown += frmAllGroup_KeyDown;
		base.Load += frmAllGroup_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmAllGroup));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSelect = new System.Windows.Forms.Button();
		this.lblSelectStat = new System.Windows.Forms.Label();
		this.lblGroupId = new System.Windows.Forms.Label();
		this.lblGroupName = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(46, 27);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(900, 475);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 9;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(516, 510);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSelect;
		location = new System.Drawing.Point(398, 510);
		button3.Location = location;
		this.btnSelect.Name = "btnSelect";
		System.Windows.Forms.Button button4 = this.btnSelect;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSelect.TabIndex = 11;
		this.btnSelect.Text = "&Select";
		this.btnSelect.UseVisualStyleBackColor = true;
		this.lblSelectStat.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSelectStat;
		location = new System.Drawing.Point(17, 15);
		label.Location = location;
		this.lblSelectStat.Name = "lblSelectStat";
		System.Windows.Forms.Label label2 = this.lblSelectStat;
		size = new System.Drawing.Size(21, 13);
		label2.Size = size;
		this.lblSelectStat.TabIndex = 12;
		this.lblSelectStat.Text = "No";
		this.lblGroupId.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblGroupId;
		location = new System.Drawing.Point(44, 16);
		label3.Location = location;
		this.lblGroupId.Name = "lblGroupId";
		System.Windows.Forms.Label label4 = this.lblGroupId;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblGroupId.TabIndex = 13;
		this.lblGroupId.Text = "0";
		this.lblGroupName.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblGroupName;
		location = new System.Drawing.Point(63, 15);
		label5.Location = location;
		this.lblGroupName.Name = "lblGroupName";
		System.Windows.Forms.Label label6 = this.lblGroupName;
		size = new System.Drawing.Size(67, 13);
		label6.Size = size;
		this.lblGroupName.TabIndex = 14;
		this.lblGroupName.Text = "Group Name";
		this.grpVisible.Controls.Add(this.lblGroupId);
		this.grpVisible.Controls.Add(this.lblGroupName);
		this.grpVisible.Controls.Add(this.lblSelectStat);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(12, 528);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(239, 31);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 15;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnSelect);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.DataGridView1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAllGroup";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Group List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmAllGroup_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAllGroup_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		lblSelectStat.Text = "No";
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpMainId, SocGroup.GrpPrimaryId, SocGroup.GrpType, SocGroup.GrpPrimaryName, SocGroup.Grpmarname, SocGroup.Grpsubtotal, SocMainGroup.MainGroupName FROM SocGroup INNER JOIN SocMainGroup ON SocGroup.GrpMainId = SocMainGroup.GrpMainId ORDER BY SocGroup.GrpMainId, SocGroup.GrpName", oleDbConnection);
		DataTable dataTable = new DataTable("SocGroup");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[1].Width = 400;
		DataGridView1.Columns[7].Width = 200;
		DataGridView1.Columns[8].Width = 200;
		DataGridView1.Columns[2].Visible = false;
		DataGridView1.Columns[3].Visible = false;
		DataGridView1.Columns[4].Visible = false;
		DataGridView1.Columns[5].Visible = false;
		if (Operators.CompareString(Constant.SocMarathi, "Y", false) == 0)
		{
			DataGridView1.Columns[6].Visible = true;
			DataGridView1.Columns[1].Width = 300;
			DataGridView1.Columns[6].Width = 300;
			DataGridView1.Columns[7].Width = 150;
			DataGridView1.Columns[8].Width = 150;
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
		checked
		{
			if (DataGridView1.RowCount == 0)
			{
				Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			}
			else
			{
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
					if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(lblGroupId.Text), DataGridView1.Rows[num3].Cells[0].Value, false))
					{
						num = num3;
					}
					num3++;
				}
				if (num != -1)
				{
					DataGridView1.Rows[num].Selected = true;
					DataGridView1.CurrentCell = DataGridView1[1, num];
				}
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnSelect_Click(object sender, EventArgs e)
	{
		if (DataGridView1.SelectedRows.Count == 1)
		{
			lblSelectStat.Text = "Yes";
			lblGroupId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
			lblGroupName.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[1].Value);
		}
		else
		{
			lblSelectStat.Text = "No";
		}
		Close();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (DataGridView1.SelectedRows.Count == 1)
		{
			lblSelectStat.Text = "Yes";
			lblGroupId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
			lblGroupName.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[1].Value);
		}
		else
		{
			lblSelectStat.Text = "No";
		}
		Close();
	}

	private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			e.SuppressKeyPress = true;
			if (DataGridView1.SelectedRows.Count == 1)
			{
				lblSelectStat.Text = "Yes";
				lblGroupId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
				lblGroupName.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[1].Value);
			}
			else
			{
				lblSelectStat.Text = "No";
			}
			Close();
		}
	}
}
