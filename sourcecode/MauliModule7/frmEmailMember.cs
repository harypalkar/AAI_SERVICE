using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmEmailMember : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("rb2")]
	private RadioButton _rb2;

	[AccessedThroughProperty("Rb1")]
	private RadioButton _Rb1;

	[AccessedThroughProperty("cmbReportType")]
	private ComboBox _cmbReportType;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("btnEmail")]
	private Button _btnEmail;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("lblMailError")]
	private Label _lblMailError;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbBldg")]
	private ComboBox _cmbBldg;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("txtbody")]
	private TextBox _txtbody;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSelectAll")]
	private Button _btnSelectAll;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	private int rk;

	private string btext;

	private string mailidto;

	private string mailidfrom;

	private string mailidpassword;

	private string mailidto1;

	private string mailidto2;

	private DataTable dt1;

	private int VMemId;

	private int vRecCheck;

	private int vRowNo;

	private int vMailIdNo;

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

	internal virtual RadioButton Rb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Rb1_Click;
			KeyEventHandler value3 = Rb1_KeyDown;
			if (_Rb1 != null)
			{
				_Rb1.Click -= value2;
				_Rb1.KeyDown -= value3;
			}
			_Rb1 = value;
			if (_Rb1 != null)
			{
				_Rb1.Click += value2;
				_Rb1.KeyDown += value3;
			}
		}
	}

	internal virtual ComboBox cmbReportType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbReportType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbReportType_KeyDown;
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown -= value2;
			}
			_cmbReportType = value;
			if (_cmbReportType != null)
			{
				_cmbReportType.KeyDown += value2;
			}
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

	internal virtual Button btnEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEmail_Click;
			if (_btnEmail != null)
			{
				_btnEmail.Click -= value2;
			}
			_btnEmail = value;
			if (_btnEmail != null)
			{
				_btnEmail.Click += value2;
			}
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

	internal virtual Label lblMailError
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMailError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMailError = value;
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

	internal virtual ComboBox cmbBldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbBldg_KeyDown;
			if (_cmbBldg != null)
			{
				_cmbBldg.KeyDown -= value2;
			}
			_cmbBldg = value;
			if (_cmbBldg != null)
			{
				_cmbBldg.KeyDown += value2;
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

	internal virtual Label lblDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateFrom = value;
		}
	}

	internal virtual Label lblDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateTo = value;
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

	internal virtual ProgressBar pb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _pb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pb1 = value;
		}
	}

	internal virtual TextBox txtbody
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbody;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtbody_KeyDown;
			if (_txtbody != null)
			{
				_txtbody.KeyDown -= value2;
			}
			_txtbody = value;
			if (_txtbody != null)
			{
				_txtbody.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSubject
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSubject_KeyDown;
			if (_txtSubject != null)
			{
				_txtSubject.KeyDown -= value2;
			}
			_txtSubject = value;
			if (_txtSubject != null)
			{
				_txtSubject.KeyDown += value2;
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

	internal virtual Button btnSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectAll_Click;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click -= value2;
			}
			_btnSelectAll = value;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click += value2;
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

	public frmEmailMember()
	{
		base.KeyDown += frmEmailMember_KeyDown;
		base.Load += frmEmailMember_Load;
		__ENCAddToList(this);
		dt1 = new DataTable();
		vRecCheck = 0;
		vMailIdNo = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmEmailMember));
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rb2 = new System.Windows.Forms.RadioButton();
		this.Rb1 = new System.Windows.Forms.RadioButton();
		this.cmbReportType = new System.Windows.Forms.ComboBox();
		this.lblType = new System.Windows.Forms.Label();
		this.btnEmail = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.lblMailError = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbBldg = new System.Windows.Forms.ComboBox();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.txtbody = new System.Windows.Forms.TextBox();
		this.txtSubject = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnSelectAll = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView2;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		dataGridView.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView2;
		System.Drawing.Size size = new System.Drawing.Size(814, 572);
		dataGridView2.Size = size;
		this.DataGridView2.TabIndex = 7;
		this.GroupBox2.Controls.Add(this.rb2);
		this.GroupBox2.Controls.Add(this.Rb1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(842, 64);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(138, 42);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Date Range";
		this.rb2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rb2;
		location = new System.Drawing.Point(77, 15);
		radioButton.Location = location;
		this.rb2.Name = "rb2";
		System.Windows.Forms.RadioButton radioButton2 = this.rb2;
		size = new System.Drawing.Size(55, 17);
		radioButton2.Size = size;
		this.rb2.TabIndex = 3;
		this.rb2.TabStop = true;
		this.rb2.Text = "Period";
		this.rb2.UseVisualStyleBackColor = true;
		this.Rb1.AutoSize = true;
		System.Windows.Forms.RadioButton rb = this.Rb1;
		location = new System.Drawing.Point(17, 15);
		rb.Location = location;
		this.Rb1.Name = "Rb1";
		System.Windows.Forms.RadioButton rb2 = this.Rb1;
		size = new System.Drawing.Size(36, 17);
		rb2.Size = size;
		this.Rb1.TabIndex = 2;
		this.Rb1.TabStop = true;
		this.Rb1.Text = "All";
		this.Rb1.UseVisualStyleBackColor = true;
		this.cmbReportType.FormattingEnabled = true;
		this.cmbReportType.Items.AddRange(new object[4] { "Member Account", "Bill", "Receipt", "Only Message" });
		System.Windows.Forms.ComboBox comboBox = this.cmbReportType;
		location = new System.Drawing.Point(848, 24);
		comboBox.Location = location;
		this.cmbReportType.Name = "cmbReportType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbReportType;
		size = new System.Drawing.Size(113, 21);
		comboBox2.Size = size;
		this.cmbReportType.TabIndex = 0;
		this.cmbReportType.Text = "Member Account";
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(10, 58);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(31, 13);
		label2.Size = size;
		this.lblType.TabIndex = 29;
		this.lblType.Text = "Type";
		System.Windows.Forms.Button button = this.btnEmail;
		location = new System.Drawing.Point(854, 462);
		button.Location = location;
		this.btnEmail.Name = "btnEmail";
		System.Windows.Forms.Button button2 = this.btnEmail;
		size = new System.Drawing.Size(113, 33);
		button2.Size = size;
		this.btnEmail.TabIndex = 8;
		this.btnEmail.Text = "Send Mail";
		this.btnEmail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(853, 501);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(111, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		location = new System.Drawing.Point(33, 45);
		dataGridView3.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView4.Size = size;
		this.DataGridView1.TabIndex = 33;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(31, 27);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 11);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 34;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(31, 12);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(12, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 35;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(10, 67);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 36;
		this.lblMailError.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMailError;
		location = new System.Drawing.Point(7, 32);
		label3.Location = location;
		this.lblMailError.Name = "lblMailError";
		System.Windows.Forms.Label label4 = this.lblMailError;
		size = new System.Drawing.Size(21, 13);
		label4.Size = size;
		this.lblMailError.TabIndex = 37;
		this.lblMailError.Text = "No";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(861, 127);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(82, 13);
		label6.Size = size;
		this.Label2.TabIndex = 39;
		this.Label2.Text = "Print Bldg/Wing";
		this.cmbBldg.FormattingEnabled = true;
		this.cmbBldg.ItemHeight = 13;
		this.cmbBldg.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbBldg;
		location = new System.Drawing.Point(848, 148);
		comboBox3.Location = location;
		this.cmbBldg.Name = "cmbBldg";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbBldg;
		size = new System.Drawing.Size(113, 21);
		comboBox4.Size = size;
		this.cmbBldg.TabIndex = 4;
		this.cmbBldg.Text = "Yes";
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView6;
		location = new System.Drawing.Point(10, 28);
		dataGridView11.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView6;
		size = new System.Drawing.Size(10, 10);
		dataGridView12.Size = size;
		this.DataGridView6.TabIndex = 40;
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView7;
		location = new System.Drawing.Point(10, 45);
		dataGridView13.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView7;
		size = new System.Drawing.Size(10, 10);
		dataGridView14.Size = size;
		this.DataGridView7.TabIndex = 41;
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDateFrom;
		location = new System.Drawing.Point(7, 67);
		label7.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label8 = this.lblDateFrom;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.lblDateFrom.TabIndex = 42;
		this.lblDateFrom.Text = "Label4";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDateTo;
		location = new System.Drawing.Point(6, 45);
		label9.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label10 = this.lblDateTo;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.lblDateTo.TabIndex = 43;
		this.lblDateTo.Text = "Label4";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(10, 12);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 10);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 44;
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(10, 83);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(10, 11);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 45;
		this.grpVisible.Controls.Add(this.DataGridView9);
		this.grpVisible.Controls.Add(this.lblDateTo);
		this.grpVisible.Controls.Add(this.DataGridView8);
		this.grpVisible.Controls.Add(this.lblMailError);
		this.grpVisible.Controls.Add(this.lblDateFrom);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.lblType);
		this.grpVisible.Controls.Add(this.DataGridView7);
		this.grpVisible.Controls.Add(this.DataGridView6);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView3);
		System.Windows.Forms.GroupBox groupBox3 = this.grpVisible;
		location = new System.Drawing.Point(897, 12);
		groupBox3.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox4 = this.grpVisible;
		size = new System.Drawing.Size(25, 11);
		groupBox4.Size = size;
		this.grpVisible.TabIndex = 46;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(816, 549);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(177, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 47;
		System.Windows.Forms.TextBox textBox = this.txtbody;
		location = new System.Drawing.Point(817, 259);
		textBox.Location = location;
		this.txtbody.Multiline = true;
		this.txtbody.Name = "txtbody";
		System.Windows.Forms.TextBox textBox2 = this.txtbody;
		size = new System.Drawing.Size(173, 110);
		textBox2.Size = size;
		this.txtbody.TabIndex = 6;
		System.Windows.Forms.TextBox textBox3 = this.txtSubject;
		location = new System.Drawing.Point(820, 205);
		textBox3.Location = location;
		this.txtSubject.MaxLength = 200;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox4 = this.txtSubject;
		size = new System.Drawing.Size(160, 20);
		textBox4.Size = size;
		this.txtSubject.TabIndex = 5;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(861, 182);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(64, 13);
		label12.Size = size;
		this.Label1.TabIndex = 50;
		this.Label1.Text = "mail Subject";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(868, 243);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(51, 13);
		label14.Size = size;
		this.Label3.TabIndex = 51;
		this.Label3.Text = "mail body";
		System.Windows.Forms.Button button5 = this.btnSelectAll;
		location = new System.Drawing.Point(855, 383);
		button5.Location = location;
		this.btnSelectAll.Name = "btnSelectAll";
		System.Windows.Forms.Button button6 = this.btnSelectAll;
		size = new System.Drawing.Size(113, 33);
		button6.Size = size;
		this.btnSelectAll.TabIndex = 7;
		this.btnSelectAll.Text = "Selecte All Member";
		this.btnSelectAll.UseVisualStyleBackColor = true;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button2;
		location = new System.Drawing.Point(483, 270);
		button7.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button8 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button8.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.btnSelectAll);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtSubject);
		this.Controls.Add(this.txtbody);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbBldg);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnEmail);
		this.Controls.Add(this.cmbReportType);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmEmailMember";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmEmailMember";
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmEmailMember_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmEmailMember_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
		GetFillGrid();
		Rb1.Checked = true;
		pb1.Visible = false;
		txtSubject.Text = Constant.societyname;
	}

	public DataSet GetFillGrid()
	{
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeFrom);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeto);
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocMember.MemCode, SocMember.MemName, SocMember.MemEmail, SocMember.Bldg, SocMember.Wing, SocMember.FlatType, SocMember.FlatNo, SocMember.MemMobile FROM SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId ORDER BY SocMember.MemCode", oleDbConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocEmail", oleDbConnection);
		DataTable dataTable2 = new DataTable("SocEmail");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView6.DataSource = dataTable2;
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.AllowUserToAddRows = false;
		if (DataGridView6.RowCount > 0)
		{
			mailidfrom = Conversions.ToString(DataGridView6.Rows[0].Cells[1].Value);
			mailidpassword = Conversions.ToString(DataGridView6.Rows[0].Cells[2].Value);
		}
		DataGridView2.ReadOnly = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.RowCount = 0;
		DataGridViewCheckBoxColumn dataGridViewColumn = new DataGridViewCheckBoxColumn();
		DataGridView2.Columns.Add(dataGridViewColumn);
		DataGridView2.ColumnCount = 10;
		DataGridView2.Columns[0].HeaderText = "Select";
		DataGridView2.Columns[1].HeaderText = "Id";
		DataGridView2.Columns[2].HeaderText = "Member Code";
		DataGridView2.Columns[3].HeaderText = "Member Name";
		DataGridView2.Columns[4].HeaderText = "Email Id";
		DataGridView2.Columns[5].HeaderText = "Bldg.";
		DataGridView2.Columns[6].HeaderText = "Wing";
		DataGridView2.Columns[7].HeaderText = "Flat Type";
		DataGridView2.Columns[8].HeaderText = "Flat No.";
		DataGridView2.Columns[9].HeaderText = "Contact";
		rk = 0;
		checked
		{
			int num = DataGridView1.RowCount - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(DataGridView1.Rows[num2].Cells[3].Value.ToString().Trim(), "", false) != 0)
				{
					DataGridView2.Rows.Add();
					int num5 = 0;
					int num6;
					do
					{
						DataGridView2.Rows[rk].Cells[num5 + 1].Value = DataGridView1.Rows[num2].Cells[num5].Value.ToString().Trim();
						num5++;
						num6 = num5;
						num4 = 8;
					}
					while (num6 <= num4);
					rk++;
				}
				num2++;
			}
			int num7 = 1;
			int num8;
			do
			{
				DataGridView2.Columns[num7].ReadOnly = true;
				num7++;
				num8 = num7;
				num4 = 9;
			}
			while (num8 <= num4);
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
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

	private void Rb1_Click(object sender, EventArgs e)
	{
		Constant.dateRangeFrom = Constant.socFYSTART.ToString();
		Constant.dateRangeto = Constant.socFYEND.ToString();
	}

	private void btnEmail_Click(object sender, EventArgs e)
	{
		pb1.Visible = true;
		pb1.Value = 10;
		DataTable dataTable = dt1;
		dataTable.Columns.Add("C1");
		dataTable.Columns.Add("C2");
		dataTable.Columns.Add("C3");
		dataTable = null;
		Constant.dateRangeFrom = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeFrom);
		Constant.dateRangeto = MyProject.Forms.frmSocietyDetail.Chdate(Constant.dateRangeto);
		checked
		{
			int num = DataGridView2.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num2].Cells[0].Value, (object)true, false))
				{
					Constant.MemberCodeRangeFrom = DataGridView2.Rows[num2].Cells[2].Value.ToString().Trim();
					VMemId = Conversions.ToInteger(DataGridView2.Rows[num2].Cells[1].Value.ToString().Trim());
					lblMailError.Text = "NO";
					mailidto = DataGridView2.Rows[num2].Cells[4].Value.ToString().Trim();
					btext = txtbody.Text;
					if (Operators.CompareString(cmbReportType.Text, "Receipt", false) == 0)
					{
						lblType.Text = "MRct";
						GetFillGridMailReceipt();
						if (vRecCheck >= 0)
						{
							MailReceipt();
						}
					}
					if (Operators.CompareString(cmbReportType.Text, "Member Account", false) == 0)
					{
						GetFillGridMailMemberAccount();
					}
					if (Operators.CompareString(cmbReportType.Text, "Bill", false) == 0)
					{
						lblType.Text = "MBil";
						GetFillGridMailBill();
						if (vRecCheck >= 0)
						{
							MailBill();
						}
					}
					if (Operators.CompareString(cmbReportType.Text, "Only Message", false) == 0)
					{
						vRowNo = num2;
						GetFillGridOnlyMessage();
					}
				}
				pb1.Value = (int)Math.Round((double)num2 / (double)(DataGridView2.RowCount + 1) * 100.0);
				num2++;
			}
			ReportDocument val = (ReportDocument)(object)new CReportEmail();
			val.SetDataSource(dt1);
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			MyProject.Forms.frmCRShow.ShowDialog();
			MyProject.Forms.frmCRShow.Dispose();
			Close();
		}
	}

	public DataSet GetFillGridMailReceipt()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocTran INNER JOIN SocMember ON SocTran.AccName1 = SocMember.MemCode WHERE (SocTran.SocTranType='" + lblType.Text + "'  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.AccName1 = '" + Constant.MemberCodeRangeFrom.Trim() + "' AND SocTran.MainAccount='Y') ORDER BY SocTran.SocTranNo", selectConnection);
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable2 = new DataTable("SocInfo");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView4.DataSource = dataTable2;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 27;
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
				DataGridView5.Rows.Add();
				DataGridView5.Rows[num2].Cells[0].Value = DataGridView4.Rows[0].Cells[2].Value.ToString();
				DataGridView5.Rows[num2].Cells[1].Value = DataGridView4.Rows[0].Cells[11].Value.ToString();
				DataGridView5.Rows[num2].Cells[2].Value = DataGridView4.Rows[0].Cells[18].Value.ToString();
				DataGridView5.Rows[num2].Cells[3].Value = DataGridView4.Rows[0].Cells[23].Value.ToString();
				DataGridView5.Rows[num2].Cells[4].Value = DataGridView4.Rows[0].Cells[24].Value.ToString();
				DataGridView5.Rows[num2].Cells[5].Value = DataGridView3.Rows[num2].Cells[7].Value.ToString();
				DataGridView5.Rows[num2].Cells[6].Value = DataGridView3.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView5.Rows[num2].Cells[7].Value = DataGridView3.Rows[num2].Cells[9].Value.ToString();
				DataGridView5.Rows[num2].Cells[8].Value = DataGridView3.Rows[num2].Cells[10].Value.ToString();
				DataGridView5.Rows[num2].Cells[9].Value = DataGridView3.Rows[num2].Cells[13].Value.ToString();
				DataGridView5.Rows[num2].Cells[10].Value = DataGridView3.Rows[num2].Cells[16].Value.ToString();
				DataGridView5.Rows[num2].Cells[11].Value = DataGridView3.Rows[num2].Cells[17].Value.ToString();
				DataGridView5.Rows[num2].Cells[12].Value = DataGridView3.Rows[num2].Cells[18].Value.ToString();
				DataGridView5.Rows[num2].Cells[13].Value = DataGridView3.Rows[num2].Cells[19].Value.ToString();
				DataGridView5.Rows[num2].Cells[14].Value = DataGridView3.Rows[num2].Cells[20].Value.ToString();
				DataGridView5.Rows[num2].Cells[15].Value = DataGridView3.Rows[num2].Cells[21].Value.ToString();
				DataGridView5.Rows[num2].Cells[16].Value = DataGridView3.Rows[num2].Cells[22].Value.ToString();
				DataGridView5.Rows[num2].Cells[17].Value = DataGridView3.Rows[num2].Cells[31].Value.ToString();
				DataGridView5.Rows[num2].Cells[18].Value = DataGridView3.Rows[num2].Cells[32].Value.ToString();
				DataGridView5.Rows[num2].Cells[19].Value = DataGridView3.Rows[num2].Cells[33].Value.ToString();
				DataGridView5.Rows[num2].Cells[20].Value = DataGridView3.Rows[num2].Cells[34].Value.ToString();
				DataGridView5.Rows[num2].Cells[21].Value = DataGridView3.Rows[num2].Cells[35].Value.ToString();
				DataGridView5.Rows[num2].Cells[22].Value = DataGridView3.Rows[num2].Cells[38].Value.ToString();
				DataGridView5.Rows[num2].Cells[23].Value = DataGridView3.Rows[num2].Cells[39].Value.ToString();
				DataGridView5.Rows[num2].Cells[24].Value = DataGridView3.Rows[num2].Cells[40].Value.ToString();
				DataGridView5.Rows[num2].Cells[25].Value = GeneralValidation.CRupees(DataGridView3.Rows[num2].Cells[13].Value.ToString());
				DataGridView5.Rows[num2].Cells[26].Value = DataGridView3.Rows[num2].Cells[26].Value.ToString();
				num2++;
			}
			DataGridView5.Columns[0].Name = "C1";
			DataGridView5.Columns[1].Name = "C2";
			DataGridView5.Columns[2].Name = "C3";
			DataGridView5.Columns[3].Name = "C4";
			DataGridView5.Columns[4].Name = "C5";
			DataGridView5.Columns[5].Name = "C6";
			DataGridView5.Columns[6].Name = "C7";
			DataGridView5.Columns[7].Name = "C8";
			DataGridView5.Columns[8].Name = "C9";
			DataGridView5.Columns[9].Name = "C10";
			DataGridView5.Columns[10].Name = "C11";
			DataGridView5.Columns[11].Name = "C12";
			DataGridView5.Columns[12].Name = "C13";
			DataGridView5.Columns[13].Name = "C14";
			DataGridView5.Columns[14].Name = "C15";
			DataGridView5.Columns[15].Name = "C16";
			DataGridView5.Columns[16].Name = "C17";
			DataGridView5.Columns[17].Name = "C18";
			DataGridView5.Columns[18].Name = "C19";
			DataGridView5.Columns[19].Name = "C20";
			DataGridView5.Columns[20].Name = "C21";
			DataGridView5.Columns[21].Name = "C22";
			DataGridView5.Columns[22].Name = "C23";
			DataGridView5.Columns[23].Name = "C24";
			DataGridView5.Columns[24].Name = "C25";
			DataGridView5.Columns[25].Name = "C26";
			DataGridView5.Columns[26].Name = "C27";
			vRecCheck = DataGridView5.RowCount - 1;
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MailReceipt()
	{
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Expected O, but got Unknown
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2.Columns.Add("C7");
		dataTable2.Columns.Add("C8");
		dataTable2.Columns.Add("C9");
		dataTable2.Columns.Add("C10");
		dataTable2.Columns.Add("C11");
		dataTable2.Columns.Add("C12");
		dataTable2.Columns.Add("C13");
		dataTable2.Columns.Add("C14");
		dataTable2.Columns.Add("C15");
		dataTable2.Columns.Add("C16");
		dataTable2.Columns.Add("C17");
		dataTable2.Columns.Add("C18");
		dataTable2.Columns.Add("C19");
		dataTable2.Columns.Add("C20");
		dataTable2.Columns.Add("C21");
		dataTable2.Columns.Add("C22");
		dataTable2.Columns.Add("C23");
		dataTable2.Columns.Add("C24");
		dataTable2.Columns.Add("C25");
		dataTable2.Columns.Add("C26");
		dataTable2.Columns.Add("C27");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportMemberReceipt();
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("/", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("\\", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("*", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace(":", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("?", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("<", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace(">", "__");
			DataGridView5.Rows[0].Cells[8].Value = DataGridView5.Rows[0].Cells[8].Value.ToString().Replace("|", "__");
			val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView5.Rows[0].Cells[8].Value.ToString().Trim() + "RECEIPT.pdf";
			ExportOptions exportOptions = val.ExportOptions;
			ExportOptions val3 = exportOptions;
			val3.ExportDestinationType = (ExportDestinationType)1;
			val3.ExportFormatType = (ExportFormatType)5;
			val3.DestinationOptions = val2;
			val3.FormatOptions = formatOptions;
			val3 = null;
			val.Export();
			cEmail cEmail2 = new cEmail();
			cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, txtSubject.Text);
			if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
			{
				dt1.Rows.Add(DataGridView5.Rows[0].Cells[8].Value.ToString().Trim(), mailidto, "Failed");
			}
			else
			{
				dt1.Rows.Add(DataGridView5.Rows[0].Cells[8].Value.ToString().Trim(), mailidto, "Sent");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public DataSet GetFillGridMailMemberAccount()
	{
		//IL_1d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ca: Expected O, but got Unknown
		//IL_18ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d1: Expected O, but got Unknown
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocMember WHERE (SocMember.SocAccountMainId=" + Conversions.ToString(VMemId) + ") ORDER BY SocMember.SocAccountMainId", selectConnection);
		DataTable dataTable = new DataTable("SocMember");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocAccountMainId=" + Conversions.ToString(VMemId) + "  and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "#) ORDER BY SocTran.SocTranDate", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView4.DataSource = dataTable2;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Round(Sum(SocTran.SocTranAmount),2) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranDate) < #" + Constant.dateRangeFrom + "#) And ((SocTran.SocAccountMainId) = " + Conversions.ToString(VMemId) + ")) GROUP BY SocTran.SocAccountMainId", selectConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView7.DataSource = dataTable3;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.RowCount = 0;
		DataGridView5.ColumnCount = 16;
		DataGridView5.Rows.Add();
		DataGridView5.Rows[0].Cells[14].Value = Constant.MemberCodeRangeFrom;
		DataGridView5.Rows[0].Cells[15].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString();
		DataGridView5.Rows[0].Cells[5].Value = "Opening Balance";
		double num = 0.0;
		num = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[23].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[0].Cells[24].Value));
		if (DataGridView7.RowCount > 0)
		{
			num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[0].Cells[1].Value));
		}
		DataGridView5.Rows[0].Cells[4].Value = num;
		checked
		{
			int num2 = DataGridView4.RowCount - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				DataGridView5.Rows.Add();
				DataGridView5.Rows[num3 + 1].Cells[14].Value = Constant.MemberCodeRangeFrom;
				DataGridView5.Rows[num3 + 1].Cells[15].Value = DataGridView3.Rows[0].Cells[9].Value.ToString() + DataGridView3.Rows[0].Cells[10].Value.ToString() + DataGridView3.Rows[0].Cells[11].Value.ToString();
				DataGridView5.Rows[num3 + 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[8].Value);
				if (Operators.CompareString(DataGridView4.Rows[num3].Cells[6].Value.ToString(), "MRct", false) == 0)
				{
					DataGridView5.Rows[num3 + 1].Cells[1].Value = "Receipt-" + DataGridView4.Rows[num3].Cells[7].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[3].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
					DataGridView5.Rows[num3 + 1].Cells[5].Value = DataGridView4.Rows[num3].Cells[16].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[6].Value = DataGridView4.Rows[num3].Cells[17].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[7].Value = DataGridView4.Rows[num3].Cells[18].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[10].Value = DataGridView4.Rows[num3].Cells[19].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[11].Value = DataGridView4.Rows[num3].Cells[20].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[12].Value = DataGridView4.Rows[num3].Cells[21].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[13].Value = DataGridView4.Rows[num3].Cells[22].Value.ToString();
					num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
				}
				if (Operators.CompareString(DataGridView4.Rows[num3].Cells[6].Value.ToString(), "MCrn", false) == 0)
				{
					DataGridView5.Rows[num3 + 1].Cells[1].Value = "Cr.Note-" + DataGridView4.Rows[num3].Cells[7].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[3].Value = 0.0 - Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
					DataGridView5.Rows[num3 + 1].Cells[5].Value = DataGridView4.Rows[num3].Cells[20].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[12].Value = DataGridView4.Rows[num3].Cells[21].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[13].Value = DataGridView4.Rows[num3].Cells[22].Value.ToString();
					num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
				}
				if (Operators.CompareString(DataGridView4.Rows[num3].Cells[6].Value.ToString(), "MBil", false) == 0)
				{
					DataGridView5.Rows[num3 + 1].Cells[1].Value = "Bill-" + DataGridView4.Rows[num3].Cells[7].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
					DataGridView5.Rows[num3 + 1].Cells[5].Value = DataGridView4.Rows[num3].Cells[20].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[12].Value = DataGridView4.Rows[num3].Cells[21].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[13].Value = DataGridView4.Rows[num3].Cells[22].Value.ToString();
					num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
				}
				if (Operators.CompareString(DataGridView4.Rows[num3].Cells[6].Value.ToString(), "MDbn", false) == 0)
				{
					DataGridView5.Rows[num3 + 1].Cells[1].Value = "Dr.Note-" + DataGridView4.Rows[num3].Cells[7].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
					DataGridView5.Rows[num3 + 1].Cells[5].Value = DataGridView4.Rows[num3].Cells[20].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[12].Value = DataGridView4.Rows[num3].Cells[21].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[13].Value = DataGridView4.Rows[num3].Cells[22].Value.ToString();
					num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
				}
				if (Operators.CompareString(DataGridView4.Rows[num3].Cells[6].Value.ToString(), "MAdj", false) == 0)
				{
					DataGridView5.Rows[num3 + 1].Cells[1].Value = "Adjustment-" + DataGridView4.Rows[num3].Cells[7].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[2].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
					DataGridView5.Rows[num3 + 1].Cells[5].Value = DataGridView4.Rows[num3].Cells[16].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[6].Value = DataGridView4.Rows[num3].Cells[17].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[7].Value = DataGridView4.Rows[num3].Cells[18].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[10].Value = DataGridView4.Rows[num3].Cells[19].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[11].Value = DataGridView4.Rows[num3].Cells[20].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[12].Value = DataGridView4.Rows[num3].Cells[21].Value.ToString();
					DataGridView5.Rows[num3 + 1].Cells[13].Value = DataGridView4.Rows[num3].Cells[22].Value.ToString();
					num += Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num3].Cells[13].Value));
				}
				DataGridView5.Rows[num3 + 1].Cells[4].Value = num;
				num3++;
			}
			DataGridView5.Columns[0].Name = "C1";
			DataGridView5.Columns[1].Name = "C2";
			DataGridView5.Columns[2].Name = "C3";
			DataGridView5.Columns[3].Name = "C4";
			DataGridView5.Columns[4].Name = "C5";
			DataGridView5.Columns[5].Name = "C6";
			DataGridView5.Columns[6].Name = "C7";
			DataGridView5.Columns[7].Name = "C8";
			DataGridView5.Columns[8].Name = "C9";
			DataGridView5.Columns[9].Name = "C10";
			DataGridView5.Columns[10].Name = "C11";
			DataGridView5.Columns[11].Name = "C12";
			DataGridView5.Columns[12].Name = "C13";
			DataGridView5.Columns[13].Name = "C14";
			DataGridView5.Columns[14].Name = "C15";
			DataGridView5.Columns[15].Name = "C41";
			DataTable dataTable4 = new DataTable();
			DataTable dataTable5 = dataTable4;
			dataTable5.Columns.Add("C1");
			dataTable5.Columns.Add("C2");
			dataTable5.Columns.Add("C3");
			dataTable5.Columns.Add("C4");
			dataTable5.Columns.Add("C5");
			dataTable5.Columns.Add("C6");
			dataTable5.Columns.Add("C7");
			dataTable5.Columns.Add("C8");
			dataTable5.Columns.Add("C9");
			dataTable5.Columns.Add("C10");
			dataTable5.Columns.Add("C11");
			dataTable5.Columns.Add("C12");
			dataTable5.Columns.Add("C13");
			dataTable5.Columns.Add("C14");
			dataTable5.Columns.Add("C15");
			dataTable5.Columns.Add("C41");
			dataTable5 = null;
			foreach (DataGridViewRow item in (IEnumerable)DataGridView5.Rows)
			{
				dataTable4.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C41"].Value));
			}
			string text = "Member Account from ";
			if (rb2.Checked)
			{
				lblDateFrom.Text = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
				lblDateTo.Text = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
			}
			else
			{
				lblDateFrom.Text = Strings.Mid(Constant.socFYSTART.ToString(), 1, 10);
				lblDateTo.Text = Strings.Mid(Constant.socFYEND.ToString(), 1, 10);
			}
			ReportDocument val = (ReportDocument)(object)new CReprotMemAc();
			val.SetDataSource(dataTable4);
			val.SetParameterValue("SocietyName", (object)Constant.societyname);
			val.SetParameterValue("TitleLine1", (object)text);
			val.SetParameterValue("PeriodDateFrom", (object)lblDateFrom.Text);
			val.SetParameterValue("PeriodDateTo", (object)lblDateTo.Text);
			val.SetParameterValue("FYEAR", (object)("F.Y. :" + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)));
			val.SetParameterValue("PNarration", (object)"YES");
			val.SetParameterValue("Pbreak", (object)"YES");
			MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
			try
			{
				DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
				PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace("/", "__");
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace("\\", "__");
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace("*", "__");
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace(":", "__");
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace("?", "__");
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace("<", "__");
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace(">", "__");
				DataGridView5.Rows[0].Cells[14].Value = DataGridView5.Rows[0].Cells[14].Value.ToString().Replace("|", "__");
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView5.Rows[0].Cells[14].Value.ToString().Trim() + "MemberAccount.pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				cEmail cEmail2 = new cEmail();
				cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, txtSubject.Text);
				if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[14].Value.ToString().Trim(), mailidto, "Failed");
				}
				else
				{
					dt1.Rows.Add(DataGridView5.Rows[0].Cells[14].Value.ToString().Trim(), mailidto, "Sent");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet GetFillGridOnlyMessage()
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			cEmailBlank cEmailBlank2 = new cEmailBlank();
			cEmailBlank2.Main(btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo);
			if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
			{
				dt1.Rows.Add(DataGridView2.Rows[vRowNo].Cells[2].Value.ToString().Trim(), mailidto, "Failed");
			}
			else
			{
				dt1.Rows.Add(DataGridView2.Rows[vRowNo].Cells[2].Value.ToString().Trim(), mailidto, "Sent");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet GetFillGridMailBill()
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocBillSetting.SocBSAccId, SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccountMain.SocAccountMainId, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId FROM SocAccountMain INNER JOIN (SocBillSetting INNER JOIN SocAccount ON SocBillSetting.SocAccountMainId = SocAccount.SocAccountMainId) ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId order by SocBillSetting.AccIndex asc", selectConnection);
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter();
		oleDbDataAdapter2 = new OleDbDataAdapter("SELECT * FROM SocTran LEFT JOIN SocMember ON SocTran.SocAccountMainId = SocMember.SocAccountMainId WHERE(SocTran.SocTranType = '" + lblType.Text + "' and SocTran.MainAccount='Y' and SocTran.SocTranDate >= #" + Constant.dateRangeFrom + "# and SocTran.SocTranDate <= #" + Constant.dateRangeto + "# and SocTran.AccName1 >= '" + Constant.MemberCodeRangeFrom.Trim() + "' and SocTran.AccName1 <= '" + Constant.MemberCodeRangeFrom.Trim() + "'  ) ORDER BY SocTran.SocTranNo, SocTran.SocTranDate, SocTran.MainAccount DESC", selectConnection);
		DataTable dataTable2 = new DataTable("SocTran");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView7.DataSource = dataTable2;
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.AccName, * FROM SocTran LEFT JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE (((SocTran.SocTranType)='" + lblType.Text + "') AND ((SocTran.MainAccount)='N')) ORDER BY SocTran.SocTranNo, SocTran.AccIndex", selectConnection);
		DataTable dataTable3 = new DataTable("SocTran");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridView4.DataSource = dataTable3;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT * FROM SocTran WHERE (SocTran.SocTranClass=2) and SocTran.MainAccount='Y' order by SocTran.SocTranNo asc", selectConnection);
		DataTable dataTable4 = new DataTable("SocTran");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridView5.DataSource = dataTable4;
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocInfo", selectConnection);
		DataTable dataTable5 = new DataTable("SocInfo");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridView8.DataSource = dataTable5;
		DataGridView8.ReadOnly = true;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.AllowUserToAddRows = false;
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.RowCount = 0;
		DataGridView9.ColumnCount = 74;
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
				DataGridView9.Rows.Add();
				DataGridView9.Rows[num2].Cells[0].Value = DataGridView7.Rows[num2].Cells[7].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[1].Value = DataGridView7.Rows[num2].Cells[8].Value.ToString().Substring(0, 10);
				DataGridView9.Rows[num2].Cells[2].Value = DataGridView7.Rows[num2].Cells[10].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[3].Value = DataGridView7.Rows[num2].Cells[9].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[4].Value = DataGridView7.Rows[num2].Cells[20].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[8].Value = DataGridView7.Rows[num2].Cells[24].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[9].Value = DataGridView7.Rows[num2].Cells[21].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[10].Value = DataGridView7.Rows[num2].Cells[22].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[59].Value = DataGridView7.Rows[num2].Cells[31].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[60].Value = DataGridView7.Rows[num2].Cells[32].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[61].Value = DataGridView7.Rows[num2].Cells[33].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[62].Value = DataGridView7.Rows[num2].Cells[34].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[63].Value = DataGridView7.Rows[num2].Cells[35].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[64].Value = DataGridView7.Rows[num2].Cells[36].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[65].Value = DataGridView7.Rows[num2].Cells[37].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[66].Value = DataGridView7.Rows[num2].Cells[38].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[67].Value = DataGridView7.Rows[num2].Cells[39].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[68].Value = DataGridView7.Rows[num2].Cells[40].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[69].Value = DataGridView7.Rows[num2].Cells[41].Value.ToString().Trim();
				DataGridView9.Rows[num2].Cells[71].Value = DataGridView7.Rows[num2].Cells[51].Value.ToString().Trim();
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[32].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView7.Rows[num2].Cells[11].Value)), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[33].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView7.Rows[num2].Cells[12].Value)), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[32].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[11].Value)), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[33].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView7.Rows[num2].Cells[12].Value)), 2);
				}
				num2++;
			}
			DataGridView9.Columns[0].Name = "C1";
			DataGridView9.Columns[1].Name = "C2";
			DataGridView9.Columns[2].Name = "C3";
			DataGridView9.Columns[3].Name = "C4";
			DataGridView9.Columns[4].Name = "C5";
			DataGridView9.Columns[5].Name = "C6";
			DataGridView9.Columns[6].Name = "C7";
			DataGridView9.Columns[7].Name = "C8";
			DataGridView9.Columns[8].Name = "C9";
			DataGridView9.Columns[9].Name = "C10";
			DataGridView9.Columns[10].Name = "C11";
			DataGridView9.Columns[11].Name = "C12";
			DataGridView9.Columns[12].Name = "C13";
			DataGridView9.Columns[13].Name = "C14";
			DataGridView9.Columns[14].Name = "C15";
			DataGridView9.Columns[15].Name = "C16";
			DataGridView9.Columns[16].Name = "C17";
			DataGridView9.Columns[17].Name = "C18";
			DataGridView9.Columns[18].Name = "C19";
			DataGridView9.Columns[19].Name = "C20";
			DataGridView9.Columns[20].Name = "C21";
			DataGridView9.Columns[21].Name = "C22";
			DataGridView9.Columns[22].Name = "C23";
			DataGridView9.Columns[23].Name = "C24";
			DataGridView9.Columns[24].Name = "C25";
			DataGridView9.Columns[25].Name = "C26";
			DataGridView9.Columns[26].Name = "C27";
			DataGridView9.Columns[27].Name = "C28";
			DataGridView9.Columns[28].Name = "C29";
			DataGridView9.Columns[29].Name = "C30";
			DataGridView9.Columns[30].Name = "C31";
			DataGridView9.Columns[31].Name = "C32";
			DataGridView9.Columns[32].Name = "C33";
			DataGridView9.Columns[33].Name = "C34";
			DataGridView9.Columns[34].Name = "C35";
			DataGridView9.Columns[35].Name = "C36";
			DataGridView9.Columns[36].Name = "C37";
			DataGridView9.Columns[37].Name = "C38";
			DataGridView9.Columns[38].Name = "H1";
			DataGridView9.Columns[39].Name = "H2";
			DataGridView9.Columns[40].Name = "H3";
			DataGridView9.Columns[41].Name = "H4";
			DataGridView9.Columns[42].Name = "H5";
			DataGridView9.Columns[43].Name = "H6";
			DataGridView9.Columns[44].Name = "H7";
			DataGridView9.Columns[45].Name = "H8";
			DataGridView9.Columns[46].Name = "H9";
			DataGridView9.Columns[47].Name = "H10";
			DataGridView9.Columns[48].Name = "H11";
			DataGridView9.Columns[49].Name = "H12";
			DataGridView9.Columns[50].Name = "H13";
			DataGridView9.Columns[51].Name = "H14";
			DataGridView9.Columns[52].Name = "H15";
			DataGridView9.Columns[53].Name = "H16";
			DataGridView9.Columns[54].Name = "H17";
			DataGridView9.Columns[55].Name = "H18";
			DataGridView9.Columns[56].Name = "H19";
			DataGridView9.Columns[57].Name = "H20";
			DataGridView9.Columns[58].Name = "H21";
			DataGridView9.Columns[59].Name = "C60";
			DataGridView9.Columns[60].Name = "C61";
			DataGridView9.Columns[61].Name = "C62";
			DataGridView9.Columns[62].Name = "C63";
			DataGridView9.Columns[63].Name = "C64";
			DataGridView9.Columns[64].Name = "C65";
			DataGridView9.Columns[65].Name = "C66";
			DataGridView9.Columns[66].Name = "C67";
			DataGridView9.Columns[67].Name = "C68";
			DataGridView9.Columns[68].Name = "C69";
			DataGridView9.Columns[69].Name = "C70";
			DataGridView9.Columns[70].Name = "C71";
			DataGridView9.Columns[71].Name = "C72";
			DataGridView9.Columns[72].Name = "C73";
			DataGridView9.Columns[73].Name = "C74";
			DataGridView9.Columns[0].HeaderText = "Bill No.";
			DataGridView9.Columns[1].HeaderText = "Bill Date";
			DataGridView9.Columns[2].HeaderText = "Mem Code";
			DataGridView9.Columns[3].HeaderText = "Mem.Name";
			DataGridView9.Columns[4].HeaderText = "Period";
			DataGridView9.Columns[5].HeaderText = "Interest";
			DataGridView9.Columns[6].HeaderText = "Principal";
			DataGridView9.Columns[7].HeaderText = "Total";
			DataGridView9.Columns[8].HeaderText = "Due Date";
			DataGridView9.Columns[9].HeaderText = "Particular1";
			DataGridView9.Columns[10].HeaderText = "Particular2";
			DataGridView9.ClearSelection();
			DataGridView9.Columns[32].HeaderText = "Interest";
			DataGridView9.Columns[33].HeaderText = "Total Bill";
			DataGridView9.Columns[34].HeaderText = "Arr. Principle";
			DataGridView9.Columns[35].HeaderText = "Arr. Interest";
			DataGridView9.Columns[36].HeaderText = "Arr. Total";
			DataGridView9.Columns[37].HeaderText = "Total Dues";
			int num5 = DataGridView9.RowCount - 1;
			num2 = 0;
			while (true)
			{
				int num6 = num2;
				int num4 = num5;
				if (num6 > num4)
				{
					break;
				}
				int num7 = Conversions.ToInteger(DataGridView9.Rows[num2].Cells[0].Value);
				int num8 = 11;
				int num9 = DataGridView4.RowCount - 1;
				int num10 = 0;
				while (true)
				{
					int num11 = num10;
					num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num10].Cells[8].Value, (object)num7, false))
					{
						int num12 = DataGridView3.RowCount - 1;
						int num13 = 0;
						while (true)
						{
							int num14 = num13;
							num4 = num12;
							if (num14 > num4)
							{
								break;
							}
							if (Operators.CompareString(DataGridView4.Rows[num10].Cells[3].Value.ToString().Trim(), DataGridView3.Rows[num13].Cells[0].Value.ToString().Trim(), false) == 0)
							{
								DataGridView9.Rows[num2].Cells[num8 + 27].Value = DataGridView3.Rows[num13].Cells[2].Value.ToString().Trim();
								if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
								{
									DataGridView9.Rows[num2].Cells[num8].Value = Math.Round(Conversion.Val(Operators.NegateObject(DataGridView4.Rows[num10].Cells[14].Value)), 2);
								}
								if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
								{
									DataGridView9.Rows[num2].Cells[num8].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView4.Rows[num10].Cells[14].Value)), 2);
								}
								num8++;
							}
							num13++;
						}
					}
					num10++;
				}
				num2++;
			}
			int num15 = DataGridView9.RowCount - 1;
			num2 = 0;
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			while (true)
			{
				int num16 = num2;
				int num4 = num15;
				if (num16 > num4)
				{
					break;
				}
				double num17 = 0.0;
				double num18 = 0.0;
				int num19 = MyProject.Forms.frmConstantGrid.DataGridViewMember.RowCount - 1;
				int num20 = 0;
				while (true)
				{
					int num21 = num20;
					num4 = num19;
					if (num21 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num20].Cells[7].Value, DataGridView9.Rows[num2].Cells[2].Value, false))
					{
						num22 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num20].Cells[28].Value);
						num23 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num20].Cells[29].Value);
						num24 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num20].Cells[28].Value);
						num25 = Conversions.ToDouble(MyProject.Forms.frmConstantGrid.DataGridViewMember.Rows[num20].Cells[29].Value);
					}
					num20++;
				}
				int num26 = DataGridView5.RowCount - 1;
				int num27 = 0;
				while (true)
				{
					int num28 = num27;
					num4 = num26;
					if (num28 > num4)
					{
						break;
					}
					GeneralValidation generalValidation = new GeneralValidation();
					if (!generalValidation.VdateLower(Conversions.ToDate(DataGridView5.Rows[num27].Cells[8].Value), Conversions.ToDate(DataGridView9.Rows[num2].Cells[1].Value)) && !((Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), lblType.Text.Trim(), false) == 0) & (Operators.CompareString(DataGridView5.Rows[num27].Cells[7].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[0].Value.ToString().Trim(), false) == 0)) && Operators.CompareString(DataGridView5.Rows[num27].Cells[10].Value.ToString().Trim(), DataGridView9.Rows[num2].Cells[2].Value.ToString().Trim(), false) == 0)
					{
						if ((Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MBil", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MDbn", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MCrn", false) == 0))
						{
							num17 = Conversions.ToDouble(Operators.AddObject((object)num17, DataGridView5.Rows[num27].Cells[11].Value));
							num18 = Conversions.ToDouble(Operators.AddObject((object)num18, DataGridView5.Rows[num27].Cells[12].Value));
							num25 = Conversions.ToDouble(Operators.AddObject((object)num25, DataGridView5.Rows[num27].Cells[11].Value));
							num24 = Conversions.ToDouble(Operators.AddObject((object)num24, DataGridView5.Rows[num27].Cells[12].Value));
						}
						if ((Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MRct", false) == 0) | (Operators.CompareString(DataGridView5.Rows[num27].Cells[6].Value.ToString().Trim(), "MAdj", false) == 0))
						{
							num17 = Conversions.ToDouble(Operators.SubtractObject((object)num17, DataGridView5.Rows[num27].Cells[11].Value));
							num18 = Conversions.ToDouble(Operators.SubtractObject((object)num18, DataGridView5.Rows[num27].Cells[12].Value));
							num25 = Conversions.ToDouble(Operators.SubtractObject((object)num25, DataGridView5.Rows[num27].Cells[11].Value));
							num24 = Conversions.ToDouble(Operators.SubtractObject((object)num24, DataGridView5.Rows[num27].Cells[12].Value));
						}
					}
					num27++;
				}
				DataGridView9.Rows[num2].Cells[34].Value = Math.Round(num24, 2);
				DataGridView9.Rows[num2].Cells[35].Value = Math.Round(num25, 2);
				DataGridView9.Rows[num2].Cells[36].Value = Math.Round(num23 + num22 + num18 + num17, 2);
				DataGridView9.Rows[num2].Cells[70].Value = GeneralValidation.CRupees(Operators.AddObject(Operators.AddObject(DataGridView9.Rows[num2].Cells[32].Value, DataGridView9.Rows[num2].Cells[33].Value), DataGridView9.Rows[num2].Cells[36].Value).ToString());
				if (Operators.CompareString(lblType.Text, "MCrn", false) != 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Math.Round(Conversion.Val(Operators.AddObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value, (object)(num24 + num25))), 2);
				}
				if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
				{
					DataGridView9.Rows[num2].Cells[37].Value = Operators.AddObject(Operators.NegateObject(DataGridView9.Rows[num2].Cells[12 + DataGridView3.RowCount].Value), (object)(num24 + num25));
				}
				num2++;
			}
			vRecCheck = DataGridView9.RowCount - 1;
			DataSet result = default(DataSet);
			return result;
		}
	}

	public DataSet MailBill()
	{
		//IL_185f: Unknown result type (might be due to invalid IL or missing references)
		//IL_139f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a6: Expected O, but got Unknown
		//IL_13a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ad: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("C1");
		dataTable2.Columns.Add("C2");
		dataTable2.Columns.Add("C3");
		dataTable2.Columns.Add("C4");
		dataTable2.Columns.Add("C5");
		dataTable2.Columns.Add("C6");
		dataTable2.Columns.Add("C7");
		dataTable2.Columns.Add("C8");
		dataTable2.Columns.Add("C9");
		dataTable2.Columns.Add("C10");
		dataTable2.Columns.Add("C11");
		dataTable2.Columns.Add("C12");
		dataTable2.Columns.Add("C13");
		dataTable2.Columns.Add("C14");
		dataTable2.Columns.Add("C15");
		dataTable2.Columns.Add("C16");
		dataTable2.Columns.Add("C17");
		dataTable2.Columns.Add("C18");
		dataTable2.Columns.Add("C19");
		dataTable2.Columns.Add("C20");
		dataTable2.Columns.Add("C21");
		dataTable2.Columns.Add("C22");
		dataTable2.Columns.Add("C23");
		dataTable2.Columns.Add("C24");
		dataTable2.Columns.Add("C25");
		dataTable2.Columns.Add("C26");
		dataTable2.Columns.Add("C27");
		dataTable2.Columns.Add("C28");
		dataTable2.Columns.Add("C29");
		dataTable2.Columns.Add("C30");
		dataTable2.Columns.Add("C31");
		dataTable2.Columns.Add("C32");
		dataTable2.Columns.Add("C33");
		dataTable2.Columns.Add("C34");
		dataTable2.Columns.Add("C35");
		dataTable2.Columns.Add("C36");
		dataTable2.Columns.Add("C37");
		dataTable2.Columns.Add("C38");
		dataTable2.Columns.Add("H1");
		dataTable2.Columns.Add("H2");
		dataTable2.Columns.Add("H3");
		dataTable2.Columns.Add("H4");
		dataTable2.Columns.Add("H5");
		dataTable2.Columns.Add("H6");
		dataTable2.Columns.Add("H7");
		dataTable2.Columns.Add("H8");
		dataTable2.Columns.Add("H9");
		dataTable2.Columns.Add("H10");
		dataTable2.Columns.Add("H11");
		dataTable2.Columns.Add("H12");
		dataTable2.Columns.Add("H13");
		dataTable2.Columns.Add("H14");
		dataTable2.Columns.Add("H15");
		dataTable2.Columns.Add("H16");
		dataTable2.Columns.Add("H17");
		dataTable2.Columns.Add("H18");
		dataTable2.Columns.Add("H19");
		dataTable2.Columns.Add("H20");
		dataTable2.Columns.Add("H21");
		dataTable2.Columns.Add("C60");
		dataTable2.Columns.Add("C61");
		dataTable2.Columns.Add("C62");
		dataTable2.Columns.Add("C63");
		dataTable2.Columns.Add("C64");
		dataTable2.Columns.Add("C65");
		dataTable2.Columns.Add("C66");
		dataTable2.Columns.Add("C67");
		dataTable2.Columns.Add("C68");
		dataTable2.Columns.Add("C69");
		dataTable2.Columns.Add("C70");
		dataTable2.Columns.Add("C71");
		dataTable2.Columns.Add("C72");
		dataTable2.Columns.Add("C73");
		dataTable2.Columns.Add("C74");
		dataTable2 = null;
		foreach (DataGridViewRow item in (IEnumerable)DataGridView9.Rows)
		{
			dataTable.Rows.Add(RuntimeHelpers.GetObjectValue(item.Cells["C1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C22"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C23"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C24"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C25"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C26"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C27"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C28"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C29"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C30"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C31"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C32"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C33"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C34"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C35"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C36"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C37"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C38"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H1"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H2"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H3"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H4"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H5"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H6"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H7"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H8"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H9"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H10"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H11"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H12"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H13"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H14"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H15"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H16"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H17"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H18"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H19"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H20"].Value), RuntimeHelpers.GetObjectValue(item.Cells["H21"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C60"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C61"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C62"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C63"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C64"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C65"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C66"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C67"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C68"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C69"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C70"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C71"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C72"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C73"].Value), RuntimeHelpers.GetObjectValue(item.Cells["C74"].Value));
		}
		ReportDocument val = (ReportDocument)(object)new CReportBillFullPage21head();
		if (rb2.Checked)
		{
			lblDateFrom.Text = MyProject.Forms.frmDigPeriodRange.mtxtDateFrom.Text;
			lblDateTo.Text = MyProject.Forms.frmDigPeriodRange.mtxtDateTo.Text;
		}
		else
		{
			lblDateFrom.Text = Strings.Mid(Constant.socFYSTART.ToString(), 1, 10);
			lblDateTo.Text = Strings.Mid(Constant.socFYEND.ToString(), 1, 10);
		}
		val.SetDataSource(dataTable);
		val.SetParameterValue("SocietyName", (object)Constant.societyname);
		val.SetParameterValue("t1", (object)DataGridView8.Rows[0].Cells[2].Value.ToString().Trim());
		val.SetParameterValue("t2", (object)DataGridView8.Rows[0].Cells[18].Value.ToString().Trim());
		val.SetParameterValue("t3", (object)DataGridView8.Rows[0].Cells[23].Value.ToString().Trim());
		val.SetParameterValue("t4", (object)DataGridView8.Rows[0].Cells[24].Value.ToString().Trim());
		val.SetParameterValue("t5", (object)DataGridView8.Rows[0].Cells[11].Value.ToString().Trim());
		val.SetParameterValue("t6", (object)DataGridView8.Rows[0].Cells[13].Value.ToString().Trim());
		val.SetParameterValue("t7", (object)DataGridView8.Rows[0].Cells[14].Value.ToString().Trim());
		val.SetParameterValue("t8", (object)DataGridView8.Rows[0].Cells[26].Value.ToString().Trim());
		val.SetParameterValue("t9", (object)DataGridView8.Rows[0].Cells[27].Value.ToString().Trim());
		val.SetParameterValue("t10", (object)"BILL");
		val.SetParameterValue("t11", (object)"Yes");
		val.SetParameterValue("t12", (object)"Yes");
		val.SetParameterValue("t13", (object)DataGridView8.Rows[0].Cells[28].Value.ToString().Trim());
		val.SetParameterValue("t14", (object)DataGridView8.Rows[0].Cells[29].Value.ToString().Trim());
		val.SetParameterValue("t15", (object)DataGridView8.Rows[0].Cells[30].Value.ToString().Trim());
		val.SetParameterValue("t16", (object)DataGridView8.Rows[0].Cells[31].Value.ToString().Trim());
		val.SetParameterValue("t18", (object)DataGridView8.Rows[0].Cells[33].Value.ToString().Trim());
		val.SetParameterValue("PBldg", (object)cmbBldg.Text.Trim());
		if (Operators.CompareString(lblType.Text, "MBil", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Bill No. ");
		}
		if (Operators.CompareString(lblType.Text, "MDbn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Dr.Note No.");
		}
		if (Operators.CompareString(lblType.Text, "MCrn", false) == 0)
		{
			val.SetParameterValue("PType", (object)"Cr.Note No.");
		}
		MyProject.Forms.frmCRShow.CrystalReportViewer1.ReportSource = val;
		try
		{
			DiskFileDestinationOptions val2 = new DiskFileDestinationOptions();
			PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
			if (DataGridView9.RowCount > 0)
			{
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("/", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("\\", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("*", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace(":", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("?", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("<", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace(">", "__");
				DataGridView9.Rows[0].Cells[59].Value = DataGridView9.Rows[0].Cells[59].Value.ToString().Replace("|", "__");
				val2.DiskFileName = Constant.socDataPath.Trim() + "\\pdfemail\\" + DataGridView9.Rows[0].Cells[59].Value.ToString().Trim() + "MemberBill.pdf";
				ExportOptions exportOptions = val.ExportOptions;
				ExportOptions val3 = exportOptions;
				val3.ExportDestinationType = (ExportDestinationType)1;
				val3.ExportFormatType = (ExportFormatType)5;
				val3.DestinationOptions = val2;
				val3.FormatOptions = formatOptions;
				val3 = null;
				val.Export();
				cEmail cEmail2 = new cEmail();
				cEmail2.Main(val2.DiskFileName, btext, mailidpassword, mailidfrom, mailidto, mailidto1, mailidto2, vMailIdNo, txtSubject.Text);
				if (Operators.CompareString(lblMailError.Text, "Yes", false) == 0)
				{
					dt1.Rows.Add(DataGridView9.Rows[0].Cells[59].Value.ToString().Trim(), mailidto, "Failed");
				}
				else
				{
					dt1.Rows.Add(DataGridView9.Rows[0].Cells[59].Value.ToString().Trim(), mailidto, "Sent");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.ToString(), (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSelectAll_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DataGridView2.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DataGridView2.Rows[num2].Cells[0].Value = true;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbReportType_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			Rb1.Focus();
		}
	}

	private void Rb1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbBldg.Focus();
		}
	}

	private void rb2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbBldg.Focus();
		}
	}

	private void cmbBldg_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtSubject.Focus();
		}
	}

	private void txtSubject_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtbody.Focus();
		}
	}

	private void txtbody_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnEmail.Focus();
		}
	}
}
