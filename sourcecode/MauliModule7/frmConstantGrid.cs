using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[DesignerGenerated]
public class frmConstantGrid : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridViewMember")]
	private DataGridView _DataGridViewMember;

	[AccessedThroughProperty("lblConstStat")]
	private Label _lblConstStat;

	[AccessedThroughProperty("lblGridLocation")]
	private Label _lblGridLocation;

	[AccessedThroughProperty("DataGridViewAccount")]
	private DataGridView _DataGridViewAccount;

	[AccessedThroughProperty("DataGridViewCashAccount")]
	private DataGridView _DataGridViewCashAccount;

	[AccessedThroughProperty("DataGridViewNonCashAccount")]
	private DataGridView _DataGridViewNonCashAccount;

	[AccessedThroughProperty("DataGridViewMemberName")]
	private DataGridView _DataGridViewMemberName;

	[AccessedThroughProperty("DataGridViewCashAccountName")]
	private DataGridView _DataGridViewCashAccountName;

	[AccessedThroughProperty("DataGridViewAccountName")]
	private DataGridView _DataGridViewAccountName;

	[AccessedThroughProperty("DataGridViewNonCashAccountName")]
	private DataGridView _DataGridViewNonCashAccountName;

	[AccessedThroughProperty("DataGridViewBillingAccount")]
	private DataGridView _DataGridViewBillingAccount;

	internal virtual DataGridView DataGridViewMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewMember = value;
		}
	}

	internal virtual Label lblConstStat
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblConstStat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblConstStat_TextChanged;
			if (_lblConstStat != null)
			{
				_lblConstStat.TextChanged -= value2;
			}
			_lblConstStat = value;
			if (_lblConstStat != null)
			{
				_lblConstStat.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblGridLocation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGridLocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGridLocation = value;
		}
	}

	internal virtual DataGridView DataGridViewAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewAccount = value;
		}
	}

	internal virtual DataGridView DataGridViewCashAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewCashAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewCashAccount = value;
		}
	}

	internal virtual DataGridView DataGridViewNonCashAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewNonCashAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewNonCashAccount = value;
		}
	}

	internal virtual DataGridView DataGridViewMemberName
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewMemberName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewMemberName = value;
		}
	}

	internal virtual DataGridView DataGridViewCashAccountName
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewCashAccountName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewCashAccountName = value;
		}
	}

	internal virtual DataGridView DataGridViewAccountName
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewAccountName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewAccountName = value;
		}
	}

	internal virtual DataGridView DataGridViewNonCashAccountName
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewNonCashAccountName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewNonCashAccountName = value;
		}
	}

	internal virtual DataGridView DataGridViewBillingAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewBillingAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewBillingAccount = value;
		}
	}

	[DebuggerNonUserCode]
	public frmConstantGrid()
	{
		base.Load += frmConstantGrid_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
		this.DataGridViewMember = new System.Windows.Forms.DataGridView();
		this.lblConstStat = new System.Windows.Forms.Label();
		this.lblGridLocation = new System.Windows.Forms.Label();
		this.DataGridViewAccount = new System.Windows.Forms.DataGridView();
		this.DataGridViewCashAccount = new System.Windows.Forms.DataGridView();
		this.DataGridViewNonCashAccount = new System.Windows.Forms.DataGridView();
		this.DataGridViewMemberName = new System.Windows.Forms.DataGridView();
		this.DataGridViewCashAccountName = new System.Windows.Forms.DataGridView();
		this.DataGridViewAccountName = new System.Windows.Forms.DataGridView();
		this.DataGridViewNonCashAccountName = new System.Windows.Forms.DataGridView();
		this.DataGridViewBillingAccount = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewMember).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewAccount).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewCashAccount).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewNonCashAccount).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewMemberName).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewCashAccountName).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewAccountName).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewNonCashAccountName).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewBillingAccount).BeginInit();
		this.SuspendLayout();
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewMember.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridViewMember.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewMember.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridViewMember = this.DataGridViewMember;
		System.Drawing.Point location = new System.Drawing.Point(42, 28);
		dataGridViewMember.Location = location;
		this.DataGridViewMember.Name = "DataGridViewMember";
		this.DataGridViewMember.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewMember2 = this.DataGridViewMember;
		System.Drawing.Size size = new System.Drawing.Size(118, 179);
		dataGridViewMember2.Size = size;
		this.DataGridViewMember.TabIndex = 1;
		this.lblConstStat.AutoSize = true;
		System.Windows.Forms.Label label = this.lblConstStat;
		location = new System.Drawing.Point(413, 12);
		label.Location = location;
		this.lblConstStat.Name = "lblConstStat";
		System.Windows.Forms.Label label2 = this.lblConstStat;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.lblConstStat.TabIndex = 2;
		this.lblConstStat.Text = "0";
		this.lblGridLocation.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblGridLocation;
		location = new System.Drawing.Point(447, 12);
		label3.Location = location;
		this.lblGridLocation.Name = "lblGridLocation";
		System.Windows.Forms.Label label4 = this.lblGridLocation;
		size = new System.Drawing.Size(14, 13);
		label4.Size = size;
		this.lblGridLocation.TabIndex = 3;
		this.lblGridLocation.Text = "X";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewAccount.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridViewAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewAccount.DefaultCellStyle = dataGridViewCellStyle4;
		System.Windows.Forms.DataGridView dataGridViewAccount = this.DataGridViewAccount;
		location = new System.Drawing.Point(311, 28);
		dataGridViewAccount.Location = location;
		this.DataGridViewAccount.Name = "DataGridViewAccount";
		this.DataGridViewAccount.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewAccount2 = this.DataGridViewAccount;
		size = new System.Drawing.Size(126, 179);
		dataGridViewAccount2.Size = size;
		this.DataGridViewAccount.TabIndex = 4;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewCashAccount.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this.DataGridViewCashAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewCashAccount.DefaultCellStyle = dataGridViewCellStyle6;
		System.Windows.Forms.DataGridView dataGridViewCashAccount = this.DataGridViewCashAccount;
		location = new System.Drawing.Point(166, 28);
		dataGridViewCashAccount.Location = location;
		this.DataGridViewCashAccount.Name = "DataGridViewCashAccount";
		this.DataGridViewCashAccount.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewCashAccount2 = this.DataGridViewCashAccount;
		size = new System.Drawing.Size(136, 179);
		dataGridViewCashAccount2.Size = size;
		this.DataGridViewCashAccount.TabIndex = 5;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewNonCashAccount.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this.DataGridViewNonCashAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewNonCashAccount.DefaultCellStyle = dataGridViewCellStyle8;
		System.Windows.Forms.DataGridView dataGridViewNonCashAccount = this.DataGridViewNonCashAccount;
		location = new System.Drawing.Point(443, 28);
		dataGridViewNonCashAccount.Location = location;
		this.DataGridViewNonCashAccount.Name = "DataGridViewNonCashAccount";
		this.DataGridViewNonCashAccount.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewNonCashAccount2 = this.DataGridViewNonCashAccount;
		size = new System.Drawing.Size(129, 179);
		dataGridViewNonCashAccount2.Size = size;
		this.DataGridViewNonCashAccount.TabIndex = 6;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewMemberName.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.DataGridViewMemberName.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewMemberName.DefaultCellStyle = dataGridViewCellStyle10;
		System.Windows.Forms.DataGridView dataGridViewMemberName = this.DataGridViewMemberName;
		location = new System.Drawing.Point(42, 213);
		dataGridViewMemberName.Location = location;
		this.DataGridViewMemberName.Name = "DataGridViewMemberName";
		this.DataGridViewMemberName.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewMemberName2 = this.DataGridViewMemberName;
		size = new System.Drawing.Size(118, 179);
		dataGridViewMemberName2.Size = size;
		this.DataGridViewMemberName.TabIndex = 7;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewCashAccountName.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.DataGridViewCashAccountName.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewCashAccountName.DefaultCellStyle = dataGridViewCellStyle12;
		System.Windows.Forms.DataGridView dataGridViewCashAccountName = this.DataGridViewCashAccountName;
		location = new System.Drawing.Point(166, 213);
		dataGridViewCashAccountName.Location = location;
		this.DataGridViewCashAccountName.Name = "DataGridViewCashAccountName";
		this.DataGridViewCashAccountName.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewCashAccountName2 = this.DataGridViewCashAccountName;
		size = new System.Drawing.Size(136, 179);
		dataGridViewCashAccountName2.Size = size;
		this.DataGridViewCashAccountName.TabIndex = 8;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewAccountName.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
		this.DataGridViewAccountName.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewAccountName.DefaultCellStyle = dataGridViewCellStyle14;
		System.Windows.Forms.DataGridView dataGridViewAccountName = this.DataGridViewAccountName;
		location = new System.Drawing.Point(311, 213);
		dataGridViewAccountName.Location = location;
		this.DataGridViewAccountName.Name = "DataGridViewAccountName";
		this.DataGridViewAccountName.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewAccountName2 = this.DataGridViewAccountName;
		size = new System.Drawing.Size(126, 179);
		dataGridViewAccountName2.Size = size;
		this.DataGridViewAccountName.TabIndex = 9;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewNonCashAccountName.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
		this.DataGridViewNonCashAccountName.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewNonCashAccountName.DefaultCellStyle = dataGridViewCellStyle16;
		System.Windows.Forms.DataGridView dataGridViewNonCashAccountName = this.DataGridViewNonCashAccountName;
		location = new System.Drawing.Point(443, 213);
		dataGridViewNonCashAccountName.Location = location;
		this.DataGridViewNonCashAccountName.Name = "DataGridViewNonCashAccountName";
		this.DataGridViewNonCashAccountName.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewNonCashAccountName2 = this.DataGridViewNonCashAccountName;
		size = new System.Drawing.Size(129, 179);
		dataGridViewNonCashAccountName2.Size = size;
		this.DataGridViewNonCashAccountName.TabIndex = 10;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridViewBillingAccount.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
		this.DataGridViewBillingAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DataGridViewBillingAccount.DefaultCellStyle = dataGridViewCellStyle18;
		System.Windows.Forms.DataGridView dataGridViewBillingAccount = this.DataGridViewBillingAccount;
		location = new System.Drawing.Point(42, 315);
		dataGridViewBillingAccount.Location = location;
		this.DataGridViewBillingAccount.Name = "DataGridViewBillingAccount";
		this.DataGridViewBillingAccount.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridViewBillingAccount2 = this.DataGridViewBillingAccount;
		size = new System.Drawing.Size(129, 179);
		dataGridViewBillingAccount2.Size = size;
		this.DataGridViewBillingAccount.TabIndex = 11;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(617, 506);
		this.ClientSize = size;
		this.Controls.Add(this.DataGridViewBillingAccount);
		this.Controls.Add(this.DataGridViewNonCashAccountName);
		this.Controls.Add(this.DataGridViewAccountName);
		this.Controls.Add(this.DataGridViewCashAccountName);
		this.Controls.Add(this.DataGridViewMemberName);
		this.Controls.Add(this.DataGridViewNonCashAccount);
		this.Controls.Add(this.DataGridViewCashAccount);
		this.Controls.Add(this.DataGridViewAccount);
		this.Controls.Add(this.lblGridLocation);
		this.Controls.Add(this.lblConstStat);
		this.Controls.Add(this.DataGridViewMember);
		this.Name = "frmConstantGrid";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmConstantGrid";
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		((System.ComponentModel.ISupportInitialize)this.DataGridViewMember).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewAccount).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewCashAccount).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewNonCashAccount).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewMemberName).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewCashAccountName).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewAccountName).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewNonCashAccountName).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridViewBillingAccount).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void lblConstStat_TextChanged(object sender, EventArgs e)
	{
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAccountMain.*, SocMember.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocGroupId WHERE(((SocAccountMain.SocAccountType) = 2)) ORDER BY SocMember.MemCode asc", selectConnection);
		DataTable dataTable = new DataTable("SocAccountMain");
		oleDbDataAdapter.Fill(dataTable);
		DataGridViewMember.DataSource = dataTable;
		DataGridViewMember.ReadOnly = true;
		DataGridViewMember.RowHeadersVisible = false;
		DataGridViewMember.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocAccount.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId WHERE ((SocAccountMain.SocAccountType=1))  order by AccCode asc", selectConnection);
		DataTable dataTable2 = new DataTable("SocAccountMain");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridViewAccount.DataSource = dataTable2;
		DataGridViewAccount.ReadOnly = true;
		DataGridViewAccount.RowHeadersVisible = false;
		DataGridViewAccount.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter3 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocAccount.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId WHERE (((SocAccountMain.SocAccountType=1))  AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " )  order by AccCode asc", selectConnection);
		DataTable dataTable3 = new DataTable("SocAccountMain");
		oleDbDataAdapter3.Fill(dataTable3);
		DataGridViewCashAccount.DataSource = dataTable3;
		DataGridViewCashAccount.ReadOnly = true;
		DataGridViewCashAccount.RowHeadersVisible = false;
		DataGridViewCashAccount.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter4 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocAccount.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId WHERE (((SocAccountMain.SocAccountType=1))  AND SocAccountMain.SocGroupId<>" + Conversions.ToString(Constant.SocCashBank) + " )  order by AccCode asc", selectConnection);
		DataTable dataTable4 = new DataTable("SocAccountMain");
		oleDbDataAdapter4.Fill(dataTable4);
		DataGridViewNonCashAccount.DataSource = dataTable4;
		DataGridViewNonCashAccount.ReadOnly = true;
		DataGridViewNonCashAccount.RowHeadersVisible = false;
		DataGridViewNonCashAccount.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter5 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocMember.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocMember ON SocAccountMain.SocAccountMainId = SocMember.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocGroupId WHERE(((SocAccountMain.SocAccountType) = 2)) ORDER BY SocMember.MemName, SocMember.MemCode asc", selectConnection);
		DataTable dataTable5 = new DataTable("SocAccountMain");
		oleDbDataAdapter5.Fill(dataTable5);
		DataGridViewMemberName.DataSource = dataTable5;
		DataGridViewMemberName.ReadOnly = true;
		DataGridViewMemberName.RowHeadersVisible = false;
		DataGridViewMemberName.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter6 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocAccount.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId WHERE ((SocAccountMain.SocAccountType=1))  order by SocAccount.AccName, SocAccount.AccCode asc", selectConnection);
		DataTable dataTable6 = new DataTable("SocAccountMain");
		oleDbDataAdapter6.Fill(dataTable6);
		DataGridViewAccountName.DataSource = dataTable6;
		DataGridViewAccountName.ReadOnly = true;
		DataGridViewAccountName.RowHeadersVisible = false;
		DataGridViewAccountName.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter7 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocAccount.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId WHERE (((SocAccountMain.SocAccountType=1))  AND SocAccountMain.SocGroupId=" + Conversions.ToString(Constant.SocCashBank) + " )  order by SocAccount.AccName, SocAccount.AccCode asc", selectConnection);
		DataTable dataTable7 = new DataTable("SocAccountMain");
		oleDbDataAdapter7.Fill(dataTable7);
		DataGridViewCashAccountName.DataSource = dataTable7;
		DataGridViewCashAccountName.ReadOnly = true;
		DataGridViewCashAccountName.RowHeadersVisible = false;
		DataGridViewCashAccountName.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter8 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocAccount.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM (SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId WHERE (((SocAccountMain.SocAccountType=1))  AND SocAccountMain.SocGroupId<>" + Conversions.ToString(Constant.SocCashBank) + " )  order by SocAccount.AccName, SocAccount.AccCode asc", selectConnection);
		DataTable dataTable8 = new DataTable("SocAccountMain");
		oleDbDataAdapter8.Fill(dataTable8);
		DataGridViewNonCashAccountName.DataSource = dataTable8;
		DataGridViewNonCashAccountName.ReadOnly = true;
		DataGridViewNonCashAccountName.RowHeadersVisible = false;
		DataGridViewNonCashAccountName.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter9 = new OleDbDataAdapter("SELECT SocAccountMain.*, SocAccount.*, SocMainGroup.MainGroupName, SocGroup.GrpName, SocGroup.GrpPrimaryName FROM ((SocMainGroup INNER JOIN SocGroup ON SocMainGroup.GrpMainId = SocGroup.GrpMainId) INNER JOIN (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) ON SocGroup.SocGroupId = SocAccountMain.SocSubGroupId) INNER JOIN SocBillSetting ON SocAccountMain.SocAccountMainId = SocBillSetting.SocAccountMainId WHERE (((SocAccountMain.SocAccountType)=1)) ORDER BY SocAccount.AccCode asc", selectConnection);
		DataTable dataTable9 = new DataTable("SocAccountMain");
		oleDbDataAdapter9.Fill(dataTable9);
		DataGridViewBillingAccount.DataSource = dataTable9;
		DataGridViewBillingAccount.ReadOnly = true;
		DataGridViewBillingAccount.RowHeadersVisible = false;
		DataGridViewBillingAccount.AllowUserToAddRows = false;
	}

	private void frmConstantGrid_Load(object sender, EventArgs e)
	{
	}
}
