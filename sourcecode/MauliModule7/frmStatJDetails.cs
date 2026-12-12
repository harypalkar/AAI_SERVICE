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
public class frmStatJDetails : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblMname")]
	private Label _lblMname;

	[AccessedThroughProperty("lblMno")]
	private Label _lblMno;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("txtMclass")]
	private TextBox _txtMclass;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtJsrno")]
	private TextBox _txtJsrno;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("txtMemId")]
	private TextBox _txtMemId;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	internal virtual Label lblMname
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMname = value;
		}
	}

	internal virtual Label lblMno
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMno = value;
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
			_txtName = value;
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

	internal virtual TextBox txtMclass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMclass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMclass_KeyDown;
			if (_txtMclass != null)
			{
				_txtMclass.KeyDown -= value2;
			}
			_txtMclass = value;
			if (_txtMclass != null)
			{
				_txtMclass.KeyDown += value2;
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

	internal virtual TextBox txtJsrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtJsrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtJsrno_TextChanged;
			EventHandler value3 = txtJsrno_LostFocus;
			KeyEventHandler value4 = txtJsrno_KeyDown;
			if (_txtJsrno != null)
			{
				_txtJsrno.TextChanged -= value2;
				_txtJsrno.LostFocus -= value3;
				_txtJsrno.KeyDown -= value4;
			}
			_txtJsrno = value;
			if (_txtJsrno != null)
			{
				_txtJsrno.TextChanged += value2;
				_txtJsrno.LostFocus += value3;
				_txtJsrno.KeyDown += value4;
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

	internal virtual TextBox txtMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemId = value;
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
	public frmStatJDetails()
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatJDetails));
		this.lblMname = new System.Windows.Forms.Label();
		this.lblMno = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.lblId = new System.Windows.Forms.Label();
		this.txtMclass = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtJsrno = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtMemId = new System.Windows.Forms.TextBox();
		this.btnSave = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.lblMname.AutoSize = true;
		this.lblMname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblMname;
		System.Drawing.Point location = new System.Drawing.Point(202, 218);
		label.Location = location;
		this.lblMname.Name = "lblMname";
		System.Windows.Forms.Label label2 = this.lblMname;
		System.Drawing.Size size = new System.Drawing.Size(62, 16);
		label2.Size = size;
		this.lblMname.TabIndex = 80;
		this.lblMname.Text = "Mem No.";
		this.lblMno.AutoSize = true;
		this.lblMno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblMno;
		location = new System.Drawing.Point(202, 135);
		label3.Location = location;
		this.lblMno.Name = "lblMno";
		System.Windows.Forms.Label label4 = this.lblMno;
		size = new System.Drawing.Size(62, 16);
		label4.Size = size;
		this.lblMno.TabIndex = 79;
		this.lblMno.Text = "Mem No.";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Arial", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(159, 48);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(319, 24);
		label6.Size = size;
		this.Label5.TabIndex = 68;
		this.Label5.Text = "Members Details for J Register";
		this.txtName.Enabled = false;
		this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtName.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.TextBox textBox = this.txtName;
		location = new System.Drawing.Point(201, 216);
		textBox.Location = location;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox2 = this.txtName;
		size = new System.Drawing.Size(303, 20);
		textBox2.Size = size;
		this.txtName.TabIndex = 78;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(104, 219);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(35, 13);
		label8.Size = size;
		this.Label4.TabIndex = 77;
		this.Label4.Text = "Name";
		this.lblId.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblId;
		location = new System.Drawing.Point(89, 56);
		label9.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label10 = this.lblId;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.lblId.TabIndex = 76;
		this.lblId.Text = "Label8";
		this.lblId.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtMclass;
		location = new System.Drawing.Point(201, 382);
		textBox3.Location = location;
		this.txtMclass.Name = "txtMclass";
		System.Windows.Forms.TextBox textBox4 = this.txtMclass;
		size = new System.Drawing.Size(303, 20);
		textBox4.Size = size;
		this.txtMclass.TabIndex = 69;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(104, 385);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(85, 13);
		label12.Size = size;
		this.Label3.TabIndex = 75;
		this.Label3.Text = "Class of Member";
		System.Windows.Forms.TextBox textBox5 = this.txtJsrno;
		location = new System.Drawing.Point(201, 299);
		textBox5.Location = location;
		this.txtJsrno.Name = "txtJsrno";
		System.Windows.Forms.TextBox textBox6 = this.txtJsrno;
		size = new System.Drawing.Size(303, 20);
		textBox6.Size = size;
		this.txtJsrno.TabIndex = 67;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(104, 302);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(71, 13);
		label14.Size = size;
		this.Label2.TabIndex = 74;
		this.Label2.Text = "J Reg. Sr.No.";
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(321, 485);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnCancel.TabIndex = 71;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.txtMemId.Enabled = false;
		this.txtMemId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMemId.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.TextBox textBox7 = this.txtMemId;
		location = new System.Drawing.Point(201, 133);
		textBox7.Location = location;
		this.txtMemId.Name = "txtMemId";
		System.Windows.Forms.TextBox textBox8 = this.txtMemId;
		size = new System.Drawing.Size(303, 20);
		textBox8.Size = size;
		this.txtMemId.TabIndex = 73;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(216, 485);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 70;
		this.btnSave.Text = "&Update";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(104, 136);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label16.Size = size;
		this.Label1.TabIndex = 72;
		this.Label1.Text = "Mem No.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.lblMname);
		this.Controls.Add(this.lblMno);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtName);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.lblId);
		this.Controls.Add(this.txtMclass);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.txtJsrno);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.txtMemId);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatJDetails";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatJDetails";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtJsrno.Text) & (Operators.CompareString(txtJsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtJsrno.Focus();
			return;
		}
		txtJsrno.Text = txtJsrno.Text.ToString().Replace("'", "''");
		txtMclass.Text = txtMclass.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		oleDbConnection.Open();
		string cmdText = "update JReg set Jsrno ='" + Conversions.ToString(Conversion.Val(txtJsrno.Text.Trim())) + "' ,Mclass ='" + txtMclass.Text.Trim() + "'  where Id =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Close();
	}

	private void txtJsrno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMclass.Focus();
		}
	}

	private void txtJsrno_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtJsrno.Text) & (Operators.CompareString(txtJsrno.Text, "", false) != 0))
		{
			txtJsrno.Focus();
		}
	}

	private void txtJsrno_TextChanged(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtJsrno.Text) & (Operators.CompareString(txtJsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtJsrno.Focus();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtMclass_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
