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
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;

namespace MauliModule7;

[DesignerGenerated]
public class frmBOA : Form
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

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblAccountType")]
	private Label _lblAccountType;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	private int SearchType;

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

	internal virtual Label lblAccountType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountType = value;
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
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

	public frmBOA()
	{
		base.Load += frmBOA_Load;
		base.KeyDown += frmBOA_KeyDown;
		__ENCAddToList(this);
		SearchType = 7;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmBOA));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblAccountType = new System.Windows.Forms.Label();
		this.btnPrint = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(679, 530);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 7;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(406, 529);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnDelete.TabIndex = 5;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(6, 60);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(26, 22);
		button6.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Text = "A&lter";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(259, 529);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 3;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		location = new System.Drawing.Point(46, 45);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(900, 475);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 1;
		this.lblAccountType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblAccountType;
		location = new System.Drawing.Point(3, 44);
		label.Location = location;
		this.lblAccountType.Name = "lblAccountType";
		System.Windows.Forms.Label label2 = this.lblAccountType;
		size = new System.Drawing.Size(18, 13);
		label2.Size = size;
		this.lblAccountType.TabIndex = 16;
		this.lblAccountType.Text = "All";
		this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnPrint;
		location = new System.Drawing.Point(539, 530);
		button9.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button10 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnPrint.TabIndex = 6;
		this.btnPrint.Text = "&Print Books";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblAccountType);
		this.grpVisible.Controls.Add(this.btnUpdate);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(13, 386);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(27, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 18;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(6, 28);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 84;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(287, 12);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(672, 15);
		label4.Size = size;
		this.Label1.TabIndex = 19;
		this.Label1.Text = "    F3 - Namewise List   ||   F4 - CodeWise List    ||   Tab - Next Field  ||  Shift + Tab - Prev. Field    ||    Ctrl + Tab - Exit from Grid";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(615, 532);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(23, 28);
		button12.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBOA";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Account Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmBOA_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmBOA_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT Booksofaccount.ID, Booksofaccount.SrNo, Booksofaccount.ReportName, Booksofaccount.Title1, Booksofaccount.Title2, Booksofaccount.Title3, Booksofaccount.Opt1, Booksofaccount.Opt2, Booksofaccount.Opt3, Booksofaccount.Opt4, Booksofaccount.Opt5, Booksofaccount.Opt6, Booksofaccount.Opt7, Booksofaccount.Opt8, Booksofaccount.Opt9, Booksofaccount.Opt10, Booksofaccount.Opt11, Booksofaccount.Opt12, Booksofaccount.Opt13, Booksofaccount.Opt14, Booksofaccount.Opt15, Booksofaccount.Opt16, Booksofaccount.Opt17, Booksofaccount.Opt18, Booksofaccount.Opt19, Booksofaccount.Opt20 FROM Booksofaccount ORDER BY Booksofaccount.SrNo", selectConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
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
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = DataGridView1.ColumnCount;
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
				int num5 = DataGridView1.ColumnCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[num6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num6].Value);
					num6++;
				}
				num2++;
			}
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[1].HeaderText = "Sr.No.";
			DataGridView2.Columns[1].Width = 50;
			DataGridView2.Columns[2].HeaderText = "Particular";
			DataGridView2.Columns[2].Width = 200;
			DataGridView2.ClearSelection();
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
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			Constant.SearchStat = true;
			frmBOADetail frmBOADetail2 = new frmBOADetail();
			frmBOADetail2.Text = " New Report Creation ";
			frmBOADetail2.btnSave.Text = "&Save";
			frmBOADetail2.ShowDialog();
			frmBOADetail2 = null;
			GetFillGrid();
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmBOADetail frmBOADetail2 = new frmBOADetail();
				frmBOADetail2.Text = " Account Update ";
				frmBOADetail2.btnSave.Text = "&Update";
				frmBOADetail2.ShowDialog();
				frmBOADetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmBOADetail frmBOADetail2 = new frmBOADetail();
				frmBOADetail2.Text = " Account Delete ";
				frmBOADetail2.btnSave.Text = "&Delete";
				frmBOADetail2.lblID.Text = DataGridView2.CurrentRow.Cells[0].Value.ToString();
				frmBOADetail2.ShowDialog();
				frmBOADetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		//IL_28fb: Unknown result type (might be due to invalid IL or missing references)
		string text = Constant.socDataPath + "\\Booksofaccount";
		if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(text))
		{
			((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
		}
		else
		{
			((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(text, (DeleteDirectoryOption)5);
			((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(text);
		}
		checked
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
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), "Income & Expenditure", false) == 0)
				{
					MyProject.Forms.frmReportIncomeExpenditure.lblBOA.Text = "BOA";
					MyProject.Forms.frmReportIncomeExpenditure.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Income & Expenditure";
					MyProject.Forms.frmReportIncomeExpenditure.mtxtDate.Text = Constant.socFYEND.ToString();
					MyProject.Forms.frmReportIncomeExpenditure.txtTitle.Text = Conversions.ToString(DataGridView2.Rows[num2].Cells[3].Value);
					MyProject.Forms.frmReportIncomeExpenditure.chkHeaderDate.Checked = Conversions.ToBoolean(DataGridView2.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportIncomeExpenditure.txtStartYear.Text = Conversions.ToString(DataGridView2.Rows[num2].Cells[8].Value);
					MyProject.Forms.frmReportIncomeExpenditure.txtEndYear.Text = Conversions.ToString(DataGridView2.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportIncomeExpenditure.chkPrintFooter.Checked = Conversions.ToBoolean(DataGridView2.Rows[num2].Cells[11].Value);
					MyProject.Forms.frmReportIncomeExpenditure.PrintBOAIE();
				}
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), "Balance Sheet", false) == 0)
				{
					MyProject.Forms.frmReportBalanceSheet.lblBOA.Text = "BOA";
					MyProject.Forms.frmReportBalanceSheet.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Balance Sheet";
					MyProject.Forms.frmReportBalanceSheet.mtxtDate.Text = Constant.socFYEND.ToString();
					MyProject.Forms.frmReportBalanceSheet.txtTitle.Text = Conversions.ToString(DataGridView2.Rows[num2].Cells[3].Value);
					MyProject.Forms.frmReportBalanceSheet.chkHeaderDate.Checked = Conversions.ToBoolean(DataGridView2.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportBalanceSheet.txtStartYear.Text = Conversions.ToString(DataGridView2.Rows[num2].Cells[8].Value);
					MyProject.Forms.frmReportBalanceSheet.txtEndYear.Text = Conversions.ToString(DataGridView2.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportBalanceSheet.chkPrintFooter.Checked = Conversions.ToBoolean(DataGridView2.Rows[num2].Cells[11].Value);
					MyProject.Forms.frmReportBalanceSheet.PrintBOABS();
				}
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), "Receipt & Payment", false) == 0)
				{
					MyProject.Forms.frmReportReceiptPaymentGroup.lblBOA.Text = "BOA";
					MyProject.Forms.frmReportReceiptPaymentGroup.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Receipt & Payment";
					MyProject.Forms.frmReportReceiptPaymentGroup.mtxtDateFrom.Text = Constant.socFYSTART.ToString();
					MyProject.Forms.frmReportReceiptPaymentGroup.mtxtDateTo.Text = Constant.socFYEND.ToString();
					MyProject.Forms.frmReportReceiptPaymentGroup.chkSignPrint.Checked = Conversions.ToBoolean(DataGridView2.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportReceiptPaymentGroup.txtFooter1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					MyProject.Forms.frmReportReceiptPaymentGroup.txtFooter2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportReceiptPaymentGroup.PrintBOARP();
				}
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), "Trial Balance", false) == 0)
				{
					MyProject.Forms.FrmReportTrialBalance.lblBOA.Text = "BOA";
					MyProject.Forms.FrmReportTrialBalance.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Trial Balance";
					MyProject.Forms.FrmReportTrialBalance.mtxtDateFrom.Text = Constant.socFYSTART.ToString();
					MyProject.Forms.FrmReportTrialBalance.mtxtDateTo.Text = Constant.socFYEND.ToString();
					MyProject.Forms.FrmReportTrialBalance.mtxtDate.Text = Constant.socFYEND.ToString();
					MyProject.Forms.FrmReportTrialBalance.cmbType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					MyProject.Forms.FrmReportTrialBalance.cmbIndex.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.FrmReportTrialBalance.cmbZeroBalance.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
					MyProject.Forms.FrmReportTrialBalance.PrintBOAtb();
				}
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member A/c", false) == 0)
				{
					MyProject.Forms.frmReportMemberAccountNew.lblBOA.Text = "BOA";
					MyProject.Forms.frmReportMemberAccountNew.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MEMBER_ACCOUNT";
					MyProject.Forms.frmReportMemberAccountNew.mtxtDateFrom.Text = Constant.socFYSTART.ToString();
					MyProject.Forms.frmReportMemberAccountNew.mtxtDateTo.Text = Constant.socFYEND.ToString();
					MyProject.Forms.frmReportMemberAccountNew.cmbZero.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportMemberAccountNew.cmbMonthlyBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportMemberAccountNew.cmbBldg.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
					MyProject.Forms.frmReportMemberAccountNew.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
					MyProject.Forms.frmReportMemberAccountNew.cmbShowCashBank.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
					MyProject.Forms.frmReportMemberAccountNew.cmbBalance.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[17].Value);
					MyProject.Forms.frmReportMemberAccountNew.PrintBOAma();
				}
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member Register", false) == 0)
				{
					MyProject.Forms.frmReportMemberMemberRegisterNew.lblBOA.Text = "BOA";
					MyProject.Forms.frmReportMemberMemberRegisterNew.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MEMBER_REGISTER";
					MyProject.Forms.frmReportMemberMemberRegisterNew.mtxtDateFrom.Text = Constant.socFYSTART.ToString();
					MyProject.Forms.frmReportMemberMemberRegisterNew.mtxtDateTo.Text = Constant.socFYEND.ToString();
					MyProject.Forms.frmReportMemberMemberRegisterNew.chkReceiptBifurcation.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[7].Value);
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[9].Value.ToString(), "14 Head", false) == 0)
					{
						MyProject.Forms.frmReportMemberMemberRegisterNew.rb14.Checked = true;
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[9].Value.ToString(), "21 Head", false) == 0)
					{
						MyProject.Forms.frmReportMemberMemberRegisterNew.rb21.Checked = true;
					}
					MyProject.Forms.frmReportMemberMemberRegisterNew.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
					MyProject.Forms.frmReportMemberMemberRegisterNew.cmbBldg.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
					MyProject.Forms.frmReportMemberMemberRegisterNew.cmbPageBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
					MyProject.Forms.frmReportMemberMemberRegisterNew.PrintBOAmr();
				}
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Cash /Bank Book", false) == 0)
				{
					MyProject.Forms.frmReportAccountCashBank.lblBOA.Text = "BOA";
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[6].Value.ToString(), "Selected", false) == 0)
					{
						MyProject.Forms.frmReportAccountCashBank.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Cash - Bank Book - " + DataGridView1.Rows[num2].Cells[7].Value.ToString();
						MyProject.Forms.frmReportAccountCashBank.rb4.Checked = true;
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[6].Value.ToString(), "All", false) == 0)
					{
						MyProject.Forms.frmReportAccountCashBank.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Cash - Bank Book ";
						MyProject.Forms.frmReportAccountCashBank.rb3.Checked = true;
					}
					MyProject.Forms.frmReportAccountCashBank.mtxtDateFrom.Text = Constant.socFYSTART.ToString();
					MyProject.Forms.frmReportAccountCashBank.mtxtDateTo.Text = Constant.socFYEND.ToString();
					MyProject.Forms.frmReportAccountCashBank.txtAccCodeFrom.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportAccountCashBank.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportAccountCashBank.cmbNarrationType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
					MyProject.Forms.frmReportAccountCashBank.cmbMonthlyBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
					MyProject.Forms.frmReportAccountCashBank.cmbBalance.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
					MyProject.Forms.frmReportAccountCashBank.PrintBOAcb();
				}
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Ledger", false) == 0)
				{
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[7].Value.ToString(), "Codewise", false) == 0)
					{
						MyProject.Forms.frmReportAccountLedgerNew.lblBOA.Text = "BOA";
						MyProject.Forms.frmReportAccountLedgerNew.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Account Ledger - " + DataGridView1.Rows[num2].Cells[7].Value.ToString();
						MyProject.Forms.frmReportAccountLedgerNew.mtxtDateFrom.Text = Constant.socFYSTART.ToString();
						MyProject.Forms.frmReportAccountLedgerNew.mtxtDateTo.Text = Constant.socFYEND.ToString();
						MyProject.Forms.frmReportAccountLedgerNew.cmbBillingSummary.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
						MyProject.Forms.frmReportAccountLedgerNew.cmbJVDetail.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
						MyProject.Forms.frmReportAccountLedgerNew.cmbPVDetail.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
						MyProject.Forms.frmReportAccountLedgerNew.cmbBlank.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
						MyProject.Forms.frmReportAccountLedgerNew.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[17].Value);
						MyProject.Forms.frmReportAccountLedgerNew.cmbNarrationType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[19].Value);
						MyProject.Forms.frmReportAccountLedgerNew.cmbMonthlyBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[21].Value);
						MyProject.Forms.frmReportAccountLedgerNew.cmbBalance.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[23].Value);
						MyProject.Forms.frmReportAccountLedgerNew.PrintBOAle();
					}
					else
					{
						MyProject.Forms.frmReportAccountLedgerNewGroup.lblBOA.Text = "BOA";
						MyProject.Forms.frmReportAccountLedgerNewGroup.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Account Ledger - " + DataGridView1.Rows[num2].Cells[7].Value.ToString();
						MyProject.Forms.frmReportAccountLedgerNewGroup.mtxtDateFrom.Text = Constant.socFYSTART.ToString();
						MyProject.Forms.frmReportAccountLedgerNewGroup.mtxtDateTo.Text = Constant.socFYEND.ToString();
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbBillingSummary.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbJVDetail.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbPVDetail.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbBlank.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[17].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbNarrationType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[19].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbMonthlyBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[21].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.cmbBalance.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[23].Value);
						MyProject.Forms.frmReportAccountLedgerNewGroup.PrintBOAle();
					}
				}
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), "Outstanding List", false) == 0)
				{
					MyProject.Forms.frmReportMemberOutstandingNew.lblBOA.Text = "BOA";
					MyProject.Forms.frmReportMemberOutstandingNew.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MemberOs";
					MyProject.Forms.frmReportMemberOutstandingNew.cmbZero.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportMemberOutstandingNew.cmbListType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportMemberOutstandingNew.chkShowBifurcation.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[11].Value);
					MyProject.Forms.frmReportMemberOutstandingNew.cmbMonthlyBreak.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
					MyProject.Forms.frmReportMemberOutstandingNew.ChkShowLine.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[15].Value);
					MyProject.Forms.frmReportMemberOutstandingNew.PrintBOAmos();
				}
				if ((Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Bill Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Debit Note Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Credit Note Register", false) == 0))
				{
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Bill Register", false) == 0)
					{
						MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MBil";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Debit Note Register", false) == 0)
					{
						MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MDbn";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Credit Note Register", false) == 0)
					{
						MyProject.Forms.frmReportMemberBillRegisterNew.lblType.Text = "MCrn";
					}
					MyProject.Forms.frmReportMemberBillRegisterNew.lblBOA.Text = "BOA";
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Bill Register", false) == 0)
					{
						MyProject.Forms.frmReportMemberBillRegisterNew.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MemberBillRegister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Debit Note Register", false) == 0)
					{
						MyProject.Forms.frmReportMemberBillRegisterNew.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MemberDebitNoteRegister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Credit Note Register", false) == 0)
					{
						MyProject.Forms.frmReportMemberBillRegisterNew.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MemberCreditNoteRegister";
					}
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbSortType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.chkArrBifurcation.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbReportType.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[11].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbShowArrears.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[13].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbShowName.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[15].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[17].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbArea.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[19].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbVertical.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[21].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.cmbShowGrid.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[23].Value);
					MyProject.Forms.frmReportMemberBillRegisterNew.PrintBOAmbr();
				}
				if ((Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member Receipt Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Adjustment Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member JV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "JV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "PV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "RV Register", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "CONTRA Register", false) == 0))
				{
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member Receipt Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblType.Text = "MRct";
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim(), "Register", false) == 0)
						{
							MyProject.Forms.frmReportPVRegister.cmbReportType.Text = "Register";
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim(), "Int. Bifurcation", false) == 0)
						{
							MyProject.Forms.frmReportPVRegister.cmbReportType.Text = "Register with Interest Bifurcation";
						}
						if (Operators.CompareString(DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim(), "With Name", false) == 0)
						{
							MyProject.Forms.frmReportPVRegister.cmbReportType.Text = "Register with Name";
						}
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Adjustment Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblType.Text = "MAdj";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member JV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblType.Text = "MJnl";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "JV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblType.Text = "Jrnl";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "RV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblType.Text = "Rcpt";
						MyProject.Forms.frmReportPVRegister.cmbSubTranType.Text = DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim();
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "PV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblType.Text = "Pymt";
						MyProject.Forms.frmReportPVRegister.cmbSubTranType.Text = DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim();
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "CONTRA Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblType.Text = "Ctra";
						MyProject.Forms.frmReportPVRegister.cmbSubTranType.Text = DataGridView1.Rows[num2].Cells[11].Value.ToString().Trim();
					}
					MyProject.Forms.frmReportPVRegister.lblBOA.Text = "BOA";
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member Receipt Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MemberReceiptRegister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Adjustment Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MemberAdjustmentRegister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "Member JV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". MemberJVRegister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "JV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". JVregister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "RV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". RVregister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "PV Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". PVregister";
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), "CONTRA Register", false) == 0)
					{
						MyProject.Forms.frmReportPVRegister.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". Contraregister";
					}
					MyProject.Forms.frmReportPVRegister.cmbIndex.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportPVRegister.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportPVRegister.PrintBOAjvr();
				}
				if (Operators.CompareString(DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim(), "Bank Reco", false) == 0)
				{
					MyProject.Forms.frmReportBankReco.lblBOA.Text = "BOA";
					MyProject.Forms.frmReportBankReco.lblFileName.Text = DataGridView2.Rows[num2].Cells[1].Value.ToString() + ". BankReco - " + DataGridView1.Rows[num2].Cells[10].Value.ToString().Trim();
					MyProject.Forms.frmReportBankReco.cmbCashbank.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					MyProject.Forms.frmReportBankReco.cmbNarration.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					MyProject.Forms.frmReportBankReco.lblSelectedvalue.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[10].Value);
					MyProject.Forms.frmReportBankReco.mtxtDate.Text = Constant.socFYEND.ToString();
					MyProject.Forms.frmReportBankReco.PrintBOAbr();
				}
				num2++;
			}
			Interaction.MsgBox((object)"BOOK OF ACCOUNT FILE CREATION COMPLETED", (MsgBoxStyle)0, (object)null);
			Close();
			MyProject.Forms.frmMenu.Close();
		}
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmBOADetail frmBOADetail2 = new frmBOADetail();
				frmBOADetail2.Text = " Account Update ";
				frmBOADetail2.btnSave.Text = "&Update";
				frmBOADetail2.ShowDialog();
				frmBOADetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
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
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmBOADetail frmBOADetail2 = new frmBOADetail();
				frmBOADetail2.Text = " Account Update ";
				frmBOADetail2.btnSave.Text = "&Update";
				frmBOADetail2.ShowDialog();
				frmBOADetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (DataGridView2.SelectedRows.Count == 1)
		{
			Constant.SearchStat = true;
			frmReportAccountLedgerShow frmReportAccountLedgerShow2 = new frmReportAccountLedgerShow();
			frmReportAccountLedgerShow2.ShowDialog();
			frmReportAccountLedgerShow2 = null;
		}
		else
		{
			Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
		}
	}
}
