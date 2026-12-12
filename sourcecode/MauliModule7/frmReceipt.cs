using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReceipt : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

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

	[DebuggerNonUserCode]
	public frmReceipt()
	{
		base.Load += frmReceipt_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReceipt));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(469, 517);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 22;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(342, 517);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnDelete.TabIndex = 21;
		this.btnDelete.Text = "Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(207, 517);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnUpdate.TabIndex = 20;
		this.btnUpdate.Text = "Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(77, 517);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 19;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(0, 0);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(996, 500);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 18;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.DataGridView1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReceipt";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmReceipt";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
	}

	public DataSet GetFillGrid()
	{
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Rcpt' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[1].Visible = false;
		DataGridView1.Columns[2].Visible = false;
		DataGridView1.Columns[3].Visible = false;
		DataGridView1.Columns[4].Visible = false;
		DataGridView1.Columns[5].Visible = false;
		DataGridView1.Columns[6].Width = 50;
		DataGridView1.Columns[7].Width = 100;
		DataGridView1.Columns[8].Width = 100;
		DataGridView1.Columns[9].Width = 200;
		DataGridView1.Columns[10].Visible = false;
		DataGridView1.Columns[11].Visible = false;
		DataGridView1.Columns[12].Width = 100;
		DataGridView1.Columns[13].Visible = false;
		DataGridView1.Columns[14].Visible = false;
		if (DataGridView1.RowCount == 0)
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
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void frmReceipt_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		frmReceiptDetails frmReceiptDetails2 = new frmReceiptDetails();
		frmReceiptDetails2.Text = " Receipt Add ";
		frmReceiptDetails2.btnSave.Text = "&Save";
		if (DataGridView1.RowCount > 0)
		{
			frmReceiptDetails2.txtNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView1.Rows
				select Conversions.ToInteger(T.Cells["SocTranNo"].Value)).Max());
		}
		else
		{
			frmReceiptDetails2.txtNo.Text = Conversions.ToString(1);
		}
		frmReceiptDetails2.btnAddGrid.Visible = true;
		frmReceiptDetails2.btnUpdateGrid.Visible = false;
		frmReceiptDetails2.btnDeleteGrid.Visible = false;
		frmReceiptDetails2.ShowDialog();
		frmReceiptDetails2 = null;
		GetFillGrid();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		frmReceiptDetails frmReceiptDetails2 = new frmReceiptDetails();
		frmReceiptDetails2.Text = " Receipt Update ";
		frmReceiptDetails2.btnSave.Text = "&Update";
		frmReceiptDetails2.btnAddGrid.Visible = false;
		frmReceiptDetails2.btnUpdateGrid.Visible = true;
		frmReceiptDetails2.btnDeleteGrid.Visible = true;
		frmReceiptDetails2.ShowDialog();
		frmReceiptDetails2 = null;
		GetFillGrid();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		frmReceiptDetails frmReceiptDetails2 = new frmReceiptDetails();
		frmReceiptDetails2.Text = " Receipt Delete ";
		frmReceiptDetails2.btnSave.Text = "&Delete";
		frmReceiptDetails2.btnAddGrid.Visible = false;
		frmReceiptDetails2.btnUpdateGrid.Visible = false;
		frmReceiptDetails2.btnDeleteGrid.Visible = false;
		frmReceiptDetails2.ShowDialog();
		frmReceiptDetails2 = null;
		GetFillGrid();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
