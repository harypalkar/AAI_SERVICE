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
public class frmreportAccountList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbPrevBal")]
	private ComboBox _cmbPrevBal;

	[AccessedThroughProperty("cmbzero")]
	private ComboBox _cmbzero;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual ComboBox cmbPrevBal
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrevBal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbPrevBal_SelectedIndexChanged;
			EventHandler value3 = cmbPrevBal_Validated;
			KeyEventHandler value4 = cmbPrevBal_KeyDown;
			if (_cmbPrevBal != null)
			{
				_cmbPrevBal.SelectedIndexChanged -= value2;
				_cmbPrevBal.Validated -= value3;
				_cmbPrevBal.KeyDown -= value4;
			}
			_cmbPrevBal = value;
			if (_cmbPrevBal != null)
			{
				_cmbPrevBal.SelectedIndexChanged += value2;
				_cmbPrevBal.Validated += value3;
				_cmbPrevBal.KeyDown += value4;
			}
		}
	}

	internal virtual ComboBox cmbzero
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbzero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbzero_KeyDown;
			if (_cmbzero != null)
			{
				_cmbzero.KeyDown -= value2;
			}
			_cmbzero = value;
			if (_cmbzero != null)
			{
				_cmbzero.KeyDown += value2;
			}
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

	[DebuggerNonUserCode]
	public frmreportAccountList()
	{
		base.KeyDown += frmreportAccountList_KeyDown;
		base.Load += frmreportAccountList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmreportAccountList));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbPrevBal = new System.Windows.Forms.ComboBox();
		this.cmbzero = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(10, 36);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(109, 246);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 2;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(23, 76);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(26, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 4;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(101, 102);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(114, 13);
		label2.Size = size;
		this.Label2.TabIndex = 8;
		this.Label2.Text = "Print Previous Balance";
		this.cmbPrevBal.FormattingEnabled = true;
		this.cmbPrevBal.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbPrevBal;
		location = new System.Drawing.Point(119, 126);
		comboBox.Location = location;
		this.cmbPrevBal.Name = "cmbPrevBal";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPrevBal;
		size = new System.Drawing.Size(76, 21);
		comboBox2.Size = size;
		this.cmbPrevBal.TabIndex = 0;
		this.cmbPrevBal.Text = "No";
		this.cmbzero.FormattingEnabled = true;
		this.cmbzero.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbzero;
		location = new System.Drawing.Point(120, 196);
		comboBox3.Location = location;
		this.cmbzero.Name = "cmbzero";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbzero;
		size = new System.Drawing.Size(76, 21);
		comboBox4.Size = size;
		this.cmbzero.TabIndex = 1;
		this.cmbzero.Text = "Yes";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(101, 173);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(101, 13);
		label4.Size = size;
		this.Label1.TabIndex = 10;
		this.Label1.Text = "Show Zero Balance";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(179, 247);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button4.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbzero);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbPrevBal);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmreportAccountList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Account List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmreportAccountList_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmreportAccountList_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		cmbzero.Enabled = false;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(" SELECT SocAccountMain.SocAccountMainId, SocAccount.AccName, SocGroup.GrpName, SocMainGroup.MainGroupName,  SocAccount.AccCode, SocAccount.Pr_Bal FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId ORDER BY SocAccount.AccCode ", selectConnection);
		DataTable dataTable = new DataTable("SocAccount");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Name = "C1";
		DataGridView1.Columns[1].Name = "C2";
		DataGridView1.Columns[2].Name = "C3";
		DataGridView1.Columns[3].Name = "C4";
		DataGridView1.Columns[4].Name = "C5";
		DataGridView1.Columns[5].Name = "C6";
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new AccountList();
		val.SetDataSource(dataTable);
		val.SetParameterValue("socName", (object)Constant.societyname);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PrBal", (object)cmbPrevBal.Text);
		if (Operators.CompareString(cmbPrevBal.Text, "No", false) == 0)
		{
			val.SetParameterValue("ShowZero", (object)"Yes");
		}
		else
		{
			val.SetParameterValue("ShowZero", (object)cmbzero.Text);
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	private void cmbPrevBal_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(cmbPrevBal.Text, "Yes", false) == 0)
		{
			if (e.KeyCode == Keys.Return)
			{
				cmbzero.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void cmbPrevBal_Validated(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbPrevBal.Text, "Yes", false) == 0)
		{
			cmbzero.Enabled = true;
		}
		if (Operators.CompareString(cmbPrevBal.Text, "No", false) == 0)
		{
			cmbzero.Enabled = false;
		}
	}

	private void cmbPrevBal_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbPrevBal.Text, "Yes", false) == 0)
		{
			cmbzero.Enabled = true;
		}
		if (Operators.CompareString(cmbPrevBal.Text, "No", false) == 0)
		{
			cmbzero.Enabled = false;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbzero_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}
}
