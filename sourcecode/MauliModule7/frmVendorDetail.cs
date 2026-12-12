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
public class frmVendorDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtVendor")]
	private TextBox _txtVendor;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtContact")]
	private TextBox _txtContact;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtPAN")]
	private TextBox _txtPAN;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtTAN")]
	private TextBox _txtTAN;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtSTAX")]
	private TextBox _txtSTAX;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtAccName2")]
	private TextBox _txtAccName2;

	[AccessedThroughProperty("txtEmail")]
	private TextBox _txtEmail;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtPeriod")]
	private TextBox _txtPeriod;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("cmbGroup")]
	private ComboBox _cmbGroup;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("lblAccountMainId")]
	private Label _lblAccountMainId;

	[AccessedThroughProperty("lblAccountId")]
	private Label _lblAccountId;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("txtOp_BalOld")]
	private TextBox _txtOp_BalOld;

	[AccessedThroughProperty("txtCl_BalOld")]
	private TextBox _txtCl_BalOld;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("lblSocGroupId")]
	private Label _lblSocGroupId;

	[AccessedThroughProperty("txtAccNameOld")]
	private TextBox _txtAccNameOld;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("txtContractDetail")]
	private TextBox _txtContractDetail;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtRemark1")]
	private TextBox _txtRemark1;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtRemark2")]
	private TextBox _txtRemark2;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCode_KeyDown;
			if (_txtCode != null)
			{
				_txtCode.KeyDown -= value2;
			}
			_txtCode = value;
			if (_txtCode != null)
			{
				_txtCode.KeyDown += value2;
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

	internal virtual TextBox txtVendor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVendor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtVendor_KeyDown;
			if (_txtVendor != null)
			{
				_txtVendor.KeyDown -= value2;
			}
			_txtVendor = value;
			if (_txtVendor != null)
			{
				_txtVendor.KeyDown += value2;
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

	internal virtual TextBox txtAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAmount_KeyDown;
			if (_txtAmount != null)
			{
				_txtAmount.KeyDown -= value2;
			}
			_txtAmount = value;
			if (_txtAmount != null)
			{
				_txtAmount.KeyDown += value2;
			}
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

	internal virtual TextBox txtContact
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtContact_KeyDown;
			if (_txtContact != null)
			{
				_txtContact.KeyDown -= value2;
			}
			_txtContact = value;
			if (_txtContact != null)
			{
				_txtContact.KeyDown += value2;
			}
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

	internal virtual TextBox txtPAN
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPAN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPAN_KeyDown;
			if (_txtPAN != null)
			{
				_txtPAN.KeyDown -= value2;
			}
			_txtPAN = value;
			if (_txtPAN != null)
			{
				_txtPAN.KeyDown += value2;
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

	internal virtual TextBox txtTAN
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTAN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtTAN_KeyDown;
			if (_txtTAN != null)
			{
				_txtTAN.KeyDown -= value2;
			}
			_txtTAN = value;
			if (_txtTAN != null)
			{
				_txtTAN.KeyDown += value2;
			}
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

	internal virtual TextBox txtSTAX
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSTAX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSTAX_KeyDown;
			if (_txtSTAX != null)
			{
				_txtSTAX.KeyDown -= value2;
			}
			_txtSTAX = value;
			if (_txtSTAX != null)
			{
				_txtSTAX.KeyDown += value2;
			}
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

	internal virtual TextBox txtAccName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAccName2 = value;
		}
	}

	internal virtual TextBox txtEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtEmail_KeyDown;
			if (_txtEmail != null)
			{
				_txtEmail.KeyDown -= value2;
			}
			_txtEmail = value;
			if (_txtEmail != null)
			{
				_txtEmail.KeyDown += value2;
			}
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

	internal virtual ComboBox cmbGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbGroup = value;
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

	internal virtual Label lblAccountMainId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountMainId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountMainId = value;
		}
	}

	internal virtual Label lblAccountId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountId = value;
		}
	}

	internal virtual DataGridView DataGridView2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView2 = value;
		}
	}

	internal virtual DataGridView DataGridView3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView3 = value;
		}
	}

	internal virtual TextBox txtOp_BalOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOp_BalOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOp_BalOld = value;
		}
	}

	internal virtual TextBox txtCl_BalOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCl_BalOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCl_BalOld = value;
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

	internal virtual Label lblSocGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSocGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSocGroupId = value;
		}
	}

	internal virtual TextBox txtAccNameOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccNameOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAccNameOld = value;
		}
	}

	internal virtual DataGridView DataGridView4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView4 = value;
		}
	}

	internal virtual Label lblType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblType = value;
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

	internal virtual TextBox txtContractDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtContractDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtContractDetail_KeyDown;
			if (_txtContractDetail != null)
			{
				_txtContractDetail.KeyDown -= value2;
			}
			_txtContractDetail = value;
			if (_txtContractDetail != null)
			{
				_txtContractDetail.KeyDown += value2;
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

	internal virtual TextBox txtRemark1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemark1_KeyDown;
			if (_txtRemark1 != null)
			{
				_txtRemark1.KeyDown -= value2;
			}
			_txtRemark1 = value;
			if (_txtRemark1 != null)
			{
				_txtRemark1.KeyDown += value2;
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

	internal virtual TextBox txtRemark2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemark2_KeyDown;
			if (_txtRemark2 != null)
			{
				_txtRemark2.KeyDown -= value2;
			}
			_txtRemark2 = value;
			if (_txtRemark2 != null)
			{
				_txtRemark2.KeyDown += value2;
			}
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmVendorDetail()
	{
		base.KeyDown += frmVendorDetail_KeyDown;
		base.Load += frmVendorDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmVendorDetail));
		this.txtCode = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtVendor = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtContact = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtPAN = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtTAN = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtSTAX = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtAccName2 = new System.Windows.Forms.TextBox();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtPeriod = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.cmbGroup = new System.Windows.Forms.ComboBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblAccountMainId = new System.Windows.Forms.Label();
		this.lblAccountId = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.txtOp_BalOld = new System.Windows.Forms.TextBox();
		this.txtCl_BalOld = new System.Windows.Forms.TextBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.txtAccNameOld = new System.Windows.Forms.TextBox();
		this.lblSocGroupId = new System.Windows.Forms.Label();
		this.lblType = new System.Windows.Forms.Label();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.txtContractDetail = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtRemark1 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtRemark2 = new System.Windows.Forms.TextBox();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.SuspendLayout();
		this.txtCode.Enabled = false;
		this.txtCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtCode;
		System.Drawing.Point location = new System.Drawing.Point(198, 50);
		textBox.Location = location;
		this.txtCode.MaxLength = 10;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox2 = this.txtCode;
		System.Drawing.Size size = new System.Drawing.Size(319, 22);
		textBox2.Size = size;
		this.txtCode.TabIndex = 0;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(149, 53);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(39, 16);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "SrNo";
		this.txtVendor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtVendor;
		location = new System.Drawing.Point(198, 82);
		textBox3.Location = location;
		this.txtVendor.MaxLength = 80;
		this.txtVendor.Name = "txtVendor";
		System.Windows.Forms.TextBox textBox4 = this.txtVendor;
		size = new System.Drawing.Size(319, 22);
		textBox4.Size = size;
		this.txtVendor.TabIndex = 1;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(98, 85);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(92, 16);
		label4.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Vendor Name";
		this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAddress;
		location = new System.Drawing.Point(198, 114);
		textBox5.Location = location;
		this.txtAddress.MaxLength = 80;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox6 = this.txtAddress;
		size = new System.Drawing.Size(319, 22);
		textBox6.Size = size;
		this.txtAddress.TabIndex = 2;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(131, 117);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(59, 16);
		label6.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Address";
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtAmount;
		location = new System.Drawing.Point(198, 258);
		textBox7.Location = location;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox8 = this.txtAmount;
		size = new System.Drawing.Size(319, 22);
		textBox8.Size = size;
		this.txtAmount.TabIndex = 7;
		this.txtAmount.Text = "0.00";
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(85, 264);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(105, 16);
		label8.Size = size;
		this.Label6.TabIndex = 10;
		this.Label6.Text = "Contract Amount";
		this.txtContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtContact;
		location = new System.Drawing.Point(198, 145);
		textBox9.Location = location;
		this.txtContact.MaxLength = 255;
		this.txtContact.Name = "txtContact";
		System.Windows.Forms.TextBox textBox10 = this.txtContact;
		size = new System.Drawing.Size(319, 22);
		textBox10.Size = size;
		this.txtContact.TabIndex = 3;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label10;
		location = new System.Drawing.Point(137, 148);
		label9.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label10 = this.Label10;
		size = new System.Drawing.Size(53, 16);
		label10.Size = size;
		this.Label10.TabIndex = 18;
		this.Label10.Text = "Contact";
		this.txtPAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtPAN;
		location = new System.Drawing.Point(198, 291);
		textBox11.Location = location;
		this.txtPAN.MaxLength = 20;
		this.txtPAN.Name = "txtPAN";
		System.Windows.Forms.TextBox textBox12 = this.txtPAN;
		size = new System.Drawing.Size(319, 22);
		textBox12.Size = size;
		this.txtPAN.TabIndex = 9;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(135, 294);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(60, 16);
		label12.Size = size;
		this.Label11.TabIndex = 20;
		this.Label11.Text = "PAN No.";
		this.txtTAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtTAN;
		location = new System.Drawing.Point(198, 323);
		textBox13.Location = location;
		this.txtTAN.MaxLength = 20;
		this.txtTAN.Name = "txtTAN";
		System.Windows.Forms.TextBox textBox14 = this.txtTAN;
		size = new System.Drawing.Size(319, 22);
		textBox14.Size = size;
		this.txtTAN.TabIndex = 10;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label12;
		location = new System.Drawing.Point(135, 326);
		label13.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label14 = this.Label12;
		size = new System.Drawing.Size(60, 16);
		label14.Size = size;
		this.Label12.TabIndex = 22;
		this.Label12.Text = "TAN No.";
		this.txtSTAX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtSTAX;
		location = new System.Drawing.Point(198, 355);
		textBox15.Location = location;
		this.txtSTAX.MaxLength = 25;
		this.txtSTAX.Name = "txtSTAX";
		System.Windows.Forms.TextBox textBox16 = this.txtSTAX;
		size = new System.Drawing.Size(319, 22);
		textBox16.Size = size;
		this.txtSTAX.TabIndex = 11;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label13;
		location = new System.Drawing.Point(141, 358);
		label15.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label16 = this.Label13;
		size = new System.Drawing.Size(52, 16);
		label16.Size = size;
		this.Label13.TabIndex = 24;
		this.Label13.Text = "GSTIN.";
		this.txtAccName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAccName2;
		location = new System.Drawing.Point(19, 191);
		textBox17.Location = location;
		this.txtAccName2.Name = "txtAccName2";
		System.Windows.Forms.TextBox textBox18 = this.txtAccName2;
		size = new System.Drawing.Size(10, 22);
		textBox18.Size = size;
		this.txtAccName2.TabIndex = 3;
		this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtEmail;
		location = new System.Drawing.Point(198, 173);
		textBox19.Location = location;
		this.txtEmail.MaxLength = 80;
		this.txtEmail.Name = "txtEmail";
		System.Windows.Forms.TextBox textBox20 = this.txtEmail;
		size = new System.Drawing.Size(319, 22);
		textBox20.Size = size;
		this.txtEmail.TabIndex = 4;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label16;
		location = new System.Drawing.Point(131, 176);
		label17.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label18 = this.Label16;
		size = new System.Drawing.Size(59, 16);
		label18.Size = size;
		this.Label16.TabIndex = 30;
		this.Label16.Text = "Email Id.";
		this.txtPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtPeriod;
		location = new System.Drawing.Point(198, 202);
		textBox21.Location = location;
		this.txtPeriod.MaxLength = 80;
		this.txtPeriod.Name = "txtPeriod";
		System.Windows.Forms.TextBox textBox22 = this.txtPeriod;
		size = new System.Drawing.Size(319, 22);
		textBox22.Size = size;
		this.txtPeriod.TabIndex = 5;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label17;
		location = new System.Drawing.Point(90, 205);
		label19.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label20 = this.Label17;
		size = new System.Drawing.Size(100, 16);
		label20.Size = size;
		this.Label17.TabIndex = 32;
		this.Label17.Text = "Contract Period";
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(313, 473);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(97, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 18;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(189, 473);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(97, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 17;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbGroup;
		location = new System.Drawing.Point(6, 212);
		comboBox.Location = location;
		this.cmbGroup.Name = "cmbGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbGroup;
		size = new System.Drawing.Size(28, 24);
		comboBox2.Size = size;
		this.cmbGroup.TabIndex = 4;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(9, 190);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 61;
		this.lblAccountMainId.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblAccountMainId;
		location = new System.Drawing.Point(6, 17);
		label21.Location = location;
		this.lblAccountMainId.Name = "lblAccountMainId";
		System.Windows.Forms.Label label22 = this.lblAccountMainId;
		size = new System.Drawing.Size(13, 13);
		label22.Size = size;
		this.lblAccountMainId.TabIndex = 62;
		this.lblAccountMainId.Text = "0";
		this.lblAccountId.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblAccountId;
		location = new System.Drawing.Point(6, 30);
		label23.Location = location;
		this.lblAccountId.Name = "lblAccountId";
		System.Windows.Forms.Label label24 = this.lblAccountId;
		size = new System.Drawing.Size(13, 13);
		label24.Size = size;
		this.lblAccountId.TabIndex = 65;
		this.lblAccountId.Text = "0";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(9, 72);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(12, 17);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 66;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(12, 140);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 13);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 67;
		System.Windows.Forms.TextBox textBox23 = this.txtOp_BalOld;
		location = new System.Drawing.Point(9, 114);
		textBox23.Location = location;
		this.txtOp_BalOld.Name = "txtOp_BalOld";
		System.Windows.Forms.TextBox textBox24 = this.txtOp_BalOld;
		size = new System.Drawing.Size(13, 20);
		textBox24.Size = size;
		this.txtOp_BalOld.TabIndex = 68;
		this.txtOp_BalOld.Text = "0";
		System.Windows.Forms.TextBox textBox25 = this.txtCl_BalOld;
		location = new System.Drawing.Point(9, 95);
		textBox25.Location = location;
		this.txtCl_BalOld.Name = "txtCl_BalOld";
		System.Windows.Forms.TextBox textBox26 = this.txtCl_BalOld;
		size = new System.Drawing.Size(13, 20);
		textBox26.Size = size;
		this.txtCl_BalOld.TabIndex = 70;
		this.txtCl_BalOld.Text = "0";
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.txtAccNameOld);
		this.grpVisible.Controls.Add(this.lblSocGroupId);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblAccountMainId);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.cmbGroup);
		this.grpVisible.Controls.Add(this.txtOp_BalOld);
		this.grpVisible.Controls.Add(this.txtCl_BalOld);
		this.grpVisible.Controls.Add(this.lblAccountId);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.txtNo);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.txtAccName2);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(533, 84);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(35, 373);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 71;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(12, 119);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 13);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 73;
		System.Windows.Forms.TextBox textBox27 = this.txtAccNameOld;
		location = new System.Drawing.Point(16, 165);
		textBox27.Location = location;
		this.txtAccNameOld.Name = "txtAccNameOld";
		System.Windows.Forms.TextBox textBox28 = this.txtAccNameOld;
		size = new System.Drawing.Size(13, 20);
		textBox28.Size = size;
		this.txtAccNameOld.TabIndex = 72;
		this.lblSocGroupId.AutoSize = true;
		System.Windows.Forms.Label label25 = this.lblSocGroupId;
		location = new System.Drawing.Point(9, 165);
		label25.Location = location;
		this.lblSocGroupId.Name = "lblSocGroupId";
		System.Windows.Forms.Label label26 = this.lblSocGroupId;
		size = new System.Drawing.Size(13, 13);
		label26.Size = size;
		this.lblSocGroupId.TabIndex = 71;
		this.lblSocGroupId.Text = "0";
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label27 = this.lblType;
		location = new System.Drawing.Point(-3, 156);
		label27.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label28 = this.lblType;
		size = new System.Drawing.Size(41, 13);
		label28.Size = size;
		this.lblType.TabIndex = 74;
		this.lblType.Text = "Vendor";
		System.Windows.Forms.TextBox textBox29 = this.txtNo;
		location = new System.Drawing.Point(9, 17);
		textBox29.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox30 = this.txtNo;
		size = new System.Drawing.Size(17, 20);
		textBox30.Size = size;
		this.txtNo.TabIndex = 75;
		this.txtContractDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.txtContractDetail;
		location = new System.Drawing.Point(198, 230);
		textBox31.Location = location;
		this.txtContractDetail.MaxLength = 80;
		this.txtContractDetail.Name = "txtContractDetail";
		System.Windows.Forms.TextBox textBox32 = this.txtContractDetail;
		size = new System.Drawing.Size(319, 22);
		textBox32.Size = size;
		this.txtContractDetail.TabIndex = 6;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(95, 233);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		size = new System.Drawing.Size(95, 16);
		label30.Size = size;
		this.Label1.TabIndex = 77;
		this.Label1.Text = "Contract Detail";
		this.txtRemark1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox33 = this.txtRemark1;
		location = new System.Drawing.Point(198, 390);
		textBox33.Location = location;
		this.txtRemark1.MaxLength = 25;
		this.txtRemark1.Name = "txtRemark1";
		System.Windows.Forms.TextBox textBox34 = this.txtRemark1;
		size = new System.Drawing.Size(319, 22);
		textBox34.Size = size;
		this.txtRemark1.TabIndex = 14;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label8;
		location = new System.Drawing.Point(134, 393);
		label31.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label32 = this.Label8;
		size = new System.Drawing.Size(56, 16);
		label32.Size = size;
		this.Label8.TabIndex = 83;
		this.Label8.Text = "Remark";
		this.txtRemark2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox35 = this.txtRemark2;
		location = new System.Drawing.Point(198, 418);
		textBox35.Location = location;
		this.txtRemark2.MaxLength = 25;
		this.txtRemark2.Name = "txtRemark2";
		System.Windows.Forms.TextBox textBox36 = this.txtRemark2;
		size = new System.Drawing.Size(319, 22);
		textBox36.Size = size;
		this.txtRemark2.TabIndex = 15;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(386, 473);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(24, 30);
		button6.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(593, 566);
		this.ClientSize = size;
		this.Controls.Add(this.txtRemark2);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.txtRemark1);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtContractDetail);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtPeriod);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.txtEmail);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.txtSTAX);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.txtTAN);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.txtPAN);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.txtContact);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.txtAmount);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtAddress);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtVendor);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtCode);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmVendorDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Account Detail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmVendorDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmVendorDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text.Trim(), "&Save", false) != 0)
		{
			if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[0].Value, (object)1, false))
			{
				Interaction.MsgBox((object)"Cannot Change the default vendor", (MsgBoxStyle)0, (object)null);
				Close();
			}
			txtNo.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[0].Value);
			txtCode.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[1].Value);
			txtVendor.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[2].Value);
			txtAccNameOld.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[2].Value);
			txtAddress.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[3].Value);
			txtContact.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[4].Value);
			txtEmail.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[5].Value);
			txtPeriod.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[6].Value);
			txtAmount.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[7].Value);
			txtContractDetail.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[8].Value);
			txtPAN.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[9].Value);
			txtTAN.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[10].Value);
			txtSTAX.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[11].Value);
			txtRemark1.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[12].Value);
			txtRemark2.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[13].Value);
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			txtNo.Enabled = false;
			txtCode.Enabled = false;
			txtVendor.Enabled = false;
			txtAddress.Enabled = false;
			txtContact.Enabled = false;
			txtEmail.Enabled = false;
			txtPeriod.Enabled = false;
			txtContractDetail.Enabled = false;
			txtAmount.Enabled = false;
			txtPAN.Enabled = false;
			txtTAN.Enabled = false;
			txtSTAX.Enabled = false;
			txtRemark1.Enabled = false;
			txtRemark2.Enabled = false;
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		checked
		{
			if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
			{
				if (!Versioned.IsNumeric((object)txtAmount.Text))
				{
					Interaction.MsgBox((object)"Invalid Input", (MsgBoxStyle)0, (object)null);
					txtAmount.Focus();
					return;
				}
				if (Conversion.Val(txtAmount.Text) < 0.0)
				{
					Interaction.MsgBox((object)"Invalid Input", (MsgBoxStyle)0, (object)null);
					txtAmount.Focus();
					return;
				}
				if (Operators.CompareString(txtCode.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtCode.Focus();
					return;
				}
				if (Operators.CompareString(txtVendor.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtVendor.Focus();
					return;
				}
				if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
				{
					int num = MyProject.Forms.frmVendor.DataGridView1.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Operators.CompareString(txtVendor.Text.Trim(), MyProject.Forms.frmVendor.DataGridView1.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
						{
							Interaction.MsgBox((object)"Duplicate Vendor Name", (MsgBoxStyle)0, (object)null);
							txtVendor.Focus();
							return;
						}
						num2++;
					}
					CommaConvert();
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = "Insert Into VendorDetail (SrNo, VendorName, VendorAdd, VendorContact, VendorEmail, ContractPeriod, ContractAmount, ContractDetails, VendorPAN, VendorTAN, VendorGSTIN, REMARK1, REMARK2) values ('" + Conversions.ToString(Conversion.Val(txtCode.Text)) + "','" + txtVendor.Text + "','" + txtAddress.Text + "','" + txtContact.Text + "','" + txtEmail.Text + "','" + txtPeriod.Text + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2)) + "','" + txtContractDetail.Text + "','" + txtPAN.Text + "','" + txtTAN.Text + "','" + txtSTAX.Text + "','" + txtRemark1.Text + "','" + txtRemark2.Text + "')";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					int num5 = MyProject.Forms.frmVendor.DataGridView1.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Operators.CompareString(txtVendor.Text.Trim(), MyProject.Forms.frmVendor.DataGridView1.Rows[num6].Cells[2].Value.ToString().Trim(), false) == 0 && Operators.CompareString(txtNo.Text, MyProject.Forms.frmVendor.DataGridView1.Rows[num6].Cells[0].Value.ToString().Trim(), false) != 0)
						{
							Interaction.MsgBox((object)"Duplicate Vendor Code", (MsgBoxStyle)0, (object)null);
							txtCode.Focus();
							return;
						}
						num6++;
					}
					CommaConvert();
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText2 = "update VendorDetail set SrNo = '" + txtCode.Text + "', VendorName = '" + txtVendor.Text + "', VendorAdd = '" + txtAddress.Text + "', VendorContact = '" + txtContact.Text + "', VendorEmail = '" + txtEmail.Text + "', ContractPeriod = '" + txtPeriod.Text + "', ContractDetails = '" + txtContractDetail.Text + "', ContractAmount = '" + Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2)) + "', VendorPAN = '" + txtPAN.Text + "', VendorTAN = '" + txtTAN.Text + "', VendorGSTIN = '" + txtSTAX.Text + "', REMARK1 = '" + txtRemark1.Text + "', REMARK2 = '" + txtRemark2.Text + "' where ID =" + Conversions.ToString(Conversion.Val(txtNo.Text.Trim())) + "";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = "update SocTran set PartyName = '" + txtVendor.Text.Trim() + "' WHERE (((SocTran.[PartyName])='" + txtAccNameOld.Text.Trim() + "') AND ((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='Jvnl'))";
					oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
				{
					CommaConvert();
					OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.* FROM SocTran WHERE PartyName = '" + txtVendor.Text.Trim() + "' order by PartyName asc", oleDbConnection3);
					DataTable dataTable = new DataTable("SocTran");
					string text = "N";
					oleDbDataAdapter.Fill(dataTable);
					DataGridView1.DataSource = dataTable;
					DataGridView1.ReadOnly = true;
					DataGridView1.RowHeadersVisible = false;
					DataGridView1.AllowUserToAddRows = false;
					if (DataGridView1.RowCount >= 1)
					{
						Interaction.MsgBox((object)"Cannot Delete Account related with Transaction", (MsgBoxStyle)0, (object)null);
						text = "Y";
					}
					if (Operators.CompareString(text, "N", false) == 0)
					{
						string cmdText3 = "Delete From VendorDetail where ID =" + Conversions.ToString(Conversion.Val(txtNo.Text.Trim())) + "";
						OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand3.ExecuteNonQuery();
						oleDbConnection3.Close();
					}
				}
			}
			Close();
		}
	}

	public DataSet CommaConvert()
	{
		txtCode.Text = txtCode.Text.ToString().Replace("'", "''");
		txtVendor.Text = txtVendor.Text.ToString().Replace("'", "''");
		txtAddress.Text = txtAddress.Text.ToString().Replace("'", "''");
		txtAccName2.Text = txtAccName2.Text.ToString().Replace("'", "''");
		txtContact.Text = txtContact.Text.ToString().Replace("'", "''");
		txtEmail.Text = txtEmail.Text.ToString().Replace("'", "''");
		txtPeriod.Text = txtPeriod.Text.ToString().Replace("'", "''");
		txtContractDetail.Text = txtContractDetail.Text.ToString().Replace("'", "''");
		txtPAN.Text = txtPAN.Text.ToString().Replace("'", "''");
		txtTAN.Text = txtTAN.Text.ToString().Replace("'", "''");
		txtSTAX.Text = txtSTAX.Text.ToString().Replace("'", "''");
		txtRemark1.Text = txtRemark1.Text.ToString().Replace("'", "''");
		txtRemark2.Text = txtRemark2.Text.ToString().Replace("'", "''");
		txtAccNameOld.Text = txtAccNameOld.Text.ToString().Replace("'", "''");
		DataSet result = default(DataSet);
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtVendor.Focus();
		}
	}

	private void txtVendor_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAddress.Focus();
		}
	}

	private void txtAddress_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtContact.Focus();
		}
	}

	private void txtEmail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPeriod.Focus();
		}
	}

	private void txtContact_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtEmail.Focus();
		}
	}

	private void txtPeriod_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtContractDetail.Focus();
		}
	}

	private void txtContractDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAmount.Focus();
		}
	}

	private void txtAmount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPAN.Focus();
		}
	}

	private void txtPAN_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtTAN.Focus();
		}
	}

	private void txtTAN_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSTAX.Focus();
		}
	}

	private void txtSTAX_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemark1.Focus();
		}
	}

	private void txtRemark1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemark2.Focus();
		}
	}

	private void txtRemark2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
