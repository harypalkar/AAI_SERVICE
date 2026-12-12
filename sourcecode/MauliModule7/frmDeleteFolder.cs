using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmDeleteFolder : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("chkpdfemail")]
	private CheckBox _chkpdfemail;

	[AccessedThroughProperty("chkpdfbillfile")]
	private CheckBox _chkpdfbillfile;

	[AccessedThroughProperty("chkpdfreceiptfile")]
	private CheckBox _chkpdfreceiptfile;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("lblDataPath")]
	private Label _lblDataPath;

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

	internal virtual CheckBox chkpdfemail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkpdfemail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkpdfemail = value;
		}
	}

	internal virtual CheckBox chkpdfbillfile
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkpdfbillfile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkpdfbillfile = value;
		}
	}

	internal virtual CheckBox chkpdfreceiptfile
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkpdfreceiptfile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkpdfreceiptfile = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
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

	internal virtual Label lblDataPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDataPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDataPath = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDeleteFolder()
	{
		base.KeyDown += frmDeleteFolder_KeyDown;
		base.Load += frmDeleteFolder_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmDeleteFolder));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.chkpdfemail = new System.Windows.Forms.CheckBox();
		this.chkpdfbillfile = new System.Windows.Forms.CheckBox();
		this.chkpdfreceiptfile = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.lblDataPath = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(24, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(10, 13);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 3;
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(64, 240);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(41, 66);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 7;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(133, 201);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(111, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.chkpdfemail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkpdfemail;
		location = new System.Drawing.Point(54, 29);
		checkBox.Location = location;
		this.chkpdfemail.Name = "chkpdfemail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkpdfemail;
		size = new System.Drawing.Size(65, 17);
		checkBox2.Size = size;
		this.chkpdfemail.TabIndex = 42;
		this.chkpdfemail.Text = "pdfemail";
		this.chkpdfemail.UseVisualStyleBackColor = true;
		this.chkpdfbillfile.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkpdfbillfile;
		location = new System.Drawing.Point(54, 65);
		checkBox3.Location = location;
		this.chkpdfbillfile.Name = "chkpdfbillfile";
		System.Windows.Forms.CheckBox checkBox4 = this.chkpdfbillfile;
		size = new System.Drawing.Size(70, 17);
		checkBox4.Size = size;
		this.chkpdfbillfile.TabIndex = 43;
		this.chkpdfbillfile.Text = "pdfBillFile";
		this.chkpdfbillfile.UseVisualStyleBackColor = true;
		this.chkpdfreceiptfile.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkpdfreceiptfile;
		location = new System.Drawing.Point(54, 102);
		checkBox5.Location = location;
		this.chkpdfreceiptfile.Name = "chkpdfreceiptfile";
		System.Windows.Forms.CheckBox checkBox6 = this.chkpdfreceiptfile;
		size = new System.Drawing.Size(94, 17);
		checkBox6.Size = size;
		this.chkpdfreceiptfile.TabIndex = 44;
		this.chkpdfreceiptfile.Text = "pdfReceiptFile";
		this.chkpdfreceiptfile.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.chkpdfemail);
		this.GroupBox1.Controls.Add(this.chkpdfreceiptfile);
		this.GroupBox1.Controls.Add(this.chkpdfbillfile);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(36, 32);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(182, 143);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 45;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Clear Folder";
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(12, 201);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(111, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 46;
		this.btnUpdate.Text = "&Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.lblDataPath.AutoSize = true;
		System.Windows.Forms.Label label = this.lblDataPath;
		location = new System.Drawing.Point(15, 9);
		label.Location = location;
		this.lblDataPath.Name = "lblDataPath";
		System.Windows.Forms.Label label2 = this.lblDataPath;
		size = new System.Drawing.Size(55, 13);
		label2.Size = size;
		this.lblDataPath.TabIndex = 47;
		this.lblDataPath.Text = "Data Path";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(254, 267);
		this.ClientSize = size;
		this.Controls.Add(this.lblDataPath);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDeleteFolder";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Check Difference";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmDeleteFolder_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmDeleteFolder_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("DeleteFolder");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT DeleteFolder.ID, DeleteFolder.SrNo, DeleteFolder.FolderName, DeleteFolder.PathName, DeleteFolder.Opt1, DeleteFolder.Opt2 FROM DeleteFolder WHERE (DeleteFolder.PathName ='" + lblDataPath.Text.Trim() + "') ORDER BY DeleteFolder.SrNo", selectConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		checked
		{
			if (DataGridView1.RowCount == 0)
			{
				chkpdfemail.Checked = false;
				chkpdfbillfile.Checked = false;
				chkpdfreceiptfile.Checked = false;
				btnUpdate.Text = "Save";
			}
			else
			{
				int num = DataGridView1.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString(), "pdfemail", false) == 0)
					{
						chkpdfemail.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[4].Value);
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString(), "pdfBillFile", false) == 0)
					{
						chkpdfbillfile.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[4].Value);
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString(), "pdfReceiptFile", false) == 0)
					{
						chkpdfreceiptfile.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[4].Value);
					}
					num2++;
				}
				btnUpdate.Text = "Update";
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		checked
		{
			if (Operators.CompareString(btnUpdate.Text, "Save", false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
				OleDbCommand oleDbCommand = new OleDbCommand();
				string cmdText = "Insert Into DeleteFolder (SrNo, FolderName, PathName, Opt1, Opt2) values ('1','pdfemail','" + lblDataPath.Text.Trim() + "', '" + chkpdfemail.Checked + "', '')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "Insert Into DeleteFolder (SrNo, FolderName, PathName, Opt1, Opt2) values ('2','pdfBillFile','" + lblDataPath.Text.Trim() + "', '" + chkpdfbillfile.Checked + "', '')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = "Insert Into DeleteFolder (SrNo, FolderName, PathName, Opt1, Opt2) values ('2','pdfReceiptFile','" + lblDataPath.Text.Trim() + "', '" + chkpdfreceiptfile.Checked + "', '')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			else
			{
				int num = DataGridView1.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString(), "pdfemail", false) == 0)
					{
						OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
						string cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update DeleteFolder set Opt1 = '" + chkpdfemail.Checked, "' where Id ="), DataGridView1.Rows[num2].Cells[0].Value), (object)""));
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand2.ExecuteNonQuery();
						oleDbConnection2.Close();
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString(), "pdfBillFile", false) == 0)
					{
						OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
						string cmdText3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update DeleteFolder set Opt1 = '" + chkpdfbillfile.Checked, "' where Id ="), DataGridView1.Rows[num2].Cells[0].Value), (object)""));
						OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand3.ExecuteNonQuery();
						oleDbConnection3.Close();
					}
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[2].Value.ToString(), "pdfReceiptFile", false) == 0)
					{
						OleDbConnection oleDbConnection4 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socAppDataPath + "SocGeneral.accdb");
						string cmdText4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update DeleteFolder set Opt1 = '" + chkpdfreceiptfile.Checked, "' where Id ="), DataGridView1.Rows[num2].Cells[0].Value), (object)""));
						OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText4, oleDbConnection4);
						oleDbConnection4.Open();
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection4.Close();
					}
					num2++;
				}
			}
			Close();
		}
	}
}
