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
using Microsoft.VisualBasic.Devices;

namespace MauliModule7;

[DesignerGenerated]
public class frmServantDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtServant")]
	private TextBox _txtServant;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtContact")]
	private TextBox _txtContact;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtPAN")]
	private TextBox _txtPAN;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtOwnerFlat")]
	private TextBox _txtOwnerFlat;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtOwnerName")]
	private TextBox _txtOwnerName;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtNativeAddress")]
	private TextBox _txtNativeAddress;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtRefer")]
	private TextBox _txtRefer;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("txtOldWork")]
	private TextBox _txtOldWork;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtRemark1")]
	private TextBox _txtRemark1;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtRemark2")]
	private TextBox _txtRemark2;

	[AccessedThroughProperty("txtRemark3")]
	private TextBox _txtRemark3;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("PB1")]
	private PictureBox _PB1;

	[AccessedThroughProperty("txtPhotoLoc")]
	private TextBox _txtPhotoLoc;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	internal virtual TextBox txtServant
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServant;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtServant_KeyDown;
			if (_txtServant != null)
			{
				_txtServant.KeyDown -= value2;
			}
			_txtServant = value;
			if (_txtServant != null)
			{
				_txtServant.KeyDown += value2;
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

	internal virtual TextBox txtOwnerFlat
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOwnerFlat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtOwnerFlat_KeyDown;
			if (_txtOwnerFlat != null)
			{
				_txtOwnerFlat.KeyDown -= value2;
			}
			_txtOwnerFlat = value;
			if (_txtOwnerFlat != null)
			{
				_txtOwnerFlat.KeyDown += value2;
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

	internal virtual TextBox txtOwnerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOwnerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtOwnerName_KeyDown;
			if (_txtOwnerName != null)
			{
				_txtOwnerName.KeyDown -= value2;
			}
			_txtOwnerName = value;
			if (_txtOwnerName != null)
			{
				_txtOwnerName.KeyDown += value2;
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

	internal virtual TextBox txtNativeAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNativeAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNativeAddress_KeyDown;
			if (_txtNativeAddress != null)
			{
				_txtNativeAddress.KeyDown -= value2;
			}
			_txtNativeAddress = value;
			if (_txtNativeAddress != null)
			{
				_txtNativeAddress.KeyDown += value2;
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

	internal virtual TextBox txtRefer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRefer_KeyDown;
			if (_txtRefer != null)
			{
				_txtRefer.KeyDown -= value2;
			}
			_txtRefer = value;
			if (_txtRefer != null)
			{
				_txtRefer.KeyDown += value2;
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

	internal virtual TextBox txtOldWork
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOldWork;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtOldWork_KeyDown;
			if (_txtOldWork != null)
			{
				_txtOldWork.KeyDown -= value2;
			}
			_txtOldWork = value;
			if (_txtOldWork != null)
			{
				_txtOldWork.KeyDown += value2;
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

	internal virtual TextBox txtRemark3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemark3 = value;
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

	internal virtual PictureBox PB1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PB1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PB1 = value;
		}
	}

	internal virtual TextBox txtPhotoLoc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhotoLoc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPhotoLoc_KeyDown;
			if (_txtPhotoLoc != null)
			{
				_txtPhotoLoc.KeyDown -= value2;
			}
			_txtPhotoLoc = value;
			if (_txtPhotoLoc != null)
			{
				_txtPhotoLoc.KeyDown += value2;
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
	public frmServantDetail()
	{
		base.KeyDown += frmServantDetail_KeyDown;
		base.Load += frmServantDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmServantDetail));
		this.txtCode = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtServant = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtContact = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtPAN = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtOwnerFlat = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtOwnerName = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtNativeAddress = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtRefer = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.lblType = new System.Windows.Forms.Label();
		this.txtOldWork = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtRemark1 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtRemark2 = new System.Windows.Forms.TextBox();
		this.txtRemark3 = new System.Windows.Forms.TextBox();
		this.PB1 = new System.Windows.Forms.PictureBox();
		this.txtPhotoLoc = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PB1).BeginInit();
		this.SuspendLayout();
		this.txtCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtCode;
		System.Drawing.Point location = new System.Drawing.Point(198, 52);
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
		location = new System.Drawing.Point(149, 55);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(41, 16);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Code";
		this.txtServant.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtServant;
		location = new System.Drawing.Point(198, 84);
		textBox3.Location = location;
		this.txtServant.MaxLength = 80;
		this.txtServant.Name = "txtServant";
		System.Windows.Forms.TextBox textBox4 = this.txtServant;
		size = new System.Drawing.Size(319, 22);
		textBox4.Size = size;
		this.txtServant.TabIndex = 1;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(98, 87);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(94, 16);
		label4.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Servant Name";
		this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAddress;
		location = new System.Drawing.Point(198, 165);
		textBox5.Location = location;
		this.txtAddress.MaxLength = 80;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox6 = this.txtAddress;
		size = new System.Drawing.Size(319, 22);
		textBox6.Size = size;
		this.txtAddress.TabIndex = 4;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(84, 168);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(108, 16);
		label6.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Servant Address";
		this.txtContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtContact;
		location = new System.Drawing.Point(198, 223);
		textBox7.Location = location;
		this.txtContact.MaxLength = 255;
		this.txtContact.Name = "txtContact";
		System.Windows.Forms.TextBox textBox8 = this.txtContact;
		size = new System.Drawing.Size(319, 22);
		textBox8.Size = size;
		this.txtContact.TabIndex = 6;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label10;
		location = new System.Drawing.Point(137, 226);
		label7.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label8 = this.Label10;
		size = new System.Drawing.Size(53, 16);
		label8.Size = size;
		this.Label10.TabIndex = 18;
		this.Label10.Text = "Contact";
		this.txtPAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtPAN;
		location = new System.Drawing.Point(198, 251);
		textBox9.Location = location;
		this.txtPAN.MaxLength = 20;
		this.txtPAN.Name = "txtPAN";
		System.Windows.Forms.TextBox textBox10 = this.txtPAN;
		size = new System.Drawing.Size(319, 22);
		textBox10.Size = size;
		this.txtPAN.TabIndex = 7;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label11;
		location = new System.Drawing.Point(135, 254);
		label9.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label10 = this.Label11;
		size = new System.Drawing.Size(60, 16);
		label10.Size = size;
		this.Label11.TabIndex = 20;
		this.Label11.Text = "PAN No.";
		this.txtOwnerFlat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtOwnerFlat;
		location = new System.Drawing.Point(198, 112);
		textBox11.Location = location;
		this.txtOwnerFlat.MaxLength = 20;
		this.txtOwnerFlat.Name = "txtOwnerFlat";
		System.Windows.Forms.TextBox textBox12 = this.txtOwnerFlat;
		size = new System.Drawing.Size(319, 22);
		textBox12.Size = size;
		this.txtOwnerFlat.TabIndex = 2;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label12;
		location = new System.Drawing.Point(92, 112);
		label11.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label12 = this.Label12;
		size = new System.Drawing.Size(100, 16);
		label12.Size = size;
		this.Label12.TabIndex = 22;
		this.Label12.Text = "Flat No (Owner)";
		this.txtOwnerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtOwnerName;
		location = new System.Drawing.Point(198, 139);
		textBox13.Location = location;
		this.txtOwnerName.MaxLength = 25;
		this.txtOwnerName.Name = "txtOwnerName";
		System.Windows.Forms.TextBox textBox14 = this.txtOwnerName;
		size = new System.Drawing.Size(319, 22);
		textBox14.Size = size;
		this.txtOwnerName.TabIndex = 3;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label13;
		location = new System.Drawing.Point(104, 142);
		label13.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label14 = this.Label13;
		size = new System.Drawing.Size(86, 16);
		label14.Size = size;
		this.Label13.TabIndex = 24;
		this.Label13.Text = "Owner Name";
		this.txtNativeAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtNativeAddress;
		location = new System.Drawing.Point(198, 193);
		textBox15.Location = location;
		this.txtNativeAddress.MaxLength = 80;
		this.txtNativeAddress.Name = "txtNativeAddress";
		System.Windows.Forms.TextBox textBox16 = this.txtNativeAddress;
		size = new System.Drawing.Size(319, 22);
		textBox16.Size = size;
		this.txtNativeAddress.TabIndex = 5;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label16;
		location = new System.Drawing.Point(91, 193);
		label15.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label16 = this.Label16;
		size = new System.Drawing.Size(101, 16);
		label16.Size = size;
		this.Label16.TabIndex = 30;
		this.Label16.Text = "Native Address";
		this.txtRefer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtRefer;
		location = new System.Drawing.Point(198, 287);
		textBox17.Location = location;
		this.txtRefer.MaxLength = 80;
		this.txtRefer.Name = "txtRefer";
		System.Windows.Forms.TextBox textBox18 = this.txtRefer;
		size = new System.Drawing.Size(319, 22);
		textBox18.Size = size;
		this.txtRefer.TabIndex = 8;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label17;
		location = new System.Drawing.Point(130, 290);
		label17.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label18 = this.Label17;
		size = new System.Drawing.Size(60, 16);
		label18.Size = size;
		this.Label17.TabIndex = 32;
		this.Label17.Text = "Refer By";
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(310, 492);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 18;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(186, 492);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 17;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.txtNo);
		this.grpVisible.Controls.Add(this.lblType);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(536, 137);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(35, 251);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 71;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtNo;
		location = new System.Drawing.Point(6, 111);
		textBox19.Location = location;
		this.txtNo.MaxLength = 10;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox20 = this.txtNo;
		size = new System.Drawing.Size(21, 22);
		textBox20.Size = size;
		this.txtNo.TabIndex = 84;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblType;
		location = new System.Drawing.Point(-3, 89);
		label19.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label20 = this.lblType;
		size = new System.Drawing.Size(41, 13);
		label20.Size = size;
		this.lblType.TabIndex = 74;
		this.lblType.Text = "Vendor";
		this.txtOldWork.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtOldWork;
		location = new System.Drawing.Point(198, 315);
		textBox21.Location = location;
		this.txtOldWork.MaxLength = 80;
		this.txtOldWork.Name = "txtOldWork";
		System.Windows.Forms.TextBox textBox22 = this.txtOldWork;
		size = new System.Drawing.Size(319, 22);
		textBox22.Size = size;
		this.txtOldWork.TabIndex = 9;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label1;
		location = new System.Drawing.Point(18, 321);
		label21.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label22 = this.Label1;
		size = new System.Drawing.Size(174, 16);
		label22.Size = size;
		this.Label1.TabIndex = 77;
		this.Label1.Text = "Old Working Place Address";
		this.txtRemark1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtRemark1;
		location = new System.Drawing.Point(198, 343);
		textBox23.Location = location;
		this.txtRemark1.MaxLength = 25;
		this.txtRemark1.Name = "txtRemark1";
		System.Windows.Forms.TextBox textBox24 = this.txtRemark1;
		size = new System.Drawing.Size(319, 22);
		textBox24.Size = size;
		this.txtRemark1.TabIndex = 10;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label8;
		location = new System.Drawing.Point(134, 346);
		label23.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label24 = this.Label8;
		size = new System.Drawing.Size(56, 16);
		label24.Size = size;
		this.Label8.TabIndex = 83;
		this.Label8.Text = "Remark";
		this.txtRemark2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtRemark2;
		location = new System.Drawing.Point(198, 371);
		textBox25.Location = location;
		this.txtRemark2.MaxLength = 25;
		this.txtRemark2.Name = "txtRemark2";
		System.Windows.Forms.TextBox textBox26 = this.txtRemark2;
		size = new System.Drawing.Size(319, 22);
		textBox26.Size = size;
		this.txtRemark2.TabIndex = 11;
		this.txtRemark3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox27 = this.txtRemark3;
		location = new System.Drawing.Point(198, 399);
		textBox27.Location = location;
		this.txtRemark3.MaxLength = 25;
		this.txtRemark3.Name = "txtRemark3";
		System.Windows.Forms.TextBox textBox28 = this.txtRemark3;
		size = new System.Drawing.Size(319, 22);
		textBox28.Size = size;
		this.txtRemark3.TabIndex = 12;
		System.Windows.Forms.PictureBox pB = this.PB1;
		location = new System.Drawing.Point(523, 12);
		pB.Location = location;
		this.PB1.Name = "PB1";
		System.Windows.Forms.PictureBox pB2 = this.PB1;
		size = new System.Drawing.Size(58, 62);
		pB2.Size = size;
		this.PB1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PB1.TabIndex = 84;
		this.PB1.TabStop = false;
		this.txtPhotoLoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox29 = this.txtPhotoLoc;
		location = new System.Drawing.Point(198, 427);
		textBox29.Location = location;
		this.txtPhotoLoc.MaxLength = 80;
		this.txtPhotoLoc.Name = "txtPhotoLoc";
		System.Windows.Forms.TextBox textBox30 = this.txtPhotoLoc;
		size = new System.Drawing.Size(319, 22);
		textBox30.Size = size;
		this.txtPhotoLoc.TabIndex = 85;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label2;
		location = new System.Drawing.Point(82, 430);
		label25.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label26 = this.Label2;
		size = new System.Drawing.Size(108, 16);
		label26.Size = size;
		this.Label2.TabIndex = 86;
		this.Label2.Text = "Photo File Name";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(383, 493);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 87;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(593, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtPhotoLoc);
		this.Controls.Add(this.PB1);
		this.Controls.Add(this.txtRemark3);
		this.Controls.Add(this.txtRemark2);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.txtRemark1);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtOldWork);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtRefer);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.txtNativeAddress);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.txtOwnerName);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.txtOwnerFlat);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.txtPAN);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.txtContact);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.txtAddress);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtServant);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtCode);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmServantDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Account Detail";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PB1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmServantDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmServantDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		if (Operators.CompareString(btnSave.Text.Trim(), "&Save", false) != 0)
		{
			string text = Constant.socDataPath + "\\PictFile";
			txtNo.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[0].Value);
			txtCode.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[1].Value);
			txtServant.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[2].Value);
			txtOwnerFlat.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[3].Value);
			txtOwnerName.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[4].Value);
			txtAddress.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[5].Value);
			txtNativeAddress.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[6].Value);
			txtContact.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[7].Value);
			txtPAN.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[8].Value);
			txtRefer.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[9].Value);
			txtOldWork.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[10].Value);
			txtRemark1.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[12].Value);
			txtRemark2.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[13].Value);
			txtRemark3.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[14].Value);
			txtPhotoLoc.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[11].Value);
			text = Constant.socDataPath + "\\PictFile\\" + txtPhotoLoc.Text.Trim();
			if (!((ServerComputer)MyProject.Computer).FileSystem.FileExists(text))
			{
				PB1.ImageLocation = Constant.socDataPath + "\\PictFile\\office_building.ico";
			}
			else
			{
				PB1.ImageLocation = text;
			}
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			txtNo.Enabled = false;
			txtCode.Enabled = false;
			txtServant.Enabled = false;
			txtOwnerFlat.Enabled = false;
			txtOwnerName.Enabled = false;
			txtAddress.Enabled = false;
			txtNativeAddress.Enabled = false;
			txtContact.Enabled = false;
			txtPAN.Enabled = false;
			txtRefer.Enabled = false;
			txtOldWork.Enabled = false;
			txtRemark1.Enabled = false;
			txtRemark2.Enabled = false;
			txtRemark3.Enabled = false;
			txtPhotoLoc.Enabled = false;
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		checked
		{
			if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
			{
				if (Operators.CompareString(txtCode.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtCode.Focus();
					return;
				}
				if (Operators.CompareString(txtServant.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtServant.Focus();
					return;
				}
				if (Operators.CompareString(txtPhotoLoc.Text.Trim(), "", false) == 0)
				{
					txtPhotoLoc.Text = txtCode.Text.Trim() + ".jpg";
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
						if (Operators.CompareString(txtCode.Text.Trim(), MyProject.Forms.frmVendor.DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0)
						{
							Interaction.MsgBox((object)"Duplicate servant Code", (MsgBoxStyle)0, (object)null);
							txtCode.Focus();
							return;
						}
						num2++;
					}
					CommaConvert();
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
					string cmdText = "Insert Into servant (servant_code, servant_name, flat_code, owner_name, Address, Native_Address, Contact_no, PAN_No, referby, old_work_add, photo_Loc, Remark1, Remark2, Remark3) values ('" + txtCode.Text + " ','" + txtServant.Text + "','" + txtOwnerFlat.Text + "','" + txtOwnerName.Text + "','" + txtAddress.Text + "','" + txtNativeAddress.Text + "','" + txtContact.Text + "','" + txtPAN.Text + "','" + txtRefer.Text + "','" + txtOldWork.Text + "','" + txtPhotoLoc.Text + "','" + txtRemark1.Text + "','" + txtRemark2.Text + "','" + txtRemark3.Text + "')";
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
						if (Operators.CompareString(txtCode.Text.Trim(), MyProject.Forms.frmVendor.DataGridView1.Rows[num6].Cells[1].Value.ToString().Trim(), false) == 0 && Operators.CompareString(txtNo.Text, MyProject.Forms.frmVendor.DataGridView1.Rows[num6].Cells[0].Value.ToString().Trim(), false) != 0)
						{
							Interaction.MsgBox((object)"Duplicate servant Code", (MsgBoxStyle)0, (object)null);
							txtCode.Focus();
							return;
						}
						num6++;
					}
					CommaConvert();
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
					string cmdText2 = "update servant set servant_code = '" + txtCode.Text + " ', servant_name = '" + txtServant.Text + " ', flat_code = '" + txtOwnerFlat.Text + " ', owner_name = '" + txtOwnerName.Text + " ', Address = '" + txtAddress.Text + " ', Native_Address = '" + txtNativeAddress.Text + " ', Contact_no = '" + txtContact.Text + " ', PAN_No = '" + txtPAN.Text + " ', referby = '" + txtRefer.Text + " ', old_work_add = '" + txtOldWork.Text + " ', photo_Loc = '" + txtPhotoLoc.Text + " ', Remark1 = '" + txtRemark1.Text + " ', Remark2 = '" + txtRemark2.Text + " ', Remark3 = '" + txtRemark3.Text + " ' where ID =" + Conversions.ToString(Conversion.Val(txtNo.Text.Trim())) + "";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
					string cmdText3 = "Delete From servant where ID =" + Conversions.ToString(Conversion.Val(txtNo.Text.Trim())) + "";
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection3.Close();
				}
			}
			Close();
		}
	}

	public DataSet CommaConvert()
	{
		txtCode.Text = txtCode.Text.ToString().Replace("'", "''");
		txtServant.Text = txtServant.Text.ToString().Replace("'", "''");
		txtAddress.Text = txtAddress.Text.ToString().Replace("'", "''");
		txtContact.Text = txtContact.Text.ToString().Replace("'", "''");
		txtNativeAddress.Text = txtNativeAddress.Text.ToString().Replace("'", "''");
		txtRefer.Text = txtRefer.Text.ToString().Replace("'", "''");
		txtOldWork.Text = txtOldWork.Text.ToString().Replace("'", "''");
		txtPAN.Text = txtPAN.Text.ToString().Replace("'", "''");
		txtOwnerFlat.Text = txtOwnerFlat.Text.ToString().Replace("'", "''");
		txtOwnerName.Text = txtOwnerName.Text.ToString().Replace("'", "''");
		txtRemark1.Text = txtRemark1.Text.ToString().Replace("'", "''");
		txtRemark2.Text = txtRemark2.Text.ToString().Replace("'", "''");
		txtRemark3.Text = txtRemark3.Text.ToString().Replace("'", "''");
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
			txtServant.Focus();
		}
	}

	private void txtServant_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtOwnerFlat.Focus();
		}
	}

	private void txtOwnerFlat_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtOwnerName.Focus();
		}
	}

	private void txtOwnerName_KeyDown(object sender, KeyEventArgs e)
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
			txtNativeAddress.Focus();
		}
	}

	private void txtNativeAddress_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtContact.Focus();
		}
	}

	private void txtContact_KeyDown(object sender, KeyEventArgs e)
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
			txtRefer.Focus();
		}
	}

	private void txtRefer_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtOldWork.Focus();
		}
	}

	private void txtOldWork_KeyDown(object sender, KeyEventArgs e)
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
			txtPhotoLoc.Focus();
		}
	}

	private void txtPhotoLoc_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
