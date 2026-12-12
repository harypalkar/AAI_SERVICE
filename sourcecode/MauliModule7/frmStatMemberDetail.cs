using System;
using System.Collections.Generic;
using System.ComponentModel;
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
public class frmStatMemberDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtElectionName3")]
	private TextBox _txtElectionName3;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtElectionName2")]
	private TextBox _txtElectionName2;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("txtElectionName1")]
	private TextBox _txtElectionName1;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("mtxtDOB")]
	private MaskedTextBox _mtxtDOB;

	[AccessedThroughProperty("txtGender")]
	private TextBox _txtGender;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("cmbActive")]
	private ComboBox _cmbActive;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("txtElectionName")]
	private TextBox _txtElectionName;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("cmbMemberType")]
	private ComboBox _cmbMemberType;

	[AccessedThroughProperty("txtConstCost")]
	private TextBox _txtConstCost;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtSFCont")]
	private TextBox _txtSFCont;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtCostofFlat")]
	private TextBox _txtCostofFlat;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("txtRAdd")]
	private TextBox _txtRAdd;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtPAdd")]
	private TextBox _txtPAdd;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("txtFlatNo")]
	private TextBox _txtFlatNo;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtName3")]
	private TextBox _txtName3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtName2")]
	private TextBox _txtName2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtName1")]
	private TextBox _txtName1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("txtMemId")]
	private TextBox _txtMemId;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	internal virtual TextBox txtElectionName3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtElectionName3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtElectionName3 = value;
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

	internal virtual TextBox txtElectionName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtElectionName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtElectionName2 = value;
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

	internal virtual TextBox txtElectionName1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtElectionName1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtElectionName1 = value;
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

	internal virtual MaskedTextBox mtxtDOB
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDOB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtDOB = value;
		}
	}

	internal virtual TextBox txtGender
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGender = value;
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

	internal virtual ComboBox cmbActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbActive = value;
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

	internal virtual MaskedTextBox mtxtDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mtxtDateFrom = value;
		}
	}

	internal virtual TextBox txtElectionName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtElectionName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtElectionName = value;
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

	internal virtual ComboBox cmbMemberType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemberType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMemberType = value;
		}
	}

	internal virtual TextBox txtConstCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtConstCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtConstCost = value;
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

	internal virtual TextBox txtSFCont
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSFCont;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSFCont = value;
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

	internal virtual TextBox txtCostofFlat
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCostofFlat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCostofFlat = value;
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

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDelete_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual TextBox txtRAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRAdd = value;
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

	internal virtual TextBox txtPAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPAdd = value;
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
			_txtFlatNo = value;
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

	internal virtual TextBox txtName3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName3 = value;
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

	internal virtual TextBox txtName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName2 = value;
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

	internal virtual TextBox txtName1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName1 = value;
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

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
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
			_txtMemId = value;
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

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_Button3 != null)
			{
				_Button3.Click -= value2;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.Click += value2;
			}
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button4_Click;
			if (_Button4 != null)
			{
				_Button4.Click -= value2;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmStatMemberDetail()
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatMemberDetail));
		this.txtElectionName3 = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtElectionName2 = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.txtElectionName1 = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.mtxtDOB = new System.Windows.Forms.MaskedTextBox();
		this.txtGender = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.cmbActive = new System.Windows.Forms.ComboBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.txtElectionName = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.cmbMemberType = new System.Windows.Forms.ComboBox();
		this.txtConstCost = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtSFCont = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtCostofFlat = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.txtRAdd = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtPAdd = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.lblId = new System.Windows.Forms.Label();
		this.txtFlatNo = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtName3 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtName2 = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtName1 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtMemId = new System.Windows.Forms.TextBox();
		this.btnSave = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.txtElectionName3.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtElectionName3;
		System.Drawing.Point location = new System.Drawing.Point(222, 246);
		textBox.Location = location;
		System.Windows.Forms.TextBox textBox2 = this.txtElectionName3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		textBox2.Margin = margin;
		this.txtElectionName3.MaxLength = 255;
		this.txtElectionName3.Name = "txtElectionName3";
		System.Windows.Forms.TextBox textBox3 = this.txtElectionName3;
		System.Drawing.Size size = new System.Drawing.Size(303, 23);
		textBox3.Size = size;
		this.txtElectionName3.TabIndex = 8;
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label20;
		location = new System.Drawing.Point(81, 249);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.Label20;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label2.Margin = margin;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label3 = this.Label20;
		size = new System.Drawing.Size(142, 16);
		label3.Size = size;
		this.Label20.TabIndex = 114;
		this.Label20.Text = "Election List Name 4";
		this.txtElectionName2.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox4 = this.txtElectionName2;
		location = new System.Drawing.Point(222, 220);
		textBox4.Location = location;
		System.Windows.Forms.TextBox textBox5 = this.txtElectionName2;
		margin = new System.Windows.Forms.Padding(4);
		textBox5.Margin = margin;
		this.txtElectionName2.MaxLength = 255;
		this.txtElectionName2.Name = "txtElectionName2";
		System.Windows.Forms.TextBox textBox6 = this.txtElectionName2;
		size = new System.Drawing.Size(303, 23);
		textBox6.Size = size;
		this.txtElectionName2.TabIndex = 7;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label4 = this.Label19;
		location = new System.Drawing.Point(81, 223);
		label4.Location = location;
		System.Windows.Forms.Label label5 = this.Label19;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label5.Margin = margin;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label6 = this.Label19;
		size = new System.Drawing.Size(142, 16);
		label6.Size = size;
		this.Label19.TabIndex = 112;
		this.Label19.Text = "Election List Name 3";
		this.txtElectionName1.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtElectionName1;
		location = new System.Drawing.Point(223, 194);
		textBox7.Location = location;
		System.Windows.Forms.TextBox textBox8 = this.txtElectionName1;
		margin = new System.Windows.Forms.Padding(4);
		textBox8.Margin = margin;
		this.txtElectionName1.MaxLength = 255;
		this.txtElectionName1.Name = "txtElectionName1";
		System.Windows.Forms.TextBox textBox9 = this.txtElectionName1;
		size = new System.Drawing.Size(303, 23);
		textBox9.Size = size;
		this.txtElectionName1.TabIndex = 6;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label18;
		location = new System.Drawing.Point(82, 197);
		label7.Location = location;
		System.Windows.Forms.Label label8 = this.Label18;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label8.Margin = margin;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label9 = this.Label18;
		size = new System.Drawing.Size(142, 16);
		label9.Size = size;
		this.Label18.TabIndex = 110;
		this.Label18.Text = "Election List Name 2";
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label10 = this.Label17;
		location = new System.Drawing.Point(350, 429);
		label10.Location = location;
		System.Windows.Forms.Label label11 = this.Label17;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label11.Margin = margin;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label12 = this.Label17;
		size = new System.Drawing.Size(92, 16);
		label12.Size = size;
		this.Label17.TabIndex = 108;
		this.Label17.Text = "Date of Birth";
		this.mtxtDOB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDOB.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDOB;
		location = new System.Drawing.Point(449, 426);
		maskedTextBox.Location = location;
		this.mtxtDOB.Mask = "00/00/0000";
		this.mtxtDOB.Name = "mtxtDOB";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDOB;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDOB.TabIndex = 17;
		this.mtxtDOB.ValidatingType = typeof(System.DateTime);
		this.txtGender.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox10 = this.txtGender;
		location = new System.Drawing.Point(223, 278);
		textBox10.Location = location;
		System.Windows.Forms.TextBox textBox11 = this.txtGender;
		margin = new System.Windows.Forms.Padding(4);
		textBox11.Margin = margin;
		this.txtGender.MaxLength = 10;
		this.txtGender.Name = "txtGender";
		System.Windows.Forms.TextBox textBox12 = this.txtGender;
		size = new System.Drawing.Size(303, 23);
		textBox12.Size = size;
		this.txtGender.TabIndex = 9;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label16;
		location = new System.Drawing.Point(82, 284);
		label13.Location = location;
		System.Windows.Forms.Label label14 = this.Label16;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label14.Margin = margin;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label15 = this.Label16;
		size = new System.Drawing.Size(54, 16);
		label15.Size = size;
		this.Label16.TabIndex = 107;
		this.Label16.Text = "Gender";
		this.cmbActive.FormattingEnabled = true;
		this.cmbActive.Items.AddRange(new object[2] { "Active", "InActive" });
		System.Windows.Forms.ComboBox comboBox = this.cmbActive;
		location = new System.Drawing.Point(300, 453);
		comboBox.Location = location;
		this.cmbActive.Name = "cmbActive";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbActive;
		size = new System.Drawing.Size(226, 21);
		comboBox2.Size = size;
		this.cmbActive.TabIndex = 18;
		this.cmbActive.Text = "Active";
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label16 = this.Label15;
		location = new System.Drawing.Point(82, 462);
		label16.Location = location;
		System.Windows.Forms.Label label17 = this.Label15;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label17.Margin = margin;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label18 = this.Label15;
		size = new System.Drawing.Size(97, 16);
		label18.Size = size;
		this.Label15.TabIndex = 106;
		this.Label15.Text = "Member Type";
		this.Label14.AutoSize = true;
		this.Label14.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label14;
		location = new System.Drawing.Point(82, 429);
		label19.Location = location;
		System.Windows.Forms.Label label20 = this.Label14;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label20.Margin = margin;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label21 = this.Label14;
		size = new System.Drawing.Size(126, 16);
		label21.Size = size;
		this.Label14.TabIndex = 105;
		this.Label14.Text = "Date of Admission";
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateFrom;
		location = new System.Drawing.Point(223, 426);
		maskedTextBox3.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateFrom.TabIndex = 16;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.txtElectionName.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtElectionName;
		location = new System.Drawing.Point(223, 168);
		textBox13.Location = location;
		System.Windows.Forms.TextBox textBox14 = this.txtElectionName;
		margin = new System.Windows.Forms.Padding(4);
		textBox14.Margin = margin;
		this.txtElectionName.MaxLength = 255;
		this.txtElectionName.Name = "txtElectionName";
		System.Windows.Forms.TextBox textBox15 = this.txtElectionName;
		size = new System.Drawing.Size(303, 23);
		textBox15.Size = size;
		this.txtElectionName.TabIndex = 5;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label22 = this.Label13;
		location = new System.Drawing.Point(82, 171);
		label22.Location = location;
		System.Windows.Forms.Label label23 = this.Label13;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label23.Margin = margin;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label24 = this.Label13;
		size = new System.Drawing.Size(142, 16);
		label24.Size = size;
		this.Label13.TabIndex = 104;
		this.Label13.Text = "Election List Name 1";
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label11;
		location = new System.Drawing.Point(82, 485);
		label25.Location = location;
		System.Windows.Forms.Label label26 = this.Label11;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label26.Margin = margin;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label27 = this.Label11;
		size = new System.Drawing.Size(182, 16);
		label27.Size = size;
		this.Label11.TabIndex = 103;
		this.Label11.Text = "Add Member in all Register";
		this.cmbMemberType.FormattingEnabled = true;
		this.cmbMemberType.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbMemberType;
		location = new System.Drawing.Point(300, 482);
		comboBox3.Location = location;
		this.cmbMemberType.Name = "cmbMemberType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbMemberType;
		size = new System.Drawing.Size(226, 21);
		comboBox4.Size = size;
		this.cmbMemberType.TabIndex = 19;
		this.cmbMemberType.Text = "Yes";
		this.txtConstCost.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox16 = this.txtConstCost;
		location = new System.Drawing.Point(223, 396);
		textBox16.Location = location;
		System.Windows.Forms.TextBox textBox17 = this.txtConstCost;
		margin = new System.Windows.Forms.Padding(4);
		textBox17.Margin = margin;
		this.txtConstCost.MaxLength = 25;
		this.txtConstCost.Name = "txtConstCost";
		System.Windows.Forms.TextBox textBox18 = this.txtConstCost;
		size = new System.Drawing.Size(76, 23);
		textBox18.Size = size;
		this.txtConstCost.TabIndex = 14;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label28 = this.Label6;
		location = new System.Drawing.Point(82, 402);
		label28.Location = location;
		System.Windows.Forms.Label label29 = this.Label6;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label29.Margin = margin;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label30 = this.Label6;
		size = new System.Drawing.Size(86, 16);
		label30.Size = size;
		this.Label6.TabIndex = 102;
		this.Label6.Text = "Const. Cost";
		this.txtSFCont.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtSFCont;
		location = new System.Drawing.Point(451, 396);
		textBox19.Location = location;
		System.Windows.Forms.TextBox textBox20 = this.txtSFCont;
		margin = new System.Windows.Forms.Padding(4);
		textBox20.Margin = margin;
		this.txtSFCont.MaxLength = 25;
		this.txtSFCont.Name = "txtSFCont";
		System.Windows.Forms.TextBox textBox21 = this.txtSFCont;
		size = new System.Drawing.Size(74, 23);
		textBox21.Size = size;
		this.txtSFCont.TabIndex = 15;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label10;
		location = new System.Drawing.Point(329, 399);
		label31.Location = location;
		System.Windows.Forms.Label label32 = this.Label10;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label32.Margin = margin;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label33 = this.Label10;
		size = new System.Drawing.Size(113, 16);
		label33.Size = size;
		this.Label10.TabIndex = 101;
		this.Label10.Text = "Sink Fund Cont.";
		this.txtCostofFlat.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox22 = this.txtCostofFlat;
		location = new System.Drawing.Point(451, 367);
		textBox22.Location = location;
		System.Windows.Forms.TextBox textBox23 = this.txtCostofFlat;
		margin = new System.Windows.Forms.Padding(4);
		textBox23.Margin = margin;
		this.txtCostofFlat.MaxLength = 25;
		this.txtCostofFlat.Name = "txtCostofFlat";
		System.Windows.Forms.TextBox textBox24 = this.txtCostofFlat;
		size = new System.Drawing.Size(74, 23);
		textBox24.Size = size;
		this.txtCostofFlat.TabIndex = 13;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label34 = this.Label12;
		location = new System.Drawing.Point(350, 370);
		label34.Location = location;
		System.Windows.Forms.Label label35 = this.Label12;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label35.Margin = margin;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label36 = this.Label12;
		size = new System.Drawing.Size(88, 16);
		label36.Size = size;
		this.Label12.TabIndex = 100;
		this.Label12.Text = "Cost Of Flat";
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(203, 508);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(4);
		button2.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button3 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button3.Size = size;
		this.btnUpdate.TabIndex = 20;
		this.btnUpdate.Text = "Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button4 = this.btnDelete;
		location = new System.Drawing.Point(203, 508);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(4);
		button5.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnDelete.TabIndex = 21;
		this.btnDelete.Text = "Delete";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.txtRAdd.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtRAdd;
		location = new System.Drawing.Point(223, 308);
		textBox25.Location = location;
		System.Windows.Forms.TextBox textBox26 = this.txtRAdd;
		margin = new System.Windows.Forms.Padding(4);
		textBox26.Margin = margin;
		this.txtRAdd.MaxLength = 255;
		this.txtRAdd.Name = "txtRAdd";
		System.Windows.Forms.TextBox textBox27 = this.txtRAdd;
		size = new System.Drawing.Size(303, 23);
		textBox27.Size = size;
		this.txtRAdd.TabIndex = 10;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label9;
		location = new System.Drawing.Point(82, 344);
		label37.Location = location;
		System.Windows.Forms.Label label38 = this.Label9;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label38.Margin = margin;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label39 = this.Label9;
		size = new System.Drawing.Size(91, 16);
		label39.Size = size;
		this.Label9.TabIndex = 99;
		this.Label9.Text = "Resi Address";
		this.txtPAdd.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox28 = this.txtPAdd;
		location = new System.Drawing.Point(223, 338);
		textBox28.Location = location;
		System.Windows.Forms.TextBox textBox29 = this.txtPAdd;
		margin = new System.Windows.Forms.Padding(4);
		textBox29.Margin = margin;
		this.txtPAdd.MaxLength = 255;
		this.txtPAdd.Name = "txtPAdd";
		System.Windows.Forms.TextBox textBox30 = this.txtPAdd;
		size = new System.Drawing.Size(303, 23);
		textBox30.Size = size;
		this.txtPAdd.TabIndex = 11;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label40 = this.Label8;
		location = new System.Drawing.Point(82, 311);
		label40.Location = location;
		System.Windows.Forms.Label label41 = this.Label8;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label41.Margin = margin;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label42 = this.Label8;
		size = new System.Drawing.Size(108, 16);
		label42.Size = size;
		this.Label8.TabIndex = 98;
		this.Label8.Text = "Permanent Add";
		this.lblId.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblId;
		location = new System.Drawing.Point(67, 522);
		label43.Location = location;
		System.Windows.Forms.Label label44 = this.lblId;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label44.Margin = margin;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label45 = this.lblId;
		size = new System.Drawing.Size(39, 13);
		label45.Size = size;
		this.lblId.TabIndex = 97;
		this.lblId.Text = "Label8";
		this.lblId.Visible = false;
		this.txtFlatNo.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.txtFlatNo;
		location = new System.Drawing.Point(223, 368);
		textBox31.Location = location;
		System.Windows.Forms.TextBox textBox32 = this.txtFlatNo;
		margin = new System.Windows.Forms.Padding(4);
		textBox32.Margin = margin;
		this.txtFlatNo.MaxLength = 25;
		this.txtFlatNo.Name = "txtFlatNo";
		System.Windows.Forms.TextBox textBox33 = this.txtFlatNo;
		size = new System.Drawing.Size(76, 23);
		textBox33.Size = size;
		this.txtFlatNo.TabIndex = 12;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label46 = this.Label7;
		location = new System.Drawing.Point(82, 374);
		label46.Location = location;
		System.Windows.Forms.Label label47 = this.Label7;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label47.Margin = margin;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label48 = this.Label7;
		size = new System.Drawing.Size(55, 16);
		label48.Size = size;
		this.Label7.TabIndex = 96;
		this.Label7.Text = "Flat No";
		this.txtName3.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox34 = this.txtName3;
		location = new System.Drawing.Point(223, 131);
		textBox34.Location = location;
		System.Windows.Forms.TextBox textBox35 = this.txtName3;
		margin = new System.Windows.Forms.Padding(4);
		textBox35.Margin = margin;
		this.txtName3.MaxLength = 255;
		this.txtName3.Name = "txtName3";
		System.Windows.Forms.TextBox textBox36 = this.txtName3;
		size = new System.Drawing.Size(303, 23);
		textBox36.Size = size;
		this.txtName3.TabIndex = 4;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label5;
		location = new System.Drawing.Point(82, 134);
		label49.Location = location;
		System.Windows.Forms.Label label50 = this.Label5;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label50.Margin = margin;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label51 = this.Label5;
		size = new System.Drawing.Size(57, 16);
		label51.Size = size;
		this.Label5.TabIndex = 95;
		this.Label5.Text = "Name 4";
		this.txtName2.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox37 = this.txtName2;
		location = new System.Drawing.Point(223, 106);
		textBox37.Location = location;
		System.Windows.Forms.TextBox textBox38 = this.txtName2;
		margin = new System.Windows.Forms.Padding(4);
		textBox38.Margin = margin;
		this.txtName2.MaxLength = 255;
		this.txtName2.Name = "txtName2";
		System.Windows.Forms.TextBox textBox39 = this.txtName2;
		size = new System.Drawing.Size(303, 23);
		textBox39.Size = size;
		this.txtName2.TabIndex = 3;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label52 = this.Label4;
		location = new System.Drawing.Point(81, 109);
		label52.Location = location;
		System.Windows.Forms.Label label53 = this.Label4;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label53.Margin = margin;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label54 = this.Label4;
		size = new System.Drawing.Size(57, 16);
		label54.Size = size;
		this.Label4.TabIndex = 94;
		this.Label4.Text = "Name 3";
		this.txtName1.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox40 = this.txtName1;
		location = new System.Drawing.Point(223, 80);
		textBox40.Location = location;
		System.Windows.Forms.TextBox textBox41 = this.txtName1;
		margin = new System.Windows.Forms.Padding(4);
		textBox41.Margin = margin;
		this.txtName1.MaxLength = 255;
		this.txtName1.Name = "txtName1";
		System.Windows.Forms.TextBox textBox42 = this.txtName1;
		size = new System.Drawing.Size(303, 23);
		textBox42.Size = size;
		this.txtName1.TabIndex = 2;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label3;
		location = new System.Drawing.Point(81, 83);
		label55.Location = location;
		System.Windows.Forms.Label label56 = this.Label3;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label56.Margin = margin;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label57 = this.Label3;
		size = new System.Drawing.Size(57, 16);
		label57.Size = size;
		this.Label3.TabIndex = 93;
		this.Label3.Text = "Name 2";
		this.txtName.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox43 = this.txtName;
		location = new System.Drawing.Point(223, 55);
		textBox43.Location = location;
		System.Windows.Forms.TextBox textBox44 = this.txtName;
		margin = new System.Windows.Forms.Padding(4);
		textBox44.Margin = margin;
		this.txtName.MaxLength = 255;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox45 = this.txtName;
		size = new System.Drawing.Size(303, 23);
		textBox45.Size = size;
		this.txtName.TabIndex = 1;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label58 = this.Label2;
		location = new System.Drawing.Point(82, 58);
		label58.Location = location;
		System.Windows.Forms.Label label59 = this.Label2;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label59.Margin = margin;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label60 = this.Label2;
		size = new System.Drawing.Size(57, 16);
		label60.Size = size;
		this.Label2.TabIndex = 92;
		this.Label2.Text = "Name 1";
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(310, 508);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(4);
		button8.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button9 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button9.Size = size;
		this.btnCancel.TabIndex = 23;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.txtMemId.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox46 = this.txtMemId;
		location = new System.Drawing.Point(223, 25);
		textBox46.Location = location;
		System.Windows.Forms.TextBox textBox47 = this.txtMemId;
		margin = new System.Windows.Forms.Padding(4);
		textBox47.Margin = margin;
		this.txtMemId.Name = "txtMemId";
		System.Windows.Forms.TextBox textBox48 = this.txtMemId;
		size = new System.Drawing.Size(303, 23);
		textBox48.Size = size;
		this.txtMemId.TabIndex = 0;
		System.Windows.Forms.Button button10 = this.btnSave;
		location = new System.Drawing.Point(203, 508);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btnSave;
		margin = new System.Windows.Forms.Padding(4);
		button11.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button12.Size = size;
		this.btnSave.TabIndex = 22;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label1;
		location = new System.Drawing.Point(82, 28);
		label61.Location = location;
		System.Windows.Forms.Label label62 = this.Label1;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label62.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label63 = this.Label1;
		size = new System.Drawing.Size(107, 16);
		label63.Size = size;
		this.Label1.TabIndex = 91;
		this.Label1.Text = "Mem Regn. No.";
		System.Windows.Forms.Button button13 = this.Button1;
		location = new System.Drawing.Point(4, 168);
		button13.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button14 = this.Button1;
		size = new System.Drawing.Size(76, 23);
		button14.Size = size;
		this.Button1.TabIndex = 115;
		this.Button1.Text = "Copy Name1";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.Button2;
		location = new System.Drawing.Point(4, 194);
		button15.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button16 = this.Button2;
		size = new System.Drawing.Size(76, 23);
		button16.Size = size;
		this.Button2.TabIndex = 116;
		this.Button2.Text = "Copy Name2";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.Button3;
		location = new System.Drawing.Point(4, 220);
		button17.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button18 = this.Button3;
		size = new System.Drawing.Size(76, 23);
		button18.Size = size;
		this.Button3.TabIndex = 117;
		this.Button3.Text = "Copy Name3";
		this.Button3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.Button4;
		location = new System.Drawing.Point(4, 246);
		button19.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button20 = this.Button4;
		size = new System.Drawing.Size(76, 23);
		button20.Size = size;
		this.Button4.TabIndex = 118;
		this.Button4.Text = "Copy Name4";
		this.Button4.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.Button4);
		this.Controls.Add(this.Button3);
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.txtElectionName3);
		this.Controls.Add(this.Label20);
		this.Controls.Add(this.txtElectionName2);
		this.Controls.Add(this.Label19);
		this.Controls.Add(this.txtElectionName1);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.mtxtDOB);
		this.Controls.Add(this.txtGender);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.cmbActive);
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.mtxtDateFrom);
		this.Controls.Add(this.txtElectionName);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.cmbMemberType);
		this.Controls.Add(this.txtConstCost);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtSFCont);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.txtCostofFlat);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.btnDelete);
		this.Controls.Add(this.txtRAdd);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.txtPAdd);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.lblId);
		this.Controls.Add(this.txtFlatNo);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.txtName3);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtName2);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtName1);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.txtName);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.txtMemId);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatMemberDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatMemberDetail";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (Operators.CompareString(txtMemId.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Member Id Cannot not Blank", (MsgBoxStyle)0, (object)null);
			txtMemId.Focus();
			return;
		}
		if (Operators.CompareString(txtName.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Member Name Cannot not Blank", (MsgBoxStyle)0, (object)null);
			txtName.Focus();
			return;
		}
		txtMemId.Text = txtMemId.Text.ToString().Replace("'", "''");
		txtName.Text = txtName.Text.ToString().Replace("'", "''");
		txtName1.Text = txtName1.Text.ToString().Replace("'", "''");
		txtName2.Text = txtName2.Text.ToString().Replace("'", "''");
		txtName3.Text = txtName3.Text.ToString().Replace("'", "''");
		txtElectionName.Text = txtElectionName.Text.ToString().Replace("'", "''");
		txtElectionName1.Text = txtElectionName1.Text.ToString().Replace("'", "''");
		txtElectionName2.Text = txtElectionName2.Text.ToString().Replace("'", "''");
		txtElectionName3.Text = txtElectionName3.Text.ToString().Replace("'", "''");
		txtRAdd.Text = txtRAdd.Text.ToString().Replace("'", "''");
		txtPAdd.Text = txtPAdd.Text.ToString().Replace("'", "''");
		txtFlatNo.Text = txtFlatNo.Text.ToString().Replace("'", "''");
		txtCostofFlat.Text = txtCostofFlat.Text.ToString().Replace("'", "''");
		txtConstCost.Text = txtConstCost.Text.ToString().Replace("'", "''");
		txtSFCont.Text = txtSFCont.Text.ToString().Replace("'", "''");
		txtGender.Text = txtGender.Text.ToString().Replace("'", "''");
		string text = "Y";
		text = ((Operators.CompareString(cmbActive.Text, "Active", false) != 0) ? "N" : "Y");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		oleDbConnection.Open();
		checked
		{
			int num2 = MyProject.Forms.frmStatMemberList.DataGridView1.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Strings.InStr(Strings.Trim(txtMemId.Text), MyProject.Forms.frmStatMemberList.DataGridView1.Rows[num3].Cells[1].Value.ToString(), (CompareMethod)0) == 1)
				{
					num++;
				}
				num3++;
			}
			if (num >= 1)
			{
				Interaction.MsgBox((object)"Duplicate Member Registration No.", (MsgBoxStyle)0, (object)null);
			}
			string cmdText = (Information.IsDate((object)mtxtDateFrom.Text) ? ((!Information.IsDate((object)mtxtDOB.Text)) ? ("Insert Into Member (MemID, MemRegn, MemName, MemName1, MemName2, MemName3, Raddress, Paddress, FlatNo, CostofFlat, Constcost, SFCont, DOA, IsTransfer, IsActive, MemElecName, Gender, DOB, MemElecName1, MemElecName2, MemElecName3) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "','" + txtMemId.Text.Trim() + "','" + txtName.Text.Trim() + "','" + txtName1.Text.Trim() + "','" + txtName2.Text.Trim() + "','" + txtName3.Text.Trim() + "','" + txtRAdd.Text.Trim() + "','" + txtPAdd.Text.Trim() + "','" + txtFlatNo.Text.Trim() + "','" + txtCostofFlat.Text.Trim() + "','" + txtConstCost.Text.Trim() + "','" + txtSFCont.Text.Trim() + "','" + mtxtDateFrom.Text + "','N','" + text + "','" + txtElectionName.Text.Trim() + "','" + txtGender.Text.Trim() + "',NULL,'" + txtElectionName1.Text.Trim() + "','" + txtElectionName2.Text.Trim() + "','" + txtElectionName3.Text.Trim() + "')") : ("Insert Into Member (MemID, MemRegn, MemName, MemName1, MemName2, MemName3, Raddress, Paddress, FlatNo, CostofFlat, Constcost, SFCont, DOA, IsTransfer, IsActive, MemElecName, Gender, DOB, MemElecName1, MemElecName2, MemElecName3) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "','" + txtMemId.Text.Trim() + "','" + txtName.Text.Trim() + "','" + txtName1.Text.Trim() + "','" + txtName2.Text.Trim() + "','" + txtName3.Text.Trim() + "','" + txtRAdd.Text.Trim() + "','" + txtPAdd.Text.Trim() + "','" + txtFlatNo.Text.Trim() + "','" + txtCostofFlat.Text.Trim() + "','" + txtConstCost.Text.Trim() + "','" + txtSFCont.Text.Trim() + "','" + mtxtDateFrom.Text + "','N','" + text + "','" + txtElectionName.Text.Trim() + "','" + txtGender.Text.Trim() + "','" + mtxtDOB.Text + "','" + txtElectionName1.Text.Trim() + "','" + txtElectionName2.Text.Trim() + "','" + txtElectionName3.Text.Trim() + "')")) : ((!Information.IsDate((object)mtxtDOB.Text)) ? ("Insert Into Member (MemID, MemRegn, MemName, MemName1, MemName2, MemName3, Raddress, Paddress, FlatNo, CostofFlat, Constcost, SFCont, DOA, IsTransfer, IsActive, MemElecName, Gender, DOB, MemElecName1, MemElecName2, MemElecName3) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "','" + txtMemId.Text.Trim() + "','" + txtName.Text.Trim() + "','" + txtName1.Text.Trim() + "','" + txtName2.Text.Trim() + "','" + txtName3.Text.Trim() + "','" + txtRAdd.Text.Trim() + "','" + txtPAdd.Text.Trim() + "','" + txtFlatNo.Text.Trim() + "','" + txtCostofFlat.Text.Trim() + "','" + txtConstCost.Text.Trim() + "','" + txtSFCont.Text.Trim() + "',NULL,'N','" + text + "','" + txtElectionName.Text.Trim() + "','" + txtGender.Text.Trim() + "',NULL,'" + txtElectionName1.Text.Trim() + "','" + txtElectionName2.Text.Trim() + "','" + txtElectionName3.Text.Trim() + "')") : ("Insert Into Member (MemID, MemRegn, MemName, MemName1, MemName2, MemName3, Raddress, Paddress, FlatNo, CostofFlat, Constcost, SFCont, DOA, IsTransfer, IsActive, MemElecName, Gender, DOB, MemElecName1, MemElecName2, MemElecName3) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "','" + txtMemId.Text.Trim() + "','" + txtName.Text.Trim() + "','" + txtName1.Text.Trim() + "','" + txtName2.Text.Trim() + "','" + txtName3.Text.Trim() + "','" + txtRAdd.Text.Trim() + "','" + txtPAdd.Text.Trim() + "','" + txtFlatNo.Text.Trim() + "','" + txtCostofFlat.Text.Trim() + "','" + txtConstCost.Text.Trim() + "','" + txtSFCont.Text.Trim() + "',NULL,'N','" + text + "','" + txtElectionName.Text.Trim() + "','" + txtGender.Text.Trim() + "','" + mtxtDOB.Text + "','" + txtElectionName1.Text.Trim() + "','" + txtElectionName2.Text.Trim() + "','" + txtElectionName3.Text.Trim() + "')")));
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Insert Into JReg (MemID) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "')";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = ((!Information.IsDate((object)mtxtDateFrom.Text)) ? ("Insert Into IReg (MemID) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "')") : ("Insert Into IReg (MemID,ENTAMT) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "','" + mtxtDateFrom.Text.Trim() + "')"));
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Insert Into PReg (MemID) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "')";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			if (Operators.CompareString(cmbMemberType.Text, "Yes", false) == 0)
			{
				cmdText = "Insert Into SReg (MemID) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "Insert Into SFLed (MemID) values ('" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
			}
			oleDbConnection.Close();
			Close();
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (Operators.CompareString(txtMemId.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Member Id Cannot not Blank", (MsgBoxStyle)0, (object)null);
			txtMemId.Focus();
			return;
		}
		if (Operators.CompareString(txtName.Text.Trim(), "", false) == 0)
		{
			Interaction.MsgBox((object)"Member Name Cannot not Blank", (MsgBoxStyle)0, (object)null);
			txtName.Focus();
			return;
		}
		txtMemId.Text = txtMemId.Text.ToString().Replace("'", "''");
		txtName.Text = txtName.Text.ToString().Replace("'", "''");
		txtName1.Text = txtName1.Text.ToString().Replace("'", "''");
		txtName2.Text = txtName2.Text.ToString().Replace("'", "''");
		txtName3.Text = txtName3.Text.ToString().Replace("'", "''");
		txtElectionName.Text = txtElectionName.Text.ToString().Replace("'", "''");
		txtElectionName1.Text = txtElectionName1.Text.ToString().Replace("'", "''");
		txtElectionName2.Text = txtElectionName2.Text.ToString().Replace("'", "''");
		txtElectionName3.Text = txtElectionName3.Text.ToString().Replace("'", "''");
		txtRAdd.Text = txtRAdd.Text.ToString().Replace("'", "''");
		txtPAdd.Text = txtPAdd.Text.ToString().Replace("'", "''");
		txtFlatNo.Text = txtFlatNo.Text.ToString().Replace("'", "''");
		txtCostofFlat.Text = txtCostofFlat.Text.ToString().Replace("'", "''");
		txtConstCost.Text = txtConstCost.Text.ToString().Replace("'", "''");
		txtSFCont.Text = txtSFCont.Text.ToString().Replace("'", "''");
		txtGender.Text = txtGender.Text.ToString().Replace("'", "''");
		string text = "Y";
		text = ((Operators.CompareString(cmbActive.Text, "Active", false) != 0) ? "N" : "Y");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
		oleDbConnection.Open();
		checked
		{
			int num2 = MyProject.Forms.frmStatMemberList.DataGridView1.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Strings.InStr(Strings.Trim(txtMemId.Text), MyProject.Forms.frmStatMemberList.DataGridView1.Rows[num3].Cells[1].Value.ToString(), (CompareMethod)0) == 1 && Operators.CompareString(Strings.Trim(lblId.Text), MyProject.Forms.frmStatMemberList.DataGridView1.Rows[num3].Cells[0].Value.ToString(), false) != 0)
				{
					num++;
				}
				num3++;
			}
			if (num >= 1)
			{
				Interaction.MsgBox((object)"Duplicate Member Registration No.", (MsgBoxStyle)0, (object)null);
			}
			string cmdText = (Information.IsDate((object)mtxtDateFrom.Text) ? ((!Information.IsDate((object)mtxtDOB.Text)) ? ("update Member set MemId = '" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "',MemRegn ='" + txtMemId.Text.Trim() + "' ,MemName ='" + txtName.Text.Trim() + "',MemName1 ='" + txtName1.Text.Trim() + "',MemName2 ='" + txtName2.Text.Trim() + "',MemName3 ='" + txtName3.Text.Trim() + "',Raddress ='" + txtRAdd.Text.Trim() + "',Paddress ='" + txtPAdd.Text.Trim() + "',FlatNo ='" + txtFlatNo.Text.Trim() + "',CostofFlat ='" + txtCostofFlat.Text.Trim() + "',Constcost ='" + txtConstCost.Text.Trim() + "',SFCont ='" + txtSFCont.Text.Trim() + "',DOA ='" + mtxtDateFrom.Text + "',IsActive ='" + text + "',MemElecName ='" + txtElectionName.Text + "',Gender ='" + txtGender.Text + "',DOB =NULL,MemElecName1 ='" + txtElectionName1.Text + "', MemElecName2 ='" + txtElectionName2.Text + "', MemElecName3 ='" + txtElectionName3.Text + "' where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "") : ("update Member set MemId = '" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "',MemRegn ='" + txtMemId.Text.Trim() + "' ,MemName ='" + txtName.Text.Trim() + "',MemName1 ='" + txtName1.Text.Trim() + "',MemName2 ='" + txtName2.Text.Trim() + "',MemName3 ='" + txtName3.Text.Trim() + "',Raddress ='" + txtRAdd.Text.Trim() + "',Paddress ='" + txtPAdd.Text.Trim() + "',FlatNo ='" + txtFlatNo.Text.Trim() + "',CostofFlat ='" + txtCostofFlat.Text.Trim() + "',Constcost ='" + txtConstCost.Text.Trim() + "',SFCont ='" + txtSFCont.Text.Trim() + "',DOA ='" + mtxtDateFrom.Text + "',IsActive ='" + text + "',MemElecName ='" + txtElectionName.Text + "',Gender ='" + txtGender.Text + "',DOB ='" + mtxtDOB.Text + "', MemElecName1 ='" + txtElectionName1.Text + "', MemElecName2 ='" + txtElectionName2.Text + "', MemElecName3 ='" + txtElectionName3.Text + "' where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "")) : ((!Information.IsDate((object)mtxtDOB.Text)) ? ("update Member set MemId = '" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "',MemRegn ='" + txtMemId.Text.Trim() + "' ,MemName ='" + txtName.Text.Trim() + "',MemName1 ='" + txtName1.Text.Trim() + "',MemName2 ='" + txtName2.Text.Trim() + "',MemName3 ='" + txtName3.Text.Trim() + "',Raddress ='" + txtRAdd.Text.Trim() + "',Paddress ='" + txtPAdd.Text.Trim() + "',FlatNo ='" + txtFlatNo.Text.Trim() + "',CostofFlat ='" + txtCostofFlat.Text.Trim() + "',Constcost ='" + txtConstCost.Text.Trim() + "',SFCont ='" + txtSFCont.Text.Trim() + "',DOA =NULL,IsActive ='" + text + "',MemElecName ='" + txtElectionName.Text + "',Gender ='" + txtGender.Text + "',DOB =NULL, MemElecName1 ='" + txtElectionName1.Text + "', MemElecName2 ='" + txtElectionName2.Text + "', MemElecName3 ='" + txtElectionName3.Text + "' where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "") : ("update Member set MemId = '" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "',MemRegn ='" + txtMemId.Text.Trim() + "' ,MemName ='" + txtName.Text.Trim() + "',MemName1 ='" + txtName1.Text.Trim() + "',MemName2 ='" + txtName2.Text.Trim() + "',MemName3 ='" + txtName3.Text.Trim() + "',Raddress ='" + txtRAdd.Text.Trim() + "',Paddress ='" + txtPAdd.Text.Trim() + "',FlatNo ='" + txtFlatNo.Text.Trim() + "',CostofFlat ='" + txtCostofFlat.Text.Trim() + "',Constcost ='" + txtConstCost.Text.Trim() + "',SFCont ='" + txtSFCont.Text.Trim() + "',DOA =NULL,IsActive ='" + text + "',MemElecName ='" + txtElectionName.Text + "',Gender ='" + txtGender.Text + "',DOB ='" + mtxtDOB.Text + "',MemElecName1 ='" + txtElectionName1.Text + "', MemElecName2 ='" + txtElectionName2.Text + "', MemElecName3 ='" + txtElectionName3.Text + "' where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "")));
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			Close();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)("Are you Sure you want to Delete Member with All Transaction? Cannot Recall " + txtName.Text), (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
		if (dialogResult == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\" + Constant.Clientcode + "_" + Constant.societycode + "_statmaster.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			oleDbConnection.Open();
			string cmdText = "Delete From Member where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Delete From JReg where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Delete From SReg where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Delete From NReg where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Delete From IReg where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Delete From PReg where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			cmdText = "Delete From SFLed where MemId =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		txtElectionName.Text = txtName.Text;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		txtElectionName1.Text = txtName1.Text;
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		txtElectionName2.Text = txtName2.Text;
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		txtElectionName3.Text = txtName3.Text;
	}
}
