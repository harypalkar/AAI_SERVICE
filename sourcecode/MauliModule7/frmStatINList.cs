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
public class frmStatINList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnModify")]
	private Button _btnModify;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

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
	public frmStatINList()
	{
		base.Load += frmStatINList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatINList));
		this.Button1 = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnModify = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.Button1;
		System.Drawing.Point location = new System.Drawing.Point(762, 532);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.Button1.TabIndex = 13;
		this.Button1.Text = "&FD wise Preview";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(657, 532);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnPrint.TabIndex = 12;
		this.btnPrint.Text = "&Print Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(552, 532);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(0, 1);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(993, 525);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 10;
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(447, 532);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnDelete.TabIndex = 9;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnModify;
		location = new System.Drawing.Point(342, 532);
		button9.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button10 = this.btnModify;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnModify.TabIndex = 8;
		this.btnModify.Text = "&Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnAdd;
		location = new System.Drawing.Point(237, 532);
		button11.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button12 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnAdd.TabIndex = 7;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnModify);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatINList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Investment Register Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
	}

	private void frmStatINList_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT InvReg.* FROM InvReg ORDER BY InvReg.InvSrno,InvReg.PurPart asc", oleDbConnection);
		DataTable dataTable = new DataTable("InvReg");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[1].HeaderText = "Sr. No.";
		DataGridView1.Columns[2].HeaderText = "Deposit Date";
		DataGridView1.Columns[4].HeaderText = "Particular";
		DataGridView1.Columns[6].HeaderText = "Total";
		DataGridView1.Columns[7].HeaderText = "Sale Date";
		DataGridView1.Columns[11].HeaderText = "Total";
		DataGridView1.Columns[12].HeaderText = "Int. Date";
		DataGridView1.Columns[13].HeaderText = "Earned";
		DataGridView1.Columns[14].HeaderText = "Accrued";
		DataGridView1.Columns[15].HeaderText = "TDS";
		DataGridView1.Columns[16].HeaderText = "Total";
		DataGridView1.Columns[0].Width = 1;
		DataGridView1.Columns[2].Width = 100;
		DataGridView1.Columns[4].Width = 150;
		DataGridView1.Columns[3].Visible = false;
		DataGridView1.Columns[5].Visible = false;
		DataGridView1.Columns[8].Visible = false;
		DataGridView1.Columns[9].Visible = false;
		DataGridView1.Columns[10].Visible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.ClearSelection();
		if (DataGridView1.RowCount == 0)
		{
			btnModify.Enabled = false;
			btnDelete.Enabled = false;
		}
		else
		{
			btnModify.Enabled = true;
			btnDelete.Enabled = true;
			DataGridView1.Rows[0].Selected = true;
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
		frmStatINDetail frmStatINDetail2 = new frmStatINDetail();
		frmStatINDetail2.btnSave.Text = "&Save";
		frmStatINDetail2.Text = " Add Investment Register Master";
		frmStatINDetail2.ShowDialog();
		GetFillGrid();
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		frmStatINDetail frmStatINDetail2 = new frmStatINDetail();
		frmStatINDetail2.btnSave.Text = "&Update";
		frmStatINDetail2.Text = " Update Investment Register Master ";
		frmStatINDetail2.lblID.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmStatINDetail2.txtInvSrno.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmStatINDetail2.txtPurDate.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		frmStatINDetail2.txtPurNo.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		frmStatINDetail2.txtPurPart.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		frmStatINDetail2.txtPurPrice.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
		frmStatINDetail2.txtPurTotal.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
		frmStatINDetail2.txtSaleDate.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
		frmStatINDetail2.txtSaleNo.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
		frmStatINDetail2.txtSalePart.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
		frmStatINDetail2.txtSalePrice.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
		frmStatINDetail2.txtSaleTotal.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
		frmStatINDetail2.txtIntDate.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
		frmStatINDetail2.txtIntEarned.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
		frmStatINDetail2.txtIntAccrued.Text = DataGridView1.CurrentRow.Cells[14].Value.ToString();
		frmStatINDetail2.txtIntTax.Text = DataGridView1.CurrentRow.Cells[15].Value.ToString();
		frmStatINDetail2.txtIntTotal.Text = DataGridView1.CurrentRow.Cells[16].Value.ToString();
		frmStatINDetail2.ShowDialog();
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		frmStatINDetail frmStatINDetail2 = new frmStatINDetail();
		frmStatINDetail2.btnSave.Text = "&Delete";
		frmStatINDetail2.Text = " Delete Investment Register Master ";
		frmStatINDetail2.lblID.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmStatINDetail2.txtInvSrno.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmStatINDetail2.txtPurDate.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		frmStatINDetail2.txtPurNo.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		frmStatINDetail2.txtPurPart.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		frmStatINDetail2.txtPurPrice.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
		frmStatINDetail2.txtPurTotal.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
		frmStatINDetail2.txtSaleDate.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
		frmStatINDetail2.txtSaleNo.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
		frmStatINDetail2.txtSalePart.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
		frmStatINDetail2.txtSalePrice.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
		frmStatINDetail2.txtSaleTotal.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
		frmStatINDetail2.txtIntDate.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
		frmStatINDetail2.txtIntEarned.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
		frmStatINDetail2.txtIntAccrued.Text = DataGridView1.CurrentRow.Cells[14].Value.ToString();
		frmStatINDetail2.txtIntTax.Text = DataGridView1.CurrentRow.Cells[15].Value.ToString();
		frmStatINDetail2.txtIntTotal.Text = DataGridView1.CurrentRow.Cells[16].Value.ToString();
		frmStatINDetail2.lblID.Enabled = false;
		frmStatINDetail2.txtInvSrno.Enabled = false;
		frmStatINDetail2.txtPurDate.Enabled = false;
		frmStatINDetail2.txtPurNo.Enabled = false;
		frmStatINDetail2.txtPurPart.Enabled = false;
		frmStatINDetail2.txtPurPrice.Enabled = false;
		frmStatINDetail2.txtPurTotal.Enabled = false;
		frmStatINDetail2.txtSaleDate.Enabled = false;
		frmStatINDetail2.txtSaleNo.Enabled = false;
		frmStatINDetail2.txtSalePart.Enabled = false;
		frmStatINDetail2.txtSalePrice.Enabled = false;
		frmStatINDetail2.txtSaleTotal.Enabled = false;
		frmStatINDetail2.txtIntDate.Enabled = false;
		frmStatINDetail2.txtIntEarned.Enabled = false;
		frmStatINDetail2.txtIntAccrued.Enabled = false;
		frmStatINDetail2.txtIntTax.Enabled = false;
		frmStatINDetail2.txtIntTotal.Enabled = false;
		frmStatINDetail2.ShowDialog();
		GetFillGrid();
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT InvReg.* FROM InvReg ORDER BY InvReg.InvSrno,InvReg.PurPart asc", selectConnection);
		DataTable dataTable = new DataTable("InvReg");
		oleDbDataAdapter.Fill(dataTable);
		InvRegister invRegister = new InvRegister();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)invRegister).SetDataSource(dataTable);
		((ReportDocument)invRegister).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = invRegister;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT InvReg.* FROM InvReg ORDER BY InvReg.InvSrno,InvReg.PurPart asc", selectConnection);
		DataTable dataTable = new DataTable("InvReg");
		oleDbDataAdapter.Fill(dataTable);
		InvRegisterfdwise invRegisterfdwise = new InvRegisterfdwise();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)invRegisterfdwise).SetDataSource(dataTable);
		((ReportDocument)invRegisterfdwise).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = invRegisterfdwise;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex != -1)
		{
			frmStatINDetail frmStatINDetail2 = new frmStatINDetail();
			frmStatINDetail2.btnSave.Text = "&Update";
			frmStatINDetail2.Text = " Update Investment Register Master ";
			frmStatINDetail2.lblID.Text = DataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
			frmStatINDetail2.txtInvSrno.Text = DataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
			frmStatINDetail2.txtPurDate.Text = DataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
			frmStatINDetail2.txtPurNo.Text = DataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
			frmStatINDetail2.txtPurPart.Text = DataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
			frmStatINDetail2.txtPurPrice.Text = DataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
			frmStatINDetail2.txtPurTotal.Text = DataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
			frmStatINDetail2.txtSaleDate.Text = DataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
			frmStatINDetail2.txtSaleNo.Text = DataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
			frmStatINDetail2.txtSalePart.Text = DataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
			frmStatINDetail2.txtSalePrice.Text = DataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
			frmStatINDetail2.txtSaleTotal.Text = DataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
			frmStatINDetail2.txtIntDate.Text = DataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
			frmStatINDetail2.txtIntEarned.Text = DataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();
			frmStatINDetail2.txtIntAccrued.Text = DataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
			frmStatINDetail2.txtIntTax.Text = DataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
			frmStatINDetail2.txtIntTotal.Text = DataGridView1.Rows[e.RowIndex].Cells[16].Value.ToString();
			frmStatINDetail2.ShowDialog();
			GetFillGrid();
		}
	}
}
