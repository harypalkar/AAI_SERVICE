using System;
using System.Collections.Generic;
using System.ComponentModel;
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
public class frmTransfer : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("lblMemCode")]
	private Label _lblMemCode;

	[AccessedThroughProperty("lblMemName")]
	private Label _lblMemName;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnTransfer")]
	private Button _btnTransfer;

	[AccessedThroughProperty("lblMemId")]
	private Label _lblMemId;

	[AccessedThroughProperty("lblBldg")]
	private Label _lblBldg;

	[AccessedThroughProperty("lblFlatType")]
	private Label _lblFlatType;

	[AccessedThroughProperty("lblWing")]
	private Label _lblWing;

	[AccessedThroughProperty("lblFlatNo")]
	private Label _lblFlatNo;

	[AccessedThroughProperty("lblTransfer")]
	private Label _lblTransfer;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	internal virtual Button btnList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnList_Click;
			if (_btnList != null)
			{
				_btnList.Click -= value2;
			}
			_btnList = value;
			if (_btnList != null)
			{
				_btnList.Click += value2;
			}
		}
	}

	internal virtual Label lblMemCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemCode = value;
		}
	}

	internal virtual Label lblMemName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemName = value;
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

	internal virtual Button btnTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTransfer_Click;
			if (_btnTransfer != null)
			{
				_btnTransfer.Click -= value2;
			}
			_btnTransfer = value;
			if (_btnTransfer != null)
			{
				_btnTransfer.Click += value2;
			}
		}
	}

	internal virtual Label lblMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemId = value;
		}
	}

	internal virtual Label lblBldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBldg = value;
		}
	}

	internal virtual Label lblFlatType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFlatType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFlatType = value;
		}
	}

	internal virtual Label lblWing
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWing = value;
		}
	}

	internal virtual Label lblFlatNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFlatNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFlatNo = value;
		}
	}

	internal virtual Label lblTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTransfer = value;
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
	public frmTransfer()
	{
		base.KeyDown += frmTransfer_KeyDown;
		base.Load += frmTransfer_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmTransfer));
		this.btnList = new System.Windows.Forms.Button();
		this.lblMemCode = new System.Windows.Forms.Label();
		this.lblMemName = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnTransfer = new System.Windows.Forms.Button();
		this.lblMemId = new System.Windows.Forms.Label();
		this.lblBldg = new System.Windows.Forms.Label();
		this.lblFlatType = new System.Windows.Forms.Label();
		this.lblWing = new System.Windows.Forms.Label();
		this.lblFlatNo = new System.Windows.Forms.Label();
		this.lblTransfer = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnList;
		System.Drawing.Point location = new System.Drawing.Point(112, 69);
		button.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button2 = this.btnList;
		System.Drawing.Size size = new System.Drawing.Size(93, 31);
		button2.Size = size;
		this.btnList.TabIndex = 3;
		this.btnList.Text = "Member List";
		this.btnList.UseVisualStyleBackColor = true;
		this.lblMemCode.AutoSize = true;
		this.lblMemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCode.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.lblMemCode;
		location = new System.Drawing.Point(12, 141);
		label.Location = location;
		this.lblMemCode.Name = "lblMemCode";
		System.Windows.Forms.Label label2 = this.lblMemCode;
		size = new System.Drawing.Size(45, 16);
		label2.Size = size;
		this.lblMemCode.TabIndex = 126;
		this.lblMemCode.Text = "Code";
		this.lblMemName.AutoSize = true;
		this.lblMemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemName.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label3 = this.lblMemName;
		location = new System.Drawing.Point(12, 166);
		label3.Location = location;
		System.Windows.Forms.Label label4 = this.lblMemName;
		size = new System.Drawing.Size(300, 0);
		label4.MaximumSize = size;
		this.lblMemName.Name = "lblMemName";
		System.Windows.Forms.Label label5 = this.lblMemName;
		size = new System.Drawing.Size(49, 16);
		label5.Size = size;
		this.lblMemName.TabIndex = 125;
		this.lblMemName.Text = "Name";
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(152, 298);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(161, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 128;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnTransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnTransfer;
		location = new System.Drawing.Point(3, 298);
		button5.Location = location;
		this.btnTransfer.Name = "btnTransfer";
		System.Windows.Forms.Button button6 = this.btnTransfer;
		size = new System.Drawing.Size(143, 33);
		button6.Size = size;
		this.btnTransfer.TabIndex = 127;
		this.btnTransfer.Text = "&Transfer";
		this.btnTransfer.UseVisualStyleBackColor = true;
		this.lblMemId.AutoSize = true;
		System.Windows.Forms.Label label6 = this.lblMemId;
		location = new System.Drawing.Point(48, 18);
		label6.Location = location;
		this.lblMemId.Name = "lblMemId";
		System.Windows.Forms.Label label7 = this.lblMemId;
		size = new System.Drawing.Size(13, 13);
		label7.Size = size;
		this.lblMemId.TabIndex = 129;
		this.lblMemId.Text = "0";
		this.lblBldg.AutoSize = true;
		this.lblBldg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBldg.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label8 = this.lblBldg;
		location = new System.Drawing.Point(6, 16);
		label8.Location = location;
		this.lblBldg.Name = "lblBldg";
		System.Windows.Forms.Label label9 = this.lblBldg;
		size = new System.Drawing.Size(36, 16);
		label9.Size = size;
		this.lblBldg.TabIndex = 131;
		this.lblBldg.Text = "Bldg";
		this.lblFlatType.AutoSize = true;
		this.lblFlatType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFlatType.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label10 = this.lblFlatType;
		location = new System.Drawing.Point(6, 48);
		label10.Location = location;
		this.lblFlatType.Name = "lblFlatType";
		System.Windows.Forms.Label label11 = this.lblFlatType;
		size = new System.Drawing.Size(40, 16);
		label11.Size = size;
		this.lblFlatType.TabIndex = 130;
		this.lblFlatType.Text = "Type";
		this.lblWing.AutoSize = true;
		this.lblWing.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWing.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label12 = this.lblWing;
		location = new System.Drawing.Point(7, 32);
		label12.Location = location;
		this.lblWing.Name = "lblWing";
		System.Windows.Forms.Label label13 = this.lblWing;
		size = new System.Drawing.Size(39, 16);
		label13.Size = size;
		this.lblWing.TabIndex = 132;
		this.lblWing.Text = "Wing";
		this.lblFlatNo.AutoSize = true;
		this.lblFlatNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFlatNo.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label14 = this.lblFlatNo;
		location = new System.Drawing.Point(8, 64);
		label14.Location = location;
		this.lblFlatNo.Name = "lblFlatNo";
		System.Windows.Forms.Label label15 = this.lblFlatNo;
		size = new System.Drawing.Size(51, 16);
		label15.Size = size;
		this.lblFlatNo.TabIndex = 133;
		this.lblFlatNo.Text = "Flat No";
		this.lblTransfer.AutoSize = true;
		this.lblTransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTransfer.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label16 = this.lblTransfer;
		location = new System.Drawing.Point(7, 80);
		label16.Location = location;
		this.lblTransfer.Name = "lblTransfer";
		System.Windows.Forms.Label label17 = this.lblTransfer;
		size = new System.Drawing.Size(58, 16);
		label17.Size = size;
		this.lblTransfer.TabIndex = 134;
		this.lblTransfer.Text = "Transfer";
		this.grpVisible.Controls.Add(this.lblBldg);
		this.grpVisible.Controls.Add(this.lblMemId);
		this.grpVisible.Controls.Add(this.lblTransfer);
		this.grpVisible.Controls.Add(this.lblWing);
		this.grpVisible.Controls.Add(this.lblFlatNo);
		this.grpVisible.Controls.Add(this.lblFlatType);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(293, 12);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(20, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 135;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label18 = this.Label4;
		location = new System.Drawing.Point(86, 14);
		label18.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label19 = this.Label4;
		size = new System.Drawing.Size(145, 20);
		label19.Size = size;
		this.Label4.TabIndex = 136;
		this.Label4.Text = "Member Transfer";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(279, 299);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button8.Size = size;
		this.Button2.TabIndex = 137;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnTransfer);
		this.Controls.Add(this.lblMemCode);
		this.Controls.Add(this.lblMemName);
		this.Controls.Add(this.btnList);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmTransfer";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Transfer ";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		if (Operators.CompareString(lblMemCode.Text.Trim(), "Code", false) != 0)
		{
			Constant.SearchStr = lblMemCode.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmMember.ShowDialog();
		checked
		{
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				lblBldg.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[2].Value.ToString();
				lblWing.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[3].Value);
				lblFlatType.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[4].Value.ToString().Trim() + "-" + MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value.ToString().Trim();
				lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value);
				lblMemName.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
				lblMemId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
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
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[0].Value, (object)lblMemId.Text.Trim(), false))
					{
						lblTransfer.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[36].Value.ToString();
					}
					num2++;
				}
				btnTransfer.Enabled = true;
				if (Operators.CompareString(lblTransfer.Text, "Y", false) == 0)
				{
					btnTransfer.Text = "&Cancel Transfer";
				}
				else
				{
					btnTransfer.Text = "&Transfer";
				}
				btnTransfer.Focus();
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void btnTransfer_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string text = "";
		text = ((Operators.CompareString(btnTransfer.Text.Trim(), "&Cancel Transfer", false) != 0) ? ("update SocMember set IsTransfer = 'Y' where SocAccountMainId =" + lblMemId.Text.Trim() + "") : ("update SocMember set IsTransfer = '' where SocAccountMainId =" + lblMemId.Text.Trim() + ""));
		OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Close();
	}

	private void frmTransfer_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTransfer_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		btnTransfer.Text = "&Transfer";
		btnTransfer.Enabled = false;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}
}
