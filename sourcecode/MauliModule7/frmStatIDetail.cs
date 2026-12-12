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
public class frmStatIDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("lblMname")]
	private Label _lblMname;

	[AccessedThroughProperty("lblMno")]
	private Label _lblMno;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtremark")]
	private TextBox _txtremark;

	[AccessedThroughProperty("txtCReason")]
	private TextBox _txtCReason;

	[AccessedThroughProperty("txtDOC")]
	private TextBox _txtDOC;

	[AccessedThroughProperty("txtAge")]
	private TextBox _txtAge;

	[AccessedThroughProperty("TxtOCCUPATION")]
	private TextBox _TxtOCCUPATION;

	[AccessedThroughProperty("txtDTENTPAY")]
	private TextBox _txtDTENTPAY;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("txtDOA")]
	private TextBox _txtDOA;

	[AccessedThroughProperty("txtIsrno")]
	private TextBox _txtIsrno;

	[AccessedThroughProperty("txtMemId")]
	private TextBox _txtMemId;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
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

	internal virtual TextBox txtremark
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtremark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtremark_KeyDown;
			if (_txtremark != null)
			{
				_txtremark.KeyDown -= value2;
			}
			_txtremark = value;
			if (_txtremark != null)
			{
				_txtremark.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtCReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCReason_KeyDown;
			if (_txtCReason != null)
			{
				_txtCReason.KeyDown -= value2;
			}
			_txtCReason = value;
			if (_txtCReason != null)
			{
				_txtCReason.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDOC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDOC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDOC_KeyDown;
			if (_txtDOC != null)
			{
				_txtDOC.KeyDown -= value2;
			}
			_txtDOC = value;
			if (_txtDOC != null)
			{
				_txtDOC.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtAge
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAge;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAge_KeyDown;
			if (_txtAge != null)
			{
				_txtAge.KeyDown -= value2;
			}
			_txtAge = value;
			if (_txtAge != null)
			{
				_txtAge.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox TxtOCCUPATION
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtOCCUPATION;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = TxtOCCUPATION_KeyDown;
			if (_TxtOCCUPATION != null)
			{
				_TxtOCCUPATION.KeyDown -= value2;
			}
			_TxtOCCUPATION = value;
			if (_TxtOCCUPATION != null)
			{
				_TxtOCCUPATION.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDTENTPAY
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDTENTPAY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDTENTPAY_KeyDown;
			if (_txtDTENTPAY != null)
			{
				_txtDTENTPAY.KeyDown -= value2;
			}
			_txtDTENTPAY = value;
			if (_txtDTENTPAY != null)
			{
				_txtDTENTPAY.KeyDown += value2;
			}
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

	internal virtual TextBox txtDOA
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDOA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDOA_KeyDown;
			if (_txtDOA != null)
			{
				_txtDOA.KeyDown -= value2;
			}
			_txtDOA = value;
			if (_txtDOA != null)
			{
				_txtDOA.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtIsrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIsrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIsrno_KeyDown;
			if (_txtIsrno != null)
			{
				_txtIsrno.KeyDown -= value2;
			}
			_txtIsrno = value;
			if (_txtIsrno != null)
			{
				_txtIsrno.KeyDown += value2;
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
			KeyEventHandler value2 = txtMemId_KeyDown;
			if (_txtMemId != null)
			{
				_txtMemId.KeyDown -= value2;
			}
			_txtMemId = value;
			if (_txtMemId != null)
			{
				_txtMemId.KeyDown += value2;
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
	public frmStatIDetail()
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatIDetail));
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.lblMname = new System.Windows.Forms.Label();
		this.lblMno = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtremark = new System.Windows.Forms.TextBox();
		this.txtCReason = new System.Windows.Forms.TextBox();
		this.txtDOC = new System.Windows.Forms.TextBox();
		this.txtAge = new System.Windows.Forms.TextBox();
		this.TxtOCCUPATION = new System.Windows.Forms.TextBox();
		this.txtDTENTPAY = new System.Windows.Forms.TextBox();
		this.lblId = new System.Windows.Forms.Label();
		this.txtDOA = new System.Windows.Forms.TextBox();
		this.txtIsrno = new System.Windows.Forms.TextBox();
		this.txtMemId = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnCancel;
		System.Drawing.Point location = new System.Drawing.Point(296, 492);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnCancel.TabIndex = 157;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(191, 492);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 156;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.lblMname.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMname;
		location = new System.Drawing.Point(207, 109);
		label.Location = location;
		this.lblMname.Name = "lblMname";
		System.Windows.Forms.Label label2 = this.lblMname;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblMname.TabIndex = 155;
		this.lblMname.Text = "Label8";
		this.lblMno.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMno;
		location = new System.Drawing.Point(207, 89);
		label3.Location = location;
		this.lblMno.Name = "lblMno";
		System.Windows.Forms.Label label4 = this.lblMno;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblMno.TabIndex = 154;
		this.lblMno.Text = "Label8";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(83, 441);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(49, 13);
		label6.Size = size;
		this.Label9.TabIndex = 153;
		this.Label9.Text = "Remarks";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(83, 397);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(108, 13);
		label8.Size = size;
		this.Label5.TabIndex = 152;
		this.Label5.Text = "Reason for Cessation";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(83, 353);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(91, 13);
		label10.Size = size;
		this.Label6.TabIndex = 151;
		this.Label6.Text = "Date of Cessation";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(83, 309);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(26, 13);
		label12.Size = size;
		this.Label7.TabIndex = 150;
		this.Label7.Text = "Age";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(83, 265);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(62, 13);
		label14.Size = size;
		this.Label8.TabIndex = 149;
		this.Label8.Text = "Occupation";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(83, 221);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(121, 13);
		label16.Size = size;
		this.Label4.TabIndex = 148;
		this.Label4.Text = "Entrance Fee Paid Date";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(83, 177);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(92, 13);
		label18.Size = size;
		this.Label3.TabIndex = 147;
		this.Label3.Text = "Date of Admission";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(83, 133);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(46, 13);
		label20.Size = size;
		this.Label2.TabIndex = 146;
		this.Label2.Text = "I Sr. No.";
		System.Windows.Forms.TextBox textBox = this.txtremark;
		location = new System.Drawing.Point(206, 438);
		textBox.Location = location;
		this.txtremark.Name = "txtremark";
		System.Windows.Forms.TextBox textBox2 = this.txtremark;
		size = new System.Drawing.Size(303, 20);
		textBox2.Size = size;
		this.txtremark.TabIndex = 145;
		System.Windows.Forms.TextBox textBox3 = this.txtCReason;
		location = new System.Drawing.Point(206, 394);
		textBox3.Location = location;
		this.txtCReason.Name = "txtCReason";
		System.Windows.Forms.TextBox textBox4 = this.txtCReason;
		size = new System.Drawing.Size(303, 20);
		textBox4.Size = size;
		this.txtCReason.TabIndex = 144;
		System.Windows.Forms.TextBox textBox5 = this.txtDOC;
		location = new System.Drawing.Point(206, 350);
		textBox5.Location = location;
		this.txtDOC.Name = "txtDOC";
		System.Windows.Forms.TextBox textBox6 = this.txtDOC;
		size = new System.Drawing.Size(303, 20);
		textBox6.Size = size;
		this.txtDOC.TabIndex = 143;
		System.Windows.Forms.TextBox textBox7 = this.txtAge;
		location = new System.Drawing.Point(206, 306);
		textBox7.Location = location;
		this.txtAge.Name = "txtAge";
		System.Windows.Forms.TextBox textBox8 = this.txtAge;
		size = new System.Drawing.Size(303, 20);
		textBox8.Size = size;
		this.txtAge.TabIndex = 142;
		System.Windows.Forms.TextBox txtOCCUPATION = this.TxtOCCUPATION;
		location = new System.Drawing.Point(206, 262);
		txtOCCUPATION.Location = location;
		this.TxtOCCUPATION.Name = "TxtOCCUPATION";
		System.Windows.Forms.TextBox txtOCCUPATION2 = this.TxtOCCUPATION;
		size = new System.Drawing.Size(303, 20);
		txtOCCUPATION2.Size = size;
		this.TxtOCCUPATION.TabIndex = 141;
		System.Windows.Forms.TextBox textBox9 = this.txtDTENTPAY;
		location = new System.Drawing.Point(206, 218);
		textBox9.Location = location;
		this.txtDTENTPAY.Name = "txtDTENTPAY";
		System.Windows.Forms.TextBox textBox10 = this.txtDTENTPAY;
		size = new System.Drawing.Size(303, 20);
		textBox10.Size = size;
		this.txtDTENTPAY.TabIndex = 140;
		this.lblId.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblId;
		location = new System.Drawing.Point(299, 41);
		label21.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label22 = this.lblId;
		size = new System.Drawing.Size(39, 13);
		label22.Size = size;
		this.lblId.TabIndex = 139;
		this.lblId.Text = "Label8";
		System.Windows.Forms.TextBox textBox11 = this.txtDOA;
		location = new System.Drawing.Point(206, 174);
		textBox11.Location = location;
		this.txtDOA.Name = "txtDOA";
		System.Windows.Forms.TextBox textBox12 = this.txtDOA;
		size = new System.Drawing.Size(303, 20);
		textBox12.Size = size;
		this.txtDOA.TabIndex = 138;
		System.Windows.Forms.TextBox textBox13 = this.txtIsrno;
		location = new System.Drawing.Point(206, 130);
		textBox13.Location = location;
		this.txtIsrno.Name = "txtIsrno";
		System.Windows.Forms.TextBox textBox14 = this.txtIsrno;
		size = new System.Drawing.Size(303, 20);
		textBox14.Size = size;
		this.txtIsrno.TabIndex = 137;
		System.Windows.Forms.TextBox textBox15 = this.txtMemId;
		location = new System.Drawing.Point(206, 86);
		textBox15.Location = location;
		this.txtMemId.Name = "txtMemId";
		System.Windows.Forms.TextBox textBox16 = this.txtMemId;
		size = new System.Drawing.Size(303, 20);
		textBox16.Size = size;
		this.txtMemId.TabIndex = 136;
		this.txtMemId.TabStop = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label1;
		location = new System.Drawing.Point(83, 89);
		label23.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label24 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label24.Size = size;
		this.Label1.TabIndex = 135;
		this.Label1.Text = "Mem No.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.lblMname);
		this.Controls.Add(this.lblMno);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtremark);
		this.Controls.Add(this.txtCReason);
		this.Controls.Add(this.txtDOC);
		this.Controls.Add(this.txtAge);
		this.Controls.Add(this.TxtOCCUPATION);
		this.Controls.Add(this.txtDTENTPAY);
		this.Controls.Add(this.lblId);
		this.Controls.Add(this.txtDOA);
		this.Controls.Add(this.txtIsrno);
		this.Controls.Add(this.txtMemId);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatIDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatIDetail";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtIsrno.Text) & (Operators.CompareString(txtIsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtIsrno.Focus();
			return;
		}
		txtDTENTPAY.Text = txtDTENTPAY.Text.ToString().Replace("'", "''");
		txtDOA.Text = txtDOA.Text.ToString().Replace("'", "''");
		TxtOCCUPATION.Text = TxtOCCUPATION.Text.ToString().Replace("'", "''");
		txtAge.Text = txtAge.Text.ToString().Replace("'", "''");
		txtDOC.Text = txtDOC.Text.ToString().Replace("'", "''");
		txtCReason.Text = txtCReason.Text.ToString().Replace("'", "''");
		txtremark.Text = txtremark.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		oleDbConnection.Open();
		string cmdText = "update IReg set Isrno ='" + Conversions.ToString(Conversion.Val(txtIsrno.Text.Trim())) + "' ,DTENTPAY ='" + txtDTENTPAY.Text.Trim() + "' ,ENTAMT ='" + txtDOA.Text.Trim() + "' ,OCCUPATION ='" + TxtOCCUPATION.Text.Trim() + "' ,Age ='" + txtAge.Text.Trim() + "' ,DOC ='" + txtDOC.Text.Trim() + "' ,CReason ='" + txtCReason.Text.Trim() + "' ,remark ='" + txtremark.Text.Trim() + "'  where Id =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbCommand.ExecuteNonQuery();
		Interaction.MsgBox((object)"Updated Successful", (MsgBoxStyle)0, (object)null);
		oleDbConnection.Close();
		Close();
	}

	private void txtIsrno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDOA.Focus();
		}
	}

	private void txtDOA_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDTENTPAY.Focus();
		}
	}

	private void txtDTENTPAY_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			TxtOCCUPATION.Focus();
		}
	}

	private void TxtOCCUPATION_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAge.Focus();
		}
	}

	private void txtAge_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDOC.Focus();
		}
	}

	private void txtDOC_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCReason.Focus();
		}
	}

	private void txtCReason_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtremark.Focus();
		}
	}

	private void txtremark_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}

	private void txtMemId_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIsrno.Focus();
		}
	}
}
