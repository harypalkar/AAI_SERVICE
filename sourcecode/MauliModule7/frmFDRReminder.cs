using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmFDRReminder : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblTrType")]
	private Label _lblTrType;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	private int cmpColumnNo;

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

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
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

	internal virtual Label lblTrType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrType = value;
		}
	}

	internal virtual DataGridView DataGridView3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView3 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmFDRReminder()
	{
		base.KeyDown += frmFDRReminder_KeyDown;
		base.Load += frmFDRReminder_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmFDRReminder));
		this.btnExit = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblTrType = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(447, 522);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 39);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 17);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 13;
		this.DataGridView1.TabStop = false;
		this.GroupBox2.Controls.Add(this.DataGridView3);
		this.GroupBox2.Controls.Add(this.lblTrType);
		this.GroupBox2.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(894, 528);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(86, 40);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 23;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "    Alter Voucher ";
		this.GroupBox2.Visible = false;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView3;
		location = new System.Drawing.Point(28, 19);
		dataGridView3.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView3;
		size = new System.Drawing.Size(10, 12);
		dataGridView4.Size = size;
		this.DataGridView3.TabIndex = 30;
		this.DataGridView3.TabStop = false;
		this.lblTrType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTrType;
		location = new System.Drawing.Point(25, 19);
		label.Location = location;
		this.lblTrType.Name = "lblTrType";
		System.Windows.Forms.Label label2 = this.lblTrType;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.lblTrType.TabIndex = 29;
		this.lblTrType.Text = "Pymt";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		location = new System.Drawing.Point(0, -2);
		dataGridView5.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(991, 518);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 11;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.btnExit);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmFDRReminder";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "FDR List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM fixedDeposit WHERE (((fixedDeposit.mature_date)<=Date()+15) AND ((fixedDeposit.fdr_showreminder)='Yes')) ORDER BY fixedDeposit.mature_date asc", oleDbConnection);
		DataTable dataTable = new DataTable("fixedDeposit");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 19;
		DataGridView2.RowCount = 0;
		DataGridView2.Columns[5].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[5].ValueType = typeof(double);
		DataGridView2.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[7].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[7].ValueType = typeof(double);
		DataGridView2.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[8].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[8].ValueType = typeof(double);
		DataGridView2.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[14].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[14].ValueType = typeof(double);
		DataGridView2.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView2.Columns[15].DefaultCellStyle.Format = "N2";
		DataGridView2.Columns[15].ValueType = typeof(double);
		DataGridView2.Columns[15].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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
					if (unchecked(num5 == 4 || num5 == 6))
					{
						DataGridView2.Rows[num2].Cells[num5].Value = DataGridView1.Rows[num2].Cells[num5].Value.ToString().Substring(0, 10);
					}
					else
					{
						DataGridView2.Rows[num2].Cells[num5].Value = DataGridView1.Rows[num2].Cells[num5].Value.ToString().Trim();
					}
					num5++;
					num6 = num5;
					num4 = 18;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView2.Columns[0].HeaderText = "Id";
			DataGridView2.Columns[1].HeaderText = "Sr.No.";
			DataGridView2.Columns[2].HeaderText = "No";
			DataGridView2.Columns[3].HeaderText = "Rec. No.";
			DataGridView2.Columns[4].HeaderText = "Date";
			DataGridView2.Columns[5].HeaderText = "Amount";
			DataGridView2.Columns[6].HeaderText = "Maturity Date";
			DataGridView2.Columns[7].HeaderText = "Maturity Amount";
			DataGridView2.Columns[8].HeaderText = "Rate of Int.";
			DataGridView2.Columns[9].HeaderText = "Earmarked";
			DataGridView2.Columns[10].HeaderText = "Bank Name";
			DataGridView2.Columns[11].HeaderText = "FDR Status";
			DataGridView2.Columns[12].HeaderText = "FDR Status1";
			DataGridView2.Columns[13].HeaderText = "Show Reminder";
			DataGridView2.Columns[14].HeaderText = "Accured Interest";
			DataGridView2.Columns[15].HeaderText = "Earned Interest";
			DataGridView2.Columns[16].HeaderText = "Remark1";
			DataGridView2.Columns[17].HeaderText = "Remark2";
			DataGridView2.Columns[18].HeaderText = "Remark3";
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void frmFDRReminder_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmFDRReminder_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
