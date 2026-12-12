using System;
using System.Collections.Generic;
using System.ComponentModel;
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
public class frmCommitteeDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("txtFlatNo")]
	private TextBox _txtFlatNo;

	[AccessedThroughProperty("txtDesign")]
	private TextBox _txtDesign;

	[AccessedThroughProperty("txtContactNo")]
	private TextBox _txtContactNo;

	[AccessedThroughProperty("txtEmailId")]
	private TextBox _txtEmailId;

	[AccessedThroughProperty("txtPeriod")]
	private TextBox _txtPeriod;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtRemark")]
	private TextBox _txtRemark;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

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

	internal virtual TextBox txtNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNo = value;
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

	internal virtual TextBox txtFlatNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFlatNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFlatNo_KeyDown;
			if (_txtFlatNo != null)
			{
				_txtFlatNo.KeyDown -= value2;
			}
			_txtFlatNo = value;
			if (_txtFlatNo != null)
			{
				_txtFlatNo.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDesign
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDesign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDesign_KeyDown;
			if (_txtDesign != null)
			{
				_txtDesign.KeyDown -= value2;
			}
			_txtDesign = value;
			if (_txtDesign != null)
			{
				_txtDesign.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtContactNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtContactNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtContactNo_KeyDown;
			if (_txtContactNo != null)
			{
				_txtContactNo.KeyDown -= value2;
			}
			_txtContactNo = value;
			if (_txtContactNo != null)
			{
				_txtContactNo.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtEmailId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtEmailId_KeyDown;
			if (_txtEmailId != null)
			{
				_txtEmailId.KeyDown -= value2;
			}
			_txtEmailId = value;
			if (_txtEmailId != null)
			{
				_txtEmailId.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPeriod
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPeriod_KeyDown;
			if (_txtPeriod != null)
			{
				_txtPeriod.KeyDown -= value2;
			}
			_txtPeriod = value;
			if (_txtPeriod != null)
			{
				_txtPeriod.KeyDown += value2;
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

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual TextBox txtRemark
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemark_KeyDown;
			if (_txtRemark != null)
			{
				_txtRemark.KeyDown -= value2;
			}
			_txtRemark = value;
			if (_txtRemark != null)
			{
				_txtRemark.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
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

	[DebuggerNonUserCode]
	public frmCommitteeDetail()
	{
		base.KeyDown += frmCommitteeDetail_KeyDown;
		base.Load += frmCommitteeDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmCommitteeDetail));
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.txtFlatNo = new System.Windows.Forms.TextBox();
		this.txtDesign = new System.Windows.Forms.TextBox();
		this.txtContactNo = new System.Windows.Forms.TextBox();
		this.txtEmailId = new System.Windows.Forms.TextBox();
		this.txtPeriod = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtRemark = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnSave;
		System.Drawing.Point location = new System.Drawing.Point(182, 492);
		button.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button2 = this.btnSave;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnSave.TabIndex = 8;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(295, 492);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.txtNo.Enabled = false;
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNo;
		location = new System.Drawing.Point(65, 17);
		textBox.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox2 = this.txtNo;
		size = new System.Drawing.Size(26, 22);
		textBox2.Size = size;
		this.txtNo.TabIndex = 21;
		this.txtNo.TabStop = false;
		this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(172, 121);
		textBox3.Location = location;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(307, 22);
		textBox4.Size = size;
		this.txtName.TabIndex = 0;
		this.txtFlatNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtFlatNo;
		location = new System.Drawing.Point(172, 166);
		textBox5.Location = location;
		this.txtFlatNo.Name = "txtFlatNo";
		System.Windows.Forms.TextBox textBox6 = this.txtFlatNo;
		size = new System.Drawing.Size(307, 22);
		textBox6.Size = size;
		this.txtFlatNo.TabIndex = 1;
		this.txtDesign.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtDesign;
		location = new System.Drawing.Point(172, 210);
		textBox7.Location = location;
		this.txtDesign.Name = "txtDesign";
		System.Windows.Forms.TextBox textBox8 = this.txtDesign;
		size = new System.Drawing.Size(307, 22);
		textBox8.Size = size;
		this.txtDesign.TabIndex = 2;
		this.txtContactNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtContactNo;
		location = new System.Drawing.Point(172, 254);
		textBox9.Location = location;
		this.txtContactNo.Name = "txtContactNo";
		System.Windows.Forms.TextBox textBox10 = this.txtContactNo;
		size = new System.Drawing.Size(307, 22);
		textBox10.Size = size;
		this.txtContactNo.TabIndex = 3;
		this.txtEmailId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtEmailId;
		location = new System.Drawing.Point(172, 300);
		textBox11.Location = location;
		this.txtEmailId.Name = "txtEmailId";
		System.Windows.Forms.TextBox textBox12 = this.txtEmailId;
		size = new System.Drawing.Size(307, 22);
		textBox12.Size = size;
		this.txtEmailId.TabIndex = 4;
		this.txtPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtPeriod;
		location = new System.Drawing.Point(172, 348);
		textBox13.Location = location;
		this.txtPeriod.Name = "txtPeriod";
		System.Windows.Forms.TextBox textBox14 = this.txtPeriod;
		size = new System.Drawing.Size(307, 22);
		textBox14.Size = size;
		this.txtPeriod.TabIndex = 5;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(68, 124);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(98, 16);
		label2.Size = size;
		this.Label1.TabIndex = 96;
		this.Label1.Text = "Member Name";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(68, 213);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(80, 16);
		label4.Size = size;
		this.Label2.TabIndex = 97;
		this.Label2.Text = "Designation";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(68, 257);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(77, 16);
		label6.Size = size;
		this.Label3.TabIndex = 98;
		this.Label3.Text = "Contact No.";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(68, 304);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(60, 16);
		label8.Size = size;
		this.Label4.TabIndex = 99;
		this.Label4.Text = "Email_Id";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(68, 169);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(54, 16);
		label10.Size = size;
		this.Label5.TabIndex = 100;
		this.Label5.Text = "Flat No.";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(68, 351);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(101, 16);
		label12.Size = size;
		this.Label6.TabIndex = 101;
		this.Label6.Text = "Working Period";
		this.grpVisible.Controls.Add(this.txtNo);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(418, 35);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(107, 45);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 102;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(68, 440);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(56, 16);
		label14.Size = size;
		this.Label7.TabIndex = 104;
		this.Label7.Text = "Remark";
		this.txtRemark.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtRemark;
		location = new System.Drawing.Point(172, 437);
		textBox15.Location = location;
		this.txtRemark.Name = "txtRemark";
		System.Windows.Forms.TextBox textBox16 = this.txtRemark;
		size = new System.Drawing.Size(307, 22);
		textBox16.Size = size;
		this.txtRemark.TabIndex = 7;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(68, 397);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(59, 16);
		label16.Size = size;
		this.Label8.TabIndex = 106;
		this.Label8.Text = "Address";
		this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAddress;
		location = new System.Drawing.Point(172, 394);
		textBox17.Location = location;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox18 = this.txtAddress;
		size = new System.Drawing.Size(307, 22);
		textBox18.Size = size;
		this.txtAddress.TabIndex = 6;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.txtAddress);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtRemark);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtPeriod);
		this.Controls.Add(this.txtEmailId);
		this.Controls.Add(this.txtContactNo);
		this.Controls.Add(this.txtDesign);
		this.Controls.Add(this.txtFlatNo);
		this.Controls.Add(this.txtName);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.btnExit);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCommitteeDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Committee Member Add";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
		{
			int num = 0;
			if (Operators.CompareString(txtName.Text.ToString(), "", false) == 0)
			{
				Interaction.MsgBox((object)"Cannot not Blank", (MsgBoxStyle)0, (object)null);
				txtName.Focus();
				return;
			}
			if (Operators.CompareString(txtDesign.Text.ToString(), "", false) == 0)
			{
				Interaction.MsgBox((object)"Cannot not Blank", (MsgBoxStyle)0, (object)null);
				txtDesign.Focus();
				return;
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
				string cmdText = "Delete From SocCommittee where Id =" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				txtName.Text = txtName.Text.ToString().Replace("'", "''");
				txtDesign.Text = txtDesign.Text.ToString().Replace("'", "''");
				txtFlatNo.Text = txtFlatNo.Text.ToString().Replace("'", "''");
				txtContactNo.Text = txtContactNo.Text.ToString().Replace("'", "''");
				txtEmailId.Text = txtEmailId.Text.ToString().Replace("'", "''");
				txtPeriod.Text = txtPeriod.Text.ToString().Replace("'", "''");
				txtAddress.Text = txtAddress.Text.ToString().Replace("'", "''");
				txtRemark.Text = txtRemark.Text.ToString().Replace("'", "''");
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
				string cmdText2 = "Insert Into SocCommittee (C_MemberName, C_MemberDesignation, C_FlatNo, C_ContactNo, C_EmailId, C_Period, C_Address, C_Remark) values ('" + txtName.Text + "','" + txtDesign.Text + "','" + txtFlatNo.Text + "','" + txtContactNo.Text + "','" + txtEmailId.Text + "','" + txtPeriod.Text + "','" + txtAddress.Text + "','" + txtRemark.Text + "')";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection2.Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				txtName.Text = txtName.Text.ToString().Replace("'", "''");
				txtDesign.Text = txtDesign.Text.ToString().Replace("'", "''");
				txtFlatNo.Text = txtFlatNo.Text.ToString().Replace("'", "''");
				txtContactNo.Text = txtContactNo.Text.ToString().Replace("'", "''");
				txtEmailId.Text = txtEmailId.Text.ToString().Replace("'", "''");
				txtPeriod.Text = txtPeriod.Text.ToString().Replace("'", "''");
				txtAddress.Text = txtAddress.Text.ToString().Replace("'", "''");
				txtRemark.Text = txtRemark.Text.ToString().Replace("'", "''");
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
				string cmdText3 = "update SocCommittee set C_MemberName = '" + txtName.Text + "', C_MemberDesignation = '" + txtDesign.Text + "', C_FlatNo = '" + txtFlatNo.Text + "', C_ContactNo = '" + txtContactNo.Text + "', C_EmailId = '" + txtEmailId.Text + "', C_Period = '" + txtPeriod.Text + "', C_Address ='" + txtAddress.Text + "', C_Remark ='" + txtRemark.Text + "' where ID =" + Conversions.ToString(Conversion.Val(txtNo.Text.Trim())) + "";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection3.Close();
			}
		}
		Close();
	}

	private void frmCommitteeDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmCommitteeDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		if ((Operators.CompareString(btnSave.Text, "&Update", false) == 0) | (Operators.CompareString(btnSave.Text, "&Delete", false) == 0))
		{
			txtNo.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[0].Value);
			txtName.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[1].Value);
			txtDesign.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[2].Value);
			txtFlatNo.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[3].Value);
			txtContactNo.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[4].Value);
			txtEmailId.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[5].Value);
			txtPeriod.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[6].Value);
			txtAddress.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[7].Value);
			txtRemark.Text = Conversions.ToString(MyProject.Forms.frmCommittee.DataGridView2.CurrentRow.Cells[8].Value);
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			txtName.Enabled = false;
			txtDesign.Enabled = false;
			txtFlatNo.Enabled = false;
			txtContactNo.Enabled = false;
			txtEmailId.Enabled = false;
			txtPeriod.Enabled = false;
			txtAddress.Enabled = false;
			txtRemark.Enabled = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFlatNo.Focus();
		}
	}

	private void txtFlatNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDesign.Focus();
		}
	}

	private void txtDesign_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtContactNo.Focus();
		}
	}

	private void txtContactNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtEmailId.Focus();
		}
	}

	private void txtEmailId_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPeriod.Focus();
		}
	}

	private void txtPeriod_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAddress.Focus();
		}
	}

	private void txtRemark_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}

	private void txtAddress_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemark.Focus();
		}
	}
}
