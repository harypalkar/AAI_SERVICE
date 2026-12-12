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
public class frmSocietyMasterRecRek : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("cmbDefaCash")]
	private ComboBox _cmbDefaCash;

	[AccessedThroughProperty("cmbDefaint")]
	private ComboBox _cmbDefaint;

	[AccessedThroughProperty("cmbDefaDebtor")]
	private ComboBox _cmbDefaDebtor;

	[AccessedThroughProperty("cmbZero")]
	private ComboBox _cmbZero;

	[AccessedThroughProperty("txtRemarks1")]
	private TextBox _txtRemarks1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbDefaCreditor")]
	private ComboBox _cmbDefaCreditor;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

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

	[AccessedThroughProperty("txtRemarks6")]
	private TextBox _txtRemarks6;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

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

	[AccessedThroughProperty("txtRemarks11")]
	private TextBox _txtRemarks11;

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

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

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

	internal virtual ComboBox cmbDefaCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaCash = value;
		}
	}

	internal virtual ComboBox cmbDefaint
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaint = value;
		}
	}

	internal virtual ComboBox cmbDefaDebtor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaDebtor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaDebtor = value;
		}
	}

	internal virtual ComboBox cmbZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbZero = value;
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

	internal virtual ComboBox cmbDefaCreditor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDefaCreditor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDefaCreditor = value;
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

	internal virtual TextBox txtRemarks6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks6 = value;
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

	[DebuggerNonUserCode]
	public frmSocietyMasterRecRek()
	{
		base.KeyDown += frmSocietyMasterRecRek_KeyDown;
		base.Load += frmSocietyMasterRecRek_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmSocietyMasterRecRek));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.cmbDefaCash = new System.Windows.Forms.ComboBox();
		this.cmbDefaint = new System.Windows.Forms.ComboBox();
		this.cmbDefaDebtor = new System.Windows.Forms.ComboBox();
		this.cmbZero = new System.Windows.Forms.ComboBox();
		this.txtRemarks1 = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbDefaCreditor = new System.Windows.Forms.ComboBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.DataGridView5 = new System.Windows.Forms.DataGridView();
		this.lblId = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.txtRemarks6 = new System.Windows.Forms.TextBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.txtRemarks2 = new System.Windows.Forms.TextBox();
		this.txtRemarks3 = new System.Windows.Forms.TextBox();
		this.txtRemarks4 = new System.Windows.Forms.TextBox();
		this.txtRemarks5 = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkRemarkBold13 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold5 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold12 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold4 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold11 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold3 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold10 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold2 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold9 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold1 = new System.Windows.Forms.CheckBox();
		this.chkRemarkBold8 = new System.Windows.Forms.CheckBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.chkRemarkBold = new System.Windows.Forms.CheckBox();
		this.txtRemarks8 = new System.Windows.Forms.TextBox();
		this.txtRemarks9 = new System.Windows.Forms.TextBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.txtRemarks10 = new System.Windows.Forms.TextBox();
		this.txtRemarks11 = new System.Windows.Forms.TextBox();
		this.txtRemarks12 = new System.Windows.Forms.TextBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.txtRemarks13 = new System.Windows.Forms.TextBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).BeginInit();
		this.grpVisible.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(473, 390);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 52;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(351, 390);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnSave.TabIndex = 51;
		this.btnSave.Text = "&Update";
		this.btnSave.UseVisualStyleBackColor = true;
		this.txtRemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtRemarks;
		location = new System.Drawing.Point(29, 30);
		textBox.Location = location;
		this.txtRemarks.MaxLength = 255;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox2 = this.txtRemarks;
		size = new System.Drawing.Size(913, 22);
		textBox2.Size = size;
		this.txtRemarks.TabIndex = 18;
		this.cmbDefaCash.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaCash.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDefaCash;
		location = new System.Drawing.Point(7, 52);
		comboBox.Location = location;
		this.cmbDefaCash.Name = "cmbDefaCash";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDefaCash;
		size = new System.Drawing.Size(34, 24);
		comboBox2.Size = size;
		this.cmbDefaCash.TabIndex = 10;
		this.cmbDefaint.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaint.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbDefaint;
		location = new System.Drawing.Point(7, 112);
		comboBox3.Location = location;
		this.cmbDefaint.Name = "cmbDefaint";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbDefaint;
		size = new System.Drawing.Size(35, 24);
		comboBox4.Size = size;
		this.cmbDefaint.TabIndex = 5;
		this.cmbDefaDebtor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaDebtor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaDebtor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbDefaDebtor;
		location = new System.Drawing.Point(7, 22);
		comboBox5.Location = location;
		this.cmbDefaDebtor.Name = "cmbDefaDebtor";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbDefaDebtor;
		size = new System.Drawing.Size(34, 24);
		comboBox6.Size = size;
		this.cmbDefaDebtor.TabIndex = 11;
		this.cmbZero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbZero.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbZero.FormattingEnabled = true;
		this.cmbZero.Items.AddRange(new object[2] { "Y", "N" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbZero;
		location = new System.Drawing.Point(7, 140);
		comboBox7.Location = location;
		this.cmbZero.Name = "cmbZero";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbZero;
		size = new System.Drawing.Size(34, 24);
		comboBox8.Size = size;
		this.cmbZero.TabIndex = 19;
		this.txtRemarks1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtRemarks1;
		location = new System.Drawing.Point(29, 52);
		textBox3.Location = location;
		this.txtRemarks1.MaxLength = 255;
		this.txtRemarks1.Name = "txtRemarks1";
		System.Windows.Forms.TextBox textBox4 = this.txtRemarks1;
		size = new System.Drawing.Size(913, 22);
		textBox4.Size = size;
		this.txtRemarks1.TabIndex = 20;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(6, 33);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(18, 16);
		label2.Size = size;
		this.Label4.TabIndex = 38;
		this.Label4.Text = "1.";
		this.cmbDefaCreditor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDefaCreditor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDefaCreditor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbDefaCreditor;
		location = new System.Drawing.Point(7, 82);
		comboBox9.Location = location;
		this.cmbDefaCreditor.Name = "cmbDefaCreditor";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbDefaCreditor;
		size = new System.Drawing.Size(34, 24);
		comboBox10.Size = size;
		this.cmbDefaCreditor.TabIndex = 12;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(11, 122);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 10);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 54;
		this.DataGridView1.Visible = false;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView2;
		location = new System.Drawing.Point(28, 170);
		dataGridView3.Location = location;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		size = new System.Drawing.Size(13, 10);
		dataGridView4.Size = size;
		this.DataGridView2.TabIndex = 55;
		this.DataGridView2.Visible = false;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView3;
		location = new System.Drawing.Point(28, 186);
		dataGridView5.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView3;
		size = new System.Drawing.Size(13, 10);
		dataGridView6.Size = size;
		this.DataGridView3.TabIndex = 56;
		this.DataGridView3.Visible = false;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(11, 170);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(13, 10);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 57;
		this.DataGridView4.Visible = false;
		this.DataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView9 = this.DataGridView5;
		location = new System.Drawing.Point(11, 186);
		dataGridView9.Location = location;
		this.DataGridView5.Name = "DataGridView5";
		System.Windows.Forms.DataGridView dataGridView10 = this.DataGridView5;
		size = new System.Drawing.Size(13, 10);
		dataGridView10.Size = size;
		this.DataGridView5.TabIndex = 58;
		this.DataGridView5.Visible = false;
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
		location = new System.Drawing.Point(6, 54);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(18, 16);
		label6.Size = size;
		this.Label5.TabIndex = 39;
		this.Label5.Text = "2.";
		this.grpVisible.Controls.Add(this.chkRemarkBold13);
		this.grpVisible.Controls.Add(this.cmbDefaint);
		this.grpVisible.Controls.Add(this.chkRemarkBold5);
		this.grpVisible.Controls.Add(this.chkRemarkBold12);
		this.grpVisible.Controls.Add(this.lblId);
		this.grpVisible.Controls.Add(this.chkRemarkBold11);
		this.grpVisible.Controls.Add(this.cmbDefaCash);
		this.grpVisible.Controls.Add(this.chkRemarkBold10);
		this.grpVisible.Controls.Add(this.chkRemarkBold4);
		this.grpVisible.Controls.Add(this.chkRemarkBold9);
		this.grpVisible.Controls.Add(this.txtRemarks6);
		this.grpVisible.Controls.Add(this.chkRemarkBold8);
		this.grpVisible.Controls.Add(this.DataGridView5);
		this.grpVisible.Controls.Add(this.chkRemarkBold3);
		this.grpVisible.Controls.Add(this.cmbDefaDebtor);
		this.grpVisible.Controls.Add(this.DataGridView4);
		this.grpVisible.Controls.Add(this.chkRemarkBold2);
		this.grpVisible.Controls.Add(this.cmbDefaCreditor);
		this.grpVisible.Controls.Add(this.DataGridView3);
		this.grpVisible.Controls.Add(this.chkRemarkBold1);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.Label26);
		this.grpVisible.Controls.Add(this.chkRemarkBold);
		this.grpVisible.Controls.Add(this.cmbZero);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(41, 330);
		groupBox.Location = location;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		size = new System.Drawing.Size(171, 224);
		groupBox2.Size = size;
		this.grpVisible.TabIndex = 60;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.txtRemarks6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtRemarks6;
		location = new System.Drawing.Point(11, 202);
		textBox5.Location = location;
		this.txtRemarks6.MaxLength = 255;
		this.txtRemarks6.Name = "txtRemarks6";
		System.Windows.Forms.TextBox textBox6 = this.txtRemarks6;
		size = new System.Drawing.Size(23, 22);
		textBox6.Size = size;
		this.txtRemarks6.TabIndex = 90;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button1;
		location = new System.Drawing.Point(485, 389);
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
		System.Windows.Forms.TextBox textBox7 = this.txtRemarks2;
		location = new System.Drawing.Point(29, 74);
		textBox7.Location = location;
		this.txtRemarks2.MaxLength = 255;
		this.txtRemarks2.Name = "txtRemarks2";
		System.Windows.Forms.TextBox textBox8 = this.txtRemarks2;
		size = new System.Drawing.Size(913, 22);
		textBox8.Size = size;
		this.txtRemarks2.TabIndex = 22;
		this.txtRemarks3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtRemarks3;
		location = new System.Drawing.Point(29, 96);
		textBox9.Location = location;
		this.txtRemarks3.MaxLength = 255;
		this.txtRemarks3.Name = "txtRemarks3";
		System.Windows.Forms.TextBox textBox10 = this.txtRemarks3;
		size = new System.Drawing.Size(913, 22);
		textBox10.Size = size;
		this.txtRemarks3.TabIndex = 24;
		this.txtRemarks4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtRemarks4;
		location = new System.Drawing.Point(29, 118);
		textBox11.Location = location;
		this.txtRemarks4.MaxLength = 255;
		this.txtRemarks4.Name = "txtRemarks4";
		System.Windows.Forms.TextBox textBox12 = this.txtRemarks4;
		size = new System.Drawing.Size(913, 22);
		textBox12.Size = size;
		this.txtRemarks4.TabIndex = 26;
		this.txtRemarks5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtRemarks5;
		location = new System.Drawing.Point(29, 140);
		textBox13.Location = location;
		this.txtRemarks5.MaxLength = 255;
		this.txtRemarks5.Name = "txtRemarks5";
		System.Windows.Forms.TextBox textBox14 = this.txtRemarks5;
		size = new System.Drawing.Size(913, 22);
		textBox14.Size = size;
		this.txtRemarks5.TabIndex = 28;
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label22;
		location = new System.Drawing.Point(6, 79);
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
		location = new System.Drawing.Point(6, 101);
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
		location = new System.Drawing.Point(6, 123);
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
		location = new System.Drawing.Point(6, 142);
		label13.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label14 = this.Label25;
		size = new System.Drawing.Size(18, 16);
		label14.Size = size;
		this.Label25.TabIndex = 89;
		this.Label25.Text = "6.";
		this.GroupBox3.Controls.Add(this.txtRemarks8);
		this.GroupBox3.Controls.Add(this.txtRemarks9);
		this.GroupBox3.Controls.Add(this.txtRemarks);
		this.GroupBox3.Controls.Add(this.Label29);
		this.GroupBox3.Controls.Add(this.txtRemarks1);
		this.GroupBox3.Controls.Add(this.Label30);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.txtRemarks10);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.txtRemarks11);
		this.GroupBox3.Controls.Add(this.txtRemarks2);
		this.GroupBox3.Controls.Add(this.txtRemarks12);
		this.GroupBox3.Controls.Add(this.txtRemarks3);
		this.GroupBox3.Controls.Add(this.Label32);
		this.GroupBox3.Controls.Add(this.txtRemarks4);
		this.GroupBox3.Controls.Add(this.txtRemarks13);
		this.GroupBox3.Controls.Add(this.Label25);
		this.GroupBox3.Controls.Add(this.Label33);
		this.GroupBox3.Controls.Add(this.txtRemarks5);
		this.GroupBox3.Controls.Add(this.Label34);
		this.GroupBox3.Controls.Add(this.Label24);
		this.GroupBox3.Controls.Add(this.Label35);
		this.GroupBox3.Controls.Add(this.Label22);
		this.GroupBox3.Controls.Add(this.Label23);
		this.GroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(12, 12);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(960, 312);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 17;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Billing Remark (Coloum 1)";
		this.chkRemarkBold13.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkRemarkBold13;
		location = new System.Drawing.Point(105, 146);
		checkBox.Location = location;
		this.chkRemarkBold13.Name = "chkRemarkBold13";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRemarkBold13;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkRemarkBold13.TabIndex = 62;
		this.chkRemarkBold13.UseVisualStyleBackColor = true;
		this.chkRemarkBold5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkRemarkBold5;
		location = new System.Drawing.Point(71, 150);
		checkBox3.Location = location;
		this.chkRemarkBold5.Name = "chkRemarkBold5";
		System.Windows.Forms.CheckBox checkBox4 = this.chkRemarkBold5;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkRemarkBold5.TabIndex = 29;
		this.chkRemarkBold5.UseVisualStyleBackColor = true;
		this.chkRemarkBold12.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkRemarkBold12;
		location = new System.Drawing.Point(105, 126);
		checkBox5.Location = location;
		this.chkRemarkBold12.Name = "chkRemarkBold12";
		System.Windows.Forms.CheckBox checkBox6 = this.chkRemarkBold12;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkRemarkBold12.TabIndex = 60;
		this.chkRemarkBold12.UseVisualStyleBackColor = true;
		this.chkRemarkBold4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkRemarkBold4;
		location = new System.Drawing.Point(71, 126);
		checkBox7.Location = location;
		this.chkRemarkBold4.Name = "chkRemarkBold4";
		System.Windows.Forms.CheckBox checkBox8 = this.chkRemarkBold4;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkRemarkBold4.TabIndex = 27;
		this.chkRemarkBold4.UseVisualStyleBackColor = true;
		this.chkRemarkBold11.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkRemarkBold11;
		location = new System.Drawing.Point(105, 104);
		checkBox9.Location = location;
		this.chkRemarkBold11.Name = "chkRemarkBold11";
		System.Windows.Forms.CheckBox checkBox10 = this.chkRemarkBold11;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chkRemarkBold11.TabIndex = 58;
		this.chkRemarkBold11.UseVisualStyleBackColor = true;
		this.chkRemarkBold3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkRemarkBold3;
		location = new System.Drawing.Point(71, 104);
		checkBox11.Location = location;
		this.chkRemarkBold3.Name = "chkRemarkBold3";
		System.Windows.Forms.CheckBox checkBox12 = this.chkRemarkBold3;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chkRemarkBold3.TabIndex = 25;
		this.chkRemarkBold3.UseVisualStyleBackColor = true;
		this.chkRemarkBold10.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkRemarkBold10;
		location = new System.Drawing.Point(105, 82);
		checkBox13.Location = location;
		this.chkRemarkBold10.Name = "chkRemarkBold10";
		System.Windows.Forms.CheckBox checkBox14 = this.chkRemarkBold10;
		size = new System.Drawing.Size(15, 14);
		checkBox14.Size = size;
		this.chkRemarkBold10.TabIndex = 56;
		this.chkRemarkBold10.UseVisualStyleBackColor = true;
		this.chkRemarkBold2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkRemarkBold2;
		location = new System.Drawing.Point(71, 82);
		checkBox15.Location = location;
		this.chkRemarkBold2.Name = "chkRemarkBold2";
		System.Windows.Forms.CheckBox checkBox16 = this.chkRemarkBold2;
		size = new System.Drawing.Size(15, 14);
		checkBox16.Size = size;
		this.chkRemarkBold2.TabIndex = 23;
		this.chkRemarkBold2.UseVisualStyleBackColor = true;
		this.chkRemarkBold9.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkRemarkBold9;
		location = new System.Drawing.Point(105, 59);
		checkBox17.Location = location;
		this.chkRemarkBold9.Name = "chkRemarkBold9";
		System.Windows.Forms.CheckBox checkBox18 = this.chkRemarkBold9;
		size = new System.Drawing.Size(15, 14);
		checkBox18.Size = size;
		this.chkRemarkBold9.TabIndex = 54;
		this.chkRemarkBold9.UseVisualStyleBackColor = true;
		this.chkRemarkBold1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkRemarkBold1;
		location = new System.Drawing.Point(71, 59);
		checkBox19.Location = location;
		this.chkRemarkBold1.Name = "chkRemarkBold1";
		System.Windows.Forms.CheckBox checkBox20 = this.chkRemarkBold1;
		size = new System.Drawing.Size(15, 14);
		checkBox20.Size = size;
		this.chkRemarkBold1.TabIndex = 21;
		this.chkRemarkBold1.UseVisualStyleBackColor = true;
		this.chkRemarkBold8.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkRemarkBold8;
		location = new System.Drawing.Point(105, 36);
		checkBox21.Location = location;
		this.chkRemarkBold8.Name = "chkRemarkBold8";
		System.Windows.Forms.CheckBox checkBox22 = this.chkRemarkBold8;
		size = new System.Drawing.Size(15, 14);
		checkBox22.Size = size;
		this.chkRemarkBold8.TabIndex = 52;
		this.chkRemarkBold8.UseVisualStyleBackColor = true;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label26;
		location = new System.Drawing.Point(59, 16);
		label15.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label16 = this.Label26;
		size = new System.Drawing.Size(36, 16);
		label16.Size = size;
		this.Label26.TabIndex = 95;
		this.Label26.Text = "Bold";
		this.chkRemarkBold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkRemarkBold;
		location = new System.Drawing.Point(71, 36);
		checkBox23.Location = location;
		this.chkRemarkBold.Name = "chkRemarkBold";
		System.Windows.Forms.CheckBox checkBox24 = this.chkRemarkBold;
		size = new System.Drawing.Size(15, 14);
		checkBox24.Size = size;
		this.chkRemarkBold.TabIndex = 19;
		this.chkRemarkBold.UseVisualStyleBackColor = true;
		this.txtRemarks8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtRemarks8;
		location = new System.Drawing.Point(29, 164);
		textBox15.Location = location;
		this.txtRemarks8.MaxLength = 255;
		this.txtRemarks8.Name = "txtRemarks8";
		System.Windows.Forms.TextBox textBox16 = this.txtRemarks8;
		size = new System.Drawing.Size(913, 22);
		textBox16.Size = size;
		this.txtRemarks8.TabIndex = 51;
		this.txtRemarks9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtRemarks9;
		location = new System.Drawing.Point(29, 186);
		textBox17.Location = location;
		this.txtRemarks9.MaxLength = 255;
		this.txtRemarks9.Name = "txtRemarks9";
		System.Windows.Forms.TextBox textBox18 = this.txtRemarks9;
		size = new System.Drawing.Size(913, 22);
		textBox18.Size = size;
		this.txtRemarks9.TabIndex = 53;
		this.Label29.AutoSize = true;
		this.Label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label29;
		location = new System.Drawing.Point(6, 167);
		label17.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label18 = this.Label29;
		size = new System.Drawing.Size(18, 16);
		label18.Size = size;
		this.Label29.TabIndex = 38;
		this.Label29.Text = "7.";
		this.Label30.AutoSize = true;
		this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label30;
		location = new System.Drawing.Point(6, 188);
		label19.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label20 = this.Label30;
		size = new System.Drawing.Size(18, 16);
		label20.Size = size;
		this.Label30.TabIndex = 39;
		this.Label30.Text = "8.";
		this.txtRemarks10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtRemarks10;
		location = new System.Drawing.Point(29, 208);
		textBox19.Location = location;
		this.txtRemarks10.MaxLength = 255;
		this.txtRemarks10.Name = "txtRemarks10";
		System.Windows.Forms.TextBox textBox20 = this.txtRemarks10;
		size = new System.Drawing.Size(913, 22);
		textBox20.Size = size;
		this.txtRemarks10.TabIndex = 55;
		this.txtRemarks11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtRemarks11;
		location = new System.Drawing.Point(29, 230);
		textBox21.Location = location;
		this.txtRemarks11.MaxLength = 255;
		this.txtRemarks11.Name = "txtRemarks11";
		System.Windows.Forms.TextBox textBox22 = this.txtRemarks11;
		size = new System.Drawing.Size(913, 22);
		textBox22.Size = size;
		this.txtRemarks11.TabIndex = 57;
		this.txtRemarks12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtRemarks12;
		location = new System.Drawing.Point(29, 252);
		textBox23.Location = location;
		this.txtRemarks12.MaxLength = 255;
		this.txtRemarks12.Name = "txtRemarks12";
		System.Windows.Forms.TextBox textBox24 = this.txtRemarks12;
		size = new System.Drawing.Size(913, 22);
		textBox24.Size = size;
		this.txtRemarks12.TabIndex = 59;
		this.Label32.AutoSize = true;
		this.Label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label32;
		location = new System.Drawing.Point(-1, 276);
		label21.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label22 = this.Label32;
		size = new System.Drawing.Size(25, 16);
		label22.Size = size;
		this.Label32.TabIndex = 89;
		this.Label32.Text = "12.";
		this.txtRemarks13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtRemarks13;
		location = new System.Drawing.Point(29, 274);
		textBox25.Location = location;
		this.txtRemarks13.MaxLength = 255;
		this.txtRemarks13.Name = "txtRemarks13";
		System.Windows.Forms.TextBox textBox26 = this.txtRemarks13;
		size = new System.Drawing.Size(913, 22);
		textBox26.Size = size;
		this.txtRemarks13.TabIndex = 61;
		this.Label33.AutoSize = true;
		this.Label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label33;
		location = new System.Drawing.Point(-1, 257);
		label23.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label24 = this.Label33;
		size = new System.Drawing.Size(25, 16);
		label24.Size = size;
		this.Label33.TabIndex = 88;
		this.Label33.Text = "11.";
		this.Label34.AutoSize = true;
		this.Label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label34;
		location = new System.Drawing.Point(6, 213);
		label25.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label26 = this.Label34;
		size = new System.Drawing.Size(18, 16);
		label26.Size = size;
		this.Label34.TabIndex = 86;
		this.Label34.Text = "9.";
		this.Label35.AutoSize = true;
		this.Label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label35;
		location = new System.Drawing.Point(-1, 235);
		label27.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label28 = this.Label35;
		size = new System.Drawing.Size(25, 16);
		label28.Size = size;
		this.Label35.TabIndex = 87;
		this.Label35.Text = "10.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(984, 566);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.Button1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSocietyMasterRecRek";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Society Master Update";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView5).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSocietyMasterRecRek_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmSocietyMasterRecRek_Load(object sender, EventArgs e)
	{
		grpVisible.Visible = false;
		GetFillGrid();
		lblId.Text = DataGridView1.Rows[0].Cells[0].Value.ToString();
		txtRemarks.Text = DataGridView1.Rows[0].Cells[1].Value.ToString();
		txtRemarks1.Text = DataGridView1.Rows[0].Cells[2].Value.ToString();
		txtRemarks2.Text = DataGridView1.Rows[0].Cells[3].Value.ToString();
		txtRemarks3.Text = DataGridView1.Rows[0].Cells[4].Value.ToString();
		txtRemarks4.Text = DataGridView1.Rows[0].Cells[5].Value.ToString();
		txtRemarks5.Text = DataGridView1.Rows[0].Cells[6].Value.ToString();
		txtRemarks8.Text = DataGridView1.Rows[0].Cells[7].Value.ToString();
		txtRemarks9.Text = DataGridView1.Rows[0].Cells[8].Value.ToString();
		txtRemarks10.Text = DataGridView1.Rows[0].Cells[9].Value.ToString();
		txtRemarks11.Text = DataGridView1.Rows[0].Cells[10].Value.ToString();
		txtRemarks12.Text = DataGridView1.Rows[0].Cells[11].Value.ToString();
		txtRemarks13.Text = DataGridView1.Rows[0].Cells[12].Value.ToString();
		chkRemarkBold.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[13].Value);
		chkRemarkBold1.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[14].Value);
		chkRemarkBold2.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[15].Value);
		chkRemarkBold3.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[16].Value);
		chkRemarkBold4.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[17].Value);
		chkRemarkBold5.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[18].Value);
		chkRemarkBold8.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[19].Value);
		chkRemarkBold9.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[20].Value);
		chkRemarkBold10.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[21].Value);
		chkRemarkBold11.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[22].Value);
		chkRemarkBold12.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[23].Value);
		chkRemarkBold13.Checked = Conversions.ToBoolean(DataGridView1.Rows[0].Cells[24].Value);
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT * FROM RecRek", oleDbConnection);
		DataTable dataTable = new DataTable("RecRek");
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
		string cmdText = "update RecRek set Remarks1 = '" + txtRemarks.Text + "',Remarks2 = '" + txtRemarks1.Text + "',Remarks3 = '" + txtRemarks2.Text + "',Remarks4 = '" + txtRemarks3.Text + "',Remarks5 = '" + txtRemarks4.Text + "',Remarks6 = '" + txtRemarks5.Text + "',Remarks7 = '" + txtRemarks8.Text + "',Remarks8 = '" + txtRemarks9.Text + "',Remarks9 = '" + txtRemarks10.Text + "',Remarks10 = '" + txtRemarks11.Text + "',Remarks11 = '" + txtRemarks12.Text + "',Remarks12 = '" + txtRemarks13.Text + "',Remarks1Bold = " + Conversions.ToString(chkRemarkBold.Checked) + ",Remarks2Bold = " + Conversions.ToString(chkRemarkBold1.Checked) + ",Remarks3Bold = " + Conversions.ToString(chkRemarkBold2.Checked) + ",Remarks4Bold = " + Conversions.ToString(chkRemarkBold3.Checked) + ",Remarks5Bold = " + Conversions.ToString(chkRemarkBold4.Checked) + ",Remarks6Bold = " + Conversions.ToString(chkRemarkBold5.Checked) + ",Remarks7Bold = " + Conversions.ToString(chkRemarkBold8.Checked) + ",Remarks8Bold = " + Conversions.ToString(chkRemarkBold9.Checked) + ",Remarks9Bold = " + Conversions.ToString(chkRemarkBold10.Checked) + ",Remarks10Bold = " + Conversions.ToString(chkRemarkBold11.Checked) + ",Remarks11Bold = " + Conversions.ToString(chkRemarkBold12.Checked) + ",Remarks12Bold = " + Conversions.ToString(chkRemarkBold13.Checked) + " where ID =" + Conversions.ToString(Conversion.Val(lblId.Text)) + "";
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
			txtRemarks1.Focus();
		}
	}

	private void chkRemarkBold_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks1.Focus();
		}
	}

	private void txtRemarks1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold1.Focus();
		}
	}

	private void chkRemarkBold1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks2.Focus();
		}
	}

	private void txtRemarks2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold2.Focus();
		}
	}

	private void chkRemarkBold2_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks3.Focus();
		}
	}

	private void txtRemarks3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold3.Focus();
		}
	}

	private void chkRemarkBold3_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks4.Focus();
		}
	}

	private void txtRemarks4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold4.Focus();
		}
	}

	private void chkRemarkBold4_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks5.Focus();
		}
	}

	private void txtRemarks5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold5.Focus();
		}
	}

	private void chkRemarkBold5_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
		}
	}

	private void txtRemarks8_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold8.Focus();
		}
	}

	private void chkRemarkBold8_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks9.Focus();
		}
	}

	private void txtRemarks9_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold9.Focus();
		}
	}

	private void chkRemarkBold9_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks10.Focus();
		}
	}

	private void txtRemarks10_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold10.Focus();
		}
	}

	private void chkRemarkBold10_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks11.Focus();
		}
	}

	private void txtRemarks11_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold11.Focus();
		}
	}

	private void chkRemarkBold11_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks12.Focus();
		}
	}

	private void txtRemarks12_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold12.Focus();
		}
	}

	private void chkRemarkBold12_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtRemarks13.Focus();
		}
	}

	private void txtRemarks13_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			chkRemarkBold13.Focus();
		}
	}

	private void chkRemarkBold13_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
		}
	}
}
