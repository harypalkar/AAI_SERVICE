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
public class frmSubGroupDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbPriGroup")]
	private ComboBox _cmbPriGroup;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtSubGrpName")]
	private TextBox _txtSubGrpName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblSubGroupId")]
	private Label _lblSubGroupId;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GrpVisible")]
	private GroupBox _GrpVisible;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	internal virtual ComboBox cmbPriGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPriGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbPriGroup_KeyDown;
			if (_cmbPriGroup != null)
			{
				_cmbPriGroup.KeyDown -= value2;
			}
			_cmbPriGroup = value;
			if (_cmbPriGroup != null)
			{
				_cmbPriGroup.KeyDown += value2;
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

	internal virtual TextBox txtSubGrpName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubGrpName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSubGrpName_KeyDown;
			if (_txtSubGrpName != null)
			{
				_txtSubGrpName.KeyDown -= value2;
			}
			_txtSubGrpName = value;
			if (_txtSubGrpName != null)
			{
				_txtSubGrpName.KeyDown += value2;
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

	internal virtual Label lblSubGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubGroupId = value;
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

	internal virtual GroupBox GrpVisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpVisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpVisible = value;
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
	public frmSubGroupDetail()
	{
		base.KeyDown += frmSubGroupDetail_KeyDown;
		base.Load += frmSubGroupDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSubGroupDetail));
		this.cmbPriGroup = new System.Windows.Forms.ComboBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtSubGrpName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblSubGroupId = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.GrpVisible = new System.Windows.Forms.GroupBox();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GrpVisible.SuspendLayout();
		this.SuspendLayout();
		this.cmbPriGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPriGroup.FormattingEnabled = true;
		this.cmbPriGroup.Items.AddRange(new object[4] { "Assets", "Liabilities", "Income", "Expenditure" });
		System.Windows.Forms.ComboBox comboBox = this.cmbPriGroup;
		System.Drawing.Point location = new System.Drawing.Point(206, 264);
		comboBox.Location = location;
		this.cmbPriGroup.Name = "cmbPriGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPriGroup;
		System.Drawing.Size size = new System.Drawing.Size(308, 24);
		comboBox2.Size = size;
		this.cmbPriGroup.TabIndex = 1;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(305, 460);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 3;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(178, 460);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 2;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtSubGrpName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSubGrpName;
		location = new System.Drawing.Point(206, 196);
		textBox.Location = location;
		this.txtSubGrpName.MaxLength = 80;
		this.txtSubGrpName.Name = "txtSubGrpName";
		System.Windows.Forms.TextBox textBox2 = this.txtSubGrpName;
		size = new System.Drawing.Size(308, 22);
		textBox2.Size = size;
		this.txtSubGrpName.TabIndex = 0;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(48, 268);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(134, 16);
		label2.Size = size;
		this.Label2.TabIndex = 8;
		this.Label2.Text = "Primary Group Name";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(48, 199);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(112, 16);
		label4.Size = size;
		this.Label1.TabIndex = 5;
		this.Label1.Text = "Sub Group Name";
		this.lblSubGroupId.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblSubGroupId;
		location = new System.Drawing.Point(6, 74);
		label5.Location = location;
		this.lblSubGroupId.Name = "lblSubGroupId";
		System.Windows.Forms.Label label6 = this.lblSubGroupId;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.lblSubGroupId.TabIndex = 13;
		this.lblSubGroupId.Text = "0";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(9, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 14);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 14;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 49);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(13, 23);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 15;
		this.DataGridView2.Visible = false;
		this.GrpVisible.Controls.Add(this.DataGridView1);
		this.GrpVisible.Controls.Add(this.lblSubGroupId);
		this.GrpVisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox grpVisible = this.GrpVisible;
		location = new System.Drawing.Point(554, 12);
		grpVisible.Location = location;
		this.GrpVisible.Name = "GrpVisible";
		System.Windows.Forms.GroupBox grpVisible2 = this.GrpVisible;
		size = new System.Drawing.Size(26, 95);
		grpVisible2.Size = size;
		this.GrpVisible.TabIndex = 16;
		this.GrpVisible.TabStop = false;
		this.GrpVisible.Text = "GroupBox1";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(378, 461);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button6.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.GrpVisible);
		this.Controls.Add(this.cmbPriGroup);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtSubGrpName);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSubGroupDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmSubGroupDetail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GrpVisible.ResumeLayout(false);
		this.GrpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmSubGroupDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSubGroupDetail_Load(object sender, EventArgs e)
	{
		GrpVisible.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocGroup WHERE (((GrpType)=1)) order by GrpName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocGroup");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		cmbPriGroup.DataSource = dataTable;
		cmbPriGroup.DisplayMember = "GrpName";
		cmbPriGroup.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		if (Operators.CompareString(btnSave.Text, "&Save", false) != 0)
		{
			txtSubGrpName.Text = MyProject.Forms.frmSubGroup.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblSubGroupId.Text = MyProject.Forms.frmSubGroup.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			cmbPriGroup.SelectedValue = MyProject.Forms.frmSubGroup.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				txtSubGrpName.Enabled = false;
				cmbPriGroup.Enabled = false;
			}
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			DialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Delete record ", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
		}
		else
		{
			DialogResult = DialogResult.Yes;
		}
		if (DialogResult != DialogResult.Yes)
		{
			return;
		}
		if (Operators.CompareString(txtSubGrpName.Text, "", false) == 0)
		{
			Interaction.MsgBox((object)Constant.SMsgBlankValid, (MsgBoxStyle)0, (object)Constant.SIMsgWarn);
			txtSubGrpName.Focus();
			return;
		}
		checked
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				int num = 0;
				int num2 = MyProject.Forms.frmSubGroup.DataGridView1.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(Strings.Trim(txtSubGrpName.Text) + cmbPriGroup.SelectedValue.ToString().Trim(), MyProject.Forms.frmSubGroup.DataGridView1.Rows[num3].Cells[1].Value.ToString().Trim() + MyProject.Forms.frmSubGroup.DataGridView1.Rows[num3].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						num++;
					}
					num3++;
				}
				if (num >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Group", (MsgBoxStyle)0, (object)null);
					txtSubGrpName.Focus();
					return;
				}
				cmbPriGroup.Text = cmbPriGroup.Text.ToString().Replace("'", "''");
				txtSubGrpName.Text = txtSubGrpName.Text.ToString().Replace("'", "''");
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("Insert Into SocGroup (GrpName, GrpMainId , GrpPrimaryId, GrpType, GrpPrimaryName) values ('" + txtSubGrpName.Text.Trim(), "','"), DataGridView1.CurrentRow.Cells[2].Value), (object)"','"), cmbPriGroup.SelectedValue), (object)"','2', '"), (object)cmbPriGroup.Text.Trim()), (object)"')"));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				Interaction.MsgBox((object)"Group Added", (MsgBoxStyle)0, (object)null);
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				int num = 0;
				int num6 = MyProject.Forms.frmSubGroup.DataGridView1.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num7 = num3;
					int num5 = num6;
					if (num7 > num5)
					{
						break;
					}
					if (Operators.CompareString(Strings.Trim(txtSubGrpName.Text) + cmbPriGroup.SelectedValue.ToString().Trim(), MyProject.Forms.frmSubGroup.DataGridView1.Rows[num3].Cells[1].Value.ToString().Trim() + MyProject.Forms.frmSubGroup.DataGridView1.Rows[num3].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(lblSubGroupId.Text, MyProject.Forms.frmSubGroup.DataGridView1.Rows[num3].Cells[0].Value.ToString().Trim(), false) != 0)
					{
						num++;
					}
					num3++;
				}
				if (num >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Group", (MsgBoxStyle)0, (object)null);
					txtSubGrpName.Focus();
					return;
				}
				cmbPriGroup.Text = cmbPriGroup.Text.ToString().Replace("'", "''");
				txtSubGrpName.Text = txtSubGrpName.Text.ToString().Replace("'", "''");
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocGroup set GrpName = '" + txtSubGrpName.Text.Trim(), "', GrpMainId = '"), DataGridView1.CurrentRow.Cells[2].Value), (object)"', GrpPrimaryId = '"), cmbPriGroup.SelectedValue), (object)"', GrpPrimaryName = '"), (object)cmbPriGroup.Text), (object)"' where SocGroupId ="), (object)Conversion.Val(lblSubGroupId.Text.Trim())), (object)""));
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection2.Close();
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocAccountMain WHERE (SocGroupId = " + Conversions.ToString(Conversion.Val(lblSubGroupId.Text)) + ") order by SocGroupId asc", oleDbConnection3);
				DataTable dataTable = new DataTable("SocAccountMain");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView2.DataSource = dataTable;
				DataGridView2.ReadOnly = true;
				DataGridView2.RowHeadersVisible = false;
				DataGridView2.AllowUserToAddRows = false;
				if (DataGridView2.RowCount > 0)
				{
					Interaction.MsgBox((object)"Cannot Delete Group related with Account", (MsgBoxStyle)0, (object)null);
					return;
				}
				string cmdText3 = "Delete From SocGroup where SocGroupId =" + Conversions.ToString(Conversion.Val(lblSubGroupId.Text.Trim())) + "";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection3.Close();
				Close();
			}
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

	private void txtSubGrpName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbPriGroup.Focus();
		}
	}

	private void cmbPriGroup_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
