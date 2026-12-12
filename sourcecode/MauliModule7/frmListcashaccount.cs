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
public class frmListcashaccount : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("txtSearchbox")]
	private TextBox _txtSearchbox;

	[AccessedThroughProperty("btnok")]
	private Button _btnok;

	[AccessedThroughProperty("lblstat")]
	private Label _lblstat;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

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
			if (_txtSearchbox != null)
			{
				_txtSearchbox.TextChanged -= value2;
			}
			_txtSearchbox = value;
			if (_txtSearchbox != null)
			{
				_txtSearchbox.TextChanged += value2;
			}
		}
	}

	internal virtual Button btnok
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnok;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnok_Click;
			if (_btnok != null)
			{
				_btnok.Click -= value2;
			}
			_btnok = value;
			if (_btnok != null)
			{
				_btnok.Click += value2;
			}
		}
	}

	internal virtual Label lblstat
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblstat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblstat = value;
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
			EventHandler value2 = DataGridView2_SelectionChanged;
			if (_DataGridView2 != null)
			{
				_DataGridView2.SelectionChanged -= value2;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.SelectionChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmListcashaccount()
	{
		base.Load += frmListcashaccount_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmListcashaccount));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.txtSearchbox = new System.Windows.Forms.TextBox();
		this.btnok = new System.Windows.Forms.Button();
		this.lblstat = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.AllowUserToOrderColumns = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(0, 378);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(492, 43);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 2;
		this.DataGridView1.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtSearchbox;
		location = new System.Drawing.Point(123, 427);
		textBox.Location = location;
		this.txtSearchbox.Name = "txtSearchbox";
		System.Windows.Forms.TextBox textBox2 = this.txtSearchbox;
		size = new System.Drawing.Size(141, 20);
		textBox2.Size = size;
		this.txtSearchbox.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnok;
		location = new System.Drawing.Point(317, 426);
		button.Location = location;
		this.btnok.Name = "btnok";
		System.Windows.Forms.Button button2 = this.btnok;
		size = new System.Drawing.Size(77, 31);
		button2.Size = size;
		this.btnok.TabIndex = 1;
		this.btnok.Text = "Ok";
		this.btnok.UseVisualStyleBackColor = true;
		this.lblstat.AutoSize = true;
		System.Windows.Forms.Label label = this.lblstat;
		location = new System.Drawing.Point(437, 430);
		label.Location = location;
		this.lblstat.Name = "lblstat";
		System.Windows.Forms.Label label2 = this.lblstat;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblstat.TabIndex = 3;
		this.lblstat.Text = "0";
		this.DataGridView2.AllowUserToOrderColumns = true;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(0, 0);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(492, 372);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(492, 478);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.lblstat);
		this.Controls.Add(this.btnok);
		this.Controls.Add(this.txtSearchbox);
		this.Controls.Add(this.DataGridView1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "frmListcashaccount";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "List of Cash / Bank Account";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmListcashaccount_Load(object sender, EventArgs e)
	{
		btnok.Enabled = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocMainGroup.MainGroupName, SocGroup.GrpName  FROM SocMainGroup INNER JOIN ((SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocGroup ON SocAccountMain.SocGroupId = SocGroup.SocGroupId) ON SocMainGroup.GrpMainId = SocGroup.GrpMainId WHERE (((SocAccountMain.SocGroupId)<>" + Conversions.ToString(Constant.SocCashBank) + ") AND (SocAccountMain.SocAccountType=1))  order by AccName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[1].Visible = false;
		DataGridView1.Columns[2].Visible = false;
		int num = 4;
		checked
		{
			int num2;
			int num3;
			do
			{
				DataGridView1.Columns[num].Visible = false;
				num++;
				num2 = num;
				num3 = 20;
			}
			while (num2 <= num3);
			DataGridView1.Columns[3].Width = 250;
			DataGridView1.Columns[21].Width = 100;
			DataGridView1.Columns[22].Width = 200;
			DataGridView1.Columns[3].HeaderText = "Account";
			DataGridView1.Columns[21].HeaderText = "Main Group ";
			DataGridView1.Columns[22].HeaderText = "Sub Group";
			lblstat.Text = Conversions.ToString(0);
			txtSearchbox.Focus();
			DataGridView1.ClearSelection();
			DataGridView1.Refresh();
			oleDbConnection.Close();
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			DataGridView2.ColumnCount = 7;
			if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
			{
				int num4 = DataGridView1.RowCount - 1;
				num = 0;
				while (true)
				{
					int num5 = num;
					num3 = num4;
					if (num5 <= num3)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[num].Cells[0].Value = DataGridView1.Rows[num].Cells[1].Value.ToString().Trim();
						DataGridView2.Rows[num].Cells[1].Value = DataGridView1.Rows[num].Cells[3].Value.ToString().Trim();
						DataGridView2.Rows[num].Cells[2].Value = DataGridView1.Rows[num].Cells[21].Value.ToString().Trim();
						DataGridView2.Rows[num].Cells[3].Value = DataGridView1.Rows[num].Cells[22].Value.ToString().Trim();
						DataGridView2.Rows[num].Cells[4].Value = DataGridView1.Rows[num].Cells[18].Value.ToString().Trim();
						DataGridView2.Rows[num].Cells[5].Value = DataGridView1.Rows[num].Cells[19].Value.ToString().Trim();
						DataGridView2.Rows[num].Cells[6].Value = DataGridView1.Rows[num].Cells[20].Value.ToString().Trim();
						num++;
						continue;
					}
					break;
				}
			}
			else
			{
				int num6 = DataGridView1.RowCount - 1;
				num = 0;
				int num8 = default(int);
				while (true)
				{
					int num7 = num;
					num3 = num6;
					if (num7 > num3)
					{
						break;
					}
					if (Strings.InStr(Strings.Trim(txtSearchbox.Text), Strings.Mid(DataGridView1.Rows[num].Cells[3].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text)), (CompareMethod)0) == 1)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[num8].Cells[0].Value = DataGridView1.Rows[num].Cells[1].Value.ToString().Trim();
						DataGridView2.Rows[num8].Cells[1].Value = DataGridView1.Rows[num].Cells[3].Value.ToString().Trim();
						DataGridView2.Rows[num8].Cells[2].Value = DataGridView1.Rows[num].Cells[21].Value.ToString().Trim();
						DataGridView2.Rows[num8].Cells[3].Value = DataGridView1.Rows[num].Cells[22].Value.ToString().Trim();
						DataGridView2.Rows[num8].Cells[4].Value = DataGridView1.Rows[num].Cells[18].Value.ToString().Trim();
						DataGridView2.Rows[num8].Cells[5].Value = DataGridView1.Rows[num].Cells[19].Value.ToString().Trim();
						DataGridView2.Rows[num8].Cells[6].Value = DataGridView1.Rows[num].Cells[20].Value.ToString().Trim();
						num8++;
						if (num8 == 1)
						{
							int num9 = num;
						}
					}
					num++;
				}
			}
			DataGridView2.ClearSelection();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void txtSearchbox_TextChanged(object sender, EventArgs e)
	{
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
				DataGridView2.Rows.Clear();
				num2++;
			}
			int num5 = -1;
			if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
			{
				int num6 = DataGridView1.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num4 = num6;
					if (num8 > num4)
					{
						break;
					}
					DataGridView2.Rows.Add();
					DataGridView2.Rows[num7].Cells[0].Value = DataGridView1.Rows[num7].Cells[1].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[1].Value = DataGridView1.Rows[num7].Cells[3].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[2].Value = DataGridView1.Rows[num7].Cells[21].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[3].Value = DataGridView1.Rows[num7].Cells[22].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[4].Value = DataGridView1.Rows[num7].Cells[18].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[5].Value = DataGridView1.Rows[num7].Cells[19].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[6].Value = DataGridView1.Rows[num7].Cells[20].Value.ToString().Trim();
					num7++;
				}
				DataGridView2.ClearSelection();
				return;
			}
			int num9 = DataGridView1.RowCount - 1;
			int num10 = 0;
			int num12 = default(int);
			while (true)
			{
				int num11 = num10;
				int num4 = num9;
				if (num11 > num4)
				{
					break;
				}
				if (Strings.InStr(Strings.Trim(txtSearchbox.Text), Strings.Mid(DataGridView1.Rows[num10].Cells[3].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text)), (CompareMethod)0) == 1)
				{
					DataGridView2.Rows.Add();
					DataGridView2.Rows[num12].Cells[0].Value = DataGridView1.Rows[num10].Cells[1].Value.ToString().Trim();
					DataGridView2.Rows[num12].Cells[1].Value = DataGridView1.Rows[num10].Cells[3].Value.ToString().Trim();
					DataGridView2.Rows[num12].Cells[2].Value = DataGridView1.Rows[num10].Cells[21].Value.ToString().Trim();
					DataGridView2.Rows[num12].Cells[3].Value = DataGridView1.Rows[num10].Cells[22].Value.ToString().Trim();
					DataGridView2.Rows[num12].Cells[4].Value = DataGridView1.Rows[num10].Cells[18].Value.ToString().Trim();
					DataGridView2.Rows[num12].Cells[5].Value = DataGridView1.Rows[num10].Cells[19].Value.ToString().Trim();
					DataGridView2.Rows[num12].Cells[6].Value = DataGridView1.Rows[num10].Cells[20].Value.ToString().Trim();
					num12++;
					if (num12 == 1)
					{
						num5 = num10;
					}
				}
				num10++;
			}
			if (num5 == -1)
			{
				DataGridView2.ClearSelection();
			}
			else
			{
				DataGridView2.Rows[0].Selected = true;
			}
		}
	}

	private void DataGridView2_SelectionChanged(object sender, EventArgs e)
	{
		if (DataGridView2.SelectedRows.Count == 1)
		{
			btnok.Enabled = true;
		}
		else
		{
			btnok.Enabled = false;
		}
	}

	private void btnok_Click(object sender, EventArgs e)
	{
		Close();
	}
}
