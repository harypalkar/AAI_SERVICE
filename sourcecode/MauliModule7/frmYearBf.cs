using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmYearBf : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("mtxtDateTo")]
	private MaskedTextBox _mtxtDateTo;

	[AccessedThroughProperty("mtxtDateFrom")]
	private MaskedTextBox _mtxtDateFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbMemberBalance")]
	private ComboBox _cmbMemberBalance;

	[AccessedThroughProperty("cmbAccountBalance")]
	private ComboBox _cmbAccountBalance;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("grpvisible")]
	private GroupBox _grpvisible;

	[AccessedThroughProperty("pb1")]
	private ProgressBar _pb1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("lblAccountMainId")]
	private Label _lblAccountMainId;

	[AccessedThroughProperty("lblAccountId")]
	private Label _lblAccountId;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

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

	internal virtual MaskedTextBox mtxtDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _mtxtDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = mtxtDateTo_KeyDown;
			EventHandler value3 = mtxtDateTo_GotFocus;
			EventHandler value4 = mtxtDateTo_Validated;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.KeyDown -= value2;
				_mtxtDateTo.GotFocus -= value3;
				_mtxtDateTo.Validated -= value4;
			}
			_mtxtDateTo = value;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.KeyDown += value2;
				_mtxtDateTo.GotFocus += value3;
				_mtxtDateTo.Validated += value4;
			}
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
			EventHandler value2 = mtxtDateFrom_Validated;
			KeyEventHandler value3 = mtxtDateFrom_KeyDown;
			EventHandler value4 = mtxtDateFrom_GotFocus;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.Validated -= value2;
				_mtxtDateFrom.KeyDown -= value3;
				_mtxtDateFrom.GotFocus -= value4;
			}
			_mtxtDateFrom = value;
			if (_mtxtDateFrom != null)
			{
				_mtxtDateFrom.Validated += value2;
				_mtxtDateFrom.KeyDown += value3;
				_mtxtDateFrom.GotFocus += value4;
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

	internal virtual ComboBox cmbMemberBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMemberBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbMemberBalance_KeyDown;
			if (_cmbMemberBalance != null)
			{
				_cmbMemberBalance.KeyDown -= value2;
			}
			_cmbMemberBalance = value;
			if (_cmbMemberBalance != null)
			{
				_cmbMemberBalance.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbAccountBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbAccountBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbAccountBalance_KeyDown;
			if (_cmbAccountBalance != null)
			{
				_cmbAccountBalance.KeyDown -= value2;
			}
			_cmbAccountBalance = value;
			if (_cmbAccountBalance != null)
			{
				_cmbAccountBalance.KeyDown += value2;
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

	internal virtual Label lblAccountMainId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountMainId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountMainId = value;
		}
	}

	internal virtual Label lblAccountId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccountId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccountId = value;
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

	[DebuggerNonUserCode]
	public frmYearBf()
	{
		base.KeyDown += frmYearBf_KeyDown;
		base.Load += frmYearBf_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmYearBf));
		this.btnOk = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.mtxtDateTo = new System.Windows.Forms.MaskedTextBox();
		this.mtxtDateFrom = new System.Windows.Forms.MaskedTextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbMemberBalance = new System.Windows.Forms.ComboBox();
		this.cmbAccountBalance = new System.Windows.Forms.ComboBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.grpvisible = new System.Windows.Forms.GroupBox();
		this.DataGridView7 = new System.Windows.Forms.DataGridView();
		this.DataGridView6 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		this.DataGridView8 = new System.Windows.Forms.DataGridView();
		this.lblAccountMainId = new System.Windows.Forms.Label();
		this.lblAccountId = new System.Windows.Forms.Label();
		this.DataGridView9 = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpvisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).BeginInit();
		this.SuspendLayout();
		this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnOk;
		System.Drawing.Point location = new System.Drawing.Point(55, 290);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnOk.TabIndex = 4;
		this.btnOk.Text = "O&k";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(160, 290);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnCancel.TabIndex = 5;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(25, 138);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(130, 16);
		label2.Size = size;
		this.Label1.TabIndex = 8;
		this.Label1.Text = "C/f Member Balance";
		this.mtxtDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateTo.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.mtxtDateTo;
		location = new System.Drawing.Point(215, 72);
		maskedTextBox.Location = location;
		this.mtxtDateTo.Mask = "00/00/0000";
		this.mtxtDateTo.Name = "mtxtDateTo";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.mtxtDateTo;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox2.Size = size;
		this.mtxtDateTo.TabIndex = 1;
		this.mtxtDateTo.ValidatingType = typeof(System.DateTime);
		this.mtxtDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.mtxtDateFrom.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.mtxtDateFrom;
		location = new System.Drawing.Point(89, 72);
		maskedTextBox3.Location = location;
		this.mtxtDateFrom.Mask = "00/00/0000";
		this.mtxtDateFrom.Name = "mtxtDateFrom";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.mtxtDateFrom;
		size = new System.Drawing.Size(77, 22);
		maskedTextBox4.Size = size;
		this.mtxtDateFrom.TabIndex = 0;
		this.mtxtDateFrom.ValidatingType = typeof(System.DateTime);
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(172, 72);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(25, 16);
		label4.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "To";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(26, 75);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(39, 16);
		label6.Size = size;
		this.Label3.TabIndex = 10;
		this.Label3.Text = "From";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(15, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 13);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 13;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(25, 165);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(128, 16);
		label8.Size = size;
		this.Label4.TabIndex = 16;
		this.Label4.Text = "C/f Account Balance";
		this.cmbMemberBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbMemberBalance.FormattingEnabled = true;
		this.cmbMemberBalance.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbMemberBalance;
		location = new System.Drawing.Point(195, 133);
		comboBox.Location = location;
		this.cmbMemberBalance.Name = "cmbMemberBalance";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbMemberBalance;
		size = new System.Drawing.Size(76, 24);
		comboBox2.Size = size;
		this.cmbMemberBalance.TabIndex = 2;
		this.cmbMemberBalance.Text = "No";
		this.cmbAccountBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbAccountBalance.FormattingEnabled = true;
		this.cmbAccountBalance.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbAccountBalance;
		location = new System.Drawing.Point(195, 163);
		comboBox3.Location = location;
		this.cmbAccountBalance.Name = "cmbAccountBalance";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbAccountBalance;
		size = new System.Drawing.Size(76, 24);
		comboBox4.Size = size;
		this.cmbAccountBalance.TabIndex = 3;
		this.cmbAccountBalance.Text = "Yes";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(31, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 13);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 21;
		this.grpvisible.Controls.Add(this.DataGridView9);
		this.grpvisible.Controls.Add(this.lblAccountId);
		this.grpvisible.Controls.Add(this.lblAccountMainId);
		this.grpvisible.Controls.Add(this.DataGridView8);
		this.grpvisible.Controls.Add(this.DataGridView7);
		this.grpvisible.Controls.Add(this.DataGridView6);
		this.grpvisible.Controls.Add(this.DataGridView5);
		this.grpvisible.Controls.Add(this.DataGridView4);
		this.grpvisible.Controls.Add(this.DataGridView3);
		this.grpvisible.Controls.Add(this.DataGridView2);
		this.grpvisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpvisible;
		location = new System.Drawing.Point(88, 212);
		groupBox.Location = location;
		this.grpvisible.Name = "grpvisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpvisible;
		size = new System.Drawing.Size(118, 58);
		groupBox2.Size = size;
		this.grpvisible.TabIndex = 22;
		this.grpvisible.TabStop = false;
		this.grpvisible.Text = "GroupBox1";
		this.DataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView7;
		location = new System.Drawing.Point(63, 19);
		dataGridView5.Location = location;
		this.DataGridView7.Name = "DataGridView7";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView7;
		size = new System.Drawing.Size(10, 13);
		dataGridView6.Size = size;
		this.DataGridView7.TabIndex = 26;
		this.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView6;
		location = new System.Drawing.Point(47, 38);
		dataGridView7.Location = location;
		this.DataGridView6.Name = "DataGridView6";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView6;
		size = new System.Drawing.Size(10, 13);
		dataGridView8.Size = size;
		this.DataGridView6.TabIndex = 25;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(47, 19);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(10, 13);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 24;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView11 = this.DataGridView4;
		location = new System.Drawing.Point(31, 39);
		dataGridView11.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView12 = this.DataGridView4;
		size = new System.Drawing.Size(10, 13);
		dataGridView12.Size = size;
		this.DataGridView4.TabIndex = 23;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView13 = this.DataGridView3;
		location = new System.Drawing.Point(15, 39);
		dataGridView13.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView14 = this.DataGridView3;
		size = new System.Drawing.Size(10, 13);
		dataGridView14.Size = size;
		this.DataGridView3.TabIndex = 22;
		System.Windows.Forms.ProgressBar progressBar = this.pb1;
		location = new System.Drawing.Point(1, 331);
		progressBar.Location = location;
		this.pb1.Name = "pb1";
		System.Windows.Forms.ProgressBar progressBar2 = this.pb1;
		size = new System.Drawing.Size(311, 23);
		progressBar2.Size = size;
		this.pb1.TabIndex = 23;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(233, 290);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(12, 18);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(300, 16);
		label10.Size = size;
		this.Label5.TabIndex = 84;
		this.Label5.Text = "Please Use Rebuild before use this option";
		this.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView15 = this.DataGridView8;
		location = new System.Drawing.Point(63, 38);
		dataGridView15.Location = location;
		this.DataGridView8.Name = "DataGridView8";
		System.Windows.Forms.DataGridView dataGridView16 = this.DataGridView8;
		size = new System.Drawing.Size(10, 13);
		dataGridView16.Size = size;
		this.DataGridView8.TabIndex = 27;
		this.lblAccountMainId.AutoSize = true;
		this.lblAccountMainId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblAccountMainId;
		location = new System.Drawing.Point(79, 18);
		label11.Location = location;
		this.lblAccountMainId.Name = "lblAccountMainId";
		System.Windows.Forms.Label label12 = this.lblAccountMainId;
		size = new System.Drawing.Size(15, 16);
		label12.Size = size;
		this.lblAccountMainId.TabIndex = 85;
		this.lblAccountMainId.Text = "0";
		this.lblAccountId.AutoSize = true;
		this.lblAccountId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblAccountId;
		location = new System.Drawing.Point(79, 35);
		label13.Location = location;
		this.lblAccountId.Name = "lblAccountId";
		System.Windows.Forms.Label label14 = this.lblAccountId;
		size = new System.Drawing.Size(15, 16);
		label14.Size = size;
		this.lblAccountId.TabIndex = 86;
		this.lblAccountId.Text = "0";
		this.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView17 = this.DataGridView9;
		location = new System.Drawing.Point(99, 19);
		dataGridView17.Location = location;
		this.DataGridView9.Name = "DataGridView9";
		System.Windows.Forms.DataGridView dataGridView18 = this.DataGridView9;
		size = new System.Drawing.Size(10, 13);
		dataGridView18.Size = size;
		this.DataGridView9.TabIndex = 87;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(317, 366);
		this.ClientSize = size;
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.pb1);
		this.Controls.Add(this.grpvisible);
		this.Controls.Add(this.cmbAccountBalance);
		this.Controls.Add(this.cmbMemberBalance);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.mtxtDateTo);
		this.Controls.Add(this.mtxtDateFrom);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmYearBf";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Last Year Balance Forward";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpvisible.ResumeLayout(false);
		this.grpvisible.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView9).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmYearBf_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmYearBf_Load(object sender, EventArgs e)
	{
		grpvisible.Visible = false;
		checked
		{
			mtxtDateFrom.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(Strings.Len(Constant.socFYSTART.Day.ToString()) == 1, (object)("0" + Constant.socFYSTART.Day), (object)Constant.socFYSTART.Day.ToString()), (object)"/"), Interaction.IIf(Strings.Len(Constant.socFYSTART.Month.ToString()) == 1, (object)("0" + Constant.socFYSTART.Month), (object)Constant.socFYSTART.Month.ToString())), (object)"/"), (object)(Constant.socFYSTART.Year - 1).ToString()));
			mtxtDateTo.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(Strings.Len(Constant.socFYEND.Day.ToString()) == 1, (object)("0" + Constant.socFYEND.Day), (object)Constant.socFYEND.Day.ToString()), (object)"/"), Interaction.IIf(Strings.Len(Constant.socFYEND.Month.ToString()) == 1, (object)("0" + Constant.socFYEND.Month), (object)Constant.socFYEND.Month.ToString())), (object)"/"), (object)(Constant.socFYEND.Year - 1).ToString()));
		}
	}

	private void mtxtDateFrom_GotFocus(object sender, EventArgs e)
	{
		mtxtDateFrom.Select(0, 0);
	}

	private void mtxtDateFrom_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDateFrom.Text.ToString()))
		{
			mtxtDateFrom.Focus();
		}
	}

	private void mtxtDateTo_GotFocus(object sender, EventArgs e)
	{
		mtxtDateTo.Select(0, 0);
	}

	private void mtxtDateTo_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbMemberBalance.Focus();
		}
	}

	private void mtxtDateTo_Validated(object sender, EventArgs e)
	{
		GeneralValidation generalValidation = new GeneralValidation();
		if (!generalValidation.Vdate(mtxtDateTo.Text.ToString()))
		{
			mtxtDateTo.Focus();
		}
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		//IL_267c: Unknown result type (might be due to invalid IL or missing references)
		MyProject.Forms.SocietyBfDialog.ShowDialog();
		checked
		{
			if ((Conversions.ToDouble(MyProject.Forms.SocietyBfDialog.lblResult.Text) == 1.0) & (Operators.CompareString(MyProject.Forms.SocietyBfDialog.txtDeletePassword.Text, "MSC", false) == 0))
			{
				string text = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateFrom.Text))).Trim() + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateTo.Text))).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
				string text2 = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateFrom.Text))).Trim() + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateTo.Text))).Trim() + ".accdb";
				mtxtDateFrom.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDateFrom.Text);
				mtxtDateTo.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDateTo.Text);
				if (File.Exists(Constant.socDataPath + text2))
				{
					pb1.Value = 0;
					OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + text);
					OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
					string cmdText = default(string);
					OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection2);
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpMainId, SocGroup.GrpPrimaryId, SocGroup.GrpType, SocGroup.GrpPrimaryName FROM SocGroup ORDER BY SocGroup.SocGroupId", oleDbConnection);
					DataTable dataTable = new DataTable("SocTran");
					oleDbDataAdapter.Fill(dataTable);
					DataGridView4.DataSource = dataTable;
					DataGridView4.ReadOnly = true;
					DataGridView4.RowHeadersVisible = false;
					DataGridView4.AllowUserToAddRows = false;
					oleDbConnection.Close();
					OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocGroup.SocGroupId, SocGroup.GrpName, SocGroup.GrpMainId, SocGroup.GrpPrimaryId, SocGroup.GrpType, SocGroup.GrpPrimaryName FROM SocGroup ORDER BY SocGroup.SocGroupId", oleDbConnection2);
					DataTable dataTable2 = new DataTable("SocTran");
					oleDbDataAdapter2.Fill(dataTable2);
					DataGridView5.DataSource = dataTable2;
					DataGridView5.ReadOnly = true;
					DataGridView5.RowHeadersVisible = false;
					DataGridView5.AllowUserToAddRows = false;
					oleDbConnection.Close();
					int num = 0;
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
						num = 0;
						int num6 = DataGridView5.RowCount - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							num5 = num6;
							if (num8 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView4.Rows[num3].Cells[3].Value, DataGridView5.Rows[num7].Cells[3].Value, false))
							{
								num = 1;
							}
							num7++;
						}
						if (num == 0)
						{
							DataGridView4.Rows[num3].Cells[5].Value = DataGridView4.Rows[num3].Cells[5].Value.ToString().Replace("'", "''");
							DataGridView4.Rows[num3].Cells[1].Value = DataGridView4.Rows[num3].Cells[1].Value.ToString().Replace("'", "''");
							cmdText = "Insert Into SocGroup (SocGroupId, GrpName, GrpMainId , GrpPrimaryId, GrpType, GrpPrimaryName) values ('" + DataGridView4.Rows[num3].Cells[0].Value.ToString() + "','" + DataGridView4.Rows[num3].Cells[1].Value.ToString() + "','" + DataGridView4.Rows[num3].Cells[2].Value.ToString() + "','" + DataGridView4.Rows[num3].Cells[3].Value.ToString() + "','" + DataGridView4.Rows[num3].Cells[4].Value.ToString() + "','" + DataGridView4.Rows[num3].Cells[5].Value.ToString() + "')";
						}
						else
						{
							DataGridView4.Rows[num3].Cells[5].Value = DataGridView4.Rows[num3].Cells[5].Value.ToString().Replace("'", "''");
							DataGridView4.Rows[num3].Cells[1].Value = DataGridView4.Rows[num3].Cells[1].Value.ToString().Replace("'", "''");
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocGroup set GrpName = '" + DataGridView4.Rows[num3].Cells[1].Value.ToString(), "', GrpPrimaryName = '"), DataGridView4.Rows[num3].Cells[5].Value.ToString()), "' where SocGroupId ="), DataGridView4.Rows[num3].Cells[0].Value), (object)""));
						}
						oleDbCommand = new OleDbCommand(cmdText, oleDbConnection2);
						oleDbConnection2.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection2.Close();
						num3++;
					}
					OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccount.SocAccId, SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccountMain.SocSubGroupId, SocAccountMain.SocGroupId, SocAccountMain.GrpMainId, SocAccount.AccName, SocAccount.AccName1, SocAccount.AccName2, SocAccount.Op_Bal, SocAccount.Tr_Db, SocAccount.Tr_Cr, SocAccount.Cl_Bal, SocAccount.Pr_Bal, SocAccount.AccAdd, SocAccount.AccPAN, SocAccount.AccTAN, SocAccount.AccSTAX, SocAccount.AccVAT, SocAccount.AccContact, SocAccount.AccEmail FROM SocAccount INNER JOIN SocAccountMain ON SocAccount.SocAccountMainId = SocAccountMain.SocAccountMainId ORDER BY SocAccount.AccCode", oleDbConnection);
					DataTable dataTable3 = new DataTable("SocTran");
					oleDbDataAdapter3.Fill(dataTable3);
					DataGridView6.DataSource = dataTable3;
					DataGridView6.ReadOnly = true;
					DataGridView6.RowHeadersVisible = false;
					DataGridView6.AllowUserToAddRows = false;
					oleDbConnection.Close();
					OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocAccount.SocAccId, SocAccount.SocAccountMainId, SocAccount.AccCode, SocAccount.AccName, SocAccount.AccName1, SocAccount.AccName2, SocAccount.Op_Bal, SocAccount.Tr_Db, SocAccount.Tr_Cr, SocAccount.Cl_Bal, SocAccount.Pr_Bal, SocAccount.AccAdd, SocAccount.AccPAN, SocAccount.AccTAN, SocAccount.AccSTAX, SocAccount.AccVAT, SocAccount.AccContact, SocAccount.AccEmail FROM SocAccount ORDER BY SocAccount.AccCode", oleDbConnection2);
					DataTable dataTable4 = new DataTable("SocTran");
					oleDbDataAdapter4.Fill(dataTable4);
					DataGridView7.DataSource = dataTable4;
					DataGridView7.ReadOnly = true;
					DataGridView7.RowHeadersVisible = false;
					DataGridView7.AllowUserToAddRows = false;
					oleDbConnection.Close();
					int num9 = DataGridView6.RowCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num5 = num9;
						if (num11 > num5)
						{
							break;
						}
						num = 0;
						int num12 = DataGridView7.RowCount - 1;
						int num13 = 0;
						while (true)
						{
							int num14 = num13;
							num5 = num12;
							if (num14 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView6.Rows[num10].Cells[2].Value, DataGridView7.Rows[num13].Cells[2].Value, false))
							{
								num = ((Operators.CompareString(DataGridView6.Rows[num10].Cells[8].Value.ToString().Trim(), DataGridView7.Rows[num13].Cells[3].Value.ToString().Trim(), false) != 0) ? 1 : 2);
							}
							num13++;
						}
						if (num == 2)
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAccountMain set SocSubGroupId = '", DataGridView6.Rows[num10].Cells[5].Value), (object)"', SocGroupId = '"), DataGridView6.Rows[num10].Cells[6].Value), (object)"', GrpMainId = '"), DataGridView6.Rows[num10].Cells[7].Value), (object)"'  where SocAccountMainId ="), (object)Conversion.Val(DataGridView6.Rows[num10].Cells[3].Value.ToString())), (object)""));
							OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand2.ExecuteNonQuery();
							oleDbConnection2.Close();
						}
						if (num == 0)
						{
							DataGridView6.Rows[num10].Cells[2].Value = DataGridView6.Rows[num10].Cells[2].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[8].Value = DataGridView6.Rows[num10].Cells[8].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[9].Value = DataGridView6.Rows[num10].Cells[9].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[10].Value = DataGridView6.Rows[num10].Cells[10].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[16].Value = DataGridView6.Rows[num10].Cells[16].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[17].Value = DataGridView6.Rows[num10].Cells[17].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[18].Value = DataGridView6.Rows[num10].Cells[18].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[19].Value = DataGridView6.Rows[num10].Cells[19].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[20].Value = DataGridView6.Rows[num10].Cells[20].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[21].Value = DataGridView6.Rows[num10].Cells[21].Value.ToString().Replace("'", "''");
							DataGridView6.Rows[num10].Cells[22].Value = DataGridView6.Rows[num10].Cells[22].Value.ToString().Replace("'", "''");
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocAccountMain (SocAccountType, SocSubGroupId, SocGroupId, GrpMainId) values (1,'", DataGridView6.Rows[num10].Cells[5].Value), (object)"','"), DataGridView6.Rows[num10].Cells[6].Value), (object)"','"), DataGridView6.Rows[num10].Cells[7].Value), (object)"')"));
							OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand3.ExecuteNonQuery();
							oleDbConnection2.Close();
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"Insert Into SocAccount (AccCode, AccName, AccName1, AccName2, Op_Bal, Tr_Db, Tr_Cr, Cl_Bal, Pr_Bal, AccAdd, AccPAN, AccTAN, AccSTAX, AccVAT, AccContact, AccEmail ) values ('", DataGridView6.Rows[num10].Cells[2].Value), (object)"','"), DataGridView6.Rows[num10].Cells[8].Value), (object)"','"), DataGridView6.Rows[num10].Cells[9].Value), (object)"','"), DataGridView6.Rows[num10].Cells[10].Value), (object)"',0,0,0,0,0,'"), DataGridView6.Rows[num10].Cells[16].Value), (object)"','"), DataGridView6.Rows[num10].Cells[17].Value), (object)"','"), DataGridView6.Rows[num10].Cells[18].Value), (object)"','"), DataGridView6.Rows[num10].Cells[19].Value), (object)"','"), DataGridView6.Rows[num10].Cells[20].Value), (object)"','"), DataGridView6.Rows[num10].Cells[21].Value), (object)"','"), DataGridView6.Rows[num10].Cells[22].Value), (object)"')"));
							OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand4.ExecuteNonQuery();
							oleDbConnection2.Close();
							OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT * FROM SocAccountMain order by SocAccountMainId asc", oleDbConnection2);
							DataTable dataTable5 = new DataTable("SocAccountMain");
							oleDbDataAdapter5.Fill(dataTable5);
							DataGridView8.DataSource = dataTable5;
							lblAccountMainId.Text = Conversions.ToString((from DataGridViewRow T in DataGridView8.Rows
								select Conversions.ToInteger(T.Cells["SocAccountMainId"].Value)).Max());
							OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT * FROM SocAccount order by SocAccId asc", oleDbConnection2);
							DataTable dataTable6 = new DataTable("SocAccount");
							oleDbDataAdapter6.Fill(dataTable6);
							DataGridView9.DataSource = dataTable6;
							lblAccountId.Text = Conversions.ToString((from DataGridViewRow T in DataGridView9.Rows
								select Conversions.ToInteger(T.Cells["SocAccId"].Value)).Max());
							cmdText = "update SocAccount set SocAccountMainId = " + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + " where SocAccId =" + Conversions.ToString(Conversion.Val(lblAccountId.Text.Trim())) + "";
							oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand4.ExecuteNonQuery();
							oleDbConnection2.Close();
							cmdText = "Insert Into SocDescRep (AccId) values (" + Conversions.ToString(Conversion.Val(lblAccountMainId.Text.Trim())) + ")";
							oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand4.ExecuteNonQuery();
							oleDbConnection2.Close();
						}
						num10++;
					}
					OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccountMain.GrpMainId, SocAccount.AccCode, SocAccount.Op_Bal, SocMember.MemCode, SocMember.Op_Prin, SocMember.Op_Int, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount, SocAccount.AccName FROM ((SocAccountMain LEFT JOIN SocTran ON SocAccountMain.SocAccountMainId = SocTran.SocAccountMainId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId GROUP BY SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccountMain.GrpMainId, SocAccount.AccCode, SocAccount.Op_Bal, SocMember.MemCode, SocMember.Op_Prin, SocMember.Op_Int, SocAccount.AccName", oleDbConnection);
					DataTable dataTable7 = new DataTable("SocAccountMain");
					oleDbDataAdapter7.Fill(dataTable7);
					DataGridView1.DataSource = dataTable7;
					DataGridView1.ReadOnly = true;
					DataGridView1.RowHeadersVisible = false;
					DataGridView1.AllowUserToAddRows = false;
					oleDbConnection.Close();
					OleDbDataAdapter oleDbDataAdapter8 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranType) = 'OpBR')) GROUP BY SocTran.SocAccountMainId", oleDbConnection);
					DataTable dataTable8 = new DataTable("SocTran");
					oleDbDataAdapter8.Fill(dataTable8);
					DataGridView2.DataSource = dataTable8;
					DataGridView2.ReadOnly = true;
					DataGridView2.RowHeadersVisible = false;
					DataGridView2.AllowUserToAddRows = false;
					oleDbConnection.Close();
					OleDbDataAdapter oleDbDataAdapter9 = new OleDbDataAdapter("SELECT RctBif.MemId, SocMember.MemCode, Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif INNER JOIN (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) ON RctBif.MemId = SocAccountMain.SocAccountMainId GROUP BY RctBif.MemId, SocMember.MemCode ORDER BY RctBif.MemId", oleDbConnection);
					DataTable dataTable9 = new DataTable("RctBif");
					oleDbDataAdapter9.Fill(dataTable9);
					DataGridView3.DataSource = dataTable9;
					DataGridView3.ReadOnly = true;
					DataGridView3.RowHeadersVisible = false;
					DataGridView3.AllowUserToAddRows = false;
					oleDbConnection.Close();
					pb1.Value = 20;
					pb1.Value = 40;
					if (Operators.CompareString(cmbAccountBalance.Text, "Yes", false) == 0)
					{
						int num15 = DataGridView1.RowCount - 1;
						int num16 = 0;
						while (true)
						{
							int num17 = num16;
							int num5 = num15;
							if (num17 > num5)
							{
								break;
							}
							DataGridView1.Rows[num16].Cells[11].Value = DataGridView1.Rows[num16].Cells[11].Value.ToString().Replace("'", "''");
							cmdText = "update SocAccount set Op_Bal = 0, Pr_Bal = 0  where AccCode = '" + DataGridView1.Rows[num16].Cells[3].Value.ToString().Trim() + "'";
							oleDbCommand = new OleDbCommand(cmdText, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand.ExecuteNonQuery();
							oleDbConnection2.Close();
							num16++;
						}
					}
					int num18 = DataGridView1.RowCount - 1;
					int num19 = 0;
					while (true)
					{
						int num20 = num19;
						int num5 = num18;
						if (num20 > num5)
						{
							break;
						}
						double num21 = 0.0;
						double num22 = 0.0;
						double num23 = 0.0;
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[4].Value)))
						{
							DataGridView1.Rows[num19].Cells[4].Value = "0";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[6].Value)))
						{
							DataGridView1.Rows[num19].Cells[6].Value = "0";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[7].Value)))
						{
							DataGridView1.Rows[num19].Cells[7].Value = "0";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[8].Value)))
						{
							DataGridView1.Rows[num19].Cells[8].Value = "0";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[9].Value)))
						{
							DataGridView1.Rows[num19].Cells[9].Value = "0";
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[10].Value)))
						{
							DataGridView1.Rows[num19].Cells[10].Value = "0";
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num19].Cells[1].Value, (object)1, false))
						{
							num21 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[4].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[10].Value));
							if (Operators.CompareString(cmbAccountBalance.Text, "Yes", false) == 0)
							{
								cmdText = ((!Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num19].Cells[2].Value, (object)1, false), Operators.CompareObjectEqual(DataGridView1.Rows[num19].Cells[2].Value, (object)2, false)))) ? ("update SocAccount set Pr_Bal = " + Conversions.ToString(num21) + " where AccCode = '" + DataGridView1.Rows[num19].Cells[3].Value.ToString().Trim() + "' and AccName = '" + DataGridView1.Rows[num19].Cells[11].Value.ToString().Trim() + "'") : ("update SocAccount set Op_Bal = " + Conversions.ToString(num21) + ", Pr_Bal = " + Conversions.ToString(num21) + " where AccCode = '" + DataGridView1.Rows[num19].Cells[3].Value.ToString().Trim() + "' and AccName = '" + DataGridView1.Rows[num19].Cells[11].Value.ToString().Trim() + "'"));
								oleDbCommand = new OleDbCommand(cmdText, oleDbConnection2);
								oleDbConnection2.Open();
								oleDbCommand.ExecuteNonQuery();
								oleDbConnection2.Close();
							}
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num19].Cells[1].Value, (object)2, false))
						{
							num22 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[6].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[8].Value));
							num23 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num19].Cells[9].Value));
							if (Operators.CompareString(cmbMemberBalance.Text, "Yes", false) == 0)
							{
								cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocMember set Op_Prin = " + Conversions.ToString(num22), ", Op_Int = "), Conversions.ToString(num23)), ",Cl_Prin = "), Conversions.ToString(num22)), ", Cl_Int = "), Conversions.ToString(num23)), " where SocAccountMainId ="), DataGridView1.Rows[num19].Cells[0].Value), (object)""));
								oleDbCommand = new OleDbCommand(cmdText, oleDbConnection2);
								oleDbConnection2.Open();
								oleDbCommand.ExecuteNonQuery();
								oleDbConnection2.Close();
							}
						}
						num19++;
					}
					if (Operators.CompareString(cmbMemberBalance.Text, "Yes", false) == 0)
					{
						int num24 = DataGridView3.RowCount - 1;
						int num25 = 0;
						while (true)
						{
							int num26 = num25;
							int num5 = num24;
							if (num26 > num5)
							{
								break;
							}
							string cmdText2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update RctBif set BAmt1 = '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[2].Value)), 2)), "', BAmt2 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[3].Value)), 2))), "', BAmt3 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[4].Value)), 2))), "', BAmt4 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[5].Value)), 2))), "', BAmt5 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[6].Value)), 2))), "', BAmt6 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[7].Value)), 2))), "', BAmt7 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[8].Value)), 2))), "', BAmt8 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[9].Value)), 2))), "', BAmt9 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[10].Value)), 2))), "', BAmt10 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[11].Value)), 2))), "', BAmt11 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[12].Value)), 2))), "', BAmt12 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[13].Value)), 2))), "', BAmt13 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[14].Value)), 2))), "', BAmt14 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[15].Value)), 2))), "', BAmt15 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[16].Value)), 2))), "', BAmt16 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[17].Value)), 2))), "', BAmt17 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[18].Value)), 2))), "', BAmt18 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[19].Value)), 2))), "', BAmt19 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[20].Value)), 2))), "', BAmt20 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[21].Value)), 2))), "', BAmt21 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[22].Value)), 2))), "', BAmt22 = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[23].Value)), 2))), "', BTotal = "), "'"), Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num25].Cells[24].Value)), 2))), "' where MemId = "), DataGridView3.Rows[num25].Cells[0].Value), (object)" and Tran_Type = '(Opening)'"));
							oleDbCommand = new OleDbCommand(cmdText2, oleDbConnection2);
							oleDbConnection2.Open();
							oleDbCommand.ExecuteNonQuery();
							oleDbConnection2.Close();
							num25++;
						}
					}
					pb1.Value = 60;
					int num27 = DataGridView2.RowCount - 1;
					int num28 = 0;
					while (true)
					{
						int num29 = num28;
						int num5 = num27;
						if (num29 > num5)
						{
							break;
						}
						int num30 = DataGridView1.RowCount - 1;
						int num31 = 0;
						while (true)
						{
							int num32 = num31;
							num5 = num30;
							if (num32 > num5)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num28].Cells[0].Value, DataGridView1.Rows[num31].Cells[0].Value, false))
							{
								cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Op_Bal = Op_Bal - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num28].Cells[1].Value))), ", Pr_Bal = Pr_Bal - "), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num28].Cells[1].Value)))), " where SocAccountMainId ="), DataGridView2.Rows[num28].Cells[0].Value), (object)""));
								oleDbCommand = new OleDbCommand(cmdText, oleDbConnection2);
								oleDbConnection2.Open();
								oleDbCommand.ExecuteNonQuery();
								oleDbConnection2.Close();
							}
							num31++;
						}
						num28++;
					}
					pb1.Value = 80;
					Constant.societyname = Constant.societyname.ToString().Replace("'", "''");
					pb1.Value = 95;
				}
				Close();
				MyProject.Forms.frmMenu.Close();
			}
			else if ((Conversions.ToDouble(MyProject.Forms.SocietyBfDialog.lblResult.Text) == 1.0) & (Operators.CompareString(MyProject.Forms.SocietyBfDialog.txtDeletePassword.Text, "MSC", false) != 0))
			{
				Interaction.MsgBox((object)"Wrong Password", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	public DataSet CommaConvert()
	{
		DataSet result = default(DataSet);
		return result;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void mtxtDateFrom_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			mtxtDateTo.Focus();
		}
	}

	private void cmbAccountBalance_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}

	private void cmbMemberBalance_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbAccountBalance.Focus();
		}
	}
}
