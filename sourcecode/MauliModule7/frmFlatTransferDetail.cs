using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmFlatTransferDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblMemberId")]
	private Label _lblMemberId;

	[AccessedThroughProperty("txtMemberName")]
	private TextBox _txtMemberName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("txtFlatNo")]
	private TextBox _txtFlatNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtMemberRegn")]
	private TextBox _txtMemberRegn;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("lblShareId")]
	private Label _lblShareId;

	[AccessedThroughProperty("txtSregtrfDate")]
	private TextBox _txtSregtrfDate;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	internal virtual Label lblMemberId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemberId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemberId = value;
		}
	}

	internal virtual TextBox txtMemberName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemberName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemberName = value;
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

	internal virtual MaskedTextBox mtxtDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtDateFrom = value;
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

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual TextBox txtFlatNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFlatNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFlatNo = value;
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

	internal virtual TextBox txtMemberRegn
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemberRegn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemberRegn = value;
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

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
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

	internal virtual Label lblShareId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShareId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShareId = value;
		}
	}

	internal virtual TextBox txtSregtrfDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSregtrfDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSregtrfDate = value;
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

	[DebuggerNonUserCode]
	public frmFlatTransferDetail()
	{
		base.Load += frmFlatTransferDetail_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmFlatTransferDetail));
		this.lblMemberId = new System.Windows.Forms.Label();
		this.txtMemberName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtFlatNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtMemberRegn = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblShareId = new System.Windows.Forms.Label();
		this.txtSregtrfDate = new System.Windows.Forms.TextBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.lblMemberId.AutoSize = true;
		this.lblMemberId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblMemberId;
		System.Drawing.Point location = new System.Drawing.Point(35, 32);
		label.Location = location;
		this.lblMemberId.Name = "lblMemberId";
		System.Windows.Forms.Label label2 = this.lblMemberId;
		System.Drawing.Size size = new System.Drawing.Size(15, 16);
		label2.Size = size;
		this.lblMemberId.TabIndex = 0;
		this.lblMemberId.Text = "0";
		this.txtMemberName.Enabled = false;
		this.txtMemberName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMemberName;
		location = new System.Drawing.Point(188, 148);
		textBox.Location = location;
		this.txtMemberName.Name = "txtMemberName";
		System.Windows.Forms.TextBox textBox2 = this.txtMemberName;
		size = new System.Drawing.Size(268, 22);
		textBox2.Size = size;
		this.txtMemberName.TabIndex = 52;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(57, 153);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(98, 16);
		label4.Size = size;
		this.Label2.TabIndex = 53;
		this.Label2.Text = "Member Name";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateFrom;
		location = new System.Drawing.Point(188, 220);
		maskedTextBox.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateFrom.TabIndex = 58;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(112, 360);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnUpdate;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		button2.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button3 = this.btnUpdate;
		size = new System.Drawing.Size(125, 33);
		button3.Size = size;
		this.btnUpdate.TabIndex = 60;
		this.btnUpdate.Text = "Cancel Transfer";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button4 = this.btnCancel;
		location = new System.Drawing.Point(253, 360);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(4);
		button5.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(125, 33);
		button6.Size = size;
		this.btnCancel.TabIndex = 61;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.txtFlatNo.Enabled = false;
		this.txtFlatNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtFlatNo;
		location = new System.Drawing.Point(188, 184);
		textBox3.Location = location;
		this.txtFlatNo.Name = "txtFlatNo";
		System.Windows.Forms.TextBox textBox4 = this.txtFlatNo;
		size = new System.Drawing.Size(268, 22);
		textBox4.Size = size;
		this.txtFlatNo.TabIndex = 62;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(57, 188);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(54, 16);
		label6.Size = size;
		this.Label1.TabIndex = 63;
		this.Label1.Text = "Flat No.";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(3, 44);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(72, 16);
		label8.Size = size;
		this.Label3.TabIndex = 64;
		this.Label3.Text = "Member Id";
		this.txtMemberRegn.Enabled = false;
		this.txtMemberRegn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtMemberRegn;
		location = new System.Drawing.Point(188, 112);
		textBox5.Location = location;
		this.txtMemberRegn.Name = "txtMemberRegn";
		System.Windows.Forms.TextBox textBox6 = this.txtMemberRegn;
		size = new System.Drawing.Size(268, 22);
		textBox6.Size = size;
		this.txtMemberRegn.TabIndex = 65;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(57, 118);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(118, 16);
		label10.Size = size;
		this.Label4.TabIndex = 66;
		this.Label4.Text = "Member Regn.No.";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(56, 223);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(90, 16);
		label12.Size = size;
		this.Label5.TabIndex = 67;
		this.Label5.Text = "Transfer Date";
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(17, 30);
		dataGridView.Location = location;
		this.DataGridView1.MultiSelect = false;
		this.DataGridView1.Name = "DataGridView1";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(12, 16);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 68;
		this.lblShareId.AutoSize = true;
		this.lblShareId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblShareId;
		location = new System.Drawing.Point(35, 16);
		label13.Location = location;
		this.lblShareId.Name = "lblShareId";
		System.Windows.Forms.Label label14 = this.lblShareId;
		size = new System.Drawing.Size(15, 16);
		label14.Size = size;
		this.lblShareId.TabIndex = 69;
		this.lblShareId.Text = "0";
		this.txtSregtrfDate.Enabled = false;
		this.txtSregtrfDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtSregtrfDate;
		location = new System.Drawing.Point(6, 63);
		textBox7.Location = location;
		this.txtSregtrfDate.Name = "txtSregtrfDate";
		System.Windows.Forms.TextBox textBox8 = this.txtSregtrfDate;
		size = new System.Drawing.Size(70, 22);
		textBox8.Size = size;
		this.txtSregtrfDate.TabIndex = 70;
		this.grpVisible.Controls.Add(this.txtSregtrfDate);
		this.grpVisible.Controls.Add(this.lblShareId);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblMemberId);
		this.grpVisible.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(392, 251);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(64, 110);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 71;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(492, 466);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtMemberRegn);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtFlatNo);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.mtxtDateFrom);
		this.Controls.Add(this.txtMemberName);
		this.Controls.Add(this.Label2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmFlatTransferDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmFlatTransferDetail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		if (Operators.CompareString(btnUpdate.Text, "Transfer", false) == 0)
		{
			if (!Information.IsDate((object)mtxtDateFrom.Text) | (Operators.CompareString(mtxtDateFrom.Text, "  /  /", false) == 0))
			{
				Interaction.MsgBox((object)"Invalid Date", (MsgBoxStyle)0, (object)null);
				mtxtDateFrom.Focus();
				return;
			}
			string cmdText = "update Member set DOT ='" + mtxtDateFrom.Text + "' ,IsTransfer ='Y'  where MemID =" + Conversions.ToString(Conversion.Val(lblMemberId.Text.Trim())) + "";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			if (Operators.CompareString(txtSregtrfDate.Text, "", false) == 0)
			{
				cmdText = "update SReg set sdot ='" + mtxtDateFrom.Text.Substring(0, 10) + "' where MemId =" + Conversions.ToString(Conversion.Val(lblMemberId.Text.Trim())) + "";
				oleDbConnection.Open();
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			Close();
		}
		if (Operators.CompareString(btnUpdate.Text, "Cancel Transfer", false) == 0)
		{
			string cmdText = "update Member set DOT =NULL ,IsTransfer ='N'  where MemID =" + Conversions.ToString(Conversion.Val(lblMemberId.Text.Trim())) + "";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			Close();
		}
	}

	private void frmFlatTransferDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
	}
}
