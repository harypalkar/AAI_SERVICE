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
public class frmMemReceiptDetailDirect : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("lblReferenceNo")]
	private Label _lblReferenceNo;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("lblFlatType")]
	private Label _lblFlatType;

	[AccessedThroughProperty("lblMemName")]
	private Label _lblMemName;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("txtPrinAmount")]
	private TextBox _txtPrinAmount;

	[AccessedThroughProperty("txtIntAmount")]
	private TextBox _txtIntAmount;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtPart2")]
	private TextBox _txtPart2;

	[AccessedThroughProperty("txtPart3")]
	private TextBox _txtPart3;

	[AccessedThroughProperty("txtPart1")]
	private TextBox _txtPart1;

	[AccessedThroughProperty("txtBankName")]
	private TextBox _txtBankName;

	[AccessedThroughProperty("txtChqDate")]
	private TextBox _txtChqDate;

	[AccessedThroughProperty("txtChqNo")]
	private TextBox _txtChqNo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("lblTranId")]
	private Label _lblTranId;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("txtIntAmountOld")]
	private TextBox _txtIntAmountOld;

	[AccessedThroughProperty("txtPrinAmountOld")]
	private TextBox _txtPrinAmountOld;

	[AccessedThroughProperty("txtAmountOld")]
	private TextBox _txtAmountOld;

	[AccessedThroughProperty("txtCashBankOld")]
	private TextBox _txtCashBankOld;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("lblBldg")]
	private Label _lblBldg;

	[AccessedThroughProperty("lblWing")]
	private Label _lblWing;

	[AccessedThroughProperty("lblFlatNo")]
	private Label _lblFlatNo;

	[AccessedThroughProperty("lblMemCode")]
	private Label _lblMemCode;

	[AccessedThroughProperty("lblMemId")]
	private Label _lblMemId;

	[AccessedThroughProperty("lblMSubGroupId")]
	private Label _lblMSubGroupId;

	[AccessedThroughProperty("lblMGroupId")]
	private Label _lblMGroupId;

	[AccessedThroughProperty("lblMMainGroupId")]
	private Label _lblMMainGroupId;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("cmbBillNo")]
	private ComboBox _cmbBillNo;

	[AccessedThroughProperty("txtBillNo")]
	private TextBox _txtBillNo;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("grpMemBal")]
	private GroupBox _grpMemBal;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtInstName")]
	private TextBox _txtInstName;

	[AccessedThroughProperty("gpAccount")]
	private GroupBox _gpAccount;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtMemCode")]
	private TextBox _txtMemCode;

	[AccessedThroughProperty("gpMember")]
	private GroupBox _gpMember;

	[AccessedThroughProperty("lblOldTranNo")]
	private Label _lblOldTranNo;

	[AccessedThroughProperty("btnTotal")]
	private Button _btnTotal;

	[AccessedThroughProperty("btnBalInt")]
	private Button _btnBalInt;

	[AccessedThroughProperty("btnBalPrin")]
	private Button _btnBalPrin;

	[AccessedThroughProperty("mtxtClearDate")]
	private MaskedTextBox _mtxtClearDate;

	[AccessedThroughProperty("lblTranStat")]
	private Label _lblTranStat;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtReferenceNo")]
	private TextBox _txtReferenceNo;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("btnHide")]
	private Button _btnHide;

	[AccessedThroughProperty("btnShow")]
	private Button _btnShow;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("lblTranNo")]
	private Label _lblTranNo;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("txtAccCode")]
	private TextBox _txtAccCode;

	[AccessedThroughProperty("btnlistAccount")]
	private Button _btnlistAccount;

	[AccessedThroughProperty("lblAccountName")]
	private Label _lblAccountName;

	[AccessedThroughProperty("txtCashBank")]
	private TextBox _txtCashBank;

	[AccessedThroughProperty("lblAccountMainId")]
	private Label _lblAccountMainId;

	[AccessedThroughProperty("lblSubGroupId")]
	private Label _lblSubGroupId;

	[AccessedThroughProperty("lblGroupId")]
	private Label _lblGroupId;

	[AccessedThroughProperty("lblMainGroupId")]
	private Label _lblMainGroupId;

	[AccessedThroughProperty("lblAccCode")]
	private Label _lblAccCode;

	private double clbal;

	private double clprin;

	private double clint;

	private string vbkname;

	private string VNInstName;

	private string VNChqNo;

	private string VNChqDate;

	private string VNBankName;

	private string VNPart1;

	private string VNPart2;

	private string VNPart3;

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
			EventHandler value2 = txtNo_TextChanged;
			EventHandler value3 = txtNo_LostFocus;
			KeyEventHandler value4 = txtNo_KeyDown;
			if (_txtNo != null)
			{
				_txtNo.TextChanged -= value2;
				_txtNo.LostFocus -= value3;
				_txtNo.KeyDown -= value4;
			}
			_txtNo = value;
			if (_txtNo != null)
			{
				_txtNo.TextChanged += value2;
				_txtNo.LostFocus += value3;
				_txtNo.KeyDown += value4;
			}
		}
	}

	internal virtual Label lblReferenceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReferenceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReferenceNo = value;
		}
	}

	internal virtual MaskedTextBox mtxtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtDate_KeyDown;
			EventHandler value3 = mtxtDate_Validated;
			EventHandler value4 = mtxtDate_GotFocus;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown -= value2;
				_mtxtDate.Validated -= value3;
				_mtxtDate.GotFocus -= value4;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown += value2;
				_mtxtDate.Validated += value3;
				_mtxtDate.GotFocus += value4;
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

	internal virtual ComboBox cmbCashbank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCashbank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbCashbank_KeyDown;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown -= value2;
			}
			_cmbCashbank = value;
			if (_cmbCashbank != null)
			{
				_cmbCashbank.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblFlatType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFlatType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFlatType = value;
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
			EventHandler value2 = txtAmount_Validated;
			EventHandler value3 = txtAmount_LostFocus;
			KeyEventHandler value4 = txtAmount_KeyDown;
			if (_txtAmount != null)
			{
				_txtAmount.Validated -= value2;
				_txtAmount.LostFocus -= value3;
				_txtAmount.KeyDown -= value4;
			}
			_txtAmount = value;
			if (_txtAmount != null)
			{
				_txtAmount.Validated += value2;
				_txtAmount.LostFocus += value3;
				_txtAmount.KeyDown += value4;
			}
		}
	}

	internal virtual TextBox txtPrinAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrinAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPrinAmount_Validated;
			KeyEventHandler value3 = txtPrinAmount_KeyDown;
			if (_txtPrinAmount != null)
			{
				_txtPrinAmount.Validated -= value2;
				_txtPrinAmount.KeyDown -= value3;
			}
			_txtPrinAmount = value;
			if (_txtPrinAmount != null)
			{
				_txtPrinAmount.Validated += value2;
				_txtPrinAmount.KeyDown += value3;
			}
		}
	}

	internal virtual TextBox txtIntAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtIntAmount_Validated;
			KeyEventHandler value3 = txtIntAmount_KeyDown;
			if (_txtIntAmount != null)
			{
				_txtIntAmount.Validated -= value2;
				_txtIntAmount.KeyDown -= value3;
			}
			_txtIntAmount = value;
			if (_txtIntAmount != null)
			{
				_txtIntAmount.Validated += value2;
				_txtIntAmount.KeyDown += value3;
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

	internal virtual TextBox txtPart2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPart2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPart2_KeyDown;
			if (_txtPart2 != null)
			{
				_txtPart2.KeyDown -= value2;
			}
			_txtPart2 = value;
			if (_txtPart2 != null)
			{
				_txtPart2.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPart3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPart3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPart3_KeyDown;
			if (_txtPart3 != null)
			{
				_txtPart3.KeyDown -= value2;
			}
			_txtPart3 = value;
			if (_txtPart3 != null)
			{
				_txtPart3.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPart1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPart1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPart1_KeyDown;
			if (_txtPart1 != null)
			{
				_txtPart1.KeyDown -= value2;
			}
			_txtPart1 = value;
			if (_txtPart1 != null)
			{
				_txtPart1.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtBankName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBankName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBankName_KeyDown;
			if (_txtBankName != null)
			{
				_txtBankName.KeyDown -= value2;
			}
			_txtBankName = value;
			if (_txtBankName != null)
			{
				_txtBankName.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtChqDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtChqDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtChqDate_KeyDown;
			if (_txtChqDate != null)
			{
				_txtChqDate.KeyDown -= value2;
			}
			_txtChqDate = value;
			if (_txtChqDate != null)
			{
				_txtChqDate.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtChqNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtChqNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtChqNo_KeyDown;
			if (_txtChqNo != null)
			{
				_txtChqNo.KeyDown -= value2;
			}
			_txtChqNo = value;
			if (_txtChqNo != null)
			{
				_txtChqNo.KeyDown += value2;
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

	internal virtual Label lblTranId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTranId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTranId = value;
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

	internal virtual TextBox txtIntAmountOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntAmountOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIntAmountOld = value;
		}
	}

	internal virtual TextBox txtPrinAmountOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrinAmountOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrinAmountOld = value;
		}
	}

	internal virtual TextBox txtAmountOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmountOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAmountOld = value;
		}
	}

	internal virtual TextBox txtCashBankOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashBankOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashBankOld = value;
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

	internal virtual Label lblBldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBldg = value;
		}
	}

	internal virtual Label lblWing
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWing = value;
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

	internal virtual Label lblMemCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemCode = value;
		}
	}

	internal virtual Label lblMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemId = value;
		}
	}

	internal virtual Label lblMSubGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMSubGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMSubGroupId = value;
		}
	}

	internal virtual Label lblMGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMGroupId = value;
		}
	}

	internal virtual Label lblMMainGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMMainGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMMainGroupId = value;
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

	internal virtual DataGridView DataGridView5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView5 = value;
		}
	}

	internal virtual ComboBox cmbBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbBillNo_SelectedIndexChanged;
			KeyEventHandler value3 = cmbBillNo_KeyDown;
			if (_cmbBillNo != null)
			{
				_cmbBillNo.SelectedIndexChanged -= value2;
				_cmbBillNo.KeyDown -= value3;
			}
			_cmbBillNo = value;
			if (_cmbBillNo != null)
			{
				_cmbBillNo.SelectedIndexChanged += value2;
				_cmbBillNo.KeyDown += value3;
			}
		}
	}

	internal virtual TextBox txtBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBillNo_KeyDown;
			if (_txtBillNo != null)
			{
				_txtBillNo.KeyDown -= value2;
			}
			_txtBillNo = value;
			if (_txtBillNo != null)
			{
				_txtBillNo.KeyDown += value2;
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

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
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

	internal virtual GroupBox grpMemBal
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemBal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemBal = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual TextBox txtInstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtInstName_KeyDown;
			if (_txtInstName != null)
			{
				_txtInstName.KeyDown -= value2;
			}
			_txtInstName = value;
			if (_txtInstName != null)
			{
				_txtInstName.KeyDown += value2;
			}
		}
	}

	internal virtual GroupBox gpAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _gpAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gpAccount = value;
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

	internal virtual RadioButton rb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rb1_Click;
			if (_rb1 != null)
			{
				_rb1.Click -= value2;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.Click += value2;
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

	internal virtual TextBox txtMemCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMemCode_Validated;
			KeyEventHandler value3 = txtMemCode_KeyDown;
			if (_txtMemCode != null)
			{
				_txtMemCode.Validated -= value2;
				_txtMemCode.KeyDown -= value3;
			}
			_txtMemCode = value;
			if (_txtMemCode != null)
			{
				_txtMemCode.Validated += value2;
				_txtMemCode.KeyDown += value3;
			}
		}
	}

	internal virtual GroupBox gpMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _gpMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gpMember = value;
		}
	}

	internal virtual Label lblOldTranNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOldTranNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOldTranNo = value;
		}
	}

	internal virtual Button btnTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnTotal = value;
		}
	}

	internal virtual Button btnBalInt
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBalInt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnBalInt = value;
		}
	}

	internal virtual Button btnBalPrin
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBalPrin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnBalPrin = value;
		}
	}

	internal virtual MaskedTextBox mtxtClearDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtClearDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtClearDate = value;
		}
	}

	internal virtual Label lblTranStat
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTranStat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTranStat = value;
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

	internal virtual TextBox txtReferenceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReferenceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtReferenceNo_Validated;
			KeyEventHandler value3 = txtReferenceNo_KeyDown;
			if (_txtReferenceNo != null)
			{
				_txtReferenceNo.Validated -= value2;
				_txtReferenceNo.KeyDown -= value3;
			}
			_txtReferenceNo = value;
			if (_txtReferenceNo != null)
			{
				_txtReferenceNo.Validated += value2;
				_txtReferenceNo.KeyDown += value3;
			}
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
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

	internal virtual DataGridView DataGridView6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView6 = value;
		}
	}

	internal virtual Button btnHide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHide_Click;
			if (_btnHide != null)
			{
				_btnHide.Click -= value2;
			}
			_btnHide = value;
			if (_btnHide != null)
			{
				_btnHide.Click += value2;
			}
		}
	}

	internal virtual Button btnShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShow_Click;
			if (_btnShow != null)
			{
				_btnShow.Click -= value2;
			}
			_btnShow = value;
			if (_btnShow != null)
			{
				_btnShow.Click += value2;
			}
		}
	}

	internal virtual DataGridView DataGridView7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView7 = value;
		}
	}

	internal virtual DataGridView DataGridView8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView8 = value;
		}
	}

	internal virtual Label lblTranNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTranNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTranNo = value;
		}
	}

	internal virtual DataGridView DataGridView9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView9 = value;
		}
	}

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
			EventHandler value2 = txtAccCode_Validated;
			if (_txtAccCode != null)
			{
				_txtAccCode.Validated -= value2;
			}
			_txtAccCode = value;
			if (_txtAccCode != null)
			{
				_txtAccCode.Validated += value2;
			}
		}
	}

	internal virtual Button btnlistAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnlistAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnlistAccount_Click;
			if (_btnlistAccount != null)
			{
				_btnlistAccount.Click -= value2;
			}
			_btnlistAccount = value;
			if (_btnlistAccount != null)
			{
				_btnlistAccount.Click += value2;
			}
		}
	}

	internal virtual Label lblAccountName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountName = value;
		}
	}

	internal virtual TextBox txtCashBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashBank = value;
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

	internal virtual Label lblSubGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubGroupId = value;
		}
	}

	internal virtual Label lblGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroupId = value;
		}
	}

	internal virtual Label lblMainGroupId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMainGroupId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMainGroupId = value;
		}
	}

	internal virtual Label lblAccCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode = value;
		}
	}

	[DebuggerNonUserCode]
	public frmMemReceiptDetailDirect()
	{
		base.KeyDown += frmMemReceiptDetailDirect_KeyDown;
		base.Load += frmMemReceiptDetailDirect_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemReceiptDetailDirect));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.lblReferenceNo = new System.Windows.Forms.Label();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.lblFlatType = new System.Windows.Forms.Label();
		this.lblMemName = new System.Windows.Forms.Label();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.txtPrinAmount = new System.Windows.Forms.TextBox();
		this.txtIntAmount = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtPart2 = new System.Windows.Forms.TextBox();
		this.txtPart3 = new System.Windows.Forms.TextBox();
		this.txtPart1 = new System.Windows.Forms.TextBox();
		this.txtBankName = new System.Windows.Forms.TextBox();
		this.txtChqDate = new System.Windows.Forms.TextBox();
		this.txtChqNo = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblTranId = new System.Windows.Forms.Label();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.txtIntAmountOld = new System.Windows.Forms.TextBox();
		this.txtPrinAmountOld = new System.Windows.Forms.TextBox();
		this.txtAmountOld = new System.Windows.Forms.TextBox();
		this.txtCashBankOld = new System.Windows.Forms.TextBox();
		this.btnList = new System.Windows.Forms.Button();
		this.lblBldg = new System.Windows.Forms.Label();
		this.lblWing = new System.Windows.Forms.Label();
		this.lblFlatNo = new System.Windows.Forms.Label();
		this.lblMemCode = new System.Windows.Forms.Label();
		this.lblMemId = new System.Windows.Forms.Label();
		this.lblMSubGroupId = new System.Windows.Forms.Label();
		this.lblMGroupId = new System.Windows.Forms.Label();
		this.lblMMainGroupId = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.lblTranNo = new System.Windows.Forms.Label();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lblTranStat = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.mtxtClearDate = new System.Windows.Forms.MaskedTextBox();
		this.lblOldTranNo = new System.Windows.Forms.Label();
		this.lblType = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbBillNo = new System.Windows.Forms.ComboBox();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.grpMemBal = new System.Windows.Forms.GroupBox();
		this.btnTotal = new System.Windows.Forms.Button();
		this.btnBalInt = new System.Windows.Forms.Button();
		this.btnBalPrin = new System.Windows.Forms.Button();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtReferenceNo = new System.Windows.Forms.TextBox();
		this.gpMember = new System.Windows.Forms.GroupBox();
		this.txtMemCode = new System.Windows.Forms.TextBox();
		this.gpAccount = new System.Windows.Forms.GroupBox();
		this.txtAccCode = new System.Windows.Forms.TextBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.btnlistAccount = new System.Windows.Forms.Button();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.lblAccountName = new System.Windows.Forms.Label();
		this.txtInstName = new System.Windows.Forms.TextBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnHide = new System.Windows.Forms.Button();
		this.btnShow = new System.Windows.Forms.Button();
		this.txtCashBank = new System.Windows.Forms.TextBox();
		this.lblAccountMainId = new System.Windows.Forms.Label();
		this.lblSubGroupId = new System.Windows.Forms.Label();
		this.lblGroupId = new System.Windows.Forms.Label();
		this.lblMainGroupId = new System.Windows.Forms.Label();
		this.lblAccCode = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpMemBal.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.gpMember.SuspendLayout();
		this.gpAccount.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(284, 392);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 20;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(162, 392);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 19;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNo;
		location = new System.Drawing.Point(109, 21);
		textBox.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox2 = this.txtNo;
		size = new System.Drawing.Size(85, 22);
		textBox2.Size = size;
		this.txtNo.TabIndex = 0;
		this.lblReferenceNo.AutoSize = true;
		this.lblReferenceNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblReferenceNo;
		location = new System.Drawing.Point(197, 25);
		label.Location = location;
		this.lblReferenceNo.Name = "lblReferenceNo";
		System.Windows.Forms.Label label2 = this.lblReferenceNo;
		size = new System.Drawing.Size(95, 16);
		label2.Size = size;
		this.lblReferenceNo.TabIndex = 84;
		this.lblReferenceNo.Text = "Reference No.";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(452, 24);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(85, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 2;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(397, 27);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(37, 16);
		label4.Size = size;
		this.Label1.TabIndex = 82;
		this.Label1.Text = "Date";
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCashbank;
		location = new System.Drawing.Point(102, 19);
		comboBox.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCashbank;
		size = new System.Drawing.Size(397, 24);
		comboBox2.Size = size;
		this.cmbCashbank.TabIndex = 7;
		this.lblFlatType.AutoSize = true;
		this.lblFlatType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFlatType.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label5 = this.lblFlatType;
		location = new System.Drawing.Point(28, 7);
		label5.Location = location;
		this.lblFlatType.Name = "lblFlatType";
		System.Windows.Forms.Label label6 = this.lblFlatType;
		size = new System.Drawing.Size(40, 16);
		label6.Size = size;
		this.lblFlatType.TabIndex = 88;
		this.lblFlatType.Text = "Type";
		this.lblMemName.AutoSize = true;
		this.lblMemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemName.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label7 = this.lblMemName;
		location = new System.Drawing.Point(113, 18);
		label7.Location = location;
		this.lblMemName.Name = "lblMemName";
		System.Windows.Forms.Label label8 = this.lblMemName;
		size = new System.Drawing.Size(49, 16);
		label8.Size = size;
		this.lblMemName.TabIndex = 89;
		this.lblMemName.Text = "Name";
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtAmount;
		location = new System.Drawing.Point(109, 325);
		textBox3.Location = location;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox4 = this.txtAmount;
		size = new System.Drawing.Size(152, 22);
		textBox4.Size = size;
		this.txtAmount.TabIndex = 15;
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPrinAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtPrinAmount;
		location = new System.Drawing.Point(91, 15);
		textBox5.Location = location;
		this.txtPrinAmount.Name = "txtPrinAmount";
		System.Windows.Forms.TextBox textBox6 = this.txtPrinAmount;
		size = new System.Drawing.Size(92, 22);
		textBox6.Size = size;
		this.txtPrinAmount.TabIndex = 17;
		this.txtPrinAmount.TabStop = false;
		this.txtPrinAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtIntAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtIntAmount;
		location = new System.Drawing.Point(91, 43);
		textBox7.Location = location;
		this.txtIntAmount.Name = "txtIntAmount";
		System.Windows.Forms.TextBox textBox8 = this.txtIntAmount;
		size = new System.Drawing.Size(92, 22);
		textBox8.Size = size;
		this.txtIntAmount.TabIndex = 18;
		this.txtIntAmount.TabStop = false;
		this.txtIntAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label11;
		location = new System.Drawing.Point(32, 259);
		label9.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label10 = this.Label11;
		size = new System.Drawing.Size(64, 16);
		label10.Size = size;
		this.Label11.TabIndex = 106;
		this.Label11.Text = "Particular";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label9;
		location = new System.Drawing.Point(33, 195);
		label11.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label12 = this.Label9;
		size = new System.Drawing.Size(64, 16);
		label12.Size = size;
		this.Label9.TabIndex = 104;
		this.Label9.Text = "Drawn on";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(336, 170);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(64, 16);
		label14.Size = size;
		this.Label8.TabIndex = 103;
		this.Label8.Text = "Chq.Date";
		this.txtPart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtPart2;
		location = new System.Drawing.Point(107, 274);
		textBox9.Location = location;
		this.txtPart2.MaxLength = 80;
		this.txtPart2.Name = "txtPart2";
		System.Windows.Forms.TextBox textBox10 = this.txtPart2;
		size = new System.Drawing.Size(430, 22);
		textBox10.Size = size;
		this.txtPart2.TabIndex = 14;
		this.txtPart3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtPart3;
		location = new System.Drawing.Point(115, 38);
		textBox11.Location = location;
		this.txtPart3.MaxLength = 80;
		this.txtPart3.Name = "txtPart3";
		System.Windows.Forms.TextBox textBox12 = this.txtPart3;
		size = new System.Drawing.Size(10, 22);
		textBox12.Size = size;
		this.txtPart3.TabIndex = 16;
		this.txtPart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtPart1;
		location = new System.Drawing.Point(107, 250);
		textBox13.Location = location;
		this.txtPart1.MaxLength = 80;
		this.txtPart1.Name = "txtPart1";
		System.Windows.Forms.TextBox textBox14 = this.txtPart1;
		size = new System.Drawing.Size(430, 22);
		textBox14.Size = size;
		this.txtPart1.TabIndex = 13;
		this.txtBankName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtBankName;
		location = new System.Drawing.Point(108, 195);
		textBox15.Location = location;
		this.txtBankName.MaxLength = 80;
		this.txtBankName.Name = "txtBankName";
		System.Windows.Forms.TextBox textBox16 = this.txtBankName;
		size = new System.Drawing.Size(429, 22);
		textBox16.Size = size;
		this.txtBankName.TabIndex = 11;
		this.txtChqDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtChqDate;
		location = new System.Drawing.Point(402, 167);
		textBox17.Location = location;
		this.txtChqDate.MaxLength = 20;
		this.txtChqDate.Name = "txtChqDate";
		System.Windows.Forms.TextBox textBox18 = this.txtChqDate;
		size = new System.Drawing.Size(135, 22);
		textBox18.Size = size;
		this.txtChqDate.TabIndex = 10;
		this.txtChqNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtChqNo;
		location = new System.Drawing.Point(108, 170);
		textBox19.Location = location;
		this.txtChqNo.MaxLength = 25;
		this.txtChqNo.Name = "txtChqNo";
		System.Windows.Forms.TextBox textBox20 = this.txtChqNo;
		size = new System.Drawing.Size(153, 22);
		textBox20.Size = size;
		this.txtChqNo.TabIndex = 9;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(32, 330);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(59, 16);
		label16.Size = size;
		this.Label4.TabIndex = 107;
		this.Label4.Text = "Amount";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(20, 18);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(60, 16);
		label18.Size = size;
		this.Label6.TabIndex = 108;
		this.Label6.Text = "Principal";
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label10;
		location = new System.Drawing.Point(20, 46);
		label19.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label20 = this.Label10;
		size = new System.Drawing.Size(51, 16);
		label20.Size = size;
		this.Label10.TabIndex = 109;
		this.Label10.Text = "Interest";
		this.DataGridView1.AllowDrop = true;
		this.DataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
		this.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
		dataGridViewCellStyle.Padding = padding;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlDark;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView1.EnableHeadersVisualStyles = false;
		this.DataGridView1.GridColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlDark;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(428, 632);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 110;
		this.DataGridView1.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 39);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(13, 18);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 111;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(63, 9);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(16, 16);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 112;
		this.lblTranId.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblTranId;
		location = new System.Drawing.Point(18, 11);
		label21.Location = location;
		this.lblTranId.Name = "lblTranId";
		System.Windows.Forms.Label label22 = this.lblTranId;
		size = new System.Drawing.Size(13, 13);
		label22.Size = size;
		this.lblTranId.TabIndex = 113;
		this.lblTranId.Text = "0";
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(85, 7);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(13, 18);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 114;
		System.Windows.Forms.TextBox textBox21 = this.txtIntAmountOld;
		location = new System.Drawing.Point(89, 43);
		textBox21.Location = location;
		this.txtIntAmountOld.Name = "txtIntAmountOld";
		System.Windows.Forms.TextBox textBox22 = this.txtIntAmountOld;
		size = new System.Drawing.Size(15, 20);
		textBox22.Size = size;
		this.txtIntAmountOld.TabIndex = 117;
		System.Windows.Forms.TextBox textBox23 = this.txtPrinAmountOld;
		location = new System.Drawing.Point(70, 43);
		textBox23.Location = location;
		this.txtPrinAmountOld.Name = "txtPrinAmountOld";
		System.Windows.Forms.TextBox textBox24 = this.txtPrinAmountOld;
		size = new System.Drawing.Size(15, 20);
		textBox24.Size = size;
		this.txtPrinAmountOld.TabIndex = 116;
		System.Windows.Forms.TextBox textBox25 = this.txtAmountOld;
		location = new System.Drawing.Point(49, 43);
		textBox25.Location = location;
		this.txtAmountOld.Name = "txtAmountOld";
		System.Windows.Forms.TextBox textBox26 = this.txtAmountOld;
		size = new System.Drawing.Size(15, 20);
		textBox26.Size = size;
		this.txtAmountOld.TabIndex = 115;
		System.Windows.Forms.TextBox textBox27 = this.txtCashBankOld;
		location = new System.Drawing.Point(25, 43);
		textBox27.Location = location;
		this.txtCashBankOld.Name = "txtCashBankOld";
		System.Windows.Forms.TextBox textBox28 = this.txtCashBankOld;
		size = new System.Drawing.Size(15, 20);
		textBox28.Size = size;
		this.txtCashBankOld.TabIndex = 118;
		this.btnList.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnList;
		location = new System.Drawing.Point(8, 14);
		button5.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button6 = this.btnList;
		size = new System.Drawing.Size(23, 24);
		button6.Size = size;
		this.btnList.TabIndex = 4;
		this.btnList.Text = "v";
		this.btnList.UseVisualStyleBackColor = false;
		this.lblBldg.AutoSize = true;
		this.lblBldg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBldg.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label23 = this.lblBldg;
		location = new System.Drawing.Point(110, 55);
		label23.Location = location;
		this.lblBldg.Name = "lblBldg";
		System.Windows.Forms.Label label24 = this.lblBldg;
		size = new System.Drawing.Size(36, 16);
		label24.Size = size;
		this.lblBldg.TabIndex = 121;
		this.lblBldg.Text = "Bldg";
		this.lblWing.AutoSize = true;
		this.lblWing.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWing.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label25 = this.lblWing;
		location = new System.Drawing.Point(112, 19);
		label25.Location = location;
		this.lblWing.Name = "lblWing";
		System.Windows.Forms.Label label26 = this.lblWing;
		size = new System.Drawing.Size(39, 16);
		label26.Size = size;
		this.lblWing.TabIndex = 122;
		this.lblWing.Text = "Wing";
		this.lblFlatNo.AutoSize = true;
		System.Windows.Forms.Label label27 = this.lblFlatNo;
		location = new System.Drawing.Point(82, 27);
		label27.Location = location;
		this.lblFlatNo.Name = "lblFlatNo";
		System.Windows.Forms.Label label28 = this.lblFlatNo;
		size = new System.Drawing.Size(24, 13);
		label28.Size = size;
		this.lblFlatNo.TabIndex = 123;
		this.lblFlatNo.Text = "No.";
		this.lblMemCode.AutoSize = true;
		this.lblMemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCode.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label29 = this.lblMemCode;
		location = new System.Drawing.Point(11, 47);
		label29.Location = location;
		this.lblMemCode.Name = "lblMemCode";
		System.Windows.Forms.Label label30 = this.lblMemCode;
		size = new System.Drawing.Size(45, 16);
		label30.Size = size;
		this.lblMemCode.TabIndex = 124;
		this.lblMemCode.Text = "Code";
		this.lblMemId.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblMemId;
		location = new System.Drawing.Point(22, 27);
		label31.Location = location;
		this.lblMemId.Name = "lblMemId";
		System.Windows.Forms.Label label32 = this.lblMemId;
		size = new System.Drawing.Size(13, 13);
		label32.Size = size;
		this.lblMemId.TabIndex = 125;
		this.lblMemId.Text = "0";
		this.lblMSubGroupId.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblMSubGroupId;
		location = new System.Drawing.Point(32, 27);
		label33.Location = location;
		this.lblMSubGroupId.Name = "lblMSubGroupId";
		System.Windows.Forms.Label label34 = this.lblMSubGroupId;
		size = new System.Drawing.Size(13, 13);
		label34.Size = size;
		this.lblMSubGroupId.TabIndex = 126;
		this.lblMSubGroupId.Text = "0";
		this.lblMGroupId.AutoSize = true;
		System.Windows.Forms.Label label35 = this.lblMGroupId;
		location = new System.Drawing.Point(51, 27);
		label35.Location = location;
		this.lblMGroupId.Name = "lblMGroupId";
		System.Windows.Forms.Label label36 = this.lblMGroupId;
		size = new System.Drawing.Size(13, 13);
		label36.Size = size;
		this.lblMGroupId.TabIndex = 127;
		this.lblMGroupId.Text = "0";
		this.lblMMainGroupId.AutoSize = true;
		System.Windows.Forms.Label label37 = this.lblMMainGroupId;
		location = new System.Drawing.Point(67, 27);
		label37.Location = location;
		this.lblMMainGroupId.Name = "lblMMainGroupId";
		System.Windows.Forms.Label label38 = this.lblMMainGroupId;
		size = new System.Drawing.Size(13, 13);
		label38.Size = size;
		this.lblMMainGroupId.TabIndex = 128;
		this.lblMMainGroupId.Text = "0";
		this.grpVisible.Controls.Add(this.lblAccCode);
		this.grpVisible.Controls.Add(this.lblMainGroupId);
		this.grpVisible.Controls.Add(this.lblGroupId);
		this.grpVisible.Controls.Add(this.lblSubGroupId);
		this.grpVisible.Controls.Add(this.lblAccountMainId);
		this.grpVisible.Controls.Add(this.txtCashBank);
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.lblTranNo);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.GroupBox5);
		this.grpVisible.Controls.Add(this.lblTranStat);
		this.grpVisible.Controls.Add(this.GroupBox2);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.mtxtClearDate);
		this.grpVisible.Controls.Add(this.lblOldTranNo);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.txtPrinAmountOld);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblMMainGroupId);
		this.grpVisible.Controls.Add(this.lblWing);
		this.grpVisible.Controls.Add(this.lblMGroupId);
		this.grpVisible.Controls.Add(this.lblBldg);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.lblTranId);
		this.grpVisible.Controls.Add(this.lblMSubGroupId);
		this.grpVisible.Controls.Add(this.txtAmountOld);
		this.grpVisible.Controls.Add(this.lblMemId);
		this.grpVisible.Controls.Add(this.lblFlatType);
		this.grpVisible.Controls.Add(this.txtIntAmountOld);
		this.grpVisible.Controls.Add(this.txtCashBankOld);
		this.grpVisible.Controls.Add(this.lblFlatNo);
		this.grpVisible.Controls.Add(this.Label3);
		this.grpVisible.Controls.Add(this.lblMemCode);
		this.grpVisible.Controls.Add(this.txtPart3);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(1, 556);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(292, 74);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 130;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView9;
		location = new System.Drawing.Point(125, 47);
		dataGridView9.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView9;
		size = new System.Drawing.Size(10, 17);
		dataGridView10.Size = size;
		this.DataGridView9.TabIndex = 151;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(71, 28);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(13, 18);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 146;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView8;
		location = new System.Drawing.Point(121, 26);
		dataGridView13.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView8;
		size = new System.Drawing.Size(16, 13);
		dataGridView14.Size = size;
		this.DataGridView8.TabIndex = 150;
		this.lblTranNo.AutoSize = true;
		this.lblTranNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.lblTranNo;
		location = new System.Drawing.Point(122, 14);
		label39.Location = location;
		this.lblTranNo.Name = "lblTranNo";
		System.Windows.Forms.Label label40 = this.lblTranNo;
		size = new System.Drawing.Size(15, 16);
		label40.Size = size;
		this.lblTranNo.TabIndex = 148;
		this.lblTranNo.Text = "0";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView7;
		location = new System.Drawing.Point(88, 23);
		dataGridView15.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView7;
		size = new System.Drawing.Size(16, 16);
		dataGridView16.Size = size;
		this.DataGridView7.TabIndex = 147;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(138, 10);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(10, 17);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 137;
		this.GroupBox5.TabStop = false;
		this.lblTranStat.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblTranStat;
		location = new System.Drawing.Point(104, 46);
		label41.Location = location;
		this.lblTranStat.Name = "lblTranStat";
		System.Windows.Forms.Label label42 = this.lblTranStat;
		size = new System.Drawing.Size(21, 13);
		label42.Size = size;
		this.lblTranStat.TabIndex = 131;
		this.lblTranStat.Text = "No";
		this.GroupBox2.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(141, 52);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(10, 11);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 138;
		this.GroupBox2.TabStop = false;
		this.mtxtClearDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtClearDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtClearDate;
		location = new System.Drawing.Point(107, 13);
		maskedTextBox3.Location = location;
		this.mtxtClearDate.Mask = "00/00/0000";
		this.mtxtClearDate.Name = "mtxtClearDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtClearDate;
		size = new System.Drawing.Size(12, 22);
		maskedTextBox4.Size = size;
		this.mtxtClearDate.TabIndex = 145;
		this.mtxtClearDate.ValidatingType = typeof(System.DateTime);
		this.lblOldTranNo.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblOldTranNo;
		location = new System.Drawing.Point(43, 23);
		label43.Location = location;
		this.lblOldTranNo.Name = "lblOldTranNo";
		System.Windows.Forms.Label label44 = this.lblOldTranNo;
		size = new System.Drawing.Size(13, 13);
		label44.Size = size;
		this.lblOldTranNo.TabIndex = 145;
		this.lblOldTranNo.Text = "0";
		this.lblType.AutoSize = true;
		this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblType.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label45 = this.lblType;
		location = new System.Drawing.Point(104, 16);
		label45.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label46 = this.lblType;
		size = new System.Drawing.Size(39, 16);
		label46.Size = size;
		this.lblType.TabIndex = 137;
		this.lblType.Text = "MRct";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView5;
		location = new System.Drawing.Point(6, 14);
		dataGridView17.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView5;
		size = new System.Drawing.Size(10, 19);
		dataGridView18.Size = size;
		this.DataGridView5.TabIndex = 129;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label47 = this.Label3;
		location = new System.Drawing.Point(70, 24);
		label47.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label48 = this.Label3;
		size = new System.Drawing.Size(74, 16);
		label48.Size = size;
		this.Label3.TabIndex = 85;
		this.Label3.Text = "Cash/Bank";
		this.cmbBillNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbBillNo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbBillNo;
		location = new System.Drawing.Point(107, 222);
		comboBox3.Location = location;
		this.cmbBillNo.Name = "cmbBillNo";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbBillNo;
		size = new System.Drawing.Size(430, 24);
		comboBox4.Size = size;
		this.cmbBillNo.TabIndex = 12;
		this.txtBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox29 = this.txtBillNo;
		location = new System.Drawing.Point(108, 223);
		textBox29.Location = location;
		this.txtBillNo.MaxLength = 80;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox30 = this.txtBillNo;
		size = new System.Drawing.Size(429, 22);
		textBox30.Size = size;
		this.txtBillNo.TabIndex = 12;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label5;
		location = new System.Drawing.Point(33, 229);
		label49.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label50 = this.Label5;
		size = new System.Drawing.Size(56, 16);
		label50.Size = size;
		this.Label5.TabIndex = 136;
		this.Label5.Text = "Against ";
		this.grpMemBal.BackColor = System.Drawing.SystemColors.Control;
		this.grpMemBal.Controls.Add(this.btnTotal);
		this.grpMemBal.Controls.Add(this.btnBalInt);
		this.grpMemBal.Controls.Add(this.btnBalPrin);
		this.grpMemBal.Controls.Add(this.Label14);
		this.grpMemBal.Controls.Add(this.Label12);
		this.grpMemBal.Controls.Add(this.Label13);
		System.Windows.Forms.GroupBox groupBox7 = this.grpMemBal;
		location = new System.Drawing.Point(1, 56);
		groupBox7.Location = location;
		this.grpMemBal.Name = "grpMemBal";
		System.Windows.Forms.GroupBox groupBox8 = this.grpMemBal;
		size = new System.Drawing.Size(548, 43);
		groupBox8.Size = size;
		this.grpMemBal.TabIndex = 144;
		this.grpMemBal.TabStop = false;
		this.grpMemBal.Text = "Member Balance";
		this.btnTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTotal.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button7 = this.btnTotal;
		location = new System.Drawing.Point(441, 11);
		button7.Location = location;
		this.btnTotal.Name = "btnTotal";
		System.Windows.Forms.Button button8 = this.btnTotal;
		size = new System.Drawing.Size(93, 23);
		button8.Size = size;
		this.btnTotal.TabIndex = 145;
		this.btnTotal.TabStop = false;
		this.btnTotal.Text = ".";
		this.btnTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnTotal.UseVisualStyleBackColor = true;
		this.btnBalInt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnBalInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnBalInt.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button9 = this.btnBalInt;
		location = new System.Drawing.Point(259, 12);
		button9.Location = location;
		this.btnBalInt.Name = "btnBalInt";
		System.Windows.Forms.Button button10 = this.btnBalInt;
		size = new System.Drawing.Size(87, 22);
		button10.Size = size;
		this.btnBalInt.TabIndex = 144;
		this.btnBalInt.TabStop = false;
		this.btnBalInt.Text = ".";
		this.btnBalInt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnBalInt.UseVisualStyleBackColor = true;
		this.btnBalPrin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnBalPrin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnBalPrin.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button11 = this.btnBalPrin;
		location = new System.Drawing.Point(87, 12);
		button11.Location = location;
		this.btnBalPrin.Name = "btnBalPrin";
		System.Windows.Forms.Button button12 = this.btnBalPrin;
		size = new System.Drawing.Size(84, 23);
		button12.Size = size;
		this.btnBalPrin.TabIndex = 143;
		this.btnBalPrin.TabStop = false;
		this.btnBalPrin.Text = ".";
		this.btnBalPrin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnBalPrin.UseVisualStyleBackColor = true;
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label14.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Label label51 = this.Label14;
		location = new System.Drawing.Point(39, 17);
		label51.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label52 = this.Label14;
		size = new System.Drawing.Size(47, 13);
		label52.Size = size;
		this.Label14.TabIndex = 140;
		this.Label14.Text = "Principal";
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label12.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Label label53 = this.Label12;
		location = new System.Drawing.Point(377, 16);
		label53.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label54 = this.Label12;
		size = new System.Drawing.Size(59, 13);
		label54.Size = size;
		this.Label12.TabIndex = 142;
		this.Label12.Text = "Total Dues";
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label13.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Label label55 = this.Label13;
		location = new System.Drawing.Point(213, 17);
		label55.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label56 = this.Label13;
		size = new System.Drawing.Size(42, 13);
		label56.Size = size;
		this.Label13.TabIndex = 141;
		this.Label13.Text = "Interest";
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.GroupBox7);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.txtReferenceNo);
		this.GroupBox1.Controls.Add(this.gpMember);
		this.GroupBox1.Controls.Add(this.gpAccount);
		this.GroupBox1.Controls.Add(this.txtInstName);
		this.GroupBox1.Controls.Add(this.btnExit);
		this.GroupBox1.Controls.Add(this.btnSave);
		this.GroupBox1.Controls.Add(this.txtAmount);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.txtNo);
		this.GroupBox1.Controls.Add(this.txtChqNo);
		this.GroupBox1.Controls.Add(this.txtBillNo);
		this.GroupBox1.Controls.Add(this.cmbBillNo);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.lblReferenceNo);
		this.GroupBox1.Controls.Add(this.txtChqDate);
		this.GroupBox1.Controls.Add(this.mtxtDate);
		this.GroupBox1.Controls.Add(this.txtBankName);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtPart1);
		this.GroupBox1.Controls.Add(this.txtPart2);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.Label11);
		this.GroupBox1.Controls.Add(this.Button1);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(1, 99);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(548, 441);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox7.Controls.Add(this.txtIntAmount);
		this.GroupBox7.Controls.Add(this.Label6);
		this.GroupBox7.Controls.Add(this.txtPrinAmount);
		this.GroupBox7.Controls.Add(this.Label10);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(345, 310);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(194, 72);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 17;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Interest Bifurcation";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label7;
		location = new System.Drawing.Point(36, 24);
		label57.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label58 = this.Label7;
		size = new System.Drawing.Size(29, 16);
		label58.Size = size;
		this.Label7.TabIndex = 146;
		this.Label7.Text = "No.";
		this.txtReferenceNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.txtReferenceNo;
		location = new System.Drawing.Point(298, 22);
		textBox31.Location = location;
		this.txtReferenceNo.Name = "txtReferenceNo";
		System.Windows.Forms.TextBox textBox32 = this.txtReferenceNo;
		size = new System.Drawing.Size(85, 22);
		textBox32.Size = size;
		this.txtReferenceNo.TabIndex = 1;
		this.gpMember.Controls.Add(this.txtMemCode);
		this.gpMember.Controls.Add(this.btnList);
		this.gpMember.Controls.Add(this.lblMemName);
		System.Windows.Forms.GroupBox groupBox13 = this.gpMember;
		location = new System.Drawing.Point(28, 50);
		groupBox13.Location = location;
		this.gpMember.Name = "gpMember";
		System.Windows.Forms.GroupBox groupBox14 = this.gpMember;
		size = new System.Drawing.Size(509, 42);
		groupBox14.Size = size;
		this.gpMember.TabIndex = 3;
		this.gpMember.TabStop = false;
		this.gpMember.Text = "(Cr.) Member";
		this.txtMemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox33 = this.txtMemCode;
		location = new System.Drawing.Point(30, 15);
		textBox33.Location = location;
		this.txtMemCode.Name = "txtMemCode";
		System.Windows.Forms.TextBox textBox34 = this.txtMemCode;
		size = new System.Drawing.Size(76, 22);
		textBox34.Size = size;
		this.txtMemCode.TabIndex = 5;
		this.gpAccount.Controls.Add(this.txtAccCode);
		this.gpAccount.Controls.Add(this.rb2);
		this.gpAccount.Controls.Add(this.btnlistAccount);
		this.gpAccount.Controls.Add(this.rb1);
		this.gpAccount.Controls.Add(this.lblAccountName);
		this.gpAccount.Controls.Add(this.cmbCashbank);
		System.Windows.Forms.GroupBox groupBox15 = this.gpAccount;
		location = new System.Drawing.Point(28, 99);
		groupBox15.Location = location;
		this.gpAccount.Name = "gpAccount";
		System.Windows.Forms.GroupBox groupBox16 = this.gpAccount;
		size = new System.Drawing.Size(509, 56);
		groupBox16.Size = size;
		this.gpAccount.TabIndex = 6;
		this.gpAccount.TabStop = false;
		this.gpAccount.Text = "(Dr.) Account Type";
		this.txtAccCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox35 = this.txtAccCode;
		location = new System.Drawing.Point(103, 19);
		textBox35.Location = location;
		this.txtAccCode.Name = "txtAccCode";
		System.Windows.Forms.TextBox textBox36 = this.txtAccCode;
		size = new System.Drawing.Size(56, 22);
		textBox36.Size = size;
		this.txtAccCode.TabIndex = 150;
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb2;
		location = new System.Drawing.Point(11, 33);
		radioButton.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton2 = this.rb2;
		size = new System.Drawing.Size(87, 17);
		radioButton2.Size = size;
		this.rb2.TabIndex = 1;
		this.rb2.Text = "Other Ledger";
		this.rb2.UseVisualStyleBackColor = true;
		this.btnlistAccount.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnlistAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnlistAccount;
		location = new System.Drawing.Point(157, 18);
		button13.Location = location;
		this.btnlistAccount.Name = "btnlistAccount";
		System.Windows.Forms.Button button14 = this.btnlistAccount;
		size = new System.Drawing.Size(21, 24);
		button14.Size = size;
		this.btnlistAccount.TabIndex = 151;
		this.btnlistAccount.Text = "&V";
		this.btnlistAccount.UseVisualStyleBackColor = false;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb1;
		location = new System.Drawing.Point(11, 15);
		radioButton3.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton4 = this.rb1;
		size = new System.Drawing.Size(85, 17);
		radioButton4.Size = size;
		this.rb1.TabIndex = 0;
		this.rb1.Text = "Cash / Bank";
		this.rb1.UseVisualStyleBackColor = true;
		this.lblAccountName.AutoSize = true;
		this.lblAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.lblAccountName;
		location = new System.Drawing.Point(180, 23);
		label59.Location = location;
		this.lblAccountName.Name = "lblAccountName";
		System.Windows.Forms.Label label60 = this.lblAccountName;
		size = new System.Drawing.Size(148, 16);
		label60.Size = size;
		this.lblAccountName.TabIndex = 152;
		this.lblAccountName.Text = "<- Click For Account List";
		this.txtInstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox37 = this.txtInstName;
		location = new System.Drawing.Point(29, 170);
		textBox37.Location = location;
		this.txtInstName.MaxLength = 20;
		this.txtInstName.Name = "txtInstName";
		System.Windows.Forms.TextBox textBox38 = this.txtInstName;
		size = new System.Drawing.Size(77, 22);
		textBox38.Size = size;
		this.txtInstName.TabIndex = 8;
		this.txtInstName.Text = "Cheque No.";
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button1;
		location = new System.Drawing.Point(358, 391);
		button15.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button16 = this.Button1;
		size = new System.Drawing.Size(25, 33);
		button16.Size = size;
		this.Button1.TabIndex = 147;
		this.Button1.TabStop = false;
		this.Button1.Text = "&C";
		this.Button1.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox3;
		location = new System.Drawing.Point(552, 3);
		groupBox17.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox3;
		size = new System.Drawing.Size(440, 671);
		groupBox18.Size = size;
		this.GroupBox3.TabIndex = 139;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Member Account";
		this.btnHide.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.btnHide;
		location = new System.Drawing.Point(401, 621);
		button17.Location = location;
		this.btnHide.Name = "btnHide";
		System.Windows.Forms.Button button18 = this.btnHide;
		size = new System.Drawing.Size(148, 33);
		button18.Size = size;
		this.btnHide.TabIndex = 148;
		this.btnHide.TabStop = false;
		this.btnHide.Text = "<<&Hide Member A/c.";
		this.btnHide.UseVisualStyleBackColor = true;
		this.btnShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.btnShow;
		location = new System.Drawing.Point(403, 581);
		button19.Location = location;
		this.btnShow.Name = "btnShow";
		System.Windows.Forms.Button button20 = this.btnShow;
		size = new System.Drawing.Size(148, 33);
		button20.Size = size;
		this.btnShow.TabIndex = 149;
		this.btnShow.TabStop = false;
		this.btnShow.Text = "Sho&w Member A/c.>>";
		this.btnShow.UseVisualStyleBackColor = true;
		this.txtCashBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox39 = this.txtCashBank;
		location = new System.Drawing.Point(162, 14);
		textBox39.Location = location;
		this.txtCashBank.Name = "txtCashBank";
		System.Windows.Forms.TextBox textBox40 = this.txtCashBank;
		size = new System.Drawing.Size(15, 22);
		textBox40.Size = size;
		this.txtCashBank.TabIndex = 152;
		this.txtCashBank.Text = "0";
		this.lblAccountMainId.AutoSize = true;
		System.Windows.Forms.Label label61 = this.lblAccountMainId;
		location = new System.Drawing.Point(182, 16);
		label61.Location = location;
		this.lblAccountMainId.Name = "lblAccountMainId";
		System.Windows.Forms.Label label62 = this.lblAccountMainId;
		size = new System.Drawing.Size(13, 13);
		label62.Size = size;
		this.lblAccountMainId.TabIndex = 156;
		this.lblAccountMainId.Text = "0";
		this.lblAccountMainId.Visible = false;
		this.lblSubGroupId.AutoSize = true;
		this.lblSubGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label63 = this.lblSubGroupId;
		location = new System.Drawing.Point(201, 17);
		label63.Location = location;
		this.lblSubGroupId.Name = "lblSubGroupId";
		System.Windows.Forms.Label label64 = this.lblSubGroupId;
		size = new System.Drawing.Size(15, 16);
		label64.Size = size;
		this.lblSubGroupId.TabIndex = 157;
		this.lblSubGroupId.Text = "0";
		this.lblGroupId.AutoSize = true;
		this.lblGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label65 = this.lblGroupId;
		location = new System.Drawing.Point(222, 16);
		label65.Location = location;
		this.lblGroupId.Name = "lblGroupId";
		System.Windows.Forms.Label label66 = this.lblGroupId;
		size = new System.Drawing.Size(15, 16);
		label66.Size = size;
		this.lblGroupId.TabIndex = 158;
		this.lblGroupId.Text = "0";
		this.lblMainGroupId.AutoSize = true;
		this.lblMainGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label67 = this.lblMainGroupId;
		location = new System.Drawing.Point(240, 14);
		label67.Location = location;
		this.lblMainGroupId.Name = "lblMainGroupId";
		System.Windows.Forms.Label label68 = this.lblMainGroupId;
		size = new System.Drawing.Size(15, 16);
		label68.Size = size;
		this.lblMainGroupId.TabIndex = 159;
		this.lblMainGroupId.Text = "0";
		this.lblAccCode.AutoSize = true;
		System.Windows.Forms.Label label69 = this.lblAccCode;
		location = new System.Drawing.Point(261, 18);
		label69.Location = location;
		this.lblAccCode.Name = "lblAccCode";
		System.Windows.Forms.Label label70 = this.lblAccCode;
		size = new System.Drawing.Size(13, 13);
		label70.Size = size;
		this.lblAccCode.TabIndex = 160;
		this.lblAccCode.Text = "0";
		this.lblAccCode.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(992, 666);
		this.ClientSize = size;
		this.Controls.Add(this.btnShow);
		this.Controls.Add(this.btnHide);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.grpMemBal);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemReceiptDetailDirect";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Receipt";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpMemBal.ResumeLayout(false);
		this.grpMemBal.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.gpMember.ResumeLayout(false);
		this.gpMember.PerformLayout();
		this.gpAccount.ResumeLayout(false);
		this.gpAccount.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmMemReceiptDetailDirect_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMemReceiptDetailDirect_Load(object sender, EventArgs e)
	{
		clbal = 0.0;
		clprin = 0.0;
		clint = 0.0;
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		rb1.Checked = true;
		GetFillCashCmb();
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
		{
			gpMember.Text = "(Dr.) Member";
			gpAccount.Text = "(Cr.) Account Type";
		}
		else
		{
			gpMember.Text = "(Cr.) Member";
			gpAccount.Text = "(Dr.) Account Type";
		}
		VNInstName = "";
		VNChqNo = "";
		VNChqDate = "";
		VNBankName = "";
		VNPart1 = "";
		VNPart2 = "";
		VNPart3 = "";
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.SocTranNo)=" + lblTranNo.Text + ") AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView8.DataSource = dataTable;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.MainAccount)='Y')) ORDER BY SocTran.SocTranNo", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView9.DataSource = dataTable2;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		FrmIntilize();
		GroupBox1.Focus();
		txtNo.Focus();
		if (Operators.CompareString(Constant.ShowMemAc, "Hide", false) == 0)
		{
			GroupBox3.Visible = false;
			GroupBox groupBox = GroupBox1;
			Point location = new Point(200, 99);
			groupBox.Location = location;
			GroupBox groupBox2 = grpMemBal;
			location = new Point(200, 56);
			groupBox2.Location = location;
			btnHide.Visible = false;
			btnShow.Visible = true;
		}
		else
		{
			GroupBox3.Visible = true;
			GroupBox groupBox3 = GroupBox1;
			Point location = new Point(1, 99);
			groupBox3.Location = location;
			GroupBox groupBox4 = grpMemBal;
			location = new Point(1, 56);
			groupBox4.Location = location;
			btnHide.Visible = true;
			btnShow.Visible = false;
		}
	}

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter = ((!rb1.Checked) ? new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId<>" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection) : new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection));
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		if (rb1.Checked)
		{
			cmbCashbank.Visible = true;
			txtAccCode.Visible = false;
			btnlistAccount.Visible = false;
			lblAccountName.Visible = false;
		}
		if (rb2.Checked)
		{
			cmbCashbank.Visible = false;
			txtAccCode.Visible = true;
			btnlistAccount.Visible = true;
			lblAccountName.Visible = true;
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		checked
		{
			if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
			{
				if (!Versioned.IsNumeric((object)txtNo.Text) | (Conversion.Val(txtNo.Text) == 0.0))
				{
					Interaction.MsgBox((object)"Transaction No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtNo.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtAmount.Text) | (Conversion.Val(txtAmount.Text) == 0.0))
				{
					Interaction.MsgBox((object)"Amount is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtAmount.Focus();
					return;
				}
				if (Operators.CompareString(txtPrinAmount.Text.Trim(), "", false) == 0)
				{
					txtPrinAmount.Text = Conversions.ToString(0);
				}
				if (Operators.CompareString(txtIntAmount.Text.Trim(), "", false) == 0)
				{
					txtIntAmount.Text = Conversions.ToString(0);
				}
				if (!Versioned.IsNumeric((object)txtPrinAmount.Text))
				{
					Interaction.MsgBox((object)"Amount is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtPrinAmount.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtIntAmount.Text))
				{
					Interaction.MsgBox((object)"Amount is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtIntAmount.Focus();
					return;
				}
				if (Math.Round(Conversion.Val(txtPrinAmount.Text) + Conversion.Val(txtIntAmount.Text), 2) != Math.Round(Conversion.Val(txtAmount.Text), 2))
				{
					Interaction.MsgBox((object)"Principle & Interest does not match", (MsgBoxStyle)0, (object)null);
					txtPrinAmount.Focus();
					return;
				}
				int num = 0;
				int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(txtMemCode.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
					{
						num++;
					}
					num3++;
				}
				if (unchecked(((Operators.CompareString(lblMemCode.Text.Trim(), "", false) == 0) | (Operators.CompareString(lblMemCode.Text.Trim(), "Code", false) == 0) | (Conversions.ToDouble(lblMemId.Text.Trim()) == 0.0)) || num != 1))
				{
					Interaction.MsgBox((object)"Not Valid Member", (MsgBoxStyle)0, (object)null);
					btnList.Focus();
					return;
				}
				if (rb2.Checked && ((Operators.CompareString(lblAccountName.Text, "<- Click For Account List", false) == 0) | (Operators.CompareString(txtAccCode.Text, "", false) == 0) | (Operators.CompareString(lblAccCode.Text, "0", false) == 0)))
				{
					Interaction.MsgBox((object)"Select account First", (MsgBoxStyle)0, (object)null);
					btnlistAccount.Focus();
					return;
				}
				if (Operators.CompareString(mtxtDate.Text.ToString(), "  /  /", false) == 0)
				{
					Interaction.MsgBox((object)"Blank Date", (MsgBoxStyle)0, (object)null);
					mtxtDate.Focus();
					return;
				}
				GeneralValidation generalValidation = new GeneralValidation();
				if (!generalValidation.Vdate(mtxtDate.Text.ToString()))
				{
					mtxtDate.Focus();
					return;
				}
				if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
				{
					mtxtDate.Focus();
					return;
				}
				int num8 = default(int);
				if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
				{
					int num6 = DataGridView9.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num7 = num3;
						int num5 = num6;
						if (num7 > num5)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(txtNo.Text), DataGridView9.Rows[num3].Cells[7].Value, false))
						{
							num8++;
						}
						num3++;
					}
					if (num8 >= 1)
					{
						Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
						txtNo.Focus();
						return;
					}
				}
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					int num9 = DataGridView9.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num10 = num3;
						int num5 = num9;
						if (num10 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual((object)Conversion.Val(txtNo.Text), DataGridView9.Rows[num3].Cells[7].Value, false), Operators.CompareObjectNotEqual((object)Conversion.Val(lblTranId.Text), DataGridView9.Rows[num3].Cells[0].Value, false))))
						{
							num8++;
						}
						num3++;
					}
					if (num8 >= 1)
					{
						Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
						txtNo.Focus();
						return;
					}
				}
				mtxtDate.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDate.Text);
				int num11 = 0;
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					num11 = 2;
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					num11 = 5;
				}
				if (rb1.Checked)
				{
					lblAccountName.Text = DataGridView2.CurrentRow.Cells[3].Value.ToString();
					lblAccCode.Text = Conversions.ToString(DataGridView2.CurrentRow.Cells[2].Value);
					lblAccountMainId.Text = Conversions.ToString(DataGridView2.CurrentRow.Cells[1].Value);
					lblSubGroupId.Text = Conversions.ToString(DataGridView2.CurrentRow.Cells[18].Value);
					lblGroupId.Text = Conversions.ToString(DataGridView2.CurrentRow.Cells[19].Value);
					lblMainGroupId.Text = Conversions.ToString(DataGridView2.CurrentRow.Cells[20].Value);
				}
				CommaConvert();
				if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = "Delete From SocCashBook where TranTypeIndex =" + Conversions.ToString(Conversion.Val((object)num11)) + " AND TranNoIndex =" + Conversions.ToString(Conversion.Val(lblOldTranNo.Text)) + "";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Delete From SocMemberLedger where TranTypeIndex =" + Conversions.ToString(Conversion.Val((object)num11)) + " AND TranNoIndex =" + Conversions.ToString(Conversion.Val(lblOldTranNo.Text)) + "";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Delete From RctBif where Tran_Type ='" + lblType.Text.Trim() + "' AND Tran_No =" + Conversions.ToString(Conversion.Val(lblOldTranNo.Text)) + "";
					oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				if ((Operators.CompareString(btnSave.Text, "&Save", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string text = "";
					int num12 = 1;
					string text2 = txtChqDate.Text.Trim();
					string text3 = txtPart1.Text.Trim();
					if (Operators.CompareString(txtBankName.Text.Trim(), "", false) != 0)
					{
						text2 = text2 + "-" + txtBankName.Text.Trim();
					}
					if (Operators.CompareString(txtBillNo.Text.Trim(), "", false) != 0)
					{
						text2 = text2 + "-" + txtBillNo.Text.Trim();
					}
					if (Operators.CompareString(txtPart2.Text.Trim(), "", false) != 0)
					{
						text3 = text3 + " " + txtPart2.Text.Trim();
					}
					if (Operators.CompareString(txtPart3.Text.Trim(), "", false) != 0)
					{
						text3 = text3 + " " + txtPart3.Text.Trim();
					}
					if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
					{
						txtAmount.Text = Conversions.ToString(0.0 - Conversion.Val(txtAmount.Text));
						txtIntAmount.Text = Conversions.ToString(0.0 - Conversion.Val(txtIntAmount.Text));
						txtPrinAmount.Text = Conversions.ToString(0.0 - Conversion.Val(txtPrinAmount.Text));
					}
					lblAccountName.Text = lblAccountName.Text.Replace("'", "''");
					text = ((Operators.CompareString(mtxtClearDate.Text.ToString(), "  /  /", false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName, Accname1, MainAccount, SocTranbcr, InstName ) values (2,'" + lblAccountMainId.Text, " ','"), ""), lblSubGroupId.Text), "','"), ""), lblGroupId.Text), "','"), ""), lblMainGroupId.Text), "','"), ""), lblType.Text.Trim()), "','"), ""), Conversions.ToString(Conversion.Val(txtNo.Text))), "','"), ""), mtxtDate.Text), "','"), ""), Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text), 2))), "','"), ""), Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text), 2))), "','"), ""), Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2))), "','"), ""), txtChqNo.Text), "','"), ""), txtChqDate.Text), "','"), ""), txtBankName.Text), "','"), ""), txtBillNo.Text), "','"), ""), txtPart1.Text), "','"), ""), txtPart2.Text), "','"), ""), txtPart3.Text), "','"), ""), DataGridView2.CurrentRow.Cells[3].Value), (object)" ','"), (object)""), (object)lblMemCode.Text), (object)" ','"), (object)"Y','"), (object)""), (object)mtxtClearDate.Text), (object)"','"), (object)""), (object)txtInstName.Text.Trim()), (object)" ')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName, Accname1, MainAccount, InstName ) values (2,'" + lblAccountMainId.Text, " ','"), ""), lblSubGroupId.Text), "','"), ""), lblGroupId.Text), "','"), ""), lblMainGroupId.Text), "','"), ""), lblType.Text.Trim()), "','"), ""), Conversions.ToString(Conversion.Val(txtNo.Text))), "','"), ""), mtxtDate.Text), "','"), ""), Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text), 2))), "','"), ""), Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text), 2))), "','"), ""), Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2))), "','"), ""), txtChqNo.Text), "','"), ""), txtChqDate.Text), "','"), ""), txtBankName.Text), "','"), ""), txtBillNo.Text), "','"), ""), txtPart1.Text), "','"), ""), txtPart2.Text), "','"), ""), txtPart3.Text), "','"), ""), DataGridView2.CurrentRow.Cells[3].Value), (object)" ','"), (object)""), (object)lblMemCode.Text), (object)" ','"), (object)"Y','"), (object)""), (object)txtInstName.Text.Trim()), (object)" ')")));
					OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
					if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
					{
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal+ " + Conversions.ToString(Conversion.Val(txtAmount.Text.Trim())), ", Tr_Db = Tr_Db + "), Conversions.ToString(Conversion.Val(txtAmount.Text.Trim()))), " where SocAccountMainId ="), DataGridView2.CurrentRow.Cells[1].Value), (object)""));
					}
					if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
					{
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal+ " + Conversions.ToString(Conversion.Val(txtAmount.Text.Trim())), ", Tr_Cr = Tr_Cr - "), Conversions.ToString(Conversion.Val(txtAmount.Text.Trim()))), " where SocAccountMainId ="), DataGridView2.CurrentRow.Cells[1].Value), (object)""));
					}
					OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection2.Close();
					text = "Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, MainAccount, InstName ) values (2,'" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + Conversions.ToString(Conversion.Val(lblMSubGroupId.Text)) + "','" + Conversions.ToString(Conversion.Val(lblMGroupId.Text)) + "','" + Conversions.ToString(Conversion.Val(lblMMainGroupId.Text)) + "','" + lblType.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtIntAmount.Text), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtPrinAmount.Text), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtAmount.Text), 2)) + "','" + txtChqNo.Text + "','" + txtChqDate.Text + "','" + txtBankName.Text + "','" + txtBillNo.Text + "','" + txtPart1.Text + "','" + txtPart2.Text + "','" + txtPart3.Text + "','N','" + txtInstName.Text.Trim() + " ')";
					OleDbCommand oleDbCommand4 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
					{
						text = "update SocDescRep set ChqNo = '" + txtChqNo.Text + "',ChqDt = '" + txtChqDate.Text + "',BankName = '" + txtBankName.Text + "',PartyName = '" + txtBillNo.Text + "',AccPart = '" + txtPart1.Text + "',AccPart1 = '" + txtPart2.Text + "',AccPart2 = '" + txtPart3.Text + "',InstName = '" + txtInstName.Text + "' where AccId =" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "";
						OleDbCommand oleDbCommand5 = new OleDbCommand(text, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand5.ExecuteNonQuery();
						oleDbConnection2.Close();
					}
					if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
					{
						text = "update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text.Trim()), 2)) + ", Cl_Int = Cl_Int - " + Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text.Trim()), 2)) + ", CrTR_Prin = CrTR_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text.Trim()), 2)) + ", CrTR_Int = CrTR_Int + " + Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text.Trim()), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "";
					}
					if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
					{
						text = "update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text.Trim()), 2)) + ", Cl_Int = Cl_Int - " + Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text.Trim()), 2)) + ", DrTR_Prin = DrTR_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text.Trim()), 2)) + ", DrTR_Int = DrTR_Int - " + Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text.Trim()), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "";
					}
					OleDbCommand oleDbCommand6 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand6.ExecuteNonQuery();
					oleDbConnection2.Close();
					text = ((Operators.CompareString(lblType.Text, "MRct", false) != 0) ? ("Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + lblAccountMainId.Text + " ','" + mtxtDate.Text + "','" + Conversions.ToString(Conversion.Val((object)num11)) + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + Conversions.ToString(Conversion.Val((object)num12)) + "','N','" + mtxtDate.Text + "','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + lblMemCode.Text.Trim() + "','" + lblMemName.Text.Trim() + "','" + txtChqNo.Text + "','0','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtAmount.Text), 2)) + "','" + text2 + "','" + text3 + "','')") : ("Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + lblAccountMainId.Text + " ','" + mtxtDate.Text + "','" + Conversions.ToString(Conversion.Val((object)num11)) + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + Conversions.ToString(Conversion.Val((object)num12)) + "','N','" + mtxtDate.Text + "','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + lblMemCode.Text.Trim() + "','" + lblMemName.Text.Trim() + "','" + txtChqNo.Text + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2)) + "','0','" + text2 + "','" + text3 + "','')"));
					oleDbCommand4 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					num12++;
					text = ((Operators.CompareString(lblType.Text, "MRct", false) != 0) ? ("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + mtxtDate.Text + "','" + Conversions.ToString(Conversion.Val((object)num11)) + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + lblAccCode.Text + "','" + lblAccountName.Text + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtAmount.Text), 2)) + "','0','" + txtChqNo.Text + "','" + txtChqDate.Text + "','" + txtBankName.Text + "','" + txtBillNo.Text + "','" + txtPart1.Text + "','" + txtPart2.Text + "','" + txtPart3.Text + "')") : ("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + mtxtDate.Text + "','" + Conversions.ToString(Conversion.Val((object)num11)) + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + lblAccCode.Text + "','" + lblAccountName.Text + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmount.Text), 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(txtIntAmount.Text), 2)) + "','0','" + Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2)) + "','" + txtChqNo.Text + "','" + txtChqDate.Text + "','" + txtBankName.Text + "','" + txtBillNo.Text + "','" + txtPart1.Text + "','" + txtPart2.Text + "','" + txtPart3.Text + "')"));
					oleDbCommand4 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					text = "Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtPrinAmount.Text), 2)) + "','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtIntAmount.Text), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtAmount.Text), 2)) + "','0')";
					oleDbCommand4 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					VNInstName = txtInstName.Text;
					VNChqNo = txtChqNo.Text;
					VNChqDate = txtChqDate.Text;
					VNBankName = txtBankName.Text;
					VNPart1 = txtPart1.Text;
					VNPart2 = txtPart2.Text;
					VNPart3 = txtPart3.Text;
				}
				if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText2 = default(string);
					if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
					{
						cmdText2 = "update SocAccount set Cl_Bal = Cl_Bal- " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountOld.Text.Trim()), 2)) + ", Tr_Db = Tr_Db - " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountOld.Text.Trim()), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(txtCashBankOld.Text)) + "";
					}
					if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
					{
						cmdText2 = "update SocAccount set Cl_Bal = Cl_Bal+ " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountOld.Text.Trim()), 2)) + ", Tr_Cr = Tr_Cr - " + Conversions.ToString(Math.Round(Conversion.Val(txtAmountOld.Text.Trim()), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(txtCashBankOld.Text)) + "";
					}
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText2, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection3.Close();
					cmdText2 = "Delete From SocTran where SocTranId =" + Conversions.ToString(Conversion.Val(lblTranId.Text.Trim())) + "";
					OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText2, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand8.ExecuteNonQuery();
					oleDbConnection3.Close();
					if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
					{
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocMember set Cl_Prin = Cl_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmountOld.Text.Trim()), 2)), ", Cl_Int = Cl_Int + "), Conversions.ToString(Math.Round(Conversion.Val(txtIntAmountOld.Text.Trim()), 2))), ", CrTR_Prin = CrTR_Prin - "), Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmountOld.Text.Trim()), 2))), ", CrTR_Int = CrTR_Int - "), Conversions.ToString(Math.Round(Conversion.Val(txtIntAmountOld.Text.Trim()), 2))), " where SocAccountMainId ="), DataGridView4.Rows[0].Cells[3].Value), (object)""));
					}
					if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
					{
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmountOld.Text.Trim()), 2)), ", Cl_Int = Cl_Int - "), Conversions.ToString(Math.Round(Conversion.Val(txtIntAmountOld.Text.Trim()), 2))), ", DrTR_Prin = DrTR_Prin - "), Conversions.ToString(Math.Round(Conversion.Val(txtPrinAmountOld.Text.Trim()), 2))), ", DrTR_Int = DrTR_Int - "), Conversions.ToString(Math.Round(Conversion.Val(txtIntAmountOld.Text.Trim()), 2))), " where SocAccountMainId ="), DataGridView4.Rows[0].Cells[3].Value), (object)""));
					}
					OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText2, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand9.ExecuteNonQuery();
					oleDbConnection3.Close();
					cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocTran where SocTranId =", DataGridView4.Rows[0].Cells[1].Value), (object)""));
					OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText2, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection3.Close();
				}
			}
			Close();
		}
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
		if (Operators.CompareString(txtMemCode.Text.Trim(), "", false) != 0)
		{
			Constant.SearchStr = txtMemCode.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmMember.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
		{
			lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			lblBldg.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[2].Value.ToString();
			lblWing.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[3].Value);
			lblFlatType.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[4].Value.ToString().Trim() + "-" + MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value.ToString().Trim();
			lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value);
			lblMemName.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
			lblMemId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
			lblMSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[9].Value);
			lblMGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[10].Value);
			lblMMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[11].Value);
			GetFillMemGrid();
			cmbCashbank.Focus();
			txtMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	public DataSet GetFillMemGrid()
	{
		clbal = 0.0;
		clprin = 0.0;
		clint = 0.0;
		DataGridView1.RowCount = 0;
		DataGridView1.ColumnCount = 10;
		DataGridView1.Columns[0].HeaderText = "Date";
		DataGridView1.Columns[1].HeaderText = "Particular";
		DataGridView1.Columns[2].HeaderText = "Debit";
		DataGridView1.Columns[3].HeaderText = "Credit";
		DataGridView1.Columns[4].HeaderText = "Balance";
		DataGridView1.Columns[5].Visible = false;
		DataGridView1.Columns[6].HeaderText = "Doc.No.";
		DataGridView1.Columns[7].Visible = false;
		DataGridView1.Columns[8].HeaderText = "Principal";
		DataGridView1.Columns[9].HeaderText = "Interest";
		DataGridView1.Columns[0].Width = 70;
		DataGridView1.Columns[1].Width = 100;
		DataGridView1.Columns[2].Width = 70;
		DataGridView1.Columns[3].Width = 70;
		DataGridView1.Columns[4].Width = 70;
		checked
		{
			int num = DataGridView1.ColumnCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView1.Columns[num2].SortMode = DataGridViewColumnSortMode.NotSortable;
				num2++;
			}
			DataGridView1.Columns[2].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[2].ValueType = typeof(double);
			DataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[3].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[3].ValueType = typeof(double);
			DataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[4].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[4].ValueType = typeof(double);
			DataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[8].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[8].ValueType = typeof(double);
			DataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[9].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[9].ValueType = typeof(double);
			DataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			int num5 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(lblMemId.Text), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[0].Value, false))
				{
					DataGridView1.Rows.Add();
					vbkname = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[26].Value);
					DataGridView1.Rows[0].Cells[1].Value = "Opening";
					DataGridView1.Rows[0].Cells[8].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[28].Value);
					DataGridView1.Rows[0].Cells[9].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num6].Cells[29].Value);
					if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(DataGridView1.Rows[0].Cells[8].Value, DataGridView1.Rows[0].Cells[9].Value), (object)0, false))
					{
						DataGridView1.Rows[0].Cells[2].Value = Operators.AddObject(DataGridView1.Rows[0].Cells[8].Value, DataGridView1.Rows[0].Cells[9].Value);
					}
					else
					{
						DataGridView1.Rows[0].Cells[3].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[0].Cells[8].Value, DataGridView1.Rows[0].Cells[9].Value));
					}
					DataGridView1.Rows[0].Cells[4].Value = Operators.AddObject(DataGridView1.Rows[0].Cells[8].Value, DataGridView1.Rows[0].Cells[9].Value);
					clbal = Conversions.ToDouble(DataGridView1.Rows[0].Cells[4].Value);
					clprin = Conversions.ToDouble(DataGridView1.Rows[0].Cells[8].Value);
					clint = Conversions.ToDouble(DataGridView1.Rows[0].Cells[9].Value);
				}
				num6++;
			}
			DataGridView5.DataSource = null;
			DataGridView5.RowCount = 0;
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " order by SocTran.SocTranDate asc", oleDbConnection);
			DataTable dataTable = new DataTable("SocTran");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView5.DataSource = dataTable;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			oleDbConnection.Close();
			int num8 = DataGridView5.RowCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				DataGridView1.Rows.Add();
				DataGridView1.Rows[num9 + 1].Cells[0].Value = DataGridView5.Rows[num9].Cells[8].Value.ToString().Substring(0, 10);
				if (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MBil", false) == 0)
				{
					DataGridView1.Rows[num9 + 1].Cells[6].Value = "INV - " + DataGridView5.Rows[num9].Cells[7].Value.ToString();
				}
				if (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MDbn", false) == 0)
				{
					DataGridView1.Rows[num9 + 1].Cells[6].Value = "DBN - " + DataGridView5.Rows[num9].Cells[7].Value.ToString();
				}
				if (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MCrn", false) == 0)
				{
					DataGridView1.Rows[num9 + 1].Cells[6].Value = "CRN - " + DataGridView5.Rows[num9].Cells[7].Value.ToString();
				}
				if (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MRct", false) == 0)
				{
					DataGridView1.Rows[num9 + 1].Cells[6].Value = "RCT - " + DataGridView5.Rows[num9].Cells[7].Value.ToString();
				}
				if (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MAdj", false) == 0)
				{
					DataGridView1.Rows[num9 + 1].Cells[6].Value = "ADJ - " + DataGridView5.Rows[num9].Cells[7].Value.ToString();
				}
				if (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MJnl", false) == 0)
				{
					DataGridView1.Rows[num9 + 1].Cells[6].Value = "JNL - " + DataGridView5.Rows[num9].Cells[7].Value.ToString();
				}
				if ((Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MAdj", false) == 0))
				{
					DataGridView1.Rows[num9 + 1].Cells[5].Value = DataGridView5.Rows[num9].Cells[16].Value.ToString();
				}
				if (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MRct", false) == 0)
				{
					DataGridView1.Rows[num9 + 1].Cells[1].Value = DataGridView5.Rows[num9].Cells[16].Value.ToString() + "-" + DataGridView5.Rows[num9].Cells[18].Value.ToString();
				}
				if ((Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MAdj", false) == 0))
				{
					DataGridView1.Rows[num9 + 1].Cells[7].Value = DataGridView5.Rows[num9].Cells[18].Value.ToString();
				}
				if ((Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MAdj", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MJnl", false) == 0))
				{
					DataGridView1.Rows[num9 + 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num9].Cells[12].Value);
					DataGridView1.Rows[num9 + 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num9].Cells[11].Value);
				}
				if ((Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num9].Cells[6].Value.ToString(), "MCrn", false) == 0))
				{
					DataGridView1.Rows[num9 + 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num9].Cells[12].Value);
					DataGridView1.Rows[num9 + 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num9].Cells[11].Value);
				}
				if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(DataGridView1.Rows[num9 + 1].Cells[8].Value, DataGridView1.Rows[num9 + 1].Cells[9].Value), (object)0, false))
				{
					DataGridView1.Rows[num9 + 1].Cells[2].Value = Operators.AddObject(DataGridView1.Rows[num9 + 1].Cells[8].Value, DataGridView1.Rows[num9 + 1].Cells[9].Value);
				}
				else
				{
					DataGridView1.Rows[num9 + 1].Cells[3].Value = Operators.NegateObject(Operators.AddObject(DataGridView1.Rows[num9 + 1].Cells[8].Value, DataGridView1.Rows[num9 + 1].Cells[9].Value));
				}
				DataGridView1.Rows[num9 + 1].Cells[4].Value = Operators.AddObject(Operators.AddObject((object)clbal, DataGridView1.Rows[num9 + 1].Cells[8].Value), DataGridView1.Rows[num9 + 1].Cells[9].Value);
				clbal = Conversions.ToDouble(DataGridView1.Rows[num9 + 1].Cells[4].Value);
				clprin = Conversions.ToDouble(Operators.AddObject((object)clprin, DataGridView1.Rows[num9 + 1].Cells[8].Value));
				clint = Conversions.ToDouble(Operators.AddObject((object)clint, DataGridView1.Rows[num9 + 1].Cells[9].Value));
				num9++;
			}
			DataGridView6.DataSource = null;
			DataGridView6.RowCount = 0;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType = 'MBil' and SocTran.SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " order by SocTran.SocTranDate DESC", oleDbConnection);
			DataTable dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView6.DataSource = dataTable2;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			oleDbConnection.Close();
			cmbBillNo.Items.Clear();
			cmbBillNo.Items.Add(" ");
			cmbBillNo.Items.Add("On A/c.");
			int num11 = DataGridView6.RowCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num4 = num11;
				if (num13 > num4)
				{
					break;
				}
				cmbBillNo.Items.Add("Bill No.:" + DataGridView6.Rows[num12].Cells[7].Value.ToString() + "- Dated " + DataGridView6.Rows[num12].Cells[8].Value.ToString().Substring(0, 10));
				num12++;
			}
			DataGridView1.Rows.Add();
			DataGridView1.Rows[DataGridView5.RowCount + 1].Cells[1].Value = "Closing";
			DataGridView1.Rows[DataGridView5.RowCount + 1].Cells[4].Value = clbal;
			DataGridView1.Rows[DataGridView5.RowCount + 1].Cells[8].Value = clprin;
			DataGridView1.Rows[DataGridView5.RowCount + 1].Cells[9].Value = clint;
			btnBalPrin.Text = clprin.ToString("#.#0");
			btnBalInt.Text = Conversion.Val((object)(clbal - clprin)).ToString("#.#0");
			btnTotal.Text = clbal.ToString("#.#0");
			grpMemBal.Visible = true;
			DataGridView1.ClearSelection();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
	}

	private void mtxtDate_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDate.Text.ToString()))
		{
			mtxtDate.Focus();
		}
		else if (!generalValidation.VdateRange(Conversions.ToDate(mtxtDate.Text)))
		{
			mtxtDate.Focus();
		}
	}

	private void txtNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				if (e.KeyCode == Keys.Return)
				{
					txtReferenceNo.Focus();
				}
			}
			else if (e.KeyCode == Keys.Return)
			{
				mtxtDate.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void txtNo_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtNo.Text) & (Operators.CompareString(txtNo.Text, "", false) != 0))
		{
			txtNo.Focus();
		}
	}

	private void txtNo_TextChanged(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtNo.Text) & (Operators.CompareString(txtNo.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)Constant.SMsgNumValid, (MsgBoxStyle)0, (object)null);
			txtNo.Focus();
		}
	}

	private void txtAmount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				btnSave.Focus();
			}
			else
			{
				txtPrinAmount.Focus();
			}
		}
	}

	private void txtAmount_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtAmount.Text) | (Conversion.Val(txtAmount.Text) == 0.0))
		{
			txtAmount.Focus();
		}
		else
		{
			if (!((Conversion.Val(txtAmount.Text) > 0.0) & (Operators.CompareString(btnSave.Text, "&Save", false) == 0)))
			{
				return;
			}
			if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
			{
				if (Operators.CompareString(Constant.SocIntprio, "Interest First", false) == 0)
				{
					if (Conversions.ToDouble(txtAmount.Text) <= clint)
					{
						txtIntAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2));
						txtPrinAmount.Text = Conversions.ToString(0);
					}
					else
					{
						txtIntAmount.Text = Conversions.ToString(Math.Round(Conversion.Val((object)clint), 2));
						txtPrinAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text) - clint, 2));
					}
				}
				else if (Conversions.ToDouble(txtAmount.Text) <= clprin)
				{
					txtIntAmount.Text = Conversions.ToString(0);
					txtPrinAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text), 2));
				}
				else if (Conversion.Val(txtAmount.Text) - clprin <= clint)
				{
					txtIntAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text) - clprin, 2));
					txtPrinAmount.Text = Conversions.ToString(Math.Round(clprin, 2));
				}
				else
				{
					txtIntAmount.Text = Conversions.ToString(Math.Round(clint, 2));
					txtPrinAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text) - clint, 2));
				}
			}
			txtIntAmount.Text = Conversion.Val(txtIntAmount.Text).ToString("0.00");
			txtPrinAmount.Text = Conversion.Val(txtPrinAmount.Text).ToString("0.00");
		}
	}

	private void cmbBillNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPart1.Focus();
		}
	}

	private void cmbBillNo_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtBillNo.Text = cmbBillNo.Text;
	}

	public DataSet CommaConvert()
	{
		txtChqNo.Text = txtChqNo.Text.ToString().Replace("'", "''");
		txtChqDate.Text = txtChqDate.Text.ToString().Replace("'", "''");
		txtBankName.Text = txtBankName.Text.ToString().Replace("'", "''");
		txtPart1.Text = txtPart1.Text.ToString().Replace("'", "''");
		txtPart2.Text = txtPart2.Text.ToString().Replace("'", "''");
		txtPart3.Text = txtPart3.Text.ToString().Replace("'", "''");
		txtBillNo.Text = txtBillNo.Text.ToString().Replace("'", "''");
		lblMemCode.Text = lblMemCode.Text.ToString().Replace("'", "''");
		txtInstName.Text = txtInstName.Text.ToString().Replace("'", "''");
		lblMemName.Text = lblMemName.Text.ToString().Replace("'", "''");
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet FrmIntilize()
	{
		cmbBillNo.Items.Clear();
		grpVisible.Visible = false;
		grpMemBal.Visible = true;
		vbkname = "";
		checked
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) != 0)
			{
				txtBillNo.Visible = true;
				cmbBillNo.Visible = false;
				txtPrinAmount.TabStop = true;
				txtIntAmount.TabStop = true;
				lblTranId.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[0].Value);
				txtNo.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[7].Value);
				mtxtDate.Text = DataGridView8.Rows[0].Cells[8].Value.ToString();
				lblOldTranNo.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[7].Value);
				mtxtClearDate.Text = DataGridView8.Rows[0].Cells[15].Value.ToString();
				if (Operators.ConditionalCompareObjectEqual(DataGridView8.Rows[0].Cells[4].Value, (object)Constant.SocCashBank, false))
				{
					rb1.Checked = true;
				}
				else
				{
					rb2.Checked = true;
				}
				GetFillCashCmb();
				cmbCashbank.SelectedValue = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[2].Value);
				txtCashBankOld.Text = DataGridView8.Rows[0].Cells[2].Value.ToString();
				if (rb2.Checked)
				{
					lblAccountMainId.Text = DataGridView8.Rows[0].Cells[2].Value.ToString();
					int num = 0;
					int index = -1;
					int num2 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num3].Cells[0].Value.ToString().Trim(), lblAccountMainId.Text.Trim(), false) == 0)
						{
							num++;
							index = num3;
						}
						num3++;
					}
					if (num == 1)
					{
						txtCashBank.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
						lblAccountMainId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
						lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
						lblSubGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[2].Value.ToString().Trim();
						lblGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[3].Value.ToString().Trim();
						lblMainGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[4].Value.ToString().Trim();
						lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
						txtAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
					}
				}
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					txtIntAmount.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[11].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					txtPrinAmount.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[12].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					txtAmount.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.Rows[0].Cells[13].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					txtIntAmount.Text = Conversion.Val(Operators.NegateObject(DataGridView8.Rows[0].Cells[11].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					txtPrinAmount.Text = Conversion.Val(Operators.NegateObject(DataGridView8.Rows[0].Cells[12].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					txtAmount.Text = Conversion.Val(Operators.NegateObject(DataGridView8.Rows[0].Cells[13].Value)).ToString("0.00");
				}
				txtIntAmountOld.Text = DataGridView8.Rows[0].Cells[11].Value.ToString();
				txtPrinAmountOld.Text = DataGridView8.Rows[0].Cells[12].Value.ToString();
				txtAmountOld.Text = DataGridView8.Rows[0].Cells[13].Value.ToString();
				txtChqNo.Text = DataGridView8.Rows[0].Cells[16].Value.ToString();
				txtChqDate.Text = DataGridView8.Rows[0].Cells[17].Value.ToString();
				txtBankName.Text = DataGridView8.Rows[0].Cells[18].Value.ToString();
				txtBillNo.Text = DataGridView8.Rows[0].Cells[19].Value.ToString();
				txtPart1.Text = DataGridView8.Rows[0].Cells[20].Value.ToString();
				txtPart2.Text = DataGridView8.Rows[0].Cells[21].Value.ToString();
				txtPart3.Text = DataGridView8.Rows[0].Cells[22].Value.ToString();
				txtInstName.Text = DataGridView8.Rows[0].Cells[26].Value.ToString();
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemName,SocTran.* FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE SocTran.SocTranType='" + lblType.Text + "' and SocTran.MainAccount='N' and SocTran.SocTranNo = " + Conversions.ToString(Conversion.Val(txtNo.Text)) + " order by SocTran.SocTranNo asc", oleDbConnection);
				DataTable dataTable = new DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView4.DataSource = dataTable;
				DataGridView4.ReadOnly = true;
				DataGridView4.RowHeadersVisible = false;
				DataGridView4.AllowUserToAddRows = false;
				oleDbConnection.Close();
				int num6 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[0].Cells[3].Value, MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[0].Value, false))
					{
						lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[7].Value);
						txtMemCode.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[7].Value);
						lblBldg.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[8].Value);
						lblWing.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[9].Value);
						lblFlatType.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[10].Value.ToString().Trim() + "-" + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[11].Value.ToString().Trim();
						lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[11].Value);
						lblMemName.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[14].Value);
						lblMemId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[0].Value);
						lblMSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[2].Value);
						lblMGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[3].Value);
						lblMMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num7].Cells[4].Value);
					}
					num7++;
				}
				GetFillMemGrid();
				if (Operators.CompareString(lblTranStat.Text, "Yes", false) == 0)
				{
					lblReferenceNo.Visible = true;
					txtReferenceNo.Visible = true;
				}
				else
				{
					lblReferenceNo.Visible = false;
					txtReferenceNo.Visible = false;
				}
			}
			else
			{
				txtPrinAmount.TabStop = false;
				txtIntAmount.TabStop = false;
				DataGridView1.RowCount = 0;
				txtAmount.Text = "";
				txtIntAmount.Text = "";
				txtPrinAmount.Text = "";
				txtChqNo.Text = "";
				txtChqDate.Text = "";
				txtBankName.Text = "";
				txtPart1.Text = "";
				txtPart2.Text = "";
				txtPart3.Text = "";
				txtBillNo.Text = "";
				txtBillNo.Visible = false;
				cmbBillNo.Visible = true;
				lblMemCode.Text = "";
				txtMemCode.Text = "";
				lblMemName.Text = "";
				lblFlatNo.Text = "";
				lblFlatType.Text = "";
				lblBldg.Text = "";
				lblWing.Text = "";
				lblMemId.Text = Conversions.ToString(0);
				txtNo.Text = Conversions.ToString(Conversions.ToDouble(txtNo.Text) + 1.0);
				if (Operators.CompareString(lblTranStat.Text, "Yes", false) == 0)
				{
					lblReferenceNo.Visible = true;
					txtReferenceNo.Visible = true;
				}
				else
				{
					lblReferenceNo.Visible = false;
					txtReferenceNo.Visible = false;
				}
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				txtNo.Enabled = false;
				mtxtDate.Enabled = false;
				btnList.Enabled = false;
				cmbCashbank.Enabled = false;
				txtAmount.Enabled = false;
				txtInstName.Enabled = false;
				txtChqNo.Enabled = false;
				txtChqDate.Enabled = false;
				txtBankName.Enabled = false;
				txtBillNo.Enabled = false;
				txtPart1.Enabled = false;
				txtPart2.Enabled = false;
				txtPart3.Enabled = false;
				txtPrinAmount.Enabled = false;
				txtIntAmount.Enabled = false;
				txtMemCode.Enabled = false;
				rb1.Enabled = false;
				rb2.Enabled = false;
				GroupBox3.Enabled = false;
				btnSave.Focus();
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void rb1_Click(object sender, EventArgs e)
	{
		GetFillCashCmb();
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		GetFillCashCmb();
	}

	private void txtInstName_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtInstName.Text = VNInstName;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && Conversions.ToDouble(lblMemId.Text.Trim()) != 0.0)
		{
			txtInstName.Text = GetAltR(lblMemId.Text.Trim(), 9);
		}
		if (e.KeyCode == Keys.Return)
		{
			txtChqNo.Focus();
		}
	}

	private void txtChqNo_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtChqNo.Text = VNChqNo;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && Conversions.ToDouble(lblMemId.Text.Trim()) != 0.0)
		{
			txtChqNo.Text = GetAltR(lblMemId.Text.Trim(), 2);
		}
		if (e.KeyCode == Keys.Return)
		{
			txtChqDate.Focus();
		}
	}

	private void txtChqDate_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtChqDate.Text = VNChqDate;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && Conversions.ToDouble(lblMemId.Text.Trim()) != 0.0)
		{
			txtChqDate.Text = GetAltR(lblMemId.Text.Trim(), 3);
		}
		if (e.KeyCode == Keys.Return)
		{
			txtBankName.Focus();
		}
	}

	private void txtBankName_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.B) ? true : false)
		{
			txtBankName.Text = vbkname;
		}
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtBankName.Text = VNBankName;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && Conversions.ToDouble(lblMemId.Text.Trim()) != 0.0)
		{
			txtBankName.Text = GetAltR(lblMemId.Text.Trim(), 4);
		}
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Bank";
			MyProject.Forms.frmPartList.txtSearchbox.Text = txtBankName.Text;
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtBankName.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.F6)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Particular";
			MyProject.Forms.frmPartList.txtSearchbox.Text = txtBankName.Text;
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtBankName.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if ((Operators.CompareString(btnSave.Text, "&Save", false) == 0) & (e.KeyCode == Keys.Return))
		{
			cmbBillNo.Focus();
		}
		if ((Operators.CompareString(btnSave.Text, "&Save", false) != 0) & (e.KeyCode == Keys.Return))
		{
			txtBillNo.Focus();
		}
	}

	private void txtPart1_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtPart1.Text = VNPart1;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && Conversions.ToDouble(lblMemId.Text.Trim()) != 0.0)
		{
			txtPart1.Text = GetAltR(lblMemId.Text.Trim(), 6);
		}
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Bank";
			MyProject.Forms.frmPartList.txtSearchbox.Text = txtPart1.Text;
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart1.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.F6)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Particular";
			MyProject.Forms.frmPartList.txtSearchbox.Text = txtPart1.Text;
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart1.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.Return)
		{
			txtPart2.Focus();
		}
	}

	private void txtPart2_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtPart2.Text = VNPart2;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && Conversions.ToDouble(lblMemId.Text.Trim()) != 0.0)
		{
			txtPart2.Text = GetAltR(lblMemId.Text.Trim(), 7);
		}
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Bank";
			MyProject.Forms.frmPartList.txtSearchbox.Text = txtPart2.Text;
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart2.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.F6)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Particular";
			MyProject.Forms.frmPartList.txtSearchbox.Text = txtPart2.Text;
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart2.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.Return)
		{
			txtAmount.Focus();
		}
	}

	private void txtPart3_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtPart3.Text = VNPart3;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && Conversions.ToDouble(lblMemId.Text.Trim()) != 0.0)
		{
			txtPart3.Text = GetAltR(lblMemId.Text.Trim(), 8);
		}
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Bank";
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart3.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.F6)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Particular";
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart3.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}

	private void txtMemCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbCashbank.Focus();
		}
		if ((e.Control && e.KeyCode == Keys.Tab) ? true : false)
		{
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Name";
			Constant.SearchStr = "";
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				lblBldg.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[2].Value.ToString();
				lblWing.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[3].Value);
				lblFlatType.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[4].Value.ToString().Trim() + "-" + MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value.ToString().Trim();
				lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value);
				lblMemName.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
				lblMemId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
				lblMSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[9].Value);
				lblMGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[10].Value);
				lblMMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[11].Value);
				txtMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				GetFillMemGrid();
				cmbCashbank.Focus();
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtMemCode_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(txtMemCode.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[7].Value);
				lblBldg.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[8].Value);
				lblWing.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[9].Value);
				lblFlatType.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[10].Value.ToString().Trim() + "-" + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[11].Value.ToString().Trim();
				lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[11].Value);
				lblMemName.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[14].Value);
				lblMemId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[0].Value);
				lblMSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[2].Value);
				lblMGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[3].Value);
				lblMMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[index].Cells[4].Value);
				GetFillMemGrid();
				cmbCashbank.Focus();
				return;
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
			MyProject.Forms.frmMember.lblSearchType.Text = "Search By Code";
			if (Operators.CompareString(txtMemCode.Text.Trim(), "", false) != 0)
			{
				Constant.SearchStr = txtMemCode.Text;
			}
			else
			{
				Constant.SearchStr = "";
			}
			MyProject.Forms.frmMember.Visible = false;
			MyProject.Forms.frmMember.Close();
			MyProject.Forms.frmMember.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmMember.DataGridView2.SelectedRows.Count == 1))
			{
				lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				lblBldg.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[2].Value.ToString();
				lblWing.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[3].Value);
				lblFlatType.Text = MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[4].Value.ToString().Trim() + "-" + MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value.ToString().Trim();
				lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[5].Value);
				lblMemName.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[6].Value);
				lblMemId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value);
				lblMSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[9].Value);
				lblMGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[10].Value);
				lblMMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[11].Value);
				GetFillMemGrid();
				cmbCashbank.Focus();
				txtMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtAmount_Validated(object sender, EventArgs e)
	{
		txtAmount.Text = Conversion.Val(txtAmount.Text).ToString("0.00");
	}

	private void txtPrinAmount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntAmount.Focus();
		}
	}

	private void txtPrinAmount_Validated(object sender, EventArgs e)
	{
		txtPrinAmount.Text = Conversion.Val(txtPrinAmount.Text).ToString("0.00");
	}

	private void txtIntAmount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}

	private void txtIntAmount_Validated(object sender, EventArgs e)
	{
		txtIntAmount.Text = Conversion.Val(txtIntAmount.Text).ToString("0.00");
	}

	private void txtReferenceNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void txtReferenceNo_Validated(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.* FROM SocTran WHERE(((SocTran.SocTranType) = 'MRct') And ((SocTran.SocTranNo) = " + Conversions.ToString(Conversion.Val(txtReferenceNo.Text)) + ")) ORDER BY SocTran.MainAccount DESC", oleDbConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		if (DataGridView3.RowCount <= 0)
		{
			return;
		}
		mtxtDate.Text = Conversions.ToString(DataGridView3.Rows[0].Cells[8].Value);
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocMember.MemName,SocTran.* FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE SocTran.SocTranType='MRct' and SocTran.MainAccount='N' and SocTran.SocTranNo = " + Conversions.ToString(Conversion.Val(txtReferenceNo.Text)) + " order by SocTran.SocTranNo asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView4.DataSource = dataTable2;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		oleDbConnection.Close();
		checked
		{
			int num = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[0].Cells[3].Value, MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[0].Value, false))
				{
					lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[7].Value);
					txtMemCode.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[7].Value);
					lblBldg.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[8].Value);
					lblWing.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[9].Value);
					lblFlatType.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[10].Value.ToString().Trim() + "-" + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[11].Value.ToString().Trim();
					lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[11].Value);
					lblMemName.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[14].Value);
					lblMemId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[0].Value);
					lblMSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[2].Value);
					lblMGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[3].Value);
					lblMMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[4].Value);
				}
				num2++;
			}
			GetFillMemGrid();
			if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[0].Cells[4].Value, (object)Constant.SocCashBank, false))
			{
				rb1.Checked = true;
			}
			else
			{
				rb2.Checked = true;
			}
			GetFillCashCmb();
			cmbCashbank.SelectedValue = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[2].Value);
			if (rb2.Checked)
			{
				lblAccountMainId.Text = Conversions.ToString(DataGridView3.Rows[0].Cells[2].Value);
				int num5 = 0;
				int index = -1;
				int num6 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num4 = num6;
					if (num8 > num4)
					{
						break;
					}
					if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num7].Cells[0].Value.ToString().Trim(), lblAccountMainId.Text.Trim(), false) == 0)
					{
						num5++;
						index = num7;
					}
					num7++;
				}
				if (num5 == 1)
				{
					txtCashBank.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
					lblAccountMainId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
					lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
					lblSubGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[2].Value.ToString().Trim();
					lblGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[3].Value.ToString().Trim();
					lblMainGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[4].Value.ToString().Trim();
					lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
					txtAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				}
			}
			txtAmount.Text = Conversions.ToString(DataGridView3.Rows[0].Cells[13].Value);
			txtPrinAmount.Text = Conversions.ToString(DataGridView3.Rows[0].Cells[12].Value);
			txtIntAmount.Text = Conversions.ToString(DataGridView3.Rows[0].Cells[11].Value);
			txtInstName.Text = DataGridView3.Rows[0].Cells[26].Value.ToString();
			txtChqNo.Text = DataGridView3.Rows[0].Cells[16].Value.ToString();
			txtChqDate.Text = DataGridView3.Rows[0].Cells[17].Value.ToString();
			txtBankName.Text = DataGridView3.Rows[0].Cells[18].Value.ToString();
			cmbBillNo.Text = DataGridView3.Rows[0].Cells[19].Value.ToString();
			txtPart1.Text = DataGridView3.Rows[0].Cells[20].Value.ToString();
			txtPart2.Text = DataGridView3.Rows[0].Cells[21].Value.ToString();
			txtPart3.Text = DataGridView3.Rows[0].Cells[22].Value.ToString();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemCode.Focus();
		}
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtChqNo.Focus();
		}
	}

	private void txtBillNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPart1.Focus();
		}
	}

	private void btnHide_Click(object sender, EventArgs e)
	{
		GroupBox3.Visible = false;
		GroupBox groupBox = GroupBox1;
		Point location = new Point(200, 99);
		groupBox.Location = location;
		GroupBox groupBox2 = grpMemBal;
		location = new Point(200, 56);
		groupBox2.Location = location;
		btnHide.Visible = false;
		btnShow.Visible = true;
		Constant.ShowMemAc = "Hide";
	}

	private void btnShow_Click(object sender, EventArgs e)
	{
		GroupBox3.Visible = true;
		GroupBox groupBox = GroupBox1;
		Point location = new Point(1, 99);
		groupBox.Location = location;
		GroupBox groupBox2 = grpMemBal;
		location = new Point(1, 56);
		groupBox2.Location = location;
		btnHide.Visible = true;
		btnShow.Visible = false;
		Constant.ShowMemAc = "Show";
	}

	public string GetAltR(string abc, int xyz)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocDescRep.* FROM SocDescRep order by AccId asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocDescRep");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView7.DataSource = dataTable;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		oleDbConnection.Close();
		checked
		{
			int num = DataGridView7.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(abc, DataGridView7.Rows[num2].Cells[1].Value.ToString(), false) == 0)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[xyz].Value)))
					{
						return Conversions.ToString(DataGridView7.Rows[num2].Cells[xyz].Value);
					}
					return "";
				}
				num2++;
			}
			string result = default(string);
			return result;
		}
	}

	private void btnlistAccount_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		MyProject.Forms.frmAccount.lblAccountType.Text = "All";
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Code";
		if (Operators.CompareString(lblAccountName.Text, "<- Click For Account List", false) != 0)
		{
			Constant.SearchStr = lblAccCode.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCashBank.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblAccountMainId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblAccountName.Text = MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value.ToString();
			lblSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[6].Value);
			lblGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[7].Value);
			lblMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[8].Value);
			lblAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			txtAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
		}
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		GetFillCashCmb();
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void txtAccCode_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			int num2 = MyProject.Forms.frmConstantGrid.DataGridViewAccount.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[num3].Cells[7].Value.ToString().Trim(), txtAccCode.Text.Trim(), false) == 0)
				{
					num++;
					index = num3;
				}
				num3++;
			}
			if (num == 1)
			{
				txtCashBank.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccountMainId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
				lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
				lblSubGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[2].Value.ToString().Trim();
				lblGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[3].Value.ToString().Trim();
				lblMainGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[4].Value.ToString().Trim();
				lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				txtAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				return;
			}
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			MyProject.Forms.frmAccount.lblAccountType.Text = "All";
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "Q";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Code";
			Constant.SearchStr = txtAccCode.Text.Trim();
			MyProject.Forms.frmAccount.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
			{
				txtCashBank.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
				lblAccountMainId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
				lblAccountName.Text = MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value.ToString();
				lblSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[6].Value);
				lblGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[7].Value);
				lblMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[8].Value);
				lblAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				txtAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			}
			GetFillCashCmb();
			Constant.SearchStat = false;
			Constant.SearchStr = "";
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
		}
	}
}
