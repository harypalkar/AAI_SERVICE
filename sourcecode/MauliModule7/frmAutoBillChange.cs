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
public class frmAutoBillChange : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtBillNoTo")]
	private TextBox _txtBillNoTo;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtBillNoFrom")]
	private TextBox _txtBillNoFrom;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnAutoChange")]
	private Button _btnAutoChange;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtAutoChange")]
	private TextBox _txtAutoChange;

	[AccessedThroughProperty("cmbAutoChange")]
	private ComboBox _cmbAutoChange;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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

	internal virtual Button btnAutoChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAutoChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAutoChange_Click;
			if (_btnAutoChange != null)
			{
				_btnAutoChange.Click -= value2;
			}
			_btnAutoChange = value;
			if (_btnAutoChange != null)
			{
				_btnAutoChange.Click += value2;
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

	internal virtual TextBox txtAutoChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAutoChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAutoChange_KeyDown;
			if (_txtAutoChange != null)
			{
				_txtAutoChange.KeyDown -= value2;
			}
			_txtAutoChange = value;
			if (_txtAutoChange != null)
			{
				_txtAutoChange.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbAutoChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbAutoChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbAutoChange_KeyDown;
			if (_cmbAutoChange != null)
			{
				_cmbAutoChange.KeyDown -= value2;
			}
			_cmbAutoChange = value;
			if (_cmbAutoChange != null)
			{
				_cmbAutoChange.KeyDown += value2;
			}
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
	public frmAutoBillChange()
	{
		base.KeyDown += frmAutoBillChange_KeyDown;
		base.Load += frmAutoBillChange_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmAutoBillChange));
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtBillNoTo = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtBillNoFrom = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnAutoChange = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtAutoChange = new System.Windows.Forms.TextBox();
		this.cmbAutoChange = new System.Windows.Forms.ComboBox();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		System.Drawing.Point location = new System.Drawing.Point(48, 34);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		System.Drawing.Size size = new System.Drawing.Size(17, 100);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 95;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 87;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(100, 146);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(25, 16);
		label2.Size = size;
		this.Label1.TabIndex = 94;
		this.Label1.Text = "To";
		this.txtBillNoTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtBillNoTo;
		location = new System.Drawing.Point(168, 143);
		textBox.Location = location;
		this.txtBillNoTo.MaxLength = 80;
		this.txtBillNoTo.Name = "txtBillNoTo";
		System.Windows.Forms.TextBox textBox2 = this.txtBillNoTo;
		size = new System.Drawing.Size(84, 22);
		textBox2.Size = size;
		this.txtBillNoTo.TabIndex = 1;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label6;
		location = new System.Drawing.Point(100, 99);
		label3.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label4 = this.Label6;
		size = new System.Drawing.Size(39, 16);
		label4.Size = size;
		this.Label6.TabIndex = 92;
		this.Label6.Text = "From";
		this.txtBillNoFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtBillNoFrom;
		location = new System.Drawing.Point(168, 96);
		textBox3.Location = location;
		this.txtBillNoFrom.MaxLength = 80;
		this.txtBillNoFrom.Name = "txtBillNoFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtBillNoFrom;
		size = new System.Drawing.Size(84, 22);
		textBox4.Size = size;
		this.txtBillNoFrom.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(170, 300);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnAutoChange;
		location = new System.Drawing.Point(65, 300);
		button3.Location = location;
		this.btnAutoChange.Name = "btnAutoChange";
		System.Windows.Forms.Button button4 = this.btnAutoChange;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnAutoChange.TabIndex = 4;
		this.btnAutoChange.Text = "&Update";
		this.btnAutoChange.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(107, 53);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(143, 20);
		label6.Size = size;
		this.Label4.TabIndex = 88;
		this.Label4.Text = "Auto Bill Change";
		this.txtAutoChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAutoChange;
		location = new System.Drawing.Point(168, 202);
		textBox5.Location = location;
		this.txtAutoChange.MaxLength = 80;
		this.txtAutoChange.Name = "txtAutoChange";
		System.Windows.Forms.TextBox textBox6 = this.txtAutoChange;
		size = new System.Drawing.Size(84, 22);
		textBox6.Size = size;
		this.txtAutoChange.TabIndex = 3;
		this.cmbAutoChange.FormattingEnabled = true;
		this.cmbAutoChange.Items.AddRange(new object[2] { "Due Date", "Period" });
		System.Windows.Forms.ComboBox comboBox = this.cmbAutoChange;
		location = new System.Drawing.Point(65, 202);
		comboBox.Location = location;
		this.cmbAutoChange.Name = "cmbAutoChange";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbAutoChange;
		size = new System.Drawing.Size(83, 21);
		comboBox2.Size = size;
		this.cmbAutoChange.TabIndex = 2;
		this.cmbAutoChange.Text = "Due Date";
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(-1, 342);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(321, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 96;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(243, 301);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 97;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.cmbAutoChange);
		this.Controls.Add(this.txtAutoChange);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtBillNoTo);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtBillNoFrom);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnAutoChange);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAutoBillChange";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Auto Bill Change";
		this.grpVisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmAutoBillChange_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAutoBillChange_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		txtBillNoFrom.Text = Conversions.ToString(0);
		txtBillNoTo.Text = Conversions.ToString(0);
		pb1.Visible = true;
	}

	private void btnAutoChange_Click(object sender, EventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		pb1.Visible = true;
		pb1.Value = 0;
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
		txtAutoChange.Text = txtAutoChange.Text.ToString().Replace("'", "''");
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
		checked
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
				if (Operators.CompareString(cmbAutoChange.Text.Trim(), "Due Date", false) == 0)
				{
					string cmdText = "update SocTran set DueDate = '" + txtAutoChange.Text.Trim() + "' where SocTranId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value))) + "";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				if (Operators.CompareString(cmbAutoChange.Text.Trim(), "Period", false) == 0)
				{
					string cmdText = "update SocTran set AccPart = '" + txtAutoChange.Text.Trim() + "' where SocTranId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value))) + "";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView1.RowCount + 1) * 100.0);
				num2++;
			}
			Interaction.MsgBox((object)"Update Sussfully", (MsgBoxStyle)0, (object)null);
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
			cmbAutoChange.Focus();
		}
	}

	private void cmbAutoChange_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAutoChange.Focus();
		}
	}

	private void txtAutoChange_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnAutoChange.Focus();
		}
	}
}
