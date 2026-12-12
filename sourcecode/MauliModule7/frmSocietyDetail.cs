using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ADOX;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmSocietyDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("txtSocietyCode")]
	private TextBox _txtSocietyCode;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtSocietyName")]
	private TextBox _txtSocietyName;

	[AccessedThroughProperty("mtxtFYYearStart")]
	private MaskedTextBox _mtxtFYYearStart;

	[AccessedThroughProperty("MtxtFYYearEnd")]
	private MaskedTextBox _MtxtFYYearEnd;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("chkRctBifucation")]
	private CheckBox _chkRctBifucation;

	[AccessedThroughProperty("chkGSTApplicable")]
	private CheckBox _chkGSTApplicable;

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

	internal virtual TextBox txtSocietyCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSocietyCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSocietyCode_KeyDown;
			if (_txtSocietyCode != null)
			{
				_txtSocietyCode.KeyDown -= value2;
			}
			_txtSocietyCode = value;
			if (_txtSocietyCode != null)
			{
				_txtSocietyCode.KeyDown += value2;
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

	internal virtual TextBox txtSocietyName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSocietyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSocietyName_KeyDown;
			if (_txtSocietyName != null)
			{
				_txtSocietyName.KeyDown -= value2;
			}
			_txtSocietyName = value;
			if (_txtSocietyName != null)
			{
				_txtSocietyName.KeyDown += value2;
			}
		}
	}

	internal virtual MaskedTextBox mtxtFYYearStart
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtFYYearStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtFYYearStart_KeyDown;
			if (_mtxtFYYearStart != null)
			{
				_mtxtFYYearStart.KeyDown -= value2;
			}
			_mtxtFYYearStart = value;
			if (_mtxtFYYearStart != null)
			{
				_mtxtFYYearStart.KeyDown += value2;
			}
		}
	}

	internal virtual MaskedTextBox MtxtFYYearEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _MtxtFYYearEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = MtxtFYYearEnd_KeyDown;
			if (_MtxtFYYearEnd != null)
			{
				_MtxtFYYearEnd.KeyDown -= value2;
			}
			_MtxtFYYearEnd = value;
			if (_MtxtFYYearEnd != null)
			{
				_MtxtFYYearEnd.KeyDown += value2;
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

	internal virtual CheckBox chkRctBifucation
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRctBifucation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRctBifucation = value;
		}
	}

	internal virtual CheckBox chkGSTApplicable
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGSTApplicable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGSTApplicable = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSocietyDetail()
	{
		base.Load += frmSocietyDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocietyDetail));
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.txtSocietyCode = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtSocietyName = new System.Windows.Forms.TextBox();
		this.mtxtFYYearStart = new System.Windows.Forms.MaskedTextBox();
		this.MtxtFYYearEnd = new System.Windows.Forms.MaskedTextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.chkRctBifucation = new System.Windows.Forms.CheckBox();
		this.chkGSTApplicable = new System.Windows.Forms.CheckBox();
		this.SuspendLayout();
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnSave;
		System.Drawing.Point location = new System.Drawing.Point(175, 472);
		button.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button2 = this.btnSave;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnSave.TabIndex = 4;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(318, 472);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.txtSocietyCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSocietyCode;
		location = new System.Drawing.Point(175, 170);
		textBox.Location = location;
		this.txtSocietyCode.MaxLength = 3;
		this.txtSocietyCode.Name = "txtSocietyCode";
		System.Windows.Forms.TextBox textBox2 = this.txtSocietyCode;
		size = new System.Drawing.Size(69, 22);
		textBox2.Size = size;
		this.txtSocietyCode.TabIndex = 0;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(74, 177);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(41, 16);
		label2.Size = size;
		this.Label1.TabIndex = 5;
		this.Label1.Text = "Code";
		this.txtSocietyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtSocietyName;
		location = new System.Drawing.Point(175, 222);
		textBox3.Location = location;
		this.txtSocietyName.MaxLength = 150;
		this.txtSocietyName.Name = "txtSocietyName";
		System.Windows.Forms.TextBox textBox4 = this.txtSocietyName;
		size = new System.Drawing.Size(333, 22);
		textBox4.Size = size;
		this.txtSocietyName.TabIndex = 1;
		this.mtxtFYYearStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtFYYearStart;
		location = new System.Drawing.Point(228, 276);
		maskedTextBox.Location = location;
		this.mtxtFYYearStart.Mask = "00/00/0000";
		this.mtxtFYYearStart.Name = "mtxtFYYearStart";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtFYYearStart;
		size = new System.Drawing.Size(85, 22);
		maskedTextBox2.Size = size;
		this.mtxtFYYearStart.TabIndex = 2;
		this.MtxtFYYearEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox mtxtFYYearEnd = this.MtxtFYYearEnd;
		location = new System.Drawing.Point(420, 276);
		mtxtFYYearEnd.Location = location;
		this.MtxtFYYearEnd.Mask = "00/00/0000";
		this.MtxtFYYearEnd.Name = "MtxtFYYearEnd";
		System.Windows.Forms.MaskedTextBox mtxtFYYearEnd2 = this.MtxtFYYearEnd;
		size = new System.Drawing.Size(88, 22);
		mtxtFYYearEnd2.Size = size;
		this.MtxtFYYearEnd.TabIndex = 3;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(74, 229);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(45, 16);
		label4.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "Name";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(169, 282);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(39, 16);
		label6.Size = size;
		this.Label3.TabIndex = 11;
		this.Label3.Text = "From";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(376, 279);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(25, 16);
		label8.Size = size;
		this.Label4.TabIndex = 12;
		this.Label4.Text = "To";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(74, 282);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(94, 16);
		label10.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "Financial Year";
		this.chkRctBifucation.AutoSize = true;
		this.chkRctBifucation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkRctBifucation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.chkRctBifucation;
		location = new System.Drawing.Point(356, 338);
		checkBox.Location = location;
		this.chkRctBifucation.Name = "chkRctBifucation";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRctBifucation;
		size = new System.Drawing.Size(139, 20);
		checkBox2.Size = size;
		this.chkRctBifucation.TabIndex = 16;
		this.chkRctBifucation.Text = "Receipt Bifurcation";
		this.chkRctBifucation.UseVisualStyleBackColor = true;
		this.chkGSTApplicable.AutoSize = true;
		this.chkGSTApplicable.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkGSTApplicable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox3 = this.chkGSTApplicable;
		location = new System.Drawing.Point(77, 338);
		checkBox3.Location = location;
		this.chkGSTApplicable.Name = "chkGSTApplicable";
		System.Windows.Forms.CheckBox checkBox4 = this.chkGSTApplicable;
		size = new System.Drawing.Size(123, 20);
		checkBox4.Size = size;
		this.chkGSTApplicable.TabIndex = 17;
		this.chkGSTApplicable.Text = "GST Applicable";
		this.chkGSTApplicable.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.chkGSTApplicable);
		this.Controls.Add(this.chkRctBifucation);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.MtxtFYYearEnd);
		this.Controls.Add(this.mtxtFYYearStart);
		this.Controls.Add(this.txtSocietyName);
		this.Controls.Add(this.txtSocietyCode);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocietyDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society Master";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd4: Unknown result type (might be due to invalid IL or missing references)
		string text = "N";
		if (Operators.CompareString(txtSocietyCode.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Code cannot Balnk", (MsgBoxStyle)0, (object)null);
			txtSocietyCode.Focus();
			return;
		}
		if (Operators.CompareString(txtSocietyName.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Code cannot Balnk", (MsgBoxStyle)0, (object)null);
			txtSocietyName.Focus();
			return;
		}
		if (!Information.IsDate((object)mtxtFYYearStart.Text.Trim()))
		{
			Interaction.MsgBox((object)"Not Valid Date", (MsgBoxStyle)0, (object)null);
			mtxtFYYearStart.Focus();
			return;
		}
		if (!Information.IsDate((object)MtxtFYYearEnd.Text.Trim()))
		{
			Interaction.MsgBox((object)"Not Valid Date", (MsgBoxStyle)0, (object)null);
			MtxtFYYearEnd.Focus();
			return;
		}
		string text2 = "\\" + Constant.Clientcode.Trim() + "_" + txtSocietyCode.Text.Trim() + "_" + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtFYYearStart.Text))).Trim() + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(MtxtFYYearEnd.Text))).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		string text3 = "\\" + Constant.Clientcode.Trim() + "_" + txtSocietyCode.Text.Trim() + "_" + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtFYYearStart.Text))).Trim() + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(MtxtFYYearEnd.Text))).Trim() + ".accdb";
		txtSocietyName.Text = txtSocietyName.Text.ToString().Replace("'", "''");
		if (chkRctBifucation.Checked)
		{
			text = "Y";
		}
		checked
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				if (Operators.CompareString(FileSystem.Dir(Constant.socDataPath + text3, (FileAttribute)0), "", false) == 0)
				{
					mtxtFYYearStart.Text = Chdate(mtxtFYYearStart.Text);
					MtxtFYYearEnd.Text = Chdate(MtxtFYYearEnd.Text);
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
					string cmdText = "Insert Into SocietyInfo (SocietyCode, SocietyName, FYYearStart, FYYearEnd, IsOnline, OnlineSrNo) values ('" + txtSocietyCode.Text.Trim() + "','" + txtSocietyName.Text.Trim() + "','" + mtxtFYYearStart.Text.ToString() + "','" + MtxtFYYearEnd.Text.ToString() + "','" + text + "','00000_000_00000000')";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					Catalog catalog = new CatalogClass();
					try
					{
						catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + text2);
					}
					catch (COMException ex)
					{
						ProjectData.SetProjectError((Exception)ex);
						COMException ex2 = ex;
						MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
					}
					finally
					{
						catalog = null;
					}
					oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + text2);
					oleDbConnection.Open();
					cmdText = "CREATE TABLE SocGroup (SocGroupId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,GrpName varchar(80),GrpMainId Integer,GrpPrimaryId Long,GrpType Integer,GrpPrimaryName varchar(80));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocAccount (SocAccId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocAccountMainId Long,AccCode varchar(10),AccName varchar(80),AccName1 varchar(80),AccName2 varchar(80),Op_Bal Double,Tr_Db Double,Tr_Cr Double,Cl_Bal Double,Pr_Bal Double,AccAdd varchar(255),AccPAN varchar(20),AccTAN varchar(20),AccSTAX varchar(25),AccVAT varchar(25),AccContact varchar(80),AccEmail varchar(80));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocMember (SocMemId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocAccountMainId Long,MemCode varchar(25),Bldg varchar(20),Wing varchar(20),FlatType varchar(15),FlatNo varchar(10),Floor varchar(20),Sqft Double,MemName varchar(80),MemName1 varchar(80),MemName2 varchar(80),MemName3 varchar(80),NocDetail varchar(80),ParkDetail varchar(80),LaonDetail varchar(80),Poss_Date varchar(25),MemEmail varchar(40),MemMobile varchar(25),FamilyDetail varchar(255),ServantDetail varchar(255),BankName varchar(80),DefaPart varchar(80),Op_Prin Double,Op_Int Double,DrTR_Prin Double,DrTR_Int Double,CrTR_Prin Double,CrTR_Int Double,Cl_Prin Double,Cl_Int  Double,IsTransfer varchar(1),MemAddress varchar(255));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocBillSetting (SocBSAccId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocAccountMainId Long,AccIndex Integer,AccShortName varchar(40));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocDesc (Id AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,Particular varchar(80),ParType varchar(10));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocInfo (SId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocName varchar(150),SocRegnno varchar(80),DefaCash Long,Defaint Long,DefaDebtor Long,DefaCreditor Long,IntType varchar(10),IntRate Double,IntPriority varchar(20),IntRounded Integer,Rec_Signature varchar(80),Voucher_Signature varchar(80),Remarks varchar(255),Remarks1 varchar(255),Zero varchar(1),AuthoLed varchar(80),AuthoAmt Double,SocAddress varchar(255),PAN varchar(50),TAN varchar(50),STAX varchar(50),PTAX varchar(50),SocEmail varchar(80),SocTelephone varchar(80),IntMethod varchar(20),SocMessage varchar(80),Areatype varchar(10),Remarks2 varchar(255),Remarks3 varchar(255),Remarks4 varchar(255),Remarks5 varchar(255),Remarks6 varchar(255),Remarks7 varchar(3));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocMainGroup (GrpMainId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,MainGroupName varchar(25));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocBillMaster (SocBillMasteId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocMemId Long,Amt01 Double,Amt02 Double,Amt03 Double,Amt04 Double,Amt05 Double,Amt06 Double,Amt07 Double,Amt08 Double,Amt09 Double,Amt10 Double,Amt11 Double,Amt12 Double,Amt13 Double,Amt14 Double,Amt15 Double,Amt16 Double,Amt17 Double,Amt18 Double,Amt19 Double,Amt20 Double,Amt21 Double,AmtInt Double,AmtSTax Double,AmtTotal Double);";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocAccountMain (SocAccountMainId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocAccountType Integer,SocSubGroupId Long,SocGroupId Long,GrpMainId Long);";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocTran (SocTranId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocTranClass Integer,SocAccountMainId Long,SocSubGroupId Long,SocGroupId Long,GrpMainId Long,SocTranType varchar(10),SocTranNo Long,SocTranDate TIMESTAMP,AccName varchar(80),AccName1 varchar(80),SocTranInt Double,SocTranPrin Double,SocTranAmount Double,SocTranAmountR Double,SocTranbcr TIMESTAMP,ChqNo varchar(25),ChqDt varchar(20),BankName varchar(80),PartyName varchar(80),AccPart varchar(80),AccPart1 varchar(80),AccPart2 varchar(80),MainAccount varchar(1),DueDate varchar(25),AccIndex Integer,InstName varchar(20),SubTranType varchar(4),SubTranNo Long);";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocCashBook (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,ledgerIndex Long,DateIndex TIMESTAMP,TranTypeIndex Long,TranNoIndex Long,LineNo Long,NarrationYN varchar(10),Tran_Date TIMESTAMP,Tran_Type varchar(10),Tran_No Long,Tran_AccCode varchar(10),Tran_Particular varchar(255),Tran_ChqNo varchar(25),Amount_Debit Double,Amount_Credit Double,Tran_Narration1 varchar(255),Tran_Narration2 varchar(255),Tran_Narration3 varchar(255),SubTranType varchar(4),SubTranNo Long)";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocMemberLedger (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,ledgerIndex Long,DateIndex TIMESTAMP,TranTypeIndex Long,TranNoIndex Long,Tran_Date TIMESTAMP,Tran_Type varchar(10),Tran_No Long,Tran_AccCode varchar(10),Tran_Particular varchar(255),Amount_Principle Double,Amount_Interest Double,Amount_Debit Double,Amount_Credit Double,Tran_ChqNo varchar(25),Tran_ChqDate varchar(20),Tran_BankName varchar(80),Tran_DueDate varchar(25),Tran_PartyName varchar(255),Tran_Narration1 varchar(255),Tran_Narration2 varchar(255),Tran_Narration3 varchar(255),Tran_Amt1 Double,Tran_Amt2 Double,Tran_Amt3 Double,Tran_Amt4 Double,Tran_Amt5 Double,Tran_Amt6 Double,Tran_Amt7 Double,Tran_Amt8 Double,Tran_Amt9 Double,Tran_Amt10 Double,Tran_Amt11 Double,Tran_Amt12 Double,Tran_Amt13 Double,Tran_Amt14 Double,Tran_Amt15 Double,Tran_Amt16 Double,Tran_Amt17 Double,Tran_Amt18 Double,Tran_Amt19 Double,Tran_Amt20 Double,Tran_Amt21 Double)";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocEmail (Id AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,EmailAdd varchar(80),EmailPassword varchar(25));";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "CREATE TABLE SocTranType (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,Transaction_Name varchar(25),Main_Abr varchar(4),Sub_Abr varchar(4),Type_Type varchar(1))";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					string[,] array = new string[31, 4];
					array[0, 0] = "Rent & Taxes";
					array[1, 0] = "Maintenance & Service Charges";
					array[2, 0] = "Interest Received From";
					array[3, 0] = "Other Sources";
					array[4, 0] = "Rent, Rates & Taxes";
					array[5, 0] = "Establishment Expenses";
					array[6, 0] = "Maintenance";
					array[7, 0] = "Others";
					array[8, 0] = "Cash & Bank Balance";
					array[9, 0] = "Investments";
					array[10, 0] = "Sundry Debtors";
					array[11, 0] = "Dues from Members";
					array[12, 0] = "Fixed Assets";
					array[13, 0] = "Current Assets";
					array[14, 0] = "Advance & Deposit";
					array[15, 0] = "Cost of Construction";
					array[16, 0] = "Cost of Land";
					array[17, 0] = "Misc.Assets";
					array[18, 0] = "Accrued Interest";
					array[19, 0] = "Income & Expenditure";
					array[20, 0] = "Issued, Sub. & Paid Up Captial";
					array[21, 0] = "Reserve Fund";
					array[22, 0] = "Sinking Fund";
					array[23, 0] = "Building Repair Fund";
					array[24, 0] = "Ammenity Fund";
					array[25, 0] = "Common Welfare Fund";
					array[26, 0] = "Cost of Construction";
					array[27, 0] = "Current Liabilities & Provisions";
					array[28, 0] = "Advances & Deposits";
					array[29, 0] = "Sundry Creditors";
					array[30, 0] = "Income & Expenditure";
					array[0, 1] = "3";
					array[1, 1] = "3";
					array[2, 1] = "3";
					array[3, 1] = "3";
					array[4, 1] = "4";
					array[5, 1] = "4";
					array[6, 1] = "4";
					array[7, 1] = "4";
					array[8, 1] = "1";
					array[9, 1] = "1";
					array[10, 1] = "1";
					array[11, 1] = "1";
					array[12, 1] = "1";
					array[13, 1] = "1";
					array[14, 1] = "1";
					array[15, 1] = "1";
					array[15, 1] = "1";
					array[16, 1] = "1";
					array[17, 1] = "1";
					array[18, 1] = "1";
					array[19, 1] = "1";
					array[20, 1] = "2";
					array[21, 1] = "2";
					array[22, 1] = "2";
					array[23, 1] = "2";
					array[24, 1] = "2";
					array[25, 1] = "2";
					array[26, 1] = "2";
					array[27, 1] = "2";
					array[28, 1] = "2";
					array[29, 1] = "2";
					array[30, 1] = "2";
					int num = 0;
					int num2;
					int num3;
					do
					{
						cmdText = "Insert Into SocGroup (GrpName, GrpMainId, GrpPrimaryId, GrpType, GrpPrimaryName) values ('" + array[num, 0].Trim() + "','" + Conversions.ToString(Conversion.Val(array[num, 1].Trim())) + "','" + Conversions.ToString(Conversion.Val((object)(num + 1))) + "','1','" + array[num, 0].Trim() + "')";
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
						oleDbCommand.ExecuteNonQuery();
						num++;
						num2 = num;
						num3 = 30;
					}
					while (num2 <= num3);
					cmdText = "Insert Into SocAccountMain (SocAccountType, SocSubGroupId, SocGroupId, GrpMainId) values ('1','3','3','3')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocAccount (SocAccountMainId, AccCode, AccName, AccName1, AccName2, Op_Bal, Tr_Db, Tr_Cr, Cl_Bal, Pr_Bal) values ('1','022','Interest From Member','Interest From Member','Interest From Member',0,0,0,0,0)";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocInfo (DefaCash, Defaint, DefaDebtor, DefaCreditor, Zero, IntType, IntPriority, IntRate, IntRounded, AuthoAmt,IntMethod,Remarks7 ) values (9,1,12,30,'Y','Simple','Interest First', 0, 0, 0,'Monthly','Yes')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocMainGroup (MainGroupName) values ('Assets')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocMainGroup (MainGroupName) values ('Liabilities')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocMainGroup (MainGroupName) values ('Income')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocMainGroup (MainGroupName) values ('Expenditure')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocEmail (EmailAdd,EmailPassword) values ('samhelpline07@gmail.com','helpline07')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Payment','Pymt','Pymt','M')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Receipt','Rcpt','Rcpt','M')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
					cmdText = "Insert Into SocTranType (Transaction_Name, Main_Abr, Sub_Abr, Type_Type) values ('Contra','Ctra','Ctra','M')";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbCommand.ExecuteNonQuery();
				}
				else
				{
					Interaction.MsgBox((object)"Already Exist", (MsgBoxStyle)0, (object)null);
				}
			}
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				string cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocietyInfo set SocietyName = '" + txtSocietyName.Text.Trim(), "', IsOnline = '"), text), "' where Id ="), MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[0].Value), (object)""));
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection2.Close();
				if (chkGSTApplicable.Checked)
				{
					cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocietyInfo set OnlineSrNo = '" + MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[8].Value.ToString().Trim().Substring(0, 15), "777' where Id ="), MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[0].Value), (object)""));
					oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
			}
			Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSocietyDetail_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			chkGSTApplicable.Checked = false;
			chkGSTApplicable.Visible = false;
		}
		if (Operators.CompareString(Constant.SoftType.ToString().Trim(), "4", false) == 0)
		{
			chkRctBifucation.Visible = true;
		}
		else
		{
			chkRctBifucation.Visible = false;
		}
		if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
		{
			txtSocietyCode.Text = MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			txtSocietyName.Text = MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[2].Value.ToString();
			mtxtFYYearStart.Text = MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			MtxtFYYearEnd.Text = MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[4].Value.ToString();
			if (Operators.CompareString(MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[7].Value.ToString(), "Y", false) == 0)
			{
				chkRctBifucation.Checked = true;
			}
			txtSocietyCode.Enabled = false;
			mtxtFYYearStart.Enabled = false;
			MtxtFYYearEnd.Enabled = false;
			if (Operators.CompareString(MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[8].Value.ToString().Trim().Substring(15, 3), "777", false) == 0)
			{
				chkGSTApplicable.Visible = false;
			}
		}
	}

	public string Chdate(string vd)
	{
		if (Operators.CompareString(Constant.defaDate, "12/13/2012 12:00:00 AM", false) == 0)
		{
			vd = vd.Substring(3, 2) + "/" + vd.Substring(0, 2) + "/" + vd.Substring(6, 4);
		}
		return vd;
	}

	public string Chdatesql(string vd)
	{
		if (Operators.CompareString(Constant.defaDate, "12/13/2012 12:00:00 AM", false) != 0)
		{
			vd = vd.Substring(3, 2) + "/" + vd.Substring(0, 2) + "/" + vd.Substring(6, 4);
		}
		return vd;
	}

	private void txtSocietyCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == System.Windows.Forms.Keys.Return)
		{
			txtSocietyName.Focus();
		}
	}

	private void txtSocietyName_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			if (e.KeyCode == System.Windows.Forms.Keys.Return)
			{
				mtxtFYYearStart.Focus();
			}
		}
		else if (e.KeyCode == System.Windows.Forms.Keys.Return)
		{
			btnSave.Focus();
		}
	}

	private void mtxtFYYearStart_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == System.Windows.Forms.Keys.Return)
		{
			MtxtFYYearEnd.Focus();
		}
	}

	private void MtxtFYYearEnd_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == System.Windows.Forms.Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
