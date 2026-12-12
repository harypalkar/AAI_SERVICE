using System;
using System.Collections;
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
public class frmReportGroupList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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

	internal virtual RadioButton rb3
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = rb3_KeyDown;
			if (_rb3 != null)
			{
				_rb3.KeyDown -= value2;
			}
			_rb3 = value;
			if (_rb3 != null)
			{
				_rb3.KeyDown += value2;
			}
		}
	}

	internal virtual RadioButton rb2
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = rb2_KeyDown;
			if (_rb2 != null)
			{
				_rb2.KeyDown -= value2;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.KeyDown += value2;
			}
		}
	}

	internal virtual RadioButton rb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = rb1_KeyDown;
			if (_rb1 != null)
			{
				_rb1.KeyDown -= value2;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.KeyDown += value2;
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

	[DebuggerNonUserCode]
	public frmReportGroupList()
	{
		base.KeyDown += frmReportGroupList_KeyDown;
		base.Load += frmReportGroupList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportGroupList));
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnPrint;
		System.Drawing.Point location = new System.Drawing.Point(108, 267);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 4;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 51);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(11, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 2;
		this.GroupBox1.Controls.Add(this.rb3);
		this.GroupBox1.Controls.Add(this.rb2);
		this.GroupBox1.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(94, 42);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(129, 187);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb3;
		location = new System.Drawing.Point(24, 134);
		radioButton.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton2 = this.rb3;
		size = new System.Drawing.Size(76, 17);
		radioButton2.Size = size;
		this.rb3.TabIndex = 3;
		this.rb3.TabStop = true;
		this.rb3.Text = "Sub Group";
		this.rb3.UseVisualStyleBackColor = true;
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb2;
		location = new System.Drawing.Point(24, 83);
		radioButton3.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton4 = this.rb2;
		size = new System.Drawing.Size(91, 17);
		radioButton4.Size = size;
		this.rb2.TabIndex = 2;
		this.rb2.TabStop = true;
		this.rb2.Text = "Primary Group";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb1;
		location = new System.Drawing.Point(24, 34);
		radioButton5.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton6 = this.rb1;
		size = new System.Drawing.Size(36, 17);
		radioButton6.Size = size;
		this.rb1.TabIndex = 1;
		this.rb1.TabStop = true;
		this.rb1.Text = "All";
		this.rb1.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpVisible;
		location = new System.Drawing.Point(12, 42);
		groupBox3.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox4 = this.grpVisible;
		size = new System.Drawing.Size(36, 100);
		groupBox4.Size = size;
		this.grpVisible.TabIndex = 5;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(182, 268);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button4.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportGroupList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Group List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmReportGroupList_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportGroupList_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpPrimaryName, SocMainGroup.MainGroupName FROM SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId ORDER BY SocMainGroup.MainGroupName", selectConnection);
		DataTable dataTable = new DataTable("SocGroup");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Name = "C1";
		DataGridView1.Columns[1].Name = "C2";
		DataGridView1.Columns[2].Name = "C3";
		DataGridView1.Columns[3].Name = "C4";
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		GetFillGrid();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2.Columns.Add("C7");
		dataTable2.Columns.Add("C8");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), "Group Id", "Group", "Primary Group", "Main Group");
		}
		ReportDocument val = (ReportDocument)(object)new CReportGroupList();
		val.SetDataSource(dataTable);
		val.SetParameterValue("socName", (object)Constant.societyname);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = default(OleDbDataAdapter);
		if (rb1.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpPrimaryName, SocMainGroup.MainGroupName FROM SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId  ORDER BY SocMainGroup.MainGroupName", selectConnection);
		}
		if (rb2.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpPrimaryName, SocMainGroup.MainGroupName FROM SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId WHERE (((SocGroup.GrpType)=1)) ORDER BY SocMainGroup.MainGroupName", selectConnection);
		}
		if (rb3.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpPrimaryName, SocMainGroup.MainGroupName FROM SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId WHERE (((SocGroup.GrpType)=2)) ORDER BY SocMainGroup.MainGroupName", selectConnection);
		}
		DataTable dataTable = new DataTable("SocGroup");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Name = "C1";
		DataGridView1.Columns[1].Name = "C2";
		DataGridView1.Columns[2].Name = "C3";
		DataGridView1.Columns[3].Name = "C4";
		DataSet result = default(DataSet);
		return result;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void rb1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void rb2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void rb3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}
}
