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
public class frmSocLockInfo : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("btnModify")]
	private Button _btnModify;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblSrno")]
	private Label _lblSrno;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("grpPasswordChange")]
	private GroupBox _grpPasswordChange;

	[AccessedThroughProperty("btnCancle")]
	private Button _btnCancle;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtNewPassword")]
	private TextBox _txtNewPassword;

	[AccessedThroughProperty("txtOldPasswordMatch")]
	private TextBox _txtOldPasswordMatch;

	[AccessedThroughProperty("txtOldPassword")]
	private TextBox _txtOldPassword;

	[AccessedThroughProperty("txtIdOldpasswordMatch")]
	private TextBox _txtIdOldpasswordMatch;

	[AccessedThroughProperty("grpLockData")]
	private GroupBox _grpLockData;

	[AccessedThroughProperty("txtPasswordLock")]
	private TextBox _txtPasswordLock;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("btnCancleLock")]
	private Button _btnCancleLock;

	[AccessedThroughProperty("btnUpdataLock")]
	private Button _btnUpdataLock;

	[AccessedThroughProperty("grpButton")]
	private GroupBox _grpButton;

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

	internal virtual Button btnModify
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnModify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnModify_Click;
			if (_btnModify != null)
			{
				_btnModify.Click -= value2;
			}
			_btnModify = value;
			if (_btnModify != null)
			{
				_btnModify.Click += value2;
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

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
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

	internal virtual Label lblSrno
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSrno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSrno = value;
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

	internal virtual GroupBox grpPasswordChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPasswordChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPasswordChange = value;
		}
	}

	internal virtual Button btnCancle
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancle_Click;
			if (_btnCancle != null)
			{
				_btnCancle.Click -= value2;
			}
			_btnCancle = value;
			if (_btnCancle != null)
			{
				_btnCancle.Click += value2;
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

	internal virtual TextBox txtNewPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNewPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNewPassword = value;
		}
	}

	internal virtual TextBox txtOldPasswordMatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOldPasswordMatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOldPasswordMatch = value;
		}
	}

	internal virtual TextBox txtOldPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOldPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOldPassword = value;
		}
	}

	internal virtual TextBox txtIdOldpasswordMatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIdOldpasswordMatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIdOldpasswordMatch = value;
		}
	}

	internal virtual GroupBox grpLockData
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLockData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLockData = value;
		}
	}

	internal virtual TextBox txtPasswordLock
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPasswordLock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPasswordLock = value;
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

	internal virtual Button btnCancleLock
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancleLock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancleLock_Click;
			if (_btnCancleLock != null)
			{
				_btnCancleLock.Click -= value2;
			}
			_btnCancleLock = value;
			if (_btnCancleLock != null)
			{
				_btnCancleLock.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdataLock
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdataLock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdataLock_Click;
			if (_btnUpdataLock != null)
			{
				_btnUpdataLock.Click -= value2;
			}
			_btnUpdataLock = value;
			if (_btnUpdataLock != null)
			{
				_btnUpdataLock.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpButton = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSocLockInfo()
	{
		base.Load += frmSocLockInfo_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocLockInfo));
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.btnModify = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblSrno = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.txtIdOldpasswordMatch = new System.Windows.Forms.TextBox();
		this.txtOldPasswordMatch = new System.Windows.Forms.TextBox();
		this.grpPasswordChange = new System.Windows.Forms.GroupBox();
		this.txtOldPassword = new System.Windows.Forms.TextBox();
		this.txtNewPassword = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.btnCancle = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.grpLockData = new System.Windows.Forms.GroupBox();
		this.txtPasswordLock = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.btnCancleLock = new System.Windows.Forms.Button();
		this.btnUpdataLock = new System.Windows.Forms.Button();
		this.grpButton = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.grpVisible.SuspendLayout();
		this.grpPasswordChange.SuspendLayout();
		this.grpLockData.SuspendLayout();
		this.grpButton.SuspendLayout();
		this.SuspendLayout();
		this.DataGridView1.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
		dataGridViewCellStyle.Padding = padding;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		System.Drawing.Point location = new System.Drawing.Point(6, 19);
		dataGridView.Location = location;
		this.DataGridView1.MultiSelect = false;
		this.DataGridView1.Name = "DataGridView1";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		System.Drawing.Size size = new System.Drawing.Size(24, 41);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 5;
		System.Windows.Forms.Button button = this.btnModify;
		location = new System.Drawing.Point(197, 23);
		button.Location = location;
		this.btnModify.Name = "btnModify";
		System.Windows.Forms.Button button2 = this.btnModify;
		size = new System.Drawing.Size(131, 33);
		button2.Size = size;
		this.btnModify.TabIndex = 2;
		this.btnModify.Text = "Change Password";
		this.btnModify.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(334, 23);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(131, 33);
		button4.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnAdd;
		location = new System.Drawing.Point(60, 23);
		button5.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button6 = this.btnAdd;
		size = new System.Drawing.Size(131, 33);
		button6.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "Lock / Unlock Data";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label6.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(120, 513);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(348, 15);
		label2.Size = size;
		this.Label6.TabIndex = 87;
		this.Label6.Text = "9869045370 / 9969507742 Email ID : maulisoftware07@gmail.com";
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label5.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(32, 36);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(530, 15);
		label4.Size = size;
		this.Label5.TabIndex = 86;
		this.Label5.Text = "379/D-43(Part-2), Sugam Co-op. Hsg. Soc. Ltd, Sector-3, Charkop, Kandiwali (W), Mumbai - 400 067.";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label3.Font = new System.Drawing.Font("Times New Roman", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(114, 475);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(374, 24);
		label6.Size = size;
		this.Label3.TabIndex = 85;
		this.Label3.Text = "MAULI SOFTWARE & ACCOUNTS LLP";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label2.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(1, 462);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(134, 13);
		label8.Size = size;
		this.Label2.TabIndex = 84;
		this.Label2.Text = "Developed && Markted by";
		this.Panel1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel1.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(-2, 9);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(594, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 88;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.SystemColors.Desktop;
		this.Label1.Font = new System.Drawing.Font("Times New Roman", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.GhostWhite;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(180, 12);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(232, 26);
		label10.Size = size;
		this.Label1.TabIndex = 90;
		this.Label1.Text = "MAULI SOFTWARE";
		this.Panel2.BackColor = System.Drawing.SystemColors.Desktop;
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(-2, 462);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(594, 79);
		panel4.Size = size;
		this.Panel2.TabIndex = 89;
		this.lblSrno.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblSrno;
		location = new System.Drawing.Point(401, 544);
		label11.Location = location;
		this.lblSrno.Name = "lblSrno";
		System.Windows.Forms.Label label12 = this.lblSrno;
		size = new System.Drawing.Size(39, 13);
		label12.Size = size;
		this.lblSrno.TabIndex = 86;
		this.lblSrno.Text = "Label2";
		this.grpVisible.Controls.Add(this.txtIdOldpasswordMatch);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.txtOldPasswordMatch);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(565, 68);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(27, 177);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 90;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.txtIdOldpasswordMatch.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtIdOldpasswordMatch;
		location = new System.Drawing.Point(0, 95);
		textBox.Location = location;
		this.txtIdOldpasswordMatch.MaxLength = 25;
		this.txtIdOldpasswordMatch.Name = "txtIdOldpasswordMatch";
		System.Windows.Forms.TextBox textBox2 = this.txtIdOldpasswordMatch;
		size = new System.Drawing.Size(101, 23);
		textBox2.Size = size;
		this.txtIdOldpasswordMatch.TabIndex = 96;
		this.txtOldPasswordMatch.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtOldPasswordMatch;
		location = new System.Drawing.Point(0, 66);
		textBox3.Location = location;
		this.txtOldPasswordMatch.MaxLength = 25;
		this.txtOldPasswordMatch.Name = "txtOldPasswordMatch";
		System.Windows.Forms.TextBox textBox4 = this.txtOldPasswordMatch;
		size = new System.Drawing.Size(101, 23);
		textBox4.Size = size;
		this.txtOldPasswordMatch.TabIndex = 95;
		this.grpPasswordChange.Controls.Add(this.txtOldPassword);
		this.grpPasswordChange.Controls.Add(this.txtNewPassword);
		this.grpPasswordChange.Controls.Add(this.Label7);
		this.grpPasswordChange.Controls.Add(this.Label4);
		this.grpPasswordChange.Controls.Add(this.btnCancle);
		this.grpPasswordChange.Controls.Add(this.btnUpdate);
		System.Windows.Forms.GroupBox groupBox3 = this.grpPasswordChange;
		location = new System.Drawing.Point(42, 62);
		groupBox3.Location = location;
		this.grpPasswordChange.Name = "grpPasswordChange";
		System.Windows.Forms.GroupBox groupBox4 = this.grpPasswordChange;
		size = new System.Drawing.Size(518, 168);
		groupBox4.Size = size;
		this.grpPasswordChange.TabIndex = 91;
		this.grpPasswordChange.TabStop = false;
		this.grpPasswordChange.Text = "Change Password";
		this.txtOldPassword.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtOldPassword;
		location = new System.Drawing.Point(143, 37);
		textBox5.Location = location;
		this.txtOldPassword.MaxLength = 25;
		this.txtOldPassword.Name = "txtOldPassword";
		System.Windows.Forms.TextBox textBox6 = this.txtOldPassword;
		size = new System.Drawing.Size(303, 23);
		textBox6.Size = size;
		this.txtOldPassword.TabIndex = 97;
		this.txtNewPassword.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtNewPassword;
		location = new System.Drawing.Point(143, 74);
		textBox7.Location = location;
		this.txtNewPassword.MaxLength = 25;
		this.txtNewPassword.Name = "txtNewPassword";
		this.txtNewPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox8 = this.txtNewPassword;
		size = new System.Drawing.Size(303, 23);
		textBox8.Size = size;
		this.txtNewPassword.TabIndex = 96;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(57, 79);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(78, 13);
		label14.Size = size;
		this.Label7.TabIndex = 94;
		this.Label7.Text = "New Password";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(59, 43);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(72, 13);
		label16.Size = size;
		this.Label4.TabIndex = 93;
		this.Label4.Text = "Old Password";
		System.Windows.Forms.Button button7 = this.btnCancle;
		location = new System.Drawing.Point(281, 118);
		button7.Location = location;
		this.btnCancle.Name = "btnCancle";
		System.Windows.Forms.Button button8 = this.btnCancle;
		size = new System.Drawing.Size(131, 33);
		button8.Size = size;
		this.btnCancle.TabIndex = 92;
		this.btnCancle.Text = "Cancle";
		this.btnCancle.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnUpdate;
		location = new System.Drawing.Point(112, 118);
		button9.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button10 = this.btnUpdate;
		size = new System.Drawing.Size(131, 33);
		button10.Size = size;
		this.btnUpdate.TabIndex = 92;
		this.btnUpdate.Text = "Update && Exit";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.grpLockData.Controls.Add(this.txtPasswordLock);
		this.grpLockData.Controls.Add(this.Label8);
		this.grpLockData.Controls.Add(this.btnCancleLock);
		this.grpLockData.Controls.Add(this.btnUpdataLock);
		System.Windows.Forms.GroupBox groupBox5 = this.grpLockData;
		location = new System.Drawing.Point(43, 230);
		groupBox5.Location = location;
		this.grpLockData.Name = "grpLockData";
		System.Windows.Forms.GroupBox groupBox6 = this.grpLockData;
		size = new System.Drawing.Size(518, 130);
		groupBox6.Size = size;
		this.grpLockData.TabIndex = 98;
		this.grpLockData.TabStop = false;
		this.grpLockData.Text = "Lock / Unlock Data";
		this.txtPasswordLock.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtPasswordLock;
		location = new System.Drawing.Point(143, 35);
		textBox9.Location = location;
		this.txtPasswordLock.MaxLength = 25;
		this.txtPasswordLock.Name = "txtPasswordLock";
		this.txtPasswordLock.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox10 = this.txtPasswordLock;
		size = new System.Drawing.Size(303, 23);
		textBox10.Size = size;
		this.txtPasswordLock.TabIndex = 96;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(56, 40);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		size = new System.Drawing.Size(81, 13);
		label18.Size = size;
		this.Label8.TabIndex = 94;
		this.Label8.Text = "Enter Password";
		System.Windows.Forms.Button button11 = this.btnCancleLock;
		location = new System.Drawing.Point(280, 77);
		button11.Location = location;
		this.btnCancleLock.Name = "btnCancleLock";
		System.Windows.Forms.Button button12 = this.btnCancleLock;
		size = new System.Drawing.Size(131, 33);
		button12.Size = size;
		this.btnCancleLock.TabIndex = 92;
		this.btnCancleLock.Text = "Cancle";
		this.btnCancleLock.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdataLock;
		location = new System.Drawing.Point(111, 77);
		button13.Location = location;
		this.btnUpdataLock.Name = "btnUpdataLock";
		System.Windows.Forms.Button button14 = this.btnUpdataLock;
		size = new System.Drawing.Size(131, 33);
		button14.Size = size;
		this.btnUpdataLock.TabIndex = 92;
		this.btnUpdataLock.Text = "Lock Data";
		this.btnUpdataLock.UseVisualStyleBackColor = true;
		this.grpButton.Controls.Add(this.btnAdd);
		this.grpButton.Controls.Add(this.btnModify);
		this.grpButton.Controls.Add(this.btnExit);
		System.Windows.Forms.GroupBox groupBox7 = this.grpButton;
		location = new System.Drawing.Point(43, 373);
		groupBox7.Location = location;
		this.grpButton.Name = "grpButton";
		System.Windows.Forms.GroupBox groupBox8 = this.grpButton;
		size = new System.Drawing.Size(517, 71);
		groupBox8.Size = size;
		this.grpButton.TabIndex = 99;
		this.grpButton.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaption;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.grpButton);
		this.Controls.Add(this.grpLockData);
		this.Controls.Add(this.grpPasswordChange);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.lblSrno);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocLockInfo";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Login Master ";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.grpPasswordChange.ResumeLayout(false);
		this.grpPasswordChange.PerformLayout();
		this.grpLockData.ResumeLayout(false);
		this.grpLockData.PerformLayout();
		this.grpButton.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmSocLockInfo_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		grpPasswordChange.Visible = false;
		grpLockData.Visible = false;
		grpButton.Enabled = true;
		GetFillGrid();
	}

	public DataSet GetFillGrid()
	{
		Constant.societyId = MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[0].Value.ToString().Trim();
		Constant.societycode = MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[1].Value.ToString().Trim();
		Constant.societyname = MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[2].Value.ToString().Trim();
		string text = Constant.societyname.ToString();
		text = text.ToString().Replace("'", "''");
		Constant.socFYSTART = Conversions.ToDate(MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[3].Value);
		Constant.socFYEND = Conversions.ToDate(MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[4].Value);
		Constant.RecBifurcation = Conversions.ToString(MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[7].Value);
		Constant.SocDataFile = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		Constant.SocDataFileWOPassword = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Constant.socFYSTART)).Trim() + Conversion.Str((object)DateAndTime.Year(Constant.socFYEND)).Trim() + ".accdb";
		Constant.soconlinesrno = Conversions.ToString(MyProject.Forms.frmSocSelection.DataGridView1.CurrentRow.Cells[8].Value);
		if (Operators.CompareString(Constant.soconlinesrno.ToString().Trim().Substring(10, 1), "7", false) == 0)
		{
			btnUpdataLock.Text = "Unlock Data";
		}
		else
		{
			btnUpdataLock.Text = "Lock Data";
		}
		AddSocLockPassword();
		DataSet result = default(DataSet);
		return result;
	}

	public DataSet AddSocLockPassword()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		oleDbConnection.Open();
		DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, "SocLockPass", "TABLE" });
		oleDbConnection.Close();
		if (oleDbSchemaTable.Rows.Count <= 0)
		{
			string cmdText = "CREATE TABLE SocLockPass (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,LockPass varchar(25))";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			string cmdText2 = "Insert Into SocLockPass (LockPass) values ('ADMIN1')";
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand2.ExecuteNonQuery();
			oleDbConnection.Close();
		}
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocLockPass.ID, SocLockPass.LockPass FROM SocLockPass ORDER BY SocLockPass.ID", oleDbConnection);
		DataTable dataTable = new DataTable("SocLockPass");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		txtIdOldpasswordMatch.Text = DataGridView1.Rows[0].Cells[0].Value.ToString().Trim();
		txtOldPasswordMatch.Text = DataGridView1.Rows[0].Cells[1].Value.ToString().Trim();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		grpLockData.Visible = true;
		grpPasswordChange.Visible = false;
		grpButton.Enabled = false;
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		grpPasswordChange.Visible = true;
		grpLockData.Visible = false;
		grpButton.Enabled = false;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		if (Operators.CompareString(txtNewPassword.Text.Trim(), "", false) != 0)
		{
			if (Operators.CompareString(txtOldPassword.Text.Trim(), txtOldPasswordMatch.Text.Trim(), false) == 0)
			{
				string cmdText = "update SocLockPass set LockPass = '" + txtNewPassword.Text.Trim() + "' where Id =" + Conversions.ToString(Conversion.Val(txtIdOldpasswordMatch.Text.Trim())) + "";
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				Close();
				MyProject.Forms.frmMenu.Close();
			}
			else
			{
				Interaction.MsgBox((object)"Wrong Old Password", (MsgBoxStyle)0, (object)null);
			}
		}
	}

	private void btnCancle_Click(object sender, EventArgs e)
	{
		grpPasswordChange.Visible = false;
		grpLockData.Visible = false;
		grpButton.Enabled = true;
	}

	private void btnUpdataLock_Click(object sender, EventArgs e)
	{
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		string soconlinesrno = Constant.soconlinesrno;
		if (Operators.CompareString(txtPasswordLock.Text.Trim(), txtOldPasswordMatch.Text.Trim(), false) == 0)
		{
			soconlinesrno = ((Operators.CompareString(Constant.soconlinesrno.ToString().Trim().Substring(10, 1), "7", false) != 0) ? (Constant.soconlinesrno.Trim().Substring(0, 10) + "7" + Constant.soconlinesrno.Trim().Substring(11, 7)) : (Constant.soconlinesrno.Trim().Substring(0, 10) + "0" + Constant.soconlinesrno.Trim().Substring(11, 7)));
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
			string cmdText = "update SocietyInfo set OnlineSrNo = '" + soconlinesrno.ToString().Trim() + "' where Id =" + Conversions.ToString(Conversion.Val(Constant.societyId.ToString().Trim())) + "";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			Close();
			MyProject.Forms.frmMenu.Close();
		}
		else
		{
			Interaction.MsgBox((object)"Wrong Password", (MsgBoxStyle)0, (object)null);
		}
	}

	private void btnCancleLock_Click(object sender, EventArgs e)
	{
		grpPasswordChange.Visible = false;
		grpLockData.Visible = false;
		grpButton.Enabled = true;
	}
}
