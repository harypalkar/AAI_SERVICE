using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmAlterNo : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("lblBtnStatus")]
	private Label _lblBtnStatus;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("lblAlterTranType")]
	private Label _lblAlterTranType;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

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

	internal virtual TextBox txtNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNo_KeyDown;
			if (_txtNo != null)
			{
				_txtNo.KeyDown -= value2;
			}
			_txtNo = value;
			if (_txtNo != null)
			{
				_txtNo.KeyDown += value2;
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

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
			}
		}
	}

	internal virtual Label lblBtnStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBtnStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBtnStatus = value;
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

	internal virtual Label lblAlterTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAlterTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAlterTranType = value;
		}
	}

	internal virtual ComboBox cmbSubTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSubTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSubTranType = value;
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

	[DebuggerNonUserCode]
	public frmAlterNo()
	{
		base.KeyDown += frmAlterNo_KeyDown;
		base.Load += frmAlterNo_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmAlterNo));
		this.Label1 = new System.Windows.Forms.Label();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnOk = new System.Windows.Forms.Button();
		this.lblBtnStatus = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.lblAlterTranType = new System.Windows.Forms.Label();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(90, 8);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(63, 16);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Enter No.";
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNo;
		location = new System.Drawing.Point(66, 57);
		textBox.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox2 = this.txtNo;
		size = new System.Drawing.Size(111, 22);
		textBox2.Size = size;
		this.txtNo.TabIndex = 1;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(124, 105);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 3;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnOk;
		location = new System.Drawing.Point(19, 105);
		button3.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button4 = this.btnOk;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnOk.TabIndex = 2;
		this.btnOk.Text = "&Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		this.lblBtnStatus.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblBtnStatus;
		location = new System.Drawing.Point(0, 16);
		label3.Location = location;
		this.lblBtnStatus.Name = "lblBtnStatus";
		System.Windows.Forms.Label label4 = this.lblBtnStatus;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblBtnStatus.TabIndex = 14;
		this.lblBtnStatus.Text = "Label2";
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblAlterTranType);
		this.grpVisible.Controls.Add(this.lblBtnStatus);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(2, 8);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(57, 71);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 15;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView5;
		location = new System.Drawing.Point(25, 32);
		dataGridView.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView5;
		size = new System.Drawing.Size(14, 14);
		dataGridView2.Size = size;
		this.DataGridView5.TabIndex = 104;
		this.DataGridView5.TabStop = false;
		this.lblAlterTranType.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblAlterTranType;
		location = new System.Drawing.Point(6, 49);
		label5.Location = location;
		this.lblAlterTranType.Name = "lblAlterTranType";
		System.Windows.Forms.Label label6 = this.lblAlterTranType;
		size = new System.Drawing.Size(41, 13);
		label6.Size = size;
		this.lblAlterTranType.TabIndex = 15;
		this.lblAlterTranType.Text = "Default";
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSubTranType;
		location = new System.Drawing.Point(83, 30);
		comboBox.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSubTranType;
		size = new System.Drawing.Size(75, 21);
		comboBox2.Size = size;
		this.cmbSubTranType.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(242, 166);
		this.ClientSize = size;
		this.Controls.Add(this.cmbSubTranType);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.txtNo);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAlterNo";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Select Document No.";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtNo.Text) | (Conversion.Val(txtNo.Text) == 0.0))
		{
			Interaction.MsgBox((object)"No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtNo.Focus();
		}
		else
		{
			lblBtnStatus.Text = "Y";
			Close();
		}
	}

	private void frmAlterNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAlterNo_Load(object sender, EventArgs e)
	{
		lblBtnStatus.Text = "N";
		txtNo.Text = "0";
		grpVisible.Visible = false;
		if ((Operators.CompareString(lblAlterTranType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblAlterTranType.Text, "Rcpt", false) == 0) | (Operators.CompareString(lblAlterTranType.Text, "Ctra", false) == 0))
		{
			cmbSubTranType.Visible = true;
			OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= '" + lblAlterTranType.Text + "' ) order by Sub_Abr asc", selectConnection);
			DataTable dataTable = new DataTable("SocTranType");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView5.DataSource = dataTable;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			DataGridView5.Rows[0].Selected = true;
			cmbSubTranType.DataSource = dataTable;
			cmbSubTranType.DisplayMember = "Sub_Abr";
			cmbSubTranType.ValueMember = "ID";
			if (DataGridView5.RowCount == 1)
			{
				cmbSubTranType.Enabled = false;
			}
			else
			{
				cmbSubTranType.Enabled = true;
			}
			cmbSubTranType.Focus();
		}
		else
		{
			cmbSubTranType.Visible = false;
			txtNo.Focus();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}
}
