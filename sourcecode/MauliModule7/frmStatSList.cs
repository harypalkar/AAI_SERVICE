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
public class frmStatSList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("btnShareReport")]
	private Button _btnShareReport;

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

	private int cmpColumnNo;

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

	internal virtual Button btnShareReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShareReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShareReport_Click;
			if (_btnShareReport != null)
			{
				_btnShareReport.Click -= value2;
			}
			_btnShareReport = value;
			if (_btnShareReport != null)
			{
				_btnShareReport.Click += value2;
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
			_DataGridView1 = value;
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
	public frmStatSList()
	{
		base.Load += frmStatSList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatSList));
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.btnShareReport = new System.Windows.Forms.Button();
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxMemCode = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		System.Drawing.Point location = new System.Drawing.Point(0, -2);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		System.Drawing.Size size = new System.Drawing.Size(993, 521);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 41;
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(12, 525);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(235, 43);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 40;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[7] { "Sr.No.", "Regn No.", "Member Name", "Share Cert.No.", "Share No.From", "Share No.To", "Flat No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbSearch;
		location = new System.Drawing.Point(4, 16);
		comboBox.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSearch;
		size = new System.Drawing.Size(102, 21);
		comboBox2.Size = size;
		this.cmbSearch.TabIndex = 24;
		System.Windows.Forms.TextBox textBox = this.txtSearch;
		location = new System.Drawing.Point(116, 16);
		textBox.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox2 = this.txtSearch;
		size = new System.Drawing.Size(102, 20);
		textBox2.Size = size;
		this.txtSearch.TabIndex = 25;
		System.Windows.Forms.Button button = this.btnShareReport;
		location = new System.Drawing.Point(724, 529);
		button.Location = location;
		this.btnShareReport.Name = "btnShareReport";
		System.Windows.Forms.Button button2 = this.btnShareReport;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnShareReport.TabIndex = 39;
		this.btnShareReport.Text = "&Print Preview";
		this.btnShareReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnModify;
		location = new System.Drawing.Point(376, 529);
		button3.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button4 = this.btnModify;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnModify.TabIndex = 35;
		this.btnModify.Text = "&Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtMaxMemCode;
		location = new System.Drawing.Point(881, 542);
		textBox3.Location = location;
		this.txtMaxMemCode.Name = "txtMaxMemCode";
		System.Windows.Forms.TextBox textBox4 = this.txtMaxMemCode;
		size = new System.Drawing.Size(56, 20);
		textBox4.Size = size;
		this.txtMaxMemCode.TabIndex = 38;
		this.txtMaxMemCode.Text = "0";
		this.txtMaxMemCode.Visible = false;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(943, 541);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(11, 18);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 33;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(608, 529);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnExit.TabIndex = 37;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(492, 529);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnDelete.TabIndex = 36;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnAdd;
		location = new System.Drawing.Point(260, 529);
		button9.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button10 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnAdd.TabIndex = 34;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnShareReport);
		this.Controls.Add(this.btnModify);
		this.Controls.Add(this.txtMaxMemCode);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatSList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Share Register Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatSList_Load(object sender, EventArgs e)
	{
		DataGridView1.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SReg.SSrno,Member.MemRegn,Member.MemName,SReg.Scertno,SReg.Sharefrom,SReg.Shareto,SReg.*,Member.FlatNo FROM SReg INNER JOIN Member ON Member.MemID = SReg.MemId order by SReg.SSrno asc", oleDbConnection);
		DataTable dataTable = new DataTable("SReg");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 21;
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
					num4 = 20;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].Visible = false;
			DataGridView2.Columns[8].Visible = false;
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
			DataGridView2.Columns[0].HeaderText = "Sr.No.";
			DataGridView2.Columns[1].HeaderText = "Mem.No.";
			DataGridView2.Columns[2].HeaderText = "Name";
			DataGridView2.Columns[3].HeaderText = "Cert.No.";
			DataGridView2.Columns[4].HeaderText = "Share From";
			DataGridView2.Columns[5].HeaderText = "Share To";
			DataGridView2.Columns[0].Width = 100;
			DataGridView2.Columns[1].Width = 100;
			DataGridView2.Columns[2].Width = 350;
			DataGridView2.Columns[3].Width = 100;
			DataGridView2.Columns[4].Width = 120;
			DataGridView2.Columns[5].Width = 120;
			if (DataGridView2.RowCount == 0)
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
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		frmStatSDetail frmStatSDetail2 = new frmStatSDetail();
		frmStatSDetail2.Text = " Share Register Master Record Update";
		frmStatSDetail2.btnSave.Text = "&Update";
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[6].Value, DataGridView2.CurrentRow.Cells[6].Value, false))
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[6, num5];
				frmStatSDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
				frmStatSDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
				frmStatSDetail2.txtnMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
				frmStatSDetail2.lblMname.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
				frmStatSDetail2.lblFlatNo.Text = DataGridView1.CurrentRow.Cells[20].Value.ToString();
				frmStatSDetail2.txtSsrno.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
				frmStatSDetail2.txtScertno.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
				frmStatSDetail2.txtSDOI.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
				frmStatSDetail2.txtSharefrom.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
				frmStatSDetail2.txtshareto.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
				frmStatSDetail2.txtSdop.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
				frmStatSDetail2.txtSamount.Text = DataGridView1.CurrentRow.Cells[14].Value.ToString();
				frmStatSDetail2.txtSharetrf.Text = DataGridView1.CurrentRow.Cells[15].Value.ToString();
				frmStatSDetail2.txtsamountbal.Text = DataGridView1.CurrentRow.Cells[16].Value.ToString();
				frmStatSDetail2.txtsrnotrf.Text = DataGridView1.CurrentRow.Cells[17].Value.ToString();
				frmStatSDetail2.txtspart.Text = DataGridView1.CurrentRow.Cells[18].Value.ToString();
				frmStatSDetail2.txtSdot.Text = DataGridView1.CurrentRow.Cells[19].Value.ToString();
				frmStatSDetail2.ShowDialog();
				GetFillGrid();
				frmStatSDetail2 = null;
			}
			else
			{
				Interaction.MsgBox((object)"Please Select the record", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		frmStatSDetail frmStatSDetail2 = new frmStatSDetail();
		frmStatSDetail2.btnSave.Text = "&Save";
		frmStatSDetail2.Text = " Share Register Master Record Create ";
		frmStatSDetail2.ShowDialog();
		frmStatSDetail2 = null;
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		frmStatSDetail frmStatSDetail2 = new frmStatSDetail();
		frmStatSDetail2.Text = " Share Register Master Record Delete";
		frmStatSDetail2.btnSave.Text = "&Delete";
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
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[6].Value, DataGridView2.CurrentRow.Cells[6].Value, false))
					{
						num5 = num2;
					}
					num2++;
				}
				DataGridView1.Rows[num5].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[6, num5];
				frmStatSDetail2.lblId.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
				frmStatSDetail2.txtMemId.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
				frmStatSDetail2.txtnMemId.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
				frmStatSDetail2.lblMname.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
				frmStatSDetail2.lblFlatNo.Text = DataGridView1.CurrentRow.Cells[20].Value.ToString();
				frmStatSDetail2.txtSsrno.Text = DataGridView1.CurrentRow.Cells[8].Value.ToString();
				frmStatSDetail2.txtScertno.Text = DataGridView1.CurrentRow.Cells[9].Value.ToString();
				frmStatSDetail2.txtSDOI.Text = DataGridView1.CurrentRow.Cells[10].Value.ToString();
				frmStatSDetail2.txtSharefrom.Text = DataGridView1.CurrentRow.Cells[11].Value.ToString();
				frmStatSDetail2.txtshareto.Text = DataGridView1.CurrentRow.Cells[12].Value.ToString();
				frmStatSDetail2.txtSdop.Text = DataGridView1.CurrentRow.Cells[13].Value.ToString();
				frmStatSDetail2.txtSamount.Text = DataGridView1.CurrentRow.Cells[14].Value.ToString();
				frmStatSDetail2.txtSharetrf.Text = DataGridView1.CurrentRow.Cells[15].Value.ToString();
				frmStatSDetail2.txtsamountbal.Text = DataGridView1.CurrentRow.Cells[16].Value.ToString();
				frmStatSDetail2.txtsrnotrf.Text = DataGridView1.CurrentRow.Cells[17].Value.ToString();
				frmStatSDetail2.txtspart.Text = DataGridView1.CurrentRow.Cells[18].Value.ToString();
				frmStatSDetail2.txtSdot.Text = DataGridView1.CurrentRow.Cells[19].Value.ToString();
				frmStatSDetail2.lblId.Enabled = false;
				frmStatSDetail2.txtMemId.Enabled = false;
				frmStatSDetail2.txtnMemId.Enabled = false;
				frmStatSDetail2.lblMname.Enabled = false;
				frmStatSDetail2.lblFlatNo.Enabled = false;
				frmStatSDetail2.txtSsrno.Enabled = false;
				frmStatSDetail2.txtScertno.Enabled = false;
				frmStatSDetail2.txtSDOI.Enabled = false;
				frmStatSDetail2.txtSharefrom.Enabled = false;
				frmStatSDetail2.txtshareto.Enabled = false;
				frmStatSDetail2.txtSdop.Enabled = false;
				frmStatSDetail2.txtSamount.Enabled = false;
				frmStatSDetail2.txtSharetrf.Enabled = false;
				frmStatSDetail2.txtsamountbal.Enabled = false;
				frmStatSDetail2.txtsrnotrf.Enabled = false;
				frmStatSDetail2.txtspart.Enabled = false;
				frmStatSDetail2.txtSdot.Enabled = false;
				frmStatSDetail2.btnList.Enabled = false;
				frmStatSDetail2.ShowDialog();
				GetFillGrid();
				frmStatSDetail2 = null;
			}
			else
			{
				Interaction.MsgBox((object)"Please Select the record", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnShareReport_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigNumberStat.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmDigNumberStat.lblStatus.Text, "ok", false) == 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
			oleDbConnection.Open();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
			oleDbDataAdapter = ((!MyProject.Forms.frmDigNumberStat.Rb1.Checked) ? new OleDbDataAdapter("SELECT SReg.*,Member.MemName,Member.Raddress,Member.MemName1,Member.MemName2,Member.MemName3 FROM SReg INNER JOIN Member ON SReg.MemID = Member.MemId  WHERE (((SReg.SSrno)>=" + MyProject.Forms.frmDigNumberStat.txtNoFrom.Text.Trim() + " And (SReg.SSrno)<=" + MyProject.Forms.frmDigNumberStat.txtNoTo.Text.Trim() + ")) order by SReg.SSrno asc", oleDbConnection) : new OleDbDataAdapter("SELECT SReg.*,Member.MemName,Member.Raddress,Member.MemName1,Member.MemName2,Member.MemName3 FROM SReg INNER JOIN Member ON SReg.MemID = Member.MemId order by SReg.SSrno asc", oleDbConnection));
			DataTable dataTable = new DataTable("SReg");
			oleDbDataAdapter.Fill(dataTable);
			frmCRShow frmCRShow2 = new frmCRShow();
			ReportDocument val = default(ReportDocument);
			if (MyProject.Forms.frmDigNumberStat.rb5.Checked)
			{
				val = (ReportDocument)(object)new ShareRegistertest();
			}
			if (MyProject.Forms.frmDigNumberStat.rb6.Checked)
			{
				val = (ReportDocument)(object)new ShareRegistertestLegal();
			}
			val.SetDataSource(dataTable);
			val.SetParameterValue("societyname", (object)Constant.societyname);
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
			MyProject.Forms.frmCRShow.ShowDialog();
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 21;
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
							num4 = 20;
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
							num4 = 20;
						}
						while (num12 <= num4);
						num7++;
					}
					num9++;
				}
			}
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].Visible = false;
			DataGridView2.Columns[8].Visible = false;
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
			DataGridView2.Columns[0].HeaderText = "Sr.No.";
			DataGridView2.Columns[1].HeaderText = "Mem.No.";
			DataGridView2.Columns[2].HeaderText = "Name";
			DataGridView2.Columns[3].HeaderText = "Cert.No.";
			DataGridView2.Columns[4].HeaderText = "Share From";
			DataGridView2.Columns[5].HeaderText = "Share To";
			DataGridView2.Columns[0].Width = 100;
			DataGridView2.Columns[1].Width = 100;
			DataGridView2.Columns[2].Width = 350;
			DataGridView2.Columns[3].Width = 100;
			DataGridView2.Columns[4].Width = 120;
			DataGridView2.Columns[5].Width = 120;
			DataGridView2.ClearSelection();
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 0;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 1;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 2;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 3;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 4;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 5;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 20;
		}
	}
}
