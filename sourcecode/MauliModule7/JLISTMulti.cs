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
public class JLISTMulti : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnModify")]
	private Button _btnModify;

	[AccessedThroughProperty("txtMaxMemCode")]
	private TextBox _txtMaxMemCode;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnJReport")]
	private Button _btnJReport;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnWord")]
	private Button _btnWord;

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
			_btnJReport = value;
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

	internal virtual Button btnWord
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnWord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnWord = value;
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
	public JLISTMulti()
	{
		base.Load += JLISTMulti_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.JLISTMulti));
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxMemCode = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnJReport = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnWord = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnModify;
		System.Drawing.Point location = new System.Drawing.Point(343, 535);
		button.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button2 = this.btnModify;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnModify.TabIndex = 1;
		this.btnModify.Text = "Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMaxMemCode;
		location = new System.Drawing.Point(785, 541);
		textBox.Location = location;
		this.txtMaxMemCode.Name = "txtMaxMemCode";
		System.Windows.Forms.TextBox textBox2 = this.txtMaxMemCode;
		size = new System.Drawing.Size(56, 20);
		textBox2.Size = size;
		this.txtMaxMemCode.TabIndex = 20;
		this.txtMaxMemCode.Text = "0";
		this.txtMaxMemCode.Visible = false;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(467, 535);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 2;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnJReport;
		location = new System.Drawing.Point(658, 535);
		button5.Location = location;
		this.btnJReport.Name = "btnJReport";
		System.Windows.Forms.Button button6 = this.btnJReport;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnJReport.TabIndex = 3;
		this.btnJReport.Text = "Print Preview";
		this.btnJReport.UseVisualStyleBackColor = true;
		this.btnJReport.Visible = false;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(766, 541);
		dataGridView.Location = location;
		this.DataGridView1.MultiSelect = false;
		this.DataGridView1.Name = "DataGridView1";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 20);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		System.Windows.Forms.Button button7 = this.btnWord;
		location = new System.Drawing.Point(884, 535);
		button7.Location = location;
		this.btnWord.Name = "btnWord";
		System.Windows.Forms.Button button8 = this.btnWord;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnWord.TabIndex = 23;
		this.btnWord.Text = "export to word";
		this.btnWord.UseVisualStyleBackColor = true;
		this.btnWord.Visible = false;
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(31, 530);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(235, 43);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 30;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		this.GroupBox1.Visible = false;
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[4] { "Sr.No.", "Regn No.", "Member Name", "Class of Member" });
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
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle5;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(0, 0);
		dataGridView3.Location = location;
		this.DataGridView2.MultiSelect = false;
		this.DataGridView2.Name = "DataGridView2";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(995, 524);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 31;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(994, 575);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnWord);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnJReport);
		this.Controls.Add(this.btnModify);
		this.Controls.Add(this.txtMaxMemCode);
		this.Controls.Add(this.btnExit);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "JLISTMulti";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "\"J\" Register Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void JLISTMulti_Load(object sender, EventArgs e)
	{
		DataGridView1.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT JReg.*,Member.MemRegn,Member.MemName,JReg.Mclass FROM Jreg INNER JOIN Member ON Member.MemID = JReg.MemId order by Member.MemRegn asc", oleDbConnection);
		DataTable dataTable = new DataTable("JReg");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 7;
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
					num4 = 6;
				}
				while (num6 <= num4);
				num2++;
			}
			DataGridView2.Columns[2].HeaderText = "'J' Sr.No.";
			DataGridView2.Columns[4].HeaderText = "Member Regn.No.";
			DataGridView2.Columns[5].HeaderText = "Member Name";
			DataGridView2.Columns[3].HeaderText = "Class of Member";
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[1].Visible = false;
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[2].Width = 150;
			DataGridView2.Columns[4].Width = 150;
			DataGridView2.Columns[5].Width = 500;
			DataGridView2.Columns[4].ReadOnly = true;
			DataGridView2.Columns[5].ReadOnly = true;
			DataGridView2.Columns[3].Width = 200;
			DataGridView2.ClearSelection();
			if (DataGridView1.RowCount == 0)
			{
				Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
				oleDbConnection.Close();
				Close();
			}
			else
			{
				DataGridView1.Rows[0].Selected = true;
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		checked
		{
			int num = DataGridView2.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DataGridView2.Rows[num2].Cells[3].Value = DataGridView2.Rows[num2].Cells[3].Value.ToString().Replace("'", "''");
					string cmdText = ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value)) == 0.0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update JReg set Jsrno =NULL ,Mclass ='", DataGridView2.Rows[num2].Cells[3].Value), (object)"'  where Id ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))), (object)"")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update JReg set Jsrno ='" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value))), "' ,Mclass ='"), DataGridView2.Rows[num2].Cells[3].Value), (object)"'  where Id ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value))), (object)"")));
					oleDbConnection.Open();
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					Close();
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 7;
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
							num4 = 6;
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
							num4 = 6;
						}
						while (num12 <= num4);
						num7++;
					}
					num9++;
				}
			}
			DataGridView2.Columns[2].HeaderText = "'J' Sr.No.";
			DataGridView2.Columns[4].HeaderText = "Member Regn.No.";
			DataGridView2.Columns[5].HeaderText = "Member Name";
			DataGridView2.Columns[6].HeaderText = "Class of Member";
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[1].Visible = false;
			DataGridView2.Columns[3].Visible = false;
			DataGridView2.Columns[2].Width = 150;
			DataGridView2.Columns[4].Width = 150;
			DataGridView2.Columns[5].Width = 500;
			DataGridView2.Columns[6].Width = 200;
			DataGridView2.ClearSelection();
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 2;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 4;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 5;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 6;
		}
	}
}
