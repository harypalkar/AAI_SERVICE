using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmTranTypeAdd : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("cmbMemberTransaction")]
	private ComboBox _cmbMemberTransaction;

	[AccessedThroughProperty("cmbAllTransaction")]
	private ComboBox _cmbAllTransaction;

	[AccessedThroughProperty("cmbCashBankTran")]
	private ComboBox _cmbCashBankTran;

	[AccessedThroughProperty("lblTranTypeSelect")]
	private Label _lblTranTypeSelect;

	[AccessedThroughProperty("lblCallFrom")]
	private Label _lblCallFrom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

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

	internal virtual ComboBox cmbMemberTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemberTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbMemberTransaction_KeyDown;
			if (_cmbMemberTransaction != null)
			{
				_cmbMemberTransaction.KeyDown -= value2;
			}
			_cmbMemberTransaction = value;
			if (_cmbMemberTransaction != null)
			{
				_cmbMemberTransaction.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbAllTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbAllTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbAllTransaction_KeyDown;
			if (_cmbAllTransaction != null)
			{
				_cmbAllTransaction.KeyDown -= value2;
			}
			_cmbAllTransaction = value;
			if (_cmbAllTransaction != null)
			{
				_cmbAllTransaction.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbCashBankTran
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCashBankTran;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbCashBankTran_KeyDown;
			if (_cmbCashBankTran != null)
			{
				_cmbCashBankTran.KeyDown -= value2;
			}
			_cmbCashBankTran = value;
			if (_cmbCashBankTran != null)
			{
				_cmbCashBankTran.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblTranTypeSelect
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTranTypeSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTranTypeSelect = value;
		}
	}

	internal virtual Label lblCallFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCallFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCallFrom = value;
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
	public frmTranTypeAdd()
	{
		base.KeyDown += frmTranTypeAdd_KeyDown;
		base.Load += frmTranTypeAdd_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmTranTypeAdd));
		this.btnOk = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.cmbMemberTransaction = new System.Windows.Forms.ComboBox();
		this.cmbAllTransaction = new System.Windows.Forms.ComboBox();
		this.cmbCashBankTran = new System.Windows.Forms.ComboBox();
		this.lblTranTypeSelect = new System.Windows.Forms.Label();
		this.lblCallFrom = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnOk;
		System.Drawing.Point location = new System.Drawing.Point(44, 199);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnOk.TabIndex = 3;
		this.btnOk.Text = "&Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(149, 199);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.cmbMemberTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbMemberTransaction.FormattingEnabled = true;
		this.cmbMemberTransaction.Items.AddRange(new object[5] { "Member Receipt", "Member Bill", "Member Adjustment", "Member Debit Note", "Member Credit Note" });
		System.Windows.Forms.ComboBox comboBox = this.cmbMemberTransaction;
		location = new System.Drawing.Point(44, 89);
		comboBox.Location = location;
		this.cmbMemberTransaction.Name = "cmbMemberTransaction";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbMemberTransaction;
		size = new System.Drawing.Size(204, 24);
		comboBox2.Size = size;
		this.cmbMemberTransaction.TabIndex = 0;
		this.cmbMemberTransaction.Text = "Member Receipt";
		this.cmbAllTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbAllTransaction.FormattingEnabled = true;
		this.cmbAllTransaction.Items.AddRange(new object[9] { "Payment", "Receipt", "Contra", "Journal", "Member Receipt", "Member Bill", "Member Adjustment", "Member Debit Note", "Member Credit Note" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbAllTransaction;
		location = new System.Drawing.Point(44, 89);
		comboBox3.Location = location;
		this.cmbAllTransaction.Name = "cmbAllTransaction";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbAllTransaction;
		size = new System.Drawing.Size(204, 24);
		comboBox4.Size = size;
		this.cmbAllTransaction.TabIndex = 1;
		this.cmbAllTransaction.Text = "Payment";
		this.cmbCashBankTran.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashBankTran.FormattingEnabled = true;
		this.cmbCashBankTran.Items.AddRange(new object[5] { "Payment", "Receipt", "Contra", "Member Receipt", "Member Adjustment" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbCashBankTran;
		location = new System.Drawing.Point(44, 89);
		comboBox5.Location = location;
		this.cmbCashBankTran.Name = "cmbCashBankTran";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbCashBankTran;
		size = new System.Drawing.Size(204, 24);
		comboBox6.Size = size;
		this.cmbCashBankTran.TabIndex = 2;
		this.cmbCashBankTran.Text = "Payment";
		this.lblTranTypeSelect.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTranTypeSelect;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.lblTranTypeSelect.Name = "lblTranTypeSelect";
		System.Windows.Forms.Label label2 = this.lblTranTypeSelect;
		size = new System.Drawing.Size(33, 13);
		label2.Size = size;
		this.lblTranTypeSelect.TabIndex = 9;
		this.lblTranTypeSelect.Text = "None";
		this.lblCallFrom.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblCallFrom;
		location = new System.Drawing.Point(11, 29);
		label3.Location = location;
		this.lblCallFrom.Name = "lblCallFrom";
		System.Windows.Forms.Label label4 = this.lblCallFrom;
		size = new System.Drawing.Size(88, 13);
		label4.Size = size;
		this.lblCallFrom.TabIndex = 10;
		this.lblCallFrom.Text = "Member Account";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(57, 56);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(178, 16);
		label6.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "Select Transaction Type";
		this.grpVisible.Controls.Add(this.lblTranTypeSelect);
		this.grpVisible.Controls.Add(this.lblCallFrom);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(44, 139);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(112, 54);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 12;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(292, 266);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbCashBankTran);
		this.Controls.Add(this.cmbAllTransaction);
		this.Controls.Add(this.cmbMemberTransaction);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.btnExit);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmTranTypeAdd";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Select Transaction Type";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmTranTypeAdd_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			lblTranTypeSelect.Text = "None";
			Close();
		}
	}

	private void frmTranTypeAdd_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		if (Operators.CompareString(lblCallFrom.Text, "Member Account", false) == 0)
		{
			cmbAllTransaction.Visible = false;
			cmbCashBankTran.Visible = false;
			cmbMemberTransaction.Visible = true;
		}
		if (Operators.CompareString(lblCallFrom.Text, "Cash Bank Book", false) == 0)
		{
			cmbAllTransaction.Visible = false;
			cmbCashBankTran.Visible = true;
			cmbMemberTransaction.Visible = false;
		}
		if (Operators.CompareString(lblCallFrom.Text, "Ledger Account", false) == 0)
		{
			cmbAllTransaction.Visible = true;
			cmbCashBankTran.Visible = false;
			cmbMemberTransaction.Visible = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		lblTranTypeSelect.Text = "None";
		Close();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(lblCallFrom.Text, "Member Account", false) == 0)
		{
			if (Operators.CompareString(cmbMemberTransaction.Text, "Member Receipt", false) == 0)
			{
				lblTranTypeSelect.Text = "MRct";
			}
			if (Operators.CompareString(cmbMemberTransaction.Text, "Member Bill", false) == 0)
			{
				lblTranTypeSelect.Text = "MBil";
			}
			if (Operators.CompareString(cmbMemberTransaction.Text, "Member Adjustment", false) == 0)
			{
				lblTranTypeSelect.Text = "MAdj";
			}
			if (Operators.CompareString(cmbMemberTransaction.Text, "Member Debit Note", false) == 0)
			{
				lblTranTypeSelect.Text = "MDbn";
			}
			if (Operators.CompareString(cmbMemberTransaction.Text, "Member Credit Note", false) == 0)
			{
				lblTranTypeSelect.Text = "MCrn";
			}
		}
		if (Operators.CompareString(lblCallFrom.Text, "Cash Bank Book", false) == 0)
		{
			if (Operators.CompareString(cmbCashBankTran.Text, "Payment", false) == 0)
			{
				lblTranTypeSelect.Text = "Pymt";
			}
			if (Operators.CompareString(cmbCashBankTran.Text, "Receipt", false) == 0)
			{
				lblTranTypeSelect.Text = "Rcpt";
			}
			if (Operators.CompareString(cmbCashBankTran.Text, "Contra", false) == 0)
			{
				lblTranTypeSelect.Text = "Ctra";
			}
			if (Operators.CompareString(cmbCashBankTran.Text, "Member Receipt", false) == 0)
			{
				lblTranTypeSelect.Text = "MRct";
			}
			if (Operators.CompareString(cmbCashBankTran.Text, "Member Adjustment", false) == 0)
			{
				lblTranTypeSelect.Text = "MAdj";
			}
		}
		if (Operators.CompareString(lblCallFrom.Text, "Ledger Account", false) == 0)
		{
			if (Operators.CompareString(cmbAllTransaction.Text, "Payment", false) == 0)
			{
				lblTranTypeSelect.Text = "Pymt";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Receipt", false) == 0)
			{
				lblTranTypeSelect.Text = "Rcpt";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Contra", false) == 0)
			{
				lblTranTypeSelect.Text = "Ctra";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Journal", false) == 0)
			{
				lblTranTypeSelect.Text = "Jrnl";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Member Receipt", false) == 0)
			{
				lblTranTypeSelect.Text = "MRct";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Member Adjustment", false) == 0)
			{
				lblTranTypeSelect.Text = "MAdj";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Member Bill", false) == 0)
			{
				lblTranTypeSelect.Text = "MBil";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Member Debit Note", false) == 0)
			{
				lblTranTypeSelect.Text = "MDbn";
			}
			if (Operators.CompareString(cmbAllTransaction.Text, "Member Credit Note", false) == 0)
			{
				lblTranTypeSelect.Text = "MCrn";
			}
		}
		Close();
	}

	private void cmbCashBankTran_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}

	private void cmbAllTransaction_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}

	private void cmbMemberTransaction_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}
}
