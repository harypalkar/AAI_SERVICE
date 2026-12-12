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
public class frmFDRDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtSrNo")]
	private TextBox _txtSrNo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtFDRNo")]
	private TextBox _txtFDRNo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtFDRAmount")]
	private TextBox _txtFDRAmount;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtMatAmount")]
	private TextBox _txtMatAmount;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtROI")]
	private TextBox _txtROI;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtFDRRecNo")]
	private TextBox _txtFDRRecNo;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtEarmarked")]
	private TextBox _txtEarmarked;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtRemark1")]
	private TextBox _txtRemark1;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtRemark2")]
	private TextBox _txtRemark2;

	[AccessedThroughProperty("txtRemark3")]
	private TextBox _txtRemark3;

	[AccessedThroughProperty("txtNo")]
	private TextBox _txtNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("cmbStatus1")]
	private ComboBox _cmbStatus1;

	[AccessedThroughProperty("cmbReminder")]
	private ComboBox _cmbReminder;

	[AccessedThroughProperty("mtxtDate")]
	private MaskedTextBox _mtxtDate;

	[AccessedThroughProperty("mtxtMaturityDate")]
	private MaskedTextBox _mtxtMaturityDate;

	[AccessedThroughProperty("txtBankName")]
	private TextBox _txtBankName;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtAccruedInt")]
	private TextBox _txtAccruedInt;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtEarnedInt")]
	private TextBox _txtEarnedInt;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	internal virtual TextBox txtSrNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSrNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSrNo_KeyDown;
			if (_txtSrNo != null)
			{
				_txtSrNo.KeyDown -= value2;
			}
			_txtSrNo = value;
			if (_txtSrNo != null)
			{
				_txtSrNo.KeyDown += value2;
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

	internal virtual TextBox txtFDRNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFDRNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFDRNo_KeyDown;
			if (_txtFDRNo != null)
			{
				_txtFDRNo.KeyDown -= value2;
			}
			_txtFDRNo = value;
			if (_txtFDRNo != null)
			{
				_txtFDRNo.KeyDown += value2;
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

	internal virtual TextBox txtFDRAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFDRAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFDRAmount_KeyDown;
			if (_txtFDRAmount != null)
			{
				_txtFDRAmount.KeyDown -= value2;
			}
			_txtFDRAmount = value;
			if (_txtFDRAmount != null)
			{
				_txtFDRAmount.KeyDown += value2;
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

	internal virtual TextBox txtMatAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMatAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtMatAmount_KeyDown;
			if (_txtMatAmount != null)
			{
				_txtMatAmount.KeyDown -= value2;
			}
			_txtMatAmount = value;
			if (_txtMatAmount != null)
			{
				_txtMatAmount.KeyDown += value2;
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

	internal virtual TextBox txtROI
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtROI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtROI_KeyDown;
			if (_txtROI != null)
			{
				_txtROI.KeyDown -= value2;
			}
			_txtROI = value;
			if (_txtROI != null)
			{
				_txtROI.KeyDown += value2;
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

	internal virtual TextBox txtFDRRecNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFDRRecNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFDRRecNo_KeyDown;
			if (_txtFDRRecNo != null)
			{
				_txtFDRRecNo.KeyDown -= value2;
			}
			_txtFDRRecNo = value;
			if (_txtFDRRecNo != null)
			{
				_txtFDRRecNo.KeyDown += value2;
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

	internal virtual TextBox txtEarmarked
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEarmarked;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtEarmarked_KeyDown;
			if (_txtEarmarked != null)
			{
				_txtEarmarked.KeyDown -= value2;
			}
			_txtEarmarked = value;
			if (_txtEarmarked != null)
			{
				_txtEarmarked.KeyDown += value2;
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

	internal virtual TextBox txtRemark1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemark1_KeyDown;
			if (_txtRemark1 != null)
			{
				_txtRemark1.KeyDown -= value2;
			}
			_txtRemark1 = value;
			if (_txtRemark1 != null)
			{
				_txtRemark1.KeyDown += value2;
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

	internal virtual TextBox txtRemark2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemark2_KeyDown;
			if (_txtRemark2 != null)
			{
				_txtRemark2.KeyDown -= value2;
			}
			_txtRemark2 = value;
			if (_txtRemark2 != null)
			{
				_txtRemark2.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemark3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemark3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemark3_KeyDown;
			if (_txtRemark3 != null)
			{
				_txtRemark3.KeyDown -= value2;
			}
			_txtRemark3 = value;
			if (_txtRemark3 != null)
			{
				_txtRemark3.KeyDown += value2;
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

	internal virtual ComboBox cmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbStatus_KeyDown;
			if (_cmbStatus != null)
			{
				_cmbStatus.KeyDown -= value2;
			}
			_cmbStatus = value;
			if (_cmbStatus != null)
			{
				_cmbStatus.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbStatus1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbStatus1_KeyDown;
			if (_cmbStatus1 != null)
			{
				_cmbStatus1.KeyDown -= value2;
			}
			_cmbStatus1 = value;
			if (_cmbStatus1 != null)
			{
				_cmbStatus1.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbReminder
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbReminder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbReminder_KeyDown;
			if (_cmbReminder != null)
			{
				_cmbReminder.KeyDown -= value2;
			}
			_cmbReminder = value;
			if (_cmbReminder != null)
			{
				_cmbReminder.KeyDown += value2;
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
			EventHandler value3 = mtxtDate_GotFocus;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown -= value2;
				_mtxtDate.GotFocus -= value3;
			}
			_mtxtDate = value;
			if (_mtxtDate != null)
			{
				_mtxtDate.KeyDown += value2;
				_mtxtDate.GotFocus += value3;
			}
		}
	}

	internal virtual MaskedTextBox mtxtMaturityDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtMaturityDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mtxtMaturityDate_FontChanged;
			KeyEventHandler value3 = mtxtMaturityDate_KeyDown;
			if (_mtxtMaturityDate != null)
			{
				_mtxtMaturityDate.FontChanged -= value2;
				_mtxtMaturityDate.KeyDown -= value3;
			}
			_mtxtMaturityDate = value;
			if (_mtxtMaturityDate != null)
			{
				_mtxtMaturityDate.FontChanged += value2;
				_mtxtMaturityDate.KeyDown += value3;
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

	internal virtual TextBox txtAccruedInt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccruedInt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAccruedInt_KeyDown;
			if (_txtAccruedInt != null)
			{
				_txtAccruedInt.KeyDown -= value2;
			}
			_txtAccruedInt = value;
			if (_txtAccruedInt != null)
			{
				_txtAccruedInt.KeyDown += value2;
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

	internal virtual TextBox txtEarnedInt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEarnedInt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtEarnedInt_KeyDown;
			if (_txtEarnedInt != null)
			{
				_txtEarnedInt.KeyDown -= value2;
			}
			_txtEarnedInt = value;
			if (_txtEarnedInt != null)
			{
				_txtEarnedInt.KeyDown += value2;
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

	[DebuggerNonUserCode]
	public frmFDRDetail()
	{
		base.KeyDown += frmFDRDetail_KeyDown;
		base.Load += frmFDRDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmFDRDetail));
		this.txtSrNo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtFDRNo = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtFDRAmount = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtMatAmount = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtROI = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtFDRRecNo = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtEarmarked = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.txtNo = new System.Windows.Forms.TextBox();
		this.lblType = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtRemark1 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtRemark2 = new System.Windows.Forms.TextBox();
		this.txtRemark3 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.cmbStatus1 = new System.Windows.Forms.ComboBox();
		this.cmbReminder = new System.Windows.Forms.ComboBox();
		this.mtxtDate = new System.Windows.Forms.MaskedTextBox();
		this.mtxtMaturityDate = new System.Windows.Forms.MaskedTextBox();
		this.txtBankName = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtAccruedInt = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtEarnedInt = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.txtSrNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSrNo;
		System.Drawing.Point location = new System.Drawing.Point(200, 12);
		textBox.Location = location;
		this.txtSrNo.MaxLength = 10;
		this.txtSrNo.Name = "txtSrNo";
		System.Windows.Forms.TextBox textBox2 = this.txtSrNo;
		System.Drawing.Size size = new System.Drawing.Size(319, 22);
		textBox2.Size = size;
		this.txtSrNo.TabIndex = 0;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(159, 15);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(39, 16);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "SrNo";
		this.txtFDRNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtFDRNo;
		location = new System.Drawing.Point(200, 44);
		textBox3.Location = location;
		this.txtFDRNo.MaxLength = 80;
		this.txtFDRNo.Name = "txtFDRNo";
		System.Windows.Forms.TextBox textBox4 = this.txtFDRNo;
		size = new System.Drawing.Size(319, 22);
		textBox4.Size = size;
		this.txtFDRNo.TabIndex = 1;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(138, 47);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(60, 16);
		label4.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "FDR No.";
		this.txtFDRAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtFDRAmount;
		location = new System.Drawing.Point(200, 125);
		textBox5.Location = location;
		this.txtFDRAmount.MaxLength = 80;
		this.txtFDRAmount.Name = "txtFDRAmount";
		System.Windows.Forms.TextBox textBox6 = this.txtFDRAmount;
		size = new System.Drawing.Size(319, 22);
		textBox6.Size = size;
		this.txtFDRAmount.TabIndex = 4;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(145, 128);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(53, 16);
		label6.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Amount";
		this.txtMatAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtMatAmount;
		location = new System.Drawing.Point(200, 183);
		textBox7.Location = location;
		this.txtMatAmount.MaxLength = 255;
		this.txtMatAmount.Name = "txtMatAmount";
		System.Windows.Forms.TextBox textBox8 = this.txtMatAmount;
		size = new System.Drawing.Size(319, 22);
		textBox8.Size = size;
		this.txtMatAmount.TabIndex = 6;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label10;
		location = new System.Drawing.Point(96, 186);
		label7.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label8 = this.Label10;
		size = new System.Drawing.Size(102, 16);
		label8.Size = size;
		this.Label10.TabIndex = 18;
		this.Label10.Text = "Maturity Amount";
		this.txtROI.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtROI;
		location = new System.Drawing.Point(200, 211);
		textBox9.Location = location;
		this.txtROI.MaxLength = 20;
		this.txtROI.Name = "txtROI";
		System.Windows.Forms.TextBox textBox10 = this.txtROI;
		size = new System.Drawing.Size(319, 22);
		textBox10.Size = size;
		this.txtROI.TabIndex = 7;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label11;
		location = new System.Drawing.Point(101, 214);
		label9.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label10 = this.Label11;
		size = new System.Drawing.Size(97, 16);
		label10.Size = size;
		this.Label11.TabIndex = 20;
		this.Label11.Text = "Rate of Interest";
		this.txtFDRRecNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtFDRRecNo;
		location = new System.Drawing.Point(200, 72);
		textBox11.Location = location;
		this.txtFDRRecNo.MaxLength = 20;
		this.txtFDRRecNo.Name = "txtFDRRecNo";
		System.Windows.Forms.TextBox textBox12 = this.txtFDRRecNo;
		size = new System.Drawing.Size(319, 22);
		textBox12.Size = size;
		this.txtFDRRecNo.TabIndex = 2;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label12;
		location = new System.Drawing.Point(107, 72);
		label11.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label12 = this.Label12;
		size = new System.Drawing.Size(91, 16);
		label12.Size = size;
		this.Label12.TabIndex = 22;
		this.Label12.Text = "FDR Rec. No.";
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label13;
		location = new System.Drawing.Point(130, 102);
		label13.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label14 = this.Label13;
		size = new System.Drawing.Size(68, 16);
		label14.Size = size;
		this.Label13.TabIndex = 24;
		this.Label13.Text = "FDR Date";
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label16;
		location = new System.Drawing.Point(112, 153);
		label15.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label16 = this.Label16;
		size = new System.Drawing.Size(86, 16);
		label16.Size = size;
		this.Label16.TabIndex = 30;
		this.Label16.Text = "Maturity Date";
		this.txtEarmarked.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtEarmarked;
		location = new System.Drawing.Point(200, 239);
		textBox13.Location = location;
		this.txtEarmarked.MaxLength = 80;
		this.txtEarmarked.Name = "txtEarmarked";
		System.Windows.Forms.TextBox textBox14 = this.txtEarmarked;
		size = new System.Drawing.Size(319, 22);
		textBox14.Size = size;
		this.txtEarmarked.TabIndex = 8;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label17;
		location = new System.Drawing.Point(124, 245);
		label17.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label18 = this.Label17;
		size = new System.Drawing.Size(74, 16);
		label18.Size = size;
		this.Label17.TabIndex = 32;
		this.Label17.Text = "earmarked";
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(306, 521);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 19;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(182, 521);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 18;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.grpVisible.Controls.Add(this.txtNo);
		this.grpVisible.Controls.Add(this.lblType);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(536, 137);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(35, 251);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 71;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtNo;
		location = new System.Drawing.Point(6, 111);
		textBox15.Location = location;
		this.txtNo.MaxLength = 10;
		this.txtNo.Name = "txtNo";
		System.Windows.Forms.TextBox textBox16 = this.txtNo;
		size = new System.Drawing.Size(21, 22);
		textBox16.Size = size;
		this.txtNo.TabIndex = 84;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblType;
		location = new System.Drawing.Point(-3, 89);
		label19.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label20 = this.lblType;
		size = new System.Drawing.Size(41, 13);
		label20.Size = size;
		this.lblType.TabIndex = 74;
		this.lblType.Text = "Vendor";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label1;
		location = new System.Drawing.Point(150, 296);
		label21.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label22 = this.Label1;
		size = new System.Drawing.Size(48, 16);
		label22.Size = size;
		this.Label1.TabIndex = 77;
		this.Label1.Text = "Status ";
		this.txtRemark1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtRemark1;
		location = new System.Drawing.Point(200, 437);
		textBox17.Location = location;
		this.txtRemark1.MaxLength = 25;
		this.txtRemark1.Name = "txtRemark1";
		System.Windows.Forms.TextBox textBox18 = this.txtRemark1;
		size = new System.Drawing.Size(319, 22);
		textBox18.Size = size;
		this.txtRemark1.TabIndex = 15;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label8;
		location = new System.Drawing.Point(142, 440);
		label23.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label24 = this.Label8;
		size = new System.Drawing.Size(56, 16);
		label24.Size = size;
		this.Label8.TabIndex = 83;
		this.Label8.Text = "Remark";
		this.txtRemark2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtRemark2;
		location = new System.Drawing.Point(200, 465);
		textBox19.Location = location;
		this.txtRemark2.MaxLength = 25;
		this.txtRemark2.Name = "txtRemark2";
		System.Windows.Forms.TextBox textBox20 = this.txtRemark2;
		size = new System.Drawing.Size(319, 22);
		textBox20.Size = size;
		this.txtRemark2.TabIndex = 16;
		this.txtRemark3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtRemark3;
		location = new System.Drawing.Point(200, 493);
		textBox21.Location = location;
		this.txtRemark3.MaxLength = 25;
		this.txtRemark3.Name = "txtRemark3";
		System.Windows.Forms.TextBox textBox22 = this.txtRemark3;
		size = new System.Drawing.Size(319, 22);
		textBox22.Size = size;
		this.txtRemark3.TabIndex = 17;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label2;
		location = new System.Drawing.Point(146, 324);
		label25.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label26 = this.Label2;
		size = new System.Drawing.Size(52, 16);
		label26.Size = size;
		this.Label2.TabIndex = 85;
		this.Label2.Text = "Status1";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label6;
		location = new System.Drawing.Point(96, 352);
		label27.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label28 = this.Label6;
		size = new System.Drawing.Size(103, 16);
		label28.Size = size;
		this.Label6.TabIndex = 87;
		this.Label6.Text = "Show Reminder";
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[2] { "Live", "Matured" });
		System.Windows.Forms.ComboBox comboBox = this.cmbStatus;
		location = new System.Drawing.Point(200, 295);
		comboBox.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbStatus;
		size = new System.Drawing.Size(319, 21);
		comboBox2.Size = size;
		this.cmbStatus.TabIndex = 10;
		this.cmbStatus.Text = "Live";
		this.cmbStatus1.FormattingEnabled = true;
		this.cmbStatus1.Items.AddRange(new object[2] { "New", "Old Reinvested" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbStatus1;
		location = new System.Drawing.Point(200, 324);
		comboBox3.Location = location;
		this.cmbStatus1.Name = "cmbStatus1";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbStatus1;
		size = new System.Drawing.Size(319, 21);
		comboBox4.Size = size;
		this.cmbStatus1.TabIndex = 11;
		this.cmbStatus1.Text = "New";
		this.cmbReminder.FormattingEnabled = true;
		this.cmbReminder.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbReminder;
		location = new System.Drawing.Point(200, 351);
		comboBox5.Location = location;
		this.cmbReminder.Name = "cmbReminder";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbReminder;
		size = new System.Drawing.Size(319, 21);
		comboBox6.Size = size;
		this.cmbReminder.TabIndex = 12;
		this.cmbReminder.Text = "Yes";
		this.mtxtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDate;
		location = new System.Drawing.Point(200, 99);
		maskedTextBox.Location = location;
		this.mtxtDate.Mask = "00/00/0000";
		this.mtxtDate.Name = "mtxtDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDate.TabIndex = 3;
		this.mtxtDate.ValidatingType = typeof(System.DateTime);
		this.mtxtMaturityDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtMaturityDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtMaturityDate;
		location = new System.Drawing.Point(200, 153);
		maskedTextBox3.Location = location;
		this.mtxtMaturityDate.Mask = "00/00/0000";
		this.mtxtMaturityDate.Name = "mtxtMaturityDate";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtMaturityDate;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtMaturityDate.TabIndex = 5;
		this.mtxtMaturityDate.ValidatingType = typeof(System.DateTime);
		this.txtBankName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtBankName;
		location = new System.Drawing.Point(200, 267);
		textBox23.Location = location;
		this.txtBankName.MaxLength = 80;
		this.txtBankName.Name = "txtBankName";
		System.Windows.Forms.TextBox textBox24 = this.txtBankName;
		size = new System.Drawing.Size(319, 22);
		textBox24.Size = size;
		this.txtBankName.TabIndex = 9;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label7;
		location = new System.Drawing.Point(120, 270);
		label29.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label30 = this.Label7;
		size = new System.Drawing.Size(79, 16);
		label30.Size = size;
		this.Label7.TabIndex = 94;
		this.Label7.Text = "Bank Name";
		this.txtAccruedInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtAccruedInt;
		location = new System.Drawing.Point(200, 378);
		textBox25.Location = location;
		this.txtAccruedInt.MaxLength = 80;
		this.txtAccruedInt.Name = "txtAccruedInt";
		System.Windows.Forms.TextBox textBox26 = this.txtAccruedInt;
		size = new System.Drawing.Size(319, 22);
		textBox26.Size = size;
		this.txtAccruedInt.TabIndex = 13;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label9;
		location = new System.Drawing.Point(90, 381);
		label31.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label32 = this.Label9;
		size = new System.Drawing.Size(104, 16);
		label32.Size = size;
		this.Label9.TabIndex = 96;
		this.Label9.Text = "Accrued Interest";
		this.txtEarnedInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox27 = this.txtEarnedInt;
		location = new System.Drawing.Point(200, 406);
		textBox27.Location = location;
		this.txtEarnedInt.MaxLength = 80;
		this.txtEarnedInt.Name = "txtEarnedInt";
		System.Windows.Forms.TextBox textBox28 = this.txtEarnedInt;
		size = new System.Drawing.Size(319, 22);
		textBox28.Size = size;
		this.txtEarnedInt.TabIndex = 14;
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label14;
		location = new System.Drawing.Point(96, 409);
		label33.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label34 = this.Label14;
		size = new System.Drawing.Size(98, 16);
		label34.Size = size;
		this.Label14.TabIndex = 98;
		this.Label14.Text = "Earned Interest";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(379, 521);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 99;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(593, 566);
		this.ClientSize = size;
		this.Controls.Add(this.txtEarnedInt);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.txtAccruedInt);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.txtBankName);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.mtxtMaturityDate);
		this.Controls.Add(this.mtxtDate);
		this.Controls.Add(this.cmbReminder);
		this.Controls.Add(this.cmbStatus1);
		this.Controls.Add(this.cmbStatus);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtRemark3);
		this.Controls.Add(this.txtRemark2);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.txtRemark1);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.txtEarmarked);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.txtFDRRecNo);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.txtROI);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.txtMatAmount);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.txtFDRAmount);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtFDRNo);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtSrNo);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmFDRDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Account Detail";
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmFDRDetail_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmFDRDetail_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		if (Operators.CompareString(btnSave.Text.Trim(), "&Save", false) != 0)
		{
			txtNo.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[0].Value);
			txtSrNo.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[1].Value);
			txtFDRNo.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[2].Value);
			txtFDRRecNo.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[3].Value);
			mtxtDate.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[4].Value);
			txtFDRAmount.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[5].Value);
			mtxtMaturityDate.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[6].Value);
			txtMatAmount.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[7].Value);
			txtROI.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[8].Value);
			txtEarmarked.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[9].Value);
			txtBankName.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[10].Value);
			cmbStatus.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[11].Value);
			cmbStatus1.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[12].Value);
			cmbReminder.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[13].Value);
			txtAccruedInt.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[14].Value);
			txtEarnedInt.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[15].Value);
			txtRemark1.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[16].Value);
			txtRemark2.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[17].Value);
			txtRemark3.Text = Conversions.ToString(MyProject.Forms.frmVendor.DataGridView1.CurrentRow.Cells[18].Value);
		}
		else
		{
			txtFDRAmount.Text = "0";
			txtMatAmount.Text = "0";
			txtROI.Text = "0";
			txtAccruedInt.Text = "0";
			txtEarnedInt.Text = "0";
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			txtNo.Enabled = false;
			txtSrNo.Enabled = false;
			txtFDRNo.Enabled = false;
			txtFDRRecNo.Enabled = false;
			mtxtDate.Enabled = false;
			txtFDRAmount.Enabled = false;
			mtxtMaturityDate.Enabled = false;
			txtMatAmount.Enabled = false;
			txtROI.Enabled = false;
			txtEarmarked.Enabled = false;
			txtBankName.Enabled = false;
			cmbStatus.Enabled = false;
			cmbStatus1.Enabled = false;
			cmbReminder.Enabled = false;
			txtAccruedInt.Enabled = false;
			txtEarnedInt.Enabled = false;
			txtRemark1.Enabled = false;
			txtRemark2.Enabled = false;
			txtRemark3.Enabled = false;
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			MyProject.Forms.DeleteDialog.ShowDialog();
		}
		checked
		{
			if (Conversions.ToDouble(MyProject.Forms.DeleteDialog.lblResult.Text) == 1.0)
			{
				if (Operators.CompareString(txtSrNo.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtSrNo.Focus();
					return;
				}
				if (Operators.CompareString(txtFDRNo.Text.Trim(), "", false) == 0)
				{
					Interaction.MsgBox((object)"Cannot be a Blank", (MsgBoxStyle)0, (object)null);
					txtFDRNo.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtFDRAmount.Text) | (Conversion.Val(txtFDRAmount.Text) == 0.0))
				{
					Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtFDRAmount.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtMatAmount.Text) | (Conversion.Val(txtMatAmount.Text) == 0.0))
				{
					Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtMatAmount.Focus();
					return;
				}
				if (!Information.IsDate((object)mtxtDate.Text))
				{
					Interaction.MsgBox((object)"Not a Date Input! Try again.", (MsgBoxStyle)0, (object)null);
					mtxtDate.Focus();
					return;
				}
				if (!Information.IsDate((object)mtxtMaturityDate.Text))
				{
					Interaction.MsgBox((object)"Not a Date Input! Try again.", (MsgBoxStyle)0, (object)null);
					mtxtMaturityDate.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtROI.Text))
				{
					Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtROI.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtAccruedInt.Text))
				{
					Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtAccruedInt.Focus();
					return;
				}
				if (!Versioned.IsNumeric((object)txtEarnedInt.Text))
				{
					Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
					txtEarnedInt.Focus();
					return;
				}
				if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
				{
					int num = MyProject.Forms.frmVendor.DataGridView1.RowCount - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Operators.CompareString(txtSrNo.Text.Trim(), MyProject.Forms.frmVendor.DataGridView1.Rows[num2].Cells[1].Value.ToString().Trim(), false) == 0)
						{
							Interaction.MsgBox((object)"Duplicate FDR SrNo.", (MsgBoxStyle)0, (object)null);
							txtSrNo.Focus();
							return;
						}
						num2++;
					}
					CommaConvert();
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
					string cmdText = "Insert Into fixedDeposit (fdrsrno, fdrNo, recNo, face_date, fdr_amount, mature_date, mature_amount, ROI, earmarked, bankName, fdr_status, fdr_status1, fdr_showreminder, accrued_int, earned_int, Remark1, Remark2, Remark3) values ('" + txtSrNo.Text + " ','" + txtFDRNo.Text + "','" + txtFDRRecNo.Text + "','" + mtxtDate.Text + "','" + txtFDRAmount.Text + "','" + mtxtMaturityDate.Text + "','" + txtMatAmount.Text + "','" + txtROI.Text + "','" + txtEarmarked.Text + "','" + txtBankName.Text + "','" + cmbStatus.Text + "','" + cmbStatus1.Text + "','" + cmbReminder.Text + "','" + txtAccruedInt.Text + "','" + txtEarnedInt.Text + "','" + txtRemark1.Text + "','" + txtRemark2.Text + "','" + txtRemark3.Text + "')";
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
					oleDbConnection.Open();
					oleDbCommand.ExecuteNonQuery();
					oleDbConnection.Close();
				}
				if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
				{
					int num5 = MyProject.Forms.frmVendor.DataGridView1.RowCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Operators.CompareString(txtSrNo.Text.Trim(), MyProject.Forms.frmVendor.DataGridView1.Rows[num6].Cells[1].Value.ToString().Trim(), false) == 0 && Operators.CompareString(txtNo.Text, MyProject.Forms.frmVendor.DataGridView1.Rows[num6].Cells[0].Value.ToString().Trim(), false) != 0)
						{
							Interaction.MsgBox((object)"Duplicate Fixed Deposit SrNo", (MsgBoxStyle)0, (object)null);
							txtSrNo.Focus();
							return;
						}
						num6++;
					}
					CommaConvert();
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
					string cmdText2 = "update fixedDeposit set fdrsrno = '" + txtSrNo.Text + " ', fdrNo = '" + txtFDRNo.Text + " ', recNo = '" + txtFDRRecNo.Text + " ', face_date = '" + mtxtDate.Text + " ', fdr_amount = '" + txtFDRAmount.Text + " ', mature_date = '" + mtxtMaturityDate.Text + " ', mature_amount = '" + txtMatAmount.Text + " ', ROI = '" + txtROI.Text + " ', earmarked = '" + txtEarmarked.Text + " ', bankName = '" + txtBankName.Text + " ', fdr_status = '" + cmbStatus.Text + " ', fdr_status1 = '" + cmbStatus1.Text + " ', fdr_showreminder = '" + cmbReminder.Text + " ', accrued_int = '" + txtAccruedInt.Text + " ', earned_int = '" + txtEarnedInt.Text + " ', Remark1 = '" + txtRemark1.Text + " ', Remark2 = '" + txtRemark2.Text + " ', Remark3 = '" + txtRemark3.Text + " ' where ID =" + Conversions.ToString(Conversion.Val(txtNo.Text.Trim())) + "";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
					oleDbConnection2.Open();
					oleDbCommand2.ExecuteNonQuery();
					oleDbConnection2.Close();
				}
				if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocOtherMaster);
					string cmdText3 = "Delete From fixedDeposit where ID =" + Conversions.ToString(Conversion.Val(txtNo.Text.Trim())) + "";
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText3, oleDbConnection3);
					oleDbConnection3.Open();
					oleDbCommand3.ExecuteNonQuery();
					oleDbConnection3.Close();
				}
			}
			Close();
		}
	}

	public DataSet CommaConvert()
	{
		txtSrNo.Text = txtSrNo.Text.ToString().Replace("'", "''");
		txtFDRNo.Text = txtFDRNo.Text.ToString().Replace("'", "''");
		txtFDRAmount.Text = txtFDRAmount.Text.ToString().Replace("'", "''");
		txtMatAmount.Text = txtMatAmount.Text.ToString().Replace("'", "''");
		txtEarmarked.Text = txtEarmarked.Text.ToString().Replace("'", "''");
		txtROI.Text = txtROI.Text.ToString().Replace("'", "''");
		txtFDRRecNo.Text = txtFDRRecNo.Text.ToString().Replace("'", "''");
		txtRemark1.Text = txtRemark1.Text.ToString().Replace("'", "''");
		txtRemark2.Text = txtRemark2.Text.ToString().Replace("'", "''");
		txtRemark3.Text = txtRemark3.Text.ToString().Replace("'", "''");
		DataSet result = default(DataSet);
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void mtxtDate_GotFocus(object sender, EventArgs e)
	{
		mtxtDate.Select(0, 0);
	}

	private void mtxtMaturityDate_FontChanged(object sender, EventArgs e)
	{
		mtxtMaturityDate.Select(0, 0);
	}

	private void txtSrNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFDRNo.Focus();
		}
	}

	private void txtFDRNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFDRRecNo.Focus();
		}
	}

	private void txtFDRRecNo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDate.Focus();
		}
	}

	private void mtxtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtFDRAmount.Focus();
		}
	}

	private void txtFDRAmount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtMaturityDate.Focus();
		}
	}

	private void mtxtMaturityDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtMatAmount.Focus();
		}
	}

	private void txtMatAmount_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtROI.Focus();
		}
	}

	private void txtROI_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtEarmarked.Focus();
		}
	}

	private void txtEarmarked_KeyDown(object sender, KeyEventArgs e)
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
			cmbStatus.Focus();
		}
	}

	private void cmbStatus_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbStatus1.Focus();
		}
	}

	private void cmbStatus1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbReminder.Focus();
		}
	}

	private void cmbReminder_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtAccruedInt.Focus();
		}
	}

	private void txtAccruedInt_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtEarnedInt.Focus();
		}
	}

	private void txtEarnedInt_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemark1.Focus();
		}
	}

	private void txtRemark1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemark2.Focus();
		}
	}

	private void txtRemark2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemark3.Focus();
		}
	}

	private void txtRemark3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
