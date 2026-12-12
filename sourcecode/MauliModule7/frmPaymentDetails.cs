using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmPaymentDetails : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("lblcashbank")]
	private Label _lblcashbank;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("txtChqNo")]
	private TextBox _txtChqNo;

	[AccessedThroughProperty("txtChqDate")]
	private TextBox _txtChqDate;

	[AccessedThroughProperty("txtBillNo")]
	private TextBox _txtBillNo;

	[AccessedThroughProperty("txtPerson")]
	private TextBox _txtPerson;

	[AccessedThroughProperty("txtPart1")]
	private TextBox _txtPart1;

	[AccessedThroughProperty("txtPart3")]
	private TextBox _txtPart3;

	[AccessedThroughProperty("txtPart2")]
	private TextBox _txtPart2;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("lblTranId")]
	private Label _lblTranId;

	[AccessedThroughProperty("txtCashBank")]
	private TextBox _txtCashBank;

	[AccessedThroughProperty("lblMainGroupId")]
	private Label _lblMainGroupId;

	[AccessedThroughProperty("lblGroupId")]
	private Label _lblGroupId;

	[AccessedThroughProperty("lblSubGroupId")]
	private Label _lblSubGroupId;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("lblAccCode")]
	private Label _lblAccCode;

	[AccessedThroughProperty("GrpVisible")]
	private GroupBox _GrpVisible;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnDeleteGrid")]
	private Button _btnDeleteGrid;

	[AccessedThroughProperty("btnUpdateGrid")]
	private Button _btnUpdateGrid;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("btnAddGrid")]
	private Button _btnAddGrid;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cmbDrCr")]
	private ComboBox _cmbDrCr;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("lblAccountName")]
	private Label _lblAccountName;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnNew")]
	private GroupBox _btnNew;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("txtAccCode")]
	private TextBox _txtAccCode;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("btnTotal")]
	private Button _btnTotal;

	[AccessedThroughProperty("btnDrTotal")]
	private Button _btnDrTotal;

	[AccessedThroughProperty("btnCrTotal")]
	private Button _btnCrTotal;

	[AccessedThroughProperty("mtxtClearDate")]
	private MaskedTextBox _mtxtClearDate;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("cmbSubTranType")]
	private ComboBox _cmbSubTranType;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtSubNo")]
	private TextBox _txtSubNo;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblUpdateMsg")]
	private Label _lblUpdateMsg;

	[AccessedThroughProperty("lblSubTranType")]
	private Label _lblSubTranType;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("mtxtClearDateN")]
	private MaskedTextBox _mtxtClearDateN;

	[AccessedThroughProperty("chkSupport")]
	private CheckBox _chkSupport;

	[AccessedThroughProperty("chkRecsign")]
	private CheckBox _chkRecsign;

	[AccessedThroughProperty("chkComSign")]
	private CheckBox _chkComSign;

	[AccessedThroughProperty("chkAll")]
	private CheckBox _chkAll;

	[AccessedThroughProperty("chkMeetingapprov")]
	private CheckBox _chkMeetingapprov;

	[AccessedThroughProperty("chkTDS")]
	private CheckBox _chkTDS;

	[AccessedThroughProperty("chkExcesscashlimit")]
	private CheckBox _chkExcesscashlimit;

	[AccessedThroughProperty("chkVoucher")]
	private CheckBox _chkVoucher;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtChkRem2")]
	private TextBox _txtChkRem2;

	[AccessedThroughProperty("txtChkRem1")]
	private TextBox _txtChkRem1;

	[AccessedThroughProperty("grpVouchercheck")]
	private GroupBox _grpVouchercheck;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("lblAuditId")]
	private Label _lblAuditId;

	[AccessedThroughProperty("cmbPerson")]
	private ComboBox _cmbPerson;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("btnPerson")]
	private Button _btnPerson;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("btnDetail")]
	private Button _btnDetail;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("DataGridView12")]
	private DataGridView _DataGridView12;

	private string VNChqNo;

	private string VNChqDate;

	private string VNBillNo;

	private string VNPart1;

	private string VNPart2;

	private string VNPerson;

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

	internal virtual Label lblcashbank
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblcashbank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblcashbank = value;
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

	internal virtual TextBox txtPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPerson_KeyDown;
			if (_txtPerson != null)
			{
				_txtPerson.KeyDown -= value2;
			}
			_txtPerson = value;
			if (_txtPerson != null)
			{
				_txtPerson.KeyDown += value2;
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
			_txtPart3 = value;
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
			KeyEventHandler value2 = DataGridView1_KeyDown;
			EventHandler value3 = DataGridView1_LostFocus;
			EventHandler value4 = DataGridView1_GotFocus;
			DataGridViewCellEventHandler value5 = DataGridView1_CellDoubleClick;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown -= value2;
				_DataGridView1.LostFocus -= value3;
				_DataGridView1.GotFocus -= value4;
				_DataGridView1.CellDoubleClick -= value5;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.KeyDown += value2;
				_DataGridView1.LostFocus += value3;
				_DataGridView1.GotFocus += value4;
				_DataGridView1.CellDoubleClick += value5;
			}
		}
	}

	internal virtual Button btnDeleteGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteGrid_Click;
			if (_btnDeleteGrid != null)
			{
				_btnDeleteGrid.Click -= value2;
			}
			_btnDeleteGrid = value;
			if (_btnDeleteGrid != null)
			{
				_btnDeleteGrid.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdateGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateGrid_Click;
			if (_btnUpdateGrid != null)
			{
				_btnUpdateGrid.Click -= value2;
			}
			_btnUpdateGrid = value;
			if (_btnUpdateGrid != null)
			{
				_btnUpdateGrid.Click += value2;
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

	internal virtual Button btnAddGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddGrid_Click;
			if (_btnAddGrid != null)
			{
				_btnAddGrid.Click -= value2;
			}
			_btnAddGrid = value;
			if (_btnAddGrid != null)
			{
				_btnAddGrid.Click += value2;
			}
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

	internal virtual ComboBox cmbDrCr
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDrCr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbDrCr_KeyDown;
			if (_cmbDrCr != null)
			{
				_cmbDrCr.KeyDown -= value2;
			}
			_cmbDrCr = value;
			if (_cmbDrCr != null)
			{
				_cmbDrCr.KeyDown += value2;
			}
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
			KeyEventHandler value3 = txtAmount_KeyDown;
			if (_txtAmount != null)
			{
				_txtAmount.Validated -= value2;
				_txtAmount.KeyDown -= value3;
			}
			_txtAmount = value;
			if (_txtAmount != null)
			{
				_txtAmount.Validated += value2;
				_txtAmount.KeyDown += value3;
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

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual GroupBox btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnNew = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn8 = value;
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
			KeyEventHandler value3 = txtAccCode_KeyDown;
			if (_txtAccCode != null)
			{
				_txtAccCode.Validated -= value2;
				_txtAccCode.KeyDown -= value3;
			}
			_txtAccCode = value;
			if (_txtAccCode != null)
			{
				_txtAccCode.Validated += value2;
				_txtAccCode.KeyDown += value3;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn Column1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column8 = value;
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

	internal virtual Button btnDrTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDrTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnDrTotal = value;
		}
	}

	internal virtual Button btnCrTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCrTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnCrTotal = value;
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

	internal virtual ComboBox cmbSubTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSubTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbSubTranType_KeyDown;
			EventHandler value3 = cmbSubTranType_SelectedIndexChanged;
			if (_cmbSubTranType != null)
			{
				_cmbSubTranType.KeyDown -= value2;
				_cmbSubTranType.SelectedIndexChanged -= value3;
			}
			_cmbSubTranType = value;
			if (_cmbSubTranType != null)
			{
				_cmbSubTranType.KeyDown += value2;
				_cmbSubTranType.SelectedIndexChanged += value3;
			}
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

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual TextBox txtSubNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSubNo_KeyDown;
			if (_txtSubNo != null)
			{
				_txtSubNo.KeyDown -= value2;
			}
			_txtSubNo = value;
			if (_txtSubNo != null)
			{
				_txtSubNo.KeyDown += value2;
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

	internal virtual Label lblUpdateMsg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUpdateMsg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUpdateMsg = value;
		}
	}

	internal virtual Label lblSubTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubTranType = value;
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

	internal virtual MaskedTextBox mtxtClearDateN
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtClearDateN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtClearDateN = value;
		}
	}

	internal virtual CheckBox chkSupport
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSupport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSupport = value;
		}
	}

	internal virtual CheckBox chkRecsign
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRecsign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRecsign = value;
		}
	}

	internal virtual CheckBox chkComSign
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkComSign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkComSign = value;
		}
	}

	internal virtual CheckBox chkAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAll = value;
		}
	}

	internal virtual CheckBox chkMeetingapprov
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMeetingapprov;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMeetingapprov = value;
		}
	}

	internal virtual CheckBox chkTDS
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTDS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTDS = value;
		}
	}

	internal virtual CheckBox chkExcesscashlimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkExcesscashlimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkExcesscashlimit = value;
		}
	}

	internal virtual CheckBox chkVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkVoucher = value;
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

	internal virtual TextBox txtChkRem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtChkRem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtChkRem2 = value;
		}
	}

	internal virtual TextBox txtChkRem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtChkRem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtChkRem1 = value;
		}
	}

	internal virtual GroupBox grpVouchercheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpVouchercheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpVouchercheck = value;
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

	internal virtual Label lblAuditId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAuditId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAuditId = value;
		}
	}

	internal virtual ComboBox cmbPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbPerson_SelectedIndexChanged;
			KeyEventHandler value3 = cmbPerson_KeyDown;
			if (_cmbPerson != null)
			{
				_cmbPerson.SelectedIndexChanged -= value2;
				_cmbPerson.KeyDown -= value3;
			}
			_cmbPerson = value;
			if (_cmbPerson != null)
			{
				_cmbPerson.SelectedIndexChanged += value2;
				_cmbPerson.KeyDown += value3;
			}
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

	internal virtual Button btnPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPerson_Click;
			if (_btnPerson != null)
			{
				_btnPerson.Click -= value2;
			}
			_btnPerson = value;
			if (_btnPerson != null)
			{
				_btnPerson.Click += value2;
			}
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

	internal virtual Button btnDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDetail_Click;
			if (_btnDetail != null)
			{
				_btnDetail.Click -= value2;
			}
			_btnDetail = value;
			if (_btnDetail != null)
			{
				_btnDetail.Click += value2;
			}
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

	[DebuggerNonUserCode]
	public frmPaymentDetails()
	{
		base.KeyDown += frmPaymentDetails_KeyDown;
		base.Load += frmPaymentDetails_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmPaymentDetails));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.lblcashbank = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.lblMainGroupId = new System.Windows.Forms.Label();
		this.lblGroupId = new System.Windows.Forms.Label();
		this.lblSubGroupId = new System.Windows.Forms.Label();
		this.txtCashBank = new System.Windows.Forms.TextBox();
		this.txtChqNo = new System.Windows.Forms.TextBox();
		this.txtChqDate = new System.Windows.Forms.TextBox();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.txtPerson = new System.Windows.Forms.TextBox();
		this.txtPart1 = new System.Windows.Forms.TextBox();
		this.txtPart3 = new System.Windows.Forms.TextBox();
		this.txtPart2 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.lblTranId = new System.Windows.Forms.Label();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblAccCode = new System.Windows.Forms.Label();
		this.GrpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView12 = new System.Windows.Forms.DataGridView();
		this.DataGridView11 = new System.Windows.Forms.DataGridView();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.lblAuditId = new System.Windows.Forms.Label();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.mtxtClearDateN = new System.Windows.Forms.MaskedTextBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.lblSubTranType = new System.Windows.Forms.Label();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.mtxtClearDate = new System.Windows.Forms.MaskedTextBox();
		this.lblType = new System.Windows.Forms.Label();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btnDeleteGrid = new System.Windows.Forms.Button();
		this.btnUpdateGrid = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnTotal = new System.Windows.Forms.Button();
		this.Label16 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnDrTotal = new System.Windows.Forms.Button();
		this.Label13 = new System.Windows.Forms.Label();
		this.btnAddGrid = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtAccCode = new System.Windows.Forms.TextBox();
		this.btnList = new System.Windows.Forms.Button();
		this.Label6 = new System.Windows.Forms.Label();
		this.cmbDrCr = new System.Windows.Forms.ComboBox();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.lblAccountName = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblUpdateMsg = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnCrTotal = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.GroupBox();
		this.btnDetail = new System.Windows.Forms.Button();
		this.btnPerson = new System.Windows.Forms.Button();
		this.cmbPerson = new System.Windows.Forms.ComboBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbSubTranType = new System.Windows.Forms.ComboBox();
		this.txtSubNo = new System.Windows.Forms.TextBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.grpVouchercheck = new System.Windows.Forms.GroupBox();
		this.chkAll = new System.Windows.Forms.CheckBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.chkComSign = new System.Windows.Forms.CheckBox();
		this.txtChkRem2 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.chkRecsign = new System.Windows.Forms.CheckBox();
		this.chkSupport = new System.Windows.Forms.CheckBox();
		this.txtChkRem1 = new System.Windows.Forms.TextBox();
		this.chkMeetingapprov = new System.Windows.Forms.CheckBox();
		this.chkExcesscashlimit = new System.Windows.Forms.CheckBox();
		this.chkTDS = new System.Windows.Forms.CheckBox();
		this.chkVoucher = new System.Windows.Forms.CheckBox();
		this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.GrpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.btnNew.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grpVouchercheck.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(316, 524);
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
		location = new System.Drawing.Point(203, 524);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 19;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCashbank;
		location = new System.Drawing.Point(158, 58);
		comboBox.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCashbank;
		size = new System.Drawing.Size(420, 24);
		comboBox2.Size = size;
		this.cmbCashbank.TabIndex = 4;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(416, 22);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(37, 16);
		label2.Size = size;
		this.Label1.TabIndex = 65;
		this.Label1.Text = "Date";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(502, 19);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 3;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNo;
		location = new System.Drawing.Point(14, 22);
		textBox.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox2 = this.txtNo;
		size = new System.Drawing.Size(12, 22);
		textBox2.Size = size;
		this.txtNo.TabIndex = 0;
		this.lblcashbank.AutoSize = true;
		this.lblcashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblcashbank;
		location = new System.Drawing.Point(44, 61);
		label3.Location = location;
		this.lblcashbank.Name = "lblcashbank";
		System.Windows.Forms.Label label4 = this.lblcashbank;
		size = new System.Drawing.Size(107, 16);
		label4.Size = size;
		this.lblcashbank.TabIndex = 74;
		this.lblcashbank.Text = "Cash / Bank (Cr.)";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		location = new System.Drawing.Point(6, 129);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		size = new System.Drawing.Size(9, 11);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 78;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView4;
		location = new System.Drawing.Point(5, 163);
		dataGridView3.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView4;
		size = new System.Drawing.Size(10, 15);
		dataGridView4.Size = size;
		this.DataGridView4.TabIndex = 78;
		this.lblMainGroupId.AutoSize = true;
		this.lblMainGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblMainGroupId;
		location = new System.Drawing.Point(4, 16);
		label5.Location = location;
		this.lblMainGroupId.Name = "lblMainGroupId";
		System.Windows.Forms.Label label6 = this.lblMainGroupId;
		size = new System.Drawing.Size(15, 16);
		label6.Size = size;
		this.lblMainGroupId.TabIndex = 98;
		this.lblMainGroupId.Text = "0";
		this.lblGroupId.AutoSize = true;
		this.lblGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblGroupId;
		location = new System.Drawing.Point(4, 32);
		label7.Location = location;
		this.lblGroupId.Name = "lblGroupId";
		System.Windows.Forms.Label label8 = this.lblGroupId;
		size = new System.Drawing.Size(15, 16);
		label8.Size = size;
		this.lblGroupId.TabIndex = 97;
		this.lblGroupId.Text = "0";
		this.lblSubGroupId.AutoSize = true;
		this.lblSubGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblSubGroupId;
		location = new System.Drawing.Point(4, 47);
		label9.Location = location;
		this.lblSubGroupId.Name = "lblSubGroupId";
		System.Windows.Forms.Label label10 = this.lblSubGroupId;
		size = new System.Drawing.Size(15, 16);
		label10.Size = size;
		this.lblSubGroupId.TabIndex = 96;
		this.lblSubGroupId.Text = "0";
		this.txtCashBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtCashBank;
		location = new System.Drawing.Point(17, 88);
		textBox3.Location = location;
		this.txtCashBank.Name = "txtCashBank";
		System.Windows.Forms.TextBox textBox4 = this.txtCashBank;
		size = new System.Drawing.Size(10, 22);
		textBox4.Size = size;
		this.txtCashBank.TabIndex = 96;
		this.txtCashBank.Text = "0";
		this.txtChqNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtChqNo;
		location = new System.Drawing.Point(137, 419);
		textBox5.Location = location;
		this.txtChqNo.MaxLength = 25;
		this.txtChqNo.Name = "txtChqNo";
		System.Windows.Forms.TextBox textBox6 = this.txtChqNo;
		size = new System.Drawing.Size(107, 22);
		textBox6.Size = size;
		this.txtChqNo.TabIndex = 11;
		this.txtChqDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtChqDate;
		location = new System.Drawing.Point(316, 419);
		textBox7.Location = location;
		this.txtChqDate.MaxLength = 20;
		this.txtChqDate.Name = "txtChqDate";
		System.Windows.Forms.TextBox textBox8 = this.txtChqDate;
		size = new System.Drawing.Size(99, 22);
		textBox8.Size = size;
		this.txtChqDate.TabIndex = 12;
		this.txtBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtBillNo;
		location = new System.Drawing.Point(490, 419);
		textBox9.Location = location;
		this.txtBillNo.MaxLength = 80;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox10 = this.txtBillNo;
		size = new System.Drawing.Size(90, 22);
		textBox10.Size = size;
		this.txtBillNo.TabIndex = 13;
		this.txtPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtPerson;
		location = new System.Drawing.Point(7, 278);
		textBox11.Location = location;
		this.txtPerson.MaxLength = 80;
		this.txtPerson.Name = "txtPerson";
		System.Windows.Forms.TextBox textBox12 = this.txtPerson;
		size = new System.Drawing.Size(14, 22);
		textBox12.Size = size;
		this.txtPerson.TabIndex = 16;
		this.txtPart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtPart1;
		location = new System.Drawing.Point(137, 444);
		textBox13.Location = location;
		this.txtPart1.MaxLength = 80;
		this.txtPart1.Name = "txtPart1";
		System.Windows.Forms.TextBox textBox14 = this.txtPart1;
		size = new System.Drawing.Size(443, 22);
		textBox14.Size = size;
		this.txtPart1.TabIndex = 14;
		System.Windows.Forms.TextBox textBox15 = this.txtPart3;
		location = new System.Drawing.Point(7, 78);
		textBox15.Location = location;
		this.txtPart3.Name = "txtPart3";
		System.Windows.Forms.TextBox textBox16 = this.txtPart3;
		size = new System.Drawing.Size(7, 20);
		textBox16.Size = size;
		this.txtPart3.TabIndex = 15;
		this.txtPart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtPart2;
		location = new System.Drawing.Point(137, 468);
		textBox17.Location = location;
		this.txtPart2.MaxLength = 80;
		this.txtPart2.Name = "txtPart2";
		System.Windows.Forms.TextBox textBox18 = this.txtPart2;
		size = new System.Drawing.Size(443, 22);
		textBox18.Size = size;
		this.txtPart2.TabIndex = 15;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(40, 422);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(56, 16);
		label12.Size = size;
		this.Label7.TabIndex = 77;
		this.Label7.Text = "Chq.No.";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(249, 422);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(64, 16);
		label14.Size = size;
		this.Label8.TabIndex = 91;
		this.Label8.Text = "Chq.Date";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label9;
		location = new System.Drawing.Point(425, 422);
		label15.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label16 = this.Label9;
		size = new System.Drawing.Size(50, 16);
		label16.Size = size;
		this.Label9.TabIndex = 92;
		this.Label9.Text = "Bill No.";
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(39, 496);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(91, 16);
		label18.Size = size;
		this.Label10.TabIndex = 93;
		this.Label10.Text = "Person Name";
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label11;
		location = new System.Drawing.Point(40, 447);
		label19.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label20 = this.Label11;
		size = new System.Drawing.Size(64, 16);
		label20.Size = size;
		this.Label11.TabIndex = 94;
		this.Label11.Text = "Particular";
		this.lblTranId.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblTranId;
		location = new System.Drawing.Point(4, 63);
		label21.Location = location;
		this.lblTranId.Name = "lblTranId";
		System.Windows.Forms.Label label22 = this.lblTranId;
		size = new System.Drawing.Size(13, 13);
		label22.Size = size;
		this.lblTranId.TabIndex = 95;
		this.lblTranId.Text = "0";
		this.lblTranId.Visible = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(7, 142);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 19);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 99;
		this.lblAccCode.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblAccCode;
		location = new System.Drawing.Point(599, 360);
		label23.Location = location;
		this.lblAccCode.Name = "lblAccCode";
		System.Windows.Forms.Label label24 = this.lblAccCode;
		size = new System.Drawing.Size(0, 13);
		label24.Size = size;
		this.lblAccCode.TabIndex = 100;
		this.lblAccCode.Visible = false;
		this.GrpVisible.Controls.Add(this.DataGridView12);
		this.GrpVisible.Controls.Add(this.DataGridView11);
		this.GrpVisible.Controls.Add(this.DataGridView10);
		this.GrpVisible.Controls.Add(this.DataGridView9);
		this.GrpVisible.Controls.Add(this.lblAuditId);
		this.GrpVisible.Controls.Add(this.DataGridView8);
		this.GrpVisible.Controls.Add(this.mtxtClearDateN);
		this.GrpVisible.Controls.Add(this.DataGridView7);
		this.GrpVisible.Controls.Add(this.lblSubTranType);
		this.GrpVisible.Controls.Add(this.DataGridView6);
		this.GrpVisible.Controls.Add(this.mtxtClearDate);
		this.GrpVisible.Controls.Add(this.lblType);
		this.GrpVisible.Controls.Add(this.DataGridView5);
		this.GrpVisible.Controls.Add(this.DataGridView3);
		this.GrpVisible.Controls.Add(this.lblTranId);
		this.GrpVisible.Controls.Add(this.lblSubGroupId);
		this.GrpVisible.Controls.Add(this.txtCashBank);
		this.GrpVisible.Controls.Add(this.DataGridView4);
		this.GrpVisible.Controls.Add(this.lblGroupId);
		this.GrpVisible.Controls.Add(this.txtNo);
		this.GrpVisible.Controls.Add(this.lblMainGroupId);
		this.GrpVisible.Controls.Add(this.DataGridView2);
		this.GrpVisible.Controls.Add(this.txtPerson);
		this.GrpVisible.Controls.Add(this.txtPart3);
		System.Windows.Forms.GroupBox grpVisible = this.GrpVisible;
		location = new System.Drawing.Point(585, 98);
		grpVisible.Location = location;
		this.GrpVisible.Name = "GrpVisible";
		System.Windows.Forms.GroupBox grpVisible2 = this.GrpVisible;
		size = new System.Drawing.Size(30, 378);
		grpVisible2.Size = size;
		this.GrpVisible.TabIndex = 101;
		this.GrpVisible.TabStop = false;
		this.DataGridView12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView12;
		location = new System.Drawing.Point(6, 326);
		dataGridView7.Location = location;
		this.DataGridView12.Name = "DataGridView12";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView12;
		size = new System.Drawing.Size(10, 14);
		dataGridView8.Size = size;
		this.DataGridView12.TabIndex = 115;
		this.DataGridView11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView11;
		location = new System.Drawing.Point(7, 306);
		dataGridView9.Location = location;
		this.DataGridView11.Name = "DataGridView11";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView11;
		size = new System.Drawing.Size(10, 14);
		dataGridView10.Size = size;
		this.DataGridView11.TabIndex = 114;
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView10;
		location = new System.Drawing.Point(18, 190);
		dataGridView11.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView10;
		size = new System.Drawing.Size(10, 14);
		dataGridView12.Size = size;
		this.DataGridView10.TabIndex = 113;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView9;
		location = new System.Drawing.Point(15, 188);
		dataGridView13.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView9;
		size = new System.Drawing.Size(10, 14);
		dataGridView14.Size = size;
		this.DataGridView9.TabIndex = 112;
		this.lblAuditId.AutoSize = true;
		System.Windows.Forms.Label label25 = this.lblAuditId;
		location = new System.Drawing.Point(4, 247);
		label25.Location = location;
		this.lblAuditId.Name = "lblAuditId";
		System.Windows.Forms.Label label26 = this.lblAuditId;
		size = new System.Drawing.Size(13, 13);
		label26.Size = size;
		this.lblAuditId.TabIndex = 111;
		this.lblAuditId.Text = "0";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(10, 182);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 14);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 110;
		this.mtxtClearDateN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtClearDateN.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtClearDateN;
		location = new System.Drawing.Point(4, 132);
		maskedTextBox3.Location = location;
		this.mtxtClearDateN.Mask = "00/00/0000";
		this.mtxtClearDateN.Name = "mtxtClearDateN";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtClearDateN;
		size = new System.Drawing.Size(23, 22);
		maskedTextBox4.Size = size;
		this.mtxtClearDateN.TabIndex = 109;
		this.mtxtClearDateN.ValidatingType = typeof(System.DateTime);
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView7;
		location = new System.Drawing.Point(10, 112);
		dataGridView17.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView7;
		size = new System.Drawing.Size(10, 14);
		dataGridView18.Size = size;
		this.DataGridView7.TabIndex = 108;
		this.lblSubTranType.AutoSize = true;
		System.Windows.Forms.Label label27 = this.lblSubTranType;
		location = new System.Drawing.Point(0, 113);
		label27.Location = location;
		this.lblSubTranType.Name = "lblSubTranType";
		System.Windows.Forms.Label label28 = this.lblSubTranType;
		size = new System.Drawing.Size(27, 13);
		label28.Size = size;
		this.lblSubTranType.TabIndex = 107;
		this.lblSubTranType.Text = "xxxx";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView6;
		location = new System.Drawing.Point(14, 142);
		dataGridView19.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView6;
		size = new System.Drawing.Size(10, 14);
		dataGridView20.Size = size;
		this.DataGridView6.TabIndex = 106;
		this.mtxtClearDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtClearDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox5 = this.mtxtClearDate;
		location = new System.Drawing.Point(2, 210);
		maskedTextBox5.Location = location;
		this.mtxtClearDate.Mask = "00/00/0000";
		this.mtxtClearDate.Name = "mtxtClearDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox6 = this.mtxtClearDate;
		size = new System.Drawing.Size(22, 22);
		maskedTextBox6.Size = size;
		this.mtxtClearDate.TabIndex = 102;
		this.mtxtClearDate.ValidatingType = typeof(System.DateTime);
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblType;
		location = new System.Drawing.Point(0, 194);
		label29.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label30 = this.lblType;
		size = new System.Drawing.Size(30, 13);
		label30.Size = size;
		this.lblType.TabIndex = 101;
		this.lblType.Text = "Pymt";
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView21 = this.DataGridView5;
		location = new System.Drawing.Point(12, 177);
		dataGridView21.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView22 = this.DataGridView5;
		size = new System.Drawing.Size(14, 14);
		dataGridView22.Size = size;
		this.DataGridView5.TabIndex = 103;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView1.Columns.AddRange(this.Column1, this.Column2, this.Column3, this.Column4, this.Column5, this.Column6, this.Column7, this.Column8);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView23 = this.DataGridView1;
		location = new System.Drawing.Point(4, 75);
		dataGridView23.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView24 = this.DataGridView1;
		size = new System.Drawing.Size(533, 187);
		dataGridView24.Size = size;
		this.DataGridView1.TabIndex = 62;
		this.DataGridView1.TabStop = false;
		this.Column1.HeaderText = "Code";
		this.Column1.Name = "Column1";
		this.Column1.Width = 50;
		this.Column2.HeaderText = "Account Name";
		this.Column2.Name = "Column2";
		this.Column2.Width = 270;
		this.Column3.HeaderText = "Debit";
		this.Column3.Name = "Column3";
		this.Column4.HeaderText = "Credit";
		this.Column4.Name = "Column4";
		this.Column5.HeaderText = "Column5";
		this.Column5.Name = "Column5";
		this.Column5.Visible = false;
		this.Column6.HeaderText = "Column6";
		this.Column6.Name = "Column6";
		this.Column6.Visible = false;
		this.Column7.HeaderText = "Column7";
		this.Column7.Name = "Column7";
		this.Column7.Visible = false;
		this.Column8.HeaderText = "Id";
		this.Column8.Name = "Column8";
		this.Column8.Visible = false;
		this.btnDeleteGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnDeleteGrid;
		location = new System.Drawing.Point(486, 24);
		button5.Location = location;
		this.btnDeleteGrid.Name = "btnDeleteGrid";
		System.Windows.Forms.Button button6 = this.btnDeleteGrid;
		size = new System.Drawing.Size(50, 33);
		button6.Size = size;
		this.btnDeleteGrid.TabIndex = 10;
		this.btnDeleteGrid.Text = "&Delete";
		this.btnDeleteGrid.UseVisualStyleBackColor = true;
		this.btnUpdateGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnUpdateGrid;
		location = new System.Drawing.Point(433, 25);
		button7.Location = location;
		this.btnUpdateGrid.Name = "btnUpdateGrid";
		System.Windows.Forms.Button button8 = this.btnUpdateGrid;
		size = new System.Drawing.Size(50, 33);
		button8.Size = size;
		this.btnUpdateGrid.TabIndex = 9;
		this.btnUpdateGrid.Text = "Upda&te";
		this.btnUpdateGrid.UseVisualStyleBackColor = true;
		this.Panel2.BackColor = System.Drawing.SystemColors.Control;
		this.Panel2.Controls.Add(this.btnTotal);
		this.Panel2.Controls.Add(this.Label16);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(60, 286);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(479, 25);
		panel2.Size = size;
		this.Panel2.TabIndex = 104;
		this.btnTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTotal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button9 = this.btnTotal;
		location = new System.Drawing.Point(370, 2);
		button9.Location = location;
		this.btnTotal.Name = "btnTotal";
		System.Windows.Forms.Button button10 = this.btnTotal;
		size = new System.Drawing.Size(100, 22);
		button10.Size = size;
		this.btnTotal.TabIndex = 141;
		this.btnTotal.TabStop = false;
		this.btnTotal.Text = "0.00";
		this.btnTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnTotal.UseVisualStyleBackColor = true;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label16;
		location = new System.Drawing.Point(150, 5);
		label31.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label32 = this.Label16;
		size = new System.Drawing.Size(93, 16);
		label32.Size = size;
		this.Label16.TabIndex = 101;
		this.Label16.Text = "Net Balance";
		this.Panel1.BackColor = System.Drawing.SystemColors.Control;
		this.Panel1.Controls.Add(this.btnDrTotal);
		this.Panel1.Controls.Add(this.Label13);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(61, 265);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(376, 23);
		panel4.Size = size;
		this.Panel1.TabIndex = 102;
		this.btnDrTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnDrTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDrTotal.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button11 = this.btnDrTotal;
		location = new System.Drawing.Point(267, 0);
		button11.Location = location;
		this.btnDrTotal.Name = "btnDrTotal";
		System.Windows.Forms.Button button12 = this.btnDrTotal;
		size = new System.Drawing.Size(100, 22);
		button12.Size = size;
		this.btnDrTotal.TabIndex = 142;
		this.btnDrTotal.TabStop = false;
		this.btnDrTotal.Text = "0.00";
		this.btnDrTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnDrTotal.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label13;
		location = new System.Drawing.Point(150, 3);
		label33.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label34 = this.Label13;
		size = new System.Drawing.Size(42, 16);
		label34.Size = size;
		this.Label13.TabIndex = 103;
		this.Label13.Text = "Total ";
		this.btnAddGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnAddGrid;
		location = new System.Drawing.Point(440, 24);
		button13.Location = location;
		this.btnAddGrid.Name = "btnAddGrid";
		System.Windows.Forms.Button button14 = this.btnAddGrid;
		size = new System.Drawing.Size(88, 33);
		button14.Size = size;
		this.btnAddGrid.TabIndex = 9;
		this.btnAddGrid.Text = "&Click to Confirm";
		this.btnAddGrid.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.txtAccCode);
		this.GroupBox2.Controls.Add(this.btnList);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.cmbDrCr);
		this.GroupBox2.Controls.Add(this.btnDeleteGrid);
		this.GroupBox2.Controls.Add(this.btnUpdateGrid);
		this.GroupBox2.Controls.Add(this.txtAmount);
		this.GroupBox2.Controls.Add(this.lblAccountName);
		this.GroupBox2.Controls.Add(this.btnAddGrid);
		this.GroupBox2.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(39, 88);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(537, 65);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		this.txtAccCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtAccCode;
		location = new System.Drawing.Point(12, 27);
		textBox19.Location = location;
		this.txtAccCode.Name = "txtAccCode";
		System.Windows.Forms.TextBox textBox20 = this.txtAccCode;
		size = new System.Drawing.Size(56, 22);
		textBox20.Size = size;
		this.txtAccCode.TabIndex = 5;
		this.btnList.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnList;
		location = new System.Drawing.Point(66, 26);
		button15.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button16 = this.btnList;
		size = new System.Drawing.Size(21, 24);
		button16.Size = size;
		this.btnList.TabIndex = 6;
		this.btnList.Text = "&V";
		this.btnList.UseVisualStyleBackColor = false;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label6;
		location = new System.Drawing.Point(361, 10);
		label35.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label36 = this.Label6;
		size = new System.Drawing.Size(53, 16);
		label36.Size = size;
		this.Label6.TabIndex = 76;
		this.Label6.Text = "Amount";
		this.cmbDrCr.DisplayMember = "1";
		this.cmbDrCr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDrCr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDrCr.FormattingEnabled = true;
		this.cmbDrCr.Items.AddRange(new object[2] { "Dr.", "Cr." });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbDrCr;
		location = new System.Drawing.Point(291, 29);
		comboBox3.Location = location;
		this.cmbDrCr.Name = "cmbDrCr";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbDrCr;
		size = new System.Drawing.Size(51, 24);
		comboBox4.Size = size;
		this.cmbDrCr.TabIndex = 7;
		this.cmbDrCr.ValueMember = "1";
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtAmount;
		location = new System.Drawing.Point(349, 30);
		textBox21.Location = location;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox22 = this.txtAmount;
		size = new System.Drawing.Size(78, 22);
		textBox22.Size = size;
		this.txtAmount.TabIndex = 8;
		this.txtAmount.Text = "0";
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblAccountName.AutoSize = true;
		this.lblAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.lblAccountName;
		location = new System.Drawing.Point(89, 31);
		label37.Location = location;
		this.lblAccountName.Name = "lblAccountName";
		System.Windows.Forms.Label label38 = this.lblAccountName;
		size = new System.Drawing.Size(148, 16);
		label38.Size = size;
		this.lblAccountName.TabIndex = 99;
		this.lblAccountName.Text = "<- Click For Account List";
		this.GroupBox1.Controls.Add(this.lblUpdateMsg);
		this.GroupBox1.Controls.Add(this.Panel3);
		this.GroupBox1.Controls.Add(this.Panel1);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(39, 96);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(537, 315);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Expenses Details";
		this.lblUpdateMsg.AutoSize = true;
		this.lblUpdateMsg.BackColor = System.Drawing.SystemColors.AppWorkspace;
		this.lblUpdateMsg.ForeColor = System.Drawing.Color.Gold;
		System.Windows.Forms.Label label39 = this.lblUpdateMsg;
		location = new System.Drawing.Point(130, 226);
		label39.Location = location;
		this.lblUpdateMsg.Name = "lblUpdateMsg";
		System.Windows.Forms.Label label40 = this.lblUpdateMsg;
		size = new System.Drawing.Size(257, 13);
		label40.Size = size;
		this.lblUpdateMsg.TabIndex = 105;
		this.lblUpdateMsg.Text = "Press F2 Key or Double Clik to Update or delete Row";
		this.Panel3.BackColor = System.Drawing.SystemColors.Control;
		this.Panel3.Controls.Add(this.btnCrTotal);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(427, 264);
		panel5.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel6 = this.Panel3;
		size = new System.Drawing.Size(104, 23);
		panel6.Size = size;
		this.Panel3.TabIndex = 104;
		this.btnCrTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnCrTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCrTotal.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button17 = this.btnCrTotal;
		location = new System.Drawing.Point(2, 1);
		button17.Location = location;
		this.btnCrTotal.Name = "btnCrTotal";
		System.Windows.Forms.Button button18 = this.btnCrTotal;
		size = new System.Drawing.Size(100, 22);
		button18.Size = size;
		this.btnCrTotal.TabIndex = 143;
		this.btnCrTotal.TabStop = false;
		this.btnCrTotal.Text = "0.00";
		this.btnCrTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnCrTotal.UseVisualStyleBackColor = true;
		this.btnNew.BackColor = System.Drawing.SystemColors.Control;
		this.btnNew.Controls.Add(this.btnDetail);
		this.btnNew.Controls.Add(this.btnPerson);
		this.btnNew.Controls.Add(this.cmbPerson);
		this.btnNew.Controls.Add(this.GroupBox6);
		this.btnNew.Controls.Add(this.GroupBox2);
		this.btnNew.Controls.Add(this.GrpVisible);
		this.btnNew.Controls.Add(this.btnSave);
		this.btnNew.Controls.Add(this.Label11);
		this.btnNew.Controls.Add(this.btnExit);
		this.btnNew.Controls.Add(this.Label10);
		this.btnNew.Controls.Add(this.cmbCashbank);
		this.btnNew.Controls.Add(this.Label9);
		this.btnNew.Controls.Add(this.lblAccCode);
		this.btnNew.Controls.Add(this.Label1);
		this.btnNew.Controls.Add(this.Label8);
		this.btnNew.Controls.Add(this.mtxtDate);
		this.btnNew.Controls.Add(this.Label7);
		this.btnNew.Controls.Add(this.txtPart2);
		this.btnNew.Controls.Add(this.lblcashbank);
		this.btnNew.Controls.Add(this.txtPart1);
		this.btnNew.Controls.Add(this.GroupBox1);
		this.btnNew.Controls.Add(this.txtChqNo);
		this.btnNew.Controls.Add(this.txtBillNo);
		this.btnNew.Controls.Add(this.txtChqDate);
		this.btnNew.Controls.Add(this.Button2);
		System.Windows.Forms.GroupBox groupBox5 = this.btnNew;
		location = new System.Drawing.Point(182, -7);
		groupBox5.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.GroupBox groupBox6 = this.btnNew;
		size = new System.Drawing.Size(624, 580);
		groupBox6.Size = size;
		this.btnNew.TabIndex = 102;
		this.btnNew.TabStop = false;
		this.btnDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.btnDetail;
		location = new System.Drawing.Point(548, 493);
		button19.Location = location;
		this.btnDetail.Name = "btnDetail";
		System.Windows.Forms.Button button20 = this.btnDetail;
		size = new System.Drawing.Size(72, 26);
		button20.Size = size;
		this.btnDetail.TabIndex = 18;
		this.btnDetail.Text = "Show Detail";
		this.btnDetail.UseVisualStyleBackColor = true;
		this.btnPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.btnPerson;
		location = new System.Drawing.Point(510, 493);
		button21.Location = location;
		this.btnPerson.Name = "btnPerson";
		System.Windows.Forms.Button button22 = this.btnPerson;
		size = new System.Drawing.Size(37, 26);
		button22.Size = size;
		this.btnPerson.TabIndex = 17;
		this.btnPerson.Text = "New";
		this.btnPerson.UseVisualStyleBackColor = true;
		this.cmbPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPerson.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbPerson;
		location = new System.Drawing.Point(137, 494);
		comboBox5.Location = location;
		this.cmbPerson.Name = "cmbPerson";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbPerson;
		size = new System.Drawing.Size(370, 24);
		comboBox6.Size = size;
		this.cmbPerson.TabIndex = 16;
		this.GroupBox6.Controls.Add(this.Label2);
		this.GroupBox6.Controls.Add(this.cmbSubTranType);
		this.GroupBox6.Controls.Add(this.txtSubNo);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(39, 10);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(342, 40);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label41 = this.Label2;
		location = new System.Drawing.Point(9, 15);
		label41.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label42 = this.Label2;
		size = new System.Drawing.Size(82, 16);
		label42.Size = size;
		this.Label2.TabIndex = 107;
		this.Label2.Text = "Voucher No.";
		this.cmbSubTranType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbSubTranType;
		location = new System.Drawing.Point(98, 12);
		comboBox7.Location = location;
		this.cmbSubTranType.Name = "cmbSubTranType";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbSubTranType;
		size = new System.Drawing.Size(75, 21);
		comboBox8.Size = size;
		this.cmbSubTranType.TabIndex = 1;
		this.txtSubNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtSubNo;
		location = new System.Drawing.Point(179, 13);
		textBox23.Location = location;
		this.txtSubNo.Name = "txtSubNo";
		System.Windows.Forms.TextBox textBox24 = this.txtSubNo;
		size = new System.Drawing.Size(143, 22);
		textBox24.Size = size;
		this.txtSubNo.TabIndex = 2;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.Button2;
		location = new System.Drawing.Point(388, 525);
		button23.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button24 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button24.Size = size;
		this.Button2.TabIndex = 102;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(-3, -9);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(207, 582);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 103;
		this.GroupBox4.TabStop = false;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.AppWorkspace;
		this.GroupBox5.Controls.Add(this.grpVouchercheck);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(803, -7);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(190, 580);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 104;
		this.GroupBox5.TabStop = false;
		this.grpVouchercheck.Controls.Add(this.chkAll);
		this.grpVouchercheck.Controls.Add(this.Label4);
		this.grpVouchercheck.Controls.Add(this.chkComSign);
		this.grpVouchercheck.Controls.Add(this.txtChkRem2);
		this.grpVouchercheck.Controls.Add(this.Label3);
		this.grpVouchercheck.Controls.Add(this.chkRecsign);
		this.grpVouchercheck.Controls.Add(this.chkSupport);
		this.grpVouchercheck.Controls.Add(this.txtChkRem1);
		this.grpVouchercheck.Controls.Add(this.chkMeetingapprov);
		this.grpVouchercheck.Controls.Add(this.chkExcesscashlimit);
		this.grpVouchercheck.Controls.Add(this.chkTDS);
		this.grpVouchercheck.Controls.Add(this.chkVoucher);
		System.Windows.Forms.GroupBox groupBox13 = this.grpVouchercheck;
		location = new System.Drawing.Point(2, 262);
		groupBox13.Location = location;
		this.grpVouchercheck.Name = "grpVouchercheck";
		System.Windows.Forms.GroupBox groupBox14 = this.grpVouchercheck;
		size = new System.Drawing.Size(188, 312);
		groupBox14.Size = size;
		this.grpVouchercheck.TabIndex = 106;
		this.grpVouchercheck.TabStop = false;
		this.grpVouchercheck.Text = "Voucher Check";
		this.chkAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkAll;
		location = new System.Drawing.Point(6, 19);
		checkBox.Location = location;
		this.chkAll.Name = "chkAll";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAll;
		size = new System.Drawing.Size(57, 17);
		checkBox2.Size = size;
		this.chkAll.TabIndex = 0;
		this.chkAll.Text = "Check";
		this.chkAll.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label43 = this.Label4;
		location = new System.Drawing.Point(4, 258);
		label43.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label44 = this.Label4;
		size = new System.Drawing.Size(101, 16);
		label44.Size = size;
		this.Label4.TabIndex = 105;
		this.Label4.Text = "Other Remark 2";
		this.chkComSign.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkComSign;
		location = new System.Drawing.Point(6, 42);
		checkBox3.Location = location;
		this.chkComSign.Name = "chkComSign";
		System.Windows.Forms.CheckBox checkBox4 = this.chkComSign;
		size = new System.Drawing.Size(116, 17);
		checkBox4.Size = size;
		this.chkComSign.TabIndex = 1;
		this.chkComSign.Text = "No Committee Sign";
		this.chkComSign.UseVisualStyleBackColor = true;
		this.txtChkRem2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtChkRem2;
		location = new System.Drawing.Point(6, 275);
		textBox25.Location = location;
		this.txtChkRem2.MaxLength = 80;
		this.txtChkRem2.Name = "txtChkRem2";
		System.Windows.Forms.TextBox textBox26 = this.txtChkRem2;
		size = new System.Drawing.Size(173, 22);
		textBox26.Size = size;
		this.txtChkRem2.TabIndex = 104;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label3;
		location = new System.Drawing.Point(3, 201);
		label45.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label46 = this.Label3;
		size = new System.Drawing.Size(101, 16);
		label46.Size = size;
		this.Label3.TabIndex = 103;
		this.Label3.Text = "Other Remark 1";
		this.chkRecsign.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkRecsign;
		location = new System.Drawing.Point(6, 65);
		checkBox5.Location = location;
		this.chkRecsign.Name = "chkRecsign";
		System.Windows.Forms.CheckBox checkBox6 = this.chkRecsign;
		size = new System.Drawing.Size(110, 17);
		checkBox6.Size = size;
		this.chkRecsign.TabIndex = 2;
		this.chkRecsign.Text = "No Receiver Sign";
		this.chkRecsign.UseVisualStyleBackColor = true;
		this.chkSupport.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkSupport;
		location = new System.Drawing.Point(6, 88);
		checkBox7.Location = location;
		this.chkSupport.Name = "chkSupport";
		System.Windows.Forms.CheckBox checkBox8 = this.chkSupport;
		size = new System.Drawing.Size(94, 17);
		checkBox8.Size = size;
		this.chkSupport.TabIndex = 3;
		this.chkSupport.Text = "No Supporting";
		this.chkSupport.UseVisualStyleBackColor = true;
		this.txtChkRem1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox27 = this.txtChkRem1;
		location = new System.Drawing.Point(6, 219);
		textBox27.Location = location;
		this.txtChkRem1.MaxLength = 80;
		this.txtChkRem1.Name = "txtChkRem1";
		System.Windows.Forms.TextBox textBox28 = this.txtChkRem1;
		size = new System.Drawing.Size(173, 22);
		textBox28.Size = size;
		this.txtChkRem1.TabIndex = 103;
		this.chkMeetingapprov.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkMeetingapprov;
		location = new System.Drawing.Point(6, 108);
		checkBox9.Location = location;
		this.chkMeetingapprov.Name = "chkMeetingapprov";
		System.Windows.Forms.CheckBox checkBox10 = this.chkMeetingapprov;
		size = new System.Drawing.Size(118, 17);
		checkBox10.Size = size;
		this.chkMeetingapprov.TabIndex = 4;
		this.chkMeetingapprov.Text = "No Meeting Approv";
		this.chkMeetingapprov.UseVisualStyleBackColor = true;
		this.chkExcesscashlimit.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkExcesscashlimit;
		location = new System.Drawing.Point(6, 173);
		checkBox11.Location = location;
		this.chkExcesscashlimit.Name = "chkExcesscashlimit";
		System.Windows.Forms.CheckBox checkBox12 = this.chkExcesscashlimit;
		size = new System.Drawing.Size(111, 17);
		checkBox12.Size = size;
		this.chkExcesscashlimit.TabIndex = 8;
		this.chkExcesscashlimit.Text = "Excess Cash Limit";
		this.chkExcesscashlimit.UseVisualStyleBackColor = true;
		this.chkTDS.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkTDS;
		location = new System.Drawing.Point(6, 128);
		checkBox13.Location = location;
		this.chkTDS.Name = "chkTDS";
		System.Windows.Forms.CheckBox checkBox14 = this.chkTDS;
		size = new System.Drawing.Size(115, 17);
		checkBox14.Size = size;
		this.chkTDS.TabIndex = 5;
		this.chkTDS.Text = "No TDS Deducted";
		this.chkTDS.UseVisualStyleBackColor = true;
		this.chkVoucher.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkVoucher;
		location = new System.Drawing.Point(6, 151);
		checkBox15.Location = location;
		this.chkVoucher.Name = "chkVoucher";
		System.Windows.Forms.CheckBox checkBox16 = this.chkVoucher;
		size = new System.Drawing.Size(83, 17);
		checkBox16.Size = size;
		this.chkVoucher.TabIndex = 7;
		this.chkVoucher.Text = "No Voucher";
		this.chkVoucher.UseVisualStyleBackColor = true;
		this.DataGridViewTextBoxColumn1.HeaderText = "Id";
		this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this.DataGridViewTextBoxColumn1.Visible = false;
		this.DataGridViewTextBoxColumn1.Width = 10;
		this.DataGridViewTextBoxColumn2.HeaderText = "Account Name";
		this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this.DataGridViewTextBoxColumn2.Width = 350;
		this.DataGridViewTextBoxColumn3.HeaderText = "Debit";
		this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this.DataGridViewTextBoxColumn4.HeaderText = "Credit";
		this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this.DataGridViewTextBoxColumn5.HeaderText = "Column5";
		this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this.DataGridViewTextBoxColumn5.Visible = false;
		this.DataGridViewTextBoxColumn6.HeaderText = "Column6";
		this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this.DataGridViewTextBoxColumn6.Visible = false;
		this.DataGridViewTextBoxColumn7.HeaderText = "Column7";
		this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this.DataGridViewTextBoxColumn7.Visible = false;
		this.DataGridViewTextBoxColumn8.HeaderText = "Column8";
		this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this.DataGridViewTextBoxColumn8.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		size = new System.Drawing.Size(994, 572);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.btnNew);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPaymentDetails";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmPaymentDetails";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.GrpVisible.ResumeLayout(false);
		this.GrpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView12).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.btnNew.ResumeLayout(false);
		this.btnNew.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.grpVouchercheck.ResumeLayout(false);
		this.grpVouchercheck.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmPaymentDetails_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmPaymentDetails_Load(object sender, EventArgs e)
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", useUserOverride: false);
		if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
		{
			cmbDrCr.Text = "Dr.";
		}
		if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
		{
			cmbDrCr.Text = "Cr.";
		}
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTranType WHERE (SocTranType.Main_Abr= '" + lblType.Text + "' ) order by Sub_Abr asc", selectConnection);
		DataTable dataTable = new DataTable("SocTranType");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView5.DataSource = dataTable;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.Rows[0].Selected = true;
		cmbSubTranType.DataSource = dataTable;
		cmbSubTranType.DisplayMember = "Sub_Abr";
		cmbSubTranType.ValueMember = "ID";
		if (DataGridView5.RowCount == 1)
		{
			cmbSubTranType.Enabled = false;
		}
		else
		{
			cmbSubTranType.Enabled = true;
		}
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblType.Text + "' and SubTranType='" + cmbSubTranType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		if (DataGridView6.RowCount > 0)
		{
			txtSubNo.Text = Conversions.ToString((from DataGridViewRow T in DataGridView6.Rows
				select Conversions.ToInteger(T.Cells["SubTranNo"].Value)).Max());
		}
		else
		{
			txtSubNo.Text = Conversions.ToString(0);
		}
		GetFillCashCmb();
		GetFillNonCashCmb();
		GetFillPerson();
		FrmIntilize();
		VNChqNo = "";
		VNChqDate = "";
		VNBillNo = "";
		VNPart1 = "";
		VNPart2 = "";
		VNPerson = "";
	}

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.Rows[0].Selected = true;
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId<>" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillNonCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId<>" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillPerson()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT VendorDetail.ID, VendorDetail.SrNo, VendorDetail.VendorName, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM VendorDetail ORDER BY VendorDetail.VendorName", oleDbConnection);
		DataTable dataTable = new DataTable("VendorDetail");
		oleDbDataAdapter.Fill(dataTable);
		cmbPerson.DataSource = dataTable;
		cmbPerson.DisplayMember = "VendorName";
		cmbPerson.ValueMember = "VendorName";
		DataGridView10.DataSource = dataTable;
		DataGridView10.ReadOnly = true;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex > -1)
		{
			btnAddGrid.Visible = false;
			btnDeleteGrid.Visible = true;
			btnUpdateGrid.Visible = true;
			txtCashBank.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
			lblAccountName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblSubGroupId.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
			lblGroupId.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
			lblMainGroupId.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
			lblAccCode.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			txtAccCode.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[3].Value, (object)0, false))
			{
				cmbDrCr.SelectedItem = "Dr.";
				txtAmount.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
			}
			else
			{
				cmbDrCr.SelectedItem = "Cr.";
				txtAmount.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
			}
			DataGridView1.Enabled = false;
		}
	}

	private void btnAddGrid_Click(object sender, EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		string text = "N";
		checked
		{
			if (Operators.CompareString(lblAccountName.Text, "<- Click For Account List", false) == 0)
			{
				Interaction.MsgBox((object)"Select account First", (MsgBoxStyle)0, (object)null);
				btnList.Focus();
			}
			else if (!Versioned.IsNumeric((object)txtAmount.Text) & (Operators.CompareString(txtAmount.Text, "", false) != 0))
			{
				Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
				txtAmount.Focus();
			}
			else if (Conversion.Val(txtAmount.Text) > 0.0)
			{
				DataGridView1.Rows.Add();
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[7].Value = txtCashBank.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = lblAccountName.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].Value = lblSubGroupId.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].Value = lblGroupId.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[6].Value = lblMainGroupId.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = lblAccCode.Text;
				if (Operators.CompareString(cmbDrCr.GetItemText(RuntimeHelpers.GetObjectValue(cmbDrCr.SelectedItem)), "Dr.", false) == 0)
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = Conversion.Val(txtAmount.Text);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val("0");
					btnDrTotal.Text = (Conversion.Val(btnDrTotal.Text) + Conversion.Val(txtAmount.Text)).ToString("0.00");
				}
				else
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = Conversion.Val("0");
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val(txtAmount.Text);
					btnCrTotal.Text = (Conversion.Val(btnCrTotal.Text) + Conversion.Val(txtAmount.Text)).ToString("0.00");
				}
				if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
				{
					btnTotal.Text = (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
				{
					btnTotal.Text = (Conversion.Val(btnCrTotal.Text) - Conversion.Val(btnDrTotal.Text)).ToString("0.00");
				}
				txtAmount.Text = Conversions.ToString(0);
				if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
				{
					cmbDrCr.Text = "Dr.";
				}
				if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
				{
					cmbDrCr.Text = "Cr.";
				}
				txtCashBank.Text = Conversions.ToString(0);
				lblSubGroupId.Text = Conversions.ToString(0);
				lblGroupId.Text = Conversions.ToString(0);
				lblMainGroupId.Text = Conversions.ToString(0);
				lblAccountName.Text = "<- Click For Account List";
				lblAccCode.Text = "";
				txtAccCode.Text = "";
				txtChqNo.Focus();
			}
		}
	}

	private void btnDeleteGrid_Click(object sender, EventArgs e)
	{
		if (DataGridView1.RowCount > -1)
		{
			btnDrTotal.Text = (Conversion.Val(btnDrTotal.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.CurrentRow.Cells[2].Value))).ToString("0.00");
			btnCrTotal.Text = (Conversion.Val(btnCrTotal.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.CurrentRow.Cells[3].Value))).ToString("0.00");
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				btnTotal.Text = (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text)).ToString("0.00");
			}
			if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
			{
				btnTotal.Text = (Conversion.Val(btnCrTotal.Text) - Conversion.Val(btnDrTotal.Text)).ToString("0.00");
			}
			DataGridView1.Rows.Remove(DataGridView1.CurrentRow);
			txtAmount.Text = Conversions.ToString(0);
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				cmbDrCr.Text = "Dr.";
			}
			if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
			{
				cmbDrCr.Text = "Cr.";
			}
			txtCashBank.Text = Conversions.ToString(0);
			lblSubGroupId.Text = Conversions.ToString(0);
			lblGroupId.Text = Conversions.ToString(0);
			lblMainGroupId.Text = Conversions.ToString(0);
			lblAccountName.Text = "<- Click For Account List";
			txtAccCode.Text = "";
			lblAccCode.Text = "";
			btnAddGrid.Visible = true;
			btnDeleteGrid.Visible = false;
			btnUpdateGrid.Visible = false;
			DataGridView1.Enabled = true;
			txtChqNo.Focus();
		}
	}

	private void btnUpdateGrid_Click(object sender, EventArgs e)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		string text = "N";
		if (!Versioned.IsNumeric((object)txtAmount.Text) & (Operators.CompareString(txtAmount.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtAmount.Focus();
		}
		else if (((0 - ((DataGridView1.RowCount > -1) ? 1 : 0)) & checked((long)Math.Round(Conversion.Val((object)(Conversions.ToDouble(txtAmount.Text) > 0.0))))) != 0)
		{
			DataGridView1.CurrentRow.Cells[7].Value = txtCashBank.Text;
			DataGridView1.CurrentRow.Cells[1].Value = lblAccountName.Text;
			DataGridView1.CurrentRow.Cells[4].Value = lblSubGroupId.Text;
			DataGridView1.CurrentRow.Cells[5].Value = lblGroupId.Text;
			DataGridView1.CurrentRow.Cells[6].Value = lblMainGroupId.Text;
			DataGridView1.CurrentRow.Cells[0].Value = lblAccCode.Text;
			btnDrTotal.Text = Conversion.Val((object)(Conversion.Val(btnDrTotal.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.CurrentRow.Cells[2].Value)))).ToString("0.00");
			btnCrTotal.Text = Conversion.Val((object)(Conversion.Val(btnCrTotal.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.CurrentRow.Cells[3].Value)))).ToString("0.00");
			if (Operators.CompareString(cmbDrCr.GetItemText(RuntimeHelpers.GetObjectValue(cmbDrCr.SelectedItem)), "Dr.", false) == 0)
			{
				DataGridView1.CurrentRow.Cells[2].Value = Conversion.Val(txtAmount.Text);
				DataGridView1.CurrentRow.Cells[3].Value = Conversion.Val("0");
				btnDrTotal.Text = Conversion.Val((object)(Conversion.Val(btnDrTotal.Text) + Conversion.Val(txtAmount.Text))).ToString("0.00");
			}
			else
			{
				DataGridView1.CurrentRow.Cells[2].Value = Conversion.Val("0");
				DataGridView1.CurrentRow.Cells[3].Value = Conversion.Val(txtAmount.Text);
				btnCrTotal.Text = Conversion.Val((object)(Conversion.Val(btnCrTotal.Text) + Conversion.Val(txtAmount.Text))).ToString("0.00");
			}
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				btnTotal.Text = (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text)).ToString("0.00");
			}
			if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
			{
				btnTotal.Text = (Conversion.Val(btnCrTotal.Text) - Conversion.Val(btnDrTotal.Text)).ToString("0.00");
			}
			txtAmount.Text = Conversions.ToString(0);
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
			{
				cmbDrCr.Text = "Dr.";
			}
			if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
			{
				cmbDrCr.Text = "Cr.";
			}
			txtCashBank.Text = Conversions.ToString(0);
			lblSubGroupId.Text = Conversions.ToString(0);
			lblGroupId.Text = Conversions.ToString(0);
			lblMainGroupId.Text = Conversions.ToString(0);
			lblAccountName.Text = "<- Click For Account List";
			lblAccCode.Text = "";
			txtAccCode.Text = "";
			btnAddGrid.Visible = true;
			btnDeleteGrid.Visible = false;
			btnUpdateGrid.Visible = false;
			DataGridView1.Enabled = true;
			txtChqNo.Focus();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		checked
		{
			if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
			{
				int num = 0;
				int num2 = DataGridView5.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.CompareString(cmbSubTranType.Text.Trim(), DataGridView5.Rows[num3].Cells[3].Value.ToString().Trim(), false) == 0)
					{
						num = 1;
					}
					num3++;
				}
				if (num == 0)
				{
					Interaction.MsgBox((object)"Voucher Type Not Match! Try again.", (MsgBoxStyle)0, (object)null);
					cmbSubTranType.Focus();
				}
				if (!Versioned.IsNumeric((object)txtSubNo.Text) | (Conversion.Val(txtSubNo.Text) == 0.0))
				{
					Interaction.MsgBox((object)"Voucher No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtSubNo.Focus();
					return;
				}
				if (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text) == 0.0)
				{
					Interaction.MsgBox((object)"Net Amount should not be Zero", (MsgBoxStyle)0, (object)null);
					txtAmount.Focus();
					return;
				}
				if ((Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text) <= 0.0) & (Operators.CompareString(lblType.Text, "Pymt", false) == 0))
				{
					Interaction.MsgBox((object)"Net Amount should be positive ", (MsgBoxStyle)0, (object)null);
					txtAmount.Focus();
					return;
				}
				if ((Conversion.Val(btnCrTotal.Text) - Conversion.Val(btnDrTotal.Text) <= 0.0) & (Operators.CompareString(lblType.Text, "Rcpt", false) == 0))
				{
					Interaction.MsgBox((object)"Net Amount should be positive ", (MsgBoxStyle)0, (object)null);
					txtAmount.Focus();
					return;
				}
				int num8 = default(int);
				if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
				{
					int num6 = MyProject.Forms.frmPayment.DataGridView1.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num7 = num3;
						int num5 = num6;
						if (num7 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual((object)Conversion.Val(txtSubNo.Text), MyProject.Forms.frmPayment.DataGridView1.Rows[num3].Cells[28].Value, false), Operators.CompareObjectEqual((object)cmbSubTranType.Text, MyProject.Forms.frmPayment.DataGridView1.Rows[num3].Cells[27].Value, false)), Operators.CompareObjectEqual((object)lblType.Text, MyProject.Forms.frmPayment.DataGridView1.Rows[num3].Cells[6].Value, false))))
						{
							num8++;
						}
						num3++;
					}
					if (num8 >= 1)
					{
						Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
						txtSubNo.Focus();
						return;
					}
				}
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					int num9 = MyProject.Forms.frmPayment.DataGridView1.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num10 = num3;
						int num5 = num9;
						if (num10 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual((object)Conversion.Val(txtSubNo.Text), MyProject.Forms.frmPayment.DataGridView1.Rows[num3].Cells[28].Value, false), Operators.CompareObjectEqual((object)cmbSubTranType.Text, MyProject.Forms.frmPayment.DataGridView1.Rows[num3].Cells[27].Value, false)), Operators.CompareObjectNotEqual((object)Conversion.Val(lblTranId.Text), MyProject.Forms.frmPayment.DataGridView1.Rows[num3].Cells[0].Value, false))))
						{
							num8++;
						}
						num3++;
					}
					if (num8 >= 1)
					{
						Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
						txtSubNo.Focus();
						return;
					}
				}
				if (Operators.CompareString(mtxtDate.Text.ToString(), "  /  /", false) == 0)
				{
					Interaction.MsgBox((object)"Blank Date", (MsgBoxStyle)0, (object)null);
					mtxtDate.Focus();
					return;
				}
				mtxtDate.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDate.Text);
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
				int num11 = 0;
				if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
				{
					num11 = 1;
				}
				if (Operators.CompareString(lblType.Text, "Ctra", false) == 0)
				{
					num11 = 3;
				}
				if (Operators.CompareString(lblType.Text, "Pymt", false) == 0)
				{
					num11 = 4;
				}
				if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = "Delete From SocCashBook where Tran_Type ='" + lblType.Text.Trim() + "' AND SubTranType ='" + lblSubTranType.Text.Trim() + "' AND SubTranNo =" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				if ((Operators.CompareString(btnSave.Text, "&Save", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					string text = "";
					text = cmbPerson.Text.Trim();
					txtChqNo.Text = txtChqNo.Text.ToString().Replace("'", "''");
					txtChqDate.Text = txtChqDate.Text.ToString().Replace("'", "''");
					txtBillNo.Text = txtBillNo.Text.ToString().Replace("'", "''");
					text = text.ToString().Replace("'", "''");
					txtPart1.Text = txtPart1.Text.ToString().Replace("'", "''");
					txtPart2.Text = txtPart2.Text.ToString().Replace("'", "''");
					txtPart3.Text = txtPart3.Text.ToString().Replace("'", "''");
					DataGridView2.CurrentRow.Cells[3].Value = DataGridView2.CurrentRow.Cells[3].Value.ToString().Replace("'", "''");
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText2 = ((Operators.CompareString(mtxtClearDate.Text.ToString(), "  /  /", false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, SocTranbcr, SubTranType, SubTranNo, MainAccount) values (1,'", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), DataGridView2.CurrentRow.Cells[18].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[19].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[20].Value), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(0.0 - (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text)), 2)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)text.ToString().Trim()), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text), 2)), (object)"','"), (object)""), (object)mtxtClearDate.Text), (object)"','"), (object)""), (object)cmbSubTranType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)"Y')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, SubTranType, SubTranNo, MainAccount) values (1,'", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), DataGridView2.CurrentRow.Cells[18].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[19].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[20].Value), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(0.0 - (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text)), 2)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)text.ToString().Trim()), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text), 2)), (object)"','"), (object)""), (object)cmbSubTranType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)"Y')")));
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal - " + Conversions.ToString(Conversion.Val(btnDrTotal.Text.Trim()) - Conversion.Val(btnCrTotal.Text.Trim())), ", Tr_Db = Tr_Db + "), Conversions.ToString(Conversion.Val(btnCrTotal.Text.Trim()))), ", Tr_Cr = Tr_Cr + "), Conversions.ToString(Conversion.Val(btnDrTotal.Text.Trim()))), " where SocAccountMainId ="), DataGridView2.CurrentRow.Cells[1].Value), (object)""));
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection2.Close();
					int num12 = 1;
					int num13 = 1;
					string text2 = txtChqDate.Text.Trim();
					string text3 = txtPart1.Text.Trim();
					string text4 = text.ToString().Trim();
					if (Operators.CompareString(txtBillNo.Text.Trim(), "", false) != 0)
					{
						text2 = Strings.Trim(text2 + " Bill No." + txtBillNo.Text.Trim());
					}
					if (Operators.CompareString(txtPart2.Text.Trim(), "", false) != 0)
					{
						text3 = Strings.Trim(text3 + " " + txtPart2.Text.Trim());
					}
					int num14 = DataGridView1.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num15 = num3;
						int num5 = num14;
						if (num15 > num5)
						{
							break;
						}
						if (Operators.CompareString(mtxtClearDateN.Text.ToString(), "  /  /", false) == 0)
						{
							DataGridView1.Rows[num3].Cells[1].Value = DataGridView1.Rows[num3].Cells[1].Value.ToString().Replace("'", "''");
							cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, SubTranType, SubTranNo, MainAccount ) values (1,'", DataGridView1.Rows[num3].Cells[7].Value), (object)" ','"), (object)""), DataGridView1.Rows[num3].Cells[4].Value), (object)"','"), (object)""), DataGridView1.Rows[num3].Cells[5].Value), (object)"','"), (object)""), DataGridView1.Rows[num3].Cells[6].Value), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), Operators.SubtractObject(DataGridView1.Rows[num3].Cells[2].Value, DataGridView1.Rows[num3].Cells[3].Value)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)text.ToString().Trim()), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), (object)DataGridView1.Rows[num3].Cells[1].Value.ToString()), (object)"','"), (object)""), Operators.SubtractObject(DataGridView1.Rows[num3].Cells[3].Value, DataGridView1.Rows[num3].Cells[2].Value)), (object)"','"), (object)""), (object)cmbSubTranType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)"N')"));
						}
						else
						{
							DataGridView1.Rows[num3].Cells[1].Value = DataGridView1.Rows[num3].Cells[1].Value.ToString().Replace("'", "''");
							cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, SocTranbcr, SubTranType, SubTranNo, MainAccount ) values (1,'", DataGridView1.Rows[num3].Cells[7].Value), (object)" ','"), (object)""), DataGridView1.Rows[num3].Cells[4].Value), (object)"','"), (object)""), DataGridView1.Rows[num3].Cells[5].Value), (object)"','"), (object)""), DataGridView1.Rows[num3].Cells[6].Value), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), Operators.SubtractObject(DataGridView1.Rows[num3].Cells[2].Value, DataGridView1.Rows[num3].Cells[3].Value)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)text.ToString().Trim()), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), (object)DataGridView1.Rows[num3].Cells[1].Value.ToString()), (object)"','"), (object)""), Operators.SubtractObject(DataGridView1.Rows[num3].Cells[3].Value, DataGridView1.Rows[num3].Cells[2].Value)), (object)"','"), (object)""), (object)mtxtClearDateN.Text), (object)"','"), (object)""), (object)cmbSubTranType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)"N')"));
						}
						OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection2.Close();
						if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
						{
							cmdText2 = "update SocDescRep set ChqNo = '" + txtChqNo.Text + "',ChqDt = '" + txtChqDate.Text + "',BankName = '" + txtBillNo.Text + "',PartyName = '" + text.ToString().Trim() + "',AccPart = '" + txtPart1.Text + "',AccPart1 = '" + txtPart2.Text + "',AccPart2 = '" + txtPart3.Text + "' where AccId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[7].Value))) + "";
							OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand5.ExecuteNonQuery();
							oleDbConnection2.Close();
						}
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccount set Cl_Bal = Cl_Bal + ", Operators.SubtractObject(DataGridView1.Rows[num3].Cells[2].Value, DataGridView1.Rows[num3].Cells[3].Value)), (object)", Tr_Db = Tr_Db + "), DataGridView1.Rows[num3].Cells[2].Value), (object)", Tr_Cr = Tr_Cr + "), DataGridView1.Rows[num3].Cells[3].Value), (object)" where SocAccountMainId ="), DataGridView1.Rows[num3].Cells[7].Value), (object)""));
						OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand6.ExecuteNonQuery();
						oleDbConnection2.Close();
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3, SubTranType, SubTranNo) values ('", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num11)), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num12)), (object)"','"), (object)"N','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), (object)DataGridView1.Rows[num3].Cells[0].Value.ToString()), (object)"','"), (object)""), (object)DataGridView1.Rows[num3].Cells[1].Value.ToString()), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[3].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[2].Value)), 2)), (object)"','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)""), (object)text4), (object)"','"), (object)""), (object)cmbSubTranType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"')"));
						oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection2.Close();
						num12++;
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3, SubTranType, SubTranNo) values ('", DataGridView1.Rows[num3].Cells[7].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num11)), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num13)), (object)"','"), (object)"N','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[2].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[2].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num3].Cells[3].Value)), 2)), (object)"','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)""), (object)text4), (object)"','"), (object)""), (object)cmbSubTranType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtSubNo.Text)), (object)"')"));
						oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand4.ExecuteNonQuery();
						oleDbConnection2.Close();
						num13++;
						num3++;
					}
					num12++;
					VNChqNo = txtChqNo.Text;
					VNChqDate = txtChqDate.Text;
					VNBillNo = txtBillNo.Text;
					VNPart1 = txtPart1.Text;
					VNPart2 = txtPart2.Text;
					VNPerson = cmbPerson.Text;
					if (Operators.CompareString(lblType.Text, "Pymt", false) == 0)
					{
						if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
						{
							txtChkRem1.Text = txtChkRem1.Text.ToString().Replace("'", "''");
							txtChkRem2.Text = txtChkRem2.Text.ToString().Replace("'", "''");
							cmdText2 = "Insert Into SocAuditLog (TranType, TranSubType, TranNo, TranDate, TranAmount, AllOk, NoCommitteeSign, NoReceiverSign, NoSupporting, NoMeetingApprov, NoTDS, NoVoucher, ExcessCash, AuditRem, AuditRem1) values ('Pymt','" + cmbSubTranType.Text + "','" + Conversions.ToString(Conversion.Val(txtSubNo.Text)) + "','" + mtxtDate.Text + "','" + Conversions.ToString(Math.Round(Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text), 2)) + "'," + Conversions.ToString(chkAll.Checked) + "," + Conversions.ToString(chkComSign.Checked) + "," + Conversions.ToString(chkRecsign.Checked) + "," + Conversions.ToString(chkSupport.Checked) + "," + Conversions.ToString(chkMeetingapprov.Checked) + "," + Conversions.ToString(chkTDS.Checked) + "," + Conversions.ToString(chkVoucher.Checked) + "," + Conversions.ToString(chkExcesscashlimit.Checked) + ",'" + txtChkRem1.Text + "','" + txtChkRem2.Text + "')";
							oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection2.Close();
						}
						if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
						{
							txtChkRem1.Text = txtChkRem1.Text.ToString().Replace("'", "''");
							txtChkRem2.Text = txtChkRem2.Text.ToString().Replace("'", "''");
							cmdText2 = "update SocAuditLog set TranSubType = '" + cmbSubTranType.Text + "',TranNo = " + Conversions.ToString(Conversion.Val(txtSubNo.Text)) + ",AllOk = " + Conversions.ToString(chkAll.Checked) + ",NoCommitteeSign = " + Conversions.ToString(chkComSign.Checked) + ",NoReceiverSign = " + Conversions.ToString(chkRecsign.Checked) + ",NoSupporting = " + Conversions.ToString(chkSupport.Checked) + ",NoMeetingApprov = " + Conversions.ToString(chkMeetingapprov.Checked) + ",NoTDS = " + Conversions.ToString(chkTDS.Checked) + ",NoVoucher = " + Conversions.ToString(chkVoucher.Checked) + ",ExcessCash = " + Conversions.ToString(chkExcesscashlimit.Checked) + ",AuditRem = '" + txtChkRem1.Text.Trim() + "',AuditRem1 = '" + txtChkRem2.Text.Trim() + "' where ID =" + Conversions.ToString(Conversion.Val(lblAuditId.Text.Trim())) + "";
							oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection2.Close();
						}
					}
				}
				if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					int num16 = DataGridView4.RowCount - 1;
					num3 = 0;
					while (true)
					{
						int num17 = num3;
						int num5 = num16;
						if (num17 > num5)
						{
							break;
						}
						string cmdText3;
						if (Operators.ConditionalCompareObjectGreater(DataGridView4.Rows[num3].Cells[14].Value, (object)0, false))
						{
							Type typeFromHandle = typeof(Math);
							object[] array = new object[2];
							object[] array2 = array;
							DataGridViewCell dataGridViewCell = DataGridView4.Rows[num3].Cells[14];
							array2[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
							array[1] = 2;
							object[] array3 = array;
							object[] array4 = array3;
							bool[] array5 = new bool[2] { true, false };
							object obj = NewLateBinding.LateGet((object)null, typeFromHandle, "Round", array4, (string[])null, (Type[])null, array5);
							if (array5[0])
							{
								dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array3[0]);
							}
							object obj2 = Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccount set Cl_Bal = Cl_Bal - ", obj), (object)", Tr_Db = Tr_Db - ");
							Type typeFromHandle2 = typeof(Math);
							object[] array6 = new object[2];
							object[] array7 = array6;
							DataGridViewCell dataGridViewCell2 = DataGridView4.Rows[num3].Cells[14];
							array7[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
							array6[1] = 2;
							object[] array8 = array6;
							object[] array9 = array8;
							bool[] array10 = new bool[2] { true, false };
							object obj3 = NewLateBinding.LateGet((object)null, typeFromHandle2, "Round", array9, (string[])null, (Type[])null, array10);
							if (array10[0])
							{
								dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array8[0]);
							}
							cmdText3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(obj2, obj3), (object)" where SocAccountMainId ="), DataGridView4.Rows[num3].Cells[3].Value), (object)""));
						}
						else
						{
							Type typeFromHandle3 = typeof(Math);
							object[] array8 = new object[2];
							object[] array11 = array8;
							DataGridViewCell dataGridViewCell2 = DataGridView4.Rows[num3].Cells[14];
							array11[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
							array8[1] = 2;
							object[] array6 = array8;
							object[] array12 = array6;
							bool[] array10 = new bool[2] { true, false };
							object obj4 = NewLateBinding.LateGet((object)null, typeFromHandle3, "Round", array12, (string[])null, (Type[])null, array10);
							if (array10[0])
							{
								dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array6[0]);
							}
							object obj5 = Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccount set Cl_Bal = Cl_Bal - ", obj4), (object)", Tr_Cr = Tr_Cr + ");
							Type typeFromHandle4 = typeof(Math);
							object[] array3 = new object[2];
							object[] array13 = array3;
							DataGridViewCell dataGridViewCell = DataGridView4.Rows[num3].Cells[14];
							array13[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
							array3[1] = 2;
							object[] array = array3;
							object[] array14 = array;
							bool[] array5 = new bool[2] { true, false };
							object obj6 = NewLateBinding.LateGet((object)null, typeFromHandle4, "Round", array14, (string[])null, (Type[])null, array5);
							if (array5[0])
							{
								dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array[0]);
							}
							cmdText3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(obj5, obj6), (object)" where SocAccountMainId ="), DataGridView4.Rows[num3].Cells[3].Value), (object)""));
						}
						OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand7.ExecuteNonQuery();
						oleDbConnection3.Close();
						cmdText3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocTran where SocTranId =", DataGridView4.Rows[num3].Cells[1].Value), (object)""));
						OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand8.ExecuteNonQuery();
						oleDbConnection3.Close();
						num3++;
					}
					string cmdText4 = default(string);
					if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
					{
						cmdText4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[13].Value)), 2)), ", Tr_Cr = Tr_Cr - "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[13].Value)), 2))), " where SocAccountMainId ="), MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[2].Value), (object)""));
					}
					if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
					{
						cmdText4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[13].Value)), 2)), ", Tr_Db = Tr_Db + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[13].Value)), 2))), " where SocAccountMainId ="), MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[2].Value), (object)""));
					}
					OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText4, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand9.ExecuteNonQuery();
					oleDbConnection3.Close();
					cmdText4 = "Delete From SocTran where SocTranId =" + Conversions.ToString(Conversion.Val(lblTranId.Text.Trim())) + "";
					OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText4, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand10.ExecuteNonQuery();
					oleDbConnection3.Close();
					if (Operators.CompareString(lblType.Text, "Pymt", false) == 0 && Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
					{
						cmdText4 = "Delete From SocAuditLog where ID =" + Conversions.ToString(Conversion.Val(lblAuditId.Text.Trim())) + "";
						oleDbCommand10 = new OleDbCommand(cmdText4, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand10.ExecuteNonQuery();
						oleDbConnection3.Close();
					}
				}
			}
			if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
			{
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				MyProject.Forms.frmPayment.GetFillGrid();
				FrmIntilize();
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0))
		{
			MyProject.Forms.frmAccount.lblAccountType.Text = "All";
		}
		if (Operators.CompareString(lblType.Text, "Ctra", false) == 0)
		{
			MyProject.Forms.frmAccount.lblAccountType.Text = "Cash";
		}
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
			lblAccountName.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
			lblSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[6].Value);
			lblGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[7].Value);
			lblMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[8].Value);
			lblAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			txtAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
			cmbDrCr.Focus();
		}
		MyProject.Forms.frmAccount.Visible = false;
		MyProject.Forms.frmAccount.Close();
		GetFillNonCashCmb();
		Constant.SearchStat = false;
		Constant.SearchStr = "";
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

	public DataSet FrmIntilize()
	{
		GrpVisible.Visible = false;
		lblUpdateMsg.Visible = false;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.RowCount = 0;
		if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
		{
			lblcashbank.Text = "Cash / Bank (Cr.)";
		}
		if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
		{
			lblcashbank.Text = "Cash / Bank (Dr.)";
		}
		if (Operators.CompareString(lblType.Text, "Pymt", false) == 0)
		{
			grpVouchercheck.Visible = true;
			chkAll.Checked = false;
		}
		else
		{
			grpVouchercheck.Visible = false;
		}
		DataGridView1.Columns[2].DefaultCellStyle.Format = "N2";
		DataGridView1.Columns[2].ValueType = typeof(double);
		DataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView1.Columns[3].DefaultCellStyle.Format = "N2";
		DataGridView1.Columns[3].ValueType = typeof(double);
		DataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		DataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
		DataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
		DataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
		DataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
		checked
		{
			if (Operators.CompareString(btnSave.Text, "&Save", false) != 0)
			{
				lblTranId.Text = Conversions.ToString(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[0].Value);
				txtNo.Text = Conversions.ToString(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[28].Value);
				cmbSubTranType.Text = Conversions.ToString(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[27].Value);
				lblSubTranType.Text = Conversions.ToString(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[27].Value);
				txtSubNo.Text = Conversions.ToString(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[28].Value);
				mtxtDate.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[8].Value.ToString();
				cmbCashbank.SelectedValue = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[2].Value);
				txtChqNo.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[16].Value.ToString();
				txtChqDate.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[17].Value.ToString();
				txtBillNo.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[18].Value.ToString();
				cmbPerson.SelectedValue = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[19].Value.ToString();
				txtPart1.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[20].Value.ToString();
				txtPart2.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[21].Value.ToString();
				txtPart3.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[22].Value.ToString();
				mtxtClearDate.Text = MyProject.Forms.frmPayment.DataGridView1.CurrentRow.Cells[15].Value.ToString();
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.AccName,SocTran.*,SocAccount.AccCode FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE SocTran.SocTranType='" + lblType.Text.Trim() + "' and SocTran.SubTranType='" + cmbSubTranType.Text.Trim() + "' and SocTran.MainAccount='N' and SocTran.SubTranNo = " + Conversions.ToString(Conversion.Val(txtSubNo.Text)) + " order by SocTran.SubTranNo asc", oleDbConnection);
				DataTable dataTable = new DataTable("SocTran");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView4.DataSource = dataTable;
				DataGridView4.ReadOnly = true;
				DataGridView4.RowHeadersVisible = false;
				DataGridView4.AllowUserToAddRows = false;
				oleDbConnection.Close();
				int num = DataGridView4.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataGridView1.Rows.Add();
					DataGridView1.Rows[num2].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[3].Value);
					DataGridView1.Rows[num2].Cells[1].Value = DataGridView4.Rows[num2].Cells[0].Value.ToString();
					if (Operators.ConditionalCompareObjectGreater(DataGridView4.Rows[num2].Cells[14].Value, (object)0, false))
					{
						DataGridView1.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value);
						DataGridView1.Rows[num2].Cells[3].Value = 0;
						btnDrTotal.Text = (Conversion.Val(btnDrTotal.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value))).ToString("0.00");
					}
					else
					{
						DataGridView1.Rows[num2].Cells[3].Value = Operators.NegateObject(DataGridView4.Rows[num2].Cells[14].Value);
						DataGridView1.Rows[num2].Cells[2].Value = 0;
						btnCrTotal.Text = (Conversion.Val(btnCrTotal.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value))).ToString("0.00");
					}
					DataGridView1.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[4].Value);
					DataGridView1.Rows[num2].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5].Value);
					DataGridView1.Rows[num2].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value);
					DataGridView1.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[30].Value);
					mtxtClearDateN.Text = DataGridView4.Rows[num2].Cells[16].Value.ToString();
					num2++;
				}
				if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Ctra", false) == 0))
				{
					btnTotal.Text = (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text)).ToString("0.00");
				}
				if (Operators.CompareString(lblType.Text, "Rcpt", false) == 0)
				{
					btnTotal.Text = (Conversion.Val(btnCrTotal.Text) - Conversion.Val(btnDrTotal.Text)).ToString("0.00");
				}
				txtCashBank.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[7].Value);
				if (Operators.CompareString(lblType.Text, "Pymt", false) == 0)
				{
					OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAuditLog.* FROM SocAuditLog WHERE SocAuditLog.TranSubType='" + cmbSubTranType.Text.Trim() + "' and SocAuditLog.TranNo = " + Conversions.ToString(Conversion.Val(txtSubNo.Text)) + " order by SocAuditLog.TranNo asc", oleDbConnection);
					DataTable dataTable2 = new DataTable("SocTran");
					oleDbDataAdapter2.Fill(dataTable2);
					DataGridView8.DataSource = dataTable2;
					DataGridView8.ReadOnly = true;
					DataGridView8.RowHeadersVisible = false;
					DataGridView8.AllowUserToAddRows = false;
					oleDbConnection.Close();
					if (DataGridView8.RowCount > 0)
					{
						lblAuditId.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[0].Value);
						chkAll.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[6].Value);
						chkComSign.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[7].Value);
						chkRecsign.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[8].Value);
						chkSupport.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[9].Value);
						chkMeetingapprov.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[10].Value);
						chkTDS.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[11].Value);
						chkVoucher.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[12].Value);
						chkExcesscashlimit.Checked = Conversions.ToBoolean(DataGridView8.Rows[0].Cells[13].Value);
						txtChkRem1.Text = DataGridView8.Rows[0].Cells[14].Value.ToString();
						txtChkRem2.Text = DataGridView8.Rows[0].Cells[15].Value.ToString();
					}
				}
				if (Operators.CompareString(Constant.loginLevel, "4", false) == 0)
				{
					btnSave.Enabled = false;
				}
			}
			else
			{
				txtSubNo.Text = Conversions.ToString(Conversions.ToDouble(txtSubNo.Text) + 1.0);
				txtChqNo.Text = "";
				txtChqDate.Text = "";
				txtBillNo.Text = "";
				cmbPerson.Text = "";
				txtPart1.Text = "";
				txtPart2.Text = "";
				txtPart3.Text = "";
				btnDrTotal.Text = "0.00";
				btnCrTotal.Text = "0.00";
				btnTotal.Text = "0.00";
				lblAccCode.Text = "";
				txtAccCode.Text = "";
				txtSubNo.Focus();
				chkAll.Checked = false;
				chkComSign.Checked = false;
				chkRecsign.Checked = false;
				chkSupport.Checked = false;
				chkMeetingapprov.Checked = false;
				chkTDS.Checked = false;
				chkVoucher.Checked = false;
				chkExcesscashlimit.Checked = false;
				txtChkRem1.Text = "";
				txtChkRem2.Text = "";
				lblAuditId.Text = "0";
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				txtNo.Enabled = false;
				cmbSubTranType.Enabled = false;
				txtSubNo.Enabled = false;
				mtxtDate.Enabled = false;
				cmbCashbank.Enabled = false;
				btnList.Enabled = false;
				cmbDrCr.Enabled = false;
				txtAmount.Enabled = false;
				btnAddGrid.Enabled = false;
				btnDeleteGrid.Enabled = false;
				btnUpdateGrid.Enabled = false;
				DataGridView1.Enabled = false;
				txtAccCode.Enabled = false;
				txtChqNo.Enabled = false;
				txtChqDate.Enabled = false;
				txtBillNo.Enabled = false;
				txtPart1.Enabled = false;
				txtPart2.Enabled = false;
				cmbPerson.Enabled = false;
				chkAll.Enabled = false;
				chkComSign.Enabled = false;
				chkRecsign.Enabled = false;
				chkSupport.Enabled = false;
				chkMeetingapprov.Enabled = false;
				chkTDS.Enabled = false;
				chkVoucher.Enabled = false;
				chkExcesscashlimit.Enabled = false;
				txtChkRem1.Enabled = false;
				txtChkRem2.Enabled = false;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void txtChqNo_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtChqNo.Text = VNChqNo;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && DataGridView1.RowCount >= 1)
		{
			txtChqNo.Text = GetAltR(DataGridView1.Rows[0].Cells[7].Value.ToString(), 2);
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
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && DataGridView1.RowCount >= 1)
		{
			txtChqDate.Text = GetAltR(DataGridView1.Rows[0].Cells[7].Value.ToString(), 3);
		}
		if (e.KeyCode == Keys.Return)
		{
			txtBillNo.Focus();
		}
	}

	private void txtBillNo_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtBillNo.Text = VNBillNo;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && DataGridView1.RowCount >= 1)
		{
			txtBillNo.Text = GetAltR(DataGridView1.Rows[0].Cells[7].Value.ToString(), 4);
		}
		if (e.KeyCode == Keys.Return)
		{
			txtPart1.Focus();
		}
	}

	private void txtPart1_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control && e.KeyCode == Keys.R) ? true : false)
		{
			txtPart1.Text = VNPart1;
		}
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && DataGridView1.RowCount >= 1)
		{
			txtPart1.Text = GetAltR(DataGridView1.Rows[0].Cells[7].Value.ToString(), 6);
		}
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Bank";
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart1.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.F6)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Particular";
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
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && ((e.Alt && e.KeyCode == Keys.R) ? true : false) && DataGridView1.RowCount >= 1)
		{
			txtPart2.Text = GetAltR(DataGridView1.Rows[0].Cells[7].Value.ToString(), 7);
		}
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Bank";
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart2.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.F6)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Particular";
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				txtPart2.Text = MyProject.Forms.frmPartList.lblPart.Text;
			}
		}
		if (e.KeyCode == Keys.Return)
		{
			cmbPerson.Focus();
		}
	}

	private void txtPerson_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void txtAccCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbDrCr.Focus();
		}
		if ((e.Control && e.KeyCode == Keys.Tab) ? true : false)
		{
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0))
			{
				MyProject.Forms.frmAccount.lblAccountType.Text = "All";
			}
			if (Operators.CompareString(lblType.Text, "Ctra", false) == 0)
			{
				MyProject.Forms.frmAccount.lblAccountType.Text = "Cash";
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Name";
			Constant.SearchStr = txtAccCode.Text;
			MyProject.Forms.frmAccount.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
			{
				txtCashBank.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
				lblAccountName.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
				lblSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[6].Value);
				lblGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[7].Value);
				lblMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[8].Value);
				lblAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				txtAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				cmbDrCr.Focus();
			}
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			GetFillNonCashCmb();
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtAccCode_Validated(object sender, EventArgs e)
	{
		int num = 0;
		int index = -1;
		checked
		{
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0))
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
			}
			if (Operators.CompareString(lblType.Text, "Ctra", false) == 0)
			{
				int num6 = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.RowCount - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (Operators.CompareString(MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[num7].Cells[7].Value.ToString().Trim(), txtAccCode.Text.Trim(), false) == 0)
					{
						num++;
						index = num7;
					}
					num7++;
				}
			}
			if (num == 1)
			{
				if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0))
				{
					txtCashBank.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[0].Value.ToString().Trim();
					lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
					lblSubGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[2].Value.ToString().Trim();
					lblGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[3].Value.ToString().Trim();
					lblMainGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[4].Value.ToString().Trim();
					lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				}
				if (Operators.CompareString(lblType.Text, "Ctra", false) == 0)
				{
					txtCashBank.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[0].Value.ToString().Trim();
					lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[8].Value.ToString().Trim();
					lblSubGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[2].Value.ToString().Trim();
					lblGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[3].Value.ToString().Trim();
					lblMainGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[4].Value.ToString().Trim();
					lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewCashAccount.Rows[index].Cells[7].Value.ToString().Trim();
				}
				cmbDrCr.Focus();
				return;
			}
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
			if ((Operators.CompareString(lblType.Text, "Pymt", false) == 0) | (Operators.CompareString(lblType.Text, "Rcpt", false) == 0))
			{
				MyProject.Forms.frmAccount.lblAccountType.Text = "All";
			}
			if (Operators.CompareString(lblType.Text, "Ctra", false) == 0)
			{
				MyProject.Forms.frmAccount.lblAccountType.Text = "Cash";
			}
			MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "Q";
			MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
			MyProject.Forms.frmAccount.lblSearchType.Text = "Search By Code";
			Constant.SearchStr = txtAccCode.Text.Trim();
			MyProject.Forms.frmAccount.ShowDialog();
			if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
			{
				txtCashBank.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
				lblAccountName.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
				lblSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[6].Value);
				lblGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[7].Value);
				lblMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[8].Value);
				lblAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				txtAccCode.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[1].Value);
				cmbDrCr.Focus();
			}
			GetFillNonCashCmb();
			Constant.SearchStat = false;
			Constant.SearchStr = "";
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
		}
	}

	private void txtAmount_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (btnAddGrid.Visible)
				{
					btnAddGrid.Focus();
				}
				if (btnUpdateGrid.Visible)
				{
					btnUpdateGrid.Focus();
				}
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			btnUpdateGrid.Focus();
			if (!btnUpdateGrid.Visible)
			{
				btnAddGrid.Focus();
			}
		}
	}

	private void txtAmount_Validated(object sender, EventArgs e)
	{
		txtAmount.Text = Conversion.Val(txtAmount.Text).ToString("0.00");
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbCashbank.Focus();
		}
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0 && e.KeyCode == Keys.Return)
		{
			txtAccCode.Focus();
		}
		if (Operators.CompareString(btnSave.Text, "&Update", false) == 0 && e.KeyCode == Keys.Return)
		{
			DataGridView1.Focus();
			DataGridView1.Rows[0].Selected = true;
			DataGridView1.CurrentCell = DataGridView1[0, 0];
		}
	}

	private void cmbDrCr_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAmount.Focus();
		}
	}

	private void cmbSubTranType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSubNo.Focus();
		}
	}

	private void cmbSubTranType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(btnSave.Text, "&Save", false) != 0)
		{
			return;
		}
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblType.Text + "' and SubTranType='" + cmbSubTranType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView6.DataSource = dataTable;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		if (DataGridView6.RowCount > 0)
		{
			txtSubNo.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView6.Rows
				select Conversions.ToInteger(T.Cells["SubTranNo"].Value)).Max() + 1));
		}
		else
		{
			txtSubNo.Text = Conversions.ToString(1);
		}
	}

	private void txtSubNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(btnSave.Text, "&Update", false) == 0 && e.KeyCode == Keys.F2 && DataGridView1.SelectedRows.Count == 1)
		{
			btnAddGrid.Visible = false;
			btnDeleteGrid.Visible = true;
			btnUpdateGrid.Visible = true;
			txtCashBank.Text = DataGridView1.CurrentRow.Cells[7].Value.ToString();
			lblAccountName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblSubGroupId.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
			lblGroupId.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
			lblMainGroupId.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
			lblAccCode.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			txtAccCode.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			if (Operators.ConditionalCompareObjectEqual(DataGridView1.CurrentRow.Cells[3].Value, (object)0, false))
			{
				cmbDrCr.SelectedItem = "Dr.";
				txtAmount.Text = DataGridView1.CurrentRow.Cells[2].Value.ToString();
			}
			else
			{
				cmbDrCr.SelectedItem = "Cr.";
				txtAmount.Text = DataGridView1.CurrentRow.Cells[3].Value.ToString();
			}
			DataGridView1.Enabled = false;
			txtAccCode.Focus();
		}
	}

	private void DataGridView1_GotFocus(object sender, EventArgs e)
	{
		if ((Operators.CompareString(btnSave.Text, "&Update", false) == 0) & btnAddGrid.Visible)
		{
			lblUpdateMsg.Visible = true;
		}
		else
		{
			lblUpdateMsg.Visible = false;
		}
	}

	private void DataGridView1_LostFocus(object sender, EventArgs e)
	{
		lblUpdateMsg.Visible = false;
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

	private void btnPerson_Click(object sender, EventArgs e)
	{
		frmVendorDetail frmVendorDetail2 = new frmVendorDetail();
		string text = Conversions.ToString(cmbPerson.SelectedValue);
		frmVendorDetail2.lblType.Text = "Vendor";
		frmVendorDetail2.Text = " Vendor Add ";
		frmVendorDetail2.btnSave.Text = "&Save";
		if (DataGridView10.RowCount > 0)
		{
			frmVendorDetail2.txtCode.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView10.Rows
				select Conversions.ToInteger(T.Cells["SrNo"].Value)).Max() + 1));
		}
		else
		{
			frmVendorDetail2.txtCode.Text = Conversions.ToString(1);
		}
		frmVendorDetail2.ShowDialog();
		frmVendorDetail2 = null;
		GetFillPerson();
		if (Operators.CompareString(text, (string)null, false) == 0)
		{
			cmbPerson.SelectedValue = "";
		}
		else
		{
			cmbPerson.SelectedValue = text;
		}
	}

	private void btnDetail_Click(object sender, EventArgs e)
	{
		if (Operators.ConditionalCompareObjectEqual(cmbPerson.SelectedValue, (object)null, false))
		{
			return;
		}
		GetFillGridShowVendor();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2.Columns.Add("C7");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView12.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportVendorDetail();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("TitleLine1", (object)("Vendor detail report for period : " + Conversions.ToString(Constant.socFYSTART) + " to " + Conversions.ToString(Constant.socFYEND)));
		val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		MyProject.Forms.frmCRShow.ShowDialog();
		MyProject.Forms.frmCRShow.Dispose();
	}

	public DataSet GetFillGridShowVendor()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataGridView12.ReadOnly = true;
		DataGridView12.RowHeadersVisible = false;
		DataGridView12.AllowUserToAddRows = false;
		DataGridView12.ColumnCount = 25;
		DataGridView12.RowCount = 0;
		DataGridView12.Columns[0].HeaderText = "Type-No";
		DataGridView12.Columns[1].HeaderText = "Date";
		DataGridView12.Columns[2].HeaderText = "Code";
		DataGridView12.Columns[3].HeaderText = "Particular";
		DataGridView12.Columns[4].HeaderText = "Debit";
		DataGridView12.Columns[5].HeaderText = "Credit";
		DataGridView12.Columns[6].HeaderText = "Flag";
		int num = 0;
		int num2 = 0;
		string text = "";
		text = cmbPerson.SelectedValue.ToString().Replace("'", "''");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.PartyName)='" + text.Trim() + "') AND ((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='Jrnl')) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView11.DataSource = dataTable;
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.AllowUserToAddRows = false;
		checked
		{
			if (DataGridView11.RowCount > 0)
			{
				DataGridView12.Rows.Add();
				DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = "";
				DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[1].Value = "";
				DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[2].Value = "";
				DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[3].Value = DataGridView11.Rows[0].Cells[0].Value.ToString().Trim();
				DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[4].Value = "";
				DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[5].Value = "";
				DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[6].Value = "B";
				if (Strings.Len(DataGridView11.Rows[0].Cells[21].Value.ToString().Trim()) > 0)
				{
					DataGridView12.Rows.Add();
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[1].Value = "Contract Period";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[2].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[3].Value = DataGridView11.Rows[0].Cells[21].Value.ToString().Trim();
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[4].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[5].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[6].Value = "D";
				}
				if (Conversion.Val(DataGridView11.Rows[0].Cells[22].Value.ToString().Trim()) != 0.0)
				{
					DataGridView12.Rows.Add();
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[1].Value = "Contract Value";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[2].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[3].Value = DataGridView11.Rows[0].Cells[22].Value.ToString().Trim();
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[4].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[5].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[6].Value = "D";
				}
				if (Strings.Len(DataGridView11.Rows[0].Cells[23].Value.ToString().Trim()) > 0)
				{
					DataGridView12.Rows.Add();
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[1].Value = "Contract Detail";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[2].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[3].Value = DataGridView11.Rows[0].Cells[23].Value.ToString().Trim();
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[4].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[5].Value = "";
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[6].Value = "D";
				}
				string text2 = "";
				string text3 = "";
				int num3 = DataGridView11.RowCount - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					DataGridView12.Rows.Add();
					if (Operators.CompareString(DataGridView11.Rows[num4].Cells[2].Value.ToString().Trim(), "Jrnl", false) == 0)
					{
						DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = DataGridView11.Rows[num4].Cells[2].Value.ToString().Trim() + "-" + DataGridView11.Rows[num4].Cells[3].Value.ToString().Trim();
					}
					else
					{
						DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = DataGridView11.Rows[num4].Cells[4].Value.ToString().Trim() + "-" + DataGridView11.Rows[num4].Cells[5].Value.ToString().Trim();
					}
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[1].Value = DataGridView11.Rows[num4].Cells[1].Value.ToString().Trim().Substring(0, 10);
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[2].Value = DataGridView11.Rows[num4].Cells[6].Value.ToString().Trim();
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[3].Value = DataGridView11.Rows[num4].Cells[7].Value.ToString().Trim();
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView11.Rows[num4].Cells[8].Value)) > 0.0)
					{
						DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[4].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView11.Rows[num4].Cells[8].Value)), 2);
					}
					else
					{
						DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[5].Value = Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView11.Rows[num4].Cells[8].Value)), 2);
					}
					DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[6].Value = "E";
					if (num4 > 0)
					{
						if (num4 == DataGridView11.RowCount - 1)
						{
							text2 = "";
							text3 = DataGridView11.Rows[num4].Cells[4].Value.ToString().Trim() + "-" + DataGridView11.Rows[num4].Cells[5].Value.ToString().Trim();
						}
						else
						{
							text2 = DataGridView11.Rows[num4 + 1].Cells[4].Value.ToString().Trim() + "-" + DataGridView11.Rows[num4 + 1].Cells[5].Value.ToString().Trim();
							text3 = DataGridView11.Rows[num4].Cells[4].Value.ToString().Trim() + "-" + DataGridView11.Rows[num4].Cells[5].Value.ToString().Trim();
						}
					}
					if (Operators.CompareString(text2, text3, false) != 0)
					{
						if (Strings.Len(DataGridView11.Rows[num4].Cells[9].Value.ToString().Trim() + "," + DataGridView11.Rows[num4].Cells[10].Value.ToString().Trim() + "," + DataGridView11.Rows[num4].Cells[11].Value.ToString().Trim()) > 2)
						{
							DataGridView12.Rows.Add();
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[1].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[2].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[3].Value = DataGridView11.Rows[num4].Cells[9].Value.ToString().Trim() + "," + DataGridView11.Rows[num4].Cells[10].Value.ToString().Trim() + "," + DataGridView11.Rows[num4].Cells[11].Value.ToString().Trim();
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[4].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[5].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[6].Value = "F";
						}
						if (Strings.Len(DataGridView11.Rows[num4].Cells[12].Value.ToString().Trim() + "," + DataGridView11.Rows[num4].Cells[13].Value.ToString().Trim()) > 2)
						{
							DataGridView12.Rows.Add();
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[0].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[1].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[2].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[3].Value = DataGridView11.Rows[num4].Cells[12].Value.ToString().Trim() + "," + DataGridView11.Rows[num4].Cells[13].Value.ToString().Trim();
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[4].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[5].Value = "";
							DataGridView12.Rows[DataGridView12.RowCount - 1].Cells[6].Value = "F";
						}
					}
					num4++;
				}
			}
			DataGridView12.Columns[0].Name = "C1";
			DataGridView12.Columns[1].Name = "C2";
			DataGridView12.Columns[2].Name = "C3";
			DataGridView12.Columns[3].Name = "C4";
			DataGridView12.Columns[4].Name = "C5";
			DataGridView12.Columns[5].Name = "C6";
			DataGridView12.Columns[6].Name = "C7";
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void cmbPerson_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}

	private void cmbPerson_SelectedIndexChanged(object sender, EventArgs e)
	{
	}
}
