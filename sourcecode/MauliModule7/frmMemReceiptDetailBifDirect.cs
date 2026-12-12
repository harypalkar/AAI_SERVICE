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
public class frmMemReceiptDetailBifDirect : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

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

	[AccessedThroughProperty("btnDiff")]
	private Button _btnDiff;

	[AccessedThroughProperty("btnAmountBif")]
	private Button _btnAmountBif;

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

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnArrearsTotal")]
	private Button _btnArrearsTotal;

	[AccessedThroughProperty("txtMonth")]
	private TextBox _txtMonth;

	[AccessedThroughProperty("btnNoMonth")]
	private Button _btnNoMonth;

	[AccessedThroughProperty("btnAdjustArrears")]
	private Button _btnAdjustArrears;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("DataGridView12")]
	private DataGridView _DataGridView12;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("DataGridView13")]
	private DataGridView _DataGridView13;

	[AccessedThroughProperty("DataGridView14")]
	private DataGridView _DataGridView14;

	[AccessedThroughProperty("lblTranNo")]
	private Label _lblTranNo;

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

	private DateTime vdate;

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
			EventHandler value2 = mtxtDate_Validated;
			EventHandler value3 = mtxtDate_GotFocus;
			KeyEventHandler value4 = mtxtDate_KeyDown;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated -= value2;
				_mtxtDate.GotFocus -= value3;
				_mtxtDate.KeyDown -= value4;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated += value2;
				_mtxtDate.GotFocus += value3;
				_mtxtDate.KeyDown += value4;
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
			EventHandler value2 = txtAmount_LostFocus;
			KeyEventHandler value3 = txtAmount_KeyDown;
			EventHandler value4 = txtAmount_Validated;
			if (_txtAmount != null)
			{
				_txtAmount.LostFocus -= value2;
				_txtAmount.KeyDown -= value3;
				_txtAmount.Validated -= value4;
			}
			_txtAmount = value;
			if (_txtAmount != null)
			{
				_txtAmount.LostFocus += value2;
				_txtAmount.KeyDown += value3;
				_txtAmount.Validated += value4;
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

	internal virtual Button btnDiff
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDiff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnDiff = value;
		}
	}

	internal virtual Button btnAmountBif
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAmountBif;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnAmountBif = value;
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
			DataGridViewCellValidatingEventHandler value2 = DataGridView9_CellValidating;
			DataGridViewCellEventHandler value3 = DataGridView9_CellEndEdit;
			if (_DataGridView9 != null)
			{
				_DataGridView9.CellValidating -= value2;
				_DataGridView9.CellEndEdit -= value3;
			}
			_DataGridView9 = value;
			if (_DataGridView9 != null)
			{
				_DataGridView9.CellValidating += value2;
				_DataGridView9.CellEndEdit += value3;
			}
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

	internal virtual Button btnArrearsTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnArrearsTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnArrearsTotal = value;
		}
	}

	internal virtual TextBox txtMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonth = value;
		}
	}

	internal virtual Button btnNoMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNoMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNoMonth_Click;
			if (_btnNoMonth != null)
			{
				_btnNoMonth.Click -= value2;
			}
			_btnNoMonth = value;
			if (_btnNoMonth != null)
			{
				_btnNoMonth.Click += value2;
			}
		}
	}

	internal virtual Button btnAdjustArrears
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdjustArrears;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdjustArrears_Click;
			if (_btnAdjustArrears != null)
			{
				_btnAdjustArrears.Click -= value2;
			}
			_btnAdjustArrears = value;
			if (_btnAdjustArrears != null)
			{
				_btnAdjustArrears.Click += value2;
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

	internal virtual DataGridView DataGridView10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView10 = value;
		}
	}

	internal virtual DataGridView DataGridView11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView11 = value;
		}
	}

	internal virtual DataGridView DataGridView12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView12 = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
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

	internal virtual DataGridView DataGridView13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView13 = value;
		}
	}

	internal virtual DataGridView DataGridView14
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView14 = value;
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

	[DebuggerNonUserCode]
	public frmMemReceiptDetailBifDirect()
	{
		base.KeyDown += frmMemReceiptDetailBifDirect_KeyDown;
		base.Load += frmMemReceiptDetailBifDirect_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemReceiptDetailBifDirect));
		this.btnExit = new System.Windows.Forms.Button();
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
		this.DataGridView13 = new System.Windows.Forms.DataGridView();
		this.DataGridView12 = new System.Windows.Forms.DataGridView();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.Label13 = new System.Windows.Forms.Label();
		this.btnBalPrin = new System.Windows.Forms.Button();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.grpMemBal = new System.Windows.Forms.GroupBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lblTranStat = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.mtxtClearDate = new System.Windows.Forms.MaskedTextBox();
		this.lblOldTranNo = new System.Windows.Forms.Label();
		this.lblType = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnHide = new System.Windows.Forms.Button();
		this.btnShow = new System.Windows.Forms.Button();
		this.cmbBillNo = new System.Windows.Forms.ComboBox();
		this.btnAmountBif = new System.Windows.Forms.Button();
		this.btnDiff = new System.Windows.Forms.Button();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnAdjustArrears = new System.Windows.Forms.Button();
		this.btnNoMonth = new System.Windows.Forms.Button();
		this.txtMonth = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtReferenceNo = new System.Windows.Forms.TextBox();
		this.btnArrearsTotal = new System.Windows.Forms.Button();
		this.gpMember = new System.Windows.Forms.GroupBox();
		this.txtMemCode = new System.Windows.Forms.TextBox();
		this.gpAccount = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.txtInstName = new System.Windows.Forms.TextBox();
		this.btnSave = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.DataGridView14 = new System.Windows.Forms.DataGridView();
		this.lblTranNo = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView13).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.gpMember.SuspendLayout();
		this.gpAccount.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView14).BeginInit();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(128, 572);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 20;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNo;
		location = new System.Drawing.Point(87, 21);
		textBox.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox2 = this.txtNo;
		size = new System.Drawing.Size(85, 22);
		textBox2.Size = size;
		this.txtNo.TabIndex = 0;
		this.lblReferenceNo.AutoSize = true;
		this.lblReferenceNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblReferenceNo;
		location = new System.Drawing.Point(175, 25);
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
		location = new System.Drawing.Point(430, 24);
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
		location = new System.Drawing.Point(375, 27);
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
		location = new System.Drawing.Point(87, 336);
		textBox3.Location = location;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox4 = this.txtAmount;
		size = new System.Drawing.Size(172, 22);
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
		location = new System.Drawing.Point(7, 288);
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
		location = new System.Drawing.Point(7, 224);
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
		location = new System.Drawing.Point(7, 201);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(64, 16);
		label14.Size = size;
		this.Label8.TabIndex = 103;
		this.Label8.Text = "Chq.Date";
		this.txtPart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtPart2;
		location = new System.Drawing.Point(86, 309);
		textBox9.Location = location;
		this.txtPart2.MaxLength = 80;
		this.txtPart2.Name = "txtPart2";
		System.Windows.Forms.TextBox textBox10 = this.txtPart2;
		size = new System.Drawing.Size(173, 22);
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
		location = new System.Drawing.Point(86, 279);
		textBox13.Location = location;
		this.txtPart1.MaxLength = 80;
		this.txtPart1.Name = "txtPart1";
		System.Windows.Forms.TextBox textBox14 = this.txtPart1;
		size = new System.Drawing.Size(173, 22);
		textBox14.Size = size;
		this.txtPart1.TabIndex = 13;
		this.txtBankName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtBankName;
		location = new System.Drawing.Point(86, 225);
		textBox15.Location = location;
		this.txtBankName.MaxLength = 80;
		this.txtBankName.Name = "txtBankName";
		System.Windows.Forms.TextBox textBox16 = this.txtBankName;
		size = new System.Drawing.Size(173, 22);
		textBox16.Size = size;
		this.txtBankName.TabIndex = 11;
		this.txtChqDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtChqDate;
		location = new System.Drawing.Point(86, 198);
		textBox17.Location = location;
		this.txtChqDate.MaxLength = 20;
		this.txtChqDate.Name = "txtChqDate";
		System.Windows.Forms.TextBox textBox18 = this.txtChqDate;
		size = new System.Drawing.Size(173, 22);
		textBox18.Size = size;
		this.txtChqDate.TabIndex = 10;
		this.txtChqNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtChqNo;
		location = new System.Drawing.Point(86, 170);
		textBox19.Location = location;
		this.txtChqNo.MaxLength = 25;
		this.txtChqNo.Name = "txtChqNo";
		System.Windows.Forms.TextBox textBox20 = this.txtChqNo;
		size = new System.Drawing.Size(173, 22);
		textBox20.Size = size;
		this.txtChqNo.TabIndex = 9;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(7, 342);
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
		this.DataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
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
		location = new System.Drawing.Point(7, 19);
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
		size = new System.Drawing.Size(445, 589);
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
		System.Windows.Forms.Button button3 = this.btnList;
		location = new System.Drawing.Point(8, 14);
		button3.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button4 = this.btnList;
		size = new System.Drawing.Size(23, 24);
		button4.Size = size;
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
		this.grpVisible.Controls.Add(this.lblTranNo);
		this.grpVisible.Controls.Add(this.DataGridView14);
		this.grpVisible.Controls.Add(this.DataGridView13);
		this.grpVisible.Controls.Add(this.DataGridView12);
		this.grpVisible.Controls.Add(this.DataGridView11);
		this.grpVisible.Controls.Add(this.DataGridView10);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.GroupBox7);
		this.grpVisible.Controls.Add(this.Label13);
		this.grpVisible.Controls.Add(this.btnBalPrin);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.grpMemBal);
		this.grpVisible.Controls.Add(this.Label14);
		this.grpVisible.Controls.Add(this.GroupBox5);
		this.grpVisible.Controls.Add(this.lblTranStat);
		this.grpVisible.Controls.Add(this.Label12);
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
		location = new System.Drawing.Point(893, 39);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(154, 74);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 130;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView13.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView13.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView13.DefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView13;
		location = new System.Drawing.Point(67, 29);
		dataGridView9.Location = location;
		this.DataGridView13.Name = "DataGridView13";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView13;
		size = new System.Drawing.Size(20, 17);
		dataGridView10.Size = size;
		this.DataGridView13.TabIndex = 155;
		this.DataGridView12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView12;
		location = new System.Drawing.Point(63, 29);
		dataGridView11.Location = location;
		this.DataGridView12.Name = "DataGridView12";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView12;
		size = new System.Drawing.Size(29, 16);
		dataGridView12.Size = size;
		this.DataGridView12.TabIndex = 154;
		this.DataGridView11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView11;
		location = new System.Drawing.Point(47, 27);
		dataGridView13.Location = location;
		this.DataGridView11.Name = "DataGridView11";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView11;
		size = new System.Drawing.Size(29, 16);
		dataGridView14.Size = size;
		this.DataGridView11.TabIndex = 147;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView10.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView10.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView10;
		location = new System.Drawing.Point(37, 9);
		dataGridView15.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView10;
		size = new System.Drawing.Size(10, 14);
		dataGridView16.Size = size;
		this.DataGridView10.TabIndex = 153;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView8.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView8.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView8;
		location = new System.Drawing.Point(25, 44);
		dataGridView17.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView8;
		size = new System.Drawing.Size(20, 17);
		dataGridView18.Size = size;
		this.DataGridView8.TabIndex = 141;
		this.GroupBox7.Controls.Add(this.txtIntAmount);
		this.GroupBox7.Controls.Add(this.Label6);
		this.GroupBox7.Controls.Add(this.txtPrinAmount);
		this.GroupBox7.Controls.Add(this.Label10);
		this.GroupBox7.Controls.Add(this.DataGridView6);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox7;
		location = new System.Drawing.Point(49, 35);
		groupBox3.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox7;
		size = new System.Drawing.Size(26, 23);
		groupBox4.Size = size;
		this.GroupBox7.TabIndex = 17;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Interest Bifurcation";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView6;
		location = new System.Drawing.Point(-9, 1);
		dataGridView19.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView6;
		size = new System.Drawing.Size(29, 16);
		dataGridView20.Size = size;
		this.DataGridView6.TabIndex = 146;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label13.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Label label39 = this.Label13;
		location = new System.Drawing.Point(86, 27);
		label39.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label40 = this.Label13;
		size = new System.Drawing.Size(42, 13);
		label40.Size = size;
		this.Label13.TabIndex = 141;
		this.Label13.Text = "Interest";
		this.btnBalPrin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnBalPrin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnBalPrin.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button5 = this.btnBalPrin;
		location = new System.Drawing.Point(64, 24);
		button5.Location = location;
		this.btnBalPrin.Name = "btnBalPrin";
		System.Windows.Forms.Button button6 = this.btnBalPrin;
		size = new System.Drawing.Size(84, 23);
		button6.Size = size;
		this.btnBalPrin.TabIndex = 143;
		this.btnBalPrin.TabStop = false;
		this.btnBalPrin.Text = ".";
		this.btnBalPrin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnBalPrin.UseVisualStyleBackColor = true;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView21 = this.DataGridView7;
		location = new System.Drawing.Point(69, 29);
		dataGridView21.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView22 = this.DataGridView7;
		size = new System.Drawing.Size(16, 16);
		dataGridView22.Size = size;
		this.DataGridView7.TabIndex = 147;
		this.grpMemBal.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.GroupBox groupBox5 = this.grpMemBal;
		location = new System.Drawing.Point(69, 13);
		groupBox5.Location = location;
		this.grpMemBal.Name = "grpMemBal";
		System.Windows.Forms.GroupBox groupBox6 = this.grpMemBal;
		size = new System.Drawing.Size(37, 43);
		groupBox6.Size = size;
		this.grpMemBal.TabIndex = 144;
		this.grpMemBal.TabStop = false;
		this.grpMemBal.Text = "Member Balance";
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label14.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Label label41 = this.Label14;
		location = new System.Drawing.Point(67, 33);
		label41.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label42 = this.Label14;
		size = new System.Drawing.Size(47, 13);
		label42.Size = size;
		this.Label14.TabIndex = 140;
		this.Label14.Text = "Principal";
		this.GroupBox5.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(138, 10);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(10, 17);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 137;
		this.GroupBox5.TabStop = false;
		this.lblTranStat.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblTranStat;
		location = new System.Drawing.Point(104, 46);
		label43.Location = location;
		this.lblTranStat.Name = "lblTranStat";
		System.Windows.Forms.Label label44 = this.lblTranStat;
		size = new System.Drawing.Size(21, 13);
		label44.Size = size;
		this.lblTranStat.TabIndex = 131;
		this.lblTranStat.Text = "No";
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label12.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Label label45 = this.Label12;
		location = new System.Drawing.Point(17, 23);
		label45.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label46 = this.Label12;
		size = new System.Drawing.Size(59, 13);
		label46.Size = size;
		this.Label12.TabIndex = 142;
		this.Label12.Text = "Total Dues";
		this.GroupBox2.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(141, 52);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(10, 11);
		groupBox10.Size = size;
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
		System.Windows.Forms.Label label47 = this.lblOldTranNo;
		location = new System.Drawing.Point(43, 23);
		label47.Location = location;
		this.lblOldTranNo.Name = "lblOldTranNo";
		System.Windows.Forms.Label label48 = this.lblOldTranNo;
		size = new System.Drawing.Size(13, 13);
		label48.Size = size;
		this.lblOldTranNo.TabIndex = 145;
		this.lblOldTranNo.Text = "0";
		this.lblType.AutoSize = true;
		this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblType.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label49 = this.lblType;
		location = new System.Drawing.Point(104, 16);
		label49.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label50 = this.lblType;
		size = new System.Drawing.Size(39, 16);
		label50.Size = size;
		this.lblType.TabIndex = 137;
		this.lblType.Text = "MRct";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView23 = this.DataGridView5;
		location = new System.Drawing.Point(6, 14);
		dataGridView23.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView24 = this.DataGridView5;
		size = new System.Drawing.Size(10, 19);
		dataGridView24.Size = size;
		this.DataGridView5.TabIndex = 129;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label3;
		location = new System.Drawing.Point(70, 24);
		label51.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label52 = this.Label3;
		size = new System.Drawing.Size(74, 16);
		label52.Size = size;
		this.Label3.TabIndex = 85;
		this.Label3.Text = "Cash/Bank";
		this.btnHide.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnHide;
		location = new System.Drawing.Point(449, 629);
		button7.Location = location;
		this.btnHide.Name = "btnHide";
		System.Windows.Forms.Button button8 = this.btnHide;
		size = new System.Drawing.Size(158, 33);
		button8.Size = size;
		this.btnHide.TabIndex = 148;
		this.btnHide.TabStop = false;
		this.btnHide.Text = "<<&Hide Member A/c.";
		this.btnHide.UseVisualStyleBackColor = true;
		this.btnShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnShow;
		location = new System.Drawing.Point(449, 629);
		button9.Location = location;
		this.btnShow.Name = "btnShow";
		System.Windows.Forms.Button button10 = this.btnShow;
		size = new System.Drawing.Size(158, 33);
		button10.Size = size;
		this.btnShow.TabIndex = 149;
		this.btnShow.TabStop = false;
		this.btnShow.Text = "Sho&w Member A/c.>>";
		this.btnShow.UseVisualStyleBackColor = true;
		this.cmbBillNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbBillNo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbBillNo;
		location = new System.Drawing.Point(86, 251);
		comboBox3.Location = location;
		this.cmbBillNo.Name = "cmbBillNo";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbBillNo;
		size = new System.Drawing.Size(173, 21);
		comboBox4.Size = size;
		this.cmbBillNo.TabIndex = 12;
		this.btnAmountBif.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnAmountBif.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAmountBif.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button11 = this.btnAmountBif;
		location = new System.Drawing.Point(437, 586);
		button11.Location = location;
		this.btnAmountBif.Name = "btnAmountBif";
		System.Windows.Forms.Button button12 = this.btnAmountBif;
		size = new System.Drawing.Size(78, 22);
		button12.Size = size;
		this.btnAmountBif.TabIndex = 144;
		this.btnAmountBif.TabStop = false;
		this.btnAmountBif.Text = ".";
		this.btnAmountBif.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnAmountBif.UseVisualStyleBackColor = true;
		this.btnDiff.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnDiff.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDiff.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button13 = this.btnDiff;
		location = new System.Drawing.Point(87, 369);
		button13.Location = location;
		this.btnDiff.Name = "btnDiff";
		System.Windows.Forms.Button button14 = this.btnDiff;
		size = new System.Drawing.Size(172, 23);
		button14.Size = size;
		this.btnDiff.TabIndex = 145;
		this.btnDiff.TabStop = false;
		this.btnDiff.Text = ".";
		this.btnDiff.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnDiff.UseVisualStyleBackColor = true;
		this.txtBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox29 = this.txtBillNo;
		location = new System.Drawing.Point(86, 253);
		textBox29.Location = location;
		this.txtBillNo.MaxLength = 80;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox30 = this.txtBillNo;
		size = new System.Drawing.Size(173, 22);
		textBox30.Size = size;
		this.txtBillNo.TabIndex = 12;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label5;
		location = new System.Drawing.Point(7, 258);
		label53.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label54 = this.Label5;
		size = new System.Drawing.Size(56, 16);
		label54.Size = size;
		this.Label5.TabIndex = 136;
		this.Label5.Text = "Against ";
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.Label15);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.cmbBillNo);
		this.GroupBox1.Controls.Add(this.DataGridView9);
		this.GroupBox1.Controls.Add(this.btnDiff);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.txtReferenceNo);
		this.GroupBox1.Controls.Add(this.btnArrearsTotal);
		this.GroupBox1.Controls.Add(this.gpMember);
		this.GroupBox1.Controls.Add(this.btnAmountBif);
		this.GroupBox1.Controls.Add(this.gpAccount);
		this.GroupBox1.Controls.Add(this.txtInstName);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtNo);
		this.GroupBox1.Controls.Add(this.txtChqNo);
		this.GroupBox1.Controls.Add(this.txtAmount);
		this.GroupBox1.Controls.Add(this.txtBillNo);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.btnSave);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.btnExit);
		this.GroupBox1.Controls.Add(this.Button1);
		this.GroupBox1.Controls.Add(this.lblReferenceNo);
		this.GroupBox1.Controls.Add(this.txtChqDate);
		this.GroupBox1.Controls.Add(this.mtxtDate);
		this.GroupBox1.Controls.Add(this.txtBankName);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtPart1);
		this.GroupBox1.Controls.Add(this.txtPart2);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.Label11);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(1, 3);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(521, 615);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label15;
		location = new System.Drawing.Point(7, 315);
		label55.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label56 = this.Label15;
		size = new System.Drawing.Size(71, 16);
		label56.Size = size;
		this.Label15.TabIndex = 154;
		this.Label15.Text = "Particular1";
		this.GroupBox4.Controls.Add(this.btnAdjustArrears);
		this.GroupBox4.Controls.Add(this.btnNoMonth);
		this.GroupBox4.Controls.Add(this.txtMonth);
		this.GroupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(6, 402);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(253, 130);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 153;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Click here to Adjust Difference ";
		this.btnAdjustArrears.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnAdjustArrears;
		location = new System.Drawing.Point(11, 21);
		button15.Location = location;
		this.btnAdjustArrears.Name = "btnAdjustArrears";
		System.Windows.Forms.Button button16 = this.btnAdjustArrears;
		size = new System.Drawing.Size(87, 101);
		button16.Size = size;
		this.btnAdjustArrears.TabIndex = 151;
		this.btnAdjustArrears.Text = "Adjust Amount against Arrears";
		this.btnAdjustArrears.UseVisualStyleBackColor = true;
		this.btnNoMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.btnNoMonth;
		location = new System.Drawing.Point(164, 21);
		button17.Location = location;
		this.btnNoMonth.Name = "btnNoMonth";
		System.Windows.Forms.Button button18 = this.btnNoMonth;
		size = new System.Drawing.Size(83, 101);
		button18.Size = size;
		this.btnNoMonth.TabIndex = 150;
		this.btnNoMonth.Text = "Adjust Amount for No. Of Month";
		this.btnNoMonth.UseVisualStyleBackColor = true;
		this.txtMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.txtMonth;
		location = new System.Drawing.Point(122, 60);
		textBox31.Location = location;
		this.txtMonth.Name = "txtMonth";
		System.Windows.Forms.TextBox textBox32 = this.txtMonth;
		size = new System.Drawing.Size(36, 22);
		textBox32.Size = size;
		this.txtMonth.TabIndex = 149;
		this.txtMonth.Text = "0";
		this.txtMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label57 = this.Label2;
		location = new System.Drawing.Point(7, 372);
		label57.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label58 = this.Label2;
		size = new System.Drawing.Size(79, 16);
		label58.Size = size;
		this.Label2.TabIndex = 152;
		this.Label2.Text = "Difference";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView9.DefaultCellStyle = dataGridViewCellStyle12;
		System.Windows.Forms.DataGridView dataGridView25 = this.DataGridView9;
		location = new System.Drawing.Point(265, 161);
		dataGridView25.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView26 = this.DataGridView9;
		size = new System.Drawing.Size(250, 419);
		dataGridView26.Size = size;
		this.DataGridView9.TabIndex = 140;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label7;
		location = new System.Drawing.Point(14, 24);
		label59.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label60 = this.Label7;
		size = new System.Drawing.Size(29, 16);
		label60.Size = size;
		this.Label7.TabIndex = 146;
		this.Label7.Text = "No.";
		this.txtReferenceNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox33 = this.txtReferenceNo;
		location = new System.Drawing.Point(276, 22);
		textBox33.Location = location;
		this.txtReferenceNo.Name = "txtReferenceNo";
		System.Windows.Forms.TextBox textBox34 = this.txtReferenceNo;
		size = new System.Drawing.Size(85, 22);
		textBox34.Size = size;
		this.txtReferenceNo.TabIndex = 1;
		this.btnArrearsTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnArrearsTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnArrearsTotal.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button19 = this.btnArrearsTotal;
		location = new System.Drawing.Point(337, 586);
		button19.Location = location;
		this.btnArrearsTotal.Name = "btnArrearsTotal";
		System.Windows.Forms.Button button20 = this.btnArrearsTotal;
		size = new System.Drawing.Size(98, 22);
		button20.Size = size;
		this.btnArrearsTotal.TabIndex = 148;
		this.btnArrearsTotal.TabStop = false;
		this.btnArrearsTotal.Text = "0.00";
		this.btnArrearsTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnArrearsTotal.UseVisualStyleBackColor = true;
		this.gpMember.Controls.Add(this.txtMemCode);
		this.gpMember.Controls.Add(this.btnList);
		this.gpMember.Controls.Add(this.lblMemName);
		System.Windows.Forms.GroupBox groupBox15 = this.gpMember;
		location = new System.Drawing.Point(6, 50);
		groupBox15.Location = location;
		this.gpMember.Name = "gpMember";
		System.Windows.Forms.GroupBox groupBox16 = this.gpMember;
		size = new System.Drawing.Size(509, 42);
		groupBox16.Size = size;
		this.gpMember.TabIndex = 3;
		this.gpMember.TabStop = false;
		this.gpMember.Text = "(Cr.) Member";
		this.txtMemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox35 = this.txtMemCode;
		location = new System.Drawing.Point(30, 15);
		textBox35.Location = location;
		this.txtMemCode.Name = "txtMemCode";
		System.Windows.Forms.TextBox textBox36 = this.txtMemCode;
		size = new System.Drawing.Size(76, 22);
		textBox36.Size = size;
		this.txtMemCode.TabIndex = 5;
		this.gpAccount.Controls.Add(this.rb2);
		this.gpAccount.Controls.Add(this.rb1);
		this.gpAccount.Controls.Add(this.cmbCashbank);
		System.Windows.Forms.GroupBox groupBox17 = this.gpAccount;
		location = new System.Drawing.Point(6, 99);
		groupBox17.Location = location;
		this.gpAccount.Name = "gpAccount";
		System.Windows.Forms.GroupBox groupBox18 = this.gpAccount;
		size = new System.Drawing.Size(509, 56);
		groupBox18.Size = size;
		this.gpAccount.TabIndex = 6;
		this.gpAccount.TabStop = false;
		this.gpAccount.Text = "(Dr.) Account Type";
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
		this.txtInstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox37 = this.txtInstName;
		location = new System.Drawing.Point(7, 170);
		textBox37.Location = location;
		this.txtInstName.MaxLength = 20;
		this.txtInstName.Name = "txtInstName";
		System.Windows.Forms.TextBox textBox38 = this.txtInstName;
		size = new System.Drawing.Size(77, 22);
		textBox38.Size = size;
		this.txtInstName.TabIndex = 8;
		this.txtInstName.Text = "Cheque No.";
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(29, 572);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button22.Size = size;
		this.btnSave.TabIndex = 19;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.Button1;
		location = new System.Drawing.Point(170, 572);
		button23.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button24 = this.Button1;
		size = new System.Drawing.Size(25, 33);
		button24.Size = size;
		this.Button1.TabIndex = 147;
		this.Button1.TabStop = false;
		this.Button1.Text = "&C";
		this.Button1.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox3;
		location = new System.Drawing.Point(532, 3);
		groupBox19.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox3;
		size = new System.Drawing.Size(458, 613);
		groupBox20.Size = size;
		this.GroupBox3.TabIndex = 139;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Member Account";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView14.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
		this.DataGridView14.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView14.DefaultCellStyle = dataGridViewCellStyle14;
		System.Windows.Forms.DataGridView dataGridView27 = this.DataGridView14;
		location = new System.Drawing.Point(75, 37);
		dataGridView27.Location = location;
		this.DataGridView14.Name = "DataGridView14";
		System.Windows.Forms.DataGridView dataGridView28 = this.DataGridView14;
		size = new System.Drawing.Size(20, 17);
		dataGridView28.Size = size;
		this.DataGridView14.TabIndex = 156;
		this.lblTranNo.AutoSize = true;
		this.lblTranNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.lblTranNo;
		location = new System.Drawing.Point(70, 29);
		label61.Location = location;
		this.lblTranNo.Name = "lblTranNo";
		System.Windows.Forms.Label label62 = this.lblTranNo;
		size = new System.Drawing.Size(15, 16);
		label62.Size = size;
		this.lblTranNo.TabIndex = 157;
		this.lblTranNo.Text = "0";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(992, 666);
		this.ClientSize = size;
		this.Controls.Add(this.btnShow);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.btnHide);
		this.Controls.Add(this.GroupBox1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemReceiptDetailBifDirect";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Receipt";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView13).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.gpMember.ResumeLayout(false);
		this.gpMember.PerformLayout();
		this.gpAccount.ResumeLayout(false);
		this.gpAccount.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView14).EndInit();
		this.ResumeLayout(false);
	}

	private void frmMemReceiptDetailBifDirect_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMemReceiptDetailBifDirect_Load(object sender, EventArgs e)
	{
		clbal = 0.0;
		clprin = 0.0;
		clint = 0.0;
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		rb1.Checked = true;
		GetFillCashCmb();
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
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView13.ReadOnly = true;
		DataGridView13.RowHeadersVisible = false;
		DataGridView13.AllowUserToAddRows = false;
		DataGridView10.ReadOnly = true;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.AllowUserToAddRows = false;
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.AllowUserToAddRows = false;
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
		DataGridView14.DataSource = dataTable2;
		DataGridView14.ReadOnly = true;
		DataGridView14.RowHeadersVisible = false;
		DataGridView14.AllowUserToAddRows = false;
		FrmIntilize();
		GroupBox1.Focus();
		txtNo.Focus();
		GroupBox3.Visible = true;
		GroupBox groupBox = GroupBox1;
		Point location = new Point(1, 3);
		groupBox.Location = location;
		btnHide.Visible = true;
		btnShow.Visible = false;
		if (Operators.CompareString(Constant.ShowMemAc, "Hide", false) == 0)
		{
			GroupBox3.Visible = false;
			GroupBox groupBox2 = GroupBox1;
			location = new Point(200, 3);
			groupBox2.Location = location;
			btnHide.Visible = false;
			btnShow.Visible = true;
		}
		else
		{
			GroupBox3.Visible = true;
			GroupBox groupBox3 = GroupBox1;
			location = new Point(1, 3);
			groupBox3.Location = location;
			btnHide.Visible = true;
			btnShow.Visible = false;
			Constant.ShowMemAc = "Show";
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
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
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
				double num = 0.0;
				int num2 = DataGridView9.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num3].Cells[2].Value));
					num3++;
				}
				btnAmountBif.Text = Conversion.Val((object)num).ToString("0.00");
				btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
				num = 0.0;
				if (Math.Round(Conversion.Val(btnDiff.Text), 2) != Conversions.ToDouble("0.00"))
				{
					Interaction.MsgBox((object)"Principle & Interest does not match", (MsgBoxStyle)0, (object)null);
					DataGridView9.Focus();
					return;
				}
				int num6 = 0;
				int num7 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				num3 = 0;
				while (true)
				{
					int num8 = num3;
					int num5 = num7;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.CompareString(txtMemCode.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num3].Cells[7].Value.ToString().Trim(), false) == 0)
					{
						num6++;
					}
					num3++;
				}
				if (unchecked(((Operators.CompareString(lblMemCode.Text.Trim(), "", false) == 0) | (Operators.CompareString(lblMemCode.Text.Trim(), "Code", false) == 0) | (Conversions.ToDouble(lblMemId.Text.Trim()) == 0.0)) || num6 != 1))
				{
					Interaction.MsgBox((object)"Not Valid Member", (MsgBoxStyle)0, (object)null);
					btnList.Focus();
					return;
				}
				if (Operators.CompareString(mtxtDate.Text.ToString(), "  /  /", false) == 0)
				{
					Interaction.MsgBox((object)"Blank Date", (MsgBoxStyle)0, (object)null);
					mtxtDate.Focus();
					return;
				}
				int num11 = default(int);
				if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
				{
					int num9 = DataGridView14.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num10 = num3;
						int num5 = num9;
						if (num10 > num5)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(txtNo.Text), DataGridView14.Rows[num3].Cells[7].Value, false))
						{
							num11++;
						}
						num3++;
					}
					if (num11 >= 1)
					{
						Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
						txtNo.Focus();
						return;
					}
				}
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					int num12 = DataGridView14.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num13 = num3;
						int num5 = num12;
						if (num13 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual((object)Conversion.Val(txtNo.Text), DataGridView14.Rows[num3].Cells[7].Value, false), Operators.CompareObjectNotEqual((object)Conversion.Val(lblTranId.Text), DataGridView14.Rows[num3].Cells[0].Value, false))))
						{
							num11++;
						}
						num3++;
					}
					if (num11 >= 1)
					{
						Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
						txtNo.Focus();
						return;
					}
				}
				mtxtDate.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDate.Text);
				double[] array = new double[22];
				int num14 = 0;
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					num14 = 2;
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					num14 = 5;
				}
				CommaConvert();
				if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = "Delete From SocCashBook where TranTypeIndex =" + Conversions.ToString(Conversion.Val((object)num14)) + " AND TranNoIndex =" + Conversions.ToString(Conversion.Val(lblOldTranNo.Text)) + "";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Delete From SocMemberLedger where TranTypeIndex =" + Conversions.ToString(Conversion.Val((object)num14)) + " AND TranNoIndex =" + Conversions.ToString(Conversion.Val(lblOldTranNo.Text)) + "";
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
					int num15 = 1;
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
					txtIntAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value)), 2));
					txtPrinAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtAmount.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value)), 2));
					if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
					{
						txtAmount.Text = Conversions.ToString(0.0 - Conversion.Val(txtAmount.Text));
						txtIntAmount.Text = Conversions.ToString(0.0 - Conversion.Val(txtIntAmount.Text));
						txtPrinAmount.Text = Conversions.ToString(0.0 - Conversion.Val(txtPrinAmount.Text));
					}
					DataGridView2.CurrentRow.Cells[3].Value = DataGridView2.CurrentRow.Cells[3].Value.ToString().Replace("'", "''");
					text = ((Operators.CompareString(mtxtClearDate.Text.ToString(), "  /  /", false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName, Accname1, MainAccount, SocTranbcr, InstName ) values (2,'", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), DataGridView2.CurrentRow.Cells[18].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[19].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[20].Value), (object)"','"), (object)""), (object)lblType.Text.Trim()), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtIntAmount.Text), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtPrinAmount.Text), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtAmount.Text), 2)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBankName.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)" ','"), (object)""), (object)lblMemCode.Text), (object)" ','"), (object)"Y','"), (object)""), (object)mtxtClearDate.Text), (object)"','"), (object)""), (object)txtInstName.Text.Trim()), (object)" ')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName, Accname1, MainAccount, InstName ) values (2,'", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), DataGridView2.CurrentRow.Cells[18].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[19].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[20].Value), (object)"','"), (object)""), (object)lblType.Text.Trim()), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtIntAmount.Text), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtPrinAmount.Text), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtAmount.Text), 2)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBankName.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)" ','"), (object)""), (object)lblMemCode.Text), (object)" ','"), (object)"Y','"), (object)""), (object)txtInstName.Text.Trim()), (object)" ')")));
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
					text = ((Operators.CompareString(lblType.Text, "MRct", false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num14)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num15)), (object)"','"), (object)"N','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)lblMemCode.Text.Trim()), (object)"','"), (object)""), (object)lblMemName.Text.Trim()), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(txtAmount.Text), 2)), (object)"','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)"')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num14)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num15)), (object)"','"), (object)"N','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)lblMemCode.Text.Trim()), (object)"','"), (object)""), (object)lblMemName.Text.Trim()), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtAmount.Text), 2)), (object)"','"), (object)"0','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)"')")));
					oleDbCommand4 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					num15++;
					text = ((Operators.CompareString(lblType.Text, "MRct", false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)), " ','"), ""), mtxtDate.Text), "','"), ""), Conversions.ToString(Conversion.Val((object)num14))), "','"), ""), Conversions.ToString(Conversion.Val(txtNo.Text))), "','"), ""), mtxtDate.Text), "','"), ""), lblType.Text), "','"), ""), Conversions.ToString(Conversion.Val(txtNo.Text))), "','"), ""), DataGridView2.CurrentRow.Cells[2].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtPrinAmount.Text), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtIntAmount.Text), 2)), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(txtAmount.Text), 2)), (object)"','"), (object)"0','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBankName.Text), (object)"','"), (object)""), (object)cmbBillNo.Text), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)), " ','"), ""), mtxtDate.Text), "','"), ""), Conversions.ToString(Conversion.Val((object)num14))), "','"), ""), Conversions.ToString(Conversion.Val(txtNo.Text))), "','"), ""), mtxtDate.Text), "','"), ""), lblType.Text), "','"), ""), Conversions.ToString(Conversion.Val(txtNo.Text))), "','"), ""), DataGridView2.CurrentRow.Cells[2].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtPrinAmount.Text), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(txtIntAmount.Text), 2)), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(txtAmount.Text), 2)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBankName.Text), (object)"','"), (object)""), (object)cmbBillNo.Text), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"')")));
					oleDbCommand4 = new OleDbCommand(text, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					int num16 = 0;
					int num17;
					int num5;
					do
					{
						array[num16] = 0.0;
						num16++;
						num17 = num16;
						num5 = 20;
					}
					while (num17 <= num5);
					int num18 = DataGridView9.RowCount - 2;
					int num19 = 0;
					while (true)
					{
						int num20 = num19;
						num5 = num18;
						if (num20 > num5)
						{
							break;
						}
						if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
						{
							array[num19] = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num19].Cells[2].Value));
						}
						else
						{
							array[num19] = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num19].Cells[2].Value));
						}
						num19++;
					}
					text = "Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[0]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[1]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[2]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[3]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[4]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[5]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[6]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[7]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[8]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[9]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[10]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[11]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[12]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[13]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[14]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[15]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[16]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[17]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[18]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[19]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val((object)array[20]), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtIntAmount.Text), 2)) + "','" + Conversions.ToString(Math.Round(0.0 - Conversion.Val(txtAmount.Text), 2)) + "','0')";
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
			if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
			{
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				FrmIntilize();
				txtNo.Focus();
			}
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
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				GetFillMemGridUpdate();
			}
			else
			{
				GetFillMemGrid();
			}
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
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView1.Columns.Add(dataGridViewColumn);
		DataGridView1.ColumnCount = 28;
		DataGridView1.Columns[0].HeaderText = "Allocate";
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[1].HeaderText = "Date";
		DataGridView1.Columns[2].HeaderText = "Doc.No.";
		DataGridView1.Columns[3].HeaderText = "Debit";
		DataGridView1.Columns[4].HeaderText = "Credit";
		DataGridView1.Columns[5].HeaderText = "Balance";
		DataGridView1.Columns[0].Width = 40;
		DataGridView1.Columns[1].Width = 70;
		DataGridView1.Columns[2].Width = 100;
		DataGridView1.Columns[3].Width = 70;
		DataGridView1.Columns[4].Width = 70;
		DataGridView1.Columns[5].Width = 70;
		checked
		{
			int num = DataGridView1.ColumnCount - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView1.Columns[num2].SortMode = DataGridViewColumnSortMode.NotSortable;
				num2++;
			}
			DataGridView1.Columns[3].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[3].ValueType = typeof(double);
			DataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[4].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[4].ValueType = typeof(double);
			DataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[5].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[5].ValueType = typeof(double);
			DataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView9.RowCount = 0;
			DataGridView9.ColumnCount = 3;
			DataGridView9.Columns[0].HeaderText = "A/c. Head";
			DataGridView9.Columns[0].DefaultCellStyle.BackColor = Color.LightGray;
			DataGridView9.Columns[0].Frozen = true;
			DataGridView9.Columns[0].ReadOnly = true;
			DataGridView9.Columns[1].HeaderText = "Arrears";
			DataGridView9.Columns[1].DefaultCellStyle.Format = "N2";
			DataGridView9.Columns[1].ValueType = typeof(double);
			DataGridView9.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView9.Columns[1].ReadOnly = true;
			DataGridView9.Columns[1].DefaultCellStyle.BackColor = Color.LightGray;
			DataGridView9.Columns[1].Frozen = true;
			DataGridView9.Columns[2].HeaderText = "Amount";
			DataGridView9.Columns[2].DefaultCellStyle.Format = "N2";
			DataGridView9.Columns[2].ValueType = typeof(double);
			DataGridView9.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView9.Columns[0].Width = 100;
			DataGridView9.Columns[1].Width = 70;
			DataGridView9.Columns[2].Width = 70;
			DataGridView6.DataSource = null;
			DataGridView6.RowCount = 0;
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
			DataTable dataTable = new DataTable("SocBillSetting");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView6.DataSource = dataTable;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			int num5 = DataGridView6.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView1.Columns[num6 + 6].HeaderText = DataGridView6.Rows[num6].Cells[3].Value.ToString();
				DataGridView1.Columns[num6 + 6].DefaultCellStyle.Format = "N2";
				DataGridView1.Columns[num6 + 6].ValueType = typeof(double);
				DataGridView1.Columns[num6 + 6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				DataGridView9.Rows.Add();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = DataGridView6.Rows[num6].Cells[3].Value.ToString();
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = "0";
				DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = "0";
				num6++;
			}
			DataGridView9.Rows.Add();
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[0].Value = "Interest";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[1].Value = "0";
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = "0";
			btnAmountBif.Text = "0.00";
			int num8 = 1;
			int num9;
			do
			{
				DataGridView1.Columns[num8].Visible = true;
				num8++;
				num9 = num8;
				num4 = 26;
			}
			while (num9 <= num4);
			int num10 = DataGridView6.RowCount + 6;
			while (true)
			{
				int num11 = num10;
				num4 = 26;
				if (num11 > num4)
				{
					break;
				}
				DataGridView1.Columns[num10].Visible = false;
				num10++;
			}
			DataGridView1.Columns[27].HeaderText = "Interest";
			DataGridView1.Columns[27].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[27].ValueType = typeof(double);
			DataGridView1.Columns[27].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.DataSource = null;
			DataGridView5.RowCount = 0;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT RctBif.ID, RctBif.MemId, RctBif.Tran_No, RctBif.Tran_Date, RctBif.Tran_Type, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal, RctBif.IsAllocate FROM RctBif WHERE(((RctBif.MemId) = " + Conversions.ToString(Conversion.Val(lblMemId.Text)) + ")) ORDER BY RctBif.MemId, RctBif.Tran_Date, RctBif.Tran_Type", oleDbConnection);
			DataTable dataTable2 = new DataTable("RctBif");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView5.DataSource = dataTable2;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			oleDbConnection.Close();
			double num12 = 0.0;
			int num13 = DataGridView5.RowCount - 1;
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				num4 = num13;
				if (num15 > num4)
				{
					break;
				}
				DataGridView1.Rows.Add();
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[28].Value));
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = DataGridView5.Rows[num14].Cells[3].Value.ToString().Substring(0, 10);
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = DataGridView5.Rows[num14].Cells[4].Value.ToString() + " - " + DataGridView5.Rows[num14].Cells[2].Value.ToString();
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value)) >= 0.0)
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value));
				}
				else
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value));
				}
				num12 = Math.Round(num12 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value)), 2);
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].Value = num12;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].ReadOnly = false;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].ReadOnly = true;
				int num16 = DataGridView6.RowCount - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					num4 = num16;
					if (num18 > num4)
					{
						break;
					}
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[num17 + 6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[num17 + 5].Value));
					num17++;
				}
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[27].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[26].Value));
				num14++;
			}
			if (Information.IsDate((object)mtxtDate.Text))
			{
				Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDate.Text);
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif WHERE (((RctBif.MemId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + ") AND ((RctBif.Tran_Date)<=#" + Constant.dateRangeFrom + "#))", oleDbConnection);
			}
			else
			{
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif WHERE (((RctBif.MemId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "))", oleDbConnection);
			}
			dataTable2 = new DataTable("RctBif");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView13.DataSource = dataTable2;
			DataGridView13.ReadOnly = true;
			DataGridView13.RowHeadersVisible = false;
			DataGridView13.AllowUserToAddRows = false;
			oleDbConnection.Close();
			if (DataGridView13.RowCount == 1)
			{
				int num19 = DataGridView6.RowCount - 1;
				int num20 = 0;
				while (true)
				{
					int num21 = num20;
					num4 = num19;
					if (num21 > num4)
					{
						break;
					}
					DataGridView9.Rows[num20].Cells[1].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView13.Rows[0].Cells[num20].Value));
					num20++;
				}
			}
			DataGridView9.Rows[DataGridView6.RowCount].Cells[1].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView13.Rows[0].Cells[21].Value));
			btnArrearsTotal.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView13.Rows[0].Cells[22].Value)).ToString("0.00");
			btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
			DataGridView11.DataSource = null;
			DataGridView11.RowCount = 0;
			OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType = 'MBil' and SocTran.SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " order by SocTran.SocTranDate DESC", oleDbConnection);
			DataTable dataTable3 = new DataTable("SocTran");
			oleDbDataAdapter3.Fill(dataTable3);
			DataGridView11.DataSource = dataTable3;
			DataGridView11.ReadOnly = true;
			DataGridView11.RowHeadersVisible = false;
			DataGridView11.AllowUserToAddRows = false;
			oleDbConnection.Close();
			cmbBillNo.Items.Clear();
			cmbBillNo.Items.Add(" ");
			cmbBillNo.Items.Add("On A/c.");
			int num22 = DataGridView11.RowCount - 1;
			int num23 = 0;
			while (true)
			{
				int num24 = num23;
				num4 = num22;
				if (num24 > num4)
				{
					break;
				}
				cmbBillNo.Items.Add("Bill No.:" + DataGridView11.Rows[num23].Cells[7].Value.ToString() + "- Dated " + DataGridView11.Rows[num23].Cells[8].Value.ToString().Substring(0, 10));
				num23++;
			}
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
				btnAdjustArrears.Focus();
			}
			else
			{
				DataGridView9.Focus();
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
				lblTranId.Text = Conversions.ToString(DataGridView8.CurrentRow.Cells[0].Value);
				txtNo.Text = Conversions.ToString(DataGridView8.CurrentRow.Cells[7].Value);
				mtxtDate.Text = DataGridView8.CurrentRow.Cells[8].Value.ToString();
				lblOldTranNo.Text = Conversions.ToString(DataGridView8.CurrentRow.Cells[7].Value);
				mtxtClearDate.Text = DataGridView8.CurrentRow.Cells[15].Value.ToString();
				if (Operators.ConditionalCompareObjectEqual(DataGridView8.CurrentRow.Cells[4].Value, (object)Constant.SocCashBank, false))
				{
					rb1.Checked = true;
				}
				else
				{
					rb2.Checked = true;
				}
				GetFillCashCmb();
				cmbCashbank.SelectedValue = RuntimeHelpers.GetObjectValue(DataGridView8.CurrentRow.Cells[2].Value);
				txtCashBankOld.Text = DataGridView8.CurrentRow.Cells[2].Value.ToString();
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					txtIntAmount.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.CurrentRow.Cells[11].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					txtPrinAmount.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.CurrentRow.Cells[12].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MRct", false) == 0)
				{
					txtAmount.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView8.CurrentRow.Cells[13].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					txtIntAmount.Text = Conversion.Val(Operators.NegateObject(DataGridView8.CurrentRow.Cells[11].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					txtPrinAmount.Text = Conversion.Val(Operators.NegateObject(DataGridView8.CurrentRow.Cells[12].Value)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					txtAmount.Text = Conversion.Val(Operators.NegateObject(DataGridView8.CurrentRow.Cells[13].Value)).ToString("0.00");
				}
				txtIntAmountOld.Text = DataGridView8.CurrentRow.Cells[11].Value.ToString();
				txtPrinAmountOld.Text = DataGridView8.CurrentRow.Cells[12].Value.ToString();
				txtAmountOld.Text = DataGridView8.CurrentRow.Cells[13].Value.ToString();
				txtChqNo.Text = DataGridView8.CurrentRow.Cells[16].Value.ToString();
				txtChqDate.Text = DataGridView8.CurrentRow.Cells[17].Value.ToString();
				txtBankName.Text = DataGridView8.CurrentRow.Cells[18].Value.ToString();
				txtBillNo.Text = DataGridView8.CurrentRow.Cells[19].Value.ToString();
				txtPart1.Text = DataGridView8.CurrentRow.Cells[20].Value.ToString();
				txtPart2.Text = DataGridView8.CurrentRow.Cells[21].Value.ToString();
				txtPart3.Text = DataGridView8.CurrentRow.Cells[22].Value.ToString();
				txtInstName.Text = DataGridView8.CurrentRow.Cells[26].Value.ToString();
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.MemName,SocTran.* FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE SocTran.SocTranType='" + lblType.Text + "' and SocTran.MainAccount='N' and SocTran.SocTranNo = " + Conversions.ToString(Conversion.Val(txtNo.Text)) + " order by SocTran.SocTranNo asc", oleDbConnection);
				DataTable dataTable = new DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView4.DataSource = dataTable;
				DataGridView4.ReadOnly = true;
				DataGridView4.RowHeadersVisible = false;
				DataGridView4.AllowUserToAddRows = false;
				oleDbConnection.Close();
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
				oleDbDataAdapter = new OleDbDataAdapter("SELECT RctBif.ID, RctBif.MemId, RctBif.Tran_Type, RctBif.Tran_No, RctBif.Tran_Date, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM RctBif WHERE (((RctBif.Tran_Type)='" + lblType.Text + "') AND ((RctBif.Tran_No)=" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "))", oleDbConnection);
				dataTable = new DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView12.DataSource = dataTable;
				DataGridView12.ReadOnly = true;
				DataGridView12.RowHeadersVisible = false;
				DataGridView12.AllowUserToAddRows = false;
				oleDbConnection.Close();
				int num5 = DataGridView9.RowCount - 2;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
					{
						DataGridView9.Rows[num6].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[num6 + 5].Value));
					}
					else
					{
						DataGridView9.Rows[num6].Cells[2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[num6 + 5].Value));
					}
					num6++;
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[26].Value));
				}
				else
				{
					DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[26].Value));
				}
				if (Operators.CompareString(lblType.Text, "MAdj", false) == 0)
				{
					btnAmountBif.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[27].Value)).ToString("0.00");
				}
				else
				{
					btnAmountBif.Text = Conversions.ToString(0.0 - Conversions.ToDouble(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[27].Value)).ToString("0.00")));
				}
				btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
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
				GroupBox4.Enabled = false;
				DataGridView9.Enabled = false;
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
		if (!e.Control || e.KeyCode != Keys.Tab || 1 == 0)
		{
			return;
		}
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
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				GetFillMemGridUpdate();
			}
			else
			{
				GetFillMemGrid();
			}
			cmbCashbank.Focus();
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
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
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					GetFillMemGridUpdate();
				}
				else
				{
					GetFillMemGrid();
				}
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
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					GetFillMemGridUpdate();
				}
				else
				{
					GetFillMemGrid();
				}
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
		btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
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
			oleDbDataAdapter2 = new OleDbDataAdapter("SELECT RctBif.ID, RctBif.MemId, RctBif.Tran_Type, RctBif.Tran_No, RctBif.Tran_Date, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal FROM RctBif WHERE (((RctBif.Tran_Type)='MRct') AND ((RctBif.Tran_No)=" + Conversions.ToString(Conversion.Val(txtReferenceNo.Text)) + "))", oleDbConnection);
			dataTable2 = new DataTable("SocTran");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView12.DataSource = dataTable2;
			DataGridView12.ReadOnly = true;
			DataGridView12.RowHeadersVisible = false;
			DataGridView12.AllowUserToAddRows = false;
			oleDbConnection.Close();
			if (DataGridView12.RowCount <= 0)
			{
				return;
			}
			int num5 = DataGridView9.RowCount - 2;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView9.Rows[num6].Cells[2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[num6 + 5].Value));
				num6++;
			}
			DataGridView9.Rows[DataGridView9.RowCount - 1].Cells[2].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[26].Value));
			btnAmountBif.Text = Conversions.ToString(0.0 - Conversions.ToDouble(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView12.Rows[0].Cells[27].Value)).ToString("0.00")));
			btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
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
		Point location = new Point(200, 3);
		groupBox.Location = location;
		btnHide.Visible = false;
		btnShow.Visible = true;
		Constant.ShowMemAc = "Hide";
	}

	private void btnShow_Click(object sender, EventArgs e)
	{
		GroupBox3.Visible = true;
		GroupBox groupBox = GroupBox1;
		Point location = new Point(1, 3);
		groupBox.Location = location;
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

	private void btnAdjustArrears_Click(object sender, EventArgs e)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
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
					num = 1;
				}
				num3++;
			}
			if (num == 0)
			{
				Interaction.MsgBox((object)"Invalid Member", (MsgBoxStyle)0, (object)null);
				txtMemCode.Focus();
				return;
			}
			int num6 = DataGridView9.RowCount - 1;
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 > num5)
				{
					break;
				}
				DataGridView9.Rows[num7].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num7].Cells[1].Value));
				num7++;
			}
			btnAmountBif.Text = Conversion.Val(btnArrearsTotal.Text).ToString("0.00");
			btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
			if (Conversion.Val(btnDiff.Text) == 0.0)
			{
				btnSave.Focus();
			}
			else
			{
				DataGridView9.Focus();
			}
		}
	}

	private void btnNoMonth_Click(object sender, EventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtMonth.Text))
		{
			Interaction.MsgBox((object)"Not Valid Input", (MsgBoxStyle)0, (object)null);
			txtMonth.Focus();
			return;
		}
		int num = 0;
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
					num = 1;
				}
				num3++;
			}
			if (num == 0)
			{
				Interaction.MsgBox((object)"Invalid Member", (MsgBoxStyle)0, (object)null);
				txtMemCode.Focus();
				return;
			}
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocBillMaster.SocMemId, SocBillMaster.Amt01, SocBillMaster.Amt02, SocBillMaster.Amt03, SocBillMaster.Amt04, SocBillMaster.Amt05, SocBillMaster.Amt06, SocBillMaster.Amt07, SocBillMaster.Amt08, SocBillMaster.Amt09, SocBillMaster.Amt10, SocBillMaster.Amt11, SocBillMaster.Amt12, SocBillMaster.Amt13, SocBillMaster.Amt14, SocBillMaster.Amt15, SocBillMaster.Amt16, SocBillMaster.Amt17, SocBillMaster.Amt18, SocBillMaster.Amt19, SocBillMaster.Amt20, SocBillMaster.Amt21, SocBillMaster.AmtInt, SocBillMaster.AmtSTax, SocBillMaster.AmtTotal FROM SocMember INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (((SocMember.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "))", oleDbConnection);
			DataTable dataTable = new DataTable("SocBillMaster");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView10.DataSource = dataTable;
			DataGridView10.ReadOnly = true;
			DataGridView10.RowHeadersVisible = false;
			DataGridView10.AllowUserToAddRows = false;
			oleDbConnection.Close();
			if (DataGridView10.RowCount == 1)
			{
				int num6 = DataGridView6.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					DataGridView9.Rows[num7].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[num7 + 2].Value)) * Conversion.Val(txtMonth.Text);
					num7++;
				}
			}
			DataGridView9.Rows[DataGridView6.RowCount].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[DataGridView6.RowCount].Cells[1].Value));
			btnAmountBif.Text = "0.00";
			int num9 = DataGridView9.RowCount - 1;
			int num10 = 0;
			while (true)
			{
				int num11 = num10;
				int num5 = num9;
				if (num11 > num5)
				{
					break;
				}
				btnAmountBif.Text = Conversion.Val((object)(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num10].Cells[2].Value)) + Conversion.Val(btnAmountBif.Text))).ToString("0.00");
				num10++;
			}
			btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
		}
	}

	private void DataGridView9_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		double num = 0.0;
		checked
		{
			int num2 = DataGridView9.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num3].Cells[2].Value));
				num3++;
			}
			btnAmountBif.Text = Conversion.Val((object)num).ToString("0.00");
			btnDiff.Text = (Conversion.Val(txtAmount.Text) - Conversion.Val(btnAmountBif.Text)).ToString("0.00");
			num = 0.0;
		}
	}

	private void DataGridView9_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		if (e.ColumnIndex == 2 && !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.FormattedValue)))
		{
			DataGridView9.Rows[e.RowIndex].ErrorText = "only numeric value.";
			e.Cancel = true;
		}
	}

	public DataSet GetFillMemGridUpdate()
	{
		clbal = 0.0;
		clprin = 0.0;
		clint = 0.0;
		DataGridView1.RowCount = 0;
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView1.Columns.Add(dataGridViewColumn);
		DataGridView1.ColumnCount = 28;
		DataGridView1.Columns[0].HeaderText = "Allocate";
		DataGridView1.Columns[0].Visible = false;
		DataGridView1.Columns[1].HeaderText = "Date";
		DataGridView1.Columns[2].HeaderText = "Doc.No.";
		DataGridView1.Columns[3].HeaderText = "Debit";
		DataGridView1.Columns[4].HeaderText = "Credit";
		DataGridView1.Columns[5].HeaderText = "Balance";
		DataGridView1.Columns[0].Width = 40;
		DataGridView1.Columns[1].Width = 70;
		DataGridView1.Columns[2].Width = 100;
		DataGridView1.Columns[3].Width = 70;
		DataGridView1.Columns[4].Width = 70;
		DataGridView1.Columns[5].Width = 70;
		checked
		{
			int num = DataGridView1.ColumnCount - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView1.Columns[num2].SortMode = DataGridViewColumnSortMode.NotSortable;
				num2++;
			}
			DataGridView1.Columns[3].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[3].ValueType = typeof(double);
			DataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[4].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[4].ValueType = typeof(double);
			DataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[5].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[5].ValueType = typeof(double);
			DataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView6.DataSource = null;
			DataGridView6.RowCount = 0;
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
			DataTable dataTable = new DataTable("SocBillSetting");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView6.DataSource = dataTable;
			DataGridView6.ReadOnly = true;
			DataGridView6.RowHeadersVisible = false;
			DataGridView6.AllowUserToAddRows = false;
			int num5 = DataGridView6.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView1.Columns[num6 + 6].HeaderText = DataGridView6.Rows[num6].Cells[3].Value.ToString();
				DataGridView1.Columns[num6 + 6].DefaultCellStyle.Format = "N2";
				DataGridView1.Columns[num6 + 6].ValueType = typeof(double);
				DataGridView1.Columns[num6 + 6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				num6++;
			}
			int num8 = 1;
			int num9;
			do
			{
				DataGridView1.Columns[num8].Visible = true;
				num8++;
				num9 = num8;
				num4 = 26;
			}
			while (num9 <= num4);
			int num10 = DataGridView6.RowCount + 6;
			while (true)
			{
				int num11 = num10;
				num4 = 26;
				if (num11 > num4)
				{
					break;
				}
				DataGridView1.Columns[num10].Visible = false;
				num10++;
			}
			DataGridView1.Columns[27].HeaderText = "Interest";
			DataGridView1.Columns[27].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[27].ValueType = typeof(double);
			DataGridView1.Columns[27].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView5.DataSource = null;
			DataGridView5.RowCount = 0;
			OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT RctBif.ID, RctBif.MemId, RctBif.Tran_No, RctBif.Tran_Date, RctBif.Tran_Type, RctBif.BAmt1, RctBif.BAmt2, RctBif.BAmt3, RctBif.BAmt4, RctBif.BAmt5, RctBif.BAmt6, RctBif.BAmt7, RctBif.BAmt8, RctBif.BAmt9, RctBif.BAmt10, RctBif.BAmt11, RctBif.BAmt12, RctBif.BAmt13, RctBif.BAmt14, RctBif.BAmt15, RctBif.BAmt16, RctBif.BAmt17, RctBif.BAmt18, RctBif.BAmt19, RctBif.BAmt20, RctBif.BAmt21, RctBif.BAmt22, RctBif.BTotal, RctBif.IsAllocate FROM RctBif WHERE(((RctBif.MemId) = " + Conversions.ToString(Conversion.Val(lblMemId.Text)) + ")) ORDER BY RctBif.MemId, RctBif.Tran_Date, RctBif.Tran_Type", oleDbConnection);
			DataTable dataTable2 = new DataTable("RctBif");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView5.DataSource = dataTable2;
			DataGridView5.ReadOnly = true;
			DataGridView5.RowHeadersVisible = false;
			DataGridView5.AllowUserToAddRows = false;
			oleDbConnection.Close();
			double num12 = 0.0;
			int num13 = DataGridView5.RowCount - 1;
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				num4 = num13;
				if (num15 > num4)
				{
					break;
				}
				DataGridView1.Rows.Add();
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[28].Value));
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = DataGridView5.Rows[num14].Cells[3].Value.ToString().Substring(0, 10);
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = DataGridView5.Rows[num14].Cells[4].Value.ToString() + " - " + DataGridView5.Rows[num14].Cells[2].Value.ToString();
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value)) >= 0.0)
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value));
				}
				else
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value));
				}
				num12 = Math.Round(num12 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[27].Value)), 2);
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].Value = num12;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].ReadOnly = false;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].ReadOnly = true;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].ReadOnly = true;
				int num16 = DataGridView6.RowCount - 1;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					num4 = num16;
					if (num18 > num4)
					{
						break;
					}
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[num17 + 6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[num17 + 5].Value));
					num17++;
				}
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[27].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num14].Cells[26].Value));
				num14++;
			}
			if (Information.IsDate((object)mtxtDate.Text))
			{
				Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(mtxtDate.Text);
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif WHERE (((RctBif.MemId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + ") AND ((RctBif.Tran_Date)<=#" + Constant.dateRangeFrom + "#))", oleDbConnection);
			}
			else
			{
				oleDbDataAdapter2 = new OleDbDataAdapter("SELECT Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif WHERE (((RctBif.MemId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "))", oleDbConnection);
			}
			dataTable2 = new DataTable("RctBif");
			oleDbDataAdapter2.Fill(dataTable2);
			DataGridView13.DataSource = dataTable2;
			DataGridView13.ReadOnly = true;
			DataGridView13.RowHeadersVisible = false;
			DataGridView13.AllowUserToAddRows = false;
			oleDbConnection.Close();
			if (DataGridView13.RowCount == 1)
			{
				int num19 = DataGridView6.RowCount - 1;
				int num20 = 0;
				while (true)
				{
					int num21 = num20;
					num4 = num19;
					if (num21 > num4)
					{
						break;
					}
					DataGridView9.Rows[num20].Cells[1].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView13.Rows[0].Cells[num20].Value));
					num20++;
				}
			}
			DataGridView9.Rows[DataGridView6.RowCount].Cells[1].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView13.Rows[0].Cells[21].Value));
			btnArrearsTotal.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView13.Rows[0].Cells[22].Value)).ToString("0.00");
			DataSet result = default(DataSet);
			return result;
		}
	}
}
