using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmSocietyMaster : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtSocRegnno")]
	private TextBox _txtSocRegnno;

	[AccessedThroughProperty("txtAuthoAmt")]
	private TextBox _txtAuthoAmt;

	[AccessedThroughProperty("txtIntRate")]
	private TextBox _txtIntRate;

	[AccessedThroughProperty("txtIntRounded")]
	private TextBox _txtIntRounded;

	[AccessedThroughProperty("txtRec_Signature")]
	private TextBox _txtRec_Signature;

	[AccessedThroughProperty("txtVoucher_Signature")]
	private TextBox _txtVoucher_Signature;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("cmbDefaCash")]
	private ComboBox _cmbDefaCash;

	[AccessedThroughProperty("cmbDefaint")]
	private ComboBox _cmbDefaint;

	[AccessedThroughProperty("cmbDefaDebtor")]
	private ComboBox _cmbDefaDebtor;

	[AccessedThroughProperty("cmbIntPriority")]
	private ComboBox _cmbIntPriority;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("txtRemarks1")]
	private TextBox _txtRemarks1;

	[AccessedThroughProperty("cmbIntType")]
	private ComboBox _cmbIntType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtAuthoLed")]
	private TextBox _txtAuthoLed;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("cmbDefaCreditor")]
	private ComboBox _cmbDefaCreditor;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtPAN")]
	private TextBox _txtPAN;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtSTNO")]
	private TextBox _txtSTNO;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("txtTAN")]
	private TextBox _txtTAN;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtPTNO")]
	private TextBox _txtPTNO;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("cmbInterestMethod")]
	private ComboBox _cmbInterestMethod;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("txtMailId")]
	private TextBox _txtMailId;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtContact")]
	private TextBox _txtContact;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtMessage")]
	private TextBox _txtMessage;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("txtAreaUnit")]
	private TextBox _txtAreaUnit;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("txtRemarks2")]
	private TextBox _txtRemarks2;

	[AccessedThroughProperty("txtRemarks3")]
	private TextBox _txtRemarks3;

	[AccessedThroughProperty("txtRemarks4")]
	private TextBox _txtRemarks4;

	[AccessedThroughProperty("txtRemarks5")]
	private TextBox _txtRemarks5;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("txtRemarks6")]
	private TextBox _txtRemarks6;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("cmbLinewiseRemark")]
	private ComboBox _cmbLinewiseRemark;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("chkRemarkBold")]
	private CheckBox _chkRemarkBold;

	[AccessedThroughProperty("chkRemarkBold5")]
	private CheckBox _chkRemarkBold5;

	[AccessedThroughProperty("chkRemarkBold4")]
	private CheckBox _chkRemarkBold4;

	[AccessedThroughProperty("chkRemarkBold3")]
	private CheckBox _chkRemarkBold3;

	[AccessedThroughProperty("chkRemarkBold2")]
	private CheckBox _chkRemarkBold2;

	[AccessedThroughProperty("chkRemarkBold1")]
	private CheckBox _chkRemarkBold1;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("chkBsBold6")]
	private CheckBox _chkBsBold6;

	[AccessedThroughProperty("chkBsBold5")]
	private CheckBox _chkBsBold5;

	[AccessedThroughProperty("chkBsBold4")]
	private CheckBox _chkBsBold4;

	[AccessedThroughProperty("chkBsBold3")]
	private CheckBox _chkBsBold3;

	[AccessedThroughProperty("chkBsBold2")]
	private CheckBox _chkBsBold2;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("chkBsBold1")]
	private CheckBox _chkBsBold1;

	[AccessedThroughProperty("txtRemarkBS1")]
	private TextBox _txtRemarkBS1;

	[AccessedThroughProperty("txtRemarkBS2")]
	private TextBox _txtRemarkBS2;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("txtRemarkBS3")]
	private TextBox _txtRemarkBS3;

	[AccessedThroughProperty("txtRemarkBS4")]
	private TextBox _txtRemarkBS4;

	[AccessedThroughProperty("txtRemarkBS5")]
	private TextBox _txtRemarkBS5;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("txtRemarkBS6")]
	private TextBox _txtRemarkBS6;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkRemarkBold13")]
	private CheckBox _chkRemarkBold13;

	[AccessedThroughProperty("chkRemarkBold12")]
	private CheckBox _chkRemarkBold12;

	[AccessedThroughProperty("chkRemarkBold11")]
	private CheckBox _chkRemarkBold11;

	[AccessedThroughProperty("chkRemarkBold10")]
	private CheckBox _chkRemarkBold10;

	[AccessedThroughProperty("chkRemarkBold9")]
	private CheckBox _chkRemarkBold9;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("chkRemarkBold8")]
	private CheckBox _chkRemarkBold8;

	[AccessedThroughProperty("txtRemarks8")]
	private TextBox _txtRemarks8;

	[AccessedThroughProperty("txtRemarks9")]
	private TextBox _txtRemarks9;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("txtRemarks10")]
	private TextBox _txtRemarks10;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("txtRemarks11")]
	private TextBox _txtRemarks11;

	[AccessedThroughProperty("cmbLinewiseRemark2")]
	private ComboBox _cmbLinewiseRemark2;

	[AccessedThroughProperty("txtRemarks12")]
	private TextBox _txtRemarks12;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("txtRemarks13")]
	private TextBox _txtRemarks13;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("cmbPrint2Columns")]
	private ComboBox _cmbPrint2Columns;

	[AccessedThroughProperty("txtsocmarname")]
	private TextBox _txtsocmarname;

	[AccessedThroughProperty("grpMarathi")]
	private GroupBox _grpMarathi;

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

	internal virtual TextBox txtSocRegnno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSocRegnno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSocRegnno_KeyDown;
			if (_txtSocRegnno != null)
			{
				_txtSocRegnno.KeyDown -= value2;
			}
			_txtSocRegnno = value;
			if (_txtSocRegnno != null)
			{
				_txtSocRegnno.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtAuthoAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAuthoAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAuthoAmt_KeyDown;
			if (_txtAuthoAmt != null)
			{
				_txtAuthoAmt.KeyDown -= value2;
			}
			_txtAuthoAmt = value;
			if (_txtAuthoAmt != null)
			{
				_txtAuthoAmt.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtIntRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIntRate_KeyDown;
			if (_txtIntRate != null)
			{
				_txtIntRate.KeyDown -= value2;
			}
			_txtIntRate = value;
			if (_txtIntRate != null)
			{
				_txtIntRate.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtIntRounded
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntRounded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtIntRounded_KeyDown;
			if (_txtIntRounded != null)
			{
				_txtIntRounded.KeyDown -= value2;
			}
			_txtIntRounded = value;
			if (_txtIntRounded != null)
			{
				_txtIntRounded.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRec_Signature
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRec_Signature;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRec_Signature_KeyDown;
			if (_txtRec_Signature != null)
			{
				_txtRec_Signature.KeyDown -= value2;
			}
			_txtRec_Signature = value;
			if (_txtRec_Signature != null)
			{
				_txtRec_Signature.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtVoucher_Signature
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVoucher_Signature;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtVoucher_Signature_KeyDown;
			if (_txtVoucher_Signature != null)
			{
				_txtVoucher_Signature.KeyDown -= value2;
			}
			_txtVoucher_Signature = value;
			if (_txtVoucher_Signature != null)
			{
				_txtVoucher_Signature.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks_KeyDown;
			if (_txtRemarks != null)
			{
				_txtRemarks.KeyDown -= value2;
			}
			_txtRemarks = value;
			if (_txtRemarks != null)
			{
				_txtRemarks.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbDefaCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaCash = value;
		}
	}

	internal virtual ComboBox cmbDefaint
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaint = value;
		}
	}

	internal virtual ComboBox cmbDefaDebtor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaDebtor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaDebtor = value;
		}
	}

	internal virtual ComboBox cmbIntPriority
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbIntPriority;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbIntPriority_KeyDown;
			if (_cmbIntPriority != null)
			{
				_cmbIntPriority.KeyDown -= value2;
			}
			_cmbIntPriority = value;
			if (_cmbIntPriority != null)
			{
				_cmbIntPriority.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbZero = value;
		}
	}

	internal virtual TextBox txtRemarks1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks1_KeyDown;
			if (_txtRemarks1 != null)
			{
				_txtRemarks1.KeyDown -= value2;
			}
			_txtRemarks1 = value;
			if (_txtRemarks1 != null)
			{
				_txtRemarks1.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbIntType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbIntType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbIntType_KeyDown;
			if (_cmbIntType != null)
			{
				_cmbIntType.KeyDown -= value2;
			}
			_cmbIntType = value;
			if (_cmbIntType != null)
			{
				_cmbIntType.KeyDown += value2;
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

	internal virtual TextBox txtAuthoLed
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAuthoLed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAuthoLed_KeyDown;
			if (_txtAuthoLed != null)
			{
				_txtAuthoLed.KeyDown -= value2;
			}
			_txtAuthoLed = value;
			if (_txtAuthoLed != null)
			{
				_txtAuthoLed.KeyDown += value2;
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

	internal virtual ComboBox cmbDefaCreditor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaCreditor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaCreditor = value;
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

	internal virtual TextBox txtSTNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSTNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSTNO_KeyDown;
			if (_txtSTNO != null)
			{
				_txtSTNO.KeyDown -= value2;
			}
			_txtSTNO = value;
			if (_txtSTNO != null)
			{
				_txtSTNO.KeyDown += value2;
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

	internal virtual TextBox txtPTNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPTNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPTNO_KeyDown;
			if (_txtPTNO != null)
			{
				_txtPTNO.KeyDown -= value2;
			}
			_txtPTNO = value;
			if (_txtPTNO != null)
			{
				_txtPTNO.KeyDown += value2;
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

	internal virtual ComboBox cmbInterestMethod
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbInterestMethod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbInterestMethod_KeyDown;
			if (_cmbInterestMethod != null)
			{
				_cmbInterestMethod.KeyDown -= value2;
			}
			_cmbInterestMethod = value;
			if (_cmbInterestMethod != null)
			{
				_cmbInterestMethod.KeyDown += value2;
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

	internal virtual TextBox txtMailId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMailId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMailId_KeyDown;
			if (_txtMailId != null)
			{
				_txtMailId.KeyDown -= value2;
			}
			_txtMailId = value;
			if (_txtMailId != null)
			{
				_txtMailId.KeyDown += value2;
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

	internal virtual TextBox txtMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMessage_KeyDown;
			if (_txtMessage != null)
			{
				_txtMessage.KeyDown -= value2;
			}
			_txtMessage = value;
			if (_txtMessage != null)
			{
				_txtMessage.KeyDown += value2;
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

	internal virtual TextBox txtAreaUnit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAreaUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAreaUnit_KeyDown;
			if (_txtAreaUnit != null)
			{
				_txtAreaUnit.KeyDown -= value2;
			}
			_txtAreaUnit = value;
			if (_txtAreaUnit != null)
			{
				_txtAreaUnit.KeyDown += value2;
			}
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

	internal virtual TextBox txtRemarks2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks2_KeyDown;
			if (_txtRemarks2 != null)
			{
				_txtRemarks2.KeyDown -= value2;
			}
			_txtRemarks2 = value;
			if (_txtRemarks2 != null)
			{
				_txtRemarks2.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks3_KeyDown;
			if (_txtRemarks3 != null)
			{
				_txtRemarks3.KeyDown -= value2;
			}
			_txtRemarks3 = value;
			if (_txtRemarks3 != null)
			{
				_txtRemarks3.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks4_KeyDown;
			if (_txtRemarks4 != null)
			{
				_txtRemarks4.KeyDown -= value2;
			}
			_txtRemarks4 = value;
			if (_txtRemarks4 != null)
			{
				_txtRemarks4.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks5_KeyDown;
			if (_txtRemarks5 != null)
			{
				_txtRemarks5.KeyDown -= value2;
			}
			_txtRemarks5 = value;
			if (_txtRemarks5 != null)
			{
				_txtRemarks5.KeyDown += value2;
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

	internal virtual TextBox txtRemarks6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks6 = value;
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

	internal virtual ComboBox cmbLinewiseRemark
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLinewiseRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbLinewiseRemark_KeyDown;
			if (_cmbLinewiseRemark != null)
			{
				_cmbLinewiseRemark.KeyDown -= value2;
			}
			_cmbLinewiseRemark = value;
			if (_cmbLinewiseRemark != null)
			{
				_cmbLinewiseRemark.KeyDown += value2;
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

	internal virtual CheckBox chkRemarkBold
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold_KeyDown;
			if (_chkRemarkBold != null)
			{
				_chkRemarkBold.KeyDown -= value2;
			}
			_chkRemarkBold = value;
			if (_chkRemarkBold != null)
			{
				_chkRemarkBold.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold5
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold5_KeyDown;
			if (_chkRemarkBold5 != null)
			{
				_chkRemarkBold5.KeyDown -= value2;
			}
			_chkRemarkBold5 = value;
			if (_chkRemarkBold5 != null)
			{
				_chkRemarkBold5.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold4
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold4_KeyDown;
			if (_chkRemarkBold4 != null)
			{
				_chkRemarkBold4.KeyDown -= value2;
			}
			_chkRemarkBold4 = value;
			if (_chkRemarkBold4 != null)
			{
				_chkRemarkBold4.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold3_KeyDown;
			if (_chkRemarkBold3 != null)
			{
				_chkRemarkBold3.KeyDown -= value2;
			}
			_chkRemarkBold3 = value;
			if (_chkRemarkBold3 != null)
			{
				_chkRemarkBold3.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold2_KeyDown;
			if (_chkRemarkBold2 != null)
			{
				_chkRemarkBold2.KeyDown -= value2;
			}
			_chkRemarkBold2 = value;
			if (_chkRemarkBold2 != null)
			{
				_chkRemarkBold2.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold1_KeyDown;
			if (_chkRemarkBold1 != null)
			{
				_chkRemarkBold1.KeyDown -= value2;
			}
			_chkRemarkBold1 = value;
			if (_chkRemarkBold1 != null)
			{
				_chkRemarkBold1.KeyDown += value2;
			}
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

	internal virtual CheckBox chkBsBold6
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBsBold6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkBsBold6_KeyDown;
			if (_chkBsBold6 != null)
			{
				_chkBsBold6.KeyDown -= value2;
			}
			_chkBsBold6 = value;
			if (_chkBsBold6 != null)
			{
				_chkBsBold6.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkBsBold5
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBsBold5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkBsBold5_KeyDown;
			if (_chkBsBold5 != null)
			{
				_chkBsBold5.KeyDown -= value2;
			}
			_chkBsBold5 = value;
			if (_chkBsBold5 != null)
			{
				_chkBsBold5.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkBsBold4
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBsBold4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkBsBold4_KeyDown;
			if (_chkBsBold4 != null)
			{
				_chkBsBold4.KeyDown -= value2;
			}
			_chkBsBold4 = value;
			if (_chkBsBold4 != null)
			{
				_chkBsBold4.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkBsBold3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBsBold3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkBsBold3_KeyDown;
			if (_chkBsBold3 != null)
			{
				_chkBsBold3.KeyDown -= value2;
			}
			_chkBsBold3 = value;
			if (_chkBsBold3 != null)
			{
				_chkBsBold3.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkBsBold2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBsBold2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkBsBold2_KeyDown;
			if (_chkBsBold2 != null)
			{
				_chkBsBold2.KeyDown -= value2;
			}
			_chkBsBold2 = value;
			if (_chkBsBold2 != null)
			{
				_chkBsBold2.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual CheckBox chkBsBold1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBsBold1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkBsBold1_KeyDown;
			if (_chkBsBold1 != null)
			{
				_chkBsBold1.KeyDown -= value2;
			}
			_chkBsBold1 = value;
			if (_chkBsBold1 != null)
			{
				_chkBsBold1.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarkBS1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarkBS1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarkBS1_KeyDown;
			if (_txtRemarkBS1 != null)
			{
				_txtRemarkBS1.KeyDown -= value2;
			}
			_txtRemarkBS1 = value;
			if (_txtRemarkBS1 != null)
			{
				_txtRemarkBS1.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarkBS2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarkBS2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarkBS2_KeyDown;
			if (_txtRemarkBS2 != null)
			{
				_txtRemarkBS2.KeyDown -= value2;
			}
			_txtRemarkBS2 = value;
			if (_txtRemarkBS2 != null)
			{
				_txtRemarkBS2.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual TextBox txtRemarkBS3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarkBS3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarkBS3_KeyDown;
			if (_txtRemarkBS3 != null)
			{
				_txtRemarkBS3.KeyDown -= value2;
			}
			_txtRemarkBS3 = value;
			if (_txtRemarkBS3 != null)
			{
				_txtRemarkBS3.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarkBS4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarkBS4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarkBS4_KeyDown;
			if (_txtRemarkBS4 != null)
			{
				_txtRemarkBS4.KeyDown -= value2;
			}
			_txtRemarkBS4 = value;
			if (_txtRemarkBS4 != null)
			{
				_txtRemarkBS4.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarkBS5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarkBS5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarkBS5_KeyDown;
			if (_txtRemarkBS5 != null)
			{
				_txtRemarkBS5.KeyDown -= value2;
			}
			_txtRemarkBS5 = value;
			if (_txtRemarkBS5 != null)
			{
				_txtRemarkBS5.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
		}
	}

	internal virtual TextBox txtRemarkBS6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarkBS6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarkBS6_KeyDown;
			if (_txtRemarkBS6 != null)
			{
				_txtRemarkBS6.KeyDown -= value2;
			}
			_txtRemarkBS6 = value;
			if (_txtRemarkBS6 != null)
			{
				_txtRemarkBS6.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual Label Label44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label44 = value;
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

	internal virtual CheckBox chkRemarkBold13
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold13_KeyDown;
			if (_chkRemarkBold13 != null)
			{
				_chkRemarkBold13.KeyDown -= value2;
			}
			_chkRemarkBold13 = value;
			if (_chkRemarkBold13 != null)
			{
				_chkRemarkBold13.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold12
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold12_KeyDown;
			if (_chkRemarkBold12 != null)
			{
				_chkRemarkBold12.KeyDown -= value2;
			}
			_chkRemarkBold12 = value;
			if (_chkRemarkBold12 != null)
			{
				_chkRemarkBold12.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold11
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold11_KeyDown;
			if (_chkRemarkBold11 != null)
			{
				_chkRemarkBold11.KeyDown -= value2;
			}
			_chkRemarkBold11 = value;
			if (_chkRemarkBold11 != null)
			{
				_chkRemarkBold11.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold10
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold10_KeyDown;
			if (_chkRemarkBold10 != null)
			{
				_chkRemarkBold10.KeyDown -= value2;
			}
			_chkRemarkBold10 = value;
			if (_chkRemarkBold10 != null)
			{
				_chkRemarkBold10.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold9
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold9_KeyDown;
			if (_chkRemarkBold9 != null)
			{
				_chkRemarkBold9.KeyDown -= value2;
			}
			_chkRemarkBold9 = value;
			if (_chkRemarkBold9 != null)
			{
				_chkRemarkBold9.KeyDown += value2;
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

	internal virtual CheckBox chkRemarkBold8
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold8_KeyDown;
			if (_chkRemarkBold8 != null)
			{
				_chkRemarkBold8.KeyDown -= value2;
			}
			_chkRemarkBold8 = value;
			if (_chkRemarkBold8 != null)
			{
				_chkRemarkBold8.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks8
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks8_KeyDown;
			if (_txtRemarks8 != null)
			{
				_txtRemarks8.KeyDown -= value2;
			}
			_txtRemarks8 = value;
			if (_txtRemarks8 != null)
			{
				_txtRemarks8.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks9
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks9_KeyDown;
			if (_txtRemarks9 != null)
			{
				_txtRemarks9.KeyDown -= value2;
			}
			_txtRemarks9 = value;
			if (_txtRemarks9 != null)
			{
				_txtRemarks9.KeyDown += value2;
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

	internal virtual TextBox txtRemarks10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks10_KeyDown;
			if (_txtRemarks10 != null)
			{
				_txtRemarks10.KeyDown -= value2;
			}
			_txtRemarks10 = value;
			if (_txtRemarks10 != null)
			{
				_txtRemarks10.KeyDown += value2;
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

	internal virtual TextBox txtRemarks11
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks11_KeyDown;
			if (_txtRemarks11 != null)
			{
				_txtRemarks11.KeyDown -= value2;
			}
			_txtRemarks11 = value;
			if (_txtRemarks11 != null)
			{
				_txtRemarks11.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbLinewiseRemark2
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLinewiseRemark2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbLinewiseRemark2_KeyDown;
			if (_cmbLinewiseRemark2 != null)
			{
				_cmbLinewiseRemark2.KeyDown -= value2;
			}
			_cmbLinewiseRemark2 = value;
			if (_cmbLinewiseRemark2 != null)
			{
				_cmbLinewiseRemark2.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks12
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks12_KeyDown;
			if (_txtRemarks12 != null)
			{
				_txtRemarks12.KeyDown -= value2;
			}
			_txtRemarks12 = value;
			if (_txtRemarks12 != null)
			{
				_txtRemarks12.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual TextBox txtRemarks13
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks13_KeyDown;
			if (_txtRemarks13 != null)
			{
				_txtRemarks13.KeyDown -= value2;
			}
			_txtRemarks13 = value;
			if (_txtRemarks13 != null)
			{
				_txtRemarks13.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual ComboBox cmbPrint2Columns
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrint2Columns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbPrint2Columns_KeyDown;
			if (_cmbPrint2Columns != null)
			{
				_cmbPrint2Columns.KeyDown -= value2;
			}
			_cmbPrint2Columns = value;
			if (_cmbPrint2Columns != null)
			{
				_cmbPrint2Columns.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtsocmarname
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtsocmarname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtsocmarname = value;
		}
	}

	internal virtual GroupBox grpMarathi
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMarathi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMarathi = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSocietyMaster()
	{
		base.KeyDown += frmSocietyMaster_KeyDown;
		base.Load += frmSocietyMaster_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocietyMaster));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtSocRegnno = new System.Windows.Forms.TextBox();
		this.txtAuthoAmt = new System.Windows.Forms.TextBox();
		this.txtIntRate = new System.Windows.Forms.TextBox();
		this.txtIntRounded = new System.Windows.Forms.TextBox();
		this.txtRec_Signature = new System.Windows.Forms.TextBox();
		this.txtVoucher_Signature = new System.Windows.Forms.TextBox();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.cmbDefaCash = new System.Windows.Forms.ComboBox();
		this.cmbDefaint = new System.Windows.Forms.ComboBox();
		this.cmbDefaDebtor = new System.Windows.Forms.ComboBox();
		this.cmbIntPriority = new System.Windows.Forms.ComboBox();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.txtRemarks1 = new System.Windows.Forms.TextBox();
		this.cmbIntType = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtAuthoLed = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.cmbDefaCreditor = new System.Windows.Forms.ComboBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.lblId = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.txtRemarks6 = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtPAN = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtSTNO = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.txtTAN = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtPTNO = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.cmbInterestMethod = new System.Windows.Forms.ComboBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.txtMailId = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtContact = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtMessage = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.txtAreaUnit = new System.Windows.Forms.TextBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.txtRemarks2 = new System.Windows.Forms.TextBox();
		this.txtRemarks3 = new System.Windows.Forms.TextBox();
		this.txtRemarks4 = new System.Windows.Forms.TextBox();
		this.txtRemarks5 = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.cmbLinewiseRemark = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkRemarkBold5 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold4 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold3 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold2 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold1 = new System.Windows.Forms.CheckBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.chkRemarkBold = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkBsBold6 = new System.Windows.Forms.CheckBox();
		this.chkBsBold5 = new System.Windows.Forms.CheckBox();
		this.chkBsBold4 = new System.Windows.Forms.CheckBox();
		this.chkBsBold3 = new System.Windows.Forms.CheckBox();
		this.chkBsBold2 = new System.Windows.Forms.CheckBox();
		this.Label37 = new System.Windows.Forms.Label();
		this.chkBsBold1 = new System.Windows.Forms.CheckBox();
		this.txtRemarkBS1 = new System.Windows.Forms.TextBox();
		this.txtRemarkBS2 = new System.Windows.Forms.TextBox();
		this.Label38 = new System.Windows.Forms.Label();
		this.Label39 = new System.Windows.Forms.Label();
		this.txtRemarkBS3 = new System.Windows.Forms.TextBox();
		this.txtRemarkBS4 = new System.Windows.Forms.TextBox();
		this.txtRemarkBS5 = new System.Windows.Forms.TextBox();
		this.Label41 = new System.Windows.Forms.Label();
		this.txtRemarkBS6 = new System.Windows.Forms.TextBox();
		this.Label42 = new System.Windows.Forms.Label();
		this.Label43 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.Label36 = new System.Windows.Forms.Label();
		this.cmbPrint2Columns = new System.Windows.Forms.ComboBox();
		this.chkRemarkBold13 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold12 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold11 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold10 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold9 = new System.Windows.Forms.CheckBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.chkRemarkBold8 = new System.Windows.Forms.CheckBox();
		this.txtRemarks8 = new System.Windows.Forms.TextBox();
		this.txtRemarks9 = new System.Windows.Forms.TextBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.txtRemarks10 = new System.Windows.Forms.TextBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.txtRemarks11 = new System.Windows.Forms.TextBox();
		this.cmbLinewiseRemark2 = new System.Windows.Forms.ComboBox();
		this.txtRemarks12 = new System.Windows.Forms.TextBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.txtRemarks13 = new System.Windows.Forms.TextBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.txtsocmarname = new System.Windows.Forms.TextBox();
		this.grpMarathi = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpVisible.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.grpMarathi.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(841, 520);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 52;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(719, 520);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 51;
		this.btnSave.Text = "&Update";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtSocRegnno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSocRegnno;
		location = new System.Drawing.Point(91, 19);
		textBox.Location = location;
		this.txtSocRegnno.MaxLength = 80;
		this.txtSocRegnno.Name = "txtSocRegnno";
		System.Windows.Forms.TextBox textBox2 = this.txtSocRegnno;
		size = new System.Drawing.Size(330, 22);
		textBox2.Size = size;
		this.txtSocRegnno.TabIndex = 1;
		this.txtAuthoAmt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtAuthoAmt;
		location = new System.Drawing.Point(334, 22);
		textBox3.Location = location;
		this.txtAuthoAmt.Name = "txtAuthoAmt";
		System.Windows.Forms.TextBox textBox4 = this.txtAuthoAmt;
		size = new System.Drawing.Size(87, 22);
		textBox4.Size = size;
		this.txtAuthoAmt.TabIndex = 36;
		this.txtAuthoAmt.Text = "0";
		this.txtIntRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtIntRate;
		location = new System.Drawing.Point(305, 25);
		textBox5.Location = location;
		this.txtIntRate.Name = "txtIntRate";
		System.Windows.Forms.TextBox textBox6 = this.txtIntRate;
		size = new System.Drawing.Size(116, 22);
		textBox6.Size = size;
		this.txtIntRate.TabIndex = 15;
		this.txtIntRate.Text = "0";
		this.txtIntRounded.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtIntRounded;
		location = new System.Drawing.Point(305, 60);
		textBox7.Location = location;
		this.txtIntRounded.Name = "txtIntRounded";
		System.Windows.Forms.TextBox textBox8 = this.txtIntRounded;
		size = new System.Drawing.Size(116, 22);
		textBox8.Size = size;
		this.txtIntRounded.TabIndex = 16;
		this.txtIntRounded.Text = "0";
		this.txtRec_Signature.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtRec_Signature;
		location = new System.Drawing.Point(89, 45);
		textBox9.Location = location;
		this.txtRec_Signature.MaxLength = 80;
		this.txtRec_Signature.Name = "txtRec_Signature";
		System.Windows.Forms.TextBox textBox10 = this.txtRec_Signature;
		size = new System.Drawing.Size(334, 22);
		textBox10.Size = size;
		this.txtRec_Signature.TabIndex = 33;
		this.txtVoucher_Signature.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtVoucher_Signature;
		location = new System.Drawing.Point(89, 17);
		textBox11.Location = location;
		this.txtVoucher_Signature.MaxLength = 80;
		this.txtVoucher_Signature.Name = "txtVoucher_Signature";
		System.Windows.Forms.TextBox textBox12 = this.txtVoucher_Signature;
		size = new System.Drawing.Size(334, 22);
		textBox12.Size = size;
		this.txtVoucher_Signature.TabIndex = 32;
		this.txtRemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtRemarks;
		location = new System.Drawing.Point(29, 26);
		textBox13.Location = location;
		this.txtRemarks.MaxLength = 255;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox14 = this.txtRemarks;
		size = new System.Drawing.Size(368, 22);
		textBox14.Size = size;
		this.txtRemarks.TabIndex = 18;
		this.cmbDefaCash.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaCash.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDefaCash;
		location = new System.Drawing.Point(7, 52);
		comboBox.Location = location;
		this.cmbDefaCash.Name = "cmbDefaCash";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDefaCash;
		size = new System.Drawing.Size(34, 24);
		comboBox2.Size = size;
		this.cmbDefaCash.TabIndex = 10;
		this.cmbDefaint.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaint.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbDefaint;
		location = new System.Drawing.Point(7, 112);
		comboBox3.Location = location;
		this.cmbDefaint.Name = "cmbDefaint";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbDefaint;
		size = new System.Drawing.Size(35, 24);
		comboBox4.Size = size;
		this.cmbDefaint.TabIndex = 5;
		this.cmbDefaDebtor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaDebtor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaDebtor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbDefaDebtor;
		location = new System.Drawing.Point(7, 22);
		comboBox5.Location = location;
		this.cmbDefaDebtor.Name = "cmbDefaDebtor";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbDefaDebtor;
		size = new System.Drawing.Size(34, 24);
		comboBox6.Size = size;
		this.cmbDefaDebtor.TabIndex = 11;
		this.cmbIntPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbIntPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbIntPriority.FormattingEnabled = true;
		this.cmbIntPriority.Items.AddRange(new object[2] { "Interest First", "Principle First" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbIntPriority;
		location = new System.Drawing.Point(88, 69);
		comboBox7.Location = location;
		this.cmbIntPriority.Name = "cmbIntPriority";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbIntPriority;
		size = new System.Drawing.Size(120, 24);
		comboBox8.Size = size;
		this.cmbIntPriority.TabIndex = 14;
		this.cmbZero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbZero.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Y", "N" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbZero;
		location = new System.Drawing.Point(7, 140);
		comboBox9.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbZero;
		size = new System.Drawing.Size(34, 24);
		comboBox10.Size = size;
		this.cmbZero.TabIndex = 19;
		this.txtRemarks1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtRemarks1;
		location = new System.Drawing.Point(29, 48);
		textBox15.Location = location;
		this.txtRemarks1.MaxLength = 255;
		this.txtRemarks1.Name = "txtRemarks1";
		System.Windows.Forms.TextBox textBox16 = this.txtRemarks1;
		size = new System.Drawing.Size(368, 22);
		textBox16.Size = size;
		this.txtRemarks1.TabIndex = 20;
		this.cmbIntType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbIntType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbIntType.FormattingEnabled = true;
		this.cmbIntType.Items.AddRange(new object[2] { "Simple", "Compound" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbIntType;
		location = new System.Drawing.Point(88, 44);
		comboBox11.Location = location;
		this.cmbIntType.Name = "cmbIntType";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbIntType;
		size = new System.Drawing.Size(120, 24);
		comboBox12.Size = size;
		this.cmbIntType.TabIndex = 13;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(23, 22);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(65, 16);
		label2.Size = size;
		this.Label1.TabIndex = 35;
		this.Label1.Text = "Regn. No";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(3, 48);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(83, 16);
		label4.Size = size;
		this.Label2.TabIndex = 36;
		this.Label2.Text = "Bill / Receipt";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(28, 20);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(58, 16);
		label6.Size = size;
		this.Label3.TabIndex = 37;
		this.Label3.Text = "Voucher";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(6, 29);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(18, 16);
		label8.Size = size;
		this.Label4.TabIndex = 38;
		this.Label4.Text = "1.";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label9;
		location = new System.Drawing.Point(40, 25);
		label9.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label10 = this.Label9;
		size = new System.Drawing.Size(45, 16);
		label10.Size = size;
		this.Label9.TabIndex = 43;
		this.Label9.Text = "Name";
		this.txtAuthoLed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAuthoLed;
		location = new System.Drawing.Point(89, 22);
		textBox17.Location = location;
		this.txtAuthoLed.MaxLength = 80;
		this.txtAuthoLed.Name = "txtAuthoLed";
		System.Windows.Forms.TextBox textBox18 = this.txtAuthoLed;
		size = new System.Drawing.Size(178, 22);
		textBox18.Size = size;
		this.txtAuthoLed.TabIndex = 35;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(273, 25);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(53, 16);
		label12.Size = size;
		this.Label11.TabIndex = 46;
		this.Label11.Text = "Amount";
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label10;
		location = new System.Drawing.Point(48, 49);
		label13.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label14 = this.Label10;
		size = new System.Drawing.Size(40, 16);
		label14.Size = size;
		this.Label10.TabIndex = 47;
		this.Label10.Text = "Type";
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label12;
		location = new System.Drawing.Point(39, 72);
		label15.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label16 = this.Label12;
		size = new System.Drawing.Size(49, 16);
		label16.Size = size;
		this.Label12.TabIndex = 48;
		this.Label12.Text = "Priority";
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label13;
		location = new System.Drawing.Point(266, 28);
		label17.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label18 = this.Label13;
		size = new System.Drawing.Size(37, 16);
		label18.Size = size;
		this.Label13.TabIndex = 49;
		this.Label13.Text = "Rate";
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label14;
		location = new System.Drawing.Point(210, 63);
		label19.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label20 = this.Label14;
		size = new System.Drawing.Size(93, 16);
		label20.Size = size;
		this.Label14.TabIndex = 50;
		this.Label14.Text = "Rounded upto";
		this.cmbDefaCreditor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaCreditor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaCreditor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cmbDefaCreditor;
		location = new System.Drawing.Point(7, 82);
		comboBox13.Location = location;
		this.cmbDefaCreditor.Name = "cmbDefaCreditor";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbDefaCreditor;
		size = new System.Drawing.Size(34, 24);
		comboBox14.Size = size;
		this.cmbDefaCreditor.TabIndex = 12;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(11, 122);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 54;
		this.DataGridView1.Visible = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(28, 170);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(13, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 55;
		this.DataGridView2.Visible = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(28, 186);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(13, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 56;
		this.DataGridView3.Visible = false;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(11, 170);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(13, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 57;
		this.DataGridView4.Visible = false;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(11, 186);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(13, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 58;
		this.DataGridView5.Visible = false;
		this.lblId.AutoSize = true;
		this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.lblId;
		location = new System.Drawing.Point(8, 16);
		label21.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label22 = this.lblId;
		size = new System.Drawing.Size(15, 16);
		label22.Size = size;
		this.lblId.TabIndex = 59;
		this.lblId.Text = "0";
		this.lblId.Visible = false;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label5;
		location = new System.Drawing.Point(7, 50);
		label23.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label24 = this.Label5;
		size = new System.Drawing.Size(18, 16);
		label24.Size = size;
		this.Label5.TabIndex = 39;
		this.Label5.Text = "2.";
		this.grpVisible.Controls.Add(this.cmbDefaint);
		this.grpVisible.Controls.Add(this.lblId);
		this.grpVisible.Controls.Add(this.cmbDefaCash);
		this.grpVisible.Controls.Add(this.txtRemarks6);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.cmbDefaDebtor);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.cmbDefaCreditor);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.cmbZero);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(469, 365);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(50, 145);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 60;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.txtRemarks6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtRemarks6;
		location = new System.Drawing.Point(3, 170);
		textBox19.Location = location;
		this.txtRemarks6.MaxLength = 255;
		this.txtRemarks6.Name = "txtRemarks6";
		System.Windows.Forms.TextBox textBox20 = this.txtRemarks6;
		size = new System.Drawing.Size(10, 22);
		textBox20.Size = size;
		this.txtRemarks6.TabIndex = 90;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label6;
		location = new System.Drawing.Point(29, 48);
		label25.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label26 = this.Label6;
		size = new System.Drawing.Size(59, 16);
		label26.Size = size;
		this.Label6.TabIndex = 62;
		this.Label6.Text = "Address";
		this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtAddress;
		location = new System.Drawing.Point(91, 44);
		textBox21.Location = location;
		this.txtAddress.MaxLength = 255;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox22 = this.txtAddress;
		size = new System.Drawing.Size(330, 22);
		textBox22.Size = size;
		this.txtAddress.TabIndex = 2;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label7;
		location = new System.Drawing.Point(52, 152);
		label27.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label28 = this.Label7;
		size = new System.Drawing.Size(36, 16);
		label28.Size = size;
		this.Label7.TabIndex = 64;
		this.Label7.Text = "PAN";
		this.txtPAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtPAN;
		location = new System.Drawing.Point(91, 147);
		textBox23.Location = location;
		this.txtPAN.MaxLength = 50;
		this.txtPAN.Name = "txtPAN";
		System.Windows.Forms.TextBox textBox24 = this.txtPAN;
		size = new System.Drawing.Size(116, 22);
		textBox24.Size = size;
		this.txtPAN.TabIndex = 6;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label16;
		location = new System.Drawing.Point(39, 125);
		label29.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label30 = this.Label16;
		size = new System.Drawing.Size(49, 16);
		label30.Size = size;
		this.Label16.TabIndex = 68;
		this.Label16.Text = "GSTIN";
		this.txtSTNO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtSTNO;
		location = new System.Drawing.Point(91, 122);
		textBox25.Location = location;
		this.txtSTNO.MaxLength = 50;
		this.txtSTNO.Name = "txtSTNO";
		System.Windows.Forms.TextBox textBox26 = this.txtSTNO;
		size = new System.Drawing.Size(116, 22);
		textBox26.Size = size;
		this.txtSTNO.TabIndex = 5;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label17;
		location = new System.Drawing.Point(267, 150);
		label31.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label32 = this.Label17;
		size = new System.Drawing.Size(36, 16);
		label32.Size = size;
		this.Label17.TabIndex = 66;
		this.Label17.Text = "TAN";
		this.txtTAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox27 = this.txtTAN;
		location = new System.Drawing.Point(305, 147);
		textBox27.Location = location;
		this.txtTAN.MaxLength = 50;
		this.txtTAN.Name = "txtTAN";
		System.Windows.Forms.TextBox textBox28 = this.txtTAN;
		size = new System.Drawing.Size(116, 22);
		textBox28.Size = size;
		this.txtTAN.TabIndex = 9;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label8;
		location = new System.Drawing.Point(253, 125);
		label33.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label34 = this.Label8;
		size = new System.Drawing.Size(50, 16);
		label34.Size = size;
		this.Label8.TabIndex = 70;
		this.Label8.Text = "P.T.No";
		this.txtPTNO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox29 = this.txtPTNO;
		location = new System.Drawing.Point(305, 122);
		textBox29.Location = location;
		this.txtPTNO.MaxLength = 50;
		this.txtPTNO.Name = "txtPTNO";
		System.Windows.Forms.TextBox textBox30 = this.txtPTNO;
		size = new System.Drawing.Size(116, 22);
		textBox30.Size = size;
		this.txtPTNO.TabIndex = 8;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label18;
		location = new System.Drawing.Point(35, 23);
		label35.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label36 = this.Label18;
		size = new System.Drawing.Size(53, 16);
		label36.Size = size;
		this.Label18.TabIndex = 72;
		this.Label18.Text = "Method";
		this.cmbInterestMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbInterestMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbInterestMethod.FormattingEnabled = true;
		this.cmbInterestMethod.Items.AddRange(new object[2] { "Monthly", "Daywise" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbInterestMethod;
		location = new System.Drawing.Point(88, 19);
		comboBox15.Location = location;
		this.cmbInterestMethod.Name = "cmbInterestMethod";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbInterestMethod;
		size = new System.Drawing.Size(120, 24);
		comboBox16.Size = size;
		this.cmbInterestMethod.TabIndex = 12;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label19;
		location = new System.Drawing.Point(32, 74);
		label37.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label38 = this.Label19;
		size = new System.Drawing.Size(56, 16);
		label38.Size = size;
		this.Label19.TabIndex = 74;
		this.Label19.Text = "Email Id";
		this.txtMailId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.txtMailId;
		location = new System.Drawing.Point(91, 69);
		textBox31.Location = location;
		this.txtMailId.MaxLength = 80;
		this.txtMailId.Name = "txtMailId";
		System.Windows.Forms.TextBox textBox32 = this.txtMailId;
		size = new System.Drawing.Size(330, 22);
		textBox32.Size = size;
		this.txtMailId.TabIndex = 3;
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label20;
		location = new System.Drawing.Point(14, 100);
		label39.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label40 = this.Label20;
		size = new System.Drawing.Size(74, 16);
		label40.Size = size;
		this.Label20.TabIndex = 76;
		this.Label20.Text = "Contact No";
		this.txtContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox33 = this.txtContact;
		location = new System.Drawing.Point(91, 95);
		textBox33.Location = location;
		this.txtContact.MaxLength = 80;
		this.txtContact.Name = "txtContact";
		System.Windows.Forms.TextBox textBox34 = this.txtContact;
		size = new System.Drawing.Size(330, 22);
		textBox34.Size = size;
		this.txtContact.TabIndex = 4;
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label41 = this.Label15;
		location = new System.Drawing.Point(238, 178);
		label41.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label42 = this.Label15;
		size = new System.Drawing.Size(65, 16);
		label42.Size = size;
		this.Label15.TabIndex = 78;
		this.Label15.Text = "Message";
		this.txtMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox35 = this.txtMessage;
		location = new System.Drawing.Point(305, 175);
		textBox35.Location = location;
		this.txtMessage.MaxLength = 80;
		this.txtMessage.Name = "txtMessage";
		System.Windows.Forms.TextBox textBox36 = this.txtMessage;
		size = new System.Drawing.Size(116, 22);
		textBox36.Size = size;
		this.txtMessage.TabIndex = 10;
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label43 = this.Label21;
		location = new System.Drawing.Point(25, 178);
		label43.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label44 = this.Label21;
		size = new System.Drawing.Size(63, 16);
		label44.Size = size;
		this.Label21.TabIndex = 80;
		this.Label21.Text = "Area Unit";
		this.txtAreaUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox37 = this.txtAreaUnit;
		location = new System.Drawing.Point(91, 175);
		textBox37.Location = location;
		this.txtAreaUnit.MaxLength = 10;
		this.txtAreaUnit.Name = "txtAreaUnit";
		System.Windows.Forms.TextBox textBox38 = this.txtAreaUnit;
		size = new System.Drawing.Size(116, 22);
		textBox38.Size = size;
		this.txtAreaUnit.TabIndex = 7;
		this.txtAreaUnit.Text = "Sq.ft.";
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button1;
		location = new System.Drawing.Point(853, 519);
		button5.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button6 = this.Button1;
		size = new System.Drawing.Size(23, 30);
		button6.Size = size;
		this.Button1.TabIndex = 81;
		this.Button1.TabStop = false;
		this.Button1.Text = "&Calculator";
		this.Button1.UseVisualStyleBackColor = true;
		this.txtRemarks2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox39 = this.txtRemarks2;
		location = new System.Drawing.Point(29, 70);
		textBox39.Location = location;
		this.txtRemarks2.MaxLength = 255;
		this.txtRemarks2.Name = "txtRemarks2";
		System.Windows.Forms.TextBox textBox40 = this.txtRemarks2;
		size = new System.Drawing.Size(368, 22);
		textBox40.Size = size;
		this.txtRemarks2.TabIndex = 22;
		this.txtRemarks3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox41 = this.txtRemarks3;
		location = new System.Drawing.Point(29, 92);
		textBox41.Location = location;
		this.txtRemarks3.MaxLength = 255;
		this.txtRemarks3.Name = "txtRemarks3";
		System.Windows.Forms.TextBox textBox42 = this.txtRemarks3;
		size = new System.Drawing.Size(368, 22);
		textBox42.Size = size;
		this.txtRemarks3.TabIndex = 24;
		this.txtRemarks4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox43 = this.txtRemarks4;
		location = new System.Drawing.Point(29, 114);
		textBox43.Location = location;
		this.txtRemarks4.MaxLength = 255;
		this.txtRemarks4.Name = "txtRemarks4";
		System.Windows.Forms.TextBox textBox44 = this.txtRemarks4;
		size = new System.Drawing.Size(368, 22);
		textBox44.Size = size;
		this.txtRemarks4.TabIndex = 26;
		this.txtRemarks5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox45 = this.txtRemarks5;
		location = new System.Drawing.Point(29, 136);
		textBox45.Location = location;
		this.txtRemarks5.MaxLength = 255;
		this.txtRemarks5.Name = "txtRemarks5";
		System.Windows.Forms.TextBox textBox46 = this.txtRemarks5;
		size = new System.Drawing.Size(368, 22);
		textBox46.Size = size;
		this.txtRemarks5.TabIndex = 28;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label22;
		location = new System.Drawing.Point(7, 75);
		label45.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label46 = this.Label22;
		size = new System.Drawing.Size(18, 16);
		label46.Size = size;
		this.Label22.TabIndex = 86;
		this.Label22.Text = "3.";
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label47 = this.Label23;
		location = new System.Drawing.Point(7, 97);
		label47.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label48 = this.Label23;
		size = new System.Drawing.Size(18, 16);
		label48.Size = size;
		this.Label23.TabIndex = 87;
		this.Label23.Text = "4.";
		this.Label24.AutoSize = true;
		this.Label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label24;
		location = new System.Drawing.Point(7, 119);
		label49.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label50 = this.Label24;
		size = new System.Drawing.Size(18, 16);
		label50.Size = size;
		this.Label24.TabIndex = 88;
		this.Label24.Text = "5.";
		this.Label25.AutoSize = true;
		this.Label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label25;
		location = new System.Drawing.Point(7, 138);
		label51.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label52 = this.Label25;
		size = new System.Drawing.Size(18, 16);
		label52.Size = size;
		this.Label25.TabIndex = 89;
		this.Label25.Text = "6.";
		this.Label27.AutoSize = true;
		this.Label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label27;
		location = new System.Drawing.Point(7, 166);
		label53.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label54 = this.Label27;
		size = new System.Drawing.Size(111, 16);
		label54.Size = size;
		this.Label27.TabIndex = 93;
		this.Label27.Text = "Linewise Remark";
		this.cmbLinewiseRemark.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbLinewiseRemark.FormattingEnabled = true;
		this.cmbLinewiseRemark.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox17 = this.cmbLinewiseRemark;
		location = new System.Drawing.Point(128, 162);
		comboBox17.Location = location;
		this.cmbLinewiseRemark.Name = "cmbLinewiseRemark";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbLinewiseRemark;
		size = new System.Drawing.Size(55, 24);
		comboBox18.Size = size;
		this.cmbLinewiseRemark.TabIndex = 30;
		this.cmbLinewiseRemark.Text = "Yes";
		this.GroupBox1.Controls.Add(this.txtAddress);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.txtMailId);
		this.GroupBox1.Controls.Add(this.Label19);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.txtContact);
		this.GroupBox1.Controls.Add(this.Label21);
		this.GroupBox1.Controls.Add(this.Label15);
		this.GroupBox1.Controls.Add(this.txtMessage);
		this.GroupBox1.Controls.Add(this.txtPTNO);
		this.GroupBox1.Controls.Add(this.Label20);
		this.GroupBox1.Controls.Add(this.txtAreaUnit);
		this.GroupBox1.Controls.Add(this.Label16);
		this.GroupBox1.Controls.Add(this.txtSocRegnno);
		this.GroupBox1.Controls.Add(this.txtSTNO);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtTAN);
		this.GroupBox1.Controls.Add(this.txtPAN);
		this.GroupBox1.Controls.Add(this.Label17);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(22, 4);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(439, 205);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Society Details";
		this.GroupBox2.Controls.Add(this.cmbIntType);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.cmbInterestMethod);
		this.GroupBox2.Controls.Add(this.Label18);
		this.GroupBox2.Controls.Add(this.txtIntRate);
		this.GroupBox2.Controls.Add(this.cmbIntPriority);
		this.GroupBox2.Controls.Add(this.Label12);
		this.GroupBox2.Controls.Add(this.Label13);
		this.GroupBox2.Controls.Add(this.txtIntRounded);
		this.GroupBox2.Controls.Add(this.Label14);
		this.GroupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(22, 210);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(439, 99);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 11;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Interest Setting Details";
		this.GroupBox3.Controls.Add(this.chkRemarkBold5);
		this.GroupBox3.Controls.Add(this.chkRemarkBold4);
		this.GroupBox3.Controls.Add(this.chkRemarkBold3);
		this.GroupBox3.Controls.Add(this.chkRemarkBold2);
		this.GroupBox3.Controls.Add(this.chkRemarkBold1);
		this.GroupBox3.Controls.Add(this.Label26);
		this.GroupBox3.Controls.Add(this.chkRemarkBold);
		this.GroupBox3.Controls.Add(this.txtRemarks);
		this.GroupBox3.Controls.Add(this.txtRemarks1);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.txtRemarks2);
		this.GroupBox3.Controls.Add(this.Label27);
		this.GroupBox3.Controls.Add(this.txtRemarks3);
		this.GroupBox3.Controls.Add(this.cmbLinewiseRemark);
		this.GroupBox3.Controls.Add(this.txtRemarks4);
		this.GroupBox3.Controls.Add(this.Label25);
		this.GroupBox3.Controls.Add(this.txtRemarks5);
		this.GroupBox3.Controls.Add(this.Label24);
		this.GroupBox3.Controls.Add(this.Label22);
		this.GroupBox3.Controls.Add(this.Label23);
		this.GroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(25, 318);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(436, 192);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 17;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Billing Remark (Coloum 1)";
		this.chkRemarkBold5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkRemarkBold5;
		location = new System.Drawing.Point(405, 141);
		checkBox.Location = location;
		this.chkRemarkBold5.Name = "chkRemarkBold5";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRemarkBold5;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkRemarkBold5.TabIndex = 29;
		this.chkRemarkBold5.UseVisualStyleBackColor = true;
		this.chkRemarkBold4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkRemarkBold4;
		location = new System.Drawing.Point(405, 119);
		checkBox3.Location = location;
		this.chkRemarkBold4.Name = "chkRemarkBold4";
		System.Windows.Forms.CheckBox checkBox4 = this.chkRemarkBold4;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkRemarkBold4.TabIndex = 27;
		this.chkRemarkBold4.UseVisualStyleBackColor = true;
		this.chkRemarkBold3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkRemarkBold3;
		location = new System.Drawing.Point(405, 97);
		checkBox5.Location = location;
		this.chkRemarkBold3.Name = "chkRemarkBold3";
		System.Windows.Forms.CheckBox checkBox6 = this.chkRemarkBold3;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkRemarkBold3.TabIndex = 25;
		this.chkRemarkBold3.UseVisualStyleBackColor = true;
		this.chkRemarkBold2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkRemarkBold2;
		location = new System.Drawing.Point(405, 75);
		checkBox7.Location = location;
		this.chkRemarkBold2.Name = "chkRemarkBold2";
		System.Windows.Forms.CheckBox checkBox8 = this.chkRemarkBold2;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkRemarkBold2.TabIndex = 23;
		this.chkRemarkBold2.UseVisualStyleBackColor = true;
		this.chkRemarkBold1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkRemarkBold1;
		location = new System.Drawing.Point(405, 52);
		checkBox9.Location = location;
		this.chkRemarkBold1.Name = "chkRemarkBold1";
		System.Windows.Forms.CheckBox checkBox10 = this.chkRemarkBold1;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chkRemarkBold1.TabIndex = 21;
		this.chkRemarkBold1.UseVisualStyleBackColor = true;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label26;
		location = new System.Drawing.Point(393, 9);
		label55.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label56 = this.Label26;
		size = new System.Drawing.Size(36, 16);
		label56.Size = size;
		this.Label26.TabIndex = 95;
		this.Label26.Text = "Bold";
		this.chkRemarkBold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkRemarkBold;
		location = new System.Drawing.Point(405, 29);
		checkBox11.Location = location;
		this.chkRemarkBold.Name = "chkRemarkBold";
		System.Windows.Forms.CheckBox checkBox12 = this.chkRemarkBold;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chkRemarkBold.TabIndex = 19;
		this.chkRemarkBold.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.txtVoucher_Signature);
		this.GroupBox4.Controls.Add(this.Label2);
		this.GroupBox4.Controls.Add(this.txtRec_Signature);
		this.GroupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(519, 3);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(436, 74);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 31;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Signature Details";
		this.GroupBox6.Controls.Add(this.chkBsBold6);
		this.GroupBox6.Controls.Add(this.chkBsBold5);
		this.GroupBox6.Controls.Add(this.chkBsBold4);
		this.GroupBox6.Controls.Add(this.chkBsBold3);
		this.GroupBox6.Controls.Add(this.chkBsBold2);
		this.GroupBox6.Controls.Add(this.Label37);
		this.GroupBox6.Controls.Add(this.chkBsBold1);
		this.GroupBox6.Controls.Add(this.txtRemarkBS1);
		this.GroupBox6.Controls.Add(this.txtRemarkBS2);
		this.GroupBox6.Controls.Add(this.Label38);
		this.GroupBox6.Controls.Add(this.Label39);
		this.GroupBox6.Controls.Add(this.txtRemarkBS3);
		this.GroupBox6.Controls.Add(this.txtRemarkBS4);
		this.GroupBox6.Controls.Add(this.txtRemarkBS5);
		this.GroupBox6.Controls.Add(this.Label41);
		this.GroupBox6.Controls.Add(this.txtRemarkBS6);
		this.GroupBox6.Controls.Add(this.Label42);
		this.GroupBox6.Controls.Add(this.Label43);
		this.GroupBox6.Controls.Add(this.Label44);
		this.GroupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(519, 137);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(436, 172);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 37;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Balance Sheet Footer";
		this.chkBsBold6.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkBsBold6;
		location = new System.Drawing.Point(405, 145);
		checkBox13.Location = location;
		this.chkBsBold6.Name = "chkBsBold6";
		System.Windows.Forms.CheckBox checkBox14 = this.chkBsBold6;
		size = new System.Drawing.Size(15, 14);
		checkBox14.Size = size;
		this.chkBsBold6.TabIndex = 49;
		this.chkBsBold6.UseVisualStyleBackColor = true;
		this.chkBsBold5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkBsBold5;
		location = new System.Drawing.Point(405, 123);
		checkBox15.Location = location;
		this.chkBsBold5.Name = "chkBsBold5";
		System.Windows.Forms.CheckBox checkBox16 = this.chkBsBold5;
		size = new System.Drawing.Size(15, 14);
		checkBox16.Size = size;
		this.chkBsBold5.TabIndex = 47;
		this.chkBsBold5.UseVisualStyleBackColor = true;
		this.chkBsBold4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkBsBold4;
		location = new System.Drawing.Point(405, 101);
		checkBox17.Location = location;
		this.chkBsBold4.Name = "chkBsBold4";
		System.Windows.Forms.CheckBox checkBox18 = this.chkBsBold4;
		size = new System.Drawing.Size(15, 14);
		checkBox18.Size = size;
		this.chkBsBold4.TabIndex = 45;
		this.chkBsBold4.UseVisualStyleBackColor = true;
		this.chkBsBold3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkBsBold3;
		location = new System.Drawing.Point(405, 79);
		checkBox19.Location = location;
		this.chkBsBold3.Name = "chkBsBold3";
		System.Windows.Forms.CheckBox checkBox20 = this.chkBsBold3;
		size = new System.Drawing.Size(15, 14);
		checkBox20.Size = size;
		this.chkBsBold3.TabIndex = 43;
		this.chkBsBold3.UseVisualStyleBackColor = true;
		this.chkBsBold2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkBsBold2;
		location = new System.Drawing.Point(405, 56);
		checkBox21.Location = location;
		this.chkBsBold2.Name = "chkBsBold2";
		System.Windows.Forms.CheckBox checkBox22 = this.chkBsBold2;
		size = new System.Drawing.Size(15, 14);
		checkBox22.Size = size;
		this.chkBsBold2.TabIndex = 41;
		this.chkBsBold2.UseVisualStyleBackColor = true;
		this.Label37.AutoSize = true;
		this.Label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label37;
		location = new System.Drawing.Point(393, 11);
		label57.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label58 = this.Label37;
		size = new System.Drawing.Size(36, 16);
		label58.Size = size;
		this.Label37.TabIndex = 95;
		this.Label37.Text = "Bold";
		this.chkBsBold1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkBsBold1;
		location = new System.Drawing.Point(405, 33);
		checkBox23.Location = location;
		this.chkBsBold1.Name = "chkBsBold1";
		System.Windows.Forms.CheckBox checkBox24 = this.chkBsBold1;
		size = new System.Drawing.Size(15, 14);
		checkBox24.Size = size;
		this.chkBsBold1.TabIndex = 39;
		this.chkBsBold1.UseVisualStyleBackColor = true;
		this.txtRemarkBS1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox47 = this.txtRemarkBS1;
		location = new System.Drawing.Point(29, 30);
		textBox47.Location = location;
		this.txtRemarkBS1.MaxLength = 255;
		this.txtRemarkBS1.Name = "txtRemarkBS1";
		System.Windows.Forms.TextBox textBox48 = this.txtRemarkBS1;
		size = new System.Drawing.Size(368, 22);
		textBox48.Size = size;
		this.txtRemarkBS1.TabIndex = 38;
		this.txtRemarkBS2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox49 = this.txtRemarkBS2;
		location = new System.Drawing.Point(29, 52);
		textBox49.Location = location;
		this.txtRemarkBS2.MaxLength = 255;
		this.txtRemarkBS2.Name = "txtRemarkBS2";
		System.Windows.Forms.TextBox textBox50 = this.txtRemarkBS2;
		size = new System.Drawing.Size(368, 22);
		textBox50.Size = size;
		this.txtRemarkBS2.TabIndex = 40;
		this.Label38.AutoSize = true;
		this.Label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label38;
		location = new System.Drawing.Point(6, 33);
		label59.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label60 = this.Label38;
		size = new System.Drawing.Size(18, 16);
		label60.Size = size;
		this.Label38.TabIndex = 38;
		this.Label38.Text = "1.";
		this.Label39.AutoSize = true;
		this.Label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label39;
		location = new System.Drawing.Point(7, 54);
		label61.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label62 = this.Label39;
		size = new System.Drawing.Size(18, 16);
		label62.Size = size;
		this.Label39.TabIndex = 39;
		this.Label39.Text = "2.";
		this.txtRemarkBS3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox51 = this.txtRemarkBS3;
		location = new System.Drawing.Point(29, 74);
		textBox51.Location = location;
		this.txtRemarkBS3.MaxLength = 255;
		this.txtRemarkBS3.Name = "txtRemarkBS3";
		System.Windows.Forms.TextBox textBox52 = this.txtRemarkBS3;
		size = new System.Drawing.Size(368, 22);
		textBox52.Size = size;
		this.txtRemarkBS3.TabIndex = 42;
		this.txtRemarkBS4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox53 = this.txtRemarkBS4;
		location = new System.Drawing.Point(29, 96);
		textBox53.Location = location;
		this.txtRemarkBS4.MaxLength = 255;
		this.txtRemarkBS4.Name = "txtRemarkBS4";
		System.Windows.Forms.TextBox textBox54 = this.txtRemarkBS4;
		size = new System.Drawing.Size(368, 22);
		textBox54.Size = size;
		this.txtRemarkBS4.TabIndex = 44;
		this.txtRemarkBS5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox55 = this.txtRemarkBS5;
		location = new System.Drawing.Point(29, 118);
		textBox55.Location = location;
		this.txtRemarkBS5.MaxLength = 255;
		this.txtRemarkBS5.Name = "txtRemarkBS5";
		System.Windows.Forms.TextBox textBox56 = this.txtRemarkBS5;
		size = new System.Drawing.Size(368, 22);
		textBox56.Size = size;
		this.txtRemarkBS5.TabIndex = 46;
		this.Label41.AutoSize = true;
		this.Label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label63 = this.Label41;
		location = new System.Drawing.Point(7, 142);
		label63.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label64 = this.Label41;
		size = new System.Drawing.Size(18, 16);
		label64.Size = size;
		this.Label41.TabIndex = 89;
		this.Label41.Text = "6.";
		this.txtRemarkBS6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox57 = this.txtRemarkBS6;
		location = new System.Drawing.Point(29, 140);
		textBox57.Location = location;
		this.txtRemarkBS6.MaxLength = 255;
		this.txtRemarkBS6.Name = "txtRemarkBS6";
		System.Windows.Forms.TextBox textBox58 = this.txtRemarkBS6;
		size = new System.Drawing.Size(368, 22);
		textBox58.Size = size;
		this.txtRemarkBS6.TabIndex = 48;
		this.Label42.AutoSize = true;
		this.Label42.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label65 = this.Label42;
		location = new System.Drawing.Point(7, 123);
		label65.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label66 = this.Label42;
		size = new System.Drawing.Size(18, 16);
		label66.Size = size;
		this.Label42.TabIndex = 88;
		this.Label42.Text = "5.";
		this.Label43.AutoSize = true;
		this.Label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label67 = this.Label43;
		location = new System.Drawing.Point(7, 79);
		label67.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label68 = this.Label43;
		size = new System.Drawing.Size(18, 16);
		label68.Size = size;
		this.Label43.TabIndex = 86;
		this.Label43.Text = "3.";
		this.Label44.AutoSize = true;
		this.Label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label69 = this.Label44;
		location = new System.Drawing.Point(7, 101);
		label69.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label70 = this.Label44;
		size = new System.Drawing.Size(18, 16);
		label70.Size = size;
		this.Label44.TabIndex = 87;
		this.Label44.Text = "4.";
		this.GroupBox5.Controls.Add(this.txtAuthoAmt);
		this.GroupBox5.Controls.Add(this.Label9);
		this.GroupBox5.Controls.Add(this.txtAuthoLed);
		this.GroupBox5.Controls.Add(this.Label11);
		this.GroupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(519, 81);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(436, 52);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 34;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Authorised Share Capital Details";
		this.GroupBox7.Controls.Add(this.Label36);
		this.GroupBox7.Controls.Add(this.cmbPrint2Columns);
		this.GroupBox7.Controls.Add(this.chkRemarkBold13);
		this.GroupBox7.Controls.Add(this.chkRemarkBold12);
		this.GroupBox7.Controls.Add(this.chkRemarkBold11);
		this.GroupBox7.Controls.Add(this.chkRemarkBold10);
		this.GroupBox7.Controls.Add(this.chkRemarkBold9);
		this.GroupBox7.Controls.Add(this.Label28);
		this.GroupBox7.Controls.Add(this.chkRemarkBold8);
		this.GroupBox7.Controls.Add(this.txtRemarks8);
		this.GroupBox7.Controls.Add(this.txtRemarks9);
		this.GroupBox7.Controls.Add(this.Label29);
		this.GroupBox7.Controls.Add(this.Label30);
		this.GroupBox7.Controls.Add(this.txtRemarks10);
		this.GroupBox7.Controls.Add(this.Label31);
		this.GroupBox7.Controls.Add(this.txtRemarks11);
		this.GroupBox7.Controls.Add(this.cmbLinewiseRemark2);
		this.GroupBox7.Controls.Add(this.txtRemarks12);
		this.GroupBox7.Controls.Add(this.Label32);
		this.GroupBox7.Controls.Add(this.txtRemarks13);
		this.GroupBox7.Controls.Add(this.Label33);
		this.GroupBox7.Controls.Add(this.Label34);
		this.GroupBox7.Controls.Add(this.Label35);
		this.GroupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(519, 317);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(436, 192);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 50;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Billing Remark (Coloum 2) Not Print on Half Page Bill";
		this.Label36.AutoSize = true;
		this.Label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label71 = this.Label36;
		location = new System.Drawing.Point(213, 165);
		label71.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label72 = this.Label36;
		size = new System.Drawing.Size(112, 16);
		label72.Size = size;
		this.Label36.TabIndex = 102;
		this.Label36.Text = "Print In 2 Columns";
		this.cmbPrint2Columns.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPrint2Columns.FormattingEnabled = true;
		this.cmbPrint2Columns.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox19 = this.cmbPrint2Columns;
		location = new System.Drawing.Point(334, 161);
		comboBox19.Location = location;
		this.cmbPrint2Columns.Name = "cmbPrint2Columns";
		System.Windows.Forms.ComboBox comboBox20 = this.cmbPrint2Columns;
		size = new System.Drawing.Size(55, 24);
		comboBox20.Size = size;
		this.cmbPrint2Columns.TabIndex = 64;
		this.cmbPrint2Columns.Text = "Yes";
		this.chkRemarkBold13.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chkRemarkBold13;
		location = new System.Drawing.Point(405, 141);
		checkBox25.Location = location;
		this.chkRemarkBold13.Name = "chkRemarkBold13";
		System.Windows.Forms.CheckBox checkBox26 = this.chkRemarkBold13;
		size = new System.Drawing.Size(15, 14);
		checkBox26.Size = size;
		this.chkRemarkBold13.TabIndex = 62;
		this.chkRemarkBold13.UseVisualStyleBackColor = true;
		this.chkRemarkBold12.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chkRemarkBold12;
		location = new System.Drawing.Point(405, 119);
		checkBox27.Location = location;
		this.chkRemarkBold12.Name = "chkRemarkBold12";
		System.Windows.Forms.CheckBox checkBox28 = this.chkRemarkBold12;
		size = new System.Drawing.Size(15, 14);
		checkBox28.Size = size;
		this.chkRemarkBold12.TabIndex = 60;
		this.chkRemarkBold12.UseVisualStyleBackColor = true;
		this.chkRemarkBold11.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox29 = this.chkRemarkBold11;
		location = new System.Drawing.Point(405, 97);
		checkBox29.Location = location;
		this.chkRemarkBold11.Name = "chkRemarkBold11";
		System.Windows.Forms.CheckBox checkBox30 = this.chkRemarkBold11;
		size = new System.Drawing.Size(15, 14);
		checkBox30.Size = size;
		this.chkRemarkBold11.TabIndex = 58;
		this.chkRemarkBold11.UseVisualStyleBackColor = true;
		this.chkRemarkBold10.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox31 = this.chkRemarkBold10;
		location = new System.Drawing.Point(405, 75);
		checkBox31.Location = location;
		this.chkRemarkBold10.Name = "chkRemarkBold10";
		System.Windows.Forms.CheckBox checkBox32 = this.chkRemarkBold10;
		size = new System.Drawing.Size(15, 14);
		checkBox32.Size = size;
		this.chkRemarkBold10.TabIndex = 56;
		this.chkRemarkBold10.UseVisualStyleBackColor = true;
		this.chkRemarkBold9.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox33 = this.chkRemarkBold9;
		location = new System.Drawing.Point(405, 52);
		checkBox33.Location = location;
		this.chkRemarkBold9.Name = "chkRemarkBold9";
		System.Windows.Forms.CheckBox checkBox34 = this.chkRemarkBold9;
		size = new System.Drawing.Size(15, 14);
		checkBox34.Size = size;
		this.chkRemarkBold9.TabIndex = 54;
		this.chkRemarkBold9.UseVisualStyleBackColor = true;
		this.Label28.AutoSize = true;
		this.Label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label73 = this.Label28;
		location = new System.Drawing.Point(393, 9);
		label73.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label74 = this.Label28;
		size = new System.Drawing.Size(36, 16);
		label74.Size = size;
		this.Label28.TabIndex = 95;
		this.Label28.Text = "Bold";
		this.chkRemarkBold8.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox35 = this.chkRemarkBold8;
		location = new System.Drawing.Point(405, 29);
		checkBox35.Location = location;
		this.chkRemarkBold8.Name = "chkRemarkBold8";
		System.Windows.Forms.CheckBox checkBox36 = this.chkRemarkBold8;
		size = new System.Drawing.Size(15, 14);
		checkBox36.Size = size;
		this.chkRemarkBold8.TabIndex = 52;
		this.chkRemarkBold8.UseVisualStyleBackColor = true;
		this.txtRemarks8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox59 = this.txtRemarks8;
		location = new System.Drawing.Point(29, 26);
		textBox59.Location = location;
		this.txtRemarks8.MaxLength = 255;
		this.txtRemarks8.Name = "txtRemarks8";
		System.Windows.Forms.TextBox textBox60 = this.txtRemarks8;
		size = new System.Drawing.Size(368, 22);
		textBox60.Size = size;
		this.txtRemarks8.TabIndex = 51;
		this.txtRemarks9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox61 = this.txtRemarks9;
		location = new System.Drawing.Point(29, 48);
		textBox61.Location = location;
		this.txtRemarks9.MaxLength = 255;
		this.txtRemarks9.Name = "txtRemarks9";
		System.Windows.Forms.TextBox textBox62 = this.txtRemarks9;
		size = new System.Drawing.Size(368, 22);
		textBox62.Size = size;
		this.txtRemarks9.TabIndex = 53;
		this.Label29.AutoSize = true;
		this.Label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label75 = this.Label29;
		location = new System.Drawing.Point(6, 29);
		label75.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label76 = this.Label29;
		size = new System.Drawing.Size(18, 16);
		label76.Size = size;
		this.Label29.TabIndex = 38;
		this.Label29.Text = "1.";
		this.Label30.AutoSize = true;
		this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label77 = this.Label30;
		location = new System.Drawing.Point(7, 50);
		label77.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label78 = this.Label30;
		size = new System.Drawing.Size(18, 16);
		label78.Size = size;
		this.Label30.TabIndex = 39;
		this.Label30.Text = "2.";
		this.txtRemarks10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox63 = this.txtRemarks10;
		location = new System.Drawing.Point(29, 70);
		textBox63.Location = location;
		this.txtRemarks10.MaxLength = 255;
		this.txtRemarks10.Name = "txtRemarks10";
		System.Windows.Forms.TextBox textBox64 = this.txtRemarks10;
		size = new System.Drawing.Size(368, 22);
		textBox64.Size = size;
		this.txtRemarks10.TabIndex = 55;
		this.Label31.AutoSize = true;
		this.Label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label79 = this.Label31;
		location = new System.Drawing.Point(7, 166);
		label79.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label80 = this.Label31;
		size = new System.Drawing.Size(111, 16);
		label80.Size = size;
		this.Label31.TabIndex = 93;
		this.Label31.Text = "Linewise Remark";
		this.txtRemarks11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox65 = this.txtRemarks11;
		location = new System.Drawing.Point(29, 92);
		textBox65.Location = location;
		this.txtRemarks11.MaxLength = 255;
		this.txtRemarks11.Name = "txtRemarks11";
		System.Windows.Forms.TextBox textBox66 = this.txtRemarks11;
		size = new System.Drawing.Size(368, 22);
		textBox66.Size = size;
		this.txtRemarks11.TabIndex = 57;
		this.cmbLinewiseRemark2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbLinewiseRemark2.FormattingEnabled = true;
		this.cmbLinewiseRemark2.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox21 = this.cmbLinewiseRemark2;
		location = new System.Drawing.Point(128, 162);
		comboBox21.Location = location;
		this.cmbLinewiseRemark2.Name = "cmbLinewiseRemark2";
		System.Windows.Forms.ComboBox comboBox22 = this.cmbLinewiseRemark2;
		size = new System.Drawing.Size(55, 24);
		comboBox22.Size = size;
		this.cmbLinewiseRemark2.TabIndex = 63;
		this.cmbLinewiseRemark2.Text = "Yes";
		this.txtRemarks12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox67 = this.txtRemarks12;
		location = new System.Drawing.Point(29, 114);
		textBox67.Location = location;
		this.txtRemarks12.MaxLength = 255;
		this.txtRemarks12.Name = "txtRemarks12";
		System.Windows.Forms.TextBox textBox68 = this.txtRemarks12;
		size = new System.Drawing.Size(368, 22);
		textBox68.Size = size;
		this.txtRemarks12.TabIndex = 59;
		this.Label32.AutoSize = true;
		this.Label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label81 = this.Label32;
		location = new System.Drawing.Point(7, 138);
		label81.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label82 = this.Label32;
		size = new System.Drawing.Size(18, 16);
		label82.Size = size;
		this.Label32.TabIndex = 89;
		this.Label32.Text = "6.";
		this.txtRemarks13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox69 = this.txtRemarks13;
		location = new System.Drawing.Point(29, 136);
		textBox69.Location = location;
		this.txtRemarks13.MaxLength = 255;
		this.txtRemarks13.Name = "txtRemarks13";
		System.Windows.Forms.TextBox textBox70 = this.txtRemarks13;
		size = new System.Drawing.Size(368, 22);
		textBox70.Size = size;
		this.txtRemarks13.TabIndex = 61;
		this.Label33.AutoSize = true;
		this.Label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label83 = this.Label33;
		location = new System.Drawing.Point(7, 119);
		label83.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label84 = this.Label33;
		size = new System.Drawing.Size(18, 16);
		label84.Size = size;
		this.Label33.TabIndex = 88;
		this.Label33.Text = "5.";
		this.Label34.AutoSize = true;
		this.Label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label85 = this.Label34;
		location = new System.Drawing.Point(7, 75);
		label85.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label86 = this.Label34;
		size = new System.Drawing.Size(18, 16);
		label86.Size = size;
		this.Label34.TabIndex = 86;
		this.Label34.Text = "3.";
		this.Label35.AutoSize = true;
		this.Label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label87 = this.Label35;
		location = new System.Drawing.Point(7, 97);
		label87.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label88 = this.Label35;
		size = new System.Drawing.Size(18, 16);
		label88.Size = size;
		this.Label35.TabIndex = 87;
		this.Label35.Text = "4.";
		this.txtsocmarname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		System.Windows.Forms.TextBox textBox71 = this.txtsocmarname;
		location = new System.Drawing.Point(9, 15);
		textBox71.Location = location;
		this.txtsocmarname.MaxLength = 80;
		this.txtsocmarname.Name = "txtsocmarname";
		System.Windows.Forms.TextBox textBox72 = this.txtsocmarname;
		size = new System.Drawing.Size(668, 22);
		textBox72.Size = size;
		this.txtsocmarname.TabIndex = 81;
		this.grpMarathi.Controls.Add(this.txtsocmarname);
		this.grpMarathi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox17 = this.grpMarathi;
		location = new System.Drawing.Point(27, 515);
		groupBox17.Location = location;
		this.grpMarathi.Name = "grpMarathi";
		System.Windows.Forms.GroupBox groupBox18 = this.grpMarathi;
		size = new System.Drawing.Size(686, 47);
		groupBox18.Size = size;
		this.grpMarathi.TabIndex = 73;
		this.grpMarathi.TabStop = false;
		this.grpMarathi.Text = "Society Marathi Name";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(984, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpMarathi);
		this.Controls.Add(this.GroupBox7);
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.GroupBox6);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Button1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocietyMaster";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society Master Update";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.grpMarathi.ResumeLayout(false);
		this.grpMarathi.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSocietyMaster_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSocietyMaster_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		if (Operators.CompareString(Constant.SocMarathi, "Y", false) == 0)
		{
			grpMarathi.Visible = true;
		}
		else
		{
			grpMarathi.Visible = false;
		}
		GetFillGrid();
		lblId.Text = DataGridView1.Rows[0].Cells[0].Value.ToString();
		txtSocRegnno.Text = DataGridView1.Rows[0].Cells[2].Value.ToString();
		cmbDefaCash.SelectedValue = DataGridView1.Rows[0].Cells[3].Value.ToString();
		cmbDefaint.SelectedValue = DataGridView1.Rows[0].Cells[4].Value.ToString();
		cmbDefaDebtor.SelectedValue = DataGridView1.Rows[0].Cells[5].Value.ToString();
		cmbDefaCreditor.SelectedValue = DataGridView1.Rows[0].Cells[6].Value.ToString();
		cmbIntType.Text = DataGridView1.Rows[0].Cells[7].Value.ToString();
		txtIntRate.Text = DataGridView1.Rows[0].Cells[8].Value.ToString();
		cmbIntPriority.Text = DataGridView1.Rows[0].Cells[9].Value.ToString();
		txtIntRounded.Text = DataGridView1.Rows[0].Cells[10].Value.ToString();
		txtRec_Signature.Text = DataGridView1.Rows[0].Cells[11].Value.ToString();
		txtVoucher_Signature.Text = DataGridView1.Rows[0].Cells[12].Value.ToString();
		txtRemarks.Text = DataGridView1.Rows[0].Cells[13].Value.ToString();
		txtRemarks1.Text = DataGridView1.Rows[0].Cells[14].Value.ToString();
		cmbZero.Text = DataGridView1.Rows[0].Cells[15].Value.ToString();
		txtAuthoLed.Text = DataGridView1.Rows[0].Cells[16].Value.ToString();
		txtAuthoAmt.Text = DataGridView1.Rows[0].Cells[17].Value.ToString();
		txtAddress.Text = DataGridView1.Rows[0].Cells[18].Value.ToString();
		txtPAN.Text = DataGridView1.Rows[0].Cells[19].Value.ToString();
		txtTAN.Text = DataGridView1.Rows[0].Cells[20].Value.ToString();
		txtSTNO.Text = DataGridView1.Rows[0].Cells[21].Value.ToString();
		txtPTNO.Text = DataGridView1.Rows[0].Cells[22].Value.ToString();
		txtMailId.Text = DataGridView1.Rows[0].Cells[23].Value.ToString();
		txtContact.Text = DataGridView1.Rows[0].Cells[24].Value.ToString();
		cmbInterestMethod.Text = DataGridView1.Rows[0].Cells[25].Value.ToString();
		txtMessage.Text = DataGridView1.Rows[0].Cells[26].Value.ToString();
		txtAreaUnit.Text = DataGridView1.Rows[0].Cells[27].Value.ToString();
		txtRemarks2.Text = DataGridView1.Rows[0].Cells[28].Value.ToString();
		txtRemarks3.Text = DataGridView1.Rows[0].Cells[29].Value.ToString();
		txtRemarks4.Text = DataGridView1.Rows[0].Cells[30].Value.ToString();
		txtRemarks5.Text = DataGridView1.Rows[0].Cells[31].Value.ToString();
		txtRemarks8.Text = DataGridView1.Rows[0].Cells[34].Value.ToString();
		txtRemarks9.Text = DataGridView1.Rows[0].Cells[35].Value.ToString();
		txtRemarks10.Text = DataGridView1.Rows[0].Cells[36].Value.ToString();
		txtRemarks11.Text = DataGridView1.Rows[0].Cells[37].Value.ToString();
		txtRemarks12.Text = DataGridView1.Rows[0].Cells[38].Value.ToString();
		txtRemarks13.Text = DataGridView1.Rows[0].Cells[39].Value.ToString();
		txtRemarkBS1.Text = DataGridView1.Rows[0].Cells[53].Value.ToString();
		txtRemarkBS2.Text = DataGridView1.Rows[0].Cells[54].Value.ToString();
		txtRemarkBS3.Text = DataGridView1.Rows[0].Cells[55].Value.ToString();
		txtRemarkBS4.Text = DataGridView1.Rows[0].Cells[56].Value.ToString();
		txtRemarkBS5.Text = DataGridView1.Rows[0].Cells[57].Value.ToString();
		txtRemarkBS6.Text = DataGridView1.Rows[0].Cells[58].Value.ToString();
		chkBsBold1.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[59].Value);
		chkBsBold2.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[60].Value);
		chkBsBold3.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[61].Value);
		chkBsBold4.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[62].Value);
		chkBsBold5.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[63].Value);
		chkBsBold6.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[64].Value);
		chkRemarkBold.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[40].Value);
		chkRemarkBold1.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[41].Value);
		chkRemarkBold2.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[42].Value);
		chkRemarkBold3.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[43].Value);
		chkRemarkBold4.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[44].Value);
		chkRemarkBold5.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[45].Value);
		chkRemarkBold8.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[47].Value);
		chkRemarkBold9.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[48].Value);
		chkRemarkBold10.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[49].Value);
		chkRemarkBold11.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[50].Value);
		chkRemarkBold12.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[51].Value);
		chkRemarkBold13.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[52].Value);
		cmbLinewiseRemark.Text = DataGridView1.Rows[0].Cells[33].Value.ToString();
		cmbLinewiseRemark2.Text = DataGridView1.Rows[0].Cells[79].Value.ToString();
		cmbPrint2Columns.Text = DataGridView1.Rows[0].Cells[77].Value.ToString();
		txtsocmarname.Text = DataGridView1.Rows[0].Cells[122].Value.ToString();
		txtSocRegnno.Focus();
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocGroup order by GrpName asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocGroup");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView3.DataSource = dataTable2;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		cmbDefaCash.DataSource = dataTable2;
		cmbDefaCash.DisplayMember = "GrpName";
		cmbDefaCash.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT * FROM SocGroup order by GrpName asc", oleDbConnection);
		DataTable dataTable3 = new DataTable("SocGroup");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		cmbDefaDebtor.DataSource = dataTable3;
		cmbDefaDebtor.DisplayMember = "GrpName";
		cmbDefaDebtor.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocGroup order by GrpName asc", oleDbConnection);
		DataTable dataTable4 = new DataTable("SocGroup");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView5.DataSource = dataTable4;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		cmbDefaCreditor.DataSource = dataTable4;
		cmbDefaCreditor.DisplayMember = "GrpName";
		cmbDefaCreditor.ValueMember = "SocGroupId";
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1) order by AccName asc", oleDbConnection);
		DataTable dataTable5 = new DataTable("SocAccountMain");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView2.DataSource = dataTable5;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		cmbDefaint.DataSource = dataTable5;
		cmbDefaint.DisplayMember = "AccName";
		cmbDefaint.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtAuthoAmt.Text))
		{
			Interaction.MsgBox((object)"Not a Numeric Value", (MsgBoxStyle)0, (object)null);
			txtAuthoAmt.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtIntRounded.Text))
		{
			Interaction.MsgBox((object)"Not a Numeric Value", (MsgBoxStyle)0, (object)null);
			txtIntRounded.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtIntRounded.Text))
		{
			Interaction.MsgBox((object)"Not a Numeric Value", (MsgBoxStyle)0, (object)null);
			txtIntRounded.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtIntRate.Text))
		{
			Interaction.MsgBox((object)"Not a Numeric Value", (MsgBoxStyle)0, (object)null);
			txtIntRate.Focus();
			return;
		}
		if (!((Operators.CompareString(cmbZero.Text, "Y", false) == 0) | (Operators.CompareString(cmbZero.Text, "N", false) == 0)))
		{
			Interaction.MsgBox((object)"Not a Valid Value", (MsgBoxStyle)0, (object)null);
			cmbZero.Focus();
			return;
		}
		if (!((Operators.CompareString(cmbIntType.Text, "Simple", false) == 0) | (Operators.CompareString(cmbIntType.Text, "Compound", false) == 0)))
		{
			Interaction.MsgBox((object)"Not a Valid Value", (MsgBoxStyle)0, (object)null);
			cmbIntType.Focus();
			return;
		}
		if (!((Operators.CompareString(cmbIntPriority.Text, "Interest First", false) == 0) | (Operators.CompareString(cmbIntPriority.Text, "Principle First", false) == 0)))
		{
			Interaction.MsgBox((object)"Not a Valid Value", (MsgBoxStyle)0, (object)null);
			cmbIntPriority.Focus();
			return;
		}
		if (!((Operators.CompareString(cmbInterestMethod.Text, "Monthly", false) == 0) | (Operators.CompareString(cmbInterestMethod.Text, "Daywise", false) == 0)))
		{
			Interaction.MsgBox((object)"Not a Valid Value", (MsgBoxStyle)0, (object)null);
			cmbInterestMethod.Focus();
			return;
		}
		txtsocmarname.Text = txtsocmarname.Text.ToString().Replace("'", "''");
		txtSocRegnno.Text = txtSocRegnno.Text.ToString().Replace("'", "''");
		txtRec_Signature.Text = txtRec_Signature.Text.ToString().Replace("'", "''");
		txtVoucher_Signature.Text = txtVoucher_Signature.Text.ToString().Replace("'", "''");
		txtRemarks.Text = txtRemarks.Text.ToString().Replace("'", "''");
		txtRemarks1.Text = txtRemarks1.Text.ToString().Replace("'", "''");
		txtAuthoLed.Text = txtAuthoLed.Text.ToString().Replace("'", "''");
		txtAddress.Text = txtAddress.Text.ToString().Replace("'", "''");
		txtPAN.Text = txtPAN.Text.ToString().Replace("'", "''");
		txtTAN.Text = txtTAN.Text.ToString().Replace("'", "''");
		txtSTNO.Text = txtSTNO.Text.ToString().Replace("'", "''");
		txtPTNO.Text = txtPTNO.Text.ToString().Replace("'", "''");
		txtMailId.Text = txtMailId.Text.ToString().Replace("'", "''");
		txtContact.Text = txtContact.Text.ToString().Replace("'", "''");
		txtMessage.Text = txtMessage.Text.ToString().Replace("'", "''");
		txtAreaUnit.Text = txtAreaUnit.Text.ToString().Replace("'", "''");
		txtRemarks2.Text = txtRemarks2.Text.ToString().Replace("'", "''");
		txtRemarks3.Text = txtRemarks3.Text.ToString().Replace("'", "''");
		txtRemarks4.Text = txtRemarks4.Text.ToString().Replace("'", "''");
		txtRemarks5.Text = txtRemarks5.Text.ToString().Replace("'", "''");
		txtRemarks8.Text = txtRemarks8.Text.ToString().Replace("'", "''");
		txtRemarks9.Text = txtRemarks9.Text.ToString().Replace("'", "''");
		txtRemarks10.Text = txtRemarks10.Text.ToString().Replace("'", "''");
		txtRemarks11.Text = txtRemarks11.Text.ToString().Replace("'", "''");
		txtRemarks12.Text = txtRemarks12.Text.ToString().Replace("'", "''");
		txtRemarks13.Text = txtRemarks13.Text.ToString().Replace("'", "''");
		txtRemarkBS1.Text = txtRemarkBS1.Text.ToString().Replace("'", "''");
		txtRemarkBS2.Text = txtRemarkBS2.Text.ToString().Replace("'", "''");
		txtRemarkBS3.Text = txtRemarkBS3.Text.ToString().Replace("'", "''");
		txtRemarkBS4.Text = txtRemarkBS4.Text.ToString().Replace("'", "''");
		txtRemarkBS5.Text = txtRemarkBS5.Text.ToString().Replace("'", "''");
		txtRemarkBS6.Text = txtRemarkBS6.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocInfo set SocRegnno = '" + txtSocRegnno.Text, " ', Socmarname = '"), ""), txtsocmarname.Text), " ', DefaCash = '"), ""), cmbDefaCash.SelectedValue), (object)"',Defaint = '"), (object)""), cmbDefaint.SelectedValue), (object)"',DefaDebtor = '"), (object)""), cmbDefaDebtor.SelectedValue), (object)"',DefaCreditor = '"), (object)""), cmbDefaCreditor.SelectedValue), (object)"',IntType = '"), (object)""), (object)cmbIntType.Text.Trim()), (object)"',IntRate = '"), (object)""), (object)txtIntRate.Text), (object)"',IntPriority = '"), (object)""), (object)cmbIntPriority.Text), (object)"',IntRounded = '"), (object)""), (object)Conversion.Val(txtIntRounded.Text)), (object)"',Rec_Signature = '"), (object)""), (object)txtRec_Signature.Text), (object)"',Voucher_Signature ='"), (object)""), (object)txtVoucher_Signature.Text), (object)"',Remarks = '"), (object)""), (object)txtRemarks.Text), (object)"',Remarks1 = '"), (object)""), (object)txtRemarks1.Text), (object)"',Zero = '"), (object)""), (object)cmbZero.Text), (object)"',AuthoLed = '"), (object)""), (object)txtAuthoLed.Text), (object)"',AuthoAmt = '"), (object)""), (object)Conversion.Val(txtAuthoAmt.Text)), (object)"',SocAddress = '"), (object)""), (object)txtAddress.Text), (object)"',PAN = '"), (object)""), (object)txtPAN.Text), (object)"',TAN = '"), (object)""), (object)txtTAN.Text), (object)"',STAX = '"), (object)""), (object)txtSTNO.Text), (object)"',PTAX = '"), (object)""), (object)txtPTNO.Text), (object)"',SocEmail = '"), (object)""), (object)txtMailId.Text), (object)"',SocTelephone = '"), (object)""), (object)txtContact.Text), (object)"',IntMethod = '"), (object)""), (object)cmbInterestMethod.Text), (object)"',SocMessage = '"), (object)""), (object)txtMessage.Text), (object)"',Areatype = '"), (object)""), (object)txtAreaUnit.Text), (object)"',Remarks2 = '"), (object)""), (object)txtRemarks2.Text), (object)"',Remarks3 = '"), (object)""), (object)txtRemarks3.Text), (object)"',Remarks4 = '"), (object)""), (object)txtRemarks4.Text), (object)"',Remarks5 = '"), (object)""), (object)txtRemarks5.Text), (object)"',Remarks7 = '"), (object)""), (object)cmbLinewiseRemark.Text), (object)"',Remarks8 = '"), (object)""), (object)txtRemarks8.Text), (object)"',Remarks9 = '"), (object)""), (object)txtRemarks9.Text), (object)"',Remarks10 = '"), (object)""), (object)txtRemarks10.Text), (object)"',Remarks11 = '"), (object)""), (object)txtRemarks11.Text), (object)"',Remarks12 = '"), (object)""), (object)txtRemarks12.Text), (object)"',Remarks13 = '"), (object)""), (object)txtRemarks13.Text), (object)"',RemarkCol2Linewise = '"), (object)""), (object)cmbLinewiseRemark2.Text), (object)"',RemarkColNo = '"), (object)""), (object)cmbPrint2Columns.Text), (object)"',Remarks1Bold = "), (object)""), (object)chkRemarkBold.Checked), (object)",Remarks2Bold = "), (object)""), (object)chkRemarkBold1.Checked), (object)",Remarks3Bold = "), (object)""), (object)chkRemarkBold2.Checked), (object)",Remarks4Bold = "), (object)""), (object)chkRemarkBold3.Checked), (object)",Remarks5Bold = "), (object)""), (object)chkRemarkBold4.Checked), (object)",Remarks6Bold = "), (object)""), (object)chkRemarkBold5.Checked), (object)",Remarks8Bold = "), (object)""), (object)chkRemarkBold8.Checked), (object)",Remarks9Bold = "), (object)""), (object)chkRemarkBold9.Checked), (object)",Remarks10Bold = "), (object)""), (object)chkRemarkBold10.Checked), (object)",Remarks11Bold = "), (object)""), (object)chkRemarkBold11.Checked), (object)",Remarks12Bold = "), (object)""), (object)chkRemarkBold12.Checked), (object)",Remarks13Bold = "), (object)""), (object)chkRemarkBold13.Checked), (object)",RemBS1 = '"), (object)""), (object)txtRemarkBS1.Text), (object)"',RemBS2 = '"), (object)""), (object)txtRemarkBS2.Text), (object)"',RemBS3 = '"), (object)""), (object)txtRemarkBS3.Text), (object)"',RemBS4 = '"), (object)""), (object)txtRemarkBS4.Text), (object)"',RemBS5 = '"), (object)""), (object)txtRemarkBS5.Text), (object)"',RemBS6 = '"), (object)""), (object)txtRemarkBS6.Text), (object)"',RemBS1Bold = "), (object)""), (object)chkBsBold1.Checked), (object)",RemBS2Bold = "), (object)""), (object)chkBsBold2.Checked), (object)",RemBS3Bold = "), (object)""), (object)chkBsBold3.Checked), (object)",RemBS4Bold = "), (object)""), (object)chkBsBold4.Checked), (object)",RemBS5Bold = "), (object)""), (object)chkBsBold5.Checked), (object)",RemBS6Bold = "), (object)""), (object)chkBsBold6.Checked), (object)" where SId ="), (object)Conversion.Val(lblId.Text)), (object)""));
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Constant.SocIntprio = cmbIntPriority.Text;
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtSocRegnno_KeyDown(object sender, KeyEventArgs e)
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
			txtMailId.Focus();
		}
	}

	private void txtMailId_KeyDown(object sender, KeyEventArgs e)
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
			txtSTNO.Focus();
		}
	}

	private void txtSTNO_KeyDown(object sender, KeyEventArgs e)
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
			txtAreaUnit.Focus();
		}
	}

	private void txtAreaUnit_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPTNO.Focus();
		}
	}

	private void txtPTNO_KeyDown(object sender, KeyEventArgs e)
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
			txtMessage.Focus();
		}
	}

	private void txtMessage_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbInterestMethod.Focus();
		}
	}

	private void cmbInterestMethod_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbIntType.Focus();
		}
	}

	private void cmbIntType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbIntPriority.Focus();
		}
	}

	private void cmbIntPriority_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntRate.Focus();
		}
	}

	private void txtIntRate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtIntRounded.Focus();
		}
	}

	private void txtIntRounded_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks.Focus();
		}
	}

	private void txtRemarks_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks1.Focus();
		}
	}

	private void chkRemarkBold_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks1.Focus();
		}
	}

	private void txtRemarks1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold1.Focus();
		}
	}

	private void chkRemarkBold1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks2.Focus();
		}
	}

	private void txtRemarks2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold2.Focus();
		}
	}

	private void chkRemarkBold2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks3.Focus();
		}
	}

	private void txtRemarks3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold3.Focus();
		}
	}

	private void chkRemarkBold3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks4.Focus();
		}
	}

	private void txtRemarks4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold4.Focus();
		}
	}

	private void chkRemarkBold4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks5.Focus();
		}
	}

	private void txtRemarks5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold5.Focus();
		}
	}

	private void chkRemarkBold5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbLinewiseRemark.Focus();
		}
	}

	private void cmbLinewiseRemark_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtVoucher_Signature.Focus();
		}
	}

	private void txtVoucher_Signature_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRec_Signature.Focus();
		}
	}

	private void txtRec_Signature_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAuthoLed.Focus();
		}
	}

	private void txtAuthoLed_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAuthoAmt.Focus();
		}
	}

	private void txtAuthoAmt_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarkBS1.Focus();
		}
	}

	private void txtRemarkBS1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkBsBold1.Focus();
		}
	}

	private void chkBsBold1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarkBS2.Focus();
		}
	}

	private void txtRemarkBS2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkBsBold2.Focus();
		}
	}

	private void chkBsBold2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarkBS3.Focus();
		}
	}

	private void txtRemarkBS3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkBsBold3.Focus();
		}
	}

	private void chkBsBold3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarkBS4.Focus();
		}
	}

	private void txtRemarkBS4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkBsBold4.Focus();
		}
	}

	private void chkBsBold4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarkBS5.Focus();
		}
	}

	private void txtRemarkBS5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkBsBold5.Focus();
		}
	}

	private void chkBsBold5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarkBS6.Focus();
		}
	}

	private void txtRemarkBS6_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkBsBold6.Focus();
		}
	}

	private void chkBsBold6_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks8.Focus();
		}
	}

	private void txtRemarks8_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold8.Focus();
		}
	}

	private void chkRemarkBold8_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks9.Focus();
		}
	}

	private void txtRemarks9_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold9.Focus();
		}
	}

	private void chkRemarkBold9_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks10.Focus();
		}
	}

	private void txtRemarks10_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold10.Focus();
		}
	}

	private void chkRemarkBold10_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks11.Focus();
		}
	}

	private void txtRemarks11_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold11.Focus();
		}
	}

	private void chkRemarkBold11_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks12.Focus();
		}
	}

	private void txtRemarks12_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold12.Focus();
		}
	}

	private void chkRemarkBold12_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks13.Focus();
		}
	}

	private void txtRemarks13_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold13.Focus();
		}
	}

	private void chkRemarkBold13_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbLinewiseRemark2.Focus();
		}
	}

	private void cmbLinewiseRemark2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbPrint2Columns.Focus();
		}
	}

	private void cmbPrint2Columns_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
