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
public class frmReportSchedule : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("cmbPrevBal")]
	private ComboBox _cmbPrevBal;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbGroup")]
	private ComboBox _cmbGroup;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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
			KeyEventHandler value2 = cmbPrevBal_KeyDown;
			if (_cmbPrevBal != null)
			{
				_cmbPrevBal.KeyDown -= value2;
			}
			_cmbPrevBal = value;
			if (_cmbPrevBal != null)
			{
				_cmbPrevBal.KeyDown += value2;
			}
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
			KeyEventHandler value2 = rb2_KeyDown;
			EventHandler value3 = rb2_Click;
			if (_rb2 != null)
			{
				_rb2.KeyDown -= value2;
				_rb2.Click -= value3;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.KeyDown += value2;
				_rb2.Click += value3;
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
			EventHandler value2 = rb1_CheckedChanged;
			KeyEventHandler value3 = rb1_KeyDown;
			EventHandler value4 = rb1_Click;
			if (_rb1 != null)
			{
				_rb1.CheckedChanged -= value2;
				_rb1.KeyDown -= value3;
				_rb1.Click -= value4;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.CheckedChanged += value2;
				_rb1.KeyDown += value3;
				_rb1.Click += value4;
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

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual ComboBox cmbZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbZero_KeyDown;
			if (_cmbZero != null)
			{
				_cmbZero.KeyDown -= value2;
			}
			_cmbZero = value;
			if (_cmbZero != null)
			{
				_cmbZero.KeyDown += value2;
			}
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
	public frmReportSchedule()
	{
		base.KeyDown += frmReportSchedule_KeyDown;
		base.Load += frmReportSchedule_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportSchedule));
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.cmbPrevBal = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbGroup = new System.Windows.Forms.ComboBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.Label1 = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox2.Controls.Add(this.mtxtDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(50, 266);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(217, 42);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 7;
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
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(109, 315);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 9;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(18, 21);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 22;
		this.cmbPrevBal.FormattingEnabled = true;
		this.cmbPrevBal.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbPrevBal;
		location = new System.Drawing.Point(171, 220);
		comboBox.Location = location;
		this.cmbPrevBal.Name = "cmbPrevBal";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPrevBal;
		size = new System.Drawing.Size(83, 21);
		comboBox2.Size = size;
		this.cmbPrevBal.TabIndex = 5;
		this.cmbPrevBal.Text = "Yes";
		this.GroupBox1.Controls.Add(this.cmbGroup);
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.rb3);
		this.GroupBox1.Controls.Add(this.rb2);
		this.GroupBox1.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(74, 12);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(169, 197);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Type";
		this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbGroup;
		location = new System.Drawing.Point(6, 157);
		comboBox3.Location = location;
		this.cmbGroup.Name = "cmbGroup";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbGroup;
		size = new System.Drawing.Size(159, 21);
		comboBox4.Size = size;
		this.cmbGroup.TabIndex = 27;
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(37, 134);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 3;
		this.rb4.TabStop = true;
		this.rb4.Text = "Selected";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb3;
		location = new System.Drawing.Point(37, 99);
		radioButton3.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton4 = this.rb3;
		size = new System.Drawing.Size(95, 17);
		radioButton4.Size = size;
		this.rb3.TabIndex = 2;
		this.rb3.TabStop = true;
		this.rb3.Text = "Balance Sheet";
		this.rb3.UseVisualStyleBackColor = true;
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb2;
		location = new System.Drawing.Point(37, 63);
		radioButton5.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton6 = this.rb2;
		size = new System.Drawing.Size(128, 17);
		radioButton6.Size = size;
		this.rb2.TabIndex = 1;
		this.rb2.TabStop = true;
		this.rb2.Text = "Income && Expenditure";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb1;
		location = new System.Drawing.Point(37, 30);
		radioButton7.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton8 = this.rb1;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.rb1.TabIndex = 0;
		this.rb1.TabStop = true;
		this.rb1.Text = "All";
		this.rb1.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(62, 223);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(103, 13);
		label2.Size = size;
		this.Label1.TabIndex = 25;
		this.Label1.Text = "Show Previous Year";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(18, 37);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 26;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(18, 54);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 27;
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox5 = this.grpVisible;
		location = new System.Drawing.Point(12, 42);
		groupBox5.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox6 = this.grpVisible;
		size = new System.Drawing.Size(36, 100);
		groupBox6.Size = size;
		this.grpVisible.TabIndex = 28;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox3";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(85, 247);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(80, 13);
		label4.Size = size;
		this.Label3.TabIndex = 30;
		this.Label3.Text = "Show Zero Bal.";
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbZero;
		location = new System.Drawing.Point(170, 243);
		comboBox5.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbZero;
		size = new System.Drawing.Size(84, 21);
		comboBox6.Size = size;
		this.cmbZero.TabIndex = 6;
		this.cmbZero.Text = "No";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(182, 316);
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
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.cmbZero);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.cmbPrevBal);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportSchedule";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Schedule Print";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportSchedule_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportSchedule_Load(object sender, EventArgs e)
	{
		rb1.Checked = true;
		cmbGroup.Visible = false;
		GetFillGroup();
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
		grpVisible.Visible = false;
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView2.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportSchedule();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("TitleLine1", (object)"Schedule as on ");
		val.SetParameterValue("PeriodDateTo", (object)mtxtDate.Text.Substring(0, 10));
		val.SetParameterValue("PPrevYear", (object)cmbPrevBal.Text);
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		rb1.Checked = true;
		cmbGroup.Visible = false;
		GetFillGroup();
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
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

	public DataSet GetFillGrid()
	{
		DataGridView1.DataSource = null;
		DataGridView1.ColumnCount = 0;
		Constant.dateRangeto = mtxtDate.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocGroup");
		if (rb1.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocAccount.AccCode, SocAccount.Op_Bal, SocAccount.Pr_Bal, SocAccount.AccName FROM ((SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId ORDER BY SocGroup.GrpMainId, SocGroup.GrpName, SocMember.MemCode, SocAccount.AccCode", oleDbConnection);
		}
		if (rb2.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocAccount.AccCode, SocAccount.Op_Bal, SocAccount.Pr_Bal, SocAccount.AccName FROM ((SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocGroup.GrpMainId) = 3 Or (SocGroup.GrpMainId) = 4))ORDER BY SocGroup.GrpMainId, SocGroup.GrpName, SocMember.MemCode, SocAccount.AccCode", oleDbConnection);
		}
		if (rb3.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocAccount.AccCode, SocAccount.Op_Bal, SocAccount.Pr_Bal, SocAccount.AccName FROM ((SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocGroup.GrpMainId) = 1 Or (SocGroup.GrpMainId) = 2)) ORDER BY SocGroup.GrpMainId, SocGroup.GrpName, SocMember.MemCode, SocAccount.AccCode", oleDbConnection);
		}
		if (rb4.Checked)
		{
			oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT SocGroup.GrpMainId, SocGroup.SocGroupId, SocGroup.GrpName, SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocAccount.AccCode, SocAccount.Op_Bal, SocAccount.Pr_Bal, SocAccount.AccName FROM ((SocGroup INNER JOIN SocAccountMain ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocGroup.SocGroupId) = ", cmbGroup.SelectedValue), (object)")) ORDER BY SocGroup.GrpMainId, SocGroup.GrpName, SocMember.MemCode, SocAccount.AccCode")), oleDbConnection);
		}
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(SocTran.SocTranDate <= #" + Constant.dateRangeto + "#  AND SocTran.SocTranType <> 'OPBR')GROUP BY SocTran.SocAccountMainId ORDER BY SocTran.SocAccountMainId", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView1.Columns.Add("Tran", "Tran");
		DataGridView1.Columns.Add("Closing", "Closing");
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
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value)))
				{
					DataGridView1.Rows[num2].Cells[7].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value)))
				{
					DataGridView1.Rows[num2].Cells[8].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value)))
				{
					DataGridView1.Rows[num2].Cells[10].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value)))
				{
					DataGridView1.Rows[num2].Cells[11].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value)))
				{
					DataGridView1.Rows[num2].Cells[13].Value = 0;
				}
				DataGridView1.Rows[num2].Cells[14].Value = Operators.AddObject(Operators.AddObject(DataGridView1.Rows[num2].Cells[7].Value, DataGridView1.Rows[num2].Cells[8].Value), DataGridView1.Rows[num2].Cells[10].Value);
				int num5 = DataGridView3.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[3].Value, DataGridView3.Rows[num6].Cells[0].Value, false))
					{
						DataGridView1.Rows[num2].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num6].Cells[1].Value);
						DataGridView1.Rows[num2].Cells[14].Value = Operators.AddObject(Operators.AddObject(Operators.AddObject(DataGridView1.Rows[num2].Cells[13].Value, DataGridView1.Rows[num2].Cells[7].Value), DataGridView1.Rows[num2].Cells[8].Value), DataGridView1.Rows[num2].Cells[10].Value);
					}
					num6++;
				}
				num2++;
			}
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			DataGridView2.ColumnCount = 15;
			DataGridView2.RowCount = 0;
			int num8 = 0;
			int num9 = DataGridView1.RowCount - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num4 = num9;
				if (num11 > num4)
				{
					break;
				}
				if (Operators.CompareString(cmbZero.Text, "No", false) == 0)
				{
					if (Operators.CompareString(cmbPrevBal.Text, "No", false) == 0)
					{
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value)) != 0.0)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num8].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)1, false))
							{
								DataGridView2.Rows[num8].Cells[7].Value = "Assets";
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false))
							{
								DataGridView2.Rows[num8].Cells[7].Value = "Liabilities";
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))
							{
								DataGridView2.Rows[num8].Cells[7].Value = "Income";
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)4, false))
							{
								DataGridView2.Rows[num8].Cells[7].Value = "Expenditure";
							}
							DataGridView2.Rows[num8].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[1].Value);
							DataGridView2.Rows[num8].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[4].Value, (object)1, false))
							{
								DataGridView2.Rows[num8].Cells[3].Value = DataGridView1.Rows[num10].Cells[9].Value.ToString();
								DataGridView2.Rows[num8].Cells[4].Value = DataGridView1.Rows[num10].Cells[12].Value.ToString();
								if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)4, false))))
								{
									DataGridView2.Rows[num8].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[11].Value);
								}
								else
								{
									DataGridView2.Rows[num8].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[10].Value);
								}
							}
							else
							{
								DataGridView2.Rows[num8].Cells[3].Value = DataGridView1.Rows[num10].Cells[5].Value.ToString();
								DataGridView2.Rows[num8].Cells[4].Value = DataGridView1.Rows[num10].Cells[6].Value.ToString();
								if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))))
								{
									DataGridView2.Rows[num8].Cells[5].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[num10].Cells[7].Value, DataGridView1.Rows[num10].Cells[8].Value));
								}
								else
								{
									DataGridView2.Rows[num8].Cells[5].Value = Operators.AddObject(DataGridView1.Rows[num10].Cells[7].Value, DataGridView1.Rows[num10].Cells[8].Value);
								}
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[4].Value, (object)1, false))
							{
								DataGridView2.Rows[num8].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value);
							}
							else if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))))
							{
								DataGridView2.Rows[num8].Cells[6].Value = Operators.NegateObject(DataGridView1.Rows[num10].Cells[14].Value);
							}
							else
							{
								DataGridView2.Rows[num8].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value);
							}
							num8++;
						}
					}
					else if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[11].Value)) != 0.0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value)) != 0.0))
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[num8].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)1, false))
						{
							DataGridView2.Rows[num8].Cells[7].Value = "Assets";
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false))
						{
							DataGridView2.Rows[num8].Cells[7].Value = "Liabilities";
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))
						{
							DataGridView2.Rows[num8].Cells[7].Value = "Income";
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)4, false))
						{
							DataGridView2.Rows[num8].Cells[7].Value = "Expenditure";
						}
						DataGridView2.Rows[num8].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[1].Value);
						DataGridView2.Rows[num8].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[4].Value, (object)1, false))
						{
							DataGridView2.Rows[num8].Cells[3].Value = DataGridView1.Rows[num10].Cells[9].Value.ToString();
							DataGridView2.Rows[num8].Cells[4].Value = DataGridView1.Rows[num10].Cells[12].Value.ToString();
							if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)4, false))))
							{
								DataGridView2.Rows[num8].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[11].Value);
							}
							else
							{
								DataGridView2.Rows[num8].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[10].Value);
							}
						}
						else
						{
							DataGridView2.Rows[num8].Cells[3].Value = DataGridView1.Rows[num10].Cells[5].Value.ToString();
							DataGridView2.Rows[num8].Cells[4].Value = DataGridView1.Rows[num10].Cells[6].Value.ToString();
							if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))))
							{
								DataGridView2.Rows[num8].Cells[5].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[num10].Cells[7].Value, DataGridView1.Rows[num10].Cells[8].Value));
							}
							else
							{
								DataGridView2.Rows[num8].Cells[5].Value = Operators.AddObject(DataGridView1.Rows[num10].Cells[7].Value, DataGridView1.Rows[num10].Cells[8].Value);
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[4].Value, (object)1, false))
						{
							DataGridView2.Rows[num8].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value);
						}
						else if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))))
						{
							DataGridView2.Rows[num8].Cells[6].Value = Operators.NegateObject(DataGridView1.Rows[num10].Cells[14].Value);
						}
						else
						{
							DataGridView2.Rows[num8].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value);
						}
						num8++;
					}
				}
				else
				{
					DataGridView2.Rows.Add();
					DataGridView2.Rows[num10].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[0].Value);
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)1, false))
					{
						DataGridView2.Rows[num10].Cells[7].Value = "Assets";
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false))
					{
						DataGridView2.Rows[num10].Cells[7].Value = "Liabilities";
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))
					{
						DataGridView2.Rows[num10].Cells[7].Value = "Income";
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)4, false))
					{
						DataGridView2.Rows[num10].Cells[7].Value = "Expenditure";
					}
					DataGridView2.Rows[num10].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[1].Value);
					DataGridView2.Rows[num10].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[2].Value);
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[4].Value, (object)1, false))
					{
						DataGridView2.Rows[num10].Cells[3].Value = DataGridView1.Rows[num10].Cells[9].Value.ToString();
						DataGridView2.Rows[num10].Cells[4].Value = DataGridView1.Rows[num10].Cells[12].Value.ToString();
						if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)4, false))))
						{
							DataGridView2.Rows[num10].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[11].Value);
						}
						else
						{
							DataGridView2.Rows[num10].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[10].Value);
						}
					}
					else
					{
						DataGridView2.Rows[num10].Cells[3].Value = DataGridView1.Rows[num10].Cells[5].Value.ToString();
						DataGridView2.Rows[num10].Cells[4].Value = DataGridView1.Rows[num10].Cells[6].Value.ToString();
						if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))))
						{
							DataGridView2.Rows[num10].Cells[5].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[num10].Cells[7].Value, DataGridView1.Rows[num10].Cells[8].Value));
						}
						else
						{
							DataGridView2.Rows[num10].Cells[5].Value = Operators.AddObject(DataGridView1.Rows[num10].Cells[7].Value, DataGridView1.Rows[num10].Cells[8].Value);
						}
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num10].Cells[4].Value, (object)1, false))
					{
						DataGridView2.Rows[num10].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value);
					}
					else if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)2, false), Operators.CompareObjectEqual(DataGridView1.Rows[num10].Cells[0].Value, (object)3, false))))
					{
						DataGridView2.Rows[num10].Cells[6].Value = Operators.NegateObject(DataGridView1.Rows[num10].Cells[14].Value);
					}
					else
					{
						DataGridView2.Rows[num10].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num10].Cells[14].Value);
					}
				}
				num10++;
			}
			DataGridView2.Columns[0].Name = "C1";
			DataGridView2.Columns[1].Name = "C2";
			DataGridView2.Columns[2].Name = "C3";
			DataGridView2.Columns[3].Name = "C4";
			DataGridView2.Columns[4].Name = "C5";
			DataGridView2.Columns[5].Name = "C6";
			DataGridView2.Columns[6].Name = "C7";
			DataGridView2.Columns[7].Name = "C8";
			DataGridView2.Columns[8].Name = "C9";
			DataGridView2.Columns[9].Name = "C10";
			DataGridView2.Columns[10].Name = "C11";
			DataGridView2.Columns[11].Name = "C12";
			DataGridView2.Columns[12].Name = "C13";
			DataSet result = default(DataSet);
			return result;
		}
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
			cmbPrevBal.Focus();
		}
	}

	private void rb2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbPrevBal.Focus();
		}
	}

	private void rb3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbPrevBal.Focus();
		}
	}

	private void rb4_KeyDown(object sender, KeyEventArgs e)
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
			cmbPrevBal.Focus();
		}
	}

	private void cmbPrevBal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbZero.Focus();
		}
	}

	private void cmbZero_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void rb1_CheckedChanged(object sender, EventArgs e)
	{
	}
}
