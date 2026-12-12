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
public class frmStatNDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtNId")]
	private TextBox _txtNId;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("txtAMemId")]
	private TextBox _txtAMemId;

	[AccessedThroughProperty("lblMemName")]
	private Label _lblMemName;

	[AccessedThroughProperty("lblFlatNo")]
	private Label _lblFlatNo;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtNPART")]
	private TextBox _txtNPART;

	[AccessedThroughProperty("txtNDOE")]
	private TextBox _txtNDOE;

	[AccessedThroughProperty("txtNDOC")]
	private TextBox _txtNDOC;

	[AccessedThroughProperty("txtNDOP")]
	private TextBox _txtNDOP;

	[AccessedThroughProperty("txtNage")]
	private TextBox _txtNage;

	[AccessedThroughProperty("txtNaddress")]
	private TextBox _txtNaddress;

	[AccessedThroughProperty("txtNName")]
	private TextBox _txtNName;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("txtNDOR")]
	private TextBox _txtNDOR;

	[AccessedThroughProperty("txtNsrno")]
	private TextBox _txtNsrno;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("txtMemId")]
	private TextBox _txtMemId;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	internal virtual TextBox txtNId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNId = value;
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

	internal virtual TextBox txtAMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAMemId = value;
		}
	}

	internal virtual Label lblMemName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemName = value;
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

	internal virtual TextBox txtNPART
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNPART;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNPART_KeyDown;
			if (_txtNPART != null)
			{
				_txtNPART.KeyDown -= value2;
			}
			_txtNPART = value;
			if (_txtNPART != null)
			{
				_txtNPART.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtNDOE
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNDOE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNDOE_KeyDown;
			if (_txtNDOE != null)
			{
				_txtNDOE.KeyDown -= value2;
			}
			_txtNDOE = value;
			if (_txtNDOE != null)
			{
				_txtNDOE.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtNDOC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNDOC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNDOC_KeyDown;
			if (_txtNDOC != null)
			{
				_txtNDOC.KeyDown -= value2;
			}
			_txtNDOC = value;
			if (_txtNDOC != null)
			{
				_txtNDOC.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtNDOP
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNDOP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNDOP_KeyDown;
			if (_txtNDOP != null)
			{
				_txtNDOP.KeyDown -= value2;
			}
			_txtNDOP = value;
			if (_txtNDOP != null)
			{
				_txtNDOP.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtNage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNage_KeyDown;
			if (_txtNage != null)
			{
				_txtNage.KeyDown -= value2;
			}
			_txtNage = value;
			if (_txtNage != null)
			{
				_txtNage.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtNaddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNaddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNaddress_KeyDown;
			if (_txtNaddress != null)
			{
				_txtNaddress.KeyDown -= value2;
			}
			_txtNaddress = value;
			if (_txtNaddress != null)
			{
				_txtNaddress.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtNName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNName_KeyDown;
			if (_txtNName != null)
			{
				_txtNName.KeyDown -= value2;
			}
			_txtNName = value;
			if (_txtNName != null)
			{
				_txtNName.KeyDown += value2;
			}
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDelete_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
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

	internal virtual TextBox txtNDOR
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNDOR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNDOR_KeyDown;
			if (_txtNDOR != null)
			{
				_txtNDOR.KeyDown -= value2;
			}
			_txtNDOR = value;
			if (_txtNDOR != null)
			{
				_txtNDOR.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtNsrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNsrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtNsrno_TextChanged;
			EventHandler value3 = txtNsrno_LostFocus;
			KeyEventHandler value4 = txtNsrno_KeyDown;
			if (_txtNsrno != null)
			{
				_txtNsrno.TextChanged -= value2;
				_txtNsrno.LostFocus -= value3;
				_txtNsrno.KeyDown -= value4;
			}
			_txtNsrno = value;
			if (_txtNsrno != null)
			{
				_txtNsrno.TextChanged += value2;
				_txtNsrno.LostFocus += value3;
				_txtNsrno.KeyDown += value4;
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
	public frmStatNDetail()
	{
		base.Load += frmStatNDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatNDetail));
		this.txtNId = new System.Windows.Forms.TextBox();
		this.btnList = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.txtAMemId = new System.Windows.Forms.TextBox();
		this.lblMemName = new System.Windows.Forms.Label();
		this.lblFlatNo = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtNPART = new System.Windows.Forms.TextBox();
		this.txtNDOE = new System.Windows.Forms.TextBox();
		this.txtNDOC = new System.Windows.Forms.TextBox();
		this.txtNDOP = new System.Windows.Forms.TextBox();
		this.txtNage = new System.Windows.Forms.TextBox();
		this.txtNaddress = new System.Windows.Forms.TextBox();
		this.txtNName = new System.Windows.Forms.TextBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.lblId = new System.Windows.Forms.Label();
		this.txtNDOR = new System.Windows.Forms.TextBox();
		this.txtNsrno = new System.Windows.Forms.TextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtMemId = new System.Windows.Forms.TextBox();
		this.btnSave = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txtNId;
		System.Drawing.Point location = new System.Drawing.Point(505, 74);
		textBox.Location = location;
		this.txtNId.Name = "txtNId";
		System.Windows.Forms.TextBox textBox2 = this.txtNId;
		System.Drawing.Size size = new System.Drawing.Size(21, 20);
		textBox2.Size = size;
		this.txtNId.TabIndex = 152;
		this.txtNId.Visible = false;
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnList;
		location = new System.Drawing.Point(480, 112);
		button.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button2 = this.btnList;
		size = new System.Drawing.Size(18, 22);
		button2.Size = size;
		this.btnList.TabIndex = 123;
		this.btnList.Text = "v";
		this.btnList.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(70, 30);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(95, 44);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 151;
		this.DataGridView1.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtAMemId;
		location = new System.Drawing.Point(505, 114);
		textBox3.Location = location;
		this.txtAMemId.Name = "txtAMemId";
		System.Windows.Forms.TextBox textBox4 = this.txtAMemId;
		size = new System.Drawing.Size(20, 20);
		textBox4.Size = size;
		this.txtAMemId.TabIndex = 150;
		this.txtAMemId.Visible = false;
		this.lblMemName.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMemName;
		location = new System.Drawing.Point(282, 135);
		label.Location = location;
		this.lblMemName.Name = "lblMemName";
		System.Windows.Forms.Label label2 = this.lblMemName;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.lblMemName.TabIndex = 149;
		this.lblMemName.Text = "Mem No.";
		this.lblFlatNo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblFlatNo;
		location = new System.Drawing.Point(201, 135);
		label3.Location = location;
		this.lblFlatNo.Name = "lblFlatNo";
		System.Windows.Forms.Label label4 = this.lblFlatNo;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.lblFlatNo.TabIndex = 148;
		this.lblFlatNo.Text = "Mem No.";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label6;
		location = new System.Drawing.Point(67, 452);
		label5.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label6 = this.Label6;
		size = new System.Drawing.Size(49, 13);
		label6.Size = size;
		this.Label6.TabIndex = 147;
		this.Label6.Text = "Remarks";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(67, 410);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(119, 13);
		label8.Size = size;
		this.Label7.TabIndex = 146;
		this.Label7.Text = "Cancellation Effect from";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label8;
		location = new System.Drawing.Point(67, 368);
		label9.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label10 = this.Label8;
		size = new System.Drawing.Size(78, 13);
		label10.Size = size;
		this.Label8.TabIndex = 145;
		this.Label8.Text = "Date of Cancel";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label9;
		location = new System.Drawing.Point(67, 326);
		label11.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label12 = this.Label9;
		size = new System.Drawing.Size(80, 13);
		label12.Size = size;
		this.Label9.TabIndex = 144;
		this.Label9.Text = "Date of Passed";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label10;
		location = new System.Drawing.Point(67, 284);
		label13.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label14 = this.Label10;
		size = new System.Drawing.Size(26, 13);
		label14.Size = size;
		this.Label10.TabIndex = 143;
		this.Label10.Text = "Age";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(67, 242);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(90, 13);
		label16.Size = size;
		this.Label5.TabIndex = 142;
		this.Label5.Text = "Nominee Address";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(67, 200);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(80, 13);
		label18.Size = size;
		this.Label4.TabIndex = 141;
		this.Label4.Text = "Nominee Name";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label3;
		location = new System.Drawing.Point(67, 158);
		label19.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label20 = this.Label3;
		size = new System.Drawing.Size(98, 13);
		label20.Size = size;
		this.Label3.TabIndex = 140;
		this.Label3.Text = "Date of Nomination";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label2;
		location = new System.Drawing.Point(67, 77);
		label21.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label22 = this.Label2;
		size = new System.Drawing.Size(93, 13);
		label22.Size = size;
		this.Label2.TabIndex = 139;
		this.Label2.Text = "Nomination Sr.No.";
		System.Windows.Forms.TextBox textBox5 = this.txtNPART;
		location = new System.Drawing.Point(195, 449);
		textBox5.Location = location;
		this.txtNPART.Name = "txtNPART";
		System.Windows.Forms.TextBox textBox6 = this.txtNPART;
		size = new System.Drawing.Size(303, 20);
		textBox6.Size = size;
		this.txtNPART.TabIndex = 131;
		System.Windows.Forms.TextBox textBox7 = this.txtNDOE;
		location = new System.Drawing.Point(195, 407);
		textBox7.Location = location;
		this.txtNDOE.Name = "txtNDOE";
		System.Windows.Forms.TextBox textBox8 = this.txtNDOE;
		size = new System.Drawing.Size(303, 20);
		textBox8.Size = size;
		this.txtNDOE.TabIndex = 130;
		System.Windows.Forms.TextBox textBox9 = this.txtNDOC;
		location = new System.Drawing.Point(195, 365);
		textBox9.Location = location;
		this.txtNDOC.Name = "txtNDOC";
		System.Windows.Forms.TextBox textBox10 = this.txtNDOC;
		size = new System.Drawing.Size(303, 20);
		textBox10.Size = size;
		this.txtNDOC.TabIndex = 129;
		System.Windows.Forms.TextBox textBox11 = this.txtNDOP;
		location = new System.Drawing.Point(195, 323);
		textBox11.Location = location;
		this.txtNDOP.Name = "txtNDOP";
		System.Windows.Forms.TextBox textBox12 = this.txtNDOP;
		size = new System.Drawing.Size(303, 20);
		textBox12.Size = size;
		this.txtNDOP.TabIndex = 128;
		System.Windows.Forms.TextBox textBox13 = this.txtNage;
		location = new System.Drawing.Point(195, 281);
		textBox13.Location = location;
		this.txtNage.Name = "txtNage";
		System.Windows.Forms.TextBox textBox14 = this.txtNage;
		size = new System.Drawing.Size(303, 20);
		textBox14.Size = size;
		this.txtNage.TabIndex = 127;
		System.Windows.Forms.TextBox textBox15 = this.txtNaddress;
		location = new System.Drawing.Point(195, 239);
		textBox15.Location = location;
		this.txtNaddress.Name = "txtNaddress";
		System.Windows.Forms.TextBox textBox16 = this.txtNaddress;
		size = new System.Drawing.Size(303, 20);
		textBox16.Size = size;
		this.txtNaddress.TabIndex = 126;
		System.Windows.Forms.TextBox textBox17 = this.txtNName;
		location = new System.Drawing.Point(195, 197);
		textBox17.Location = location;
		this.txtNName.Name = "txtNName";
		System.Windows.Forms.TextBox textBox18 = this.txtNName;
		size = new System.Drawing.Size(303, 20);
		textBox18.Size = size;
		this.txtNName.TabIndex = 125;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(194, 504);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 134;
		this.btnUpdate.Text = "&Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(194, 504);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 132;
		this.btnDelete.Text = "&Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.lblId.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblId;
		location = new System.Drawing.Point(282, 41);
		label23.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label24 = this.lblId;
		size = new System.Drawing.Size(39, 13);
		label24.Size = size;
		this.lblId.TabIndex = 138;
		this.lblId.Text = "Label8";
		this.lblId.Visible = false;
		System.Windows.Forms.TextBox textBox19 = this.txtNDOR;
		location = new System.Drawing.Point(195, 155);
		textBox19.Location = location;
		this.txtNDOR.Name = "txtNDOR";
		System.Windows.Forms.TextBox textBox20 = this.txtNDOR;
		size = new System.Drawing.Size(303, 20);
		textBox20.Size = size;
		this.txtNDOR.TabIndex = 124;
		System.Windows.Forms.TextBox textBox21 = this.txtNsrno;
		location = new System.Drawing.Point(195, 74);
		textBox21.Location = location;
		this.txtNsrno.Name = "txtNsrno";
		System.Windows.Forms.TextBox textBox22 = this.txtNsrno;
		size = new System.Drawing.Size(303, 20);
		textBox22.Size = size;
		this.txtNsrno.TabIndex = 122;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(299, 504);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnCancel.TabIndex = 135;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.txtMemId.Enabled = false;
		System.Windows.Forms.TextBox textBox23 = this.txtMemId;
		location = new System.Drawing.Point(195, 112);
		textBox23.Location = location;
		this.txtMemId.Name = "txtMemId";
		System.Windows.Forms.TextBox textBox24 = this.txtMemId;
		size = new System.Drawing.Size(303, 20);
		textBox24.Size = size;
		this.txtMemId.TabIndex = 137;
		this.txtMemId.TabStop = false;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(194, 504);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnSave.TabIndex = 133;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label1;
		location = new System.Drawing.Point(67, 117);
		label25.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label26 = this.Label1;
		size = new System.Drawing.Size(94, 13);
		label26.Size = size;
		this.Label1.TabIndex = 136;
		this.Label1.Text = "Member Regn.No.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.txtNId);
		this.Controls.Add(this.btnList);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.txtAMemId);
		this.Controls.Add(this.lblMemName);
		this.Controls.Add(this.lblFlatNo);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtNPART);
		this.Controls.Add(this.txtNDOE);
		this.Controls.Add(this.txtNDOC);
		this.Controls.Add(this.txtNDOP);
		this.Controls.Add(this.txtNage);
		this.Controls.Add(this.txtNaddress);
		this.Controls.Add(this.txtNName);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.lblId);
		this.Controls.Add(this.txtNDOR);
		this.Controls.Add(this.txtNsrno);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.txtMemId);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatNDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatNDetail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatNDetail_Load(object sender, EventArgs e)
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

	private void txtMemId_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmListCall.ShowDialog();
			txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			txtAMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblMemName.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
			MyProject.Forms.frmListCall = null;
			txtNDOR.Focus();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!Versioned.IsNumeric((object)txtNsrno.Text) & (Operators.CompareString(txtNsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtNsrno.Focus();
			return;
		}
		if (Strings.Len(Strings.Trim(txtMemId.Text)) == 0)
		{
			Interaction.MsgBox((object)"Blank Member", (MsgBoxStyle)0, (object)null);
			txtMemId.Focus();
			return;
		}
		checked
		{
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Strings.InStr(Strings.Trim(txtAMemId.Text), DataGridView1.Rows[num2].Cells[3].Value.ToString(), (CompareMethod)0) == 1)
				{
					flag = true;
				}
				num2++;
			}
			if (!flag)
			{
				Interaction.MsgBox((object)"Member Regn No. Not matched", (MsgBoxStyle)0, (object)null);
				txtMemId.Focus();
				return;
			}
			txtNDOR.Text = txtNDOR.Text.ToString().Replace("'", "''");
			txtNName.Text = txtNName.Text.ToString().Replace("'", "''");
			txtNaddress.Text = txtNaddress.Text.ToString().Replace("'", "''");
			txtNage.Text = txtNage.Text.ToString().Replace("'", "''");
			txtNDOP.Text = txtNDOP.Text.ToString().Replace("'", "''");
			txtNDOC.Text = txtNDOC.Text.ToString().Replace("'", "''");
			txtNDOE.Text = txtNDOE.Text.ToString().Replace("'", "''");
			txtNPART.Text = txtNPART.Text.ToString().Replace("'", "''");
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
			oleDbConnection.Open();
			string cmdText = "Insert Into Nreg (MemId, Nsrno, NDOR, NName, Naddress, Nage, NDOP, NDOC, NDOE, NPART) values ('" + Conversions.ToString(Conversion.Val(txtAMemId.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtNsrno.Text.Trim())) + "','" + txtNDOR.Text.Trim() + "','" + txtNName.Text.Trim() + "','" + txtNaddress.Text.Trim() + "','" + txtNage.Text.Trim() + "','" + txtNDOP.Text.Trim() + "','" + txtNDOC.Text.Trim() + "','" + txtNDOE.Text.Trim() + "','" + txtNPART.Text.Trim() + "')";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			Close();
		}
	}

	private void txtNsrno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnList.Focus();
		}
	}

	private void txtNsrno_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtNsrno.Text) & (Operators.CompareString(txtNsrno.Text, "", false) != 0))
		{
			txtNsrno.Focus();
		}
	}

	private void txtNsrno_TextChanged(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtNsrno.Text) & (Operators.CompareString(txtNsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtNsrno.Focus();
		}
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmListCall.txtComMemcode.Text = txtMemId.Text;
		MyProject.Forms.frmListCall.lblStatus.Text = "Exit";
		MyProject.Forms.frmListCall.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmListCall.lblStatus.Text, "Select", false) == 0)
		{
			txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			txtAMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblMemName.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
		}
		MyProject.Forms.frmListCall = null;
		txtNDOR.Focus();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtNsrno.Text) & (Operators.CompareString(txtNsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtNsrno.Focus();
			return;
		}
		bool flag = false;
		if (Strings.Len(Strings.Trim(txtMemId.Text)) == 0)
		{
			Interaction.MsgBox((object)"Blank Member", (MsgBoxStyle)0, (object)null);
			txtMemId.Focus();
			return;
		}
		checked
		{
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Strings.InStr(Strings.Trim(txtAMemId.Text), DataGridView1.Rows[num2].Cells[3].Value.ToString(), (CompareMethod)0) == 1)
				{
					flag = true;
				}
				num2++;
			}
			if (!flag)
			{
				Interaction.MsgBox((object)"Member Regn No. Not matched", (MsgBoxStyle)0, (object)null);
				txtMemId.Focus();
				return;
			}
			txtNDOR.Text = txtNDOR.Text.ToString().Replace("'", "''");
			txtNName.Text = txtNName.Text.ToString().Replace("'", "''");
			txtNaddress.Text = txtNaddress.Text.ToString().Replace("'", "''");
			txtNage.Text = txtNage.Text.ToString().Replace("'", "''");
			txtNDOP.Text = txtNDOP.Text.ToString().Replace("'", "''");
			txtNDOC.Text = txtNDOC.Text.ToString().Replace("'", "''");
			txtNDOE.Text = txtNDOE.Text.ToString().Replace("'", "''");
			txtNPART.Text = txtNPART.Text.ToString().Replace("'", "''");
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
			oleDbConnection.Open();
			string cmdText = "update NReg set MemId ='" + Conversions.ToString(Conversion.Val(txtAMemId.Text.Trim())) + "' ,Nsrno ='" + Conversions.ToString(Conversion.Val(txtNsrno.Text.Trim())) + "' ,NDOR ='" + txtNDOR.Text.Trim() + "' ,NName ='" + txtNName.Text.Trim() + "' ,Naddress ='" + txtNaddress.Text.Trim() + "' ,Nage ='" + txtNage.Text.Trim() + "' ,NDOP ='" + txtNDOP.Text.Trim() + "' ,NDOC ='" + txtNDOC.Text.Trim() + "' ,NDOE ='" + txtNDOE.Text.Trim() + "' ,NPART ='" + txtNPART.Text.Trim() + "'  where Id =" + Conversions.ToString(Conversion.Val(txtNId.Text.Trim())) + "";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			Close();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)("Are you Sure you want to Delete Nomination Entry " + txtNsrno.Text), (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
		if (dialogResult == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
			oleDbConnection.Open();
			string cmdText = "Delete From NReg where Id =" + Conversions.ToString(Conversion.Val(txtNId.Text.Trim())) + "";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtNDOR_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNName.Focus();
		}
	}

	private void txtNName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNaddress.Focus();
		}
	}

	private void txtNaddress_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNage.Focus();
		}
	}

	private void txtNage_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNDOP.Focus();
		}
	}

	private void txtNDOP_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNDOC.Focus();
		}
	}

	private void txtNDOC_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNDOE.Focus();
		}
	}

	private void txtNDOE_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNPART.Focus();
		}
	}

	private void txtNPART_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (btnSave.Visible)
			{
				btnSave.Focus();
			}
			if (btnUpdate.Visible)
			{
				btnUpdate.Focus();
			}
			if (btnDelete.Visible)
			{
				btnDelete.Focus();
			}
		}
	}
}
