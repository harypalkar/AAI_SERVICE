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
public class frmMemberShowdetails : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtFlatType")]
	private TextBox _txtFlatType;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtFlatNo")]
	private TextBox _txtFlatNo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtFloor")]
	private TextBox _txtFloor;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtBldg")]
	private TextBox _txtBldg;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtSqft")]
	private TextBox _txtSqft;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtMemName")]
	private TextBox _txtMemName;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtMemName1")]
	private TextBox _txtMemName1;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtMemName2")]
	private TextBox _txtMemName2;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtNocDetail")]
	private TextBox _txtNocDetail;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtParkDetail")]
	private TextBox _txtParkDetail;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtLoanDetail")]
	private TextBox _txtLoanDetail;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtPoss_Date")]
	private TextBox _txtPoss_Date;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtMemEmail")]
	private TextBox _txtMemEmail;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("txtMemMobile")]
	private TextBox _txtMemMobile;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtFamilyDetail")]
	private TextBox _txtFamilyDetail;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtServantDetail")]
	private TextBox _txtServantDetail;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("txtBankName")]
	private TextBox _txtBankName;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("txtDefaPart")]
	private TextBox _txtDefaPart;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("txtOp_Prin")]
	private TextBox _txtOp_Prin;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtOp_Int")]
	private TextBox _txtOp_Int;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("txtCl_Prin")]
	private TextBox _txtCl_Prin;

	[AccessedThroughProperty("txtCl_Int")]
	private TextBox _txtCl_Int;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("cmbGroup")]
	private ComboBox _cmbGroup;

	[AccessedThroughProperty("lblAccountMainId")]
	private Label _lblAccountMainId;

	[AccessedThroughProperty("lblAccountId")]
	private Label _lblAccountId;

	[AccessedThroughProperty("txtMemName3")]
	private TextBox _txtMemName3;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("txtOp_IntOld")]
	private TextBox _txtOp_IntOld;

	[AccessedThroughProperty("txtOp_PrinOld")]
	private TextBox _txtOp_PrinOld;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("txtMemCode")]
	private TextBox _txtMemCode;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("txtWing")]
	private TextBox _txtWing;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("GrpVisible")]
	private GroupBox _GrpVisible;

	[AccessedThroughProperty("txtTransfer")]
	private TextBox _txtTransfer;

	[AccessedThroughProperty("txtMemCodeOld")]
	private TextBox _txtMemCodeOld;

	[AccessedThroughProperty("txtMemNameOld")]
	private TextBox _txtMemNameOld;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("btnTotal")]
	private Button _btnTotal;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("txtMemMobile1")]
	private TextBox _txtMemMobile1;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("txtMemEmail1")]
	private TextBox _txtMemEmail1;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("txtMemEmail2")]
	private TextBox _txtMemEmail2;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("txtMemMobile2")]
	private TextBox _txtMemMobile2;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	internal virtual TextBox txtFlatType
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFlatType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFlatType_KeyDown;
			if (_txtFlatType != null)
			{
				_txtFlatType.KeyDown -= value2;
			}
			_txtFlatType = value;
			if (_txtFlatType != null)
			{
				_txtFlatType.KeyDown += value2;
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

	internal virtual TextBox txtFlatNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFlatNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFlatNo_KeyDown;
			if (_txtFlatNo != null)
			{
				_txtFlatNo.KeyDown -= value2;
			}
			_txtFlatNo = value;
			if (_txtFlatNo != null)
			{
				_txtFlatNo.KeyDown += value2;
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

	internal virtual TextBox txtFloor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFloor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFloor_KeyDown;
			if (_txtFloor != null)
			{
				_txtFloor.KeyDown -= value2;
			}
			_txtFloor = value;
			if (_txtFloor != null)
			{
				_txtFloor.KeyDown += value2;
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

	internal virtual TextBox txtBldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBldg_KeyDown;
			if (_txtBldg != null)
			{
				_txtBldg.KeyDown -= value2;
			}
			_txtBldg = value;
			if (_txtBldg != null)
			{
				_txtBldg.KeyDown += value2;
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

	internal virtual TextBox txtSqft
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSqft;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSqft_Validated;
			KeyEventHandler value3 = txtSqft_KeyDown;
			if (_txtSqft != null)
			{
				_txtSqft.Validated -= value2;
				_txtSqft.KeyDown -= value3;
			}
			_txtSqft = value;
			if (_txtSqft != null)
			{
				_txtSqft.Validated += value2;
				_txtSqft.KeyDown += value3;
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

	internal virtual TextBox txtMemName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemName_KeyDown;
			if (_txtMemName != null)
			{
				_txtMemName.KeyDown -= value2;
			}
			_txtMemName = value;
			if (_txtMemName != null)
			{
				_txtMemName.KeyDown += value2;
			}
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

	internal virtual TextBox txtMemName1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemName1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemName1_KeyDown;
			if (_txtMemName1 != null)
			{
				_txtMemName1.KeyDown -= value2;
			}
			_txtMemName1 = value;
			if (_txtMemName1 != null)
			{
				_txtMemName1.KeyDown += value2;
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

	internal virtual TextBox txtMemName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemName2_KeyDown;
			if (_txtMemName2 != null)
			{
				_txtMemName2.KeyDown -= value2;
			}
			_txtMemName2 = value;
			if (_txtMemName2 != null)
			{
				_txtMemName2.KeyDown += value2;
			}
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

	internal virtual TextBox txtNocDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNocDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNocDetail_KeyDown;
			if (_txtNocDetail != null)
			{
				_txtNocDetail.KeyDown -= value2;
			}
			_txtNocDetail = value;
			if (_txtNocDetail != null)
			{
				_txtNocDetail.KeyDown += value2;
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

	internal virtual TextBox txtParkDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtParkDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtParkDetail_KeyDown;
			if (_txtParkDetail != null)
			{
				_txtParkDetail.KeyDown -= value2;
			}
			_txtParkDetail = value;
			if (_txtParkDetail != null)
			{
				_txtParkDetail.KeyDown += value2;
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

	internal virtual TextBox txtLoanDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoanDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtLoanDetail_KeyDown;
			if (_txtLoanDetail != null)
			{
				_txtLoanDetail.KeyDown -= value2;
			}
			_txtLoanDetail = value;
			if (_txtLoanDetail != null)
			{
				_txtLoanDetail.KeyDown += value2;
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

	internal virtual TextBox txtPoss_Date
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPoss_Date;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPoss_Date_KeyDown;
			if (_txtPoss_Date != null)
			{
				_txtPoss_Date.KeyDown -= value2;
			}
			_txtPoss_Date = value;
			if (_txtPoss_Date != null)
			{
				_txtPoss_Date.KeyDown += value2;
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

	internal virtual TextBox txtMemEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemEmail_KeyDown;
			if (_txtMemEmail != null)
			{
				_txtMemEmail.KeyDown -= value2;
			}
			_txtMemEmail = value;
			if (_txtMemEmail != null)
			{
				_txtMemEmail.KeyDown += value2;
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

	internal virtual TextBox txtMemMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemMobile_KeyDown;
			if (_txtMemMobile != null)
			{
				_txtMemMobile.KeyDown -= value2;
			}
			_txtMemMobile = value;
			if (_txtMemMobile != null)
			{
				_txtMemMobile.KeyDown += value2;
			}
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

	internal virtual TextBox txtFamilyDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFamilyDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFamilyDetail = value;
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

	internal virtual TextBox txtServantDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServantDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServantDetail = value;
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

	internal virtual TextBox txtDefaPart
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDefaPart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDefaPart_KeyDown;
			if (_txtDefaPart != null)
			{
				_txtDefaPart.KeyDown -= value2;
			}
			_txtDefaPart = value;
			if (_txtDefaPart != null)
			{
				_txtDefaPart.KeyDown += value2;
			}
		}
	}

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

	internal virtual TextBox txtOp_Prin
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOp_Prin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOp_Prin_Validated;
			KeyEventHandler value3 = txtOp_Prin_KeyDown;
			if (_txtOp_Prin != null)
			{
				_txtOp_Prin.Validated -= value2;
				_txtOp_Prin.KeyDown -= value3;
			}
			_txtOp_Prin = value;
			if (_txtOp_Prin != null)
			{
				_txtOp_Prin.Validated += value2;
				_txtOp_Prin.KeyDown += value3;
			}
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual TextBox txtOp_Int
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOp_Int;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOp_Int_Validated;
			KeyEventHandler value3 = txtOp_Int_KeyDown;
			if (_txtOp_Int != null)
			{
				_txtOp_Int.Validated -= value2;
				_txtOp_Int.KeyDown -= value3;
			}
			_txtOp_Int = value;
			if (_txtOp_Int != null)
			{
				_txtOp_Int.Validated += value2;
				_txtOp_Int.KeyDown += value3;
			}
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual TextBox txtCl_Prin
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCl_Prin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCl_Prin = value;
		}
	}

	internal virtual TextBox txtCl_Int
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCl_Int;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCl_Int = value;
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
			KeyEventHandler value2 = cmbGroup_KeyDown;
			if (_cmbGroup != null)
			{
				_cmbGroup.KeyDown -= value2;
			}
			_cmbGroup = value;
			if (_cmbGroup != null)
			{
				_cmbGroup.KeyDown += value2;
			}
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

	internal virtual TextBox txtMemName3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemName3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemName3_KeyDown;
			if (_txtMemName3 != null)
			{
				_txtMemName3.KeyDown -= value2;
			}
			_txtMemName3 = value;
			if (_txtMemName3 != null)
			{
				_txtMemName3.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual TextBox txtOp_IntOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOp_IntOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOp_IntOld = value;
		}
	}

	internal virtual TextBox txtOp_PrinOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOp_PrinOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOp_PrinOld = value;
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

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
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
			KeyEventHandler value2 = txtMemCode_KeyDown;
			if (_txtMemCode != null)
			{
				_txtMemCode.KeyDown -= value2;
			}
			_txtMemCode = value;
			if (_txtMemCode != null)
			{
				_txtMemCode.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual TextBox txtWing
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtWing_KeyDown;
			if (_txtWing != null)
			{
				_txtWing.KeyDown -= value2;
			}
			_txtWing = value;
			if (_txtWing != null)
			{
				_txtWing.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual GroupBox GrpVisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpVisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpVisible = value;
		}
	}

	internal virtual TextBox txtTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransfer = value;
		}
	}

	internal virtual TextBox txtMemCodeOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemCodeOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemCodeOld = value;
		}
	}

	internal virtual TextBox txtMemNameOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemNameOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMemNameOld = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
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

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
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

	internal virtual TextBox txtMemMobile1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemMobile1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemMobile1_KeyDown;
			if (_txtMemMobile1 != null)
			{
				_txtMemMobile1.KeyDown -= value2;
			}
			_txtMemMobile1 = value;
			if (_txtMemMobile1 != null)
			{
				_txtMemMobile1.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual TextBox txtMemEmail1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemEmail1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemEmail1_KeyDown;
			if (_txtMemEmail1 != null)
			{
				_txtMemEmail1.KeyDown -= value2;
			}
			_txtMemEmail1 = value;
			if (_txtMemEmail1 != null)
			{
				_txtMemEmail1.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual TextBox txtMemEmail2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemEmail2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemEmail2_KeyDown;
			if (_txtMemEmail2 != null)
			{
				_txtMemEmail2.KeyDown -= value2;
			}
			_txtMemEmail2 = value;
			if (_txtMemEmail2 != null)
			{
				_txtMemEmail2.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual TextBox txtMemMobile2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemMobile2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemMobile2_KeyDown;
			if (_txtMemMobile2 != null)
			{
				_txtMemMobile2.KeyDown -= value2;
			}
			_txtMemMobile2 = value;
			if (_txtMemMobile2 != null)
			{
				_txtMemMobile2.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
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

	[DebuggerNonUserCode]
	public frmMemberShowdetails()
	{
		base.KeyDown += frmMemberShowdetails_KeyDown;
		base.Load += frmMemberShowdetails_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemberShowdetails));
		this.txtFlatType = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtFlatNo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtFloor = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtBldg = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtSqft = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtMemName = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtMemName1 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtMemName2 = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtNocDetail = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtParkDetail = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtLoanDetail = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtPoss_Date = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtMemEmail = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.txtMemMobile = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtFamilyDetail = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtServantDetail = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.txtBankName = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.txtDefaPart = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.txtOp_Prin = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtOp_Int = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.txtCl_Prin = new System.Windows.Forms.TextBox();
		this.txtCl_Int = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.cmbGroup = new System.Windows.Forms.ComboBox();
		this.lblAccountMainId = new System.Windows.Forms.Label();
		this.lblAccountId = new System.Windows.Forms.Label();
		this.txtMemName3 = new System.Windows.Forms.TextBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.txtOp_IntOld = new System.Windows.Forms.TextBox();
		this.txtOp_PrinOld = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.txtMemCode = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.txtWing = new System.Windows.Forms.TextBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.GrpVisible = new System.Windows.Forms.GroupBox();
		this.txtMemNameOld = new System.Windows.Forms.TextBox();
		this.txtMemCodeOld = new System.Windows.Forms.TextBox();
		this.txtTransfer = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.btnTotal = new System.Windows.Forms.Button();
		this.Label26 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.txtMemMobile1 = new System.Windows.Forms.TextBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.txtMemEmail1 = new System.Windows.Forms.TextBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.txtMemEmail2 = new System.Windows.Forms.TextBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.txtMemMobile2 = new System.Windows.Forms.TextBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.GrpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.SuspendLayout();
		this.txtFlatType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtFlatType;
		System.Drawing.Point location = new System.Drawing.Point(200, 101);
		textBox.Location = location;
		this.txtFlatType.MaxLength = 15;
		this.txtFlatType.Name = "txtFlatType";
		System.Windows.Forms.TextBox textBox2 = this.txtFlatType;
		System.Drawing.Size size = new System.Drawing.Size(100, 22);
		textBox2.Size = size;
		this.txtFlatType.TabIndex = 9;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(152, 99);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(40, 16);
		label2.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "Type";
		this.txtFlatNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtFlatNo;
		location = new System.Drawing.Point(334, 101);
		textBox3.Location = location;
		this.txtFlatNo.MaxLength = 10;
		this.txtFlatNo.Name = "txtFlatNo";
		System.Windows.Forms.TextBox textBox4 = this.txtFlatNo;
		size = new System.Drawing.Size(100, 22);
		textBox4.Size = size;
		this.txtFlatNo.TabIndex = 10;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(301, 102);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(26, 16);
		label4.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "No";
		this.txtFloor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtFloor;
		location = new System.Drawing.Point(745, 101);
		textBox5.Location = location;
		this.txtFloor.MaxLength = 20;
		this.txtFloor.Name = "txtFloor";
		System.Windows.Forms.TextBox textBox6 = this.txtFloor;
		size = new System.Drawing.Size(100, 22);
		textBox6.Size = size;
		this.txtFloor.TabIndex = 11;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(698, 104);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(39, 16);
		label6.Size = size;
		this.Label4.TabIndex = 8;
		this.Label4.Text = "Floor";
		this.txtBldg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtBldg;
		location = new System.Drawing.Point(891, 101);
		textBox7.Location = location;
		this.txtBldg.MaxLength = 20;
		this.txtBldg.Name = "txtBldg";
		System.Windows.Forms.TextBox textBox8 = this.txtBldg;
		size = new System.Drawing.Size(100, 22);
		textBox8.Size = size;
		this.txtBldg.TabIndex = 7;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(850, 104);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(39, 16);
		label8.Size = size;
		this.Label5.TabIndex = 10;
		this.Label5.Text = "Bldg.";
		this.txtSqft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtSqft;
		location = new System.Drawing.Point(497, 101);
		textBox9.Location = location;
		this.txtSqft.Name = "txtSqft";
		System.Windows.Forms.TextBox textBox10 = this.txtSqft;
		size = new System.Drawing.Size(100, 22);
		textBox10.Size = size;
		this.txtSqft.TabIndex = 12;
		this.txtSqft.Text = "0.00";
		this.txtSqft.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(453, 104);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(37, 16);
		label10.Size = size;
		this.Label6.TabIndex = 12;
		this.Label6.Text = "Sq.ft.";
		this.txtMemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtMemName;
		location = new System.Drawing.Point(200, 42);
		textBox11.Location = location;
		this.txtMemName.MaxLength = 80;
		this.txtMemName.Name = "txtMemName";
		System.Windows.Forms.TextBox textBox12 = this.txtMemName;
		size = new System.Drawing.Size(397, 22);
		textBox12.Size = size;
		this.txtMemName.TabIndex = 2;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(138, 46);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(55, 16);
		label12.Size = size;
		this.Label7.TabIndex = 14;
		this.Label7.Text = "Name 1";
		this.txtMemName1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtMemName1;
		location = new System.Drawing.Point(745, 42);
		textBox13.Location = location;
		this.txtMemName1.MaxLength = 80;
		this.txtMemName1.Name = "txtMemName1";
		System.Windows.Forms.TextBox textBox14 = this.txtMemName1;
		size = new System.Drawing.Size(397, 22);
		textBox14.Size = size;
		this.txtMemName1.TabIndex = 3;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(682, 45);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(55, 16);
		label14.Size = size;
		this.Label8.TabIndex = 16;
		this.Label8.Text = "Name 2";
		this.txtMemName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtMemName2;
		location = new System.Drawing.Point(200, 70);
		textBox15.Location = location;
		this.txtMemName2.MaxLength = 80;
		this.txtMemName2.Name = "txtMemName2";
		System.Windows.Forms.TextBox textBox16 = this.txtMemName2;
		size = new System.Drawing.Size(397, 22);
		textBox16.Size = size;
		this.txtMemName2.TabIndex = 4;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label9;
		location = new System.Drawing.Point(138, 75);
		label15.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label16 = this.Label9;
		size = new System.Drawing.Size(55, 16);
		label16.Size = size;
		this.Label9.TabIndex = 18;
		this.Label9.Text = "Name 3";
		this.txtNocDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtNocDetail;
		location = new System.Drawing.Point(441, 163);
		textBox17.Location = location;
		this.txtNocDetail.MaxLength = 80;
		this.txtNocDetail.Name = "txtNocDetail";
		System.Windows.Forms.TextBox textBox18 = this.txtNocDetail;
		size = new System.Drawing.Size(156, 22);
		textBox18.Size = size;
		this.txtNocDetail.TabIndex = 23;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(368, 166);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(68, 16);
		label18.Size = size;
		this.Label10.TabIndex = 20;
		this.Label10.Text = "NocDetail";
		this.txtParkDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtParkDetail;
		location = new System.Drawing.Point(441, 219);
		textBox19.Location = location;
		this.txtParkDetail.MaxLength = 80;
		this.txtParkDetail.Name = "txtParkDetail";
		System.Windows.Forms.TextBox textBox20 = this.txtParkDetail;
		size = new System.Drawing.Size(156, 22);
		textBox20.Size = size;
		this.txtParkDetail.TabIndex = 24;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label11;
		location = new System.Drawing.Point(374, 220);
		label19.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label20 = this.Label11;
		size = new System.Drawing.Size(63, 16);
		label20.Size = size;
		this.Label11.TabIndex = 22;
		this.Label11.Text = "Park Det.";
		this.txtLoanDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtLoanDetail;
		location = new System.Drawing.Point(441, 191);
		textBox21.Location = location;
		this.txtLoanDetail.MaxLength = 80;
		this.txtLoanDetail.Name = "txtLoanDetail";
		System.Windows.Forms.TextBox textBox22 = this.txtLoanDetail;
		size = new System.Drawing.Size(156, 22);
		textBox22.Size = size;
		this.txtLoanDetail.TabIndex = 22;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label12;
		location = new System.Drawing.Point(369, 194);
		label21.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label22 = this.Label12;
		size = new System.Drawing.Size(65, 16);
		label22.Size = size;
		this.Label12.TabIndex = 24;
		this.Label12.Text = "Loan Det.";
		this.txtPoss_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtPoss_Date;
		location = new System.Drawing.Point(200, 219);
		textBox23.Location = location;
		this.txtPoss_Date.MaxLength = 25;
		this.txtPoss_Date.Name = "txtPoss_Date";
		System.Windows.Forms.TextBox textBox24 = this.txtPoss_Date;
		size = new System.Drawing.Size(156, 22);
		textBox24.Size = size;
		this.txtPoss_Date.TabIndex = 21;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label13;
		location = new System.Drawing.Point(85, 217);
		label23.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label24 = this.Label13;
		size = new System.Drawing.Size(108, 16);
		label24.Size = size;
		this.Label13.TabIndex = 26;
		this.Label13.Text = "Default Remark1";
		this.txtMemEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtMemEmail;
		location = new System.Drawing.Point(986, 156);
		textBox25.Location = location;
		this.txtMemEmail.MaxLength = 40;
		this.txtMemEmail.Name = "txtMemEmail";
		System.Windows.Forms.TextBox textBox26 = this.txtMemEmail;
		size = new System.Drawing.Size(156, 22);
		textBox26.Size = size;
		this.txtMemEmail.TabIndex = 16;
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label14;
		location = new System.Drawing.Point(914, 159);
		label25.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label26 = this.Label14;
		size = new System.Drawing.Size(66, 16);
		label26.Size = size;
		this.Label14.TabIndex = 28;
		this.Label14.Text = "Email Id.1";
		this.txtMemMobile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox27 = this.txtMemMobile;
		location = new System.Drawing.Point(745, 156);
		textBox27.Location = location;
		this.txtMemMobile.MaxLength = 25;
		this.txtMemMobile.Name = "txtMemMobile";
		System.Windows.Forms.TextBox textBox28 = this.txtMemMobile;
		size = new System.Drawing.Size(156, 22);
		textBox28.Size = size;
		this.txtMemMobile.TabIndex = 15;
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label15;
		location = new System.Drawing.Point(654, 159);
		label27.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label28 = this.Label15;
		size = new System.Drawing.Size(84, 16);
		label28.Size = size;
		this.Label15.TabIndex = 30;
		this.Label15.Text = "Contact No.1";
		this.txtFamilyDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox29 = this.txtFamilyDetail;
		location = new System.Drawing.Point(11, 301);
		textBox29.Location = location;
		this.txtFamilyDetail.MaxLength = 255;
		this.txtFamilyDetail.Name = "txtFamilyDetail";
		System.Windows.Forms.TextBox textBox30 = this.txtFamilyDetail;
		size = new System.Drawing.Size(27, 22);
		textBox30.Size = size;
		this.txtFamilyDetail.TabIndex = 23;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label16;
		location = new System.Drawing.Point(-39, 273);
		label29.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label30 = this.Label16;
		size = new System.Drawing.Size(86, 16);
		label30.Size = size;
		this.Label16.TabIndex = 32;
		this.Label16.Text = "Family Detail";
		this.txtServantDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.txtServantDetail;
		location = new System.Drawing.Point(16, 343);
		textBox31.Location = location;
		this.txtServantDetail.MaxLength = 255;
		this.txtServantDetail.Name = "txtServantDetail";
		System.Windows.Forms.TextBox textBox32 = this.txtServantDetail;
		size = new System.Drawing.Size(22, 22);
		textBox32.Size = size;
		this.txtServantDetail.TabIndex = 24;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label17;
		location = new System.Drawing.Point(-39, 324);
		label31.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label32 = this.Label17;
		size = new System.Drawing.Size(81, 16);
		label32.Size = size;
		this.Label17.TabIndex = 34;
		this.Label17.Text = "Servant Det.";
		this.txtBankName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox33 = this.txtBankName;
		location = new System.Drawing.Point(745, 212);
		textBox33.Location = location;
		this.txtBankName.MaxLength = 80;
		this.txtBankName.Name = "txtBankName";
		System.Windows.Forms.TextBox textBox34 = this.txtBankName;
		size = new System.Drawing.Size(156, 22);
		textBox34.Size = size;
		this.txtBankName.TabIndex = 26;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label18;
		location = new System.Drawing.Point(659, 213);
		label33.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label34 = this.Label18;
		size = new System.Drawing.Size(79, 16);
		label34.Size = size;
		this.Label18.TabIndex = 36;
		this.Label18.Text = "Bank Name";
		this.txtDefaPart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox35 = this.txtDefaPart;
		location = new System.Drawing.Point(200, 191);
		textBox35.Location = location;
		this.txtDefaPart.MaxLength = 80;
		this.txtDefaPart.Name = "txtDefaPart";
		System.Windows.Forms.TextBox textBox36 = this.txtDefaPart;
		size = new System.Drawing.Size(156, 22);
		textBox36.Size = size;
		this.txtDefaPart.TabIndex = 25;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label19;
		location = new System.Drawing.Point(92, 188);
		label35.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label36 = this.Label19;
		size = new System.Drawing.Size(101, 16);
		label36.Size = size;
		this.Label19.TabIndex = 38;
		this.Label19.Text = "Default Remark";
		this.txtOp_Prin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox37 = this.txtOp_Prin;
		location = new System.Drawing.Point(200, 132);
		textBox37.Location = location;
		this.txtOp_Prin.Name = "txtOp_Prin";
		System.Windows.Forms.TextBox textBox38 = this.txtOp_Prin;
		size = new System.Drawing.Size(100, 22);
		textBox38.Size = size;
		this.txtOp_Prin.TabIndex = 13;
		this.txtOp_Prin.Text = "0.00";
		this.txtOp_Prin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label20;
		location = new System.Drawing.Point(109, 130);
		label37.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label38 = this.Label20;
		size = new System.Drawing.Size(84, 16);
		label38.Size = size;
		this.Label20.TabIndex = 40;
		this.Label20.Text = "Op. Principle";
		this.txtOp_Int.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox39 = this.txtOp_Int;
		location = new System.Drawing.Point(334, 132);
		textBox39.Location = location;
		this.txtOp_Int.Name = "txtOp_Int";
		System.Windows.Forms.TextBox textBox40 = this.txtOp_Int;
		size = new System.Drawing.Size(100, 22);
		textBox40.Size = size;
		this.txtOp_Int.TabIndex = 14;
		this.txtOp_Int.Text = "0.00";
		this.txtOp_Int.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label21;
		location = new System.Drawing.Point(304, 135);
		label39.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label40 = this.Label21;
		size = new System.Drawing.Size(24, 16);
		label40.Size = size;
		this.Label21.TabIndex = 42;
		this.Label21.Text = "Int.";
		this.txtCl_Prin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox41 = this.txtCl_Prin;
		location = new System.Drawing.Point(6, 32);
		textBox41.Location = location;
		this.txtCl_Prin.Name = "txtCl_Prin";
		System.Windows.Forms.TextBox textBox42 = this.txtCl_Prin;
		size = new System.Drawing.Size(13, 22);
		textBox42.Size = size;
		this.txtCl_Prin.TabIndex = 130;
		this.txtCl_Int.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox43 = this.txtCl_Int;
		location = new System.Drawing.Point(25, 32);
		textBox43.Location = location;
		this.txtCl_Int.Name = "txtCl_Int";
		System.Windows.Forms.TextBox textBox44 = this.txtCl_Int;
		size = new System.Drawing.Size(10, 22);
		textBox44.Size = size;
		this.txtCl_Int.TabIndex = 131;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(570, 528);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 28;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(12, 260);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(23, 27);
		button4.Size = size;
		this.btnSave.TabIndex = 27;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 144);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 52);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 58;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView2.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(25, 144);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 52);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 59;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView3.DefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(6, 202);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(13, 52);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 60;
		this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbGroup;
		location = new System.Drawing.Point(745, 12);
		comboBox.Location = location;
		this.cmbGroup.Name = "cmbGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbGroup;
		size = new System.Drawing.Size(397, 24);
		comboBox2.Size = size;
		this.cmbGroup.TabIndex = 1;
		this.lblAccountMainId.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblAccountMainId;
		location = new System.Drawing.Point(25, 202);
		label41.Location = location;
		this.lblAccountMainId.Name = "lblAccountMainId";
		System.Windows.Forms.Label label42 = this.lblAccountMainId;
		size = new System.Drawing.Size(13, 13);
		label42.Size = size;
		this.lblAccountMainId.TabIndex = 62;
		this.lblAccountMainId.Text = "0";
		this.lblAccountId.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblAccountId;
		location = new System.Drawing.Point(25, 221);
		label43.Location = location;
		this.lblAccountId.Name = "lblAccountId";
		System.Windows.Forms.Label label44 = this.lblAccountId;
		size = new System.Drawing.Size(13, 13);
		label44.Size = size;
		this.lblAccountId.TabIndex = 63;
		this.lblAccountId.Text = "0";
		this.txtMemName3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox45 = this.txtMemName3;
		location = new System.Drawing.Point(745, 70);
		textBox45.Location = location;
		this.txtMemName3.MaxLength = 80;
		this.txtMemName3.Name = "txtMemName3";
		System.Windows.Forms.TextBox textBox46 = this.txtMemName3;
		size = new System.Drawing.Size(397, 22);
		textBox46.Size = size;
		this.txtMemName3.TabIndex = 5;
		this.Label28.AutoSize = true;
		this.Label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label28;
		location = new System.Drawing.Point(682, 73);
		label45.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label46 = this.Label28;
		size = new System.Drawing.Size(55, 16);
		label46.Size = size;
		this.Label28.TabIndex = 64;
		this.Label28.Text = "Name 4";
		System.Windows.Forms.TextBox textBox47 = this.txtOp_IntOld;
		location = new System.Drawing.Point(22, 60);
		textBox47.Location = location;
		this.txtOp_IntOld.Name = "txtOp_IntOld";
		System.Windows.Forms.TextBox textBox48 = this.txtOp_IntOld;
		size = new System.Drawing.Size(13, 20);
		textBox48.Size = size;
		this.txtOp_IntOld.TabIndex = 67;
		System.Windows.Forms.TextBox textBox49 = this.txtOp_PrinOld;
		location = new System.Drawing.Point(6, 60);
		textBox49.Location = location;
		this.txtOp_PrinOld.Name = "txtOp_PrinOld";
		System.Windows.Forms.TextBox textBox50 = this.txtOp_PrinOld;
		size = new System.Drawing.Size(13, 20);
		textBox50.Size = size;
		this.txtOp_PrinOld.TabIndex = 66;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label47 = this.Label1;
		location = new System.Drawing.Point(652, 15);
		label47.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label48 = this.Label1;
		size = new System.Drawing.Size(85, 16);
		label48.Size = size;
		this.Label1.TabIndex = 68;
		this.Label1.Text = "Group Name";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView4.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(25, 86);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(10, 52);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 69;
		this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox51 = this.txtAddress;
		location = new System.Drawing.Point(745, 129);
		textBox51.Location = location;
		this.txtAddress.MaxLength = 255;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox52 = this.txtAddress;
		size = new System.Drawing.Size(397, 22);
		textBox52.Size = size;
		this.txtAddress.TabIndex = 6;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label22;
		location = new System.Drawing.Point(678, 132);
		label49.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label50 = this.Label22;
		size = new System.Drawing.Size(59, 16);
		label50.Size = size;
		this.Label22.TabIndex = 70;
		this.Label22.Text = "Address";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView5.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(6, 86);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView5.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(13, 52);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 71;
		this.txtMemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox53 = this.txtMemCode;
		location = new System.Drawing.Point(203, 14);
		textBox53.Location = location;
		this.txtMemCode.MaxLength = 10;
		this.txtMemCode.Name = "txtMemCode";
		System.Windows.Forms.TextBox textBox54 = this.txtMemCode;
		size = new System.Drawing.Size(100, 22);
		textBox54.Size = size;
		this.txtMemCode.TabIndex = 0;
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label23;
		location = new System.Drawing.Point(99, 17);
		label51.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label52 = this.Label23;
		size = new System.Drawing.Size(94, 16);
		label52.Size = size;
		this.Label23.TabIndex = 73;
		this.Label23.Text = "Member Code";
		this.txtWing.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox55 = this.txtWing;
		location = new System.Drawing.Point(1042, 101);
		textBox55.Location = location;
		this.txtWing.MaxLength = 20;
		this.txtWing.Name = "txtWing";
		System.Windows.Forms.TextBox textBox56 = this.txtWing;
		size = new System.Drawing.Size(100, 22);
		textBox56.Size = size;
		this.txtWing.TabIndex = 8;
		this.Label24.AutoSize = true;
		this.Label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label24;
		location = new System.Drawing.Point(996, 104);
		label53.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label54 = this.Label24;
		size = new System.Drawing.Size(39, 16);
		label54.Size = size;
		this.Label24.TabIndex = 75;
		this.Label24.Text = "Wing";
		this.GrpVisible.Controls.Add(this.DataGridView9);
		this.GrpVisible.Controls.Add(this.DataGridView8);
		this.GrpVisible.Controls.Add(this.txtMemNameOld);
		this.GrpVisible.Controls.Add(this.DataGridView6);
		this.GrpVisible.Controls.Add(this.txtMemCodeOld);
		this.GrpVisible.Controls.Add(this.txtTransfer);
		this.GrpVisible.Controls.Add(this.lblAccountMainId);
		this.GrpVisible.Controls.Add(this.lblAccountId);
		this.GrpVisible.Controls.Add(this.txtCl_Prin);
		this.GrpVisible.Controls.Add(this.txtCl_Int);
		this.GrpVisible.Controls.Add(this.txtOp_PrinOld);
		this.GrpVisible.Controls.Add(this.DataGridView5);
		this.GrpVisible.Controls.Add(this.txtOp_IntOld);
		this.GrpVisible.Controls.Add(this.DataGridView4);
		this.GrpVisible.Controls.Add(this.DataGridView1);
		this.GrpVisible.Controls.Add(this.DataGridView2);
		this.GrpVisible.Controls.Add(this.DataGridView3);
		this.GrpVisible.Controls.Add(this.txtServantDetail);
		this.GrpVisible.Controls.Add(this.Label17);
		this.GrpVisible.Controls.Add(this.txtFamilyDetail);
		this.GrpVisible.Controls.Add(this.Label16);
		this.GrpVisible.Controls.Add(this.btnSave);
		System.Windows.Forms.GroupBox grpVisible = this.GrpVisible;
		location = new System.Drawing.Point(391, 3);
		grpVisible.Location = location;
		this.GrpVisible.Name = "GrpVisible";
		System.Windows.Forms.GroupBox grpVisible2 = this.GrpVisible;
		size = new System.Drawing.Size(31, 33);
		grpVisible2.Size = size;
		this.GrpVisible.TabIndex = 132;
		this.GrpVisible.TabStop = false;
		this.GrpVisible.Text = "GroupBox1";
		System.Windows.Forms.TextBox textBox57 = this.txtMemNameOld;
		location = new System.Drawing.Point(16, 121);
		textBox57.Location = location;
		this.txtMemNameOld.Name = "txtMemNameOld";
		System.Windows.Forms.TextBox textBox58 = this.txtMemNameOld;
		size = new System.Drawing.Size(13, 20);
		textBox58.Size = size;
		this.txtMemNameOld.TabIndex = 135;
		this.txtMemCodeOld.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox59 = this.txtMemCodeOld;
		location = new System.Drawing.Point(16, 120);
		textBox59.Location = location;
		this.txtMemCodeOld.Name = "txtMemCodeOld";
		System.Windows.Forms.TextBox textBox60 = this.txtMemCodeOld;
		size = new System.Drawing.Size(13, 22);
		textBox60.Size = size;
		this.txtMemCodeOld.TabIndex = 134;
		this.txtTransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox61 = this.txtTransfer;
		location = new System.Drawing.Point(25, 234);
		textBox61.Location = location;
		this.txtTransfer.Name = "txtTransfer";
		System.Windows.Forms.TextBox textBox62 = this.txtTransfer;
		size = new System.Drawing.Size(17, 22);
		textBox62.Size = size;
		this.txtTransfer.TabIndex = 133;
		this.Label25.AutoSize = true;
		this.Label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label25;
		location = new System.Drawing.Point(72, 104);
		label55.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label56 = this.Label25;
		size = new System.Drawing.Size(121, 13);
		label56.Size = size;
		this.Label25.TabIndex = 133;
		this.Label25.Text = "(Flat/Shop/Garage etc.)";
		this.btnTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTotal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button5 = this.btnTotal;
		location = new System.Drawing.Point(497, 132);
		button5.Location = location;
		this.btnTotal.Name = "btnTotal";
		System.Windows.Forms.Button button6 = this.btnTotal;
		size = new System.Drawing.Size(100, 22);
		button6.Size = size;
		this.btnTotal.TabIndex = 141;
		this.btnTotal.TabStop = false;
		this.btnTotal.Text = "0.00";
		this.btnTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnTotal.UseVisualStyleBackColor = true;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label26;
		location = new System.Drawing.Point(453, 135);
		label57.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label58 = this.Label26;
		size = new System.Drawing.Size(39, 16);
		label58.Size = size;
		this.Label26.TabIndex = 142;
		this.Label26.Text = "Total";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(584, 531);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(23, 30);
		button8.Size = size;
		this.Button2.TabIndex = 143;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.txtMemMobile1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox63 = this.txtMemMobile1;
		location = new System.Drawing.Point(745, 184);
		textBox63.Location = location;
		this.txtMemMobile1.MaxLength = 25;
		this.txtMemMobile1.Name = "txtMemMobile1";
		System.Windows.Forms.TextBox textBox64 = this.txtMemMobile1;
		size = new System.Drawing.Size(156, 22);
		textBox64.Size = size;
		this.txtMemMobile1.TabIndex = 17;
		this.Label27.AutoSize = true;
		this.Label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label27;
		location = new System.Drawing.Point(654, 187);
		label59.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label60 = this.Label27;
		size = new System.Drawing.Size(84, 16);
		label60.Size = size;
		this.Label27.TabIndex = 145;
		this.Label27.Text = "Contact No.2";
		this.txtMemEmail1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox65 = this.txtMemEmail1;
		location = new System.Drawing.Point(986, 184);
		textBox65.Location = location;
		this.txtMemEmail1.MaxLength = 40;
		this.txtMemEmail1.Name = "txtMemEmail1";
		System.Windows.Forms.TextBox textBox66 = this.txtMemEmail1;
		size = new System.Drawing.Size(156, 22);
		textBox66.Size = size;
		this.txtMemEmail1.TabIndex = 18;
		this.Label29.AutoSize = true;
		this.Label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label29;
		location = new System.Drawing.Point(913, 187);
		label61.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label62 = this.Label29;
		size = new System.Drawing.Size(66, 16);
		label62.Size = size;
		this.Label29.TabIndex = 147;
		this.Label29.Text = "Email Id.2";
		this.txtMemEmail2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox67 = this.txtMemEmail2;
		location = new System.Drawing.Point(986, 212);
		textBox67.Location = location;
		this.txtMemEmail2.MaxLength = 40;
		this.txtMemEmail2.Name = "txtMemEmail2";
		System.Windows.Forms.TextBox textBox68 = this.txtMemEmail2;
		size = new System.Drawing.Size(156, 22);
		textBox68.Size = size;
		this.txtMemEmail2.TabIndex = 20;
		this.Label30.AutoSize = true;
		this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label63 = this.Label30;
		location = new System.Drawing.Point(913, 215);
		label63.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label64 = this.Label30;
		size = new System.Drawing.Size(66, 16);
		label64.Size = size;
		this.Label30.TabIndex = 151;
		this.Label30.Text = "Email Id.3";
		this.txtMemMobile2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox69 = this.txtMemMobile2;
		location = new System.Drawing.Point(200, 163);
		textBox69.Location = location;
		this.txtMemMobile2.MaxLength = 25;
		this.txtMemMobile2.Name = "txtMemMobile2";
		System.Windows.Forms.TextBox textBox70 = this.txtMemMobile2;
		size = new System.Drawing.Size(156, 22);
		textBox70.Size = size;
		this.txtMemMobile2.TabIndex = 19;
		this.Label31.AutoSize = true;
		this.Label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label65 = this.Label31;
		location = new System.Drawing.Point(141, 159);
		label65.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label66 = this.Label31;
		size = new System.Drawing.Size(52, 16);
		label66.Size = size;
		this.Label31.TabIndex = 149;
		this.Label31.Text = "GSTIN.";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView6.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView6.DefaultCellStyle = dataGridViewCellStyle13;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(28, 206);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView6.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(13, 36);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 136;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView7.DefaultCellStyle = dataGridViewCellStyle16;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(0, 240);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.RowHeadersDefaultCellStyle = dataGridViewCellStyle17;
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(1251, 282);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 152;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView8.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle18;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView8.DefaultCellStyle = dataGridViewCellStyle19;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(22, 235);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView8.RowHeadersDefaultCellStyle = dataGridViewCellStyle20;
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(13, 36);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 137;
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle21;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView9.DefaultCellStyle = dataGridViewCellStyle22;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(16, 167);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.RowHeadersDefaultCellStyle = dataGridViewCellStyle23;
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(13, 36);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 138;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1250, 566);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridView7);
		this.Controls.Add(this.txtMemEmail2);
		this.Controls.Add(this.Label30);
		this.Controls.Add(this.txtMemMobile2);
		this.Controls.Add(this.Label31);
		this.Controls.Add(this.txtMemEmail1);
		this.Controls.Add(this.Label29);
		this.Controls.Add(this.txtMemMobile1);
		this.Controls.Add(this.Label27);
		this.Controls.Add(this.Label26);
		this.Controls.Add(this.btnTotal);
		this.Controls.Add(this.Label25);
		this.Controls.Add(this.GrpVisible);
		this.Controls.Add(this.txtWing);
		this.Controls.Add(this.Label24);
		this.Controls.Add(this.Label23);
		this.Controls.Add(this.txtMemCode);
		this.Controls.Add(this.txtAddress);
		this.Controls.Add(this.Label22);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtMemName3);
		this.Controls.Add(this.Label28);
		this.Controls.Add(this.cmbGroup);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.txtOp_Int);
		this.Controls.Add(this.Label21);
		this.Controls.Add(this.txtOp_Prin);
		this.Controls.Add(this.Label20);
		this.Controls.Add(this.txtDefaPart);
		this.Controls.Add(this.Label19);
		this.Controls.Add(this.txtBankName);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.txtMemMobile);
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.txtMemEmail);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.txtPoss_Date);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.txtLoanDetail);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.txtParkDetail);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.txtNocDetail);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.txtMemName2);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.txtMemName1);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.txtMemName);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtSqft);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtBldg);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtFloor);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtFlatNo);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.txtFlatType);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Button2);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberShowdetails";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Details";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.GrpVisible.ResumeLayout(false);
		this.GrpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmMemberShowdetails_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMemberShowdetails_Load(object sender, EventArgs e)
	{
		GrpVisible.Visible = false;
		if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
		{
			txtOp_Int.Enabled = false;
			txtOp_Prin.Enabled = false;
		}
		else
		{
			txtOp_Int.Enabled = true;
			txtOp_Prin.Enabled = true;
		}
		GetFillGrid();
		GetFillMemberac();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo ", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView4.DataSource = dataTable;
		DataGridView4.RowHeadersVisible = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM SocGroup WHERE ((SocGroup.GrpPrimaryId=", DataGridView4.Rows[0].Cells[5].Value), (object)")) order by GrpName asc")), oleDbConnection);
		DataTable dataTable2 = new DataTable("SocGroup");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView1.DataSource = dataTable2;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		cmbGroup.DataSource = dataTable2;
		cmbGroup.DisplayMember = "GrpName";
		cmbGroup.ValueMember = "SocGroupId";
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
				if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[0].Value, MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[0].Value, false))
				{
					lblAccountMainId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[0].Value);
					lblAccountId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[5].Value);
					cmbGroup.SelectedValue = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[2].Value);
					txtMemCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[7].Value.ToString();
					txtMemCodeOld.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[7].Value.ToString();
					txtBldg.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[8].Value.ToString();
					txtWing.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[9].Value.ToString();
					txtFlatType.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[10].Value.ToString();
					txtFlatNo.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[11].Value.ToString();
					txtFloor.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[12].Value.ToString();
					txtSqft.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[13].Value.ToString();
					txtMemNameOld.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[14].Value.ToString();
					txtMemName.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[14].Value.ToString();
					txtMemName1.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[15].Value.ToString();
					txtMemName2.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[16].Value.ToString();
					txtMemName3.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[17].Value.ToString();
					txtNocDetail.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[18].Value.ToString();
					txtParkDetail.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[19].Value.ToString();
					txtLoanDetail.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[20].Value.ToString();
					txtPoss_Date.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[21].Value.ToString();
					txtMemEmail.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[22].Value.ToString();
					txtMemEmail1.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[40].Value.ToString();
					txtMemEmail2.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[41].Value.ToString();
					txtMemMobile.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[23].Value.ToString();
					txtMemMobile1.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[38].Value.ToString();
					txtMemMobile2.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[39].Value.ToString();
					txtFamilyDetail.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[24].Value.ToString();
					txtServantDetail.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[25].Value.ToString();
					txtBankName.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[26].Value.ToString();
					txtDefaPart.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[27].Value.ToString();
					txtOp_Prin.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[28].Value.ToString();
					txtOp_Int.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[29].Value.ToString();
					txtOp_PrinOld.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[28].Value.ToString();
					txtOp_IntOld.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[29].Value.ToString();
					double num5 = 0.0;
					num5 = Conversion.Val(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[28].Value.ToString()) + Conversion.Val(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[29].Value.ToString());
					btnTotal.Text = num5.ToString();
					txtCl_Prin.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[34].Value.ToString();
					txtCl_Int.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[35].Value.ToString();
					txtTransfer.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[36].Value.ToString();
					txtAddress.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num2].Cells[37].Value.ToString();
					if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
					{
						cmbGroup.Enabled = false;
						txtMemCode.Enabled = false;
						txtMemCodeOld.Enabled = false;
						txtBldg.Enabled = false;
						txtWing.Enabled = false;
						txtFlatType.Enabled = false;
						txtFlatNo.Enabled = false;
						txtFloor.Enabled = false;
						txtSqft.Enabled = false;
						txtMemNameOld.Enabled = false;
						txtMemName.Enabled = false;
						txtMemName1.Enabled = false;
						txtMemName2.Enabled = false;
						txtMemName3.Enabled = false;
						txtNocDetail.Enabled = false;
						txtParkDetail.Enabled = false;
						txtLoanDetail.Enabled = false;
						txtPoss_Date.Enabled = false;
						txtMemEmail.Enabled = false;
						txtMemEmail1.Enabled = false;
						txtMemEmail2.Enabled = false;
						txtMemMobile.Enabled = false;
						txtMemMobile1.Enabled = false;
						txtMemMobile2.Enabled = false;
						txtFamilyDetail.Enabled = false;
						txtServantDetail.Enabled = false;
						txtBankName.Enabled = false;
						txtDefaPart.Enabled = false;
						txtOp_Prin.Enabled = false;
						txtOp_Int.Enabled = false;
						txtOp_PrinOld.Enabled = false;
						txtOp_IntOld.Enabled = false;
						txtCl_Prin.Enabled = false;
						txtCl_Int.Enabled = false;
						txtTransfer.Enabled = false;
						txtAddress.Enabled = false;
					}
					break;
				}
				num2++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillMemberac()
	{
		Constant.dateRangeFrom = Conversions.ToString(Constant.socFYSTART);
		Constant.dateRangeto = Conversions.ToString(Constant.socFYEND);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocMemberLedger WHERE (((SocMemberLedger.DateIndex)>=#" + Constant.dateRangeFrom + "#)) and (((SocMemberLedger.DateIndex)<=#" + Constant.dateRangeto + "#)) ORDER BY SocMemberLedger.ledgerIndex, SocMemberLedger.DateIndex, SocMemberLedger.TranTypeIndex, SocMemberLedger.TranNoIndex", oleDbConnection);
		DataTable dataTable = new DataTable("SocMemberLedger");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView9.DataSource = dataTable;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocMember.SocAccountMainId, SocMember.MemCode, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran INNER JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(((SocTran.SocTranDate) < #" + Constant.dateRangeFrom + "#)) GROUP BY SocMember.SocAccountMainId, SocMember.MemCode ORDER BY SocMember.MemCode asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName FROM SocBillSetting ORDER BY SocBillSetting.AccIndex", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView6.DataSource = dataTable3;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView8.RowCount = 0;
		DataGridView8.ColumnCount = 48;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.RowCount = 0;
		DataGridView7.ColumnCount = 44;
		DataGridView7.Columns[0].HeaderText = "Code1";
		DataGridView7.Columns[1].HeaderText = "Name";
		DataGridView7.Columns[2].HeaderText = "Type-No";
		DataGridView7.Columns[3].HeaderText = "Date";
		DataGridView7.Columns[4].HeaderText = "Period";
		checked
		{
			int num = DataGridView6.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView7.Columns[num2 + 5].HeaderText = Conversions.ToString(DataGridView6.Rows[num2].Cells[3].Value);
				DataGridView7.Columns[num2 + 5].DefaultCellStyle.Format = "N2";
				DataGridView7.Columns[num2 + 5].ValueType = typeof(double);
				DataGridView7.Columns[num2 + 5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				num2++;
			}
			DataGridView7.Columns[5 + DataGridView6.RowCount].HeaderText = "Interest";
			DataGridView7.Columns[6 + DataGridView6.RowCount].HeaderText = "Total Debit";
			DataGridView7.Columns[7 + DataGridView6.RowCount].HeaderText = "Total Credit";
			DataGridView7.Columns[8 + DataGridView6.RowCount].HeaderText = "Balance";
			DataGridView7.Columns[9 + DataGridView6.RowCount].HeaderText = "Chq.No.";
			DataGridView7.Columns[10 + DataGridView6.RowCount].HeaderText = "Chq.Date";
			DataGridView7.Columns[11 + DataGridView6.RowCount].HeaderText = "Bank";
			DataGridView7.Columns[12 + DataGridView6.RowCount].HeaderText = "Narration1";
			DataGridView7.Columns[13 + DataGridView6.RowCount].HeaderText = "Narration2";
			DataGridView7.Columns[14 + DataGridView6.RowCount].HeaderText = "Narration3";
			DataGridView7.Columns[5 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView7.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView7.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView7.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Format = "N2";
			DataGridView7.Columns[5 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView7.Columns[6 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView7.Columns[7 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView7.Columns[8 + DataGridView6.RowCount].ValueType = typeof(double);
			DataGridView7.Columns[5 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView7.Columns[6 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView7.Columns[7 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView7.Columns[8 + DataGridView6.RowCount].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView7.Columns[0].Width = 80;
			DataGridView7.Columns[1].Width = 100;
			DataGridView7.Columns[2].Width = 100;
			DataGridView7.Columns[3].Width = 80;
			DataGridView7.Columns[4].Width = 100;
			DataGridView7.Columns[5].Width = 100;
			DataGridView7.Columns[6].Width = 100;
			DataGridView7.Columns[7].Width = 100;
			DataGridView7.Columns[8].Width = 100;
			DataGridView7.Columns[9].Width = 100;
			DataGridView7.Columns[10].Width = 100;
			DataGridView7.Columns[11].Width = 100;
			DataGridView7.Columns[12].Width = 100;
			DataGridView7.Columns[13].Width = 100;
			DataGridView7.Columns[14].Width = 100;
			DataGridView7.Columns[15].Width = 100;
			DataGridView7.Columns[0].Frozen = true;
			DataGridView7.Columns[2].Frozen = true;
			DataGridView7.Columns[3].Frozen = true;
			DataGridView7.Columns[1].Visible = false;
			int num5 = 15 + DataGridView6.RowCount;
			while (true)
			{
				int num6 = num5;
				int num4 = 43;
				if (num6 > num4)
				{
					break;
				}
				DataGridView7.Columns[num5].Visible = false;
				num5++;
			}
			long num7 = -1L;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			double[] array = new double[41];
			num8 = 0.0;
			num9 = 0.0;
			num8 = Conversion.Val(txtOp_Prin.Text);
			num9 = Conversion.Val(txtOp_Int.Text);
			int num11 = DataGridView3.RowCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num4 = num11;
				if (num13 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num12].Cells[0].Value, (object)Conversion.Val(lblAccountMainId.Text), false))
				{
					num8 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num12].Cells[3].Value));
					num9 += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num12].Cells[2].Value));
				}
				num12++;
			}
			num10 = num8 + num9;
			num7++;
			DataGridView8.Rows.Add();
			DataGridView8.Rows[(int)num7].Cells[2].Value = "Opening";
			DataGridView8.Rows[(int)num7].Cells[3].Value = "";
			DataGridView8.Rows[(int)num7].Cells[0].Value = txtMemCode.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[1].Value = txtMemName.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[45].Value = txtMemName1.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[46].Value = txtMemName2.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[47].Value = txtMemName3.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[44].Value = Conversion.Val(txtSqft.Text.Trim());
			DataGridView8.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10);
			DataGridView8.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10);
			DataGridView8.Rows[(int)num7].Cells[37].Value = "O";
			DataGridView8.Rows[(int)num7].Cells[41].Value = "O";
			int num14 = DataGridView9.RowCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView9.Rows[num15].Cells[1].Value, (object)Conversion.Val(lblAccountMainId.Text), false))
				{
					if ((Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
					{
						num7++;
						DataGridView8.Rows.Add();
						DataGridView8.Rows[(int)num7].Cells[2].Value = DataGridView9.Rows[num15].Cells[6].Value.ToString() + "-" + DataGridView9.Rows[num15].Cells[7].Value.ToString();
						DataGridView8.Rows[(int)num7].Cells[41].Value = "T";
						DataGridView8.Rows[(int)num7].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[6].Value);
						DataGridView8.Rows[(int)num7].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[7].Value);
						DataGridView8.Rows[(int)num7].Cells[3].Value = DataGridView9.Rows[num15].Cells[5].Value.ToString().Substring(0, 10);
						DataGridView8.Rows[(int)num7].Cells[0].Value = txtMemCode.Text;
						DataGridView8.Rows[(int)num7].Cells[1].Value = txtMemName.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[45].Value = txtMemName1.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[46].Value = txtMemName2.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[47].Value = txtMemName3.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[18].Value);
						DataGridView8.Rows[(int)num7].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[6].Value);
						if ((Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0))
						{
							int num17 = DataGridView6.RowCount - 1;
							int num18 = 0;
							while (true)
							{
								int num19 = num18;
								num4 = num17;
								if (num19 > num4)
								{
									break;
								}
								DataGridView8.Rows[(int)num7].Cells[5 + num18].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[num18 + 22].Value));
								array[5 + num18] = Conversion.Val((object)array[5 + num18]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[num18 + 22].Value));
								num18++;
							}
							DataGridView8.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[11].Value));
							DataGridView8.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
							DataGridView8.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
							DataGridView8.Rows[(int)num7].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
							DataGridView8.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
							num10 = num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
						}
						else
						{
							int num20 = DataGridView6.RowCount - 1;
							int num21 = 0;
							while (true)
							{
								int num22 = num21;
								num4 = num20;
								if (num22 > num4)
								{
									break;
								}
								DataGridView8.Rows[(int)num7].Cells[5 + num21].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[num21 + 22].Value));
								array[5 + num21] = Conversion.Val((object)array[5 + num21]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[num21 + 22].Value));
								num21++;
							}
							DataGridView8.Rows[(int)num7].Cells[5 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[11].Value));
							array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[11].Value));
							DataGridView8.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
							DataGridView8.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
							DataGridView8.Rows[(int)num7].Cells[39].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
							DataGridView8.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
							num10 = num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
						}
						DataGridView8.Rows[(int)num7].Cells[9 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[14].Value);
						DataGridView8.Rows[(int)num7].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[15].Value);
						DataGridView8.Rows[(int)num7].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[16].Value);
						DataGridView8.Rows[(int)num7].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[19].Value);
						DataGridView8.Rows[(int)num7].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[20].Value);
						DataGridView8.Rows[(int)num7].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[21].Value);
						DateTime dateTime = Conversions.ToDate(DataGridView9.Rows[num15].Cells[5].Value);
						DataGridView8.Rows[(int)num7].Cells[15 + DataGridView6.RowCount].Value = dateTime;
						array[5 + DataGridView6.RowCount] = Conversion.Val((object)array[5 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[11].Value));
						array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
						if ((Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0))
						{
							array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
						}
						else
						{
							array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
						}
						array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num10);
						array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[14].Value));
					}
					else
					{
						num7++;
						DataGridView8.Rows.Add();
						DataGridView8.Rows[(int)num7].Cells[2].Value = DataGridView9.Rows[num15].Cells[6].Value.ToString() + "-" + DataGridView9.Rows[num15].Cells[7].Value.ToString();
						DataGridView8.Rows[(int)num7].Cells[41].Value = "T";
						DataGridView8.Rows[(int)num7].Cells[42].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[6].Value);
						DataGridView8.Rows[(int)num7].Cells[43].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[7].Value);
						DataGridView8.Rows[(int)num7].Cells[3].Value = DataGridView9.Rows[num15].Cells[5].Value.ToString().Substring(0, 10);
						DataGridView8.Rows[(int)num7].Cells[0].Value = txtMemCode.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[1].Value = txtMemName.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[45].Value = txtMemName1.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[46].Value = txtMemName2.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[47].Value = txtMemName3.Text.Trim();
						DataGridView8.Rows[(int)num7].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[18].Value);
						DataGridView8.Rows[(int)num7].Cells[37].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[6].Value);
						if (Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MRct", false) == 0)
						{
							DataGridView8.Rows[(int)num7].Cells[7 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
							DataGridView8.Rows[(int)num7].Cells[39].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
						}
						else
						{
							DataGridView8.Rows[(int)num7].Cells[6 + DataGridView6.RowCount].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
							DataGridView8.Rows[(int)num7].Cells[38].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
						}
						num10 = num10 + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
						DataGridView8.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = Conversion.Val((object)num10);
						DataGridView8.Rows[(int)num7].Cells[40].Value = Conversion.Val((object)num10);
						DataGridView8.Rows[(int)num7].Cells[9 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[14].Value);
						DataGridView8.Rows[(int)num7].Cells[10 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[15].Value);
						DataGridView8.Rows[(int)num7].Cells[11 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[16].Value);
						DataGridView8.Rows[(int)num7].Cells[12 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[19].Value);
						DataGridView8.Rows[(int)num7].Cells[13 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[20].Value);
						DataGridView8.Rows[(int)num7].Cells[14 + DataGridView6.RowCount].Value = RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[21].Value);
						DateTime dateTime = Conversions.ToDate(DataGridView9.Rows[num15].Cells[5].Value);
						DataGridView8.Rows[(int)num7].Cells[15 + DataGridView6.RowCount].Value = dateTime;
						if (Operators.CompareString(DataGridView9.Rows[num15].Cells[6].Value.ToString().Trim(), "MRct", false) == 0)
						{
							array[7 + DataGridView6.RowCount] = Conversion.Val((object)array[7 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[13].Value));
						}
						else
						{
							array[6 + DataGridView6.RowCount] = Conversion.Val((object)array[6 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[12].Value));
						}
						array[8 + DataGridView6.RowCount] = Conversion.Val((object)array[8 + DataGridView6.RowCount]) + Conversion.Val((object)num10);
						array[9 + DataGridView6.RowCount] = Conversion.Val((object)array[9 + DataGridView6.RowCount]) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView9.Rows[num15].Cells[14].Value));
					}
				}
				num15++;
			}
			num7++;
			DataGridView8.Rows.Add();
			DataGridView8.Rows[(int)num7].Cells[8 + DataGridView6.RowCount].Value = num10;
			DataGridView8.Rows[(int)num7].Cells[40].Value = num10;
			int num23 = DataGridView6.RowCount + 2;
			int num24 = 0;
			while (true)
			{
				int num25 = num24;
				int num4 = num23;
				if (num25 > num4)
				{
					break;
				}
				DataGridView8.Rows[(int)num7].Cells[5 + num24].Value = array[5 + num24];
				array[5 + num24] = 0.0;
				num24++;
			}
			DataGridView8.Rows[(int)num7].Cells[2].Value = "Closing";
			DataGridView8.Rows[(int)num7].Cells[0].Value = txtMemCode.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[1].Value = txtMemName.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[45].Value = txtMemName1.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[46].Value = txtMemName2.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[47].Value = txtMemName3.Text.Trim();
			DataGridView8.Rows[(int)num7].Cells[37].Value = "C";
			DataGridView8.Rows[(int)num7].Cells[41].Value = "C";
			int num26 = DataGridView8.RowCount - 1;
			int num27 = 0;
			while (true)
			{
				int num28 = num27;
				int num4 = num26;
				if (num28 > num4)
				{
					break;
				}
				DataGridView7.Rows.Add();
				int num29 = 0;
				int num30;
				do
				{
					DataGridView7.Rows[num27].Cells[num29].Value = RuntimeHelpers.GetObjectValue(DataGridView8.Rows[num27].Cells[num29].Value);
					num29++;
					num30 = num29;
					num4 = 43;
				}
				while (num30 <= num4);
				if (Operators.ConditionalCompareObjectEqual(DataGridView8.Rows[num27].Cells[41].Value, (object)"O", false))
				{
					DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.BackColor = Color.Yellow;
					DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
					DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Regular);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView8.Rows[num27].Cells[41].Value, (object)"C", false))
				{
					DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView7.Rows[DataGridView7.RowCount - 1].DefaultCellStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
				}
				num27++;
			}
			DataGridView7.Columns[4].Visible = true;
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtOp_Prin_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtOp_Int.Focus();
		}
	}

	private void txtOp_Prin_Validated(object sender, EventArgs e)
	{
		btnTotal.Text = (Conversion.Val(txtOp_Prin.Text) + Conversion.Val(txtOp_Int.Text)).ToString("#.#0");
		txtOp_Prin.Text = Conversion.Val(txtOp_Prin.Text).ToString("0.00");
	}

	private void txtOp_Int_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemMobile.Focus();
		}
	}

	private void txtOp_Int_Validated(object sender, EventArgs e)
	{
		btnTotal.Text = (Conversion.Val(txtOp_Prin.Text) + Conversion.Val(txtOp_Int.Text)).ToString("#.#0");
		txtOp_Int.Text = Conversion.Val(txtOp_Int.Text).ToString("0.00");
	}

	private void txtSqft_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(Constant.RecBifurcation, "Y", false) == 0)
		{
			if (e.KeyCode == Keys.Return)
			{
				txtMemMobile.Focus();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			txtOp_Prin.Focus();
		}
	}

	private void txtSqft_Validated(object sender, EventArgs e)
	{
		txtSqft.Text = Conversion.Val(txtSqft.Text).ToString("0.00");
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtMemCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbGroup.Focus();
		}
	}

	private void cmbGroup_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemName.Focus();
		}
	}

	private void txtMemName1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemName2.Focus();
		}
	}

	private void txtMemName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemName1.Focus();
		}
	}

	private void txtMemName2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemName3.Focus();
		}
	}

	private void txtMemName3_KeyDown(object sender, KeyEventArgs e)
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
			txtBldg.Focus();
		}
	}

	private void txtBldg_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtWing.Focus();
		}
	}

	private void txtWing_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFlatType.Focus();
		}
	}

	private void txtFlatType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFlatNo.Focus();
		}
	}

	private void txtFlatNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFloor.Focus();
		}
	}

	private void txtFloor_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSqft.Focus();
		}
	}

	private void txtMemMobile_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemEmail.Focus();
		}
	}

	private void txtMemEmail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemMobile1.Focus();
		}
	}

	private void txtPoss_Date_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtLoanDetail.Focus();
		}
	}

	private void txtLoanDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtNocDetail.Focus();
		}
	}

	private void txtNocDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtParkDetail.Focus();
		}
	}

	private void txtParkDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDefaPart.Focus();
		}
	}

	private void txtDefaPart_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtBankName.Focus();
		}
	}

	private void txtBankName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}

	private void txtMemMobile1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemEmail1.Focus();
		}
	}

	private void txtMemEmail1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemMobile2.Focus();
		}
	}

	private void txtMemMobile2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMemEmail2.Focus();
		}
	}

	private void txtMemEmail2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPoss_Date.Focus();
		}
	}
}
