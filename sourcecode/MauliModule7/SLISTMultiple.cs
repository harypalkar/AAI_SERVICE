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
public class SLISTMultiple : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("btnShareReport")]
	private Button _btnShareReport;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	private int cmpColumnNo;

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
			_btnDelete = value;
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
			_btnAdd = value;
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
			_btnShareReport = value;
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
			_cmbSearch = value;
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
			_txtSearch = value;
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

	[DebuggerNonUserCode]
	public SLISTMultiple()
	{
		base.Load += SLISTMultiple_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.SLISTMultiple));
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxMemCode = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnShareReport = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnModify;
		System.Drawing.Point location = new System.Drawing.Point(376, 531);
		button.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button2 = this.btnModify;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnModify.TabIndex = 2;
		this.btnModify.Text = "Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMaxMemCode;
		location = new System.Drawing.Point(881, 544);
		textBox.Location = location;
		this.txtMaxMemCode.Name = "txtMaxMemCode";
		System.Windows.Forms.TextBox textBox2 = this.txtMaxMemCode;
		size = new System.Drawing.Size(56, 20);
		textBox2.Size = size;
		this.txtMaxMemCode.TabIndex = 20;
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
		location = new System.Drawing.Point(943, 543);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(11, 18);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(608, 531);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(492, 531);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Text = "Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Visible = false;
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(260, 531);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnAdd.Visible = false;
		System.Windows.Forms.Button button9 = this.btnShareReport;
		location = new System.Drawing.Point(724, 531);
		button9.Location = location;
		this.btnShareReport.Name = "btnShareReport";
		System.Windows.Forms.Button button10 = this.btnShareReport;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnShareReport.TabIndex = 27;
		this.btnShareReport.Text = "Print Preview";
		this.btnShareReport.UseVisualStyleBackColor = true;
		this.btnShareReport.Visible = false;
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(12, 527);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(235, 43);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 31;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		this.GroupBox1.Visible = false;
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
		System.Windows.Forms.TextBox textBox3 = this.txtSearch;
		location = new System.Drawing.Point(116, 16);
		textBox3.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox4 = this.txtSearch;
		size = new System.Drawing.Size(102, 20);
		textBox4.Size = size;
		this.txtSearch.TabIndex = 25;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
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
		location = new System.Drawing.Point(0, 0);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(993, 521);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 32;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 573);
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
		this.Name = "SLISTMultiple";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Share Register Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void SLISTMultiple_Load(object sender, EventArgs e)
	{
		DataGridView1.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.MemRegn, Member.FlatNo, Member.MemName, SReg.SSrno, SReg.Scertno, SReg.SDOI, SReg.Sharefrom, SReg.Shareto, SReg.Sdop, SReg.Samount, SReg.samountbal, SReg.sdot, SReg.Sharetrf, SReg.srnotrf, SReg.spart, SReg.MemId, SReg.ID FROM SReg INNER JOIN Member ON SReg.MemId = Member.MemID ORDER BY Member.MemRegn", oleDbConnection);
		DataTable dataTable = new DataTable("SReg");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 17;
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
					num4 = 16;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView2.Columns[0].HeaderText = "Mem. No.";
			DataGridView2.Columns[1].HeaderText = "Flat No.";
			DataGridView2.Columns[2].HeaderText = "Name";
			DataGridView2.Columns[3].HeaderText = "Serial No.";
			DataGridView2.Columns[4].HeaderText = "Certificate No";
			DataGridView2.Columns[5].HeaderText = "Date of Issue";
			DataGridView2.Columns[6].HeaderText = "No.From";
			DataGridView2.Columns[7].HeaderText = "No.To";
			DataGridView2.Columns[8].HeaderText = "Date of Pymt";
			DataGridView2.Columns[9].HeaderText = "Amount";
			DataGridView2.Columns[10].HeaderText = "Amount Balance";
			DataGridView2.Columns[11].HeaderText = "Date of Share Trf.";
			DataGridView2.Columns[12].HeaderText = "No. of Share Trf.";
			DataGridView2.Columns[13].HeaderText = "Transfer Share No.";
			DataGridView2.Columns[14].HeaderText = "Remark";
			DataGridView2.Columns[15].HeaderText = "Member Id";
			DataGridView2.Columns[16].HeaderText = "Id";
			DataGridView2.Columns[0].ReadOnly = true;
			DataGridView2.Columns[1].ReadOnly = true;
			DataGridView2.Columns[2].ReadOnly = true;
			DataGridView2.Columns[2].Frozen = true;
			DataGridView2.Columns[0].Width = 100;
			DataGridView2.Columns[1].Width = 100;
			DataGridView2.Columns[2].Width = 350;
			DataGridView2.Columns[3].Width = 100;
			DataGridView2.Columns[4].Width = 100;
			DataGridView2.Columns[5].Width = 100;
			DataGridView2.Columns[6].Width = 100;
			DataGridView2.Columns[7].Width = 100;
			DataGridView2.Columns[8].Width = 100;
			DataGridView2.Columns[9].Width = 100;
			DataGridView2.Columns[10].Width = 100;
			DataGridView2.Columns[11].Width = 100;
			DataGridView2.Columns[12].Width = 100;
			DataGridView2.Columns[13].Width = 100;
			DataGridView2.Columns[14].Width = 100;
			DataGridView2.Columns[15].Visible = false;
			DataGridView2.Columns[16].Visible = false;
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
		string text = "";
		string text2 = "";
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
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
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value)))
				{
					DataGridView2.Rows[num2].Cells[5].Value = DataGridView2.Rows[num2].Cells[5].Value.ToString().Replace("'", "''");
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value)))
				{
					DataGridView2.Rows[num2].Cells[8].Value = DataGridView2.Rows[num2].Cells[8].Value.ToString().Replace("'", "''");
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[11].Value)))
				{
					DataGridView2.Rows[num2].Cells[11].Value = DataGridView2.Rows[num2].Cells[11].Value.ToString().Replace("'", "''");
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[12].Value)))
				{
					DataGridView2.Rows[num2].Cells[12].Value = DataGridView2.Rows[num2].Cells[12].Value.ToString().Replace("'", "''");
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[14].Value)))
				{
					DataGridView2.Rows[num2].Cells[14].Value = DataGridView2.Rows[num2].Cells[14].Value.ToString().Replace("'", "''");
				}
				text = ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[13].Value)) != 0.0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SReg set Ssrno ='" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value))), "' ,MemId ='"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[15].Value)))), "' ,Scertno ='"), DataGridView2.Rows[num2].Cells[4].Value), (object)"',SDOI ='"), DataGridView2.Rows[num2].Cells[5].Value), (object)"',Sharefrom ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value))), (object)"',shareto ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value))), (object)"',Sdop ='"), DataGridView2.Rows[num2].Cells[8].Value), (object)"',Samount ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value))), (object)"',Sharetrf ='"), DataGridView2.Rows[num2].Cells[12].Value), (object)"',samountbal ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value))), (object)"',srnotrf ='"), DataGridView2.Rows[num2].Cells[13].Value), (object)"',spart ='"), DataGridView2.Rows[num2].Cells[14].Value), (object)"',sdot ='"), DataGridView2.Rows[num2].Cells[11].Value), (object)"'   where Id ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[16].Value))), (object)"")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SReg set Ssrno ='" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value))), "' ,MemId ='"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[15].Value)))), "' ,Scertno ='"), DataGridView2.Rows[num2].Cells[4].Value), (object)"',SDOI ='"), DataGridView2.Rows[num2].Cells[5].Value), (object)"',Sharefrom ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value))), (object)"',shareto ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value))), (object)"',Sdop ='"), DataGridView2.Rows[num2].Cells[8].Value), (object)"',Samount ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value))), (object)"',Sharetrf ='"), DataGridView2.Rows[num2].Cells[12].Value), (object)"',samountbal ='"), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value))), (object)"',srnotrf =NULL,spart ='"), DataGridView2.Rows[num2].Cells[14].Value), (object)"',sdot ='"), DataGridView2.Rows[num2].Cells[11].Value), (object)"'   where Id ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[16].Value))), (object)"")));
				OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				num2++;
			}
			Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
