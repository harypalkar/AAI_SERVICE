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
public class frmStatINDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("txtInvSrno")]
	private TextBox _txtInvSrno;

	[AccessedThroughProperty("lblID")]
	private Label _lblID;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtIntTotal")]
	private TextBox _txtIntTotal;

	[AccessedThroughProperty("txtIntTax")]
	private TextBox _txtIntTax;

	[AccessedThroughProperty("txtIntAccrued")]
	private TextBox _txtIntAccrued;

	[AccessedThroughProperty("txtIntEarned")]
	private TextBox _txtIntEarned;

	[AccessedThroughProperty("txtIntDate")]
	private TextBox _txtIntDate;

	[AccessedThroughProperty("txtSaleTotal")]
	private TextBox _txtSaleTotal;

	[AccessedThroughProperty("txtSalePrice")]
	private TextBox _txtSalePrice;

	[AccessedThroughProperty("txtSalePart")]
	private TextBox _txtSalePart;

	[AccessedThroughProperty("txtSaleNo")]
	private TextBox _txtSaleNo;

	[AccessedThroughProperty("txtSaleDate")]
	private TextBox _txtSaleDate;

	[AccessedThroughProperty("txtPurTotal")]
	private TextBox _txtPurTotal;

	[AccessedThroughProperty("txtPurPrice")]
	private TextBox _txtPurPrice;

	[AccessedThroughProperty("txtPurPart")]
	private TextBox _txtPurPart;

	[AccessedThroughProperty("txtPurNo")]
	private TextBox _txtPurNo;

	[AccessedThroughProperty("txtPurDate")]
	private TextBox _txtPurDate;

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual TextBox txtInvSrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvSrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtInvSrno_KeyDown;
			if (_txtInvSrno != null)
			{
				_txtInvSrno.KeyDown -= value2;
			}
			_txtInvSrno = value;
			if (_txtInvSrno != null)
			{
				_txtInvSrno.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblID = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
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

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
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

	internal virtual TextBox txtIntTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIntTotal_KeyDown;
			if (_txtIntTotal != null)
			{
				_txtIntTotal.KeyDown -= value2;
			}
			_txtIntTotal = value;
			if (_txtIntTotal != null)
			{
				_txtIntTotal.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtIntTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIntTax_KeyDown;
			if (_txtIntTax != null)
			{
				_txtIntTax.KeyDown -= value2;
			}
			_txtIntTax = value;
			if (_txtIntTax != null)
			{
				_txtIntTax.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtIntAccrued
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntAccrued;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIntAccrued_KeyDown;
			if (_txtIntAccrued != null)
			{
				_txtIntAccrued.KeyDown -= value2;
			}
			_txtIntAccrued = value;
			if (_txtIntAccrued != null)
			{
				_txtIntAccrued.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtIntEarned
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntEarned;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIntEarned_KeyDown;
			if (_txtIntEarned != null)
			{
				_txtIntEarned.KeyDown -= value2;
			}
			_txtIntEarned = value;
			if (_txtIntEarned != null)
			{
				_txtIntEarned.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtIntDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIntDate_KeyDown;
			if (_txtIntDate != null)
			{
				_txtIntDate.KeyDown -= value2;
			}
			_txtIntDate = value;
			if (_txtIntDate != null)
			{
				_txtIntDate.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSaleTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaleTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSaleTotal_KeyDown;
			if (_txtSaleTotal != null)
			{
				_txtSaleTotal.KeyDown -= value2;
			}
			_txtSaleTotal = value;
			if (_txtSaleTotal != null)
			{
				_txtSaleTotal.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSalePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSalePrice_KeyDown;
			if (_txtSalePrice != null)
			{
				_txtSalePrice.KeyDown -= value2;
			}
			_txtSalePrice = value;
			if (_txtSalePrice != null)
			{
				_txtSalePrice.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSalePart
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalePart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSalePart = value;
		}
	}

	internal virtual TextBox txtSaleNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaleNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSaleNo = value;
		}
	}

	internal virtual TextBox txtSaleDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaleDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSaleDate_KeyDown;
			if (_txtSaleDate != null)
			{
				_txtSaleDate.KeyDown -= value2;
			}
			_txtSaleDate = value;
			if (_txtSaleDate != null)
			{
				_txtSaleDate.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPurTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPurTotal_KeyDown;
			if (_txtPurTotal != null)
			{
				_txtPurTotal.KeyDown -= value2;
			}
			_txtPurTotal = value;
			if (_txtPurTotal != null)
			{
				_txtPurTotal.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPurPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPurPrice_KeyDown;
			if (_txtPurPrice != null)
			{
				_txtPurPrice.KeyDown -= value2;
			}
			_txtPurPrice = value;
			if (_txtPurPrice != null)
			{
				_txtPurPrice.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPurPart
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurPart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPurPart_KeyDown;
			if (_txtPurPart != null)
			{
				_txtPurPart.KeyDown -= value2;
			}
			_txtPurPart = value;
			if (_txtPurPart != null)
			{
				_txtPurPart.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPurNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPurNo_KeyDown;
			if (_txtPurNo != null)
			{
				_txtPurNo.KeyDown -= value2;
			}
			_txtPurNo = value;
			if (_txtPurNo != null)
			{
				_txtPurNo.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPurDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPurDate_KeyDown;
			if (_txtPurDate != null)
			{
				_txtPurDate.KeyDown -= value2;
			}
			_txtPurDate = value;
			if (_txtPurDate != null)
			{
				_txtPurDate.KeyDown += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmStatINDetail()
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
		this.Label19 = new System.Windows.Forms.Label();
		this.txtInvSrno = new System.Windows.Forms.TextBox();
		this.lblID = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtIntTotal = new System.Windows.Forms.TextBox();
		this.txtIntTax = new System.Windows.Forms.TextBox();
		this.txtIntAccrued = new System.Windows.Forms.TextBox();
		this.txtIntEarned = new System.Windows.Forms.TextBox();
		this.txtIntDate = new System.Windows.Forms.TextBox();
		this.txtSaleTotal = new System.Windows.Forms.TextBox();
		this.txtSalePrice = new System.Windows.Forms.TextBox();
		this.txtSalePart = new System.Windows.Forms.TextBox();
		this.txtSaleNo = new System.Windows.Forms.TextBox();
		this.txtSaleDate = new System.Windows.Forms.TextBox();
		this.txtPurTotal = new System.Windows.Forms.TextBox();
		this.txtPurPrice = new System.Windows.Forms.TextBox();
		this.txtPurPart = new System.Windows.Forms.TextBox();
		this.txtPurNo = new System.Windows.Forms.TextBox();
		this.txtPurDate = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label = this.Label19;
		System.Drawing.Point location = new System.Drawing.Point(81, 65);
		label.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label2 = this.Label19;
		System.Drawing.Size size = new System.Drawing.Size(29, 13);
		label2.Size = size;
		this.Label19.TabIndex = 235;
		this.Label19.Text = "Srno";
		System.Windows.Forms.TextBox textBox = this.txtInvSrno;
		location = new System.Drawing.Point(165, 62);
		textBox.Location = location;
		this.txtInvSrno.Name = "txtInvSrno";
		System.Windows.Forms.TextBox textBox2 = this.txtInvSrno;
		size = new System.Drawing.Size(303, 20);
		textBox2.Size = size;
		this.txtInvSrno.TabIndex = 198;
		this.lblID.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblID;
		location = new System.Drawing.Point(62, 32);
		label3.Location = location;
		this.lblID.Name = "lblID";
		System.Windows.Forms.Label label4 = this.lblID;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.lblID.TabIndex = 234;
		this.lblID.Text = "Label19";
		this.lblID.Visible = false;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label14;
		location = new System.Drawing.Point(81, 466);
		label5.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label6 = this.Label14;
		size = new System.Drawing.Size(70, 13);
		label6.Size = size;
		this.Label14.TabIndex = 233;
		this.Label14.Text = "Total Amount";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label15;
		location = new System.Drawing.Point(81, 440);
		label7.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label8 = this.Label15;
		size = new System.Drawing.Size(63, 13);
		label8.Size = size;
		this.Label15.TabIndex = 232;
		this.Label15.Text = "Income Tax";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label16;
		location = new System.Drawing.Point(81, 414);
		label9.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label10 = this.Label16;
		size = new System.Drawing.Size(47, 13);
		label10.Size = size;
		this.Label16.TabIndex = 231;
		this.Label16.Text = "Accrued";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label17;
		location = new System.Drawing.Point(81, 388);
		label11.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label12 = this.Label17;
		size = new System.Drawing.Size(41, 13);
		label12.Size = size;
		this.Label17.TabIndex = 230;
		this.Label17.Text = "Earned";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label18;
		location = new System.Drawing.Point(81, 362);
		label13.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label14 = this.Label18;
		size = new System.Drawing.Size(30, 13);
		label14.Size = size;
		this.Label18.TabIndex = 229;
		this.Label18.Text = "Date";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label13;
		location = new System.Drawing.Point(257, 343);
		label15.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label16 = this.Label13;
		size = new System.Drawing.Size(77, 13);
		label16.Size = size;
		this.Label13.TabIndex = 228;
		this.Label13.Text = "Interest Details";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(81, 311);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		size = new System.Drawing.Size(70, 13);
		label18.Size = size;
		this.Label8.TabIndex = 227;
		this.Label8.Text = "Total Amount";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(81, 285);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(31, 13);
		label20.Size = size;
		this.Label9.TabIndex = 226;
		this.Label9.Text = "Price";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label10;
		location = new System.Drawing.Point(485, 437);
		label21.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label22 = this.Label10;
		size = new System.Drawing.Size(39, 13);
		label22.Size = size;
		this.Label10.TabIndex = 225;
		this.Label10.Text = "Details";
		this.Label10.Visible = false;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label11;
		location = new System.Drawing.Point(485, 522);
		label23.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label24 = this.Label11;
		size = new System.Drawing.Size(46, 13);
		label24.Size = size;
		this.Label11.TabIndex = 224;
		this.Label11.Text = "Quantity";
		this.Label11.Visible = false;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label12;
		location = new System.Drawing.Point(81, 259);
		label25.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label26 = this.Label12;
		size = new System.Drawing.Size(30, 13);
		label26.Size = size;
		this.Label12.TabIndex = 223;
		this.Label12.Text = "Date";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label7;
		location = new System.Drawing.Point(264, 241);
		label27.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label28 = this.Label7;
		size = new System.Drawing.Size(63, 13);
		label28.Size = size;
		this.Label7.TabIndex = 222;
		this.Label7.Text = "Sale Details";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label6;
		location = new System.Drawing.Point(81, 216);
		label29.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label30 = this.Label6;
		size = new System.Drawing.Size(70, 13);
		label30.Size = size;
		this.Label6.TabIndex = 221;
		this.Label6.Text = "Total Amount";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label5;
		location = new System.Drawing.Point(81, 190);
		label31.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label32 = this.Label5;
		size = new System.Drawing.Size(31, 13);
		label32.Size = size;
		this.Label5.TabIndex = 220;
		this.Label5.Text = "Price";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label4;
		location = new System.Drawing.Point(81, 91);
		label33.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label34 = this.Label4;
		size = new System.Drawing.Size(63, 13);
		label34.Size = size;
		this.Label4.TabIndex = 219;
		this.Label4.Text = "Deposit No.";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label3;
		location = new System.Drawing.Point(252, 145);
		label35.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label36 = this.Label3;
		size = new System.Drawing.Size(87, 13);
		label36.Size = size;
		this.Label3.TabIndex = 218;
		this.Label3.Text = "Purchase Details";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label2;
		location = new System.Drawing.Point(81, 117);
		label37.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label38 = this.Label2;
		size = new System.Drawing.Size(46, 13);
		label38.Size = size;
		this.Label2.TabIndex = 217;
		this.Label2.Text = "Quantity";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label1;
		location = new System.Drawing.Point(81, 164);
		label39.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label40 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label40.Size = size;
		this.Label1.TabIndex = 216;
		this.Label1.Text = "Date";
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(301, 500);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 215;
		this.btnExit.Text = "Cancel";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(196, 500);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 214;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtIntTotal;
		location = new System.Drawing.Point(165, 463);
		textBox3.Location = location;
		this.txtIntTotal.Name = "txtIntTotal";
		System.Windows.Forms.TextBox textBox4 = this.txtIntTotal;
		size = new System.Drawing.Size(303, 20);
		textBox4.Size = size;
		this.txtIntTotal.TabIndex = 211;
		this.txtIntTotal.Text = "0";
		System.Windows.Forms.TextBox textBox5 = this.txtIntTax;
		location = new System.Drawing.Point(165, 437);
		textBox5.Location = location;
		this.txtIntTax.Name = "txtIntTax";
		System.Windows.Forms.TextBox textBox6 = this.txtIntTax;
		size = new System.Drawing.Size(303, 20);
		textBox6.Size = size;
		this.txtIntTax.TabIndex = 210;
		this.txtIntTax.Text = "0";
		System.Windows.Forms.TextBox textBox7 = this.txtIntAccrued;
		location = new System.Drawing.Point(165, 411);
		textBox7.Location = location;
		this.txtIntAccrued.Name = "txtIntAccrued";
		System.Windows.Forms.TextBox textBox8 = this.txtIntAccrued;
		size = new System.Drawing.Size(303, 20);
		textBox8.Size = size;
		this.txtIntAccrued.TabIndex = 209;
		this.txtIntAccrued.Text = "0";
		System.Windows.Forms.TextBox textBox9 = this.txtIntEarned;
		location = new System.Drawing.Point(165, 385);
		textBox9.Location = location;
		this.txtIntEarned.Name = "txtIntEarned";
		System.Windows.Forms.TextBox textBox10 = this.txtIntEarned;
		size = new System.Drawing.Size(303, 20);
		textBox10.Size = size;
		this.txtIntEarned.TabIndex = 208;
		this.txtIntEarned.Text = "0";
		System.Windows.Forms.TextBox textBox11 = this.txtIntDate;
		location = new System.Drawing.Point(165, 359);
		textBox11.Location = location;
		this.txtIntDate.Name = "txtIntDate";
		System.Windows.Forms.TextBox textBox12 = this.txtIntDate;
		size = new System.Drawing.Size(303, 20);
		textBox12.Size = size;
		this.txtIntDate.TabIndex = 207;
		System.Windows.Forms.TextBox textBox13 = this.txtSaleTotal;
		location = new System.Drawing.Point(165, 308);
		textBox13.Location = location;
		this.txtSaleTotal.Name = "txtSaleTotal";
		System.Windows.Forms.TextBox textBox14 = this.txtSaleTotal;
		size = new System.Drawing.Size(303, 20);
		textBox14.Size = size;
		this.txtSaleTotal.TabIndex = 206;
		this.txtSaleTotal.Text = "0";
		System.Windows.Forms.TextBox textBox15 = this.txtSalePrice;
		location = new System.Drawing.Point(165, 282);
		textBox15.Location = location;
		this.txtSalePrice.Name = "txtSalePrice";
		System.Windows.Forms.TextBox textBox16 = this.txtSalePrice;
		size = new System.Drawing.Size(303, 20);
		textBox16.Size = size;
		this.txtSalePrice.TabIndex = 205;
		System.Windows.Forms.TextBox textBox17 = this.txtSalePart;
		location = new System.Drawing.Point(504, 388);
		textBox17.Location = location;
		this.txtSalePart.Name = "txtSalePart";
		System.Windows.Forms.TextBox textBox18 = this.txtSalePart;
		size = new System.Drawing.Size(20, 20);
		textBox18.Size = size;
		this.txtSalePart.TabIndex = 213;
		this.txtSalePart.Visible = false;
		System.Windows.Forms.TextBox textBox19 = this.txtSaleNo;
		location = new System.Drawing.Point(498, 485);
		textBox19.Location = location;
		this.txtSaleNo.Name = "txtSaleNo";
		System.Windows.Forms.TextBox textBox20 = this.txtSaleNo;
		size = new System.Drawing.Size(26, 20);
		textBox20.Size = size;
		this.txtSaleNo.TabIndex = 212;
		this.txtSaleNo.Visible = false;
		System.Windows.Forms.TextBox textBox21 = this.txtSaleDate;
		location = new System.Drawing.Point(165, 256);
		textBox21.Location = location;
		this.txtSaleDate.Name = "txtSaleDate";
		System.Windows.Forms.TextBox textBox22 = this.txtSaleDate;
		size = new System.Drawing.Size(303, 20);
		textBox22.Size = size;
		this.txtSaleDate.TabIndex = 204;
		System.Windows.Forms.TextBox textBox23 = this.txtPurTotal;
		location = new System.Drawing.Point(165, 213);
		textBox23.Location = location;
		this.txtPurTotal.Name = "txtPurTotal";
		System.Windows.Forms.TextBox textBox24 = this.txtPurTotal;
		size = new System.Drawing.Size(303, 20);
		textBox24.Size = size;
		this.txtPurTotal.TabIndex = 203;
		this.txtPurTotal.Text = "0";
		System.Windows.Forms.TextBox textBox25 = this.txtPurPrice;
		location = new System.Drawing.Point(165, 187);
		textBox25.Location = location;
		this.txtPurPrice.Name = "txtPurPrice";
		System.Windows.Forms.TextBox textBox26 = this.txtPurPrice;
		size = new System.Drawing.Size(303, 20);
		textBox26.Size = size;
		this.txtPurPrice.TabIndex = 202;
		System.Windows.Forms.TextBox textBox27 = this.txtPurPart;
		location = new System.Drawing.Point(165, 88);
		textBox27.Location = location;
		this.txtPurPart.Name = "txtPurPart";
		System.Windows.Forms.TextBox textBox28 = this.txtPurPart;
		size = new System.Drawing.Size(303, 20);
		textBox28.Size = size;
		this.txtPurPart.TabIndex = 199;
		System.Windows.Forms.TextBox textBox29 = this.txtPurNo;
		location = new System.Drawing.Point(165, 114);
		textBox29.Location = location;
		this.txtPurNo.Name = "txtPurNo";
		System.Windows.Forms.TextBox textBox30 = this.txtPurNo;
		size = new System.Drawing.Size(303, 20);
		textBox30.Size = size;
		this.txtPurNo.TabIndex = 200;
		System.Windows.Forms.TextBox textBox31 = this.txtPurDate;
		location = new System.Drawing.Point(165, 161);
		textBox31.Location = location;
		this.txtPurDate.Name = "txtPurDate";
		System.Windows.Forms.TextBox textBox32 = this.txtPurDate;
		size = new System.Drawing.Size(303, 20);
		textBox32.Size = size;
		this.txtPurDate.TabIndex = 201;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Label19);
		this.Controls.Add(this.txtInvSrno);
		this.Controls.Add(this.lblID);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtIntTotal);
		this.Controls.Add(this.txtIntTax);
		this.Controls.Add(this.txtIntAccrued);
		this.Controls.Add(this.txtIntEarned);
		this.Controls.Add(this.txtIntDate);
		this.Controls.Add(this.txtSaleTotal);
		this.Controls.Add(this.txtSalePrice);
		this.Controls.Add(this.txtSalePart);
		this.Controls.Add(this.txtSaleNo);
		this.Controls.Add(this.txtSaleDate);
		this.Controls.Add(this.txtPurTotal);
		this.Controls.Add(this.txtPurPrice);
		this.Controls.Add(this.txtPurPart);
		this.Controls.Add(this.txtPurNo);
		this.Controls.Add(this.txtPurDate);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatINDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatINDetail";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Expected I4, but got Unknown
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtInvSrno.Text) & (Operators.CompareString(txtInvSrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtInvSrno.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtPurTotal.Text) & (Operators.CompareString(txtPurTotal.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtPurTotal.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtSaleTotal.Text) & (Operators.CompareString(txtSaleTotal.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtSaleTotal.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtIntEarned.Text) & (Operators.CompareString(txtIntEarned.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtIntEarned.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtIntAccrued.Text) & (Operators.CompareString(txtIntAccrued.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtIntAccrued.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtIntTax.Text) & (Operators.CompareString(txtIntTax.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtIntTax.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtIntTotal.Text) & (Operators.CompareString(txtIntTotal.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtIntTotal.Focus();
			return;
		}
		if (Operators.CompareString(txtInvSrno.Text, "", false) == 0)
		{
			txtInvSrno.Text = "0";
		}
		if (Operators.CompareString(txtPurTotal.Text, "", false) == 0)
		{
			txtPurTotal.Text = "0";
		}
		if (Operators.CompareString(txtSaleTotal.Text, "", false) == 0)
		{
			txtSaleTotal.Text = "0";
		}
		if (Operators.CompareString(txtIntEarned.Text, "", false) == 0)
		{
			txtIntEarned.Text = "0";
		}
		if (Operators.CompareString(txtIntAccrued.Text, "", false) == 0)
		{
			txtIntAccrued.Text = "0";
		}
		if (Operators.CompareString(txtIntTax.Text, "", false) == 0)
		{
			txtIntTax.Text = "0";
		}
		if (Operators.CompareString(txtIntTotal.Text, "", false) == 0)
		{
			txtIntTotal.Text = "0";
		}
		txtPurDate.Text = txtPurDate.Text.ToString().Replace("'", "''");
		txtPurNo.Text = txtPurNo.Text.ToString().Replace("'", "''");
		txtPurPart.Text = txtPurPart.Text.ToString().Replace("'", "''");
		txtPurPrice.Text = txtPurPrice.Text.ToString().Replace("'", "''");
		txtSaleDate.Text = txtSaleDate.Text.ToString().Replace("'", "''");
		txtSaleNo.Text = txtSaleNo.Text.ToString().Replace("'", "''");
		txtSalePart.Text = txtSalePart.Text.ToString().Replace("'", "''");
		txtSalePrice.Text = txtSalePrice.Text.ToString().Replace("'", "''");
		txtIntDate.Text = txtIntDate.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		oleDbConnection.Open();
		string cmdText = default(string);
		string text = default(string);
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			cmdText = "Insert Into InvReg (InvSrno, PurDate, PurNo, PurPart, PurPrice, PurTotal, SaleDate, SaleNo, SalePart, SalePrice, SaleTotal, IntDate, IntEarned, IntAccrued, IntTax, IntTotal ) values ('" + Conversions.ToString(Conversion.Val(txtInvSrno.Text.Trim())) + "','" + txtPurDate.Text.Trim() + "','" + txtPurNo.Text.Trim() + "','" + txtPurPart.Text.Trim() + "','" + txtPurPrice.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtPurTotal.Text.Trim())) + "','" + txtSaleDate.Text.Trim() + "','" + txtSaleNo.Text.Trim() + "','" + txtSalePart.Text.Trim() + "','" + txtSalePrice.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtSaleTotal.Text.Trim())) + "','" + txtIntDate.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtIntEarned.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtIntAccrued.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtIntTax.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtIntTotal.Text.Trim())) + "')";
			text = "Add Successful";
		}
		if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
		{
			cmdText = "update InvReg set InvSrno ='" + Conversions.ToString(Conversion.Val(txtInvSrno.Text.Trim())) + "' ,PurDate ='" + txtPurDate.Text.Trim() + "' ,PurNo ='" + txtPurNo.Text.Trim() + "',PurPart ='" + txtPurPart.Text.Trim() + "',PurPrice ='" + txtPurPrice.Text.Trim() + "',PurTotal ='" + Conversions.ToString(Conversion.Val(txtPurTotal.Text.Trim())) + "',SaleDate ='" + txtSaleDate.Text.Trim() + "',SaleNo ='" + txtSaleNo.Text.Trim() + "',SalePart ='" + txtSalePart.Text.Trim() + "',SalePrice ='" + txtSalePrice.Text.Trim() + "',SaleTotal ='" + Conversions.ToString(Conversion.Val(txtSaleTotal.Text.Trim())) + "',IntDate ='" + txtIntDate.Text.Trim() + "',IntEarned ='" + txtIntEarned.Text.Trim() + "',IntAccrued ='" + txtIntAccrued.Text.Trim() + "',IntTax ='" + txtIntTax.Text.Trim() + "',IntTotal ='" + Conversions.ToString(Conversion.Val(txtIntTotal.Text.Trim())) + "'   where Id =" + Conversions.ToString(Conversion.Val(lblID.Text.Trim())) + "";
			text = "Update Successful";
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)("Are you Sure you want to Delete Investment Entry " + txtInvSrno.Text), (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
			if (dialogResult == DialogResult.Yes)
			{
				cmdText = "Delete From InvReg where Id =" + Conversions.ToString(Conversion.Val(lblID.Text.Trim())) + "";
				text = "delete Successful";
			}
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		if (Operators.CompareString(text, "", false) != 0)
		{
			oleDbCommand.ExecuteNonQuery();
			Interaction.MsgBox((object)text, (MsgBoxStyle)0, (object)null);
		}
		oleDbConnection.Close();
		Close();
	}

	private void txtInvSrno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPurPart.Focus();
		}
	}

	private void txtPurPart_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPurNo.Focus();
		}
	}

	private void txtPurNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPurDate.Focus();
		}
	}

	private void txtPurDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPurPrice.Focus();
		}
	}

	private void txtPurPrice_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPurTotal.Focus();
		}
	}

	private void txtPurTotal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSaleDate.Focus();
		}
	}

	private void txtSaleDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSalePrice.Focus();
		}
	}

	private void txtSalePrice_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSaleTotal.Focus();
		}
	}

	private void txtSaleTotal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntDate.Focus();
		}
	}

	private void txtIntDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntEarned.Focus();
		}
	}

	private void txtIntEarned_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntAccrued.Focus();
		}
	}

	private void txtIntAccrued_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntTax.Focus();
		}
	}

	private void txtIntTax_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntTotal.Focus();
		}
	}

	private void txtIntTotal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
