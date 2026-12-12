using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public sealed class SplashScreen1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblSrno")]
	private Label _lblSrno;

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

	internal virtual Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer1_Tick;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= value2;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += value2;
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

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual Label lblSrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSrno = value;
		}
	}

	[DebuggerNonUserCode]
	public SplashScreen1()
	{
		base.Load += SplashScreen1_Load;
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
		this.components = new System.ComponentModel.Container();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblSrno = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label1.Font = new System.Drawing.Font("Times New Roman", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(182, 11);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(232, 26);
		label2.Size = size;
		this.Label1.TabIndex = 65;
		this.Label1.Text = "MAULI SOFTWARE";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label2.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(3, 0);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(140, 13);
		label4.Size = size;
		this.Label2.TabIndex = 66;
		this.Label2.Text = "Developed && Marketed by";
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(19, 439);
		progressBar.Location = location;
		this.pb1.MarqueeAnimationSpeed = 1;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(560, 24);
		progressBar2.Size = size;
		this.pb1.TabIndex = 69;
		this.Timer1.Interval = 25;
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		this.Label4.Font = new System.Drawing.Font("Times New Roman", 27.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(57, 265);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(481, 42);
		label6.Size = size;
		this.Label4.TabIndex = 70;
		this.Label4.Text = "For Society Account Software";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label3.Font = new System.Drawing.Font("Times New Roman", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(102, 9);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(392, 24);
		label8.Size = size;
		this.Label3.TabIndex = 71;
		this.Label3.Text = "MAULI SOFTWARE && ACCOUNTS LLP";
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label5.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(28, 36);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(530, 15);
		label10.Size = size;
		this.Label5.TabIndex = 72;
		this.Label5.Text = "379/D-43(Part-2), Sugam Co-op. Hsg. Soc. Ltd, Sector-3, Charkop, Kandiwali (W), Mumbai - 400 067.";
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label6.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(109, 520);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(348, 15);
		label12.Size = size;
		this.Label6.TabIndex = 73;
		this.Label6.Text = "9869045370 / 9969507742 Email ID : maulisoftware07@gmail.com";
		this.Panel1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel1.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 63);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(598, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 74;
		this.Panel2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel2.Controls.Add(this.Label3);
		this.Panel2.Controls.Add(this.Label2);
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(0, 469);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(598, 79);
		panel4.Size = size;
		this.Panel2.TabIndex = 75;
		this.lblSrno.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblSrno;
		location = new System.Drawing.Point(11, 9);
		label13.Location = location;
		this.lblSrno.Name = "lblSrno";
		System.Windows.Forms.Label label14 = this.lblSrno;
		size = new System.Drawing.Size(39, 13);
		label14.Size = size;
		this.lblSrno.TabIndex = 76;
		this.lblSrno.Text = "Label2";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(598, 598);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.lblSrno);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "SplashScreen1";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void SplashScreen1_Load(object sender, EventArgs e)
	{
		lblSrno.Text = Constant.SoftSrno.Trim();
		pb1.Value = 0;
		Timer1.Enabled = true;
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		pb1.Value = checked(pb1.Value + 1);
		if (pb1.Value >= 100)
		{
			Timer1.Enabled = false;
		}
		if (pb1.Value == pb1.Maximum)
		{
			pb1.Visible = false;
			Close();
		}
	}
}
