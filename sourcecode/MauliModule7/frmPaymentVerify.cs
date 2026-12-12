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
public class frmPaymentVerify : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("lblTrType")]
	private Label _lblTrType;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("grpVouDetails")]
	private GroupBox _grpVouDetails;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtChqNo")]
	private TextBox _txtChqNo;

	[AccessedThroughProperty("txtBillNo")]
	private TextBox _txtBillNo;

	[AccessedThroughProperty("txtChqDate")]
	private TextBox _txtChqDate;

	[AccessedThroughProperty("txtPart1")]
	private TextBox _txtPart1;

	[AccessedThroughProperty("txtPart2")]
	private TextBox _txtPart2;

	[AccessedThroughProperty("txtPerson")]
	private TextBox _txtPerson;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbSearch")]
	private ComboBox _cmbSearch;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

	[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column5")]
	private DataGridViewCheckBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewCheckBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewCheckBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewCheckBoxColumn _Column8;

	[AccessedThroughProperty("Column9")]
	private DataGridViewCheckBoxColumn _Column9;

	[AccessedThroughProperty("Column10")]
	private DataGridViewCheckBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewCheckBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewCheckBoxColumn _Column12;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("Column19")]
	private DataGridViewTextBoxColumn _Column19;

	[AccessedThroughProperty("Column20")]
	private DataGridViewTextBoxColumn _Column20;

	[AccessedThroughProperty("Column21")]
	private DataGridViewTextBoxColumn _Column21;

	[AccessedThroughProperty("Column22")]
	private DataGridViewTextBoxColumn _Column22;

	[AccessedThroughProperty("Column23")]
	private DataGridViewTextBoxColumn _Column23;

	[AccessedThroughProperty("Column24")]
	private DataGridViewTextBoxColumn _Column24;

	[AccessedThroughProperty("lblAllCheckUncheck")]
	private Label _lblAllCheckUncheck;

	private int cmpColumnNo;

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
			EventHandler value2 = DataGridView2_SelectionChanged;
			if (_DataGridView2 != null)
			{
				_DataGridView2.SelectionChanged -= value2;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.SelectionChanged += value2;
			}
		}
	}

	internal virtual Label lblTrType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrType = value;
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
			_Button2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn6 = value;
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

	internal virtual GroupBox grpVouDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpVouDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpVouDetails = value;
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

	internal virtual TextBox txtChqNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtChqNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtChqNo = value;
		}
	}

	internal virtual TextBox txtBillNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBillNo = value;
		}
	}

	internal virtual TextBox txtChqDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtChqDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtChqDate = value;
		}
	}

	internal virtual TextBox txtPart1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPart1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPart1 = value;
		}
	}

	internal virtual TextBox txtPart2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPart2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPart2 = value;
		}
	}

	internal virtual TextBox txtPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPerson = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column15 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column16 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column17 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column18 = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual ComboBox cmbSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbSearch_SelectedIndexChanged;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged -= value2;
			}
			_cmbSearch = value;
			if (_cmbSearch != null)
			{
				_cmbSearch.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox txtSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSearch_TextChanged;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged -= value2;
			}
			_txtSearch = value;
			if (_txtSearch != null)
			{
				_txtSearch.TextChanged += value2;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn8 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn9 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn10 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn14
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn15
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn15 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn16
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn16 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column4 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column5 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column6 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column7 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column8 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column9 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column10 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column11 = value;
		}
	}

	internal virtual DataGridViewCheckBoxColumn Column12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column19 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column20 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column21 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column22 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column23 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column24 = value;
		}
	}

	internal virtual Label lblAllCheckUncheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllCheckUncheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllCheckUncheck = value;
		}
	}

	[DebuggerNonUserCode]
	public frmPaymentVerify()
	{
		base.KeyDown += frmPaymentVerify_KeyDown;
		base.Load += frmPaymentVerify_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmPaymentVerify));
		this.btnExit = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.DataGridView3 = new System.Windows.Forms.DataGridView();
		this.lblTrType = new System.Windows.Forms.Label();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column7 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column8 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column9 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column10 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column11 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column12 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Button2 = new System.Windows.Forms.Button();
		this.DataGridView4 = new System.Windows.Forms.DataGridView();
		this.Column15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.grpVouDetails = new System.Windows.Forms.GroupBox();
		this.txtPerson = new System.Windows.Forms.TextBox();
		this.txtPart2 = new System.Windows.Forms.TextBox();
		this.txtPart1 = new System.Windows.Forms.TextBox();
		this.txtChqNo = new System.Windows.Forms.TextBox();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.txtChqDate = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSearch = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.lblAllCheckUncheck = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).BeginInit();
		this.grpVouDetails.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(463, 526);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(99, 33);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(346, 526);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(99, 33);
		button4.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Text = "&Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(38, 16);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(13, 17);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 13;
		this.DataGridView1.TabStop = false;
		this.GroupBox2.Controls.Add(this.lblAllCheckUncheck);
		this.GroupBox2.Controls.Add(this.DataGridView3);
		this.GroupBox2.Controls.Add(this.lblTrType);
		this.GroupBox2.Controls.Add(this.DataGridView1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(735, 526);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(245, 38);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 23;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "    Alter Voucher ";
		this.GroupBox2.Visible = false;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView3;
		location = new System.Drawing.Point(57, 18);
		dataGridView3.Location = location;
		this.DataGridView3.Name = "DataGridView3";
		this.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView3;
		size = new System.Drawing.Size(23, 14);
		dataGridView4.Size = size;
		this.DataGridView3.TabIndex = 30;
		this.DataGridView3.TabStop = false;
		this.lblTrType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTrType;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.lblTrType.Name = "lblTrType";
		System.Windows.Forms.Label label2 = this.lblTrType;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.lblTrType.TabIndex = 29;
		this.lblTrType.Text = "Pymt";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView2.Columns.AddRange(this.Column1, this.Column2, this.Column3, this.Column4, this.Column5, this.Column6, this.Column7, this.Column8, this.Column9, this.Column10, this.Column11, this.Column12, this.Column13, this.Column14, this.Column19, this.Column20, this.Column21, this.Column22, this.Column23, this.Column24);
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		location = new System.Drawing.Point(0, -1);
		dataGridView5.Location = location;
		this.DataGridView2.MultiSelect = false;
		this.DataGridView2.Name = "DataGridView2";
		this.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(873, 316);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 11;
		this.Column1.HeaderText = "Type";
		this.Column1.Name = "Column1";
		this.Column1.Width = 70;
		this.Column2.HeaderText = "No";
		this.Column2.Name = "Column2";
		this.Column2.Width = 80;
		this.Column3.HeaderText = "Date";
		this.Column3.Name = "Column3";
		this.Column3.Width = 80;
		this.Column4.HeaderText = "Amount";
		this.Column4.Name = "Column4";
		this.Column5.HeaderText = "Check";
		this.Column5.Name = "Column5";
		this.Column5.Width = 50;
		this.Column6.HeaderText = "No Committee sign";
		this.Column6.Name = "Column6";
		this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.Column6.Width = 50;
		this.Column7.HeaderText = "No Receiver Sign";
		this.Column7.Name = "Column7";
		this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.Column7.Width = 50;
		this.Column8.HeaderText = "No Supporting";
		this.Column8.Name = "Column8";
		this.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.Column8.Width = 50;
		this.Column9.HeaderText = "No Meeting Approve";
		this.Column9.Name = "Column9";
		this.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.Column9.Width = 50;
		this.Column10.HeaderText = "No TDS Deduct";
		this.Column10.Name = "Column10";
		this.Column10.Width = 50;
		this.Column11.HeaderText = "No Voucher";
		this.Column11.Name = "Column11";
		this.Column11.Width = 50;
		this.Column12.HeaderText = "Excess Cash";
		this.Column12.Name = "Column12";
		this.Column12.Width = 50;
		this.Column13.HeaderText = "Remark";
		this.Column13.Name = "Column13";
		this.Column14.HeaderText = "Remark1";
		this.Column14.Name = "Column14";
		this.Column19.HeaderText = "Chq No.";
		this.Column19.Name = "Column19";
		this.Column20.HeaderText = "Bill No.";
		this.Column20.Name = "Column20";
		this.Column21.HeaderText = "Person Name";
		this.Column21.Name = "Column21";
		this.Column22.HeaderText = "Particular";
		this.Column22.Name = "Column22";
		this.Column23.HeaderText = "Particular1";
		this.Column23.Name = "Column23";
		this.Column24.HeaderText = "Cash / Bank";
		this.Column24.Name = "Column24";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(536, 527);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button6.Size = size;
		this.Button2.TabIndex = 83;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView4.Columns.AddRange(this.Column15, this.Column16, this.Column17, this.Column18);
		System.Windows.Forms.DataGridView dataGridView7 = this.DataGridView4;
		location = new System.Drawing.Point(15, 16);
		dataGridView7.Location = location;
		this.DataGridView4.Name = "DataGridView4";
		System.Windows.Forms.DataGridView dataGridView8 = this.DataGridView4;
		size = new System.Drawing.Size(399, 163);
		dataGridView8.Size = size;
		this.DataGridView4.TabIndex = 84;
		this.DataGridView4.TabStop = false;
		this.Column15.HeaderText = "Code";
		this.Column15.Name = "Column15";
		this.Column15.Width = 50;
		this.Column16.HeaderText = "Account Name";
		this.Column16.Name = "Column16";
		this.Column16.Width = 200;
		this.Column17.HeaderText = "Debit";
		this.Column17.Name = "Column17";
		this.Column17.Width = 70;
		this.Column18.HeaderText = "Credit";
		this.Column18.Name = "Column18";
		this.Column18.Width = 70;
		this.grpVouDetails.Controls.Add(this.txtPerson);
		this.grpVouDetails.Controls.Add(this.txtPart2);
		this.grpVouDetails.Controls.Add(this.txtPart1);
		this.grpVouDetails.Controls.Add(this.txtChqNo);
		this.grpVouDetails.Controls.Add(this.txtBillNo);
		this.grpVouDetails.Controls.Add(this.txtChqDate);
		this.grpVouDetails.Controls.Add(this.Label11);
		this.grpVouDetails.Controls.Add(this.Label10);
		this.grpVouDetails.Controls.Add(this.Label9);
		this.grpVouDetails.Controls.Add(this.Label8);
		this.grpVouDetails.Controls.Add(this.Label7);
		this.grpVouDetails.Controls.Add(this.DataGridView4);
		System.Windows.Forms.GroupBox groupBox3 = this.grpVouDetails;
		location = new System.Drawing.Point(12, 324);
		groupBox3.Location = location;
		this.grpVouDetails.Name = "grpVouDetails";
		System.Windows.Forms.GroupBox groupBox4 = this.grpVouDetails;
		size = new System.Drawing.Size(968, 192);
		groupBox4.Size = size;
		this.grpVouDetails.TabIndex = 85;
		this.grpVouDetails.TabStop = false;
		this.grpVouDetails.Text = "Voucher Details";
		this.txtPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtPerson;
		location = new System.Drawing.Point(493, 148);
		textBox.Location = location;
		this.txtPerson.MaxLength = 80;
		this.txtPerson.Multiline = true;
		this.txtPerson.Name = "txtPerson";
		System.Windows.Forms.TextBox textBox2 = this.txtPerson;
		size = new System.Drawing.Size(469, 36);
		textBox2.Size = size;
		this.txtPerson.TabIndex = 103;
		this.txtPart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtPart2;
		location = new System.Drawing.Point(493, 103);
		textBox3.Location = location;
		this.txtPart2.MaxLength = 80;
		this.txtPart2.Multiline = true;
		this.txtPart2.Name = "txtPart2";
		System.Windows.Forms.TextBox textBox4 = this.txtPart2;
		size = new System.Drawing.Size(469, 36);
		textBox4.Size = size;
		this.txtPart2.TabIndex = 102;
		this.txtPart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtPart1;
		location = new System.Drawing.Point(493, 64);
		textBox5.Location = location;
		this.txtPart1.MaxLength = 80;
		this.txtPart1.Multiline = true;
		this.txtPart1.Name = "txtPart1";
		System.Windows.Forms.TextBox textBox6 = this.txtPart1;
		size = new System.Drawing.Size(469, 36);
		textBox6.Size = size;
		this.txtPart1.TabIndex = 101;
		this.txtChqNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtChqNo;
		location = new System.Drawing.Point(493, 16);
		textBox7.Location = location;
		this.txtChqNo.MaxLength = 25;
		this.txtChqNo.Name = "txtChqNo";
		System.Windows.Forms.TextBox textBox8 = this.txtChqNo;
		size = new System.Drawing.Size(196, 22);
		textBox8.Size = size;
		this.txtChqNo.TabIndex = 98;
		this.txtBillNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtBillNo;
		location = new System.Drawing.Point(493, 39);
		textBox9.Location = location;
		this.txtBillNo.MaxLength = 80;
		this.txtBillNo.Name = "txtBillNo";
		System.Windows.Forms.TextBox textBox10 = this.txtBillNo;
		size = new System.Drawing.Size(469, 22);
		textBox10.Size = size;
		this.txtBillNo.TabIndex = 100;
		this.txtChqDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtChqDate;
		location = new System.Drawing.Point(765, 16);
		textBox11.Location = location;
		this.txtChqDate.MaxLength = 20;
		this.txtChqDate.Name = "txtChqDate";
		System.Windows.Forms.TextBox textBox12 = this.txtChqDate;
		size = new System.Drawing.Size(197, 22);
		textBox12.Size = size;
		this.txtChqDate.TabIndex = 99;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label11;
		location = new System.Drawing.Point(430, 61);
		label3.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label4 = this.Label11;
		size = new System.Drawing.Size(64, 16);
		label4.Size = size;
		this.Label11.TabIndex = 97;
		this.Label11.Text = "Particular";
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label10;
		location = new System.Drawing.Point(430, 154);
		label5.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label6 = this.Label10;
		size = new System.Drawing.Size(54, 16);
		label6.Size = size;
		this.Label10.TabIndex = 96;
		this.Label10.Text = "Person ";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label9;
		location = new System.Drawing.Point(430, 39);
		label7.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label8 = this.Label9;
		size = new System.Drawing.Size(50, 16);
		label8.Size = size;
		this.Label9.TabIndex = 95;
		this.Label9.Text = "Bill No.";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label8;
		location = new System.Drawing.Point(695, 19);
		label9.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label10 = this.Label8;
		size = new System.Drawing.Size(64, 16);
		label10.Size = size;
		this.Label8.TabIndex = 94;
		this.Label8.Text = "Chq.Date";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(430, 18);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(56, 16);
		label12.Size = size;
		this.Label7.TabIndex = 93;
		this.Label7.Text = "Chq.No.";
		this.GroupBox1.Controls.Add(this.cmbSearch);
		this.GroupBox1.Controls.Add(this.txtSearch);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(879, 118);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(110, 90);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 86;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search By";
		this.cmbSearch.FormattingEnabled = true;
		this.cmbSearch.Items.AddRange(new object[8] { "Amount", "Cheque No.", "Bill No.", "Person Name", "Particular", "Particular1", "Cash/Bank", "Voucher No." });
		System.Windows.Forms.ComboBox comboBox = this.cmbSearch;
		location = new System.Drawing.Point(4, 19);
		comboBox.Location = location;
		this.cmbSearch.Name = "cmbSearch";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSearch;
		size = new System.Drawing.Size(102, 21);
		comboBox2.Size = size;
		this.cmbSearch.TabIndex = 5;
		System.Windows.Forms.TextBox textBox13 = this.txtSearch;
		location = new System.Drawing.Point(4, 54);
		textBox13.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox14 = this.txtSearch;
		size = new System.Drawing.Size(102, 20);
		textBox14.Size = size;
		this.txtSearch.TabIndex = 6;
		this.DataGridViewTextBoxColumn1.HeaderText = "Type";
		this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this.DataGridViewTextBoxColumn1.Width = 70;
		this.DataGridViewTextBoxColumn2.HeaderText = "No";
		this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this.DataGridViewTextBoxColumn2.Width = 80;
		this.DataGridViewTextBoxColumn3.HeaderText = "Amount";
		this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this.DataGridViewTextBoxColumn3.Width = 70;
		this.DataGridViewTextBoxColumn4.HeaderText = "Amount";
		this.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this.DataGridViewTextBoxColumn5.HeaderText = "Remark";
		this.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this.DataGridViewTextBoxColumn6.HeaderText = "Remark1";
		this.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this.DataGridViewTextBoxColumn7.HeaderText = "Code";
		this.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this.DataGridViewTextBoxColumn7.Width = 50;
		this.DataGridViewTextBoxColumn8.HeaderText = "Account Name";
		this.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this.DataGridViewTextBoxColumn8.Width = 200;
		this.DataGridViewTextBoxColumn9.HeaderText = "Debit";
		this.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
		this.DataGridViewTextBoxColumn9.Width = 70;
		this.DataGridViewTextBoxColumn10.HeaderText = "Credit";
		this.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
		this.DataGridViewTextBoxColumn10.Width = 70;
		this.DataGridViewTextBoxColumn11.HeaderText = "Particular1";
		this.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
		this.DataGridViewTextBoxColumn12.HeaderText = "Cash / Bank";
		this.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
		this.DataGridViewTextBoxColumn13.HeaderText = "Code";
		this.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
		this.DataGridViewTextBoxColumn13.Width = 50;
		this.DataGridViewTextBoxColumn14.HeaderText = "Account Name";
		this.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
		this.DataGridViewTextBoxColumn14.Width = 200;
		this.DataGridViewTextBoxColumn15.HeaderText = "Debit";
		this.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
		this.DataGridViewTextBoxColumn15.Width = 70;
		this.DataGridViewTextBoxColumn16.HeaderText = "Credit";
		this.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16";
		this.DataGridViewTextBoxColumn16.Width = 70;
		this.lblAllCheckUncheck.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblAllCheckUncheck;
		location = new System.Drawing.Point(107, 13);
		label13.Location = location;
		this.lblAllCheckUncheck.Name = "lblAllCheckUncheck";
		System.Windows.Forms.Label label14 = this.lblAllCheckUncheck;
		size = new System.Drawing.Size(26, 13);
		label14.Size = size;
		this.lblAllCheckUncheck.TabIndex = 31;
		this.lblAllCheckUncheck.Text = "ALL";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(992, 571);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.grpVouDetails);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.DataGridView2);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.Button2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPaymentVerify";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Payment Voucher List";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DataGridView4).EndInit();
		this.grpVouDetails.ResumeLayout(false);
		this.grpVouDetails.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	public DataSet GetFillGrid()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocTran");
		if (Operators.CompareString(lblAllCheckUncheck.Text, "ALL", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.ChqNo, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccName, SocTran.MainAccount, SocAuditLog.ID FROM SocAuditLog INNER JOIN SocTran ON (SocAuditLog.TranNo = SocTran.SubTranNo) AND (SocAuditLog.TranSubType = SocTran.SubTranType) WHERE(((SocTran.MainAccount) = 'Y')) ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
		}
		if (Operators.CompareString(lblAllCheckUncheck.Text, "CHECK", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.ChqNo, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccName, SocTran.MainAccount, SocAuditLog.ID FROM SocAuditLog INNER JOIN SocTran ON (SocAuditLog.TranNo = SocTran.SubTranNo) AND (SocAuditLog.TranSubType = SocTran.SubTranType) WHERE(((SocTran.MainAccount) = 'Y') AND SocAuditLog.AllOk = True) ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
		}
		if (Operators.CompareString(lblAllCheckUncheck.Text, "UNCHECK", false) == 0)
		{
			oleDbDataAdapter = new OleDbDataAdapter("SELECT SocAuditLog.TranSubType, SocAuditLog.TranNo, SocAuditLog.TranDate, SocAuditLog.TranAmount, SocAuditLog.AllOk, SocAuditLog.NoCommitteeSign, SocAuditLog.NoReceiverSign, SocAuditLog.NoSupporting, SocAuditLog.NoMeetingApprov, SocAuditLog.NoTDS, SocAuditLog.NoVoucher, SocAuditLog.ExcessCash, SocAuditLog.AuditRem, SocAuditLog.AuditRem1, SocTran.ChqNo, SocTran.BankName, SocTran.PartyName, SocTran.AccPart, SocTran.AccPart1, SocTran.AccName, SocTran.MainAccount, SocAuditLog.ID FROM SocAuditLog INNER JOIN SocTran ON (SocAuditLog.TranNo = SocTran.SubTranNo) AND (SocAuditLog.TranSubType = SocTran.SubTranType) WHERE(((SocTran.MainAccount) = 'Y') AND SocAuditLog.AllOk = False) ORDER BY SocAuditLog.TranSubType, SocAuditLog.TranNo", oleDbConnection);
		}
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.ColumnCount = 22;
		DataGridView2.RowCount = 0;
		checked
		{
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
				DataGridView2.Rows.Add();
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[0].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[1].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[2].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[3].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[4].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[5].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[6].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[6].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[7].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[7].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[8].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[8].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[9].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[9].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[10].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[10].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[11].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[11].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[12].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[12].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[13].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[13].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[14].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[14].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[15].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[15].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[16].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[16].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[17].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[17].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[18].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[18].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[19].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[19].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[20].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[20].Value);
				DataGridView2.Rows[DataGridView2.RowCount - 1].Cells[21].Value = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[num2].Cells[21].Value);
				num2++;
			}
			DataGridView2.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void frmPaymentVerify_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmPaymentVerify_Load(object sender, EventArgs e)
	{
		GetFillGrid();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public DataSet GetFillGrid2()
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
		DataTable dataTable = new DataTable("SocTran");
		oleDbDataAdapter = new OleDbDataAdapter("SELECT SocTran.SubTranType, SocTran.SubTranNo, SocTran.SocTranAmount, SocTran.SocTranAmountR, SocAccount.AccCode, SocAccount.AccName, SocTran.MainAccount, SocTran.ChqNo, SocTran.ChqDt, SocTran.BankName, SocTran.AccPart, SocTran.AccPart1, SocTran.PartyName FROM SocTran INNER JOIN SocAccount ON SocTran.SocAccountMainId = SocAccount.SocAccountMainId WHERE(((SocTran.SocTranType) = 'Pymt') And ((SocTran.SubTranType) = '" + DataGridView2.CurrentRow.Cells[0].Value.ToString().Trim() + "') And ((SocTran.SubTranNo) = " + DataGridView2.CurrentRow.Cells[1].Value.ToString().Trim() + ")) ORDER BY SocTran.MainAccount DESC", oleDbConnection);
		oleDbDataAdapter.Fill(dataTable);
		DataGridView3.DataSource = dataTable;
		DataGridView3.ReadOnly = true;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.ColumnCount = 4;
		DataGridView4.RowCount = 0;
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
				DataGridView4.Rows.Add();
				DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[0].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[4].Value);
				DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[5].Value);
				if (Operators.CompareString(DataGridView3.Rows[num2].Cells[6].Value.ToString().Trim(), "Y", false) == 0)
				{
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = "";
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[3].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[3].Value);
					DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.BackColor = Color.Brown;
					DataGridView4.Rows[DataGridView4.RowCount - 1].DefaultCellStyle.ForeColor = Color.Yellow;
					DataGridView4.Rows.Add();
				}
				else if (Operators.ConditionalCompareObjectLess(DataGridView3.Rows[num2].Cells[2].Value, (object)0, false))
				{
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = "";
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[3].Value = Operators.NegateObject(DataGridView3.Rows[num2].Cells[2].Value);
				}
				else
				{
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(DataGridView3.Rows[num2].Cells[2].Value);
					DataGridView4.Rows[DataGridView4.RowCount - 1].Cells[3].Value = "";
				}
				num2++;
			}
			txtChqNo.Text = DataGridView3.Rows[0].Cells[7].Value.ToString();
			txtChqDate.Text = DataGridView3.Rows[0].Cells[8].Value.ToString();
			txtBillNo.Text = DataGridView3.Rows[0].Cells[9].Value.ToString();
			txtPart1.Text = DataGridView3.Rows[0].Cells[10].Value.ToString();
			txtPart2.Text = DataGridView3.Rows[0].Cells[11].Value.ToString();
			txtPerson.Text = DataGridView3.Rows[0].Cells[12].Value.ToString();
			DataGridView4.ClearSelection();
			oleDbConnection.Close();
			DataSet result = default(DataSet);
			return result;
		}
	}

	private void DataGridView2_SelectionChanged(object sender, EventArgs e)
	{
		if ((DataGridView2.CurrentCell.RowIndex == 0) & (DataGridView2.CurrentCell.ColumnIndex == 0))
		{
			DataGridView4.ReadOnly = true;
			DataGridView4.RowHeadersVisible = false;
			DataGridView4.AllowUserToAddRows = false;
			DataGridView4.ColumnCount = 10;
			DataGridView4.RowCount = 0;
		}
		else
		{
			GetFillGrid2();
		}
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		checked
		{
			if (Operators.CompareString(txtSearch.Text, "", false) == 0)
			{
				int num = DataGridView2.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataGridView2.Rows[num2].Visible = true;
						num2++;
						continue;
					}
					break;
				}
				return;
			}
			int num5 = DataGridView2.RowCount - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView2.Rows[num6].Visible = false;
				num6++;
			}
			int num8 = DataGridView2.RowCount - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				int num11 = Strings.Len(DataGridView2.Rows[num9].Cells[cmpColumnNo].Value.ToString().Trim());
				int num12 = 1;
				while (true)
				{
					int num13 = num12;
					num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					if (Strings.InStr(Strings.UCase(Strings.Mid(DataGridView2.Rows[num9].Cells[cmpColumnNo].Value.ToString().Trim(), num12, Strings.Len(txtSearch.Text.Trim()))), Strings.UCase(Strings.Trim(txtSearch.Text.Trim())), (CompareMethod)0) == 1)
					{
						DataGridView2.Rows[num9].Visible = true;
					}
					num12++;
				}
				num9++;
			}
		}
	}

	private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbSearch.SelectedIndex == 0)
		{
			cmpColumnNo = 3;
		}
		if (cmbSearch.SelectedIndex == 1)
		{
			cmpColumnNo = 14;
		}
		if (cmbSearch.SelectedIndex == 2)
		{
			cmpColumnNo = 15;
		}
		if (cmbSearch.SelectedIndex == 3)
		{
			cmpColumnNo = 16;
		}
		if (cmbSearch.SelectedIndex == 4)
		{
			cmpColumnNo = 17;
		}
		if (cmbSearch.SelectedIndex == 5)
		{
			cmpColumnNo = 18;
		}
		if (cmbSearch.SelectedIndex == 6)
		{
			cmpColumnNo = 19;
		}
		if (cmbSearch.SelectedIndex == 7)
		{
			cmpColumnNo = 2;
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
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
				DataGridView2.Rows[num2].Cells[12].Value = DataGridView2.Rows[num2].Cells[12].Value.ToString().Replace("'", "''");
				DataGridView2.Rows[num2].Cells[13].Value = DataGridView2.Rows[num2].Cells[13].Value.ToString().Replace("'", "''");
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"update SocAuditLog set AllOk = ", DataGridView2.Rows[num2].Cells[4].Value), (object)","), (object)"NoCommitteeSign = "), DataGridView2.Rows[num2].Cells[5].Value), (object)","), (object)"NoReceiverSign = "), DataGridView2.Rows[num2].Cells[6].Value), (object)","), (object)"NoSupporting = "), DataGridView2.Rows[num2].Cells[7].Value), (object)","), (object)"NoMeetingApprov = "), DataGridView2.Rows[num2].Cells[8].Value), (object)","), (object)"NoTDS = "), DataGridView2.Rows[num2].Cells[9].Value), (object)","), (object)"NoVoucher = "), DataGridView2.Rows[num2].Cells[10].Value), (object)","), (object)"ExcessCash = "), DataGridView2.Rows[num2].Cells[11].Value), (object)","), (object)"AuditRem = '"), (object)DataGridView2.Rows[num2].Cells[12].Value.ToString()), (object)"',"), (object)"AuditRem1 = '"), (object)DataGridView2.Rows[num2].Cells[13].Value.ToString()), (object)"'"), (object)" where ID ="), (object)Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[21].Value))), (object)""));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand.ExecuteNonQuery();
				oleDbConnection.Close();
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
				num2++;
			}
			Close();
		}
	}
}
