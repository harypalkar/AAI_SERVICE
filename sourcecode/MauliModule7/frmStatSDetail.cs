using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
public class frmStatSDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtSdot")]
	private TextBox _txtSdot;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblFlatNo")]
	private Label _lblFlatNo;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("lblMname")]
	private Label _lblMname;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtspart")]
	private TextBox _txtspart;

	[AccessedThroughProperty("txtsrnotrf")]
	private TextBox _txtsrnotrf;

	[AccessedThroughProperty("txtsamountbal")]
	private TextBox _txtsamountbal;

	[AccessedThroughProperty("txtSharetrf")]
	private TextBox _txtSharetrf;

	[AccessedThroughProperty("txtSamount")]
	private TextBox _txtSamount;

	[AccessedThroughProperty("txtSdop")]
	private TextBox _txtSdop;

	[AccessedThroughProperty("txtshareto")]
	private TextBox _txtshareto;

	[AccessedThroughProperty("txtSharefrom")]
	private TextBox _txtSharefrom;

	[AccessedThroughProperty("txtSDOI")]
	private TextBox _txtSDOI;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("txtScertno")]
	private TextBox _txtScertno;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtSsrno")]
	private TextBox _txtSsrno;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtMemId")]
	private TextBox _txtMemId;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtnMemId")]
	private TextBox _txtnMemId;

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

	internal virtual TextBox txtSdot
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSdot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSdot_KeyDown;
			if (_txtSdot != null)
			{
				_txtSdot.KeyDown -= value2;
			}
			_txtSdot = value;
			if (_txtSdot != null)
			{
				_txtSdot.KeyDown += value2;
			}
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

	internal virtual Label lblFlatNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFlatNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFlatNo = value;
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

	internal virtual Button btnList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnList_Click;
			if (_btnList != null)
			{
				_btnList.Click -= value2;
			}
			_btnList = value;
			if (_btnList != null)
			{
				_btnList.Click += value2;
			}
		}
	}

	internal virtual DataGridView DataGridView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView1 = value;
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

	internal virtual TextBox txtspart
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtspart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtspart_KeyDown;
			if (_txtspart != null)
			{
				_txtspart.KeyDown -= value2;
			}
			_txtspart = value;
			if (_txtspart != null)
			{
				_txtspart.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtsrnotrf
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtsrnotrf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtsrnotrf_KeyDown;
			if (_txtsrnotrf != null)
			{
				_txtsrnotrf.KeyDown -= value2;
			}
			_txtsrnotrf = value;
			if (_txtsrnotrf != null)
			{
				_txtsrnotrf.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtsamountbal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtsamountbal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtsamountbal_KeyDown;
			if (_txtsamountbal != null)
			{
				_txtsamountbal.KeyDown -= value2;
			}
			_txtsamountbal = value;
			if (_txtsamountbal != null)
			{
				_txtsamountbal.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSharetrf
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSharetrf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSharetrf_KeyDown;
			if (_txtSharetrf != null)
			{
				_txtSharetrf.KeyDown -= value2;
			}
			_txtSharetrf = value;
			if (_txtSharetrf != null)
			{
				_txtSharetrf.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSamount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSamount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSamount_KeyDown;
			if (_txtSamount != null)
			{
				_txtSamount.KeyDown -= value2;
			}
			_txtSamount = value;
			if (_txtSamount != null)
			{
				_txtSamount.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSdop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSdop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSdop_KeyDown;
			if (_txtSdop != null)
			{
				_txtSdop.KeyDown -= value2;
			}
			_txtSdop = value;
			if (_txtSdop != null)
			{
				_txtSdop.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtshareto
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtshareto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtshareto_KeyDown;
			if (_txtshareto != null)
			{
				_txtshareto.KeyDown -= value2;
			}
			_txtshareto = value;
			if (_txtshareto != null)
			{
				_txtshareto.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSharefrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSharefrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSharefrom_KeyDown;
			if (_txtSharefrom != null)
			{
				_txtSharefrom.KeyDown -= value2;
			}
			_txtSharefrom = value;
			if (_txtSharefrom != null)
			{
				_txtSharefrom.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSDOI
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSDOI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSDOI_KeyDown;
			if (_txtSDOI != null)
			{
				_txtSDOI.KeyDown -= value2;
			}
			_txtSDOI = value;
			if (_txtSDOI != null)
			{
				_txtSDOI.KeyDown += value2;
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

	internal virtual TextBox txtScertno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtScertno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtScertno_KeyDown;
			if (_txtScertno != null)
			{
				_txtScertno.KeyDown -= value2;
			}
			_txtScertno = value;
			if (_txtScertno != null)
			{
				_txtScertno.KeyDown += value2;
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

	internal virtual TextBox txtSsrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSsrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSsrno_KeyDown;
			if (_txtSsrno != null)
			{
				_txtSsrno.KeyDown -= value2;
			}
			_txtSsrno = value;
			if (_txtSsrno != null)
			{
				_txtSsrno.KeyDown += value2;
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

	internal virtual TextBox txtnMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtnMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtnMemId_KeyDown;
			if (_txtnMemId != null)
			{
				_txtnMemId.KeyDown -= value2;
			}
			_txtnMemId = value;
			if (_txtnMemId != null)
			{
				_txtnMemId.KeyDown += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmStatSDetail()
	{
		base.Load += frmStatSDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatSDetail));
		this.Label15 = new System.Windows.Forms.Label();
		this.txtSdot = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblFlatNo = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.lblMname = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.btnList = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtspart = new System.Windows.Forms.TextBox();
		this.txtsrnotrf = new System.Windows.Forms.TextBox();
		this.txtsamountbal = new System.Windows.Forms.TextBox();
		this.txtSharetrf = new System.Windows.Forms.TextBox();
		this.txtSamount = new System.Windows.Forms.TextBox();
		this.txtSdop = new System.Windows.Forms.TextBox();
		this.txtshareto = new System.Windows.Forms.TextBox();
		this.txtSharefrom = new System.Windows.Forms.TextBox();
		this.txtSDOI = new System.Windows.Forms.TextBox();
		this.lblId = new System.Windows.Forms.Label();
		this.txtScertno = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtSsrno = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMemId = new System.Windows.Forms.TextBox();
		this.btnSave = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtnMemId = new System.Windows.Forms.TextBox();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label = this.Label15;
		System.Drawing.Point location = new System.Drawing.Point(88, 407);
		label.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label2 = this.Label15;
		System.Drawing.Size size = new System.Drawing.Size(90, 13);
		label2.Size = size;
		this.Label15.TabIndex = 210;
		this.Label15.Text = "date of Share Trf.";
		System.Windows.Forms.TextBox textBox = this.txtSdot;
		location = new System.Drawing.Point(197, 402);
		textBox.Location = location;
		this.txtSdot.Name = "txtSdot";
		System.Windows.Forms.TextBox textBox2 = this.txtSdot;
		size = new System.Drawing.Size(303, 20);
		textBox2.Size = size;
		this.txtSdot.TabIndex = 188;
		this.GroupBox1.Controls.Add(this.lblFlatNo);
		this.GroupBox1.Controls.Add(this.Label14);
		this.GroupBox1.Controls.Add(this.lblMname);
		this.GroupBox1.Controls.Add(this.Label13);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(197, 96);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(303, 39);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 209;
		this.GroupBox1.TabStop = false;
		this.lblFlatNo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblFlatNo;
		location = new System.Drawing.Point(6, 16);
		label3.Location = location;
		this.lblFlatNo.Name = "lblFlatNo";
		System.Windows.Forms.Label label4 = this.lblFlatNo;
		size = new System.Drawing.Size(10, 13);
		label4.Size = size;
		this.lblFlatNo.TabIndex = 172;
		this.lblFlatNo.Text = "-";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label14;
		location = new System.Drawing.Point(77, 2);
		label5.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label6 = this.Label14;
		size = new System.Drawing.Size(35, 13);
		label6.Size = size;
		this.Label14.TabIndex = 174;
		this.Label14.Text = "Name";
		this.lblMname.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblMname;
		location = new System.Drawing.Point(78, 16);
		label7.Location = location;
		this.lblMname.Name = "lblMname";
		System.Windows.Forms.Label label8 = this.lblMname;
		size = new System.Drawing.Size(10, 13);
		label8.Size = size;
		this.lblMname.TabIndex = 171;
		this.lblMname.Text = "-";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label13;
		location = new System.Drawing.Point(6, 2);
		label9.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label10 = this.Label13;
		size = new System.Drawing.Size(44, 13);
		label10.Size = size;
		this.Label13.TabIndex = 173;
		this.Label13.Text = "Flat No.";
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnList;
		location = new System.Drawing.Point(482, 75);
		button.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button2 = this.btnList;
		size = new System.Drawing.Size(18, 21);
		button2.Size = size;
		this.btnList.TabIndex = 179;
		this.btnList.Text = "v";
		this.btnList.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(124, 30);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 14);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 208;
		this.DataGridView1.Visible = false;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(307, 504);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnCancel.TabIndex = 193;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(88, 312);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(86, 13);
		label12.Size = size;
		this.Label11.TabIndex = 207;
		this.Label11.Text = "Date of Payment";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label12;
		location = new System.Drawing.Point(88, 482);
		label13.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label14 = this.Label12;
		size = new System.Drawing.Size(44, 13);
		label14.Size = size;
		this.Label12.TabIndex = 206;
		this.Label12.Text = "Remark";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label10;
		location = new System.Drawing.Point(88, 427);
		label15.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label16 = this.Label10;
		size = new System.Drawing.Size(86, 13);
		label16.Size = size;
		this.Label10.TabIndex = 205;
		this.Label10.Text = "No. of Share Trf.";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label9;
		location = new System.Drawing.Point(88, 375);
		label17.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label18 = this.Label9;
		size = new System.Drawing.Size(85, 13);
		label18.Size = size;
		this.Label9.TabIndex = 204;
		this.Label9.Text = "Amount Balance";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label8;
		location = new System.Drawing.Point(88, 448);
		label19.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label20 = this.Label8;
		size = new System.Drawing.Size(74, 13);
		label20.Size = size;
		this.Label8.TabIndex = 203;
		this.Label8.Text = "Trf. Share No.";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label7;
		location = new System.Drawing.Point(88, 346);
		label21.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label22 = this.Label7;
		size = new System.Drawing.Size(43, 13);
		label22.Size = size;
		this.Label7.TabIndex = 202;
		this.Label7.Text = "Amount";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(88, 278);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(40, 13);
		label24.Size = size;
		this.Label6.TabIndex = 201;
		this.Label6.Text = "No. To";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label5;
		location = new System.Drawing.Point(88, 244);
		label25.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label26 = this.Label5;
		size = new System.Drawing.Size(50, 13);
		label26.Size = size;
		this.Label5.TabIndex = 200;
		this.Label5.Text = "No. From";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label4;
		location = new System.Drawing.Point(88, 210);
		label27.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label28 = this.Label4;
		size = new System.Drawing.Size(58, 13);
		label28.Size = size;
		this.Label4.TabIndex = 199;
		this.Label4.Text = "Issue Date";
		System.Windows.Forms.TextBox textBox3 = this.txtspart;
		location = new System.Drawing.Point(197, 479);
		textBox3.Location = location;
		this.txtspart.Name = "txtspart";
		System.Windows.Forms.TextBox textBox4 = this.txtspart;
		size = new System.Drawing.Size(303, 20);
		textBox4.Size = size;
		this.txtspart.TabIndex = 191;
		System.Windows.Forms.TextBox textBox5 = this.txtsrnotrf;
		location = new System.Drawing.Point(197, 445);
		textBox5.Location = location;
		this.txtsrnotrf.Name = "txtsrnotrf";
		System.Windows.Forms.TextBox textBox6 = this.txtsrnotrf;
		size = new System.Drawing.Size(303, 20);
		textBox6.Size = size;
		this.txtsrnotrf.TabIndex = 190;
		this.txtsrnotrf.Text = "0";
		System.Windows.Forms.TextBox textBox7 = this.txtsamountbal;
		location = new System.Drawing.Point(197, 372);
		textBox7.Location = location;
		this.txtsamountbal.Name = "txtsamountbal";
		System.Windows.Forms.TextBox textBox8 = this.txtsamountbal;
		size = new System.Drawing.Size(303, 20);
		textBox8.Size = size;
		this.txtsamountbal.TabIndex = 187;
		this.txtsamountbal.Text = "0";
		System.Windows.Forms.TextBox textBox9 = this.txtSharetrf;
		location = new System.Drawing.Point(197, 424);
		textBox9.Location = location;
		this.txtSharetrf.Name = "txtSharetrf";
		System.Windows.Forms.TextBox textBox10 = this.txtSharetrf;
		size = new System.Drawing.Size(303, 20);
		textBox10.Size = size;
		this.txtSharetrf.TabIndex = 189;
		System.Windows.Forms.TextBox textBox11 = this.txtSamount;
		location = new System.Drawing.Point(197, 343);
		textBox11.Location = location;
		this.txtSamount.Name = "txtSamount";
		System.Windows.Forms.TextBox textBox12 = this.txtSamount;
		size = new System.Drawing.Size(303, 20);
		textBox12.Size = size;
		this.txtSamount.TabIndex = 186;
		this.txtSamount.Text = "0";
		System.Windows.Forms.TextBox textBox13 = this.txtSdop;
		location = new System.Drawing.Point(197, 309);
		textBox13.Location = location;
		this.txtSdop.Name = "txtSdop";
		System.Windows.Forms.TextBox textBox14 = this.txtSdop;
		size = new System.Drawing.Size(303, 20);
		textBox14.Size = size;
		this.txtSdop.TabIndex = 185;
		System.Windows.Forms.TextBox textBox15 = this.txtshareto;
		location = new System.Drawing.Point(197, 275);
		textBox15.Location = location;
		this.txtshareto.Name = "txtshareto";
		System.Windows.Forms.TextBox textBox16 = this.txtshareto;
		size = new System.Drawing.Size(303, 20);
		textBox16.Size = size;
		this.txtshareto.TabIndex = 184;
		this.txtshareto.Text = "0";
		System.Windows.Forms.TextBox textBox17 = this.txtSharefrom;
		location = new System.Drawing.Point(197, 241);
		textBox17.Location = location;
		this.txtSharefrom.Name = "txtSharefrom";
		System.Windows.Forms.TextBox textBox18 = this.txtSharefrom;
		size = new System.Drawing.Size(303, 20);
		textBox18.Size = size;
		this.txtSharefrom.TabIndex = 183;
		this.txtSharefrom.Text = "0";
		System.Windows.Forms.TextBox textBox19 = this.txtSDOI;
		location = new System.Drawing.Point(197, 207);
		textBox19.Location = location;
		this.txtSDOI.Name = "txtSDOI";
		System.Windows.Forms.TextBox textBox20 = this.txtSDOI;
		size = new System.Drawing.Size(303, 20);
		textBox20.Size = size;
		this.txtSDOI.TabIndex = 182;
		this.lblId.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblId;
		location = new System.Drawing.Point(304, 38);
		label29.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label30 = this.lblId;
		size = new System.Drawing.Size(39, 13);
		label30.Size = size;
		this.lblId.TabIndex = 198;
		this.lblId.Text = "Label8";
		this.lblId.Visible = false;
		System.Windows.Forms.TextBox textBox21 = this.txtScertno;
		location = new System.Drawing.Point(197, 173);
		textBox21.Location = location;
		this.txtScertno.Name = "txtScertno";
		System.Windows.Forms.TextBox textBox22 = this.txtScertno;
		size = new System.Drawing.Size(303, 20);
		textBox22.Size = size;
		this.txtScertno.TabIndex = 181;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label3;
		location = new System.Drawing.Point(88, 176);
		label31.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label32 = this.Label3;
		size = new System.Drawing.Size(77, 13);
		label32.Size = size;
		this.Label3.TabIndex = 197;
		this.Label3.Text = "Share Cert.No.";
		System.Windows.Forms.TextBox textBox23 = this.txtSsrno;
		location = new System.Drawing.Point(197, 139);
		textBox23.Location = location;
		this.txtSsrno.Name = "txtSsrno";
		System.Windows.Forms.TextBox textBox24 = this.txtSsrno;
		size = new System.Drawing.Size(303, 20);
		textBox24.Size = size;
		this.txtSsrno.TabIndex = 180;
		this.txtSsrno.Text = "0";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label2;
		location = new System.Drawing.Point(88, 142);
		label33.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label34 = this.Label2;
		size = new System.Drawing.Size(68, 13);
		label34.Size = size;
		this.Label2.TabIndex = 196;
		this.Label2.Text = "Share Sr.No.";
		System.Windows.Forms.TextBox textBox25 = this.txtMemId;
		location = new System.Drawing.Point(482, 53);
		textBox25.Location = location;
		this.txtMemId.Name = "txtMemId";
		System.Windows.Forms.TextBox textBox26 = this.txtMemId;
		size = new System.Drawing.Size(22, 20);
		textBox26.Size = size;
		this.txtMemId.TabIndex = 195;
		this.txtMemId.Visible = false;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(188, 504);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnSave.TabIndex = 192;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label1;
		location = new System.Drawing.Point(88, 75);
		label35.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label36 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label36.Size = size;
		this.Label1.TabIndex = 194;
		this.Label1.Text = "Mem No.";
		this.txtnMemId.Enabled = false;
		System.Windows.Forms.TextBox textBox27 = this.txtnMemId;
		location = new System.Drawing.Point(197, 75);
		textBox27.Location = location;
		this.txtnMemId.Name = "txtnMemId";
		System.Windows.Forms.TextBox textBox28 = this.txtnMemId;
		size = new System.Drawing.Size(303, 20);
		textBox28.Size = size;
		this.txtnMemId.TabIndex = 178;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.txtSdot);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnList);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtspart);
		this.Controls.Add(this.txtsrnotrf);
		this.Controls.Add(this.txtsamountbal);
		this.Controls.Add(this.txtSharetrf);
		this.Controls.Add(this.txtSamount);
		this.Controls.Add(this.txtSdop);
		this.Controls.Add(this.txtshareto);
		this.Controls.Add(this.txtSharefrom);
		this.Controls.Add(this.txtSDOI);
		this.Controls.Add(this.lblId);
		this.Controls.Add(this.txtScertno);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.txtSsrno);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtMemId);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtnMemId);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatSDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatSDetail";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Expected I4, but got Unknown
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		string cmdText = "";
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		oleDbConnection.Open();
		if (!Versioned.IsNumeric((object)txtSsrno.Text) & (Operators.CompareString(txtSsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtSsrno.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtSharefrom.Text) & (Operators.CompareString(txtSharefrom.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtSharefrom.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtshareto.Text) & (Operators.CompareString(txtshareto.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtshareto.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtSamount.Text) & (Operators.CompareString(txtSamount.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtSamount.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtsamountbal.Text) & (Operators.CompareString(txtsamountbal.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtsamountbal.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtsrnotrf.Text) & (Operators.CompareString(txtsrnotrf.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtsrnotrf.Focus();
			return;
		}
		if (Operators.CompareString(txtMemId.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Member Name not Matched or Blank", (MsgBoxStyle)0, (object)null);
			txtnMemId.Focus();
			return;
		}
		txtScertno.Text = txtScertno.Text.ToString().Replace("'", "''");
		txtSDOI.Text = txtSDOI.Text.ToString().Replace("'", "''");
		txtSdop.Text = txtSdop.Text.ToString().Replace("'", "''");
		txtSharetrf.Text = txtSharetrf.Text.ToString().Replace("'", "''");
		txtspart.Text = txtspart.Text.ToString().Replace("'", "''");
		txtSdot.Text = txtSdot.Text.ToString().Replace("'", "''");
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			cmdText = "Insert Into SReg (Ssrno, MemId, Scertno, SDOI, Sharefrom, shareto, Sdop, Samount, Sharetrf, samountbal, srnotrf, spart, sdot ) values ('" + Conversions.ToString(Conversion.Val(txtSsrno.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtMemId.Text.Trim())) + "','" + txtScertno.Text.Trim() + "','" + txtSDOI.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtSharefrom.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtshareto.Text.Trim())) + "','" + txtSdop.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtSamount.Text.Trim())) + "','" + txtSharetrf.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtsamountbal.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtsrnotrf.Text.Trim())) + "','" + txtspart.Text.Trim() + "','" + txtSdot.Text.Trim() + "')";
			text = "Share Entry Added Successful";
		}
		if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
		{
			cmdText = "update SReg set Ssrno ='" + Conversions.ToString(Conversion.Val(txtSsrno.Text.Trim())) + "' ,MemId ='" + Conversions.ToString(Conversion.Val(txtMemId.Text.Trim())) + "' ,Scertno ='" + txtScertno.Text.Trim() + "',SDOI ='" + txtSDOI.Text.Trim() + "',Sharefrom ='" + Conversions.ToString(Conversion.Val(txtSharefrom.Text.Trim())) + "',shareto ='" + Conversions.ToString(Conversion.Val(txtshareto.Text.Trim())) + "',Sdop ='" + txtSdop.Text.Trim() + "',Samount ='" + Conversions.ToString(Conversion.Val(txtSamount.Text.Trim())) + "',Sharetrf ='" + txtSharetrf.Text.Trim() + "',samountbal ='" + Conversions.ToString(Conversion.Val(txtsamountbal.Text.Trim())) + "',srnotrf ='" + Conversions.ToString(Conversion.Val(txtsrnotrf.Text.Trim())) + "',spart ='" + txtspart.Text.Trim() + "',sdot ='" + txtSdot.Text.Trim() + "'   where Id =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			text = "Share Entry Updated Successful";
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)("Are you Sure you want to Delete Share Entry " + txtSsrno.Text), (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
			if (dialogResult == DialogResult.Yes)
			{
				cmdText = "Delete From SReg where Id =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
				text = "Share Entry deleted Successful";
			}
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		if (Operators.CompareString(text.ToString(), "", false) != 0)
		{
			oleDbCommand.ExecuteNonQuery();
			Interaction.MsgBox((object)text, (MsgBoxStyle)0, (object)null);
		}
		oleDbConnection.Close();
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmStatSDetail_Load(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select MemRegn,FlatNo,MemName,MemId from Member order by MemId asc", oleDbConnection);
		DataTable dataTable = new DataTable("Member");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 100;
		DataGridView1.Columns[2].Width = 200;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmListCall.txtComMemcode.Text = txtnMemId.Text;
		MyProject.Forms.frmListCall.lblStatus.Text = "Exit";
		MyProject.Forms.frmListCall.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmListCall.lblStatus.Text, "Select", false) == 0)
		{
			txtnMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblMname.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
		}
		MyProject.Forms.frmListCall = null;
		txtSsrno.Focus();
	}

	private void txtnMemId_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmListCall.ShowDialog();
			txtnMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblMname.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
			MyProject.Forms.frmListCall = null;
			txtSsrno.Focus();
		}
	}

	private void txtSsrno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtScertno.Focus();
		}
	}

	private void txtScertno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSDOI.Focus();
		}
	}

	private void txtSDOI_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSharefrom.Focus();
		}
	}

	private void txtSharefrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtshareto.Focus();
		}
	}

	private void txtshareto_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSdop.Focus();
		}
	}

	private void txtSdop_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSamount.Focus();
		}
	}

	private void txtSamount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtsamountbal.Focus();
		}
	}

	private void txtsamountbal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSdot.Focus();
		}
	}

	private void txtSdot_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSharetrf.Focus();
		}
	}

	private void txtSharetrf_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtsrnotrf.Focus();
		}
	}

	private void txtsrnotrf_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtspart.Focus();
		}
	}

	private void txtspart_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
