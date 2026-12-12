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
public class frmImportStatMaster : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("btnCashBank")]
	private Button _btnCashBank;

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

	[DebuggerNonUserCode]
	public frmImportStatMaster()
	{
		base.Load += frmImportStatMaster_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmImportStatMaster));
		this.Button1 = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.btnCashBank = new System.Windows.Forms.Button();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.Button1;
		System.Drawing.Point location = new System.Drawing.Point(61, 188);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		System.Drawing.Size size = new System.Drawing.Size(200, 65);
		button2.Size = size;
		this.Button1.TabIndex = 12;
		this.Button1.Text = "E&xit";
		this.Button1.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(12, 12);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(33, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 11;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView4;
		location = new System.Drawing.Point(6, 90);
		dataGridView.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView4;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView4.TabIndex = 7;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView3;
		location = new System.Drawing.Point(6, 19);
		dataGridView3.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView3;
		size = new System.Drawing.Size(10, 15);
		dataGridView4.Size = size;
		this.DataGridView3.TabIndex = 6;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView7;
		location = new System.Drawing.Point(6, 74);
		dataGridView5.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView7.TabIndex = 5;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView1;
		location = new System.Drawing.Point(6, 56);
		dataGridView7.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView1.TabIndex = 1;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView2;
		location = new System.Drawing.Point(6, 40);
		dataGridView9.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView2.TabIndex = 2;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(2, 342);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(312, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 10;
		System.Windows.Forms.Button button3 = this.btnCashBank;
		location = new System.Drawing.Point(61, 86);
		button3.Location = location;
		this.btnCashBank.Name = "btnCashBank";
		System.Windows.Forms.Button button4 = this.btnCashBank;
		size = new System.Drawing.Size(200, 65);
		button4.Size = size;
		this.btnCashBank.TabIndex = 9;
		this.btnCashBank.Text = "Start";
		this.btnCashBank.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.btnCashBank);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmImportStatMaster";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Import Statutory master";
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
	}

	private void btnCashBank_Click(object sender, EventArgs e)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select * from Member ORDER BY Member.MemRegn", selectConnection);
		DataTable dataTable = new DataTable("Member");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 7;
		DataGridView2.RowCount = 0;
		if (DataGridView1.RowCount >= 1)
		{
			Interaction.MsgBox((object)"Can not Import as data is alread exist", (MsgBoxStyle)0, (object)null);
			return;
		}
		pb1.Value = 20;
		checked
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
				DataGridView2.Rows[num2].Cells[0].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[1].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[2].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[11].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[3].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[14].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[4].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[15].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[5].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[16].Value.ToString().Trim();
				DataGridView2.Rows[num2].Cells[6].Value = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[17].Value.ToString().Trim();
				num2++;
			}
			pb1.Value = 40;
			int num5 = DataGridView2.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView2.Rows[num6].Cells[0].Value = DataGridView2.Rows[num6].Cells[0].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[num6].Cells[1].Value = DataGridView2.Rows[num6].Cells[1].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[num6].Cells[2].Value = DataGridView2.Rows[num6].Cells[2].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[num6].Cells[3].Value = DataGridView2.Rows[num6].Cells[3].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[num6].Cells[4].Value = DataGridView2.Rows[num6].Cells[4].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[num6].Cells[5].Value = DataGridView2.Rows[num6].Cells[5].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[num6].Cells[6].Value = DataGridView2.Rows[num6].Cells[6].Value.ToString().Replace("'", "''");
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
				oleDbConnection.Open();
				string cmdText = "Insert Into Member (MemID, MemRegn, MemName, MemName1, MemName2, MemName3, Raddress, Paddress, FlatNo, CostofFlat, Constcost, SFCont, IsTransfer, IsActive, MemElecName, Gender, MemElecName1, MemElecName2, MemElecName3) values ('" + Conversions.ToString(Conversion.Val((object)(num6 + 1))) + "','" + DataGridView2.Rows[num6].Cells[0].Value.ToString().Trim() + "','" + DataGridView2.Rows[num6].Cells[3].Value.ToString().Trim() + "','" + DataGridView2.Rows[num6].Cells[4].Value.ToString().Trim() + "','" + DataGridView2.Rows[num6].Cells[5].Value.ToString().Trim() + "','" + DataGridView2.Rows[num6].Cells[6].Value.ToString().Trim() + "','','','" + DataGridView2.Rows[num6].Cells[2].Value.ToString().Trim() + "','','','','N','Y','','','','','')";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "Insert Into JReg (MemID) values ('" + Conversions.ToString(Conversion.Val((object)(num6 + 1))) + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "Insert Into IReg (MemID) values ('" + Conversions.ToString(Conversion.Val((object)(num6 + 1))) + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "Insert Into PReg (MemID) values ('" + Conversions.ToString(Conversion.Val((object)(num6 + 1))) + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "Insert Into SReg (MemID) values ('" + Conversions.ToString(Conversion.Val((object)(num6 + 1))) + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "Insert Into SFLed (MemID) values ('" + Conversions.ToString(Conversion.Val((object)(num6 + 1))) + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				num6++;
			}
			pb1.Value = 100;
			Close();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmImportStatMaster_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		pb1.Value = 0;
	}
}
