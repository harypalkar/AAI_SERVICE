using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;

namespace MauliModule7;

[DesignerGenerated]
public class frmBackUp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnBackup")]
	private Button _btnBackup;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("txtImportFrom")]
	private TextBox _txtImportFrom;

	[AccessedThroughProperty("txtImportTo")]
	private TextBox _txtImportTo;

	[AccessedThroughProperty("txtClientSrNo")]
	private TextBox _txtClientSrNo;

	[AccessedThroughProperty("btnImportFrom")]
	private Button _btnImportFrom;

	[AccessedThroughProperty("btnImportTo")]
	private Button _btnImportTo;

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[AccessedThroughProperty("FolderBrowserDialog2")]
	private FolderBrowserDialog _FolderBrowserDialog2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("txtSrnoImportFrom")]
	private TextBox _txtSrnoImportFrom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	internal virtual Button btnBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBackup_Click;
			if (_btnBackup != null)
			{
				_btnBackup.Click -= value2;
			}
			_btnBackup = value;
			if (_btnBackup != null)
			{
				_btnBackup.Click += value2;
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

	internal virtual TextBox txtImportFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtImportFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtImportFrom = value;
		}
	}

	internal virtual TextBox txtImportTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtImportTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtImportTo = value;
		}
	}

	internal virtual TextBox txtClientSrNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClientSrNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClientSrNo = value;
		}
	}

	internal virtual Button btnImportFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImportFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnImportFrom_Click;
			if (_btnImportFrom != null)
			{
				_btnImportFrom.Click -= value2;
			}
			_btnImportFrom = value;
			if (_btnImportFrom != null)
			{
				_btnImportFrom.Click += value2;
			}
		}
	}

	internal virtual Button btnImportTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImportTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnImportTo_Click;
			if (_btnImportTo != null)
			{
				_btnImportTo.Click -= value2;
			}
			_btnImportTo = value;
			if (_btnImportTo != null)
			{
				_btnImportTo.Click += value2;
			}
		}
	}

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog1 = value;
		}
	}

	internal virtual FolderBrowserDialog FolderBrowserDialog2
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog2 = value;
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

	internal virtual TextBox txtSrnoImportFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSrnoImportFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSrnoImportFrom = value;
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

	[DebuggerNonUserCode]
	public frmBackUp()
	{
		base.Load += frmBackUp_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmBackUp));
		this.btnBackup = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.txtImportFrom = new System.Windows.Forms.TextBox();
		this.txtImportTo = new System.Windows.Forms.TextBox();
		this.txtClientSrNo = new System.Windows.Forms.TextBox();
		this.btnImportFrom = new System.Windows.Forms.Button();
		this.btnImportTo = new System.Windows.Forms.Button();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.FolderBrowserDialog2 = new System.Windows.Forms.FolderBrowserDialog();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.txtSrnoImportFrom = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.btnBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnBackup;
		System.Drawing.Point location = new System.Drawing.Point(179, 201);
		button.Location = location;
		this.btnBackup.Name = "btnBackup";
		System.Windows.Forms.Button button2 = this.btnBackup;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnBackup.TabIndex = 10;
		this.btnBackup.Text = "&Start Import";
		this.btnBackup.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(284, 201);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(1, 240);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(561, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 12;
		System.Windows.Forms.TextBox textBox = this.txtImportFrom;
		location = new System.Drawing.Point(131, 34);
		textBox.Location = location;
		this.txtImportFrom.Name = "txtImportFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtImportFrom;
		size = new System.Drawing.Size(361, 20);
		textBox2.Size = size;
		this.txtImportFrom.TabIndex = 13;
		System.Windows.Forms.TextBox textBox3 = this.txtImportTo;
		location = new System.Drawing.Point(131, 131);
		textBox3.Location = location;
		this.txtImportTo.Name = "txtImportTo";
		System.Windows.Forms.TextBox textBox4 = this.txtImportTo;
		size = new System.Drawing.Size(361, 20);
		textBox4.Size = size;
		this.txtImportTo.TabIndex = 14;
		System.Windows.Forms.TextBox textBox5 = this.txtClientSrNo;
		location = new System.Drawing.Point(131, 166);
		textBox5.Location = location;
		this.txtClientSrNo.Name = "txtClientSrNo";
		System.Windows.Forms.TextBox textBox6 = this.txtClientSrNo;
		size = new System.Drawing.Size(139, 20);
		textBox6.Size = size;
		this.txtClientSrNo.TabIndex = 15;
		System.Windows.Forms.Button button5 = this.btnImportFrom;
		location = new System.Drawing.Point(26, 27);
		button5.Location = location;
		this.btnImportFrom.Name = "btnImportFrom";
		System.Windows.Forms.Button button6 = this.btnImportFrom;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnImportFrom.TabIndex = 16;
		this.btnImportFrom.Text = "Import From";
		this.btnImportFrom.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnImportTo;
		location = new System.Drawing.Point(26, 124);
		button7.Location = location;
		this.btnImportTo.Name = "btnImportTo";
		System.Windows.Forms.Button button8 = this.btnImportTo;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnImportTo.TabIndex = 17;
		this.btnImportTo.Text = "Import To";
		this.btnImportTo.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(537, 173);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 18;
		System.Windows.Forms.TextBox textBox7 = this.txtSrnoImportFrom;
		location = new System.Drawing.Point(131, 71);
		textBox7.Location = location;
		this.txtSrnoImportFrom.Name = "txtSrnoImportFrom";
		System.Windows.Forms.TextBox textBox8 = this.txtSrnoImportFrom;
		size = new System.Drawing.Size(139, 20);
		textBox8.Size = size;
		this.txtSrnoImportFrom.TabIndex = 19;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(30, 74);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(95, 13);
		label2.Size = size;
		this.Label1.TabIndex = 20;
		this.Label1.Text = "Import From Sr.No.";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(223, 9);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(80, 13);
		label4.Size = size;
		this.Label2.TabIndex = 21;
		this.Label2.Text = "Other PC Detail";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(223, 104);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(76, 13);
		label6.Size = size;
		this.Label3.TabIndex = 22;
		this.Label3.Text = "Your PC Detail";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(30, 173);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(81, 13);
		label8.Size = size;
		this.Label4.TabIndex = 23;
		this.Label4.Text = "Import to Sr.No.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(559, 266);
		this.ClientSize = size;
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtSrnoImportFrom);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnImportTo);
		this.Controls.Add(this.btnImportFrom);
		this.Controls.Add(this.txtClientSrNo);
		this.Controls.Add(this.txtImportTo);
		this.Controls.Add(this.txtImportFrom);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnBackup);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBackUp";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Import Data from Other PC";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnImportFrom_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog1.ShowDialog();
		txtImportFrom.Text = FolderBrowserDialog1.SelectedPath;
	}

	private void btnImportTo_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog2.ShowDialog();
		txtImportTo.Text = FolderBrowserDialog2.SelectedPath;
	}

	private void frmBackUp_Load(object sender, EventArgs e)
	{
		txtClientSrNo.Text = Constant.Clientcode;
	}

	private void btnBackup_Click(object sender, EventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected I4, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(txtImportFrom.Text, "", false) == 0)
		{
			Interaction.MsgBox((object)"Select Import From Path", (MsgBoxStyle)0, (object)null);
			btnImportFrom.Focus();
			return;
		}
		if (Operators.CompareString(txtImportTo.Text, "", false) == 0)
		{
			Interaction.MsgBox((object)"Select Import From Path", (MsgBoxStyle)0, (object)null);
			btnImportTo.Focus();
			return;
		}
		if (Strings.Len(txtSrnoImportFrom.Text.Trim()) != 5)
		{
			Interaction.MsgBox((object)"Enter the 5 digit client code of other pc", (MsgBoxStyle)0, (object)null);
			txtSrnoImportFrom.Focus();
			return;
		}
		string text = Conversions.ToString((int)Interaction.MsgBox((object)" Confirm Import Data ???", (MsgBoxStyle)4, (object)null));
		if (Conversions.ToDouble(text) != 6.0)
		{
			return;
		}
		if (!((ServerComputer)MyProject.Computer).FileSystem.DirectoryExists(txtImportTo.Text + "\\TEMP"))
		{
			((ServerComputer)MyProject.Computer).FileSystem.CreateDirectory(txtImportTo.Text + "\\TEMP");
		}
		((ServerComputer)MyProject.Computer).FileSystem.CopyDirectory(txtImportFrom.Text, txtImportTo.Text + "\\TEMP", true);
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtImportTo.Text + "\\TEMP\\society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocietyInfo", selectConnection);
		DataTable dataTable = new DataTable("SocietyInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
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
				string text2 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject((object)(txtClientSrNo.Text.Trim() + "_"), DataGridView1.Rows[num2].Cells[1].Value), (object)"_"), (object)DateAndTime.Year(Conversions.ToDate(DataGridView1.Rows[num2].Cells[3].Value)).ToString()), (object)DateAndTime.Year(Conversions.ToDate(DataGridView1.Rows[num2].Cells[4].Value)).ToString()), (object)".accdb"));
				if (Operators.CompareString(txtClientSrNo.Text.Trim(), txtSrnoImportFrom.Text.Trim(), false) != 0)
				{
					if (((ServerComputer)MyProject.Computer).FileSystem.FileExists(txtImportTo.Text + "\\TEMP\\" + text2))
					{
						((ServerComputer)MyProject.Computer).FileSystem.DeleteFile(txtImportTo.Text + "\\TEMP\\" + text2);
					}
					((ServerComputer)MyProject.Computer).FileSystem.RenameFile(Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject((object)string.Concat(string.Concat(txtImportTo.Text + "\\TEMP\\", txtSrnoImportFrom.Text.Trim()), "_"), DataGridView1.Rows[num2].Cells[1].Value), (object)"_"), (object)DateAndTime.Year(Conversions.ToDate(DataGridView1.Rows[num2].Cells[3].Value)).ToString()), (object)DateAndTime.Year(Conversions.ToDate(DataGridView1.Rows[num2].Cells[4].Value)).ToString()), (object)".accdb")), text2);
				}
				File.Copy(txtImportTo.Text + "\\TEMP\\" + text2, txtImportTo.Text + "\\" + text2, overwrite: true);
				num2++;
			}
			File.Copy(txtImportTo.Text + "\\TEMP\\society.accdb", txtImportTo.Text + "\\society.accdb", overwrite: true);
			((ServerComputer)MyProject.Computer).FileSystem.DeleteDirectory(txtImportTo.Text + "\\TEMP", (DeleteDirectoryOption)5);
		}
	}
}
