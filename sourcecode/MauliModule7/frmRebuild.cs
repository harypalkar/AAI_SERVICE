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
public class frmRebuild : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnCashBank")]
	private Button _btnCashBank;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	internal virtual Button btnCashBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCashBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCashBank_Click;
			if (_btnCashBank != null)
			{
				_btnCashBank.Click -= value2;
			}
			_btnCashBank = value;
			if (_btnCashBank != null)
			{
				_btnCashBank.Click += value2;
			}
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

	internal virtual DataGridView DataGridView4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView4 = value;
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

	internal virtual DataGridView DataGridView6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView6 = value;
		}
	}

	internal virtual DataGridView DataGridView8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView8 = value;
		}
	}

	internal virtual DataGridView DataGridView9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView9 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmRebuild()
	{
		base.KeyDown += frmRebuild_KeyDown;
		base.Load += frmRebuild_Load;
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
		this.btnCashBank = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnCashBank;
		System.Drawing.Point location = new System.Drawing.Point(63, 90);
		button.Location = location;
		this.btnCashBank.Name = "btnCashBank";
		System.Windows.Forms.Button button2 = this.btnCashBank;
		System.Drawing.Size size = new System.Drawing.Size(200, 65);
		button2.Size = size;
		this.btnCashBank.TabIndex = 0;
		this.btnCashBank.Text = "Start";
		this.btnCashBank.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 40);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 1;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 56);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 12);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 2;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(3, 340);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(312, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 3;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView7;
		location = new System.Drawing.Point(6, 74);
		dataGridView5.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView7.TabIndex = 5;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView3;
		location = new System.Drawing.Point(6, 19);
		dataGridView7.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView3;
		size = new System.Drawing.Size(10, 15);
		dataGridView8.Size = size;
		this.DataGridView3.TabIndex = 6;
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(12, 175);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(33, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 7;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView8;
		location = new System.Drawing.Point(11, 45);
		dataGridView9.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView8.TabIndex = 10;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(17, 58);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 9;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView5;
		location = new System.Drawing.Point(17, 24);
		dataGridView13.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView5.TabIndex = 8;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView4;
		location = new System.Drawing.Point(6, 90);
		dataGridView15.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView4.TabIndex = 7;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(63, 192);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(200, 65);
		button4.Size = size;
		this.Button1.TabIndex = 8;
		this.Button1.Text = "E&xit";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(217, 209);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(19, 53);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(10, 10);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 11;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.btnCashBank);
		this.Controls.Add(this.Button2);
		this.KeyPreview = true;
		this.Name = "frmRebuild";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Rebuild Form";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.ResumeLayout(false);
	}

	private void btnCashBank_Click(object sender, EventArgs e)
	{
		//IL_879e: Unknown result type (might be due to invalid IL or missing references)
		btnCashBank.Text = "Creating File";
		btnCashBank.Enabled = false;
		Button1.Enabled = false;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		oleDbConnection.Open();
		DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocCashBook", "TABLE" });
		oleDbConnection.Close();
		if (oleDbSchemaTable.Rows.Count > 0)
		{
			string cmdText = "Delete * From SocCashBook";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		else
		{
			string cmdText2 = "CREATE TABLE SocCashBook (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,ledgerIndex Long,DateIndex TIMESTAMP,TranTypeIndex Long,TranNoIndex Long,LineNo Long,NarrationYN varchar(10),Tran_Date TIMESTAMP,Tran_Type varchar(10),Tran_No Long,Tran_AccCode varchar(10),Tran_Particular varchar(255),Tran_ChqNo varchar(25),Amount_Debit Double,Amount_Credit Double,Tran_Narration1 varchar(255),Tran_Narration2 varchar(255),Tran_Narration3 varchar(255))";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection);
			oleDbCommand2.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		oleDbConnection.Open();
		DataTable oleDbSchemaTable2 = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocMemberLedger", "TABLE" });
		oleDbConnection.Close();
		if (oleDbSchemaTable2.Rows.Count > 0)
		{
			string cmdText3 = "Delete * From SocMemberLedger";
			OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand3.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		else
		{
			string cmdText4 = "CREATE TABLE SocMemberLedger (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,ledgerIndex Long,DateIndex TIMESTAMP,TranTypeIndex Long,TranNoIndex Long,Tran_Date TIMESTAMP,Tran_Type varchar(10),Tran_No Long,Tran_AccCode varchar(10),Tran_Particular varchar(255),Amount_Principle Double,Amount_Interest Double,Amount_Debit Double,Amount_Credit Double,Tran_ChqNo varchar(25),Tran_ChqDate varchar(20),Tran_BankName varchar(80),Tran_DueDate varchar(25),Tran_PartyName varchar(255),Tran_Narration1 varchar(255),Tran_Narration2 varchar(255),Tran_Narration3 varchar(255),Tran_Amt1 Double,Tran_Amt2 Double,Tran_Amt3 Double,Tran_Amt4 Double,Tran_Amt5 Double,Tran_Amt6 Double,Tran_Amt7 Double,Tran_Amt8 Double,Tran_Amt9 Double,Tran_Amt10 Double,Tran_Amt11 Double,Tran_Amt12 Double,Tran_Amt13 Double,Tran_Amt14 Double,Tran_Amt15 Double,Tran_Amt16 Double,Tran_Amt17 Double,Tran_Amt18 Double,Tran_Amt19 Double,Tran_Amt20 Double,Tran_Amt21 Double)";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection);
			oleDbCommand4.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		oleDbConnection.Open();
		DataTable oleDbSchemaTable3 = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocTranType", "TABLE" });
		oleDbConnection.Close();
		if (oleDbSchemaTable3.Rows.Count <= 0)
		{
			string cmdText5 = "CREATE TABLE SocTranType (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,Transaction_Name varchar(25),Main_Abr varchar(4),Sub_Abr varchar(4),Type_Type varchar(1))";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "ALTER TABLE SocTran ADD COLUMN SubTranType varchar(4),SubTranNo Long";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "ALTER TABLE SocCashBook ADD COLUMN SubTranType varchar(4),SubTranNo Long";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Payment','Pymt','Pymt','M')";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Receipt','Rcpt','Rcpt','M')";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Contra','Ctra','Ctra','M')";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "UPDATE SocTran SET SocTran.SubTranType = 'Pymt', SocTran.SubTranNo = SocTran.SocTranNo WHERE SocTran.SocTranType='Pymt'";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "UPDATE SocTran SET SocTran.SubTranType = 'Rcpt', SocTran.SubTranNo = SocTran.SocTranNo WHERE SocTran.SocTranType='Rcpt'";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
			cmdText5 = "UPDATE SocTran SET SocTran.SubTranType = 'Ctra', SocTran.SubTranNo = SocTran.SocTranNo WHERE SocTran.SocTranType='Ctra'";
			oleDbConnection.Open();
			oleDbCommand5 = new OleDbCommand(cmdText5, oleDbConnection);
			oleDbCommand5.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView4.DataSource = dataTable;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		int num = 0;
		checked
		{
			int num2 = DataGridView4.ColumnCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView4.Columns[num3].HeaderText.ToString(), "Remarks2", false) == 0)
				{
					num = 1;
				}
				num3++;
			}
			if (num == 0)
			{
				string cmdText6 = "ALTER TABLE SocInfo ADD COLUMN Remarks2 varchar(255),Remarks3 varchar(255),Remarks4 varchar(255),Remarks5 varchar(255),Remarks6 varchar(255),Remarks7 varchar(3))";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection);
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText6 = "update SocInfo set Remarks7 = 'Yes'";
				oleDbCommand6 = new OleDbCommand(cmdText6, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			num = 0;
			int num6 = DataGridView4.ColumnCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				if (Operators.CompareString(DataGridView4.Columns[num7].HeaderText.ToString(), "Remarks8", false) == 0)
				{
					num = 1;
				}
				num7++;
			}
			if (num == 0)
			{
				string cmdText7 = "ALTER TABLE SocInfo ADD COLUMN Remarks8 varchar(255),Remarks9 varchar(255),Remarks10 varchar(255),Remarks11 varchar(255),Remarks12 varchar(255),Remarks13 varchar(255),Remarks1Bold YesNo,Remarks2Bold YesNo,Remarks3Bold YesNo,Remarks4Bold YesNo,Remarks5Bold YesNo,Remarks6Bold YesNo,Remarks7Bold YesNo,Remarks8Bold YesNo,Remarks9Bold YesNo,Remarks10Bold YesNo,Remarks11Bold YesNo,Remarks12Bold YesNo,Remarks13Bold YesNo,RemBS1 varchar(255),RemBS2 varchar(255),RemBS3 varchar(255),RemBS4 varchar(255),RemBS5 varchar(255),RemBS6 varchar(255),RemBS1Bold YesNo,RemBS2Bold YesNo,RemBS3Bold YesNo,RemBS4Bold YesNo,RemBS5Bold YesNo,RemBS6Bold YesNo,BillingFormat varchar(100),BillingFormat1 varchar(100),DefaBlankHead varchar(3),DefaShowArr varchar(3),DefaShowIntBif varchar(3),DefaPrintBldgWing varchar(5),DefaBillHeading varchar(60),DefaRecPrintBldgWing varchar(3),DefaRecPrintIndex varchar(15),DefaRecPrintRemark varchar(3),DefaRecPrintBillSign varchar(3),DefaRecPrintRecSign varchar(3),RemarkColNo varchar(3),RemarkCol1Linewise varchar(3),RemarkCol2Linewise varchar(3),RecRemarks1 varchar(255),RecRemarks2 varchar(255),RecRemarks3 varchar(255),RecRemarks4 varchar(255),RecRemarks5 varchar(255),RecRemarks6 varchar(255),RecRemarks7 varchar(255),RecRemarks8 varchar(255),RecRemarks9 varchar(255),RecRemarks10 varchar(255),RecRemarks11 varchar(255),RecRemarks12 varchar(255),RecRemarks1Bold YesNo,RecRemarks2Bold YesNo,RecRemarks3Bold YesNo,RecRemarks4Bold YesNo,RecRemarks5Bold YesNo,RecRemarks6Bold YesNo,RecRemarks7Bold YesNo,RecRemarks8Bold YesNo,RecRemarks9Bold YesNo,RecRemarks10Bold YesNo,RecRemarks11Bold YesNo,RecRemarks12Bold YesNo,RecRemarkColNo varchar(3),RecRemarkCol1Linewise varchar(3),RecRemarkCol2Linewise varchar(3),SignFilLocation varchar(255))";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection);
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText7 = "update SocInfo set BillingFormat = '1. Half Page (Bill)',DefaBlankHead = 'Yes',DefaPrintBldgWing = 'No',DefaShowIntBif = 'Yes',DefaBillHeading = 'BILL'";
				oleDbCommand7 = new OleDbCommand(cmdText7, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			pb1.Value = 5;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.*, SocAccount.AccCode, SocAccount.AccName FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE ((SocTran.SocTranType='Pymt') or (SocTran.SocTranType='Rcpt') or (SocTran.SocTranType='Ctra') ) order by SocTran.SocTranId asc", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView5.DataSource = dataTable2;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			int num9 = DataGridView5.RowCount - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num5 = num9;
				if (num11 > num5)
				{
					break;
				}
				string cmdText8 = "update SocTran set SocTran.SocTranNo = SocTran.SubTranNo WHERE SocTran.SocTranId = " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num10].Cells[0].Value))) + "";
				OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText8, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand8.ExecuteNonQuery();
				oleDbConnection.Close();
				num10++;
			}
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.*, SocAccount.AccCode, SocAccount.AccName FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE ((SocTran.SocTranType<>'OpBR') and SocTran.MainAccount ='Y') order by SocTran.SocTranId asc", oleDbConnection);
			DataTable dataTable3 = new DataTable("SocTran");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView1.DataSource = dataTable3;
			DataGridView1.ReadOnly = true;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocTran.*, SocAccount.AccCode, SocAccount.AccName FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocTran.MainAccount) = 'N'))ORDER BY SocTran.SocTranId", oleDbConnection);
			DataTable dataTable4 = new DataTable("SocTran");
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView2.DataSource = dataTable4;
			DataGridView2.ReadOnly = true;
			DataGridView2.RowHeadersVisible = false;
			DataGridView2.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocTran.*, SocAccount.AccCode, SocAccount.AccName FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='Jrnl')) ORDER BY SocTran.SocTranId", oleDbConnection);
			DataTable dataTable5 = new DataTable("SocTran");
			oleDbDataAdapter5.Fill(dataTable5);
			DataGridView3.DataSource = dataTable5;
			DataGridView3.ReadOnly = true;
			DataGridView3.RowHeadersVisible = false;
			DataGridView3.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT SocTran.*, SocMember.SocMemId, SocMember.SocAccountMainId, SocMember.MemCode, SocMember.MemName FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE (((SocTran.SocTranType)='MJnl')) ORDER BY SocTran.SocTranId", oleDbConnection);
			DataTable dataTable6 = new DataTable("SocTran");
			oleDbDataAdapter6.Fill(dataTable6);
			DataGridView9.DataSource = dataTable6;
			DataGridView9.ReadOnly = true;
			DataGridView9.RowHeadersVisible = false;
			DataGridView9.AllowUserToAddRows = false;
			OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter("SELECT SocBillSetting.* FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
			DataTable dataTable7 = new DataTable("SocBillSetting");
			oleDbDataAdapter7.Fill(dataTable7);
			DataGridView8.DataSource = dataTable7;
			DataGridView8.ReadOnly = true;
			DataGridView8.RowHeadersVisible = false;
			DataGridView8.AllowUserToAddRows = false;
			pb1.Value = 10;
			oleDbConnection.Open();
			int num12 = DataGridView3.RowCount - 1;
			int num13 = 0;
			while (true)
			{
				int num14 = num13;
				int num5 = num12;
				if (num14 > num5)
				{
					break;
				}
				DataGridView3.Rows[num13].Cells[9].Value = DataGridView3.Rows[num13].Cells[9].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[10].Value = DataGridView3.Rows[num13].Cells[10].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[16].Value = DataGridView3.Rows[num13].Cells[16].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[17].Value = DataGridView3.Rows[num13].Cells[17].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[18].Value = DataGridView3.Rows[num13].Cells[18].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[19].Value = DataGridView3.Rows[num13].Cells[19].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[20].Value = DataGridView3.Rows[num13].Cells[20].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[21].Value = DataGridView3.Rows[num13].Cells[21].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[22].Value = DataGridView3.Rows[num13].Cells[22].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[24].Value = DataGridView3.Rows[num13].Cells[24].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[29].Value = DataGridView3.Rows[num13].Cells[29].Value.ToString().Replace("'", "''");
				DataGridView3.Rows[num13].Cells[30].Value = DataGridView3.Rows[num13].Cells[30].Value.ToString().Replace("'", "''");
				num13++;
			}
			int num15 = DataGridView1.RowCount - 1;
			int num16 = 0;
			long num24 = default(long);
			long num40 = default(long);
			long num50 = default(long);
			long num60 = default(long);
			string cmdText9 = default(string);
			while (true)
			{
				int num17 = num16;
				int num5 = num15;
				if (num17 > num5)
				{
					break;
				}
				int num18 = 0;
				int num19 = 1;
				int num20 = 1;
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MBil", false) == 0)
				{
					num18 = 0;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Rcpt", false) == 0)
				{
					num18 = 1;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MRct", false) == 0)
				{
					num18 = 2;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Ctra", false) == 0)
				{
					num18 = 3;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Pymt", false) == 0)
				{
					num18 = 4;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MAdj", false) == 0)
				{
					num18 = 5;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MDbn", false) == 0)
				{
					num18 = 6;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Jrnl", false) == 0)
				{
					num18 = 7;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MCrn", false) == 0)
				{
					num18 = 9;
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MJnl", false) == 0)
				{
					num18 = 10;
				}
				DataGridView1.Rows[num16].Cells[9].Value = DataGridView1.Rows[num16].Cells[9].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[10].Value = DataGridView1.Rows[num16].Cells[10].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[16].Value = DataGridView1.Rows[num16].Cells[16].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[17].Value = DataGridView1.Rows[num16].Cells[17].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[18].Value = DataGridView1.Rows[num16].Cells[18].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[19].Value = DataGridView1.Rows[num16].Cells[19].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[20].Value = DataGridView1.Rows[num16].Cells[20].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[21].Value = DataGridView1.Rows[num16].Cells[21].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[22].Value = DataGridView1.Rows[num16].Cells[22].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[24].Value = DataGridView1.Rows[num16].Cells[24].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[29].Value = DataGridView1.Rows[num16].Cells[29].Value.ToString().Replace("'", "''");
				DataGridView1.Rows[num16].Cells[30].Value = DataGridView1.Rows[num16].Cells[30].Value.ToString().Replace("'", "''");
				btnCashBank.Enabled = true;
				btnCashBank.Text = "Rebuilding " + DataGridView1.Rows[num16].Cells[6].Value.ToString() + "-" + DataGridView1.Rows[num16].Cells[7].Value.ToString() + " Please wait ";
				btnCashBank.Enabled = false;
				string text = "";
				if ((Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MAdj", false) == 0))
				{
					int num21 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
					int num22 = 0;
					while (true)
					{
						int num23 = num22;
						num5 = num21;
						if (num23 > num5)
						{
							break;
						}
						if (Operators.CompareString(DataGridView1.Rows[num16].Cells[10].Value.ToString().Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num22].Cells[7].Value.ToString().Trim(), false) == 0)
						{
							text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num22].Cells[14].Value);
							num24 = Conversions.ToLong(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num22].Cells[0].Value);
						}
						num22++;
					}
					string text2 = DataGridView1.Rows[num16].Cells[17].Value.ToString();
					string text3 = DataGridView1.Rows[num16].Cells[20].Value.ToString();
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[18].Value.ToString().Trim(), "", false) != 0)
					{
						text2 = text2 + "-" + DataGridView1.Rows[num16].Cells[18].Value.ToString().Trim();
					}
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[19].Value.ToString().Trim(), "", false) != 0)
					{
						text2 = text2 + "-" + DataGridView1.Rows[num16].Cells[19].Value.ToString().Trim();
					}
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[21].Value.ToString().Trim(), "", false) != 0)
					{
						text3 = text3 + " " + DataGridView1.Rows[num16].Cells[21].Value.ToString().Trim();
					}
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[22].Value.ToString().Trim(), "", false) != 0)
					{
						text3 = text3 + " " + DataGridView1.Rows[num16].Cells[22].Value.ToString().Trim();
					}
					num19 = 1;
					text2 = text2.ToString().Replace("'", "''");
					text3 = text3.ToString().Replace("'", "''");
					text = text.ToString().Replace("'", "''");
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MRct", false) == 0)
					{
						cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView1.Rows[num16].Cells[2].Value), (object)" ','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num19)), (object)"','"), (object)"N','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[10].Value), (object)"','"), (object)""), (object)text), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[16].Value), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value))), (object)"','"), (object)"0','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)"')"));
					}
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MAdj", false) == 0)
					{
						cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView1.Rows[num16].Cells[2].Value), (object)" ','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num19)), (object)"','"), (object)"N','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[10].Value), (object)"','"), (object)""), (object)text), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[16].Value), (object)"','"), (object)"0','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value)))), (object)"','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)"')"));
					}
					OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText9, oleDbConnection);
					oleDbCommand9.ExecuteNonQuery();
					num19++;
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MRct", false) == 0)
					{
						cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(num24), " ','"), ""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[29].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[30].Value), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[12].Value))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[11].Value))), (object)"','"), (object)"0','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value))), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[16].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[17].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[18].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[19].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[20].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[21].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[22].Value), (object)"')"));
					}
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MAdj", false) == 0)
					{
						cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(num24), " ','"), ""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[29].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[30].Value), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[12].Value))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[11].Value))), (object)"','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value)))), (object)"','"), (object)"0','"), (object)""), DataGridView1.Rows[num16].Cells[16].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[17].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[18].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[19].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[20].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[21].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[22].Value), (object)"')"));
					}
					oleDbCommand9 = new OleDbCommand(cmdText9, oleDbConnection);
					oleDbCommand9.ExecuteNonQuery();
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MJnl", false) == 0)
				{
					int num25 = DataGridView9.RowCount - 1;
					int num26 = 0;
					while (true)
					{
						int num27 = num26;
						num5 = num25;
						if (num27 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView9.Rows[num26].Cells[6].Value.ToString(), DataGridView1.Rows[num16].Cells[6].Value.ToString(), false) == 0), Operators.CompareObjectEqual(DataGridView9.Rows[num26].Cells[7].Value, DataGridView1.Rows[num16].Cells[7].Value, false))))
						{
							int num28 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
							int num29 = 0;
							while (true)
							{
								int num30 = num29;
								num5 = num28;
								if (num30 > num5)
								{
									break;
								}
								if (Operators.CompareString(DataGridView9.Rows[num26].Cells[2].Value.ToString().Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num29].Cells[0].Value.ToString().Trim(), false) == 0)
								{
									text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num29].Cells[14].Value);
									num24 = Conversions.ToLong(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num29].Cells[0].Value);
								}
								num29++;
							}
							string text4 = DataGridView1.Rows[num16].Cells[17].Value.ToString();
							string text5 = DataGridView1.Rows[num16].Cells[20].Value.ToString();
							if (Operators.CompareString(DataGridView1.Rows[num16].Cells[18].Value.ToString().Trim(), "", false) != 0)
							{
								text4 = text4 + "-" + DataGridView1.Rows[num16].Cells[18].Value.ToString().Trim();
							}
							if (Operators.CompareString(DataGridView1.Rows[num16].Cells[19].Value.ToString().Trim(), "", false) != 0)
							{
								text4 = text4 + "-" + DataGridView1.Rows[num16].Cells[19].Value.ToString().Trim();
							}
							if (Operators.CompareString(DataGridView1.Rows[num16].Cells[21].Value.ToString().Trim(), "", false) != 0)
							{
								text5 = text5 + " " + DataGridView1.Rows[num16].Cells[21].Value.ToString().Trim();
							}
							if (Operators.CompareString(DataGridView1.Rows[num16].Cells[22].Value.ToString().Trim(), "", false) != 0)
							{
								text5 = text5 + " " + DataGridView1.Rows[num16].Cells[22].Value.ToString().Trim();
							}
							num19 = 1;
							text4 = text4.ToString().Replace("'", "''");
							text5 = text5.ToString().Replace("'", "''");
							text = text.ToString().Replace("'", "''");
							OleDbCommand oleDbCommand10 = new OleDbCommand();
							num19++;
							cmdText9 = ((!(Conversion.Val(DataGridView9.Rows[num26].Cells[13].Value.ToString()) >= 0.0)) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(num24), " ','"), ""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num26].Cells[12].Value)))), (object)"','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num26].Cells[11].Value)))), (object)"','"), (object)"0','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num26].Cells[13].Value)))), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[16].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[17].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[18].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[19].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[20].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[21].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[22].Value), (object)"')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(num24), " ','"), ""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num26].Cells[12].Value)))), (object)"','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num26].Cells[11].Value)))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num26].Cells[13].Value))), (object)"','"), (object)"0','"), (object)""), DataGridView1.Rows[num16].Cells[16].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[17].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[18].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[19].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[20].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[21].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[22].Value), (object)"')")));
							oleDbCommand10 = new OleDbCommand(cmdText9, oleDbConnection);
							oleDbCommand10.ExecuteNonQuery();
						}
						num26++;
					}
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MBil", false) == 0)
				{
					double[] array = new double[22];
					int num31 = 0;
					int num32;
					do
					{
						array[num31] = 0.0;
						num31++;
						num32 = num31;
						num5 = 20;
					}
					while (num32 <= num5);
					int num33 = DataGridView2.RowCount - 1;
					int num34 = 0;
					while (true)
					{
						int num35 = num34;
						num5 = num33;
						if (num35 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView2.Rows[num34].Cells[6].Value.ToString(), DataGridView1.Rows[num16].Cells[6].Value.ToString(), false) == 0), Operators.CompareObjectEqual(DataGridView2.Rows[num34].Cells[7].Value, DataGridView1.Rows[num16].Cells[7].Value, false))))
						{
							if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(15, 3), "777", false) == 0)
							{
								if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) >= 1.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) <= 19.0))
								{
									array[(int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) - 1.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value));
								}
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) == 20.0)
								{
									array[(int)Math.Round(Conversion.Val((object)DataGridView8.RowCount) - 2.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value));
								}
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) == 21.0)
								{
									array[(int)Math.Round(Conversion.Val((object)DataGridView8.RowCount) - 1.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value));
								}
							}
							else if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) >= 1.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) <= 21.0))
							{
								array[(int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[25].Value)) - 1.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value));
							}
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value)) != 0.0)
							{
								cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num34].Cells[2].Value), (object)" ','"), (object)""), DataGridView2.Rows[num34].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[7].Value))), (object)"','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"B','"), (object)""), DataGridView2.Rows[num34].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num34].Cells[6].Value), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[7].Value))), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[10].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[9].Value), (object)"','"), (object)"','"), (object)"0','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value)))), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
								OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand11.ExecuteNonQuery();
								num20++;
							}
							string selectCommandText = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='MBil')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
							OleDbDataAdapter oleDbDataAdapter8 = new OleDbDataAdapter(selectCommandText, oleDbConnection);
							DataTable dataTable8 = new DataTable("SocCashBook");
							oleDbDataAdapter8.Fill(dataTable8);
							DataGridView7.DataSource = dataTable8;
							DataGridView7.RowHeadersVisible = false;
							DataGridView7.AllowUserToAddRows = false;
							int num36 = 0;
							int num37 = DataGridView7.RowCount - 1;
							int num38 = 0;
							while (true)
							{
								int num39 = num38;
								num5 = num37;
								if (num39 > num5)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num38].Cells[1].Value, DataGridView2.Rows[num34].Cells[2].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num38].Cells[8].Value, (object)"MBil", false)), Operators.CompareObjectEqual(DataGridView7.Rows[num38].Cells[2].Value, DataGridView2.Rows[num34].Cells[8].Value, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num38].Cells[6].Value, (object)"S", false))))
								{
									num36 = 1;
									num40 = Conversions.ToLong(DataGridView7.Rows[num38].Cells[0].Value);
								}
								num38++;
							}
							if (num36 == 1)
							{
								cmdText9 = "update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value))) + " where ID =" + Conversions.ToString(num40) + "";
								OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand12.ExecuteNonQuery();
							}
							else
							{
								cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num34].Cells[2].Value), (object)" ','"), (object)""), DataGridView2.Rows[num34].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"S','"), (object)""), DataGridView2.Rows[num34].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num34].Cells[6].Value), (object)"','"), (object)"000','"), (object)""), DataGridView2.Rows[num34].Cells[6].Value), (object)"','"), (object)"Summary','"), (object)"','"), (object)"0','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num34].Cells[13].Value)))), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
								OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand13.ExecuteNonQuery();
								num20++;
							}
						}
						num34++;
					}
					cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_DueDate, Tran_Narration1, Tran_Narration2, Tran_Narration3, Tran_Amt1, Tran_Amt2,Tran_Amt3,Tran_Amt4, Tran_Amt5, Tran_Amt6, Tran_Amt7, Tran_Amt8, Tran_Amt9, Tran_Amt10, Tran_Amt11, Tran_Amt12, Tran_Amt13, Tran_Amt14, Tran_Amt15, Tran_Amt16, Tran_Amt17, Tran_Amt18, Tran_Amt19, Tran_Amt20, Tran_Amt21) values ('", DataGridView1.Rows[num16].Cells[2].Value), (object)" ','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[12].Value))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[11].Value))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value))), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[20].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[24].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[21].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[22].Value), (object)"','"), (object)"','"), (object)""), (object)array[0]), (object)"','"), (object)""), (object)array[1]), (object)"','"), (object)""), (object)array[2]), (object)"','"), (object)""), (object)array[3]), (object)"','"), (object)""), (object)array[4]), (object)"','"), (object)""), (object)array[5]), (object)"','"), (object)""), (object)array[6]), (object)"','"), (object)""), (object)array[7]), (object)"','"), (object)""), (object)array[8]), (object)"','"), (object)""), (object)array[9]), (object)"','"), (object)""), (object)array[10]), (object)"','"), (object)""), (object)array[11]), (object)"','"), (object)""), (object)array[12]), (object)"','"), (object)""), (object)array[13]), (object)"','"), (object)""), (object)array[14]), (object)"','"), (object)""), (object)array[15]), (object)"','"), (object)""), (object)array[16]), (object)"','"), (object)""), (object)array[17]), (object)"','"), (object)""), (object)array[18]), (object)"','"), (object)""), (object)array[19]), (object)"','"), (object)""), (object)array[20]), (object)"')"));
					OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText9, oleDbConnection);
					oleDbCommand14.ExecuteNonQuery();
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MDbn", false) == 0)
				{
					double[] array2 = new double[22];
					int num41 = 0;
					int num42;
					do
					{
						array2[num41] = 0.0;
						num41++;
						num42 = num41;
						num5 = 20;
					}
					while (num42 <= num5);
					int num43 = DataGridView2.RowCount - 1;
					int num44 = 0;
					while (true)
					{
						int num45 = num44;
						num5 = num43;
						if (num45 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView2.Rows[num44].Cells[6].Value.ToString(), DataGridView1.Rows[num16].Cells[6].Value.ToString(), false) == 0), Operators.CompareObjectEqual(DataGridView2.Rows[num44].Cells[7].Value, DataGridView1.Rows[num16].Cells[7].Value, false))))
						{
							if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(15, 3), "777", false) == 0)
							{
								if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) >= 1.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) <= 19.0))
								{
									array2[(int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) - 1.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value));
								}
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) == 20.0)
								{
									array2[(int)Math.Round(Conversion.Val((object)DataGridView8.RowCount) - 2.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value));
								}
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) == 21.0)
								{
									array2[(int)Math.Round(Conversion.Val((object)DataGridView8.RowCount) - 1.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value));
								}
							}
							else if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) >= 1.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) <= 21.0))
							{
								array2[(int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[25].Value)) - 1.0)] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value));
							}
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value)) != 0.0)
							{
								cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num44].Cells[2].Value), (object)" ','"), (object)""), DataGridView2.Rows[num44].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[7].Value))), (object)"','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"B','"), (object)""), DataGridView2.Rows[num44].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num44].Cells[6].Value), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[7].Value))), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[10].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[9].Value), (object)"','"), (object)"','"), (object)"0','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value)))), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
								OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand15.ExecuteNonQuery();
								num20++;
							}
							string selectCommandText2 = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='MDbn')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
							OleDbDataAdapter oleDbDataAdapter9 = new OleDbDataAdapter(selectCommandText2, oleDbConnection);
							DataTable dataTable9 = new DataTable("SocCashBook");
							oleDbDataAdapter9.Fill(dataTable9);
							DataGridView7.DataSource = dataTable9;
							DataGridView7.RowHeadersVisible = false;
							DataGridView7.AllowUserToAddRows = false;
							int num46 = 0;
							int num47 = DataGridView7.RowCount - 1;
							int num48 = 0;
							while (true)
							{
								int num49 = num48;
								num5 = num47;
								if (num49 > num5)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num48].Cells[1].Value, DataGridView2.Rows[num44].Cells[2].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num48].Cells[8].Value, (object)"MBil", false)), Operators.CompareObjectEqual(DataGridView7.Rows[num48].Cells[2].Value, DataGridView2.Rows[num44].Cells[8].Value, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num48].Cells[6].Value, (object)"S", false))))
								{
									num46 = 1;
									num50 = Conversions.ToLong(DataGridView7.Rows[num48].Cells[0].Value);
								}
								num48++;
							}
							if (num46 == 1)
							{
								cmdText9 = "update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value))) + " where ID =" + Conversions.ToString(num50) + "";
								OleDbCommand oleDbCommand16 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand16.ExecuteNonQuery();
							}
							else
							{
								cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num44].Cells[2].Value), (object)" ','"), (object)""), DataGridView2.Rows[num44].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"S','"), (object)""), DataGridView2.Rows[num44].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num44].Cells[6].Value), (object)"','"), (object)"000','"), (object)""), DataGridView2.Rows[num44].Cells[6].Value), (object)"','"), (object)"Summary','"), (object)"','"), (object)"0','"), (object)""), (object)(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num44].Cells[13].Value)))), (object)"','"), (object)"','"), (object)"','"), (object)"')"));
								OleDbCommand oleDbCommand17 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand17.ExecuteNonQuery();
								num20++;
							}
						}
						num44++;
					}
					cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_DueDate, Tran_Narration1, Tran_Narration2, Tran_Narration3, Tran_Amt1, Tran_Amt2,Tran_Amt3,Tran_Amt4, Tran_Amt5, Tran_Amt6, Tran_Amt7, Tran_Amt8, Tran_Amt9, Tran_Amt10, Tran_Amt11, Tran_Amt12, Tran_Amt13, Tran_Amt14, Tran_Amt15, Tran_Amt16, Tran_Amt17, Tran_Amt18, Tran_Amt19, Tran_Amt20, Tran_Amt21) values ('", DataGridView1.Rows[num16].Cells[2].Value), (object)" ','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[12].Value))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[11].Value))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value))), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[20].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[24].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[21].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[22].Value), (object)"','"), (object)"','"), (object)""), (object)array2[0]), (object)"','"), (object)""), (object)array2[1]), (object)"','"), (object)""), (object)array2[2]), (object)"','"), (object)""), (object)array2[3]), (object)"','"), (object)""), (object)array2[4]), (object)"','"), (object)""), (object)array2[5]), (object)"','"), (object)""), (object)array2[6]), (object)"','"), (object)""), (object)array2[7]), (object)"','"), (object)""), (object)array2[8]), (object)"','"), (object)""), (object)array2[9]), (object)"','"), (object)""), (object)array2[10]), (object)"','"), (object)""), (object)array2[11]), (object)"','"), (object)""), (object)array2[12]), (object)"','"), (object)""), (object)array2[13]), (object)"','"), (object)""), (object)array2[14]), (object)"','"), (object)""), (object)array2[15]), (object)"','"), (object)""), (object)array2[16]), (object)"','"), (object)""), (object)array2[17]), (object)"','"), (object)""), (object)array2[18]), (object)"','"), (object)""), (object)array2[19]), (object)"','"), (object)""), (object)array2[20]), (object)"')"));
					OleDbCommand oleDbCommand18 = new OleDbCommand(cmdText9, oleDbConnection);
					oleDbCommand18.ExecuteNonQuery();
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "MCrn", false) == 0)
				{
					double[] array3 = new double[22];
					int num51 = 0;
					int num52;
					do
					{
						array3[num51] = 0.0;
						num51++;
						num52 = num51;
						num5 = 20;
					}
					while (num52 <= num5);
					int num53 = DataGridView2.RowCount - 1;
					int num54 = 0;
					while (true)
					{
						int num55 = num54;
						num5 = num53;
						if (num55 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView2.Rows[num54].Cells[6].Value.ToString(), DataGridView1.Rows[num16].Cells[6].Value.ToString(), false) == 0), Operators.CompareObjectEqual(DataGridView2.Rows[num54].Cells[7].Value, DataGridView1.Rows[num16].Cells[7].Value, false))))
						{
							if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(15, 3), "777", false) == 0)
							{
								if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) >= 1.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) <= 19.0))
								{
									array3[(int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) - 1.0)] = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value));
								}
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) == 20.0)
								{
									array3[(int)Math.Round(Conversion.Val((object)DataGridView8.RowCount) - 2.0)] = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value));
								}
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) == 21.0)
								{
									array3[(int)Math.Round(Conversion.Val((object)DataGridView8.RowCount) - 1.0)] = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value));
								}
							}
							else if ((Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) >= 1.0) & (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) <= 21.0))
							{
								array3[(int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[25].Value)) - 1.0)] = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value));
							}
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value)) != 0.0)
							{
								cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num54].Cells[2].Value), (object)" ','"), (object)""), DataGridView2.Rows[num54].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[7].Value))), (object)"','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"B','"), (object)""), DataGridView2.Rows[num54].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num54].Cells[6].Value), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[7].Value))), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[10].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[9].Value), (object)"','"), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value))), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"')"));
								OleDbCommand oleDbCommand19 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand19.ExecuteNonQuery();
								num20++;
							}
							string selectCommandText3 = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='MCrn')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
							OleDbDataAdapter oleDbDataAdapter10 = new OleDbDataAdapter(selectCommandText3, oleDbConnection);
							DataTable dataTable10 = new DataTable("SocCashBook");
							oleDbDataAdapter10.Fill(dataTable10);
							DataGridView7.DataSource = dataTable10;
							DataGridView7.RowHeadersVisible = false;
							DataGridView7.AllowUserToAddRows = false;
							int num56 = 0;
							int num57 = DataGridView7.RowCount - 1;
							int num58 = 0;
							while (true)
							{
								int num59 = num58;
								num5 = num57;
								if (num59 > num5)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num58].Cells[1].Value, DataGridView2.Rows[num54].Cells[2].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num58].Cells[8].Value, (object)"MBil", false)), Operators.CompareObjectEqual(DataGridView7.Rows[num58].Cells[2].Value, DataGridView2.Rows[num54].Cells[8].Value, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num58].Cells[6].Value, (object)"S", false))))
								{
									num56 = 1;
									num60 = Conversions.ToLong(DataGridView7.Rows[num58].Cells[0].Value);
								}
								num58++;
							}
							if (num56 == 1)
							{
								cmdText9 = "update SocCashBook set Amount_Debit = Amount_Debit +  " + Conversions.ToString(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value))) + " where ID =" + Conversions.ToString(num60) + "";
								OleDbCommand oleDbCommand20 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand20.ExecuteNonQuery();
							}
							else
							{
								cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num54].Cells[2].Value), (object)" ','"), (object)""), DataGridView2.Rows[num54].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"S','"), (object)""), DataGridView2.Rows[num54].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num54].Cells[6].Value), (object)"','"), (object)"000','"), (object)""), DataGridView2.Rows[num54].Cells[6].Value), (object)"','"), (object)"Summary','"), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[13].Value))), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"')"));
								OleDbCommand oleDbCommand21 = new OleDbCommand(cmdText9, oleDbConnection);
								oleDbCommand21.ExecuteNonQuery();
								num20++;
							}
						}
						num54++;
					}
					cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_DueDate, Tran_Narration1, Tran_Narration2, Tran_Narration3, Tran_Amt1, Tran_Amt2,Tran_Amt3,Tran_Amt4, Tran_Amt5, Tran_Amt6, Tran_Amt7, Tran_Amt8, Tran_Amt9, Tran_Amt10, Tran_Amt11, Tran_Amt12, Tran_Amt13, Tran_Amt14, Tran_Amt15, Tran_Amt16, Tran_Amt17, Tran_Amt18, Tran_Amt19, Tran_Amt20, Tran_Amt21) values ('", DataGridView1.Rows[num16].Cells[2].Value), (object)" ','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[12].Value))), (object)"','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[11].Value))), (object)"','"), (object)"0','"), (object)""), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num16].Cells[13].Value))), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[20].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[24].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[21].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[22].Value), (object)"','"), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[0], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[1], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[2], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[3], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[4], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[5], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[6], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[7], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[8], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[9], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[10], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[11], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[12], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[13], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[14], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[15], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[16], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[17], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[18], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[19], 2))), (object)"','"), (object)""), (object)(0.0 - Math.Round(array3[20], 2))), (object)"')"));
					OleDbCommand oleDbCommand22 = new OleDbCommand(cmdText9, oleDbConnection);
					oleDbCommand22.ExecuteNonQuery();
				}
				if ((Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Pymt", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Rcpt", false) == 0) | (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Ctra", false) == 0))
				{
					num19 = 1;
					num20 = 1;
					string text6 = DataGridView1.Rows[num16].Cells[17].Value.ToString();
					string text7 = DataGridView1.Rows[num16].Cells[20].Value.ToString();
					string text8 = DataGridView1.Rows[num16].Cells[19].Value.ToString();
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[18].Value.ToString(), "", false) != 0)
					{
						text6 = Strings.Trim(text6 + " Bill No." + DataGridView1.Rows[num16].Cells[18].Value.ToString());
					}
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[21].Value.ToString(), "", false) != 0)
					{
						text7 = Strings.Trim(text7 + " " + DataGridView1.Rows[num16].Cells[21].Value.ToString());
					}
					text6 = text6.ToString().Replace("'", "''");
					text7 = text7.ToString().Replace("'", "''");
					text8 = text8.ToString().Replace("'", "''");
					int num61 = DataGridView2.RowCount - 1;
					int num62 = 0;
					while (true)
					{
						int num63 = num62;
						num5 = num61;
						if (num63 > num5)
						{
							break;
						}
						double num64 = 0.0;
						double num65 = 0.0;
						if (((Operators.CompareString(DataGridView2.Rows[num62].Cells[6].Value.ToString(), "Pymt", false) == 0) | (Operators.CompareString(DataGridView2.Rows[num62].Cells[6].Value.ToString(), "Rcpt", false) == 0) | (Operators.CompareString(DataGridView2.Rows[num62].Cells[6].Value.ToString(), "Ctra", false) == 0)) && Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject((object)(Operators.CompareString(DataGridView2.Rows[num62].Cells[6].Value.ToString(), DataGridView1.Rows[num16].Cells[6].Value.ToString(), false) == 0), Operators.CompareObjectEqual(DataGridView2.Rows[num62].Cells[7].Value, DataGridView1.Rows[num16].Cells[7].Value, false)), (object)(Operators.CompareString(DataGridView2.Rows[num62].Cells[27].Value.ToString(), DataGridView1.Rows[num16].Cells[27].Value.ToString(), false) == 0)), Operators.CompareObjectEqual(DataGridView2.Rows[num62].Cells[28].Value, DataGridView1.Rows[num16].Cells[28].Value, false))))
						{
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num62].Cells[13].Value)) >= 0.0)
							{
								num65 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num62].Cells[13].Value));
								num64 = 0.0;
							}
							else
							{
								num65 = 0.0;
								num64 = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num62].Cells[13].Value));
							}
							DataGridView2.Rows[num62].Cells[29].Value = DataGridView2.Rows[num62].Cells[29].Value.ToString().Replace("'", "''");
							DataGridView2.Rows[num62].Cells[30].Value = DataGridView2.Rows[num62].Cells[30].Value.ToString().Replace("'", "''");
							cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3, SubTranType, SubTranNo) values ('", DataGridView1.Rows[num16].Cells[2].Value), (object)" ','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num19)), (object)"','"), (object)"N','"), (object)""), DataGridView1.Rows[num16].Cells[8].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[6].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[7].Value), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[29].Value), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[30].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[16].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num64)), (object)"','"), (object)""), (object)Conversion.Val((object)num65)), (object)"','"), (object)""), (object)text6), (object)"','"), (object)""), (object)text7), (object)"','"), (object)""), (object)text8), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[27].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[28].Value), (object)"')"));
							OleDbCommand oleDbCommand23 = new OleDbCommand(cmdText9, oleDbConnection);
							oleDbCommand23.ExecuteNonQuery();
							num19++;
							cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3, SubTranType, SubTranNo) values ('", DataGridView2.Rows[num62].Cells[2].Value), (object)" ','"), (object)""), DataGridView2.Rows[num62].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[7].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"N','"), (object)""), DataGridView2.Rows[num62].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[6].Value), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[7].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[29].Value), (object)"','"), (object)""), DataGridView1.Rows[num16].Cells[30].Value), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[16].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num65)), (object)"','"), (object)""), (object)Conversion.Val((object)num64)), (object)"','"), (object)""), (object)text6), (object)"','"), (object)""), (object)text7), (object)"','"), (object)""), (object)text8), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[27].Value), (object)"','"), (object)""), DataGridView2.Rows[num62].Cells[28].Value), (object)"')"));
							oleDbCommand23 = new OleDbCommand(cmdText9, oleDbConnection);
							oleDbCommand23.ExecuteNonQuery();
							num20++;
						}
						num62++;
					}
				}
				if (Operators.CompareString(DataGridView1.Rows[num16].Cells[6].Value.ToString(), "Jrnl", false) == 0)
				{
					num19 = 1;
					num20 = 1;
					string text9 = DataGridView1.Rows[num16].Cells[17].Value.ToString();
					string text10 = DataGridView1.Rows[num16].Cells[20].Value.ToString();
					string text11 = DataGridView1.Rows[num16].Cells[19].Value.ToString();
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[18].Value.ToString(), "", false) != 0)
					{
						text9 = Strings.Trim(text9 + " Bill No." + DataGridView1.Rows[num16].Cells[18].Value.ToString());
					}
					if (Operators.CompareString(DataGridView1.Rows[num16].Cells[21].Value.ToString(), "", false) != 0)
					{
						text10 = Strings.Trim(text10 + " " + DataGridView1.Rows[num16].Cells[21].Value.ToString());
					}
					text9 = text9.ToString().Replace("'", "''");
					text10 = text10.ToString().Replace("'", "''");
					text11 = text11.ToString().Replace("'", "''");
					int num66 = DataGridView3.RowCount - 1;
					int num67 = 0;
					while (true)
					{
						int num68 = num67;
						num5 = num66;
						if (num68 > num5)
						{
							break;
						}
						double num69 = 0.0;
						double num70 = 0.0;
						if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView3.Rows[num67].Cells[6].Value.ToString(), DataGridView1.Rows[num16].Cells[6].Value.ToString(), false) == 0), Operators.CompareObjectEqual(DataGridView3.Rows[num67].Cells[7].Value, DataGridView1.Rows[num16].Cells[7].Value, false))))
						{
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num67].Cells[13].Value)) >= 0.0)
							{
								num70 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num67].Cells[13].Value));
								num69 = 0.0;
							}
							else
							{
								num70 = 0.0;
								num69 = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num67].Cells[13].Value));
							}
							cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView3.Rows[num67].Cells[2].Value), (object)" ','"), (object)""), DataGridView3.Rows[num67].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView3.Rows[num67].Cells[7].Value), (object)"','"), (object)"0','"), (object)"N','"), (object)""), DataGridView3.Rows[num67].Cells[8].Value), (object)"','"), (object)""), DataGridView3.Rows[num67].Cells[6].Value), (object)"','"), (object)""), DataGridView3.Rows[num67].Cells[7].Value), (object)"','"), (object)"000','"), (object)"By Journal','"), (object)""), DataGridView3.Rows[num67].Cells[16].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num70)), (object)"','"), (object)""), (object)Conversion.Val((object)num69)), (object)"','"), (object)""), (object)text9), (object)"','"), (object)""), (object)text10), (object)"','"), (object)""), (object)text11), (object)"')"));
							OleDbCommand oleDbCommand24 = new OleDbCommand(cmdText9, oleDbConnection);
							oleDbCommand24.ExecuteNonQuery();
							num20++;
							int num71 = DataGridView3.RowCount - 1;
							int num72 = 0;
							while (true)
							{
								int num73 = num72;
								num5 = num71;
								if (num73 > num5)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject((object)(Operators.CompareString(DataGridView3.Rows[num72].Cells[6].Value.ToString(), DataGridView1.Rows[num16].Cells[6].Value.ToString(), false) == 0), Operators.CompareObjectEqual(DataGridView3.Rows[num72].Cells[7].Value, DataGridView1.Rows[num16].Cells[7].Value, false))))
								{
									if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num72].Cells[13].Value)) >= 0.0)
									{
										num70 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num72].Cells[13].Value));
										num69 = 0.0;
									}
									else
									{
										num70 = 0.0;
										num69 = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num72].Cells[13].Value));
									}
									if (num67 != num72)
									{
										cmdText9 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView3.Rows[num67].Cells[2].Value), (object)" ','"), (object)""), DataGridView3.Rows[num72].Cells[8].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num18)), (object)"','"), (object)""), DataGridView3.Rows[num72].Cells[7].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num20)), (object)"','"), (object)"O','"), (object)""), DataGridView3.Rows[num72].Cells[8].Value), (object)"','"), (object)""), DataGridView3.Rows[num72].Cells[6].Value), (object)"','"), (object)""), DataGridView3.Rows[num72].Cells[7].Value), (object)"','"), (object)""), DataGridView3.Rows[num72].Cells[29].Value), (object)"','"), (object)""), DataGridView3.Rows[num72].Cells[30].Value), (object)"','"), (object)""), DataGridView3.Rows[num72].Cells[16].Value), (object)"','"), (object)""), (object)Conversion.Val((object)num70)), (object)"','"), (object)""), (object)Conversion.Val((object)num69)), (object)"','"), (object)""), (object)text9), (object)"','"), (object)""), (object)text10), (object)"','"), (object)""), (object)text11), (object)"')"));
										oleDbCommand24 = new OleDbCommand(cmdText9, oleDbConnection);
										oleDbCommand24.ExecuteNonQuery();
										num20++;
									}
								}
								num72++;
							}
						}
						num67++;
					}
				}
				pb1.Value = (int)Math.Round((double)num16 / (double)(DataGridView1.RowCount + 1) * 100.0);
				num16++;
			}
			oleDbConnection.Close();
			Interaction.MsgBox((object)"REBUILD COMPLETED", (MsgBoxStyle)0, (object)null);
			Close();
			MyProject.Forms.frmMenu.Close();
		}
	}

	private void frmRebuild_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmRebuild_Load(object sender, EventArgs e)
	{
		pb1.Value = 0;
		grpVisible.Visible = false;
		btnCashBank.Enabled = Conversions.ToBoolean("True");
	}

	private void Button1_Click(object sender, EventArgs e)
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
