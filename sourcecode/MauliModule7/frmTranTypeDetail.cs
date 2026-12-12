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
public class frmTranTypeDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbTransactionType")]
	private ComboBox _cmbTransactionType;

	[AccessedThroughProperty("lblcashbank")]
	private Label _lblcashbank;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtShortNameAbr")]
	private TextBox _txtShortNameAbr;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblTranId")]
	private Label _lblTranId;

	[AccessedThroughProperty("lblOldTranType")]
	private Label _lblOldTranType;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	internal virtual ComboBox cmbTransactionType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTransactionType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbTransactionType_KeyDown;
			if (_cmbTransactionType != null)
			{
				_cmbTransactionType.KeyDown -= value2;
			}
			_cmbTransactionType = value;
			if (_cmbTransactionType != null)
			{
				_cmbTransactionType.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblcashbank
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblcashbank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblcashbank = value;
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

	internal virtual TextBox txtShortNameAbr
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShortNameAbr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtShortNameAbr_KeyDown;
			if (_txtShortNameAbr != null)
			{
				_txtShortNameAbr.KeyDown -= value2;
			}
			_txtShortNameAbr = value;
			if (_txtShortNameAbr != null)
			{
				_txtShortNameAbr.KeyDown += value2;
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

	internal virtual Label lblTranId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTranId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTranId = value;
		}
	}

	internal virtual Label lblOldTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOldTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOldTranType = value;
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

	[DebuggerNonUserCode]
	public frmTranTypeDetail()
	{
		base.KeyDown += frmTranTypeDetail_KeyDown;
		base.Load += frmTranTypeDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmTranTypeDetail));
		this.cmbTransactionType = new System.Windows.Forms.ComboBox();
		this.lblcashbank = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtShortNameAbr = new System.Windows.Forms.TextBox();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.lblTranId = new System.Windows.Forms.Label();
		this.lblOldTranType = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.cmbTransactionType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbTransactionType.FormattingEnabled = true;
		this.cmbTransactionType.Items.AddRange(new object[4] { "Payment", "Receipt", "Contra", "Bill" });
		System.Windows.Forms.ComboBox comboBox = this.cmbTransactionType;
		System.Drawing.Point location = new System.Drawing.Point(326, 199);
		comboBox.Location = location;
		this.cmbTransactionType.Name = "cmbTransactionType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbTransactionType;
		System.Drawing.Size size = new System.Drawing.Size(143, 24);
		comboBox2.Size = size;
		this.cmbTransactionType.TabIndex = 0;
		this.cmbTransactionType.Text = "Payment";
		this.lblcashbank.AutoSize = true;
		this.lblcashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblcashbank;
		location = new System.Drawing.Point(125, 202);
		label.Location = location;
		this.lblcashbank.Name = "lblcashbank";
		System.Windows.Forms.Label label2 = this.lblcashbank;
		size = new System.Drawing.Size(155, 16);
		label2.Size = size;
		this.lblcashbank.TabIndex = 77;
		this.lblcashbank.Text = "Select Transaction Type";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(123, 262);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(153, 16);
		label4.Size = size;
		this.Label2.TabIndex = 79;
		this.Label2.Text = "Transaction Short Name";
		this.txtShortNameAbr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtShortNameAbr;
		location = new System.Drawing.Point(326, 256);
		textBox.Location = location;
		this.txtShortNameAbr.MaxLength = 4;
		this.txtShortNameAbr.Name = "txtShortNameAbr";
		System.Windows.Forms.TextBox textBox2 = this.txtShortNameAbr;
		size = new System.Drawing.Size(143, 22);
		textBox2.Size = size;
		this.txtShortNameAbr.TabIndex = 1;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnSave;
		location = new System.Drawing.Point(198, 412);
		button.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button2 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnSave.TabIndex = 2;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(303, 412);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 3;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.lblTranId.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblTranId;
		location = new System.Drawing.Point(48, 57);
		label5.Location = location;
		this.lblTranId.Name = "lblTranId";
		System.Windows.Forms.Label label6 = this.lblTranId;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.lblTranId.TabIndex = 82;
		this.lblTranId.Text = "0";
		this.lblOldTranType.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblOldTranType;
		location = new System.Drawing.Point(48, 16);
		label7.Location = location;
		this.lblOldTranType.Name = "lblOldTranType";
		System.Windows.Forms.Label label8 = this.lblOldTranType;
		size = new System.Drawing.Size(35, 13);
		label8.Size = size;
		this.lblOldTranType.TabIndex = 83;
		this.lblOldTranType.Text = "AAAA";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(51, 32);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 84;
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblOldTranType);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblTranId);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(75, 71);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(126, 75);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 85;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(83, 32);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 85;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtShortNameAbr);
		this.Controls.Add(this.cmbTransactionType);
		this.Controls.Add(this.lblcashbank);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmTranTypeDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Transaction Type Add";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) != 1.0)
		{
			return;
		}
		if (Operators.CompareString(txtShortNameAbr.Text, "", false) == 0)
		{
			Interaction.MsgBox((object)"Cannot Blank ! Try again.", (MsgBoxStyle)0, (object)null);
			txtShortNameAbr.Focus();
			return;
		}
		if (Strings.Len(txtShortNameAbr.Text.Trim()) != 4)
		{
			Interaction.MsgBox((object)"Required 4 Charcter ! Try again.", (MsgBoxStyle)0, (object)null);
			txtShortNameAbr.Focus();
			return;
		}
		checked
		{
			int num5 = default(int);
			int num2;
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				int num = MyProject.Forms.frmTranType.DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if ((Operators.CompareString(txtShortNameAbr.Text.Trim(), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim(), false) == 0) & (Operators.CompareString(cmbTransactionType.Text.Trim(), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0))
					{
						num5++;
					}
					num2++;
				}
				if (num5 >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
					txtShortNameAbr.Focus();
					return;
				}
			}
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				int num6 = MyProject.Forms.frmTranType.DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num7 = num2;
					int num4 = num6;
					if (num7 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.AndObject((object)((Operators.CompareString(txtShortNameAbr.Text.Trim(), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim(), false) == 0) & (Operators.CompareString(cmbTransactionType.Text.Trim(), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0)), Operators.CompareObjectNotEqual((object)Conversion.Val(lblTranId.Text), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[0].Value, false))))
					{
						num5++;
					}
					num2++;
				}
				if (num5 >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
					txtShortNameAbr.Focus();
					return;
				}
			}
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				string text = "";
				int num8 = MyProject.Forms.frmTranType.DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num9 = num2;
					int num4 = num8;
					if (num9 > num4)
					{
						break;
					}
					if ((Operators.CompareString(cmbTransactionType.Text.Trim(), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0) & (Operators.CompareString(MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[4].Value.ToString(), "M", false) == 0))
					{
						text = MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[2].Value.ToString();
					}
					num2++;
				}
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('" + cmbTransactionType.Text.Trim() + " ','" + text + "','" + txtShortNameAbr.Text + "','S')";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				if (Operators.CompareString(text, "Bill", false) == 0)
				{
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocBillMaster WHERE (SocBillMaster.BMasterNo='BM01')", oleDbConnection);
					DataTable dataTable = new DataTable("SocBillMaster");
					dataTable = new DataTable("SocBillMaster");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView2.DataSource = dataTable;
					DataGridView2.ReadOnly = true;
					DataGridView2.RowHeadersVisible = false;
					DataGridView2.AllowUserToAddRows = false;
					int num10 = DataGridView2.RowCount - 1;
					num2 = 0;
					while (true)
					{
						int num11 = num2;
						int num4 = num10;
						if (num11 > num4)
						{
							break;
						}
						cmdText = "Insert Into SocBillMaster (SocMemId, Amt01, Amt02, Amt03, Amt04, Amt05, Amt06, Amt07, Amt08, Amt09, Amt10, Amt11, Amt12, Amt13, Amt14, Amt15, Amt16, Amt17, Amt18, Amt19, Amt20, Amt21, AmtInt, AmtSTax, AmtTotal, BMasterNo) values (" + Conversions.ToString(Conversion.Val(DataGridView2.Rows[num2].Cells[1].Value.ToString())) + " ,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,'" + txtShortNameAbr.Text.Trim() + "')";
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
						num2++;
					}
				}
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				string text2 = "";
				int num12 = MyProject.Forms.frmTranType.DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num13 = num2;
					int num4 = num12;
					if (num13 > num4)
					{
						break;
					}
					if ((Operators.CompareString(cmbTransactionType.Text.Trim(), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0) & (Operators.CompareString(MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[4].Value.ToString(), "M", false) == 0))
					{
						text2 = MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[2].Value.ToString();
					}
					num2++;
				}
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText2 = "update SocTranType set Transaction_Name = '" + cmbTransactionType.Text.Trim() + " ', Main_Abr = '" + text2 + "', Sub_Abr ='" + txtShortNameAbr.Text + "', Type_Type = 'S' where Id =" + Conversions.ToString(Conversion.Val(lblTranId.Text)) + "";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection2.Close();
				if (Operators.CompareString(text2, "Bill", false) == 0)
				{
					cmdText2 = "update SocBillMaster set BMasterNo = '" + txtShortNameAbr.Text + " 'where BMasterNo ='" + lblOldTranType.Text + "'";
					oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				else
				{
					cmdText2 = "update SocTran set SubTranType = '" + txtShortNameAbr.Text + " 'where SubTranType ='" + lblOldTranType.Text + "'";
					oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = "update SocCashBook set SubTranType = '" + txtShortNameAbr.Text + " 'where SubTranType ='" + lblOldTranType.Text + "'";
					oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) != 0)
			{
				return;
			}
			string text3 = "";
			int num14 = MyProject.Forms.frmTranType.DataGridView1.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num15 = num2;
				int num4 = num14;
				if (num15 > num4)
				{
					break;
				}
				if ((Operators.CompareString(cmbTransactionType.Text.Trim(), MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0) & (Operators.CompareString(MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[4].Value.ToString(), "M", false) == 0))
				{
					text3 = MyProject.Forms.frmTranType.DataGridView1.Rows[num2].Cells[2].Value.ToString();
				}
				num2++;
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.* FROM SocTran WHERE SubTranType = '" + txtShortNameAbr.Text.Trim() + "' order by SubTranType asc", oleDbConnection3);
			DataTable dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView1.DataSource = dataTable2;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			if (DataGridView1.RowCount >= 1)
			{
				Interaction.MsgBox((object)"Cannot Delete Transaction Type related with Transaction", (MsgBoxStyle)0, (object)null);
				return;
			}
			string cmdText3 = "Delete From SocTranType where Id =" + Conversions.ToString(Conversion.Val(lblTranId.Text)) + "";
			OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
			oleDbConnection3.Open();
			oleDbCommand3.ExecuteNonQuery();
			oleDbConnection3.Close();
			if (Operators.CompareString(text3, "Bill", false) == 0)
			{
				cmdText3 = "Delete From SocBillMaster where BMasterNo = '" + txtShortNameAbr.Text.Trim() + "'";
				oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection3.Close();
			}
			Close();
		}
	}

	private void frmTranTypeDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTranTypeDetail_Load(object sender, EventArgs e)
	{
		lblTranId.Text = "0";
		lblOldTranType.Text = "AAAA";
		grpVisible.Visible = false;
		if ((Operators.CompareString(btnSave.Text, "&Update", false) == 0) | (Operators.CompareString(btnSave.Text, "&Delete", false) == 0))
		{
			lblTranId.Text = MyProject.Forms.frmTranType.DataGridView2.CurrentRow.Cells[0].Value.ToString();
			cmbTransactionType.Text = MyProject.Forms.frmTranType.DataGridView2.CurrentRow.Cells[1].Value.ToString();
			txtShortNameAbr.Text = MyProject.Forms.frmTranType.DataGridView2.CurrentRow.Cells[3].Value.ToString();
			lblOldTranType.Text = MyProject.Forms.frmTranType.DataGridView2.CurrentRow.Cells[3].Value.ToString();
			cmbTransactionType.Enabled = false;
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			lblTranId.Enabled = false;
			cmbTransactionType.Enabled = false;
			txtShortNameAbr.Enabled = false;
		}
	}

	private void cmbTransactionType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtShortNameAbr.Focus();
		}
	}

	private void txtShortNameAbr_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
