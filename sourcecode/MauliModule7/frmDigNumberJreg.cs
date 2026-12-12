using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmDigNumberJreg : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("Rb1")]
	private RadioButton _Rb1;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtNoFrom")]
	private TextBox _txtNoFrom;

	[AccessedThroughProperty("txtNoTo")]
	private TextBox _txtNoTo;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb4")]
	private RadioButton _rb4;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("grpPaperSize")]
	private GroupBox _grpPaperSize;

	[AccessedThroughProperty("rb6")]
	private RadioButton _rb6;

	[AccessedThroughProperty("rb5")]
	private RadioButton _rb5;

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual RadioButton rb2
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb2_Click;
			if (_rb2 != null)
			{
				_rb2.Click -= value2;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.Click += value2;
			}
		}
	}

	internal virtual RadioButton Rb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Rb1_Click;
			if (_Rb1 != null)
			{
				_Rb1.Click -= value2;
			}
			_Rb1 = value;
			if (_Rb1 != null)
			{
				_Rb1.Click += value2;
			}
		}
	}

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

	internal virtual TextBox txtNoFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNoFrom = value;
		}
	}

	internal virtual TextBox txtNoTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNoTo = value;
		}
	}

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual RadioButton rb4
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb4 = value;
		}
	}

	internal virtual RadioButton rb3
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb3 = value;
		}
	}

	internal virtual GroupBox grpPaperSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPaperSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPaperSize = value;
		}
	}

	internal virtual RadioButton rb6
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb6 = value;
		}
	}

	internal virtual RadioButton rb5
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rb5 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDigNumberJreg()
	{
		base.Load += frmDigNumberJreg_Load;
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.Rb1 = new System.Windows.Forms.RadioButton();
		this.btnOk = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtNoFrom = new System.Windows.Forms.TextBox();
		this.txtNoTo = new System.Windows.Forms.TextBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb4 = new System.Windows.Forms.RadioButton();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.grpPaperSize = new System.Windows.Forms.GroupBox();
		this.rb6 = new System.Windows.Forms.RadioButton();
		this.rb5 = new System.Windows.Forms.RadioButton();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpPaperSize.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox2.Controls.Add(this.rb2);
		this.GroupBox2.Controls.Add(this.Rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(66, 36);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(189, 42);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 12;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "     Number Range   ";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb2;
		location = new System.Drawing.Point(104, 15);
		radioButton.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton2 = this.rb2;
		size = new System.Drawing.Size(67, 17);
		radioButton2.Size = size;
		this.rb2.TabIndex = 1;
		this.rb2.TabStop = true;
		this.rb2.Text = "Selected";
		this.rb2.UseVisualStyleBackColor = true;
		this.Rb1.AutoSize = true;
		System.Windows.Forms.RadioButton rb = this.Rb1;
		location = new System.Drawing.Point(32, 15);
		rb.Location = location;
		this.Rb1.Name = "Rb1";
		System.Windows.Forms.RadioButton rb2 = this.Rb1;
		size = new System.Drawing.Size(36, 17);
		rb2.Size = size;
		this.Rb1.TabIndex = 0;
		this.Rb1.TabStop = true;
		this.Rb1.Text = "All";
		this.Rb1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(54, 287);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnOk.TabIndex = 13;
		this.btnOk.Text = "Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(159, 287);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnCancel.TabIndex = 14;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(95, 100);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.Label1.TabIndex = 15;
		this.Label1.Text = "From";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(95, 144);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label2.TabIndex = 16;
		this.Label2.Text = "To";
		System.Windows.Forms.TextBox textBox = this.txtNoFrom;
		location = new System.Drawing.Point(155, 97);
		textBox.Location = location;
		this.txtNoFrom.Name = "txtNoFrom";
		System.Windows.Forms.TextBox textBox2 = this.txtNoFrom;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtNoFrom.TabIndex = 17;
		this.txtNoFrom.Text = "0";
		System.Windows.Forms.TextBox textBox3 = this.txtNoTo;
		location = new System.Drawing.Point(155, 141);
		textBox3.Location = location;
		this.txtNoTo.Name = "txtNoTo";
		System.Windows.Forms.TextBox textBox4 = this.txtNoTo;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtNoTo.TabIndex = 18;
		this.txtNoTo.Text = "999999";
		this.lblStatus.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblStatus;
		location = new System.Drawing.Point(125, 327);
		label5.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label6 = this.lblStatus;
		size = new System.Drawing.Size(40, 13);
		label6.Size = size;
		this.lblStatus.TabIndex = 19;
		this.lblStatus.Text = "Cancel";
		this.GroupBox1.Controls.Add(this.rb4);
		this.GroupBox1.Controls.Add(this.rb3);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(66, 173);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(189, 42);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 13;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "     Print Address   ";
		this.rb4.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb4;
		location = new System.Drawing.Point(104, 15);
		radioButton3.Location = location;
		this.rb4.Name = "rb4";
		System.Windows.Forms.RadioButton radioButton4 = this.rb4;
		size = new System.Drawing.Size(67, 17);
		radioButton4.Size = size;
		this.rb4.TabIndex = 1;
		this.rb4.TabStop = true;
		this.rb4.Text = "Resident";
		this.rb4.UseVisualStyleBackColor = true;
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb3;
		location = new System.Drawing.Point(17, 15);
		radioButton5.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton6 = this.rb3;
		size = new System.Drawing.Size(76, 17);
		radioButton6.Size = size;
		this.rb3.TabIndex = 0;
		this.rb3.TabStop = true;
		this.rb3.Text = "Permanent";
		this.rb3.UseVisualStyleBackColor = true;
		this.grpPaperSize.Controls.Add(this.rb6);
		this.grpPaperSize.Controls.Add(this.rb5);
		System.Windows.Forms.GroupBox groupBox5 = this.grpPaperSize;
		location = new System.Drawing.Point(69, 228);
		groupBox5.Location = location;
		this.grpPaperSize.Name = "grpPaperSize";
		System.Windows.Forms.GroupBox groupBox6 = this.grpPaperSize;
		size = new System.Drawing.Size(189, 42);
		groupBox6.Size = size;
		this.grpPaperSize.TabIndex = 29;
		this.grpPaperSize.TabStop = false;
		this.grpPaperSize.Text = "     Paper Size   ";
		this.rb6.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rb6;
		location = new System.Drawing.Point(104, 15);
		radioButton7.Location = location;
		this.rb6.Name = "rb6";
		System.Windows.Forms.RadioButton radioButton8 = this.rb6;
		size = new System.Drawing.Size(51, 17);
		radioButton8.Size = size;
		this.rb6.TabIndex = 1;
		this.rb6.TabStop = true;
		this.rb6.Text = "Legal";
		this.rb6.UseVisualStyleBackColor = true;
		this.rb5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rb5;
		location = new System.Drawing.Point(17, 15);
		radioButton9.Location = location;
		this.rb5.Name = "rb5";
		System.Windows.Forms.RadioButton radioButton10 = this.rb5;
		size = new System.Drawing.Size(38, 17);
		radioButton10.Size = size;
		this.rb5.TabIndex = 0;
		this.rb5.TabStop = true;
		this.rb5.Text = "A4";
		this.rb5.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.grpPaperSize);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.lblStatus);
		this.Controls.Add(this.txtNoTo);
		this.Controls.Add(this.txtNoFrom);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.GroupBox2);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDigNumberJreg";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Number Selection";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpPaperSize.ResumeLayout(false);
		this.grpPaperSize.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmDigNumberJreg_Load(object sender, EventArgs e)
	{
		lblStatus.Text = "Cancel";
		lblStatus.Visible = false;
		Rb1.Checked = true;
		rb3.Checked = true;
		rb5.Checked = true;
		txtNoFrom.Enabled = false;
		txtNoTo.Enabled = false;
		txtNoFrom.Text = Conversions.ToString(1);
		txtNoTo.Text = Conversions.ToString(999999);
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (rb2.Checked)
		{
			if (!Versioned.IsNumeric((object)txtNoFrom.Text))
			{
				Interaction.MsgBox((object)"Voucher No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
				txtNoFrom.Focus();
				return;
			}
			if (!Versioned.IsNumeric((object)txtNoTo.Text))
			{
				Interaction.MsgBox((object)"Voucher No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
				txtNoTo.Focus();
				return;
			}
		}
		lblStatus.Text = "ok";
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Rb1_Click(object sender, EventArgs e)
	{
		txtNoFrom.Enabled = false;
		txtNoTo.Enabled = false;
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		txtNoFrom.Enabled = true;
		txtNoTo.Enabled = true;
	}
}
