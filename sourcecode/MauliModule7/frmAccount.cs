using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmAccount : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("lblSearchType")]
	private Label _lblSearchType;

	[AccessedThroughProperty("btnok")]
	private Button _btnok;

	[AccessedThroughProperty("txtSearchbox")]
	private TextBox _txtSearchbox;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblAccountType")]
	private Label _lblAccountType;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	private int SearchType;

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

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDelete_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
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

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
		}
	}

	internal virtual Label lblSearchType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchType = value;
		}
	}

	internal virtual Button btnok
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnok;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnok_Click;
			if (_btnok != null)
			{
				_btnok.Click -= value2;
			}
			_btnok = value;
			if (_btnok != null)
			{
				_btnok.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSearchbox
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchbox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSearchbox_TextChanged;
			KeyEventHandler value3 = txtSearchbox_KeyDown;
			if (_txtSearchbox != null)
			{
				_txtSearchbox.TextChanged -= value2;
				_txtSearchbox.KeyDown -= value3;
			}
			_txtSearchbox = value;
			if (_txtSearchbox != null)
			{
				_txtSearchbox.TextChanged += value2;
				_txtSearchbox.KeyDown += value3;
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
			KeyEventHandler value2 = DataGridView2_KeyDown;
			DataGridViewCellEventHandler value3 = DataGridView2_CellDoubleClick;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown -= value2;
				_DataGridView2.CellDoubleClick -= value3;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.KeyDown += value2;
				_DataGridView2.CellDoubleClick += value3;
			}
		}
	}

	internal virtual Label lblAccountType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountType = value;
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

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	public frmAccount()
	{
		base.KeyDown += frmAccount_KeyDown;
		base.Load += frmAccount_Load;
		__ENCAddToList(this);
		SearchType = 7;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmAccount));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.lblSearchType = new System.Windows.Forms.Label();
		this.btnok = new System.Windows.Forms.Button();
		this.txtSearchbox = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblAccountType = new System.Windows.Forms.Label();
		this.btnPrint = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(784, 530);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 7;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(469, 529);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnDelete.TabIndex = 5;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(364, 529);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Text = "A&lter";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(259, 529);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 3;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.lblSearchType.AutoSize = true;
		this.lblSearchType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblSearchType;
		location = new System.Drawing.Point(43, 13);
		label.Location = location;
		this.lblSearchType.Name = "lblSearchType";
		System.Windows.Forms.Label label2 = this.lblSearchType;
		size = new System.Drawing.Size(106, 16);
		label2.Size = size;
		this.lblSearchType.TabIndex = 15;
		this.lblSearchType.Text = "Search By Code";
		this.btnok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnok;
		location = new System.Drawing.Point(155, 530);
		button9.Location = location;
		this.btnok.Name = "btnok";
		System.Windows.Forms.Button button10 = this.btnok;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnok.TabIndex = 2;
		this.btnok.Text = "&Select";
		this.btnok.UseVisualStyleBackColor = true;
		this.txtSearchbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSearchbox;
		location = new System.Drawing.Point(155, 10);
		textBox.Location = location;
		this.txtSearchbox.Name = "txtSearchbox";
		System.Windows.Forms.TextBox textBox2 = this.txtSearchbox;
		size = new System.Drawing.Size(95, 22);
		textBox2.Size = size;
		this.txtSearchbox.TabIndex = 0;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		location = new System.Drawing.Point(46, 45);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(900, 475);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 1;
		this.lblAccountType.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblAccountType;
		location = new System.Drawing.Point(3, 44);
		label3.Location = location;
		this.lblAccountType.Name = "lblAccountType";
		System.Windows.Forms.Label label4 = this.lblAccountType;
		size = new System.Drawing.Size(18, 13);
		label4.Size = size;
		this.lblAccountType.TabIndex = 16;
		this.lblAccountType.Text = "All";
		this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnPrint;
		location = new System.Drawing.Point(574, 529);
		button11.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button12 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnPrint.TabIndex = 6;
		this.btnPrint.Text = "&Print List";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.lblAccountType);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(13, 382);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(27, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 18;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(287, 12);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(672, 15);
		label6.Size = size;
		this.Label1.TabIndex = 19;
		this.Label1.Text = "    F3 - Namewise List   ||   F4 - CodeWise List    ||   Tab - Next Field  ||  Shift + Tab - Prev. Field    ||    Ctrl + Tab - Exit from Grid";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button2;
		location = new System.Drawing.Point(615, 532);
		button13.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button14 = this.Button2;
		size = new System.Drawing.Size(23, 28);
		button14.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button1;
		location = new System.Drawing.Point(679, 530);
		button15.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button16 = this.Button1;
		size = new System.Drawing.Size(99, 33);
		button16.Size = size;
		this.Button1.TabIndex = 84;
		this.Button1.Text = "S&how Ledger";
		this.Button1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.lblSearchType);
		this.Controls.Add(this.btnok);
		this.Controls.Add(this.txtSearchbox);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAccount";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Account Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmAccount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAccount_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		if (Operators.CompareString(MyProject.Forms.frmConstantGrid.lblGridLocation.Text, "M", false) == 0)
		{
			btnok.Visible = false;
			btnExit.Visible = true;
		}
		else
		{
			btnok.Visible = true;
			btnExit.Visible = false;
		}
		txtSearchbox.Text = "";
		GetFillGrid();
		txtSearchbox.Text = Constant.SearchStr;
		txtSearchbox.Focus();
		txtSearchbox.Select(Strings.Len(txtSearchbox.Text.Trim()), 0);
	}

	public DataSet GetFillGrid()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount == 0)
		{
			Interaction.MsgBox((object)"No Record", (MsgBoxStyle)0, (object)null);
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
		}
		else
		{
			btnUpdate.Enabled = true;
			btnDelete.Enabled = true;
		}
		if (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "1", false) == 0)
		{
			btnAdd.Enabled = true;
		}
		else
		{
			btnAdd.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
		}
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 10;
		DataGridView2.RowCount = 0;
		if (Operators.CompareString(lblSearchType.Text, "Search By Name", false) == 0)
		{
			SearchType = 8;
		}
		else
		{
			SearchType = 7;
		}
		checked
		{
			int num9 = default(int);
			if (Operators.CompareString(lblAccountType.Text, "All", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						int num5 = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num6 = num2;
							int num4 = num5;
							if (num6 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
				}
				else
				{
					int num7 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num8 = num2;
						int num4 = num7;
						if (num8 > num4)
						{
							break;
						}
						if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num9].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[14].Value.ToString().Trim();
							num9++;
							if (num9 == 1)
							{
								int num10 = num2;
							}
						}
						num2++;
					}
				}
			}
			if (Operators.CompareString(lblAccountType.Text, "Cash", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num11 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num12 = num2;
							int num4 = num11;
							if (num12 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						int num13 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num14 = num2;
							int num4 = num13;
							if (num14 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
				}
				else
				{
					int num15 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num16 = num2;
						int num4 = num15;
						if (num16 > num4)
						{
							break;
						}
						if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num9].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num2].Cells[14].Value.ToString().Trim();
							num9++;
							if (num9 == 1)
							{
								int num10 = num2;
							}
						}
						num2++;
					}
				}
			}
			if (Operators.CompareString(lblAccountType.Text, "NonCash", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num17 = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num18 = num2;
							int num4 = num17;
							if (num18 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						int num19 = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num20 = num2;
							int num4 = num19;
							if (num20 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
				}
				else
				{
					int num21 = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num22 = num2;
						int num4 = num21;
						if (num22 > num4)
						{
							break;
						}
						if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num9].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num2].Cells[14].Value.ToString().Trim();
							num9++;
							if (num9 == 1)
							{
								int num10 = num2;
							}
						}
						num2++;
					}
				}
			}
			if (Operators.CompareString(lblAccountType.Text, "Billing", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num23 = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num24 = num2;
							int num4 = num23;
							if (num24 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						int num25 = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num26 = num2;
							int num4 = num25;
							if (num26 <= num4)
							{
								DataGridView2.Rows.Add();
								DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[0].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[7].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[8].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[23].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[24].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[25].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[2].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[3].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[4].Value.ToString().Trim();
								DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[14].Value.ToString().Trim();
								num2++;
								continue;
							}
							break;
						}
					}
				}
				else
				{
					int num27 = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num28 = num2;
						int num4 = num27;
						if (num28 > num4)
						{
							break;
						}
						if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num9].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num9].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num2].Cells[14].Value.ToString().Trim();
							num9++;
							if (num9 == 1)
							{
								int num10 = num2;
							}
						}
						num2++;
					}
				}
			}
			DataGridView2.Columns[0].Visible = false;
			DataGridView2.Columns[1].HeaderText = "Code";
			DataGridView2.Columns[2].HeaderText = "Account";
			DataGridView2.Columns[3].HeaderText = "Main Group";
			DataGridView2.Columns[4].HeaderText = "Group";
			DataGridView2.Columns[9].HeaderText = "Balance";
			DataGridView2.Columns[1].Width = 95;
			DataGridView2.Columns[2].Width = 350;
			DataGridView2.Columns[3].Width = 150;
			DataGridView2.Columns[4].Width = 350;
			DataGridView2.Columns[5].Visible = false;
			DataGridView2.Columns[6].Visible = false;
			DataGridView2.Columns[7].Visible = false;
			DataGridView2.Columns[8].Visible = false;
			DataGridView2.Columns[9].Visible = false;
			DataGridView2.ClearSelection();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			Constant.SearchStat = true;
			frmAccountDetail frmAccountDetail2 = new frmAccountDetail();
			frmAccountDetail2.Text = " New Account Creation ";
			frmAccountDetail2.btnSave.Text = "&Save";
			frmAccountDetail2.ShowDialog();
			frmAccountDetail2 = null;
			MyProject.Forms.frmConstantGrid.Refresh();
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			txtSearchbox.Text = "";
			GetFillGrid();
			txtSearchbox.Focus();
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmAccountDetail frmAccountDetail2 = new frmAccountDetail();
				frmAccountDetail2.Text = " Account Update ";
				frmAccountDetail2.btnSave.Text = "&Update";
				frmAccountDetail2.ShowDialog();
				frmAccountDetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				txtSearchbox.Text = "";
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
			txtSearchbox.Focus();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmAccountDetail frmAccountDetail2 = new frmAccountDetail();
				frmAccountDetail2.Text = " Account Delete ";
				frmAccountDetail2.btnSave.Text = "&Delete";
				frmAccountDetail2.ShowDialog();
				frmAccountDetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
				txtSearchbox.Text = "";
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
			txtSearchbox.Focus();
		}
	}

	private void txtSearchbox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F4)
		{
			lblSearchType.Text = "Search By Code";
			GetFillGrid();
		}
		if (e.KeyCode == Keys.F3)
		{
			lblSearchType.Text = "Search By Name";
			GetFillGrid();
		}
		if (e.KeyCode == Keys.Down && DataGridView2.RowCount > 0)
		{
			DataGridView2.Focus();
			DataGridView2.Rows[0].Selected = true;
		}
		if (e.KeyCode == Keys.Return)
		{
			Constant.SearchStat = true;
			if (DataGridView2.RowCount > 0)
			{
				txtSearchbox.Focus();
				Close();
			}
		}
	}

	private void txtSearchbox_TextChanged(object sender, EventArgs e)
	{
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
				DataGridView2.Rows.Clear();
				num2++;
			}
			int num5 = -1;
			if (Operators.CompareString(lblSearchType.Text, "Search By Name", false) == 0)
			{
				SearchType = 8;
			}
			else
			{
				SearchType = 7;
			}
			int num18 = default(int);
			if (Operators.CompareString(lblAccountType.Text, "All", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num6 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							int num4 = num6;
							if (num8 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num7].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num7].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[14].Value.ToString().Trim();
							num7++;
						}
						DataGridView2.ClearSelection();
					}
					else
					{
						int num9 = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.RowCount - 1;
						int num10 = 0;
						while (true)
						{
							int num11 = num10;
							int num4 = num9;
							if (num11 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num10].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num10].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num10].Cells[14].Value.ToString().Trim();
							num10++;
						}
						DataGridView2.ClearSelection();
					}
				}
				else
				{
					int num12 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
					int num13 = 0;
					while (true)
					{
						int num14 = num13;
						int num4 = num12;
						if (num14 > num4)
						{
							break;
						}
						if (SearchType == 8)
						{
							int num15 = Strings.Len(MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[SearchType].Value.ToString().Trim()) - 1;
							int num16 = 1;
							while (true)
							{
								int num17 = num16;
								num4 = num15;
								if (num17 > num4)
								{
									break;
								}
								if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[SearchType].Value.ToString().Trim(), num16, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
								{
									DataGridView2.Rows.Add();
									DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[0].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[7].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[8].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[23].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[24].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[25].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[2].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[3].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[4].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccountName.Rows[num13].Cells[14].Value.ToString().Trim();
									num18++;
									if (num18 == 1)
									{
										num5 = num13;
									}
								}
								num16++;
							}
						}
						else if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num13].Cells[14].Value.ToString().Trim();
							num18++;
							if (num18 == 1)
							{
								num5 = num13;
							}
						}
						num13++;
					}
					if (num5 == -1)
					{
						DataGridView2.ClearSelection();
					}
					else
					{
						DataGridView2.Rows[0].Selected = true;
					}
				}
			}
			if (Operators.CompareString(lblAccountType.Text, "Cash", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num19 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
						int num20 = 0;
						while (true)
						{
							int num21 = num20;
							int num4 = num19;
							if (num21 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num20].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num20].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num20].Cells[14].Value.ToString().Trim();
							num20++;
						}
						DataGridView2.ClearSelection();
					}
					else
					{
						int num22 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.RowCount - 1;
						int num23 = 0;
						while (true)
						{
							int num24 = num23;
							int num4 = num22;
							if (num24 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num23].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num23].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num23].Cells[14].Value.ToString().Trim();
							num23++;
						}
						DataGridView2.ClearSelection();
					}
				}
				else
				{
					int num25 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
					int num26 = 0;
					while (true)
					{
						int num27 = num26;
						int num4 = num25;
						if (num27 > num4)
						{
							break;
						}
						if (SearchType == 8)
						{
							int num28 = Strings.Len(MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[SearchType].Value.ToString().Trim()) - 1;
							int num29 = 1;
							while (true)
							{
								int num30 = num29;
								num4 = num28;
								if (num30 > num4)
								{
									break;
								}
								if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[SearchType].Value.ToString().Trim(), num29, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
								{
									DataGridView2.Rows.Add();
									DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[0].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[7].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[8].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[23].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[24].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[25].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[2].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[3].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[4].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccountName.Rows[num26].Cells[14].Value.ToString().Trim();
									num18++;
									if (num18 == 1)
									{
										num5 = num26;
									}
								}
								num29++;
							}
						}
						else if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num26].Cells[14].Value.ToString().Trim();
							num18++;
							if (num18 == 1)
							{
								num5 = num26;
							}
						}
						num26++;
					}
					if (num5 == -1)
					{
						DataGridView2.ClearSelection();
					}
					else
					{
						DataGridView2.Rows[0].Selected = true;
					}
				}
			}
			if (Operators.CompareString(lblAccountType.Text, "NonCash", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num31 = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount - 1;
						int num32 = 0;
						while (true)
						{
							int num33 = num32;
							int num4 = num31;
							if (num33 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num32].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num32].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num32].Cells[14].Value.ToString().Trim();
							num32++;
						}
						DataGridView2.ClearSelection();
					}
					else
					{
						int num34 = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.RowCount - 1;
						int num35 = 0;
						while (true)
						{
							int num36 = num35;
							int num4 = num34;
							if (num36 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num35].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num35].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num35].Cells[14].Value.ToString().Trim();
							num35++;
						}
						DataGridView2.ClearSelection();
					}
				}
				else
				{
					int num37 = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.RowCount - 1;
					int num38 = 0;
					while (true)
					{
						int num39 = num38;
						int num4 = num37;
						if (num39 > num4)
						{
							break;
						}
						if (SearchType == 8)
						{
							int num40 = Strings.Len(MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[SearchType].Value.ToString().Trim()) - 1;
							int num41 = 1;
							while (true)
							{
								int num42 = num41;
								num4 = num40;
								if (num42 > num4)
								{
									break;
								}
								if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[SearchType].Value.ToString().Trim(), num41, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
								{
									DataGridView2.Rows.Add();
									DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[0].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[7].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[8].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[23].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[24].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[25].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[2].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[3].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[4].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccountName.Rows[num38].Cells[14].Value.ToString().Trim();
									num18++;
									if (num18 == 1)
									{
										num5 = num38;
									}
								}
								num41++;
							}
						}
						else if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewNonCashAccount.Rows[num38].Cells[14].Value.ToString().Trim();
							num18++;
							if (num18 == 1)
							{
								num5 = num38;
							}
						}
						num38++;
					}
					if (num5 == -1)
					{
						DataGridView2.ClearSelection();
					}
					else
					{
						DataGridView2.Rows[0].Selected = true;
					}
				}
			}
			if (Operators.CompareString(lblAccountType.Text, "Billing", false) == 0)
			{
				if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
				{
					if (SearchType == 7)
					{
						int num43 = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.RowCount - 1;
						int num44 = 0;
						while (true)
						{
							int num45 = num44;
							int num4 = num43;
							if (num45 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num44].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num44].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num44].Cells[14].Value.ToString().Trim();
							num44++;
						}
						DataGridView2.ClearSelection();
					}
					else
					{
						int num46 = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.RowCount - 1;
						int num47 = 0;
						while (true)
						{
							int num48 = num47;
							int num4 = num46;
							if (num48 > num4)
							{
								break;
							}
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num47].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num47].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num47].Cells[14].Value.ToString().Trim();
							num47++;
						}
						DataGridView2.ClearSelection();
					}
				}
				else
				{
					int num49 = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.RowCount - 1;
					int num50 = 0;
					while (true)
					{
						int num51 = num50;
						int num4 = num49;
						if (num51 > num4)
						{
							break;
						}
						if (SearchType == 8)
						{
							int num52 = Strings.Len(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[SearchType].Value.ToString().Trim()) - 1;
							int num53 = 1;
							while (true)
							{
								int num54 = num53;
								num4 = num52;
								if (num54 > num4)
								{
									break;
								}
								if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[SearchType].Value.ToString().Trim(), num53, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
								{
									DataGridView2.Rows.Add();
									DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[0].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[7].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[8].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[23].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[24].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[25].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[2].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[3].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[4].Value.ToString().Trim();
									DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[14].Value.ToString().Trim();
									num18++;
									if (num18 == 1)
									{
										num5 = num50;
									}
								}
								num53++;
							}
						}
						else if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num18].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[23].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[24].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[25].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num18].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewBillingAccount.Rows[num50].Cells[14].Value.ToString().Trim();
							num18++;
							if (num18 == 1)
							{
								num5 = num50;
							}
						}
						num50++;
					}
					if (num5 == -1)
					{
						DataGridView2.ClearSelection();
					}
					else
					{
						DataGridView2.Rows[0].Selected = true;
					}
				}
			}
			if (DataGridView2.RowCount == 0)
			{
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
				btnDelete.Enabled = true;
			}
			if (Operators.CompareString(Constant.loginLevel.ToString().Trim(), "1", false) == 0)
			{
				btnAdd.Enabled = true;
				return;
			}
			btnAdd.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
		}
	}

	private void btnok_Click(object sender, EventArgs e)
	{
		Constant.SearchStat = true;
		if (DataGridView2.RowCount > 0)
		{
			txtSearchbox.Focus();
			Close();
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmreportAccountList.ShowDialog();
		MyProject.Forms.frmreportAccountList = null;
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (btnok.Visible)
		{
			Constant.SearchStat = true;
			if (DataGridView2.RowCount > 0)
			{
				txtSearchbox.Focus();
				Close();
			}
		}
		else if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmAccountDetail frmAccountDetail2 = new frmAccountDetail();
				frmAccountDetail2.Text = " Account Update ";
				frmAccountDetail2.btnSave.Text = "&Update";
				frmAccountDetail2.ShowDialog();
				frmAccountDetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				txtSearchbox.Text = "";
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
			txtSearchbox.Focus();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void DataGridView2_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		e.SuppressKeyPress = true;
		if (btnok.Visible)
		{
			Constant.SearchStat = true;
			if (DataGridView2.RowCount > 0)
			{
				txtSearchbox.Focus();
				Close();
			}
		}
		else if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				Constant.SearchStat = true;
				frmAccountDetail frmAccountDetail2 = new frmAccountDetail();
				frmAccountDetail2.Text = " Account Update ";
				frmAccountDetail2.btnSave.Text = "&Update";
				frmAccountDetail2.ShowDialog();
				frmAccountDetail2 = null;
				MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
				txtSearchbox.Text = "";
			}
			else
			{
				Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
			}
			GetFillGrid();
			txtSearchbox.Focus();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (DataGridView2.SelectedRows.Count == 1)
		{
			Constant.SearchStat = true;
			frmReportAccountLedgerShow frmReportAccountLedgerShow2 = new frmReportAccountLedgerShow();
			frmReportAccountLedgerShow2.ShowDialog();
			frmReportAccountLedgerShow2 = null;
		}
		else
		{
			Interaction.MsgBox((object)Constant.SMsgSelectRecord, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
		}
	}
}
