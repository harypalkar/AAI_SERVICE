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
public class frmAutoBillDelete : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnAutoDelete")]
	private Button _btnAutoDelete;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtBillNoFrom")]
	private TextBox _txtBillNoFrom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtBillNoTo")]
	private TextBox _txtBillNoTo;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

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

	internal virtual Button btnAutoDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAutoDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAutoDelete_Click;
			if (_btnAutoDelete != null)
			{
				_btnAutoDelete.Click -= value2;
			}
			_btnAutoDelete = value;
			if (_btnAutoDelete != null)
			{
				_btnAutoDelete.Click += value2;
			}
		}
	}

	internal virtual Label Label6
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

	internal virtual TextBox txtBillNoFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillNoFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBillNoFrom_KeyDown;
			if (_txtBillNoFrom != null)
			{
				_txtBillNoFrom.KeyDown -= value2;
			}
			_txtBillNoFrom = value;
			if (_txtBillNoFrom != null)
			{
				_txtBillNoFrom.KeyDown += value2;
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

	internal virtual TextBox txtBillNoTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillNoTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBillNoTo_KeyDown;
			if (_txtBillNoTo != null)
			{
				_txtBillNoTo.KeyDown -= value2;
			}
			_txtBillNoTo = value;
			if (_txtBillNoTo != null)
			{
				_txtBillNoTo.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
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

	internal virtual ProgressBar pb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _pb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pb1 = value;
		}
	}

	internal virtual DataGridView DataGridView7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView7 = value;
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

	[DebuggerNonUserCode]
	public frmAutoBillDelete()
	{
		base.KeyDown += frmAutoBillDelete_KeyDown;
		base.Load += frmAutoBillDelete_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmAutoBillDelete));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnAutoDelete = new System.Windows.Forms.Button();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtBillNoFrom = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtBillNoTo = new System.Windows.Forms.TextBox();
		this.lblTitle = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.Button2 = new System.Windows.Forms.Button();
		this.lblType = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(155, 299);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 3;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnAutoDelete;
		location = new System.Drawing.Point(50, 299);
		button3.Location = location;
		this.btnAutoDelete.Name = "btnAutoDelete";
		System.Windows.Forms.Button button4 = this.btnAutoDelete;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnAutoDelete.TabIndex = 2;
		this.btnAutoDelete.Text = "&Delete";
		this.btnAutoDelete.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(91, 149);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(39, 16);
		label2.Size = size;
		this.Label6.TabIndex = 83;
		this.Label6.Text = "From";
		this.txtBillNoFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtBillNoFrom;
		location = new System.Drawing.Point(142, 146);
		textBox.Location = location;
		this.txtBillNoFrom.MaxLength = 80;
		this.txtBillNoFrom.Name = "txtBillNoFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtBillNoFrom;
		size = new System.Drawing.Size(84, 22);
		textBox2.Size = size;
		this.txtBillNoFrom.TabIndex = 0;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(91, 201);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(25, 16);
		label4.Size = size;
		this.Label1.TabIndex = 85;
		this.Label1.Text = "To";
		this.txtBillNoTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtBillNoTo;
		location = new System.Drawing.Point(142, 198);
		textBox3.Location = location;
		this.txtBillNoTo.MaxLength = 80;
		this.txtBillNoTo.Name = "txtBillNoTo";
		System.Windows.Forms.TextBox textBox4 = this.txtBillNoTo;
		size = new System.Drawing.Size(84, 22);
		textBox4.Size = size;
		this.txtBillNoTo.TabIndex = 1;
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label5 = this.lblTitle;
		location = new System.Drawing.Point(91, 49);
		label5.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label6 = this.lblTitle;
		size = new System.Drawing.Size(0, 20);
		label6.Size = size;
		this.lblTitle.TabIndex = 86;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 87;
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(33, 33);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(52, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 88;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView7;
		location = new System.Drawing.Point(6, 38);
		dataGridView3.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView7;
		size = new System.Drawing.Size(10, 12);
		dataGridView4.Size = size;
		this.DataGridView7.TabIndex = 90;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(1, 342);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(316, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 89;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(224, 300);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 90;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.lblType.AutoSize = true;
		this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblType;
		location = new System.Drawing.Point(152, 89);
		label7.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label8 = this.lblType;
		size = new System.Drawing.Size(0, 16);
		label8.Size = size;
		this.lblType.TabIndex = 91;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.lblType);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtBillNoTo);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtBillNoFrom);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnAutoDelete);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAutoBillDelete";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Auto Bill Delete";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmAutoBillDelete_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAutoBillDelete_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		txtBillNoFrom.Text = Conversions.ToString(0);
		txtBillNoTo.Text = Conversions.ToString(0);
		pb1.Visible = false;
	}

	private void btnAutoDelete_Click(object sender, EventArgs e)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtBillNoFrom.Text) | (Conversion.Val(txtBillNoFrom.Text) == 0.0))
		{
			Interaction.MsgBox((object)"No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtBillNoFrom.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtBillNoTo.Text) | (Conversion.Val(txtBillNoTo.Text) == 0.0))
		{
			Interaction.MsgBox((object)"No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtBillNoTo.Focus();
			return;
		}
		MyProject.Forms.DeleteDialog.ShowDialog();
		checked
		{
			if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
			{
				if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) != 1.0)
				{
					return;
				}
				pb1.Visible = true;
				pb1.Value = 0;
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='MBil' and SocTran.SocTranNo >= " + Conversions.ToString(Conversion.Val(txtBillNoFrom.Text.Trim())) + "  and SocTran.SocTranNo <= " + Conversions.ToString(Conversion.Val(txtBillNoTo.Text.Trim())) + " order by SocTran.SocTranNo asc", oleDbConnection);
				DataTable dataTable = new DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView1.DataSource = dataTable;
				DataGridView1.ReadOnly = true;
				DataGridView1.RowHeadersVisible = false;
				DataGridView1.AllowUserToAddRows = false;
				DataGridView1.Columns[0].Width = 100;
				DataGridView1.Columns[1].Width = 400;
				string selectCommandText = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='MBil')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(selectCommandText, oleDbConnection);
				DataTable dataTable2 = new DataTable("SocCashBook");
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView7.DataSource = dataTable2;
				DataGridView7.RowHeadersVisible = false;
				DataGridView7.AllowUserToAddRows = false;
				int num = DataGridView1.RowCount - 1;
				int num2 = 0;
				long num9 = default(long);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[23].Value, (object)"Y", false))
					{
						selectCommandText = "Delete From SocMemberLedger where TranTypeIndex = 0 AND TranNoIndex =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value))) + "";
						OleDbCommand oleDbCommand = new OleDbCommand(selectCommandText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
						selectCommandText = "Delete From SocCashBook where TranTypeIndex =0 AND TranNoIndex =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value))) + "";
						oleDbCommand = new OleDbCommand(selectCommandText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection.Close();
						selectCommandText = "update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value)), 2)) + ", Cl_Int = Cl_Int - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value)), 2)) + ", DrTR_Prin = DrTR_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value)), 2)) + ", DrTR_Int = DrTR_Int + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value)), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value))) + "";
						OleDbCommand oleDbCommand2 = new OleDbCommand(selectCommandText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand2.ExecuteNonQuery();
						oleDbConnection.Close();
						selectCommandText = "Delete From SocTran where SocTranId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value))) + "";
						OleDbCommand oleDbCommand3 = new OleDbCommand(selectCommandText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand3.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					else
					{
						int num5 = 0;
						int num6 = DataGridView7.RowCount - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							num4 = num6;
							if (num8 > num4)
							{
								break;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num7].Cells[1].Value, DataGridView1.Rows[num2].Cells[2].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num7].Cells[8].Value, (object)"MBil", false)), Operators.CompareObjectEqual(DataGridView7.Rows[num7].Cells[2].Value, DataGridView1.Rows[num2].Cells[8].Value, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num7].Cells[6].Value, (object)"S", false))))
							{
								num5 = 1;
								num9 = Conversions.ToLong(DataGridView7.Rows[num7].Cells[0].Value);
							}
							num7++;
						}
						if (num5 == 1)
						{
							selectCommandText = "update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value)), 2)) + " where ID =" + Conversions.ToString(num9) + "";
							OleDbCommand oleDbCommand4 = new OleDbCommand(selectCommandText, oleDbConnection);
							oleDbConnection.Open();
							oleDbCommand4.ExecuteNonQuery();
							oleDbConnection.Close();
						}
						selectCommandText = "update SocAccount set Cl_Bal = Cl_Bal +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value)), 2)) + ", Tr_Cr = Tr_Cr - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value)), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value))) + "";
						OleDbCommand oleDbCommand5 = new OleDbCommand(selectCommandText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand5.ExecuteNonQuery();
						oleDbConnection.Close();
						selectCommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocTran where SocTranId =", DataGridView1.Rows[num2].Cells[0].Value), (object)""));
						OleDbCommand oleDbCommand6 = new OleDbCommand(selectCommandText, oleDbConnection);
						oleDbConnection.Open();
						oleDbCommand6.ExecuteNonQuery();
						oleDbConnection.Close();
					}
					pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView1.RowCount + 1) * 100.0);
					num2++;
				}
				Interaction.MsgBox((object)"Deleted Sussfully", (MsgBoxStyle)0, (object)null);
			}
			if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
			{
				if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) != 1.0)
				{
					return;
				}
				pb1.Visible = true;
				pb1.Value = 0;
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='MRct' and SocTran.SocTranNo >= " + Conversions.ToString(Conversion.Val(txtBillNoFrom.Text.Trim())) + "  and SocTran.SocTranNo <= " + Conversions.ToString(Conversion.Val(txtBillNoTo.Text.Trim())) + " order by SocTran.SocTranNo asc", oleDbConnection2);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView1.DataSource = dataTable3;
				DataGridView1.ReadOnly = true;
				DataGridView1.RowHeadersVisible = false;
				DataGridView1.AllowUserToAddRows = false;
				int num10 = DataGridView1.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num4 = num10;
					if (num12 > num4)
					{
						break;
					}
					string cmdText = "Delete From SocCashBook where TranTypeIndex = 2 AND TranNoIndex =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[7].Value))) + "";
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText = "Delete From SocMemberLedger where TranTypeIndex = 2 AND TranNoIndex =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[7].Value))) + "";
					oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText = "Delete From RctBif where Tran_Type ='MRct' AND Tran_No =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[7].Value))) + "";
					oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection2.Close();
					if (Operators.CompareString(DataGridView1.Rows[num11].Cells[23].Value.ToString(), "Y", false) == 0)
					{
						cmdText = "update SocAccount set Cl_Bal = Cl_Bal- " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[13].Value)), 2)) + ", Tr_Db = Tr_Db - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[7].Value)), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[2].Value))) + "";
						OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand8.ExecuteNonQuery();
						oleDbConnection2.Close();
					}
					if (Operators.CompareString(DataGridView1.Rows[num11].Cells[23].Value.ToString(), "N", false) == 0)
					{
						if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
						{
							cmdText = "update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[12].Value)), 2)) + ", Cl_Int = Cl_Int - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[11].Value)), 2)) + ", CrTR_Prin = CrTR_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[12].Value)), 2)) + ", CrTR_Int = CrTR_Int + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[11].Value)), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[2].Value))) + "";
						}
						OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand9.ExecuteNonQuery();
						oleDbConnection2.Close();
					}
					cmdText = "Delete From SocTran where SocTranId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num11].Cells[0].Value))) + "";
					OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection2.Close();
					pb1.Value = (int)Math.Round((double)num11 / (double)(DataGridView1.RowCount + 1) * 100.0);
					num11++;
				}
				Interaction.MsgBox((object)"Deleted Sussfully", (MsgBoxStyle)0, (object)null);
			}
			Close();
		}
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

	private void txtBillNoFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtBillNoTo.Focus();
		}
	}

	private void txtBillNoTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnAutoDelete.Focus();
		}
	}
}
