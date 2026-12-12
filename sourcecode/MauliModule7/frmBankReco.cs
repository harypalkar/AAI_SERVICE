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
public class frmBankReco : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("rb1")]
	private RadioButton _rb1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("GrpEnable1")]
	private GroupBox _GrpEnable1;

	[AccessedThroughProperty("GrpEnable2")]
	private GroupBox _GrpEnable2;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("rb3")]
	private RadioButton _rb3;

	[AccessedThroughProperty("cmbTranType")]
	private ComboBox _cmbTranType;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

	[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[AccessedThroughProperty("txtAmountTo")]
	private TextBox _txtAmountTo;

	[AccessedThroughProperty("txtAmountFrom")]
	private TextBox _txtAmountFrom;

	[AccessedThroughProperty("txtChqNo")]
	private TextBox _txtChqNo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtChqDate")]
	private TextBox _txtChqDate;

	[AccessedThroughProperty("txtBankName")]
	private TextBox _txtBankName;

	[AccessedThroughProperty("txtPerson")]
	private TextBox _txtPerson;

	[AccessedThroughProperty("txtParticular2")]
	private TextBox _txtParticular2;

	[AccessedThroughProperty("txtParticular3")]
	private TextBox _txtParticular3;

	[AccessedThroughProperty("txtParticular4")]
	private TextBox _txtParticular4;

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

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("cmbClearType")]
	private ComboBox _cmbClearType;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("grpSearch")]
	private GroupBox _grpSearch;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("Column29")]
	private DataGridViewTextBoxColumn _Column29;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("Column30")]
	private DataGridViewTextBoxColumn _Column30;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	private int cmpColumnNo;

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
			KeyEventHandler value3 = rb2_KeyDown;
			if (_rb2 != null)
			{
				_rb2.Click -= value2;
				_rb2.KeyDown -= value3;
			}
			_rb2 = value;
			if (_rb2 != null)
			{
				_rb2.Click += value2;
				_rb2.KeyDown += value3;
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
			KeyEventHandler value2 = rb1_KeyDown;
			if (_rb1 != null)
			{
				_rb1.KeyDown -= value2;
			}
			_rb1 = value;
			if (_rb1 != null)
			{
				_rb1.KeyDown += value2;
			}
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
			}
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
			_mtxtDate = value;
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

	internal virtual GroupBox GrpEnable1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpEnable1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpEnable1 = value;
		}
	}

	internal virtual GroupBox GrpEnable2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpEnable2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpEnable2 = value;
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

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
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

	internal virtual RadioButton rb3
	{
		[DebuggerNonUserCode]
		get
		{
			return _rb3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = rb3_KeyDown;
			EventHandler value3 = rb3_Click;
			if (_rb3 != null)
			{
				_rb3.KeyDown -= value2;
				_rb3.Click -= value3;
			}
			_rb3 = value;
			if (_rb3 != null)
			{
				_rb3.KeyDown += value2;
				_rb3.Click += value3;
			}
		}
	}

	internal virtual ComboBox cmbTranType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTranType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbTranType_KeyDown;
			if (_cmbTranType != null)
			{
				_cmbTranType.KeyDown -= value2;
			}
			_cmbTranType = value;
			if (_cmbTranType != null)
			{
				_cmbTranType.KeyDown += value2;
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
			DataGridViewCellEventHandler value2 = DataGridView3_CellEnter;
			DataGridViewCellValidatingEventHandler value3 = DataGridView3_CellValidating;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellEnter -= value2;
				_DataGridView3.CellValidating -= value3;
			}
			_DataGridView3 = value;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellEnter += value2;
				_DataGridView3.CellValidating += value3;
			}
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn9 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn10 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn14
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn15
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn15 = value;
		}
	}

	internal virtual TextBox txtAmountTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmountTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAmountTo_KeyDown;
			if (_txtAmountTo != null)
			{
				_txtAmountTo.KeyDown -= value2;
			}
			_txtAmountTo = value;
			if (_txtAmountTo != null)
			{
				_txtAmountTo.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtAmountFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmountFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAmountFrom_KeyDown;
			if (_txtAmountFrom != null)
			{
				_txtAmountFrom.KeyDown -= value2;
			}
			_txtAmountFrom = value;
			if (_txtAmountFrom != null)
			{
				_txtAmountFrom.KeyDown += value2;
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
			_txtChqDate = value;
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
			_txtBankName = value;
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
			_txtPerson = value;
		}
	}

	internal virtual TextBox txtParticular2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtParticular2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtParticular2 = value;
		}
	}

	internal virtual TextBox txtParticular3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtParticular3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtParticular3 = value;
		}
	}

	internal virtual TextBox txtParticular4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtParticular4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtParticular4 = value;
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

	internal virtual ComboBox cmbClearType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbClearType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbClearType_KeyDown;
			if (_cmbClearType != null)
			{
				_cmbClearType.KeyDown -= value2;
			}
			_cmbClearType = value;
			if (_cmbClearType != null)
			{
				_cmbClearType.KeyDown += value2;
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

	internal virtual GroupBox grpSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearch = value;
		}
	}

	internal virtual ComboBox cmbSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbSearch_SelectedIndexChanged;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged -= value2;
			}
			_cmbSearch = value;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox txtSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSearch_TextChanged;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged -= value2;
			}
			_txtSearch = value;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged += value2;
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

	internal virtual DataGridViewTextBoxColumn Column9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column9 = value;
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

	internal virtual DataGridViewTextBoxColumn Column17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column17 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column29 = value;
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

	internal virtual DataGridViewTextBoxColumn Column10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column10 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column15 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column16 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column30 = value;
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

	[DebuggerNonUserCode]
	public frmBankReco()
	{
		base.Load += frmBankReco_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmBankReco));
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rb3 = new System.Windows.Forms.RadioButton();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.rb1 = new System.Windows.Forms.RadioButton();
		this.btnPrint = new System.Windows.Forms.Button();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.GrpEnable1 = new System.Windows.Forms.GroupBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.cmbClearType = new System.Windows.Forms.ComboBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtAmountTo = new System.Windows.Forms.TextBox();
		this.txtAmountFrom = new System.Windows.Forms.TextBox();
		this.txtChqNo = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbTranType = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnOk = new System.Windows.Forms.Button();
		this.GrpEnable2 = new System.Windows.Forms.GroupBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.txtChqDate = new System.Windows.Forms.TextBox();
		this.txtBankName = new System.Windows.Forms.TextBox();
		this.txtPerson = new System.Windows.Forms.TextBox();
		this.txtParticular2 = new System.Windows.Forms.TextBox();
		this.txtParticular3 = new System.Windows.Forms.TextBox();
		this.txtParticular4 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpSearch = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column30 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GrpEnable1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GrpEnable2.SuspendLayout();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpSearch.SuspendLayout();
		this.SuspendLayout();
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCashbank;
		System.Drawing.Point location = new System.Drawing.Point(71, 31);
		comboBox.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCashbank;
		System.Drawing.Size size = new System.Drawing.Size(188, 24);
		comboBox2.Size = size;
		this.cmbCashbank.TabIndex = 1;
		this.GroupBox1.Controls.Add(this.rb3);
		this.GroupBox1.Controls.Add(this.rb2);
		this.GroupBox1.Controls.Add(this.rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(137, 151);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(96, 106);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 7;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Period";
		this.rb3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb3;
		location = new System.Drawing.Point(22, 45);
		radioButton.Location = location;
		this.rb3.Name = "rb3";
		System.Windows.Forms.RadioButton radioButton2 = this.rb3;
		size = new System.Drawing.Size(48, 17);
		radioButton2.Size = size;
		this.rb3.TabIndex = 9;
		this.rb3.TabStop = true;
		this.rb3.Text = "&Upto";
		this.rb3.UseVisualStyleBackColor = true;
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rb2;
		location = new System.Drawing.Point(22, 74);
		radioButton3.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton4 = this.rb2;
		size = new System.Drawing.Size(67, 17);
		radioButton4.Size = size;
		this.rb2.TabIndex = 10;
		this.rb2.TabStop = true;
		this.rb2.Text = "&Selected";
		this.rb2.UseVisualStyleBackColor = true;
		this.rb1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rb1;
		location = new System.Drawing.Point(22, 17);
		radioButton5.Location = location;
		this.rb1.Name = "rb1";
		System.Windows.Forms.RadioButton radioButton6 = this.rb1;
		size = new System.Drawing.Size(36, 17);
		radioButton6.Size = size;
		this.rb1.TabIndex = 8;
		this.rb1.TabStop = true;
		this.rb1.Text = "A&ll";
		this.rb1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnPrint;
		location = new System.Drawing.Point(810, 391);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnPrint.TabIndex = 15;
		this.btnPrint.Text = "&Report Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(35, 4);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 13;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(40, 44);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 14;
		this.btnUpdate.Text = "&Save";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(135, 0);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 17);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 11;
		this.GrpEnable1.Controls.Add(this.Label13);
		this.GrpEnable1.Controls.Add(this.cmbClearType);
		this.GrpEnable1.Controls.Add(this.GroupBox2);
		this.GrpEnable1.Controls.Add(this.Label2);
		this.GrpEnable1.Controls.Add(this.cmbTranType);
		this.GrpEnable1.Controls.Add(this.Label1);
		this.GrpEnable1.Controls.Add(this.btnOk);
		this.GrpEnable1.Controls.Add(this.cmbCashbank);
		this.GrpEnable1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.GroupBox grpEnable = this.GrpEnable1;
		location = new System.Drawing.Point(719, 12);
		grpEnable.Location = location;
		this.GrpEnable1.Name = "GrpEnable1";
		System.Windows.Forms.GroupBox grpEnable2 = this.GrpEnable1;
		size = new System.Drawing.Size(267, 310);
		grpEnable2.Size = size;
		this.GrpEnable1.TabIndex = 0;
		this.GrpEnable1.TabStop = false;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label = this.Label13;
		location = new System.Drawing.Point(3, 114);
		label.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label2 = this.Label13;
		size = new System.Drawing.Size(72, 13);
		label2.Size = size;
		this.Label13.TabIndex = 21;
		this.Label13.Text = "Clearing Type";
		this.cmbClearType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbClearType.FormattingEnabled = true;
		this.cmbClearType.Items.AddRange(new object[2] { "Unclear", "All" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbClearType;
		location = new System.Drawing.Point(94, 109);
		comboBox3.Location = location;
		this.cmbClearType.Name = "cmbClearType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbClearType;
		size = new System.Drawing.Size(160, 24);
		comboBox4.Size = size;
		this.cmbClearType.TabIndex = 3;
		this.cmbClearType.Text = "Unclear";
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.txtAmountTo);
		this.GroupBox2.Controls.Add(this.txtAmountFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 151);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(128, 106);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Amount Range";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label6;
		location = new System.Drawing.Point(6, 62);
		label3.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label4 = this.Label6;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label6.TabIndex = 22;
		this.Label6.Text = "To";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(6, 31);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label5.TabIndex = 20;
		this.Label5.Text = "From";
		System.Windows.Forms.TextBox textBox = this.txtAmountTo;
		location = new System.Drawing.Point(40, 57);
		textBox.Location = location;
		this.txtAmountTo.Name = "txtAmountTo";
		System.Windows.Forms.TextBox textBox2 = this.txtAmountTo;
		size = new System.Drawing.Size(82, 20);
		textBox2.Size = size;
		this.txtAmountTo.TabIndex = 6;
		this.txtAmountTo.Text = "999999999.99";
		this.txtAmountTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtAmountFrom;
		location = new System.Drawing.Point(40, 28);
		textBox3.Location = location;
		this.txtAmountFrom.Name = "txtAmountFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtAmountFrom;
		size = new System.Drawing.Size(82, 20);
		textBox4.Size = size;
		this.txtAmountFrom.TabIndex = 5;
		this.txtAmountFrom.Text = "-999999999.99";
		this.txtAmountFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtChqNo;
		location = new System.Drawing.Point(119, 6);
		textBox5.Location = location;
		this.txtChqNo.Name = "txtChqNo";
		System.Windows.Forms.TextBox textBox6 = this.txtChqNo;
		size = new System.Drawing.Size(10, 20);
		textBox6.Size = size;
		this.txtChqNo.TabIndex = 11;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(13, 9);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(64, 13);
		label8.Size = size;
		this.Label4.TabIndex = 18;
		this.Label4.Text = "Cheque No.";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(3, 75);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(90, 13);
		label10.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "Transaction Type";
		this.cmbTranType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbTranType.FormattingEnabled = true;
		this.cmbTranType.Items.AddRange(new object[7] { "All Transaction", "Member Receipt", "Member Adjustment", "Receipt", "Payment", "Contra", "Openig Reco Transaction" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbTranType;
		location = new System.Drawing.Point(94, 70);
		comboBox5.Location = location;
		this.cmbTranType.Name = "cmbTranType";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbTranType;
		size = new System.Drawing.Size(160, 24);
		comboBox6.Size = size;
		this.cmbTranType.TabIndex = 2;
		this.cmbTranType.Text = "All Transaction";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(3, 36);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(65, 13);
		label12.Size = size;
		this.Label1.TabIndex = 15;
		this.Label1.Text = "Select Bank";
		System.Windows.Forms.Button button5 = this.btnOk;
		location = new System.Drawing.Point(91, 263);
		button5.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button6 = this.btnOk;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnOk.TabIndex = 12;
		this.btnOk.Text = "&Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		this.GrpEnable2.Controls.Add(this.btnExit);
		this.GrpEnable2.Controls.Add(this.btnUpdate);
		System.Windows.Forms.GroupBox grpEnable3 = this.GrpEnable2;
		location = new System.Drawing.Point(719, 433);
		grpEnable3.Location = location;
		this.GrpEnable2.Name = "GrpEnable2";
		System.Windows.Forms.GroupBox grpEnable4 = this.GrpEnable2;
		size = new System.Drawing.Size(267, 94);
		grpEnable4.Size = size;
		this.GrpEnable2.TabIndex = 13;
		this.GrpEnable2.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(142, 44);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button8.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.mtxtDate);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.txtChqNo);
		this.grpVisible.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox5 = this.grpVisible;
		location = new System.Drawing.Point(797, 544);
		groupBox5.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox6 = this.grpVisible;
		size = new System.Drawing.Size(155, 26);
		groupBox6.Size = size;
		this.grpVisible.TabIndex = 16;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox2";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(135, 10);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 14;
		this.DataGridView3.AllowUserToAddRows = false;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView3.Columns.AddRange(this.Column1, this.Column8, this.Column9, this.Column5, this.Column6, this.Column2, this.Column17, this.Column29, this.Column7, this.Column10, this.Column11, this.Column15, this.Column16, this.Column30, this.Column3);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView3.DefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView3.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(-1, 1);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.RowHeadersVisible = false;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(684, 384);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 17;
		System.Windows.Forms.TextBox textBox7 = this.txtChqDate;
		location = new System.Drawing.Point(104, 398);
		textBox7.Location = location;
		this.txtChqDate.Name = "txtChqDate";
		this.txtChqDate.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtChqDate;
		size = new System.Drawing.Size(502, 20);
		textBox8.Size = size;
		this.txtChqDate.TabIndex = 18;
		this.txtChqDate.TabStop = false;
		System.Windows.Forms.TextBox textBox9 = this.txtBankName;
		location = new System.Drawing.Point(104, 424);
		textBox9.Location = location;
		this.txtBankName.Name = "txtBankName";
		this.txtBankName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtBankName;
		size = new System.Drawing.Size(502, 20);
		textBox10.Size = size;
		this.txtBankName.TabIndex = 19;
		this.txtBankName.TabStop = false;
		System.Windows.Forms.TextBox textBox11 = this.txtPerson;
		location = new System.Drawing.Point(104, 450);
		textBox11.Location = location;
		this.txtPerson.Name = "txtPerson";
		this.txtPerson.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtPerson;
		size = new System.Drawing.Size(502, 20);
		textBox12.Size = size;
		this.txtPerson.TabIndex = 20;
		this.txtPerson.TabStop = false;
		System.Windows.Forms.TextBox textBox13 = this.txtParticular2;
		location = new System.Drawing.Point(104, 476);
		textBox13.Location = location;
		this.txtParticular2.Name = "txtParticular2";
		this.txtParticular2.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtParticular2;
		size = new System.Drawing.Size(502, 20);
		textBox14.Size = size;
		this.txtParticular2.TabIndex = 21;
		this.txtParticular2.TabStop = false;
		System.Windows.Forms.TextBox textBox15 = this.txtParticular3;
		location = new System.Drawing.Point(104, 502);
		textBox15.Location = location;
		this.txtParticular3.Name = "txtParticular3";
		this.txtParticular3.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtParticular3;
		size = new System.Drawing.Size(502, 20);
		textBox16.Size = size;
		this.txtParticular3.TabIndex = 22;
		this.txtParticular3.TabStop = false;
		System.Windows.Forms.TextBox textBox17 = this.txtParticular4;
		location = new System.Drawing.Point(104, 528);
		textBox17.Location = location;
		this.txtParticular4.Name = "txtParticular4";
		this.txtParticular4.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtParticular4;
		size = new System.Drawing.Size(502, 20);
		textBox18.Size = size;
		this.txtParticular4.TabIndex = 23;
		this.txtParticular4.TabStop = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(20, 401);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(70, 13);
		label14.Size = size;
		this.Label7.TabIndex = 24;
		this.Label7.Text = "Cheque Date";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(20, 427);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(63, 13);
		label16.Size = size;
		this.Label8.TabIndex = 25;
		this.Label8.Text = "Bank Name";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label9;
		location = new System.Drawing.Point(20, 453);
		label17.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label18 = this.Label9;
		size = new System.Drawing.Size(40, 13);
		label18.Size = size;
		this.Label9.TabIndex = 26;
		this.Label9.Text = "Person";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label10;
		location = new System.Drawing.Point(20, 479);
		label19.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label20 = this.Label10;
		size = new System.Drawing.Size(51, 13);
		label20.Size = size;
		this.Label10.TabIndex = 27;
		this.Label10.Text = "Particular";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label11;
		location = new System.Drawing.Point(20, 505);
		label21.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label22 = this.Label11;
		size = new System.Drawing.Size(51, 13);
		label22.Size = size;
		this.Label11.TabIndex = 28;
		this.Label11.Text = "Particular";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label12;
		location = new System.Drawing.Point(20, 531);
		label23.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label24 = this.Label12;
		size = new System.Drawing.Size(51, 13);
		label24.Size = size;
		this.Label12.TabIndex = 29;
		this.Label12.Text = "Particular";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(632, 315);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.grpSearch.Controls.Add(this.cmbSearch);
		this.grpSearch.Controls.Add(this.txtSearch);
		this.grpSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox7 = this.grpSearch;
		location = new System.Drawing.Point(722, 328);
		groupBox7.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox8 = this.grpSearch;
		size = new System.Drawing.Size(264, 57);
		groupBox8.Size = size;
		this.grpSearch.TabIndex = 84;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[8] { "Cheque No.", "Cheque Date", "Bank Name", "Member Code", "Debit Amount", "Credit Amount", "Particular", "Particular1" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbSearch;
		location = new System.Drawing.Point(6, 19);
		comboBox7.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbSearch;
		size = new System.Drawing.Size(102, 21);
		comboBox8.Size = size;
		this.cmbSearch.TabIndex = 5;
		System.Windows.Forms.TextBox textBox19 = this.txtSearch;
		location = new System.Drawing.Point(134, 19);
		textBox19.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox20 = this.txtSearch;
		size = new System.Drawing.Size(102, 20);
		textBox20.Size = size;
		this.txtSearch.TabIndex = 6;
		this.DataGridViewTextBoxColumn1.Frozen = true;
		this.DataGridViewTextBoxColumn1.HeaderText = "Transaction Id";
		this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this.DataGridViewTextBoxColumn1.Visible = false;
		dataGridViewCellStyle3.Format = "d";
		dataGridViewCellStyle3.NullValue = null;
		this.DataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridViewTextBoxColumn2.Frozen = true;
		this.DataGridViewTextBoxColumn2.HeaderText = "Clearing Date";
		this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this.DataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn3.Frozen = true;
		this.DataGridViewTextBoxColumn3.HeaderText = "Type";
		this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this.DataGridViewTextBoxColumn3.Width = 70;
		dataGridViewCellStyle4.NullValue = null;
		this.DataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle4;
		this.DataGridViewTextBoxColumn4.Frozen = true;
		this.DataGridViewTextBoxColumn4.HeaderText = "No.";
		this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this.DataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle5.Format = "N2";
		dataGridViewCellStyle5.NullValue = null;
		this.DataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridViewTextBoxColumn5.Frozen = true;
		this.DataGridViewTextBoxColumn5.HeaderText = "Date";
		this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this.DataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn6.Frozen = true;
		this.DataGridViewTextBoxColumn6.HeaderText = "Member Code";
		this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this.DataGridViewTextBoxColumn6.Width = 70;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle6.Format = "N2";
		dataGridViewCellStyle6.NullValue = null;
		this.DataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle6;
		this.DataGridViewTextBoxColumn7.Frozen = true;
		this.DataGridViewTextBoxColumn7.HeaderText = "Debit";
		this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this.DataGridViewTextBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn7.Width = 70;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle7.Format = "N2";
		dataGridViewCellStyle7.NullValue = null;
		this.DataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridViewTextBoxColumn8.Frozen = true;
		this.DataGridViewTextBoxColumn8.HeaderText = "Credit";
		this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this.DataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn8.Width = 70;
		this.DataGridViewTextBoxColumn9.Frozen = true;
		this.DataGridViewTextBoxColumn9.HeaderText = "Cheque No.";
		this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
		this.DataGridViewTextBoxColumn10.HeaderText = "Cheque Date";
		this.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
		this.DataGridViewTextBoxColumn10.Visible = false;
		this.DataGridViewTextBoxColumn11.HeaderText = "Bank Name";
		this.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
		this.DataGridViewTextBoxColumn11.Visible = false;
		this.DataGridViewTextBoxColumn12.HeaderText = "Particular1";
		this.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
		this.DataGridViewTextBoxColumn12.Visible = false;
		this.DataGridViewTextBoxColumn13.HeaderText = "Particular2";
		this.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
		this.DataGridViewTextBoxColumn13.Visible = false;
		this.DataGridViewTextBoxColumn14.HeaderText = "Particular3";
		this.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
		this.DataGridViewTextBoxColumn14.Visible = false;
		this.DataGridViewTextBoxColumn15.HeaderText = "Particular4";
		this.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
		this.DataGridViewTextBoxColumn15.Visible = false;
		this.Column1.Frozen = true;
		this.Column1.HeaderText = "Transaction Id";
		this.Column1.Name = "Column1";
		this.Column1.Visible = false;
		dataGridViewCellStyle8.Format = "d";
		dataGridViewCellStyle8.NullValue = null;
		this.Column8.DefaultCellStyle = dataGridViewCellStyle8;
		this.Column8.Frozen = true;
		this.Column8.HeaderText = "Clearing Date";
		this.Column8.Name = "Column8";
		this.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column9.Frozen = true;
		this.Column9.HeaderText = "Date";
		this.Column9.Name = "Column9";
		this.Column9.Width = 70;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		dataGridViewCellStyle9.NullValue = null;
		this.Column5.DefaultCellStyle = dataGridViewCellStyle9;
		this.Column5.Frozen = true;
		this.Column5.HeaderText = "Debit";
		this.Column5.Name = "Column5";
		this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this.Column6.DefaultCellStyle = dataGridViewCellStyle10;
		this.Column6.Frozen = true;
		this.Column6.HeaderText = "Credit";
		this.Column6.Name = "Column6";
		this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column2.Frozen = true;
		this.Column2.HeaderText = "Type";
		this.Column2.Name = "Column2";
		this.Column2.Width = 70;
		dataGridViewCellStyle11.NullValue = null;
		this.Column17.DefaultCellStyle = dataGridViewCellStyle11;
		this.Column17.Frozen = true;
		this.Column17.HeaderText = "No.";
		this.Column17.Name = "Column17";
		this.Column17.Width = 70;
		this.Column29.Frozen = true;
		this.Column29.HeaderText = "Member Code";
		this.Column29.Name = "Column29";
		this.Column29.Width = 70;
		this.Column7.Frozen = true;
		this.Column7.HeaderText = "Cheque No.";
		this.Column7.Name = "Column7";
		this.Column10.HeaderText = "Cheque Date";
		this.Column10.Name = "Column10";
		this.Column10.Visible = false;
		this.Column11.HeaderText = "Bank Name";
		this.Column11.Name = "Column11";
		this.Column11.Visible = false;
		this.Column15.HeaderText = "Person";
		this.Column15.Name = "Column15";
		this.Column16.HeaderText = "Particular2";
		this.Column16.Name = "Column16";
		this.Column16.Visible = false;
		this.Column30.HeaderText = "Particular3";
		this.Column30.Name = "Column30";
		this.Column30.Visible = false;
		this.Column3.HeaderText = "Particular4";
		this.Column3.Name = "Column3";
		this.Column3.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.grpSearch);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtParticular4);
		this.Controls.Add(this.txtParticular3);
		this.Controls.Add(this.txtParticular2);
		this.Controls.Add(this.txtPerson);
		this.Controls.Add(this.txtBankName);
		this.Controls.Add(this.txtChqDate);
		this.Controls.Add(this.DataGridView3);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.GrpEnable2);
		this.Controls.Add(this.GrpEnable1);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBankReco";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Bank Reco";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GrpEnable1.ResumeLayout(false);
		this.GrpEnable1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GrpEnable2.ResumeLayout(false);
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpSearch.ResumeLayout(false);
		this.grpSearch.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmBankReco_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpSearch.Visible = false;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		GetFillCashCmb();
		GetFillMember();
		GrpEnable1.Enabled = true;
		btnUpdate.Enabled = false;
		btnPrint.Enabled = true;
		rb1.Checked = true;
		DataGridView1.DataSource = null;
		DataGridView1.ReadOnly = false;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.RowCount = 0;
	}

	public DataSet GetFillCashCmb()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		cmbCashbank.DataSource = dataTable;
		cmbCashbank.DisplayMember = "AccName";
		cmbCashbank.ValueMember = "SocAccountMainId";
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillMember()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocMember.* FROM SocMember order by MemCode asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtAmountFrom.Text))
		{
			Interaction.MsgBox((object)"Required Numeric Value", (MsgBoxStyle)0, (object)null);
			txtAmountFrom.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtAmountTo.Text))
		{
			Interaction.MsgBox((object)"Required Numeric Value", (MsgBoxStyle)0, (object)null);
			txtAmountTo.Focus();
			return;
		}
		GetFillGrid();
		btnPrint.Enabled = false;
		GrpEnable1.Enabled = false;
		btnUpdate.Enabled = true;
		DataGridView3.Focus();
		grpSearch.Visible = true;
	}

	private void rb2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigPeriodRange.ShowDialog();
		if (MyProject.Forms.frmDigPeriodRange.DialogResult == DialogResult.OK)
		{
			Constant.dateRangeFrom = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
			Constant.dateRangeto = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text.Length < 10)
			{
				Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			}
			if (MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text.Length < 10)
			{
				Constant.dateRangeto = Constant.socFYEND.ToString();
			}
			Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeFrom);
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		}
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeFrom);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeto);
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		if (Operators.CompareString(cmbTranType.Text, "All Transaction", false) == 0)
		{
			text = "";
		}
		if (Operators.CompareString(cmbTranType.Text, "Member Receipt", false) == 0)
		{
			text = "MRct";
		}
		if (Operators.CompareString(cmbTranType.Text, "Member Adjustment", false) == 0)
		{
			text = "MAdj";
		}
		if (Operators.CompareString(cmbTranType.Text, "Receipt", false) == 0)
		{
			text = "Rcpt";
		}
		if (Operators.CompareString(cmbTranType.Text, "Payment", false) == 0)
		{
			text = "Pymt";
		}
		if (Operators.CompareString(cmbTranType.Text, "Contra", false) == 0)
		{
			text = "Ctra";
		}
		if (Operators.CompareString(cmbTranType.Text, "Openig Reco Transaction", false) == 0)
		{
			text = "OpBr";
		}
		if (Operators.CompareString(txtChqNo.Text, "", false) == 0)
		{
			if (Operators.CompareString(text, "", false) == 0)
			{
				if (Operators.CompareString(cmbClearType.Text, "All", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.SocTranAmount >= " + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.SocTranAmount >= " + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.SocTranAmount >= " + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
				if (Operators.CompareString(cmbClearType.Text, "Unclear", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.SocTranAmount >= " + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.SocTranAmount >= " + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.SocTranAmount >= " + Conversions.ToString(Conversion.Val(txtAmountFrom.Text)), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
			}
			if (Operators.CompareString(text, "", false) != 0)
			{
				if (Operators.CompareString(cmbClearType.Text, "All", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
				if (Operators.CompareString(cmbClearType.Text, "Unclear", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
			}
		}
		else
		{
			if (Operators.CompareString(text, "", false) == 0)
			{
				if (Operators.CompareString(cmbClearType.Text, "All", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.ChqNo = '" + txtChqNo.Text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.ChqNo = '" + txtChqNo.Text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.ChqNo = '" + txtChqNo.Text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
				if (Operators.CompareString(cmbClearType.Text, "Unclear", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.ChqNo = '" + txtChqNo.Text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.ChqNo = '" + txtChqNo.Text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='Pymt' or  SocTran.SocTranType='Rcpt' or SocTran.SocTranType='Ctra' or SocTran.SocTranType='MRct' or SocTran.SocTranType='MAdj' or SocTran.SocTranType='OpBR') AND (SocTran.ChqNo = '" + txtChqNo.Text, "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
			}
			if (Operators.CompareString(text, "", false) != 0)
			{
				if (Operators.CompareString(cmbClearType.Text, "All", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.ChqNo = '"), txtChqNo.Text), "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.ChqNo = '"), txtChqNo.Text), "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.ChqNo = '"), txtChqNo.Text), "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
				if (Operators.CompareString(cmbClearType.Text, "Unclear", false) == 0)
				{
					if (rb1.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.ChqNo = '"), txtChqNo.Text), "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb2.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.ChqNo = '"), txtChqNo.Text), "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate >= #"), (object)Constant.dateRangeFrom), (object)"# and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
					if (rb3.Checked)
					{
						oleDbDataAdapter = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT SocTran.SocTranbcr, * FROM SocTran WHERE (SocTran.SocTranType='" + text, "') AND (SocTran.ChqNo = '"), txtChqNo.Text), "') AND (SocTran.SocTranAmount >= "), Conversions.ToString(Conversion.Val(txtAmountFrom.Text))), " AND SocTran.SocTranAmount <= "), Conversions.ToString(Conversion.Val(txtAmountTo.Text))), ") AND SocTran.SocAccountMainId="), cmbCashbank.SelectedValue), (object)" and SocTran.SocTranDate <= #"), (object)Constant.dateRangeto), (object)"# AND ((SocTran.SocTranbcr) Is Null) order by SocTran.SocTranDate,SocTran.SocTranType,SocTran.SocTranNo asc")), oleDbConnection);
					}
				}
			}
		}
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = false;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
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
				DataGridView1.Columns[num2].Visible = true;
				num2++;
			}
			DataGridView1.Columns[0].HeaderText = "Clearing Date";
			DataGridView1.Columns[7].HeaderText = "Vou.Type";
			DataGridView1.Columns[8].HeaderText = "Vou.No.";
			DataGridView1.Columns[9].HeaderText = "Vou.Date";
			DataGridView1.Columns[11].HeaderText = "Mem.Code";
			DataGridView1.Columns[14].HeaderText = "Amount Debit/Credit(-)";
			DataGridView1.Columns[16].HeaderText = "Chq.No.";
			DataGridView1.Columns[17].HeaderText = "Chq.Dt.";
			DataGridView1.Columns[18].HeaderText = "Bank Name";
			DataGridView1.Columns[19].HeaderText = "Particular";
			DataGridView1.Columns[20].HeaderText = "Particular";
			DataGridView1.Columns[21].HeaderText = "Particular";
			DataGridView1.Columns[22].HeaderText = "Particular";
			DataGridView1.Columns[0].Width = 70;
			DataGridView1.Columns[7].Width = 50;
			DataGridView1.Columns[8].Width = 50;
			DataGridView1.Columns[9].Width = 70;
			DataGridView1.Columns[11].Width = 70;
			DataGridView1.Columns[14].Width = 85;
			DataGridView1.Columns[16].Width = 70;
			DataGridView1.Columns[17].Width = 70;
			DataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			DataGridView3.RowCount = 0;
			int num5 = DataGridView1.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView3.Rows.Add();
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[1].Value);
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[0].Value);
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = DataGridView1.Rows[num6].Cells[9].Value.ToString().Substring(0, 10);
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[14].Value)) >= 0.0)
				{
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[14].Value);
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[14].Value)) < 0.0)
				{
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = Operators.NegateObject(DataGridView1.Rows[num6].Cells[14].Value);
				}
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[7].Value);
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[8].Value);
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[1].Value)))
				{
					DataGridView1.Rows[num6].Cells[1].Value = "";
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[11].Value)))
				{
					DataGridView1.Rows[num6].Cells[11].Value = "";
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[17].Value)))
				{
					DataGridView1.Rows[num6].Cells[17].Value = "";
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[18].Value)))
				{
					DataGridView1.Rows[num6].Cells[18].Value = "";
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[19].Value)))
				{
					DataGridView1.Rows[num6].Cells[19].Value = "";
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[20].Value)))
				{
					DataGridView1.Rows[num6].Cells[20].Value = "";
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[21].Value)))
				{
					DataGridView1.Rows[num6].Cells[21].Value = "";
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[22].Value)))
				{
					DataGridView1.Rows[num6].Cells[22].Value = "";
				}
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[11].Value);
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[16].Value);
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[17].Value);
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[18].Value);
				if (Operators.CompareString(DataGridView1.Rows[num6].Cells[7].Value.ToString(), "MRct", false) == 0)
				{
					string value = "";
					int num8 = DataGridView2.RowCount - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						if (Operators.CompareString(DataGridView2.Rows[num9].Cells[2].Value.ToString().Trim(), DataGridView1.Rows[num6].Cells[11].Value.ToString().Trim(), false) == 0)
						{
							value = DataGridView2.Rows[num9].Cells[9].Value.ToString().Trim();
						}
						num9++;
					}
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = value;
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[19].Value);
				}
				else
				{
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[19].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[22].Value);
				}
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[20].Value);
				DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num6].Cells[21].Value);
				num6++;
			}
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DataGridView3.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Information.IsDate(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[1].Value)))
				{
					int num5 = DataGridView1.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 <= num4)
						{
							if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num2].Cells[0].Value, DataGridView1.Rows[num6].Cells[1].Value, false))
							{
								DataGridView1.Rows[num6].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[1].Value);
							}
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					int num8 = DataGridView1.RowCount - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num2].Cells[0].Value, DataGridView1.Rows[num9].Cells[1].Value, false))
						{
							DataGridView1.Rows[num9].Cells[0].Value = "01/01/1810";
						}
						num9++;
					}
				}
				num2++;
			}
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			int num11 = DataGridView1.RowCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num4 = num11;
				if (num13 > num4)
				{
					break;
				}
				string cmdText;
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num12].Cells[0].Value)))
				{
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"UPDATE SocTran SET SocTran.SocTranbcr = Null WHERE SocTran.SocTranId=", DataGridView1.Rows[num12].Cells[1].Value), (object)""));
				}
				else if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num12].Cells[0].Value, (object)"01/01/1810", false))
				{
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"UPDATE SocTran SET SocTran.SocTranbcr = Null WHERE SocTran.SocTranId=", DataGridView1.Rows[num12].Cells[1].Value), (object)""));
				}
				else
				{
					mtxtDate.Text = DataGridView1.Rows[num12].Cells[0].Value.ToString();
					mtxtDate.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDate.Text);
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocTran set SocTranbcr = '" + mtxtDate.Text, "' where SocTranId ="), DataGridView1.Rows[num12].Cells[1].Value), (object)""));
				}
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				num12++;
			}
			Constant.dateRangeFrom = Constant.socFYSTART.ToString();
			Constant.dateRangeto = Constant.socFYEND.ToString();
			GetFillCashCmb();
			GrpEnable1.Enabled = true;
			btnUpdate.Enabled = false;
			btnPrint.Enabled = true;
			rb1.Checked = true;
			DataGridView1.DataSource = null;
			DataGridView1.ReadOnly = false;
			DataGridView1.RowHeadersVisible = false;
			DataGridView1.AllowUserToAddRows = false;
			DataGridView1.RowCount = 0;
			DataGridView3.RowCount = 0;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmReportBankReco.ShowDialog();
		MyProject.Forms.frmReportBankReco = null;
	}

	private void rb3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDigPeriodRangeUpto.ShowDialog();
		if (MyProject.Forms.frmDigPeriodRangeUpto.DialogResult == DialogResult.OK)
		{
			Constant.dateRangeto = MyProject.Forms.frmDigPeriodRangeUpto.mtxtDateTo.Text;
			if (MyProject.Forms.frmDigPeriodRangeUpto.mtxtDateTo.Text.Length < 10)
			{
				Constant.dateRangeto = Constant.socFYEND.ToString();
			}
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		}
	}

	private void DataGridView3_CellEnter(object sender, DataGridViewCellEventArgs e)
	{
		txtChqDate.Text = Conversions.ToString(DataGridView3.Rows[e.RowIndex].Cells[9].Value);
		txtBankName.Text = Conversions.ToString(DataGridView3.Rows[e.RowIndex].Cells[10].Value);
		txtPerson.Text = Conversions.ToString(DataGridView3.Rows[e.RowIndex].Cells[11].Value);
		txtParticular4.Text = Conversions.ToString(DataGridView3.Rows[e.RowIndex].Cells[14].Value);
		txtParticular2.Text = Conversions.ToString(DataGridView3.Rows[e.RowIndex].Cells[12].Value);
		txtParticular3.Text = Conversions.ToString(DataGridView3.Rows[e.RowIndex].Cells[13].Value);
	}

	private void DataGridView3_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		if (e.ColumnIndex != 1 || !Operators.ConditionalCompareObjectNotEqual(e.FormattedValue, (object)"", false))
		{
			return;
		}
		if (!Information.IsDate(RuntimeHelpers.GetObjectValue(e.FormattedValue)))
		{
			DataGridView3.Rows[e.RowIndex].ErrorText = "only date value.";
			e.Cancel = true;
			return;
		}
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.VdateRangeLower(Conversions.ToDate(e.FormattedValue)))
		{
			e.Cancel = true;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbCashbank_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbTranType.Focus();
		}
	}

	private void cmbTranType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbClearType.Focus();
		}
	}

	private void cmbClearType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAmountFrom.Focus();
		}
	}

	private void txtAmountFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAmountTo.Focus();
		}
	}

	private void txtAmountTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			rb1.Focus();
		}
	}

	private void rb1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			rb2.Focus();
		}
	}

	private void rb2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			rb3.Focus();
		}
	}

	private void rb3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtChqNo.Focus();
		}
	}

	private void txtChqNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 16;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 17;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 18;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 11;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 14;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 15;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 20;
		}
		if (cmbSearch.SelectedIndex == 7)
		{
			cmpColumnNo = 21;
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		checked
		{
			int num = DataGridView3.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Information.IsDate(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[1].Value)))
				{
					int num5 = DataGridView1.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 <= num4)
						{
							if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[num2].Cells[0].Value, DataGridView1.Rows[num6].Cells[1].Value, false))
							{
								DataGridView1.Rows[num6].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[1].Value);
							}
							num6++;
							continue;
						}
						break;
					}
				}
				num2++;
			}
			DataGridView3.RowCount = 0;
			if (Operators.CompareString(txtSearch.Text, "", false) == 0)
			{
				int num8 = DataGridView1.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					DataGridView3.Rows.Add();
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[1].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[0].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = DataGridView1.Rows[num9].Cells[9].Value.ToString().Substring(0, 10);
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[14].Value)) >= 0.0)
					{
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[14].Value);
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[14].Value)) < 0.0)
					{
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = Operators.NegateObject(DataGridView1.Rows[num9].Cells[14].Value);
					}
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[7].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[8].Value);
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[1].Value)))
					{
						DataGridView1.Rows[num9].Cells[1].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[11].Value)))
					{
						DataGridView1.Rows[num9].Cells[11].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[17].Value)))
					{
						DataGridView1.Rows[num9].Cells[17].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[18].Value)))
					{
						DataGridView1.Rows[num9].Cells[18].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[19].Value)))
					{
						DataGridView1.Rows[num9].Cells[19].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[20].Value)))
					{
						DataGridView1.Rows[num9].Cells[20].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[21].Value)))
					{
						DataGridView1.Rows[num9].Cells[21].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[22].Value)))
					{
						DataGridView1.Rows[num9].Cells[22].Value = "";
					}
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[11].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[16].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[17].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[18].Value);
					if (Operators.CompareString(DataGridView1.Rows[num9].Cells[7].Value.ToString(), "MRct", false) == 0)
					{
						string value = "";
						int num11 = DataGridView2.RowCount - 1;
						int num12 = 0;
						while (true)
						{
							int num13 = num12;
							num4 = num11;
							if (num13 > num4)
							{
								break;
							}
							if (Operators.CompareString(DataGridView2.Rows[num12].Cells[2].Value.ToString().Trim(), DataGridView1.Rows[num9].Cells[11].Value.ToString().Trim(), false) == 0)
							{
								value = DataGridView2.Rows[num12].Cells[9].Value.ToString().Trim();
							}
							num12++;
						}
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = value;
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[19].Value);
					}
					else
					{
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[19].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[22].Value);
					}
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[20].Value);
					DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num9].Cells[21].Value);
					num9++;
				}
				return;
			}
			int num14 = DataGridView1.RowCount - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				int num17 = Strings.Len(DataGridView1.Rows[num15].Cells[cmpColumnNo].Value.ToString().Trim());
				int num18 = 1;
				while (true)
				{
					int num19 = num18;
					num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView1.Rows[num15].Cells[cmpColumnNo].Value.ToString().Trim(), num18, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
					{
						DataGridView3.Rows.Add();
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[1].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[0].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[2].Value = DataGridView1.Rows[num15].Cells[9].Value.ToString().Substring(0, 10);
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[14].Value)) >= 0.0)
						{
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[14].Value);
						}
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[14].Value)) < 0.0)
						{
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[4].Value = Operators.NegateObject(DataGridView1.Rows[num15].Cells[14].Value);
						}
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[7].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[8].Value);
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[1].Value)))
						{
							DataGridView1.Rows[num15].Cells[1].Value = "";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[11].Value)))
						{
							DataGridView1.Rows[num15].Cells[11].Value = "";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[17].Value)))
						{
							DataGridView1.Rows[num15].Cells[17].Value = "";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[18].Value)))
						{
							DataGridView1.Rows[num15].Cells[18].Value = "";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[19].Value)))
						{
							DataGridView1.Rows[num15].Cells[19].Value = "";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[20].Value)))
						{
							DataGridView1.Rows[num15].Cells[20].Value = "";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[21].Value)))
						{
							DataGridView1.Rows[num15].Cells[21].Value = "";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[22].Value)))
						{
							DataGridView1.Rows[num15].Cells[22].Value = "";
						}
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[11].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[16].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[17].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[18].Value);
						if (Operators.CompareString(DataGridView1.Rows[num15].Cells[7].Value.ToString(), "MRct", false) == 0)
						{
							string value2 = "";
							int num20 = DataGridView2.RowCount - 1;
							int num21 = 0;
							while (true)
							{
								int num22 = num21;
								num4 = num20;
								if (num22 > num4)
								{
									break;
								}
								if (Operators.CompareString(DataGridView2.Rows[num21].Cells[2].Value.ToString().Trim(), DataGridView1.Rows[num15].Cells[11].Value.ToString().Trim(), false) == 0)
								{
									value2 = DataGridView2.Rows[num21].Cells[9].Value.ToString().Trim();
								}
								num21++;
							}
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = value2;
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[19].Value);
						}
						else
						{
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[19].Value);
							DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[22].Value);
						}
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[20].Value);
						DataGridView3.Rows[DataGridView3.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[21].Value);
					}
					num18++;
				}
				num15++;
			}
		}
	}
}
