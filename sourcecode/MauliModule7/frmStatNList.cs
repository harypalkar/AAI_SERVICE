using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MauliModule7.My;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmStatNList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnJReport")]
	private Button _btnJReport;

	[AccessedThroughProperty("btnModify")]
	private Button _btnModify;

	[AccessedThroughProperty("txtMaxMemCode")]
	private TextBox _txtMaxMemCode;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	internal virtual Button btnJReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnJReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnJReport_Click;
			if (_btnJReport != null)
			{
				_btnJReport.Click -= value2;
			}
			_btnJReport = value;
			if (_btnJReport != null)
			{
				_btnJReport.Click += value2;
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
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick -= value2;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick += value2;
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
	public frmStatNList()
	{
		base.Load += frmStatNList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatNList));
		this.btnJReport = new System.Windows.Forms.Button();
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxMemCode = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnJReport;
		System.Drawing.Point location = new System.Drawing.Point(670, 530);
		button.Location = location;
		this.btnJReport.Name = "btnJReport";
		System.Windows.Forms.Button button2 = this.btnJReport;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnJReport.TabIndex = 31;
		this.btnJReport.Text = "&Print Preview";
		this.btnJReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnModify;
		location = new System.Drawing.Point(334, 530);
		button3.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button4 = this.btnModify;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnModify.TabIndex = 26;
		this.btnModify.Text = "&Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMaxMemCode;
		location = new System.Drawing.Point(36, 538);
		textBox.Location = location;
		this.txtMaxMemCode.Name = "txtMaxMemCode";
		System.Windows.Forms.TextBox textBox2 = this.txtMaxMemCode;
		size = new System.Drawing.Size(56, 20);
		textBox2.Size = size;
		this.txtMaxMemCode.TabIndex = 30;
		this.txtMaxMemCode.Text = "0";
		this.txtMaxMemCode.Visible = false;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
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
		location = new System.Drawing.Point(-1, -1);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(995, 525);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 29;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(558, 530);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnExit.TabIndex = 28;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(446, 530);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnDelete.TabIndex = 27;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnAdd;
		location = new System.Drawing.Point(222, 530);
		button9.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button10 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnAdd.TabIndex = 25;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.btnJReport);
		this.Controls.Add(this.btnModify);
		this.Controls.Add(this.txtMaxMemCode);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatNList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Nomination Register";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatNList_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT NReg.Nsrno,Member.MemRegn,Member.FlatNo,Member.MemName,Nreg.* FROM Nreg INNER JOIN Member ON Member.MemID = NReg.MemId order by NReg.Nsrno asc", oleDbConnection);
		DataTable dataTable = new DataTable("NReg");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[0].HeaderText = "Sr.No.";
		DataGridView1.Columns[1].HeaderText = "Mem.Regn.No.";
		DataGridView1.Columns[2].HeaderText = "Flat No.";
		DataGridView1.Columns[3].HeaderText = "Member Name";
		DataGridView1.Columns[8].HeaderText = "Nominee Name";
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 125;
		DataGridView1.Columns[2].Width = 100;
		DataGridView1.Columns[3].Width = 350;
		DataGridView1.Columns[8].Width = 350;
		DataGridView1.Columns[4].Visible = false;
		DataGridView1.Columns[5].Visible = false;
		DataGridView1.Columns[6].Visible = false;
		DataGridView1.Columns[7].Visible = false;
		DataGridView1.Columns[9].Visible = false;
		DataGridView1.Columns[10].Visible = false;
		DataGridView1.Columns[11].Visible = false;
		DataGridView1.Columns[12].Visible = false;
		DataGridView1.Columns[13].Visible = false;
		DataGridView1.Columns[14].Visible = false;
		DataGridView1.AllowUserToAddRows = false;
		if (DataGridView1.RowCount == 0)
		{
			btnDelete.Enabled = false;
			btnModify.Enabled = false;
		}
		else
		{
			btnDelete.Enabled = true;
			btnModify.Enabled = true;
		}
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		frmStatNDetail frmStatNDetail2 = new frmStatNDetail();
		frmStatNDetail2.btnSave.Visible = true;
		frmStatNDetail2.btnDelete.Visible = false;
		frmStatNDetail2.btnUpdate.Visible = false;
		frmStatNDetail2.Text = " Add Members Nomination Master ";
		frmStatNDetail2.ShowDialog();
		GetFillGrid();
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		frmStatNDetail frmStatNDetail2 = new frmStatNDetail();
		frmStatNDetail2.btnSave.Visible = false;
		frmStatNDetail2.btnDelete.Visible = false;
		frmStatNDetail2.btnUpdate.Visible = true;
		frmStatNDetail2.Text = " Update Members Nomination Master ";
		frmStatNDetail2.txtNsrno.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmStatNDetail2.txtNId.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		frmStatNDetail2.txtAMemId.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
		frmStatNDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmStatNDetail2.lblFlatNo.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		frmStatNDetail2.lblMemName.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		frmStatNDetail2.txtNDOR.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
		frmStatNDetail2.txtNName.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
		frmStatNDetail2.txtNaddress.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
		frmStatNDetail2.txtNage.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
		frmStatNDetail2.txtNDOP.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
		frmStatNDetail2.txtNDOC.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
		frmStatNDetail2.txtNDOE.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
		frmStatNDetail2.txtNPART.Text = DataGridView1.CurrentRow.Cells[14].Value.ToString();
		frmStatNDetail2.ShowDialog();
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		frmStatNDetail frmStatNDetail2 = new frmStatNDetail();
		frmStatNDetail2.btnSave.Visible = false;
		frmStatNDetail2.btnDelete.Visible = true;
		frmStatNDetail2.btnUpdate.Visible = false;
		frmStatNDetail2.Text = " Delete Members Nomination Master ";
		frmStatNDetail2.txtNsrno.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmStatNDetail2.txtNId.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		frmStatNDetail2.txtAMemId.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
		frmStatNDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmStatNDetail2.lblFlatNo.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		frmStatNDetail2.lblMemName.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		frmStatNDetail2.txtNDOR.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
		frmStatNDetail2.txtNName.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
		frmStatNDetail2.txtNaddress.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
		frmStatNDetail2.txtNage.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
		frmStatNDetail2.txtNDOP.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
		frmStatNDetail2.txtNDOC.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
		frmStatNDetail2.txtNDOE.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
		frmStatNDetail2.txtNPART.Text = DataGridView1.CurrentRow.Cells[14].Value.ToString();
		frmStatNDetail2.txtNsrno.Enabled = false;
		frmStatNDetail2.txtNId.Enabled = false;
		frmStatNDetail2.txtAMemId.Enabled = false;
		frmStatNDetail2.txtMemId.Enabled = false;
		frmStatNDetail2.lblFlatNo.Enabled = false;
		frmStatNDetail2.lblMemName.Enabled = false;
		frmStatNDetail2.txtNDOR.Enabled = false;
		frmStatNDetail2.txtNName.Enabled = false;
		frmStatNDetail2.txtNaddress.Enabled = false;
		frmStatNDetail2.txtNage.Enabled = false;
		frmStatNDetail2.txtNDOP.Enabled = false;
		frmStatNDetail2.txtNDOC.Enabled = false;
		frmStatNDetail2.txtNDOE.Enabled = false;
		frmStatNDetail2.txtNPART.Enabled = false;
		frmStatNDetail2.btnList.Enabled = false;
		frmStatNDetail2.ShowDialog();
		GetFillGrid();
	}

	private void btnJReport_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigNumberStat.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmDigNumberStat.lblStatus.Text, "ok", false) == 0)
		{
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
			oleDbDataAdapter = ((!MyProject.Forms.frmDigNumberStat.Rb1.Checked) ? new OleDbDataAdapter("SELECT NReg.*,Member.MemRegn,Member.MemName,Member.MemName1,Member.MemName2,Member.MemName3,Member.Raddress FROM NReg INNER JOIN Member ON Member.MemID = NReg.MemId WHERE (((NReg.Nsrno)>=" + MyProject.Forms.frmDigNumberStat.txtNoFrom.Text.Trim() + " And (NReg.Nsrno)<=" + MyProject.Forms.frmDigNumberStat.txtNoTo.Text.Trim() + ")) order by NReg.Nsrno asc", selectConnection) : new OleDbDataAdapter("SELECT NReg.*,Member.MemRegn,Member.MemName,Member.MemName1,Member.MemName2,Member.MemName3,Member.Raddress FROM NReg INNER JOIN Member ON Member.MemID = NReg.MemId order by NReg.Nsrno asc", selectConnection));
			DataTable dataTable = new DataTable("NReg");
			oleDbDataAdapter.Fill(dataTable);
			frmCRShow frmCRShow2 = new frmCRShow();
			ReportDocument val = default(ReportDocument);
			if (MyProject.Forms.frmDigNumberStat.rb5.Checked)
			{
				val = (ReportDocument)(object)new Nregister();
			}
			if (MyProject.Forms.frmDigNumberStat.rb6.Checked)
			{
				val = (ReportDocument)(object)new NregisterLegal();
			}
			val.SetDataSource(dataTable);
			val.SetParameterValue("societyname", (object)Constant.societyname);
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
			MyProject.Forms.frmCRShow.ShowDialog();
		}
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
	}
}
