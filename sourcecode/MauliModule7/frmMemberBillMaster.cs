using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmMemberBillMaster : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("btnAutoMasterAdd")]
	private Button _btnAutoMasterAdd;

	[AccessedThroughProperty("btnAutoMasterMultiply")]
	private Button _btnAutoMasterMultiply;

	[AccessedThroughProperty("lblMemForm")]
	private Label _lblMemForm;

	[AccessedThroughProperty("lblMemTo")]
	private Label _lblMemTo;

	[AccessedThroughProperty("grpvisible")]
	private GroupBox _grpvisible;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("lblBillMasterNo")]
	private Label _lblBillMasterNo;

	private int i;

	private int j;

	private int vlcell;

	private double htot;

	private double vtot;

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

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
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
			DataGridViewCellEventHandler value2 = DataGridView3_CellContentClick;
			DataGridViewCellValidatingEventHandler value3 = DataGridView3_CellValidating;
			DataGridViewCellEventHandler value4 = DataGridView3_CellEndEdit;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellContentClick -= value2;
				_DataGridView3.CellValidating -= value3;
				_DataGridView3.CellEndEdit -= value4;
			}
			_DataGridView3 = value;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellContentClick += value2;
				_DataGridView3.CellValidating += value3;
				_DataGridView3.CellEndEdit += value4;
			}
		}
	}

	internal virtual Button btnAutoMasterAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAutoMasterAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAutoMasterAdd_Click;
			if (_btnAutoMasterAdd != null)
			{
				_btnAutoMasterAdd.Click -= value2;
			}
			_btnAutoMasterAdd = value;
			if (_btnAutoMasterAdd != null)
			{
				_btnAutoMasterAdd.Click += value2;
			}
		}
	}

	internal virtual Button btnAutoMasterMultiply
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAutoMasterMultiply;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAutoMasterMultiply_Click;
			if (_btnAutoMasterMultiply != null)
			{
				_btnAutoMasterMultiply.Click -= value2;
			}
			_btnAutoMasterMultiply = value;
			if (_btnAutoMasterMultiply != null)
			{
				_btnAutoMasterMultiply.Click += value2;
			}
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

	internal virtual GroupBox grpvisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpvisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpvisible = value;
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

	internal virtual Label lblBillMasterNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBillMasterNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBillMasterNo = value;
		}
	}

	[DebuggerNonUserCode]
	public frmMemberBillMaster()
	{
		base.Load += frmMemberBillMaster_Load;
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.btnAutoMasterAdd = new System.Windows.Forms.Button();
		this.btnAutoMasterMultiply = new System.Windows.Forms.Button();
		this.lblMemForm = new System.Windows.Forms.Label();
		this.lblMemTo = new System.Windows.Forms.Label();
		this.grpvisible = new System.Windows.Forms.GroupBox();
		this.lblType = new System.Windows.Forms.Label();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.lblBillMasterNo = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpvisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(130, 13);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 2;
		this.btnExit.Text = "&Cancel";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(25, 12);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Text = "&Save";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(48, 10);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(19, 24);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 5;
		this.DataGridView1.Visible = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(22, 10);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(20, 24);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 10;
		this.DataGridView2.Visible = false;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView3.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(0, 0);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(994, 500);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 0;
		System.Windows.Forms.Button button5 = this.btnAutoMasterAdd;
		location = new System.Drawing.Point(12, 11);
		button5.Location = location;
		this.btnAutoMasterAdd.Name = "btnAutoMasterAdd";
		System.Windows.Forms.Button button6 = this.btnAutoMasterAdd;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnAutoMasterAdd.TabIndex = 12;
		this.btnAutoMasterAdd.Text = "Auto Master &Add";
		this.btnAutoMasterAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnAutoMasterMultiply;
		location = new System.Drawing.Point(117, 11);
		button7.Location = location;
		this.btnAutoMasterMultiply.Name = "btnAutoMasterMultiply";
		System.Windows.Forms.Button button8 = this.btnAutoMasterMultiply;
		size = new System.Drawing.Size(111, 33);
		button8.Size = size;
		this.btnAutoMasterMultiply.TabIndex = 13;
		this.btnAutoMasterMultiply.Text = "Auto Master &Multiply";
		this.btnAutoMasterMultiply.UseVisualStyleBackColor = true;
		this.lblMemForm.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMemForm;
		location = new System.Drawing.Point(130, 16);
		label.Location = location;
		this.lblMemForm.Name = "lblMemForm";
		System.Windows.Forms.Label label2 = this.lblMemForm;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblMemForm.TabIndex = 14;
		this.lblMemForm.Text = "0";
		this.lblMemTo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMemTo;
		location = new System.Drawing.Point(73, 14);
		label3.Location = location;
		this.lblMemTo.Name = "lblMemTo";
		System.Windows.Forms.Label label4 = this.lblMemTo;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblMemTo.TabIndex = 15;
		this.lblMemTo.Text = "0";
		this.grpvisible.Controls.Add(this.lblBillMasterNo);
		this.grpvisible.Controls.Add(this.lblType);
		this.grpvisible.Controls.Add(this.DataGridView4);
		this.grpvisible.Controls.Add(this.lblMemForm);
		this.grpvisible.Controls.Add(this.lblMemTo);
		this.grpvisible.Controls.Add(this.DataGridView1);
		this.grpvisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.grpvisible;
		location = new System.Drawing.Point(797, 511);
		groupBox.Location = location;
		this.grpvisible.Name = "grpvisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpvisible;
		size = new System.Drawing.Size(149, 37);
		groupBox2.Size = size;
		this.grpvisible.TabIndex = 16;
		this.grpvisible.TabStop = false;
		this.grpvisible.Text = "GroupBox2";
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblType;
		location = new System.Drawing.Point(111, 16);
		label5.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label6 = this.lblType;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.lblType.TabIndex = 17;
		this.lblType.Text = "0";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(73, 10);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(20, 24);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 16;
		this.DataGridView4.Visible = false;
		System.Windows.Forms.Button button9 = this.btnPrint;
		location = new System.Drawing.Point(234, 11);
		button9.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button10 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnPrint.TabIndex = 17;
		this.btnPrint.Text = "&Print List";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnAutoMasterAdd);
		this.GroupBox1.Controls.Add(this.btnPrint);
		this.GroupBox1.Controls.Add(this.btnAutoMasterMultiply);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(12, 513);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(341, 47);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 18;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.Controls.Add(this.btnUpdate);
		this.GroupBox2.Controls.Add(this.btnExit);
		this.GroupBox2.Controls.Add(this.Button2);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(368, 512);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(256, 48);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 19;
		this.GroupBox2.TabStop = false;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button2;
		location = new System.Drawing.Point(203, 14);
		button11.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button12 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button12.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.lblBillMasterNo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblBillMasterNo;
		location = new System.Drawing.Point(68, 12);
		label7.Location = location;
		this.lblBillMasterNo.Name = "lblBillMasterNo";
		System.Windows.Forms.Label label8 = this.lblBillMasterNo;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.lblBillMasterNo.TabIndex = 18;
		this.lblBillMasterNo.Text = "0";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 569);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.grpvisible);
		this.Controls.Add(this.DataGridView3);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberBillMaster";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Bill Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpvisible.ResumeLayout(false);
		this.grpvisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmMemberBillMaster_Load(object sender, EventArgs e)
	{
		grpvisible.Visible = false;
		if (Operators.CompareString(lblType.Text, "1", false) == 0)
		{
			GroupBox1.Visible = true;
			GetFillGrid();
		}
		if (Operators.CompareString(lblType.Text, "2", false) == 0)
		{
			GroupBox1.Visible = false;
			GetFillGridOpening();
		}
		if (Operators.CompareString(lblType.Text, "3", false) == 0)
		{
			GroupBox1.Visible = false;
			GetFillGridSqft();
		}
	}

	public DataSet GetFillGrid()
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = ((Operators.CompareString(lblMemForm.Text, "", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.SocMemId,SocMember.MemCode,SocMember.Bldg,SocMember.Wing,SocMember.FlatType,SocMember.FlatNo,SocMember.MemName,SocMember.Sqft,SocMember.NocDetail,SocMember.ParkDetail, SocBillMaster.* FROM SocBillMaster INNER JOIN SocMember ON SocBillMaster.SocMemId = SocMember.SocMemId WHERE (((SocMember.MemCode)>= '" + lblMemForm.Text.Trim() + "' AND (SocMember.MemCode)<='" + lblMemTo.Text.Trim() + "' AND (SocBillMaster.BMasterNo)='" + lblBillMasterNo.Text.Trim() + "')) order by SocMember.MemCode asc", oleDbConnection) : new OleDbDataAdapter("SELECT SocMember.SocMemId,SocMember.MemCode,SocMember.Bldg,SocMember.Wing,SocMember.FlatType,SocMember.FlatNo,SocMember.MemName,SocMember.Sqft,SocMember.NocDetail,SocMember.ParkDetail, SocBillMaster.* FROM SocBillMaster INNER JOIN SocMember ON SocBillMaster.SocMemId = SocMember.SocMemId WHERE (((SocBillMaster.BMasterNo)='" + lblBillMasterNo.Text.Trim() + "')) order by SocMember.MemCode asc", oleDbConnection));
		DataTable dataTable = new DataTable("SocBillMaster");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 400;
		if (DataGridView1.RowCount == 0)
		{
			Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			btnUpdate.Enabled = false;
		}
		else
		{
			btnUpdate.Enabled = true;
		}
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId,SocAccount.AccCode,SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocBillSetting");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		oleDbConnection.Close();
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.RowHeadersVisible = false;
		checked
		{
			DataGridView3.ColumnCount = DataGridView2.RowCount + 12;
			vlcell = DataGridView2.RowCount + 11;
			DataGridView3.RowCount = DataGridView1.RowCount;
			DataGridView3.Columns[0].Visible = false;
			DataGridView3.Columns[1].HeaderText = " Code ";
			DataGridView3.Columns[1].Width = 70;
			DataGridView3.Columns[1].Frozen = true;
			DataGridView3.Columns[2].Visible = false;
			DataGridView3.Columns[3].Visible = false;
			DataGridView3.Columns[4].Visible = false;
			DataGridView3.Columns[5].Visible = false;
			DataGridView3.Columns[6].HeaderText = " Name ";
			DataGridView3.Columns[9].Frozen = true;
			DataGridView3.Columns[7].HeaderText = " Sq.ft. ";
			DataGridView3.Columns[8].HeaderText = " NOC Det.";
			DataGridView3.Columns[9].HeaderText = " Park Det.";
			DataGridView3.Columns[0].ReadOnly = true;
			DataGridView3.Columns[1].ReadOnly = true;
			DataGridView3.Columns[2].ReadOnly = true;
			DataGridView3.Columns[3].ReadOnly = true;
			DataGridView3.Columns[4].ReadOnly = true;
			DataGridView3.Columns[5].ReadOnly = true;
			DataGridView3.Columns[6].ReadOnly = true;
			DataGridView3.Columns[7].ReadOnly = true;
			DataGridView3.Columns[8].ReadOnly = false;
			DataGridView3.Columns[9].ReadOnly = false;
			int num = DataGridView2.RowCount - 2;
			i = 0;
			while (true)
			{
				int num2 = i;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				DataGridView3.Columns[i + 10].DefaultCellStyle.Format = "N2";
				DataGridView3.Columns[i + 10].ValueType = typeof(double);
				DataGridView3.Columns[i + 10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView3.Columns[i + 10].HeaderText = DataGridView2.Rows[i].Cells[6].Value.ToString();
				DataGridView3.Columns[i + 10].Width = 70;
				i++;
			}
			DataGridView3.Columns[i + 10].DefaultCellStyle.Format = "N2";
			DataGridView3.Columns[i + 10].ValueType = typeof(double);
			DataGridView3.Columns[i + 10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView3.Columns[i + 10].HeaderText = " Interest ";
			DataGridView3.Columns[i + 11].DefaultCellStyle.Format = "N2";
			DataGridView3.Columns[i + 11].ValueType = typeof(double);
			DataGridView3.Columns[i + 11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView3.Columns[i + 11].HeaderText = " Total ";
			DataGridView3.Columns[i + 12].Width = 5;
			int num4 = DataGridView1.RowCount - 1;
			i = 0;
			while (true)
			{
				int num5 = i;
				int num3 = num4;
				if (num5 > num3)
				{
					break;
				}
				htot = 0.0;
				DataGridView3.Rows[i].Cells[0].Value = DataGridView1.Rows[i].Cells[0].Value.ToString();
				DataGridView3.Rows[i].Cells[1].Value = DataGridView1.Rows[i].Cells[1].Value.ToString();
				DataGridView3.Rows[i].Cells[2].Value = DataGridView1.Rows[i].Cells[2].Value.ToString();
				DataGridView3.Rows[i].Cells[3].Value = DataGridView1.Rows[i].Cells[3].Value.ToString();
				DataGridView3.Rows[i].Cells[4].Value = DataGridView1.Rows[i].Cells[4].Value.ToString();
				DataGridView3.Rows[i].Cells[5].Value = DataGridView1.Rows[i].Cells[5].Value.ToString();
				DataGridView3.Rows[i].Cells[6].Value = DataGridView1.Rows[i].Cells[6].Value.ToString();
				DataGridView3.Rows[i].Cells[7].Value = DataGridView1.Rows[i].Cells[7].Value.ToString();
				DataGridView3.Rows[i].Cells[8].Value = DataGridView1.Rows[i].Cells[8].Value.ToString();
				DataGridView3.Rows[i].Cells[9].Value = DataGridView1.Rows[i].Cells[9].Value.ToString();
				int num6 = DataGridView2.RowCount - 1;
				j = 1;
				while (true)
				{
					int num7 = j;
					num3 = num6;
					if (num7 > num3)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[i].Cells[j + 11].Value.ToString(), "", false) == 0)
					{
						DataGridView1.Rows[i].Cells[j + 11].Value = 0;
					}
					DataGridView3.Rows[i].Cells[j + 9].Value = Math.Round(Conversion.Val(DataGridView1.Rows[i].Cells[j + 11].Value.ToString()), 2);
					htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[j + 11].Value));
					j++;
				}
				if (Operators.CompareString(DataGridView1.Rows[i].Cells[33].Value.ToString(), "", false) == 0)
				{
					DataGridView1.Rows[i].Cells[33].Value = 0;
				}
				DataGridView3.Rows[i].Cells[j + 9].Value = Math.Round(Conversion.Val(DataGridView1.Rows[i].Cells[33].Value.ToString()), 2);
				htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[33].Value));
				DataGridView3.Rows[i].Cells[j + 10].Value = Math.Round(Conversion.Val(htot.ToString()), 2);
				DataGridView3.Columns[j + 10].ReadOnly = true;
				i++;
			}
			vtot = 0.0;
			DataGridView3.Rows.Add();
			int num8 = DataGridView3.ColumnCount - 1;
			i = 10;
			while (true)
			{
				int num9 = i;
				int num3 = num8;
				if (num9 > num3)
				{
					break;
				}
				int num10 = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num11 = j;
					num3 = num10;
					if (num11 > num3)
					{
						break;
					}
					vtot = Conversions.ToDouble(Operators.AddObject((object)vtot, DataGridView3.Rows[j].Cells[i].Value));
					j++;
				}
				DataGridView3.Rows[j].Cells[i].Value = Math.Round(vtot, 2);
				vtot = 0.0;
				i++;
			}
			int num12 = DataGridView3.RowCount - 1;
			i = 0;
			while (true)
			{
				int num13 = i;
				int num3 = num12;
				if (num13 > num3)
				{
					break;
				}
				DataGridView3.Rows[i].ReadOnly = false;
				i++;
			}
			DataGridView3.Rows[DataGridView3.RowCount - 1].ReadOnly = true;
			DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = "Total";
			DataGridView3.Rows[DataGridView3.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
			DataGridView3.Rows[DataGridView3.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
			DataGridView3.Rows[DataGridView3.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
			DataGridView3.Columns[8].Visible = false;
			DataGridView3.Columns[9].Visible = false;
			if (MyProject.Forms.frmMemberBillMasterSelect.chkNoc.Checked)
			{
				DataGridView3.Columns[8].Visible = true;
			}
			if (MyProject.Forms.frmMemberBillMasterSelect.chkPark.Checked)
			{
				DataGridView3.Columns[9].Visible = true;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void DataGridView3_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		if (Operators.CompareString(lblType.Text, "3", false) == 0)
		{
			return;
		}
		htot = 0.0;
		checked
		{
			int num = vlcell - 2;
			j = 10;
			while (true)
			{
				int num2 = j;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				if (Versioned.IsNumeric((object)DataGridView3.CurrentRow.Cells[j].Value.ToString()))
				{
					htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView3.CurrentRow.Cells[j].Value));
				}
				j++;
			}
			DataGridView3.CurrentRow.Cells[vlcell - 1].Value = Math.Round(Conversion.Val(htot.ToString()), 2);
			vtot = 0.0;
			int num4 = DataGridView3.ColumnCount - 1;
			i = 10;
			while (true)
			{
				int num5 = i;
				int num3 = num4;
				if (num5 > num3)
				{
					break;
				}
				int num6 = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num7 = j;
					num3 = num6;
					if (num7 > num3)
					{
						break;
					}
					vtot = Conversions.ToDouble(Operators.AddObject((object)vtot, DataGridView3.Rows[j].Cells[i].Value));
					j++;
				}
				DataGridView3.Rows[j].Cells[i].Value = Math.Round(Conversion.Val((object)vtot), 2);
				vtot = 0.0;
				i++;
			}
		}
	}

	private void DataGridView3_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		if (Operators.CompareString(lblType.Text, "3", false) != 0 && ((e.ColumnIndex >= 10) & (e.ColumnIndex < vlcell)))
		{
			if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.FormattedValue)))
			{
				DataGridView3.Rows[e.RowIndex].ErrorText = "only numeric value.";
				btnUpdate.Enabled = false;
				btnExit.Enabled = false;
				e.Cancel = true;
			}
			else
			{
				btnUpdate.Enabled = true;
				btnExit.Enabled = true;
			}
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		checked
		{
			if (Operators.CompareString(lblType.Text, "3", false) != 0)
			{
				int num = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num2 = j;
					int num3 = num;
					if (num2 > num3)
					{
						break;
					}
					int num4 = vlcell;
					i = 11;
					while (true)
					{
						int num5 = i;
						num3 = num4;
						if (num5 > num3)
						{
							break;
						}
						if (!Versioned.IsNumeric((object)DataGridView3.Rows[j].Cells[i - 1].Value.ToString()))
						{
							DataGridView3.Focus();
							DataGridView3.Rows[j].Cells[i - 1].Selected = true;
							Interaction.MsgBox((object)"Not Numeric", (MsgBoxStyle)0, (object)null);
							return;
						}
						i++;
					}
					j++;
				}
			}
			if (Operators.CompareString(lblType.Text, "1", false) == 0)
			{
				int num6 = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num7 = j;
					int num3 = num6;
					if (num7 > num3)
					{
						break;
					}
					string text = "update SocBillMaster set ";
					int num8 = vlcell - 2;
					i = 11;
					while (true)
					{
						int num9 = i;
						num3 = num8;
						if (num9 > num3)
						{
							break;
						}
						text = ((i >= 20) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text + " Amt", Strings.Trim(Conversion.Str((object)(i - 10)))), " = "), DataGridView3.Rows[j].Cells[i - 1].Value), (object)",")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text + " Amt0", Strings.Trim(Conversion.Str((object)(i - 10)))), " = "), DataGridView3.Rows[j].Cells[i - 1].Value), (object)",")));
						i++;
					}
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text + " AmtInt = "), DataGridView3.Rows[j].Cells[i - 1].Value), (object)","));
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text + " AmtTotal = "), DataGridView3.Rows[j].Cells[i].Value), (object)""));
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text + " where SocMemId ="), DataGridView3.Rows[j].Cells[0].Value), (object)""));
					OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					text = "";
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[8].Value)))
					{
						DataGridView3.Rows[j].Cells[8].Value = DataGridView3.Rows[j].Cells[8].Value.ToString().Replace("'", "''");
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[9].Value)))
					{
						DataGridView3.Rows[j].Cells[9].Value = DataGridView3.Rows[j].Cells[9].Value.ToString().Replace("'", "''");
					}
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocMember set NocDetail = '", DataGridView3.Rows[j].Cells[8].Value), (object)"', ParkDetail = '"), DataGridView3.Rows[j].Cells[9].Value), (object)"' where SocMemId ="), DataGridView3.Rows[j].Cells[0].Value), (object)""));
					oleDbCommand = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					text = "";
					j++;
				}
			}
			if (Operators.CompareString(lblType.Text, "2", false) == 0)
			{
				int num10 = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num11 = j;
					int num3 = num10;
					if (num11 > num3)
					{
						break;
					}
					string text2 = "update RctBif set ";
					int num12 = vlcell - 2;
					i = 11;
					while (true)
					{
						int num13 = i;
						num3 = num12;
						if (num13 > num3)
						{
							break;
						}
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(text2 + " BAmt", Strings.Trim(Conversion.Str((object)(i - 10)))), " = "), DataGridView3.Rows[j].Cells[i - 1].Value), (object)", "));
						i++;
					}
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text2 + " BAmt22 = "), DataGridView3.Rows[j].Cells[i - 1].Value), (object)", "));
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text2 + " BTotal = "), DataGridView3.Rows[j].Cells[i].Value), (object)""));
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text2 + " where MemId = "), DataGridView3.Rows[j].Cells[0].Value), (object)" and Tran_Type = '(Opening)'"));
					OleDbCommand oleDbCommand2 = new OleDbCommand(text2, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
					text2 = "";
					double num14 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[i].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[i - 1].Value)), 2);
					double num15 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[i - 1].Value)), 2);
					double num16 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[2].Value)), 2);
					double num17 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[3].Value)), 2);
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocMember set Op_Prin = " + Conversions.ToString(num14), ", Op_Int = "), Conversions.ToString(num15)), ", Cl_Prin = Cl_Prin + "), Conversions.ToString(num14 - num16)), ", Cl_Int = Cl_Int + "), Conversions.ToString(num15 - num17)), " where SocAccountMainId = "), DataGridView3.Rows[j].Cells[0].Value), (object)""));
					oleDbCommand2 = new OleDbCommand(text2, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
					text2 = "";
					j++;
				}
			}
			if (Operators.CompareString(lblType.Text, "3", false) == 0)
			{
				int num18 = DataGridView3.RowCount - 1;
				j = 0;
				while (true)
				{
					int num19 = j;
					int num3 = num18;
					if (num19 > num3)
					{
						break;
					}
					if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[j].Cells[7].Value)))
					{
						string text3 = "update SocMember set ";
						text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text3 + " Sqft = "), DataGridView3.Rows[j].Cells[7].Value), (object)" "));
						text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)(text3 + " where SocMemId ="), DataGridView3.Rows[j].Cells[0].Value), (object)""));
						OleDbCommand oleDbCommand3 = new OleDbCommand(text3, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand3.ExecuteNonQuery();
						oleDbConnection.Close();
						text3 = "";
					}
					j++;
				}
			}
			Interaction.MsgBox((object)"Updated Sucessfully", (MsgBoxStyle)0, (object)null);
			Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAutoMasterAdd_Click(object sender, EventArgs e)
	{
		double num = 0.0;
		MyProject.Forms.frmDigAutoMasterAdd.lblHeading.Text = "   AutoMaster Add  ";
		MyProject.Forms.frmDigAutoMasterAdd.ShowDialog();
		if (MyProject.Forms.frmDigAutoMasterAdd.DialogResult != DialogResult.OK)
		{
			return;
		}
		int index = 0;
		checked
		{
			int num2 = DataGridView2.RowCount - 2;
			i = 0;
			while (true)
			{
				int num3 = i;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[i].Cells[0].Value, MyProject.Forms.frmDigAutoMasterAdd.cmbBillSetting.SelectedValue, false))
				{
					index = i + 10;
				}
				i++;
			}
			if (Operators.CompareString(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text.Trim(), "", false) != 0)
			{
				int num5 = DataGridView3.RowCount - 1;
				i = 0;
				while (true)
				{
					int num6 = i;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					if (Operators.CompareString(MyProject.Forms.frmDigAutoMasterAdd.cmbType.Text.Trim(), "By Amount", false) == 0)
					{
						DataGridView3.Rows[i].Cells[index].Value = Operators.AddObject(DataGridView3.Rows[i].Cells[index].Value, (object)Conversion.Val(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text));
						DataGridView3.Rows[i].Cells[DataGridView2.RowCount + 10].Value = Operators.AddObject(DataGridView3.Rows[i].Cells[DataGridView2.RowCount + 10].Value, (object)Conversion.Val(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text));
					}
					else
					{
						num = Conversions.ToDouble(DataGridView3.Rows[i].Cells[index].Value);
						DataGridView3.Rows[i].Cells[index].Value = Operators.AddObject(DataGridView3.Rows[i].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text));
						DataGridView3.Rows[i].Cells[DataGridView2.RowCount + 10].Value = Operators.SubtractObject(Operators.AddObject(Operators.AddObject(DataGridView3.Rows[i].Cells[DataGridView2.RowCount + 10].Value, DataGridView3.Rows[i].Cells[7].Value), (object)Conversion.Val(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text)), (object)num);
					}
					i++;
				}
			}
			vtot = 0.0;
			int num7 = DataGridView3.ColumnCount - 1;
			i = 10;
			while (true)
			{
				int num8 = i;
				int num4 = num7;
				if (num8 > num4)
				{
					break;
				}
				int num9 = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num10 = j;
					num4 = num9;
					if (num10 > num4)
					{
						break;
					}
					vtot = Conversions.ToDouble(Operators.AddObject((object)vtot, DataGridView3.Rows[j].Cells[i].Value));
					j++;
				}
				DataGridView3.Rows[j].Cells[i].Value = vtot;
				vtot = 0.0;
				i++;
			}
		}
	}

	private void btnAutoMasterMultiply_Click(object sender, EventArgs e)
	{
		double num = 0.0;
		MyProject.Forms.frmDigAutoMasterAdd.lblHeading.Text = "AutoMaster Multiply";
		MyProject.Forms.frmDigAutoMasterAdd.ShowDialog();
		if (MyProject.Forms.frmDigAutoMasterAdd.DialogResult != DialogResult.OK)
		{
			return;
		}
		int index = 0;
		checked
		{
			int num2 = DataGridView2.RowCount - 2;
			i = 0;
			while (true)
			{
				int num3 = i;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[i].Cells[0].Value, MyProject.Forms.frmDigAutoMasterAdd.cmbBillSetting.SelectedValue, false))
				{
					index = i + 10;
				}
				i++;
			}
			if (Operators.CompareString(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text.Trim(), "", false) != 0)
			{
				int num5 = DataGridView3.RowCount - 1;
				i = 0;
				while (true)
				{
					int num6 = i;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					num = Conversions.ToDouble(DataGridView3.Rows[i].Cells[index].Value);
					if (Operators.CompareString(MyProject.Forms.frmDigAutoMasterAdd.cmbType.Text.Trim(), "By Amount", false) == 0)
					{
						DataGridView3.Rows[i].Cells[index].Value = Operators.MultiplyObject(DataGridView3.Rows[i].Cells[index].Value, (object)Conversion.Val(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text));
					}
					else
					{
						DataGridView3.Rows[i].Cells[index].Value = Operators.MultiplyObject(DataGridView3.Rows[i].Cells[7].Value, (object)Conversion.Val(MyProject.Forms.frmDigAutoMasterAdd.txtAmount.Text));
					}
					DataGridView3.Rows[i].Cells[DataGridView2.RowCount + 10].Value = Operators.SubtractObject(Operators.AddObject(DataGridView3.Rows[i].Cells[DataGridView2.RowCount + 10].Value, DataGridView3.Rows[i].Cells[index].Value), (object)num);
					i++;
				}
			}
			vtot = 0.0;
			int num7 = DataGridView3.ColumnCount - 1;
			i = 10;
			while (true)
			{
				int num8 = i;
				int num4 = num7;
				if (num8 > num4)
				{
					break;
				}
				int num9 = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num10 = j;
					num4 = num9;
					if (num10 > num4)
					{
						break;
					}
					vtot = Conversions.ToDouble(Operators.AddObject((object)vtot, DataGridView3.Rows[j].Cells[i].Value));
					j++;
				}
				DataGridView3.Rows[j].Cells[i].Value = vtot;
				vtot = 0.0;
				i++;
			}
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportMemHeadwiseList.ShowDialog();
		MyProject.Forms.frmReportMemHeadwiseList = null;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	public DataSet GetFillGridOpening()
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = ((Operators.CompareString(lblMemForm.Text, "", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, SocMember.Op_Prin, SocMember.Op_Int, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.Sqft, RctBif.MemId, RctBif.Tran_Type, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM SocMember INNER JOIN RctBif ON SocMember.SocAccountMainId = RctBif.MemId WHERE (((SocMember.MemCode)>='" + lblMemForm.Text.Trim() + "' And (SocMember.MemCode)<='" + lblMemTo.Text.Trim() + "') AND ((RctBif.Tran_Type)='(Opening)')) ORDER BY SocMember.MemCode", oleDbConnection) : new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, SocMember.Op_Prin, SocMember.Op_Int, SocMember.FlatType, SocMember.FlatNo, SocMember.MemName, SocMember.Sqft, RctBif.MemId, RctBif.Tran_Type, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM SocMember INNER JOIN RctBif ON SocMember.SocAccountMainId = RctBif.MemId WHERE(((RctBif.Tran_Type) = '(Opening)')) ORDER BY SocMember.MemCode", oleDbConnection));
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 400;
		if (DataGridView1.RowCount == 0)
		{
			Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			btnUpdate.Enabled = false;
		}
		else
		{
			btnUpdate.Enabled = true;
		}
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId,SocAccount.AccCode,SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocBillSetting");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		oleDbConnection.Close();
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.RowHeadersVisible = false;
		checked
		{
			DataGridView3.ColumnCount = DataGridView2.RowCount + 10;
			vlcell = DataGridView2.RowCount + 9;
			DataGridView3.RowCount = DataGridView1.RowCount;
			DataGridView3.Columns[0].Visible = false;
			DataGridView3.Columns[1].HeaderText = " Code ";
			DataGridView3.Columns[1].Width = 70;
			DataGridView3.Columns[1].Frozen = true;
			DataGridView3.Columns[2].Visible = true;
			DataGridView3.Columns[3].Visible = true;
			DataGridView3.Columns[4].Visible = false;
			DataGridView3.Columns[5].Visible = false;
			DataGridView3.Columns[6].HeaderText = " Name ";
			DataGridView3.Columns[6].Frozen = true;
			DataGridView3.Columns[7].HeaderText = " Sq.ft. ";
			DataGridView3.Columns[0].ReadOnly = true;
			DataGridView3.Columns[1].ReadOnly = true;
			DataGridView3.Columns[2].ReadOnly = true;
			DataGridView3.Columns[3].ReadOnly = true;
			DataGridView3.Columns[4].ReadOnly = true;
			DataGridView3.Columns[5].ReadOnly = true;
			DataGridView3.Columns[6].ReadOnly = true;
			DataGridView3.Columns[7].ReadOnly = true;
			int num = DataGridView2.RowCount - 2;
			i = 0;
			while (true)
			{
				int num2 = i;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				DataGridView3.Columns[i + 8].DefaultCellStyle.Format = "N2";
				DataGridView3.Columns[i + 8].ValueType = typeof(double);
				DataGridView3.Columns[i + 8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView3.Columns[i + 8].HeaderText = DataGridView2.Rows[i].Cells[6].Value.ToString();
				DataGridView3.Columns[i + 8].Width = 70;
				i++;
			}
			DataGridView3.Columns[i + 8].DefaultCellStyle.Format = "N2";
			DataGridView3.Columns[i + 8].ValueType = typeof(double);
			DataGridView3.Columns[i + 8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView3.Columns[i + 8].HeaderText = " Interest ";
			DataGridView3.Columns[i + 9].DefaultCellStyle.Format = "N2";
			DataGridView3.Columns[i + 9].ValueType = typeof(double);
			DataGridView3.Columns[i + 9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView3.Columns[i + 9].HeaderText = " Total ";
			DataGridView3.Columns[i + 10].Width = 5;
			int num4 = DataGridView1.RowCount - 1;
			i = 0;
			while (true)
			{
				int num5 = i;
				int num3 = num4;
				if (num5 > num3)
				{
					break;
				}
				htot = 0.0;
				DataGridView3.Rows[i].Cells[0].Value = DataGridView1.Rows[i].Cells[0].Value.ToString();
				DataGridView3.Rows[i].Cells[1].Value = DataGridView1.Rows[i].Cells[1].Value.ToString();
				DataGridView3.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[2].Value));
				DataGridView3.Rows[i].Cells[3].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[3].Value));
				DataGridView3.Rows[i].Cells[4].Value = DataGridView1.Rows[i].Cells[4].Value.ToString();
				DataGridView3.Rows[i].Cells[5].Value = DataGridView1.Rows[i].Cells[5].Value.ToString();
				DataGridView3.Rows[i].Cells[6].Value = DataGridView1.Rows[i].Cells[6].Value.ToString();
				DataGridView3.Rows[i].Cells[7].Value = DataGridView1.Rows[i].Cells[7].Value.ToString();
				int num6 = DataGridView2.RowCount - 1;
				j = 1;
				while (true)
				{
					int num7 = j;
					num3 = num6;
					if (num7 > num3)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[i].Cells[j + 9].Value.ToString(), "", false) == 0)
					{
						DataGridView1.Rows[i].Cells[j + 9].Value = 0;
					}
					DataGridView3.Rows[i].Cells[j + 7].Value = Math.Round(Conversion.Val(DataGridView1.Rows[i].Cells[j + 9].Value.ToString()), 2);
					htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[j + 9].Value));
					j++;
				}
				if (Operators.CompareString(DataGridView1.Rows[i].Cells[31].Value.ToString(), "", false) == 0)
				{
					DataGridView1.Rows[i].Cells[31].Value = 0;
				}
				DataGridView3.Rows[i].Cells[j + 7].Value = Math.Round(Conversion.Val(DataGridView1.Rows[i].Cells[31].Value.ToString()), 2);
				htot = Conversions.ToDouble(Operators.AddObject((object)htot, DataGridView1.Rows[i].Cells[31].Value));
				DataGridView3.Rows[i].Cells[j + 8].Value = Math.Round(Conversion.Val(htot.ToString()), 2);
				DataGridView3.Columns[j + 8].ReadOnly = true;
				i++;
			}
			vtot = 0.0;
			DataGridView3.Rows.Add();
			int num8 = DataGridView3.ColumnCount - 1;
			i = 8;
			while (true)
			{
				int num9 = i;
				int num3 = num8;
				if (num9 > num3)
				{
					break;
				}
				int num10 = DataGridView3.RowCount - 2;
				j = 0;
				while (true)
				{
					int num11 = j;
					num3 = num10;
					if (num11 > num3)
					{
						break;
					}
					vtot = Conversions.ToDouble(Operators.AddObject((object)vtot, DataGridView3.Rows[j].Cells[i].Value));
					j++;
				}
				DataGridView3.Rows[j].Cells[i].Value = Math.Round(vtot, 2);
				vtot = 0.0;
				i++;
			}
			int num12 = DataGridView3.RowCount - 1;
			i = 0;
			while (true)
			{
				int num13 = i;
				int num3 = num12;
				if (num13 > num3)
				{
					break;
				}
				DataGridView3.Rows[i].ReadOnly = false;
				i++;
			}
			DataGridView3.Rows[DataGridView3.RowCount - 1].ReadOnly = true;
			DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = "Total";
			DataGridView3.Rows[DataGridView3.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
			DataGridView3.Rows[DataGridView3.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
			DataGridView3.Rows[DataGridView3.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridSqft()
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = ((Operators.CompareString(lblMemForm.Text, "", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.SocMemId,SocMember.MemCode,SocMember.Bldg,SocMember.Wing,SocMember.FlatType,SocMember.FlatNo,SocMember.MemName,SocMember.Sqft, SocBillMaster.* FROM SocBillMaster INNER JOIN SocMember ON SocBillMaster.SocMemId = SocMember.SocMemId WHERE (((SocMember.MemCode)>= '" + lblMemForm.Text.Trim() + "' AND (SocMember.MemCode)<='" + lblMemTo.Text.Trim() + "')) order by SocMember.MemCode asc", selectConnection) : new OleDbDataAdapter("SELECT SocMember.SocMemId,SocMember.MemCode,SocMember.Bldg,SocMember.Wing,SocMember.FlatType,SocMember.FlatNo,SocMember.MemName,SocMember.Sqft, SocBillMaster.* FROM SocBillMaster INNER JOIN SocMember ON SocBillMaster.SocMemId = SocMember.SocMemId order by SocMember.MemCode asc", selectConnection));
		DataTable dataTable = new DataTable("SocBillMaster");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 400;
		if (DataGridView1.RowCount == 0)
		{
			Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			btnUpdate.Enabled = false;
		}
		else
		{
			btnUpdate.Enabled = true;
		}
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.ColumnCount = 8;
		DataGridView3.RowCount = DataGridView1.RowCount;
		DataGridView3.Columns[0].Visible = false;
		DataGridView3.Columns[1].HeaderText = " Code ";
		DataGridView3.Columns[1].Width = 70;
		DataGridView3.Columns[1].Frozen = true;
		DataGridView3.Columns[2].Visible = false;
		DataGridView3.Columns[3].Visible = false;
		DataGridView3.Columns[4].Visible = false;
		DataGridView3.Columns[5].Visible = false;
		DataGridView3.Columns[6].HeaderText = " Name ";
		DataGridView3.Columns[6].Width = 400;
		DataGridView3.Columns[6].Frozen = true;
		DataGridView3.Columns[7].HeaderText = " Sq.ft. ";
		DataGridView3.Columns[7].HeaderText = " Sq.ft. ";
		DataGridView3.Columns[7].HeaderText = " Sq.ft. ";
		DataGridView3.Columns[0].ReadOnly = true;
		DataGridView3.Columns[1].ReadOnly = true;
		DataGridView3.Columns[2].ReadOnly = true;
		DataGridView3.Columns[3].ReadOnly = true;
		DataGridView3.Columns[4].ReadOnly = true;
		DataGridView3.Columns[5].ReadOnly = true;
		DataGridView3.Columns[6].ReadOnly = true;
		DataGridView3.Columns[7].ReadOnly = false;
		checked
		{
			int num = DataGridView1.RowCount - 1;
			i = 0;
			while (true)
			{
				int num2 = i;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				htot = 0.0;
				DataGridView3.Rows[i].Cells[0].Value = DataGridView1.Rows[i].Cells[0].Value.ToString();
				DataGridView3.Rows[i].Cells[1].Value = DataGridView1.Rows[i].Cells[1].Value.ToString();
				DataGridView3.Rows[i].Cells[2].Value = DataGridView1.Rows[i].Cells[2].Value.ToString();
				DataGridView3.Rows[i].Cells[3].Value = DataGridView1.Rows[i].Cells[3].Value.ToString();
				DataGridView3.Rows[i].Cells[4].Value = DataGridView1.Rows[i].Cells[4].Value.ToString();
				DataGridView3.Rows[i].Cells[5].Value = DataGridView1.Rows[i].Cells[5].Value.ToString();
				DataGridView3.Rows[i].Cells[6].Value = DataGridView1.Rows[i].Cells[6].Value.ToString();
				DataGridView3.Rows[i].Cells[7].Value = DataGridView1.Rows[i].Cells[7].Value.ToString();
				i++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void DataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}
}
