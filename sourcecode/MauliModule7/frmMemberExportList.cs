using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MauliModule7.My;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmMemberExportList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox5")]
	private System.Windows.Forms.GroupBox _GroupBox5;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("txtMemCodeFrom")]
	private System.Windows.Forms.TextBox _txtMemCodeFrom;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("btnListTo")]
	private System.Windows.Forms.Button _btnListTo;

	[AccessedThroughProperty("txtMemCodeTo")]
	private System.Windows.Forms.TextBox _txtMemCodeTo;

	[AccessedThroughProperty("btnListFrom")]
	private System.Windows.Forms.Button _btnListFrom;

	[AccessedThroughProperty("btnExport")]
	private System.Windows.Forms.Button _btnExport;

	[AccessedThroughProperty("grpVisible")]
	private System.Windows.Forms.GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnPreviewForm")]
	private System.Windows.Forms.Button _btnPreviewForm;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("btnCancle")]
	private System.Windows.Forms.Button _btnCancle;

	internal virtual System.Windows.Forms.GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox txtMemCodeFrom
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

	internal virtual System.Windows.Forms.Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual System.Windows.Forms.Button btnListTo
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

	internal virtual System.Windows.Forms.TextBox txtMemCodeTo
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

	internal virtual System.Windows.Forms.Button btnListFrom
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

	internal virtual System.Windows.Forms.Button btnExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExport_Click;
			if (_btnExport != null)
			{
				_btnExport.Click -= value2;
			}
			_btnExport = value;
			if (_btnExport != null)
			{
				_btnExport.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox grpVisible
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

	internal virtual System.Windows.Forms.Button btnPreviewForm
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPreviewForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPreviewForm_Click;
			if (_btnPreviewForm != null)
			{
				_btnPreviewForm.Click -= value2;
			}
			_btnPreviewForm = value;
			if (_btnPreviewForm != null)
			{
				_btnPreviewForm.Click += value2;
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

	internal virtual System.Windows.Forms.Button btnCancle
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancle_Click;
			if (_btnCancle != null)
			{
				_btnCancle.Click -= value2;
			}
			_btnCancle = value;
			if (_btnCancle != null)
			{
				_btnCancle.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMemberExportList()
	{
		base.Load += frmMemberExportList_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemberExportList));
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtMemCodeFrom = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnListTo = new System.Windows.Forms.Button();
		this.txtMemCodeTo = new System.Windows.Forms.TextBox();
		this.btnListFrom = new System.Windows.Forms.Button();
		this.btnExport = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnPreviewForm = new System.Windows.Forms.Button();
		this.btnCancle = new System.Windows.Forms.Button();
		this.GroupBox5.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.GroupBox5.Controls.Add(this.Label6);
		this.GroupBox5.Controls.Add(this.txtMemCodeFrom);
		this.GroupBox5.Controls.Add(this.Label7);
		this.GroupBox5.Controls.Add(this.btnListTo);
		this.GroupBox5.Controls.Add(this.txtMemCodeTo);
		this.GroupBox5.Controls.Add(this.btnListFrom);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		System.Drawing.Point location = new System.Drawing.Point(12, 57);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		System.Drawing.Size size = new System.Drawing.Size(255, 51);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 7;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Member Range";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(139, 25);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(20, 13);
		label2.Size = size;
		this.Label6.TabIndex = 97;
		this.Label6.Text = "To";
		this.txtMemCodeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMemCodeFrom;
		location = new System.Drawing.Point(49, 20);
		textBox.Location = location;
		this.txtMemCodeFrom.Name = "txtMemCodeFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtMemCodeFrom;
		size = new System.Drawing.Size(68, 20);
		textBox2.Size = size;
		this.txtMemCodeFrom.TabIndex = 7;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label7.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(10, 25);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.Label7.TabIndex = 96;
		this.Label7.Text = "From";
		this.btnListTo.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnListTo;
		location = new System.Drawing.Point(231, 21);
		button.Location = location;
		this.btnListTo.Name = "btnListTo";
		System.Windows.Forms.Button button2 = this.btnListTo;
		size = new System.Drawing.Size(22, 21);
		button2.Size = size;
		this.btnListTo.TabIndex = 10;
		this.btnListTo.Text = "v";
		this.btnListTo.UseVisualStyleBackColor = false;
		this.txtMemCodeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtMemCodeTo;
		location = new System.Drawing.Point(162, 22);
		textBox3.Location = location;
		this.txtMemCodeTo.Name = "txtMemCodeTo";
		System.Windows.Forms.TextBox textBox4 = this.txtMemCodeTo;
		size = new System.Drawing.Size(70, 20);
		textBox4.Size = size;
		this.txtMemCodeTo.TabIndex = 9;
		this.btnListFrom.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnListFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnListFrom;
		location = new System.Drawing.Point(116, 19);
		button3.Location = location;
		this.btnListFrom.Name = "btnListFrom";
		System.Windows.Forms.Button button4 = this.btnListFrom;
		size = new System.Drawing.Size(23, 21);
		button4.Size = size;
		this.btnListFrom.TabIndex = 8;
		this.btnListFrom.Text = "v";
		this.btnListFrom.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button button5 = this.btnExport;
		location = new System.Drawing.Point(29, 211);
		button5.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button6 = this.btnExport;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnExport.TabIndex = 98;
		this.btnExport.Text = "Export List";
		this.btnExport.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpVisible;
		location = new System.Drawing.Point(12, 12);
		groupBox3.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox4 = this.grpVisible;
		size = new System.Drawing.Size(253, 36);
		groupBox4.Size = size;
		this.grpVisible.TabIndex = 99;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView3;
		location = new System.Drawing.Point(144, 12);
		dataGridView.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView3;
		size = new System.Drawing.Size(16, 19);
		dataGridView2.Size = size;
		this.DataGridView3.TabIndex = 102;
		this.DataGridView3.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(118, 9);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(16, 19);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 101;
		this.DataGridView2.TabStop = false;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView1;
		location = new System.Drawing.Point(38, 11);
		dataGridView5.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView1;
		size = new System.Drawing.Size(16, 19);
		dataGridView6.Size = size;
		this.DataGridView1.TabIndex = 100;
		this.DataGridView1.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnPreviewForm;
		location = new System.Drawing.Point(29, 211);
		button7.Location = location;
		this.btnPreviewForm.Name = "btnPreviewForm";
		System.Windows.Forms.Button button8 = this.btnPreviewForm;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnPreviewForm.TabIndex = 100;
		this.btnPreviewForm.Text = "Preview Form";
		this.btnPreviewForm.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancle;
		location = new System.Drawing.Point(134, 211);
		button9.Location = location;
		this.btnCancle.Name = "btnCancle";
		System.Windows.Forms.Button button10 = this.btnCancle;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnCancle.TabIndex = 101;
		this.btnCancle.Text = "Ca&ncel";
		this.btnCancle.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(284, 262);
		this.ClientSize = size;
		this.Controls.Add(this.btnCancle);
		this.Controls.Add(this.btnPreviewForm);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExport);
		this.Controls.Add(this.GroupBox5);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberExportList";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Export List";
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
	}

	private void frmMemberExportList_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value);
		checked
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value);
			Constant.MemberCodeRangeFrom = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[0].Cells[7].Value.ToString();
			Constant.MemberCodeRangeto = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1].Cells[7].Value.ToString();
		}
	}

	private void btnListFrom_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		Constant.SearchStr = txtMemCodeFrom.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			txtMemCodeTo.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnListTo_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		Constant.SearchStr = txtMemCodeTo.Text;
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			btnExport.Focus();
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
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeFrom.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtMemCodeTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnExport.Focus();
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
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				txtMemCodeTo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void btnExport_Click(object sender, EventArgs e)
	{
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		System.Data.DataTable dataTable = new System.Data.DataTable("SocMember");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMemId,MemCode,Bldg,Wing,FlatType,FlatNo,Floor,Sqft,MemName,MemName1,MemName2,MemName3,MemMobile2,MemMobile,MemMobile1,MemEmail,MemEmail1,MemEmail2,MemAddress,Poss_Date,ParkDetail,NocDetail,LaonDetail,BankName,DefaPart,Op_Prin,Op_Int,[Op_Prin]+[op_Int] AS Expr1,IsTransfer FROM SocMember WHERE (SocMember.MemCode>='" + Constant.MemberCodeRangeFrom.Trim() + "' And SocMember.MemCode<='" + Constant.MemberCodeRangeto.Trim() + "') order by MemCode asc", selectConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].HeaderText = "Software Id No.";
		DataGridView1.Columns[1].HeaderText = "Member Code";
		DataGridView1.Columns[2].HeaderText = "Bldg";
		DataGridView1.Columns[3].HeaderText = "Wing";
		DataGridView1.Columns[4].HeaderText = "Flat Type";
		DataGridView1.Columns[5].HeaderText = "Flat No.";
		DataGridView1.Columns[6].HeaderText = "Floor";
		DataGridView1.Columns[7].HeaderText = "Sqft";
		DataGridView1.Columns[8].HeaderText = "Member Name1";
		DataGridView1.Columns[9].HeaderText = "Member Name2";
		DataGridView1.Columns[10].HeaderText = "Member Name3";
		DataGridView1.Columns[11].HeaderText = "Member Name4";
		DataGridView1.Columns[12].HeaderText = "GST No.";
		DataGridView1.Columns[13].HeaderText = "Contact No.";
		DataGridView1.Columns[14].HeaderText = "Contact No.1";
		DataGridView1.Columns[15].HeaderText = "Email Id";
		DataGridView1.Columns[16].HeaderText = "Email Id1";
		DataGridView1.Columns[17].HeaderText = "Email Id2";
		DataGridView1.Columns[18].HeaderText = "Address";
		DataGridView1.Columns[19].HeaderText = "Possession Date";
		DataGridView1.Columns[20].HeaderText = "Parking Details";
		DataGridView1.Columns[21].HeaderText = "Noc Details";
		DataGridView1.Columns[22].HeaderText = "Loan Details";
		DataGridView1.Columns[23].HeaderText = "Bank Name";
		DataGridView1.Columns[24].HeaderText = "Default Part";
		DataGridView1.Columns[25].HeaderText = "Op.Prin.";
		DataGridView1.Columns[26].HeaderText = "Op.Int.";
		DataGridView1.Columns[27].HeaderText = "Total Op.";
		DataGridView1.Columns[28].HeaderText = "Transfer";
		Cursor.Current = Cursors.WaitCursor;
		Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
		checked
		{
			try
			{
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				application.Visible = true;
				short num = (short)(DataGridView1.RowCount - 1);
				short num2 = (short)(DataGridView1.Columns.Count - 1);
				Worksheet worksheet2 = worksheet;
				worksheet2.Cells.Select();
				worksheet2.Cells.Delete(Missing.Value);
				short num3 = num2;
				short num4 = 0;
				while (true)
				{
					short num5 = num4;
					short num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					NewLateBinding.LateSetComplex(worksheet2.Cells[1, num4 + 1], (Type)null, "Value", new object[1] { DataGridView1.Columns[num4].HeaderText }, (string[])null, (Type[])null, false, true);
					num4 = (short)unchecked(num4 + 1);
				}
				short num7 = num;
				short num8 = 0;
				while (true)
				{
					short num9 = num8;
					short num6 = num7;
					if (num9 > num6)
					{
						break;
					}
					short num10 = num2;
					short num11 = 0;
					while (true)
					{
						short num12 = num11;
						num6 = num10;
						if (num12 > num6)
						{
							break;
						}
						NewLateBinding.LateSetComplex(worksheet2.Cells[num8 + 2, num11 + 1], (Type)null, "value", new object[1] { RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num8].Cells[num11].Value) }, (string[])null, (Type[])null, false, true);
						num11 = (short)unchecked(num11 + 1);
					}
					num8 = (short)unchecked(num8 + 1);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "FontStyle", new object[1] { "Bold" }, (string[])null, (Type[])null, false, true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(worksheet2.Rows["1:1", Missing.Value], (Type)null, "Font", new object[0], (string[])null, (Type[])null, (bool[])null), (Type)null, "Size", new object[1] { 10 }, (string[])null, (Type[])null, false, true);
				worksheet2.Cells.Columns.AutoFit();
				worksheet2.Cells.Select();
				worksheet2.Cells.EntireColumn.AutoFit();
				NewLateBinding.LateCall(worksheet2.Cells[1, 1], (Type)null, "Select", new object[0], (string[])null, (Type[])null, (bool[])null, true);
				worksheet2 = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)("Export Excel Error " + ex2.Message), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor.Current = Cursors.Default;
				application = null;
				Interaction.MsgBox((object)"Export Complete ", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void btnPreviewForm_Click(object sender, EventArgs e)
	{
		Constant.MemberCodeRangeFrom = txtMemCodeFrom.Text;
		Constant.MemberCodeRangeto = txtMemCodeTo.Text;
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		System.Data.DataTable dataTable = new System.Data.DataTable("SocMember");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMemId,MemCode,Bldg,Wing,FlatType,FlatNo,Floor,Sqft,MemName,MemName1,MemName2,MemName3,MemMobile2,MemMobile,MemMobile1,MemEmail,MemEmail1,MemEmail2,MemAddress,Poss_Date,ParkDetail,NocDetail,LaonDetail,BankName,DefaPart,Op_Prin,Op_Int,[Op_Prin]+[op_Int] AS Expr1,IsTransfer FROM SocMember WHERE (SocMember.MemCode>='" + Constant.MemberCodeRangeFrom.Trim() + "' And SocMember.MemCode<='" + Constant.MemberCodeRangeto.Trim() + "') order by MemCode asc", selectConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		System.Data.DataTable dataTable2 = new System.Data.DataTable("SocInfo");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.RowCount = 0;
		DataGridView3.ColumnCount = DataGridView1.ColumnCount;
		checked
		{
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView3.Rows.Add();
				int num5 = DataGridView1.ColumnCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataGridView3.Rows[num2].Cells[num6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num6].Value);
					num6++;
				}
				num2++;
			}
			int num8 = 0;
			int num9;
			do
			{
				DataGridView3.Columns[num8].Name = "C" + (num8 + 1).ToString().Trim();
				num8++;
				num9 = num8;
				num4 = 28;
			}
			while (num9 <= num4);
			System.Data.DataTable dataTable3 = new System.Data.DataTable();
			System.Data.DataTable dataTable4 = dataTable3;
			dataTable4.Columns.Add("C1");
			dataTable4.Columns.Add("C2");
			dataTable4.Columns.Add("C3");
			dataTable4.Columns.Add("C4");
			dataTable4.Columns.Add("C5");
			dataTable4.Columns.Add("C6");
			dataTable4.Columns.Add("C7");
			dataTable4.Columns.Add("C8");
			dataTable4.Columns.Add("C9");
			dataTable4.Columns.Add("C10");
			dataTable4.Columns.Add("C11");
			dataTable4.Columns.Add("C12");
			dataTable4.Columns.Add("C13");
			dataTable4.Columns.Add("C14");
			dataTable4.Columns.Add("C15");
			dataTable4.Columns.Add("C16");
			dataTable4.Columns.Add("C17");
			dataTable4.Columns.Add("C18");
			dataTable4.Columns.Add("C19");
			dataTable4.Columns.Add("C20");
			dataTable4.Columns.Add("C21");
			dataTable4.Columns.Add("C22");
			dataTable4.Columns.Add("C23");
			dataTable4.Columns.Add("C24");
			dataTable4.Columns.Add("C25");
			dataTable4.Columns.Add("C26");
			dataTable4.Columns.Add("C27");
			dataTable4.Columns.Add("C28");
			dataTable4.Columns.Add("C29");
			dataTable4 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView3.Rows)
			{
				dataTable3.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value));
			}
			ReportDocument val = (ReportDocument)(object)new CReportMemberFormExport();
			val.SetDataSource(dataTable3);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			MyProject.Forms.frmCRShow.ShowDialog();
			MyProject.Forms.frmCRShow.Dispose();
		}
	}

	private void btnCancle_Click(object sender, EventArgs e)
	{
		Close();
	}
}
