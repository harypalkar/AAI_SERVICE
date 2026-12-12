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
public class frmMember : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("txtSearchbox")]
	private TextBox _txtSearchbox;

	[AccessedThroughProperty("btnok")]
	private Button _btnok;

	[AccessedThroughProperty("lblSearchType")]
	private Label _lblSearchType;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("btnShowDetail")]
	private Button _btnShowDetail;

	private int SearchType;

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

	internal virtual Button btnShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowDetail_Click;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click -= value2;
			}
			_btnShowDetail = value;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click += value2;
			}
		}
	}

	public frmMember()
	{
		base.Load += frmMember_Load;
		base.KeyDown += frmMember_KeyDown;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMember));
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.txtSearchbox = new System.Windows.Forms.TextBox();
		this.btnok = new System.Windows.Forms.Button();
		this.lblSearchType = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.btnPrint = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.btnShowDetail = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnAdd;
		System.Drawing.Point location = new System.Drawing.Point(227, 530);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnAdd.TabIndex = 3;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(332, 531);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Text = "A&lter";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(437, 531);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 5;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(749, 531);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnExit.TabIndex = 7;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.txtSearchbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSearchbox;
		location = new System.Drawing.Point(153, 14);
		textBox.Location = location;
		this.txtSearchbox.Name = "txtSearchbox";
		System.Windows.Forms.TextBox textBox2 = this.txtSearchbox;
		size = new System.Drawing.Size(84, 21);
		textBox2.Size = size;
		this.txtSearchbox.TabIndex = 0;
		this.btnok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnok;
		location = new System.Drawing.Point(123, 530);
		button9.Location = location;
		this.btnok.Name = "btnok";
		System.Windows.Forms.Button button10 = this.btnok;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnok.TabIndex = 2;
		this.btnok.Text = "&Select";
		this.btnok.UseVisualStyleBackColor = true;
		this.lblSearchType.AutoSize = true;
		this.lblSearchType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblSearchType;
		location = new System.Drawing.Point(45, 17);
		label.Location = location;
		this.lblSearchType.Name = "lblSearchType";
		System.Windows.Forms.Label label2 = this.lblSearchType;
		size = new System.Drawing.Size(94, 15);
		label2.Size = size;
		this.lblSearchType.TabIndex = 7;
		this.lblSearchType.Text = "Search By Code";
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
		location = new System.Drawing.Point(46, 49);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(900, 474);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 1;
		this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnPrint;
		location = new System.Drawing.Point(542, 531);
		button11.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button12 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnPrint.TabIndex = 6;
		this.btnPrint.Text = "&Print List";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(283, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(660, 15);
		label4.Size = size;
		this.Label1.TabIndex = 20;
		this.Label1.Text = " F3 - Namewise List   ||   F4 - CodeWise List    ||   Tab - Next Field  ||  Shift + Tab - Prev. Field    ||   Ctrl + Tab - Exit from Grid";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button2;
		location = new System.Drawing.Point(783, 422);
		button13.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button14 = this.Button2;
		size = new System.Drawing.Size(35, 30);
		button14.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.btnShowDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnShowDetail;
		location = new System.Drawing.Point(644, 531);
		button15.Location = location;
		this.btnShowDetail.Name = "btnShowDetail";
		System.Windows.Forms.Button button16 = this.btnShowDetail;
		size = new System.Drawing.Size(99, 33);
		button16.Size = size;
		this.btnShowDetail.TabIndex = 84;
		this.btnShowDetail.Text = "S&how Detail";
		this.btnShowDetail.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.btnShowDetail);
		this.Controls.Add(this.Label1);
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
		this.Name = "frmMember";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmMember_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMember_Load(object sender, EventArgs e)
	{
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
		if (MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount == 0)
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
		DataGridView2.ColumnCount = 13;
		DataGridView2.RowCount = 0;
		DataGridView2.Columns[0].Visible = false;
		if (Operators.CompareString(lblSearchType.Text, "Search By Name", false) == 0)
		{
			SearchType = 14;
		}
		else
		{
			SearchType = 7;
		}
		checked
		{
			if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
			{
				int num = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataGridView2.Rows.Add();
					DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[0].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[7].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[8].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[9].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[10].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[11].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[14].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[15].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[16].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[2].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[10].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[3].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[11].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[4].Value.ToString().Trim();
					DataGridView2.Rows[num2].Cells[12].Value = Operators.AddObject(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[34].Value, MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[35].Value);
					num2++;
				}
				DataGridView2.ClearSelection();
			}
			else
			{
				int num5 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num2 = 0;
				int num7 = default(int);
				while (true)
				{
					int num6 = num2;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
					{
						DataGridView2.Rows.Add();
						DataGridView2.Rows[num7].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[0].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[7].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[8].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[9].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[10].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[11].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[14].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[15].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[16].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[2].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[10].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[3].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[11].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[4].Value.ToString().Trim();
						DataGridView2.Rows[num7].Cells[12].Value = Operators.AddObject(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[34].Value, MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[35].Value);
						num7++;
						if (num7 == 1)
						{
							int num8 = num2;
						}
					}
					num2++;
				}
			}
			DataGridView2.Columns[1].HeaderText = "Code";
			DataGridView2.Columns[2].HeaderText = "Bldg.";
			DataGridView2.Columns[3].HeaderText = "Wing";
			DataGridView2.Columns[4].HeaderText = "Type";
			DataGridView2.Columns[5].HeaderText = "No.";
			DataGridView2.Columns[6].HeaderText = "Name1";
			DataGridView2.Columns[7].HeaderText = "Name2";
			DataGridView2.Columns[8].HeaderText = "Name3";
			DataGridView2.Columns[12].HeaderText = "Balance";
			DataGridView2.Columns[2].Width = 100;
			DataGridView2.Columns[3].Width = 50;
			DataGridView2.Columns[4].Width = 100;
			DataGridView2.Columns[5].Width = 100;
			DataGridView2.Columns[6].Width = 500;
			DataGridView2.Columns[7].Visible = false;
			DataGridView2.Columns[8].Visible = false;
			DataGridView2.Columns[9].Visible = false;
			DataGridView2.Columns[10].Visible = false;
			DataGridView2.Columns[11].Visible = false;
			DataGridView2.Columns[12].Visible = false;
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
			frmMemberdetails frmMemberdetails2 = new frmMemberdetails();
			frmMemberdetails2.Text = " New Member Creation ";
			frmMemberdetails2.btnSave.Text = "&Save";
			frmMemberdetails2.ShowDialog();
			frmMemberdetails2 = null;
			MyProject.Forms.frmConstantGrid.Refresh();
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			txtSearchbox.Text = "";
			GetFillGrid();
			txtSearchbox.Focus();
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				frmMemberdetails frmMemberdetails2 = new frmMemberdetails();
				frmMemberdetails2.Text = " Member Update ";
				frmMemberdetails2.btnSave.Text = "&Update";
				frmMemberdetails2.ShowDialog();
				frmMemberdetails2 = null;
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
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.loginLevel, "1", false) == 0)
		{
			if (DataGridView2.SelectedRows.Count == 1)
			{
				frmMemberdetails frmMemberdetails2 = new frmMemberdetails();
				frmMemberdetails2.Text = " Member Delete ";
				frmMemberdetails2.btnSave.Text = "&Delete";
				frmMemberdetails2.ShowDialog();
				frmMemberdetails2 = null;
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
		}
		if (e.KeyCode == Keys.F3)
		{
			lblSearchType.Text = "Search By Name";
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
				SearchType = 14;
			}
			else
			{
				SearchType = 7;
			}
			if (Operators.CompareString(txtSearchbox.Text, "", false) == 0)
			{
				int num6 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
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
					DataGridView2.Rows[num7].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[0].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[7].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[8].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[9].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[10].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[11].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[14].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[15].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[16].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[2].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[10].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[3].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[11].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[4].Value.ToString().Trim();
					DataGridView2.Rows[num7].Cells[12].Value = Operators.AddObject(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[34].Value, MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[35].Value);
					num7++;
				}
				DataGridView2.ClearSelection();
				return;
			}
			int num9 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num10 = 0;
			int num15 = default(int);
			while (true)
			{
				int num11 = num10;
				int num4 = num9;
				if (num11 > num4)
				{
					break;
				}
				if (SearchType == 14)
				{
					int num12 = Strings.Len(MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[SearchType].Value.ToString().Trim()) - 1;
					int num13 = 1;
					while (true)
					{
						int num14 = num13;
						num4 = num12;
						if (num14 > num4)
						{
							break;
						}
						if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[SearchType].Value.ToString().Trim(), num13, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
						{
							DataGridView2.Rows.Add();
							DataGridView2.Rows[num15].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[0].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[7].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[8].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[9].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[10].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[11].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[14].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[15].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[16].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[2].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[10].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[3].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[11].Value = MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[4].Value.ToString().Trim();
							DataGridView2.Rows[num15].Cells[12].Value = Operators.AddObject(MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[34].Value, MyProject.Forms.frmConstantGrid.DataGridViewMemberName.Rows[num10].Cells[35].Value);
							num15++;
							if (num15 == 1)
							{
								num5 = num10;
							}
						}
						num13++;
					}
				}
				else if (Strings.InStr(Strings.UCase(Strings.Trim(txtSearchbox.Text)), Strings.UCase(Strings.Mid(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[SearchType].Value.ToString().Trim(), 1, Strings.Len(txtSearchbox.Text))), (CompareMethod)0) == 1)
				{
					DataGridView2.Rows.Add();
					DataGridView2.Rows[num15].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[0].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[7].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[8].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[9].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[10].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[11].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[14].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[7].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[15].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[8].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[16].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[9].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[2].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[10].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[3].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[11].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[4].Value.ToString().Trim();
					DataGridView2.Rows[num15].Cells[12].Value = Operators.AddObject(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[34].Value, MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num10].Cells[35].Value);
					num15++;
					if (num15 == 1)
					{
						num5 = num10;
					}
				}
				num10++;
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
		MyProject.Forms.frmReportMemSignList.ShowDialog();
		MyProject.Forms.frmReportMemSignList = null;
	}

	private void DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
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
				frmMemberdetails frmMemberdetails2 = new frmMemberdetails();
				frmMemberdetails2.Text = " Member Update ";
				frmMemberdetails2.btnSave.Text = "&Update";
				frmMemberdetails2.ShowDialog();
				frmMemberdetails2 = null;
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
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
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
				frmMemberdetails frmMemberdetails2 = new frmMemberdetails();
				frmMemberdetails2.Text = " Member Update ";
				frmMemberdetails2.btnSave.Text = "&Update";
				frmMemberdetails2.ShowDialog();
				frmMemberdetails2 = null;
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

	private void btnShowDetail_Click(object sender, EventArgs e)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (DataGridView2.SelectedRows.Count == 1)
		{
			frmMemberShowdetails frmMemberShowdetails2 = new frmMemberShowdetails();
			frmMemberShowdetails2.Text = " Member Details ";
			frmMemberShowdetails2.btnSave.Text = "&Update";
			frmMemberShowdetails2.ShowDialog();
			frmMemberShowdetails2 = null;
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
