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
public class frmStatSocietyDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtRegnDate")]
	private TextBox _txtRegnDate;

	[AccessedThroughProperty("txtShare")]
	private TextBox _txtShare;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lblSocCode")]
	private Label _lblSocCode;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtRegnNo")]
	private TextBox _txtRegnNo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	internal virtual TextBox txtRegnDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRegnDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRegnDate_KeyDown;
			if (_txtRegnDate != null)
			{
				_txtRegnDate.KeyDown -= value2;
			}
			_txtRegnDate = value;
			if (_txtRegnDate != null)
			{
				_txtRegnDate.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtShare
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShare;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtShare_KeyDown;
			if (_txtShare != null)
			{
				_txtShare.KeyDown -= value2;
			}
			_txtShare = value;
			if (_txtShare != null)
			{
				_txtShare.KeyDown += value2;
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

	internal virtual Label lblSocCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSocCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSocCode = value;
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

	internal virtual TextBox txtAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAddress_KeyDown;
			if (_txtAddress != null)
			{
				_txtAddress.KeyDown -= value2;
			}
			_txtAddress = value;
			if (_txtAddress != null)
			{
				_txtAddress.KeyDown += value2;
			}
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

	internal virtual TextBox txtRegnNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRegnNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRegnNo_KeyDown;
			if (_txtRegnNo != null)
			{
				_txtRegnNo.KeyDown -= value2;
			}
			_txtRegnNo = value;
			if (_txtRegnNo != null)
			{
				_txtRegnNo.KeyDown += value2;
			}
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

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtName_KeyDown;
			if (_txtName != null)
			{
				_txtName.KeyDown -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.KeyDown += value2;
			}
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
	public frmStatSocietyDetail()
	{
		base.Load += frmStatSocietyDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatSocietyDetail));
		this.txtRegnDate = new System.Windows.Forms.TextBox();
		this.txtShare = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.lblSocCode = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtRegnNo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.txtName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.txtRegnDate.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtRegnDate;
		System.Drawing.Point location = new System.Drawing.Point(205, 331);
		textBox.Location = location;
		this.txtRegnDate.Name = "txtRegnDate";
		System.Windows.Forms.TextBox textBox2 = this.txtRegnDate;
		System.Drawing.Size size = new System.Drawing.Size(303, 23);
		textBox2.Size = size;
		this.txtRegnDate.TabIndex = 3;
		this.txtShare.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtShare;
		location = new System.Drawing.Point(205, 405);
		textBox3.Location = location;
		this.txtShare.Name = "txtShare";
		System.Windows.Forms.TextBox textBox4 = this.txtShare;
		size = new System.Drawing.Size(303, 23);
		textBox4.Size = size;
		this.txtShare.TabIndex = 4;
		this.txtShare.Text = "0";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(85, 334);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(76, 16);
		label2.Size = size;
		this.Label6.TabIndex = 33;
		this.Label6.Text = "Regn.Date";
		this.lblSocCode.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblSocCode;
		location = new System.Drawing.Point(202, 57);
		label3.Location = location;
		this.lblSocCode.Name = "lblSocCode";
		System.Windows.Forms.Label label4 = this.lblSocCode;
		size = new System.Drawing.Size(21, 13);
		label4.Size = size;
		this.lblSocCode.TabIndex = 32;
		this.lblSocCode.Text = "SC";
		this.Label5.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(85, 401);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(103, 35);
		label6.Size = size;
		this.Label5.TabIndex = 31;
		this.Label5.Text = "Authorised Share Capital";
		this.txtAddress.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAddress;
		location = new System.Drawing.Point(205, 183);
		textBox5.Location = location;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox6 = this.txtAddress;
		size = new System.Drawing.Size(303, 23);
		textBox6.Size = size;
		this.txtAddress.TabIndex = 1;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(85, 186);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(60, 16);
		label8.Size = size;
		this.Label4.TabIndex = 30;
		this.Label4.Text = "Address";
		this.txtRegnNo.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtRegnNo;
		location = new System.Drawing.Point(205, 257);
		textBox7.Location = location;
		this.txtRegnNo.Name = "txtRegnNo";
		System.Windows.Forms.TextBox textBox8 = this.txtRegnNo;
		size = new System.Drawing.Size(303, 23);
		textBox8.Size = size;
		this.txtRegnNo.TabIndex = 2;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(85, 260);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(62, 16);
		label10.Size = size;
		this.Label3.TabIndex = 29;
		this.Label3.Text = "Regn.No";
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(205, 475);
		button.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button2 = this.btnUpdate;
		size = new System.Drawing.Size(94, 35);
		button2.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Text = "Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.txtName.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtName;
		location = new System.Drawing.Point(205, 109);
		textBox9.Location = location;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox10 = this.txtName;
		size = new System.Drawing.Size(303, 23);
		textBox10.Size = size;
		this.txtName.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(85, 57);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(40, 13);
		label12.Size = size;
		this.Label2.TabIndex = 22;
		this.Label2.Text = "Sr. No.";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(85, 112);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(44, 16);
		label14.Size = size;
		this.Label1.TabIndex = 21;
		this.Label1.Text = "Name";
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(305, 475);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(94, 35);
		button4.Size = size;
		this.Button2.TabIndex = 7;
		this.Button2.Text = "Cancel";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(422, 12);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(127, 78);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 34;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(28, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(14, 15);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 62;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.txtRegnDate);
		this.Controls.Add(this.txtShare);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.lblSocCode);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtAddress);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtRegnNo);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.txtName);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatSocietyDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society Master (Statutory) Update";
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmStatSocietyDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM Society order by SocCode asc", oleDbConnection);
		DataTable dataTable = new DataTable("Society");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		lblSocCode.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[0].Value);
		txtName.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[1].Value);
		txtAddress.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[2].Value);
		txtRegnNo.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[3].Value);
		txtRegnDate.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[4].Value);
		txtShare.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[5].Value);
		DataSet result = default(DataSet);
		return result;
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(txtName.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
			txtName.Focus();
			return;
		}
		txtName.Text = txtName.Text.ToString().Replace("'", "''");
		txtAddress.Text = txtAddress.Text.ToString().Replace("'", "''");
		txtRegnNo.Text = txtRegnNo.Text.ToString().Replace("'", "''");
		txtRegnDate.Text = txtRegnDate.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		string cmdText = "update Society set SocName = '" + txtName.Text.Trim() + "', SocAdd = '" + txtAddress.Text.Trim() + "', RegNo = '" + txtRegnNo.Text.Trim() + "', RegDate = '" + txtRegnDate.Text.Trim() + "', ShCapital = '" + Conversions.ToString(Math.Round(Conversion.Val(txtShare.Text.Trim()), 2)) + "' where SocCode =" + Conversions.ToString(Conversion.Val(lblSocCode.Text.Trim())) + "";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Close();
	}

	private void txtName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAddress.Focus();
		}
	}

	private void txtAddress_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRegnNo.Focus();
		}
	}

	private void txtRegnNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRegnDate.Focus();
		}
	}

	private void txtRegnDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtShare.Focus();
		}
	}

	private void txtShare_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnUpdate.Focus();
		}
	}
}
