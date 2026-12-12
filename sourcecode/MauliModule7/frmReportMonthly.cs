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
public class frmReportMonthly : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbGroup")]
	private ComboBox _cmbGroup;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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

	internal virtual ComboBox cmbGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbGroup_KeyDown;
			if (_cmbGroup != null)
			{
				_cmbGroup.KeyDown -= value2;
			}
			_cmbGroup = value;
			if (_cmbGroup != null)
			{
				_cmbGroup.KeyDown += value2;
			}
		}
	}

	internal virtual RadioButton rb5
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = rb5_KeyDown;
			EventHandler value3 = rb5_Click;
			if (_rb5 != null)
			{
				_rb5.KeyDown -= value2;
				_rb5.Click -= value3;
			}
			_rb5 = value;
			if (_rb5 != null)
			{
				_rb5.KeyDown += value2;
				_rb5.Click += value3;
			}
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
			EventHandler value3 = rb3_Click;
			if (_rb3 != null)
			{
				_rb3.KeyDown -= value2;
				_rb3.Click -= value3;
			}
			_rb3 = value;
			if (_rb3 != null)
			{
				_rb3.KeyDown += value2;
				_rb3.Click += value3;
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
			EventHandler value2 = rb2_Click;
			KeyEventHandler value3 = rb2_KeyDown;
			if (_rb2 != null)
			{
				_rb2.Click -= value2;
				_rb2.KeyDown -= value3;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.Click += value2;
				_rb2.KeyDown += value3;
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
			EventHandler value2 = rb1_Click;
			KeyEventHandler value3 = rb1_KeyDown;
			if (_rb1 != null)
			{
				_rb1.Click -= value2;
				_rb1.KeyDown -= value3;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.Click += value2;
				_rb1.KeyDown += value3;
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

	internal virtual RadioButton rb4
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = rb4_KeyDown;
			EventHandler value3 = rb4_Click;
			if (_rb4 != null)
			{
				_rb4.KeyDown -= value2;
				_rb4.Click -= value3;
			}
			_rb4 = value;
			if (_rb4 != null)
			{
				_rb4.KeyDown += value2;
				_rb4.Click += value3;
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

	internal virtual MaskedTextBox mtxtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtDate_KeyDown;
			EventHandler value3 = mtxtDate_Validated;
			EventHandler value4 = mtxtDate_GotFocus;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown -= value2;
				_mtxtDate.Validated -= value3;
				_mtxtDate.GotFocus -= value4;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown += value2;
				_mtxtDate.Validated += value3;
				_mtxtDate.GotFocus += value4;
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

	internal virtual DataGridView DataGridView4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView4 = value;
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
	public frmReportMonthly()
	{
		base.KeyDown += frmReportMonthly_KeyDown;
		base.Load += frmReportMonthly_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMonthly));
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.cmbGroup = new System.Windows.Forms.ComboBox();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.cmbGroup);
		this.GroupBox1.Controls.Add(this.rb5);
		this.GroupBox1.Controls.Add(this.rb3);
		this.GroupBox1.Controls.Add(this.rb2);
		this.GroupBox1.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(50, 14);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(217, 237);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Type";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(68, 135);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 28;
		this.rb4.TabStop = true;
		this.rb4.Text = "Liabilities";
		this.rb4.UseVisualStyleBackColor = true;
		this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbGroup;
		location = new System.Drawing.Point(6, 195);
		comboBox.Location = location;
		this.cmbGroup.Name = "cmbGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbGroup;
		size = new System.Drawing.Size(205, 21);
		comboBox2.Size = size;
		this.cmbGroup.TabIndex = 27;
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb5;
		location = new System.Drawing.Point(68, 172);
		radioButton3.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton4 = this.rb5;
		size = new System.Drawing.Size(67, 17);
		radioButton4.Size = size;
		this.rb5.TabIndex = 3;
		this.rb5.TabStop = true;
		this.rb5.Text = "Selected";
		this.rb5.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb3;
		location = new System.Drawing.Point(68, 99);
		radioButton5.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton6 = this.rb3;
		size = new System.Drawing.Size(56, 17);
		radioButton6.Size = size;
		this.rb3.TabIndex = 2;
		this.rb3.TabStop = true;
		this.rb3.Text = "Assets";
		this.rb3.UseVisualStyleBackColor = true;
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb2;
		location = new System.Drawing.Point(68, 63);
		radioButton7.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton8 = this.rb2;
		size = new System.Drawing.Size(81, 17);
		radioButton8.Size = size;
		this.rb2.TabIndex = 1;
		this.rb2.TabStop = true;
		this.rb2.Text = "Expenditure";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb1;
		location = new System.Drawing.Point(68, 30);
		radioButton9.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton10 = this.rb1;
		size = new System.Drawing.Size(60, 17);
		radioButton10.Size = size;
		this.rb1.TabIndex = 0;
		this.rb1.TabStop = true;
		this.rb1.Text = "Income";
		this.rb1.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 2;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(109, 321);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 29;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.mtxtDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(50, 264);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(217, 42);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 30;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "As On";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(73, 14);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 8;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox5 = this.grpVisible;
		location = new System.Drawing.Point(12, 64);
		groupBox5.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox6 = this.grpVisible;
		size = new System.Drawing.Size(23, 100);
		groupBox6.Size = size;
		this.grpVisible.TabIndex = 31;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView4;
		location = new System.Drawing.Point(5, 70);
		dataGridView3.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView4.TabIndex = 34;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		location = new System.Drawing.Point(6, 51);
		dataGridView5.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(10, 13);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 32;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView3;
		location = new System.Drawing.Point(6, 35);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 33;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(182, 323);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(26, 30);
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
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMonthly";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Monthly Report";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.ResumeLayout(false);
	}

	private void frmReportMonthly_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMonthly_Load(object sender, EventArgs e)
	{
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		rb1.Checked = true;
		cmbGroup.Visible = false;
		GetFillGroup();
		grpVisible.Visible = false;
	}

	public DataSet GetFillGroup()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocGroup order by GrpName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocGroup");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		cmbGroup.DataSource = dataTable;
		cmbGroup.DisplayMember = "GrpName";
		cmbGroup.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void rb1_Click(object sender, EventArgs e)
	{
		cmbGroup.Visible = false;
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		cmbGroup.Visible = false;
	}

	private void rb3_Click(object sender, EventArgs e)
	{
		cmbGroup.Visible = false;
	}

	private void rb4_Click(object sender, EventArgs e)
	{
		cmbGroup.Visible = false;
	}

	private void rb5_Click(object sender, EventArgs e)
	{
		cmbGroup.Visible = true;
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void mtxtDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDate.Text.ToString()))
		{
			mtxtDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
		{
			mtxtDate.Focus();
		}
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
		dataTable2.Columns.Add("C9");
		dataTable2.Columns.Add("C10");
		dataTable2.Columns.Add("C11");
		dataTable2.Columns.Add("C12");
		dataTable2.Columns.Add("C13");
		dataTable2.Columns.Add("C14");
		dataTable2.Columns.Add("C15");
		dataTable2.Columns.Add("C16");
		dataTable2.Columns.Add("C17");
		dataTable2.Columns.Add("C18");
		dataTable2.Columns.Add("C19");
		dataTable2.Columns.Add("C20");
		dataTable2.Columns.Add("C21");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView4.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportMonthlyReport();
		string text = default(string);
		if (rb1.Checked)
		{
			text = "Monthly Income Report upto " + mtxtDate.Text;
		}
		if (rb2.Checked)
		{
			text = "Monthly Expenditure Report upto " + mtxtDate.Text;
		}
		if (rb3.Checked)
		{
			text = "Monthly Assets Report upto " + mtxtDate.Text;
		}
		if (rb4.Checked)
		{
			text = "Monthly Liabilities Report upto " + mtxtDate.Text;
		}
		string text2 = cmbGroup.Text;
		if (rb5.Checked)
		{
			text = "Monthly " + text2.Trim() + " Report upto " + mtxtDate.Text;
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("H1", (object)"Opening");
		val.SetParameterValue("H2", (object)DataGridView4.Columns[5].HeaderText);
		val.SetParameterValue("H3", (object)DataGridView4.Columns[6].HeaderText);
		val.SetParameterValue("H4", (object)DataGridView4.Columns[7].HeaderText);
		val.SetParameterValue("H5", (object)DataGridView4.Columns[8].HeaderText);
		val.SetParameterValue("H6", (object)DataGridView4.Columns[9].HeaderText);
		val.SetParameterValue("H7", (object)DataGridView4.Columns[10].HeaderText);
		val.SetParameterValue("H8", (object)DataGridView4.Columns[11].HeaderText);
		val.SetParameterValue("H9", (object)DataGridView4.Columns[12].HeaderText);
		val.SetParameterValue("H10", (object)DataGridView4.Columns[13].HeaderText);
		val.SetParameterValue("H11", (object)DataGridView4.Columns[14].HeaderText);
		val.SetParameterValue("H12", (object)DataGridView4.Columns[15].HeaderText);
		val.SetParameterValue("H13", (object)DataGridView4.Columns[16].HeaderText);
		val.SetParameterValue("H14", (object)"Total");
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		Close();
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeto = mtxtDate.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		DataGridView2.DataSource = null;
		DataGridView3.DataSource = null;
		DataGridView3.ColumnCount = 0;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocCashBook");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocCashBook.ledgerIndex, Month([Tran_Date]) AS Expr1, Sum([Amount_Debit]-[Amount_Credit]) AS Expr2 FROM SocCashBook WHERE (((SocCashBook.NarrationYN)<>'S' And (SocCashBook.NarrationYN)<>'O') AND ((SocCashBook.Tran_Date)<=#" + Constant.dateRangeto + "#)) GROUP BY SocCashBook.ledgerIndex, Month([Tran_Date])", selectConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		DataTable dataTable2 = new DataTable("SocGroup");
		if (rb1.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM (SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocGroup.GrpMainId) = 3)) ORDER BY SocGroup.GrpName, SocAccount.AccCode", selectConnection);
		}
		if (rb2.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM (SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocGroup.GrpMainId) = 4)) ORDER BY SocGroup.GrpName, SocAccount.AccCode", selectConnection);
		}
		if (rb3.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM (SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocGroup.GrpMainId) = 1)) ORDER BY SocGroup.GrpName, SocAccount.AccCode", selectConnection);
		}
		if (rb4.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM (SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocGroup.GrpMainId) = 2)) ORDER BY SocGroup.GrpName, SocAccount.AccCode", selectConnection);
		}
		if (rb5.Checked)
		{
			oleDbDataAdapter2 = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM (SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocGroup.SocGroupId) = ", cmbGroup.SelectedValue), (object)")) ORDER BY SocGroup.GrpName, SocAccount.AccCode")), selectConnection);
		}
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.Columns.Add("", "Total");
		DataGridView4.ReadOnly = true;
		DataGridView4.RowCount = 1;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.ColumnCount = 21;
		DataGridView4.Columns[0].Name = "C1";
		DataGridView4.Columns[1].Name = "C2";
		DataGridView4.Columns[2].Name = "C3";
		DataGridView4.Columns[3].Name = "C4";
		DataGridView4.Columns[4].Name = "C5";
		DataGridView4.Columns[5].Name = "C6";
		DataGridView4.Columns[6].Name = "C7";
		DataGridView4.Columns[7].Name = "C8";
		DataGridView4.Columns[8].Name = "C9";
		DataGridView4.Columns[9].Name = "C10";
		DataGridView4.Columns[10].Name = "C11";
		DataGridView4.Columns[11].Name = "C12";
		DataGridView4.Columns[12].Name = "C13";
		DataGridView4.Columns[13].Name = "C14";
		DataGridView4.Columns[14].Name = "C15";
		DataGridView4.Columns[15].Name = "C16";
		DataGridView4.Columns[16].Name = "C17";
		DataGridView4.Columns[17].Name = "C18";
		DataGridView4.Columns[18].Name = "C19";
		DataGridView4.Columns[19].Name = "C20";
		DataGridView4.Columns[20].Name = "C21";
		DataGridView4.Columns[0].HeaderText = "";
		DataGridView4.Columns[1].HeaderText = "";
		DataGridView4.Columns[2].HeaderText = "";
		DataGridView4.Columns[3].HeaderText = "";
		DataGridView4.Columns[4].HeaderText = "";
		DataGridView4.Columns[5].HeaderText = "";
		DataGridView4.Columns[6].HeaderText = "";
		DataGridView4.Columns[7].HeaderText = "";
		DataGridView4.Columns[8].HeaderText = "";
		DataGridView4.Columns[9].HeaderText = "";
		DataGridView4.Columns[10].HeaderText = "";
		DataGridView4.Columns[11].HeaderText = "";
		DataGridView4.Columns[12].HeaderText = "";
		DataGridView4.Columns[13].HeaderText = "";
		DataGridView4.Columns[14].HeaderText = "";
		DataGridView4.Columns[15].HeaderText = "";
		DataGridView4.Columns[16].HeaderText = "";
		DataGridView4.Columns[17].HeaderText = "";
		DataGridView4.Columns[18].HeaderText = "";
		DataGridView4.Columns[19].HeaderText = "";
		DataGridView4.Columns[20].HeaderText = "";
		checked
		{
			int num = DataGridView3.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView3.Rows[num2].Cells[7].Value = "0";
				num2++;
			}
			int num5 = DataGridView3.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[6].Value)))
				{
					DataGridView3.Rows[num6].Cells[6].Value = 0;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[6].Value)) != 0.0)
				{
					DataGridView3.Rows[num6].Cells[7].Value = "1";
				}
				int num8 = DataGridView2.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num6].Cells[3].Value, DataGridView2.Rows[num9].Cells[0].Value, false))
					{
						DataGridView3.Rows[num6].Cells[7].Value = "1";
					}
					num9++;
				}
				num6++;
			}
			int num11 = 0;
			int num12 = 0;
			int num13 = DataGridView3.RowCount - 1;
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				int num4 = num13;
				if (num15 > num4)
				{
					break;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[7].Value)) == 1.0)
				{
					DataGridView4.Rows.Add();
					DataGridView4.Rows[num11].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[1].Value);
					DataGridView4.Rows[num11].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[2].Value);
					DataGridView4.Rows[num11].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[4].Value);
					DataGridView4.Rows[num11].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[5].Value);
					DataGridView4.Rows[num11].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[6].Value);
					DataGridView4.Rows[num11].Cells[17].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num14].Cells[6].Value));
					int num16 = DataGridView2.RowCount - 1;
					int num17 = 0;
					while (true)
					{
						int num18 = num17;
						num4 = num16;
						if (num18 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num14].Cells[3].Value, DataGridView2.Rows[num17].Cells[0].Value, false))
						{
							num12 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num17].Cells[1].Value)) + 4.0);
							DataGridView4.Rows[num11].Cells[num12].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num11].Cells[num12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num17].Cells[2].Value)), 2);
							DataGridView4.Columns[num12].HeaderText = DateAndTime.MonthName((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num17].Cells[1].Value))), false);
							DataGridView4.Rows[num11].Cells[17].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num11].Cells[17].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num17].Cells[2].Value)), 2);
						}
						num17++;
					}
					num11++;
				}
				num14++;
			}
			DataSet result = default(DataSet);
			return result;
		}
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
			mtxtDate.Focus();
		}
	}

	private void rb2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void rb3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void rb4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void rb5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbGroup.Focus();
		}
	}

	private void cmbGroup_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}
}
