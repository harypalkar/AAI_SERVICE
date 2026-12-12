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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmMemberElectionListReport : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnShowReport")]
	private Button _btnShowReport;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("grpShowReport")]
	private GroupBox _grpShowReport;

	[AccessedThroughProperty("grpReport")]
	private GroupBox _grpReport;

	[AccessedThroughProperty("mtxtAgeDate")]
	private MaskedTextBox _mtxtAgeDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkFirstName")]
	private CheckBox _chkFirstName;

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

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnShowReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowReport_Click;
			if (_btnShowReport != null)
			{
				_btnShowReport.Click -= value2;
			}
			_btnShowReport = value;
			if (_btnShowReport != null)
			{
				_btnShowReport.Click += value2;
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

	internal virtual MaskedTextBox mtxtDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtDateFrom = value;
		}
	}

	internal virtual GroupBox grpShowReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShowReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShowReport = value;
		}
	}

	internal virtual GroupBox grpReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpReport = value;
		}
	}

	internal virtual MaskedTextBox mtxtAgeDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtAgeDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtAgeDate = value;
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

	internal virtual CheckBox chkFirstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkFirstName = value;
		}
	}

	[DebuggerNonUserCode]
	public frmMemberElectionListReport()
	{
		base.Load += frmMemberElectionListReport_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemberElectionListReport));
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnShowReport = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpShowReport = new System.Windows.Forms.GroupBox();
		this.mtxtAgeDate = new System.Windows.Forms.MaskedTextBox();
		this.grpReport = new System.Windows.Forms.GroupBox();
		this.chkFirstName = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpShowReport.SuspendLayout();
		this.grpReport.SuspendLayout();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		System.Drawing.Point location = new System.Drawing.Point(0, 3);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		System.Drawing.Size size = new System.Drawing.Size(792, 559);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 32;
		this.DataGridView2.TabStop = false;
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(89, 101);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 1;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(46, 61);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnCancel;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		button2.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button3 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button3.Size = size;
		this.btnCancel.TabIndex = 5;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button4 = this.btnShowReport;
		location = new System.Drawing.Point(46, 230);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnShowReport;
		margin = new System.Windows.Forms.Padding(4);
		button5.Margin = margin;
		this.btnShowReport.Name = "btnShowReport";
		System.Windows.Forms.Button button6 = this.btnShowReport;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnShowReport.TabIndex = 2;
		this.btnShowReport.Text = "Show Report";
		this.btnShowReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrint;
		location = new System.Drawing.Point(46, 20);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnPrint;
		margin = new System.Windows.Forms.Padding(4);
		button8.Margin = margin;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button9 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button9.Size = size;
		this.btnPrint.TabIndex = 4;
		this.btnPrint.Text = "Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle5;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(933, 501);
		dataGridView3.Location = location;
		this.DataGridView1.MultiSelect = false;
		this.DataGridView1.Name = "DataGridView1";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 38;
		this.grpShowReport.Controls.Add(this.Label1);
		this.grpShowReport.Controls.Add(this.chkFirstName);
		this.grpShowReport.Controls.Add(this.mtxtDateFrom);
		this.grpShowReport.Controls.Add(this.btnShowReport);
		System.Windows.Forms.GroupBox groupBox = this.grpShowReport;
		location = new System.Drawing.Point(798, 2);
		groupBox.Location = location;
		this.grpShowReport.Name = "grpShowReport";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShowReport;
		size = new System.Drawing.Size(191, 276);
		groupBox2.Size = size;
		this.grpShowReport.TabIndex = 0;
		this.grpShowReport.TabStop = false;
		this.mtxtAgeDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtAgeDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtAgeDate;
		location = new System.Drawing.Point(834, 297);
		maskedTextBox3.Location = location;
		this.mtxtAgeDate.Mask = "00/00/0000";
		this.mtxtAgeDate.Name = "mtxtAgeDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtAgeDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtAgeDate.TabIndex = 58;
		this.mtxtAgeDate.ValidatingType = typeof(System.DateTime);
		this.grpReport.Controls.Add(this.btnPrint);
		this.grpReport.Controls.Add(this.btnCancel);
		System.Windows.Forms.GroupBox groupBox3 = this.grpReport;
		location = new System.Drawing.Point(798, 325);
		groupBox3.Location = location;
		this.grpReport.Name = "grpReport";
		System.Windows.Forms.GroupBox groupBox4 = this.grpReport;
		size = new System.Drawing.Size(191, 109);
		groupBox4.Size = size;
		this.grpReport.TabIndex = 3;
		this.grpReport.TabStop = false;
		this.chkFirstName.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkFirstName;
		location = new System.Drawing.Point(36, 175);
		checkBox.Location = location;
		this.chkFirstName.Name = "chkFirstName";
		System.Windows.Forms.CheckBox checkBox2 = this.chkFirstName;
		size = new System.Drawing.Size(130, 17);
		checkBox2.Size = size;
		this.chkFirstName.TabIndex = 40;
		this.chkFirstName.Text = "Show First Name Only";
		this.chkFirstName.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(33, 106);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.Label1.TabIndex = 41;
		this.Label1.Text = "Date";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.mtxtAgeDate);
		this.Controls.Add(this.grpReport);
		this.Controls.Add(this.grpShowReport);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.DataGridView2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberElectionListReport";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmMemberListReport";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpShowReport.ResumeLayout(false);
		this.grpShowReport.PerformLayout();
		this.grpReport.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmMemberElectionListReport_Load(object sender, EventArgs e)
	{
		DataGridView1.Visible = false;
		grpShowReport.Enabled = true;
		grpReport.Enabled = false;
		mtxtAgeDate.Visible = false;
		mtxtDateFrom.Focus();
	}

	private void btnShowReport_Click(object sender, EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		string text = default(string);
		if (Operators.CompareString(mtxtDateFrom.Text, "  /  /", false) != 0)
		{
			if (!Information.IsDate((object)mtxtDateFrom.Text))
			{
				Interaction.MsgBox((object)"Invalid Date", (MsgBoxStyle)0, (object)null);
				mtxtDateFrom.Focus();
				return;
			}
			text = Chdate(mtxtDateFrom.Text);
		}
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DateTime dateTime;
		if (Operators.CompareString(mtxtDateFrom.Text, "  /  /", false) != 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member WHERE (((Member.IsTransfer)='N' Or (Member.IsTransfer) Is Null) AND ((Member.DOA)<=#" + text + "#  Or (Member.DOA) Is Null )) ORDER BY Member.MemElecName", oleDbConnection);
			mtxtAgeDate.Text = mtxtDateFrom.Text;
			dateTime = Conversions.ToDate(mtxtDateFrom.Text);
		}
		else
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT Member.* FROM Member WHERE (((Member.IsTransfer)='N' Or (Member.IsTransfer) Is Null)) ORDER BY Member.MemElecName", oleDbConnection);
			mtxtAgeDate.Text = DateTime.Today.ToString();
			dateTime = Conversions.ToDate(DateTime.Today.ToString());
		}
		DataTable dataTable = new DataTable("Member");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 8;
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
				string text2 = "";
				DataGridView2.Rows.Add();
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[0].Value = num2 + 1;
				if (chkFirstName.Checked)
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[16].Value);
				}
				else
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[16].Value);
					if (Strings.Len(DataGridView1.Rows[num2].Cells[19].Value.ToString().Trim()) > 0)
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = Operators.AddObject(Operators.AddObject(DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value, (object)", "), DataGridView1.Rows[num2].Cells[19].Value);
					}
					if (Strings.Len(DataGridView1.Rows[num2].Cells[20].Value.ToString().Trim()) > 0)
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = Operators.AddObject(Operators.AddObject(DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value, (object)", "), DataGridView1.Rows[num2].Cells[20].Value);
					}
					if (Strings.Len(DataGridView1.Rows[num2].Cells[21].Value.ToString().Trim()) > 0)
					{
						DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = Operators.AddObject(Operators.AddObject(DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value, (object)", "), DataGridView1.Rows[num2].Cells[21].Value);
					}
				}
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[18].Value)))
				{
					object value = DataGridView1.Rows[num2].Cells[18].Value;
					object[] array = new object[1] { dateTime };
					bool[] array2 = new bool[1] { true };
					object obj = NewLateBinding.LateGet(value, (Type)null, "Subtract", array, (string[])null, (Type[])null, array2);
					if (array2[0])
					{
						dateTime = (DateTime)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DateTime));
					}
					int num5 = Conversions.ToInteger(Conversions.ToString(NewLateBinding.LateGet(obj, (Type)null, "Days", new object[0], (string[])null, (Type[])null, (bool[])null)));
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[4].Value = 0.0 - Conversion.Int((double)num5 / 365.0);
				}
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[17].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[6].Value);
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[15].Value.ToString().Trim(), "N", false) == 0)
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[7].Value = "No";
				}
				else
				{
					DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[7].Value = "Yes";
				}
				num2++;
			}
			DataGridView2.Columns[0].HeaderText = "Sr.No.";
			DataGridView2.Columns[1].HeaderText = "Member Name";
			DataGridView2.Columns[2].HeaderText = "Membership No.";
			DataGridView2.Columns[3].HeaderText = "Flat No.";
			DataGridView2.Columns[4].HeaderText = "Age";
			DataGridView2.Columns[5].HeaderText = "Gender";
			DataGridView2.Columns[6].HeaderText = "Address";
			DataGridView2.Columns[7].HeaderText = "Active";
			DataGridView2.Columns[0].Width = 70;
			DataGridView2.Columns[1].Width = 300;
			DataGridView2.Columns[2].Width = 100;
			DataGridView2.Columns[3].Width = 100;
			DataGridView2.Columns[4].Width = 100;
			DataGridView2.Columns[0].Name = "DC1";
			DataGridView2.Columns[1].Name = "DC2";
			DataGridView2.Columns[2].Name = "DC3";
			DataGridView2.Columns[3].Name = "DC4";
			DataGridView2.Columns[4].Name = "DC5";
			DataGridView2.Columns[5].Name = "DC6";
			DataGridView2.Columns[6].Name = "DC7";
			DataGridView2.Columns[7].Name = "DC8";
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			grpShowReport.Enabled = false;
			grpReport.Enabled = true;
			btnPrint.Focus();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grpReport.Enabled = false;
		grpShowReport.Enabled = true;
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		DataSet1 dataSet = new DataSet1();
		DataTable dataTable = new DataTable("IR");
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("DC1");
		dataTable2.Columns.Add("DC2");
		dataTable2.Columns.Add("DC3");
		dataTable2.Columns.Add("DC4");
		dataTable2.Columns.Add("DC5");
		dataTable2.Columns.Add("DC6");
		dataTable2.Columns.Add("DC7");
		dataTable2.Columns.Add("DC8");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView2.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["DC1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["DC8"].Value));
		}
		MemberElectionListReport memberElectionListReport = new MemberElectionListReport();
		frmCRShow frmCRShow2 = new frmCRShow();
		((ReportDocument)memberElectionListReport).SetDataSource(dataTable);
		((ReportDocument)memberElectionListReport).SetParameterValue("societyname", (object)Constant.societyname);
		((ReportDocument)memberElectionListReport).SetParameterValue("t1", (object)("Member List for Election As on " + mtxtDateFrom.Text));
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = memberElectionListReport;
		((Control)(object)MyProject.Forms.frmCRShow.CrystalReportViewer1).Refresh();
		MyProject.Forms.frmCRShow.ShowDialog();
	}

	public string Chdate(string vd)
	{
		vd = vd.Substring(3, 2) + "/" + vd.Substring(0, 2) + "/" + vd.Substring(6, 4);
		return vd;
	}
}
