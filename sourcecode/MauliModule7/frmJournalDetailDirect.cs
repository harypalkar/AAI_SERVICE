using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmJournalDetailDirect : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTranId")]
	private Label _lblTranId;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("lblMainGroupId")]
	private Label _lblMainGroupId;

	[AccessedThroughProperty("lblSubGroupId")]
	private Label _lblSubGroupId;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("lblGroupId")]
	private Label _lblGroupId;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtPart2")]
	private TextBox _txtPart2;

	[AccessedThroughProperty("txtPart3")]
	private TextBox _txtPart3;

	[AccessedThroughProperty("txtPart1")]
	private TextBox _txtPart1;

	[AccessedThroughProperty("lblAccountName")]
	private Label _lblAccountName;

	[AccessedThroughProperty("txtPerson")]
	private TextBox _txtPerson;

	[AccessedThroughProperty("txtBillNo")]
	private TextBox _txtBillNo;

	[AccessedThroughProperty("txtChqDate")]
	private TextBox _txtChqDate;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtChqNo")]
	private TextBox _txtChqNo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cmbDrCr")]
	private ComboBox _cmbDrCr;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("btnAddGrid")]
	private Button _btnAddGrid;

	[AccessedThroughProperty("btnUpdateGrid")]
	private Button _btnUpdateGrid;

	[AccessedThroughProperty("btnDeleteGrid")]
	private Button _btnDeleteGrid;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtCashBank")]
	private TextBox _txtCashBank;

	[AccessedThroughProperty("lblAccCode")]
	private Label _lblAccCode;

	[AccessedThroughProperty("GrpVisible")]
	private GroupBox _GrpVisible;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnDrTotal")]
	private Button _btnDrTotal;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnTotal")]
	private Button _btnTotal;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnCrTotal")]
	private Button _btnCrTotal;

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

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("lblTranNo")]
	private Label _lblTranNo;

	[AccessedThroughProperty("cmbPerson")]
	private ComboBox _cmbPerson;

	[AccessedThroughProperty("btnPerson")]
	private Button _btnPerson;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("btnDetail")]
	private Button _btnDetail;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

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
			_txtPart3 = value;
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
			DataGridViewCellEventHandler value2 = DataGridView1_CellDoubleClick;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick -= value2;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellDoubleClick += value2;
			}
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
			KeyEventHandler value2 = txtAccCode_KeyDown;
			EventHandler value3 = txtAccCode_Validated;
			if (_txtAccCode != null)
			{
				_txtAccCode.KeyDown -= value2;
				_txtAccCode.Validated -= value3;
			}
			_txtAccCode = value;
			if (_txtAccCode != null)
			{
				_txtAccCode.KeyDown += value2;
				_txtAccCode.Validated += value3;
			}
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
			KeyEventHandler value2 = cmbPerson_KeyDown;
			if (_cmbPerson != null)
			{
				_cmbPerson.KeyDown -= value2;
			}
			_cmbPerson = value;
			if (_cmbPerson != null)
			{
				_cmbPerson.KeyDown += value2;
			}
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

	[DebuggerNonUserCode]
	public frmJournalDetailDirect()
	{
		base.KeyDown += frmJournalDetailDirect_KeyDown;
		base.Load += frmJournalDetailDirect_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmJournalDetailDirect));
		this.lblTranId = new System.Windows.Forms.Label();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.btnList = new System.Windows.Forms.Button();
		this.lblMainGroupId = new System.Windows.Forms.Label();
		this.lblSubGroupId = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.lblGroupId = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtPart2 = new System.Windows.Forms.TextBox();
		this.txtPart3 = new System.Windows.Forms.TextBox();
		this.txtPart1 = new System.Windows.Forms.TextBox();
		this.lblAccountName = new System.Windows.Forms.Label();
		this.txtPerson = new System.Windows.Forms.TextBox();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.txtChqDate = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtChqNo = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnCrTotal = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnDrTotal = new System.Windows.Forms.Button();
		this.Label13 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnTotal = new System.Windows.Forms.Button();
		this.Label16 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtAccCode = new System.Windows.Forms.TextBox();
		this.cmbDrCr = new System.Windows.Forms.ComboBox();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.btnDeleteGrid = new System.Windows.Forms.Button();
		this.btnUpdateGrid = new System.Windows.Forms.Button();
		this.btnAddGrid = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtCashBank = new System.Windows.Forms.TextBox();
		this.lblAccCode = new System.Windows.Forms.Label();
		this.GrpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.lblTranNo = new System.Windows.Forms.Label();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnPerson = new System.Windows.Forms.Button();
		this.cmbPerson = new System.Windows.Forms.ComboBox();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btnDetail = new System.Windows.Forms.Button();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.GrpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.SuspendLayout();
		this.lblTranId.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTranId;
		System.Drawing.Point location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.lblTranId.Name = "lblTranId";
		System.Windows.Forms.Label label2 = this.lblTranId;
		System.Drawing.Size size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblTranId.TabIndex = 124;
		this.lblTranId.Text = "0";
		this.lblTranId.Visible = false;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView4;
		location = new System.Drawing.Point(3, 61);
		dataGridView.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView4;
		size = new System.Drawing.Size(18, 19);
		dataGridView2.Size = size;
		this.DataGridView4.TabIndex = 118;
		this.btnList.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnList;
		location = new System.Drawing.Point(74, 25);
		button.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button2 = this.btnList;
		size = new System.Drawing.Size(21, 24);
		button2.Size = size;
		this.btnList.TabIndex = 2;
		this.btnList.Text = "&V";
		this.btnList.UseVisualStyleBackColor = false;
		this.lblMainGroupId.AutoSize = true;
		this.lblMainGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblMainGroupId;
		location = new System.Drawing.Point(40, 14);
		label3.Location = location;
		this.lblMainGroupId.Name = "lblMainGroupId";
		System.Windows.Forms.Label label4 = this.lblMainGroupId;
		size = new System.Drawing.Size(15, 16);
		label4.Size = size;
		this.lblMainGroupId.TabIndex = 128;
		this.lblMainGroupId.Text = "0";
		this.lblSubGroupId.AutoSize = true;
		this.lblSubGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblSubGroupId;
		location = new System.Drawing.Point(16, 14);
		label5.Location = location;
		this.lblSubGroupId.Name = "lblSubGroupId";
		System.Windows.Forms.Label label6 = this.lblSubGroupId;
		size = new System.Drawing.Size(15, 16);
		label6.Size = size;
		this.lblSubGroupId.TabIndex = 125;
		this.lblSubGroupId.Text = "0";
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label11;
		location = new System.Drawing.Point(20, 468);
		label7.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label8 = this.Label11;
		size = new System.Drawing.Size(64, 16);
		label8.Size = size;
		this.Label11.TabIndex = 123;
		this.Label11.Text = "Particular";
		this.lblGroupId.AutoSize = true;
		this.lblGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblGroupId;
		location = new System.Drawing.Point(28, 15);
		label9.Location = location;
		this.lblGroupId.Name = "lblGroupId";
		System.Windows.Forms.Label label10 = this.lblGroupId;
		size = new System.Drawing.Size(15, 16);
		label10.Size = size;
		this.lblGroupId.TabIndex = 127;
		this.lblGroupId.Text = "0";
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label10;
		location = new System.Drawing.Point(20, 512);
		label11.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label12 = this.Label10;
		size = new System.Drawing.Size(91, 16);
		label12.Size = size;
		this.Label10.TabIndex = 122;
		this.Label10.Text = "Person Name";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label9;
		location = new System.Drawing.Point(357, 440);
		label13.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label14 = this.Label9;
		size = new System.Drawing.Size(50, 16);
		label14.Size = size;
		this.Label9.TabIndex = 121;
		this.Label9.Text = "Bill No.";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(202, 440);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(64, 16);
		label16.Size = size;
		this.Label8.TabIndex = 120;
		this.Label8.Text = "Chq.Date";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label7;
		location = new System.Drawing.Point(20, 442);
		label17.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label18 = this.Label7;
		size = new System.Drawing.Size(56, 16);
		label18.Size = size;
		this.Label7.TabIndex = 116;
		this.Label7.Text = "Chq.No.";
		this.txtPart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtPart2;
		location = new System.Drawing.Point(113, 485);
		textBox.Location = location;
		this.txtPart2.MaxLength = 80;
		this.txtPart2.Name = "txtPart2";
		System.Windows.Forms.TextBox textBox2 = this.txtPart2;
		size = new System.Drawing.Size(377, 22);
		textBox2.Size = size;
		this.txtPart2.TabIndex = 11;
		System.Windows.Forms.TextBox textBox3 = this.txtPart3;
		location = new System.Drawing.Point(24, 35);
		textBox3.Location = location;
		this.txtPart3.Name = "txtPart3";
		System.Windows.Forms.TextBox textBox4 = this.txtPart3;
		size = new System.Drawing.Size(19, 20);
		textBox4.Size = size;
		this.txtPart3.TabIndex = 110;
		this.txtPart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtPart1;
		location = new System.Drawing.Point(113, 462);
		textBox5.Location = location;
		this.txtPart1.MaxLength = 80;
		this.txtPart1.Name = "txtPart1";
		System.Windows.Forms.TextBox textBox6 = this.txtPart1;
		size = new System.Drawing.Size(377, 22);
		textBox6.Size = size;
		this.txtPart1.TabIndex = 10;
		this.lblAccountName.AutoSize = true;
		this.lblAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.lblAccountName;
		location = new System.Drawing.Point(100, 30);
		label19.Location = location;
		this.lblAccountName.Name = "lblAccountName";
		System.Windows.Forms.Label label20 = this.lblAccountName;
		size = new System.Drawing.Size(148, 16);
		label20.Size = size;
		this.lblAccountName.TabIndex = 99;
		this.lblAccountName.Text = "<- Click For Account List";
		this.txtPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtPerson;
		location = new System.Drawing.Point(37, 29);
		textBox7.Location = location;
		this.txtPerson.MaxLength = 80;
		this.txtPerson.Name = "txtPerson";
		System.Windows.Forms.TextBox textBox8 = this.txtPerson;
		size = new System.Drawing.Size(21, 22);
		textBox8.Size = size;
		this.txtPerson.TabIndex = 12;
		this.txtBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtBillNo;
		location = new System.Drawing.Point(411, 436);
		textBox9.Location = location;
		this.txtBillNo.MaxLength = 80;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox10 = this.txtBillNo;
		size = new System.Drawing.Size(78, 22);
		textBox10.Size = size;
		this.txtBillNo.TabIndex = 9;
		this.txtChqDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtChqDate;
		location = new System.Drawing.Point(271, 438);
		textBox11.Location = location;
		this.txtChqDate.MaxLength = 20;
		this.txtChqDate.Name = "txtChqDate";
		System.Windows.Forms.TextBox textBox12 = this.txtChqDate;
		size = new System.Drawing.Size(78, 22);
		textBox12.Size = size;
		this.txtChqDate.TabIndex = 8;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label6;
		location = new System.Drawing.Point(405, 10);
		label21.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label22 = this.Label6;
		size = new System.Drawing.Size(53, 16);
		label22.Size = size;
		this.Label6.TabIndex = 76;
		this.Label6.Text = "Amount";
		this.txtChqNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtChqNo;
		location = new System.Drawing.Point(113, 439);
		textBox13.Location = location;
		this.txtChqNo.MaxLength = 25;
		this.txtChqNo.Name = "txtChqNo";
		System.Windows.Forms.TextBox textBox14 = this.txtChqNo;
		size = new System.Drawing.Size(78, 22);
		textBox14.Size = size;
		this.txtChqNo.TabIndex = 7;
		this.GroupBox1.Controls.Add(this.Panel3);
		this.GroupBox1.Controls.Add(this.Panel1);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(7, 74);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(572, 357);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.Panel3.BackColor = System.Drawing.SystemColors.Control;
		this.Panel3.Controls.Add(this.btnCrTotal);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(427, 305);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(104, 23);
		panel2.Size = size;
		this.Panel3.TabIndex = 143;
		this.btnCrTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnCrTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCrTotal.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button3 = this.btnCrTotal;
		location = new System.Drawing.Point(2, 1);
		button3.Location = location;
		this.btnCrTotal.Name = "btnCrTotal";
		System.Windows.Forms.Button button4 = this.btnCrTotal;
		size = new System.Drawing.Size(100, 22);
		button4.Size = size;
		this.btnCrTotal.TabIndex = 143;
		this.btnCrTotal.TabStop = false;
		this.btnCrTotal.Text = "0.00";
		this.btnCrTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnCrTotal.UseVisualStyleBackColor = true;
		this.Panel1.BackColor = System.Drawing.SystemColors.Control;
		this.Panel1.Controls.Add(this.btnDrTotal);
		this.Panel1.Controls.Add(this.Label13);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(61, 307);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(376, 23);
		panel4.Size = size;
		this.Panel1.TabIndex = 105;
		this.btnDrTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnDrTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDrTotal.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button5 = this.btnDrTotal;
		location = new System.Drawing.Point(267, 0);
		button5.Location = location;
		this.btnDrTotal.Name = "btnDrTotal";
		System.Windows.Forms.Button button6 = this.btnDrTotal;
		size = new System.Drawing.Size(100, 22);
		button6.Size = size;
		this.btnDrTotal.TabIndex = 142;
		this.btnDrTotal.TabStop = false;
		this.btnDrTotal.Text = "0.00";
		this.btnDrTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnDrTotal.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label13;
		location = new System.Drawing.Point(150, 3);
		label23.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label24 = this.Label13;
		size = new System.Drawing.Size(42, 16);
		label24.Size = size;
		this.Label13.TabIndex = 103;
		this.Label13.Text = "Total ";
		this.Panel2.BackColor = System.Drawing.SystemColors.Control;
		this.Panel2.Controls.Add(this.btnTotal);
		this.Panel2.Controls.Add(this.Label16);
		System.Windows.Forms.Panel panel5 = this.Panel2;
		location = new System.Drawing.Point(60, 328);
		panel5.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel6 = this.Panel2;
		size = new System.Drawing.Size(479, 25);
		panel6.Size = size;
		this.Panel2.TabIndex = 106;
		this.btnTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTotal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button7 = this.btnTotal;
		location = new System.Drawing.Point(370, 2);
		button7.Location = location;
		this.btnTotal.Name = "btnTotal";
		System.Windows.Forms.Button button8 = this.btnTotal;
		size = new System.Drawing.Size(100, 22);
		button8.Size = size;
		this.btnTotal.TabIndex = 141;
		this.btnTotal.TabStop = false;
		this.btnTotal.Text = "0.00";
		this.btnTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnTotal.UseVisualStyleBackColor = true;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label16;
		location = new System.Drawing.Point(150, 5);
		label25.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label26 = this.Label16;
		size = new System.Drawing.Size(93, 16);
		label26.Size = size;
		this.Label16.TabIndex = 101;
		this.Label16.Text = "Net Balance";
		this.GroupBox2.Controls.Add(this.txtAccCode);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.cmbDrCr);
		this.GroupBox2.Controls.Add(this.btnList);
		this.GroupBox2.Controls.Add(this.txtAmount);
		this.GroupBox2.Controls.Add(this.lblAccountName);
		this.GroupBox2.Controls.Add(this.btnDeleteGrid);
		this.GroupBox2.Controls.Add(this.btnUpdateGrid);
		this.GroupBox2.Controls.Add(this.btnAddGrid);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(0, 0);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(572, 66);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.txtAccCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtAccCode;
		location = new System.Drawing.Point(21, 26);
		textBox15.Location = location;
		this.txtAccCode.Name = "txtAccCode";
		System.Windows.Forms.TextBox textBox16 = this.txtAccCode;
		size = new System.Drawing.Size(56, 22);
		textBox16.Size = size;
		this.txtAccCode.TabIndex = 1;
		this.cmbDrCr.DisplayMember = "1";
		this.cmbDrCr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDrCr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDrCr.FormattingEnabled = true;
		this.cmbDrCr.Items.AddRange(new object[2] { "Dr.", "Cr." });
		System.Windows.Forms.ComboBox comboBox = this.cmbDrCr;
		location = new System.Drawing.Point(327, 26);
		comboBox.Location = location;
		this.cmbDrCr.Name = "cmbDrCr";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDrCr;
		size = new System.Drawing.Size(51, 24);
		comboBox2.Size = size;
		this.cmbDrCr.TabIndex = 3;
		this.cmbDrCr.ValueMember = "1";
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAmount;
		location = new System.Drawing.Point(384, 28);
		textBox17.Location = location;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox18 = this.txtAmount;
		size = new System.Drawing.Size(78, 22);
		textBox18.Size = size;
		this.txtAmount.TabIndex = 4;
		this.txtAmount.Text = "0";
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.btnDeleteGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnDeleteGrid;
		location = new System.Drawing.Point(516, 21);
		button9.Location = location;
		this.btnDeleteGrid.Name = "btnDeleteGrid";
		System.Windows.Forms.Button button10 = this.btnDeleteGrid;
		size = new System.Drawing.Size(50, 33);
		button10.Size = size;
		this.btnDeleteGrid.TabIndex = 6;
		this.btnDeleteGrid.Text = "&Delete";
		this.btnDeleteGrid.UseVisualStyleBackColor = true;
		this.btnUpdateGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnUpdateGrid;
		location = new System.Drawing.Point(466, 21);
		button11.Location = location;
		this.btnUpdateGrid.Name = "btnUpdateGrid";
		System.Windows.Forms.Button button12 = this.btnUpdateGrid;
		size = new System.Drawing.Size(50, 33);
		button12.Size = size;
		this.btnUpdateGrid.TabIndex = 5;
		this.btnUpdateGrid.Text = "Upda&te";
		this.btnUpdateGrid.UseVisualStyleBackColor = true;
		this.btnAddGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnAddGrid;
		location = new System.Drawing.Point(472, 22);
		button13.Location = location;
		this.btnAddGrid.Name = "btnAddGrid";
		System.Windows.Forms.Button button14 = this.btnAddGrid;
		size = new System.Drawing.Size(88, 33);
		button14.Size = size;
		this.btnAddGrid.TabIndex = 5;
		this.btnAddGrid.Text = "Click to Confirm";
		this.btnAddGrid.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView1.Columns.AddRange(this.Column1, this.Column2, this.Column3, this.Column4, this.Column5, this.Column6, this.Column7, this.Column8);
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(19, 72);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(533, 231);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 62;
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
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(27, 61);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(21, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 129;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(299, 532);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button16.Size = size;
		this.btnExit.TabIndex = 14;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(186, 532);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button18.Size = size;
		this.btnSave.TabIndex = 13;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label2;
		location = new System.Drawing.Point(20, 42);
		label27.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label28 = this.Label2;
		size = new System.Drawing.Size(82, 16);
		label28.Size = size;
		this.Label2.TabIndex = 114;
		this.Label2.Text = "Voucher No.";
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtNo;
		location = new System.Drawing.Point(110, 39);
		textBox19.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox20 = this.txtNo;
		size = new System.Drawing.Size(129, 22);
		textBox20.Size = size;
		this.txtNo.TabIndex = 0;
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(453, 38);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 1;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(405, 41);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		size = new System.Drawing.Size(37, 16);
		label30.Size = size;
		this.Label1.TabIndex = 113;
		this.Label1.Text = "Date";
		this.txtCashBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtCashBank;
		location = new System.Drawing.Point(6, 33);
		textBox21.Location = location;
		this.txtCashBank.Name = "txtCashBank";
		System.Windows.Forms.TextBox textBox22 = this.txtCashBank;
		size = new System.Drawing.Size(15, 22);
		textBox22.Size = size;
		this.txtCashBank.TabIndex = 130;
		this.txtCashBank.Text = "0";
		this.lblAccCode.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblAccCode;
		location = new System.Drawing.Point(6, 16);
		label31.Location = location;
		this.lblAccCode.Name = "lblAccCode";
		System.Windows.Forms.Label label32 = this.lblAccCode;
		size = new System.Drawing.Size(0, 13);
		label32.Size = size;
		this.lblAccCode.TabIndex = 131;
		this.lblAccCode.Visible = false;
		this.GrpVisible.Controls.Add(this.DataGridView6);
		this.GrpVisible.Controls.Add(this.DataGridView5);
		this.GrpVisible.Controls.Add(this.DataGridView2);
		this.GrpVisible.Controls.Add(this.lblTranNo);
		this.GrpVisible.Controls.Add(this.DataGridView9);
		this.GrpVisible.Controls.Add(this.DataGridView8);
		this.GrpVisible.Controls.Add(this.lblAccCode);
		this.GrpVisible.Controls.Add(this.txtCashBank);
		this.GrpVisible.Controls.Add(this.lblTranId);
		this.GrpVisible.Controls.Add(this.DataGridView4);
		this.GrpVisible.Controls.Add(this.lblSubGroupId);
		this.GrpVisible.Controls.Add(this.lblMainGroupId);
		this.GrpVisible.Controls.Add(this.lblGroupId);
		this.GrpVisible.Controls.Add(this.txtPart3);
		this.GrpVisible.Controls.Add(this.DataGridView3);
		this.GrpVisible.Controls.Add(this.txtPerson);
		System.Windows.Forms.GroupBox grpVisible = this.GrpVisible;
		location = new System.Drawing.Point(15, 468);
		grpVisible.Location = location;
		this.GrpVisible.Name = "GrpVisible";
		System.Windows.Forms.GroupBox grpVisible2 = this.GrpVisible;
		size = new System.Drawing.Size(61, 82);
		grpVisible2.Size = size;
		this.GrpVisible.TabIndex = 132;
		this.GrpVisible.TabStop = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView2;
		location = new System.Drawing.Point(37, 48);
		dataGridView7.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView2;
		size = new System.Drawing.Size(18, 19);
		dataGridView8.Size = size;
		this.DataGridView2.TabIndex = 135;
		this.lblTranNo.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblTranNo;
		location = new System.Drawing.Point(24, 35);
		label33.Location = location;
		this.lblTranNo.Name = "lblTranNo";
		System.Windows.Forms.Label label34 = this.lblTranNo;
		size = new System.Drawing.Size(13, 13);
		label34.Size = size;
		this.lblTranNo.TabIndex = 134;
		this.lblTranNo.Text = "0";
		this.lblTranNo.Visible = false;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView9;
		location = new System.Drawing.Point(29, 40);
		dataGridView9.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView9;
		size = new System.Drawing.Size(18, 19);
		dataGridView10.Size = size;
		this.DataGridView9.TabIndex = 133;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView8;
		location = new System.Drawing.Point(21, 32);
		dataGridView11.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView8;
		size = new System.Drawing.Size(18, 19);
		dataGridView12.Size = size;
		this.DataGridView8.TabIndex = 132;
		this.GroupBox3.Controls.Add(this.btnDetail);
		this.GroupBox3.Controls.Add(this.btnPerson);
		this.GroupBox3.Controls.Add(this.cmbPerson);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.GrpVisible);
		this.GroupBox3.Controls.Add(this.Label11);
		this.GroupBox3.Controls.Add(this.mtxtDate);
		this.GroupBox3.Controls.Add(this.Label10);
		this.GroupBox3.Controls.Add(this.txtNo);
		this.GroupBox3.Controls.Add(this.Label9);
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.Label8);
		this.GroupBox3.Controls.Add(this.btnExit);
		this.GroupBox3.Controls.Add(this.Label7);
		this.GroupBox3.Controls.Add(this.btnSave);
		this.GroupBox3.Controls.Add(this.txtPart2);
		this.GroupBox3.Controls.Add(this.txtChqNo);
		this.GroupBox3.Controls.Add(this.txtPart1);
		this.GroupBox3.Controls.Add(this.txtChqDate);
		this.GroupBox3.Controls.Add(this.txtBillNo);
		this.GroupBox3.Controls.Add(this.Button2);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(212, -4);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(585, 565);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 133;
		this.GroupBox3.TabStop = false;
		this.btnPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.btnPerson;
		location = new System.Drawing.Point(436, 507);
		button19.Location = location;
		this.btnPerson.Name = "btnPerson";
		System.Windows.Forms.Button button20 = this.btnPerson;
		size = new System.Drawing.Size(55, 26);
		button20.Size = size;
		this.btnPerson.TabIndex = 139;
		this.btnPerson.Text = "New";
		this.btnPerson.UseVisualStyleBackColor = true;
		this.cmbPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPerson.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbPerson;
		location = new System.Drawing.Point(110, 509);
		comboBox3.Location = location;
		this.cmbPerson.Name = "cmbPerson";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbPerson;
		size = new System.Drawing.Size(325, 24);
		comboBox4.Size = size;
		this.cmbPerson.TabIndex = 138;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.Button2;
		location = new System.Drawing.Point(371, 533);
		button21.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button22 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button22.Size = size;
		this.Button2.TabIndex = 136;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(-1, -8);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(207, 582);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 134;
		this.GroupBox4.TabStop = false;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(803, -7);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(190, 580);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 135;
		this.GroupBox5.TabStop = false;
		this.DataGridViewTextBoxColumn1.HeaderText = "Code";
		this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this.DataGridViewTextBoxColumn1.Width = 50;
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
		this.DataGridViewTextBoxColumn8.HeaderText = "Id";
		this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this.btnDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.btnDetail;
		location = new System.Drawing.Point(495, 507);
		button23.Location = location;
		this.btnDetail.Name = "btnDetail";
		System.Windows.Forms.Button button24 = this.btnDetail;
		size = new System.Drawing.Size(72, 26);
		button24.Size = size;
		this.btnDetail.TabIndex = 140;
		this.btnDetail.Text = "Show Detail";
		this.btnDetail.UseVisualStyleBackColor = true;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView5;
		location = new System.Drawing.Point(45, 56);
		dataGridView13.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView5;
		size = new System.Drawing.Size(18, 19);
		dataGridView14.Size = size;
		this.DataGridView5.TabIndex = 136;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView6;
		location = new System.Drawing.Point(53, 64);
		dataGridView15.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView6;
		size = new System.Drawing.Size(18, 19);
		dataGridView16.Size = size;
		this.DataGridView6.TabIndex = 137;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 566);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox3);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmJournalDetailDirect";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmJournalDetail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.GrpVisible.ResumeLayout(false);
		this.GrpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.ResumeLayout(false);
	}

	private void frmJournalDetailDirect_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmJournalDetailDirect_Load(object sender, EventArgs e)
	{
		cmbDrCr.Text = "Dr.";
		GetFillCashCmb();
		GetFillPerson();
		GrpVisible.Visible = false;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView3.Visible = false;
		DataGridView4.Visible = false;
		lblSubGroupId.Visible = false;
		txtCashBank.Visible = false;
		lblGroupId.Visible = false;
		lblMainGroupId.Visible = false;
		txtPart3.Visible = false;
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Jrnl' and SocTran.SocTranNo= " + lblTranNo.Text + " and SocTran.MainAccount='Y' order by SocTran.SocTranType,SocTran.SocTranNo asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView8.DataSource = dataTable;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='Jrnl' and SocTran.MainAccount='Y' order by SocTran.SocTranType,SocTran.SocTranNo asc", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView9.DataSource = dataTable2;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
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
				lblTranId.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[0].Value);
				txtNo.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[7].Value);
				mtxtDate.Text = DataGridView8.Rows[0].Cells[8].Value.ToString();
				txtChqNo.Text = DataGridView8.Rows[0].Cells[16].Value.ToString();
				txtChqDate.Text = DataGridView8.Rows[0].Cells[17].Value.ToString();
				txtBillNo.Text = DataGridView8.Rows[0].Cells[18].Value.ToString();
				cmbPerson.SelectedValue = DataGridView8.Rows[0].Cells[19].Value.ToString();
				txtPart1.Text = DataGridView8.Rows[0].Cells[20].Value.ToString();
				txtPart2.Text = DataGridView8.Rows[0].Cells[21].Value.ToString();
				txtPart3.Text = DataGridView8.Rows[0].Cells[22].Value.ToString();
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.AccName,SocTran.*,SocAccount.AccCode FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE SocTran.SocTranType='Jrnl' and SocTran.SocTranNo = " + Conversions.ToString(Conversion.Val(txtNo.Text)) + " order by SocTran.SocTranNo ,SocTran.SocTranId asc", oleDbConnection);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView4.DataSource = dataTable3;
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
					DataGridView1.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[30].Value);
					DataGridView1.Rows[num2].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[3].Value);
					DataGridView1.Rows[num2].Cells[1].Value = DataGridView4.Rows[num2].Cells[0].Value.ToString();
					if (Operators.ConditionalCompareObjectGreater(DataGridView4.Rows[num2].Cells[14].Value, (object)0, false))
					{
						DataGridView1.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value);
						DataGridView1.Rows[num2].Cells[3].Value = 0;
						btnDrTotal.Text = Conversion.Val(Operators.AddObject((object)Conversion.Val(btnDrTotal.Text), DataGridView4.Rows[num2].Cells[14].Value)).ToString("0.00");
					}
					else
					{
						DataGridView1.Rows[num2].Cells[3].Value = Operators.NegateObject(DataGridView4.Rows[num2].Cells[14].Value);
						DataGridView1.Rows[num2].Cells[2].Value = 0;
						btnCrTotal.Text = Conversion.Val(Operators.SubtractObject((object)Conversion.Val(btnCrTotal.Text), DataGridView4.Rows[num2].Cells[14].Value)).ToString("0.00");
					}
					DataGridView1.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[4].Value);
					DataGridView1.Rows[num2].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5].Value);
					DataGridView1.Rows[num2].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value);
					num2++;
				}
				btnTotal.Text = Conversion.Val((object)(Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text))).ToString("0.00");
			}
			else
			{
				txtNo.Text = Conversions.ToString(Conversions.ToDouble(txtNo.Text) + 1.0);
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				txtNo.Enabled = false;
				mtxtDate.Enabled = false;
				btnList.Enabled = false;
				cmbDrCr.Enabled = false;
				txtAmount.Enabled = false;
				btnAddGrid.Enabled = false;
				btnDeleteGrid.Enabled = false;
				btnUpdateGrid.Enabled = false;
				DataGridView1.Enabled = false;
				txtChqNo.Enabled = false;
				txtChqDate.Enabled = false;
				txtBillNo.Enabled = false;
				txtPart1.Enabled = false;
				txtPart2.Enabled = false;
				cmbPerson.Enabled = false;
				txtAccCode.Enabled = false;
			}
		}
	}

	public DataSet GetFillCashCmb()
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
		oleDbConnection.Close();
		oleDbDataAdapter.Fill(dataTable);
		DataGridView2.DataSource = dataTable;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		string text = "N";
		if (!Versioned.IsNumeric((object)txtAmount.Text) & (Operators.CompareString(txtAmount.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtAmount.Focus();
			return;
		}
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
				if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(txtCashBank.Text), DataGridView3.Rows[num2].Cells[1].Value, false))
				{
					text = "Y";
				}
				num2++;
			}
			if (Operators.CompareString(text, "N", false) == 0)
			{
				Interaction.MsgBox((object)"Not a Valid Account! Try again.", (MsgBoxStyle)0, (object)null);
				btnList.Focus();
			}
			else if (Conversion.Val(txtAmount.Text) > 0.0)
			{
				DataGridView1.Rows.Add();
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[7].Value = txtCashBank.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = lblAccCode.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = lblAccountName.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].Value = lblSubGroupId.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].Value = lblGroupId.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[6].Value = lblMainGroupId.Text;
				if (Operators.CompareString(cmbDrCr.GetItemText(RuntimeHelpers.GetObjectValue(cmbDrCr.SelectedItem)), "Dr.", false) == 0)
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = Conversion.Val(txtAmount.Text);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val("0");
					btnDrTotal.Text = Conversion.Val((object)(Conversion.Val(btnDrTotal.Text) + Conversion.Val(txtAmount.Text))).ToString("0.00");
				}
				else
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = Conversion.Val("0");
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val(txtAmount.Text);
					btnCrTotal.Text = Conversion.Val((object)(Conversion.Val(btnCrTotal.Text) + Conversion.Val(txtAmount.Text))).ToString("0.00");
				}
				btnTotal.Text = Conversion.Val((object)(Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text))).ToString("0.00");
				txtAmount.Text = Conversions.ToString(0);
				cmbDrCr.Text = "Dr.";
				txtCashBank.Text = Conversions.ToString(0);
				lblSubGroupId.Text = Conversions.ToString(0);
				lblGroupId.Text = Conversions.ToString(0);
				lblMainGroupId.Text = Conversions.ToString(0);
				lblAccountName.Text = "<- Click For Account List";
				txtAccCode.Text = "";
				txtAccCode.Focus();
			}
		}
	}

	private void btnDeleteGrid_Click(object sender, EventArgs e)
	{
		if (DataGridView1.RowCount > -1)
		{
			btnDrTotal.Text = Conversion.Val(Operators.SubtractObject((object)Conversion.Val(btnDrTotal.Text), DataGridView1.CurrentRow.Cells[2].Value)).ToString("0.00");
			btnCrTotal.Text = Conversion.Val(Operators.SubtractObject((object)Conversion.Val(btnCrTotal.Text), DataGridView1.CurrentRow.Cells[3].Value)).ToString("0.00");
			btnTotal.Text = Conversion.Val((object)(Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text))).ToString("0.00");
			DataGridView1.Rows.Remove(DataGridView1.CurrentRow);
			txtAmount.Text = Conversions.ToString(0);
			cmbDrCr.Text = "Dr.";
			txtCashBank.Text = Conversions.ToString(0);
			lblSubGroupId.Text = Conversions.ToString(0);
			lblGroupId.Text = Conversions.ToString(0);
			lblMainGroupId.Text = Conversions.ToString(0);
			lblAccountName.Text = "<- Click For Account List";
			btnAddGrid.Visible = true;
			btnDeleteGrid.Visible = false;
			btnUpdateGrid.Visible = false;
			DataGridView1.Enabled = true;
		}
	}

	private void btnUpdateGrid_Click(object sender, EventArgs e)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		string text = "N";
		if (!Versioned.IsNumeric((object)txtAmount.Text) & (Operators.CompareString(txtAmount.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtAmount.Focus();
			return;
		}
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
				if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(txtCashBank.Text), DataGridView3.Rows[num2].Cells[1].Value, false))
				{
					text = "Y";
				}
				num2++;
			}
			if (Operators.CompareString(text, "N", false) == 0)
			{
				Interaction.MsgBox((object)"Not a Valid Account! Try again.", (MsgBoxStyle)0, (object)null);
				btnList.Focus();
			}
			else if ((unchecked(0 - ((DataGridView1.RowCount > -1) ? 1 : 0)) & (long)Math.Round(Conversion.Val((object)(Conversions.ToDouble(txtAmount.Text) > 0.0)))) != 0)
			{
				DataGridView1.CurrentRow.Cells[7].Value = txtCashBank.Text;
				DataGridView1.CurrentRow.Cells[0].Value = lblAccCode.Text;
				DataGridView1.CurrentRow.Cells[1].Value = lblAccountName.Text;
				DataGridView1.CurrentRow.Cells[4].Value = lblSubGroupId.Text;
				DataGridView1.CurrentRow.Cells[5].Value = lblGroupId.Text;
				DataGridView1.CurrentRow.Cells[6].Value = lblMainGroupId.Text;
				btnDrTotal.Text = Conversion.Val(Operators.SubtractObject((object)Conversion.Val(btnDrTotal.Text), DataGridView1.CurrentRow.Cells[2].Value)).ToString("0.00");
				btnCrTotal.Text = Conversion.Val(Operators.SubtractObject((object)Conversion.Val(btnCrTotal.Text), DataGridView1.CurrentRow.Cells[3].Value)).ToString("0.00");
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
				btnTotal.Text = Conversion.Val((object)(Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text))).ToString("0.00");
				txtAmount.Text = Conversions.ToString(0);
				cmbDrCr.Text = "Dr.";
				txtCashBank.Text = Conversions.ToString(0);
				lblSubGroupId.Text = Conversions.ToString(0);
				lblGroupId.Text = Conversions.ToString(0);
				lblMainGroupId.Text = Conversions.ToString(0);
				lblAccountName.Text = "<- Click For Account List";
				btnAddGrid.Visible = true;
				btnDeleteGrid.Visible = false;
				btnUpdateGrid.Visible = false;
				DataGridView1.Enabled = true;
			}
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) != 1.0)
		{
			return;
		}
		if (!Versioned.IsNumeric((object)txtNo.Text) | (Conversion.Val(txtNo.Text) == 0.0))
		{
			Interaction.MsgBox((object)"Voucher No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtNo.Focus();
			return;
		}
		if (Conversion.Val(btnDrTotal.Text) - Conversion.Val(btnCrTotal.Text) != 0.0)
		{
			Interaction.MsgBox((object)"Difference in Debit & Credit Balance", (MsgBoxStyle)0, (object)null);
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
		checked
		{
			int num5 = default(int);
			int num2;
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				int num = DataGridView9.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(txtNo.Text), DataGridView9.Rows[num2].Cells[7].Value, false))
					{
						num5++;
					}
					num2++;
				}
				if (num5 >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
					txtNo.Focus();
					return;
				}
			}
			if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
			{
				int num6 = DataGridView9.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num7 = num2;
					int num4 = num6;
					if (num7 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual((object)Conversion.Val(txtNo.Text), DataGridView9.Rows[num2].Cells[7].Value, false), Operators.CompareObjectNotEqual((object)Conversion.Val(lblTranId.Text), DataGridView9.Rows[num2].Cells[0].Value, false))))
					{
						num5++;
					}
					num2++;
				}
				if (num5 >= 1)
				{
					Interaction.MsgBox((object)"Duplicate Transaction", (MsgBoxStyle)0, (object)null);
					txtNo.Focus();
					return;
				}
			}
			if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = "Delete From SocCashBook where TranTypeIndex = 7 AND TranNoIndex =" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(btnSave.Text, "&Save", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
			{
				string text = "";
				text = cmbPerson.Text.Trim();
				int num8 = 7;
				int num9 = 1;
				txtChqNo.Text = txtChqNo.Text.ToString().Replace("'", "''");
				txtChqDate.Text = txtChqDate.Text.ToString().Replace("'", "''");
				txtBillNo.Text = txtBillNo.Text.ToString().Replace("'", "''");
				text = text.ToString().Replace("'", "''");
				txtPart1.Text = txtPart1.Text.ToString().Replace("'", "''");
				txtPart2.Text = txtPart2.Text.ToString().Replace("'", "''");
				txtPart3.Text = txtPart3.Text.ToString().Replace("'", "''");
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
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				int num10 = DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num11 = num2;
					int num4 = num10;
					if (num11 > num4)
					{
						break;
					}
					DataGridView1.Rows[num2].Cells[1].Value = DataGridView1.Rows[num2].Cells[1].Value.ToString().Replace("'", "''");
					num2++;
				}
				int num12 = DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num13 = num2;
					int num4 = num12;
					if (num13 > num4)
					{
						break;
					}
					string cmdText2;
					if (num2 == 0)
					{
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, MainAccount ) values (1,'", DataGridView1.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), DataGridView1.Rows[num2].Cells[4].Value), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[5].Value), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[6].Value), (object)"','"), (object)"Jrnl','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(Operators.SubtractObject(DataGridView1.Rows[num2].Cells[2].Value, DataGridView1.Rows[num2].Cells[3].Value)), 2)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)text.ToString().Trim()), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), (object)DataGridView1.Rows[num2].Cells[1].Value.ToString()), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(btnDrTotal.Text), 2)), (object)"','"), (object)"Y')"));
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand2.ExecuteNonQuery();
						oleDbConnection2.Close();
					}
					else
					{
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, MainAccount ) values (1,'", DataGridView1.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), DataGridView1.Rows[num2].Cells[4].Value), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[5].Value), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[6].Value), (object)"','"), (object)"Jrnl','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(Operators.SubtractObject(DataGridView1.Rows[num2].Cells[2].Value, DataGridView1.Rows[num2].Cells[3].Value)), 2)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)text.ToString().Trim()), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), (object)DataGridView1.Rows[num2].Cells[1].Value.ToString()), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(btnDrTotal.Text), 2)), (object)"','"), (object)"N')"));
						OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand3.ExecuteNonQuery();
						oleDbConnection2.Close();
					}
					cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal+ " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2) - Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value)), 2)), ", Tr_Db = Tr_Db + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2))), ", Tr_Cr = Tr_Cr + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value)), 2))), " where SocAccountMainId ="), DataGridView1.Rows[num2].Cells[7].Value), (object)""));
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView1.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)"0','"), (object)"N','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"Jrnl','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)"000','"), (object)"By Journal','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value)), 2)), (object)"','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)""), (object)text4), (object)"')"));
					OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand5.ExecuteNonQuery();
					oleDbConnection2.Close();
					num9++;
					int num14 = DataGridView1.RowCount - 1;
					int num15 = 0;
					while (true)
					{
						int num16 = num15;
						num4 = num14;
						if (num16 > num4)
						{
							break;
						}
						if (num2 != num15)
						{
							cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView1.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"O','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"Jrnl','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), DataGridView1.Rows[num15].Cells[0].Value), (object)"','"), (object)""), DataGridView1.Rows[num15].Cells[1].Value), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[2].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num15].Cells[3].Value)), 2)), (object)"','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)""), (object)text4), (object)"')"));
							OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand6.ExecuteNonQuery();
							oleDbConnection2.Close();
							num9++;
						}
						num15++;
					}
					num2++;
				}
				Close();
			}
			if (!((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0)))
			{
				return;
			}
			OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			int num17 = DataGridView4.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num18 = num2;
				int num4 = num17;
				if (num18 > num4)
				{
					break;
				}
				string cmdText3 = ((!Operators.ConditionalCompareObjectGreater(DataGridView4.Rows[num2].Cells[14].Value, (object)0, false)) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value)), 2)), ", Tr_Cr = Tr_Cr + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value)), 2))), " where SocAccountMainId ="), DataGridView4.Rows[num2].Cells[3].Value), (object)"")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value)), 2)), ", Tr_Db = Tr_Db - "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value)), 2))), " where SocAccountMainId ="), DataGridView4.Rows[num2].Cells[3].Value), (object)"")));
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection3.Close();
				cmdText3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocTran where SocTranId =", DataGridView4.Rows[num2].Cells[1].Value), (object)""));
				OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText3, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand8.ExecuteNonQuery();
				oleDbConnection3.Close();
				num2++;
			}
			Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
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

	private void btnList_Click(object sender, EventArgs e)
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
		GetFillCashCmb();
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

	private void txtPart1_KeyDown(object sender, KeyEventArgs e)
	{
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

	private void cmbPerson_KeyDown(object sender, KeyEventArgs e)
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
			MyProject.Forms.frmAccount.lblAccountType.Text = "All";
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
			GetFillCashCmb();
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	private void txtAccCode_Validated(object sender, EventArgs e)
	{
		if ((Operators.CompareString(txtAccCode.Text.Trim(), "X", false) == 0) | (Operators.CompareString(txtAccCode.Text.Trim(), "x", false) == 0))
		{
			txtAccCode.Text = "";
			txtChqNo.Focus();
			return;
		}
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
				lblAccountName.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[8].Value.ToString().Trim();
				lblSubGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[2].Value.ToString().Trim();
				lblGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[3].Value.ToString().Trim();
				lblMainGroupId.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[4].Value.ToString().Trim();
				lblAccCode.Text = MyProject.Forms.frmConstantGrid.DataGridViewAccount.Rows[index].Cells[7].Value.ToString().Trim();
				cmbDrCr.Focus();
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
			GetFillCashCmb();
			Constant.SearchStat = false;
			Constant.SearchStr = "";
			MyProject.Forms.frmAccount.Visible = false;
			MyProject.Forms.frmAccount.Close();
		}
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
			txtAccCode.Focus();
		}
	}

	private void cmbDrCr_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAmount.Focus();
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

	private void txtChqNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtChqDate.Focus();
		}
	}

	private void txtChqDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtBillNo.Focus();
		}
	}

	private void txtBillNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPart1.Focus();
		}
	}

	private void btnPerson_Click(object sender, EventArgs e)
	{
		frmVendorDetail frmVendorDetail2 = new frmVendorDetail();
		string text = Conversions.ToString(cmbPerson.SelectedValue);
		frmVendorDetail2.lblType.Text = "Vendor";
		frmVendorDetail2.Text = " Vendor Add ";
		frmVendorDetail2.btnSave.Text = "&Save";
		if (DataGridView2.RowCount > 0)
		{
			frmVendorDetail2.txtCode.Text = Conversions.ToString(checked((from DataGridViewRow T in DataGridView2.Rows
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
		foreach (DataGridViewRow item in (IEnumerable)DataGridView6.Rows)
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
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		DataGridView6.ColumnCount = 25;
		DataGridView6.RowCount = 0;
		DataGridView6.Columns[0].HeaderText = "Type-No";
		DataGridView6.Columns[1].HeaderText = "Date";
		DataGridView6.Columns[2].HeaderText = "Code";
		DataGridView6.Columns[3].HeaderText = "Particular";
		DataGridView6.Columns[4].HeaderText = "Debit";
		DataGridView6.Columns[5].HeaderText = "Credit";
		DataGridView6.Columns[6].HeaderText = "Flag";
		int num = 0;
		int num2 = 0;
		string text = "";
		text = cmbPerson.SelectedValue.ToString().Replace("'", "''");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocAccount.AccCode, SocTran.AccName, SocTran.SocTranAmount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.MainAccount, VendorDetail.VendorAdd, VendorDetail.VendorContact, VendorDetail.VendorEmail, VendorDetail.VendorPAN, VendorDetail.VendorTAN, VendorDetail.VendorGSTIN, VendorDetail.ContractPeriod, VendorDetail.ContractAmount, VendorDetail.ContractDetails, VendorDetail.REMARK1, VendorDetail.REMARK2 FROM (SocTran INNER JOIN VendorDetail ON SocTran.PartyName = VendorDetail.VendorName) INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.PartyName)='" + text.ToString().Trim() + "') AND ((SocTran.SocTranType)='Pymt' Or (SocTran.SocTranType)='Rcpt' Or (SocTran.SocTranType)='Ctra' Or (SocTran.SocTranType)='Jrnl')) ORDER BY SocTran.PartyName, SocTran.SocTranDate, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SubTranType, SocTran.SubTranNo, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView5.DataSource = dataTable;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		checked
		{
			if (DataGridView5.RowCount > 0)
			{
				DataGridView6.Rows.Add();
				DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "";
				DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = "";
				DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "";
				DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = DataGridView5.Rows[0].Cells[0].Value.ToString().Trim();
				DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = "";
				DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = "";
				DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "B";
				if (Strings.Len(DataGridView5.Rows[0].Cells[21].Value.ToString().Trim()) > 0)
				{
					DataGridView6.Rows.Add();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = "Contract Period";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = DataGridView5.Rows[0].Cells[21].Value.ToString().Trim();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "D";
				}
				if (Conversion.Val(DataGridView5.Rows[0].Cells[22].Value.ToString().Trim()) != 0.0)
				{
					DataGridView6.Rows.Add();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = "Contract Value";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = DataGridView5.Rows[0].Cells[22].Value.ToString().Trim();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "D";
				}
				if (Strings.Len(DataGridView5.Rows[0].Cells[23].Value.ToString().Trim()) > 0)
				{
					DataGridView6.Rows.Add();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = "Contract Detail";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = DataGridView5.Rows[0].Cells[23].Value.ToString().Trim();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = "";
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "D";
				}
				string text2 = "";
				string text3 = "";
				int num3 = DataGridView5.RowCount - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					DataGridView6.Rows.Add();
					if (Operators.CompareString(DataGridView5.Rows[num4].Cells[2].Value.ToString().Trim(), "Jrnl", false) == 0)
					{
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = DataGridView5.Rows[num4].Cells[2].Value.ToString().Trim() + "-" + DataGridView5.Rows[num4].Cells[3].Value.ToString().Trim();
					}
					else
					{
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = DataGridView5.Rows[num4].Cells[4].Value.ToString().Trim() + "-" + DataGridView5.Rows[num4].Cells[5].Value.ToString().Trim();
					}
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = DataGridView5.Rows[num4].Cells[1].Value.ToString().Trim().Substring(0, 10);
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = DataGridView5.Rows[num4].Cells[6].Value.ToString().Trim();
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = DataGridView5.Rows[num4].Cells[7].Value.ToString().Trim();
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num4].Cells[8].Value)) > 0.0)
					{
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num4].Cells[8].Value)), 2);
					}
					else
					{
						DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num4].Cells[8].Value)), 2);
					}
					DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "E";
					if (num4 > 0)
					{
						if (num4 == DataGridView5.RowCount - 1)
						{
							text2 = "";
							text3 = DataGridView5.Rows[num4].Cells[4].Value.ToString().Trim() + "-" + DataGridView5.Rows[num4].Cells[5].Value.ToString().Trim();
						}
						else
						{
							text2 = DataGridView5.Rows[num4 + 1].Cells[4].Value.ToString().Trim() + "-" + DataGridView5.Rows[num4 + 1].Cells[5].Value.ToString().Trim();
							text3 = DataGridView5.Rows[num4].Cells[4].Value.ToString().Trim() + "-" + DataGridView5.Rows[num4].Cells[5].Value.ToString().Trim();
						}
					}
					if (Operators.CompareString(text2, text3, false) != 0)
					{
						if (Strings.Len(DataGridView5.Rows[num4].Cells[9].Value.ToString().Trim() + "," + DataGridView5.Rows[num4].Cells[10].Value.ToString().Trim() + "," + DataGridView5.Rows[num4].Cells[11].Value.ToString().Trim()) > 2)
						{
							DataGridView6.Rows.Add();
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = DataGridView5.Rows[num4].Cells[9].Value.ToString().Trim() + "," + DataGridView5.Rows[num4].Cells[10].Value.ToString().Trim() + "," + DataGridView5.Rows[num4].Cells[11].Value.ToString().Trim();
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "F";
						}
						if (Strings.Len(DataGridView5.Rows[num4].Cells[12].Value.ToString().Trim() + "," + DataGridView5.Rows[num4].Cells[13].Value.ToString().Trim()) > 2)
						{
							DataGridView6.Rows.Add();
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[0].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[1].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[2].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[3].Value = DataGridView5.Rows[num4].Cells[12].Value.ToString().Trim() + "," + DataGridView5.Rows[num4].Cells[13].Value.ToString().Trim();
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[4].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[5].Value = "";
							DataGridView6.Rows[DataGridView6.RowCount - 1].Cells[6].Value = "F";
						}
					}
					num4++;
				}
			}
			DataGridView6.Columns[0].Name = "C1";
			DataGridView6.Columns[1].Name = "C2";
			DataGridView6.Columns[2].Name = "C3";
			DataGridView6.Columns[3].Name = "C4";
			DataGridView6.Columns[4].Name = "C5";
			DataGridView6.Columns[5].Name = "C6";
			DataGridView6.Columns[6].Name = "C7";
			DataSet result = default(DataSet);
			return result;
		}
	}
}
