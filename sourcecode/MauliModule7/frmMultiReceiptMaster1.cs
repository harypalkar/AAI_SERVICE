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
public class frmMultiReceiptMaster1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("lblMemForm")]
	private Label _lblMemForm;

	[AccessedThroughProperty("lblMemTo")]
	private Label _lblMemTo;

	[AccessedThroughProperty("grpvisible")]
	private GroupBox _grpvisible;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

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

	[AccessedThroughProperty("GridDateControl1")]
	private GridDateControl _GridDateControl1;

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

	[AccessedThroughProperty("btnProcess")]
	private Button _btnProcess;

	[AccessedThroughProperty("GridDateControl2")]
	private GridDateControl _GridDateControl2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[AccessedThroughProperty("btnBack")]
	private Button _btnBack;

	[AccessedThroughProperty("DataGridViewTextBoxColumn17")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn18")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn18;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lblTotal")]
	private Label _lblTotal;

	[AccessedThroughProperty("lblInterest")]
	private Label _lblInterest;

	[AccessedThroughProperty("lblPrincipal")]
	private Label _lblPrincipal;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[AccessedThroughProperty("DataGridViewTextBoxColumn21")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn22")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn22;

	[AccessedThroughProperty("DataGridViewTextBoxColumn23")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn23;

	[AccessedThroughProperty("DataGridViewTextBoxColumn24")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn24;

	[AccessedThroughProperty("DataGridViewTextBoxColumn25")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn25;

	[AccessedThroughProperty("DataGridViewTextBoxColumn26")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn26;

	[AccessedThroughProperty("DataGridViewTextBoxColumn27")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn27;

	[AccessedThroughProperty("DataGridViewTextBoxColumn28")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn28;

	[AccessedThroughProperty("DataGridViewTextBoxColumn29")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn29;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lblLastBillNo")]
	private Label _lblLastBillNo;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("lblLastBillTotal")]
	private Label _lblLastBillTotal;

	[AccessedThroughProperty("lblLastBillInterest")]
	private Label _lblLastBillInterest;

	[AccessedThroughProperty("lblLastBillPrin")]
	private Label _lblLastBillPrin;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lblMemberName")]
	private Label _lblMemberName;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("cmb_Code")]
	private DataGridViewComboBoxColumn _cmb_Code;

	[AccessedThroughProperty("cmb_Name")]
	private DataGridViewComboBoxColumn _cmb_Name;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("cmb_bank")]
	private DataGridViewComboBoxColumn _cmb_bank;

	[AccessedThroughProperty("Column29")]
	private DataGridViewTextBoxColumn _Column29;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("cmd_BillNo")]
	private DataGridViewTextBoxColumn _cmd_BillNo;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("Column30")]
	private DataGridViewTextBoxColumn _Column30;

	[AccessedThroughProperty("Column31")]
	private DataGridViewTextBoxColumn _Column31;

	[AccessedThroughProperty("Column32")]
	private DataGridViewTextBoxColumn _Column32;

	[AccessedThroughProperty("Column33")]
	private DataGridViewTextBoxColumn _Column33;

	[AccessedThroughProperty("Column34")]
	private DataGridViewTextBoxColumn _Column34;

	[AccessedThroughProperty("Column35")]
	private DataGridViewTextBoxColumn _Column35;

	[AccessedThroughProperty("Column36")]
	private DataGridViewTextBoxColumn _Column36;

	[AccessedThroughProperty("Column37")]
	private DataGridViewTextBoxColumn _Column37;

	[AccessedThroughProperty("Column38")]
	private DataGridViewTextBoxColumn _Column38;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	private int i;

	private int j;

	private int vlcell;

	private double htot;

	private double vtot;

	private string vbank;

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
			DataGridViewEditingControlShowingEventHandler value2 = DataGridView3_EditingControlShowing;
			DataGridViewCellEventHandler value3 = DataGridView3_CellEnter;
			DataGridViewCellValidatingEventHandler value4 = DataGridView3_CellValidating;
			DataGridViewCellEventHandler value5 = DataGridView3_CellEndEdit;
			if (_DataGridView3 != null)
			{
				_DataGridView3.EditingControlShowing -= value2;
				_DataGridView3.CellEnter -= value3;
				_DataGridView3.CellValidating -= value4;
				_DataGridView3.CellEndEdit -= value5;
			}
			_DataGridView3 = value;
			if (_DataGridView3 != null)
			{
				_DataGridView3.EditingControlShowing += value2;
				_DataGridView3.CellEnter += value3;
				_DataGridView3.CellValidating += value4;
				_DataGridView3.CellEndEdit += value5;
			}
		}
	}

	internal virtual Label lblMemForm
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemForm = value;
		}
	}

	internal virtual Label lblMemTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemTo = value;
		}
	}

	internal virtual GroupBox grpvisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpvisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpvisible = value;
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

	internal virtual GridDateControl GridDateControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridDateControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridDateControl1 = value;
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

	internal virtual Button btnProcess
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProcess_Click;
			if (_btnProcess != null)
			{
				_btnProcess.Click -= value2;
			}
			_btnProcess = value;
			if (_btnProcess != null)
			{
				_btnProcess.Click += value2;
			}
		}
	}

	internal virtual GridDateControl GridDateControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridDateControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridDateControl2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn16
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn16 = value;
		}
	}

	internal virtual Button btnBack
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBack_Click;
			if (_btnBack != null)
			{
				_btnBack.Click -= value2;
			}
			_btnBack = value;
			if (_btnBack != null)
			{
				_btnBack.Click += value2;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn17
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn17 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn18
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn18 = value;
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

	internal virtual Label lblTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotal = value;
		}
	}

	internal virtual Label lblInterest
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInterest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInterest = value;
		}
	}

	internal virtual Label lblPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPrincipal = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn19
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn19 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn20
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn20 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn21
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn21 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn22
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn22 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn23
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn23 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn24
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn24 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn25
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn25 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn26
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn26 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn27
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn27 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn28
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn28 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn29
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn29 = value;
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

	internal virtual Label lblLastBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastBillNo = value;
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

	internal virtual Label lblLastBillTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastBillTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastBillTotal = value;
		}
	}

	internal virtual Label lblLastBillInterest
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastBillInterest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastBillInterest = value;
		}
	}

	internal virtual Label lblLastBillPrin
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastBillPrin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastBillPrin = value;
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

	internal virtual Label lblMemberName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemberName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemberName = value;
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

	internal virtual DataGridViewComboBoxColumn cmb_Code
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmb_Code;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmb_Code = value;
		}
	}

	internal virtual DataGridViewComboBoxColumn cmb_Name
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmb_Name;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmb_Name = value;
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

	internal virtual DataGridViewComboBoxColumn cmb_bank
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmb_bank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmb_bank = value;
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

	internal virtual DataGridViewTextBoxColumn Column12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn cmd_BillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmd_BillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmd_BillNo = value;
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

	internal virtual DataGridViewTextBoxColumn Column31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column31 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column32 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column33 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column34 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column35 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column36 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column37 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column38 = value;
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

	internal virtual DataGridViewTextBoxColumn Column18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column18 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmMultiReceiptMaster1()
	{
		base.Load += frmMultiReceiptMaster1_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMultiReceiptMaster1));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmb_Code = new System.Windows.Forms.DataGridViewComboBoxColumn();
		this.cmb_Name = new System.Windows.Forms.DataGridViewComboBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmb_bank = new System.Windows.Forms.DataGridViewComboBoxColumn();
		this.Column29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmd_BillNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column30 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column31 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column32 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column33 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column34 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column35 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column36 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column37 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column38 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.lblMemForm = new System.Windows.Forms.Label();
		this.lblMemTo = new System.Windows.Forms.Label();
		this.grpvisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnProcess = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnBack = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lblTotal = new System.Windows.Forms.Label();
		this.lblInterest = new System.Windows.Forms.Label();
		this.lblPrincipal = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.lblMemberName = new System.Windows.Forms.Label();
		this.lblLastBillNo = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.lblLastBillTotal = new System.Windows.Forms.Label();
		this.lblLastBillInterest = new System.Windows.Forms.Label();
		this.lblLastBillPrin = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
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
		this.DataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn27 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn28 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.GridDateControl1 = new MauliModule7.GridDateControl();
		this.GridDateControl2 = new MauliModule7.GridDateControl();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		this.grpvisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(255, 12);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 2;
		this.btnExit.Text = "Ca&ncel";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(150, 13);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Text = "&Save";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(27, 20);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 11);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 5;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(43, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 12);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 10;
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
		this.DataGridView3.Columns.AddRange(this.Column1, this.Column2, this.Column17, this.cmb_Code, this.cmb_Name, this.Column5, this.Column6, this.Column7, this.Column8, this.cmb_bank, this.Column29, this.Column9, this.Column10, this.Column11, this.Column12, this.Column13, this.Column14, this.cmd_BillNo, this.Column15, this.Column16, this.Column30, this.Column31, this.Column32, this.Column33, this.Column34, this.Column35, this.Column36, this.Column37, this.Column38, this.Column3, this.Column4, this.Column18);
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
		location = new System.Drawing.Point(0, 88);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.RowHeadersVisible = false;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(994, 417);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 0;
		this.Column1.Frozen = true;
		this.Column1.HeaderText = "Member Id";
		this.Column1.Name = "Column1";
		this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column1.Visible = false;
		this.Column2.Frozen = true;
		this.Column2.HeaderText = "Account Id";
		this.Column2.Name = "Column2";
		this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column2.Visible = false;
		dataGridViewCellStyle3.NullValue = null;
		this.Column17.DefaultCellStyle = dataGridViewCellStyle3;
		this.Column17.Frozen = true;
		this.Column17.HeaderText = "Rct.No.";
		this.Column17.Name = "Column17";
		this.Column17.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.cmb_Code.Frozen = true;
		this.cmb_Code.HeaderText = "Code";
		this.cmb_Code.Name = "cmb_Code";
		this.cmb_Code.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.cmb_Name.Frozen = true;
		this.cmb_Name.HeaderText = "Name";
		this.cmb_Name.Name = "cmb_Name";
		this.cmb_Name.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.cmb_Name.Visible = false;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle4.Format = "N2";
		dataGridViewCellStyle4.NullValue = null;
		this.Column5.DefaultCellStyle = dataGridViewCellStyle4;
		this.Column5.Frozen = true;
		this.Column5.HeaderText = "Prin.Bal";
		this.Column5.Name = "Column5";
		this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column5.Visible = false;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle5.Format = "N2";
		dataGridViewCellStyle5.NullValue = null;
		this.Column6.DefaultCellStyle = dataGridViewCellStyle5;
		this.Column6.Frozen = true;
		this.Column6.HeaderText = "Int.Bal";
		this.Column6.Name = "Column6";
		this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column6.Visible = false;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle6.Format = "N2";
		dataGridViewCellStyle6.NullValue = null;
		this.Column7.DefaultCellStyle = dataGridViewCellStyle6;
		this.Column7.Frozen = true;
		this.Column7.HeaderText = "Total";
		this.Column7.Name = "Column7";
		this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column7.Visible = false;
		dataGridViewCellStyle7.Format = "d";
		dataGridViewCellStyle7.NullValue = null;
		this.Column8.DefaultCellStyle = dataGridViewCellStyle7;
		this.Column8.HeaderText = "Date";
		this.Column8.Name = "Column8";
		this.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column8.Visible = false;
		this.cmb_bank.HeaderText = "Cash/Bank";
		this.cmb_bank.Name = "cmb_bank";
		this.cmb_bank.Visible = false;
		this.Column29.HeaderText = "Instu. Name";
		this.Column29.MaxInputLength = 20;
		this.Column29.Name = "Column29";
		this.Column29.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column29.Visible = false;
		this.Column9.HeaderText = "Cheque No";
		this.Column9.MaxInputLength = 20;
		this.Column9.Name = "Column9";
		this.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column10.HeaderText = "Cheque Date";
		this.Column10.MaxInputLength = 25;
		this.Column10.Name = "Column10";
		this.Column10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column11.HeaderText = "Bank Name";
		this.Column11.MaxInputLength = 80;
		this.Column11.Name = "Column11";
		this.Column11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		dataGridViewCellStyle8.NullValue = null;
		this.Column12.DefaultCellStyle = dataGridViewCellStyle8;
		this.Column12.HeaderText = "Amount";
		this.Column12.Name = "Column12";
		this.Column12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		dataGridViewCellStyle9.NullValue = null;
		this.Column13.DefaultCellStyle = dataGridViewCellStyle9;
		this.Column13.HeaderText = "Prin.";
		this.Column13.Name = "Column13";
		this.Column13.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column13.Visible = false;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this.Column14.DefaultCellStyle = dataGridViewCellStyle10;
		this.Column14.HeaderText = "Int";
		this.Column14.Name = "Column14";
		this.Column14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column14.Visible = false;
		this.cmd_BillNo.HeaderText = "Agst.Bill No";
		this.cmd_BillNo.MaxInputLength = 80;
		this.cmd_BillNo.Name = "cmd_BillNo";
		this.cmd_BillNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.cmd_BillNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column15.HeaderText = "Particular1";
		this.Column15.MaxInputLength = 80;
		this.Column15.Name = "Column15";
		this.Column15.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column16.HeaderText = "Particular2";
		this.Column16.MaxInputLength = 80;
		this.Column16.Name = "Column16";
		this.Column16.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column16.Visible = false;
		this.Column30.HeaderText = "Partucular3";
		this.Column30.MaxInputLength = 80;
		this.Column30.Name = "Column30";
		this.Column30.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column30.Visible = false;
		this.Column31.HeaderText = "Mem_SubGroupId";
		this.Column31.Name = "Column31";
		this.Column31.Visible = false;
		this.Column32.HeaderText = "Mem_GroupId";
		this.Column32.Name = "Column32";
		this.Column32.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column32.Visible = false;
		this.Column33.HeaderText = "Mem_MainGroupId";
		this.Column33.Name = "Column33";
		this.Column33.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column33.Visible = false;
		this.Column34.HeaderText = "Account_SubGroupId";
		this.Column34.Name = "Column34";
		this.Column34.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column34.Visible = false;
		this.Column35.HeaderText = "Account_GroupId";
		this.Column35.Name = "Column35";
		this.Column35.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column35.Visible = false;
		this.Column36.HeaderText = "Account_MainGroupId";
		this.Column36.Name = "Column36";
		this.Column36.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column36.Visible = false;
		this.Column37.HeaderText = "Account_Id";
		this.Column37.Name = "Column37";
		this.Column37.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column37.Visible = false;
		this.Column38.HeaderText = "Account_Code";
		this.Column38.Name = "Column38";
		this.Column38.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column38.Visible = false;
		this.Column3.HeaderText = "Bill No";
		this.Column3.Name = "Column3";
		this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column3.Visible = false;
		this.Column4.HeaderText = "Bill_Prin";
		this.Column4.Name = "Column4";
		this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column4.Visible = false;
		this.Column18.HeaderText = "Bill_int";
		this.Column18.Name = "Column18";
		this.Column18.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column18.Visible = false;
		this.lblMemForm.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMemForm;
		location = new System.Drawing.Point(78, 16);
		label.Location = location;
		this.lblMemForm.Name = "lblMemForm";
		System.Windows.Forms.Label label2 = this.lblMemForm;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblMemForm.TabIndex = 14;
		this.lblMemForm.Text = "0";
		this.lblMemTo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMemTo;
		location = new System.Drawing.Point(59, 21);
		label3.Location = location;
		this.lblMemTo.Name = "lblMemTo";
		System.Windows.Forms.Label label4 = this.lblMemTo;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblMemTo.TabIndex = 15;
		this.lblMemTo.Text = "0";
		this.grpvisible.Controls.Add(this.DataGridView7);
		this.grpvisible.Controls.Add(this.DataGridView4);
		this.grpvisible.Controls.Add(this.DataGridView1);
		this.grpvisible.Controls.Add(this.DataGridView5);
		this.grpvisible.Controls.Add(this.DataGridView6);
		this.grpvisible.Controls.Add(this.lblMemForm);
		this.grpvisible.Controls.Add(this.lblMemTo);
		this.grpvisible.Controls.Add(this.DataGridView2);
		System.Windows.Forms.GroupBox groupBox = this.grpvisible;
		location = new System.Drawing.Point(797, 511);
		groupBox.Location = location;
		this.grpvisible.Name = "grpvisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpvisible;
		size = new System.Drawing.Size(149, 37);
		groupBox2.Size = size;
		this.grpvisible.TabIndex = 16;
		this.grpvisible.TabStop = false;
		this.grpvisible.Text = "GroupBox2";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView7;
		location = new System.Drawing.Point(69, 13);
		dataGridView7.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		this.DataGridView7.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView8.Size = size;
		this.DataGridView7.TabIndex = 28;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView4;
		location = new System.Drawing.Point(6, 19);
		dataGridView9.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		this.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView4;
		size = new System.Drawing.Size(15, 12);
		dataGridView10.Size = size;
		this.DataGridView4.TabIndex = 16;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView5;
		location = new System.Drawing.Point(113, 21);
		dataGridView11.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		this.DataGridView5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView5.TabIndex = 22;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView6;
		location = new System.Drawing.Point(97, 19);
		dataGridView13.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		this.DataGridView6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView6.TabIndex = 27;
		this.GroupBox1.Controls.Add(this.btnProcess);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(12, 513);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(134, 47);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 18;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnProcess;
		location = new System.Drawing.Point(21, 12);
		button5.Location = location;
		this.btnProcess.Name = "btnProcess";
		System.Windows.Forms.Button button6 = this.btnProcess;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnProcess.TabIndex = 3;
		this.btnProcess.Text = "&Process";
		this.btnProcess.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnBack);
		this.GroupBox2.Controls.Add(this.btnUpdate);
		this.GroupBox2.Controls.Add(this.btnExit);
		this.GroupBox2.Controls.Add(this.Button2);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(305, 512);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(390, 48);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 19;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnBack;
		location = new System.Drawing.Point(28, 12);
		button7.Location = location;
		this.btnBack.Name = "btnBack";
		System.Windows.Forms.Button button8 = this.btnBack;
		size = new System.Drawing.Size(116, 33);
		button8.Size = size;
		this.btnBack.TabIndex = 3;
		this.btnBack.Text = "<< &Back to Process";
		this.btnBack.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(328, 14);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.lblTotal);
		this.GroupBox3.Controls.Add(this.lblInterest);
		this.GroupBox3.Controls.Add(this.lblPrincipal);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(0, 7);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(490, 42);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 29;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Member Balance";
		this.lblTotal.AutoSize = true;
		this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTotal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label5 = this.lblTotal;
		location = new System.Drawing.Point(371, 16);
		label5.Location = location;
		this.lblTotal.Name = "lblTotal";
		System.Windows.Forms.Label label6 = this.lblTotal;
		size = new System.Drawing.Size(55, 16);
		label6.Size = size;
		this.lblTotal.TabIndex = 28;
		this.lblTotal.Text = "Label6";
		this.lblInterest.AutoSize = true;
		this.lblInterest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblInterest.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label7 = this.lblInterest;
		location = new System.Drawing.Point(220, 16);
		label7.Location = location;
		this.lblInterest.Name = "lblInterest";
		System.Windows.Forms.Label label8 = this.lblInterest;
		size = new System.Drawing.Size(55, 16);
		label8.Size = size;
		this.lblInterest.TabIndex = 27;
		this.lblInterest.Text = "Label5";
		this.lblPrincipal.AutoSize = true;
		this.lblPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPrincipal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label9 = this.lblPrincipal;
		location = new System.Drawing.Point(66, 16);
		label9.Location = location;
		this.lblPrincipal.Name = "lblPrincipal";
		System.Windows.Forms.Label label10 = this.lblPrincipal;
		size = new System.Drawing.Size(55, 16);
		label10.Size = size;
		this.lblPrincipal.TabIndex = 26;
		this.lblPrincipal.Text = "Label4";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(13, 18);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(47, 13);
		label12.Size = size;
		this.Label2.TabIndex = 23;
		this.Label2.Text = "Principal";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(334, 18);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(31, 13);
		label14.Size = size;
		this.Label3.TabIndex = 25;
		this.Label3.Text = "Total";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(172, 18);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(42, 13);
		label16.Size = size;
		this.Label4.TabIndex = 24;
		this.Label4.Text = "Interest";
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.lblMemberName);
		this.GroupBox4.Controls.Add(this.lblLastBillNo);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.lblLastBillTotal);
		this.GroupBox4.Controls.Add(this.lblLastBillInterest);
		this.GroupBox4.Controls.Add(this.lblLastBillPrin);
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.Label9);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(496, 7);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(490, 75);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 30;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Member Last Bills Details";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(22, 49);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(76, 13);
		label18.Size = size;
		this.Label6.TabIndex = 32;
		this.Label6.Text = "Member Name";
		this.lblMemberName.AutoSize = true;
		this.lblMemberName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemberName.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label19 = this.lblMemberName;
		location = new System.Drawing.Point(104, 46);
		label19.Location = location;
		this.lblMemberName.Name = "lblMemberName";
		System.Windows.Forms.Label label20 = this.lblMemberName;
		size = new System.Drawing.Size(49, 16);
		label20.Size = size;
		this.lblMemberName.TabIndex = 31;
		this.lblMemberName.Text = "Name";
		this.lblLastBillNo.AutoSize = true;
		this.lblLastBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLastBillNo.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label21 = this.lblLastBillNo;
		location = new System.Drawing.Point(64, 16);
		label21.Location = location;
		this.lblLastBillNo.Name = "lblLastBillNo";
		System.Windows.Forms.Label label22 = this.lblLastBillNo;
		size = new System.Drawing.Size(55, 16);
		label22.Size = size;
		this.lblLastBillNo.TabIndex = 30;
		this.lblLastBillNo.Text = "Label4";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label5;
		location = new System.Drawing.Point(22, 18);
		label23.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label24 = this.Label5;
		size = new System.Drawing.Size(40, 13);
		label24.Size = size;
		this.Label5.TabIndex = 29;
		this.Label5.Text = "Bill No.";
		this.lblLastBillTotal.AutoSize = true;
		this.lblLastBillTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLastBillTotal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label25 = this.lblLastBillTotal;
		location = new System.Drawing.Point(425, 16);
		label25.Location = location;
		this.lblLastBillTotal.Name = "lblLastBillTotal";
		System.Windows.Forms.Label label26 = this.lblLastBillTotal;
		size = new System.Drawing.Size(55, 16);
		label26.Size = size;
		this.lblLastBillTotal.TabIndex = 28;
		this.lblLastBillTotal.Text = "Label6";
		this.lblLastBillInterest.AutoSize = true;
		this.lblLastBillInterest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLastBillInterest.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label27 = this.lblLastBillInterest;
		location = new System.Drawing.Point(314, 16);
		label27.Location = location;
		this.lblLastBillInterest.Name = "lblLastBillInterest";
		System.Windows.Forms.Label label28 = this.lblLastBillInterest;
		size = new System.Drawing.Size(55, 16);
		label28.Size = size;
		this.lblLastBillInterest.TabIndex = 27;
		this.lblLastBillInterest.Text = "Label5";
		this.lblLastBillPrin.AutoSize = true;
		this.lblLastBillPrin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLastBillPrin.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label29 = this.lblLastBillPrin;
		location = new System.Drawing.Point(189, 16);
		label29.Location = location;
		this.lblLastBillPrin.Name = "lblLastBillPrin";
		System.Windows.Forms.Label label30 = this.lblLastBillPrin;
		size = new System.Drawing.Size(55, 16);
		label30.Size = size;
		this.lblLastBillPrin.TabIndex = 26;
		this.lblLastBillPrin.Text = "Label4";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label7;
		location = new System.Drawing.Point(136, 18);
		label31.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label32 = this.Label7;
		size = new System.Drawing.Size(47, 13);
		label32.Size = size;
		this.Label7.TabIndex = 23;
		this.Label7.Text = "Principal";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label8;
		location = new System.Drawing.Point(388, 18);
		label33.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label34 = this.Label8;
		size = new System.Drawing.Size(31, 13);
		label34.Size = size;
		this.Label8.TabIndex = 25;
		this.Label8.Text = "Total";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label9;
		location = new System.Drawing.Point(266, 18);
		label35.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label36 = this.Label9;
		size = new System.Drawing.Size(42, 13);
		label36.Size = size;
		this.Label9.TabIndex = 24;
		this.Label9.Text = "Interest";
		this.DataGridViewTextBoxColumn1.Frozen = true;
		this.DataGridViewTextBoxColumn1.HeaderText = "Member Id";
		this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn1.Visible = false;
		this.DataGridViewTextBoxColumn2.Frozen = true;
		this.DataGridViewTextBoxColumn2.HeaderText = "Account Id";
		this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn2.Visible = false;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		dataGridViewCellStyle11.NullValue = null;
		this.DataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridViewTextBoxColumn3.Frozen = true;
		this.DataGridViewTextBoxColumn3.HeaderText = "Code";
		this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this.DataGridViewTextBoxColumn3.ReadOnly = true;
		this.DataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "N2";
		dataGridViewCellStyle12.NullValue = null;
		this.DataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle12;
		this.DataGridViewTextBoxColumn4.Frozen = true;
		this.DataGridViewTextBoxColumn4.HeaderText = "Name";
		this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this.DataGridViewTextBoxColumn4.ReadOnly = true;
		this.DataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn4.Visible = false;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle13.Format = "N2";
		dataGridViewCellStyle13.NullValue = null;
		this.DataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle13;
		this.DataGridViewTextBoxColumn5.Frozen = true;
		this.DataGridViewTextBoxColumn5.HeaderText = "Prin.Bal";
		this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this.DataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn5.Visible = false;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle14.Format = "N2";
		dataGridViewCellStyle14.NullValue = null;
		this.DataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle14;
		this.DataGridViewTextBoxColumn6.Frozen = true;
		this.DataGridViewTextBoxColumn6.HeaderText = "Int.Bal";
		this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this.DataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn6.Visible = false;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle15.Format = "N2";
		dataGridViewCellStyle15.NullValue = null;
		this.DataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle15;
		this.DataGridViewTextBoxColumn7.Frozen = true;
		this.DataGridViewTextBoxColumn7.HeaderText = "Total";
		this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this.DataGridViewTextBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn7.Visible = false;
		this.DataGridViewTextBoxColumn8.HeaderText = "Cheque No";
		this.DataGridViewTextBoxColumn8.MaxInputLength = 20;
		this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this.DataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn8.Visible = false;
		dataGridViewCellStyle16.Format = "d";
		dataGridViewCellStyle16.NullValue = "/  /";
		this.DataGridViewTextBoxColumn9.DefaultCellStyle = dataGridViewCellStyle16;
		this.DataGridViewTextBoxColumn9.HeaderText = "Cheque Date";
		this.DataGridViewTextBoxColumn9.MaxInputLength = 20;
		this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
		this.DataGridViewTextBoxColumn9.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn10.HeaderText = "Bank Name";
		this.DataGridViewTextBoxColumn10.MaxInputLength = 25;
		this.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
		this.DataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle17.Format = "N2";
		dataGridViewCellStyle17.NullValue = null;
		this.DataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle17;
		this.DataGridViewTextBoxColumn11.HeaderText = "Amount";
		this.DataGridViewTextBoxColumn11.MaxInputLength = 80;
		this.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
		this.DataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle18.Format = "N2";
		dataGridViewCellStyle18.NullValue = null;
		this.DataGridViewTextBoxColumn12.DefaultCellStyle = dataGridViewCellStyle18;
		this.DataGridViewTextBoxColumn12.HeaderText = "Prin.";
		this.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
		this.DataGridViewTextBoxColumn12.ReadOnly = true;
		this.DataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle19.Format = "N2";
		dataGridViewCellStyle19.NullValue = null;
		this.DataGridViewTextBoxColumn13.DefaultCellStyle = dataGridViewCellStyle19;
		this.DataGridViewTextBoxColumn13.HeaderText = "Int";
		this.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
		this.DataGridViewTextBoxColumn13.ReadOnly = true;
		this.DataGridViewTextBoxColumn13.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn13.Visible = false;
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle20.Format = "N2";
		dataGridViewCellStyle20.NullValue = null;
		this.DataGridViewTextBoxColumn14.DefaultCellStyle = dataGridViewCellStyle20;
		this.DataGridViewTextBoxColumn14.HeaderText = "Particular1";
		this.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
		this.DataGridViewTextBoxColumn14.ReadOnly = true;
		this.DataGridViewTextBoxColumn14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn14.Visible = false;
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle21.Format = "N2";
		dataGridViewCellStyle21.NullValue = null;
		this.DataGridViewTextBoxColumn15.DefaultCellStyle = dataGridViewCellStyle21;
		this.DataGridViewTextBoxColumn15.HeaderText = "Particular2";
		this.DataGridViewTextBoxColumn15.MaxInputLength = 80;
		this.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
		this.DataGridViewTextBoxColumn15.ReadOnly = true;
		this.DataGridViewTextBoxColumn15.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewTextBoxColumn15.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn16.HeaderText = "Particular2";
		this.DataGridViewTextBoxColumn16.MaxInputLength = 80;
		this.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16";
		this.DataGridViewTextBoxColumn16.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn17.HeaderText = "Particular2";
		this.DataGridViewTextBoxColumn17.MaxInputLength = 80;
		this.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17";
		this.DataGridViewTextBoxColumn17.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn17.Visible = false;
		dataGridViewCellStyle22.Format = "d";
		dataGridViewCellStyle22.NullValue = null;
		this.DataGridViewTextBoxColumn18.DefaultCellStyle = dataGridViewCellStyle22;
		this.DataGridViewTextBoxColumn18.HeaderText = "Column20";
		this.DataGridViewTextBoxColumn18.MaxInputLength = 80;
		this.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18";
		this.DataGridViewTextBoxColumn18.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn18.Visible = false;
		this.DataGridViewTextBoxColumn19.HeaderText = "Mem_SubGroupId";
		this.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19";
		this.DataGridViewTextBoxColumn19.Visible = false;
		this.DataGridViewTextBoxColumn20.HeaderText = "Mem_GroupId";
		this.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20";
		this.DataGridViewTextBoxColumn20.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn20.Visible = false;
		this.DataGridViewTextBoxColumn21.HeaderText = "Mem_MainGroupId";
		this.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21";
		this.DataGridViewTextBoxColumn21.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn21.Visible = false;
		this.DataGridViewTextBoxColumn22.HeaderText = "Account_SubGroupId";
		this.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22";
		this.DataGridViewTextBoxColumn22.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn22.Visible = false;
		this.DataGridViewTextBoxColumn23.HeaderText = "Account_GroupId";
		this.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23";
		this.DataGridViewTextBoxColumn23.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn23.Visible = false;
		this.DataGridViewTextBoxColumn24.HeaderText = "Account_MainGroupId";
		this.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24";
		this.DataGridViewTextBoxColumn24.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn24.Visible = false;
		this.DataGridViewTextBoxColumn25.HeaderText = "Account_Id";
		this.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25";
		this.DataGridViewTextBoxColumn25.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn25.Visible = false;
		this.DataGridViewTextBoxColumn26.HeaderText = "Account_Code";
		this.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26";
		this.DataGridViewTextBoxColumn26.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn26.Visible = false;
		this.DataGridViewTextBoxColumn27.HeaderText = "Bill No";
		this.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27";
		this.DataGridViewTextBoxColumn27.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn27.Visible = false;
		this.DataGridViewTextBoxColumn28.HeaderText = "Bill_Prin";
		this.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28";
		this.DataGridViewTextBoxColumn28.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn28.Visible = false;
		this.DataGridViewTextBoxColumn29.HeaderText = "Bill_int";
		this.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29";
		this.DataGridViewTextBoxColumn29.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.DataGridViewTextBoxColumn29.Visible = false;
		dataGridViewCellStyle23.Format = "  /  /    ";
		dataGridViewCellStyle23.NullValue = null;
		this.GridDateControl1.DefaultCellStyle = dataGridViewCellStyle23;
		this.GridDateControl1.HeaderText = "Date";
		this.GridDateControl1.Name = "GridDateControl1";
		dataGridViewCellStyle24.Format = "  /  /    ";
		dataGridViewCellStyle24.NullValue = null;
		this.GridDateControl2.DefaultCellStyle = dataGridViewCellStyle24;
		this.GridDateControl2.HeaderText = "Date";
		this.GridDateControl2.Name = "GridDateControl2";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 569);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.grpvisible);
		this.Controls.Add(this.DataGridView3);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMultiReceiptMaster1";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Multi Receipt Master";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.grpvisible.ResumeLayout(false);
		this.grpvisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmMultiReceiptMaster1_Load(object sender, EventArgs e)
	{
		grpvisible.Visible = false;
		btnProcess.Enabled = true;
		btnBack.Enabled = false;
		btnUpdate.Enabled = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		if (Operators.CompareString(MyProject.Forms.frmMultiReceiptMemberSelect1.lblDateOk.Text, "Yes", false) == 0)
		{
			Constant.dateRangeto = MyProject.Forms.frmMultiReceiptMemberSelect1.mtxtDate.Text;
			Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdatesql(Constant.dateRangeto);
		}
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = ((Operators.CompareString(lblMemForm.Text, "", false) != 0) ? new OleDbDataAdapter("SELECT SocMember.SocMemId, SocMember.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocMember.BankName FROM SocMember INNER JOIN SocAccountMain ON SocMember.SocAccountMainId = SocAccountMain.SocAccountMainId  WHERE (((SocMember.MemCode)>= '" + lblMemForm.Text.Trim() + "' AND (SocMember.MemCode)<='" + lblMemTo.Text.Trim() + "')) ORDER BY SocMember.MemCode", selectConnection) : new OleDbDataAdapter("SELECT SocMember.SocMemId, SocMember.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.Op_Prin, SocMember.Op_Int, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocMember.BankName FROM SocMember INNER JOIN SocAccountMain ON SocMember.SocAccountMainId = SocAccountMain.SocAccountMainId ORDER BY SocMember.MemCode", selectConnection));
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 400;
		cmb_Code.DisplayMember = "MemCode";
		cmb_Code.ValueMember = "SocAccountMainId";
		cmb_Code.DataSource = dataTable;
		cmb_Name.DisplayMember = "MemName";
		cmb_Name.ValueMember = "SocAccountMainId";
		cmb_Name.DataSource = dataTable;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE (((SocTran.SocTranType)<>'OPBR'))GROUP BY SocTran.SocAccountMainId", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.*,SocAccountMain.SocSubGroupId,SocAccountMain.SocGroupId,SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId WHERE (SocAccountMain.SocAccountType=1 AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " ) order by AccName asc", selectConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		cmb_bank.DataSource = dataTable3;
		cmb_bank.DisplayMember = "AccName";
		cmb_bank.ValueMember = "SocAccountMainId";
		if (Operators.CompareString(MyProject.Forms.frmMultiReceiptMemberSelect1.lblDateOk.Text, "Yes", false) == 0)
		{
			OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (((SocTran.SocTranType)='MBil') AND ((SocTran.MainAccount)='Y')) And (SocTran.SocTranDate)=#" + Constant.dateRangeto + "# ORDER BY SocTran.SocTranNo", selectConnection);
			DataTable dataTable4 = new DataTable("SocTran");
			oleDbDataAdapter4.Fill(dataTable4);
			DataGridView7.DataSource = dataTable4;
			DataGridView7.ReadOnly = true;
			DataGridView7.RowHeadersVisible = false;
			DataGridView7.AllowUserToAddRows = false;
		}
		DataGridView3.RowCount = 25;
		checked
		{
			int num = (int)Math.Round(Conversion.Val(MyProject.Forms.frmMultiReceiptMemberSelect1.txtNo.Text));
			i = 0;
			int num5;
			int num4;
			do
			{
				int num2 = MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView1.RowCount - 1;
				j = 0;
				while (true)
				{
					int num3 = j;
					num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					if ((double)num == Conversion.Val(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView1.Rows[j].Cells[7].Value)))
					{
						num++;
						j = 0;
					}
					j++;
				}
				DataGridView3.Rows[i].Cells[2].Value = num;
				DataGridView3.Rows[i].Cells[9].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.cmbCashbank.SelectedValue);
				DataGridView3.Rows[i].Cells[24].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView2.CurrentRow.Cells[18].Value);
				DataGridView3.Rows[i].Cells[25].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView2.CurrentRow.Cells[19].Value);
				DataGridView3.Rows[i].Cells[26].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView2.CurrentRow.Cells[20].Value);
				DataGridView3.Rows[i].Cells[27].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView2.CurrentRow.Cells[1].Value);
				DataGridView3.Rows[i].Cells[28].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView2.CurrentRow.Cells[2].Value);
				DataGridView3.Rows[i].Cells[10].Value = "Cheque No.";
				DataGridView3.Rows[i].Cells[14].Value = 0;
				DataGridView3.Rows[i].Cells[15].Value = 0;
				DataGridView3.Rows[i].Cells[16].Value = 0;
				num++;
				i++;
				num5 = i;
				num4 = 24;
			}
			while (num5 <= num4);
			DataGridView3.Columns[4].ValueType = typeof(double);
			DataGridView3.Columns[5].ValueType = typeof(double);
			DataGridView3.Columns[6].ValueType = typeof(double);
			DataGridView3.Columns[14].ValueType = typeof(double);
			DataGridView3.Columns[15].ValueType = typeof(double);
			DataGridView3.Columns[16].ValueType = typeof(double);
			OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, SocTran.AccName1, SocTran.SocTranType, SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount FROM SocTran WHERE(((SocTran.SocTranType) = 'MBil') And ((SocTran.MainAccount) = 'Y')) ORDER BY SocTran.SocAccountMainId, SocTran.SocTranDate DESC", selectConnection);
			DataTable dataTable5 = new DataTable("SocTran");
			oleDbDataAdapter5.Fill(dataTable5);
			DataGridView6.DataSource = dataTable5;
			DataGridView6.ReadOnly = true;
			DataGridView5.RowCount = DataGridView1.RowCount;
			DataGridView5.ColumnCount = 11;
			int num6 = DataGridView1.RowCount - 1;
			i = 0;
			while (true)
			{
				int num7 = i;
				num4 = num6;
				if (num7 > num4)
				{
					break;
				}
				DataGridView5.Rows[i].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[1].Value);
				DataGridView5.Rows[i].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[2].Value);
				DataGridView5.Rows[i].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[4].Value);
				DataGridView5.Rows[i].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[5].Value);
				DataGridView5.Rows[i].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[4].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[5].Value));
				DataGridView5.Rows[i].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[6].Value);
				DataGridView5.Rows[i].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[7].Value);
				DataGridView5.Rows[i].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[8].Value);
				DataGridView5.Rows[i].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[i].Cells[9].Value);
				int num8 = DataGridView2.RowCount - 1;
				j = 0;
				while (true)
				{
					int num9 = j;
					num4 = num8;
					if (num9 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[i].Cells[1].Value, DataGridView2.Rows[j].Cells[0].Value, false))
					{
						DataGridView5.Rows[i].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[j].Cells[1].Value);
						DataGridView5.Rows[i].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[j].Cells[2].Value);
						DataGridView5.Rows[i].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[6].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[j].Cells[1].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[j].Cells[2].Value));
					}
					j++;
				}
				i++;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void DataGridView3_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 3)
		{
			DataGridView3.Rows[e.RowIndex].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[3].Value);
			DataGridView3.Rows[e.RowIndex].Cells[8].Selected = true;
		}
		if (e.ColumnIndex == 4)
		{
			DataGridView3.Rows[e.RowIndex].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[4].Value);
		}
		checked
		{
			if ((e.ColumnIndex == 3) | (e.ColumnIndex == 4))
			{
				int num = DataGridView5.RowCount - 1;
				i = 0;
				while (true)
				{
					int num2 = i;
					int num3 = num;
					if (num2 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[e.RowIndex].Cells[3].Value, DataGridView5.Rows[i].Cells[0].Value, false))
					{
						DataGridView3.Rows[e.RowIndex].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[0].Value);
						DataGridView3.Rows[e.RowIndex].Cells[5].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[2].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[4].Value));
						DataGridView3.Rows[e.RowIndex].Cells[6].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[3].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[5].Value));
						DataGridView3.Rows[e.RowIndex].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[6].Value);
						DataGridView3.Rows[e.RowIndex].Cells[21].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[7].Value);
						DataGridView3.Rows[e.RowIndex].Cells[22].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[8].Value);
						DataGridView3.Rows[e.RowIndex].Cells[23].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[i].Cells[9].Value);
						vbank = Conversions.ToString(DataGridView5.Rows[i].Cells[10].Value);
					}
					i++;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView3.Rows[e.RowIndex].Cells[9].FormattedValue, (object)"", false))
				{
					DataGridView3.Rows[e.RowIndex].Cells[9].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMultiReceiptMemberSelect1.cmbCashbank.SelectedValue);
				}
			}
			if (e.ColumnIndex == 9)
			{
				DataGridView3.Rows[e.RowIndex].Cells[24].Value = RuntimeHelpers.GetObjectValue(DataGridView4.CurrentRow.Cells[18].Value);
				DataGridView3.Rows[e.RowIndex].Cells[25].Value = RuntimeHelpers.GetObjectValue(DataGridView4.CurrentRow.Cells[19].Value);
				DataGridView3.Rows[e.RowIndex].Cells[26].Value = RuntimeHelpers.GetObjectValue(DataGridView4.CurrentRow.Cells[20].Value);
				DataGridView3.Rows[e.RowIndex].Cells[27].Value = RuntimeHelpers.GetObjectValue(DataGridView4.CurrentRow.Cells[1].Value);
				DataGridView3.Rows[e.RowIndex].Cells[28].Value = RuntimeHelpers.GetObjectValue(DataGridView4.CurrentRow.Cells[2].Value);
			}
			if (e.ColumnIndex != 14)
			{
				return;
			}
			if (Operators.CompareString(Constant.SocIntprio, "Interest First", false) == 0)
			{
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)) <= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[6].Value)))
				{
					DataGridView3.Rows[e.RowIndex].Cells[16].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)), 2);
					DataGridView3.Rows[e.RowIndex].Cells[15].Value = 0;
				}
				else
				{
					DataGridView3.Rows[e.RowIndex].Cells[16].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[6].Value)), 2);
					DataGridView3.Rows[e.RowIndex].Cells[15].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[6].Value)), 2);
				}
			}
			else if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)) <= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[5].Value)))
			{
				DataGridView3.Rows[e.RowIndex].Cells[16].Value = 0;
				DataGridView3.Rows[e.RowIndex].Cells[15].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)), 2);
			}
			else if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[5].Value)) <= Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[6].Value)))
			{
				DataGridView3.Rows[e.RowIndex].Cells[16].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[5].Value)), 2);
				DataGridView3.Rows[e.RowIndex].Cells[15].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[5].Value)), 2);
			}
			else
			{
				DataGridView3.Rows[e.RowIndex].Cells[16].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[6].Value)), 2);
				DataGridView3.Rows[e.RowIndex].Cells[15].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[14].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[6].Value)), 2);
			}
		}
	}

	private void DataGridView3_CellEnter(object sender, DataGridViewCellEventArgs e)
	{
		lblPrincipal.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[5].Value)).ToString("0.00");
		lblInterest.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[6].Value)).ToString("0.00");
		lblTotal.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[e.RowIndex].Cells[7].Value)).ToString("0.00");
		lblLastBillNo.Text = "0";
		lblLastBillPrin.Text = "0.00";
		lblLastBillInterest.Text = "0.00";
		lblLastBillTotal.Text = "0.00";
		checked
		{
			if (DataGridView7.RowCount > 0)
			{
				int num = DataGridView7.RowCount - 1;
				j = 0;
				while (true)
				{
					int num2 = j;
					int num3 = num;
					if (num2 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView7.Rows[j].Cells[2].Value, DataGridView3.Rows[e.RowIndex].Cells[1].Value, false))
					{
						lblLastBillNo.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[j].Cells[7].Value)));
						lblLastBillPrin.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[j].Cells[12].Value)).ToString("0.00");
						lblLastBillInterest.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[j].Cells[11].Value)).ToString("0.00");
						lblLastBillTotal.Text = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[j].Cells[13].Value)).ToString("0.00");
					}
					j++;
				}
			}
			if (DataGridView1.RowCount <= 0)
			{
				return;
			}
			int num4 = DataGridView1.RowCount - 1;
			j = 0;
			while (true)
			{
				int num5 = j;
				int num3 = num4;
				if (num5 <= num3)
				{
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[j].Cells[1].Value, DataGridView3.Rows[e.RowIndex].Cells[3].Value, false))
					{
						lblMemberName.Text = Conversions.ToString(DataGridView1.Rows[j].Cells[3].Value);
					}
					j++;
					continue;
				}
				break;
			}
		}
	}

	private void DataGridView3_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		if ((e.ColumnIndex >= 14) & (e.ColumnIndex <= 16))
		{
			if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.FormattedValue)))
			{
				DataGridView3.Rows[e.RowIndex].ErrorText = "only numeric value.";
				btnProcess.Enabled = false;
				e.Cancel = true;
			}
			else
			{
				btnProcess.Enabled = true;
			}
		}
		if (e.ColumnIndex != 8 || !Operators.ConditionalCompareObjectNotEqual(e.FormattedValue, (object)"", false))
		{
			return;
		}
		if (!Information.IsDate(RuntimeHelpers.GetObjectValue(e.FormattedValue)))
		{
			DataGridView3.Rows[e.RowIndex].ErrorText = "only date value.";
			btnProcess.Enabled = false;
			e.Cancel = true;
			return;
		}
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.VdateRange(Conversions.ToDate(e.FormattedValue)))
		{
			btnProcess.Enabled = false;
			e.Cancel = true;
		}
		else
		{
			btnProcess.Enabled = true;
		}
		btnProcess.Enabled = true;
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string text = "";
		int num = 1;
		checked
		{
			int num2 = DataGridView3.RowCount - 2;
			i = 0;
			while (true)
			{
				int num3 = i;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectGreater(DataGridView3.Rows[i].Cells[14].Value, (object)0, false))
				{
					string text2 = "";
					string text3 = "";
					string text4 = "";
					string text5 = "";
					string text6 = "";
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[11].Value)))
					{
						DataGridView3.Rows[i].Cells[11].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[12].Value)))
					{
						DataGridView3.Rows[i].Cells[12].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[13].Value)))
					{
						DataGridView3.Rows[i].Cells[13].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[17].Value)))
					{
						DataGridView3.Rows[i].Cells[17].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[18].Value)))
					{
						DataGridView3.Rows[i].Cells[18].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[19].Value)))
					{
						DataGridView3.Rows[i].Cells[19].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[20].Value)))
					{
						DataGridView3.Rows[i].Cells[20].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[10].Value)))
					{
						DataGridView3.Rows[i].Cells[10].Value = "";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[28].Value)))
					{
						DataGridView3.Rows[i].Cells[28].Value = "";
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[11].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[11].Value = DataGridView3.Rows[i].Cells[11].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[12].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[12].Value = DataGridView3.Rows[i].Cells[12].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[13].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[13].Value = DataGridView3.Rows[i].Cells[13].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[17].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[17].Value = DataGridView3.Rows[i].Cells[17].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[18].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[18].Value = DataGridView3.Rows[i].Cells[18].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[19].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[19].Value = DataGridView3.Rows[i].Cells[19].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[20].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[20].Value = DataGridView3.Rows[i].Cells[20].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[12].Value, (object)"", false))
					{
						text2 = DataGridView3.Rows[i].Cells[12].Value.ToString().Trim();
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[18].Value, (object)"", false))
					{
						text2 = DataGridView3.Rows[i].Cells[18].Value.ToString().Trim();
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[13].Value, (object)"", false))
					{
						text2 = text2 + "-" + DataGridView3.Rows[i].Cells[13].Value.ToString().Trim();
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[17].Value, (object)"", false))
					{
						text2 = text2 + "-" + DataGridView3.Rows[i].Cells[17].Value.ToString().Trim();
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[19].Value, (object)"", false))
					{
						text3 = text3 + " " + DataGridView3.Rows[i].Cells[19].Value.ToString().Trim();
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[20].Value, (object)"", false))
					{
						text3 = text3 + " " + DataGridView3.Rows[i].Cells[20].Value.ToString().Trim();
					}
					DataGridView3.Rows[i].Cells[8].Value = DataGridView3.Rows[i].Cells[8].Value.ToString().Replace(".", "/");
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[10].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[10].Value = DataGridView3.Rows[i].Cells[10].Value.ToString().Replace("'", "''");
					}
					if (Operators.ConditionalCompareObjectNotEqual(DataGridView3.Rows[i].Cells[28].Value, (object)"", false))
					{
						DataGridView3.Rows[i].Cells[28].Value = DataGridView3.Rows[i].Cells[28].Value.ToString().Replace("'", "''");
					}
					text4 = Conversions.ToString(DataGridView3.Rows[i].Cells[9].FormattedValue);
					text4 = text4.ToString().Replace("'", "''");
					text5 = Conversions.ToString(DataGridView3.Rows[i].Cells[4].FormattedValue);
					text5 = text5.ToString().Replace("'", "''");
					text6 = Conversions.ToString(DataGridView3.Rows[i].Cells[3].FormattedValue);
					text6 = text6.ToString().Replace("'", "''");
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName, Accname1, MainAccount, InstName ) values (2,'", DataGridView3.Rows[i].Cells[27].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[24].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[25].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[26].Value), (object)"','"), (object)"MRct','"), (object)""), DataGridView3.Rows[i].Cells[2].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[8].FormattedValue), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[16].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[15].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)), 2)), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[11].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[12].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[13].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[17].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[18].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[19].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[20].Value), (object)"','"), (object)""), (object)text4), (object)" ','"), (object)""), (object)text6), (object)" ','"), (object)"Y','"), (object)""), DataGridView3.Rows[i].Cells[10].Value), (object)" ')"));
					OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal+ " + Conversions.ToString(Conversion.Val((object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)), 2))), ", Tr_Db = Tr_Db + "), Conversions.ToString(Conversion.Val((object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)), 2)))), " where SocAccountMainId ="), DataGridView3.Rows[i].Cells[27].Value), (object)""));
					OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection.Close();
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, MainAccount, InstName ) values (2,'", DataGridView3.Rows[i].Cells[1].Value), (object)" ','"), (object)""), DataGridView3.Rows[i].Cells[21].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[22].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[23].Value), (object)"','"), (object)"MRct','"), (object)""), DataGridView3.Rows[i].Cells[2].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[8].FormattedValue), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[16].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[15].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)), 2)), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[11].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[12].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[13].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[17].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[18].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[19].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[20].Value), (object)"','"), (object)"N','"), (object)""), DataGridView3.Rows[i].Cells[10].Value), (object)" ')"));
					OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection.Close();
					text = "update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[15].Value)), 2)) + ", Cl_Int = Cl_Int - " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[16].Value)), 2)) + ", CrTR_Prin = CrTR_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[15].Value)), 2)) + ", CrTR_Int = CrTR_Int + " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[16].Value)), 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[1].Value))) + "";
					OleDbCommand oleDbCommand4 = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection.Close();
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView3.Rows[i].Cells[27].Value), (object)" ','"), (object)""), DataGridView3.Rows[i].Cells[8].FormattedValue), (object)"','"), (object)"2','"), (object)""), DataGridView3.Rows[i].Cells[2].Value), (object)"','"), (object)"1','"), (object)"N','"), (object)""), DataGridView3.Rows[i].Cells[8].FormattedValue), (object)"','"), (object)"MRct','"), (object)""), DataGridView3.Rows[i].Cells[2].Value), (object)"','"), (object)""), (object)text6), (object)"','"), (object)""), (object)text5), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[11].Value), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)), 2)), (object)"','"), (object)"0','"), (object)""), (object)text2), (object)"','"), (object)""), (object)text3), (object)"','"), (object)"')"));
					oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection.Close();
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView3.Rows[i].Cells[1].Value), (object)" ','"), (object)""), DataGridView3.Rows[i].Cells[8].FormattedValue), (object)"','"), (object)"2','"), (object)""), DataGridView3.Rows[i].Cells[2].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[8].FormattedValue), (object)"','"), (object)"MRct','"), (object)""), DataGridView3.Rows[i].Cells[2].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[28].Value), (object)"','"), (object)""), (object)text4), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[15].Value)), 2)), (object)"','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[16].Value)), 2)), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)), 2)), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[11].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[12].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[13].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[17].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[18].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[19].Value), (object)"','"), (object)""), DataGridView3.Rows[i].Cells[20].Value), (object)"')"));
					oleDbCommand3 = new OleDbCommand(text, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				i++;
			}
			Close();
			MyProject.Forms.frmMultiReceiptMemberSelect1.Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnProcess_Click(object sender, EventArgs e)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			int num = DataGridView3.RowCount - 2;
			i = 0;
			while (true)
			{
				int num2 = i;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)) < 0.0)
				{
					Interaction.MsgBox((object)"Negative Amount", (MsgBoxStyle)0, (object)null);
					DataGridView3.Focus();
					DataGridView3.Rows[i].Cells[14].Selected = true;
					DataGridView3.CurrentCell = DataGridView3[14, i];
					return;
				}
				if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[2].Value)))
				{
					Interaction.MsgBox((object)"Not a Number", (MsgBoxStyle)0, (object)null);
					DataGridView3.Focus();
					DataGridView3.Rows[i].Cells[2].Selected = true;
					DataGridView3.CurrentCell = DataGridView3[2, i];
					return;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[2].Value)) <= 0.0)
				{
					Interaction.MsgBox((object)"Negative Number", (MsgBoxStyle)0, (object)null);
					DataGridView3.Focus();
					DataGridView3.Rows[i].Cells[2].Selected = true;
					DataGridView3.CurrentCell = DataGridView3[2, i];
					return;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)) != Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[15].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[16].Value)))
				{
					Interaction.MsgBox((object)"Principal & Interest Amount does not match", (MsgBoxStyle)0, (object)null);
					DataGridView3.Columns[15].Visible = true;
					DataGridView3.Columns[16].Visible = true;
					DataGridView3.Focus();
					DataGridView3.Rows[i].Cells[14].Selected = true;
					DataGridView3.CurrentCell = DataGridView3[14, i];
					return;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[14].Value)) > 0.0)
				{
					DataGridView3.Rows[i].Cells[8].Value = MyProject.Forms.frmMultiReceiptMemberSelect1.mtxtRecDate.Text;
					if (!Information.IsDate(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[8].Value)))
					{
						DataGridView3.Focus();
						DataGridView3.Rows[i].Cells[8].Selected = true;
						DataGridView3.CurrentCell = DataGridView3[8, i];
						Interaction.MsgBox((object)"Date Required", (MsgBoxStyle)0, (object)null);
						return;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.Vdate(DataGridView3.Rows[i].Cells[8].Value.ToString()))
					{
						DataGridView3.Focus();
						DataGridView3.Rows[i].Cells[8].Selected = true;
						DataGridView3.CurrentCell = DataGridView3[8, i];
						Interaction.MsgBox((object)"Not Valid Date", (MsgBoxStyle)0, (object)null);
						return;
					}
					if (!generalValidation.VdateRange(Conversions.ToDate(DataGridView3.Rows[i].Cells[8].Value)))
					{
						DataGridView3.Focus();
						DataGridView3.Rows[i].Cells[8].Selected = true;
						DataGridView3.CurrentCell = DataGridView3[8, i];
						return;
					}
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[1].Value)))
					{
						Interaction.MsgBox((object)"Not a Valid Member", (MsgBoxStyle)0, (object)null);
						DataGridView3.Focus();
						DataGridView3.Rows[i].Cells[2].Selected = true;
						DataGridView3.CurrentCell = DataGridView3[3, i];
						return;
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[1].Value)) <= 0.0)
					{
						Interaction.MsgBox((object)"Not a Valid Member", (MsgBoxStyle)0, (object)null);
						DataGridView3.Focus();
						DataGridView3.Rows[i].Cells[2].Selected = true;
						DataGridView3.CurrentCell = DataGridView3[3, i];
						return;
					}
					int num4 = DataGridView3.RowCount - 2;
					j = 0;
					while (true)
					{
						int num5 = j;
						num3 = num4;
						if (num5 > num3)
						{
							break;
						}
						int num6 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[i].Cells[2].Value)));
						int num7 = i;
						if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DataGridView3.Rows[j].Cells[2].Value, (object)num6, false), (object)(j != i))))
						{
							DataGridView3.Focus();
							DataGridView3.Rows[i].Cells[2].Selected = true;
							DataGridView3.CurrentCell = DataGridView3[2, i];
							Interaction.MsgBox((object)"Duplicate Receipt", (MsgBoxStyle)0, (object)null);
							return;
						}
						j++;
					}
					int num8 = MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView1.RowCount - 1;
					j = 0;
					while (true)
					{
						int num9 = j;
						num3 = num8;
						if (num9 > num3)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmMultiReceiptMemberSelect1.DataGridView1.Rows[j].Cells[7].Value, DataGridView3.Rows[i].Cells[2].Value, false))
						{
							DataGridView3.Focus();
							DataGridView3.Rows[i].Cells[2].Selected = true;
							DataGridView3.CurrentCell = DataGridView3[2, i];
							Interaction.MsgBox((object)"Duplicate Receipt", (MsgBoxStyle)0, (object)null);
							return;
						}
						j++;
					}
				}
				i++;
			}
			btnProcess.Enabled = false;
			btnUpdate.Enabled = true;
			btnBack.Enabled = true;
		}
	}

	private void btnBack_Click(object sender, EventArgs e)
	{
		btnProcess.Enabled = true;
		btnUpdate.Enabled = false;
		btnBack.Enabled = false;
	}

	private void DataGridView3_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		if (DataGridView3.CurrentCell.ColumnIndex == 13)
		{
			TextBox textBox = (TextBox)e.Control;
			textBox.KeyDown += DataGridView3_EditingModeKeyDown;
		}
	}

	private void DataGridView3_EditingModeKeyDown(object sender, KeyEventArgs e)
	{
		if (DataGridView3.CurrentCell.ColumnIndex != 13)
		{
			return;
		}
		if (e.KeyCode == Keys.F5)
		{
			MyProject.Forms.frmPartList.lblParType.Text = "Bank";
			MyProject.Forms.frmPartList.ShowDialog();
			if (Operators.CompareString(MyProject.Forms.frmPartList.lblPart.Text, "Part", false) != 0)
			{
				DataGridView3.CurrentCell.Value = MyProject.Forms.frmPartList.lblPart.Text;
			}
			DataGridView3.Rows[DataGridView3.CurrentRow.Index].Cells[14].Selected = true;
			DataGridView3.CurrentCell = DataGridView3[14, DataGridView3.CurrentRow.Index];
		}
		if ((e.Control && e.KeyCode == Keys.B) ? true : false)
		{
			DataGridView3.CurrentCell.Value = vbank;
			DataGridView3.Rows[DataGridView3.CurrentRow.Index].Cells[14].Selected = true;
			DataGridView3.CurrentCell = DataGridView3[14, DataGridView3.CurrentRow.Index];
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}
}
