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
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmSocLoginInfo : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnModify")]
	private Button _btnModify;

	[AccessedThroughProperty("txtMaxSocCode")]
	private TextBox _txtMaxSocCode;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblSrno")]
	private Label _lblSrno;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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

	internal virtual Button btnModify
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnModify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnModify_Click;
			if (_btnModify != null)
			{
				_btnModify.Click -= value2;
			}
			_btnModify = value;
			if (_btnModify != null)
			{
				_btnModify.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMaxSocCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaxSocCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaxSocCode = value;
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

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual Label lblSrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSrno = value;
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

	[DebuggerNonUserCode]
	public frmSocLoginInfo()
	{
		base.Load += frmSocLoginInfo_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocLoginInfo));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnModify = new System.Windows.Forms.Button();
		this.txtMaxSocCode = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblSrno = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView1.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
		dataGridViewCellStyle.Padding = padding;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(12, 65);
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
		System.Drawing.Size size = new System.Drawing.Size(568, 329);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 5;
		System.Windows.Forms.Button button = this.btnModify;
		location = new System.Drawing.Point(197, 412);
		button.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button2 = this.btnModify;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnModify.TabIndex = 2;
		this.btnModify.Text = "Update";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMaxSocCode;
		location = new System.Drawing.Point(12, 418);
		textBox.Location = location;
		this.txtMaxSocCode.Name = "txtMaxSocCode";
		System.Windows.Forms.TextBox textBox2 = this.txtMaxSocCode;
		size = new System.Drawing.Size(56, 20);
		textBox2.Size = size;
		this.txtMaxSocCode.TabIndex = 76;
		this.txtMaxSocCode.Text = "0";
		this.txtMaxSocCode.Visible = false;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(302, 411);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(407, 411);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Text = "Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnAdd;
		location = new System.Drawing.Point(92, 412);
		button7.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button8 = this.btnAdd;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label6.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(120, 513);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(348, 15);
		label2.Size = size;
		this.Label6.TabIndex = 87;
		this.Label6.Text = "9869045370 / 9969507742 Email ID : maulisoftware07@gmail.com";
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label5.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(32, 36);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(530, 15);
		label4.Size = size;
		this.Label5.TabIndex = 86;
		this.Label5.Text = "379/D-43(Part-2), Sugam Co-op. Hsg. Soc. Ltd, Sector-3, Charkop, Kandiwali (W), Mumbai - 400 067.";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label3.Font = new System.Drawing.Font("Times New Roman", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(114, 475);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(374, 24);
		label6.Size = size;
		this.Label3.TabIndex = 85;
		this.Label3.Text = "MAULI SOFTWARE & ACCOUNTS LLP";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label2.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(1, 462);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(134, 13);
		label8.Size = size;
		this.Label2.TabIndex = 84;
		this.Label2.Text = "Developed && Markted by";
		this.Panel1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel1.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(-2, 9);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(594, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 88;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label1.Font = new System.Drawing.Font("Times New Roman", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(180, 12);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(232, 26);
		label10.Size = size;
		this.Label1.TabIndex = 90;
		this.Label1.Text = "MAULI SOFTWARE";
		this.Panel2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(-2, 462);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(594, 79);
		panel4.Size = size;
		this.Panel2.TabIndex = 89;
		this.lblSrno.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblSrno;
		location = new System.Drawing.Point(401, 544);
		label11.Location = location;
		this.lblSrno.Name = "lblSrno";
		System.Windows.Forms.Label label12 = this.lblSrno;
		size = new System.Drawing.Size(39, 13);
		label12.Size = size;
		this.lblSrno.TabIndex = 86;
		this.lblSrno.Text = "Label2";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.lblSrno);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnModify);
		this.Controls.Add(this.txtMaxSocCode);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.btnAdd);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocLoginInfo";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Login Master ";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmSocLoginInfo_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(Constant.CnString3);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (Operators.CompareString(Constant.loginStatus, "A", false) == 0)
		{
			btnAdd.Visible = true;
			btnDelete.Visible = true;
			oleDbDataAdapter = new OleDbDataAdapter("select * from SoftUser order by LogID asc", oleDbConnection);
		}
		else
		{
			btnAdd.Visible = false;
			btnDelete.Visible = false;
			oleDbDataAdapter = new OleDbDataAdapter("select * from SoftUser WHERE USERNAME = '" + Constant.loginUser + "' order by LogID asc", oleDbConnection);
		}
		DataTable dataTable = new DataTable("User");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[0].HeaderText = "LoginId";
		DataGridView1.Columns[1].HeaderText = "User Name";
		DataGridView1.Columns[2].HeaderText = "Password";
		DataGridView1.Columns[3].HeaderText = "Type";
		DataGridView1.Columns[4].HeaderText = "Level";
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[1].Width = 350;
		DataGridView1.Columns[2].Width = 350;
		DataGridView1.Columns[3].Width = 100;
		DataGridView1.Columns[4].Width = 100;
		DataGridView1.Columns[2].Visible = false;
		DataGridView1.AllowUserToAddRows = false;
		int num = default(int);
		if (DataGridView1.RowCount != 0)
		{
			num = (from DataGridViewRow T in DataGridView1.Rows
				select Conversions.ToInteger(T.Cells["LogId"].Value)).Max();
		}
		else
		{
			btnDelete.Enabled = false;
			btnModify.Enabled = false;
		}
		txtMaxSocCode.Text = Conversions.ToString(checked(num + 1));
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		LoginDetails loginDetails = new LoginDetails();
		loginDetails.Text = " New User Creation";
		loginDetails.lblLogId.Text = txtMaxSocCode.Text;
		loginDetails.btnSave.Text = "Save";
		loginDetails.txtUserType.Text = "USER";
		loginDetails.ShowDialog();
		loginDetails = null;
		GetFillGrid();
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		LoginDetails loginDetails = new LoginDetails();
		loginDetails.Text = " User Update ";
		loginDetails.btnSave.Text = "Update";
		loginDetails.lblLogId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
		loginDetails.txtUserName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		loginDetails.txtUserPassword.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		loginDetails.txtUserType.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		loginDetails.txtUserLevel.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		if (Operators.CompareString(DataGridView1.CurrentRow.Cells[3].Value.ToString(), "ADMIN", false) == 0)
		{
			loginDetails.txtUserLevel.Enabled = false;
		}
		else
		{
			loginDetails.txtUserLevel.Enabled = true;
		}
		loginDetails.ShowDialog();
		loginDetails = null;
		GetFillGrid();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		LoginDetails loginDetails = new LoginDetails();
		loginDetails.Text = " User Delete ";
		loginDetails.btnSave.Text = "Delete";
		loginDetails.lblLogId.Text = Conversions.ToString(DataGridView1.CurrentRow.Cells[0].Value);
		loginDetails.txtUserName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
		loginDetails.txtUserPassword.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
		loginDetails.txtUserType.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
		loginDetails.txtUserLevel.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
		loginDetails.ShowDialog();
		loginDetails = null;
		GetFillGrid();
	}
}
