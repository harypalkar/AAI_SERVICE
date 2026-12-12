using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmSocietyMasterBillPrintSet : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("cmbFormatName")]
	private ComboBox _cmbFormatName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbBlankAccount")]
	private ComboBox _cmbBlankAccount;

	[AccessedThroughProperty("cmbPrintBldg")]
	private ComboBox _cmbPrintBldg;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbArrBifrucation")]
	private ComboBox _cmbArrBifrucation;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtHeading")]
	private TextBox _txtHeading;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbSrNo")]
	private ComboBox _cmbSrNo;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbBlankReceipt")]
	private ComboBox _cmbBlankReceipt;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("cmbShowQRCode")]
	private ComboBox _cmbShowQRCode;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("cmbShowSign")]
	private ComboBox _cmbShowSign;

	[AccessedThroughProperty("lblNewPage")]
	private Label _lblNewPage;

	[AccessedThroughProperty("cmbNewPage")]
	private ComboBox _cmbNewPage;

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

	internal virtual ComboBox cmbFormatName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFormatName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbFormatName_SelectedIndexChanged;
			if (_cmbFormatName != null)
			{
				_cmbFormatName.SelectedIndexChanged -= value2;
			}
			_cmbFormatName = value;
			if (_cmbFormatName != null)
			{
				_cmbFormatName.SelectedIndexChanged += value2;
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

	internal virtual ComboBox cmbBlankAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBlankAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBlankAccount = value;
		}
	}

	internal virtual ComboBox cmbPrintBldg
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrintBldg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPrintBldg = value;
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

	internal virtual ComboBox cmbArrBifrucation
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbArrBifrucation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbArrBifrucation = value;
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

	internal virtual TextBox txtHeading
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHeading;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHeading = value;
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

	internal virtual ComboBox cmbSrNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSrNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSrNo = value;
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

	internal virtual ComboBox cmbBlankReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBlankReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBlankReceipt = value;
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

	internal virtual ComboBox cmbShowQRCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShowQRCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShowQRCode = value;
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

	internal virtual ComboBox cmbShowSign
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShowSign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShowSign = value;
		}
	}

	internal virtual Label lblNewPage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewPage = value;
		}
	}

	internal virtual ComboBox cmbNewPage
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNewPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbNewPage = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSocietyMasterBillPrintSet()
	{
		base.KeyDown += frmSocietyMasterBillPrintSet_KeyDown;
		base.Load += frmSocietyMasterBillPrintSet_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocietyMasterBillPrintSet));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblId = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.cmbFormatName = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbBlankAccount = new System.Windows.Forms.ComboBox();
		this.cmbPrintBldg = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbArrBifrucation = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtHeading = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbSrNo = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.cmbBlankReceipt = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.cmbShowQRCode = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.cmbShowSign = new System.Windows.Forms.ComboBox();
		this.lblNewPage = new System.Windows.Forms.Label();
		this.cmbNewPage = new System.Windows.Forms.ComboBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(495, 521);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 27;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(373, 521);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 26;
		this.btnSave.Text = "&Update";
		this.btnSave.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(36, 16);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(10, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 54;
		this.lblId.AutoSize = true;
		this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblId;
		location = new System.Drawing.Point(8, 16);
		label.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label2 = this.lblId;
		size = new System.Drawing.Size(15, 16);
		label2.Size = size;
		this.lblId.TabIndex = 59;
		this.lblId.Text = "0";
		this.lblId.Visible = false;
		this.grpVisible.Controls.Add(this.lblId);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(771, 182);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(72, 40);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 60;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button1;
		location = new System.Drawing.Point(568, 523);
		button5.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button6 = this.Button1;
		size = new System.Drawing.Size(23, 30);
		button6.Size = size;
		this.Button1.TabIndex = 81;
		this.Button1.TabStop = false;
		this.Button1.Text = "&Calculator";
		this.Button1.UseVisualStyleBackColor = true;
		this.cmbFormatName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFormatName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbFormatName.FormattingEnabled = true;
		this.cmbFormatName.Items.AddRange(new object[10] { "1. Half Page (Bill)", "2. Half Page Vertical (Bill)", "3. Half Page Vertical Double (Bill)", "4. Full Page (Bill)", "5. Full Page New (Bill)", "6. Half Page (Bill with Receipt)", "7. Full Page - 21 Head (Bill with Receipt)", "8. Full Page - 14 Head New (Bill with Receipt)", "9. Full Page - 14 Head Old (Bill with Receipt)", "10. Full Page - 21 Head New (Bill with Receipt)" });
		System.Windows.Forms.ComboBox comboBox = this.cmbFormatName;
		location = new System.Drawing.Point(314, 96);
		comboBox.Location = location;
		this.cmbFormatName.Name = "cmbFormatName";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbFormatName;
		size = new System.Drawing.Size(399, 24);
		comboBox2.Size = size;
		this.cmbFormatName.TabIndex = 94;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(169, 99);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(116, 16);
		label4.Size = size;
		this.Label1.TabIndex = 95;
		this.Label1.Text = "Default Bill Format";
		this.cmbBlankAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbBlankAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbBlankAccount.FormattingEnabled = true;
		this.cmbBlankAccount.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbBlankAccount;
		location = new System.Drawing.Point(314, 143);
		comboBox3.Location = location;
		this.cmbBlankAccount.Name = "cmbBlankAccount";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbBlankAccount;
		size = new System.Drawing.Size(81, 24);
		comboBox4.Size = size;
		this.cmbBlankAccount.TabIndex = 96;
		this.cmbPrintBldg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPrintBldg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPrintBldg.FormattingEnabled = true;
		this.cmbPrintBldg.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbPrintBldg;
		location = new System.Drawing.Point(314, 182);
		comboBox5.Location = location;
		this.cmbPrintBldg.Name = "cmbPrintBldg";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbPrintBldg;
		size = new System.Drawing.Size(81, 24);
		comboBox6.Size = size;
		this.cmbPrintBldg.TabIndex = 97;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(183, 146);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(102, 16);
		label6.Size = size;
		this.Label2.TabIndex = 99;
		this.Label2.Text = "Blank A/c.Head";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(185, 185);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(100, 16);
		label8.Size = size;
		this.Label3.TabIndex = 100;
		this.Label3.Text = "Print Bldg/Wing";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(119, 235);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(166, 16);
		label10.Size = size;
		this.Label5.TabIndex = 103;
		this.Label5.Text = "Show Bifurcation in Arrears";
		this.cmbArrBifrucation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbArrBifrucation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbArrBifrucation.FormattingEnabled = true;
		this.cmbArrBifrucation.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbArrBifrucation;
		location = new System.Drawing.Point(314, 232);
		comboBox7.Location = location;
		this.cmbArrBifrucation.Name = "cmbArrBifrucation";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbArrBifrucation;
		size = new System.Drawing.Size(81, 24);
		comboBox8.Size = size;
		this.cmbArrBifrucation.TabIndex = 102;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(225, 283);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(60, 16);
		label12.Size = size;
		this.Label6.TabIndex = 104;
		this.Label6.Text = "Heading";
		this.txtHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtHeading;
		location = new System.Drawing.Point(314, 282);
		textBox.Location = location;
		this.txtHeading.MaxLength = 150;
		this.txtHeading.Name = "txtHeading";
		System.Windows.Forms.TextBox textBox2 = this.txtHeading;
		size = new System.Drawing.Size(333, 22);
		textBox2.Size = size;
		this.txtHeading.TabIndex = 105;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(204, 328);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(81, 16);
		label14.Size = size;
		this.Label4.TabIndex = 107;
		this.Label4.Text = "Show Sr.No.";
		this.cmbSrNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSrNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbSrNo.FormattingEnabled = true;
		this.cmbSrNo.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbSrNo;
		location = new System.Drawing.Point(314, 322);
		comboBox9.Location = location;
		this.cmbSrNo.Name = "cmbSrNo";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbSrNo;
		size = new System.Drawing.Size(81, 24);
		comboBox10.Size = size;
		this.cmbSrNo.TabIndex = 106;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label7;
		location = new System.Drawing.Point(157, 371);
		label15.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label16 = this.Label7;
		size = new System.Drawing.Size(128, 16);
		label16.Size = size;
		this.Label7.TabIndex = 109;
		this.Label7.Text = "Show Blank Receipt";
		this.cmbBlankReceipt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbBlankReceipt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbBlankReceipt.FormattingEnabled = true;
		this.cmbBlankReceipt.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbBlankReceipt;
		location = new System.Drawing.Point(314, 365);
		comboBox11.Location = location;
		this.cmbBlankReceipt.Name = "cmbBlankReceipt";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbBlankReceipt;
		size = new System.Drawing.Size(81, 24);
		comboBox12.Size = size;
		this.cmbBlankReceipt.TabIndex = 108;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(185, 414);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		size = new System.Drawing.Size(100, 16);
		label18.Size = size;
		this.Label8.TabIndex = 111;
		this.Label8.Text = "Show QR Code";
		this.cmbShowQRCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShowQRCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbShowQRCode.FormattingEnabled = true;
		this.cmbShowQRCode.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbShowQRCode;
		location = new System.Drawing.Point(314, 409);
		comboBox13.Location = location;
		this.cmbShowQRCode.Name = "cmbShowQRCode";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbShowQRCode;
		size = new System.Drawing.Size(81, 24);
		comboBox14.Size = size;
		this.cmbShowQRCode.TabIndex = 110;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(214, 453);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(71, 16);
		label20.Size = size;
		this.Label9.TabIndex = 113;
		this.Label9.Text = "Show Sign";
		this.cmbShowSign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShowSign.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbShowSign.FormattingEnabled = true;
		this.cmbShowSign.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbShowSign;
		location = new System.Drawing.Point(314, 450);
		comboBox15.Location = location;
		this.cmbShowSign.Name = "cmbShowSign";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbShowSign;
		size = new System.Drawing.Size(81, 24);
		comboBox16.Size = size;
		this.cmbShowSign.TabIndex = 112;
		this.lblNewPage.AutoSize = true;
		this.lblNewPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.lblNewPage;
		location = new System.Drawing.Point(125, 494);
		label21.Location = location;
		this.lblNewPage.Name = "lblNewPage";
		System.Windows.Forms.Label label22 = this.lblNewPage;
		size = new System.Drawing.Size(160, 16);
		label22.Size = size;
		this.lblNewPage.TabIndex = 115;
		this.lblNewPage.Text = "Print Coloumwise Receipt";
		this.cmbNewPage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbNewPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbNewPage.FormattingEnabled = true;
		this.cmbNewPage.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox17 = this.cmbNewPage;
		location = new System.Drawing.Point(314, 491);
		comboBox17.Location = location;
		this.cmbNewPage.Name = "cmbNewPage";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbNewPage;
		size = new System.Drawing.Size(81, 24);
		comboBox18.Size = size;
		this.cmbNewPage.TabIndex = 114;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(984, 566);
		this.ClientSize = size;
		this.Controls.Add(this.lblNewPage);
		this.Controls.Add(this.cmbNewPage);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.cmbShowSign);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.cmbShowQRCode);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.cmbBlankReceipt);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.cmbSrNo);
		this.Controls.Add(this.txtHeading);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.cmbArrBifrucation);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cmbPrintBldg);
		this.Controls.Add(this.cmbBlankAccount);
		this.Controls.Add(this.cmbFormatName);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Button1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocietyMasterBillPrintSet";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society Master Update";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSocietyMasterBillPrintSet_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSocietyMasterBillPrintSet_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
		lblId.Text = DataGridView1.Rows[0].Cells[0].Value.ToString();
		cmbFormatName.Text = DataGridView1.Rows[0].Cells[65].Value.ToString();
		cmbBlankAccount.Text = DataGridView1.Rows[0].Cells[67].Value.ToString();
		cmbPrintBldg.Text = DataGridView1.Rows[0].Cells[70].Value.ToString();
		cmbArrBifrucation.Text = DataGridView1.Rows[0].Cells[69].Value.ToString();
		cmbSrNo.Text = DataGridView1.Rows[0].Cells[68].Value.ToString();
		cmbBlankReceipt.Text = DataGridView1.Rows[0].Cells[72].Value.ToString();
		txtHeading.Text = DataGridView1.Rows[0].Cells[71].Value.ToString();
		cmbShowQRCode.Text = DataGridView1.Rows[0].Cells[74].Value.ToString();
		cmbShowSign.Text = DataGridView1.Rows[0].Cells[75].Value.ToString();
		cmbNewPage.Text = DataGridView1.Rows[0].Cells[76].Value.ToString();
		if (Operators.CompareString(cmbFormatName.Text, "12.Full Page - 21 Head (Bill with Receipt) Format-2", false) == 0)
		{
			lblNewPage.Text = "Print Coloumwise Receipt";
		}
		else
		{
			lblNewPage.Text = "New Page for Each Bill";
		}
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM SocInfo", oleDbConnection);
		DataTable dataTable = new DataTable("SocInfo");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		oleDbConnection.Close();
		DataSet result = default(DataSet);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		txtHeading.Text = txtHeading.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string cmdText = "update SocInfo set BillingFormat = '" + cmbFormatName.Text + "',DefaBlankHead = '" + cmbBlankAccount.Text + "',DefaShowArr = '" + cmbSrNo.Text + "',DefaPrintBldgWing = '" + cmbPrintBldg.Text + "',DefaShowIntBif = '" + cmbArrBifrucation.Text + "',DefaBillHeading = '" + txtHeading.Text + "',DefaRecPrintBldgWing = '" + cmbBlankReceipt.Text + "',DefaRecPrintRemark = '" + cmbShowQRCode.Text + "',DefaRecPrintBillSign = '" + cmbShowSign.Text + "',DefaRecPrintRecSign = '" + cmbNewPage.Text + "' where SId =" + Conversions.ToString(Conversion.Val(lblId.Text)) + "";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		oleDbCommand.ExecuteNonQuery();
		oleDbConnection.Close();
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}

	private void cmbFormatName_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbFormatName.Text, "12.Full Page - 21 Head (Bill with Receipt) Format-2", false) == 0)
		{
			lblNewPage.Text = "Print Coloumwise Receipt";
		}
		else
		{
			lblNewPage.Text = "New Page for Each Bill";
		}
	}
}
