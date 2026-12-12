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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmStatPList : Form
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

	[DebuggerNonUserCode]
	public frmStatPList()
	{
		base.Load += frmStatPList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatPList));
		this.btnJReport = new System.Windows.Forms.Button();
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxMemCode = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnJReport;
		System.Drawing.Point location = new System.Drawing.Point(557, 531);
		button.Location = location;
		this.btnJReport.Name = "btnJReport";
		System.Windows.Forms.Button button2 = this.btnJReport;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnJReport.TabIndex = 30;
		this.btnJReport.Text = "&Print Preview";
		this.btnJReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnModify;
		location = new System.Drawing.Point(319, 531);
		button3.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button4 = this.btnModify;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnModify.TabIndex = 26;
		this.btnModify.Text = "&Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMaxMemCode;
		location = new System.Drawing.Point(25, 531);
		textBox.Location = location;
		this.txtMaxMemCode.Name = "txtMaxMemCode";
		System.Windows.Forms.TextBox textBox2 = this.txtMaxMemCode;
		size = new System.Drawing.Size(56, 20);
		textBox2.Size = size;
		this.txtMaxMemCode.TabIndex = 29;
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
		location = new System.Drawing.Point(-1, 3);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(994, 525);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 28;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(438, 531);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnExit.TabIndex = 27;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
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
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatPList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Property Register";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatPList_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT PReg.Psrno,Member.MemRegn,Member.FlatNo,Member.MemName,Preg.* FROM Preg INNER JOIN Member ON Member.MemID = PReg.MemId order by Id asc", oleDbConnection);
		DataTable dataTable = new DataTable("PReg");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[0].HeaderText = "Sr.No.";
		DataGridView1.Columns[1].HeaderText = "Mem.Regn.No.";
		DataGridView1.Columns[2].HeaderText = "Flat No.";
		DataGridView1.Columns[3].HeaderText = "Member Name";
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 150;
		DataGridView1.Columns[2].Width = 150;
		DataGridView1.Columns[3].Width = 700;
		DataGridView1.Columns[4].Visible = false;
		DataGridView1.Columns[5].Visible = false;
		DataGridView1.Columns[6].Visible = false;
		DataGridView1.Columns[7].Visible = false;
		DataGridView1.Columns[8].Visible = false;
		DataGridView1.Columns[9].Visible = false;
		DataGridView1.Columns[10].Visible = false;
		DataGridView1.Columns[11].Visible = false;
		DataGridView1.Columns[12].Visible = false;
		DataGridView1.Columns[13].Visible = false;
		DataGridView1.Columns[14].Visible = false;
		DataGridView1.Columns[15].Visible = false;
		DataGridView1.Columns[16].Visible = false;
		DataGridView1.Columns[17].Visible = false;
		DataGridView1.Columns[18].Visible = false;
		DataGridView1.Columns[19].Visible = false;
		DataGridView1.Columns[20].Visible = false;
		DataGridView1.Columns[21].Visible = false;
		DataGridView1.AllowUserToAddRows = false;
		if (DataGridView1.RowCount == 0)
		{
			Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			oleDbConnection.Close();
			Close();
		}
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		frmStatPDetail frmStatPDetail2 = new frmStatPDetail();
		frmStatPDetail2.Text = " Update Property Regisger Master ";
		frmStatPDetail2.txtPsrno.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
		frmStatPDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		frmStatPDetail2.lblMno.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
		frmStatPDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		frmStatPDetail2.lblFlatNo.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		frmStatPDetail2.lblMname.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		frmStatPDetail2.txtsurveyno.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
		frmStatPDetail2.txtcitySurveyno.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
		frmStatPDetail2.TxtTenure.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
		frmStatPDetail2.txtrentpaidyear.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
		frmStatPDetail2.txtAnnualgrrent.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
		frmStatPDetail2.txtDisNo.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
		frmStatPDetail2.txtDisFloor.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
		frmStatPDetail2.txtOccupancy.Text = DataGridView1.CurrentRow.Cells[14].Value.ToString();
		frmStatPDetail2.txtTitleOccupancy.Text = DataGridView1.CurrentRow.Cells[15].Value.ToString();
		frmStatPDetail2.txtAnnualRent.Text = DataGridView1.CurrentRow.Cells[16].Value.ToString();
		frmStatPDetail2.txtcostbldg.Text = DataGridView1.CurrentRow.Cells[17].Value.ToString();
		frmStatPDetail2.txtcostsize.Text = DataGridView1.CurrentRow.Cells[18].Value.ToString();
		frmStatPDetail2.txtDOC.Text = DataGridView1.CurrentRow.Cells[19].Value.ToString();
		frmStatPDetail2.txtDOM.Text = DataGridView1.CurrentRow.Cells[20].Value.ToString();
		frmStatPDetail2.txtRemark.Text = DataGridView1.CurrentRow.Cells[21].Value.ToString();
		frmStatPDetail2.ShowDialog();
		GetFillGrid();
	}

	private void btnJReport_Click(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT PReg.*,Member.MemName,Member.MemName1,Member.MemName2,Member.MemName3 FROM Preg INNER JOIN Member ON Member.MemID = PReg.MemId order by Id asc", selectConnection);
		DataTable dataTable = new DataTable("PReg");
		oleDbDataAdapter.Fill(dataTable);
		PRegister pRegister = new PRegister();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)pRegister).SetDataSource(dataTable);
		((ReportDocument)pRegister).SetParameterValue("societyname", (object)Constant.societyname);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = pRegister;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex != -1)
		{
			frmStatPDetail frmStatPDetail2 = new frmStatPDetail();
			frmStatPDetail2.Text = " Update Property Regisger Master ";
			frmStatPDetail2.txtPsrno.Text = DataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
			frmStatPDetail2.lblId.Text = DataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
			frmStatPDetail2.lblMno.Text = DataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
			frmStatPDetail2.txtMemId.Text = DataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
			frmStatPDetail2.lblFlatNo.Text = DataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
			frmStatPDetail2.lblMname.Text = DataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
			frmStatPDetail2.txtsurveyno.Text = DataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
			frmStatPDetail2.txtcitySurveyno.Text = DataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
			frmStatPDetail2.TxtTenure.Text = DataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
			frmStatPDetail2.txtrentpaidyear.Text = DataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
			frmStatPDetail2.txtAnnualgrrent.Text = DataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
			frmStatPDetail2.txtDisNo.Text = DataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
			frmStatPDetail2.txtDisFloor.Text = DataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();
			frmStatPDetail2.txtOccupancy.Text = DataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
			frmStatPDetail2.txtTitleOccupancy.Text = DataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
			frmStatPDetail2.txtAnnualRent.Text = DataGridView1.Rows[e.RowIndex].Cells[16].Value.ToString();
			frmStatPDetail2.txtcostbldg.Text = DataGridView1.Rows[e.RowIndex].Cells[17].Value.ToString();
			frmStatPDetail2.txtcostsize.Text = DataGridView1.Rows[e.RowIndex].Cells[18].Value.ToString();
			frmStatPDetail2.txtDOC.Text = DataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString();
			frmStatPDetail2.txtDOM.Text = DataGridView1.Rows[e.RowIndex].Cells[20].Value.ToString();
			frmStatPDetail2.txtRemark.Text = DataGridView1.Rows[e.RowIndex].Cells[21].Value.ToString();
			frmStatPDetail2.ShowDialog();
			GetFillGrid();
		}
	}
}
