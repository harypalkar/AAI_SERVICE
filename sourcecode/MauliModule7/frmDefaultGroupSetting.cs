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
public class frmDefaultGroupSetting : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("cmbDefaCash")]
	private ComboBox _cmbDefaCash;

	[AccessedThroughProperty("cmbDefaDebtor")]
	private ComboBox _cmbDefaDebtor;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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

	internal virtual ComboBox cmbDefaCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaCash = value;
		}
	}

	internal virtual ComboBox cmbDefaDebtor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaDebtor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDefaDebtor_SelectedIndexChanged;
			if (_cmbDefaDebtor != null)
			{
				_cmbDefaDebtor.SelectedIndexChanged -= value2;
			}
			_cmbDefaDebtor = value;
			if (_cmbDefaDebtor != null)
			{
				_cmbDefaDebtor.SelectedIndexChanged += value2;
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

	internal virtual Label lblId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblId = value;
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
	public frmDefaultGroupSetting()
	{
		base.KeyDown += frmDefaultGroupSetting_KeyDown;
		base.Load += frmDefaultGroupSetting_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmDefaultGroupSetting));
		this.btnOk = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.cmbDefaCash = new System.Windows.Forms.ComboBox();
		this.cmbDefaDebtor = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.lblId = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnOk;
		System.Drawing.Point location = new System.Drawing.Point(51, 292);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnOk.TabIndex = 0;
		this.btnOk.Text = "&Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(167, 292);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 1;
		this.btnExit.Text = "Ca&ncel";
		this.btnExit.UseVisualStyleBackColor = true;
		this.cmbDefaCash.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaCash.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDefaCash;
		location = new System.Drawing.Point(12, 58);
		comboBox.Location = location;
		this.cmbDefaCash.Name = "cmbDefaCash";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDefaCash;
		size = new System.Drawing.Size(293, 24);
		comboBox2.Size = size;
		this.cmbDefaCash.TabIndex = 12;
		this.cmbDefaDebtor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaDebtor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaDebtor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbDefaDebtor;
		location = new System.Drawing.Point(12, 178);
		comboBox3.Location = location;
		this.cmbDefaDebtor.Name = "cmbDefaDebtor";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbDefaDebtor;
		size = new System.Drawing.Size(293, 24);
		comboBox4.Size = size;
		this.cmbDefaDebtor.TabIndex = 13;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(126, 42);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(68, 13);
		label2.Size = size;
		this.Label1.TabIndex = 14;
		this.Label1.Text = "Cash && Bank";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(130, 162);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "Debtor";
		this.grpVisible.Controls.Add(this.lblId);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(12, 315);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(19, 30);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 16;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.lblId.AutoSize = true;
		this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblId;
		location = new System.Drawing.Point(6, 14);
		label5.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label6 = this.lblId;
		size = new System.Drawing.Size(15, 16);
		label6.Size = size;
		this.lblId.TabIndex = 60;
		this.lblId.Text = "0";
		this.lblId.Visible = false;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(18, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(12, 11);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 17;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(38, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(12, 11);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 18;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(12, 88);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.ScrollBars = System.Windows.Forms.ScrollBars.None;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(182, 28);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 19;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(12, 208);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.ScrollBars = System.Windows.Forms.ScrollBars.None;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(182, 27);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 20;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(240, 292);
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
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.DataGridView3);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbDefaCash);
		this.Controls.Add(this.cmbDefaDebtor);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDefaultGroupSetting";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Default Group Setting";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmDefaultGroupSetting_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmDefaultGroupSetting_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
		lblId.Text = DataGridView1.Rows[0].Cells[0].Value.ToString();
		cmbDefaCash.SelectedValue = DataGridView1.Rows[0].Cells[3].Value.ToString();
		cmbDefaDebtor.SelectedValue = DataGridView1.Rows[0].Cells[5].Value.ToString();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpMainId, SocGroup.GrpPrimaryId, SocGroup.GrpType, SocGroup.GrpPrimaryName, SocMainGroup.MainGroupName FROM SocGroup INNER JOIN SocMainGroup ON SocGroup.GrpMainId = SocMainGroup.GrpMainId", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocGroup");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.ColumnHeadersVisible = false;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		cmbDefaCash.DataSource = dataTable2;
		cmbDefaCash.DisplayMember = "GrpName";
		cmbDefaCash.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		DataGridView3.Columns[0].Visible = false;
		DataGridView3.Columns[1].Visible = false;
		DataGridView3.Columns[2].Visible = false;
		DataGridView3.Columns[3].Visible = false;
		DataGridView3.Columns[4].Visible = false;
		DataGridView3.Columns[5].Visible = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpMainId, SocGroup.GrpPrimaryId, SocGroup.GrpType, SocGroup.GrpPrimaryName, SocMainGroup.MainGroupName FROM SocGroup INNER JOIN SocMainGroup ON SocGroup.GrpMainId = SocMainGroup.GrpMainId", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocGroup");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.ColumnHeadersVisible = false;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		cmbDefaDebtor.DataSource = dataTable3;
		cmbDefaDebtor.DisplayMember = "GrpName";
		cmbDefaDebtor.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		DataGridView4.Columns[0].Visible = false;
		DataGridView4.Columns[1].Visible = false;
		DataGridView4.Columns[2].Visible = false;
		DataGridView4.Columns[3].Visible = false;
		DataGridView4.Columns[4].Visible = false;
		DataGridView4.Columns[5].Visible = false;
		DataSet result = default(DataSet);
		return result;
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocInfo set DefaCash = '", cmbDefaCash.SelectedValue), (object)"',DefaDebtor = '"), (object)""), cmbDefaDebtor.SelectedValue), (object)"'  where SId ="), (object)Conversion.Val(lblId.Text)), (object)""));
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Close();
	}

	private void cmbDefaDebtor_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}
}
