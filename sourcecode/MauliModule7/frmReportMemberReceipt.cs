using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportMemberReceipt : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GrpHide")]
	private GroupBox _GrpHide;

	[AccessedThroughProperty("lblMemForm")]
	private Label _lblMemForm;

	[AccessedThroughProperty("lblMemTo")]
	private Label _lblMemTo;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("CheckBox5")]
	private CheckBox _CheckBox5;

	[AccessedThroughProperty("CheckBox4")]
	private CheckBox _CheckBox4;

	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("mtxtFDateTo")]
	private MaskedTextBox _mtxtFDateTo;

	[AccessedThroughProperty("mtxtFDateFrom")]
	private MaskedTextBox _mtxtFDateFrom;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	internal virtual GroupBox GrpHide
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpHide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpHide = value;
		}
	}

	internal virtual Label lblMemForm
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemForm = value;
		}
	}

	internal virtual Label lblMemTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemTo = value;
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
			EventHandler value2 = rb4_Click;
			if (_rb4 != null)
			{
				_rb4.Click -= value2;
			}
			_rb4 = value;
			if (_rb4 != null)
			{
				_rb4.Click += value2;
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
			EventHandler value2 = rb3_Click;
			if (_rb3 != null)
			{
				_rb3.Click -= value2;
			}
			_rb3 = value;
			if (_rb3 != null)
			{
				_rb3.Click += value2;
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

	internal virtual CheckBox CheckBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox5_CheckedChanged;
			if (_CheckBox5 != null)
			{
				_CheckBox5.CheckedChanged -= value2;
			}
			_CheckBox5 = value;
			if (_CheckBox5 != null)
			{
				_CheckBox5.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox CheckBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox4_CheckedChanged;
			if (_CheckBox4 != null)
			{
				_CheckBox4.CheckedChanged -= value2;
			}
			_CheckBox4 = value;
			if (_CheckBox4 != null)
			{
				_CheckBox4.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox CheckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox3_CheckedChanged;
			if (_CheckBox3 != null)
			{
				_CheckBox3.CheckedChanged -= value2;
			}
			_CheckBox3 = value;
			if (_CheckBox3 != null)
			{
				_CheckBox3.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox2_CheckedChanged;
			if (_CheckBox2 != null)
			{
				_CheckBox2.CheckedChanged -= value2;
			}
			_CheckBox2 = value;
			if (_CheckBox2 != null)
			{
				_CheckBox2.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged -= value2;
			}
			_CheckBox1 = value;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged += value2;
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

	internal virtual MaskedTextBox mtxtFDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtFDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtFDateTo = value;
		}
	}

	internal virtual MaskedTextBox mtxtFDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtFDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtFDateFrom = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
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
			_rb2 = value;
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
			_rb1 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportMemberReceipt()
	{
		base.Load += frmReportMemberReceipt_Load;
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
		this.GrpHide = new System.Windows.Forms.GroupBox();
		this.mtxtFDateTo = new System.Windows.Forms.MaskedTextBox();
		this.lblMemForm = new System.Windows.Forms.Label();
		this.mtxtFDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.lblMemTo = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.CheckBox5 = new System.Windows.Forms.CheckBox();
		this.CheckBox4 = new System.Windows.Forms.CheckBox();
		this.CheckBox3 = new System.Windows.Forms.CheckBox();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.GrpHide.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.GrpHide.Controls.Add(this.mtxtFDateTo);
		this.GrpHide.Controls.Add(this.lblMemForm);
		this.GrpHide.Controls.Add(this.mtxtFDateFrom);
		this.GrpHide.Controls.Add(this.lblMemTo);
		this.GrpHide.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox grpHide = this.GrpHide;
		System.Drawing.Point location = new System.Drawing.Point(39, 381);
		grpHide.Location = location;
		this.GrpHide.Name = "GrpHide";
		System.Windows.Forms.GroupBox grpHide2 = this.GrpHide;
		System.Drawing.Size size = new System.Drawing.Size(175, 95);
		grpHide2.Size = size;
		this.GrpHide.TabIndex = 15;
		this.GrpHide.TabStop = false;
		this.GrpHide.Text = "GroupBox3";
		this.mtxtFDateTo.Culture = new System.Globalization.CultureInfo("en-US");
		this.mtxtFDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtFDateTo;
		location = new System.Drawing.Point(79, 37);
		maskedTextBox.Location = location;
		this.mtxtFDateTo.Mask = "00/00/0000";
		this.mtxtFDateTo.Name = "mtxtFDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtFDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtFDateTo.TabIndex = 18;
		this.mtxtFDateTo.ValidatingType = typeof(System.DateTime);
		this.lblMemForm.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMemForm;
		location = new System.Drawing.Point(143, 74);
		label.Location = location;
		this.lblMemForm.Name = "lblMemForm";
		System.Windows.Forms.Label label2 = this.lblMemForm;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblMemForm.TabIndex = 2;
		this.lblMemForm.Text = "0";
		this.mtxtFDateFrom.Culture = new System.Globalization.CultureInfo("en-US");
		this.mtxtFDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtFDateFrom;
		location = new System.Drawing.Point(79, 9);
		maskedTextBox3.Location = location;
		this.mtxtFDateFrom.Mask = "00/00/0000";
		this.mtxtFDateFrom.Name = "mtxtFDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtFDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtFDateFrom.TabIndex = 17;
		this.mtxtFDateFrom.ValidatingType = typeof(System.DateTime);
		this.lblMemTo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMemTo;
		location = new System.Drawing.Point(92, 71);
		label3.Location = location;
		this.lblMemTo.Name = "lblMemTo";
		System.Windows.Forms.Label label4 = this.lblMemTo;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblMemTo.TabIndex = 3;
		this.lblMemTo.Text = "0";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		location = new System.Drawing.Point(9, 19);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(57, 65);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 9;
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(539, 312);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(94, 64);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 14;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Member Type";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb4;
		location = new System.Drawing.Point(14, 40);
		radioButton.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton2 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb4.TabIndex = 1;
		this.rb4.TabStop = true;
		this.rb4.Text = "Selected";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb3;
		location = new System.Drawing.Point(14, 17);
		radioButton3.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton4 = this.rb3;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rb3.TabIndex = 0;
		this.rb3.TabStop = true;
		this.rb3.Text = "All";
		this.rb3.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.CheckBox5);
		this.GroupBox2.Controls.Add(this.CheckBox4);
		this.GroupBox2.Controls.Add(this.CheckBox3);
		this.GroupBox2.Controls.Add(this.CheckBox2);
		this.GroupBox2.Controls.Add(this.CheckBox1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(539, 59);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(99, 155);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 13;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Display Fields";
		this.CheckBox5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox5;
		location = new System.Drawing.Point(13, 111);
		checkBox.Location = location;
		this.CheckBox5.Name = "CheckBox5";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox5;
		size = new System.Drawing.Size(110, 17);
		checkBox2.Size = size;
		this.CheckBox5.TabIndex = 4;
		this.CheckBox5.Text = "Mem Addnl Name";
		this.CheckBox5.UseVisualStyleBackColor = true;
		this.CheckBox4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox4;
		location = new System.Drawing.Point(13, 88);
		checkBox3.Location = location;
		this.CheckBox4.Name = "CheckBox4";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox4;
		size = new System.Drawing.Size(60, 17);
		checkBox4.Size = size;
		this.CheckBox4.TabIndex = 3;
		this.CheckBox4.Text = "Flat No";
		this.CheckBox4.UseVisualStyleBackColor = true;
		this.CheckBox3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox3;
		location = new System.Drawing.Point(13, 65);
		checkBox5.Location = location;
		this.CheckBox3.Name = "CheckBox3";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox3;
		size = new System.Drawing.Size(70, 17);
		checkBox6.Size = size;
		this.CheckBox3.TabIndex = 2;
		this.CheckBox3.Text = "Flat Type";
		this.CheckBox3.UseVisualStyleBackColor = true;
		this.CheckBox2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox2;
		location = new System.Drawing.Point(13, 42);
		checkBox7.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox2;
		size = new System.Drawing.Size(82, 17);
		checkBox8.Size = size;
		this.CheckBox2.TabIndex = 1;
		this.CheckBox2.Text = "Wing Name";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.CheckBox1;
		location = new System.Drawing.Point(13, 19);
		checkBox9.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox10 = this.CheckBox1;
		size = new System.Drawing.Size(78, 17);
		checkBox10.Size = size;
		this.CheckBox1.TabIndex = 0;
		this.CheckBox1.Text = "Bldg Name";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(23, 24);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(510, 329);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 11;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(571, 440);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(63, 36);
		button2.Size = size;
		this.btnPrint.TabIndex = 12;
		this.btnPrint.Text = "Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.rb2);
		this.GroupBox3.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(540, 220);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(86, 86);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 16;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "GroupBox3";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb2;
		location = new System.Drawing.Point(16, 50);
		radioButton5.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton6 = this.rb2;
		size = new System.Drawing.Size(55, 17);
		radioButton6.Size = size;
		this.rb2.TabIndex = 1;
		this.rb2.TabStop = true;
		this.rb2.Text = "Period";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb1;
		location = new System.Drawing.Point(16, 27);
		radioButton7.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton8 = this.rb1;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.rb1.TabIndex = 0;
		this.rb1.TabStop = true;
		this.rb1.Text = "All";
		this.rb1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(653, 506);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GrpHide);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnPrint);
		this.Name = "frmReportMemberReceipt";
		this.Text = "frmReportMemberReceipt";
		this.GrpHide.ResumeLayout(false);
		this.GrpHide.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmReportMemberReceipt_Load(object sender, EventArgs e)
	{
		GrpHide.Visible = false;
		GetFillGrid1();
		GetFillGrid();
		rb3.Checked = true;
		rb4.Checked = false;
		CheckBox5.Checked = true;
		CheckBox5.Checked = false;
	}

	public string CheckField()
	{
		if (CheckBox1.Checked)
		{
			DataGridView1.Columns[1].Visible = true;
		}
		else
		{
			DataGridView1.Columns[1].Visible = false;
		}
		if (CheckBox2.Checked)
		{
			DataGridView1.Columns[2].Visible = true;
		}
		else
		{
			DataGridView1.Columns[2].Visible = false;
		}
		if (CheckBox3.Checked)
		{
			DataGridView1.Columns[3].Visible = true;
		}
		else
		{
			DataGridView1.Columns[3].Visible = false;
		}
		if (CheckBox4.Checked)
		{
			DataGridView1.Columns[4].Visible = true;
		}
		else
		{
			DataGridView1.Columns[4].Visible = false;
		}
		if (CheckBox5.Checked)
		{
			DataGridView1.Columns[6].Visible = true;
			DataGridView1.Columns[7].Visible = true;
			DataGridView1.Columns[8].Visible = true;
		}
		else
		{
			DataGridView1.Columns[6].Visible = false;
			DataGridView1.Columns[7].Visible = false;
			DataGridView1.Columns[8].Visible = false;
		}
		string result = default(string);
		return result;
	}

	public DataSet GetFillGrid()
	{
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.ColumnCount = 14;
		DataGridView1.RowCount = DataGridView2.RowCount;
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
				DataGridView1.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value);
				DataGridView1.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[1].Value);
				DataGridView1.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[2].Value);
				DataGridView1.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[3].Value);
				DataGridView1.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[4].Value);
				DataGridView1.Rows[num2].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[5].Value);
				DataGridView1.Rows[num2].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[6].Value);
				DataGridView1.Rows[num2].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[7].Value);
				DataGridView1.Rows[num2].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[8].Value);
				DataGridView1.Rows[num2].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[9].Value);
				DataGridView1.Rows[num2].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[10].Value);
				DataGridView1.Rows[num2].Cells[11].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
				if (Operators.ConditionalCompareObjectGreater(DataGridView1.Rows[num2].Cells[11].Value, (object)0, false))
				{
					DataGridView1.Rows[num2].Cells[12].Value = Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value);
					DataGridView1.Rows[num2].Cells[13].Value = "";
				}
				else
				{
					DataGridView1.Rows[num2].Cells[12].Value = "";
					DataGridView1.Rows[num2].Cells[13].Value = Operators.NegateObject(Operators.AddObject(DataGridView2.Rows[num2].Cells[9].Value, DataGridView2.Rows[num2].Cells[10].Value));
				}
				num2++;
			}
			DataGridView1.Columns[0].HeaderText = "Code";
			DataGridView1.Columns[1].HeaderText = "Bldg";
			DataGridView1.Columns[2].HeaderText = "Wing";
			DataGridView1.Columns[3].HeaderText = "Flat Type";
			DataGridView1.Columns[4].HeaderText = "Flat No";
			DataGridView1.Columns[5].HeaderText = "Name";
			DataGridView1.Columns[6].HeaderText = "Name1";
			DataGridView1.Columns[7].HeaderText = "Name2";
			DataGridView1.Columns[8].HeaderText = "Name3";
			DataGridView1.Columns[9].HeaderText = "Principal";
			DataGridView1.Columns[10].HeaderText = "Interest";
			DataGridView1.Columns[11].HeaderText = "Total";
			DataGridView1.Columns[12].HeaderText = "Debit";
			DataGridView1.Columns[13].HeaderText = "Credit";
			DataSet result = default(DataSet);
			return result;
		}
	}

	public string CheckRange()
	{
		if (rb4.Checked)
		{
			MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text = lblMemForm.Text;
			MyProject.Forms.frmDigMemberSelection.lblMemTo.Text = lblMemTo.Text;
			MyProject.Forms.frmDigMemberSelection.ShowDialog();
			if (MyProject.Forms.frmDigMemberSelection.DialogResult == DialogResult.OK)
			{
				lblMemForm.Text = MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text;
				lblMemTo.Text = MyProject.Forms.frmDigMemberSelection.lblMemTo.Text;
			}
		}
		else
		{
			lblMemForm.Text = "0";
			lblMemTo.Text = "0";
		}
		GetFillGrid1();
		GetFillGrid();
		string result = default(string);
		return result;
	}

	public DataSet GetFillGrid1()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = ((Operators.CompareString(lblMemForm.Text, "0", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocTran.* FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocTran ON SocMember.SocAccountMainId = SocTran.SocAccountMainId WHERE (((SocMember.MemCode)>= '" + lblMemForm.Text.Trim() + "' AND (SocMember.MemCode)<='" + lblMemTo.Text.Trim() + "')) ORDER BY SocTranNo", selectConnection) : new OleDbDataAdapter("SELECT SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocTran.* FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocTran ON SocMember.SocAccountMainId = SocTran.SocAccountMainId ORDER BY SocTranNo", selectConnection));
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataSet result = default(DataSet);
		return result;
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		CheckField();
	}

	private void CheckBox2_CheckedChanged(object sender, EventArgs e)
	{
		CheckField();
	}

	private void CheckBox3_CheckedChanged(object sender, EventArgs e)
	{
		CheckField();
	}

	private void CheckBox4_CheckedChanged(object sender, EventArgs e)
	{
		CheckField();
	}

	private void CheckBox5_CheckedChanged(object sender, EventArgs e)
	{
		CheckField();
	}

	private void rb3_Click(object sender, EventArgs e)
	{
		CheckRange();
	}

	private void rb4_Click(object sender, EventArgs e)
	{
		CheckRange();
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
	}
}
