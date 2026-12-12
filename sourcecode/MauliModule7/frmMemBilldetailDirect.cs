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
public class frmMemBilldetailDirect : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("txtPart2")]
	private TextBox _txtPart2;

	[AccessedThroughProperty("txtPart3")]
	private TextBox _txtPart3;

	[AccessedThroughProperty("txtPart1")]
	private TextBox _txtPart1;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("lblTranId")]
	private Label _lblTranId;

	[AccessedThroughProperty("lblOldInt")]
	private Label _lblOldInt;

	[AccessedThroughProperty("lblOldPrin")]
	private Label _lblOldPrin;

	[AccessedThroughProperty("lblOldMemId")]
	private Label _lblOldMemId;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("lblMemCode")]
	private Label _lblMemCode;

	[AccessedThroughProperty("lblWing")]
	private Label _lblWing;

	[AccessedThroughProperty("lblBldg")]
	private Label _lblBldg;

	[AccessedThroughProperty("lblMemName")]
	private Label _lblMemName;

	[AccessedThroughProperty("lblFlatType")]
	private Label _lblFlatType;

	[AccessedThroughProperty("lblFlatNo")]
	private Label _lblFlatNo;

	[AccessedThroughProperty("lblMMainGroupId")]
	private Label _lblMMainGroupId;

	[AccessedThroughProperty("lblMGroupId")]
	private Label _lblMGroupId;

	[AccessedThroughProperty("lblMSubGroupId")]
	private Label _lblMSubGroupId;

	[AccessedThroughProperty("lblMemId")]
	private Label _lblMemId;

	[AccessedThroughProperty("txtDueDate")]
	private TextBox _txtDueDate;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("lblOldTranNo")]
	private Label _lblOldTranNo;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("btnTotal")]
	private Button _btnTotal;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("txtMemCode")]
	private TextBox _txtMemCode;

	[AccessedThroughProperty("lblTranNo")]
	private Label _lblTranNo;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnGST")]
	private Button _btnGST;

	[AccessedThroughProperty("btnGSTAc")]
	private Button _btnGSTAc;

	[AccessedThroughProperty("btnNonGSTAc")]
	private Button _btnNonGSTAc;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("grpBillSummary")]
	private GroupBox _grpBillSummary;

	private int i;

	private int j;

	private int drowcount;

	private double clbal;

	private double clprin;

	private double clint;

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
			KeyEventHandler value2 = txtNo_KeyDown;
			if (_txtNo != null)
			{
				_txtNo.KeyDown -= value2;
			}
			_txtNo = value;
			if (_txtNo != null)
			{
				_txtNo.KeyDown += value2;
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
			DataGridViewCellEventHandler value2 = DataGridView1_CellValueChanged;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellValueChanged -= value2;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellValueChanged += value2;
			}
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

	internal virtual Label lblOldInt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOldInt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOldInt = value;
		}
	}

	internal virtual Label lblOldPrin
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOldPrin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOldPrin = value;
		}
	}

	internal virtual Label lblOldMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOldMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOldMemId = value;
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

	internal virtual TextBox txtDueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDueDate_KeyDown;
			if (_txtDueDate != null)
			{
				_txtDueDate.KeyDown -= value2;
			}
			_txtDueDate = value;
			if (_txtDueDate != null)
			{
				_txtDueDate.KeyDown += value2;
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

	internal virtual Button btnGST
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGST;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnGST = value;
		}
	}

	internal virtual Button btnGSTAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGSTAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnGSTAc = value;
		}
	}

	internal virtual Button btnNonGSTAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNonGSTAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnNonGSTAc = value;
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

	internal virtual GroupBox grpBillSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBillSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBillSummary = value;
		}
	}

	[DebuggerNonUserCode]
	public frmMemBilldetailDirect()
	{
		base.KeyDown += frmMemBilldetailDirect_KeyDown;
		base.Load += frmMemBilldetailDirect_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmMemBilldetailDirect));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.txtPart2 = new System.Windows.Forms.TextBox();
		this.txtPart3 = new System.Windows.Forms.TextBox();
		this.txtPart1 = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.lblTranId = new System.Windows.Forms.Label();
		this.lblOldInt = new System.Windows.Forms.Label();
		this.lblOldPrin = new System.Windows.Forms.Label();
		this.lblOldMemId = new System.Windows.Forms.Label();
		this.btnList = new System.Windows.Forms.Button();
		this.lblMemCode = new System.Windows.Forms.Label();
		this.lblWing = new System.Windows.Forms.Label();
		this.lblBldg = new System.Windows.Forms.Label();
		this.lblMemName = new System.Windows.Forms.Label();
		this.lblFlatType = new System.Windows.Forms.Label();
		this.lblFlatNo = new System.Windows.Forms.Label();
		this.lblMMainGroupId = new System.Windows.Forms.Label();
		this.lblMGroupId = new System.Windows.Forms.Label();
		this.lblMSubGroupId = new System.Windows.Forms.Label();
		this.lblMemId = new System.Windows.Forms.Label();
		this.txtDueDate = new System.Windows.Forms.TextBox();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.DataGridView10 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.lblTranNo = new System.Windows.Forms.Label();
		this.lblOldTranNo = new System.Windows.Forms.Label();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.lblType = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtMemCode = new System.Windows.Forms.TextBox();
		this.btnTotal = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpBillSummary = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.btnNonGSTAc = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnGSTAc = new System.Windows.Forms.Button();
		this.btnGST = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpVisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpBillSummary.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(269, 511);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(164, 511);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 9;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNo;
		location = new System.Drawing.Point(97, 23);
		textBox.Location = location;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox2 = this.txtNo;
		size = new System.Drawing.Size(99, 22);
		textBox2.Size = size;
		this.txtNo.TabIndex = 0;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label16;
		location = new System.Drawing.Point(51, 26);
		label.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label2 = this.Label16;
		size = new System.Drawing.Size(29, 16);
		label2.Size = size;
		this.Label16.TabIndex = 95;
		this.Label16.Text = "No.";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(266, 23);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 1;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label18;
		location = new System.Drawing.Point(229, 26);
		label3.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label4 = this.Label18;
		size = new System.Drawing.Size(37, 16);
		label4.Size = size;
		this.Label18.TabIndex = 96;
		this.Label18.Text = "Date";
		this.txtPart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtPart2;
		location = new System.Drawing.Point(122, 444);
		textBox3.Location = location;
		this.txtPart2.MaxLength = 80;
		this.txtPart2.Name = "txtPart2";
		System.Windows.Forms.TextBox textBox4 = this.txtPart2;
		size = new System.Drawing.Size(380, 22);
		textBox4.Size = size;
		this.txtPart2.TabIndex = 7;
		this.txtPart3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtPart3;
		location = new System.Drawing.Point(122, 469);
		textBox5.Location = location;
		this.txtPart3.MaxLength = 80;
		this.txtPart3.Name = "txtPart3";
		System.Windows.Forms.TextBox textBox6 = this.txtPart3;
		size = new System.Drawing.Size(380, 22);
		textBox6.Size = size;
		this.txtPart3.TabIndex = 8;
		this.txtPart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtPart1;
		location = new System.Drawing.Point(97, 62);
		textBox7.Location = location;
		this.txtPart1.MaxLength = 80;
		this.txtPart1.Name = "txtPart1";
		System.Windows.Forms.TextBox textBox8 = this.txtPart1;
		size = new System.Drawing.Size(405, 22);
		textBox8.Size = size;
		this.txtPart1.TabIndex = 3;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label19;
		location = new System.Drawing.Point(51, 65);
		label5.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label6 = this.Label19;
		size = new System.Drawing.Size(48, 16);
		label6.Size = size;
		this.Label19.TabIndex = 105;
		this.Label19.Text = "Period";
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label20;
		location = new System.Drawing.Point(360, 26);
		label7.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label8 = this.Label20;
		size = new System.Drawing.Size(65, 16);
		label8.Size = size;
		this.Label20.TabIndex = 104;
		this.Label20.Text = "Due Date";
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label17;
		location = new System.Drawing.Point(46, 451);
		label9.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label10 = this.Label17;
		size = new System.Drawing.Size(64, 16);
		label10.Size = size;
		this.Label17.TabIndex = 108;
		this.Label17.Text = "Particular";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView3;
		location = new System.Drawing.Point(20, 20);
		dataGridView.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView3;
		size = new System.Drawing.Size(14, 13);
		dataGridView2.Size = size;
		this.DataGridView3.TabIndex = 109;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(6, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(13, 14);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 110;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView1;
		location = new System.Drawing.Point(53, 149);
		dataGridView5.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView1;
		size = new System.Drawing.Size(449, 265);
		dataGridView6.Size = size;
		this.DataGridView1.TabIndex = 6;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(40, 20);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(13, 12);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 113;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(59, 20);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(13, 12);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 114;
		this.lblTranId.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblTranId;
		location = new System.Drawing.Point(56, 52);
		label11.Location = location;
		this.lblTranId.Name = "lblTranId";
		System.Windows.Forms.Label label12 = this.lblTranId;
		size = new System.Drawing.Size(13, 13);
		label12.Size = size;
		this.lblTranId.TabIndex = 115;
		this.lblTranId.Text = "0";
		this.lblOldInt.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblOldInt;
		location = new System.Drawing.Point(21, 52);
		label13.Location = location;
		this.lblOldInt.Name = "lblOldInt";
		System.Windows.Forms.Label label14 = this.lblOldInt;
		size = new System.Drawing.Size(13, 13);
		label14.Size = size;
		this.lblOldInt.TabIndex = 116;
		this.lblOldInt.Text = "0";
		this.lblOldPrin.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblOldPrin;
		location = new System.Drawing.Point(40, 52);
		label15.Location = location;
		this.lblOldPrin.Name = "lblOldPrin";
		System.Windows.Forms.Label label16 = this.lblOldPrin;
		size = new System.Drawing.Size(13, 13);
		label16.Size = size;
		this.lblOldPrin.TabIndex = 117;
		this.lblOldPrin.Text = "0";
		this.lblOldMemId.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblOldMemId;
		location = new System.Drawing.Point(6, 52);
		label17.Location = location;
		this.lblOldMemId.Name = "lblOldMemId";
		System.Windows.Forms.Label label18 = this.lblOldMemId;
		size = new System.Drawing.Size(13, 13);
		label18.Size = size;
		this.lblOldMemId.TabIndex = 118;
		this.lblOldMemId.Text = "0";
		this.btnList.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnList;
		location = new System.Drawing.Point(54, 103);
		button5.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button6 = this.btnList;
		size = new System.Drawing.Size(23, 24);
		button6.Size = size;
		this.btnList.TabIndex = 4;
		this.btnList.Text = "V";
		this.btnList.UseVisualStyleBackColor = false;
		this.lblMemCode.AutoSize = true;
		this.lblMemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemCode.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label19 = this.lblMemCode;
		location = new System.Drawing.Point(30, 11);
		label19.Location = location;
		this.lblMemCode.Name = "lblMemCode";
		System.Windows.Forms.Label label20 = this.lblMemCode;
		size = new System.Drawing.Size(45, 16);
		label20.Size = size;
		this.lblMemCode.TabIndex = 129;
		this.lblMemCode.Text = "Code";
		this.lblWing.AutoSize = true;
		this.lblWing.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWing.ForeColor = System.Drawing.Color.Gray;
		System.Windows.Forms.Label label21 = this.lblWing;
		location = new System.Drawing.Point(30, 11);
		label21.Location = location;
		this.lblWing.Name = "lblWing";
		System.Windows.Forms.Label label22 = this.lblWing;
		size = new System.Drawing.Size(39, 16);
		label22.Size = size;
		this.lblWing.TabIndex = 128;
		this.lblWing.Text = "Wing";
		this.lblBldg.AutoSize = true;
		this.lblBldg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBldg.ForeColor = System.Drawing.Color.Gray;
		System.Windows.Forms.Label label23 = this.lblBldg;
		location = new System.Drawing.Point(52, 35);
		label23.Location = location;
		this.lblBldg.Name = "lblBldg";
		System.Windows.Forms.Label label24 = this.lblBldg;
		size = new System.Drawing.Size(36, 16);
		label24.Size = size;
		this.lblBldg.TabIndex = 127;
		this.lblBldg.Text = "Bldg";
		this.lblMemName.AutoSize = true;
		this.lblMemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMemName.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label25 = this.lblMemName;
		location = new System.Drawing.Point(158, 107);
		label25.Location = location;
		this.lblMemName.Name = "lblMemName";
		System.Windows.Forms.Label label26 = this.lblMemName;
		size = new System.Drawing.Size(49, 16);
		label26.Size = size;
		this.lblMemName.TabIndex = 126;
		this.lblMemName.Text = "Name";
		this.lblFlatType.AutoSize = true;
		this.lblFlatType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFlatType.ForeColor = System.Drawing.Color.Gray;
		System.Windows.Forms.Label label27 = this.lblFlatType;
		location = new System.Drawing.Point(13, 36);
		label27.Location = location;
		this.lblFlatType.Name = "lblFlatType";
		System.Windows.Forms.Label label28 = this.lblFlatType;
		size = new System.Drawing.Size(40, 16);
		label28.Size = size;
		this.lblFlatType.TabIndex = 125;
		this.lblFlatType.Text = "Type";
		this.lblFlatNo.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblFlatNo;
		location = new System.Drawing.Point(6, 65);
		label29.Location = location;
		this.lblFlatNo.Name = "lblFlatNo";
		System.Windows.Forms.Label label30 = this.lblFlatNo;
		size = new System.Drawing.Size(44, 13);
		label30.Size = size;
		this.lblFlatNo.TabIndex = 130;
		this.lblFlatNo.Text = "Flat No.";
		this.lblMMainGroupId.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblMMainGroupId;
		location = new System.Drawing.Point(56, 35);
		label31.Location = location;
		this.lblMMainGroupId.Name = "lblMMainGroupId";
		System.Windows.Forms.Label label32 = this.lblMMainGroupId;
		size = new System.Drawing.Size(13, 13);
		label32.Size = size;
		this.lblMMainGroupId.TabIndex = 134;
		this.lblMMainGroupId.Text = "0";
		this.lblMGroupId.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblMGroupId;
		location = new System.Drawing.Point(37, 36);
		label33.Location = location;
		this.lblMGroupId.Name = "lblMGroupId";
		System.Windows.Forms.Label label34 = this.lblMGroupId;
		size = new System.Drawing.Size(13, 13);
		label34.Size = size;
		this.lblMGroupId.TabIndex = 133;
		this.lblMGroupId.Text = "0";
		this.lblMSubGroupId.AutoSize = true;
		System.Windows.Forms.Label label35 = this.lblMSubGroupId;
		location = new System.Drawing.Point(21, 36);
		label35.Location = location;
		this.lblMSubGroupId.Name = "lblMSubGroupId";
		System.Windows.Forms.Label label36 = this.lblMSubGroupId;
		size = new System.Drawing.Size(13, 13);
		label36.Size = size;
		this.lblMSubGroupId.TabIndex = 132;
		this.lblMSubGroupId.Text = "0";
		this.lblMemId.AutoSize = true;
		System.Windows.Forms.Label label37 = this.lblMemId;
		location = new System.Drawing.Point(6, 36);
		label37.Location = location;
		this.lblMemId.Name = "lblMemId";
		System.Windows.Forms.Label label38 = this.lblMemId;
		size = new System.Drawing.Size(13, 13);
		label38.Size = size;
		this.lblMemId.TabIndex = 131;
		this.lblMemId.Text = "0";
		this.txtDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtDueDate;
		location = new System.Drawing.Point(422, 23);
		textBox9.Location = location;
		this.txtDueDate.MaxLength = 25;
		this.txtDueDate.Name = "txtDueDate";
		System.Windows.Forms.TextBox textBox10 = this.txtDueDate;
		size = new System.Drawing.Size(80, 22);
		textBox10.Size = size;
		this.txtDueDate.TabIndex = 2;
		this.grpVisible.Controls.Add(this.DataGridView10);
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.lblTranNo);
		this.grpVisible.Controls.Add(this.lblOldTranNo);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.lblMMainGroupId);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.lblMemCode);
		this.grpVisible.Controls.Add(this.lblMGroupId);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblWing);
		this.grpVisible.Controls.Add(this.lblMSubGroupId);
		this.grpVisible.Controls.Add(this.lblTranId);
		this.grpVisible.Controls.Add(this.lblBldg);
		this.grpVisible.Controls.Add(this.lblMemId);
		this.grpVisible.Controls.Add(this.lblOldInt);
		this.grpVisible.Controls.Add(this.lblFlatNo);
		this.grpVisible.Controls.Add(this.lblOldPrin);
		this.grpVisible.Controls.Add(this.lblFlatType);
		this.grpVisible.Controls.Add(this.lblOldMemId);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(28, 493);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(88, 60);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 136;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView10.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView10.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView10;
		location = new System.Drawing.Point(37, 24);
		dataGridView11.Location = location;
		this.DataGridView10.Name = "DataGridView10";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView10;
		size = new System.Drawing.Size(14, 13);
		dataGridView12.Size = size;
		this.DataGridView10.TabIndex = 143;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView9.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView9.DefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView9;
		location = new System.Drawing.Point(56, 36);
		dataGridView13.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView9;
		size = new System.Drawing.Size(14, 13);
		dataGridView14.Size = size;
		this.DataGridView9.TabIndex = 142;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView8.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView8.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(38, 35);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(14, 13);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 139;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView7.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView7.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView7;
		location = new System.Drawing.Point(5, 36);
		dataGridView17.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView18.Size = size;
		this.DataGridView7.TabIndex = 138;
		this.lblTranNo.AutoSize = true;
		this.lblTranNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.lblTranNo;
		location = new System.Drawing.Point(43, 32);
		label39.Location = location;
		this.lblTranNo.Name = "lblTranNo";
		System.Windows.Forms.Label label40 = this.lblTranNo;
		size = new System.Drawing.Size(15, 16);
		label40.Size = size;
		this.lblTranNo.TabIndex = 141;
		this.lblTranNo.Text = "0";
		this.lblOldTranNo.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblOldTranNo;
		location = new System.Drawing.Point(56, 44);
		label41.Location = location;
		this.lblOldTranNo.Name = "lblOldTranNo";
		System.Windows.Forms.Label label42 = this.lblOldTranNo;
		size = new System.Drawing.Size(13, 13);
		label42.Size = size;
		this.lblOldTranNo.TabIndex = 138;
		this.lblOldTranNo.Text = "0";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView19 = this.DataGridView6;
		location = new System.Drawing.Point(75, 13);
		dataGridView19.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView20 = this.DataGridView6;
		size = new System.Drawing.Size(10, 23);
		dataGridView20.Size = size;
		this.DataGridView6.TabIndex = 138;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblType;
		location = new System.Drawing.Point(43, 27);
		label43.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label44 = this.lblType;
		size = new System.Drawing.Size(39, 13);
		label44.Size = size;
		this.lblType.TabIndex = 137;
		this.lblType.Text = "Label1";
		this.GroupBox1.Controls.Add(this.txtMemCode);
		this.GroupBox1.Controls.Add(this.btnTotal);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.Label16);
		this.GroupBox1.Controls.Add(this.grpVisible);
		this.GroupBox1.Controls.Add(this.btnSave);
		this.GroupBox1.Controls.Add(this.txtDueDate);
		this.GroupBox1.Controls.Add(this.btnExit);
		this.GroupBox1.Controls.Add(this.txtNo);
		this.GroupBox1.Controls.Add(this.Label18);
		this.GroupBox1.Controls.Add(this.mtxtDate);
		this.GroupBox1.Controls.Add(this.lblMemName);
		this.GroupBox1.Controls.Add(this.txtPart2);
		this.GroupBox1.Controls.Add(this.txtPart3);
		this.GroupBox1.Controls.Add(this.btnList);
		this.GroupBox1.Controls.Add(this.txtPart1);
		this.GroupBox1.Controls.Add(this.Label20);
		this.GroupBox1.Controls.Add(this.DataGridView1);
		this.GroupBox1.Controls.Add(this.Label19);
		this.GroupBox1.Controls.Add(this.Label17);
		this.GroupBox1.Controls.Add(this.Button2);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(211, 2);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(568, 559);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 137;
		this.GroupBox1.TabStop = false;
		this.txtMemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtMemCode;
		location = new System.Drawing.Point(76, 104);
		textBox11.Location = location;
		this.txtMemCode.Name = "txtMemCode";
		System.Windows.Forms.TextBox textBox12 = this.txtMemCode;
		size = new System.Drawing.Size(76, 22);
		textBox12.Size = size;
		this.txtMemCode.TabIndex = 5;
		this.btnTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTotal.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button7 = this.btnTotal;
		location = new System.Drawing.Point(368, 416);
		button7.Location = location;
		this.btnTotal.Name = "btnTotal";
		System.Windows.Forms.Button button8 = this.btnTotal;
		size = new System.Drawing.Size(116, 22);
		button8.Size = size;
		this.btnTotal.TabIndex = 140;
		this.btnTotal.TabStop = false;
		this.btnTotal.Text = "0.00";
		this.btnTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnTotal.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label1;
		location = new System.Drawing.Point(305, 417);
		label45.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label46 = this.Label1;
		size = new System.Drawing.Size(44, 16);
		label46.Size = size;
		this.Label1.TabIndex = 137;
		this.Label1.Text = "Total";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button2;
		location = new System.Drawing.Point(332, 512);
		button9.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button10 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button10.Size = size;
		this.Button2.TabIndex = 140;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.AppWorkspace;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(-2, -5);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(207, 582);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 138;
		this.GroupBox4.TabStop = false;
		this.GroupBox2.BackColor = System.Drawing.SystemColors.AppWorkspace;
		this.GroupBox2.Controls.Add(this.grpBillSummary);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(785, -5);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(207, 582);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 139;
		this.GroupBox2.TabStop = false;
		this.grpBillSummary.Controls.Add(this.Label2);
		this.grpBillSummary.Controls.Add(this.Label4);
		this.grpBillSummary.Controls.Add(this.btnNonGSTAc);
		this.grpBillSummary.Controls.Add(this.Label3);
		this.grpBillSummary.Controls.Add(this.btnGSTAc);
		this.grpBillSummary.Controls.Add(this.btnGST);
		System.Windows.Forms.GroupBox groupBox9 = this.grpBillSummary;
		location = new System.Drawing.Point(6, 205);
		groupBox9.Location = location;
		this.grpBillSummary.Name = "grpBillSummary";
		System.Windows.Forms.GroupBox groupBox10 = this.grpBillSummary;
		size = new System.Drawing.Size(198, 216);
		groupBox10.Size = size;
		this.grpBillSummary.TabIndex = 150;
		this.grpBillSummary.TabStop = false;
		this.grpBillSummary.Text = "Bill Summary";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label47 = this.Label2;
		location = new System.Drawing.Point(29, 27);
		label47.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label48 = this.Label2;
		size = new System.Drawing.Size(140, 16);
		label48.Size = size;
		this.Label2.TabIndex = 145;
		this.Label2.Text = "Non GST A/C Total";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label4;
		location = new System.Drawing.Point(30, 150);
		label49.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label50 = this.Label4;
		size = new System.Drawing.Size(39, 16);
		label50.Size = size;
		this.Label4.TabIndex = 149;
		this.Label4.Text = "GST";
		this.btnNonGSTAc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnNonGSTAc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnNonGSTAc.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button11 = this.btnNonGSTAc;
		location = new System.Drawing.Point(32, 61);
		button11.Location = location;
		this.btnNonGSTAc.Name = "btnNonGSTAc";
		System.Windows.Forms.Button button12 = this.btnNonGSTAc;
		size = new System.Drawing.Size(116, 22);
		button12.Size = size;
		this.btnNonGSTAc.TabIndex = 147;
		this.btnNonGSTAc.TabStop = false;
		this.btnNonGSTAc.Text = "0.00";
		this.btnNonGSTAc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnNonGSTAc.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label3;
		location = new System.Drawing.Point(30, 93);
		label51.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label52 = this.Label3;
		size = new System.Drawing.Size(108, 16);
		label52.Size = size;
		this.Label3.TabIndex = 148;
		this.Label3.Text = "GST A/C Total";
		this.btnGSTAc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnGSTAc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnGSTAc.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button13 = this.btnGSTAc;
		location = new System.Drawing.Point(32, 117);
		button13.Location = location;
		this.btnGSTAc.Name = "btnGSTAc";
		System.Windows.Forms.Button button14 = this.btnGSTAc;
		size = new System.Drawing.Size(116, 22);
		button14.Size = size;
		this.btnGSTAc.TabIndex = 144;
		this.btnGSTAc.TabStop = false;
		this.btnGSTAc.Text = "0.00";
		this.btnGSTAc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnGSTAc.UseVisualStyleBackColor = true;
		this.btnGST.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnGST.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button15 = this.btnGST;
		location = new System.Drawing.Point(32, 170);
		button15.Location = location;
		this.btnGST.Name = "btnGST";
		System.Windows.Forms.Button button16 = this.btnGST;
		size = new System.Drawing.Size(116, 22);
		button16.Size = size;
		this.btnGST.TabIndex = 146;
		this.btnGST.TabStop = false;
		this.btnGST.Text = "0.00";
		this.btnGST.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnGST.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 570);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemBilldetailDirect";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Member Bill Add";
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.grpBillSummary.ResumeLayout(false);
		this.grpBillSummary.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmMemBilldetailDirect_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmMemBilldetailDirect_Load(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblType.Text + "' and SocTran.SocTranNo=" + lblTranNo.Text + " and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView8.DataSource = dataTable;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView8.Columns[0].Width = 100;
		DataGridView8.Columns[1].Width = 400;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblType.Text + "' and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView9.DataSource = dataTable2;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.Columns[0].Width = 100;
		DataGridView9.Columns[1].Width = 400;
		grpVisible.Visible = false;
		FrmIntilize();
	}

	private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (DataGridView1.CurrentCellAddress.X != 2)
		{
			return;
		}
		if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DataGridView1.CurrentCell.Value)))
		{
			DataGridView1.CurrentCell.Value = 0;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		int num5 = drowcount;
		j = 0;
		checked
		{
			while (true)
			{
				int num6 = j;
				int num7 = num5;
				if (num6 > num7)
				{
					break;
				}
				num = Conversions.ToDouble(Operators.AddObject((object)num, DataGridView1.Rows[j].Cells[2].Value));
				if ((j == drowcount - 1) | (j == drowcount - 2))
				{
					num4 = Conversions.ToDouble(Operators.AddObject((object)num4, DataGridView1.Rows[j].Cells[2].Value));
				}
				else
				{
					if (Operators.CompareString(DataGridView1.Rows[j].Cells[3].Value.ToString(), "False", false) == 0)
					{
						num2 = Conversions.ToDouble(Operators.AddObject((object)num2, DataGridView1.Rows[j].Cells[2].Value));
					}
					if (Operators.CompareString(DataGridView1.Rows[j].Cells[3].Value.ToString(), "True", false) == 0)
					{
						num3 = Conversions.ToDouble(Operators.AddObject((object)num3, DataGridView1.Rows[j].Cells[2].Value));
					}
				}
				j++;
			}
			btnTotal.Text = num.ToString("0.00");
			btnNonGSTAc.Text = num2.ToString("0.00");
			btnGSTAc.Text = num3.ToString("0.00");
			btnGST.Text = num4.ToString("0.00");
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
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
				int num5 = default(int);
				if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
				{
					int num = DataGridView9.RowCount - 1;
					int num2 = 0;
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
					int num2 = 0;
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
				if (Operators.CompareString(lblMemCode.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)Constant.SMsgBlankValid, (MsgBoxStyle)0, (object)Constant.SIMsgInfo);
					btnList.Focus();
					return;
				}
				mtxtDate.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDate.Text);
				CommaConvert();
				int num8 = 0;
				int num9 = 1;
				if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
				{
					num8 = 0;
				}
				if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
				{
					num8 = 6;
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					num8 = 9;
				}
				if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = "Delete From SocMemberLedger where TranTypeIndex =" + Conversions.ToString(Conversion.Val((object)num8)) + " AND TranNoIndex =" + Conversions.ToString(Conversion.Val(lblOldTranNo.Text)) + "";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
					cmdText = "Delete From SocCashBook where TranTypeIndex =" + Conversions.ToString(Conversion.Val((object)num8)) + " AND TranNoIndex =" + Conversions.ToString(Conversion.Val(lblOldTranNo.Text)) + "";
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
					double[] array = new double[22];
					double num10 = Conversions.ToDouble(DataGridView1.Rows[drowcount].Cells[2].Value);
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						num10 = 0.0 - num10;
						btnTotal.Text = Conversions.ToString(0.0 - Conversion.Val(btnTotal.Text));
					}
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText2 = "Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, DueDate, AccName, AccName1, MainAccount ) values (2,'" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + Conversions.ToString(Conversion.Val(lblMSubGroupId.Text)) + "','" + Conversions.ToString(Conversion.Val(lblMGroupId.Text)) + "','" + Conversions.ToString(Conversion.Val(lblMMainGroupId.Text)) + "','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + Conversions.ToString(Math.Round(num10, 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text) - num10, 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text), 2)) + "','','','','','" + txtPart1.Text + "','" + txtPart2.Text + "','" + txtPart3.Text + "','" + txtDueDate.Text + "','" + lblMemName.Text + " ','" + lblMemCode.Text + " ','Y')";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
					if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
					{
						cmdText2 = "update SocMember set Cl_Prin = Cl_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text.Trim()) - num10, 2)) + ", Cl_Int = Cl_Int + " + Conversions.ToString(Math.Round(num10, 2)) + ", DrTR_Prin = DrTR_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text) - num10, 2)) + ", DrTR_Int = DrTR_Int + " + Conversions.ToString(Math.Round(num10, 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "";
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						cmdText2 = "update SocMember set Cl_Prin = Cl_Prin + " + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text.Trim()) - num10, 2)) + ", Cl_Int = Cl_Int + " + Conversions.ToString(Math.Round(num10, 2)) + ", CrTR_Prin = CrTR_Prin - " + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text) - num10, 2)) + ", CrTR_Int = CrTR_Int - " + Conversions.ToString(Math.Round(num10, 2)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "";
					}
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection2.Close();
					int num11 = DataGridView1.RowCount - 2;
					int num2 = 0;
					long num17 = default(long);
					int num4;
					while (true)
					{
						int num12 = num2;
						num4 = num11;
						if (num12 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectNotEqual(DataGridView1.Rows[num2].Cells[2].Value, (object)0, false))
						{
							if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
							{
								DataGridView1.Rows[num2].Cells[2].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[2].Value);
							}
							cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, DueDate, AccIndex, MainAccount ) values (2,'", DataGridView2.Rows[num2].Cells[7].Value), (object)"','"), (object)""), DataGridView2.Rows[num2].Cells[8].Value), (object)"','"), (object)""), DataGridView2.Rows[num2].Cells[9].Value), (object)"','"), (object)""), DataGridView2.Rows[num2].Cells[10].Value), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), (object)txtDueDate.Text), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[0].Value), (object)"','"), (object)"N')"));
							OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand4.ExecuteNonQuery();
							oleDbConnection2.Close();
							if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
							{
								cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), ", Tr_Cr = Tr_Cr + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2))), " where SocAccountMainId ="), DataGridView2.Rows[num2].Cells[7].Value), (object)""));
							}
							if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
							{
								cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), ", Tr_Db = Tr_Db - "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2))), " where SocAccountMainId ="), DataGridView2.Rows[num2].Cells[7].Value), (object)""));
							}
							OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand5.ExecuteNonQuery();
							oleDbConnection2.Close();
							cmdText2 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"B','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)lblMemCode.Text), (object)"','"), (object)""), (object)lblMemName.Text), (object)"','"), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"B','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)lblMemCode.Text), (object)"','"), (object)""), (object)lblMemName.Text), (object)"','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')")));
							oleDbCommand4 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand4.ExecuteNonQuery();
							oleDbConnection2.Close();
							num9++;
							string selectCommandText = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='" + lblType.Text + "')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
							OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection2);
							DataTable dataTable = new DataTable("SocCashBook");
							oleDbDataAdapter.Fill(dataTable);
							DataGridView7.DataSource = dataTable;
							DataGridView7.RowHeadersVisible = false;
							DataGridView7.AllowUserToAddRows = false;
							int num13 = 0;
							DateTime dateTime = Conversions.ToDate(mtxtDate.Text);
							int num14 = DataGridView7.RowCount - 1;
							int num15 = 0;
							while (true)
							{
								int num16 = num15;
								num4 = num14;
								if (num16 > num4)
								{
									break;
								}
								if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num15].Cells[1].Value, DataGridView2.Rows[num2].Cells[7].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num15].Cells[8].Value, (object)lblType.Text, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num15].Cells[2].Value, (object)dateTime, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num15].Cells[6].Value, (object)"S", false))))
								{
									num13 = 1;
									num17 = Conversions.ToLong(DataGridView7.Rows[num15].Cells[0].Value);
								}
								num15++;
							}
							if (num13 == 1)
							{
								cmdText2 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? ("update SocCashBook set Amount_Debit = Amount_Debit -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)) + " where ID =" + Conversions.ToString(num17) + "") : ("update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)) + " where ID =" + Conversions.ToString(num17) + ""));
								oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
								oleDbConnection2.Open();
								oleDbCommand5.ExecuteNonQuery();
								oleDbConnection2.Close();
							}
							else
							{
								cmdText2 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"S','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)"000','"), (object)""), (object)lblType.Text), (object)"','"), (object)"Summary','"), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView2.Rows[num2].Cells[7].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"S','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)"000','"), (object)""), (object)lblType.Text), (object)"','"), (object)"Summary','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')")));
								oleDbCommand5 = new OleDbCommand(cmdText2, oleDbConnection2);
								oleDbConnection2.Open();
								oleDbCommand5.ExecuteNonQuery();
								oleDbConnection2.Close();
								num9++;
							}
						}
						num2++;
					}
					num9 = 1;
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						DataGridView1.Rows[num2].Cells[2].Value = Operators.NegateObject(DataGridView1.Rows[num2].Cells[2].Value);
					}
					cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocTran (SocTranClass, SocAccountMainId, SocSubGroupId, SocGroupId, GrpMainId, SocTranType, SocTranNo, SocTranDate, SocTranInt, SocTranPrin, SocTranAmount, ChqNo, ChqDt, BankName, PartyName, AccPart, AccPart1, AccPart2, DueDate, AccIndex, MainAccount ) values (2,'", DataGridView4.Rows[0].Cells[1].Value), (object)"','"), (object)""), DataGridView4.Rows[0].Cells[2].Value), (object)"','"), (object)""), DataGridView4.Rows[0].Cells[3].Value), (object)"','"), (object)""), DataGridView4.Rows[0].Cells[4].Value), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)"0','"), (object)"0','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)"','"), (object)""), (object)txtPart1.Text), (object)"','"), (object)""), (object)txtPart2.Text), (object)"','"), (object)""), (object)txtPart3.Text), (object)"','"), (object)""), (object)txtDueDate.Text), (object)"','"), (object)""), DataGridView1.Rows[num2].Cells[0].Value), (object)"','"), (object)"N')"));
					OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand6.ExecuteNonQuery();
					oleDbConnection2.Close();
					if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
					{
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), ", Tr_Cr = Tr_Cr + "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2))), " where SocAccountMainId ="), DataGridView4.Rows[0].Cells[1].Value), (object)""));
					}
					if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
					{
						cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), ", Tr_Db = Tr_Db - "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2))), " where SocAccountMainId ="), DataGridView4.Rows[0].Cells[1].Value), (object)""));
					}
					OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand7.ExecuteNonQuery();
					oleDbConnection2.Close();
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)) != 0.0)
					{
						cmdText2 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView4.Rows[0].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"B','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)lblMemCode.Text), (object)"','"), (object)""), (object)lblMemName.Text), (object)"','"), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView4.Rows[0].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"B','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)""), (object)Conversion.Val(txtNo.Text)), (object)"','"), (object)""), (object)lblMemCode.Text), (object)"','"), (object)""), (object)lblMemName.Text), (object)"','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')")));
						OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText2, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand8.ExecuteNonQuery();
						oleDbConnection2.Close();
						num9++;
						string selectCommandText2 = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='" + lblType.Text + "')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
						OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(selectCommandText2, oleDbConnection2);
						DataTable dataTable2 = new DataTable("SocCashBook");
						oleDbDataAdapter2.Fill(dataTable2);
						DataGridView7.DataSource = dataTable2;
						DataGridView7.RowHeadersVisible = false;
						DataGridView7.AllowUserToAddRows = false;
						int num18 = 0;
						DateTime dateTime2 = Conversions.ToDate(mtxtDate.Text);
						int num19 = DataGridView7.RowCount - 1;
						int num20 = 0;
						long num22 = default(long);
						while (true)
						{
							int num21 = num20;
							num4 = num19;
							if (num21 > num4)
							{
								break;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num20].Cells[1].Value, DataGridView4.Rows[0].Cells[1].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num20].Cells[8].Value, (object)lblType.Text, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num20].Cells[2].Value, (object)dateTime2, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num20].Cells[6].Value, (object)"S", false))))
							{
								num18 = 1;
								num22 = Conversions.ToLong(DataGridView7.Rows[num20].Cells[0].Value);
							}
							num20++;
						}
						if (num18 == 1)
						{
							cmdText2 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? ("update SocCashBook set Amount_Debit = Amount_Debit -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)) + " where ID =" + Conversions.ToString(num22) + "") : ("update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)) + " where ID =" + Conversions.ToString(num22) + ""));
							OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand9.ExecuteNonQuery();
							oleDbConnection2.Close();
						}
						else
						{
							cmdText2 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView4.Rows[0].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"S','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)"000','"), (object)""), (object)lblType.Text), (object)"','"), (object)"Summary','"), (object)"','"), (object)""), (object)Math.Round(0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"0','"), (object)"','"), (object)"','"), (object)"')")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocCashBook (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, LineNo, NarrationYN, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Tran_ChqNo, Amount_Debit, Amount_Credit,  Tran_Narration1, Tran_Narration2, Tran_Narration3) values ('", DataGridView4.Rows[0].Cells[1].Value), (object)" ','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)Conversion.Val((object)num8)), (object)"','"), (object)"000','"), (object)""), (object)Conversion.Val((object)num9)), (object)"','"), (object)"S','"), (object)""), (object)mtxtDate.Text), (object)"','"), (object)""), (object)lblType.Text), (object)"','"), (object)"000','"), (object)""), (object)lblType.Text), (object)"','"), (object)"Summary','"), (object)"','"), (object)"0','"), (object)""), (object)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value)), 2)), (object)"','"), (object)"','"), (object)"','"), (object)"')")));
							OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand10.ExecuteNonQuery();
							oleDbConnection2.Close();
							num9++;
						}
					}
					int num23 = 0;
					int num24;
					do
					{
						array[num23] = 0.0;
						num23++;
						num24 = num23;
						num4 = 20;
					}
					while (num24 <= num4);
					int num25 = DataGridView1.RowCount - 2;
					int num26 = 0;
					while (true)
					{
						int num27 = num26;
						num4 = num25;
						if (num27 > num4)
						{
							break;
						}
						array[num26] = Conversions.ToDouble(DataGridView1.Rows[num26].Cells[2].Value);
						num26++;
					}
					cmdText2 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? ("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_DueDate, Tran_Narration1, Tran_Narration2, Tran_Narration3, Tran_Amt1, Tran_Amt2,Tran_Amt3,Tran_Amt4, Tran_Amt5, Tran_Amt6, Tran_Amt7, Tran_Amt8, Tran_Amt9, Tran_Amt10, Tran_Amt11, Tran_Amt12, Tran_Amt13, Tran_Amt14, Tran_Amt15, Tran_Amt16, Tran_Amt17, Tran_Amt18, Tran_Amt19, Tran_Amt20, Tran_Amt21) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + mtxtDate.Text + "','" + Conversions.ToString(Conversion.Val((object)num8)) + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','','','" + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text) - num10, 2)) + "','" + Conversions.ToString(Math.Round(num10, 2)) + "','0','" + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text), 2)) + "','','','','" + txtPart1.Text + "','" + txtDueDate.Text + "','" + txtPart2.Text + "','" + txtPart3.Text + "','','" + Conversions.ToString(Math.Round(array[0], 2)) + "','" + Conversions.ToString(Math.Round(array[1], 2)) + "','" + Conversions.ToString(Math.Round(array[2], 2)) + "','" + Conversions.ToString(Math.Round(array[3], 2)) + "','" + Conversions.ToString(Math.Round(array[4], 2)) + "','" + Conversions.ToString(Math.Round(array[5], 2)) + "','" + Conversions.ToString(Math.Round(array[6], 2)) + "','" + Conversions.ToString(Math.Round(array[7], 2)) + "','" + Conversions.ToString(Math.Round(array[8], 2)) + "','" + Conversions.ToString(Math.Round(array[9], 2)) + "','" + Conversions.ToString(Math.Round(array[10], 2)) + "','" + Conversions.ToString(Math.Round(array[11], 2)) + "','" + Conversions.ToString(Math.Round(array[12], 2)) + "','" + Conversions.ToString(Math.Round(array[13], 2)) + "','" + Conversions.ToString(Math.Round(array[14], 2)) + "','" + Conversions.ToString(Math.Round(array[15], 2)) + "','" + Conversions.ToString(Math.Round(array[16], 2)) + "','" + Conversions.ToString(Math.Round(array[17], 2)) + "','" + Conversions.ToString(Math.Round(array[18], 2)) + "','" + Conversions.ToString(Math.Round(array[19], 2)) + "','" + Conversions.ToString(Math.Round(array[20], 2)) + "')") : ("Insert Into SocMemberLedger (ledgerIndex, DateIndex, TranTypeIndex, TranNoIndex, Tran_Date, Tran_Type, Tran_No, Tran_AccCode, Tran_Particular, Amount_Principle, Amount_Interest, Amount_Debit, Amount_Credit, Tran_ChqNo, Tran_ChqDate, Tran_BankName, Tran_PartyName, Tran_DueDate, Tran_Narration1, Tran_Narration2, Tran_Narration3, Tran_Amt1, Tran_Amt2,Tran_Amt3,Tran_Amt4, Tran_Amt5, Tran_Amt6, Tran_Amt7, Tran_Amt8, Tran_Amt9, Tran_Amt10, Tran_Amt11, Tran_Amt12, Tran_Amt13, Tran_Amt14, Tran_Amt15, Tran_Amt16, Tran_Amt17, Tran_Amt18, Tran_Amt19, Tran_Amt20, Tran_Amt21) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + mtxtDate.Text + "','" + Conversions.ToString(Conversion.Val((object)num8)) + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','','','" + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text) - num10, 2)) + "','" + Conversions.ToString(Math.Round(num10, 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text), 2)) + "','0','','','','" + txtPart1.Text + "','" + txtDueDate.Text + "','" + txtPart2.Text + "','" + txtPart3.Text + "','','" + Conversions.ToString(Math.Round(array[0], 2)) + "','" + Conversions.ToString(Math.Round(array[1], 2)) + "','" + Conversions.ToString(Math.Round(array[2], 2)) + "','" + Conversions.ToString(Math.Round(array[3], 2)) + "','" + Conversions.ToString(Math.Round(array[4], 2)) + "','" + Conversions.ToString(Math.Round(array[5], 2)) + "','" + Conversions.ToString(Math.Round(array[6], 2)) + "','" + Conversions.ToString(Math.Round(array[7], 2)) + "','" + Conversions.ToString(Math.Round(array[8], 2)) + "','" + Conversions.ToString(Math.Round(array[9], 2)) + "','" + Conversions.ToString(Math.Round(array[10], 2)) + "','" + Conversions.ToString(Math.Round(array[11], 2)) + "','" + Conversions.ToString(Math.Round(array[12], 2)) + "','" + Conversions.ToString(Math.Round(array[13], 2)) + "','" + Conversions.ToString(Math.Round(array[14], 2)) + "','" + Conversions.ToString(Math.Round(array[15], 2)) + "','" + Conversions.ToString(Math.Round(array[16], 2)) + "','" + Conversions.ToString(Math.Round(array[17], 2)) + "','" + Conversions.ToString(Math.Round(array[18], 2)) + "','" + Conversions.ToString(Math.Round(array[19], 2)) + "','" + Conversions.ToString(Math.Round(array[20], 2)) + "')"));
					OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand11.ExecuteNonQuery();
					oleDbConnection2.Close();
					cmdText2 = "Insert Into RctBif (MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal, IsAllocate) values ('" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + " ','" + lblType.Text + "','" + Conversions.ToString(Conversion.Val(txtNo.Text)) + "','" + mtxtDate.Text + "','" + Conversions.ToString(Math.Round(array[0], 2)) + "','" + Conversions.ToString(Math.Round(array[1], 2)) + "','" + Conversions.ToString(Math.Round(array[2], 2)) + "','" + Conversions.ToString(Math.Round(array[3], 2)) + "','" + Conversions.ToString(Math.Round(array[4], 2)) + "','" + Conversions.ToString(Math.Round(array[5], 2)) + "','" + Conversions.ToString(Math.Round(array[6], 2)) + "','" + Conversions.ToString(Math.Round(array[7], 2)) + "','" + Conversions.ToString(Math.Round(array[8], 2)) + "','" + Conversions.ToString(Math.Round(array[9], 2)) + "','" + Conversions.ToString(Math.Round(array[10], 2)) + "','" + Conversions.ToString(Math.Round(array[11], 2)) + "','" + Conversions.ToString(Math.Round(array[12], 2)) + "','" + Conversions.ToString(Math.Round(array[13], 2)) + "','" + Conversions.ToString(Math.Round(array[14], 2)) + "','" + Conversions.ToString(Math.Round(array[15], 2)) + "','" + Conversions.ToString(Math.Round(array[16], 2)) + "','" + Conversions.ToString(Math.Round(array[17], 2)) + "','" + Conversions.ToString(Math.Round(array[18], 2)) + "','" + Conversions.ToString(Math.Round(array[19], 2)) + "','" + Conversions.ToString(Math.Round(array[20], 2)) + "','" + Conversions.ToString(Math.Round(num10, 2)) + "','" + Conversions.ToString(Math.Round(Conversion.Val(btnTotal.Text), 2)) + "','0')";
					oleDbCommand11 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand11.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText3 = "update SocMember set Cl_Prin = Cl_Prin - " + Conversions.ToString(Conversion.Val(lblOldPrin.Text.Trim())) + ", Cl_Int = Cl_Int - " + Conversions.ToString(Conversion.Val(lblOldInt.Text.Trim())) + ", DrTR_Prin = DrTR_Prin - " + Conversions.ToString(Conversion.Val(lblOldPrin.Text)) + ", DrTR_Int = DrTR_Int + " + Conversions.ToString(Conversion.Val(lblOldInt.Text)) + " where SocAccountMainId =" + Conversions.ToString(Conversion.Val(lblOldMemId.Text)) + "";
					OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText3, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand12.ExecuteNonQuery();
					oleDbConnection3.Close();
					cmdText3 = "Delete From SocTran where SocTranId =" + Conversions.ToString(Conversion.Val(lblTranId.Text.Trim())) + "";
					OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText3, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand13.ExecuteNonQuery();
					oleDbConnection3.Close();
					int num28 = DataGridView5.RowCount - 1;
					int num2 = 0;
					long num34 = default(long);
					while (true)
					{
						int num29 = num2;
						int num4 = num28;
						if (num29 > num4)
						{
							break;
						}
						string selectCommandText3 = "SELECT SocCashBook.* FROM SocCashBook WHERE (((SocCashBook.NarrationYN)='S') AND ((SocCashBook.Tran_Type)='" + lblType.Text + "')) ORDER BY SocCashBook.ledgerIndex, SocCashBook.Tran_Date";
						OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter(selectCommandText3, oleDbConnection3);
						DataTable dataTable3 = new DataTable("SocCashBook");
						oleDbDataAdapter3.Fill(dataTable3);
						DataGridView7.DataSource = dataTable3;
						DataGridView7.RowHeadersVisible = false;
						DataGridView7.AllowUserToAddRows = false;
						int num30 = 0;
						int num31 = DataGridView7.RowCount - 1;
						int num32 = 0;
						while (true)
						{
							int num33 = num32;
							num4 = num31;
							if (num33 > num4)
							{
								break;
							}
							if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(DataGridView7.Rows[num32].Cells[1].Value, DataGridView5.Rows[num2].Cells[2].Value, false), Operators.CompareObjectEqual(DataGridView7.Rows[num32].Cells[8].Value, (object)lblType.Text, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num32].Cells[2].Value, DataGridView5.Rows[num2].Cells[8].Value, false)), Operators.CompareObjectEqual(DataGridView7.Rows[num32].Cells[6].Value, (object)"S", false))))
							{
								num30 = 1;
								num34 = Conversions.ToLong(DataGridView7.Rows[num32].Cells[0].Value);
							}
							num32++;
						}
						if (num30 == 1)
						{
							cmdText3 = ((Operators.CompareString(lblType.Text, "MCrn", false) == 0) ? ("update SocCashBook set Amount_Debit = Amount_Debit -  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[13].Value)), 2)) + " where ID =" + Conversions.ToString(num34) + "") : ("update SocCashBook set Amount_Credit = Amount_Credit +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[13].Value)), 2)) + " where ID =" + Conversions.ToString(num34) + ""));
							OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText3, oleDbConnection3);
							oleDbConnection3.Open();
							oleDbCommand14.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
						cmdText3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Cl_Bal = Cl_Bal +  " + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[13].Value)), 2)), ", Tr_Cr = Tr_Cr - "), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[num2].Cells[13].Value)), 2))), " where SocAccountMainId ="), DataGridView5.Rows[num2].Cells[2].Value), (object)""));
						OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand15.ExecuteNonQuery();
						oleDbConnection3.Close();
						cmdText3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Delete From SocTran where SocTranId =", DataGridView5.Rows[num2].Cells[0].Value), (object)""));
						OleDbCommand oleDbCommand16 = new OleDbCommand(cmdText3, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand16.ExecuteNonQuery();
						oleDbConnection3.Close();
						num2++;
					}
				}
			}
			if ((Operators.CompareString(btnSave.Text, "&Delete", false) == 0) | (Operators.CompareString(btnSave.Text, "&Update", false) == 0))
			{
				Close();
			}
			if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
			{
				Close();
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
		checked
		{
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
				if ((Operators.CompareString(MyProject.Forms.frmBillMasterOnOff.cmbBillMasterOnOff.Text, "On", false) == 0) & (Operators.CompareString(lblType.Text, "MBil", false) == 0) & (Operators.CompareString(btnSave.Text, "&Save", false) == 0))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string selectCommandText = "SELECT SocBillMaster.* FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (((SocAccountMain.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "))";
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection);
					DataTable dataTable = new DataTable("SocBillMaster");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView6.DataSource = dataTable;
					DataGridView6.RowHeadersVisible = false;
					DataGridView6.AllowUserToAddRows = false;
					oleDbConnection.Close();
					if (DataGridView6.RowCount > 0)
					{
						int num = DataGridView2.RowCount - 1;
						i = 0;
						while (true)
						{
							int num2 = i;
							int num3 = num;
							if (num2 > num3)
							{
								break;
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value)))
							{
								DataGridView6.Rows[0].Cells[i + 2].Value = 0;
							}
							DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value));
							i++;
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value)))
						{
							DataGridView6.Rows[0].Cells[23].Value = 0;
						}
						DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value));
					}
				}
				DataGridView1.Focus();
				DataGridView1.Rows[0].Cells[2].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[2, 0];
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}

	public DataSet CommaConvert()
	{
		txtDueDate.Text = txtDueDate.Text.ToString().Replace("'", "''");
		txtPart1.Text = txtPart1.Text.ToString().Replace("'", "''");
		txtPart2.Text = txtPart2.Text.ToString().Replace("'", "''");
		txtPart3.Text = txtPart3.Text.ToString().Replace("'", "''");
		lblMemCode.Text = lblMemCode.Text.ToString().Replace("'", "''");
		lblMemName.Text = lblMemName.Text.ToString().Replace("'", "''");
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet FrmIntilize()
	{
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(15, 3), "777", false) == 0)
		{
			grpBillSummary.Visible = true;
		}
		else
		{
			grpBillSummary.Visible = false;
		}
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "R";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) + 1.0);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string selectCommandText = "SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocBillSetting.IsGST, SocBillSetting.GSTRate, SocBillSetting.GSTRoundedupto FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc";
		string selectCommandText2 = "SELECT SocAccount.SocAccId, SocAccount.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocAccount.AccCode, SocAccount.AccName FROM SocInfo, SocAccount INNER JOIN SocAccountMain ON SocAccount.SocAccountMainId = SocAccountMain.SocAccountMainId WHERE (((SocAccount.SocAccountMainId)=[SocInfo].[Defaint]))";
		string selectCommandText3 = "SELECT SocInfo.* FROM SocInfo";
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText3, oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView10.DataSource = dataTable;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.AllowUserToAddRows = false;
		oleDbConnection.Close();
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(selectCommandText, oleDbConnection);
		DataTable dataTable2 = new DataTable("SocBillSetting");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.ColumnCount = 4;
		checked
		{
			DataGridView1.RowCount = DataGridView2.RowCount + 1;
			drowcount = DataGridView2.RowCount;
			DataGridView1.Columns[0].Name = " Sr.No. ";
			DataGridView1.Columns[1].Name = " Bill Account ";
			DataGridView1.Columns[2].Name = " Amount ";
			DataGridView1.Columns[2].DefaultCellStyle.Format = "N2";
			DataGridView1.Columns[2].ValueType = typeof(double);
			DataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			DataGridView1.Columns[0].DefaultCellStyle.Format = "N0";
			DataGridView1.Columns[0].ValueType = typeof(double);
			DataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			int num = DataGridView2.RowCount - 1;
			i = 0;
			while (true)
			{
				int num2 = i;
				int num3 = num;
				if (num2 > num3)
				{
					break;
				}
				DataGridView1.Rows[i].Cells[0].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[5].Value));
				DataGridView1.Rows[i].Cells[1].Value = DataGridView2.Rows[i].Cells[6].Value.ToString();
				DataGridView1.Rows[i].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView2.Rows[i].Cells[11].Value);
				DataGridView1.Rows[i].Cells[2].Value = 0;
				i++;
			}
			DataGridView1.Rows[i].Cells[0].Value = 22;
			DataGridView1.Rows[i].Cells[1].Value = "Interest";
			DataGridView1.Rows[i].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView10.Rows[0].Cells[108].Value);
			DataGridView1.Rows[i].Cells[2].Value = 0;
			DataGridView1.Columns[0].ReadOnly = true;
			DataGridView1.Columns[1].ReadOnly = true;
			DataGridView1.Columns[0].Width = 70;
			DataGridView1.Columns[1].Width = 255;
			DataGridView1.Columns[2].Width = 100;
			DataGridView1.Columns[3].Visible = false;
			DataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			oleDbDataAdapter = new OleDbDataAdapter(selectCommandText2, oleDbConnection);
			dataTable = new DataTable("SocAccountMain");
			oleDbDataAdapter.Fill(dataTable);
			DataGridView4.DataSource = dataTable;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			oleDbConnection.Close();
			btnTotal.Text = "0.00";
			btnNonGSTAc.Text = "0.00";
			btnGSTAc.Text = "0.00";
			btnGST.Text = "0.00";
			if (Operators.CompareString(btnSave.Text, "&Save", false) != 0)
			{
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("SELECT * FROM SocTran WHERE SocTran.SocTranType='" + lblType.Text.Trim(), "' and SocTran.MainAccount='N' and SocTran.SocTranNo = "), DataGridView8.Rows[0].Cells[7].Value), (object)" order by SocTran.SocTranNo asc")), oleDbConnection);
				DataTable dataTable3 = new DataTable("SocTran");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView5.DataSource = dataTable3;
				DataGridView5.ReadOnly = true;
				DataGridView5.RowHeadersVisible = false;
				DataGridView5.AllowUserToAddRows = false;
				oleDbConnection.Close();
				if (DataGridView5.RowCount > DataGridView1.RowCount)
				{
					Interaction.MsgBox((object)" Billing Index not matched ", (MsgBoxStyle)0, (object)null);
				}
				lblTranId.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[0].Value);
				txtNo.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[7].Value);
				mtxtDate.Text = DataGridView8.Rows[0].Cells[8].Value.ToString();
				lblOldMemId.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[2].Value);
				lblOldInt.Text = DataGridView8.Rows[0].Cells[11].Value.ToString();
				lblOldPrin.Text = DataGridView8.Rows[0].Cells[12].Value.ToString();
				lblOldTranNo.Text = Conversions.ToString(DataGridView8.Rows[0].Cells[7].Value);
				txtPart1.Text = DataGridView8.Rows[0].Cells[20].Value.ToString();
				txtPart2.Text = DataGridView8.Rows[0].Cells[21].Value.ToString();
				txtPart3.Text = DataGridView8.Rows[0].Cells[22].Value.ToString();
				txtDueDate.Text = DataGridView8.Rows[0].Cells[24].Value.ToString();
				int num4 = DataGridView1.RowCount - 1;
				i = 0;
				while (true)
				{
					int num5 = i;
					int num3 = num4;
					if (num5 > num3)
					{
						break;
					}
					int num6 = DataGridView5.RowCount - 1;
					j = 0;
					while (true)
					{
						int num7 = j;
						num3 = num6;
						if (num7 > num3)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[i].Cells[0].Value, DataGridView5.Rows[j].Cells[25].Value, false))
						{
							if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
							{
								DataGridView1.Rows[i].Cells[2].Value = Operators.NegateObject(DataGridView5.Rows[j].Cells[13].Value);
							}
							if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
							{
								DataGridView1.Rows[i].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value);
							}
							if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
							{
								btnTotal.Text = Conversions.ToString(Conversion.Val(btnTotal.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
							}
							if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
							{
								btnTotal.Text = Conversions.ToString(Conversion.Val(btnTotal.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
							}
							if ((i == DataGridView1.RowCount - 2) | (i == DataGridView1.RowCount - 3))
							{
								if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
								{
									btnGST.Text = Conversions.ToString(Conversion.Val(btnGST.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									btnGST.Text = Conversions.ToString(Conversion.Val(btnGST.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
								}
							}
							else
							{
								if (Operators.CompareString(DataGridView1.Rows[i].Cells[3].Value.ToString(), "True", false) == 0)
								{
									if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
									{
										btnGSTAc.Text = Conversions.ToString(Conversion.Val(btnGSTAc.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
									}
									if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
									{
										btnGSTAc.Text = Conversions.ToString(Conversion.Val(btnGSTAc.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
									}
								}
								if (Operators.CompareString(DataGridView1.Rows[i].Cells[3].Value.ToString(), "False", false) == 0)
								{
									if ((Operators.CompareString(lblType.Text, "MBil", false) == 0) | (Operators.CompareString(lblType.Text, "MDbn", false) == 0))
									{
										btnNonGSTAc.Text = Conversions.ToString(Conversion.Val(btnNonGSTAc.Text) - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
									}
									if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
									{
										btnNonGSTAc.Text = Conversions.ToString(Conversion.Val(btnNonGSTAc.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView5.Rows[j].Cells[13].Value)));
									}
								}
							}
						}
						j++;
					}
					i++;
				}
				int num8 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				i = 0;
				while (true)
				{
					int num9 = i;
					int num3 = num8;
					if (num9 <= num3)
					{
						if (Operators.ConditionalCompareObjectEqual((object)Conversion.Val(lblOldMemId.Text), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[0].Value, false))
						{
							lblMemCode.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[7].Value);
							txtMemCode.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[7].Value);
							lblBldg.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[8].Value);
							lblWing.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[9].Value);
							lblFlatType.Text = MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[10].Value.ToString().Trim() + "-" + MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[11].Value.ToString().Trim();
							lblFlatNo.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[11].Value);
							lblMemName.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[14].Value);
							lblMemId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[0].Value);
							lblMSubGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[2].Value);
							lblMGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[3].Value);
							lblMMainGroupId.Text = Conversions.ToString(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[4].Value);
						}
						i++;
						continue;
					}
					break;
				}
			}
			else
			{
				txtDueDate.Text = txtDueDate.Text.ToString().Replace("''", "'");
				txtPart1.Text = txtPart1.Text.ToString().Replace("''", "'");
				txtPart2.Text = "";
				txtPart3.Text = "";
				btnTotal.Text = "0.00";
				lblMemCode.Text = "";
				lblMemName.Text = "";
				lblFlatNo.Text = "";
				lblFlatType.Text = "";
				lblBldg.Text = "";
				lblWing.Text = "";
				lblMemId.Text = Conversions.ToString(0);
				txtMemCode.Text = "";
				txtNo.Text = Conversions.ToString(Conversions.ToDouble(txtNo.Text) + 1.0);
			}
			if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
			{
				txtNo.Enabled = false;
				txtMemCode.Enabled = false;
				mtxtDate.Enabled = false;
				txtDueDate.Enabled = false;
				txtPart1.Enabled = false;
				txtPart2.Enabled = false;
				txtPart3.Enabled = false;
				btnList.Enabled = false;
				DataGridView1.Enabled = false;
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDueDate.Focus();
		}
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
			txtMemCode.Focus();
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
			txtPart3.Focus();
		}
	}

	private void txtPart3_KeyDown(object sender, KeyEventArgs e)
	{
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

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void txtNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void txtDueDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtPart1.Focus();
		}
	}

	private void txtMemCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnList.Focus();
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
		checked
		{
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
				if ((Operators.CompareString(MyProject.Forms.frmBillMasterOnOff.cmbBillMasterOnOff.Text, "On", false) == 0) & (Operators.CompareString(lblType.Text, "MBil", false) == 0) & (Operators.CompareString(btnSave.Text, "&Save", false) == 0))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string selectCommandText = "SELECT SocBillMaster.* FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (((SocAccountMain.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "))";
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection);
					DataTable dataTable = new DataTable("SocBillMaster");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView6.DataSource = dataTable;
					DataGridView6.RowHeadersVisible = false;
					DataGridView6.AllowUserToAddRows = false;
					oleDbConnection.Close();
					if (DataGridView6.RowCount > 0)
					{
						int num = DataGridView2.RowCount - 1;
						i = 0;
						while (true)
						{
							int num2 = i;
							int num3 = num;
							if (num2 > num3)
							{
								break;
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value)))
							{
								DataGridView6.Rows[0].Cells[i + 2].Value = 0;
							}
							DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value));
							i++;
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value)))
						{
							DataGridView6.Rows[0].Cells[23].Value = 0;
						}
						DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value));
					}
				}
				DataGridView1.Focus();
				DataGridView1.Rows[0].Cells[2].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[2, 0];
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
			i = 0;
			while (true)
			{
				int num3 = i;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(txtMemCode.Text.Trim(), MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[i].Cells[7].Value.ToString().Trim(), false) == 0)
				{
					num++;
					index = i;
				}
				i++;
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
				if ((Operators.CompareString(MyProject.Forms.frmBillMasterOnOff.cmbBillMasterOnOff.Text, "On", false) == 0) & (Operators.CompareString(lblType.Text, "MBil", false) == 0) & (Operators.CompareString(btnSave.Text, "&Save", false) == 0))
				{
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string selectCommandText = "SELECT SocBillMaster.* FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (((SocAccountMain.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "))";
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection);
					DataTable dataTable = new DataTable("SocBillMaster");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView6.DataSource = dataTable;
					DataGridView6.RowHeadersVisible = false;
					DataGridView6.AllowUserToAddRows = false;
					oleDbConnection.Close();
					if (DataGridView6.RowCount > 0)
					{
						int num5 = DataGridView2.RowCount - 1;
						i = 0;
						while (true)
						{
							int num6 = i;
							int num4 = num5;
							if (num6 > num4)
							{
								break;
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value)))
							{
								DataGridView6.Rows[0].Cells[i + 2].Value = 0;
							}
							DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value));
							i++;
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value)))
						{
							DataGridView6.Rows[0].Cells[23].Value = 0;
						}
						DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value));
					}
				}
				DataGridView1.Focus();
				DataGridView1.Rows[0].Cells[2].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[2, 0];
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
				txtMemCode.Text = Conversions.ToString(MyProject.Forms.frmMember.DataGridView2.CurrentRow.Cells[1].Value);
				if ((Operators.CompareString(MyProject.Forms.frmBillMasterOnOff.cmbBillMasterOnOff.Text, "On", false) == 0) & (Operators.CompareString(lblType.Text, "MBil", false) == 0) & (Operators.CompareString(btnSave.Text, "&Save", false) == 0))
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string selectCommandText2 = "SELECT SocBillMaster.* FROM (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) INNER JOIN SocBillMaster ON SocMember.SocMemId = SocBillMaster.SocMemId WHERE (((SocAccountMain.SocAccountMainId)=" + Conversions.ToString(Conversion.Val(lblMemId.Text)) + "))";
					OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter(selectCommandText2, oleDbConnection2);
					DataTable dataTable2 = new DataTable("SocBillMaster");
					oleDbDataAdapter2.Fill(dataTable2);
					DataGridView6.DataSource = dataTable2;
					DataGridView6.RowHeadersVisible = false;
					DataGridView6.AllowUserToAddRows = false;
					oleDbConnection2.Close();
					if (DataGridView6.RowCount > 0)
					{
						int num7 = DataGridView2.RowCount - 1;
						i = 0;
						while (true)
						{
							int num8 = i;
							int num4 = num7;
							if (num8 > num4)
							{
								break;
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value)))
							{
								DataGridView6.Rows[0].Cells[i + 2].Value = 0;
							}
							DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[i + 2].Value));
							i++;
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value)))
						{
							DataGridView6.Rows[0].Cells[23].Value = 0;
						}
						DataGridView1.Rows[i].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView6.Rows[0].Cells[23].Value));
					}
				}
				DataGridView1.Focus();
				DataGridView1.Rows[0].Cells[2].Selected = true;
				DataGridView1.CurrentCell = DataGridView1[2, 0];
			}
			Constant.SearchStat = false;
			Constant.SearchStr = "";
		}
	}
}
