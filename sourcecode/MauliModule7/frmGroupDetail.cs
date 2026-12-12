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
public class frmGroupDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtGrpName")]
	private TextBox _txtGrpName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("cmbMainGroup")]
	private ComboBox _cmbMainGroup;

	[AccessedThroughProperty("lblGroupId")]
	private Label _lblGroupId;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("grpMarathi")]
	private GroupBox _grpMarathi;

	[AccessedThroughProperty("txtMarName")]
	private TextBox _txtMarName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("chkGroupTotal")]
	private CheckBox _chkGroupTotal;

	private int mainid;

	private int i;

	private int j;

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

	internal virtual TextBox txtGrpName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGrpName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtGrpName_KeyDown;
			if (_txtGrpName != null)
			{
				_txtGrpName.KeyDown -= value2;
			}
			_txtGrpName = value;
			if (_txtGrpName != null)
			{
				_txtGrpName.KeyDown += value2;
			}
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

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbMainGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMainGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbMainGroup_KeyDown;
			if (_cmbMainGroup != null)
			{
				_cmbMainGroup.KeyDown -= value2;
			}
			_cmbMainGroup = value;
			if (_cmbMainGroup != null)
			{
				_cmbMainGroup.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroupId = value;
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

	internal virtual GroupBox grpMarathi
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMarathi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMarathi = value;
		}
	}

	internal virtual TextBox txtMarName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMarName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMarName = value;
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

	internal virtual CheckBox chkGroupTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGroupTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGroupTotal = value;
		}
	}

	[DebuggerNonUserCode]
	public frmGroupDetail()
	{
		base.KeyDown += frmGroupDetail_KeyDown;
		base.Load += frmGroupDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmGroupDetail));
		this.Label1 = new System.Windows.Forms.Label();
		this.txtGrpName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.cmbMainGroup = new System.Windows.Forms.ComboBox();
		this.lblGroupId = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpMarathi = new System.Windows.Forms.GroupBox();
		this.txtMarName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.chkGroupTotal = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		this.grpMarathi.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(83, 170);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(85, 16);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Group Name";
		this.txtGrpName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtGrpName;
		location = new System.Drawing.Point(215, 163);
		textBox.Location = location;
		this.txtGrpName.MaxLength = 80;
		this.txtGrpName.Name = "txtGrpName";
		System.Windows.Forms.TextBox textBox2 = this.txtGrpName;
		size = new System.Drawing.Size(261, 22);
		textBox2.Size = size;
		this.txtGrpName.TabIndex = 0;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(83, 265);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(117, 16);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Main Group Name";
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(315, 473);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 3;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(188, 473);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 2;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.cmbMainGroup.DisplayMember = "Assets";
		this.cmbMainGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbMainGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbMainGroup.FormattingEnabled = true;
		this.cmbMainGroup.Items.AddRange(new object[4] { "Assets", "Liabilities", "Income", "Expenditure" });
		System.Windows.Forms.ComboBox comboBox = this.cmbMainGroup;
		location = new System.Drawing.Point(215, 257);
		comboBox.Location = location;
		this.cmbMainGroup.Name = "cmbMainGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbMainGroup;
		size = new System.Drawing.Size(261, 24);
		comboBox2.Size = size;
		this.cmbMainGroup.TabIndex = 1;
		this.lblGroupId.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblGroupId;
		location = new System.Drawing.Point(69, 19);
		label5.Location = location;
		this.lblGroupId.Name = "lblGroupId";
		System.Windows.Forms.Label label6 = this.lblGroupId;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.lblGroupId.TabIndex = 12;
		this.lblGroupId.Text = "0";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(46, 25);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 13;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 50);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(46, 20);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 14;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 75);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(46, 19);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 15;
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblGroupId);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(492, 12);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(88, 94);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 16;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(389, 474);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpMarathi.Controls.Add(this.txtMarName);
		this.grpMarathi.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox3 = this.grpMarathi;
		location = new System.Drawing.Point(58, 191);
		groupBox3.Location = location;
		this.grpMarathi.Name = "grpMarathi";
		System.Windows.Forms.GroupBox groupBox4 = this.grpMarathi;
		size = new System.Drawing.Size(445, 57);
		groupBox4.Size = size;
		this.grpMarathi.TabIndex = 86;
		this.grpMarathi.TabStop = false;
		this.grpMarathi.Text = "Marathi Name";
		this.txtMarName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMarName;
		location = new System.Drawing.Point(158, 17);
		textBox3.Location = location;
		this.txtMarName.MaxLength = 80;
		this.txtMarName.Name = "txtMarName";
		System.Windows.Forms.TextBox textBox4 = this.txtMarName;
		size = new System.Drawing.Size(261, 22);
		textBox4.Size = size;
		this.txtMarName.TabIndex = 2;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(26, 24);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(85, 16);
		label8.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "Group Name";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(83, 290);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(79, 16);
		label10.Size = size;
		this.Label4.TabIndex = 88;
		this.Label4.Text = "Group Total";
		this.chkGroupTotal.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkGroupTotal;
		location = new System.Drawing.Point(216, 292);
		checkBox.Location = location;
		this.chkGroupTotal.Name = "chkGroupTotal";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGroupTotal;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkGroupTotal.TabIndex = 89;
		this.chkGroupTotal.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.chkGroupTotal);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.grpMarathi);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.cmbMainGroup);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtGrpName);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmGroupDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Group Detail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.grpMarathi.ResumeLayout(false);
		this.grpMarathi.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			DialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Delete Record", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
		}
		else
		{
			DialogResult = DialogResult.Yes;
		}
		if (DialogResult != DialogResult.Yes)
		{
			return;
		}
		if (Operators.CompareString(txtGrpName.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
			txtGrpName.Focus();
			return;
		}
		if (Operators.CompareString(cmbMainGroup.Text, "Assets", false) == 0)
		{
			mainid = 1;
		}
		else if (Operators.CompareString(cmbMainGroup.Text, "Liabilities", false) == 0)
		{
			mainid = 2;
		}
		else if (Operators.CompareString(cmbMainGroup.Text, "Income", false) == 0)
		{
			mainid = 3;
		}
		else if (Operators.CompareString(cmbMainGroup.Text, "Expenditure", false) == 0)
		{
			mainid = 4;
		}
		else
		{
			mainid = 0;
		}
		if (mainid == 0)
		{
			Interaction.MsgBox((object)"Please Select the Main Group", (MsgBoxStyle)0, (object)null);
			cmbMainGroup.Focus();
			return;
		}
		checked
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				j = 0;
				int num = MyProject.Forms.frmGroup.DataGridView1.RowCount - 1;
				i = 0;
				while (true)
				{
					int num2 = i;
					int num3 = num;
					if (num2 > num3)
					{
						break;
					}
					if (Operators.CompareString(Strings.Trim(txtGrpName.Text) + Conversion.Str((object)mainid).Trim(), MyProject.Forms.frmGroup.DataGridView1.Rows[i].Cells[1].Value.ToString().Trim() + MyProject.Forms.frmGroup.DataGridView1.Rows[i].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						j++;
					}
					i++;
				}
				if (j >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Group", (MsgBoxStyle)0, (object)null);
					txtGrpName.Focus();
					return;
				}
				txtGrpName.Text = txtGrpName.Text.ToString().Replace("'", "''");
				txtMarName.Text = txtMarName.Text.ToString().Replace("'", "''");
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = "Insert Into SocGroup (GrpName, Grpmarname, GrpMainId , GrpType, GrpPrimaryName, Grpsubtotal) values ('" + txtGrpName.Text.Trim() + "','" + txtMarName.Text.Trim() + "','" + Conversions.ToString(mainid) + "','1','" + txtGrpName.Text.Trim() + "','" + chkGroupTotal.Checked.ToString().Trim() + "')";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "update SocGroup set GrpPrimaryId = SocGroupId where GrpName ='" + txtGrpName.Text.Trim() + "' and GrpMainId =" + Conversions.ToString(mainid) + " ";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
				Interaction.MsgBox((object)"Group Added", (MsgBoxStyle)0, (object)null);
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				j = 0;
				int num4 = MyProject.Forms.frmGroup.DataGridView1.RowCount - 1;
				i = 0;
				while (true)
				{
					int num5 = i;
					int num3 = num4;
					if (num5 > num3)
					{
						break;
					}
					if (Operators.CompareString(Strings.Trim(txtGrpName.Text) + Conversion.Str((object)mainid).Trim(), MyProject.Forms.frmGroup.DataGridView1.Rows[i].Cells[1].Value.ToString().Trim() + MyProject.Forms.frmGroup.DataGridView1.Rows[i].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(lblGroupId.Text.Trim(), MyProject.Forms.frmGroup.DataGridView1.Rows[i].Cells[0].Value.ToString().Trim(), false) != 0)
					{
						j++;
					}
					i++;
				}
				if (j >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Group", (MsgBoxStyle)0, (object)null);
					txtGrpName.Focus();
					return;
				}
				txtGrpName.Text = txtGrpName.Text.ToString().Replace("'", "''");
				txtMarName.Text = txtMarName.Text.ToString().Replace("'", "''");
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText2 = "update SocGroup set GrpName ='" + txtGrpName.Text.Trim() + "' ,Grpmarname ='" + txtMarName.Text.Trim() + "' ,GrpMainId ='" + Conversions.ToString(mainid) + "',GrpPrimaryName ='" + txtGrpName.Text.Trim() + "',Grpsubtotal ='" + chkGroupTotal.Checked.ToString().Trim() + "' where SocGroupId =" + Conversions.ToString(Conversion.Val(lblGroupId.Text.Trim())) + "";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection2.Close();
				cmdText2 = "update SocGroup set GrpPrimaryName ='" + txtGrpName.Text.Trim() + "' ,GrpMainId ='" + Conversions.ToString(mainid) + "' where GrpPrimaryId =" + Conversions.ToString(Conversion.Val(lblGroupId.Text.Trim())) + "";
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection2.Close();
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string text = "N";
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpMainId, SocGroup.GrpPrimaryId, SocGroup.GrpType, SocGroup.GrpPrimaryName, SocGroup.Grpmarname, SocGroup.Grpsubtotal FROM SocGroup WHERE (GrpPrimaryId = " + Conversions.ToString(Conversion.Val(lblGroupId.Text)) + ") order by SocGroupId asc", oleDbConnection3);
				DataTable dataTable = new DataTable("SocGroup");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView1.DataSource = dataTable;
				DataGridView1.ReadOnly = true;
				DataGridView1.RowHeadersVisible = false;
				DataGridView1.AllowUserToAddRows = false;
				if (DataGridView1.RowCount > 1)
				{
					Interaction.MsgBox((object)"Cannot Delete Group related with other Group", (MsgBoxStyle)0, (object)null);
					text = "Y";
				}
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection3);
				DataTable dataTable2 = new DataTable("SocInfo");
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView2.DataSource = dataTable2;
				DataGridView2.ReadOnly = true;
				DataGridView2.RowHeadersVisible = false;
				DataGridView2.AllowUserToAddRows = false;
				if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(lblGroupId.Text), DataGridView2.Rows[0].Cells[3].Value, false))
				{
					Interaction.MsgBox((object)"Cannot Delete remove from Defalt Cash or Bank in society master", (MsgBoxStyle)0, (object)null);
					text = "Y";
				}
				if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(lblGroupId.Text), DataGridView2.Rows[0].Cells[5].Value, false))
				{
					Interaction.MsgBox((object)"Cannot Delete remove from Defalt Sundry Debtor in society master", (MsgBoxStyle)0, (object)null);
					text = "Y";
				}
				if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(lblGroupId.Text), DataGridView2.Rows[0].Cells[6].Value, false))
				{
					Interaction.MsgBox((object)"Cannot Delete remove from Defalt Sundry Creditor in society master", (MsgBoxStyle)0, (object)null);
					text = "Y";
				}
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocAccountMain WHERE (SocSubGroupId = " + Conversions.ToString(Conversion.Val(lblGroupId.Text)) + ") order by SocSubGroupId asc", oleDbConnection3);
				DataTable dataTable3 = new DataTable("SocAccountMain");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView3.DataSource = dataTable3;
				DataGridView3.ReadOnly = true;
				DataGridView3.RowHeadersVisible = false;
				DataGridView3.AllowUserToAddRows = false;
				if (DataGridView3.RowCount > 0)
				{
					Interaction.MsgBox((object)"Cannot Delete Group related with Account", (MsgBoxStyle)0, (object)null);
					text = "Y";
				}
				if (Operators.CompareString(text, "N", false) == 0)
				{
					string cmdText3 = "Delete From SocGroup where SocGroupId =" + Conversions.ToString(Conversion.Val(lblGroupId.Text.Trim())) + "";
					OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText3, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand5.ExecuteNonQuery();
					oleDbConnection3.Close();
				}
				Close();
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmGroupDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmGroupDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
		{
			cmbMainGroup.Enabled = false;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			cmbMainGroup.Enabled = true;
		}
		if (Operators.CompareString(Constant.SocMarathi, "Y", false) == 0)
		{
			grpMarathi.Visible = true;
		}
		else
		{
			grpMarathi.Visible = false;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtGrpName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				btnSave.Focus();
			}
			else
			{
				cmbMainGroup.Focus();
			}
		}
	}

	private void cmbMainGroup_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
