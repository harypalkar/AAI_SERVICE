using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmAccountDetailDirect : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtAccCode")]
	private TextBox _txtAccCode;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtAccName")]
	private TextBox _txtAccName;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtAccName1")]
	private TextBox _txtAccName1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtOp_Bal")]
	private TextBox _txtOp_Bal;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtAccAdd")]
	private TextBox _txtAccAdd;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtAccPAN")]
	private TextBox _txtAccPAN;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtAccTAN")]
	private TextBox _txtAccTAN;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtAccSTAX")]
	private TextBox _txtAccSTAX;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtAccVAT")]
	private TextBox _txtAccVAT;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("txtAccName2")]
	private TextBox _txtAccName2;

	[AccessedThroughProperty("txtAccEmail")]
	private TextBox _txtAccEmail;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtAccContact")]
	private TextBox _txtAccContact;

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

	[AccessedThroughProperty("txtPr_Bal")]
	private TextBox _txtPr_Bal;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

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

	[AccessedThroughProperty("btnGrpList")]
	private Button _btnGrpList;

	[AccessedThroughProperty("lblGrpName")]
	private Label _lblGrpName;

	[AccessedThroughProperty("txtAccNameOld")]
	private TextBox _txtAccNameOld;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("cmbOpDrCr")]
	private ComboBox _cmbOpDrCr;

	[AccessedThroughProperty("cmbPrDrCr")]
	private ComboBox _cmbPrDrCr;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("lblAccountCode")]
	private Label _lblAccountCode;

	[AccessedThroughProperty("lblMarName")]
	private Label _lblMarName;

	internal virtual TextBox txtAccCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccCode_KeyDown;
			if (_txtAccCode != null)
			{
				_txtAccCode.KeyDown -= value2;
			}
			_txtAccCode = value;
			if (_txtAccCode != null)
			{
				_txtAccCode.KeyDown += value2;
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

	internal virtual TextBox txtAccName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccName_KeyDown;
			if (_txtAccName != null)
			{
				_txtAccName.KeyDown -= value2;
			}
			_txtAccName = value;
			if (_txtAccName != null)
			{
				_txtAccName.KeyDown += value2;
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

	internal virtual TextBox txtAccName1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccName1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccName1_KeyDown;
			if (_txtAccName1 != null)
			{
				_txtAccName1.KeyDown -= value2;
			}
			_txtAccName1 = value;
			if (_txtAccName1 != null)
			{
				_txtAccName1.KeyDown += value2;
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

	internal virtual TextBox txtOp_Bal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOp_Bal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOp_Bal_Validated;
			KeyEventHandler value3 = txtOp_Bal_KeyDown;
			if (_txtOp_Bal != null)
			{
				_txtOp_Bal.Validated -= value2;
				_txtOp_Bal.KeyDown -= value3;
			}
			_txtOp_Bal = value;
			if (_txtOp_Bal != null)
			{
				_txtOp_Bal.Validated += value2;
				_txtOp_Bal.KeyDown += value3;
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

	internal virtual TextBox txtAccAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccAdd_KeyDown;
			if (_txtAccAdd != null)
			{
				_txtAccAdd.KeyDown -= value2;
			}
			_txtAccAdd = value;
			if (_txtAccAdd != null)
			{
				_txtAccAdd.KeyDown += value2;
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

	internal virtual TextBox txtAccPAN
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccPAN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccPAN_KeyDown;
			if (_txtAccPAN != null)
			{
				_txtAccPAN.KeyDown -= value2;
			}
			_txtAccPAN = value;
			if (_txtAccPAN != null)
			{
				_txtAccPAN.KeyDown += value2;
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

	internal virtual TextBox txtAccTAN
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccTAN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccTAN_KeyDown;
			if (_txtAccTAN != null)
			{
				_txtAccTAN.KeyDown -= value2;
			}
			_txtAccTAN = value;
			if (_txtAccTAN != null)
			{
				_txtAccTAN.KeyDown += value2;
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

	internal virtual TextBox txtAccSTAX
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccSTAX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccSTAX_KeyDown;
			if (_txtAccSTAX != null)
			{
				_txtAccSTAX.KeyDown -= value2;
			}
			_txtAccSTAX = value;
			if (_txtAccSTAX != null)
			{
				_txtAccSTAX.KeyDown += value2;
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

	internal virtual TextBox txtAccVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccVAT_KeyDown;
			if (_txtAccVAT != null)
			{
				_txtAccVAT.KeyDown -= value2;
			}
			_txtAccVAT = value;
			if (_txtAccVAT != null)
			{
				_txtAccVAT.KeyDown += value2;
			}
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

	internal virtual TextBox txtAccEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccEmail_KeyDown;
			if (_txtAccEmail != null)
			{
				_txtAccEmail.KeyDown -= value2;
			}
			_txtAccEmail = value;
			if (_txtAccEmail != null)
			{
				_txtAccEmail.KeyDown += value2;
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

	internal virtual TextBox txtAccContact
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccContact_KeyDown;
			if (_txtAccContact != null)
			{
				_txtAccContact.KeyDown -= value2;
			}
			_txtAccContact = value;
			if (_txtAccContact != null)
			{
				_txtAccContact.KeyDown += value2;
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

	internal virtual TextBox txtPr_Bal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPr_Bal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPr_Bal_Validated;
			KeyEventHandler value3 = txtPr_Bal_KeyDown;
			if (_txtPr_Bal != null)
			{
				_txtPr_Bal.Validated -= value2;
				_txtPr_Bal.KeyDown -= value3;
			}
			_txtPr_Bal = value;
			if (_txtPr_Bal != null)
			{
				_txtPr_Bal.Validated += value2;
				_txtPr_Bal.KeyDown += value3;
			}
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

	internal virtual Button btnGrpList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGrpList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGrpList_Click;
			if (_btnGrpList != null)
			{
				_btnGrpList.Click -= value2;
			}
			_btnGrpList = value;
			if (_btnGrpList != null)
			{
				_btnGrpList.Click += value2;
			}
		}
	}

	internal virtual Label lblGrpName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGrpName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGrpName = value;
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

	internal virtual ComboBox cmbOpDrCr
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbOpDrCr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbOpDrCr_KeyDown;
			if (_cmbOpDrCr != null)
			{
				_cmbOpDrCr.KeyDown -= value2;
			}
			_cmbOpDrCr = value;
			if (_cmbOpDrCr != null)
			{
				_cmbOpDrCr.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbPrDrCr
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrDrCr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbPrDrCr_KeyDown;
			if (_cmbPrDrCr != null)
			{
				_cmbPrDrCr.KeyDown -= value2;
			}
			_cmbPrDrCr = value;
			if (_cmbPrDrCr != null)
			{
				_cmbPrDrCr.KeyDown += value2;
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

	internal virtual Label lblAccountCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountCode = value;
		}
	}

	internal virtual Label lblMarName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMarName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMarName = value;
		}
	}

	[DebuggerNonUserCode]
	public frmAccountDetailDirect()
	{
		base.KeyDown += frmAccountDetailDirect_KeyDown;
		base.Load += frmAccountDetailDirect_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmAccountDetailDirect));
		this.txtAccCode = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtAccName = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtAccName1 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtOp_Bal = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtAccAdd = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtAccPAN = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtAccTAN = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtAccSTAX = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtAccVAT = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.txtAccName2 = new System.Windows.Forms.TextBox();
		this.txtAccEmail = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtAccContact = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.cmbGroup = new System.Windows.Forms.ComboBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblAccountMainId = new System.Windows.Forms.Label();
		this.txtPr_Bal = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.lblAccountId = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.txtOp_BalOld = new System.Windows.Forms.TextBox();
		this.txtCl_BalOld = new System.Windows.Forms.TextBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.txtAccNameOld = new System.Windows.Forms.TextBox();
		this.lblSocGroupId = new System.Windows.Forms.Label();
		this.btnGrpList = new System.Windows.Forms.Button();
		this.lblGrpName = new System.Windows.Forms.Label();
		this.cmbOpDrCr = new System.Windows.Forms.ComboBox();
		this.cmbPrDrCr = new System.Windows.Forms.ComboBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.lblAccountCode = new System.Windows.Forms.Label();
		this.lblMarName = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.SuspendLayout();
		this.txtAccCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtAccCode;
		System.Drawing.Point location = new System.Drawing.Point(198, 10);
		textBox.Location = location;
		this.txtAccCode.MaxLength = 10;
		this.txtAccCode.Name = "txtAccCode";
		System.Windows.Forms.TextBox textBox2 = this.txtAccCode;
		System.Drawing.Size size = new System.Drawing.Size(319, 22);
		textBox2.Size = size;
		this.txtAccCode.TabIndex = 0;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(154, 13);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(41, 16);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Code";
		this.txtAccName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtAccName;
		location = new System.Drawing.Point(198, 40);
		textBox3.Location = location;
		this.txtAccName.MaxLength = 80;
		this.txtAccName.Name = "txtAccName";
		System.Windows.Forms.TextBox textBox4 = this.txtAccName;
		size = new System.Drawing.Size(319, 22);
		textBox4.Size = size;
		this.txtAccName.TabIndex = 1;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(99, 43);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(96, 16);
		label4.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Account Name";
		this.txtAccName1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAccName1;
		location = new System.Drawing.Point(198, 71);
		textBox5.Location = location;
		this.txtAccName1.MaxLength = 80;
		this.txtAccName1.Name = "txtAccName1";
		System.Windows.Forms.TextBox textBox6 = this.txtAccName1;
		size = new System.Drawing.Size(319, 22);
		textBox6.Size = size;
		this.txtAccName1.TabIndex = 2;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(86, 74);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(109, 16);
		label6.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Name in B/Sheet";
		this.txtOp_Bal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtOp_Bal;
		location = new System.Drawing.Point(198, 182);
		textBox7.Location = location;
		this.txtOp_Bal.Name = "txtOp_Bal";
		System.Windows.Forms.TextBox textBox8 = this.txtOp_Bal;
		size = new System.Drawing.Size(270, 22);
		textBox8.Size = size;
		this.txtOp_Bal.TabIndex = 5;
		this.txtOp_Bal.Text = "0.00";
		this.txtOp_Bal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(83, 183);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(112, 16);
		label8.Size = size;
		this.Label6.TabIndex = 10;
		this.Label6.Text = "Opening Balance";
		this.txtAccAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtAccAdd;
		location = new System.Drawing.Point(198, 270);
		textBox9.Location = location;
		this.txtAccAdd.MaxLength = 255;
		this.txtAccAdd.Name = "txtAccAdd";
		System.Windows.Forms.TextBox textBox10 = this.txtAccAdd;
		size = new System.Drawing.Size(319, 22);
		textBox10.Size = size;
		this.txtAccAdd.TabIndex = 9;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label10;
		location = new System.Drawing.Point(136, 273);
		label9.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label10 = this.Label10;
		size = new System.Drawing.Size(59, 16);
		label10.Size = size;
		this.Label10.TabIndex = 18;
		this.Label10.Text = "Address";
		this.txtAccPAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtAccPAN;
		location = new System.Drawing.Point(198, 366);
		textBox11.Location = location;
		this.txtAccPAN.MaxLength = 20;
		this.txtAccPAN.Name = "txtAccPAN";
		System.Windows.Forms.TextBox textBox12 = this.txtAccPAN;
		size = new System.Drawing.Size(319, 22);
		textBox12.Size = size;
		this.txtAccPAN.TabIndex = 12;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(135, 369);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(60, 16);
		label12.Size = size;
		this.Label11.TabIndex = 20;
		this.Label11.Text = "PAN No.";
		this.txtAccTAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtAccTAN;
		location = new System.Drawing.Point(198, 398);
		textBox13.Location = location;
		this.txtAccTAN.MaxLength = 20;
		this.txtAccTAN.Name = "txtAccTAN";
		System.Windows.Forms.TextBox textBox14 = this.txtAccTAN;
		size = new System.Drawing.Size(319, 22);
		textBox14.Size = size;
		this.txtAccTAN.TabIndex = 13;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label12;
		location = new System.Drawing.Point(135, 401);
		label13.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label14 = this.Label12;
		size = new System.Drawing.Size(60, 16);
		label14.Size = size;
		this.Label12.TabIndex = 22;
		this.Label12.Text = "TAN No.";
		this.txtAccSTAX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtAccSTAX;
		location = new System.Drawing.Point(198, 430);
		textBox15.Location = location;
		this.txtAccSTAX.MaxLength = 25;
		this.txtAccSTAX.Name = "txtAccSTAX";
		System.Windows.Forms.TextBox textBox16 = this.txtAccSTAX;
		size = new System.Drawing.Size(319, 22);
		textBox16.Size = size;
		this.txtAccSTAX.TabIndex = 14;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label13;
		location = new System.Drawing.Point(142, 433);
		label15.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label16 = this.Label13;
		size = new System.Drawing.Size(52, 16);
		label16.Size = size;
		this.Label13.TabIndex = 24;
		this.Label13.Text = "GSTIN.";
		this.txtAccVAT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAccVAT;
		location = new System.Drawing.Point(12, 343);
		textBox17.Location = location;
		this.txtAccVAT.MaxLength = 25;
		this.txtAccVAT.Name = "txtAccVAT";
		System.Windows.Forms.TextBox textBox18 = this.txtAccVAT;
		size = new System.Drawing.Size(13, 22);
		textBox18.Size = size;
		this.txtAccVAT.TabIndex = 15;
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label14;
		location = new System.Drawing.Point(3, 269);
		label17.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label18 = this.Label14;
		size = new System.Drawing.Size(59, 16);
		label18.Size = size;
		this.Label14.TabIndex = 26;
		this.Label14.Text = "VAT No.";
		this.txtAccName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtAccName2;
		location = new System.Drawing.Point(198, 102);
		textBox19.Location = location;
		this.txtAccName2.Name = "txtAccName2";
		System.Windows.Forms.TextBox textBox20 = this.txtAccName2;
		size = new System.Drawing.Size(319, 22);
		textBox20.Size = size;
		this.txtAccName2.TabIndex = 3;
		this.txtAccEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtAccEmail;
		location = new System.Drawing.Point(198, 334);
		textBox21.Location = location;
		this.txtAccEmail.MaxLength = 80;
		this.txtAccEmail.Name = "txtAccEmail";
		System.Windows.Forms.TextBox textBox22 = this.txtAccEmail;
		size = new System.Drawing.Size(319, 22);
		textBox22.Size = size;
		this.txtAccEmail.TabIndex = 11;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label16;
		location = new System.Drawing.Point(136, 337);
		label19.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label20 = this.Label16;
		size = new System.Drawing.Size(59, 16);
		label20.Size = size;
		this.Label16.TabIndex = 30;
		this.Label16.Text = "Email Id.";
		this.txtAccContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtAccContact;
		location = new System.Drawing.Point(198, 302);
		textBox23.Location = location;
		this.txtAccContact.MaxLength = 80;
		this.txtAccContact.Name = "txtAccContact";
		System.Windows.Forms.TextBox textBox24 = this.txtAccContact;
		size = new System.Drawing.Size(319, 22);
		textBox24.Size = size;
		this.txtAccContact.TabIndex = 10;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label17;
		location = new System.Drawing.Point(118, 305);
		label21.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label22 = this.Label17;
		size = new System.Drawing.Size(77, 16);
		label22.Size = size;
		this.Label17.TabIndex = 32;
		this.Label17.Text = "Contact No.";
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(309, 503);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 17;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(185, 503);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 16;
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
		System.Windows.Forms.Label label23 = this.lblAccountMainId;
		location = new System.Drawing.Point(6, 17);
		label23.Location = location;
		this.lblAccountMainId.Name = "lblAccountMainId";
		System.Windows.Forms.Label label24 = this.lblAccountMainId;
		size = new System.Drawing.Size(13, 13);
		label24.Size = size;
		this.lblAccountMainId.TabIndex = 62;
		this.lblAccountMainId.Text = "0";
		this.txtPr_Bal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtPr_Bal;
		location = new System.Drawing.Point(198, 214);
		textBox25.Location = location;
		this.txtPr_Bal.Name = "txtPr_Bal";
		System.Windows.Forms.TextBox textBox26 = this.txtPr_Bal;
		size = new System.Drawing.Size(270, 22);
		textBox26.Size = size;
		this.txtPr_Bal.TabIndex = 7;
		this.txtPr_Bal.Text = "0.00";
		this.txtPr_Bal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label18;
		location = new System.Drawing.Point(76, 215);
		label25.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label26 = this.Label18;
		size = new System.Drawing.Size(119, 16);
		label26.Size = size;
		this.Label18.TabIndex = 63;
		this.Label18.Text = "Previous Year Bal.";
		this.lblAccountId.AutoSize = true;
		System.Windows.Forms.Label label27 = this.lblAccountId;
		location = new System.Drawing.Point(6, 30);
		label27.Location = location;
		this.lblAccountId.Name = "lblAccountId";
		System.Windows.Forms.Label label28 = this.lblAccountId;
		size = new System.Drawing.Size(13, 13);
		label28.Size = size;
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
		System.Windows.Forms.TextBox textBox27 = this.txtOp_BalOld;
		location = new System.Drawing.Point(9, 114);
		textBox27.Location = location;
		this.txtOp_BalOld.Name = "txtOp_BalOld";
		System.Windows.Forms.TextBox textBox28 = this.txtOp_BalOld;
		size = new System.Drawing.Size(13, 20);
		textBox28.Size = size;
		this.txtOp_BalOld.TabIndex = 68;
		this.txtOp_BalOld.Text = "0";
		System.Windows.Forms.TextBox textBox29 = this.txtCl_BalOld;
		location = new System.Drawing.Point(9, 95);
		textBox29.Location = location;
		this.txtCl_BalOld.Name = "txtCl_BalOld";
		System.Windows.Forms.TextBox textBox30 = this.txtCl_BalOld;
		size = new System.Drawing.Size(13, 20);
		textBox30.Size = size;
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
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.txtAccVAT);
		this.grpVisible.Controls.Add(this.Label14);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(533, 84);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(35, 377);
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
		System.Windows.Forms.TextBox textBox31 = this.txtAccNameOld;
		location = new System.Drawing.Point(16, 165);
		textBox31.Location = location;
		this.txtAccNameOld.Name = "txtAccNameOld";
		System.Windows.Forms.TextBox textBox32 = this.txtAccNameOld;
		size = new System.Drawing.Size(13, 20);
		textBox32.Size = size;
		this.txtAccNameOld.TabIndex = 72;
		this.lblSocGroupId.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblSocGroupId;
		location = new System.Drawing.Point(9, 165);
		label29.Location = location;
		this.lblSocGroupId.Name = "lblSocGroupId";
		System.Windows.Forms.Label label30 = this.lblSocGroupId;
		size = new System.Drawing.Size(13, 13);
		label30.Size = size;
		this.lblSocGroupId.TabIndex = 71;
		this.lblSocGroupId.Text = "0";
		System.Windows.Forms.Button button5 = this.btnGrpList;
		location = new System.Drawing.Point(114, 128);
		button5.Location = location;
		this.btnGrpList.Name = "btnGrpList";
		System.Windows.Forms.Button button6 = this.btnGrpList;
		size = new System.Drawing.Size(75, 31);
		button6.Size = size;
		this.btnGrpList.TabIndex = 4;
		this.btnGrpList.Text = "Group List";
		this.btnGrpList.UseVisualStyleBackColor = true;
		this.lblGrpName.AutoSize = true;
		this.lblGrpName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.lblGrpName;
		location = new System.Drawing.Point(195, 135);
		label31.Location = location;
		this.lblGrpName.Name = "lblGrpName";
		System.Windows.Forms.Label label32 = this.lblGrpName;
		size = new System.Drawing.Size(85, 16);
		label32.Size = size;
		this.lblGrpName.TabIndex = 73;
		this.lblGrpName.Text = "Group Name";
		this.cmbOpDrCr.DisplayMember = "1";
		this.cmbOpDrCr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbOpDrCr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbOpDrCr.FormattingEnabled = true;
		this.cmbOpDrCr.Items.AddRange(new object[2] { "Dr.", "Cr." });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbOpDrCr;
		location = new System.Drawing.Point(474, 181);
		comboBox3.Location = location;
		this.cmbOpDrCr.Name = "cmbOpDrCr";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbOpDrCr;
		size = new System.Drawing.Size(51, 24);
		comboBox4.Size = size;
		this.cmbOpDrCr.TabIndex = 6;
		this.cmbOpDrCr.ValueMember = "1";
		this.cmbPrDrCr.DisplayMember = "1";
		this.cmbPrDrCr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPrDrCr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPrDrCr.FormattingEnabled = true;
		this.cmbPrDrCr.Items.AddRange(new object[2] { "Dr.", "Cr." });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbPrDrCr;
		location = new System.Drawing.Point(474, 212);
		comboBox5.Location = location;
		this.cmbPrDrCr.Name = "cmbPrDrCr";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbPrDrCr;
		size = new System.Drawing.Size(51, 24);
		comboBox6.Size = size;
		this.cmbPrDrCr.TabIndex = 8;
		this.cmbPrDrCr.ValueMember = "1";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(375, 504);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button8.Size = size;
		this.Button2.TabIndex = 84;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.lblAccountCode.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblAccountCode;
		location = new System.Drawing.Point(542, 34);
		label33.Location = location;
		this.lblAccountCode.Name = "lblAccountCode";
		System.Windows.Forms.Label label34 = this.lblAccountCode;
		size = new System.Drawing.Size(13, 13);
		label34.Size = size;
		this.lblAccountCode.TabIndex = 74;
		this.lblAccountCode.Text = "0";
		this.lblMarName.AutoSize = true;
		this.lblMarName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.lblMarName;
		location = new System.Drawing.Point(88, 104);
		label35.Location = location;
		this.lblMarName.Name = "lblMarName";
		System.Windows.Forms.Label label36 = this.lblMarName;
		size = new System.Drawing.Size(105, 16);
		label36.Size = size;
		this.lblMarName.TabIndex = 86;
		this.lblMarName.Text = "Name in Marathi";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(593, 566);
		this.ClientSize = size;
		this.Controls.Add(this.lblMarName);
		this.Controls.Add(this.lblAccountCode);
		this.Controls.Add(this.cmbPrDrCr);
		this.Controls.Add(this.cmbOpDrCr);
		this.Controls.Add(this.lblGrpName);
		this.Controls.Add(this.btnGrpList);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.txtPr_Bal);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtAccContact);
		this.Controls.Add(this.txtAccName2);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.txtAccEmail);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.txtAccSTAX);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.txtAccTAN);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.txtAccPAN);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.txtAccAdd);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.txtOp_Bal);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtAccName1);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtAccName);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtAccCode);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAccountDetailDirect";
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

	private void frmAccountDetailDirect_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAccountDetailDirect_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		cmbOpDrCr.Text = "Dr.";
		cmbPrDrCr.Text = "Dr.";
		if (Operators.CompareString(Constant.SocMarathi, "Y", false) == 0)
		{
			lblMarName.Visible = true;
			txtAccName2.Visible = true;
		}
		else
		{
			lblMarName.Visible = false;
			txtAccName2.Visible = false;
		}
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocGroup order by GrpMainId asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocGroup");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		cmbGroup.DataSource = dataTable;
		cmbGroup.DisplayMember = "GrpName";
		cmbGroup.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		checked
		{
			if (Operators.CompareString(btnSave.Text.Trim(), "&Save", false) != 0)
			{
				int num = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(lblAccountCode.Text, MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[7].Value.ToString().Trim(), false) == 0)
					{
						lblAccountMainId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[0].Value);
						lblAccountId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[5].Value);
						txtAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[7].Value.ToString();
						txtAccName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[8].Value.ToString();
						txtAccNameOld.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[8].Value.ToString();
						txtAccName1.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[9].Value.ToString();
						txtAccName2.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[10].Value.ToString();
						cmbGroup.SelectedValue = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[2].Value);
						lblGrpName.Text = cmbGroup.Text;
						TextBox textBox = txtOp_Bal;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[1];
						object[] array2 = array;
						DataGridViewCell dataGridViewCell = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[11];
						array2[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
						object[] array3 = array;
						object[] array4 = array3;
						bool[] array5 = new bool[1] { true };
						object obj = NewLateBinding.LateGet((object)null, typeFromHandle, "Abs", array4, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						textBox.Text = Conversions.ToString(obj);
						TextBox textBox2 = txtPr_Bal;
						Type typeFromHandle2 = typeof(Math);
						array3 = new object[1];
						object[] array6 = array3;
						dataGridViewCell = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[15];
						array6[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
						array = array3;
						object[] array7 = array;
						array5 = new bool[1] { true };
						object obj2 = NewLateBinding.LateGet((object)null, typeFromHandle2, "Abs", array7, (string[])null, (Type[])null, array5);
						if (array5[0])
						{
							dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array[0]);
						}
						textBox2.Text = Conversions.ToString(obj2);
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[11].Value)) < 0.0)
						{
							cmbOpDrCr.Text = "Cr.";
						}
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[15].Value)) < 0.0)
						{
							cmbPrDrCr.Text = "Cr.";
						}
						txtOp_BalOld.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[11].Value);
						txtCl_BalOld.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[14].Value);
						txtAccAdd.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[16].Value.ToString();
						txtAccPAN.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[17].Value.ToString();
						txtAccTAN.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[18].Value.ToString();
						txtAccSTAX.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[19].Value.ToString();
						txtAccVAT.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[20].Value.ToString();
						txtAccContact.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[21].Value.ToString();
						txtAccEmail.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[22].Value.ToString();
						if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
						{
							txtAccCode.Enabled = false;
							txtAccName.Enabled = false;
							txtAccNameOld.Enabled = false;
							txtAccName1.Enabled = false;
							txtAccName2.Enabled = false;
							cmbGroup.Enabled = false;
							txtOp_Bal.Enabled = false;
							txtPr_Bal.Enabled = false;
							cmbOpDrCr.Enabled = false;
							cmbPrDrCr.Enabled = false;
							txtOp_BalOld.Enabled = false;
							txtCl_BalOld.Enabled = false;
							txtAccAdd.Enabled = false;
							txtAccPAN.Enabled = false;
							txtAccTAN.Enabled = false;
							txtAccSTAX.Enabled = false;
							txtAccVAT.Enabled = false;
							txtAccContact.Enabled = false;
							txtAccEmail.Enabled = false;
							btnGrpList.Enabled = false;
						}
					}
					num2++;
				}
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f7: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		checked
		{
			if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
			{
				if (!Versioned.IsNumeric((object)txtOp_Bal.Text))
				{
					Interaction.MsgBox((object)"Invalid Input", (MsgBoxStyle)0, (object)null);
					txtOp_Bal.Focus();
					return;
				}
				if (Conversion.Val(txtOp_Bal.Text) < 0.0)
				{
					Interaction.MsgBox((object)"Invalid Input", (MsgBoxStyle)0, (object)null);
					txtOp_Bal.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtPr_Bal.Text))
				{
					Interaction.MsgBox((object)"Invalid Input", (MsgBoxStyle)0, (object)null);
					txtPr_Bal.Focus();
					return;
				}
				if (Conversion.Val(txtPr_Bal.Text) < 0.0)
				{
					Interaction.MsgBox((object)"Invalid Input", (MsgBoxStyle)0, (object)null);
					txtPr_Bal.Focus();
					return;
				}
				if (Operators.CompareString(txtAccCode.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtAccCode.Focus();
					return;
				}
				if (Operators.CompareString(txtAccName.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtAccName.Focus();
					return;
				}
				if (Operators.CompareString(txtAccCode.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtAccCode.Focus();
					return;
				}
				if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
				{
					int num = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Operators.CompareString(txtAccCode.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num2].Cells[7].Value.ToString().Trim(), false) == 0)
						{
							Interaction.MsgBox((object)"Duplicate Account Code", (MsgBoxStyle)0, (object)null);
							txtAccCode.Focus();
							return;
						}
						num2++;
					}
					CommaConvert();
					if (Operators.CompareString(cmbOpDrCr.Text, "Cr.", false) == 0)
					{
						txtOp_Bal.Text = Conversions.ToString(0.0 - Conversions.ToDouble(txtOp_Bal.Text));
					}
					if (Operators.CompareString(cmbPrDrCr.Text, "Cr.", false) == 0)
					{
						txtPr_Bal.Text = Conversions.ToString(0.0 - Conversions.ToDouble(txtPr_Bal.Text));
					}
					if (Operators.CompareString(txtAccName1.Text, "", false) == 0)
					{
						txtAccName1.Text = txtAccName.Text;
					}
					if (Operators.CompareString(txtAccName2.Text, "", false) == 0)
					{
						txtAccName2.Text = txtAccName.Text;
					}
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocAccountMain (SocAccountType, SocSubGroupId, SocGroupId, GrpMainId) values (1,'", DataGridView1.CurrentRow.Cells[0].Value), (object)"','"), DataGridView1.CurrentRow.Cells[3].Value), (object)"','"), DataGridView1.CurrentRow.Cells[2].Value), (object)"')"));
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Insert Into SocAccount (AccCode, AccName, AccName1, AccName2, Op_Bal, Tr_Db, Tr_Cr, Cl_Bal, Pr_Bal, AccAdd, AccPAN, AccTAN, AccSTAX, AccVAT, AccContact, AccEmail ) values ('" + txtAccCode.Text.Trim() + "','" + txtAccName.Text.Trim() + "','" + txtAccName1.Text.Trim() + "','" + txtAccName2.Text.Trim() + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtOp_Bal.Text.Trim()), 2)) + "',0,0,'" + Conversions.ToString(Math.Round(Conversion.Val(txtOp_Bal.Text.Trim()), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtPr_Bal.Text.Trim()), 2)) + "','" + txtAccAdd.Text.Trim() + "','" + txtAccPAN.Text.Trim() + "','" + txtAccTAN.Text.Trim() + "','" + txtAccSTAX.Text.Trim() + "','" + txtAccVAT.Text.Trim() + "','" + txtAccContact.Text.Trim() + "','" + txtAccEmail.Text.Trim() + "')";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocAccountMain order by SocAccountMainId asc", oleDbConnection);
					DataTable dataTable = new DataTable("SocAccountMain");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView2.DataSource = dataTable;
					lblAccountMainId.Text = Conversions.ToString((from DataGridViewRow T in DataGridView2.Rows
						select Conversions.ToInteger(T.Cells["SocAccountMainId"].Value)).Max());
					OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocAccount order by SocAccId asc", oleDbConnection);
					DataTable dataTable2 = new DataTable("SocAccount");
					oleDbDataAdapter2.Fill(dataTable2);
					DataGridView3.DataSource = dataTable2;
					lblAccountId.Text = Conversions.ToString((from DataGridViewRow T in DataGridView3.Rows
						select Conversions.ToInteger(T.Cells["SocAccId"].Value)).Max());
					cmdText = "update SocAccount set SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + " where SocAccId =" + Conversions.ToString(Conversion.Val(lblAccountId.Text.Trim())) + "";
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Insert Into SocDescRep (AccId) values (" + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + ")";
					oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					int num5 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Operators.CompareString(txtAccCode.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num6].Cells[7].Value.ToString().Trim(), false) == 0 && Operators.CompareString(lblAccountId.Text, MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num6].Cells[5].Value.ToString().Trim(), false) != 0)
						{
							Interaction.MsgBox((object)"Duplicate Account Code", (MsgBoxStyle)0, (object)null);
							txtAccCode.Focus();
							return;
						}
						num6++;
					}
					CommaConvert();
					if (Operators.CompareString(cmbOpDrCr.Text, "Cr.", false) == 0)
					{
						txtOp_Bal.Text = Conversions.ToString(0.0 - Conversions.ToDouble(txtOp_Bal.Text));
					}
					if (Operators.CompareString(cmbPrDrCr.Text, "Cr.", false) == 0)
					{
						txtPr_Bal.Text = Conversions.ToString(0.0 - Conversions.ToDouble(txtPr_Bal.Text));
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText2 = "update SocAccount set AccCode = '" + txtAccCode.Text.Trim() + "', AccName = '" + txtAccName.Text.Trim() + "', AccName1 = '" + txtAccName1.Text.Trim() + "', AccName2 = '" + txtAccName2.Text.Trim() + "', Op_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(txtOp_Bal.Text.Trim()), 2)) + "', Cl_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(txtCl_BalOld.Text.Trim()), 2) + Math.Round(Conversion.Val(txtOp_Bal.Text.Trim()), 2) - Math.Round(Conversion.Val(txtOp_BalOld.Text.Trim()), 2)) + "', Pr_Bal = '" + Conversions.ToString(Math.Round(Conversion.Val(txtPr_Bal.Text.Trim()), 2)) + "', AccAdd = '" + txtAccAdd.Text.Trim() + "', AccPAN = '" + txtAccPAN.Text.Trim() + "', AccTAN = '" + txtAccTAN.Text.Trim() + "', AccSTAX = '" + txtAccSTAX.Text.Trim() + "', AccVAT = '" + txtAccVAT.Text.Trim() + "', AccContact = '" + txtAccContact.Text.Trim() + "', AccEmail = '" + txtAccEmail.Text.Trim() + "' where SocAccId =" + Conversions.ToString(Conversion.Val(lblAccountId.Text.Trim())) + "";
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccountMain set SocSubGroupId = '", DataGridView1.CurrentRow.Cells[0].Value), (object)"', SocGroupId = '"), DataGridView1.CurrentRow.Cells[3].Value), (object)"', GrpMainId = '"), DataGridView1.CurrentRow.Cells[2].Value), (object)"'  where SocAccountMainId ="), (object)Conversion.Val(lblAccountMainId.Text.Trim())), (object)""));
					OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand5.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = "update SocTran set AccName = '" + txtAccName.Text.Trim() + "' where AccName = '" + txtAccNameOld.Text.Trim() + "' and SocAccountMainId =" + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + "";
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand6.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
				{
					if (Operators.CompareString(cmbOpDrCr.Text, "Cr.", false) == 0)
					{
						txtOp_Bal.Text = Conversions.ToString(0.0 - Conversions.ToDouble(txtOp_Bal.Text));
					}
					if (Operators.CompareString(cmbPrDrCr.Text, "Cr.", false) == 0)
					{
						txtPr_Bal.Text = Conversions.ToString(0.0 - Conversions.ToDouble(txtPr_Bal.Text));
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.* FROM SocTran WHERE SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblAccountMainId.Text)) + " order by SocAccountMainId asc", oleDbConnection3);
					DataTable dataTable3 = new DataTable("SocTran");
					string text = "N";
					oleDbDataAdapter3.Fill(dataTable3);
					DataGridView1.DataSource = dataTable3;
					DataGridView1.ReadOnly = true;
					DataGridView1.RowHeadersVisible = false;
					DataGridView1.AllowUserToAddRows = false;
					if (DataGridView1.RowCount >= 1)
					{
						Interaction.MsgBox((object)"Cannot Delete Account related with Transaction", (MsgBoxStyle)0, (object)null);
						text = "Y";
					}
					OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection3);
					DataTable dataTable4 = new DataTable("SocInfo");
					oleDbDataAdapter4.Fill(dataTable4);
					DataGridView2.DataSource = dataTable4;
					DataGridView2.ReadOnly = true;
					DataGridView2.RowHeadersVisible = false;
					DataGridView2.AllowUserToAddRows = false;
					if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(lblAccountMainId.Text), DataGridView2.Rows[0].Cells[4].Value, false))
					{
						Interaction.MsgBox((object)"Cannot Delete, remove from Defalt Interest code in society master", (MsgBoxStyle)0, (object)null);
						text = "Y";
					}
					OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocBillSetting WHERE SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblAccountMainId.Text)) + " order by SocAccountMainId asc", oleDbConnection3);
					DataTable dataTable5 = new DataTable("SocBillSetting");
					oleDbDataAdapter5.Fill(dataTable5);
					DataGridView4.DataSource = dataTable5;
					DataGridView4.ReadOnly = true;
					DataGridView4.RowHeadersVisible = false;
					DataGridView4.AllowUserToAddRows = false;
					if (DataGridView4.RowCount >= 1)
					{
						Interaction.MsgBox((object)"Cannot Delete, remove from Bill Setting", (MsgBoxStyle)0, (object)null);
						text = "Y";
					}
					if (Operators.CompareString(text, "N", false) == 0)
					{
						string cmdText3 = "Delete From SocAccount where SocAccId =" + Conversions.ToString(Conversion.Val(lblAccountId.Text.Trim())) + "";
						OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand7.ExecuteNonQuery();
						oleDbConnection3.Close();
						cmdText3 = "Delete From SocAccountMain where SocAccountMainId =" + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + "";
						OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand8.ExecuteNonQuery();
						oleDbConnection3.Close();
						cmdText3 = "Delete From SocDescRep where AccId =" + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + "";
						oleDbCommand8 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand8.ExecuteNonQuery();
						oleDbConnection3.Close();
					}
				}
			}
			Close();
		}
	}

	public DataSet CommaConvert()
	{
		txtAccCode.Text = txtAccCode.Text.ToString().Replace("'", "''");
		txtAccName.Text = txtAccName.Text.ToString().Replace("'", "''");
		txtAccNameOld.Text = txtAccNameOld.Text.ToString().Replace("'", "''");
		txtAccName1.Text = txtAccName1.Text.ToString().Replace("'", "''");
		txtAccName2.Text = txtAccName2.Text.ToString().Replace("'", "''");
		txtAccAdd.Text = txtAccAdd.Text.ToString().Replace("'", "''");
		txtAccPAN.Text = txtAccPAN.Text.ToString().Replace("'", "''");
		txtAccTAN.Text = txtAccTAN.Text.ToString().Replace("'", "''");
		txtAccSTAX.Text = txtAccSTAX.Text.ToString().Replace("'", "''");
		txtAccVAT.Text = txtAccVAT.Text.ToString().Replace("'", "''");
		txtAccContact.Text = txtAccContact.Text.ToString().Replace("'", "''");
		txtAccEmail.Text = txtAccEmail.Text.ToString().Replace("'", "''");
		DataSet result = default(DataSet);
		return result;
	}

	private void btnGrpList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAllGroup.lblGroupId.Text = Conversions.ToString(cmbGroup.SelectedValue);
		MyProject.Forms.frmAllGroup.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmAllGroup.lblSelectStat.Text, "Yes", false) == 0)
		{
			cmbGroup.SelectedValue = MyProject.Forms.frmAllGroup.lblGroupId.Text;
			lblGrpName.Text = MyProject.Forms.frmAllGroup.lblGroupName.Text;
			txtOp_Bal.Focus();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtOp_Bal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbOpDrCr.Focus();
		}
	}

	private void txtOp_Bal_Validated(object sender, EventArgs e)
	{
		txtOp_Bal.Text = Conversion.Val(txtOp_Bal.Text).ToString("0.00");
	}

	private void txtPr_Bal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbPrDrCr.Focus();
		}
	}

	private void txtPr_Bal_Validated(object sender, EventArgs e)
	{
		txtPr_Bal.Text = Conversion.Val(txtPr_Bal.Text).ToString("0.00");
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtAccCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccName.Focus();
		}
	}

	private void txtAccName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccName1.Focus();
		}
	}

	private void txtAccName1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				btnGrpList.Focus();
			}
			else
			{
				txtOp_Bal.Focus();
			}
		}
	}

	private void cmbOpDrCr_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPr_Bal.Focus();
		}
	}

	private void cmbPrDrCr_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccAdd.Focus();
		}
	}

	private void txtAccAdd_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccContact.Focus();
		}
	}

	private void txtAccEmail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccPAN.Focus();
		}
	}

	private void txtAccContact_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccEmail.Focus();
		}
	}

	private void txtAccPAN_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccTAN.Focus();
		}
	}

	private void txtAccTAN_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccSTAX.Focus();
		}
	}

	private void txtAccSTAX_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccVAT.Focus();
		}
	}

	private void txtAccVAT_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
