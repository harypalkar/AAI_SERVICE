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
public class frmStatSIDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("lblFlatNo")]
	private Label _lblFlatNo;

	[AccessedThroughProperty("lblMname")]
	private Label _lblMname;

	[AccessedThroughProperty("btnList")]
	private Button _btnList;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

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

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtRemark")]
	private TextBox _txtRemark;

	[AccessedThroughProperty("txtCamount")]
	private TextBox _txtCamount;

	[AccessedThroughProperty("txtCSRNO")]
	private TextBox _txtCSRNO;

	[AccessedThroughProperty("txtCDOI")]
	private TextBox _txtCDOI;

	[AccessedThroughProperty("txtTotal")]
	private TextBox _txtTotal;

	[AccessedThroughProperty("txtCont")]
	private TextBox _txtCont;

	[AccessedThroughProperty("txtno")]
	private TextBox _txtno;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("txtDate")]
	private TextBox _txtDate;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("txtMemId")]
	private TextBox _txtMemId;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtnMemId")]
	private TextBox _txtnMemId;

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

	internal virtual TextBox txtCamount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCamount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCamount_KeyDown;
			if (_txtCamount != null)
			{
				_txtCamount.KeyDown -= value2;
			}
			_txtCamount = value;
			if (_txtCamount != null)
			{
				_txtCamount.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtCSRNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCSRNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCSRNO_KeyDown;
			if (_txtCSRNO != null)
			{
				_txtCSRNO.KeyDown -= value2;
			}
			_txtCSRNO = value;
			if (_txtCSRNO != null)
			{
				_txtCSRNO.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtCDOI
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCDOI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCDOI_KeyDown;
			if (_txtCDOI != null)
			{
				_txtCDOI.KeyDown -= value2;
			}
			_txtCDOI = value;
			if (_txtCDOI != null)
			{
				_txtCDOI.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtTotal_KeyDown;
			if (_txtTotal != null)
			{
				_txtTotal.KeyDown -= value2;
			}
			_txtTotal = value;
			if (_txtTotal != null)
			{
				_txtTotal.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtCont
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCont;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCont_KeyDown;
			if (_txtCont != null)
			{
				_txtCont.KeyDown -= value2;
			}
			_txtCont = value;
			if (_txtCont != null)
			{
				_txtCont.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtno_KeyDown;
			if (_txtno != null)
			{
				_txtno.KeyDown -= value2;
			}
			_txtno = value;
			if (_txtno != null)
			{
				_txtno.KeyDown += value2;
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

	internal virtual TextBox txtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtDate_KeyDown;
			if (_txtDate != null)
			{
				_txtDate.KeyDown -= value2;
			}
			_txtDate = value;
			if (_txtDate != null)
			{
				_txtDate.KeyDown += value2;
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
			_txtMemId = value;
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

	internal virtual TextBox txtnMemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtnMemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtnMemId_KeyDown;
			if (_txtnMemId != null)
			{
				_txtnMemId.KeyDown -= value2;
			}
			_txtnMemId = value;
			if (_txtnMemId != null)
			{
				_txtnMemId.KeyDown += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmStatSIDetail()
	{
		base.Load += frmStatSIDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmStatSIDetail));
		this.btnSave = new System.Windows.Forms.Button();
		this.lblFlatNo = new System.Windows.Forms.Label();
		this.lblMname = new System.Windows.Forms.Label();
		this.btnList = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtRemark = new System.Windows.Forms.TextBox();
		this.txtCamount = new System.Windows.Forms.TextBox();
		this.txtCSRNO = new System.Windows.Forms.TextBox();
		this.txtCDOI = new System.Windows.Forms.TextBox();
		this.txtTotal = new System.Windows.Forms.TextBox();
		this.txtCont = new System.Windows.Forms.TextBox();
		this.txtno = new System.Windows.Forms.TextBox();
		this.lblId = new System.Windows.Forms.Label();
		this.txtDate = new System.Windows.Forms.TextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtMemId = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtnMemId = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnSave;
		System.Drawing.Point location = new System.Drawing.Point(201, 502);
		button.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button2 = this.btnSave;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnSave.TabIndex = 208;
		this.btnSave.Text = "Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.lblFlatNo.AutoSize = true;
		System.Windows.Forms.Label label = this.lblFlatNo;
		location = new System.Drawing.Point(242, 62);
		label.Location = location;
		this.lblFlatNo.Name = "lblFlatNo";
		System.Windows.Forms.Label label2 = this.lblFlatNo;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblFlatNo.TabIndex = 206;
		this.lblFlatNo.Text = "Label8";
		this.lblFlatNo.Visible = false;
		this.lblMname.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblMname;
		location = new System.Drawing.Point(287, 88);
		label3.Location = location;
		this.lblMname.Name = "lblMname";
		System.Windows.Forms.Label label4 = this.lblMname;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblMname.TabIndex = 205;
		this.lblMname.Text = "Label8";
		this.btnList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnList;
		location = new System.Drawing.Point(263, 83);
		button3.Location = location;
		this.btnList.Name = "btnList";
		System.Windows.Forms.Button button4 = this.btnList;
		size = new System.Drawing.Size(18, 22);
		button4.Size = size;
		this.btnList.TabIndex = 204;
		this.btnList.Text = "v";
		this.btnList.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(134, 31);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(70, 21);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 203;
		this.DataGridView1.Visible = false;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label11;
		location = new System.Drawing.Point(82, 360);
		label5.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label6 = this.Label11;
		size = new System.Drawing.Size(49, 13);
		label6.Size = size;
		this.Label11.TabIndex = 202;
		this.Label11.Text = "Remarks";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label12;
		location = new System.Drawing.Point(82, 326);
		label7.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label8 = this.Label12;
		size = new System.Drawing.Size(93, 13);
		label8.Size = size;
		this.Label12.TabIndex = 201;
		this.Label12.Text = "Certificate Amount";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(82, 292);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(74, 13);
		label10.Size = size;
		this.Label6.TabIndex = 200;
		this.Label6.Text = "Certificate No.";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(82, 262);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(70, 13);
		label12.Size = size;
		this.Label7.TabIndex = 199;
		this.Label7.Text = "Date of Issue";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(82, 224);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(34, 13);
		label14.Size = size;
		this.Label8.TabIndex = 198;
		this.Label8.Text = "Total.";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label9;
		location = new System.Drawing.Point(82, 190);
		label15.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label16 = this.Label9;
		size = new System.Drawing.Size(43, 13);
		label16.Size = size;
		this.Label9.TabIndex = 197;
		this.Label9.Text = "Amount";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(82, 156);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(67, 13);
		label18.Size = size;
		this.Label10.TabIndex = 196;
		this.Label10.Text = "B.No./R.No.";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(82, 120);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(30, 13);
		label20.Size = size;
		this.Label2.TabIndex = 195;
		this.Label2.Text = "Date";
		System.Windows.Forms.TextBox textBox = this.txtRemark;
		location = new System.Drawing.Point(207, 357);
		textBox.Location = location;
		this.txtRemark.Name = "txtRemark";
		System.Windows.Forms.TextBox textBox2 = this.txtRemark;
		size = new System.Drawing.Size(303, 20);
		textBox2.Size = size;
		this.txtRemark.TabIndex = 194;
		System.Windows.Forms.TextBox textBox3 = this.txtCamount;
		location = new System.Drawing.Point(207, 323);
		textBox3.Location = location;
		this.txtCamount.Name = "txtCamount";
		System.Windows.Forms.TextBox textBox4 = this.txtCamount;
		size = new System.Drawing.Size(303, 20);
		textBox4.Size = size;
		this.txtCamount.TabIndex = 193;
		System.Windows.Forms.TextBox textBox5 = this.txtCSRNO;
		location = new System.Drawing.Point(207, 289);
		textBox5.Location = location;
		this.txtCSRNO.Name = "txtCSRNO";
		System.Windows.Forms.TextBox textBox6 = this.txtCSRNO;
		size = new System.Drawing.Size(303, 20);
		textBox6.Size = size;
		this.txtCSRNO.TabIndex = 192;
		System.Windows.Forms.TextBox textBox7 = this.txtCDOI;
		location = new System.Drawing.Point(207, 255);
		textBox7.Location = location;
		this.txtCDOI.Name = "txtCDOI";
		System.Windows.Forms.TextBox textBox8 = this.txtCDOI;
		size = new System.Drawing.Size(303, 20);
		textBox8.Size = size;
		this.txtCDOI.TabIndex = 191;
		System.Windows.Forms.TextBox textBox9 = this.txtTotal;
		location = new System.Drawing.Point(207, 221);
		textBox9.Location = location;
		this.txtTotal.Name = "txtTotal";
		System.Windows.Forms.TextBox textBox10 = this.txtTotal;
		size = new System.Drawing.Size(303, 20);
		textBox10.Size = size;
		this.txtTotal.TabIndex = 190;
		System.Windows.Forms.TextBox textBox11 = this.txtCont;
		location = new System.Drawing.Point(207, 187);
		textBox11.Location = location;
		this.txtCont.Name = "txtCont";
		System.Windows.Forms.TextBox textBox12 = this.txtCont;
		size = new System.Drawing.Size(303, 20);
		textBox12.Size = size;
		this.txtCont.TabIndex = 189;
		System.Windows.Forms.TextBox textBox13 = this.txtno;
		location = new System.Drawing.Point(207, 153);
		textBox13.Location = location;
		this.txtno.Name = "txtno";
		System.Windows.Forms.TextBox textBox14 = this.txtno;
		size = new System.Drawing.Size(303, 20);
		textBox14.Size = size;
		this.txtno.TabIndex = 188;
		this.lblId.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblId;
		location = new System.Drawing.Point(287, 39);
		label21.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label22 = this.lblId;
		size = new System.Drawing.Size(39, 13);
		label22.Size = size;
		this.lblId.TabIndex = 187;
		this.lblId.Text = "Label8";
		this.lblId.Visible = false;
		System.Windows.Forms.TextBox textBox15 = this.txtDate;
		location = new System.Drawing.Point(207, 117);
		textBox15.Location = location;
		this.txtDate.Name = "txtDate";
		System.Windows.Forms.TextBox textBox16 = this.txtDate;
		size = new System.Drawing.Size(303, 20);
		textBox16.Size = size;
		this.txtDate.TabIndex = 186;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(306, 502);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(99, 33);
		button6.Size = size;
		this.btnCancel.TabIndex = 185;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox17 = this.txtMemId;
		location = new System.Drawing.Point(207, 59);
		textBox17.Location = location;
		this.txtMemId.Name = "txtMemId";
		System.Windows.Forms.TextBox textBox18 = this.txtMemId;
		size = new System.Drawing.Size(27, 20);
		textBox18.Size = size;
		this.txtMemId.TabIndex = 184;
		this.txtMemId.Visible = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label1;
		location = new System.Drawing.Point(82, 86);
		label23.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label24 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label24.Size = size;
		this.Label1.TabIndex = 183;
		this.Label1.Text = "Mem No.";
		this.txtnMemId.Enabled = false;
		System.Windows.Forms.TextBox textBox19 = this.txtnMemId;
		location = new System.Drawing.Point(207, 85);
		textBox19.Location = location;
		this.txtnMemId.Name = "txtnMemId";
		System.Windows.Forms.TextBox textBox20 = this.txtnMemId;
		size = new System.Drawing.Size(74, 20);
		textBox20.Size = size;
		this.txtnMemId.TabIndex = 207;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(592, 566);
		this.ClientSize = size;
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.lblFlatNo);
		this.Controls.Add(this.lblMname);
		this.Controls.Add(this.btnList);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtRemark);
		this.Controls.Add(this.txtCamount);
		this.Controls.Add(this.txtCSRNO);
		this.Controls.Add(this.txtCDOI);
		this.Controls.Add(this.txtTotal);
		this.Controls.Add(this.txtCont);
		this.Controls.Add(this.txtno);
		this.Controls.Add(this.lblId);
		this.Controls.Add(this.txtDate);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.txtMemId);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtnMemId);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStatSIDetail";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmStatSIDetail";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmStatSIDetail_Load(object sender, EventArgs e)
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

	private void btnList_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmListCall.txtComMemcode.Text = txtnMemId.Text;
		MyProject.Forms.frmListCall.lblStatus.Text = "Exit";
		MyProject.Forms.frmListCall.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.frmListCall.lblStatus.Text, "Select", false) == 0)
		{
			txtnMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			lblMname.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
		}
		MyProject.Forms.frmListCall = null;
		txtDate.Focus();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtnMemId_KeyDown(object sender, KeyEventArgs e)
	{
		MyProject.Forms.frmListCall.ShowDialog();
		txtnMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[0].Value.ToString();
		txtMemId.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[3].Value.ToString();
		lblFlatNo.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[1].Value.ToString();
		lblMname.Text = MyProject.Forms.frmListCall.DataGridView1.CurrentRow.Cells[2].Value.ToString();
		MyProject.Forms.frmListCall = null;
		txtDate.Focus();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Expected I4, but got Unknown
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)txtCont.Text) & (Operators.CompareString(txtCont.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtCont.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtTotal.Text) & (Operators.CompareString(txtTotal.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtTotal.Focus();
			return;
		}
		if (!Versioned.IsNumeric((object)txtCamount.Text) & (Operators.CompareString(txtCamount.Text, "", false) != 0))
		{
			Interaction.MsgBox((object)"Not a Numeric Input! Try again.", (MsgBoxStyle)0, (object)null);
			txtCamount.Focus();
			return;
		}
		txtMemId.Text = txtMemId.Text.ToString().Replace("'", "''");
		txtDate.Text = txtDate.Text.ToString().Replace("'", "''");
		txtno.Text = txtno.Text.ToString().Replace("'", "''");
		txtCDOI.Text = txtCDOI.Text.ToString().Replace("'", "''");
		txtCSRNO.Text = txtCSRNO.Text.ToString().Replace("'", "''");
		txtRemark.Text = txtRemark.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocStatMaster);
		oleDbConnection.Open();
		string cmdText = default(string);
		string text = default(string);
		if (Operators.CompareString(btnSave.Text, "&Save", false) == 0)
		{
			cmdText = "Insert Into SFLed (MemId, SFDate, SFno, Cont, SFTotal, CDOI, CSRNO, Camount, Remark ) values ('" + Conversions.ToString(Conversion.Val(txtMemId.Text.Trim())) + "','" + txtDate.Text.Trim() + "','" + txtno.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtCont.Text.Trim())) + "','" + Conversions.ToString(Conversion.Val(txtTotal.Text.Trim())) + "','" + txtCDOI.Text.Trim() + "','" + txtCSRNO.Text.Trim() + "','" + Conversions.ToString(Conversion.Val(txtCamount.Text.Trim())) + "','" + txtRemark.Text.Trim() + "')";
			text = "Record Added Successful";
		}
		if (Operators.CompareString(btnSave.Text, "&Update", false) == 0)
		{
			cmdText = "update SFLed set MemId ='" + Conversions.ToString(Conversion.Val(txtMemId.Text.Trim())) + "' ,SFDate ='" + txtDate.Text.Trim() + "',SFno ='" + txtno.Text.Trim() + "',Cont ='" + Conversions.ToString(Conversion.Val(txtCont.Text.Trim())) + "',SFTotal ='" + Conversions.ToString(Conversion.Val(txtTotal.Text.Trim())) + "',CDOI ='" + txtCDOI.Text.Trim() + "',CSRNO ='" + txtCSRNO.Text.Trim() + "',Camount ='" + Conversions.ToString(Conversion.Val(txtCamount.Text.Trim())) + "',Remark ='" + txtRemark.Text.Trim() + "'   where Id =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
			text = "Record Updated Successful";
		}
		if (Operators.CompareString(btnSave.Text, "&Delete", false) == 0)
		{
			DialogResult dialogResult = (DialogResult)Interaction.MsgBox((object)"Are you Sure you want to Delete Record ", (MsgBoxStyle)4, (object)"!!! WARNING... !!!");
			if (dialogResult == DialogResult.Yes)
			{
				cmdText = "Delete From SFLed where Id =" + Conversions.ToString(Conversion.Val(lblId.Text.Trim())) + "";
				text = "Record Delete Successful";
			}
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		if (Operators.CompareString(text, "", false) != 0)
		{
			oleDbCommand.ExecuteNonQuery();
			Interaction.MsgBox((object)text, (MsgBoxStyle)0, (object)null);
		}
		oleDbConnection.Close();
		Close();
	}

	private void txtDate_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtno.Focus();
		}
	}

	private void txtno_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCont.Focus();
		}
	}

	private void txtCont_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtTotal.Focus();
		}
	}

	private void txtTotal_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCDOI.Focus();
		}
	}

	private void txtCDOI_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCSRNO.Focus();
		}
	}

	private void txtCSRNO_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCamount.Focus();
		}
	}

	private void txtCamount_KeyDown(object sender, KeyEventArgs e)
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
			btnSave.Focus();
		}
	}
}
