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
public class frmCloseConfirm : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("grpvisible")]
	private GroupBox _grpvisible;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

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

	internal virtual GroupBox grpvisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpvisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpvisible = value;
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

	[DebuggerNonUserCode]
	public frmCloseConfirm()
	{
		base.KeyDown += frmCloseConfirm_KeyDown;
		base.Load += frmCloseConfirm_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmCloseConfirm));
		this.Label1 = new System.Windows.Forms.Label();
		this.btnOk = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.grpvisible = new System.Windows.Forms.GroupBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.grpvisible.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(79, 36);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(98, 16);
		label2.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "Sure to Exit ?";
		this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(26, 82);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnOk.TabIndex = 1;
		this.btnOk.Text = "&Yes";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(131, 82);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 0;
		this.btnExit.Text = "&No";
		this.btnExit.UseVisualStyleBackColor = true;
		this.grpvisible.Controls.Add(this.lblStatus);
		System.Windows.Forms.GroupBox groupBox = this.grpvisible;
		location = new System.Drawing.Point(12, 12);
		groupBox.Location = location;
		this.grpvisible.Name = "grpvisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpvisible;
		size = new System.Drawing.Size(46, 40);
		groupBox2.Size = size;
		this.grpvisible.TabIndex = 6;
		this.grpvisible.TabStop = false;
		this.lblStatus.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblStatus;
		location = new System.Drawing.Point(14, 16);
		label3.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label4 = this.lblStatus;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblStatus.TabIndex = 0;
		this.lblStatus.Text = "0";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(255, 144);
		this.ClientSize = size;
		this.Controls.Add(this.grpvisible);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCloseConfirm";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "\"!!! Confirm !!!\"";
		this.grpvisible.ResumeLayout(false);
		this.grpvisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		lblStatus.Text = "0";
		Close();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		lblStatus.Text = "1";
		Close();
	}

	private void frmCloseConfirm_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			lblStatus.Text = "0";
			Close();
		}
	}

	private void frmCloseConfirm_Load(object sender, EventArgs e)
	{
		grpvisible.Visible = false;
		lblStatus.Text = "0";
		btnExit.Focus();
	}
}
