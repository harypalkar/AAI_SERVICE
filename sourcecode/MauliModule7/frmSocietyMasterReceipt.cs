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
public class frmSocietyMasterReceipt : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("txtRemarks1")]
	private TextBox _txtRemarks1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("lblId")]
	private Label _lblId;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("txtRemarks2")]
	private TextBox _txtRemarks2;

	[AccessedThroughProperty("txtRemarks3")]
	private TextBox _txtRemarks3;

	[AccessedThroughProperty("txtRemarks4")]
	private TextBox _txtRemarks4;

	[AccessedThroughProperty("txtRemarks5")]
	private TextBox _txtRemarks5;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("cmbLinewiseRemark")]
	private ComboBox _cmbLinewiseRemark;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("chkRemarkBold")]
	private CheckBox _chkRemarkBold;

	[AccessedThroughProperty("chkRemarkBold5")]
	private CheckBox _chkRemarkBold5;

	[AccessedThroughProperty("chkRemarkBold4")]
	private CheckBox _chkRemarkBold4;

	[AccessedThroughProperty("chkRemarkBold3")]
	private CheckBox _chkRemarkBold3;

	[AccessedThroughProperty("chkRemarkBold2")]
	private CheckBox _chkRemarkBold2;

	[AccessedThroughProperty("chkRemarkBold1")]
	private CheckBox _chkRemarkBold1;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkRemarkBold13")]
	private CheckBox _chkRemarkBold13;

	[AccessedThroughProperty("chkRemarkBold12")]
	private CheckBox _chkRemarkBold12;

	[AccessedThroughProperty("chkRemarkBold11")]
	private CheckBox _chkRemarkBold11;

	[AccessedThroughProperty("chkRemarkBold10")]
	private CheckBox _chkRemarkBold10;

	[AccessedThroughProperty("chkRemarkBold9")]
	private CheckBox _chkRemarkBold9;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("chkRemarkBold8")]
	private CheckBox _chkRemarkBold8;

	[AccessedThroughProperty("txtRemarks8")]
	private TextBox _txtRemarks8;

	[AccessedThroughProperty("txtRemarks9")]
	private TextBox _txtRemarks9;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("txtRemarks10")]
	private TextBox _txtRemarks10;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("txtRemarks11")]
	private TextBox _txtRemarks11;

	[AccessedThroughProperty("cmbLinewiseRemark2")]
	private ComboBox _cmbLinewiseRemark2;

	[AccessedThroughProperty("txtRemarks12")]
	private TextBox _txtRemarks12;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("txtRemarks13")]
	private TextBox _txtRemarks13;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("cmbPrint2Columns")]
	private ComboBox _cmbPrint2Columns;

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

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks_KeyDown;
			if (_txtRemarks != null)
			{
				_txtRemarks.KeyDown -= value2;
			}
			_txtRemarks = value;
			if (_txtRemarks != null)
			{
				_txtRemarks.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks1_KeyDown;
			if (_txtRemarks1 != null)
			{
				_txtRemarks1.KeyDown -= value2;
			}
			_txtRemarks1 = value;
			if (_txtRemarks1 != null)
			{
				_txtRemarks1.KeyDown += value2;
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

	internal virtual TextBox txtRemarks2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks2_KeyDown;
			if (_txtRemarks2 != null)
			{
				_txtRemarks2.KeyDown -= value2;
			}
			_txtRemarks2 = value;
			if (_txtRemarks2 != null)
			{
				_txtRemarks2.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks3_KeyDown;
			if (_txtRemarks3 != null)
			{
				_txtRemarks3.KeyDown -= value2;
			}
			_txtRemarks3 = value;
			if (_txtRemarks3 != null)
			{
				_txtRemarks3.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks4_KeyDown;
			if (_txtRemarks4 != null)
			{
				_txtRemarks4.KeyDown -= value2;
			}
			_txtRemarks4 = value;
			if (_txtRemarks4 != null)
			{
				_txtRemarks4.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks5_KeyDown;
			if (_txtRemarks5 != null)
			{
				_txtRemarks5.KeyDown -= value2;
			}
			_txtRemarks5 = value;
			if (_txtRemarks5 != null)
			{
				_txtRemarks5.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual ComboBox cmbLinewiseRemark
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLinewiseRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbLinewiseRemark_KeyDown;
			if (_cmbLinewiseRemark != null)
			{
				_cmbLinewiseRemark.KeyDown -= value2;
			}
			_cmbLinewiseRemark = value;
			if (_cmbLinewiseRemark != null)
			{
				_cmbLinewiseRemark.KeyDown += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual CheckBox chkRemarkBold
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold_KeyDown;
			if (_chkRemarkBold != null)
			{
				_chkRemarkBold.KeyDown -= value2;
			}
			_chkRemarkBold = value;
			if (_chkRemarkBold != null)
			{
				_chkRemarkBold.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold5
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold5_KeyDown;
			if (_chkRemarkBold5 != null)
			{
				_chkRemarkBold5.KeyDown -= value2;
			}
			_chkRemarkBold5 = value;
			if (_chkRemarkBold5 != null)
			{
				_chkRemarkBold5.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold4
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold4_KeyDown;
			if (_chkRemarkBold4 != null)
			{
				_chkRemarkBold4.KeyDown -= value2;
			}
			_chkRemarkBold4 = value;
			if (_chkRemarkBold4 != null)
			{
				_chkRemarkBold4.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold3_KeyDown;
			if (_chkRemarkBold3 != null)
			{
				_chkRemarkBold3.KeyDown -= value2;
			}
			_chkRemarkBold3 = value;
			if (_chkRemarkBold3 != null)
			{
				_chkRemarkBold3.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold2_KeyDown;
			if (_chkRemarkBold2 != null)
			{
				_chkRemarkBold2.KeyDown -= value2;
			}
			_chkRemarkBold2 = value;
			if (_chkRemarkBold2 != null)
			{
				_chkRemarkBold2.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold1_KeyDown;
			if (_chkRemarkBold1 != null)
			{
				_chkRemarkBold1.KeyDown -= value2;
			}
			_chkRemarkBold1 = value;
			if (_chkRemarkBold1 != null)
			{
				_chkRemarkBold1.KeyDown += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual CheckBox chkRemarkBold13
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold13_KeyDown;
			if (_chkRemarkBold13 != null)
			{
				_chkRemarkBold13.KeyDown -= value2;
			}
			_chkRemarkBold13 = value;
			if (_chkRemarkBold13 != null)
			{
				_chkRemarkBold13.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold12
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold12_KeyDown;
			if (_chkRemarkBold12 != null)
			{
				_chkRemarkBold12.KeyDown -= value2;
			}
			_chkRemarkBold12 = value;
			if (_chkRemarkBold12 != null)
			{
				_chkRemarkBold12.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold11
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold11_KeyDown;
			if (_chkRemarkBold11 != null)
			{
				_chkRemarkBold11.KeyDown -= value2;
			}
			_chkRemarkBold11 = value;
			if (_chkRemarkBold11 != null)
			{
				_chkRemarkBold11.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold10
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold10_KeyDown;
			if (_chkRemarkBold10 != null)
			{
				_chkRemarkBold10.KeyDown -= value2;
			}
			_chkRemarkBold10 = value;
			if (_chkRemarkBold10 != null)
			{
				_chkRemarkBold10.KeyDown += value2;
			}
		}
	}

	internal virtual CheckBox chkRemarkBold9
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold9_KeyDown;
			if (_chkRemarkBold9 != null)
			{
				_chkRemarkBold9.KeyDown -= value2;
			}
			_chkRemarkBold9 = value;
			if (_chkRemarkBold9 != null)
			{
				_chkRemarkBold9.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual CheckBox chkRemarkBold8
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRemarkBold8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = chkRemarkBold8_KeyDown;
			if (_chkRemarkBold8 != null)
			{
				_chkRemarkBold8.KeyDown -= value2;
			}
			_chkRemarkBold8 = value;
			if (_chkRemarkBold8 != null)
			{
				_chkRemarkBold8.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks8
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks8_KeyDown;
			if (_txtRemarks8 != null)
			{
				_txtRemarks8.KeyDown -= value2;
			}
			_txtRemarks8 = value;
			if (_txtRemarks8 != null)
			{
				_txtRemarks8.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks9
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks9_KeyDown;
			if (_txtRemarks9 != null)
			{
				_txtRemarks9.KeyDown -= value2;
			}
			_txtRemarks9 = value;
			if (_txtRemarks9 != null)
			{
				_txtRemarks9.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual TextBox txtRemarks10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks10_KeyDown;
			if (_txtRemarks10 != null)
			{
				_txtRemarks10.KeyDown -= value2;
			}
			_txtRemarks10 = value;
			if (_txtRemarks10 != null)
			{
				_txtRemarks10.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual TextBox txtRemarks11
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks11_KeyDown;
			if (_txtRemarks11 != null)
			{
				_txtRemarks11.KeyDown -= value2;
			}
			_txtRemarks11 = value;
			if (_txtRemarks11 != null)
			{
				_txtRemarks11.KeyDown += value2;
			}
		}
	}

	internal virtual ComboBox cmbLinewiseRemark2
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLinewiseRemark2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbLinewiseRemark2_KeyDown;
			if (_cmbLinewiseRemark2 != null)
			{
				_cmbLinewiseRemark2.KeyDown -= value2;
			}
			_cmbLinewiseRemark2 = value;
			if (_cmbLinewiseRemark2 != null)
			{
				_cmbLinewiseRemark2.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks12
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks12_KeyDown;
			if (_txtRemarks12 != null)
			{
				_txtRemarks12.KeyDown -= value2;
			}
			_txtRemarks12 = value;
			if (_txtRemarks12 != null)
			{
				_txtRemarks12.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual TextBox txtRemarks13
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtRemarks13_KeyDown;
			if (_txtRemarks13 != null)
			{
				_txtRemarks13.KeyDown -= value2;
			}
			_txtRemarks13 = value;
			if (_txtRemarks13 != null)
			{
				_txtRemarks13.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual ComboBox cmbPrint2Columns
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrint2Columns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbPrint2Columns_KeyDown;
			if (_cmbPrint2Columns != null)
			{
				_cmbPrint2Columns.KeyDown -= value2;
			}
			_cmbPrint2Columns = value;
			if (_cmbPrint2Columns != null)
			{
				_cmbPrint2Columns.KeyDown += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmSocietyMasterReceipt()
	{
		base.KeyDown += frmSocietyMasterReceipt_KeyDown;
		base.Load += frmSocietyMasterReceipt_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocietyMasterReceipt));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.txtRemarks1 = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblId = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.txtRemarks2 = new System.Windows.Forms.TextBox();
		this.txtRemarks3 = new System.Windows.Forms.TextBox();
		this.txtRemarks4 = new System.Windows.Forms.TextBox();
		this.txtRemarks5 = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.cmbLinewiseRemark = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkRemarkBold5 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold4 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold3 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold2 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold1 = new System.Windows.Forms.CheckBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.chkRemarkBold = new System.Windows.Forms.CheckBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.Label36 = new System.Windows.Forms.Label();
		this.cmbPrint2Columns = new System.Windows.Forms.ComboBox();
		this.chkRemarkBold13 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold12 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold11 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold10 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold9 = new System.Windows.Forms.CheckBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.chkRemarkBold8 = new System.Windows.Forms.CheckBox();
		this.txtRemarks8 = new System.Windows.Forms.TextBox();
		this.txtRemarks9 = new System.Windows.Forms.TextBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.txtRemarks10 = new System.Windows.Forms.TextBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.txtRemarks11 = new System.Windows.Forms.TextBox();
		this.cmbLinewiseRemark2 = new System.Windows.Forms.ComboBox();
		this.txtRemarks12 = new System.Windows.Forms.TextBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.txtRemarks13 = new System.Windows.Forms.TextBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(495, 521);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 29;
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
		this.btnSave.TabIndex = 28;
		this.btnSave.Text = "&Update";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtRemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtRemarks;
		location = new System.Drawing.Point(29, 26);
		textBox.Location = location;
		this.txtRemarks.MaxLength = 255;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox2 = this.txtRemarks;
		size = new System.Drawing.Size(368, 22);
		textBox2.Size = size;
		this.txtRemarks.TabIndex = 1;
		this.txtRemarks1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtRemarks1;
		location = new System.Drawing.Point(29, 48);
		textBox3.Location = location;
		this.txtRemarks1.MaxLength = 255;
		this.txtRemarks1.Name = "txtRemarks1";
		System.Windows.Forms.TextBox textBox4 = this.txtRemarks1;
		size = new System.Drawing.Size(368, 22);
		textBox4.Size = size;
		this.txtRemarks1.TabIndex = 3;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(6, 29);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(18, 16);
		label2.Size = size;
		this.Label4.TabIndex = 38;
		this.Label4.Text = "1.";
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(29, 19);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 54;
		this.DataGridView1.Visible = false;
		this.lblId.AutoSize = true;
		this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblId;
		location = new System.Drawing.Point(8, 16);
		label3.Location = location;
		this.lblId.Name = "lblId";
		System.Windows.Forms.Label label4 = this.lblId;
		size = new System.Drawing.Size(15, 16);
		label4.Size = size;
		this.lblId.TabIndex = 59;
		this.lblId.Text = "0";
		this.lblId.Visible = false;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(7, 50);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(18, 16);
		label6.Size = size;
		this.Label5.TabIndex = 39;
		this.Label5.Text = "2.";
		this.grpVisible.Controls.Add(this.lblId);
		this.grpVisible.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(263, 376);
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
		this.txtRemarks2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtRemarks2;
		location = new System.Drawing.Point(29, 70);
		textBox5.Location = location;
		this.txtRemarks2.MaxLength = 255;
		this.txtRemarks2.Name = "txtRemarks2";
		System.Windows.Forms.TextBox textBox6 = this.txtRemarks2;
		size = new System.Drawing.Size(368, 22);
		textBox6.Size = size;
		this.txtRemarks2.TabIndex = 5;
		this.txtRemarks3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtRemarks3;
		location = new System.Drawing.Point(29, 92);
		textBox7.Location = location;
		this.txtRemarks3.MaxLength = 255;
		this.txtRemarks3.Name = "txtRemarks3";
		System.Windows.Forms.TextBox textBox8 = this.txtRemarks3;
		size = new System.Drawing.Size(368, 22);
		textBox8.Size = size;
		this.txtRemarks3.TabIndex = 7;
		this.txtRemarks4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtRemarks4;
		location = new System.Drawing.Point(29, 114);
		textBox9.Location = location;
		this.txtRemarks4.MaxLength = 255;
		this.txtRemarks4.Name = "txtRemarks4";
		System.Windows.Forms.TextBox textBox10 = this.txtRemarks4;
		size = new System.Drawing.Size(368, 22);
		textBox10.Size = size;
		this.txtRemarks4.TabIndex = 9;
		this.txtRemarks5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtRemarks5;
		location = new System.Drawing.Point(29, 136);
		textBox11.Location = location;
		this.txtRemarks5.MaxLength = 255;
		this.txtRemarks5.Name = "txtRemarks5";
		System.Windows.Forms.TextBox textBox12 = this.txtRemarks5;
		size = new System.Drawing.Size(368, 22);
		textBox12.Size = size;
		this.txtRemarks5.TabIndex = 11;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label22;
		location = new System.Drawing.Point(7, 75);
		label7.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label8 = this.Label22;
		size = new System.Drawing.Size(18, 16);
		label8.Size = size;
		this.Label22.TabIndex = 86;
		this.Label22.Text = "3.";
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label23;
		location = new System.Drawing.Point(7, 97);
		label9.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label10 = this.Label23;
		size = new System.Drawing.Size(18, 16);
		label10.Size = size;
		this.Label23.TabIndex = 87;
		this.Label23.Text = "4.";
		this.Label24.AutoSize = true;
		this.Label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label24;
		location = new System.Drawing.Point(7, 119);
		label11.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label12 = this.Label24;
		size = new System.Drawing.Size(18, 16);
		label12.Size = size;
		this.Label24.TabIndex = 88;
		this.Label24.Text = "5.";
		this.Label25.AutoSize = true;
		this.Label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label25;
		location = new System.Drawing.Point(7, 138);
		label13.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label14 = this.Label25;
		size = new System.Drawing.Size(18, 16);
		label14.Size = size;
		this.Label25.TabIndex = 89;
		this.Label25.Text = "6.";
		this.Label27.AutoSize = true;
		this.Label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label27;
		location = new System.Drawing.Point(7, 166);
		label15.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label16 = this.Label27;
		size = new System.Drawing.Size(111, 16);
		label16.Size = size;
		this.Label27.TabIndex = 93;
		this.Label27.Text = "Linewise Remark";
		this.cmbLinewiseRemark.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbLinewiseRemark.FormattingEnabled = true;
		this.cmbLinewiseRemark.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox = this.cmbLinewiseRemark;
		location = new System.Drawing.Point(128, 162);
		comboBox.Location = location;
		this.cmbLinewiseRemark.Name = "cmbLinewiseRemark";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLinewiseRemark;
		size = new System.Drawing.Size(55, 24);
		comboBox2.Size = size;
		this.cmbLinewiseRemark.TabIndex = 13;
		this.cmbLinewiseRemark.Text = "Yes";
		this.GroupBox3.Controls.Add(this.chkRemarkBold5);
		this.GroupBox3.Controls.Add(this.chkRemarkBold4);
		this.GroupBox3.Controls.Add(this.chkRemarkBold3);
		this.GroupBox3.Controls.Add(this.chkRemarkBold2);
		this.GroupBox3.Controls.Add(this.chkRemarkBold1);
		this.GroupBox3.Controls.Add(this.Label26);
		this.GroupBox3.Controls.Add(this.chkRemarkBold);
		this.GroupBox3.Controls.Add(this.txtRemarks);
		this.GroupBox3.Controls.Add(this.txtRemarks1);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.txtRemarks2);
		this.GroupBox3.Controls.Add(this.Label27);
		this.GroupBox3.Controls.Add(this.txtRemarks3);
		this.GroupBox3.Controls.Add(this.cmbLinewiseRemark);
		this.GroupBox3.Controls.Add(this.txtRemarks4);
		this.GroupBox3.Controls.Add(this.Label25);
		this.GroupBox3.Controls.Add(this.txtRemarks5);
		this.GroupBox3.Controls.Add(this.Label24);
		this.GroupBox3.Controls.Add(this.Label22);
		this.GroupBox3.Controls.Add(this.Label23);
		this.GroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(25, 108);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(436, 192);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Receipt Remark (Coloum 1)";
		this.chkRemarkBold5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkRemarkBold5;
		location = new System.Drawing.Point(405, 141);
		checkBox.Location = location;
		this.chkRemarkBold5.Name = "chkRemarkBold5";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRemarkBold5;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkRemarkBold5.TabIndex = 12;
		this.chkRemarkBold5.UseVisualStyleBackColor = true;
		this.chkRemarkBold4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkRemarkBold4;
		location = new System.Drawing.Point(405, 119);
		checkBox3.Location = location;
		this.chkRemarkBold4.Name = "chkRemarkBold4";
		System.Windows.Forms.CheckBox checkBox4 = this.chkRemarkBold4;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkRemarkBold4.TabIndex = 10;
		this.chkRemarkBold4.UseVisualStyleBackColor = true;
		this.chkRemarkBold3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkRemarkBold3;
		location = new System.Drawing.Point(405, 97);
		checkBox5.Location = location;
		this.chkRemarkBold3.Name = "chkRemarkBold3";
		System.Windows.Forms.CheckBox checkBox6 = this.chkRemarkBold3;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkRemarkBold3.TabIndex = 8;
		this.chkRemarkBold3.UseVisualStyleBackColor = true;
		this.chkRemarkBold2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkRemarkBold2;
		location = new System.Drawing.Point(405, 75);
		checkBox7.Location = location;
		this.chkRemarkBold2.Name = "chkRemarkBold2";
		System.Windows.Forms.CheckBox checkBox8 = this.chkRemarkBold2;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkRemarkBold2.TabIndex = 6;
		this.chkRemarkBold2.UseVisualStyleBackColor = true;
		this.chkRemarkBold1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkRemarkBold1;
		location = new System.Drawing.Point(405, 52);
		checkBox9.Location = location;
		this.chkRemarkBold1.Name = "chkRemarkBold1";
		System.Windows.Forms.CheckBox checkBox10 = this.chkRemarkBold1;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chkRemarkBold1.TabIndex = 4;
		this.chkRemarkBold1.UseVisualStyleBackColor = true;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label26;
		location = new System.Drawing.Point(393, 9);
		label17.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label18 = this.Label26;
		size = new System.Drawing.Size(36, 16);
		label18.Size = size;
		this.Label26.TabIndex = 95;
		this.Label26.Text = "Bold";
		this.chkRemarkBold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkRemarkBold;
		location = new System.Drawing.Point(405, 29);
		checkBox11.Location = location;
		this.chkRemarkBold.Name = "chkRemarkBold";
		System.Windows.Forms.CheckBox checkBox12 = this.chkRemarkBold;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chkRemarkBold.TabIndex = 2;
		this.chkRemarkBold.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.Label36);
		this.GroupBox7.Controls.Add(this.cmbPrint2Columns);
		this.GroupBox7.Controls.Add(this.chkRemarkBold13);
		this.GroupBox7.Controls.Add(this.chkRemarkBold12);
		this.GroupBox7.Controls.Add(this.chkRemarkBold11);
		this.GroupBox7.Controls.Add(this.chkRemarkBold10);
		this.GroupBox7.Controls.Add(this.chkRemarkBold9);
		this.GroupBox7.Controls.Add(this.Label28);
		this.GroupBox7.Controls.Add(this.chkRemarkBold8);
		this.GroupBox7.Controls.Add(this.txtRemarks8);
		this.GroupBox7.Controls.Add(this.txtRemarks9);
		this.GroupBox7.Controls.Add(this.Label29);
		this.GroupBox7.Controls.Add(this.Label30);
		this.GroupBox7.Controls.Add(this.txtRemarks10);
		this.GroupBox7.Controls.Add(this.Label31);
		this.GroupBox7.Controls.Add(this.txtRemarks11);
		this.GroupBox7.Controls.Add(this.cmbLinewiseRemark2);
		this.GroupBox7.Controls.Add(this.txtRemarks12);
		this.GroupBox7.Controls.Add(this.Label32);
		this.GroupBox7.Controls.Add(this.txtRemarks13);
		this.GroupBox7.Controls.Add(this.Label33);
		this.GroupBox7.Controls.Add(this.Label34);
		this.GroupBox7.Controls.Add(this.Label35);
		this.GroupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox7;
		location = new System.Drawing.Point(497, 108);
		groupBox5.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox7;
		size = new System.Drawing.Size(436, 192);
		groupBox6.Size = size;
		this.GroupBox7.TabIndex = 14;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Receipt Remark (Coloum 2) Not Print on Half Page Receipt";
		this.Label36.AutoSize = true;
		this.Label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label36;
		location = new System.Drawing.Point(213, 165);
		label19.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label20 = this.Label36;
		size = new System.Drawing.Size(112, 16);
		label20.Size = size;
		this.Label36.TabIndex = 102;
		this.Label36.Text = "Print In 2 Columns";
		this.cmbPrint2Columns.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPrint2Columns.FormattingEnabled = true;
		this.cmbPrint2Columns.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbPrint2Columns;
		location = new System.Drawing.Point(334, 161);
		comboBox3.Location = location;
		this.cmbPrint2Columns.Name = "cmbPrint2Columns";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbPrint2Columns;
		size = new System.Drawing.Size(55, 24);
		comboBox4.Size = size;
		this.cmbPrint2Columns.TabIndex = 27;
		this.cmbPrint2Columns.Text = "Yes";
		this.chkRemarkBold13.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkRemarkBold13;
		location = new System.Drawing.Point(405, 141);
		checkBox13.Location = location;
		this.chkRemarkBold13.Name = "chkRemarkBold13";
		System.Windows.Forms.CheckBox checkBox14 = this.chkRemarkBold13;
		size = new System.Drawing.Size(15, 14);
		checkBox14.Size = size;
		this.chkRemarkBold13.TabIndex = 25;
		this.chkRemarkBold13.UseVisualStyleBackColor = true;
		this.chkRemarkBold12.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkRemarkBold12;
		location = new System.Drawing.Point(405, 119);
		checkBox15.Location = location;
		this.chkRemarkBold12.Name = "chkRemarkBold12";
		System.Windows.Forms.CheckBox checkBox16 = this.chkRemarkBold12;
		size = new System.Drawing.Size(15, 14);
		checkBox16.Size = size;
		this.chkRemarkBold12.TabIndex = 23;
		this.chkRemarkBold12.UseVisualStyleBackColor = true;
		this.chkRemarkBold11.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkRemarkBold11;
		location = new System.Drawing.Point(405, 97);
		checkBox17.Location = location;
		this.chkRemarkBold11.Name = "chkRemarkBold11";
		System.Windows.Forms.CheckBox checkBox18 = this.chkRemarkBold11;
		size = new System.Drawing.Size(15, 14);
		checkBox18.Size = size;
		this.chkRemarkBold11.TabIndex = 21;
		this.chkRemarkBold11.UseVisualStyleBackColor = true;
		this.chkRemarkBold10.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkRemarkBold10;
		location = new System.Drawing.Point(405, 75);
		checkBox19.Location = location;
		this.chkRemarkBold10.Name = "chkRemarkBold10";
		System.Windows.Forms.CheckBox checkBox20 = this.chkRemarkBold10;
		size = new System.Drawing.Size(15, 14);
		checkBox20.Size = size;
		this.chkRemarkBold10.TabIndex = 19;
		this.chkRemarkBold10.UseVisualStyleBackColor = true;
		this.chkRemarkBold9.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkRemarkBold9;
		location = new System.Drawing.Point(405, 52);
		checkBox21.Location = location;
		this.chkRemarkBold9.Name = "chkRemarkBold9";
		System.Windows.Forms.CheckBox checkBox22 = this.chkRemarkBold9;
		size = new System.Drawing.Size(15, 14);
		checkBox22.Size = size;
		this.chkRemarkBold9.TabIndex = 17;
		this.chkRemarkBold9.UseVisualStyleBackColor = true;
		this.Label28.AutoSize = true;
		this.Label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label28;
		location = new System.Drawing.Point(393, 9);
		label21.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label22 = this.Label28;
		size = new System.Drawing.Size(36, 16);
		label22.Size = size;
		this.Label28.TabIndex = 95;
		this.Label28.Text = "Bold";
		this.chkRemarkBold8.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkRemarkBold8;
		location = new System.Drawing.Point(405, 29);
		checkBox23.Location = location;
		this.chkRemarkBold8.Name = "chkRemarkBold8";
		System.Windows.Forms.CheckBox checkBox24 = this.chkRemarkBold8;
		size = new System.Drawing.Size(15, 14);
		checkBox24.Size = size;
		this.chkRemarkBold8.TabIndex = 15;
		this.chkRemarkBold8.UseVisualStyleBackColor = true;
		this.txtRemarks8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtRemarks8;
		location = new System.Drawing.Point(29, 26);
		textBox13.Location = location;
		this.txtRemarks8.MaxLength = 255;
		this.txtRemarks8.Name = "txtRemarks8";
		System.Windows.Forms.TextBox textBox14 = this.txtRemarks8;
		size = new System.Drawing.Size(368, 22);
		textBox14.Size = size;
		this.txtRemarks8.TabIndex = 14;
		this.txtRemarks9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtRemarks9;
		location = new System.Drawing.Point(29, 48);
		textBox15.Location = location;
		this.txtRemarks9.MaxLength = 255;
		this.txtRemarks9.Name = "txtRemarks9";
		System.Windows.Forms.TextBox textBox16 = this.txtRemarks9;
		size = new System.Drawing.Size(368, 22);
		textBox16.Size = size;
		this.txtRemarks9.TabIndex = 16;
		this.Label29.AutoSize = true;
		this.Label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label29;
		location = new System.Drawing.Point(6, 29);
		label23.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label24 = this.Label29;
		size = new System.Drawing.Size(18, 16);
		label24.Size = size;
		this.Label29.TabIndex = 38;
		this.Label29.Text = "1.";
		this.Label30.AutoSize = true;
		this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label30;
		location = new System.Drawing.Point(7, 50);
		label25.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label26 = this.Label30;
		size = new System.Drawing.Size(18, 16);
		label26.Size = size;
		this.Label30.TabIndex = 39;
		this.Label30.Text = "2.";
		this.txtRemarks10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtRemarks10;
		location = new System.Drawing.Point(29, 70);
		textBox17.Location = location;
		this.txtRemarks10.MaxLength = 255;
		this.txtRemarks10.Name = "txtRemarks10";
		System.Windows.Forms.TextBox textBox18 = this.txtRemarks10;
		size = new System.Drawing.Size(368, 22);
		textBox18.Size = size;
		this.txtRemarks10.TabIndex = 18;
		this.Label31.AutoSize = true;
		this.Label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label31;
		location = new System.Drawing.Point(7, 166);
		label27.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label28 = this.Label31;
		size = new System.Drawing.Size(111, 16);
		label28.Size = size;
		this.Label31.TabIndex = 93;
		this.Label31.Text = "Linewise Remark";
		this.txtRemarks11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtRemarks11;
		location = new System.Drawing.Point(29, 92);
		textBox19.Location = location;
		this.txtRemarks11.MaxLength = 255;
		this.txtRemarks11.Name = "txtRemarks11";
		System.Windows.Forms.TextBox textBox20 = this.txtRemarks11;
		size = new System.Drawing.Size(368, 22);
		textBox20.Size = size;
		this.txtRemarks11.TabIndex = 20;
		this.cmbLinewiseRemark2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbLinewiseRemark2.FormattingEnabled = true;
		this.cmbLinewiseRemark2.Items.AddRange(new object[2] { "Yes", "No" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbLinewiseRemark2;
		location = new System.Drawing.Point(128, 162);
		comboBox5.Location = location;
		this.cmbLinewiseRemark2.Name = "cmbLinewiseRemark2";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbLinewiseRemark2;
		size = new System.Drawing.Size(55, 24);
		comboBox6.Size = size;
		this.cmbLinewiseRemark2.TabIndex = 26;
		this.cmbLinewiseRemark2.Text = "Yes";
		this.txtRemarks12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtRemarks12;
		location = new System.Drawing.Point(29, 114);
		textBox21.Location = location;
		this.txtRemarks12.MaxLength = 255;
		this.txtRemarks12.Name = "txtRemarks12";
		System.Windows.Forms.TextBox textBox22 = this.txtRemarks12;
		size = new System.Drawing.Size(368, 22);
		textBox22.Size = size;
		this.txtRemarks12.TabIndex = 22;
		this.Label32.AutoSize = true;
		this.Label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label32;
		location = new System.Drawing.Point(7, 138);
		label29.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label30 = this.Label32;
		size = new System.Drawing.Size(18, 16);
		label30.Size = size;
		this.Label32.TabIndex = 89;
		this.Label32.Text = "6.";
		this.txtRemarks13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtRemarks13;
		location = new System.Drawing.Point(29, 136);
		textBox23.Location = location;
		this.txtRemarks13.MaxLength = 255;
		this.txtRemarks13.Name = "txtRemarks13";
		System.Windows.Forms.TextBox textBox24 = this.txtRemarks13;
		size = new System.Drawing.Size(368, 22);
		textBox24.Size = size;
		this.txtRemarks13.TabIndex = 24;
		this.Label33.AutoSize = true;
		this.Label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label33;
		location = new System.Drawing.Point(7, 119);
		label31.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label32 = this.Label33;
		size = new System.Drawing.Size(18, 16);
		label32.Size = size;
		this.Label33.TabIndex = 88;
		this.Label33.Text = "5.";
		this.Label34.AutoSize = true;
		this.Label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label33 = this.Label34;
		location = new System.Drawing.Point(7, 75);
		label33.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label34 = this.Label34;
		size = new System.Drawing.Size(18, 16);
		label34.Size = size;
		this.Label34.TabIndex = 86;
		this.Label34.Text = "3.";
		this.Label35.AutoSize = true;
		this.Label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label35;
		location = new System.Drawing.Point(7, 97);
		label35.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label36 = this.Label35;
		size = new System.Drawing.Size(18, 16);
		label36.Size = size;
		this.Label35.TabIndex = 87;
		this.Label35.Text = "4.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(984, 566);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox7);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Button1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocietyMasterReceipt";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society Master Update";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSocietyMasterReceipt_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSocietyMasterReceipt_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
		lblId.Text = DataGridView1.Rows[0].Cells[0].Value.ToString();
		txtRemarks.Text = DataGridView1.Rows[0].Cells[80].Value.ToString();
		txtRemarks1.Text = DataGridView1.Rows[0].Cells[81].Value.ToString();
		txtRemarks2.Text = DataGridView1.Rows[0].Cells[82].Value.ToString();
		txtRemarks3.Text = DataGridView1.Rows[0].Cells[83].Value.ToString();
		txtRemarks4.Text = DataGridView1.Rows[0].Cells[84].Value.ToString();
		txtRemarks5.Text = DataGridView1.Rows[0].Cells[85].Value.ToString();
		txtRemarks8.Text = DataGridView1.Rows[0].Cells[86].Value.ToString();
		txtRemarks9.Text = DataGridView1.Rows[0].Cells[87].Value.ToString();
		txtRemarks10.Text = DataGridView1.Rows[0].Cells[88].Value.ToString();
		txtRemarks11.Text = DataGridView1.Rows[0].Cells[89].Value.ToString();
		txtRemarks12.Text = DataGridView1.Rows[0].Cells[90].Value.ToString();
		txtRemarks13.Text = DataGridView1.Rows[0].Cells[91].Value.ToString();
		chkRemarkBold.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[92].Value);
		chkRemarkBold1.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[93].Value);
		chkRemarkBold2.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[94].Value);
		chkRemarkBold3.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[95].Value);
		chkRemarkBold4.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[96].Value);
		chkRemarkBold5.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[97].Value);
		chkRemarkBold8.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[98].Value);
		chkRemarkBold9.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[99].Value);
		chkRemarkBold10.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[100].Value);
		chkRemarkBold11.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[101].Value);
		chkRemarkBold12.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[102].Value);
		chkRemarkBold13.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[103].Value);
		cmbLinewiseRemark.Text = DataGridView1.Rows[0].Cells[105].Value.ToString();
		cmbLinewiseRemark2.Text = DataGridView1.Rows[0].Cells[106].Value.ToString();
		cmbPrint2Columns.Text = DataGridView1.Rows[0].Cells[104].Value.ToString();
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
		txtRemarks.Text = txtRemarks.Text.ToString().Replace("'", "''");
		txtRemarks1.Text = txtRemarks1.Text.ToString().Replace("'", "''");
		txtRemarks2.Text = txtRemarks2.Text.ToString().Replace("'", "''");
		txtRemarks3.Text = txtRemarks3.Text.ToString().Replace("'", "''");
		txtRemarks4.Text = txtRemarks4.Text.ToString().Replace("'", "''");
		txtRemarks5.Text = txtRemarks5.Text.ToString().Replace("'", "''");
		txtRemarks8.Text = txtRemarks8.Text.ToString().Replace("'", "''");
		txtRemarks9.Text = txtRemarks9.Text.ToString().Replace("'", "''");
		txtRemarks10.Text = txtRemarks10.Text.ToString().Replace("'", "''");
		txtRemarks11.Text = txtRemarks11.Text.ToString().Replace("'", "''");
		txtRemarks12.Text = txtRemarks12.Text.ToString().Replace("'", "''");
		txtRemarks13.Text = txtRemarks13.Text.ToString().Replace("'", "''");
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		string cmdText = "update SocInfo set RecRemarks1 = '" + txtRemarks.Text + "',RecRemarks2 = '" + txtRemarks1.Text + "',RecRemarks3 = '" + txtRemarks2.Text + "',RecRemarks4 = '" + txtRemarks3.Text + "',RecRemarks5 = '" + txtRemarks4.Text + "',RecRemarks6 = '" + txtRemarks5.Text + "',RecRemarks7 = '" + txtRemarks8.Text + "',RecRemarks8 = '" + txtRemarks9.Text + "',RecRemarks9 = '" + txtRemarks10.Text + "',RecRemarks10 = '" + txtRemarks11.Text + "',RecRemarks11 = '" + txtRemarks12.Text + "',RecRemarks12 = '" + txtRemarks13.Text + "',RecRemarks1Bold = " + Conversions.ToString(chkRemarkBold.Checked) + ",RecRemarks2Bold = " + Conversions.ToString(chkRemarkBold1.Checked) + ",RecRemarks3Bold = " + Conversions.ToString(chkRemarkBold2.Checked) + ",RecRemarks4Bold = " + Conversions.ToString(chkRemarkBold3.Checked) + ",RecRemarks5Bold = " + Conversions.ToString(chkRemarkBold4.Checked) + ",RecRemarks6Bold = " + Conversions.ToString(chkRemarkBold5.Checked) + ",RecRemarks7Bold = " + Conversions.ToString(chkRemarkBold8.Checked) + ",RecRemarks8Bold = " + Conversions.ToString(chkRemarkBold9.Checked) + ",RecRemarks9Bold = " + Conversions.ToString(chkRemarkBold10.Checked) + ",RecRemarks10Bold = " + Conversions.ToString(chkRemarkBold11.Checked) + ",RecRemarks11Bold = " + Conversions.ToString(chkRemarkBold12.Checked) + ",RecRemarks12Bold = " + Conversions.ToString(chkRemarkBold13.Checked) + ",RecRemarkColNo = '" + cmbPrint2Columns.Text + "',RecRemarkCol1Linewise = '" + cmbLinewiseRemark.Text + "',RecRemarkCol2Linewise = '" + cmbLinewiseRemark2.Text + "' where SId =" + Conversions.ToString(Conversion.Val(lblId.Text)) + "";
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

	private void txtRemarks_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold.Focus();
		}
	}

	private void txtRemarks1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold1.Focus();
		}
	}

	private void txtRemarks2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold2.Focus();
		}
	}

	private void txtRemarks3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold3.Focus();
		}
	}

	private void txtRemarks4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold4.Focus();
		}
	}

	private void txtRemarks5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold5.Focus();
		}
	}

	private void chkRemarkBold_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks1.Focus();
		}
	}

	private void chkRemarkBold1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks2.Focus();
		}
	}

	private void chkRemarkBold2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks3.Focus();
		}
	}

	private void chkRemarkBold3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks4.Focus();
		}
	}

	private void chkRemarkBold4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks5.Focus();
		}
	}

	private void chkRemarkBold5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbLinewiseRemark.Focus();
		}
	}

	private void cmbLinewiseRemark_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks8.Focus();
		}
	}

	private void txtRemarks8_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold8.Focus();
		}
	}

	private void txtRemarks9_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold9.Focus();
		}
	}

	private void txtRemarks10_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold10.Focus();
		}
	}

	private void txtRemarks11_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold11.Focus();
		}
	}

	private void txtRemarks12_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold12.Focus();
		}
	}

	private void txtRemarks13_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold13.Focus();
		}
	}

	private void chkRemarkBold8_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks9.Focus();
		}
	}

	private void chkRemarkBold9_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks10.Focus();
		}
	}

	private void chkRemarkBold10_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks11.Focus();
		}
	}

	private void chkRemarkBold11_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks12.Focus();
		}
	}

	private void chkRemarkBold12_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks13.Focus();
		}
	}

	private void chkRemarkBold13_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbLinewiseRemark2.Focus();
		}
	}

	private void cmbLinewiseRemark2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			cmbPrint2Columns.Focus();
		}
	}

	private void cmbPrint2Columns_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSave.Focus();
		}
	}
}
