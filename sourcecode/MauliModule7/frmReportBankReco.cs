using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmReportBankReco : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbNarration")]
	private ComboBox _cmbNarration;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("lblBOA")]
	private Label _lblBOA;

	[AccessedThroughProperty("lblFileName")]
	private Label _lblFileName;

	[AccessedThroughProperty("lblSelectedvalue")]
	private Label _lblSelectedvalue;

	private int rk;

	internal virtual MaskedTextBox mtxtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtDate_Validated;
			EventHandler value3 = mtxtDate_GotFocus;
			KeyEventHandler value4 = mtxtDate_KeyDown;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated -= value2;
				_mtxtDate.GotFocus -= value3;
				_mtxtDate.KeyDown -= value4;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated += value2;
				_mtxtDate.GotFocus += value3;
				_mtxtDate.KeyDown += value4;
			}
		}
	}

	internal virtual ComboBox cmbCashbank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCashbank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbCashbank_KeyDown;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown -= value2;
			}
			_cmbCashbank = value;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown += value2;
			}
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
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

	internal virtual ComboBox cmbNarration
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNarration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbNarration_KeyDown;
			if (_cmbNarration != null)
			{
				_cmbNarration.KeyDown -= value2;
			}
			_cmbNarration = value;
			if (_cmbNarration != null)
			{
				_cmbNarration.KeyDown += value2;
			}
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

	internal virtual Label lblBOA
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBOA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBOA = value;
		}
	}

	internal virtual Label lblFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFileName = value;
		}
	}

	internal virtual Label lblSelectedvalue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectedvalue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectedvalue = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportBankReco()
	{
		base.KeyDown += frmReportBankReco_KeyDown;
		base.Load += frmReportBankReco_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReportBankReco));
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbNarration = new System.Windows.Forms.ComboBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.lblBOA = new System.Windows.Forms.Label();
		this.lblFileName = new System.Windows.Forms.Label();
		this.lblSelectedvalue = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.SuspendLayout();
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		System.Drawing.Point location = new System.Drawing.Point(79, 143);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		System.Drawing.Size size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 1;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCashbank;
		location = new System.Drawing.Point(78, 91);
		comboBox.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCashbank;
		size = new System.Drawing.Size(221, 24);
		comboBox2.Size = size;
		this.cmbCashbank.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(111, 289);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 4;
		this.btnPrint.Text = "&Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(8, 96);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(65, 13);
		label2.Size = size;
		this.Label1.TabIndex = 19;
		this.Label1.Text = "Select Bank";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(5, 48);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 20;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 64);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 21;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(8, 205);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label2.TabIndex = 23;
		this.Label2.Text = "Narration";
		this.cmbNarration.FormattingEnabled = true;
		this.cmbNarration.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbNarration;
		location = new System.Drawing.Point(79, 202);
		comboBox3.Location = location;
		this.cmbNarration.Name = "cmbNarration";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbNarration;
		size = new System.Drawing.Size(66, 21);
		comboBox4.Size = size;
		this.cmbNarration.TabIndex = 3;
		this.cmbNarration.Text = "No";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(5, 15);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 24;
		this.grpVisible.Controls.Add(this.lblSelectedvalue);
		this.grpVisible.Controls.Add(this.lblFileName);
		this.grpVisible.Controls.Add(this.lblBOA);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView4);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(256, 202);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(43, 120);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 25;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(5, 31);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 11);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 25;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(8, 148);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(34, 13);
		label6.Size = size;
		this.Label3.TabIndex = 26;
		this.Label3.Text = "As on";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(37, 26);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(257, 20);
		label8.Size = size;
		this.Label4.TabIndex = 27;
		this.Label4.Text = "Bank Reconciliation Statement";
		this.lblBOA.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblBOA;
		location = new System.Drawing.Point(7, 54);
		label9.Location = location;
		this.lblBOA.Name = "lblBOA";
		System.Windows.Forms.Label label10 = this.lblBOA;
		size = new System.Drawing.Size(28, 13);
		label10.Size = size;
		this.lblBOA.TabIndex = 34;
		this.lblBOA.Text = "Print";
		this.lblFileName.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblFileName;
		location = new System.Drawing.Point(2, 82);
		label11.Location = location;
		this.lblFileName.Name = "lblFileName";
		System.Windows.Forms.Label label12 = this.lblFileName;
		size = new System.Drawing.Size(51, 13);
		label12.Size = size;
		this.lblFileName.TabIndex = 35;
		this.lblFileName.Text = "FileName";
		this.lblSelectedvalue.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblSelectedvalue;
		location = new System.Drawing.Point(22, 95);
		label13.Location = location;
		this.lblSelectedvalue.Name = "lblSelectedvalue";
		System.Windows.Forms.Label label14 = this.lblSelectedvalue;
		size = new System.Drawing.Size(13, 13);
		label14.Size = size;
		this.lblSelectedvalue.TabIndex = 36;
		this.lblSelectedvalue.Text = "0";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.mtxtDate);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbNarration);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.cmbCashbank);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportBankReco";
		this.ShowIcon = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Bank Reco Print";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportBankReco_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmReportBankReco_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillCashCmb();
		cmbNarration.Text = "No";
		mtxtDate.Text = Conversions.ToString(Constant.socFYEND);
	}

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeto = mtxtDate.Text;
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = ((Operators.CompareString(lblBOA.Text, "BOA", false) != 0) ? new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran LEFT JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranbcr)>#" + Constant.dateRangeto, "# Or (SocTran.SocTranbcr) Is Null) AND ((SocTran.SocTranDate)<=#"), Constant.dateRangeto), "#) AND ((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='MRct'  Or (SocTran.SocTranType)='MAdj' Or (SocTran.SocTranType)='OpBR') AND ((SocTran.SocAccountMainId)="), cmbCashbank.SelectedValue), (object)")) ORDER BY SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo")), oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SocTranbcr, * FROM SocTran LEFT JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranbcr)>#" + Constant.dateRangeto + "# Or (SocTran.SocTranbcr) Is Null) AND ((SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#) AND ((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='MRct'  Or (SocTran.SocTranType)='MAdj' Or (SocTran.SocTranType)='OpBR') AND ((SocTran.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblSelectedvalue.Text)) + ")) ORDER BY SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo", oleDbConnection));
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = ((Operators.CompareString(lblBOA.Text, "BOA", false) != 0) ? new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("SELECT SocTran.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocTran.SocTranType)<>'OpBR') AND ((SocTran.SocTranDate)<=#" + Constant.dateRangeto, "#)) GROUP BY SocTran.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal HAVING (((SocTran.SocAccountMainId)="), cmbCashbank.SelectedValue), (object)"))")), oleDbConnection) : new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocTran.SocTranType)<>'OpBR') AND ((SocTran.SocTranDate)<=#" + Constant.dateRangeto + "#)) GROUP BY SocTran.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal HAVING (((SocTran.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblSelectedvalue.Text)) + "))", oleDbConnection));
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter();
		oleDbDataAdapter3 = ((Operators.CompareString(lblBOA.Text, "BOA", false) != 0) ? new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM SocAccount WHERE (((SocAccount.SocAccountMainId)=", cmbCashbank.SelectedValue), (object)"))")), oleDbConnection) : new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.Op_Bal FROM SocAccount WHERE (((SocAccount.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblSelectedvalue.Text)) + "))", oleDbConnection));
		DataTable dataTable3 = new DataTable("SocAccountMain");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridView2.ColumnCount = 24;
		rk = 0;
		DataGridView2.Rows.Add();
		DataGridView2.Rows[rk].Cells[8].Value = "Add";
		checked
		{
			rk++;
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
				if (Operators.ConditionalCompareObjectLess(DataGridView1.Rows[num2].Cells[14].Value, (object)0, false))
				{
					DataGridView2.Rows.Add();
					int num5 = 0;
					int num6;
					do
					{
						if (num5 == 14)
						{
							DataGridView2.Rows[rk].Cells[14].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[num5].Value);
						}
						else
						{
							DataGridView2.Rows[rk].Cells[num5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[num5].Value);
						}
						num5++;
						num6 = num5;
						num4 = 21;
					}
					while (num6 <= num4);
					if (Operators.CompareString(DataGridView1.Rows[num2].Cells[7].Value.ToString().Trim(), "MRct", false) == 0)
					{
						DataGridView2.Rows[rk].Cells[23].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString().Trim() + " " + DataGridView1.Rows[num2].Cells[38].Value.ToString().Trim();
					}
					else
					{
						DataGridView2.Rows[rk].Cells[23].Value = DataGridView1.Rows[num2].Cells[31].Value.ToString().Trim() + " " + DataGridView1.Rows[num2].Cells[38].Value.ToString().Trim() + " " + DataGridView1.Rows[num2].Cells[19].Value.ToString().Trim();
					}
					rk++;
				}
				num2++;
			}
			DataGridView2.Rows.Add();
			DataGridView2.Rows[rk].Cells[8].Value = "Less";
			rk++;
			int num7 = DataGridView1.RowCount - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				int num4 = num7;
				if (num9 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectGreater(DataGridView1.Rows[num8].Cells[14].Value, (object)0, false))
				{
					DataGridView2.Rows.Add();
					int num10 = 0;
					int num11;
					do
					{
						if (num10 == 14)
						{
							DataGridView2.Rows[rk].Cells[22].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num8].Cells[num10].Value);
						}
						else
						{
							DataGridView2.Rows[rk].Cells[num10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num8].Cells[num10].Value);
						}
						num10++;
						num11 = num10;
						num4 = 21;
					}
					while (num11 <= num4);
					if (Operators.CompareString(DataGridView1.Rows[num8].Cells[7].Value.ToString().Trim(), "MRct", false) == 0)
					{
						DataGridView2.Rows[rk].Cells[23].Value = DataGridView1.Rows[num8].Cells[31].Value.ToString().Trim() + " " + DataGridView1.Rows[num8].Cells[38].Value.ToString().Trim();
					}
					else
					{
						DataGridView2.Rows[rk].Cells[23].Value = DataGridView1.Rows[num8].Cells[31].Value.ToString().Trim() + " " + DataGridView1.Rows[num8].Cells[38].Value.ToString().Trim() + " " + DataGridView1.Rows[num8].Cells[19].Value.ToString().Trim();
					}
					rk++;
				}
				num8++;
			}
			double num12 = 0.0;
			double num13 = 0.0;
			double num14 = 0.0;
			int num15 = DataGridView2.RowCount - 1;
			int num16 = 0;
			while (true)
			{
				int num17 = num16;
				int num4 = num15;
				if (num17 > num4)
				{
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[14].Value)))
				{
					DataGridView2.Rows[num16].Cells[14].Value = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num16].Cells[22].Value)))
				{
					DataGridView2.Rows[num16].Cells[22].Value = 0;
				}
				num12 = Conversions.ToDouble(Operators.AddObject((object)num12, DataGridView2.Rows[num16].Cells[14].Value));
				num13 = Conversions.ToDouble(Operators.AddObject((object)num13, DataGridView2.Rows[num16].Cells[22].Value));
				num16++;
			}
			DataGridView2.Rows.Add();
			DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = 0;
			DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[22].Value = 0;
			DataGridView2.Columns[0].Name = "C1";
			DataGridView2.Columns[1].Name = "C2";
			DataGridView2.Columns[2].Name = "C3";
			DataGridView2.Columns[3].Name = "C4";
			DataGridView2.Columns[4].Name = "C5";
			DataGridView2.Columns[5].Name = "C6";
			DataGridView2.Columns[6].Name = "C7";
			DataGridView2.Columns[7].Name = "C8";
			DataGridView2.Columns[8].Name = "C9";
			DataGridView2.Columns[9].Name = "C10";
			DataGridView2.Columns[10].Name = "C11";
			DataGridView2.Columns[11].Name = "C12";
			DataGridView2.Columns[12].Name = "C13";
			DataGridView2.Columns[13].Name = "C14";
			DataGridView2.Columns[14].Name = "C15";
			DataGridView2.Columns[15].Name = "C16";
			DataGridView2.Columns[16].Name = "C17";
			DataGridView2.Columns[17].Name = "C18";
			DataGridView2.Columns[18].Name = "C19";
			DataGridView2.Columns[19].Name = "C20";
			DataGridView2.Columns[20].Name = "C21";
			DataGridView2.Columns[21].Name = "C22";
			DataGridView2.Columns[22].Name = "C23";
			DataGridView2.Columns[23].Name = "C24";
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbNarration.Focus();
		}
	}

	private void mtxtDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDate.Text.ToString()))
		{
			mtxtDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
		{
			mtxtDate.Focus();
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		PrintBOAbr();
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void cmbNarration_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnPrint.Focus();
		}
	}

	public DataSet PrintBOAbr()
	{
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Expected O, but got Unknown
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Expected O, but got Unknown
		GetFillGrid();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2.Columns.Add("C7");
		dataTable2.Columns.Add("C8");
		dataTable2.Columns.Add("C9");
		dataTable2.Columns.Add("C10");
		dataTable2.Columns.Add("C11");
		dataTable2.Columns.Add("C12");
		dataTable2.Columns.Add("C13");
		dataTable2.Columns.Add("C14");
		dataTable2.Columns.Add("C15");
		dataTable2.Columns.Add("C16");
		dataTable2.Columns.Add("C17");
		dataTable2.Columns.Add("C18");
		dataTable2.Columns.Add("C19");
		dataTable2.Columns.Add("C20");
		dataTable2.Columns.Add("C21");
		dataTable2.Columns.Add("C22");
		dataTable2.Columns.Add("C23");
		dataTable2.Columns.Add("C24");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView2.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportBankReco();
		string text = "Bank Reconciliation statement as on :" + mtxtDate.Text;
		string text2;
		string text3;
		string text4;
		if (checked(DataGridView3.RowCount - 1) >= 0)
		{
			text2 = DataGridView3.Rows[0].Cells[1].Value.ToString();
			text3 = DataGridView3.Rows[0].Cells[2].Value.ToString();
			text4 = Conversions.ToString(Operators.AddObject(DataGridView3.Rows[0].Cells[3].Value, DataGridView4.Rows[0].Cells[3].Value));
		}
		else
		{
			text2 = " ";
			text3 = cmbCashbank.Text;
			text4 = Conversions.ToString(0);
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)text);
		val.SetParameterValue("TitleLine2", (object)text2);
		val.SetParameterValue("TitleLine3", (object)text3);
		val.SetParameterValue("TitleLine4", (object)text4);
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("PNarration", (object)cmbNarration.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		if (Operators.CompareString(lblBOA.Text, "BOA", false) == 0)
		{
			try
			{
				DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
				PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\Booksofaccount\\" + lblFileName.Text + ".pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				val.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			MyProject.Forms.frmCRShow.ShowDialog();
		}
		MyProject.Forms.frmCRShow.Dispose();
		DataSet result = default(DataSet);
		return result;
	}
}
