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
public class frmReceiptDetails : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTranId")]
	private Label _lblTranId;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("txtCashBank")]
	private TextBox _txtCashBank;

	[AccessedThroughProperty("lblMainGroupId")]
	private Label _lblMainGroupId;

	[AccessedThroughProperty("lblGroupId")]
	private Label _lblGroupId;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("lblSubGroupId")]
	private Label _lblSubGroupId;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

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

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("lblAccountName")]
	private Label _lblAccountName;

	[AccessedThroughProperty("txtPart3")]
	private TextBox _txtPart3;

	[AccessedThroughProperty("txtPart1")]
	private TextBox _txtPart1;

	[AccessedThroughProperty("txtPerson")]
	private TextBox _txtPerson;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("lblTotal")]
	private Label _lblTotal;

	[AccessedThroughProperty("txtBillNo")]
	private TextBox _txtBillNo;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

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

	[AccessedThroughProperty("btnAddGrid")]
	private Button _btnAddGrid;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lblDrTotal")]
	private Label _lblDrTotal;

	[AccessedThroughProperty("lblCrTotal")]
	private Label _lblCrTotal;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnUpdateGrid")]
	private Button _btnUpdateGrid;

	[AccessedThroughProperty("btnDeleteGrid")]
	private Button _btnDeleteGrid;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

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

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbCashbank")]
	private ComboBox _cmbCashbank;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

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
			_txtAmount = value;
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
			_txtPart2 = value;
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
			_txtPart1 = value;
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
			_txtBillNo = value;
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
			_txtChqNo = value;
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
			_cmbDrCr = value;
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

	internal virtual Label lblDrTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDrTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDrTotal = value;
		}
	}

	internal virtual Label lblCrTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCrTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCrTotal = value;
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
			if (_txtNo != null)
			{
				_txtNo.TextChanged -= value2;
				_txtNo.LostFocus -= value3;
			}
			_txtNo = value;
			if (_txtNo != null)
			{
				_txtNo.TextChanged += value2;
				_txtNo.LostFocus += value3;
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
			EventHandler value2 = mtxtDate_Validated;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated -= value2;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.Validated += value2;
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
			_cmbCashbank = value;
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

	[DebuggerNonUserCode]
	public frmReceiptDetails()
	{
		base.Load += frmReceiptDetails_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmReceiptDetails));
		this.lblTranId = new System.Windows.Forms.Label();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.txtCashBank = new System.Windows.Forms.TextBox();
		this.lblMainGroupId = new System.Windows.Forms.Label();
		this.lblGroupId = new System.Windows.Forms.Label();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.lblSubGroupId = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtPart2 = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.lblAccountName = new System.Windows.Forms.Label();
		this.txtPart3 = new System.Windows.Forms.TextBox();
		this.txtPart1 = new System.Windows.Forms.TextBox();
		this.txtPerson = new System.Windows.Forms.TextBox();
		this.btnList = new System.Windows.Forms.Button();
		this.lblTotal = new System.Windows.Forms.Label();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtChqDate = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtChqNo = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cmbDrCr = new System.Windows.Forms.ComboBox();
		this.btnAddGrid = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblDrTotal = new System.Windows.Forms.Label();
		this.lblCrTotal = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnUpdateGrid = new System.Windows.Forms.Button();
		this.btnDeleteGrid = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.Label5 = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbCashbank = new System.Windows.Forms.ComboBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.SuspendLayout();
		this.lblTranId.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTranId;
		System.Drawing.Point location = new System.Drawing.Point(499, 16);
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
		location = new System.Drawing.Point(548, 33);
		dataGridView.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView4;
		size = new System.Drawing.Size(18, 19);
		dataGridView2.Size = size;
		this.DataGridView4.TabIndex = 118;
		this.txtCashBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtCashBank;
		location = new System.Drawing.Point(550, 53);
		textBox.Location = location;
		this.txtCashBank.Name = "txtCashBank";
		System.Windows.Forms.TextBox textBox2 = this.txtCashBank;
		size = new System.Drawing.Size(15, 22);
		textBox2.Size = size;
		this.txtCashBank.TabIndex = 126;
		this.txtCashBank.Text = "0";
		this.lblMainGroupId.AutoSize = true;
		this.lblMainGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblMainGroupId;
		location = new System.Drawing.Point(552, 14);
		label3.Location = location;
		this.lblMainGroupId.Name = "lblMainGroupId";
		System.Windows.Forms.Label label4 = this.lblMainGroupId;
		size = new System.Drawing.Size(15, 16);
		label4.Size = size;
		this.lblMainGroupId.TabIndex = 128;
		this.lblMainGroupId.Text = "0";
		this.lblGroupId.AutoSize = true;
		this.lblGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblGroupId;
		location = new System.Drawing.Point(533, 14);
		label5.Location = location;
		this.lblGroupId.Name = "lblGroupId";
		System.Windows.Forms.Label label6 = this.lblGroupId;
		size = new System.Drawing.Size(15, 16);
		label6.Size = size;
		this.lblGroupId.TabIndex = 127;
		this.lblGroupId.Text = "0";
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtAmount;
		location = new System.Drawing.Point(423, 13);
		textBox3.Location = location;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox4 = this.txtAmount;
		size = new System.Drawing.Size(78, 22);
		textBox4.Size = size;
		this.txtAmount.TabIndex = 5;
		this.txtAmount.Text = "0";
		this.lblSubGroupId.AutoSize = true;
		this.lblSubGroupId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblSubGroupId;
		location = new System.Drawing.Point(518, 14);
		label7.Location = location;
		this.lblSubGroupId.Name = "lblSubGroupId";
		System.Windows.Forms.Label label8 = this.lblSubGroupId;
		size = new System.Drawing.Size(15, 16);
		label8.Size = size;
		this.lblSubGroupId.TabIndex = 125;
		this.lblSubGroupId.Text = "0";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label11;
		location = new System.Drawing.Point(61, 482);
		label9.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label10 = this.Label11;
		size = new System.Drawing.Size(51, 13);
		label10.Size = size;
		this.Label11.TabIndex = 123;
		this.Label11.Text = "Particular";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label10;
		location = new System.Drawing.Point(61, 459);
		label11.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label12 = this.Label10;
		size = new System.Drawing.Size(71, 13);
		label12.Size = size;
		this.Label10.TabIndex = 122;
		this.Label10.Text = "Person Name";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label9;
		location = new System.Drawing.Point(368, 432);
		label13.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label14 = this.Label9;
		size = new System.Drawing.Size(40, 13);
		label14.Size = size;
		this.Label9.TabIndex = 121;
		this.Label9.Text = "Bill No.";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(222, 432);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(52, 13);
		label16.Size = size;
		this.Label8.TabIndex = 120;
		this.Label8.Text = "Chq.Date";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label7;
		location = new System.Drawing.Point(61, 432);
		label17.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label18 = this.Label7;
		size = new System.Drawing.Size(46, 13);
		label18.Size = size;
		this.Label7.TabIndex = 116;
		this.Label7.Text = "Chq.No.";
		System.Windows.Forms.TextBox textBox5 = this.txtPart2;
		location = new System.Drawing.Point(133, 498);
		textBox5.Location = location;
		this.txtPart2.Name = "txtPart2";
		System.Windows.Forms.TextBox textBox6 = this.txtPart2;
		size = new System.Drawing.Size(372, 20);
		textBox6.Size = size;
		this.txtPart2.TabIndex = 109;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label13;
		location = new System.Drawing.Point(29, 3);
		label19.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label20 = this.Label13;
		size = new System.Drawing.Size(34, 13);
		label20.Size = size;
		this.Label13.TabIndex = 103;
		this.Label13.Text = "Total ";
		this.lblAccountName.AutoSize = true;
		this.lblAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.lblAccountName;
		location = new System.Drawing.Point(51, 15);
		label21.Location = location;
		this.lblAccountName.Name = "lblAccountName";
		System.Windows.Forms.Label label22 = this.lblAccountName;
		size = new System.Drawing.Size(148, 16);
		label22.Size = size;
		this.lblAccountName.TabIndex = 99;
		this.lblAccountName.Text = "<- Click For Account List";
		System.Windows.Forms.TextBox textBox7 = this.txtPart3;
		location = new System.Drawing.Point(555, 82);
		textBox7.Location = location;
		this.txtPart3.Name = "txtPart3";
		System.Windows.Forms.TextBox textBox8 = this.txtPart3;
		size = new System.Drawing.Size(19, 20);
		textBox8.Size = size;
		this.txtPart3.TabIndex = 110;
		System.Windows.Forms.TextBox textBox9 = this.txtPart1;
		location = new System.Drawing.Point(133, 475);
		textBox9.Location = location;
		this.txtPart1.Name = "txtPart1";
		System.Windows.Forms.TextBox textBox10 = this.txtPart1;
		size = new System.Drawing.Size(372, 20);
		textBox10.Size = size;
		this.txtPart1.TabIndex = 108;
		System.Windows.Forms.TextBox textBox11 = this.txtPerson;
		location = new System.Drawing.Point(133, 452);
		textBox11.Location = location;
		this.txtPerson.Name = "txtPerson";
		System.Windows.Forms.TextBox textBox12 = this.txtPerson;
		size = new System.Drawing.Size(372, 20);
		textBox12.Size = size;
		this.txtPerson.TabIndex = 107;
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnList;
		location = new System.Drawing.Point(18, 10);
		button.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button2 = this.btnList;
		size = new System.Drawing.Size(22, 25);
		button2.Size = size;
		this.btnList.TabIndex = 3;
		this.btnList.Text = "V";
		this.btnList.UseVisualStyleBackColor = true;
		this.lblTotal.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblTotal;
		location = new System.Drawing.Point(317, 5);
		label23.Location = location;
		this.lblTotal.Name = "lblTotal";
		System.Windows.Forms.Label label24 = this.lblTotal;
		size = new System.Drawing.Size(13, 13);
		label24.Size = size;
		this.lblTotal.TabIndex = 100;
		this.lblTotal.Text = "0";
		System.Windows.Forms.TextBox textBox13 = this.txtBillNo;
		location = new System.Drawing.Point(427, 429);
		textBox13.Location = location;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox14 = this.txtBillNo;
		size = new System.Drawing.Size(78, 20);
		textBox14.Size = size;
		this.txtBillNo.TabIndex = 106;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label16;
		location = new System.Drawing.Point(29, 5);
		label25.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label26 = this.Label16;
		size = new System.Drawing.Size(66, 13);
		label26.Size = size;
		this.Label16.TabIndex = 101;
		this.Label16.Text = "Net Balance";
		System.Windows.Forms.TextBox textBox15 = this.txtChqDate;
		location = new System.Drawing.Point(278, 429);
		textBox15.Location = location;
		this.txtChqDate.Name = "txtChqDate";
		System.Windows.Forms.TextBox textBox16 = this.txtChqDate;
		size = new System.Drawing.Size(78, 20);
		textBox16.Size = size;
		this.txtChqDate.TabIndex = 105;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label6;
		location = new System.Drawing.Point(463, 12);
		label27.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label28 = this.Label6;
		size = new System.Drawing.Size(53, 16);
		label28.Size = size;
		this.Label6.TabIndex = 76;
		this.Label6.Text = "Amount";
		System.Windows.Forms.TextBox textBox17 = this.txtChqNo;
		location = new System.Drawing.Point(133, 429);
		textBox17.Location = location;
		this.txtChqNo.Name = "txtChqNo";
		System.Windows.Forms.TextBox textBox18 = this.txtChqNo;
		size = new System.Drawing.Size(78, 20);
		textBox18.Size = size;
		this.txtChqNo.TabIndex = 104;
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.btnAddGrid);
		this.GroupBox1.Controls.Add(this.Panel1);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Controls.Add(this.btnUpdateGrid);
		this.GroupBox1.Controls.Add(this.btnDeleteGrid);
		this.GroupBox1.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(17, 70);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(537, 353);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 103;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Expenses Details";
		this.GroupBox2.Controls.Add(this.cmbDrCr);
		this.GroupBox2.Controls.Add(this.btnList);
		this.GroupBox2.Controls.Add(this.txtAmount);
		this.GroupBox2.Controls.Add(this.lblAccountName);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(24, 19);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(507, 41);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.cmbDrCr.DisplayMember = "1";
		this.cmbDrCr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDrCr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDrCr.FormattingEnabled = true;
		this.cmbDrCr.Items.AddRange(new object[2] { "Dr.", "Cr." });
		System.Windows.Forms.ComboBox comboBox = this.cmbDrCr;
		location = new System.Drawing.Point(361, 12);
		comboBox.Location = location;
		this.cmbDrCr.Name = "cmbDrCr";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDrCr;
		size = new System.Drawing.Size(51, 24);
		comboBox2.Size = size;
		this.cmbDrCr.TabIndex = 4;
		this.cmbDrCr.ValueMember = "1";
		this.btnAddGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnAddGrid;
		location = new System.Drawing.Point(208, 64);
		button3.Location = location;
		this.btnAddGrid.Name = "btnAddGrid";
		System.Windows.Forms.Button button4 = this.btnAddGrid;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnAddGrid.TabIndex = 6;
		this.btnAddGrid.Text = "Add to List";
		this.btnAddGrid.UseVisualStyleBackColor = true;
		this.Panel1.BackColor = System.Drawing.SystemColors.ControlLight;
		this.Panel1.Controls.Add(this.Label13);
		this.Panel1.Controls.Add(this.lblDrTotal);
		this.Panel1.Controls.Add(this.lblCrTotal);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(61, 309);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(415, 20);
		panel2.Size = size;
		this.Panel1.TabIndex = 102;
		this.lblDrTotal.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblDrTotal;
		location = new System.Drawing.Point(244, 3);
		label29.Location = location;
		this.lblDrTotal.Name = "lblDrTotal";
		System.Windows.Forms.Label label30 = this.lblDrTotal;
		size = new System.Drawing.Size(13, 13);
		label30.Size = size;
		this.lblDrTotal.TabIndex = 76;
		this.lblDrTotal.Text = "0";
		this.lblCrTotal.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblCrTotal;
		location = new System.Drawing.Point(317, 3);
		label31.Location = location;
		this.lblCrTotal.Name = "lblCrTotal";
		System.Windows.Forms.Label label32 = this.lblCrTotal;
		size = new System.Drawing.Size(13, 13);
		label32.Size = size;
		this.lblCrTotal.TabIndex = 77;
		this.lblCrTotal.Text = "0";
		this.Panel2.BackColor = System.Drawing.SystemColors.ControlLight;
		this.Panel2.Controls.Add(this.lblTotal);
		this.Panel2.Controls.Add(this.Label16);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(61, 329);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(415, 20);
		panel4.Size = size;
		this.Panel2.TabIndex = 104;
		this.btnUpdateGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnUpdateGrid;
		location = new System.Drawing.Point(158, 65);
		button5.Location = location;
		this.btnUpdateGrid.Name = "btnUpdateGrid";
		System.Windows.Forms.Button button6 = this.btnUpdateGrid;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnUpdateGrid.TabIndex = 7;
		this.btnUpdateGrid.Text = "Update in List";
		this.btnUpdateGrid.UseVisualStyleBackColor = true;
		this.btnDeleteGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnDeleteGrid;
		location = new System.Drawing.Point(261, 66);
		button7.Location = location;
		this.btnDeleteGrid.Name = "btnDeleteGrid";
		System.Windows.Forms.Button button8 = this.btnDeleteGrid;
		size = new System.Drawing.Size(99, 31);
		button8.Size = size;
		this.btnDeleteGrid.TabIndex = 8;
		this.btnDeleteGrid.Text = "Delete From List";
		this.btnDeleteGrid.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView1.Columns.AddRange(this.Column1, this.Column2, this.Column3, this.Column4, this.Column5, this.Column6, this.Column7);
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(61, 104);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(415, 206);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 62;
		this.Column1.HeaderText = "Id";
		this.Column1.Name = "Column1";
		this.Column1.Visible = false;
		this.Column1.Width = 10;
		this.Column2.HeaderText = "Account Name";
		this.Column2.Name = "Column2";
		this.Column2.Width = 205;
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
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(555, 174);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(21, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 129;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label5;
		location = new System.Drawing.Point(499, 47);
		label33.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label34 = this.Label5;
		size = new System.Drawing.Size(25, 16);
		label34.Size = size;
		this.Label5.TabIndex = 119;
		this.Label5.Text = "Dr.";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView2;
		location = new System.Drawing.Point(512, 33);
		dataGridView7.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView2;
		size = new System.Drawing.Size(21, 11);
		dataGridView8.Size = size;
		this.DataGridView2.TabIndex = 117;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label3;
		location = new System.Drawing.Point(38, 47);
		label35.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label36 = this.Label3;
		size = new System.Drawing.Size(103, 16);
		label36.Size = size;
		this.Label3.TabIndex = 115;
		this.Label3.Text = "Cash / Bank A/c";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label2;
		location = new System.Drawing.Point(41, 23);
		label37.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label38 = this.Label2;
		size = new System.Drawing.Size(82, 16);
		label38.Size = size;
		this.Label2.TabIndex = 114;
		this.Label2.Text = "Voucher No.";
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtNo;
		location = new System.Drawing.Point(145, 17);
		textBox19.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox20 = this.txtNo;
		size = new System.Drawing.Size(129, 22);
		textBox20.Size = size;
		this.txtNo.TabIndex = 100;
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(416, 16);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 101;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label1;
		location = new System.Drawing.Point(368, 19);
		label39.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label40 = this.Label1;
		size = new System.Drawing.Size(37, 16);
		label40.Size = size;
		this.Label1.TabIndex = 113;
		this.Label1.Text = "Date";
		this.cmbCashbank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCashbank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCashbank.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbCashbank;
		location = new System.Drawing.Point(144, 44);
		comboBox3.Location = location;
		this.cmbCashbank.Name = "cmbCashbank";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbCashbank;
		size = new System.Drawing.Size(349, 24);
		comboBox4.Size = size;
		this.cmbCashbank.TabIndex = 102;
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(290, 520);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button10.Size = size;
		this.btnExit.TabIndex = 112;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(177, 520);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnSave.TabIndex = 111;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.lblTranId);
		this.Controls.Add(this.DataGridView4);
		this.Controls.Add(this.txtCashBank);
		this.Controls.Add(this.lblMainGroupId);
		this.Controls.Add(this.lblGroupId);
		this.Controls.Add(this.lblSubGroupId);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtPart2);
		this.Controls.Add(this.txtPart3);
		this.Controls.Add(this.txtPart1);
		this.Controls.Add(this.txtPerson);
		this.Controls.Add(this.txtBillNo);
		this.Controls.Add(this.txtChqDate);
		this.Controls.Add(this.txtChqNo);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.DataGridView3);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtNo);
		this.Controls.Add(this.mtxtDate);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.cmbCashbank);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReceiptDetails";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmReceiptDetails";
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReceiptDetails_Load(object sender, EventArgs e)
	{
		cmbDrCr.Text = "Cr.";
		GetFillCashCmb();
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.Visible = false;
		DataGridView3.Visible = false;
		DataGridView4.Visible = false;
		lblSubGroupId.Visible = false;
		lblGroupId.Visible = false;
		lblMainGroupId.Visible = false;
		txtCashBank.Visible = false;
		txtPart3.Visible = false;
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			return;
		}
		lblTranId.Text = Conversions.ToString(MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[0].Value);
		txtNo.Text = Conversions.ToString(MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[7].Value);
		mtxtDate.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[8].Value.ToString();
		cmbCashbank.SelectedValue = RuntimeHelpers.GetObjectValue(MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[2].Value);
		txtChqNo.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[16].Value.ToString();
		txtChqDate.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[17].Value.ToString();
		txtBillNo.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[18].Value.ToString();
		txtPerson.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[19].Value.ToString();
		txtPart1.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[20].Value.ToString();
		txtPart2.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[21].Value.ToString();
		txtPart3.Text = MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[22].Value.ToString();
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.AccName,SocTran.* FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE SocTran.SocTranType='Rcpt' and SocTran.MainAccount='N' and SocTran.SocTranNo = " + Conversions.ToString(Conversion.Val(txtNo.Text)) + " order by SocTran.SocTranNo asc", oleDbConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView4.DataSource = dataTable;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		oleDbConnection.Close();
		checked
		{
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
				DataGridView1.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[3].Value);
				DataGridView1.Rows[num2].Cells[1].Value = DataGridView4.Rows[num2].Cells[0].Value.ToString();
				if (Operators.ConditionalCompareObjectGreater(DataGridView4.Rows[num2].Cells[14].Value, (object)0, false))
				{
					DataGridView1.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[14].Value);
					DataGridView1.Rows[num2].Cells[3].Value = 0;
					lblDrTotal.Text = Conversions.ToString(Operators.AddObject((object)Conversion.Val(lblDrTotal.Text), DataGridView4.Rows[num2].Cells[14].Value));
				}
				else
				{
					DataGridView1.Rows[num2].Cells[3].Value = Operators.NegateObject(DataGridView4.Rows[num2].Cells[14].Value);
					DataGridView1.Rows[num2].Cells[2].Value = 0;
					lblCrTotal.Text = Conversions.ToString(Operators.SubtractObject((object)Conversion.Val(lblCrTotal.Text), DataGridView4.Rows[num2].Cells[14].Value));
				}
				DataGridView1.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[4].Value);
				DataGridView1.Rows[num2].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[5].Value);
				DataGridView1.Rows[num2].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num2].Cells[6].Value);
				num2++;
			}
			lblTotal.Text = Conversions.ToString(Conversion.Val(lblCrTotal.Text) - Conversion.Val(lblDrTotal.Text));
			txtCashBank.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[0].Value);
			lblAccountName.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[1].Value);
			lblSubGroupId.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[4].Value);
			lblGroupId.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[5].Value);
			lblMainGroupId.Text = Conversions.ToString(DataGridView1.Rows[0].Cells[6].Value);
			txtAmount.Text = Conversions.ToString(Operators.AddObject(DataGridView1.Rows[0].Cells[2].Value, DataGridView1.Rows[0].Cells[3].Value));
			if (Operators.ConditionalCompareObjectGreater(DataGridView1.Rows[0].Cells[3].Value, (object)0, false))
			{
				cmbDrCr.Text = "Cr.";
			}
			else
			{
				cmbDrCr.Text = "Dr.";
			}
		}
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

	private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex > -1)
		{
			btnAddGrid.Visible = false;
			btnDeleteGrid.Visible = true;
			btnUpdateGrid.Visible = true;
			txtCashBank.Text = DataGridView1.CurrentRow.Cells[0].Value.ToString();
			lblAccountName.Text = DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblSubGroupId.Text = DataGridView1.CurrentRow.Cells[4].Value.ToString();
			lblGroupId.Text = DataGridView1.CurrentRow.Cells[5].Value.ToString();
			lblMainGroupId.Text = DataGridView1.CurrentRow.Cells[6].Value.ToString();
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
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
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
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[0].Value = txtCashBank.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[1].Value = lblAccountName.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[4].Value = lblSubGroupId.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[5].Value = lblGroupId.Text;
				DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[6].Value = lblMainGroupId.Text;
				if (Operators.CompareString(cmbDrCr.GetItemText(RuntimeHelpers.GetObjectValue(cmbDrCr.SelectedItem)), "Dr.", false) == 0)
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = Conversion.Val(txtAmount.Text);
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val("0");
					lblDrTotal.Text = Conversions.ToString(Conversion.Val(lblDrTotal.Text) + Conversion.Val(txtAmount.Text));
				}
				else
				{
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[2].Value = Conversion.Val("0");
					DataGridView1.Rows[DataGridView1.RowCount - 1].Cells[3].Value = Conversion.Val(txtAmount.Text);
					lblCrTotal.Text = Conversions.ToString(Conversion.Val(lblCrTotal.Text) + Conversion.Val(txtAmount.Text));
				}
				lblTotal.Text = Conversions.ToString(Conversion.Val(lblCrTotal.Text) - Conversion.Val(lblDrTotal.Text));
				txtAmount.Text = Conversions.ToString(0);
				cmbDrCr.Text = "Cr.";
				txtCashBank.Text = Conversions.ToString(0);
				lblSubGroupId.Text = Conversions.ToString(0);
				lblGroupId.Text = Conversions.ToString(0);
				lblMainGroupId.Text = Conversions.ToString(0);
				lblAccountName.Text = "<- Click For Account List";
				btnList.Focus();
			}
		}
	}

	private void btnDeleteGrid_Click(object sender, EventArgs e)
	{
		if (DataGridView1.RowCount > -1)
		{
			lblDrTotal.Text = Conversions.ToString(Operators.SubtractObject((object)Conversion.Val(lblDrTotal.Text), DataGridView1.CurrentRow.Cells[2].Value));
			lblCrTotal.Text = Conversions.ToString(Operators.SubtractObject((object)Conversion.Val(lblCrTotal.Text), DataGridView1.CurrentRow.Cells[3].Value));
			lblTotal.Text = Conversions.ToString(Conversion.Val(lblCrTotal.Text) - Conversion.Val(lblDrTotal.Text));
			DataGridView1.Rows.Remove(DataGridView1.CurrentRow);
			txtAmount.Text = Conversions.ToString(0);
			cmbDrCr.Text = "Cr.";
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
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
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
				DataGridView1.CurrentRow.Cells[0].Value = txtCashBank.Text;
				DataGridView1.CurrentRow.Cells[1].Value = lblAccountName.Text;
				DataGridView1.CurrentRow.Cells[4].Value = lblSubGroupId.Text;
				DataGridView1.CurrentRow.Cells[5].Value = lblGroupId.Text;
				DataGridView1.CurrentRow.Cells[6].Value = lblMainGroupId.Text;
				lblDrTotal.Text = Conversions.ToString(Operators.SubtractObject((object)Conversion.Val(lblDrTotal.Text), DataGridView1.CurrentRow.Cells[2].Value));
				lblCrTotal.Text = Conversions.ToString(Operators.SubtractObject((object)Conversion.Val(lblCrTotal.Text), DataGridView1.CurrentRow.Cells[3].Value));
				if (Operators.CompareString(cmbDrCr.GetItemText(RuntimeHelpers.GetObjectValue(cmbDrCr.SelectedItem)), "Dr.", false) == 0)
				{
					DataGridView1.CurrentRow.Cells[2].Value = Conversion.Val(txtAmount.Text);
					DataGridView1.CurrentRow.Cells[3].Value = Conversion.Val("0");
					lblDrTotal.Text = Conversions.ToString(Conversion.Val(lblDrTotal.Text) + Conversion.Val(txtAmount.Text));
				}
				else
				{
					DataGridView1.CurrentRow.Cells[2].Value = Conversion.Val("0");
					DataGridView1.CurrentRow.Cells[3].Value = Conversion.Val(txtAmount.Text);
					lblCrTotal.Text = Conversions.ToString(Conversion.Val(lblCrTotal.Text) + Conversion.Val(txtAmount.Text));
				}
				lblTotal.Text = Conversions.ToString(Conversion.Val(lblCrTotal.Text) - Conversion.Val(lblDrTotal.Text));
				txtAmount.Text = Conversions.ToString(0);
				cmbDrCr.Text = "Cr.";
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2f: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(mtxtDate.Text.Trim(), "/  /", false) == 0)
		{
			Interaction.MsgBox((object)"Blank Date! Try again.", (MsgBoxStyle)0, (object)null);
			mtxtDate.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtNo.Text) | (Conversion.Val(txtNo.Text) == 0.0))
		{
			Interaction.MsgBox((object)"Voucher No. is Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtNo.Focus();
			return;
		}
		if (Conversion.Val(lblCrTotal.Text) - Conversion.Val(lblDrTotal.Text) <= 0.0)
		{
			Interaction.MsgBox((object)"Net Amount should be positive ", (MsgBoxStyle)0, (object)null);
			return;
		}
		checked
		{
			int num5 = default(int);
			int num2;
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				int num = MyProject.Forms.frmReceipt.DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(txtNo.Text), MyProject.Forms.frmReceipt.DataGridView1.Rows[num2].Cells[7].Value, false))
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
				int num6 = MyProject.Forms.frmReceipt.DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num7 = num2;
					int num4 = num6;
					if (num7 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual((object)Conversion.Val(txtNo.Text), MyProject.Forms.frmReceipt.DataGridView1.Rows[num2].Cells[7].Value, false), Operators.CompareObjectNotEqual((object)Conversion.Val(lblTranId.Text), MyProject.Forms.frmReceipt.DataGridView1.Rows[num2].Cells[0].Value, false))))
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
			if ((Operators.CompareString(btnSave.Text, "&Save", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
			{
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, MainAccount) values (1,'", DataGridView2.CurrentRow.Cells[1].Value), (object)" ','"), (object)""), DataGridView2.CurrentRow.Cells[18].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[19].Value), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[20].Value), (object)"','"), (object)"Rcpt','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text.ToString()), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)(0.0 - Conversion.Val(lblTotal.Text))), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)txtPerson.Text), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), DataGridView2.CurrentRow.Cells[3].Value), (object)"','"), (object)""), (object)Conversion.Val(lblTotal.Text)), (object)"','"), (object)"Y')"));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal + " + Conversions.ToString(Conversion.Val(lblTotal.Text.Trim())), ", Tr_Db = Tr_Db + "), Conversions.ToString(Conversion.Val(lblTotal.Text.Trim()))), " where SocAccountMainId ="), DataGridView2.CurrentRow.Cells[1].Value), (object)""));
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
				int num8 = DataGridView1.RowCount - 1;
				num2 = 0;
				while (true)
				{
					int num9 = num2;
					int num4 = num8;
					if (num9 > num4)
					{
						break;
					}
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, AccName , SocTranAmountR, MainAccount ) values (1,'", DataGridView1.Rows[num2].Cells[0].Value), (object)" ','"), (object)""), DataGridView1.Rows[num2].Cells[4].Value), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[5].Value), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[6].Value), (object)"','"), (object)"Rcpt','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), Operators.SubtractObject(DataGridView1.Rows[num2].Cells[2].Value, DataGridView1.Rows[num2].Cells[3].Value)), (object)"','"), (object)""), (object)txtChqNo.Text), (object)"','"), (object)""), (object)txtChqDate.Text), (object)"','"), (object)""), (object)txtBillNo.Text), (object)"','"), (object)""), (object)txtPerson.Text), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), (object)DataGridView1.Rows[num2].Cells[1].Value.ToString()), (object)"','"), (object)""), Operators.SubtractObject(DataGridView1.Rows[num2].Cells[3].Value, DataGridView1.Rows[num2].Cells[2].Value)), (object)"','"), (object)"N')"));
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccount set Cl_Bal = Cl_Bal+ ", Operators.SubtractObject(DataGridView1.Rows[num2].Cells[2].Value, DataGridView1.Rows[num2].Cells[3].Value)), (object)", Tr_Db = Tr_Db + "), DataGridView1.Rows[num2].Cells[2].Value), (object)", Tr_Cr = Tr_Cr + "), DataGridView1.Rows[num2].Cells[3].Value), (object)" where SocAccountMainId ="), DataGridView1.Rows[num2].Cells[0].Value), (object)""));
					OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand4.ExecuteNonQuery();
					oleDbConnection.Close();
					num2++;
				}
				Interaction.MsgBox((object)"Transaction Added", (MsgBoxStyle)0, (object)null);
				Close();
			}
			if (!((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0)))
			{
				return;
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			int num10 = DataGridView4.RowCount - 1;
			num2 = 0;
			string cmdText2;
			while (true)
			{
				int num11 = num2;
				int num4 = num10;
				if (num11 > num4)
				{
					break;
				}
				cmdText2 = ((!Operators.ConditionalCompareObjectGreater(DataGridView4.Rows[num2].Cells[14].Value, (object)0, false)) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccount set Cl_Bal = Cl_Bal - ", DataGridView4.Rows[num2].Cells[14].Value), (object)", Tr_Cr = Tr_Cr + "), DataGridView4.Rows[num2].Cells[14].Value), (object)" where SocAccountMainId ="), DataGridView4.Rows[num2].Cells[3].Value), (object)"")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccount set Cl_Bal = Cl_Bal - ", DataGridView4.Rows[num2].Cells[14].Value), (object)", Tr_Db = Tr_Db - "), DataGridView4.Rows[num2].Cells[14].Value), (object)" where SocAccountMainId ="), DataGridView4.Rows[num2].Cells[3].Value), (object)"")));
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection2.Close();
				cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocTran where SocTranId =", DataGridView4.Rows[num2].Cells[1].Value), (object)""));
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection2);
				oleDbConnection2.Open();
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection2.Close();
				num2++;
			}
			cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccount set Cl_Bal = Cl_Bal + ", MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[13].Value), (object)", Tr_Db = Tr_Db + "), MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[13].Value), (object)" where SocAccountMainId ="), MyProject.Forms.frmReceipt.DataGridView1.CurrentRow.Cells[2].Value), (object)""));
			OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			oleDbCommand7.ExecuteNonQuery();
			oleDbConnection2.Close();
			cmdText2 = "Delete From SocTran where SocTranId =" + Conversions.ToString(Conversion.Val(lblTranId.Text.Trim())) + "";
			OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			oleDbCommand8.ExecuteNonQuery();
			oleDbConnection2.Close();
			Interaction.MsgBox((object)"Transaction Deleted", (MsgBoxStyle)0, (object)null);
			Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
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
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		MyProject.Forms.frmAccount.ShowDialog();
		txtCashBank.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
		lblAccountName.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		lblSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[6].Value);
		lblGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[7].Value);
		lblMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[8].Value);
		cmbDrCr.Focus();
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
}
