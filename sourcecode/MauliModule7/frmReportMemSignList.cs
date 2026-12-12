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
public class frmReportMemSignList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtTitle")]
	private TextBox _txtTitle;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbListType")]
	private ComboBox _cmbListType;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("btnListTo")]
	private Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private Button _btnListFrom;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbShowfullname")]
	private ComboBox _cmbShowfullname;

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

	internal virtual TextBox txtTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtTitle_KeyDown;
			if (_txtTitle != null)
			{
				_txtTitle.KeyDown -= value2;
			}
			_txtTitle = value;
			if (_txtTitle != null)
			{
				_txtTitle.KeyDown += value2;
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

	internal virtual ComboBox cmbListType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbListType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbListType_Validated;
			EventHandler value3 = cmbListType_SelectedIndexChanged;
			KeyEventHandler value4 = cmbListType_KeyDown;
			if (_cmbListType != null)
			{
				_cmbListType.Validated -= value2;
				_cmbListType.SelectedIndexChanged -= value3;
				_cmbListType.KeyDown -= value4;
			}
			_cmbListType = value;
			if (_cmbListType != null)
			{
				_cmbListType.Validated += value2;
				_cmbListType.SelectedIndexChanged += value3;
				_cmbListType.KeyDown += value4;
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

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual TextBox txtMemCodeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCodeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMemCodeFrom_Validated;
			KeyEventHandler value3 = txtMemCodeFrom_KeyDown;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated -= value2;
				_txtMemCodeFrom.KeyDown -= value3;
			}
			_txtMemCodeFrom = value;
			if (_txtMemCodeFrom != null)
			{
				_txtMemCodeFrom.Validated += value2;
				_txtMemCodeFrom.KeyDown += value3;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Button btnListTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnListTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnListTo_Click;
			if (_btnListTo != null)
			{
				_btnListTo.Click -= value2;
			}
			_btnListTo = value;
			if (_btnListTo != null)
			{
				_btnListTo.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMemCodeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCodeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemCodeTo_KeyDown;
			EventHandler value3 = txtMemCodeTo_Validated;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.KeyDown -= value2;
				_txtMemCodeTo.Validated -= value3;
			}
			_txtMemCodeTo = value;
			if (_txtMemCodeTo != null)
			{
				_txtMemCodeTo.KeyDown += value2;
				_txtMemCodeTo.Validated += value3;
			}
		}
	}

	internal virtual Button btnListFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnListFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnListFrom_Click;
			if (_btnListFrom != null)
			{
				_btnListFrom.Click -= value2;
			}
			_btnListFrom = value;
			if (_btnListFrom != null)
			{
				_btnListFrom.Click += value2;
			}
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

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual ComboBox cmbShowfullname
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShowfullname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShowfullname = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportMemSignList()
	{
		base.KeyDown += frmReportMemSignList_KeyDown;
		base.Load += frmReportMemSignList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportMemSignList));
		this.btnPrint = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbListType = new System.Windows.Forms.ComboBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbShowfullname = new System.Windows.Forms.ComboBox();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnPrint;
		System.Drawing.Point location = new System.Drawing.Point(108, 321);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 7;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(21, 26);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(24, 58);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 7;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(12, 16);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(127, 89);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "Title Line";
		System.Windows.Forms.TextBox textBox = this.txtTitle;
		location = new System.Drawing.Point(40, 105);
		textBox.Location = location;
		this.txtTitle.MaxLength = 80;
		this.txtTitle.Name = "txtTitle";
		System.Windows.Forms.TextBox textBox2 = this.txtTitle;
		size = new System.Drawing.Size(232, 20);
		textBox2.Size = size;
		this.txtTitle.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(127, 29);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "List Type";
		this.cmbListType.FormattingEnabled = true;
		this.cmbListType.Items.AddRange(new object[3] { "Signature", "Interest", "Transfer" });
		System.Windows.Forms.ComboBox comboBox = this.cmbListType;
		location = new System.Drawing.Point(108, 45);
		comboBox.Location = location;
		this.cmbListType.Name = "cmbListType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbListType;
		size = new System.Drawing.Size(99, 21);
		comboBox2.Size = size;
		this.cmbListType.TabIndex = 0;
		this.cmbListType.Text = "Signature";
		this.GroupBox2.Controls.Add(this.Label9);
		this.GroupBox2.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.btnListTo);
		this.GroupBox2.Controls.Add(this.txtMemCodeTo);
		this.GroupBox2.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(27, 211);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(261, 52);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Member Range";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(140, 22);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.Label9.TabIndex = 97;
		this.Label9.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeFrom;
		location = new System.Drawing.Point(47, 19);
		textBox3.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(70, 20);
		textBox4.Size = size;
		this.txtMemCodeFrom.TabIndex = 3;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label7 = this.Label10;
		location = new System.Drawing.Point(10, 22);
		label7.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label8 = this.Label10;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label10.TabIndex = 96;
		this.Label10.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListTo;
		location = new System.Drawing.Point(232, 17);
		button3.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button4 = this.btnListTo;
		size = new System.Drawing.Size(23, 24);
		button4.Size = size;
		this.btnListTo.TabIndex = 6;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemCodeTo;
		location = new System.Drawing.Point(163, 19);
		textBox5.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox6 = this.txtMemCodeTo;
		size = new System.Drawing.Size(70, 20);
		textBox6.Size = size;
		this.txtMemCodeTo.TabIndex = 5;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnListFrom;
		location = new System.Drawing.Point(115, 17);
		button5.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button6 = this.btnListFrom;
		size = new System.Drawing.Size(23, 24);
		button6.Size = size;
		this.btnListFrom.TabIndex = 4;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbZero;
		location = new System.Drawing.Point(127, 160);
		comboBox3.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbZero;
		size = new System.Drawing.Size(56, 21);
		comboBox4.Size = size;
		this.cmbZero.TabIndex = 12;
		this.cmbZero.Text = "Yes";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(124, 143);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(59, 13);
		label10.Size = size;
		this.Label3.TabIndex = 13;
		this.Label3.Text = "Show Zero";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(182, 322);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button8.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(37, 289);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(84, 13);
		label12.Size = size;
		this.Label4.TabIndex = 86;
		this.Label4.Text = "Show Full Name";
		this.cmbShowfullname.FormattingEnabled = true;
		this.cmbShowfullname.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbShowfullname;
		location = new System.Drawing.Point(130, 286);
		comboBox5.Location = location;
		this.cmbShowfullname.Name = "cmbShowfullname";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbShowfullname;
		size = new System.Drawing.Size(56, 21);
		comboBox6.Size = size;
		this.cmbShowfullname.TabIndex = 85;
		this.cmbShowfullname.Text = "Yes";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.cmbShowfullname);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.cmbZero);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbListType);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtTitle);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportMemSignList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member List";
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportMemSignList_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportMemSignList_Load(object sender, EventArgs e)
	{
		Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
		checked
		{
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			txtMemCodeFrom.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			txtMemCodeTo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
			cmbZero.Enabled = false;
			grpVisible.Visible = false;
			if (Operators.CompareString(cmbListType.Text, "Signature", false) == 0)
			{
				cmbShowfullname.Enabled = true;
			}
			else
			{
				cmbShowfullname.Enabled = false;
			}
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
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value));
		}
		ReportDocument val = default(ReportDocument);
		if (Operators.CompareString(cmbListType.Text, "Signature", false) == 0)
		{
			val = (ReportDocument)(object)new CReportMemberSignature();
		}
		if (Operators.CompareString(cmbListType.Text, "Interest", false) == 0)
		{
			val = (ReportDocument)(object)new CReportMemberInterest();
		}
		if (Operators.CompareString(cmbListType.Text, "Transfer", false) == 0)
		{
			val = (ReportDocument)(object)new CReportMemberTransfer();
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("socName", (object)Constant.societyname);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("t1", (object)txtTitle.Text.Trim());
		if (Operators.CompareString(cmbListType.Text, "Signature", false) == 0)
		{
			val.SetParameterValue("showname", (object)cmbShowfullname.Text.Trim());
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
		txtTitle.Text = "";
	}

	public DataSet GetFillGrid()
	{
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocMember");
		if (Operators.CompareString(cmbListType.Text, "Transfer", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocBillMaster.AmtInt, SocMember.IsTransfer FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId  WHERE (SocMember.MemCode >= '" + Constant.MemberCodeRangeFrom + "' AND SocMember.MemCode <='" + Constant.MemberCodeRangeto + "' AND SocMember.IsTransfer='Y') ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", selectConnection);
		}
		if (Operators.CompareString(cmbListType.Text, "Signature", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocBillMaster.AmtInt, SocMember.IsTransfer FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId  WHERE (((SocMember.MemCode)>= '" + Constant.MemberCodeRangeFrom + "' AND (SocMember.MemCode)<='" + Constant.MemberCodeRangeto + "')) ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", selectConnection);
		}
		if (Operators.CompareString(cmbListType.Text, "Interest", false) == 0)
		{
			oleDbDataAdapter = ((Operators.CompareString(cmbZero.Text, "Yes", false) != 0) ? new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocBillMaster.AmtInt, SocMember.IsTransfer FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (((SocMember.MemCode)>= '" + Constant.MemberCodeRangeFrom + "' And (SocMember.MemCode)<='" + Constant.MemberCodeRangeto + "') AND ((SocBillMaster.AmtInt)<>0)) ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", selectConnection) : new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.MemName1, SocMember.MemName2, SocMember.MemName3, SocBillMaster.AmtInt, SocMember.IsTransfer FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (((SocMember.MemCode)>= '" + Constant.MemberCodeRangeFrom + "' AND (SocMember.MemCode)<='" + Constant.MemberCodeRangeto + "')) ORDER BY SocMember.Bldg, SocMember.Wing, SocMember.MemCode", selectConnection));
		}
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
		DataGridView1.Columns[6].Name = "C7";
		DataGridView1.Columns[7].Name = "C8";
		DataGridView1.Columns[8].Name = "C9";
		DataGridView1.Columns[9].Name = "C10";
		DataGridView1.Columns[10].Name = "C11";
		DataGridView1.Columns[11].Name = "C12";
		if ((Operators.CompareString(txtTitle.Text.Trim(), "", false) == 0) & (Operators.CompareString(cmbListType.Text, "Signature", false) == 0))
		{
			txtTitle.Text = "Signature List";
		}
		if ((Operators.CompareString(txtTitle.Text.Trim(), "", false) == 0) & (Operators.CompareString(cmbListType.Text, "Interest", false) == 0))
		{
			txtTitle.Text = "Interest List";
		}
		if ((Operators.CompareString(txtTitle.Text.Trim(), "", false) == 0) & (Operators.CompareString(cmbListType.Text, "Transfer", false) == 0))
		{
			txtTitle.Text = "Transfer List";
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		Constant.SearchStr = txtMemCodeFrom.Text;
		MyProject.Forms.frmMember1.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember1.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember1.DataGridView2.CurrentRow.Cells[1].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnListTo_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		Constant.SearchStr = txtMemCodeTo.Text;
		MyProject.Forms.frmMember1.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember1.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember1.DataGridView2.CurrentRow.Cells[1].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtMemCodeFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeTo.Focus();
		}
	}

	private void txtMemCodeFrom_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeFrom.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			Constant.SearchStr = txtMemCodeFrom.Text;
			MyProject.Forms.frmMember1.Visible = false;
			MyProject.Forms.frmMember1.Close();
			MyProject.Forms.frmMember1.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember1.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember1.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	private void txtMemCodeTo_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(txtMemCodeTo.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			Constant.SearchStr = txtMemCodeTo.Text;
			MyProject.Forms.frmMember1.Visible = false;
			MyProject.Forms.frmMember1.Close();
			MyProject.Forms.frmMember1.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember1.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember1.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void cmbListType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtTitle.Focus();
		}
	}

	private void cmbListType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbListType.Text, "Interest", false) == 0)
		{
			cmbZero.Enabled = true;
		}
		else
		{
			cmbZero.Enabled = false;
		}
		if (Operators.CompareString(cmbListType.Text, "Signature", false) == 0)
		{
			cmbShowfullname.Enabled = true;
		}
		else
		{
			cmbShowfullname.Enabled = false;
		}
	}

	private void cmbListType_Validated(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbListType.Text, "Interest", false) == 0)
		{
			cmbZero.Enabled = true;
		}
		else
		{
			cmbZero.Enabled = false;
		}
		if (Operators.CompareString(cmbListType.Text, "Signature", false) == 0)
		{
			cmbShowfullname.Enabled = true;
		}
		else
		{
			cmbShowfullname.Enabled = false;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtTitle_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(cmbListType.Text, "Interest", false) == 0)
		{
			if (e.KeyCode == Keys.Return)
			{
				cmbZero.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			txtMemCodeFrom.Focus();
		}
	}

	private void cmbZero_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCodeFrom.Focus();
		}
	}
}
