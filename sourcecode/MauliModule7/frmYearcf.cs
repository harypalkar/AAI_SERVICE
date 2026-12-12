using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MauliModule7.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmYearcf : Form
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
			EventHandler value2 = mtxtDateTo_Validated;
			KeyEventHandler value3 = mtxtDateTo_KeyDown;
			EventHandler value4 = mtxtDateTo_GotFocus;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.Validated -= value2;
				_mtxtDateTo.KeyDown -= value3;
				_mtxtDateTo.GotFocus -= value4;
			}
			_mtxtDateTo = value;
			if (_mtxtDateTo != null)
			{
				_mtxtDateTo.Validated += value2;
				_mtxtDateTo.KeyDown += value3;
				_mtxtDateTo.GotFocus += value4;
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

	[DebuggerNonUserCode]
	public frmYearcf()
	{
		base.KeyDown += frmYearcf_KeyDown;
		base.Load += frmYearcf_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmYearcf));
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
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.pb1 = new System.Windows.Forms.ProgressBar();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpvisible.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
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
		this.btnCancel.Text = "Ca&ncel";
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
		location = new System.Drawing.Point(214, 68);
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
		location = new System.Drawing.Point(88, 68);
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
		location = new System.Drawing.Point(171, 68);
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
		location = new System.Drawing.Point(25, 71);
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
		this.cmbMemberBalance.Text = "Yes";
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
		this.cmbAccountBalance.Text = "No";
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(31, 19);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(10, 13);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 21;
		this.grpvisible.Controls.Add(this.DataGridView3);
		this.grpvisible.Controls.Add(this.DataGridView2);
		this.grpvisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpvisible;
		location = new System.Drawing.Point(88, 212);
		groupBox.Location = location;
		this.grpvisible.Name = "grpvisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpvisible;
		size = new System.Drawing.Size(57, 58);
		groupBox2.Size = size;
		this.grpvisible.TabIndex = 22;
		this.grpvisible.TabStop = false;
		this.grpvisible.Text = "GroupBox1";
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(23, 23);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(10, 13);
		dataGridView6.Size = size;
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
		location = new System.Drawing.Point(233, 291);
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
		location = new System.Drawing.Point(12, 19);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(300, 16);
		label10.Size = size;
		this.Label5.TabIndex = 85;
		this.Label5.Text = "Please Use Rebuild before use this option";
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
		this.Name = "frmYearcf";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "New Year Creation";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpvisible.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmYearcf_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmYearcf_Load(object sender, EventArgs e)
	{
		grpvisible.Visible = false;
		checked
		{
			mtxtDateFrom.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(Strings.Len(Constant.socFYSTART.Day.ToString()) == 1, (object)("0" + Constant.socFYSTART.Day), (object)Constant.socFYSTART.Day.ToString()), (object)"/"), Interaction.IIf(Strings.Len(Constant.socFYSTART.Month.ToString()) == 1, (object)("0" + Constant.socFYSTART.Month), (object)Constant.socFYSTART.Month.ToString())), (object)"/"), (object)(Constant.socFYSTART.Year + 1).ToString()));
			mtxtDateTo.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(Strings.Len(Constant.socFYEND.Day.ToString()) == 1, (object)("0" + Constant.socFYEND.Day), (object)Constant.socFYEND.Day.ToString()), (object)"/"), Interaction.IIf(Strings.Len(Constant.socFYEND.Month.ToString()) == 1, (object)("0" + Constant.socFYEND.Month), (object)Constant.socFYEND.Month.ToString())), (object)"/"), (object)(Constant.socFYEND.Year + 1).ToString()));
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
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		string text = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateFrom.Text))).Trim() + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateTo.Text))).Trim() + ".accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "";
		string text2 = "\\" + Constant.Clientcode + "_" + Constant.societycode + "_" + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateFrom.Text))).Trim() + Conversion.Str((object)DateAndTime.Year(Conversions.ToDate(mtxtDateTo.Text))).Trim() + ".accdb";
		mtxtDateFrom.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDateFrom.Text);
		mtxtDateTo.Text = MyProject.Forms.frmSocietyDetail.Chdate(mtxtDateTo.Text);
		checked
		{
			if (File.Exists(Constant.socDataPath + text2))
			{
				Interaction.MsgBox((object)"Year Alread Exist", (MsgBoxStyle)0, (object)null);
			}
			else
			{
				File.Copy(Constant.socDataPath + Constant.SocDataFileWOPassword, Constant.socDataPath + text2, overwrite: true);
				pb1.Value = 0;
				OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccountMain.GrpMainId, SocAccount.AccCode, SocAccount.Op_Bal, SocMember.MemCode, SocMember.Op_Prin, SocMember.Op_Int, Sum(SocTran.SocTranPrin) AS SumOfSocTranPrin, Sum(SocTran.SocTranInt) AS SumOfSocTranInt, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM ((SocAccountMain LEFT JOIN SocTran ON SocAccountMain.SocAccountMainId = SocTran.SocAccountMainId) LEFT JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) LEFT JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId GROUP BY SocAccountMain.SocAccountMainId, SocAccountMain.SocAccountType, SocAccountMain.GrpMainId, SocAccount.AccCode, SocAccount.Op_Bal, SocMember.MemCode, SocMember.Op_Prin, SocMember.Op_Int", oleDbConnection);
				DataTable dataTable = new DataTable("SocAccountMain");
				oleDbDataAdapter.Fill(dataTable);
				DataGridView1.DataSource = dataTable;
				DataGridView1.ReadOnly = true;
				DataGridView1.RowHeadersVisible = false;
				DataGridView1.AllowUserToAddRows = false;
				oleDbConnection.Close();
				OleDbConnection oleDbConnection2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
				OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocTran.SocAccountMainId, Sum(SocTran.SocTranAmount) AS SumOfSocTranAmount FROM SocTran WHERE(((SocTran.SocTranType) = 'OpBR')) GROUP BY SocTran.SocAccountMainId", oleDbConnection);
				DataTable dataTable2 = new DataTable("SocTran");
				oleDbDataAdapter2.Fill(dataTable2);
				DataGridView2.DataSource = dataTable2;
				DataGridView2.ReadOnly = true;
				DataGridView2.RowHeadersVisible = false;
				DataGridView2.AllowUserToAddRows = false;
				oleDbConnection.Close();
				OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT RctBif.MemId, SocMember.MemCode, Sum(RctBif.BAmt1) AS SumOfBAmt1, Sum(RctBif.BAmt2) AS SumOfBAmt2, Sum(RctBif.BAmt3) AS SumOfBAmt3, Sum(RctBif.BAmt4) AS SumOfBAmt4, Sum(RctBif.BAmt5) AS SumOfBAmt5, Sum(RctBif.BAmt6) AS SumOfBAmt6, Sum(RctBif.BAmt7) AS SumOfBAmt7, Sum(RctBif.BAmt8) AS SumOfBAmt8, Sum(RctBif.BAmt9) AS SumOfBAmt9, Sum(RctBif.BAmt10) AS SumOfBAmt10, Sum(RctBif.BAmt11) AS SumOfBAmt11, Sum(RctBif.BAmt12) AS SumOfBAmt12, Sum(RctBif.BAmt13) AS SumOfBAmt13, Sum(RctBif.BAmt14) AS SumOfBAmt14, Sum(RctBif.BAmt15) AS SumOfBAmt15, Sum(RctBif.BAmt16) AS SumOfBAmt16, Sum(RctBif.BAmt17) AS SumOfBAmt17, Sum(RctBif.BAmt18) AS SumOfBAmt18, Sum(RctBif.BAmt19) AS SumOfBAmt19, Sum(RctBif.BAmt20) AS SumOfBAmt20, Sum(RctBif.BAmt21) AS SumOfBAmt21, Sum(RctBif.BAmt22) AS SumOfBAmt22, Sum(RctBif.BTotal) AS SumOfBTotal FROM RctBif INNER JOIN (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) ON RctBif.MemId = SocAccountMain.SocAccountMainId GROUP BY RctBif.MemId, SocMember.MemCode ORDER BY RctBif.MemId", oleDbConnection);
				DataTable dataTable3 = new DataTable("RctBif");
				oleDbDataAdapter3.Fill(dataTable3);
				DataGridView3.DataSource = dataTable3;
				DataGridView3.ReadOnly = true;
				DataGridView3.RowHeadersVisible = false;
				DataGridView3.AllowUserToAddRows = false;
				oleDbConnection.Close();
				pb1.Value = 20;
				OleDbConnection oleDbConnection3 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + text);
				string cmdText = "update SocAccount set Op_Bal = 0, Tr_Db = 0, Tr_Cr = 0, Cl_Bal = 0, Pr_Bal = 0";
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection3.Close();
				cmdText = "update SocMember set Op_Prin = 0, Op_Int = 0, DrTR_Prin = 0, DrTR_Int = 0, CrTR_Prin = 0, CrTR_Int = 0, Cl_Prin = 0, Cl_Int = 0";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection3.Close();
				pb1.Value = 40;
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
					double num5 = 0.0;
					double num6 = 0.0;
					double num7 = 0.0;
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[4].Value)))
					{
						DataGridView1.Rows[num2].Cells[4].Value = "0";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[6].Value)))
					{
						DataGridView1.Rows[num2].Cells[6].Value = "0";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value)))
					{
						DataGridView1.Rows[num2].Cells[7].Value = "0";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value)))
					{
						DataGridView1.Rows[num2].Cells[8].Value = "0";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[9].Value)))
					{
						DataGridView1.Rows[num2].Cells[9].Value = "0";
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value)))
					{
						DataGridView1.Rows[num2].Cells[10].Value = "0";
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)1, false))
					{
						num5 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[4].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value));
						if (Operators.CompareString(cmbAccountBalance.Text, "Yes", false) == 0)
						{
							cmdText = ((!Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(DataGridView1.Rows[num2].Cells[2].Value, (object)1, false), Operators.CompareObjectEqual(DataGridView1.Rows[num2].Cells[2].Value, (object)2, false)))) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat("update SocAccount set Pr_Bal = " + Conversions.ToString(num5), " where SocAccountMainId ="), DataGridView1.Rows[num2].Cells[0].Value), (object)"")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Op_Bal = " + Conversions.ToString(num5), ", Pr_Bal = "), Conversions.ToString(num5)), " where SocAccountMainId ="), DataGridView1.Rows[num2].Cells[0].Value), (object)"")));
							oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
							oleDbConnection3.Open();
							oleDbCommand.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)2, false))
					{
						num6 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[6].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value));
						num7 = Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[9].Value));
						if (Operators.CompareString(cmbMemberBalance.Text, "Yes", false) == 0)
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update SocMember set Op_Prin = " + Conversions.ToString(num6), ", Op_Int = "), Conversions.ToString(num7)), ",Cl_Prin = "), Conversions.ToString(num6)), ", Cl_Int = "), Conversions.ToString(num7)), " where SocAccountMainId ="), DataGridView1.Rows[num2].Cells[0].Value), (object)""));
							oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
							oleDbConnection3.Open();
							oleDbCommand.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
					}
					num2++;
				}
				cmdText = "DELETE * FROM RctBif";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection3.Close();
				if (Operators.CompareString(cmbMemberBalance.Text, "Yes", false) == 0)
				{
					int num8 = DataGridView3.RowCount - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						string cmdText2 = "Insert Into RctBif (ID, MemId, Tran_Type, Tran_No, Tran_Date, BAmt1, BAmt2, BAmt3, BAmt4, BAmt5, BAmt6, BAmt7, BAmt8, BAmt9, BAmt10, BAmt11, BAmt12, BAmt13, BAmt14, BAmt15, BAmt16, BAmt17, BAmt18, BAmt19, BAmt20, BAmt21, BAmt22, BTotal) values ('" + Conversions.ToString(Conversion.Val((object)(num9 + 1))) + "','" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[0].Value))) + "','(Opening)', '0', '" + mtxtDateFrom.Text + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[2].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[3].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[4].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[5].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[6].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[7].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[8].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[9].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[10].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[11].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[12].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[13].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[14].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[15].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[16].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[17].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[18].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[19].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[20].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[21].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[22].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[23].Value)), 2)) + "', '" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num9].Cells[24].Value)), 2)) + "') ";
						oleDbCommand = new OleDbCommand(cmdText2, oleDbConnection3);
						oleDbConnection3.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbConnection3.Close();
						num9++;
					}
				}
				pb1.Value = 60;
				int num11 = DataGridView2.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					int num14 = DataGridView1.RowCount - 1;
					int num15 = 0;
					while (true)
					{
						int num16 = num15;
						num4 = num14;
						if (num16 > num4)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DataGridView2.Rows[num12].Cells[0].Value, DataGridView1.Rows[num15].Cells[0].Value, false))
						{
							cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)string.Concat(string.Concat(string.Concat("update SocAccount set Op_Bal = Op_Bal - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[1].Value))), ", Pr_Bal = Pr_Bal - "), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[1].Value)))), " where SocAccountMainId ="), DataGridView2.Rows[num12].Cells[0].Value), (object)""));
							oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
							oleDbConnection3.Open();
							oleDbCommand.ExecuteNonQuery();
							oleDbConnection3.Close();
						}
						num15++;
					}
					num12++;
				}
				pb1.Value = 80;
				cmdText = "DROP TABLE SocTran";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand.ExecuteNonQuery();
				cmdText = "DROP TABLE SocCashBook";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "DROP TABLE SocMemberLedger";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection3.Close();
				cmdText = "CREATE TABLE SocTran (SocTranId AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,SocTranClass Integer,SocAccountMainId Long,SocSubGroupId Long,SocGroupId Long,GrpMainId Long,SocTranType varchar(10),SocTranNo Long,SocTranDate TIMESTAMP,AccName varchar(80),AccName1 varchar(80),SocTranInt Double,SocTranPrin Double,SocTranAmount Double,SocTranAmountR Double,SocTranbcr TIMESTAMP,ChqNo varchar(25),ChqDt varchar(20),BankName varchar(80),PartyName varchar(80),AccPart varchar(80),AccPart1 varchar(80),AccPart2 varchar(80),MainAccount varchar(1),DueDate varchar(25),AccIndex Integer,InstName varchar(20),SubTranType varchar(4),SubTranNo Long);";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbConnection3.Open();
				oleDbCommand.ExecuteNonQuery();
				cmdText = "CREATE TABLE SocCashBook (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,ledgerIndex Long,DateIndex TIMESTAMP,TranTypeIndex Long,TranNoIndex Long,LineNo Long,NarrationYN varchar(10),Tran_Date TIMESTAMP,Tran_Type varchar(10),Tran_No Long,Tran_AccCode varchar(10),Tran_Particular varchar(255),Tran_ChqNo varchar(25),Amount_Debit Double,Amount_Credit Double,Tran_Narration1 varchar(255),Tran_Narration2 varchar(255),Tran_Narration3 varchar(255),SubTranType varchar(4),SubTranNo Long)";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbCommand.ExecuteNonQuery();
				cmdText = "CREATE TABLE SocMemberLedger (ID AUTOINCREMENT NOT NULL PRIMARY KEY NONCLUSTERED,ledgerIndex Long,DateIndex TIMESTAMP,TranTypeIndex Long,TranNoIndex Long,Tran_Date TIMESTAMP,Tran_Type varchar(10),Tran_No Long,Tran_AccCode varchar(10),Tran_Particular varchar(255),Amount_Principle Double,Amount_Interest Double,Amount_Debit Double,Amount_Credit Double,Tran_ChqNo varchar(25),Tran_ChqDate varchar(20),Tran_BankName varchar(80),Tran_DueDate varchar(25),Tran_PartyName varchar(255),Tran_Narration1 varchar(255),Tran_Narration2 varchar(255),Tran_Narration3 varchar(255),Tran_Amt1 Double,Tran_Amt2 Double,Tran_Amt3 Double,Tran_Amt4 Double,Tran_Amt5 Double,Tran_Amt6 Double,Tran_Amt7 Double,Tran_Amt8 Double,Tran_Amt9 Double,Tran_Amt10 Double,Tran_Amt11 Double,Tran_Amt12 Double,Tran_Amt13 Double,Tran_Amt14 Double,Tran_Amt15 Double,Tran_Amt16 Double,Tran_Amt17 Double,Tran_Amt18 Double,Tran_Amt19 Double,Tran_Amt20 Double,Tran_Amt21 Double)";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection3);
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection3.Close();
				Constant.societyname = Constant.societyname.ToString().Replace("'", "''");
				pb1.Value = 95;
				OleDbConnection oleDbConnection4 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + "\\Society.accdb;Jet OLEDB:Database Password=" + Constant.CnPassdb.Trim() + "");
				cmdText = "Insert Into SocietyInfo (SocietyCode, SocietyName, FYYearStart, FYYearEnd, IsOnline, OnlineSrNo) values ('" + Constant.societycode + "','" + Constant.societyname + "','" + mtxtDateFrom.Text + "','" + mtxtDateTo.Text + "','N','" + Constant.soconlinesrno.Trim() + "')";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection4);
				oleDbConnection4.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection4.Close();
			}
			Close();
			MyProject.Forms.frmMenu.Close();
		}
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

	private void cmbMemberBalance_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbAccountBalance.Focus();
		}
	}

	private void cmbAccountBalance_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.Focus();
		}
	}
}
