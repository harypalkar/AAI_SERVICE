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
public class frmEmailSetting : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("txtMailId")]
	private TextBox _txtMailId;

	[AccessedThroughProperty("txtEmailPassword")]
	private TextBox _txtEmailPassword;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	internal virtual Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Timer1 = value;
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

	internal virtual TextBox txtMailId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMailId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMailId_KeyDown;
			if (_txtMailId != null)
			{
				_txtMailId.KeyDown -= value2;
			}
			_txtMailId = value;
			if (_txtMailId != null)
			{
				_txtMailId.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtEmailPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtEmailPassword_KeyDown;
			if (_txtEmailPassword != null)
			{
				_txtEmailPassword.KeyDown -= value2;
			}
			_txtEmailPassword = value;
			if (_txtEmailPassword != null)
			{
				_txtEmailPassword.KeyDown += value2;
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

	[DebuggerNonUserCode]
	public frmEmailSetting()
	{
		base.KeyDown += frmEmailSetting_KeyDown;
		base.Load += frmEmailSetting_Load;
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmEmailSetting));
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.Label4 = new System.Windows.Forms.Label();
		this.lblType = new System.Windows.Forms.Label();
		this.txtMailId = new System.Windows.Forms.TextBox();
		this.txtEmailPassword = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnOk = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label = this.Label4;
		System.Drawing.Point location = new System.Drawing.Point(100, 40);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		System.Drawing.Size size = new System.Drawing.Size(116, 20);
		label2.Size = size;
		this.Label4.TabIndex = 31;
		this.Label4.Text = "Email Setting";
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblType;
		location = new System.Drawing.Point(45, 129);
		label3.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label4 = this.lblType;
		size = new System.Drawing.Size(82, 13);
		label4.Size = size;
		this.lblType.TabIndex = 30;
		this.lblType.Text = "Society eMail Id";
		System.Windows.Forms.TextBox textBox = this.txtMailId;
		location = new System.Drawing.Point(137, 126);
		textBox.Location = location;
		this.txtMailId.Name = "txtMailId";
		System.Windows.Forms.TextBox textBox2 = this.txtMailId;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtMailId.TabIndex = 0;
		System.Windows.Forms.TextBox textBox3 = this.txtEmailPassword;
		location = new System.Drawing.Point(137, 184);
		textBox3.Location = location;
		this.txtEmailPassword.Name = "txtEmailPassword";
		this.txtEmailPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtEmailPassword;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtEmailPassword.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(45, 187);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(76, 13);
		label6.Size = size;
		this.Label1.TabIndex = 34;
		this.Label1.Text = "App Passcode";
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(163, 312);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnOk;
		location = new System.Drawing.Point(58, 312);
		button3.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button4 = this.btnOk;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnOk.TabIndex = 2;
		this.btnOk.Text = "&Update";
		this.btnOk.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(4, 27);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(12, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 37;
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(262, 23);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(22, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 38;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(236, 312);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtEmailPassword);
		this.Controls.Add(this.txtMailId);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.lblType);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmEmailSetting";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Email Setting";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmEmailSetting_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmEmailSetting_Load(object sender, EventArgs e)
	{
		GetFillGrid();
		grpVisible.Visible = false;
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocEmail", selectConnection);
		DataTable dataTable = new DataTable("SocEmail");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		if (DataGridView1.RowCount > 0)
		{
			txtMailId.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[1].Value);
			txtEmailPassword.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[2].Value);
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string cmdText = "Delete * From SocEmail";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		cmdText = "Insert Into SocEmail (EmailAdd,EmailPassword) values ('" + txtMailId.Text + "','" + txtEmailPassword.Text + "')";
		oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Close();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtMailId_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtEmailPassword.Focus();
		}
	}

	private void txtEmailPassword_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}
}
