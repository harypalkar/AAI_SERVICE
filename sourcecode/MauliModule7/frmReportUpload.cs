using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Ionic.Zip;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportUpload : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("rb8")]
	private RadioButton _rb8;

	[AccessedThroughProperty("rb7")]
	private RadioButton _rb7;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rb6")]
	private RadioButton _rb6;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnPdfFile")]
	private Button _btnPdfFile;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("lblshowm")]
	private Label _lblshowm;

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

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual RadioButton rb8
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb8_Click;
			if (_rb8 != null)
			{
				_rb8.Click -= value2;
			}
			_rb8 = value;
			if (_rb8 != null)
			{
				_rb8.Click += value2;
			}
		}
	}

	internal virtual RadioButton rb7
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb7_Click;
			if (_rb7 != null)
			{
				_rb7.Click -= value2;
			}
			_rb7 = value;
			if (_rb7 != null)
			{
				_rb7.Click += value2;
			}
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

	internal virtual RadioButton rb6
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb6_Click;
			if (_rb6 != null)
			{
				_rb6.Click -= value2;
			}
			_rb6 = value;
			if (_rb6 != null)
			{
				_rb6.Click += value2;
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
			EventHandler value2 = rb5_Click;
			if (_rb5 != null)
			{
				_rb5.Click -= value2;
			}
			_rb5 = value;
			if (_rb5 != null)
			{
				_rb5.Click += value2;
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
			if (_rb2 != null)
			{
				_rb2.Click -= value2;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.Click += value2;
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
			if (_rb1 != null)
			{
				_rb1.Click -= value2;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.Click += value2;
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
			_btnPrint = value;
		}
	}

	internal virtual Label lblType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblType = value;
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

	internal virtual ComboBox cmbType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbType = value;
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

	internal virtual Button btnPdfFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPdfFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPdfFile_Click;
			if (_btnPdfFile != null)
			{
				_btnPdfFile.Click -= value2;
			}
			_btnPdfFile = value;
			if (_btnPdfFile != null)
			{
				_btnPdfFile.Click += value2;
			}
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

	internal virtual DataGridView DataGridView5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView5 = value;
		}
	}

	internal virtual Label lblshowm
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblshowm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblshowm = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportUpload()
	{
		base.Load += frmReportUpload_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportUpload));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.rb8 = new System.Windows.Forms.RadioButton();
		this.rb7 = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rb6 = new System.Windows.Forms.RadioButton();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.btnPrint = new System.Windows.Forms.Button();
		this.lblType = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnPdfFile = new System.Windows.Forms.Button();
		this.lblshowm = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.SuspendLayout();
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(6, 14);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 19);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 1;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 39);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 16);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 61);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 20);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 3;
		this.GroupBox4.Controls.Add(this.rb8);
		this.GroupBox4.Controls.Add(this.rb7);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(33, 196);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(253, 42);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 10;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "MemberRange";
		this.rb8.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb8;
		location = new System.Drawing.Point(142, 15);
		radioButton.Location = location;
		this.rb8.Name = "rb8";
		System.Windows.Forms.RadioButton radioButton2 = this.rb8;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb8.TabIndex = 1;
		this.rb8.TabStop = true;
		this.rb8.Text = "Selected";
		this.rb8.UseVisualStyleBackColor = true;
		this.rb7.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb7;
		location = new System.Drawing.Point(56, 15);
		radioButton3.Location = location;
		this.rb7.Name = "rb7";
		System.Windows.Forms.RadioButton radioButton4 = this.rb7;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.rb7.TabIndex = 0;
		this.rb7.TabStop = true;
		this.rb7.Text = "All";
		this.rb7.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.rb6);
		this.GroupBox3.Controls.Add(this.rb5);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(33, 33);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(253, 42);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "No.";
		this.rb6.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb6;
		location = new System.Drawing.Point(142, 15);
		radioButton5.Location = location;
		this.rb6.Name = "rb6";
		System.Windows.Forms.RadioButton radioButton6 = this.rb6;
		size = new System.Drawing.Size(67, 17);
		radioButton6.Size = size;
		this.rb6.TabIndex = 1;
		this.rb6.TabStop = true;
		this.rb6.Text = "Selected";
		this.rb6.UseVisualStyleBackColor = true;
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb5;
		location = new System.Drawing.Point(56, 15);
		radioButton7.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton8 = this.rb5;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.rb5.TabIndex = 0;
		this.rb5.TabStop = true;
		this.rb5.Text = "All";
		this.rb5.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.rb2);
		this.GroupBox1.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(33, 114);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(253, 42);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Period";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb2;
		location = new System.Drawing.Point(142, 15);
		radioButton9.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton10 = this.rb2;
		size = new System.Drawing.Size(67, 17);
		radioButton10.Size = size;
		this.rb2.TabIndex = 1;
		this.rb2.TabStop = true;
		this.rb2.Text = "Selected";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rb1;
		location = new System.Drawing.Point(56, 15);
		radioButton11.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton12 = this.rb1;
		size = new System.Drawing.Size(36, 17);
		radioButton12.Size = size;
		this.rb1.TabIndex = 0;
		this.rb1.TabStop = true;
		this.rb1.Text = "All";
		this.rb1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(99, 297);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 7;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(3, 84);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblType.TabIndex = 11;
		this.lblType.Text = "Label1";
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox7 = this.grpVisible;
		location = new System.Drawing.Point(12, 235);
		groupBox7.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox8 = this.grpVisible;
		size = new System.Drawing.Size(27, 129);
		groupBox8.Size = size;
		this.grpVisible.TabIndex = 12;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView5;
		location = new System.Drawing.Point(6, 116);
		dataGridView7.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView5;
		size = new System.Drawing.Size(10, 20);
		dataGridView8.Size = size;
		this.DataGridView5.TabIndex = 13;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView4;
		location = new System.Drawing.Point(6, 90);
		dataGridView9.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView4;
		size = new System.Drawing.Size(10, 20);
		dataGridView10.Size = size;
		this.DataGridView4.TabIndex = 12;
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox = this.cmbType;
		location = new System.Drawing.Point(175, 256);
		comboBox.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbType;
		size = new System.Drawing.Size(90, 21);
		comboBox2.Size = size;
		this.cmbType.TabIndex = 13;
		this.cmbType.Text = "Yes";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(45, 259);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(112, 13);
		label4.Size = size;
		this.Label1.TabIndex = 14;
		this.Label1.Text = "Print Bldg/Wing Detail";
		System.Windows.Forms.Button button3 = this.btnPdfFile;
		location = new System.Drawing.Point(204, 297);
		button3.Location = location;
		this.btnPdfFile.Name = "btnPdfFile";
		System.Windows.Forms.Button button4 = this.btnPdfFile;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnPdfFile.TabIndex = 15;
		this.btnPdfFile.Text = "P&df File";
		this.btnPdfFile.UseVisualStyleBackColor = true;
		this.lblshowm.AutoSize = true;
		this.lblshowm.Font = new System.Drawing.Font("Microsoft Sans Serif", 24f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblshowm.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label5 = this.lblshowm;
		location = new System.Drawing.Point(48, 156);
		label5.Location = location;
		this.lblshowm.Name = "lblshowm";
		System.Windows.Forms.Label label6 = this.lblshowm;
		size = new System.Drawing.Size(232, 37);
		label6.Size = size;
		this.lblshowm.TabIndex = 16;
		this.lblshowm.Text = "Please Wait ....";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.lblshowm);
		this.Controls.Add(this.btnPdfFile);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbType);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnPrint);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportUpload";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Receipt Print";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportUpload_Load(object sender, EventArgs e)
	{
		lblshowm.Visible = false;
		btnPdfFile.Enabled = true;
		grpVisible.Visible = false;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
		rb1.Checked = true;
		rb5.Checked = true;
		rb7.Checked = true;
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeFrom);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeto);
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.SocTranNo >= " + Conversions.ToString(Constant.NumberRangeFrom) + " and SocTran.SocTranNo <= " + Conversions.ToString(Constant.NumberRangeto) + " and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeto.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.SocTranNo", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable2 = new DataTable("SocInfo");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("Select SocMember.MemCode FROM SocMember ORDER BY SocMember.MemCode", selectConnection);
		DataTable dataTable3 = new DataTable("SocMember");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView5.DataSource = dataTable3;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.RowCount = 0;
		DataGridView3.ColumnCount = 27;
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
				DataGridView3.Rows.Add();
				DataGridView3.Rows[num2].Cells[0].Value = DataGridView2.Rows[0].Cells[2].Value.ToString();
				DataGridView3.Rows[num2].Cells[1].Value = DataGridView2.Rows[0].Cells[11].Value.ToString();
				DataGridView3.Rows[num2].Cells[2].Value = DataGridView2.Rows[0].Cells[18].Value.ToString();
				DataGridView3.Rows[num2].Cells[3].Value = DataGridView2.Rows[0].Cells[23].Value.ToString();
				DataGridView3.Rows[num2].Cells[4].Value = DataGridView2.Rows[0].Cells[24].Value.ToString();
				DataGridView3.Rows[num2].Cells[5].Value = DataGridView1.Rows[num2].Cells[7].Value.ToString();
				DataGridView3.Rows[num2].Cells[6].Value = DataGridView1.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView3.Rows[num2].Cells[7].Value = DataGridView1.Rows[num2].Cells[9].Value.ToString();
				DataGridView3.Rows[num2].Cells[8].Value = DataGridView1.Rows[num2].Cells[10].Value.ToString();
				DataGridView3.Rows[num2].Cells[9].Value = DataGridView1.Rows[num2].Cells[13].Value.ToString();
				DataGridView3.Rows[num2].Cells[10].Value = DataGridView1.Rows[num2].Cells[16].Value.ToString();
				DataGridView3.Rows[num2].Cells[11].Value = DataGridView1.Rows[num2].Cells[17].Value.ToString();
				DataGridView3.Rows[num2].Cells[12].Value = DataGridView1.Rows[num2].Cells[18].Value.ToString();
				DataGridView3.Rows[num2].Cells[13].Value = DataGridView1.Rows[num2].Cells[19].Value.ToString();
				DataGridView3.Rows[num2].Cells[14].Value = DataGridView1.Rows[num2].Cells[20].Value.ToString();
				DataGridView3.Rows[num2].Cells[15].Value = DataGridView1.Rows[num2].Cells[21].Value.ToString();
				DataGridView3.Rows[num2].Cells[16].Value = DataGridView1.Rows[num2].Cells[22].Value.ToString();
				DataGridView3.Rows[num2].Cells[17].Value = DataGridView1.Rows[num2].Cells[29].Value.ToString();
				DataGridView3.Rows[num2].Cells[18].Value = DataGridView1.Rows[num2].Cells[30].Value.ToString();
				DataGridView3.Rows[num2].Cells[19].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString();
				DataGridView3.Rows[num2].Cells[20].Value = DataGridView1.Rows[num2].Cells[32].Value.ToString();
				DataGridView3.Rows[num2].Cells[21].Value = DataGridView1.Rows[num2].Cells[33].Value.ToString();
				DataGridView3.Rows[num2].Cells[22].Value = DataGridView1.Rows[num2].Cells[36].Value.ToString();
				DataGridView3.Rows[num2].Cells[23].Value = DataGridView1.Rows[num2].Cells[37].Value.ToString();
				DataGridView3.Rows[num2].Cells[24].Value = DataGridView1.Rows[num2].Cells[38].Value.ToString();
				DataGridView3.Rows[num2].Cells[25].Value = GeneralValidation.CRupees(DataGridView1.Rows[num2].Cells[13].Value.ToString());
				DataGridView3.Rows[num2].Cells[26].Value = DataGridView1.Rows[num2].Cells[26].Value.ToString();
				num2++;
			}
			DataGridView3.Columns[0].Name = "C1";
			DataGridView3.Columns[1].Name = "C2";
			DataGridView3.Columns[2].Name = "C3";
			DataGridView3.Columns[3].Name = "C4";
			DataGridView3.Columns[4].Name = "C5";
			DataGridView3.Columns[5].Name = "C6";
			DataGridView3.Columns[6].Name = "C7";
			DataGridView3.Columns[7].Name = "C8";
			DataGridView3.Columns[8].Name = "C9";
			DataGridView3.Columns[9].Name = "C10";
			DataGridView3.Columns[10].Name = "C11";
			DataGridView3.Columns[11].Name = "C12";
			DataGridView3.Columns[12].Name = "C13";
			DataGridView3.Columns[13].Name = "C14";
			DataGridView3.Columns[14].Name = "C15";
			DataGridView3.Columns[15].Name = "C16";
			DataGridView3.Columns[16].Name = "C17";
			DataGridView3.Columns[17].Name = "C18";
			DataGridView3.Columns[18].Name = "C19";
			DataGridView3.Columns[19].Name = "C20";
			DataGridView3.Columns[20].Name = "C21";
			DataGridView3.Columns[21].Name = "C22";
			DataGridView3.Columns[22].Name = "C23";
			DataGridView3.Columns[23].Name = "C24";
			DataGridView3.Columns[24].Name = "C25";
			DataGridView3.Columns[25].Name = "C26";
			DataGridView3.Columns[26].Name = "C27";
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigPeriodRange.ShowDialog();
		if (MyProject.Forms.frmDigPeriodRange.DialogResult == DialogResult.OK)
		{
			Constant.dateRangeFrom = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
			Constant.dateRangeto = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text.Length < 10)
			{
				Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			}
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text.Length < 10)
			{
				Constant.dateRangeto = Constant.socFYEND.ToString();
			}
			Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeFrom);
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		}
	}

	private void rb1_Click(object sender, EventArgs e)
	{
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
	}

	private void rb5_Click(object sender, EventArgs e)
	{
		Constant.NumberRangeFrom = 1;
		Constant.NumberRangeto = 999999;
	}

	private void rb6_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigNumberRange.txtFromNumber.Text = Conversions.ToString(0);
		MyProject.Forms.frmDigNumberRange.txtToNumber.Text = Conversions.ToString(999999);
		MyProject.Forms.frmDigNumberRange.ShowDialog();
		if (MyProject.Forms.frmDigNumberRange.DialogResult == DialogResult.OK)
		{
			if (!Versioned.IsNumeric((object)MyProject.Forms.frmDigNumberRange.txtFromNumber.Text))
			{
				MyProject.Forms.frmDigNumberRange.txtFromNumber.Text = Conversions.ToString(0);
			}
			if (!Versioned.IsNumeric((object)MyProject.Forms.frmDigNumberRange.txtToNumber.Text))
			{
				MyProject.Forms.frmDigNumberRange.txtToNumber.Text = Conversions.ToString(999999);
			}
			Constant.NumberRangeFrom = Conversions.ToInteger(MyProject.Forms.frmDigNumberRange.txtFromNumber.Text);
			Constant.NumberRangeto = Conversions.ToInteger(MyProject.Forms.frmDigNumberRange.txtToNumber.Text);
		}
	}

	private void rb7_Click(object sender, EventArgs e)
	{
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
	}

	private void rb8_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text = "Code";
		MyProject.Forms.frmDigMemberSelection.lblMemTo.Text = "Code";
		MyProject.Forms.frmDigMemberSelection.lblMemNameFrom.Text = "-";
		MyProject.Forms.frmDigMemberSelection.lblMemNameTo.Text = "-";
		MyProject.Forms.frmDigMemberSelection.ShowDialog();
		if (MyProject.Forms.frmDigMemberSelection.DialogResult == DialogResult.OK)
		{
			if (Operators.CompareString(MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text, "Code", false) == 0)
			{
				MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			}
			if (Operators.CompareString(MyProject.Forms.frmDigMemberSelection.lblMemTo.Text, "Code", false) == 0)
			{
				MyProject.Forms.frmDigMemberSelection.lblMemTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[checked(MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1)].Cells[7].Value.ToString();
			}
			Constant.MemberCodeRangeFrom = MyProject.Forms.frmDigMemberSelection.lblMemFrom.Text;
			Constant.MemberCodeRangeto = MyProject.Forms.frmDigMemberSelection.lblMemTo.Text;
		}
	}

	private void btnPdfFile_Click(object sender, EventArgs e)
	{
		lblshowm.Visible = true;
		btnPdfFile.Enabled = false;
		GetFillGrid();
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.RowCount = 0;
		DataGridView4.ColumnCount = 27;
		DataGridView4.Rows.Add();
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
		DataGridView4.Columns[21].Name = "C22";
		DataGridView4.Columns[22].Name = "C23";
		DataGridView4.Columns[23].Name = "C24";
		DataGridView4.Columns[24].Name = "C25";
		DataGridView4.Columns[25].Name = "C26";
		DataGridView4.Columns[26].Name = "C27";
		int num = 0;
		checked
		{
			int num2 = DataGridView5.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				DataGridView4.RowCount = 0;
				num = 0;
				int num6 = DataGridView3.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.CompareString(DataGridView5.Rows[num3].Cells[0].Value.ToString().Trim(), DataGridView3.Rows[num7].Cells[8].Value.ToString().Trim(), false) == 0)
					{
						DataGridView4.Rows.Add();
						int num9 = 0;
						int num10;
						do
						{
							DataGridView4.Rows[num].Cells[num9].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num7].Cells[num9].Value);
							num9++;
							num10 = num9;
							num5 = 26;
						}
						while (num10 <= num5);
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace("/", "_");
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace("\\", "_");
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace("*", "_");
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace(":", "_");
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace("?", "_");
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace("<", "_");
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace(">", "_");
						DataGridView4.Rows[num].Cells[8].Value = DataGridView4.Rows[num].Cells[8].Value.ToString().Replace("|", "_");
						num++;
					}
					num7++;
				}
				if (DataGridView4.RowCount == 0)
				{
					DataGridView4.Rows.Add();
					DataGridView4.Rows[0].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num3].Cells[0].Value);
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("/", "_");
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("\\", "_");
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("*", "_");
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace(":", "_");
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("?", "_");
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("<", "_");
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace(">", "_");
					DataGridView4.Rows[0].Cells[8].Value = DataGridView4.Rows[0].Cells[8].Value.ToString().Replace("|", "_");
				}
				PrintReceipt();
				num3++;
			}
			string[] files = Directory.GetFiles("D:\\M7DATA\\upload");
			using (ZipFile zipFile = new ZipFile())
			{
				string[] array = files;
				foreach (string fileName in array)
				{
					zipFile.AddFile(fileName, "");
				}
				zipFile.Save("D:\\M7DATA\\upload\\MyZipFile.zip");
			}
			Close();
		}
	}

	public DataSet PrintReceipt()
	{
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Expected O, but got Unknown
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected O, but got Unknown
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
		dataTable2.Columns.Add("C22");
		dataTable2.Columns.Add("C23");
		dataTable2.Columns.Add("C24");
		dataTable2.Columns.Add("C25");
		dataTable2.Columns.Add("C26");
		dataTable2.Columns.Add("C27");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView4.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportMemberReceipt();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbType.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			val2.DiskFileName = Constant.socDataPath.Trim() + "\\upload\\" + Constant.soconlinesrno + "_" + DataGridView4.Rows[0].Cells[8].Value.ToString().Trim() + "_RECEIPT.doc";
			ExportOptions exportOptions = val.ExportOptions;
			ExportOptions val3 = exportOptions;
			val3.ExportDestinationType = (ExportDestinationType)1;
			val3.ExportFormatType = (ExportFormatType)3;
			val3.DestinationOptions = val2;
			val3.FormatOptions = formatOptions;
			val3 = null;
			val.Export();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		MyProject.Forms.frmCRShow.Dispose();
		DataSet result = default(DataSet);
		return result;
	}
}
