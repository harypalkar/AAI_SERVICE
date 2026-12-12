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
public class frmStatPDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("lblFlatNo")]
	private Label _lblFlatNo;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("lblMname")]
	private Label _lblMname;

	[AccessedThroughProperty("lblMno")]
	private Label _lblMno;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("txtTitleOccupancy")]
	private TextBox _txtTitleOccupancy;

	[AccessedThroughProperty("txtDOC")]
	private TextBox _txtDOC;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtRemark")]
	private TextBox _txtRemark;

	[AccessedThroughProperty("txtDOM")]
	private TextBox _txtDOM;

	[AccessedThroughProperty("txtcostsize")]
	private TextBox _txtcostsize;

	[AccessedThroughProperty("txtcostbldg")]
	private TextBox _txtcostbldg;

	[AccessedThroughProperty("txtAnnualRent")]
	private TextBox _txtAnnualRent;

	[AccessedThroughProperty("txtOccupancy")]
	private TextBox _txtOccupancy;

	[AccessedThroughProperty("txtDisFloor")]
	private TextBox _txtDisFloor;

	[AccessedThroughProperty("txtDisNo")]
	private TextBox _txtDisNo;

	[AccessedThroughProperty("txtAnnualgrrent")]
	private TextBox _txtAnnualgrrent;

	[AccessedThroughProperty("txtrentpaidyear")]
	private TextBox _txtrentpaidyear;

	[AccessedThroughProperty("TxtTenure")]
	private TextBox _TxtTenure;

	[AccessedThroughProperty("txtcitySurveyno")]
	private TextBox _txtcitySurveyno;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("txtsurveyno")]
	private TextBox _txtsurveyno;

	[AccessedThroughProperty("txtPsrno")]
	private TextBox _txtPsrno;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("txtMemId")]
	private TextBox _txtMemId;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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

	internal virtual Label lblMname
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMname = value;
		}
	}

	internal virtual Label lblMno
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMno = value;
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

	internal virtual TextBox txtTitleOccupancy
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTitleOccupancy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtTitleOccupancy_KeyDown;
			if (_txtTitleOccupancy != null)
			{
				_txtTitleOccupancy.KeyDown -= value2;
			}
			_txtTitleOccupancy = value;
			if (_txtTitleOccupancy != null)
			{
				_txtTitleOccupancy.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDOC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDOC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDOC_KeyDown;
			if (_txtDOC != null)
			{
				_txtDOC.KeyDown -= value2;
			}
			_txtDOC = value;
			if (_txtDOC != null)
			{
				_txtDOC.KeyDown += value2;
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

	internal virtual TextBox txtRemark
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemark_KeyDown;
			if (_txtRemark != null)
			{
				_txtRemark.KeyDown -= value2;
			}
			_txtRemark = value;
			if (_txtRemark != null)
			{
				_txtRemark.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDOM
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDOM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDOM_KeyDown;
			if (_txtDOM != null)
			{
				_txtDOM.KeyDown -= value2;
			}
			_txtDOM = value;
			if (_txtDOM != null)
			{
				_txtDOM.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtcostsize
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtcostsize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtcostsize_KeyDown;
			if (_txtcostsize != null)
			{
				_txtcostsize.KeyDown -= value2;
			}
			_txtcostsize = value;
			if (_txtcostsize != null)
			{
				_txtcostsize.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtcostbldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtcostbldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtcostbldg_KeyDown;
			if (_txtcostbldg != null)
			{
				_txtcostbldg.KeyDown -= value2;
			}
			_txtcostbldg = value;
			if (_txtcostbldg != null)
			{
				_txtcostbldg.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtAnnualRent
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAnnualRent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAnnualRent_KeyDown;
			if (_txtAnnualRent != null)
			{
				_txtAnnualRent.KeyDown -= value2;
			}
			_txtAnnualRent = value;
			if (_txtAnnualRent != null)
			{
				_txtAnnualRent.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtOccupancy
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOccupancy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtOccupancy_KeyDown;
			if (_txtOccupancy != null)
			{
				_txtOccupancy.KeyDown -= value2;
			}
			_txtOccupancy = value;
			if (_txtOccupancy != null)
			{
				_txtOccupancy.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDisFloor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDisFloor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDisFloor_KeyDown;
			if (_txtDisFloor != null)
			{
				_txtDisFloor.KeyDown -= value2;
			}
			_txtDisFloor = value;
			if (_txtDisFloor != null)
			{
				_txtDisFloor.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtDisNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDisNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDisNo_KeyDown;
			if (_txtDisNo != null)
			{
				_txtDisNo.KeyDown -= value2;
			}
			_txtDisNo = value;
			if (_txtDisNo != null)
			{
				_txtDisNo.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtAnnualgrrent
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAnnualgrrent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAnnualgrrent_KeyDown;
			if (_txtAnnualgrrent != null)
			{
				_txtAnnualgrrent.KeyDown -= value2;
			}
			_txtAnnualgrrent = value;
			if (_txtAnnualgrrent != null)
			{
				_txtAnnualgrrent.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtrentpaidyear
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtrentpaidyear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtrentpaidyear_KeyDown;
			if (_txtrentpaidyear != null)
			{
				_txtrentpaidyear.KeyDown -= value2;
			}
			_txtrentpaidyear = value;
			if (_txtrentpaidyear != null)
			{
				_txtrentpaidyear.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox TxtTenure
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTenure;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = TxtTenure_KeyDown;
			if (_TxtTenure != null)
			{
				_TxtTenure.KeyDown -= value2;
			}
			_TxtTenure = value;
			if (_TxtTenure != null)
			{
				_TxtTenure.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtcitySurveyno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtcitySurveyno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtcitySurveyno_KeyDown;
			if (_txtcitySurveyno != null)
			{
				_txtcitySurveyno.KeyDown -= value2;
			}
			_txtcitySurveyno = value;
			if (_txtcitySurveyno != null)
			{
				_txtcitySurveyno.KeyDown += value2;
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

	internal virtual TextBox txtsurveyno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtsurveyno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtsurveyno_KeyDown;
			if (_txtsurveyno != null)
			{
				_txtsurveyno.KeyDown -= value2;
			}
			_txtsurveyno = value;
			if (_txtsurveyno != null)
			{
				_txtsurveyno.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtPsrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPsrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPsrno_TextChanged;
			EventHandler value3 = txtPsrno_LostFocus;
			KeyEventHandler value4 = txtPsrno_KeyDown;
			if (_txtPsrno != null)
			{
				_txtPsrno.TextChanged -= value2;
				_txtPsrno.LostFocus -= value3;
				_txtPsrno.KeyDown -= value4;
			}
			_txtPsrno = value;
			if (_txtPsrno != null)
			{
				_txtPsrno.TextChanged += value2;
				_txtPsrno.LostFocus += value3;
				_txtPsrno.KeyDown += value4;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMemId_KeyDown;
			if (_txtMemId != null)
			{
				_txtMemId.KeyDown -= value2;
			}
			_txtMemId = value;
			if (_txtMemId != null)
			{
				_txtMemId.KeyDown += value2;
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

	[DebuggerNonUserCode]
	public frmStatPDetail()
	{
		base.Load += frmStatPDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatPDetail));
		this.btnList = new System.Windows.Forms.Button();
		this.lblFlatNo = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblMname = new System.Windows.Forms.Label();
		this.lblMno = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.txtTitleOccupancy = new System.Windows.Forms.TextBox();
		this.txtDOC = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtRemark = new System.Windows.Forms.TextBox();
		this.txtDOM = new System.Windows.Forms.TextBox();
		this.txtcostsize = new System.Windows.Forms.TextBox();
		this.txtcostbldg = new System.Windows.Forms.TextBox();
		this.txtAnnualRent = new System.Windows.Forms.TextBox();
		this.txtOccupancy = new System.Windows.Forms.TextBox();
		this.txtDisFloor = new System.Windows.Forms.TextBox();
		this.txtDisNo = new System.Windows.Forms.TextBox();
		this.txtAnnualgrrent = new System.Windows.Forms.TextBox();
		this.txtrentpaidyear = new System.Windows.Forms.TextBox();
		this.TxtTenure = new System.Windows.Forms.TextBox();
		this.txtcitySurveyno = new System.Windows.Forms.TextBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.lblId = new System.Windows.Forms.Label();
		this.txtsurveyno = new System.Windows.Forms.TextBox();
		this.txtPsrno = new System.Windows.Forms.TextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtMemId = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnList;
		System.Drawing.Point location = new System.Drawing.Point(471, 68);
		button.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button2 = this.btnList;
		System.Drawing.Size size = new System.Drawing.Size(18, 22);
		button2.Size = size;
		this.btnList.TabIndex = 169;
		this.btnList.Text = "v";
		this.btnList.UseVisualStyleBackColor = true;
		this.lblFlatNo.AutoSize = true;
		System.Windows.Forms.Label label = this.lblFlatNo;
		location = new System.Drawing.Point(184, 93);
		label.Location = location;
		this.lblFlatNo.Name = "lblFlatNo";
		System.Windows.Forms.Label label2 = this.lblFlatNo;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblFlatNo.TabIndex = 209;
		this.lblFlatNo.Text = "Label8";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(110, 33);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(57, 24);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 208;
		this.DataGridView1.Visible = false;
		this.lblMname.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMname;
		location = new System.Drawing.Point(229, 93);
		label3.Location = location;
		this.lblMname.Name = "lblMname";
		System.Windows.Forms.Label label4 = this.lblMname;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblMname.TabIndex = 207;
		this.lblMname.Text = "Label8";
		this.lblMno.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblMno;
		location = new System.Drawing.Point(491, 77);
		label5.Location = location;
		this.lblMno.Name = "lblMno";
		System.Windows.Forms.Label label6 = this.lblMno;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.lblMno.TabIndex = 206;
		this.lblMno.Text = "Label8";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label16;
		location = new System.Drawing.Point(63, 313);
		label7.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label8 = this.Label16;
		size = new System.Drawing.Size(97, 13);
		label8.Size = size;
		this.Label16.TabIndex = 205;
		this.Label16.Text = "Title of Occupancy";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label17;
		location = new System.Drawing.Point(63, 413);
		label9.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label10 = this.Label17;
		size = new System.Drawing.Size(95, 13);
		label10.Size = size;
		this.Label17.TabIndex = 204;
		this.Label17.Text = "Date of Completed";
		System.Windows.Forms.TextBox textBox = this.txtTitleOccupancy;
		location = new System.Drawing.Point(186, 310);
		textBox.Location = location;
		this.txtTitleOccupancy.Name = "txtTitleOccupancy";
		System.Windows.Forms.TextBox textBox2 = this.txtTitleOccupancy;
		size = new System.Drawing.Size(303, 20);
		textBox2.Size = size;
		this.txtTitleOccupancy.TabIndex = 178;
		System.Windows.Forms.TextBox textBox3 = this.txtDOC;
		location = new System.Drawing.Point(186, 410);
		textBox3.Location = location;
		this.txtDOC.Name = "txtDOC";
		System.Windows.Forms.TextBox textBox4 = this.txtDOC;
		size = new System.Drawing.Size(303, 20);
		textBox4.Size = size;
		this.txtDOC.TabIndex = 182;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(63, 463);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(49, 13);
		label12.Size = size;
		this.Label11.TabIndex = 203;
		this.Label11.Text = "Remarks";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label12;
		location = new System.Drawing.Point(63, 438);
		label13.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label14 = this.Label12;
		size = new System.Drawing.Size(92, 13);
		label14.Size = size;
		this.Label12.TabIndex = 202;
		this.Label12.Text = "Date of Mutuation";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label13;
		location = new System.Drawing.Point(63, 388);
		label15.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label16 = this.Label13;
		size = new System.Drawing.Size(61, 13);
		label16.Size = size;
		this.Label13.TabIndex = 201;
		this.Label13.Text = "House Size";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label14;
		location = new System.Drawing.Point(63, 363);
		label17.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label18 = this.Label14;
		size = new System.Drawing.Size(62, 13);
		label18.Size = size;
		this.Label14.TabIndex = 200;
		this.Label14.Text = "House Cost";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label15;
		location = new System.Drawing.Point(63, 338);
		label19.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label20 = this.Label15;
		size = new System.Drawing.Size(69, 13);
		label20.Size = size;
		this.Label15.TabIndex = 199;
		this.Label15.Text = "Annual Rent.";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label6;
		location = new System.Drawing.Point(63, 288);
		label21.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label22 = this.Label6;
		size = new System.Drawing.Size(92, 13);
		label22.Size = size;
		this.Label6.TabIndex = 198;
		this.Label6.Text = "Occupant's Name";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label7;
		location = new System.Drawing.Point(63, 263);
		label23.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label24 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label24.Size = size;
		this.Label7.TabIndex = 197;
		this.Label7.Text = "Floor";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label8;
		location = new System.Drawing.Point(63, 238);
		label25.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label26 = this.Label8;
		size = new System.Drawing.Size(44, 13);
		label26.Size = size;
		this.Label8.TabIndex = 196;
		this.Label8.Text = "Flat No.";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label9;
		location = new System.Drawing.Point(63, 213);
		label27.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label28 = this.Label9;
		size = new System.Drawing.Size(104, 13);
		label28.Size = size;
		this.Label9.TabIndex = 195;
		this.Label9.Text = "Annual Ground Rent";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label10;
		location = new System.Drawing.Point(63, 188);
		label29.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label30 = this.Label10;
		size = new System.Drawing.Size(77, 13);
		label30.Size = size;
		this.Label10.TabIndex = 194;
		this.Label10.Text = "Rent Paid from";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label5;
		location = new System.Drawing.Point(63, 163);
		label31.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label32 = this.Label5;
		size = new System.Drawing.Size(41, 13);
		label32.Size = size;
		this.Label5.TabIndex = 193;
		this.Label5.Text = "Tenure";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label4;
		location = new System.Drawing.Point(63, 138);
		label33.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label34 = this.Label4;
		size = new System.Drawing.Size(80, 13);
		label34.Size = size;
		this.Label4.TabIndex = 192;
		this.Label4.Text = "City Survey No.";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label3;
		location = new System.Drawing.Point(63, 113);
		label35.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label36 = this.Label3;
		size = new System.Drawing.Size(60, 13);
		label36.Size = size;
		this.Label3.TabIndex = 191;
		this.Label3.Text = "Survey No.";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label2;
		location = new System.Drawing.Point(63, 49);
		label37.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label38 = this.Label2;
		size = new System.Drawing.Size(47, 13);
		label38.Size = size;
		this.Label2.TabIndex = 190;
		this.Label2.Text = "P.Sr.No.";
		System.Windows.Forms.TextBox textBox5 = this.txtRemark;
		location = new System.Drawing.Point(186, 460);
		textBox5.Location = location;
		this.txtRemark.Name = "txtRemark";
		System.Windows.Forms.TextBox textBox6 = this.txtRemark;
		size = new System.Drawing.Size(303, 20);
		textBox6.Size = size;
		this.txtRemark.TabIndex = 184;
		System.Windows.Forms.TextBox textBox7 = this.txtDOM;
		location = new System.Drawing.Point(186, 435);
		textBox7.Location = location;
		this.txtDOM.Name = "txtDOM";
		System.Windows.Forms.TextBox textBox8 = this.txtDOM;
		size = new System.Drawing.Size(303, 20);
		textBox8.Size = size;
		this.txtDOM.TabIndex = 183;
		System.Windows.Forms.TextBox textBox9 = this.txtcostsize;
		location = new System.Drawing.Point(186, 385);
		textBox9.Location = location;
		this.txtcostsize.Name = "txtcostsize";
		System.Windows.Forms.TextBox textBox10 = this.txtcostsize;
		size = new System.Drawing.Size(303, 20);
		textBox10.Size = size;
		this.txtcostsize.TabIndex = 181;
		System.Windows.Forms.TextBox textBox11 = this.txtcostbldg;
		location = new System.Drawing.Point(186, 360);
		textBox11.Location = location;
		this.txtcostbldg.Name = "txtcostbldg";
		System.Windows.Forms.TextBox textBox12 = this.txtcostbldg;
		size = new System.Drawing.Size(303, 20);
		textBox12.Size = size;
		this.txtcostbldg.TabIndex = 180;
		System.Windows.Forms.TextBox textBox13 = this.txtAnnualRent;
		location = new System.Drawing.Point(186, 335);
		textBox13.Location = location;
		this.txtAnnualRent.Name = "txtAnnualRent";
		System.Windows.Forms.TextBox textBox14 = this.txtAnnualRent;
		size = new System.Drawing.Size(303, 20);
		textBox14.Size = size;
		this.txtAnnualRent.TabIndex = 179;
		System.Windows.Forms.TextBox textBox15 = this.txtOccupancy;
		location = new System.Drawing.Point(186, 285);
		textBox15.Location = location;
		this.txtOccupancy.Name = "txtOccupancy";
		System.Windows.Forms.TextBox textBox16 = this.txtOccupancy;
		size = new System.Drawing.Size(303, 20);
		textBox16.Size = size;
		this.txtOccupancy.TabIndex = 177;
		System.Windows.Forms.TextBox textBox17 = this.txtDisFloor;
		location = new System.Drawing.Point(186, 260);
		textBox17.Location = location;
		this.txtDisFloor.Name = "txtDisFloor";
		System.Windows.Forms.TextBox textBox18 = this.txtDisFloor;
		size = new System.Drawing.Size(303, 20);
		textBox18.Size = size;
		this.txtDisFloor.TabIndex = 176;
		System.Windows.Forms.TextBox textBox19 = this.txtDisNo;
		location = new System.Drawing.Point(186, 235);
		textBox19.Location = location;
		this.txtDisNo.Name = "txtDisNo";
		System.Windows.Forms.TextBox textBox20 = this.txtDisNo;
		size = new System.Drawing.Size(303, 20);
		textBox20.Size = size;
		this.txtDisNo.TabIndex = 175;
		System.Windows.Forms.TextBox textBox21 = this.txtAnnualgrrent;
		location = new System.Drawing.Point(186, 210);
		textBox21.Location = location;
		this.txtAnnualgrrent.Name = "txtAnnualgrrent";
		System.Windows.Forms.TextBox textBox22 = this.txtAnnualgrrent;
		size = new System.Drawing.Size(303, 20);
		textBox22.Size = size;
		this.txtAnnualgrrent.TabIndex = 174;
		System.Windows.Forms.TextBox textBox23 = this.txtrentpaidyear;
		location = new System.Drawing.Point(186, 185);
		textBox23.Location = location;
		this.txtrentpaidyear.Name = "txtrentpaidyear";
		System.Windows.Forms.TextBox textBox24 = this.txtrentpaidyear;
		size = new System.Drawing.Size(303, 20);
		textBox24.Size = size;
		this.txtrentpaidyear.TabIndex = 173;
		System.Windows.Forms.TextBox txtTenure = this.TxtTenure;
		location = new System.Drawing.Point(186, 160);
		txtTenure.Location = location;
		this.TxtTenure.Name = "TxtTenure";
		System.Windows.Forms.TextBox txtTenure2 = this.TxtTenure;
		size = new System.Drawing.Size(303, 20);
		txtTenure2.Size = size;
		this.TxtTenure.TabIndex = 172;
		System.Windows.Forms.TextBox textBox25 = this.txtcitySurveyno;
		location = new System.Drawing.Point(186, 135);
		textBox25.Location = location;
		this.txtcitySurveyno.Name = "txtcitySurveyno";
		System.Windows.Forms.TextBox textBox26 = this.txtcitySurveyno;
		size = new System.Drawing.Size(303, 20);
		textBox26.Size = size;
		this.txtcitySurveyno.TabIndex = 171;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(217, 508);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(61, 26);
		button4.Size = size;
		this.btnUpdate.TabIndex = 185;
		this.btnUpdate.Text = "&Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.lblId.AutoSize = true;
		System.Windows.Forms.Label label39 = this.lblId;
		location = new System.Drawing.Point(65, 33);
		label39.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label40 = this.lblId;
		size = new System.Drawing.Size(39, 13);
		label40.Size = size;
		this.lblId.TabIndex = 189;
		this.lblId.Text = "Label8";
		this.lblId.Visible = false;
		System.Windows.Forms.TextBox textBox27 = this.txtsurveyno;
		location = new System.Drawing.Point(186, 110);
		textBox27.Location = location;
		this.txtsurveyno.Name = "txtsurveyno";
		System.Windows.Forms.TextBox textBox28 = this.txtsurveyno;
		size = new System.Drawing.Size(303, 20);
		textBox28.Size = size;
		this.txtsurveyno.TabIndex = 170;
		System.Windows.Forms.TextBox textBox29 = this.txtPsrno;
		location = new System.Drawing.Point(186, 46);
		textBox29.Location = location;
		this.txtPsrno.Name = "txtPsrno";
		System.Windows.Forms.TextBox textBox30 = this.txtPsrno;
		size = new System.Drawing.Size(303, 20);
		textBox30.Size = size;
		this.txtPsrno.TabIndex = 168;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(296, 508);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(61, 26);
		button6.Size = size;
		this.btnCancel.TabIndex = 186;
		this.btnCancel.Text = "Ca&ncel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.txtMemId.Enabled = false;
		System.Windows.Forms.TextBox textBox31 = this.txtMemId;
		location = new System.Drawing.Point(186, 70);
		textBox31.Location = location;
		this.txtMemId.Name = "txtMemId";
		System.Windows.Forms.TextBox textBox32 = this.txtMemId;
		size = new System.Drawing.Size(303, 20);
		textBox32.Size = size;
		this.txtMemId.TabIndex = 188;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label1;
		location = new System.Drawing.Point(63, 73);
		label41.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label42 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label42.Size = size;
		this.Label1.TabIndex = 187;
		this.Label1.Text = "Mem No.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.btnList);
		this.Controls.Add(this.lblFlatNo);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.lblMname);
		this.Controls.Add(this.lblMno);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.txtTitleOccupancy);
		this.Controls.Add(this.txtDOC);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtRemark);
		this.Controls.Add(this.txtDOM);
		this.Controls.Add(this.txtcostsize);
		this.Controls.Add(this.txtcostbldg);
		this.Controls.Add(this.txtAnnualRent);
		this.Controls.Add(this.txtOccupancy);
		this.Controls.Add(this.txtDisFloor);
		this.Controls.Add(this.txtDisNo);
		this.Controls.Add(this.txtAnnualgrrent);
		this.Controls.Add(this.txtrentpaidyear);
		this.Controls.Add(this.TxtTenure);
		this.Controls.Add(this.txtcitySurveyno);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.lblId);
		this.Controls.Add(this.txtsurveyno);
		this.Controls.Add(this.txtPsrno);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.txtMemId);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatPDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatPDetail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatPDetail_Load(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select MemRegn,FlatNo,MemName,MemId from Member order by MemId asc", oleDbConnection);
		DataTable dataTable = new DataTable("Member");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.ColumnHeadersVisible = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.Columns[0].Width = 100;
		DataGridView1.Columns[1].Width = 100;
		DataGridView1.Columns[2].Width = 200;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
	}

	private void txtMemId_KeyDown(object sender, KeyEventArgs e)
	{
		MyProject.Forms.frmListCall.ShowDialog();
		txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
		lblMno.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
		lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
		lblMname.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
		MyProject.Forms.frmListCall = null;
		txtsurveyno.Focus();
	}

	private void txtPsrno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnList.Focus();
		}
	}

	private void txtPsrno_LostFocus(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric((object)txtPsrno.Text) & (Operators.CompareString(txtPsrno.Text, "", false) != 0))
		{
			txtPsrno.Focus();
		}
	}

	private void txtPsrno_TextChanged(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtPsrno.Text) & (Operators.CompareString(txtPsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtPsrno.Focus();
		}
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmListCall.txtComMemcode.Text = txtMemId.Text;
		MyProject.Forms.frmListCall.lblStatus.Text = "Exit";
		MyProject.Forms.frmListCall.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmListCall.lblStatus.Text, "Select", false) == 0)
		{
			txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			lblMno.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblMname.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
		}
		MyProject.Forms.frmListCall = null;
		txtsurveyno.Focus();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtPsrno.Text) & (Operators.CompareString(txtPsrno.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtPsrno.Focus();
			return;
		}
		bool flag = false;
		if (Strings.Len(Strings.Trim(txtMemId.Text)) == 0)
		{
			Interaction.MsgBox((object)"Blank Member", (MsgBoxStyle)0, (object)null);
			txtMemId.Focus();
			return;
		}
		checked
		{
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Strings.InStr(Strings.Trim(lblMno.Text), DataGridView1.Rows[num2].Cells[3].Value.ToString(), (CompareMethod)0) == 1)
				{
					flag = true;
				}
				num2++;
			}
			if (!flag)
			{
				Interaction.MsgBox((object)"Member Regn No. Not matched", (MsgBoxStyle)0, (object)null);
				txtMemId.Focus();
				return;
			}
			txtsurveyno.Text = txtsurveyno.Text.ToString().Replace("'", "''");
			txtcitySurveyno.Text = txtcitySurveyno.Text.ToString().Replace("'", "''");
			TxtTenure.Text = TxtTenure.Text.ToString().Replace("'", "''");
			txtrentpaidyear.Text = txtrentpaidyear.Text.ToString().Replace("'", "''");
			txtAnnualgrrent.Text = txtAnnualgrrent.Text.ToString().Replace("'", "''");
			txtDisNo.Text = txtDisNo.Text.ToString().Replace("'", "''");
			txtDisFloor.Text = txtDisFloor.Text.ToString().Replace("'", "''");
			txtOccupancy.Text = txtOccupancy.Text.ToString().Replace("'", "''");
			txtTitleOccupancy.Text = txtTitleOccupancy.Text.ToString().Replace("'", "''");
			txtAnnualRent.Text = txtAnnualRent.Text.ToString().Replace("'", "''");
			txtcostbldg.Text = txtcostbldg.Text.ToString().Replace("'", "''");
			txtcostsize.Text = txtcostsize.Text.ToString().Replace("'", "''");
			txtDOC.Text = txtDOC.Text.ToString().Replace("'", "''");
			txtDOM.Text = txtDOM.Text.ToString().Replace("'", "''");
			txtRemark.Text = txtRemark.Text.ToString().Replace("'", "''");
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
			oleDbConnection.Open();
			string cmdText = "update PReg set MemId ='" + Conversions.ToString(Conversion.Val(lblMno.Text.Trim())) + "' ,Psrno ='" + Conversions.ToString(Conversion.Val(txtPsrno.Text.Trim())) + "' ,surveyno ='" + txtsurveyno.Text.Trim() + "' ,citySurveno ='" + txtcitySurveyno.Text.Trim() + "' ,Tenure ='" + TxtTenure.Text.Trim() + "' ,rentpaidyear ='" + txtrentpaidyear.Text.Trim() + "' ,Annualgrrent ='" + txtAnnualgrrent.Text.Trim() + "' ,DisNo ='" + txtDisNo.Text.Trim() + "' ,DisFloor ='" + txtDisFloor.Text.Trim() + "' ,Occupancy ='" + txtOccupancy.Text.Trim() + "' ,TitalOccupancy ='" + txtTitleOccupancy.Text.Trim() + "' ,AnnualRent ='" + txtAnnualRent.Text.Trim() + "' ,costbldg ='" + txtcostbldg.Text.Trim() + "' ,costsize ='" + txtcostsize.Text.Trim() + "' ,DOC ='" + txtDOC.Text.Trim() + "' ,DOM ='" + txtDOM.Text.Trim() + "' ,Remark ='" + txtRemark.Text.Trim() + "'  where Id =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			Close();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtsurveyno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtcitySurveyno.Focus();
		}
	}

	private void txtcitySurveyno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			TxtTenure.Focus();
		}
	}

	private void TxtTenure_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtrentpaidyear.Focus();
		}
	}

	private void txtrentpaidyear_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAnnualgrrent.Focus();
		}
	}

	private void txtAnnualgrrent_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDisNo.Focus();
		}
	}

	private void txtDisNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDisFloor.Focus();
		}
	}

	private void txtDisFloor_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtOccupancy.Focus();
		}
	}

	private void txtOccupancy_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtTitleOccupancy.Focus();
		}
	}

	private void txtTitleOccupancy_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAnnualRent.Focus();
		}
	}

	private void txtAnnualRent_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtcostbldg.Focus();
		}
	}

	private void txtcostbldg_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtcostsize.Focus();
		}
	}

	private void txtcostsize_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDOC.Focus();
		}
	}

	private void txtDOC_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtDOM.Focus();
		}
	}

	private void txtDOM_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemark.Focus();
		}
	}

	private void txtRemark_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnUpdate.Focus();
		}
	}
}
