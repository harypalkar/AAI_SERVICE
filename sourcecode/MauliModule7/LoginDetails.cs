using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class LoginDetails : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtUserLevel")]
	private TextBox _txtUserLevel;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lblLogId")]
	private Label _lblLogId;

	[AccessedThroughProperty("txtUserPassword")]
	private TextBox _txtUserPassword;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtUserType")]
	private TextBox _txtUserType;

	[AccessedThroughProperty("lblUsertype")]
	private Label _lblUsertype;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	internal virtual TextBox txtUserLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserLevel = value;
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

	internal virtual Label lblLogId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLogId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLogId = value;
		}
	}

	internal virtual TextBox txtUserPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserPassword = value;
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

	internal virtual TextBox txtUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserName = value;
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

	internal virtual TextBox txtUserType
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserType = value;
		}
	}

	internal virtual Label lblUsertype
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUsertype;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUsertype = value;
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

	[DebuggerNonUserCode]
	public LoginDetails()
	{
		base.Load += LoginDetails_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.LoginDetails));
		this.txtUserLevel = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.lblLogId = new System.Windows.Forms.Label();
		this.txtUserPassword = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtUserType = new System.Windows.Forms.TextBox();
		this.lblUsertype = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.txtUserLevel.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtUserLevel;
		System.Drawing.Point location = new System.Drawing.Point(136, 238);
		textBox.Location = location;
		this.txtUserLevel.MaxLength = 1;
		this.txtUserLevel.Name = "txtUserLevel";
		System.Windows.Forms.TextBox textBox2 = this.txtUserLevel;
		System.Drawing.Size size = new System.Drawing.Size(303, 23);
		textBox2.Size = size;
		this.txtUserLevel.TabIndex = 2;
		this.txtUserLevel.Text = "2";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(43, 241);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(42, 16);
		label2.Size = size;
		this.Label6.TabIndex = 33;
		this.Label6.Text = "Level";
		this.lblLogId.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblLogId;
		location = new System.Drawing.Point(8, 29);
		label3.Location = location;
		this.lblLogId.Name = "lblLogId";
		System.Windows.Forms.Label label4 = this.lblLogId;
		size = new System.Drawing.Size(21, 13);
		label4.Size = size;
		this.lblLogId.TabIndex = 32;
		this.lblLogId.Text = "SC";
		this.txtUserPassword.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtUserPassword;
		location = new System.Drawing.Point(136, 193);
		textBox3.Location = location;
		this.txtUserPassword.MaxLength = 25;
		this.txtUserPassword.Name = "txtUserPassword";
		this.txtUserPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtUserPassword;
		size = new System.Drawing.Size(303, 23);
		textBox4.Size = size;
		this.txtUserPassword.TabIndex = 1;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(43, 196);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(70, 16);
		label6.Size = size;
		this.Label4.TabIndex = 30;
		this.Label4.Text = "Password";
		this.txtUserName.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtUserName;
		location = new System.Drawing.Point(136, 148);
		textBox5.Location = location;
		this.txtUserName.MaxLength = 80;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox6 = this.txtUserName;
		size = new System.Drawing.Size(303, 23);
		textBox6.Size = size;
		this.txtUserName.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(8, 16);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(42, 13);
		label8.Size = size;
		this.Label2.TabIndex = 22;
		this.Label2.Text = "LoginId";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(43, 151);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(78, 16);
		label10.Size = size;
		this.Label1.TabIndex = 21;
		this.Label1.Text = "User Name";
		System.Windows.Forms.Button button = this.Button2;
		location = new System.Drawing.Point(250, 395);
		button.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button2 = this.Button2;
		size = new System.Drawing.Size(94, 35);
		button2.Size = size;
		this.Button2.TabIndex = 4;
		this.Button2.Text = "Cancel";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(150, 395);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(94, 35);
		button4.Size = size;
		this.btnSave.TabIndex = 3;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtUserType.Enabled = false;
		this.txtUserType.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtUserType;
		location = new System.Drawing.Point(136, 283);
		textBox7.Location = location;
		this.txtUserType.MaxLength = 10;
		this.txtUserType.Name = "txtUserType";
		System.Windows.Forms.TextBox textBox8 = this.txtUserType;
		size = new System.Drawing.Size(303, 23);
		textBox8.Size = size;
		this.txtUserType.TabIndex = 34;
		this.lblUsertype.AutoSize = true;
		this.lblUsertype.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblUsertype;
		location = new System.Drawing.Point(43, 286);
		label11.Location = location;
		this.lblUsertype.Name = "lblUsertype";
		System.Windows.Forms.Label label12 = this.lblUsertype;
		size = new System.Drawing.Size(41, 16);
		label12.Size = size;
		this.lblUsertype.TabIndex = 35;
		this.lblUsertype.Text = "Type";
		this.grpVisible.Controls.Add(this.Label2);
		this.grpVisible.Controls.Add(this.lblLogId);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(239, 23);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(94, 70);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 36;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "grpVisible";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(482, 531);
		this.ClientSize = size;
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.lblUsertype);
		this.Controls.Add(this.txtUserType);
		this.Controls.Add(this.txtUserLevel);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtUserPassword);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtUserName);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.btnSave);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "LoginDetails";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "LoginDetails";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Expected I4, but got Unknown
		string text = "1";
		if (Operators.CompareString(txtUserName.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Cannot Blank", (MsgBoxStyle)0, (object)null);
			txtUserName.Focus();
			return;
		}
		if (Operators.CompareString(txtUserLevel.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Cannot Blank", (MsgBoxStyle)0, (object)null);
			txtUserLevel.Focus();
			return;
		}
		if ((Operators.CompareString(txtUserType.Text.Trim(), "USER", false) == 0) & ((Operators.CompareString(txtUserLevel.Text.Trim(), "2", false) == 0) | (Operators.CompareString(txtUserLevel.Text.Trim(), "3", false) == 0) | (Operators.CompareString(txtUserLevel.Text.Trim(), "4", false) == 0)))
		{
			text = "0";
		}
		if ((Operators.CompareString(txtUserType.Text.Trim(), "USER", false) == 0) & (Operators.CompareString(text, "1", false) == 0))
		{
			Interaction.MsgBox((object)"Valid 2/3/4 only", (MsgBoxStyle)0, (object)null);
			return;
		}
		if (Operators.CompareString(txtUserType.Text.Trim(), "ADMIN", false) == 0)
		{
			txtUserLevel.Text = "1";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(Constant.CnString3);
		oleDbConnection.Open();
		string cmdText = default(string);
		string text2 = default(string);
		if (Operators.CompareString(btnSave.Text, "Save", false) == 0)
		{
			cmdText = "Insert Into SoftUser (LogId, UserName, UserPassword, UserType, UserLevel ) values ('" + Conversions.ToString(Conversion.Val(lblLogId.Text.Trim())) + "','" + txtUserName.Text.Trim() + "','" + txtUserPassword.Text.Trim() + "','" + txtUserType.Text.Trim() + "','" + txtUserLevel.Text.Trim() + "')";
			text2 = "Record Added Successful";
		}
		if (Operators.CompareString(btnSave.Text, "Update", false) == 0)
		{
			cmdText = "update SoftUser set UserName ='" + txtUserName.Text.Trim() + "',UserPassword ='" + txtUserPassword.Text.Trim() + "',UserType ='" + txtUserType.Text.Trim() + "',UserLevel ='" + txtUserLevel.Text.Trim() + "'   where LogId =" + Conversions.ToString(Conversion.Val(lblLogId.Text.Trim())) + "";
			text2 = "Record Updated Successful";
		}
		if (Operators.CompareString(btnSave.Text, "Delete", false) == 0 && Operators.CompareString(txtUserType.Text, "ADMIN", false) != 0)
		{
			DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Delete Record ", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
			if (dialogResult == DialogResult.Yes)
			{
				cmdText = "Delete From SoftUser where LogId =" + Conversions.ToString(Conversion.Val(lblLogId.Text.Trim())) + "";
				text2 = "Record Delete Successful";
			}
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		if (Operators.CompareString(text2, "", false) != 0)
		{
			oleDbCommand.ExecuteNonQuery();
		}
		oleDbConnection.Close();
		Close();
	}

	private void LoginDetails_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		if (Operators.CompareString(Constant.loginStatus, "A", false) == 0)
		{
			txtUserName.Enabled = true;
			txtUserLevel.Enabled = true;
		}
		else
		{
			txtUserName.Enabled = false;
			txtUserLevel.Enabled = false;
		}
	}
}
