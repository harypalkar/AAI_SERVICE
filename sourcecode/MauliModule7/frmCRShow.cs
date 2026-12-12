using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmCRShow : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("CrystalReportViewer1")]
	private CrystalReportViewer _CrystalReportViewer1;

	[AccessedThroughProperty("CReportPVReg1")]
	private CReportPVReg _CReportPVReg1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	internal virtual CrystalReportViewer CrystalReportViewer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CrystalReportViewer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CrystalReportViewer1 = value;
		}
	}

	internal virtual CReportPVReg CReportPVReg1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CReportPVReg1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CReportPVReg1 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmCRShow()
	{
		base.KeyDown += frmCRShow_KeyDown;
		base.Load += frmCRShow_Load;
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmCRShow));
		this.CrystalReportViewer1 = new CrystalReportViewer();
		this.CReportPVReg1 = new MauliModule7.CReportPVReg();
		this.Button1 = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.CrystalReportViewer1.ActiveViewIndex = -1;
		((System.Windows.Forms.UserControl)(object)this.CrystalReportViewer1).BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		((System.Windows.Forms.Control)(object)this.CrystalReportViewer1).Dock = System.Windows.Forms.DockStyle.Fill;
		CrystalReportViewer crystalReportViewer = this.CrystalReportViewer1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		((System.Windows.Forms.Control)(object)crystalReportViewer).Location = location;
		((System.Windows.Forms.Control)(object)this.CrystalReportViewer1).Name = "CrystalReportViewer1";
		this.CrystalReportViewer1.SelectionFormula = "";
		this.CrystalReportViewer1.ShowGroupTreeButton = false;
		this.CrystalReportViewer1.ShowRefreshButton = false;
		CrystalReportViewer crystalReportViewer2 = this.CrystalReportViewer1;
		System.Drawing.Size size = new System.Drawing.Size(506, 445);
		((System.Windows.Forms.Control)(object)crystalReportViewer2).Size = size;
		((System.Windows.Forms.Control)(object)this.CrystalReportViewer1).TabIndex = 0;
		this.CrystalReportViewer1.ViewTimeSelectionFormula = "";
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(348, 177);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(19, 23);
		button2.Size = size;
		this.Button1.TabIndex = 1;
		this.Button1.TabStop = false;
		this.Button1.Text = "&C";
		this.Button1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(506, 445);
		this.ClientSize = size;
		this.Controls.Add((System.Windows.Forms.Control)(object)this.CrystalReportViewer1);
		this.Controls.Add(this.Button1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCRShow";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Report Preview";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.ResumeLayout(false);
	}

	private void frmCRShow_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmCRShow_Load(object sender, EventArgs e)
	{
		CrystalReportViewer1.DisplayGroupTree = false;
		if ((Operators.CompareString(CrystalReportViewer1.ReportSource.ToString(), "MauliModule7.CReportBillRegister14head", false) == 0) | (Operators.CompareString(CrystalReportViewer1.ReportSource.ToString(), "MauliModule7.CReportBillRegister14headWithName", false) == 0) | (Operators.CompareString(CrystalReportViewer1.ReportSource.ToString(), "MauliModule7.CReportBillRegister21headWithName", false) == 0) | (Operators.CompareString(CrystalReportViewer1.ReportSource.ToString(), "MauliModule7.CReportBillRegister", false) == 0))
		{
			CrystalReportViewer1.Zoom(100);
		}
		else
		{
			CrystalReportViewer1.Zoom(1);
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}
}
