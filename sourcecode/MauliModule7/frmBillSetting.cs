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
public class frmBillSetting : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnSelect1")]
	private Button _btnSelect1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("btnSelect14")]
	private Button _btnSelect14;

	[AccessedThroughProperty("btnSelect4")]
	private Button _btnSelect4;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("btnSelect3")]
	private Button _btnSelect3;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("btnSelect9")]
	private Button _btnSelect9;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("btnSelect21")]
	private Button _btnSelect21;

	[AccessedThroughProperty("btnSelect20")]
	private Button _btnSelect20;

	[AccessedThroughProperty("btnSelect16")]
	private Button _btnSelect16;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("btnSelect7")]
	private Button _btnSelect7;

	[AccessedThroughProperty("btnSelect15")]
	private Button _btnSelect15;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("btnSelect2")]
	private Button _btnSelect2;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("btnSelect8")]
	private Button _btnSelect8;

	[AccessedThroughProperty("btnSelect13")]
	private Button _btnSelect13;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("btnSelect10")]
	private Button _btnSelect10;

	[AccessedThroughProperty("btnSelect19")]
	private Button _btnSelect19;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("btnSelect17")]
	private Button _btnSelect17;

	[AccessedThroughProperty("btnSelect12")]
	private Button _btnSelect12;

	[AccessedThroughProperty("btnSelect11")]
	private Button _btnSelect11;

	[AccessedThroughProperty("btnSelect18")]
	private Button _btnSelect18;

	[AccessedThroughProperty("btnSelect6")]
	private Button _btnSelect6;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("btnSelect5")]
	private Button _btnSelect5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtShname1")]
	private TextBox _txtShname1;

	[AccessedThroughProperty("lblName1")]
	private Label _lblName1;

	[AccessedThroughProperty("txtShname2")]
	private TextBox _txtShname2;

	[AccessedThroughProperty("lblName2")]
	private Label _lblName2;

	[AccessedThroughProperty("txtShname3")]
	private TextBox _txtShname3;

	[AccessedThroughProperty("lblName3")]
	private Label _lblName3;

	[AccessedThroughProperty("txtShname4")]
	private TextBox _txtShname4;

	[AccessedThroughProperty("lblName4")]
	private Label _lblName4;

	[AccessedThroughProperty("txtShname5")]
	private TextBox _txtShname5;

	[AccessedThroughProperty("lblName5")]
	private Label _lblName5;

	[AccessedThroughProperty("txtShname6")]
	private TextBox _txtShname6;

	[AccessedThroughProperty("lblName6")]
	private Label _lblName6;

	[AccessedThroughProperty("txtShname7")]
	private TextBox _txtShname7;

	[AccessedThroughProperty("lblName7")]
	private Label _lblName7;

	[AccessedThroughProperty("txtShname8")]
	private TextBox _txtShname8;

	[AccessedThroughProperty("lblName8")]
	private Label _lblName8;

	[AccessedThroughProperty("txtShname9")]
	private TextBox _txtShname9;

	[AccessedThroughProperty("lblName9")]
	private Label _lblName9;

	[AccessedThroughProperty("txtShname10")]
	private TextBox _txtShname10;

	[AccessedThroughProperty("lblName10")]
	private Label _lblName10;

	[AccessedThroughProperty("txtShname11")]
	private TextBox _txtShname11;

	[AccessedThroughProperty("lblName11")]
	private Label _lblName11;

	[AccessedThroughProperty("txtShname12")]
	private TextBox _txtShname12;

	[AccessedThroughProperty("lblName12")]
	private Label _lblName12;

	[AccessedThroughProperty("txtShname13")]
	private TextBox _txtShname13;

	[AccessedThroughProperty("lblName13")]
	private Label _lblName13;

	[AccessedThroughProperty("txtShname14")]
	private TextBox _txtShname14;

	[AccessedThroughProperty("lblName14")]
	private Label _lblName14;

	[AccessedThroughProperty("txtShname15")]
	private TextBox _txtShname15;

	[AccessedThroughProperty("lblName15")]
	private Label _lblName15;

	[AccessedThroughProperty("txtShname16")]
	private TextBox _txtShname16;

	[AccessedThroughProperty("lblName16")]
	private Label _lblName16;

	[AccessedThroughProperty("txtShname17")]
	private TextBox _txtShname17;

	[AccessedThroughProperty("lblName17")]
	private Label _lblName17;

	[AccessedThroughProperty("txtShname18")]
	private TextBox _txtShname18;

	[AccessedThroughProperty("lblName18")]
	private Label _lblName18;

	[AccessedThroughProperty("txtShname19")]
	private TextBox _txtShname19;

	[AccessedThroughProperty("lblName19")]
	private Label _lblName19;

	[AccessedThroughProperty("txtShname20")]
	private TextBox _txtShname20;

	[AccessedThroughProperty("lblName20")]
	private Label _lblName20;

	[AccessedThroughProperty("txtShname21")]
	private TextBox _txtShname21;

	[AccessedThroughProperty("lblName21")]
	private Label _lblName21;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("txtCode21")]
	private TextBox _txtCode21;

	[AccessedThroughProperty("txtCode20")]
	private TextBox _txtCode20;

	[AccessedThroughProperty("txtCode19")]
	private TextBox _txtCode19;

	[AccessedThroughProperty("txtCode18")]
	private TextBox _txtCode18;

	[AccessedThroughProperty("txtCode17")]
	private TextBox _txtCode17;

	[AccessedThroughProperty("txtCode16")]
	private TextBox _txtCode16;

	[AccessedThroughProperty("txtCode15")]
	private TextBox _txtCode15;

	[AccessedThroughProperty("txtCode14")]
	private TextBox _txtCode14;

	[AccessedThroughProperty("txtCode13")]
	private TextBox _txtCode13;

	[AccessedThroughProperty("txtCode12")]
	private TextBox _txtCode12;

	[AccessedThroughProperty("txtCode11")]
	private TextBox _txtCode11;

	[AccessedThroughProperty("txtCode10")]
	private TextBox _txtCode10;

	[AccessedThroughProperty("txtCode9")]
	private TextBox _txtCode9;

	[AccessedThroughProperty("txtCode8")]
	private TextBox _txtCode8;

	[AccessedThroughProperty("txtCode7")]
	private TextBox _txtCode7;

	[AccessedThroughProperty("txtCode6")]
	private TextBox _txtCode6;

	[AccessedThroughProperty("txtCode5")]
	private TextBox _txtCode5;

	[AccessedThroughProperty("txtCode4")]
	private TextBox _txtCode4;

	[AccessedThroughProperty("txtCode3")]
	private TextBox _txtCode3;

	[AccessedThroughProperty("txtCode2")]
	private TextBox _txtCode2;

	[AccessedThroughProperty("txtCode1")]
	private TextBox _txtCode1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("lblAccCode21")]
	private Label _lblAccCode21;

	[AccessedThroughProperty("lblAccCode20")]
	private Label _lblAccCode20;

	[AccessedThroughProperty("lblAccCode19")]
	private Label _lblAccCode19;

	[AccessedThroughProperty("lblAccCode18")]
	private Label _lblAccCode18;

	[AccessedThroughProperty("lblAccCode17")]
	private Label _lblAccCode17;

	[AccessedThroughProperty("lblAccCode16")]
	private Label _lblAccCode16;

	[AccessedThroughProperty("lblAccCode15")]
	private Label _lblAccCode15;

	[AccessedThroughProperty("lblAccCode14")]
	private Label _lblAccCode14;

	[AccessedThroughProperty("lblAccCode13")]
	private Label _lblAccCode13;

	[AccessedThroughProperty("lblAccCode12")]
	private Label _lblAccCode12;

	[AccessedThroughProperty("lblAccCode11")]
	private Label _lblAccCode11;

	[AccessedThroughProperty("lblAccCode10")]
	private Label _lblAccCode10;

	[AccessedThroughProperty("lblAccCode9")]
	private Label _lblAccCode9;

	[AccessedThroughProperty("lblAccCode8")]
	private Label _lblAccCode8;

	[AccessedThroughProperty("lblAccCode7")]
	private Label _lblAccCode7;

	[AccessedThroughProperty("lblAccCode6")]
	private Label _lblAccCode6;

	[AccessedThroughProperty("lblAccCode5")]
	private Label _lblAccCode5;

	[AccessedThroughProperty("lblAccCode4")]
	private Label _lblAccCode4;

	[AccessedThroughProperty("lblAccCode3")]
	private Label _lblAccCode3;

	[AccessedThroughProperty("lblAccCode2")]
	private Label _lblAccCode2;

	[AccessedThroughProperty("lblAccCode1")]
	private Label _lblAccCode1;

	[AccessedThroughProperty("grpVisible")]
	private GroupBox _grpVisible;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("grpGSTApplicable")]
	private GroupBox _grpGSTApplicable;

	[AccessedThroughProperty("chk21")]
	private CheckBox _chk21;

	[AccessedThroughProperty("chk20")]
	private CheckBox _chk20;

	[AccessedThroughProperty("chk19")]
	private CheckBox _chk19;

	[AccessedThroughProperty("chk18")]
	private CheckBox _chk18;

	[AccessedThroughProperty("chk17")]
	private CheckBox _chk17;

	[AccessedThroughProperty("chk16")]
	private CheckBox _chk16;

	[AccessedThroughProperty("chk15")]
	private CheckBox _chk15;

	[AccessedThroughProperty("chk14")]
	private CheckBox _chk14;

	[AccessedThroughProperty("chk13")]
	private CheckBox _chk13;

	[AccessedThroughProperty("chk12")]
	private CheckBox _chk12;

	[AccessedThroughProperty("chk11")]
	private CheckBox _chk11;

	[AccessedThroughProperty("chk10")]
	private CheckBox _chk10;

	[AccessedThroughProperty("chk9")]
	private CheckBox _chk9;

	[AccessedThroughProperty("chk8")]
	private CheckBox _chk8;

	[AccessedThroughProperty("chk7")]
	private CheckBox _chk7;

	[AccessedThroughProperty("chk6")]
	private CheckBox _chk6;

	[AccessedThroughProperty("chk5")]
	private CheckBox _chk5;

	[AccessedThroughProperty("chk4")]
	private CheckBox _chk4;

	[AccessedThroughProperty("chk3")]
	private CheckBox _chk3;

	[AccessedThroughProperty("chk2")]
	private CheckBox _chk2;

	[AccessedThroughProperty("chk1")]
	private CheckBox _chk1;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtRate21")]
	private TextBox _txtRate21;

	[AccessedThroughProperty("txtRate20")]
	private TextBox _txtRate20;

	[AccessedThroughProperty("txtRate19")]
	private TextBox _txtRate19;

	[AccessedThroughProperty("txtRate18")]
	private TextBox _txtRate18;

	[AccessedThroughProperty("txtRate17")]
	private TextBox _txtRate17;

	[AccessedThroughProperty("txtRate16")]
	private TextBox _txtRate16;

	[AccessedThroughProperty("txtRate15")]
	private TextBox _txtRate15;

	[AccessedThroughProperty("txtRate14")]
	private TextBox _txtRate14;

	[AccessedThroughProperty("txtRate13")]
	private TextBox _txtRate13;

	[AccessedThroughProperty("txtRate12")]
	private TextBox _txtRate12;

	[AccessedThroughProperty("txtRate11")]
	private TextBox _txtRate11;

	[AccessedThroughProperty("txtRate10")]
	private TextBox _txtRate10;

	[AccessedThroughProperty("txtRate9")]
	private TextBox _txtRate9;

	[AccessedThroughProperty("txtRate8")]
	private TextBox _txtRate8;

	[AccessedThroughProperty("txtRate7")]
	private TextBox _txtRate7;

	[AccessedThroughProperty("txtRate6")]
	private TextBox _txtRate6;

	[AccessedThroughProperty("txtRate5")]
	private TextBox _txtRate5;

	[AccessedThroughProperty("txtRate4")]
	private TextBox _txtRate4;

	[AccessedThroughProperty("txtRate3")]
	private TextBox _txtRate3;

	[AccessedThroughProperty("txtRate2")]
	private TextBox _txtRate2;

	[AccessedThroughProperty("txtRate1")]
	private TextBox _txtRate1;

	[AccessedThroughProperty("txtRound21")]
	private TextBox _txtRound21;

	[AccessedThroughProperty("txtRound20")]
	private TextBox _txtRound20;

	[AccessedThroughProperty("txtRound19")]
	private TextBox _txtRound19;

	[AccessedThroughProperty("txtRound18")]
	private TextBox _txtRound18;

	[AccessedThroughProperty("txtRound17")]
	private TextBox _txtRound17;

	[AccessedThroughProperty("txtRound16")]
	private TextBox _txtRound16;

	[AccessedThroughProperty("txtRound15")]
	private TextBox _txtRound15;

	[AccessedThroughProperty("txtRound14")]
	private TextBox _txtRound14;

	[AccessedThroughProperty("txtRound13")]
	private TextBox _txtRound13;

	[AccessedThroughProperty("txtRound12")]
	private TextBox _txtRound12;

	[AccessedThroughProperty("txtRound11")]
	private TextBox _txtRound11;

	[AccessedThroughProperty("txtRound10")]
	private TextBox _txtRound10;

	[AccessedThroughProperty("txtRound9")]
	private TextBox _txtRound9;

	[AccessedThroughProperty("txtRound8")]
	private TextBox _txtRound8;

	[AccessedThroughProperty("txtRound7")]
	private TextBox _txtRound7;

	[AccessedThroughProperty("txtRound6")]
	private TextBox _txtRound6;

	[AccessedThroughProperty("txtRound5")]
	private TextBox _txtRound5;

	[AccessedThroughProperty("txtRound4")]
	private TextBox _txtRound4;

	[AccessedThroughProperty("txtRound3")]
	private TextBox _txtRound3;

	[AccessedThroughProperty("txtRound2")]
	private TextBox _txtRound2;

	[AccessedThroughProperty("txtRound1")]
	private TextBox _txtRound1;

	[AccessedThroughProperty("grpGSTRate")]
	private GroupBox _grpGSTRate;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtRound021")]
	private TextBox _txtRound021;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("txtRound020")]
	private TextBox _txtRound020;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("txtRound019")]
	private TextBox _txtRound019;

	[AccessedThroughProperty("txtRate01")]
	private TextBox _txtRate01;

	[AccessedThroughProperty("txtRound018")]
	private TextBox _txtRound018;

	[AccessedThroughProperty("txtRate02")]
	private TextBox _txtRate02;

	[AccessedThroughProperty("txtRound017")]
	private TextBox _txtRound017;

	[AccessedThroughProperty("txtRate03")]
	private TextBox _txtRate03;

	[AccessedThroughProperty("txtRound016")]
	private TextBox _txtRound016;

	[AccessedThroughProperty("txtRate04")]
	private TextBox _txtRate04;

	[AccessedThroughProperty("txtRound015")]
	private TextBox _txtRound015;

	[AccessedThroughProperty("txtRate05")]
	private TextBox _txtRate05;

	[AccessedThroughProperty("txtRound014")]
	private TextBox _txtRound014;

	[AccessedThroughProperty("txtRate06")]
	private TextBox _txtRate06;

	[AccessedThroughProperty("txtRound013")]
	private TextBox _txtRound013;

	[AccessedThroughProperty("txtRate07")]
	private TextBox _txtRate07;

	[AccessedThroughProperty("txtRound012")]
	private TextBox _txtRound012;

	[AccessedThroughProperty("txtRate08")]
	private TextBox _txtRate08;

	[AccessedThroughProperty("txtRound011")]
	private TextBox _txtRound011;

	[AccessedThroughProperty("txtRate09")]
	private TextBox _txtRate09;

	[AccessedThroughProperty("txtRound010")]
	private TextBox _txtRound010;

	[AccessedThroughProperty("txtRate010")]
	private TextBox _txtRate010;

	[AccessedThroughProperty("txtRound09")]
	private TextBox _txtRound09;

	[AccessedThroughProperty("txtRate011")]
	private TextBox _txtRate011;

	[AccessedThroughProperty("txtRound08")]
	private TextBox _txtRound08;

	[AccessedThroughProperty("txtRate012")]
	private TextBox _txtRate012;

	[AccessedThroughProperty("txtRound07")]
	private TextBox _txtRound07;

	[AccessedThroughProperty("txtRate013")]
	private TextBox _txtRate013;

	[AccessedThroughProperty("txtRound06")]
	private TextBox _txtRound06;

	[AccessedThroughProperty("txtRate014")]
	private TextBox _txtRate014;

	[AccessedThroughProperty("txtRound05")]
	private TextBox _txtRound05;

	[AccessedThroughProperty("txtRate015")]
	private TextBox _txtRate015;

	[AccessedThroughProperty("txtRound04")]
	private TextBox _txtRound04;

	[AccessedThroughProperty("txtRate016")]
	private TextBox _txtRate016;

	[AccessedThroughProperty("txtRound03")]
	private TextBox _txtRound03;

	[AccessedThroughProperty("txtRate017")]
	private TextBox _txtRate017;

	[AccessedThroughProperty("txtRound02")]
	private TextBox _txtRound02;

	[AccessedThroughProperty("txtRate018")]
	private TextBox _txtRate018;

	[AccessedThroughProperty("txtRound01")]
	private TextBox _txtRound01;

	[AccessedThroughProperty("txtRate019")]
	private TextBox _txtRate019;

	[AccessedThroughProperty("txtRate021")]
	private TextBox _txtRate021;

	[AccessedThroughProperty("txtRate020")]
	private TextBox _txtRate020;

	[AccessedThroughProperty("grpLimitApplicable")]
	private GroupBox _grpLimitApplicable;

	[AccessedThroughProperty("chkl21")]
	private CheckBox _chkl21;

	[AccessedThroughProperty("chkl20")]
	private CheckBox _chkl20;

	[AccessedThroughProperty("chkl19")]
	private CheckBox _chkl19;

	[AccessedThroughProperty("chkl18")]
	private CheckBox _chkl18;

	[AccessedThroughProperty("chkl17")]
	private CheckBox _chkl17;

	[AccessedThroughProperty("chkl16")]
	private CheckBox _chkl16;

	[AccessedThroughProperty("chkl15")]
	private CheckBox _chkl15;

	[AccessedThroughProperty("chkl14")]
	private CheckBox _chkl14;

	[AccessedThroughProperty("chkl13")]
	private CheckBox _chkl13;

	[AccessedThroughProperty("chkl12")]
	private CheckBox _chkl12;

	[AccessedThroughProperty("chkl11")]
	private CheckBox _chkl11;

	[AccessedThroughProperty("chkl10")]
	private CheckBox _chkl10;

	[AccessedThroughProperty("chkl9")]
	private CheckBox _chkl9;

	[AccessedThroughProperty("chkl8")]
	private CheckBox _chkl8;

	[AccessedThroughProperty("chkl7")]
	private CheckBox _chkl7;

	[AccessedThroughProperty("chkl6")]
	private CheckBox _chkl6;

	[AccessedThroughProperty("chkl5")]
	private CheckBox _chkl5;

	[AccessedThroughProperty("chkl4")]
	private CheckBox _chkl4;

	[AccessedThroughProperty("chkl3")]
	private CheckBox _chkl3;

	[AccessedThroughProperty("chkl2")]
	private CheckBox _chkl2;

	[AccessedThroughProperty("chkl1")]
	private CheckBox _chkl1;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	internal virtual Button btnSelect1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnSelect1 != null)
			{
				_btnSelect1.Click -= value2;
			}
			_btnSelect1 = value;
			if (_btnSelect1 != null)
			{
				_btnSelect1.Click += value2;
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

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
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

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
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

	internal virtual Button btnSelect14
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect14_Click;
			if (_btnSelect14 != null)
			{
				_btnSelect14.Click -= value2;
			}
			_btnSelect14 = value;
			if (_btnSelect14 != null)
			{
				_btnSelect14.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect4
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect4_Click;
			if (_btnSelect4 != null)
			{
				_btnSelect4.Click -= value2;
			}
			_btnSelect4 = value;
			if (_btnSelect4 != null)
			{
				_btnSelect4.Click += value2;
			}
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual Button btnSelect3
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect3_Click;
			if (_btnSelect3 != null)
			{
				_btnSelect3.Click -= value2;
			}
			_btnSelect3 = value;
			if (_btnSelect3 != null)
			{
				_btnSelect3.Click += value2;
			}
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Button btnSelect9
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect9_Click;
			if (_btnSelect9 != null)
			{
				_btnSelect9.Click -= value2;
			}
			_btnSelect9 = value;
			if (_btnSelect9 != null)
			{
				_btnSelect9.Click += value2;
			}
		}
	}

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual Button btnSelect21
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect21_Click;
			if (_btnSelect21 != null)
			{
				_btnSelect21.Click -= value2;
			}
			_btnSelect21 = value;
			if (_btnSelect21 != null)
			{
				_btnSelect21.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect20
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect20_Click;
			if (_btnSelect20 != null)
			{
				_btnSelect20.Click -= value2;
			}
			_btnSelect20 = value;
			if (_btnSelect20 != null)
			{
				_btnSelect20.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect16
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect16_Click;
			if (_btnSelect16 != null)
			{
				_btnSelect16.Click -= value2;
			}
			_btnSelect16 = value;
			if (_btnSelect16 != null)
			{
				_btnSelect16.Click += value2;
			}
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

	internal virtual Button btnSelect7
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect7_Click;
			if (_btnSelect7 != null)
			{
				_btnSelect7.Click -= value2;
			}
			_btnSelect7 = value;
			if (_btnSelect7 != null)
			{
				_btnSelect7.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect15
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect15_Click;
			if (_btnSelect15 != null)
			{
				_btnSelect15.Click -= value2;
			}
			_btnSelect15 = value;
			if (_btnSelect15 != null)
			{
				_btnSelect15.Click += value2;
			}
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual Button btnSelect2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect2_Click;
			if (_btnSelect2 != null)
			{
				_btnSelect2.Click -= value2;
			}
			_btnSelect2 = value;
			if (_btnSelect2 != null)
			{
				_btnSelect2.Click += value2;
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

	internal virtual Button btnSelect8
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect8_Click;
			if (_btnSelect8 != null)
			{
				_btnSelect8.Click -= value2;
			}
			_btnSelect8 = value;
			if (_btnSelect8 != null)
			{
				_btnSelect8.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect13
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect13_Click;
			if (_btnSelect13 != null)
			{
				_btnSelect13.Click -= value2;
			}
			_btnSelect13 = value;
			if (_btnSelect13 != null)
			{
				_btnSelect13.Click += value2;
			}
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

	internal virtual Button btnSelect10
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect10_Click;
			if (_btnSelect10 != null)
			{
				_btnSelect10.Click -= value2;
			}
			_btnSelect10 = value;
			if (_btnSelect10 != null)
			{
				_btnSelect10.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect19
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect19_Click;
			if (_btnSelect19 != null)
			{
				_btnSelect19.Click -= value2;
			}
			_btnSelect19 = value;
			if (_btnSelect19 != null)
			{
				_btnSelect19.Click += value2;
			}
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

	internal virtual Button btnSelect17
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect17_Click;
			if (_btnSelect17 != null)
			{
				_btnSelect17.Click -= value2;
			}
			_btnSelect17 = value;
			if (_btnSelect17 != null)
			{
				_btnSelect17.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect12
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect12_Click;
			if (_btnSelect12 != null)
			{
				_btnSelect12.Click -= value2;
			}
			_btnSelect12 = value;
			if (_btnSelect12 != null)
			{
				_btnSelect12.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect11
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect11_Click;
			if (_btnSelect11 != null)
			{
				_btnSelect11.Click -= value2;
			}
			_btnSelect11 = value;
			if (_btnSelect11 != null)
			{
				_btnSelect11.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect18
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect18_Click;
			if (_btnSelect18 != null)
			{
				_btnSelect18.Click -= value2;
			}
			_btnSelect18 = value;
			if (_btnSelect18 != null)
			{
				_btnSelect18.Click += value2;
			}
		}
	}

	internal virtual Button btnSelect6
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect6_Click;
			if (_btnSelect6 != null)
			{
				_btnSelect6.Click -= value2;
			}
			_btnSelect6 = value;
			if (_btnSelect6 != null)
			{
				_btnSelect6.Click += value2;
			}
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

	internal virtual Button btnSelect5
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelect5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelect5_Click;
			if (_btnSelect5 != null)
			{
				_btnSelect5.Click -= value2;
			}
			_btnSelect5 = value;
			if (_btnSelect5 != null)
			{
				_btnSelect5.Click += value2;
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

	internal virtual TextBox txtShname1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname1 = value;
		}
	}

	internal virtual Label lblName1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName1 = value;
		}
	}

	internal virtual TextBox txtShname2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname2 = value;
		}
	}

	internal virtual Label lblName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName2 = value;
		}
	}

	internal virtual TextBox txtShname3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname3 = value;
		}
	}

	internal virtual Label lblName3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName3 = value;
		}
	}

	internal virtual TextBox txtShname4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname4 = value;
		}
	}

	internal virtual Label lblName4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName4 = value;
		}
	}

	internal virtual TextBox txtShname5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname5 = value;
		}
	}

	internal virtual Label lblName5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName5 = value;
		}
	}

	internal virtual TextBox txtShname6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname6 = value;
		}
	}

	internal virtual Label lblName6
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName6 = value;
		}
	}

	internal virtual TextBox txtShname7
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname7 = value;
		}
	}

	internal virtual Label lblName7
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName7 = value;
		}
	}

	internal virtual TextBox txtShname8
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname8 = value;
		}
	}

	internal virtual Label lblName8
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName8 = value;
		}
	}

	internal virtual TextBox txtShname9
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname9 = value;
		}
	}

	internal virtual Label lblName9
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName9 = value;
		}
	}

	internal virtual TextBox txtShname10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname10 = value;
		}
	}

	internal virtual Label lblName10
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName10 = value;
		}
	}

	internal virtual TextBox txtShname11
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname11 = value;
		}
	}

	internal virtual Label lblName11
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName11 = value;
		}
	}

	internal virtual TextBox txtShname12
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname12 = value;
		}
	}

	internal virtual Label lblName12
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName12 = value;
		}
	}

	internal virtual TextBox txtShname13
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname13 = value;
		}
	}

	internal virtual Label lblName13
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName13 = value;
		}
	}

	internal virtual TextBox txtShname14
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname14 = value;
		}
	}

	internal virtual Label lblName14
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName14 = value;
		}
	}

	internal virtual TextBox txtShname15
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname15 = value;
		}
	}

	internal virtual Label lblName15
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName15 = value;
		}
	}

	internal virtual TextBox txtShname16
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname16 = value;
		}
	}

	internal virtual Label lblName16
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName16 = value;
		}
	}

	internal virtual TextBox txtShname17
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname17 = value;
		}
	}

	internal virtual Label lblName17
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName17 = value;
		}
	}

	internal virtual TextBox txtShname18
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname18 = value;
		}
	}

	internal virtual Label lblName18
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName18 = value;
		}
	}

	internal virtual TextBox txtShname19
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname19 = value;
		}
	}

	internal virtual Label lblName19
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName19 = value;
		}
	}

	internal virtual TextBox txtShname20
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname20 = value;
		}
	}

	internal virtual Label lblName20
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName20 = value;
		}
	}

	internal virtual TextBox txtShname21
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShname21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShname21 = value;
		}
	}

	internal virtual Label lblName21
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName21 = value;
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

	internal virtual TextBox txtCode21
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode21 = value;
		}
	}

	internal virtual TextBox txtCode20
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode20 = value;
		}
	}

	internal virtual TextBox txtCode19
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode19 = value;
		}
	}

	internal virtual TextBox txtCode18
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode18 = value;
		}
	}

	internal virtual TextBox txtCode17
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode17 = value;
		}
	}

	internal virtual TextBox txtCode16
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode16 = value;
		}
	}

	internal virtual TextBox txtCode15
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode15 = value;
		}
	}

	internal virtual TextBox txtCode14
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode14 = value;
		}
	}

	internal virtual TextBox txtCode13
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode13 = value;
		}
	}

	internal virtual TextBox txtCode12
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode12 = value;
		}
	}

	internal virtual TextBox txtCode11
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode11 = value;
		}
	}

	internal virtual TextBox txtCode10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode10 = value;
		}
	}

	internal virtual TextBox txtCode9
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode9 = value;
		}
	}

	internal virtual TextBox txtCode8
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode8 = value;
		}
	}

	internal virtual TextBox txtCode7
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode7 = value;
		}
	}

	internal virtual TextBox txtCode6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode6 = value;
		}
	}

	internal virtual TextBox txtCode5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode5 = value;
		}
	}

	internal virtual TextBox txtCode4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode4 = value;
		}
	}

	internal virtual TextBox txtCode3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode3 = value;
		}
	}

	internal virtual TextBox txtCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode2 = value;
		}
	}

	internal virtual TextBox txtCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode1 = value;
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

	internal virtual Label lblAccCode21
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode21 = value;
		}
	}

	internal virtual Label lblAccCode20
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode20 = value;
		}
	}

	internal virtual Label lblAccCode19
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode19 = value;
		}
	}

	internal virtual Label lblAccCode18
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode18 = value;
		}
	}

	internal virtual Label lblAccCode17
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode17 = value;
		}
	}

	internal virtual Label lblAccCode16
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode16 = value;
		}
	}

	internal virtual Label lblAccCode15
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode15 = value;
		}
	}

	internal virtual Label lblAccCode14
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode14 = value;
		}
	}

	internal virtual Label lblAccCode13
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode13 = value;
		}
	}

	internal virtual Label lblAccCode12
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode12 = value;
		}
	}

	internal virtual Label lblAccCode11
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode11 = value;
		}
	}

	internal virtual Label lblAccCode10
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode10 = value;
		}
	}

	internal virtual Label lblAccCode9
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode9 = value;
		}
	}

	internal virtual Label lblAccCode8
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode8 = value;
		}
	}

	internal virtual Label lblAccCode7
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode7 = value;
		}
	}

	internal virtual Label lblAccCode6
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode6 = value;
		}
	}

	internal virtual Label lblAccCode5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode5 = value;
		}
	}

	internal virtual Label lblAccCode4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode4 = value;
		}
	}

	internal virtual Label lblAccCode3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode3 = value;
		}
	}

	internal virtual Label lblAccCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode2 = value;
		}
	}

	internal virtual Label lblAccCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAccCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAccCode1 = value;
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

	internal virtual GroupBox grpGSTApplicable
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGSTApplicable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGSTApplicable = value;
		}
	}

	internal virtual CheckBox chk21
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk21 = value;
		}
	}

	internal virtual CheckBox chk20
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk20 = value;
		}
	}

	internal virtual CheckBox chk19
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk19 = value;
		}
	}

	internal virtual CheckBox chk18
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk18 = value;
		}
	}

	internal virtual CheckBox chk17
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk17 = value;
		}
	}

	internal virtual CheckBox chk16
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk16 = value;
		}
	}

	internal virtual CheckBox chk15
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk15 = value;
		}
	}

	internal virtual CheckBox chk14
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk14 = value;
		}
	}

	internal virtual CheckBox chk13
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk13 = value;
		}
	}

	internal virtual CheckBox chk12
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk12 = value;
		}
	}

	internal virtual CheckBox chk11
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk11 = value;
		}
	}

	internal virtual CheckBox chk10
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk10 = value;
		}
	}

	internal virtual CheckBox chk9
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk9 = value;
		}
	}

	internal virtual CheckBox chk8
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk8 = value;
		}
	}

	internal virtual CheckBox chk7
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk7 = value;
		}
	}

	internal virtual CheckBox chk6
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk6 = value;
		}
	}

	internal virtual CheckBox chk5
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk5 = value;
		}
	}

	internal virtual CheckBox chk4
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk4 = value;
		}
	}

	internal virtual CheckBox chk3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk3 = value;
		}
	}

	internal virtual CheckBox chk2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk2 = value;
		}
	}

	internal virtual CheckBox chk1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk1 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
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

	internal virtual TextBox txtRate21
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate21 = value;
		}
	}

	internal virtual TextBox txtRate20
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate20 = value;
		}
	}

	internal virtual TextBox txtRate19
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate19 = value;
		}
	}

	internal virtual TextBox txtRate18
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate18 = value;
		}
	}

	internal virtual TextBox txtRate17
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate17 = value;
		}
	}

	internal virtual TextBox txtRate16
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate16 = value;
		}
	}

	internal virtual TextBox txtRate15
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate15 = value;
		}
	}

	internal virtual TextBox txtRate14
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate14 = value;
		}
	}

	internal virtual TextBox txtRate13
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate13 = value;
		}
	}

	internal virtual TextBox txtRate12
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate12 = value;
		}
	}

	internal virtual TextBox txtRate11
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate11 = value;
		}
	}

	internal virtual TextBox txtRate10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate10 = value;
		}
	}

	internal virtual TextBox txtRate9
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate9 = value;
		}
	}

	internal virtual TextBox txtRate8
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate8 = value;
		}
	}

	internal virtual TextBox txtRate7
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate7 = value;
		}
	}

	internal virtual TextBox txtRate6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate6 = value;
		}
	}

	internal virtual TextBox txtRate5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate5 = value;
		}
	}

	internal virtual TextBox txtRate4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate4 = value;
		}
	}

	internal virtual TextBox txtRate3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate3 = value;
		}
	}

	internal virtual TextBox txtRate2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate2 = value;
		}
	}

	internal virtual TextBox txtRate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate1 = value;
		}
	}

	internal virtual TextBox txtRound21
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound21 = value;
		}
	}

	internal virtual TextBox txtRound20
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound20 = value;
		}
	}

	internal virtual TextBox txtRound19
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound19 = value;
		}
	}

	internal virtual TextBox txtRound18
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound18 = value;
		}
	}

	internal virtual TextBox txtRound17
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound17 = value;
		}
	}

	internal virtual TextBox txtRound16
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound16 = value;
		}
	}

	internal virtual TextBox txtRound15
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound15 = value;
		}
	}

	internal virtual TextBox txtRound14
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound14 = value;
		}
	}

	internal virtual TextBox txtRound13
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound13 = value;
		}
	}

	internal virtual TextBox txtRound12
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound12 = value;
		}
	}

	internal virtual TextBox txtRound11
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound11 = value;
		}
	}

	internal virtual TextBox txtRound10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound10 = value;
		}
	}

	internal virtual TextBox txtRound9
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound9 = value;
		}
	}

	internal virtual TextBox txtRound8
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound8 = value;
		}
	}

	internal virtual TextBox txtRound7
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound7 = value;
		}
	}

	internal virtual TextBox txtRound6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound6 = value;
		}
	}

	internal virtual TextBox txtRound5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound5 = value;
		}
	}

	internal virtual TextBox txtRound4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound4 = value;
		}
	}

	internal virtual TextBox txtRound3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound3 = value;
		}
	}

	internal virtual TextBox txtRound2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound2 = value;
		}
	}

	internal virtual TextBox txtRound1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound1 = value;
		}
	}

	internal virtual GroupBox grpGSTRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGSTRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGSTRate = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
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

	internal virtual TextBox txtRound021
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound021;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound021 = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual TextBox txtRound020
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound020;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound020 = value;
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

	internal virtual TextBox txtRound019
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound019;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound019 = value;
		}
	}

	internal virtual TextBox txtRate01
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate01 = value;
		}
	}

	internal virtual TextBox txtRound018
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound018;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound018 = value;
		}
	}

	internal virtual TextBox txtRate02
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate02 = value;
		}
	}

	internal virtual TextBox txtRound017
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound017;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound017 = value;
		}
	}

	internal virtual TextBox txtRate03
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate03 = value;
		}
	}

	internal virtual TextBox txtRound016
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound016;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound016 = value;
		}
	}

	internal virtual TextBox txtRate04
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate04 = value;
		}
	}

	internal virtual TextBox txtRound015
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound015;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound015 = value;
		}
	}

	internal virtual TextBox txtRate05
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate05 = value;
		}
	}

	internal virtual TextBox txtRound014
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound014;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound014 = value;
		}
	}

	internal virtual TextBox txtRate06
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate06 = value;
		}
	}

	internal virtual TextBox txtRound013
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound013;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound013 = value;
		}
	}

	internal virtual TextBox txtRate07
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate07 = value;
		}
	}

	internal virtual TextBox txtRound012
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound012;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound012 = value;
		}
	}

	internal virtual TextBox txtRate08
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate08 = value;
		}
	}

	internal virtual TextBox txtRound011
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound011;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound011 = value;
		}
	}

	internal virtual TextBox txtRate09
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate09 = value;
		}
	}

	internal virtual TextBox txtRound010
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound010;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound010 = value;
		}
	}

	internal virtual TextBox txtRate010
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate010;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate010 = value;
		}
	}

	internal virtual TextBox txtRound09
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound09 = value;
		}
	}

	internal virtual TextBox txtRate011
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate011;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate011 = value;
		}
	}

	internal virtual TextBox txtRound08
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound08 = value;
		}
	}

	internal virtual TextBox txtRate012
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate012;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate012 = value;
		}
	}

	internal virtual TextBox txtRound07
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound07 = value;
		}
	}

	internal virtual TextBox txtRate013
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate013;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate013 = value;
		}
	}

	internal virtual TextBox txtRound06
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound06 = value;
		}
	}

	internal virtual TextBox txtRate014
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate014;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate014 = value;
		}
	}

	internal virtual TextBox txtRound05
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound05 = value;
		}
	}

	internal virtual TextBox txtRate015
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate015;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate015 = value;
		}
	}

	internal virtual TextBox txtRound04
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound04 = value;
		}
	}

	internal virtual TextBox txtRate016
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate016;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate016 = value;
		}
	}

	internal virtual TextBox txtRound03
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound03 = value;
		}
	}

	internal virtual TextBox txtRate017
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate017;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate017 = value;
		}
	}

	internal virtual TextBox txtRound02
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound02 = value;
		}
	}

	internal virtual TextBox txtRate018
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate018;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate018 = value;
		}
	}

	internal virtual TextBox txtRound01
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRound01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRound01 = value;
		}
	}

	internal virtual TextBox txtRate019
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate019;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate019 = value;
		}
	}

	internal virtual TextBox txtRate021
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate021;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate021 = value;
		}
	}

	internal virtual TextBox txtRate020
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRate020;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRate020 = value;
		}
	}

	internal virtual GroupBox grpLimitApplicable
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLimitApplicable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLimitApplicable = value;
		}
	}

	internal virtual CheckBox chkl21
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl21 = value;
		}
	}

	internal virtual CheckBox chkl20
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl20 = value;
		}
	}

	internal virtual CheckBox chkl19
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl19 = value;
		}
	}

	internal virtual CheckBox chkl18
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl18 = value;
		}
	}

	internal virtual CheckBox chkl17
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl17 = value;
		}
	}

	internal virtual CheckBox chkl16
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl16 = value;
		}
	}

	internal virtual CheckBox chkl15
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl15 = value;
		}
	}

	internal virtual CheckBox chkl14
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl14 = value;
		}
	}

	internal virtual CheckBox chkl13
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl13 = value;
		}
	}

	internal virtual CheckBox chkl12
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl12 = value;
		}
	}

	internal virtual CheckBox chkl11
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl11 = value;
		}
	}

	internal virtual CheckBox chkl10
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl10 = value;
		}
	}

	internal virtual CheckBox chkl9
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl9 = value;
		}
	}

	internal virtual CheckBox chkl8
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl8 = value;
		}
	}

	internal virtual CheckBox chkl7
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl7 = value;
		}
	}

	internal virtual CheckBox chkl6
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl6 = value;
		}
	}

	internal virtual CheckBox chkl5
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl5 = value;
		}
	}

	internal virtual CheckBox chkl4
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl4 = value;
		}
	}

	internal virtual CheckBox chkl3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl3 = value;
		}
	}

	internal virtual CheckBox chkl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl2 = value;
		}
	}

	internal virtual CheckBox chkl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkl1 = value;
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

	[DebuggerNonUserCode]
	public frmBillSetting()
	{
		base.Load += frmBillSetting_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MauliModule7.frmBillSetting));
		this.Label1 = new System.Windows.Forms.Label();
		this.btnSelect1 = new System.Windows.Forms.Button();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.btnSelect14 = new System.Windows.Forms.Button();
		this.btnSelect4 = new System.Windows.Forms.Button();
		this.Label20 = new System.Windows.Forms.Label();
		this.btnSelect3 = new System.Windows.Forms.Button();
		this.Label16 = new System.Windows.Forms.Label();
		this.btnSelect9 = new System.Windows.Forms.Button();
		this.Label40 = new System.Windows.Forms.Label();
		this.btnSelect21 = new System.Windows.Forms.Button();
		this.btnSelect20 = new System.Windows.Forms.Button();
		this.btnSelect16 = new System.Windows.Forms.Button();
		this.Label34 = new System.Windows.Forms.Label();
		this.btnSelect7 = new System.Windows.Forms.Button();
		this.btnSelect15 = new System.Windows.Forms.Button();
		this.Label42 = new System.Windows.Forms.Label();
		this.btnSelect2 = new System.Windows.Forms.Button();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnSelect8 = new System.Windows.Forms.Button();
		this.btnSelect13 = new System.Windows.Forms.Button();
		this.Label24 = new System.Windows.Forms.Label();
		this.btnSelect10 = new System.Windows.Forms.Button();
		this.btnSelect19 = new System.Windows.Forms.Button();
		this.Label36 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.btnSelect17 = new System.Windows.Forms.Button();
		this.btnSelect12 = new System.Windows.Forms.Button();
		this.btnSelect11 = new System.Windows.Forms.Button();
		this.btnSelect18 = new System.Windows.Forms.Button();
		this.btnSelect6 = new System.Windows.Forms.Button();
		this.Label26 = new System.Windows.Forms.Label();
		this.btnSelect5 = new System.Windows.Forms.Button();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtShname1 = new System.Windows.Forms.TextBox();
		this.lblName1 = new System.Windows.Forms.Label();
		this.txtShname2 = new System.Windows.Forms.TextBox();
		this.lblName2 = new System.Windows.Forms.Label();
		this.txtShname3 = new System.Windows.Forms.TextBox();
		this.lblName3 = new System.Windows.Forms.Label();
		this.txtShname4 = new System.Windows.Forms.TextBox();
		this.lblName4 = new System.Windows.Forms.Label();
		this.txtShname5 = new System.Windows.Forms.TextBox();
		this.lblName5 = new System.Windows.Forms.Label();
		this.txtShname6 = new System.Windows.Forms.TextBox();
		this.lblName6 = new System.Windows.Forms.Label();
		this.txtShname7 = new System.Windows.Forms.TextBox();
		this.lblName7 = new System.Windows.Forms.Label();
		this.txtShname8 = new System.Windows.Forms.TextBox();
		this.lblName8 = new System.Windows.Forms.Label();
		this.txtShname9 = new System.Windows.Forms.TextBox();
		this.lblName9 = new System.Windows.Forms.Label();
		this.txtShname10 = new System.Windows.Forms.TextBox();
		this.lblName10 = new System.Windows.Forms.Label();
		this.txtShname11 = new System.Windows.Forms.TextBox();
		this.lblName11 = new System.Windows.Forms.Label();
		this.txtShname12 = new System.Windows.Forms.TextBox();
		this.lblName12 = new System.Windows.Forms.Label();
		this.txtShname13 = new System.Windows.Forms.TextBox();
		this.lblName13 = new System.Windows.Forms.Label();
		this.txtShname14 = new System.Windows.Forms.TextBox();
		this.lblName14 = new System.Windows.Forms.Label();
		this.txtShname15 = new System.Windows.Forms.TextBox();
		this.lblName15 = new System.Windows.Forms.Label();
		this.txtShname16 = new System.Windows.Forms.TextBox();
		this.lblName16 = new System.Windows.Forms.Label();
		this.txtShname17 = new System.Windows.Forms.TextBox();
		this.lblName17 = new System.Windows.Forms.Label();
		this.txtShname18 = new System.Windows.Forms.TextBox();
		this.lblName18 = new System.Windows.Forms.Label();
		this.txtShname19 = new System.Windows.Forms.TextBox();
		this.lblName19 = new System.Windows.Forms.Label();
		this.txtShname20 = new System.Windows.Forms.TextBox();
		this.lblName20 = new System.Windows.Forms.Label();
		this.txtShname21 = new System.Windows.Forms.TextBox();
		this.lblName21 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.txtCode21 = new System.Windows.Forms.TextBox();
		this.txtCode20 = new System.Windows.Forms.TextBox();
		this.txtCode19 = new System.Windows.Forms.TextBox();
		this.txtCode18 = new System.Windows.Forms.TextBox();
		this.txtCode17 = new System.Windows.Forms.TextBox();
		this.txtCode16 = new System.Windows.Forms.TextBox();
		this.txtCode15 = new System.Windows.Forms.TextBox();
		this.txtCode14 = new System.Windows.Forms.TextBox();
		this.txtCode13 = new System.Windows.Forms.TextBox();
		this.txtCode12 = new System.Windows.Forms.TextBox();
		this.txtCode11 = new System.Windows.Forms.TextBox();
		this.txtCode10 = new System.Windows.Forms.TextBox();
		this.txtCode9 = new System.Windows.Forms.TextBox();
		this.txtCode8 = new System.Windows.Forms.TextBox();
		this.txtCode7 = new System.Windows.Forms.TextBox();
		this.txtCode6 = new System.Windows.Forms.TextBox();
		this.txtCode5 = new System.Windows.Forms.TextBox();
		this.txtCode4 = new System.Windows.Forms.TextBox();
		this.txtCode3 = new System.Windows.Forms.TextBox();
		this.txtCode2 = new System.Windows.Forms.TextBox();
		this.txtCode1 = new System.Windows.Forms.TextBox();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.lblAccCode21 = new System.Windows.Forms.Label();
		this.lblAccCode20 = new System.Windows.Forms.Label();
		this.lblAccCode19 = new System.Windows.Forms.Label();
		this.lblAccCode18 = new System.Windows.Forms.Label();
		this.lblAccCode17 = new System.Windows.Forms.Label();
		this.lblAccCode16 = new System.Windows.Forms.Label();
		this.lblAccCode15 = new System.Windows.Forms.Label();
		this.lblAccCode14 = new System.Windows.Forms.Label();
		this.lblAccCode13 = new System.Windows.Forms.Label();
		this.lblAccCode12 = new System.Windows.Forms.Label();
		this.lblAccCode11 = new System.Windows.Forms.Label();
		this.lblAccCode10 = new System.Windows.Forms.Label();
		this.lblAccCode9 = new System.Windows.Forms.Label();
		this.lblAccCode8 = new System.Windows.Forms.Label();
		this.lblAccCode7 = new System.Windows.Forms.Label();
		this.lblAccCode6 = new System.Windows.Forms.Label();
		this.lblAccCode5 = new System.Windows.Forms.Label();
		this.lblAccCode4 = new System.Windows.Forms.Label();
		this.lblAccCode3 = new System.Windows.Forms.Label();
		this.lblAccCode2 = new System.Windows.Forms.Label();
		this.lblAccCode1 = new System.Windows.Forms.Label();
		this.grpVisible = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtRound021 = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.txtRound020 = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.txtRound019 = new System.Windows.Forms.TextBox();
		this.txtRate01 = new System.Windows.Forms.TextBox();
		this.txtRound018 = new System.Windows.Forms.TextBox();
		this.txtRate02 = new System.Windows.Forms.TextBox();
		this.txtRound017 = new System.Windows.Forms.TextBox();
		this.txtRate03 = new System.Windows.Forms.TextBox();
		this.txtRound016 = new System.Windows.Forms.TextBox();
		this.txtRate04 = new System.Windows.Forms.TextBox();
		this.txtRound015 = new System.Windows.Forms.TextBox();
		this.txtRate05 = new System.Windows.Forms.TextBox();
		this.txtRound014 = new System.Windows.Forms.TextBox();
		this.txtRate06 = new System.Windows.Forms.TextBox();
		this.txtRound013 = new System.Windows.Forms.TextBox();
		this.txtRate07 = new System.Windows.Forms.TextBox();
		this.txtRound012 = new System.Windows.Forms.TextBox();
		this.txtRate08 = new System.Windows.Forms.TextBox();
		this.txtRound011 = new System.Windows.Forms.TextBox();
		this.txtRate09 = new System.Windows.Forms.TextBox();
		this.txtRound010 = new System.Windows.Forms.TextBox();
		this.txtRate010 = new System.Windows.Forms.TextBox();
		this.txtRound09 = new System.Windows.Forms.TextBox();
		this.txtRate011 = new System.Windows.Forms.TextBox();
		this.txtRound08 = new System.Windows.Forms.TextBox();
		this.txtRate012 = new System.Windows.Forms.TextBox();
		this.txtRound07 = new System.Windows.Forms.TextBox();
		this.txtRate013 = new System.Windows.Forms.TextBox();
		this.txtRound06 = new System.Windows.Forms.TextBox();
		this.txtRate014 = new System.Windows.Forms.TextBox();
		this.txtRound05 = new System.Windows.Forms.TextBox();
		this.txtRate015 = new System.Windows.Forms.TextBox();
		this.txtRound04 = new System.Windows.Forms.TextBox();
		this.txtRate016 = new System.Windows.Forms.TextBox();
		this.txtRound03 = new System.Windows.Forms.TextBox();
		this.txtRate017 = new System.Windows.Forms.TextBox();
		this.txtRound02 = new System.Windows.Forms.TextBox();
		this.txtRate018 = new System.Windows.Forms.TextBox();
		this.txtRound01 = new System.Windows.Forms.TextBox();
		this.txtRate019 = new System.Windows.Forms.TextBox();
		this.txtRate021 = new System.Windows.Forms.TextBox();
		this.txtRate020 = new System.Windows.Forms.TextBox();
		this.DataGridView2 = new System.Windows.Forms.DataGridView();
		this.grpGSTRate = new System.Windows.Forms.GroupBox();
		this.txtRound21 = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtRound20 = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtRound19 = new System.Windows.Forms.TextBox();
		this.txtRate1 = new System.Windows.Forms.TextBox();
		this.txtRound18 = new System.Windows.Forms.TextBox();
		this.txtRate2 = new System.Windows.Forms.TextBox();
		this.txtRound17 = new System.Windows.Forms.TextBox();
		this.txtRate3 = new System.Windows.Forms.TextBox();
		this.txtRound16 = new System.Windows.Forms.TextBox();
		this.txtRate4 = new System.Windows.Forms.TextBox();
		this.txtRound15 = new System.Windows.Forms.TextBox();
		this.txtRate5 = new System.Windows.Forms.TextBox();
		this.txtRound14 = new System.Windows.Forms.TextBox();
		this.txtRate6 = new System.Windows.Forms.TextBox();
		this.txtRound13 = new System.Windows.Forms.TextBox();
		this.txtRate7 = new System.Windows.Forms.TextBox();
		this.txtRound12 = new System.Windows.Forms.TextBox();
		this.txtRate8 = new System.Windows.Forms.TextBox();
		this.txtRound11 = new System.Windows.Forms.TextBox();
		this.txtRate9 = new System.Windows.Forms.TextBox();
		this.txtRound10 = new System.Windows.Forms.TextBox();
		this.txtRate10 = new System.Windows.Forms.TextBox();
		this.txtRound9 = new System.Windows.Forms.TextBox();
		this.txtRate11 = new System.Windows.Forms.TextBox();
		this.txtRound8 = new System.Windows.Forms.TextBox();
		this.txtRate12 = new System.Windows.Forms.TextBox();
		this.txtRound7 = new System.Windows.Forms.TextBox();
		this.txtRate13 = new System.Windows.Forms.TextBox();
		this.txtRound6 = new System.Windows.Forms.TextBox();
		this.txtRate14 = new System.Windows.Forms.TextBox();
		this.txtRound5 = new System.Windows.Forms.TextBox();
		this.txtRate15 = new System.Windows.Forms.TextBox();
		this.txtRound4 = new System.Windows.Forms.TextBox();
		this.txtRate16 = new System.Windows.Forms.TextBox();
		this.txtRound3 = new System.Windows.Forms.TextBox();
		this.txtRate17 = new System.Windows.Forms.TextBox();
		this.txtRound2 = new System.Windows.Forms.TextBox();
		this.txtRate18 = new System.Windows.Forms.TextBox();
		this.txtRound1 = new System.Windows.Forms.TextBox();
		this.txtRate19 = new System.Windows.Forms.TextBox();
		this.txtRate21 = new System.Windows.Forms.TextBox();
		this.txtRate20 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.grpGSTApplicable = new System.Windows.Forms.GroupBox();
		this.chk21 = new System.Windows.Forms.CheckBox();
		this.chk20 = new System.Windows.Forms.CheckBox();
		this.chk19 = new System.Windows.Forms.CheckBox();
		this.chk18 = new System.Windows.Forms.CheckBox();
		this.chk17 = new System.Windows.Forms.CheckBox();
		this.chk16 = new System.Windows.Forms.CheckBox();
		this.chk15 = new System.Windows.Forms.CheckBox();
		this.chk14 = new System.Windows.Forms.CheckBox();
		this.chk13 = new System.Windows.Forms.CheckBox();
		this.chk12 = new System.Windows.Forms.CheckBox();
		this.chk11 = new System.Windows.Forms.CheckBox();
		this.chk10 = new System.Windows.Forms.CheckBox();
		this.chk9 = new System.Windows.Forms.CheckBox();
		this.chk8 = new System.Windows.Forms.CheckBox();
		this.chk7 = new System.Windows.Forms.CheckBox();
		this.chk6 = new System.Windows.Forms.CheckBox();
		this.chk5 = new System.Windows.Forms.CheckBox();
		this.chk4 = new System.Windows.Forms.CheckBox();
		this.chk3 = new System.Windows.Forms.CheckBox();
		this.chk2 = new System.Windows.Forms.CheckBox();
		this.chk1 = new System.Windows.Forms.CheckBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.grpLimitApplicable = new System.Windows.Forms.GroupBox();
		this.chkl21 = new System.Windows.Forms.CheckBox();
		this.chkl20 = new System.Windows.Forms.CheckBox();
		this.chkl19 = new System.Windows.Forms.CheckBox();
		this.chkl18 = new System.Windows.Forms.CheckBox();
		this.chkl17 = new System.Windows.Forms.CheckBox();
		this.chkl16 = new System.Windows.Forms.CheckBox();
		this.chkl15 = new System.Windows.Forms.CheckBox();
		this.chkl14 = new System.Windows.Forms.CheckBox();
		this.chkl13 = new System.Windows.Forms.CheckBox();
		this.chkl12 = new System.Windows.Forms.CheckBox();
		this.chkl11 = new System.Windows.Forms.CheckBox();
		this.chkl10 = new System.Windows.Forms.CheckBox();
		this.chkl9 = new System.Windows.Forms.CheckBox();
		this.chkl8 = new System.Windows.Forms.CheckBox();
		this.chkl7 = new System.Windows.Forms.CheckBox();
		this.chkl6 = new System.Windows.Forms.CheckBox();
		this.chkl5 = new System.Windows.Forms.CheckBox();
		this.chkl4 = new System.Windows.Forms.CheckBox();
		this.chkl3 = new System.Windows.Forms.CheckBox();
		this.chkl2 = new System.Windows.Forms.CheckBox();
		this.chkl1 = new System.Windows.Forms.CheckBox();
		this.Label25 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.grpVisible.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
		this.grpGSTRate.SuspendLayout();
		this.grpGSTApplicable.SuspendLayout();
		this.grpLimitApplicable.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(49, 30);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.Label1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label2.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label3 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(18, 16);
		label3.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "1.";
		System.Windows.Forms.Button button = this.btnSelect1;
		location = new System.Drawing.Point(69, 23);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnSelect1;
		margin = new System.Windows.Forms.Padding(4);
		button2.Margin = margin;
		this.btnSelect1.Name = "btnSelect1";
		System.Windows.Forms.Button button3 = this.btnSelect1;
		size = new System.Drawing.Size(111, 28);
		button3.Size = size;
		this.btnSelect1.TabIndex = 0;
		this.btnSelect1.Text = "Account List";
		this.btnSelect1.UseVisualStyleBackColor = true;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label4 = this.Label18;
		location = new System.Drawing.Point(49, 257);
		label4.Location = location;
		System.Windows.Forms.Label label5 = this.Label18;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label5.Margin = margin;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label6 = this.Label18;
		size = new System.Drawing.Size(18, 16);
		label6.Size = size;
		this.Label18.TabIndex = 35;
		this.Label18.Text = "9.";
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label30;
		location = new System.Drawing.Point(41, 516);
		label7.Location = location;
		System.Windows.Forms.Label label8 = this.Label30;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label8.Margin = margin;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label9 = this.Label30;
		size = new System.Drawing.Size(25, 16);
		label9.Size = size;
		this.Label30.TabIndex = 72;
		this.Label30.Text = "18.";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label10 = this.Label14;
		location = new System.Drawing.Point(49, 201);
		label10.Location = location;
		System.Windows.Forms.Label label11 = this.Label14;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label11.Margin = margin;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label12 = this.Label14;
		size = new System.Drawing.Size(18, 16);
		label12.Size = size;
		this.Label14.TabIndex = 29;
		this.Label14.Text = "7.";
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label38;
		location = new System.Drawing.Point(41, 401);
		label13.Location = location;
		System.Windows.Forms.Label label14 = this.Label38;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label14.Margin = margin;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label15 = this.Label38;
		size = new System.Drawing.Size(25, 16);
		label15.Size = size;
		this.Label38.TabIndex = 60;
		this.Label38.Text = "14.";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label16 = this.Label12;
		location = new System.Drawing.Point(49, 172);
		label16.Location = location;
		System.Windows.Forms.Label label17 = this.Label12;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label17.Margin = margin;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label18 = this.Label12;
		size = new System.Drawing.Size(18, 16);
		label18.Size = size;
		this.Label12.TabIndex = 26;
		this.Label12.Text = "6.";
		System.Windows.Forms.Button button4 = this.btnSelect14;
		location = new System.Drawing.Point(69, 395);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnSelect14;
		margin = new System.Windows.Forms.Padding(4);
		button5.Margin = margin;
		this.btnSelect14.Name = "btnSelect14";
		System.Windows.Forms.Button button6 = this.btnSelect14;
		size = new System.Drawing.Size(111, 28);
		button6.Size = size;
		this.btnSelect14.TabIndex = 26;
		this.btnSelect14.Text = "Account List";
		this.btnSelect14.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnSelect4;
		location = new System.Drawing.Point(69, 108);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnSelect4;
		margin = new System.Windows.Forms.Padding(4);
		button8.Margin = margin;
		this.btnSelect4.Name = "btnSelect4";
		System.Windows.Forms.Button button9 = this.btnSelect4;
		size = new System.Drawing.Size(111, 28);
		button9.Size = size;
		this.btnSelect4.TabIndex = 6;
		this.btnSelect4.Text = "Account List";
		this.btnSelect4.UseVisualStyleBackColor = true;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label20;
		location = new System.Drawing.Point(41, 286);
		label19.Location = location;
		System.Windows.Forms.Label label20 = this.Label20;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label20.Margin = margin;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label21 = this.Label20;
		size = new System.Drawing.Size(25, 16);
		label21.Size = size;
		this.Label20.TabIndex = 38;
		this.Label20.Text = "10.";
		System.Windows.Forms.Button button10 = this.btnSelect3;
		location = new System.Drawing.Point(69, 80);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btnSelect3;
		margin = new System.Windows.Forms.Padding(4);
		button11.Margin = margin;
		this.btnSelect3.Name = "btnSelect3";
		System.Windows.Forms.Button button12 = this.btnSelect3;
		size = new System.Drawing.Size(111, 28);
		button12.Size = size;
		this.btnSelect3.TabIndex = 4;
		this.btnSelect3.Text = "Account List";
		this.btnSelect3.UseVisualStyleBackColor = true;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label22 = this.Label16;
		location = new System.Drawing.Point(49, 229);
		label22.Location = location;
		System.Windows.Forms.Label label23 = this.Label16;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label23.Margin = margin;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label24 = this.Label16;
		size = new System.Drawing.Size(18, 16);
		label24.Size = size;
		this.Label16.TabIndex = 32;
		this.Label16.Text = "8.";
		System.Windows.Forms.Button button13 = this.btnSelect9;
		location = new System.Drawing.Point(69, 251);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnSelect9;
		margin = new System.Windows.Forms.Padding(4);
		button14.Margin = margin;
		this.btnSelect9.Name = "btnSelect9";
		System.Windows.Forms.Button button15 = this.btnSelect9;
		size = new System.Drawing.Size(111, 28);
		button15.Size = size;
		this.btnSelect9.TabIndex = 16;
		this.btnSelect9.Text = "Account List";
		this.btnSelect9.UseVisualStyleBackColor = true;
		this.Label40.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label40;
		location = new System.Drawing.Point(41, 372);
		label25.Location = location;
		System.Windows.Forms.Label label26 = this.Label40;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label26.Margin = margin;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label27 = this.Label40;
		size = new System.Drawing.Size(25, 16);
		label27.Size = size;
		this.Label40.TabIndex = 57;
		this.Label40.Text = "13.";
		System.Windows.Forms.Button button16 = this.btnSelect21;
		location = new System.Drawing.Point(69, 595);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btnSelect21;
		margin = new System.Windows.Forms.Padding(4);
		button17.Margin = margin;
		this.btnSelect21.Name = "btnSelect21";
		System.Windows.Forms.Button button18 = this.btnSelect21;
		size = new System.Drawing.Size(111, 28);
		button18.Size = size;
		this.btnSelect21.TabIndex = 40;
		this.btnSelect21.Text = "Account List";
		this.btnSelect21.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSelect20;
		location = new System.Drawing.Point(69, 566);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btnSelect20;
		margin = new System.Windows.Forms.Padding(4);
		button20.Margin = margin;
		this.btnSelect20.Name = "btnSelect20";
		System.Windows.Forms.Button button21 = this.btnSelect20;
		size = new System.Drawing.Size(111, 28);
		button21.Size = size;
		this.btnSelect20.TabIndex = 38;
		this.btnSelect20.Text = "Account List";
		this.btnSelect20.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button22 = this.btnSelect16;
		location = new System.Drawing.Point(69, 453);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btnSelect16;
		margin = new System.Windows.Forms.Padding(4);
		button23.Margin = margin;
		this.btnSelect16.Name = "btnSelect16";
		System.Windows.Forms.Button button24 = this.btnSelect16;
		size = new System.Drawing.Size(111, 28);
		button24.Size = size;
		this.btnSelect16.TabIndex = 30;
		this.btnSelect16.Text = "Account List";
		this.btnSelect16.UseVisualStyleBackColor = true;
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label28 = this.Label34;
		location = new System.Drawing.Point(41, 459);
		label28.Location = location;
		System.Windows.Forms.Label label29 = this.Label34;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label29.Margin = margin;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label30 = this.Label34;
		size = new System.Drawing.Size(25, 16);
		label30.Size = size;
		this.Label34.TabIndex = 66;
		this.Label34.Text = "16.";
		System.Windows.Forms.Button button25 = this.btnSelect7;
		location = new System.Drawing.Point(69, 194);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btnSelect7;
		margin = new System.Windows.Forms.Padding(4);
		button26.Margin = margin;
		this.btnSelect7.Name = "btnSelect7";
		System.Windows.Forms.Button button27 = this.btnSelect7;
		size = new System.Drawing.Size(111, 28);
		button27.Size = size;
		this.btnSelect7.TabIndex = 12;
		this.btnSelect7.Text = "Account List";
		this.btnSelect7.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button28 = this.btnSelect15;
		location = new System.Drawing.Point(69, 425);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btnSelect15;
		margin = new System.Windows.Forms.Padding(4);
		button29.Margin = margin;
		this.btnSelect15.Name = "btnSelect15";
		System.Windows.Forms.Button button30 = this.btnSelect15;
		size = new System.Drawing.Size(111, 28);
		button30.Size = size;
		this.btnSelect15.TabIndex = 28;
		this.btnSelect15.Text = "Account List";
		this.btnSelect15.UseVisualStyleBackColor = true;
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label42;
		location = new System.Drawing.Point(41, 342);
		label31.Location = location;
		System.Windows.Forms.Label label32 = this.Label42;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label32.Margin = margin;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label33 = this.Label42;
		size = new System.Drawing.Size(25, 16);
		label33.Size = size;
		this.Label42.TabIndex = 54;
		this.Label42.Text = "12.";
		System.Windows.Forms.Button button31 = this.btnSelect2;
		location = new System.Drawing.Point(69, 52);
		button31.Location = location;
		System.Windows.Forms.Button button32 = this.btnSelect2;
		margin = new System.Windows.Forms.Padding(4);
		button32.Margin = margin;
		this.btnSelect2.Name = "btnSelect2";
		System.Windows.Forms.Button button33 = this.btnSelect2;
		size = new System.Drawing.Size(111, 28);
		button33.Size = size;
		this.btnSelect2.TabIndex = 2;
		this.btnSelect2.Text = "Account List";
		this.btnSelect2.UseVisualStyleBackColor = true;
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label34 = this.Label32;
		location = new System.Drawing.Point(41, 487);
		label34.Location = location;
		System.Windows.Forms.Label label35 = this.Label32;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label35.Margin = margin;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label36 = this.Label32;
		size = new System.Drawing.Size(25, 16);
		label36.Size = size;
		this.Label32.TabIndex = 69;
		this.Label32.Text = "17.";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label4;
		location = new System.Drawing.Point(49, 58);
		label37.Location = location;
		System.Windows.Forms.Label label38 = this.Label4;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label38.Margin = margin;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label39 = this.Label4;
		size = new System.Drawing.Size(18, 16);
		label39.Size = size;
		this.Label4.TabIndex = 14;
		this.Label4.Text = "2.";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label40 = this.Label10;
		location = new System.Drawing.Point(49, 143);
		label40.Location = location;
		System.Windows.Forms.Label label41 = this.Label10;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label41.Margin = margin;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label42 = this.Label10;
		size = new System.Drawing.Size(18, 16);
		label42.Size = size;
		this.Label10.TabIndex = 23;
		this.Label10.Text = "5.";
		System.Windows.Forms.Button button34 = this.btnSelect8;
		location = new System.Drawing.Point(69, 223);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnSelect8;
		margin = new System.Windows.Forms.Padding(4);
		button35.Margin = margin;
		this.btnSelect8.Name = "btnSelect8";
		System.Windows.Forms.Button button36 = this.btnSelect8;
		size = new System.Drawing.Size(111, 28);
		button36.Size = size;
		this.btnSelect8.TabIndex = 14;
		this.btnSelect8.Text = "Account List";
		this.btnSelect8.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnSelect13;
		location = new System.Drawing.Point(69, 366);
		button37.Location = location;
		System.Windows.Forms.Button button38 = this.btnSelect13;
		margin = new System.Windows.Forms.Padding(4);
		button38.Margin = margin;
		this.btnSelect13.Name = "btnSelect13";
		System.Windows.Forms.Button button39 = this.btnSelect13;
		size = new System.Drawing.Size(111, 28);
		button39.Size = size;
		this.btnSelect13.TabIndex = 24;
		this.btnSelect13.Text = "Account List";
		this.btnSelect13.UseVisualStyleBackColor = true;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label24;
		location = new System.Drawing.Point(41, 601);
		label43.Location = location;
		System.Windows.Forms.Label label44 = this.Label24;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label44.Margin = margin;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label45 = this.Label24;
		size = new System.Drawing.Size(25, 16);
		label45.Size = size;
		this.Label24.TabIndex = 81;
		this.Label24.Text = "21.";
		System.Windows.Forms.Button button40 = this.btnSelect10;
		location = new System.Drawing.Point(69, 279);
		button40.Location = location;
		System.Windows.Forms.Button button41 = this.btnSelect10;
		margin = new System.Windows.Forms.Padding(4);
		button41.Margin = margin;
		this.btnSelect10.Name = "btnSelect10";
		System.Windows.Forms.Button button42 = this.btnSelect10;
		size = new System.Drawing.Size(111, 28);
		button42.Size = size;
		this.btnSelect10.TabIndex = 18;
		this.btnSelect10.Text = "Account List";
		this.btnSelect10.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button43 = this.btnSelect19;
		location = new System.Drawing.Point(69, 538);
		button43.Location = location;
		System.Windows.Forms.Button button44 = this.btnSelect19;
		margin = new System.Windows.Forms.Padding(4);
		button44.Margin = margin;
		this.btnSelect19.Name = "btnSelect19";
		System.Windows.Forms.Button button45 = this.btnSelect19;
		size = new System.Drawing.Size(111, 28);
		button45.Size = size;
		this.btnSelect19.TabIndex = 36;
		this.btnSelect19.Text = "Account List";
		this.btnSelect19.UseVisualStyleBackColor = true;
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label46 = this.Label36;
		location = new System.Drawing.Point(41, 431);
		label46.Location = location;
		System.Windows.Forms.Label label47 = this.Label36;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label47.Margin = margin;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label48 = this.Label36;
		size = new System.Drawing.Size(25, 16);
		label48.Size = size;
		this.Label36.TabIndex = 63;
		this.Label36.Text = "15.";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label8;
		location = new System.Drawing.Point(49, 114);
		label49.Location = location;
		System.Windows.Forms.Label label50 = this.Label8;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label50.Margin = margin;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label51 = this.Label8;
		size = new System.Drawing.Size(18, 16);
		label51.Size = size;
		this.Label8.TabIndex = 20;
		this.Label8.Text = "4.";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label52 = this.Label22;
		location = new System.Drawing.Point(41, 314);
		label52.Location = location;
		System.Windows.Forms.Label label53 = this.Label22;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label53.Margin = margin;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label54 = this.Label22;
		size = new System.Drawing.Size(25, 16);
		label54.Size = size;
		this.Label22.TabIndex = 41;
		this.Label22.Text = "11.";
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label28;
		location = new System.Drawing.Point(41, 544);
		label55.Location = location;
		System.Windows.Forms.Label label56 = this.Label28;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label56.Margin = margin;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label57 = this.Label28;
		size = new System.Drawing.Size(25, 16);
		label57.Size = size;
		this.Label28.TabIndex = 75;
		this.Label28.Text = "19.";
		System.Windows.Forms.Button button46 = this.btnSelect17;
		location = new System.Drawing.Point(69, 481);
		button46.Location = location;
		System.Windows.Forms.Button button47 = this.btnSelect17;
		margin = new System.Windows.Forms.Padding(4);
		button47.Margin = margin;
		this.btnSelect17.Name = "btnSelect17";
		System.Windows.Forms.Button button48 = this.btnSelect17;
		size = new System.Drawing.Size(111, 28);
		button48.Size = size;
		this.btnSelect17.TabIndex = 32;
		this.btnSelect17.Text = "Account List";
		this.btnSelect17.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button49 = this.btnSelect12;
		location = new System.Drawing.Point(69, 336);
		button49.Location = location;
		System.Windows.Forms.Button button50 = this.btnSelect12;
		margin = new System.Windows.Forms.Padding(4);
		button50.Margin = margin;
		this.btnSelect12.Name = "btnSelect12";
		System.Windows.Forms.Button button51 = this.btnSelect12;
		size = new System.Drawing.Size(111, 28);
		button51.Size = size;
		this.btnSelect12.TabIndex = 22;
		this.btnSelect12.Text = "Account List";
		this.btnSelect12.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button52 = this.btnSelect11;
		location = new System.Drawing.Point(69, 308);
		button52.Location = location;
		System.Windows.Forms.Button button53 = this.btnSelect11;
		margin = new System.Windows.Forms.Padding(4);
		button53.Margin = margin;
		this.btnSelect11.Name = "btnSelect11";
		System.Windows.Forms.Button button54 = this.btnSelect11;
		size = new System.Drawing.Size(111, 28);
		button54.Size = size;
		this.btnSelect11.TabIndex = 20;
		this.btnSelect11.Text = "Account List";
		this.btnSelect11.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button55 = this.btnSelect18;
		location = new System.Drawing.Point(69, 510);
		button55.Location = location;
		System.Windows.Forms.Button button56 = this.btnSelect18;
		margin = new System.Windows.Forms.Padding(4);
		button56.Margin = margin;
		this.btnSelect18.Name = "btnSelect18";
		System.Windows.Forms.Button button57 = this.btnSelect18;
		size = new System.Drawing.Size(111, 28);
		button57.Size = size;
		this.btnSelect18.TabIndex = 34;
		this.btnSelect18.Text = "Account List";
		this.btnSelect18.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button58 = this.btnSelect6;
		location = new System.Drawing.Point(69, 166);
		button58.Location = location;
		System.Windows.Forms.Button button59 = this.btnSelect6;
		margin = new System.Windows.Forms.Padding(4);
		button59.Margin = margin;
		this.btnSelect6.Name = "btnSelect6";
		System.Windows.Forms.Button button60 = this.btnSelect6;
		size = new System.Drawing.Size(111, 28);
		button60.Size = size;
		this.btnSelect6.TabIndex = 10;
		this.btnSelect6.Text = "Account List";
		this.btnSelect6.UseVisualStyleBackColor = true;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label58 = this.Label26;
		location = new System.Drawing.Point(41, 572);
		label58.Location = location;
		System.Windows.Forms.Label label59 = this.Label26;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label59.Margin = margin;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label60 = this.Label26;
		size = new System.Drawing.Size(25, 16);
		label60.Size = size;
		this.Label26.TabIndex = 78;
		this.Label26.Text = "20.";
		System.Windows.Forms.Button button61 = this.btnSelect5;
		location = new System.Drawing.Point(69, 137);
		button61.Location = location;
		System.Windows.Forms.Button button62 = this.btnSelect5;
		margin = new System.Windows.Forms.Padding(4);
		button62.Margin = margin;
		this.btnSelect5.Name = "btnSelect5";
		System.Windows.Forms.Button button63 = this.btnSelect5;
		size = new System.Drawing.Size(111, 28);
		button63.Size = size;
		this.btnSelect5.TabIndex = 8;
		this.btnSelect5.Text = "Account List";
		this.btnSelect5.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label61 = this.Label6;
		location = new System.Drawing.Point(49, 86);
		label61.Location = location;
		System.Windows.Forms.Label label62 = this.Label6;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label62.Margin = margin;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label63 = this.Label6;
		size = new System.Drawing.Size(18, 16);
		label63.Size = size;
		this.Label6.TabIndex = 17;
		this.Label6.Text = "3.";
		System.Windows.Forms.TextBox textBox = this.txtShname1;
		location = new System.Drawing.Point(188, 26);
		textBox.Location = location;
		System.Windows.Forms.TextBox textBox2 = this.txtShname1;
		margin = new System.Windows.Forms.Padding(4);
		textBox2.Margin = margin;
		this.txtShname1.MaxLength = 10;
		this.txtShname1.Name = "txtShname1";
		System.Windows.Forms.TextBox textBox3 = this.txtShname1;
		size = new System.Drawing.Size(143, 22);
		textBox3.Size = size;
		this.txtShname1.TabIndex = 1;
		this.lblName1.AutoSize = true;
		System.Windows.Forms.Label label64 = this.lblName1;
		location = new System.Drawing.Point(338, 30);
		label64.Location = location;
		System.Windows.Forms.Label label65 = this.lblName1;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label65.Margin = margin;
		this.lblName1.Name = "lblName1";
		System.Windows.Forms.Label label66 = this.lblName1;
		size = new System.Drawing.Size(12, 16);
		label66.Size = size;
		this.lblName1.TabIndex = 13;
		this.lblName1.Text = "-";
		System.Windows.Forms.TextBox textBox4 = this.txtShname2;
		location = new System.Drawing.Point(188, 54);
		textBox4.Location = location;
		System.Windows.Forms.TextBox textBox5 = this.txtShname2;
		margin = new System.Windows.Forms.Padding(4);
		textBox5.Margin = margin;
		this.txtShname2.MaxLength = 10;
		this.txtShname2.Name = "txtShname2";
		System.Windows.Forms.TextBox textBox6 = this.txtShname2;
		size = new System.Drawing.Size(143, 22);
		textBox6.Size = size;
		this.txtShname2.TabIndex = 3;
		this.lblName2.AutoSize = true;
		System.Windows.Forms.Label label67 = this.lblName2;
		location = new System.Drawing.Point(338, 58);
		label67.Location = location;
		System.Windows.Forms.Label label68 = this.lblName2;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label68.Margin = margin;
		this.lblName2.Name = "lblName2";
		System.Windows.Forms.Label label69 = this.lblName2;
		size = new System.Drawing.Size(12, 16);
		label69.Size = size;
		this.lblName2.TabIndex = 16;
		this.lblName2.Text = "-";
		System.Windows.Forms.TextBox textBox7 = this.txtShname3;
		location = new System.Drawing.Point(188, 82);
		textBox7.Location = location;
		System.Windows.Forms.TextBox textBox8 = this.txtShname3;
		margin = new System.Windows.Forms.Padding(4);
		textBox8.Margin = margin;
		this.txtShname3.MaxLength = 10;
		this.txtShname3.Name = "txtShname3";
		System.Windows.Forms.TextBox textBox9 = this.txtShname3;
		size = new System.Drawing.Size(143, 22);
		textBox9.Size = size;
		this.txtShname3.TabIndex = 5;
		this.lblName3.AutoSize = true;
		System.Windows.Forms.Label label70 = this.lblName3;
		location = new System.Drawing.Point(338, 86);
		label70.Location = location;
		System.Windows.Forms.Label label71 = this.lblName3;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label71.Margin = margin;
		this.lblName3.Name = "lblName3";
		System.Windows.Forms.Label label72 = this.lblName3;
		size = new System.Drawing.Size(12, 16);
		label72.Size = size;
		this.lblName3.TabIndex = 19;
		this.lblName3.Text = "-";
		System.Windows.Forms.TextBox textBox10 = this.txtShname4;
		location = new System.Drawing.Point(188, 111);
		textBox10.Location = location;
		System.Windows.Forms.TextBox textBox11 = this.txtShname4;
		margin = new System.Windows.Forms.Padding(4);
		textBox11.Margin = margin;
		this.txtShname4.MaxLength = 10;
		this.txtShname4.Name = "txtShname4";
		System.Windows.Forms.TextBox textBox12 = this.txtShname4;
		size = new System.Drawing.Size(143, 22);
		textBox12.Size = size;
		this.txtShname4.TabIndex = 7;
		this.lblName4.AutoSize = true;
		System.Windows.Forms.Label label73 = this.lblName4;
		location = new System.Drawing.Point(338, 114);
		label73.Location = location;
		System.Windows.Forms.Label label74 = this.lblName4;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label74.Margin = margin;
		this.lblName4.Name = "lblName4";
		System.Windows.Forms.Label label75 = this.lblName4;
		size = new System.Drawing.Size(12, 16);
		label75.Size = size;
		this.lblName4.TabIndex = 22;
		this.lblName4.Text = "-";
		System.Windows.Forms.TextBox textBox13 = this.txtShname5;
		location = new System.Drawing.Point(188, 139);
		textBox13.Location = location;
		System.Windows.Forms.TextBox textBox14 = this.txtShname5;
		margin = new System.Windows.Forms.Padding(4);
		textBox14.Margin = margin;
		this.txtShname5.MaxLength = 10;
		this.txtShname5.Name = "txtShname5";
		System.Windows.Forms.TextBox textBox15 = this.txtShname5;
		size = new System.Drawing.Size(143, 22);
		textBox15.Size = size;
		this.txtShname5.TabIndex = 9;
		this.lblName5.AutoSize = true;
		System.Windows.Forms.Label label76 = this.lblName5;
		location = new System.Drawing.Point(338, 143);
		label76.Location = location;
		System.Windows.Forms.Label label77 = this.lblName5;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label77.Margin = margin;
		this.lblName5.Name = "lblName5";
		System.Windows.Forms.Label label78 = this.lblName5;
		size = new System.Drawing.Size(12, 16);
		label78.Size = size;
		this.lblName5.TabIndex = 25;
		this.lblName5.Text = "-";
		System.Windows.Forms.TextBox textBox16 = this.txtShname6;
		location = new System.Drawing.Point(188, 169);
		textBox16.Location = location;
		System.Windows.Forms.TextBox textBox17 = this.txtShname6;
		margin = new System.Windows.Forms.Padding(4);
		textBox17.Margin = margin;
		this.txtShname6.MaxLength = 10;
		this.txtShname6.Name = "txtShname6";
		System.Windows.Forms.TextBox textBox18 = this.txtShname6;
		size = new System.Drawing.Size(143, 22);
		textBox18.Size = size;
		this.txtShname6.TabIndex = 11;
		this.lblName6.AutoSize = true;
		System.Windows.Forms.Label label79 = this.lblName6;
		location = new System.Drawing.Point(338, 172);
		label79.Location = location;
		System.Windows.Forms.Label label80 = this.lblName6;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label80.Margin = margin;
		this.lblName6.Name = "lblName6";
		System.Windows.Forms.Label label81 = this.lblName6;
		size = new System.Drawing.Size(12, 16);
		label81.Size = size;
		this.lblName6.TabIndex = 28;
		this.lblName6.Text = "-";
		System.Windows.Forms.TextBox textBox19 = this.txtShname7;
		location = new System.Drawing.Point(188, 197);
		textBox19.Location = location;
		System.Windows.Forms.TextBox textBox20 = this.txtShname7;
		margin = new System.Windows.Forms.Padding(4);
		textBox20.Margin = margin;
		this.txtShname7.MaxLength = 10;
		this.txtShname7.Name = "txtShname7";
		System.Windows.Forms.TextBox textBox21 = this.txtShname7;
		size = new System.Drawing.Size(143, 22);
		textBox21.Size = size;
		this.txtShname7.TabIndex = 13;
		this.lblName7.AutoSize = true;
		System.Windows.Forms.Label label82 = this.lblName7;
		location = new System.Drawing.Point(338, 201);
		label82.Location = location;
		System.Windows.Forms.Label label83 = this.lblName7;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label83.Margin = margin;
		this.lblName7.Name = "lblName7";
		System.Windows.Forms.Label label84 = this.lblName7;
		size = new System.Drawing.Size(12, 16);
		label84.Size = size;
		this.lblName7.TabIndex = 31;
		this.lblName7.Text = "-";
		System.Windows.Forms.TextBox textBox22 = this.txtShname8;
		location = new System.Drawing.Point(188, 225);
		textBox22.Location = location;
		System.Windows.Forms.TextBox textBox23 = this.txtShname8;
		margin = new System.Windows.Forms.Padding(4);
		textBox23.Margin = margin;
		this.txtShname8.MaxLength = 10;
		this.txtShname8.Name = "txtShname8";
		System.Windows.Forms.TextBox textBox24 = this.txtShname8;
		size = new System.Drawing.Size(143, 22);
		textBox24.Size = size;
		this.txtShname8.TabIndex = 15;
		this.lblName8.AutoSize = true;
		System.Windows.Forms.Label label85 = this.lblName8;
		location = new System.Drawing.Point(338, 229);
		label85.Location = location;
		System.Windows.Forms.Label label86 = this.lblName8;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label86.Margin = margin;
		this.lblName8.Name = "lblName8";
		System.Windows.Forms.Label label87 = this.lblName8;
		size = new System.Drawing.Size(12, 16);
		label87.Size = size;
		this.lblName8.TabIndex = 34;
		this.lblName8.Text = "-";
		System.Windows.Forms.TextBox textBox25 = this.txtShname9;
		location = new System.Drawing.Point(188, 254);
		textBox25.Location = location;
		System.Windows.Forms.TextBox textBox26 = this.txtShname9;
		margin = new System.Windows.Forms.Padding(4);
		textBox26.Margin = margin;
		this.txtShname9.MaxLength = 10;
		this.txtShname9.Name = "txtShname9";
		System.Windows.Forms.TextBox textBox27 = this.txtShname9;
		size = new System.Drawing.Size(143, 22);
		textBox27.Size = size;
		this.txtShname9.TabIndex = 17;
		this.lblName9.AutoSize = true;
		System.Windows.Forms.Label label88 = this.lblName9;
		location = new System.Drawing.Point(338, 257);
		label88.Location = location;
		System.Windows.Forms.Label label89 = this.lblName9;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label89.Margin = margin;
		this.lblName9.Name = "lblName9";
		System.Windows.Forms.Label label90 = this.lblName9;
		size = new System.Drawing.Size(12, 16);
		label90.Size = size;
		this.lblName9.TabIndex = 37;
		this.lblName9.Text = "-";
		System.Windows.Forms.TextBox textBox28 = this.txtShname10;
		location = new System.Drawing.Point(188, 282);
		textBox28.Location = location;
		System.Windows.Forms.TextBox textBox29 = this.txtShname10;
		margin = new System.Windows.Forms.Padding(4);
		textBox29.Margin = margin;
		this.txtShname10.MaxLength = 10;
		this.txtShname10.Name = "txtShname10";
		System.Windows.Forms.TextBox textBox30 = this.txtShname10;
		size = new System.Drawing.Size(143, 22);
		textBox30.Size = size;
		this.txtShname10.TabIndex = 19;
		this.lblName10.AutoSize = true;
		System.Windows.Forms.Label label91 = this.lblName10;
		location = new System.Drawing.Point(338, 286);
		label91.Location = location;
		System.Windows.Forms.Label label92 = this.lblName10;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label92.Margin = margin;
		this.lblName10.Name = "lblName10";
		System.Windows.Forms.Label label93 = this.lblName10;
		size = new System.Drawing.Size(12, 16);
		label93.Size = size;
		this.lblName10.TabIndex = 40;
		this.lblName10.Text = "-";
		System.Windows.Forms.TextBox textBox31 = this.txtShname11;
		location = new System.Drawing.Point(188, 310);
		textBox31.Location = location;
		System.Windows.Forms.TextBox textBox32 = this.txtShname11;
		margin = new System.Windows.Forms.Padding(4);
		textBox32.Margin = margin;
		this.txtShname11.MaxLength = 10;
		this.txtShname11.Name = "txtShname11";
		System.Windows.Forms.TextBox textBox33 = this.txtShname11;
		size = new System.Drawing.Size(143, 22);
		textBox33.Size = size;
		this.txtShname11.TabIndex = 21;
		this.lblName11.AutoSize = true;
		System.Windows.Forms.Label label94 = this.lblName11;
		location = new System.Drawing.Point(338, 314);
		label94.Location = location;
		System.Windows.Forms.Label label95 = this.lblName11;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label95.Margin = margin;
		this.lblName11.Name = "lblName11";
		System.Windows.Forms.Label label96 = this.lblName11;
		size = new System.Drawing.Size(12, 16);
		label96.Size = size;
		this.lblName11.TabIndex = 43;
		this.lblName11.Text = "-";
		System.Windows.Forms.TextBox textBox34 = this.txtShname12;
		location = new System.Drawing.Point(188, 338);
		textBox34.Location = location;
		System.Windows.Forms.TextBox textBox35 = this.txtShname12;
		margin = new System.Windows.Forms.Padding(4);
		textBox35.Margin = margin;
		this.txtShname12.MaxLength = 10;
		this.txtShname12.Name = "txtShname12";
		System.Windows.Forms.TextBox textBox36 = this.txtShname12;
		size = new System.Drawing.Size(143, 22);
		textBox36.Size = size;
		this.txtShname12.TabIndex = 23;
		this.lblName12.AutoSize = true;
		System.Windows.Forms.Label label97 = this.lblName12;
		location = new System.Drawing.Point(338, 342);
		label97.Location = location;
		System.Windows.Forms.Label label98 = this.lblName12;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label98.Margin = margin;
		this.lblName12.Name = "lblName12";
		System.Windows.Forms.Label label99 = this.lblName12;
		size = new System.Drawing.Size(12, 16);
		label99.Size = size;
		this.lblName12.TabIndex = 56;
		this.lblName12.Text = "-";
		System.Windows.Forms.TextBox textBox37 = this.txtShname13;
		location = new System.Drawing.Point(188, 368);
		textBox37.Location = location;
		System.Windows.Forms.TextBox textBox38 = this.txtShname13;
		margin = new System.Windows.Forms.Padding(4);
		textBox38.Margin = margin;
		this.txtShname13.MaxLength = 10;
		this.txtShname13.Name = "txtShname13";
		System.Windows.Forms.TextBox textBox39 = this.txtShname13;
		size = new System.Drawing.Size(143, 22);
		textBox39.Size = size;
		this.txtShname13.TabIndex = 25;
		this.lblName13.AutoSize = true;
		System.Windows.Forms.Label label100 = this.lblName13;
		location = new System.Drawing.Point(338, 372);
		label100.Location = location;
		System.Windows.Forms.Label label101 = this.lblName13;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label101.Margin = margin;
		this.lblName13.Name = "lblName13";
		System.Windows.Forms.Label label102 = this.lblName13;
		size = new System.Drawing.Size(12, 16);
		label102.Size = size;
		this.lblName13.TabIndex = 59;
		this.lblName13.Text = "-";
		System.Windows.Forms.TextBox textBox40 = this.txtShname14;
		location = new System.Drawing.Point(188, 398);
		textBox40.Location = location;
		System.Windows.Forms.TextBox textBox41 = this.txtShname14;
		margin = new System.Windows.Forms.Padding(4);
		textBox41.Margin = margin;
		this.txtShname14.MaxLength = 10;
		this.txtShname14.Name = "txtShname14";
		System.Windows.Forms.TextBox textBox42 = this.txtShname14;
		size = new System.Drawing.Size(143, 22);
		textBox42.Size = size;
		this.txtShname14.TabIndex = 27;
		this.lblName14.AutoSize = true;
		System.Windows.Forms.Label label103 = this.lblName14;
		location = new System.Drawing.Point(338, 401);
		label103.Location = location;
		System.Windows.Forms.Label label104 = this.lblName14;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label104.Margin = margin;
		this.lblName14.Name = "lblName14";
		System.Windows.Forms.Label label105 = this.lblName14;
		size = new System.Drawing.Size(12, 16);
		label105.Size = size;
		this.lblName14.TabIndex = 62;
		this.lblName14.Text = "-";
		System.Windows.Forms.TextBox textBox43 = this.txtShname15;
		location = new System.Drawing.Point(188, 427);
		textBox43.Location = location;
		System.Windows.Forms.TextBox textBox44 = this.txtShname15;
		margin = new System.Windows.Forms.Padding(4);
		textBox44.Margin = margin;
		this.txtShname15.MaxLength = 10;
		this.txtShname15.Name = "txtShname15";
		System.Windows.Forms.TextBox textBox45 = this.txtShname15;
		size = new System.Drawing.Size(143, 22);
		textBox45.Size = size;
		this.txtShname15.TabIndex = 29;
		this.lblName15.AutoSize = true;
		System.Windows.Forms.Label label106 = this.lblName15;
		location = new System.Drawing.Point(338, 431);
		label106.Location = location;
		System.Windows.Forms.Label label107 = this.lblName15;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label107.Margin = margin;
		this.lblName15.Name = "lblName15";
		System.Windows.Forms.Label label108 = this.lblName15;
		size = new System.Drawing.Size(12, 16);
		label108.Size = size;
		this.lblName15.TabIndex = 65;
		this.lblName15.Text = "-";
		System.Windows.Forms.TextBox textBox46 = this.txtShname16;
		location = new System.Drawing.Point(188, 455);
		textBox46.Location = location;
		System.Windows.Forms.TextBox textBox47 = this.txtShname16;
		margin = new System.Windows.Forms.Padding(4);
		textBox47.Margin = margin;
		this.txtShname16.MaxLength = 10;
		this.txtShname16.Name = "txtShname16";
		System.Windows.Forms.TextBox textBox48 = this.txtShname16;
		size = new System.Drawing.Size(143, 22);
		textBox48.Size = size;
		this.txtShname16.TabIndex = 31;
		this.lblName16.AutoSize = true;
		System.Windows.Forms.Label label109 = this.lblName16;
		location = new System.Drawing.Point(338, 459);
		label109.Location = location;
		System.Windows.Forms.Label label110 = this.lblName16;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label110.Margin = margin;
		this.lblName16.Name = "lblName16";
		System.Windows.Forms.Label label111 = this.lblName16;
		size = new System.Drawing.Size(12, 16);
		label111.Size = size;
		this.lblName16.TabIndex = 68;
		this.lblName16.Text = "-";
		System.Windows.Forms.TextBox textBox49 = this.txtShname17;
		location = new System.Drawing.Point(188, 484);
		textBox49.Location = location;
		System.Windows.Forms.TextBox textBox50 = this.txtShname17;
		margin = new System.Windows.Forms.Padding(4);
		textBox50.Margin = margin;
		this.txtShname17.MaxLength = 10;
		this.txtShname17.Name = "txtShname17";
		System.Windows.Forms.TextBox textBox51 = this.txtShname17;
		size = new System.Drawing.Size(143, 22);
		textBox51.Size = size;
		this.txtShname17.TabIndex = 33;
		this.lblName17.AutoSize = true;
		System.Windows.Forms.Label label112 = this.lblName17;
		location = new System.Drawing.Point(338, 487);
		label112.Location = location;
		System.Windows.Forms.Label label113 = this.lblName17;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label113.Margin = margin;
		this.lblName17.Name = "lblName17";
		System.Windows.Forms.Label label114 = this.lblName17;
		size = new System.Drawing.Size(12, 16);
		label114.Size = size;
		this.lblName17.TabIndex = 71;
		this.lblName17.Text = "-";
		System.Windows.Forms.TextBox textBox52 = this.txtShname18;
		location = new System.Drawing.Point(188, 512);
		textBox52.Location = location;
		System.Windows.Forms.TextBox textBox53 = this.txtShname18;
		margin = new System.Windows.Forms.Padding(4);
		textBox53.Margin = margin;
		this.txtShname18.MaxLength = 10;
		this.txtShname18.Name = "txtShname18";
		System.Windows.Forms.TextBox textBox54 = this.txtShname18;
		size = new System.Drawing.Size(143, 22);
		textBox54.Size = size;
		this.txtShname18.TabIndex = 35;
		this.lblName18.AutoSize = true;
		System.Windows.Forms.Label label115 = this.lblName18;
		location = new System.Drawing.Point(338, 516);
		label115.Location = location;
		System.Windows.Forms.Label label116 = this.lblName18;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label116.Margin = margin;
		this.lblName18.Name = "lblName18";
		System.Windows.Forms.Label label117 = this.lblName18;
		size = new System.Drawing.Size(12, 16);
		label117.Size = size;
		this.lblName18.TabIndex = 74;
		this.lblName18.Text = "-";
		System.Windows.Forms.TextBox textBox55 = this.txtShname19;
		location = new System.Drawing.Point(188, 540);
		textBox55.Location = location;
		System.Windows.Forms.TextBox textBox56 = this.txtShname19;
		margin = new System.Windows.Forms.Padding(4);
		textBox56.Margin = margin;
		this.txtShname19.MaxLength = 10;
		this.txtShname19.Name = "txtShname19";
		System.Windows.Forms.TextBox textBox57 = this.txtShname19;
		size = new System.Drawing.Size(143, 22);
		textBox57.Size = size;
		this.txtShname19.TabIndex = 37;
		this.lblName19.AutoSize = true;
		System.Windows.Forms.Label label118 = this.lblName19;
		location = new System.Drawing.Point(338, 544);
		label118.Location = location;
		System.Windows.Forms.Label label119 = this.lblName19;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label119.Margin = margin;
		this.lblName19.Name = "lblName19";
		System.Windows.Forms.Label label120 = this.lblName19;
		size = new System.Drawing.Size(12, 16);
		label120.Size = size;
		this.lblName19.TabIndex = 77;
		this.lblName19.Text = "-";
		System.Windows.Forms.TextBox textBox58 = this.txtShname20;
		location = new System.Drawing.Point(188, 569);
		textBox58.Location = location;
		System.Windows.Forms.TextBox textBox59 = this.txtShname20;
		margin = new System.Windows.Forms.Padding(4);
		textBox59.Margin = margin;
		this.txtShname20.MaxLength = 10;
		this.txtShname20.Name = "txtShname20";
		System.Windows.Forms.TextBox textBox60 = this.txtShname20;
		size = new System.Drawing.Size(143, 22);
		textBox60.Size = size;
		this.txtShname20.TabIndex = 39;
		this.lblName20.AutoSize = true;
		System.Windows.Forms.Label label121 = this.lblName20;
		location = new System.Drawing.Point(338, 572);
		label121.Location = location;
		System.Windows.Forms.Label label122 = this.lblName20;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label122.Margin = margin;
		this.lblName20.Name = "lblName20";
		System.Windows.Forms.Label label123 = this.lblName20;
		size = new System.Drawing.Size(12, 16);
		label123.Size = size;
		this.lblName20.TabIndex = 80;
		this.lblName20.Text = "-";
		System.Windows.Forms.TextBox textBox61 = this.txtShname21;
		location = new System.Drawing.Point(188, 597);
		textBox61.Location = location;
		System.Windows.Forms.TextBox textBox62 = this.txtShname21;
		margin = new System.Windows.Forms.Padding(4);
		textBox62.Margin = margin;
		this.txtShname21.MaxLength = 10;
		this.txtShname21.Name = "txtShname21";
		System.Windows.Forms.TextBox textBox63 = this.txtShname21;
		size = new System.Drawing.Size(143, 22);
		textBox63.Size = size;
		this.txtShname21.TabIndex = 41;
		this.lblName21.AutoSize = true;
		System.Windows.Forms.Label label124 = this.lblName21;
		location = new System.Drawing.Point(338, 601);
		label124.Location = location;
		System.Windows.Forms.Label label125 = this.lblName21;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label125.Margin = margin;
		this.lblName21.Name = "lblName21";
		System.Windows.Forms.Label label126 = this.lblName21;
		size = new System.Drawing.Size(12, 16);
		label126.Size = size;
		this.lblName21.TabIndex = 83;
		this.lblName21.Text = "-";
		System.Windows.Forms.Button button64 = this.btnExit;
		location = new System.Drawing.Point(490, 628);
		button64.Location = location;
		System.Windows.Forms.Button button65 = this.btnExit;
		margin = new System.Windows.Forms.Padding(4);
		button65.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button66 = this.btnExit;
		size = new System.Drawing.Size(132, 41);
		button66.Size = size;
		this.btnExit.TabIndex = 43;
		this.btnExit.Text = "E&xit";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button67 = this.btnUpdate;
		location = new System.Drawing.Point(350, 628);
		button67.Location = location;
		System.Windows.Forms.Button button68 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(4);
		button68.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button69 = this.btnUpdate;
		size = new System.Drawing.Size(132, 41);
		button69.Size = size;
		this.btnUpdate.TabIndex = 42;
		this.btnUpdate.Text = "&Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox64 = this.txtCode21;
		location = new System.Drawing.Point(29, 599);
		textBox64.Location = location;
		System.Windows.Forms.TextBox textBox65 = this.txtCode21;
		margin = new System.Windows.Forms.Padding(4);
		textBox65.Margin = margin;
		this.txtCode21.Name = "txtCode21";
		System.Windows.Forms.TextBox textBox66 = this.txtCode21;
		size = new System.Drawing.Size(40, 22);
		textBox66.Size = size;
		this.txtCode21.TabIndex = 106;
		System.Windows.Forms.TextBox textBox67 = this.txtCode20;
		location = new System.Drawing.Point(29, 571);
		textBox67.Location = location;
		System.Windows.Forms.TextBox textBox68 = this.txtCode20;
		margin = new System.Windows.Forms.Padding(4);
		textBox68.Margin = margin;
		this.txtCode20.Name = "txtCode20";
		System.Windows.Forms.TextBox textBox69 = this.txtCode20;
		size = new System.Drawing.Size(40, 22);
		textBox69.Size = size;
		this.txtCode20.TabIndex = 105;
		System.Windows.Forms.TextBox textBox70 = this.txtCode19;
		location = new System.Drawing.Point(29, 543);
		textBox70.Location = location;
		System.Windows.Forms.TextBox textBox71 = this.txtCode19;
		margin = new System.Windows.Forms.Padding(4);
		textBox71.Margin = margin;
		this.txtCode19.Name = "txtCode19";
		System.Windows.Forms.TextBox textBox72 = this.txtCode19;
		size = new System.Drawing.Size(40, 22);
		textBox72.Size = size;
		this.txtCode19.TabIndex = 104;
		System.Windows.Forms.TextBox textBox73 = this.txtCode18;
		location = new System.Drawing.Point(29, 514);
		textBox73.Location = location;
		System.Windows.Forms.TextBox textBox74 = this.txtCode18;
		margin = new System.Windows.Forms.Padding(4);
		textBox74.Margin = margin;
		this.txtCode18.Name = "txtCode18";
		System.Windows.Forms.TextBox textBox75 = this.txtCode18;
		size = new System.Drawing.Size(40, 22);
		textBox75.Size = size;
		this.txtCode18.TabIndex = 103;
		System.Windows.Forms.TextBox textBox76 = this.txtCode17;
		location = new System.Drawing.Point(29, 486);
		textBox76.Location = location;
		System.Windows.Forms.TextBox textBox77 = this.txtCode17;
		margin = new System.Windows.Forms.Padding(4);
		textBox77.Margin = margin;
		this.txtCode17.Name = "txtCode17";
		System.Windows.Forms.TextBox textBox78 = this.txtCode17;
		size = new System.Drawing.Size(40, 22);
		textBox78.Size = size;
		this.txtCode17.TabIndex = 102;
		System.Windows.Forms.TextBox textBox79 = this.txtCode16;
		location = new System.Drawing.Point(29, 458);
		textBox79.Location = location;
		System.Windows.Forms.TextBox textBox80 = this.txtCode16;
		margin = new System.Windows.Forms.Padding(4);
		textBox80.Margin = margin;
		this.txtCode16.Name = "txtCode16";
		System.Windows.Forms.TextBox textBox81 = this.txtCode16;
		size = new System.Drawing.Size(40, 22);
		textBox81.Size = size;
		this.txtCode16.TabIndex = 101;
		System.Windows.Forms.TextBox textBox82 = this.txtCode15;
		location = new System.Drawing.Point(29, 430);
		textBox82.Location = location;
		System.Windows.Forms.TextBox textBox83 = this.txtCode15;
		margin = new System.Windows.Forms.Padding(4);
		textBox83.Margin = margin;
		this.txtCode15.Name = "txtCode15";
		System.Windows.Forms.TextBox textBox84 = this.txtCode15;
		size = new System.Drawing.Size(40, 22);
		textBox84.Size = size;
		this.txtCode15.TabIndex = 100;
		System.Windows.Forms.TextBox textBox85 = this.txtCode14;
		location = new System.Drawing.Point(29, 400);
		textBox85.Location = location;
		System.Windows.Forms.TextBox textBox86 = this.txtCode14;
		margin = new System.Windows.Forms.Padding(4);
		textBox86.Margin = margin;
		this.txtCode14.Name = "txtCode14";
		System.Windows.Forms.TextBox textBox87 = this.txtCode14;
		size = new System.Drawing.Size(40, 22);
		textBox87.Size = size;
		this.txtCode14.TabIndex = 99;
		System.Windows.Forms.TextBox textBox88 = this.txtCode13;
		location = new System.Drawing.Point(29, 370);
		textBox88.Location = location;
		System.Windows.Forms.TextBox textBox89 = this.txtCode13;
		margin = new System.Windows.Forms.Padding(4);
		textBox89.Margin = margin;
		this.txtCode13.Name = "txtCode13";
		System.Windows.Forms.TextBox textBox90 = this.txtCode13;
		size = new System.Drawing.Size(40, 22);
		textBox90.Size = size;
		this.txtCode13.TabIndex = 98;
		System.Windows.Forms.TextBox textBox91 = this.txtCode12;
		location = new System.Drawing.Point(29, 341);
		textBox91.Location = location;
		System.Windows.Forms.TextBox textBox92 = this.txtCode12;
		margin = new System.Windows.Forms.Padding(4);
		textBox92.Margin = margin;
		this.txtCode12.Name = "txtCode12";
		System.Windows.Forms.TextBox textBox93 = this.txtCode12;
		size = new System.Drawing.Size(40, 22);
		textBox93.Size = size;
		this.txtCode12.TabIndex = 97;
		System.Windows.Forms.TextBox textBox94 = this.txtCode11;
		location = new System.Drawing.Point(29, 313);
		textBox94.Location = location;
		System.Windows.Forms.TextBox textBox95 = this.txtCode11;
		margin = new System.Windows.Forms.Padding(4);
		textBox95.Margin = margin;
		this.txtCode11.Name = "txtCode11";
		System.Windows.Forms.TextBox textBox96 = this.txtCode11;
		size = new System.Drawing.Size(40, 22);
		textBox96.Size = size;
		this.txtCode11.TabIndex = 96;
		System.Windows.Forms.TextBox textBox97 = this.txtCode10;
		location = new System.Drawing.Point(29, 284);
		textBox97.Location = location;
		System.Windows.Forms.TextBox textBox98 = this.txtCode10;
		margin = new System.Windows.Forms.Padding(4);
		textBox98.Margin = margin;
		this.txtCode10.Name = "txtCode10";
		System.Windows.Forms.TextBox textBox99 = this.txtCode10;
		size = new System.Drawing.Size(40, 22);
		textBox99.Size = size;
		this.txtCode10.TabIndex = 95;
		System.Windows.Forms.TextBox textBox100 = this.txtCode9;
		location = new System.Drawing.Point(29, 256);
		textBox100.Location = location;
		System.Windows.Forms.TextBox textBox101 = this.txtCode9;
		margin = new System.Windows.Forms.Padding(4);
		textBox101.Margin = margin;
		this.txtCode9.Name = "txtCode9";
		System.Windows.Forms.TextBox textBox102 = this.txtCode9;
		size = new System.Drawing.Size(40, 22);
		textBox102.Size = size;
		this.txtCode9.TabIndex = 94;
		System.Windows.Forms.TextBox textBox103 = this.txtCode8;
		location = new System.Drawing.Point(29, 228);
		textBox103.Location = location;
		System.Windows.Forms.TextBox textBox104 = this.txtCode8;
		margin = new System.Windows.Forms.Padding(4);
		textBox104.Margin = margin;
		this.txtCode8.Name = "txtCode8";
		System.Windows.Forms.TextBox textBox105 = this.txtCode8;
		size = new System.Drawing.Size(40, 22);
		textBox105.Size = size;
		this.txtCode8.TabIndex = 93;
		System.Windows.Forms.TextBox textBox106 = this.txtCode7;
		location = new System.Drawing.Point(29, 199);
		textBox106.Location = location;
		System.Windows.Forms.TextBox textBox107 = this.txtCode7;
		margin = new System.Windows.Forms.Padding(4);
		textBox107.Margin = margin;
		this.txtCode7.Name = "txtCode7";
		System.Windows.Forms.TextBox textBox108 = this.txtCode7;
		size = new System.Drawing.Size(40, 22);
		textBox108.Size = size;
		this.txtCode7.TabIndex = 92;
		System.Windows.Forms.TextBox textBox109 = this.txtCode6;
		location = new System.Drawing.Point(29, 171);
		textBox109.Location = location;
		System.Windows.Forms.TextBox textBox110 = this.txtCode6;
		margin = new System.Windows.Forms.Padding(4);
		textBox110.Margin = margin;
		this.txtCode6.Name = "txtCode6";
		System.Windows.Forms.TextBox textBox111 = this.txtCode6;
		size = new System.Drawing.Size(40, 22);
		textBox111.Size = size;
		this.txtCode6.TabIndex = 91;
		System.Windows.Forms.TextBox textBox112 = this.txtCode5;
		location = new System.Drawing.Point(29, 142);
		textBox112.Location = location;
		System.Windows.Forms.TextBox textBox113 = this.txtCode5;
		margin = new System.Windows.Forms.Padding(4);
		textBox113.Margin = margin;
		this.txtCode5.Name = "txtCode5";
		System.Windows.Forms.TextBox textBox114 = this.txtCode5;
		size = new System.Drawing.Size(40, 22);
		textBox114.Size = size;
		this.txtCode5.TabIndex = 90;
		System.Windows.Forms.TextBox textBox115 = this.txtCode4;
		location = new System.Drawing.Point(29, 113);
		textBox115.Location = location;
		System.Windows.Forms.TextBox textBox116 = this.txtCode4;
		margin = new System.Windows.Forms.Padding(4);
		textBox116.Margin = margin;
		this.txtCode4.Name = "txtCode4";
		System.Windows.Forms.TextBox textBox117 = this.txtCode4;
		size = new System.Drawing.Size(40, 22);
		textBox117.Size = size;
		this.txtCode4.TabIndex = 89;
		System.Windows.Forms.TextBox textBox118 = this.txtCode3;
		location = new System.Drawing.Point(29, 85);
		textBox118.Location = location;
		System.Windows.Forms.TextBox textBox119 = this.txtCode3;
		margin = new System.Windows.Forms.Padding(4);
		textBox119.Margin = margin;
		this.txtCode3.Name = "txtCode3";
		System.Windows.Forms.TextBox textBox120 = this.txtCode3;
		size = new System.Drawing.Size(40, 22);
		textBox120.Size = size;
		this.txtCode3.TabIndex = 88;
		System.Windows.Forms.TextBox textBox121 = this.txtCode2;
		location = new System.Drawing.Point(29, 57);
		textBox121.Location = location;
		System.Windows.Forms.TextBox textBox122 = this.txtCode2;
		margin = new System.Windows.Forms.Padding(4);
		textBox122.Margin = margin;
		this.txtCode2.Name = "txtCode2";
		System.Windows.Forms.TextBox textBox123 = this.txtCode2;
		size = new System.Drawing.Size(40, 22);
		textBox123.Size = size;
		this.txtCode2.TabIndex = 87;
		System.Windows.Forms.TextBox textBox124 = this.txtCode1;
		location = new System.Drawing.Point(29, 28);
		textBox124.Location = location;
		System.Windows.Forms.TextBox textBox125 = this.txtCode1;
		margin = new System.Windows.Forms.Padding(4);
		textBox125.Margin = margin;
		this.txtCode1.Name = "txtCode1";
		System.Windows.Forms.TextBox textBox126 = this.txtCode1;
		size = new System.Drawing.Size(40, 22);
		textBox126.Size = size;
		this.txtCode1.TabIndex = 86;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(87, 388);
		dataGridView.Location = location;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		margin = new System.Windows.Forms.Padding(4);
		dataGridView2.Margin = margin;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView3 = this.DataGridView1;
		size = new System.Drawing.Size(13, 12);
		dataGridView3.Size = size;
		this.DataGridView1.TabIndex = 107;
		this.lblAccCode21.AutoSize = true;
		System.Windows.Forms.Label label127 = this.lblAccCode21;
		location = new System.Drawing.Point(8, 599);
		label127.Location = location;
		System.Windows.Forms.Label label128 = this.lblAccCode21;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label128.Margin = margin;
		this.lblAccCode21.Name = "lblAccCode21";
		System.Windows.Forms.Label label129 = this.lblAccCode21;
		size = new System.Drawing.Size(12, 16);
		label129.Size = size;
		this.lblAccCode21.TabIndex = 128;
		this.lblAccCode21.Text = "-";
		this.lblAccCode20.AutoSize = true;
		System.Windows.Forms.Label label130 = this.lblAccCode20;
		location = new System.Drawing.Point(8, 571);
		label130.Location = location;
		System.Windows.Forms.Label label131 = this.lblAccCode20;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label131.Margin = margin;
		this.lblAccCode20.Name = "lblAccCode20";
		System.Windows.Forms.Label label132 = this.lblAccCode20;
		size = new System.Drawing.Size(12, 16);
		label132.Size = size;
		this.lblAccCode20.TabIndex = 127;
		this.lblAccCode20.Text = "-";
		this.lblAccCode19.AutoSize = true;
		System.Windows.Forms.Label label133 = this.lblAccCode19;
		location = new System.Drawing.Point(8, 543);
		label133.Location = location;
		System.Windows.Forms.Label label134 = this.lblAccCode19;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label134.Margin = margin;
		this.lblAccCode19.Name = "lblAccCode19";
		System.Windows.Forms.Label label135 = this.lblAccCode19;
		size = new System.Drawing.Size(12, 16);
		label135.Size = size;
		this.lblAccCode19.TabIndex = 126;
		this.lblAccCode19.Text = "-";
		this.lblAccCode18.AutoSize = true;
		System.Windows.Forms.Label label136 = this.lblAccCode18;
		location = new System.Drawing.Point(8, 514);
		label136.Location = location;
		System.Windows.Forms.Label label137 = this.lblAccCode18;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label137.Margin = margin;
		this.lblAccCode18.Name = "lblAccCode18";
		System.Windows.Forms.Label label138 = this.lblAccCode18;
		size = new System.Drawing.Size(12, 16);
		label138.Size = size;
		this.lblAccCode18.TabIndex = 125;
		this.lblAccCode18.Text = "-";
		this.lblAccCode17.AutoSize = true;
		System.Windows.Forms.Label label139 = this.lblAccCode17;
		location = new System.Drawing.Point(8, 486);
		label139.Location = location;
		System.Windows.Forms.Label label140 = this.lblAccCode17;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label140.Margin = margin;
		this.lblAccCode17.Name = "lblAccCode17";
		System.Windows.Forms.Label label141 = this.lblAccCode17;
		size = new System.Drawing.Size(12, 16);
		label141.Size = size;
		this.lblAccCode17.TabIndex = 124;
		this.lblAccCode17.Text = "-";
		this.lblAccCode16.AutoSize = true;
		System.Windows.Forms.Label label142 = this.lblAccCode16;
		location = new System.Drawing.Point(8, 458);
		label142.Location = location;
		System.Windows.Forms.Label label143 = this.lblAccCode16;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label143.Margin = margin;
		this.lblAccCode16.Name = "lblAccCode16";
		System.Windows.Forms.Label label144 = this.lblAccCode16;
		size = new System.Drawing.Size(12, 16);
		label144.Size = size;
		this.lblAccCode16.TabIndex = 123;
		this.lblAccCode16.Text = "-";
		this.lblAccCode15.AutoSize = true;
		System.Windows.Forms.Label label145 = this.lblAccCode15;
		location = new System.Drawing.Point(8, 430);
		label145.Location = location;
		System.Windows.Forms.Label label146 = this.lblAccCode15;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label146.Margin = margin;
		this.lblAccCode15.Name = "lblAccCode15";
		System.Windows.Forms.Label label147 = this.lblAccCode15;
		size = new System.Drawing.Size(12, 16);
		label147.Size = size;
		this.lblAccCode15.TabIndex = 122;
		this.lblAccCode15.Text = "-";
		this.lblAccCode14.AutoSize = true;
		System.Windows.Forms.Label label148 = this.lblAccCode14;
		location = new System.Drawing.Point(8, 400);
		label148.Location = location;
		System.Windows.Forms.Label label149 = this.lblAccCode14;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label149.Margin = margin;
		this.lblAccCode14.Name = "lblAccCode14";
		System.Windows.Forms.Label label150 = this.lblAccCode14;
		size = new System.Drawing.Size(12, 16);
		label150.Size = size;
		this.lblAccCode14.TabIndex = 121;
		this.lblAccCode14.Text = "-";
		this.lblAccCode13.AutoSize = true;
		System.Windows.Forms.Label label151 = this.lblAccCode13;
		location = new System.Drawing.Point(8, 370);
		label151.Location = location;
		System.Windows.Forms.Label label152 = this.lblAccCode13;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label152.Margin = margin;
		this.lblAccCode13.Name = "lblAccCode13";
		System.Windows.Forms.Label label153 = this.lblAccCode13;
		size = new System.Drawing.Size(12, 16);
		label153.Size = size;
		this.lblAccCode13.TabIndex = 120;
		this.lblAccCode13.Text = "-";
		this.lblAccCode12.AutoSize = true;
		System.Windows.Forms.Label label154 = this.lblAccCode12;
		location = new System.Drawing.Point(8, 341);
		label154.Location = location;
		System.Windows.Forms.Label label155 = this.lblAccCode12;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label155.Margin = margin;
		this.lblAccCode12.Name = "lblAccCode12";
		System.Windows.Forms.Label label156 = this.lblAccCode12;
		size = new System.Drawing.Size(12, 16);
		label156.Size = size;
		this.lblAccCode12.TabIndex = 119;
		this.lblAccCode12.Text = "-";
		this.lblAccCode11.AutoSize = true;
		System.Windows.Forms.Label label157 = this.lblAccCode11;
		location = new System.Drawing.Point(8, 313);
		label157.Location = location;
		System.Windows.Forms.Label label158 = this.lblAccCode11;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label158.Margin = margin;
		this.lblAccCode11.Name = "lblAccCode11";
		System.Windows.Forms.Label label159 = this.lblAccCode11;
		size = new System.Drawing.Size(12, 16);
		label159.Size = size;
		this.lblAccCode11.TabIndex = 118;
		this.lblAccCode11.Text = "-";
		this.lblAccCode10.AutoSize = true;
		System.Windows.Forms.Label label160 = this.lblAccCode10;
		location = new System.Drawing.Point(8, 284);
		label160.Location = location;
		System.Windows.Forms.Label label161 = this.lblAccCode10;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label161.Margin = margin;
		this.lblAccCode10.Name = "lblAccCode10";
		System.Windows.Forms.Label label162 = this.lblAccCode10;
		size = new System.Drawing.Size(12, 16);
		label162.Size = size;
		this.lblAccCode10.TabIndex = 117;
		this.lblAccCode10.Text = "-";
		this.lblAccCode9.AutoSize = true;
		System.Windows.Forms.Label label163 = this.lblAccCode9;
		location = new System.Drawing.Point(8, 256);
		label163.Location = location;
		System.Windows.Forms.Label label164 = this.lblAccCode9;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label164.Margin = margin;
		this.lblAccCode9.Name = "lblAccCode9";
		System.Windows.Forms.Label label165 = this.lblAccCode9;
		size = new System.Drawing.Size(12, 16);
		label165.Size = size;
		this.lblAccCode9.TabIndex = 116;
		this.lblAccCode9.Text = "-";
		this.lblAccCode8.AutoSize = true;
		System.Windows.Forms.Label label166 = this.lblAccCode8;
		location = new System.Drawing.Point(8, 228);
		label166.Location = location;
		System.Windows.Forms.Label label167 = this.lblAccCode8;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label167.Margin = margin;
		this.lblAccCode8.Name = "lblAccCode8";
		System.Windows.Forms.Label label168 = this.lblAccCode8;
		size = new System.Drawing.Size(12, 16);
		label168.Size = size;
		this.lblAccCode8.TabIndex = 115;
		this.lblAccCode8.Text = "-";
		this.lblAccCode7.AutoSize = true;
		System.Windows.Forms.Label label169 = this.lblAccCode7;
		location = new System.Drawing.Point(8, 199);
		label169.Location = location;
		System.Windows.Forms.Label label170 = this.lblAccCode7;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label170.Margin = margin;
		this.lblAccCode7.Name = "lblAccCode7";
		System.Windows.Forms.Label label171 = this.lblAccCode7;
		size = new System.Drawing.Size(12, 16);
		label171.Size = size;
		this.lblAccCode7.TabIndex = 114;
		this.lblAccCode7.Text = "-";
		this.lblAccCode6.AutoSize = true;
		System.Windows.Forms.Label label172 = this.lblAccCode6;
		location = new System.Drawing.Point(8, 171);
		label172.Location = location;
		System.Windows.Forms.Label label173 = this.lblAccCode6;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label173.Margin = margin;
		this.lblAccCode6.Name = "lblAccCode6";
		System.Windows.Forms.Label label174 = this.lblAccCode6;
		size = new System.Drawing.Size(12, 16);
		label174.Size = size;
		this.lblAccCode6.TabIndex = 113;
		this.lblAccCode6.Text = "-";
		this.lblAccCode5.AutoSize = true;
		System.Windows.Forms.Label label175 = this.lblAccCode5;
		location = new System.Drawing.Point(8, 142);
		label175.Location = location;
		System.Windows.Forms.Label label176 = this.lblAccCode5;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label176.Margin = margin;
		this.lblAccCode5.Name = "lblAccCode5";
		System.Windows.Forms.Label label177 = this.lblAccCode5;
		size = new System.Drawing.Size(12, 16);
		label177.Size = size;
		this.lblAccCode5.TabIndex = 112;
		this.lblAccCode5.Text = "-";
		this.lblAccCode4.AutoSize = true;
		System.Windows.Forms.Label label178 = this.lblAccCode4;
		location = new System.Drawing.Point(8, 113);
		label178.Location = location;
		System.Windows.Forms.Label label179 = this.lblAccCode4;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label179.Margin = margin;
		this.lblAccCode4.Name = "lblAccCode4";
		System.Windows.Forms.Label label180 = this.lblAccCode4;
		size = new System.Drawing.Size(12, 16);
		label180.Size = size;
		this.lblAccCode4.TabIndex = 111;
		this.lblAccCode4.Text = "-";
		this.lblAccCode3.AutoSize = true;
		System.Windows.Forms.Label label181 = this.lblAccCode3;
		location = new System.Drawing.Point(8, 85);
		label181.Location = location;
		System.Windows.Forms.Label label182 = this.lblAccCode3;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label182.Margin = margin;
		this.lblAccCode3.Name = "lblAccCode3";
		System.Windows.Forms.Label label183 = this.lblAccCode3;
		size = new System.Drawing.Size(12, 16);
		label183.Size = size;
		this.lblAccCode3.TabIndex = 110;
		this.lblAccCode3.Text = "-";
		this.lblAccCode2.AutoSize = true;
		System.Windows.Forms.Label label184 = this.lblAccCode2;
		location = new System.Drawing.Point(8, 57);
		label184.Location = location;
		System.Windows.Forms.Label label185 = this.lblAccCode2;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label185.Margin = margin;
		this.lblAccCode2.Name = "lblAccCode2";
		System.Windows.Forms.Label label186 = this.lblAccCode2;
		size = new System.Drawing.Size(12, 16);
		label186.Size = size;
		this.lblAccCode2.TabIndex = 109;
		this.lblAccCode2.Text = "-";
		this.lblAccCode1.AutoSize = true;
		System.Windows.Forms.Label label187 = this.lblAccCode1;
		location = new System.Drawing.Point(8, 28);
		label187.Location = location;
		System.Windows.Forms.Label label188 = this.lblAccCode1;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label188.Margin = margin;
		this.lblAccCode1.Name = "lblAccCode1";
		System.Windows.Forms.Label label189 = this.lblAccCode1;
		size = new System.Drawing.Size(12, 16);
		label189.Size = size;
		this.lblAccCode1.TabIndex = 108;
		this.lblAccCode1.Text = "-";
		this.grpVisible.Controls.Add(this.GroupBox1);
		this.grpVisible.Controls.Add(this.DataGridView2);
		this.grpVisible.Controls.Add(this.grpGSTRate);
		this.grpVisible.Controls.Add(this.lblAccCode1);
		this.grpVisible.Controls.Add(this.DataGridView1);
		this.grpVisible.Controls.Add(this.lblAccCode21);
		this.grpVisible.Controls.Add(this.txtCode21);
		this.grpVisible.Controls.Add(this.lblAccCode2);
		this.grpVisible.Controls.Add(this.txtCode20);
		this.grpVisible.Controls.Add(this.lblAccCode20);
		this.grpVisible.Controls.Add(this.txtCode19);
		this.grpVisible.Controls.Add(this.lblAccCode3);
		this.grpVisible.Controls.Add(this.txtCode18);
		this.grpVisible.Controls.Add(this.lblAccCode19);
		this.grpVisible.Controls.Add(this.txtCode17);
		this.grpVisible.Controls.Add(this.lblAccCode4);
		this.grpVisible.Controls.Add(this.txtCode16);
		this.grpVisible.Controls.Add(this.lblAccCode18);
		this.grpVisible.Controls.Add(this.txtCode15);
		this.grpVisible.Controls.Add(this.lblAccCode5);
		this.grpVisible.Controls.Add(this.txtCode14);
		this.grpVisible.Controls.Add(this.lblAccCode17);
		this.grpVisible.Controls.Add(this.txtCode13);
		this.grpVisible.Controls.Add(this.lblAccCode6);
		this.grpVisible.Controls.Add(this.txtCode12);
		this.grpVisible.Controls.Add(this.lblAccCode16);
		this.grpVisible.Controls.Add(this.txtCode11);
		this.grpVisible.Controls.Add(this.lblAccCode7);
		this.grpVisible.Controls.Add(this.txtCode10);
		this.grpVisible.Controls.Add(this.lblAccCode15);
		this.grpVisible.Controls.Add(this.txtCode9);
		this.grpVisible.Controls.Add(this.lblAccCode8);
		this.grpVisible.Controls.Add(this.txtCode8);
		this.grpVisible.Controls.Add(this.lblAccCode14);
		this.grpVisible.Controls.Add(this.txtCode7);
		this.grpVisible.Controls.Add(this.lblAccCode9);
		this.grpVisible.Controls.Add(this.txtCode6);
		this.grpVisible.Controls.Add(this.lblAccCode13);
		this.grpVisible.Controls.Add(this.txtCode5);
		this.grpVisible.Controls.Add(this.lblAccCode10);
		this.grpVisible.Controls.Add(this.txtCode4);
		this.grpVisible.Controls.Add(this.lblAccCode12);
		this.grpVisible.Controls.Add(this.txtCode3);
		this.grpVisible.Controls.Add(this.lblAccCode11);
		this.grpVisible.Controls.Add(this.txtCode2);
		this.grpVisible.Controls.Add(this.txtCode1);
		System.Windows.Forms.GroupBox groupBox = this.grpVisible;
		location = new System.Drawing.Point(658, 643);
		groupBox.Location = location;
		System.Windows.Forms.GroupBox groupBox2 = this.grpVisible;
		margin = new System.Windows.Forms.Padding(4);
		groupBox2.Margin = margin;
		this.grpVisible.Name = "grpVisible";
		System.Windows.Forms.GroupBox groupBox3 = this.grpVisible;
		margin = new System.Windows.Forms.Padding(4);
		groupBox3.Padding = margin;
		System.Windows.Forms.GroupBox groupBox4 = this.grpVisible;
		size = new System.Drawing.Size(103, 41);
		groupBox4.Size = size;
		this.grpVisible.TabIndex = 129;
		this.grpVisible.TabStop = false;
		this.grpVisible.Text = "GroupBox1";
		this.GroupBox1.Controls.Add(this.txtRound021);
		this.GroupBox1.Controls.Add(this.Label21);
		this.GroupBox1.Controls.Add(this.txtRound020);
		this.GroupBox1.Controls.Add(this.Label23);
		this.GroupBox1.Controls.Add(this.txtRound019);
		this.GroupBox1.Controls.Add(this.txtRate01);
		this.GroupBox1.Controls.Add(this.txtRound018);
		this.GroupBox1.Controls.Add(this.txtRate02);
		this.GroupBox1.Controls.Add(this.txtRound017);
		this.GroupBox1.Controls.Add(this.txtRate03);
		this.GroupBox1.Controls.Add(this.txtRound016);
		this.GroupBox1.Controls.Add(this.txtRate04);
		this.GroupBox1.Controls.Add(this.txtRound015);
		this.GroupBox1.Controls.Add(this.txtRate05);
		this.GroupBox1.Controls.Add(this.txtRound014);
		this.GroupBox1.Controls.Add(this.txtRate06);
		this.GroupBox1.Controls.Add(this.txtRound013);
		this.GroupBox1.Controls.Add(this.txtRate07);
		this.GroupBox1.Controls.Add(this.txtRound012);
		this.GroupBox1.Controls.Add(this.txtRate08);
		this.GroupBox1.Controls.Add(this.txtRound011);
		this.GroupBox1.Controls.Add(this.txtRate09);
		this.GroupBox1.Controls.Add(this.txtRound010);
		this.GroupBox1.Controls.Add(this.txtRate010);
		this.GroupBox1.Controls.Add(this.txtRound09);
		this.GroupBox1.Controls.Add(this.txtRate011);
		this.GroupBox1.Controls.Add(this.txtRound08);
		this.GroupBox1.Controls.Add(this.txtRate012);
		this.GroupBox1.Controls.Add(this.txtRound07);
		this.GroupBox1.Controls.Add(this.txtRate013);
		this.GroupBox1.Controls.Add(this.txtRound06);
		this.GroupBox1.Controls.Add(this.txtRate014);
		this.GroupBox1.Controls.Add(this.txtRound05);
		this.GroupBox1.Controls.Add(this.txtRate015);
		this.GroupBox1.Controls.Add(this.txtRound04);
		this.GroupBox1.Controls.Add(this.txtRate016);
		this.GroupBox1.Controls.Add(this.txtRound03);
		this.GroupBox1.Controls.Add(this.txtRate017);
		this.GroupBox1.Controls.Add(this.txtRound02);
		this.GroupBox1.Controls.Add(this.txtRate018);
		this.GroupBox1.Controls.Add(this.txtRound01);
		this.GroupBox1.Controls.Add(this.txtRate019);
		this.GroupBox1.Controls.Add(this.txtRate021);
		this.GroupBox1.Controls.Add(this.txtRate020);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(11, 209);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(68, 35);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 203;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox127 = this.txtRound021;
		location = new System.Drawing.Point(83, 595);
		textBox127.Location = location;
		System.Windows.Forms.TextBox textBox128 = this.txtRound021;
		margin = new System.Windows.Forms.Padding(4);
		textBox128.Margin = margin;
		this.txtRound021.MaxLength = 10;
		this.txtRound021.Name = "txtRound021";
		System.Windows.Forms.TextBox textBox129 = this.txtRound021;
		size = new System.Drawing.Size(61, 22);
		textBox129.Size = size;
		this.txtRound021.TabIndex = 202;
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label190 = this.Label21;
		location = new System.Drawing.Point(80, 7);
		label190.Location = location;
		System.Windows.Forms.Label label191 = this.Label21;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label191.Margin = margin;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label192 = this.Label21;
		size = new System.Drawing.Size(71, 16);
		label192.Size = size;
		this.Label21.TabIndex = 139;
		this.Label21.Text = "Rounded";
		System.Windows.Forms.TextBox textBox130 = this.txtRound020;
		location = new System.Drawing.Point(83, 567);
		textBox130.Location = location;
		System.Windows.Forms.TextBox textBox131 = this.txtRound020;
		margin = new System.Windows.Forms.Padding(4);
		textBox131.Margin = margin;
		this.txtRound020.MaxLength = 10;
		this.txtRound020.Name = "txtRound020";
		System.Windows.Forms.TextBox textBox132 = this.txtRound020;
		size = new System.Drawing.Size(61, 22);
		textBox132.Size = size;
		this.txtRound020.TabIndex = 201;
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label193 = this.Label23;
		location = new System.Drawing.Point(8, 7);
		label193.Location = location;
		System.Windows.Forms.Label label194 = this.Label23;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label194.Margin = margin;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label195 = this.Label23;
		size = new System.Drawing.Size(76, 16);
		label195.Size = size;
		this.Label23.TabIndex = 138;
		this.Label23.Text = "GST Rate";
		System.Windows.Forms.TextBox textBox133 = this.txtRound019;
		location = new System.Drawing.Point(83, 538);
		textBox133.Location = location;
		System.Windows.Forms.TextBox textBox134 = this.txtRound019;
		margin = new System.Windows.Forms.Padding(4);
		textBox134.Margin = margin;
		this.txtRound019.MaxLength = 10;
		this.txtRound019.Name = "txtRound019";
		System.Windows.Forms.TextBox textBox135 = this.txtRound019;
		size = new System.Drawing.Size(61, 22);
		textBox135.Size = size;
		this.txtRound019.TabIndex = 200;
		System.Windows.Forms.TextBox textBox136 = this.txtRate01;
		location = new System.Drawing.Point(11, 26);
		textBox136.Location = location;
		System.Windows.Forms.TextBox textBox137 = this.txtRate01;
		margin = new System.Windows.Forms.Padding(4);
		textBox137.Margin = margin;
		this.txtRate01.MaxLength = 10;
		this.txtRate01.Name = "txtRate01";
		System.Windows.Forms.TextBox textBox138 = this.txtRate01;
		size = new System.Drawing.Size(61, 22);
		textBox138.Size = size;
		this.txtRate01.TabIndex = 161;
		System.Windows.Forms.TextBox textBox139 = this.txtRound018;
		location = new System.Drawing.Point(83, 510);
		textBox139.Location = location;
		System.Windows.Forms.TextBox textBox140 = this.txtRound018;
		margin = new System.Windows.Forms.Padding(4);
		textBox140.Margin = margin;
		this.txtRound018.MaxLength = 10;
		this.txtRound018.Name = "txtRound018";
		System.Windows.Forms.TextBox textBox141 = this.txtRound018;
		size = new System.Drawing.Size(61, 22);
		textBox141.Size = size;
		this.txtRound018.TabIndex = 199;
		System.Windows.Forms.TextBox textBox142 = this.txtRate02;
		location = new System.Drawing.Point(11, 54);
		textBox142.Location = location;
		System.Windows.Forms.TextBox textBox143 = this.txtRate02;
		margin = new System.Windows.Forms.Padding(4);
		textBox143.Margin = margin;
		this.txtRate02.MaxLength = 10;
		this.txtRate02.Name = "txtRate02";
		System.Windows.Forms.TextBox textBox144 = this.txtRate02;
		size = new System.Drawing.Size(61, 22);
		textBox144.Size = size;
		this.txtRate02.TabIndex = 162;
		System.Windows.Forms.TextBox textBox145 = this.txtRound017;
		location = new System.Drawing.Point(83, 482);
		textBox145.Location = location;
		System.Windows.Forms.TextBox textBox146 = this.txtRound017;
		margin = new System.Windows.Forms.Padding(4);
		textBox146.Margin = margin;
		this.txtRound017.MaxLength = 10;
		this.txtRound017.Name = "txtRound017";
		System.Windows.Forms.TextBox textBox147 = this.txtRound017;
		size = new System.Drawing.Size(61, 22);
		textBox147.Size = size;
		this.txtRound017.TabIndex = 198;
		System.Windows.Forms.TextBox textBox148 = this.txtRate03;
		location = new System.Drawing.Point(11, 82);
		textBox148.Location = location;
		System.Windows.Forms.TextBox textBox149 = this.txtRate03;
		margin = new System.Windows.Forms.Padding(4);
		textBox149.Margin = margin;
		this.txtRate03.MaxLength = 10;
		this.txtRate03.Name = "txtRate03";
		System.Windows.Forms.TextBox textBox150 = this.txtRate03;
		size = new System.Drawing.Size(61, 22);
		textBox150.Size = size;
		this.txtRate03.TabIndex = 163;
		System.Windows.Forms.TextBox textBox151 = this.txtRound016;
		location = new System.Drawing.Point(83, 453);
		textBox151.Location = location;
		System.Windows.Forms.TextBox textBox152 = this.txtRound016;
		margin = new System.Windows.Forms.Padding(4);
		textBox152.Margin = margin;
		this.txtRound016.MaxLength = 10;
		this.txtRound016.Name = "txtRound016";
		System.Windows.Forms.TextBox textBox153 = this.txtRound016;
		size = new System.Drawing.Size(61, 22);
		textBox153.Size = size;
		this.txtRound016.TabIndex = 197;
		System.Windows.Forms.TextBox textBox154 = this.txtRate04;
		location = new System.Drawing.Point(11, 111);
		textBox154.Location = location;
		System.Windows.Forms.TextBox textBox155 = this.txtRate04;
		margin = new System.Windows.Forms.Padding(4);
		textBox155.Margin = margin;
		this.txtRate04.MaxLength = 10;
		this.txtRate04.Name = "txtRate04";
		System.Windows.Forms.TextBox textBox156 = this.txtRate04;
		size = new System.Drawing.Size(61, 22);
		textBox156.Size = size;
		this.txtRate04.TabIndex = 164;
		System.Windows.Forms.TextBox textBox157 = this.txtRound015;
		location = new System.Drawing.Point(83, 425);
		textBox157.Location = location;
		System.Windows.Forms.TextBox textBox158 = this.txtRound015;
		margin = new System.Windows.Forms.Padding(4);
		textBox158.Margin = margin;
		this.txtRound015.MaxLength = 10;
		this.txtRound015.Name = "txtRound015";
		System.Windows.Forms.TextBox textBox159 = this.txtRound015;
		size = new System.Drawing.Size(61, 22);
		textBox159.Size = size;
		this.txtRound015.TabIndex = 196;
		System.Windows.Forms.TextBox textBox160 = this.txtRate05;
		location = new System.Drawing.Point(11, 139);
		textBox160.Location = location;
		System.Windows.Forms.TextBox textBox161 = this.txtRate05;
		margin = new System.Windows.Forms.Padding(4);
		textBox161.Margin = margin;
		this.txtRate05.MaxLength = 10;
		this.txtRate05.Name = "txtRate05";
		System.Windows.Forms.TextBox textBox162 = this.txtRate05;
		size = new System.Drawing.Size(61, 22);
		textBox162.Size = size;
		this.txtRate05.TabIndex = 165;
		System.Windows.Forms.TextBox textBox163 = this.txtRound014;
		location = new System.Drawing.Point(83, 396);
		textBox163.Location = location;
		System.Windows.Forms.TextBox textBox164 = this.txtRound014;
		margin = new System.Windows.Forms.Padding(4);
		textBox164.Margin = margin;
		this.txtRound014.MaxLength = 10;
		this.txtRound014.Name = "txtRound014";
		System.Windows.Forms.TextBox textBox165 = this.txtRound014;
		size = new System.Drawing.Size(61, 22);
		textBox165.Size = size;
		this.txtRound014.TabIndex = 195;
		System.Windows.Forms.TextBox textBox166 = this.txtRate06;
		location = new System.Drawing.Point(11, 169);
		textBox166.Location = location;
		System.Windows.Forms.TextBox textBox167 = this.txtRate06;
		margin = new System.Windows.Forms.Padding(4);
		textBox167.Margin = margin;
		this.txtRate06.MaxLength = 10;
		this.txtRate06.Name = "txtRate06";
		System.Windows.Forms.TextBox textBox168 = this.txtRate06;
		size = new System.Drawing.Size(61, 22);
		textBox168.Size = size;
		this.txtRate06.TabIndex = 166;
		System.Windows.Forms.TextBox textBox169 = this.txtRound013;
		location = new System.Drawing.Point(83, 366);
		textBox169.Location = location;
		System.Windows.Forms.TextBox textBox170 = this.txtRound013;
		margin = new System.Windows.Forms.Padding(4);
		textBox170.Margin = margin;
		this.txtRound013.MaxLength = 10;
		this.txtRound013.Name = "txtRound013";
		System.Windows.Forms.TextBox textBox171 = this.txtRound013;
		size = new System.Drawing.Size(61, 22);
		textBox171.Size = size;
		this.txtRound013.TabIndex = 194;
		System.Windows.Forms.TextBox textBox172 = this.txtRate07;
		location = new System.Drawing.Point(11, 197);
		textBox172.Location = location;
		System.Windows.Forms.TextBox textBox173 = this.txtRate07;
		margin = new System.Windows.Forms.Padding(4);
		textBox173.Margin = margin;
		this.txtRate07.MaxLength = 10;
		this.txtRate07.Name = "txtRate07";
		System.Windows.Forms.TextBox textBox174 = this.txtRate07;
		size = new System.Drawing.Size(61, 22);
		textBox174.Size = size;
		this.txtRate07.TabIndex = 167;
		System.Windows.Forms.TextBox textBox175 = this.txtRound012;
		location = new System.Drawing.Point(83, 336);
		textBox175.Location = location;
		System.Windows.Forms.TextBox textBox176 = this.txtRound012;
		margin = new System.Windows.Forms.Padding(4);
		textBox176.Margin = margin;
		this.txtRound012.MaxLength = 10;
		this.txtRound012.Name = "txtRound012";
		System.Windows.Forms.TextBox textBox177 = this.txtRound012;
		size = new System.Drawing.Size(61, 22);
		textBox177.Size = size;
		this.txtRound012.TabIndex = 193;
		System.Windows.Forms.TextBox textBox178 = this.txtRate08;
		location = new System.Drawing.Point(11, 225);
		textBox178.Location = location;
		System.Windows.Forms.TextBox textBox179 = this.txtRate08;
		margin = new System.Windows.Forms.Padding(4);
		textBox179.Margin = margin;
		this.txtRate08.MaxLength = 10;
		this.txtRate08.Name = "txtRate08";
		System.Windows.Forms.TextBox textBox180 = this.txtRate08;
		size = new System.Drawing.Size(61, 22);
		textBox180.Size = size;
		this.txtRate08.TabIndex = 168;
		System.Windows.Forms.TextBox textBox181 = this.txtRound011;
		location = new System.Drawing.Point(83, 308);
		textBox181.Location = location;
		System.Windows.Forms.TextBox textBox182 = this.txtRound011;
		margin = new System.Windows.Forms.Padding(4);
		textBox182.Margin = margin;
		this.txtRound011.MaxLength = 10;
		this.txtRound011.Name = "txtRound011";
		System.Windows.Forms.TextBox textBox183 = this.txtRound011;
		size = new System.Drawing.Size(61, 22);
		textBox183.Size = size;
		this.txtRound011.TabIndex = 192;
		System.Windows.Forms.TextBox textBox184 = this.txtRate09;
		location = new System.Drawing.Point(11, 254);
		textBox184.Location = location;
		System.Windows.Forms.TextBox textBox185 = this.txtRate09;
		margin = new System.Windows.Forms.Padding(4);
		textBox185.Margin = margin;
		this.txtRate09.MaxLength = 10;
		this.txtRate09.Name = "txtRate09";
		System.Windows.Forms.TextBox textBox186 = this.txtRate09;
		size = new System.Drawing.Size(61, 22);
		textBox186.Size = size;
		this.txtRate09.TabIndex = 169;
		System.Windows.Forms.TextBox textBox187 = this.txtRound010;
		location = new System.Drawing.Point(83, 280);
		textBox187.Location = location;
		System.Windows.Forms.TextBox textBox188 = this.txtRound010;
		margin = new System.Windows.Forms.Padding(4);
		textBox188.Margin = margin;
		this.txtRound010.MaxLength = 10;
		this.txtRound010.Name = "txtRound010";
		System.Windows.Forms.TextBox textBox189 = this.txtRound010;
		size = new System.Drawing.Size(61, 22);
		textBox189.Size = size;
		this.txtRound010.TabIndex = 191;
		System.Windows.Forms.TextBox textBox190 = this.txtRate010;
		location = new System.Drawing.Point(11, 282);
		textBox190.Location = location;
		System.Windows.Forms.TextBox textBox191 = this.txtRate010;
		margin = new System.Windows.Forms.Padding(4);
		textBox191.Margin = margin;
		this.txtRate010.MaxLength = 10;
		this.txtRate010.Name = "txtRate010";
		System.Windows.Forms.TextBox textBox192 = this.txtRate010;
		size = new System.Drawing.Size(61, 22);
		textBox192.Size = size;
		this.txtRate010.TabIndex = 170;
		System.Windows.Forms.TextBox textBox193 = this.txtRound09;
		location = new System.Drawing.Point(83, 252);
		textBox193.Location = location;
		System.Windows.Forms.TextBox textBox194 = this.txtRound09;
		margin = new System.Windows.Forms.Padding(4);
		textBox194.Margin = margin;
		this.txtRound09.MaxLength = 10;
		this.txtRound09.Name = "txtRound09";
		System.Windows.Forms.TextBox textBox195 = this.txtRound09;
		size = new System.Drawing.Size(61, 22);
		textBox195.Size = size;
		this.txtRound09.TabIndex = 190;
		System.Windows.Forms.TextBox textBox196 = this.txtRate011;
		location = new System.Drawing.Point(11, 310);
		textBox196.Location = location;
		System.Windows.Forms.TextBox textBox197 = this.txtRate011;
		margin = new System.Windows.Forms.Padding(4);
		textBox197.Margin = margin;
		this.txtRate011.MaxLength = 10;
		this.txtRate011.Name = "txtRate011";
		System.Windows.Forms.TextBox textBox198 = this.txtRate011;
		size = new System.Drawing.Size(61, 22);
		textBox198.Size = size;
		this.txtRate011.TabIndex = 171;
		System.Windows.Forms.TextBox textBox199 = this.txtRound08;
		location = new System.Drawing.Point(83, 223);
		textBox199.Location = location;
		System.Windows.Forms.TextBox textBox200 = this.txtRound08;
		margin = new System.Windows.Forms.Padding(4);
		textBox200.Margin = margin;
		this.txtRound08.MaxLength = 10;
		this.txtRound08.Name = "txtRound08";
		System.Windows.Forms.TextBox textBox201 = this.txtRound08;
		size = new System.Drawing.Size(61, 22);
		textBox201.Size = size;
		this.txtRound08.TabIndex = 189;
		System.Windows.Forms.TextBox textBox202 = this.txtRate012;
		location = new System.Drawing.Point(11, 338);
		textBox202.Location = location;
		System.Windows.Forms.TextBox textBox203 = this.txtRate012;
		margin = new System.Windows.Forms.Padding(4);
		textBox203.Margin = margin;
		this.txtRate012.MaxLength = 10;
		this.txtRate012.Name = "txtRate012";
		System.Windows.Forms.TextBox textBox204 = this.txtRate012;
		size = new System.Drawing.Size(61, 22);
		textBox204.Size = size;
		this.txtRate012.TabIndex = 172;
		System.Windows.Forms.TextBox textBox205 = this.txtRound07;
		location = new System.Drawing.Point(83, 195);
		textBox205.Location = location;
		System.Windows.Forms.TextBox textBox206 = this.txtRound07;
		margin = new System.Windows.Forms.Padding(4);
		textBox206.Margin = margin;
		this.txtRound07.MaxLength = 10;
		this.txtRound07.Name = "txtRound07";
		System.Windows.Forms.TextBox textBox207 = this.txtRound07;
		size = new System.Drawing.Size(61, 22);
		textBox207.Size = size;
		this.txtRound07.TabIndex = 188;
		System.Windows.Forms.TextBox textBox208 = this.txtRate013;
		location = new System.Drawing.Point(11, 368);
		textBox208.Location = location;
		System.Windows.Forms.TextBox textBox209 = this.txtRate013;
		margin = new System.Windows.Forms.Padding(4);
		textBox209.Margin = margin;
		this.txtRate013.MaxLength = 10;
		this.txtRate013.Name = "txtRate013";
		System.Windows.Forms.TextBox textBox210 = this.txtRate013;
		size = new System.Drawing.Size(61, 22);
		textBox210.Size = size;
		this.txtRate013.TabIndex = 173;
		System.Windows.Forms.TextBox textBox211 = this.txtRound06;
		location = new System.Drawing.Point(83, 167);
		textBox211.Location = location;
		System.Windows.Forms.TextBox textBox212 = this.txtRound06;
		margin = new System.Windows.Forms.Padding(4);
		textBox212.Margin = margin;
		this.txtRound06.MaxLength = 10;
		this.txtRound06.Name = "txtRound06";
		System.Windows.Forms.TextBox textBox213 = this.txtRound06;
		size = new System.Drawing.Size(61, 22);
		textBox213.Size = size;
		this.txtRound06.TabIndex = 187;
		System.Windows.Forms.TextBox textBox214 = this.txtRate014;
		location = new System.Drawing.Point(11, 398);
		textBox214.Location = location;
		System.Windows.Forms.TextBox textBox215 = this.txtRate014;
		margin = new System.Windows.Forms.Padding(4);
		textBox215.Margin = margin;
		this.txtRate014.MaxLength = 10;
		this.txtRate014.Name = "txtRate014";
		System.Windows.Forms.TextBox textBox216 = this.txtRate014;
		size = new System.Drawing.Size(61, 22);
		textBox216.Size = size;
		this.txtRate014.TabIndex = 174;
		System.Windows.Forms.TextBox textBox217 = this.txtRound05;
		location = new System.Drawing.Point(83, 137);
		textBox217.Location = location;
		System.Windows.Forms.TextBox textBox218 = this.txtRound05;
		margin = new System.Windows.Forms.Padding(4);
		textBox218.Margin = margin;
		this.txtRound05.MaxLength = 10;
		this.txtRound05.Name = "txtRound05";
		System.Windows.Forms.TextBox textBox219 = this.txtRound05;
		size = new System.Drawing.Size(61, 22);
		textBox219.Size = size;
		this.txtRound05.TabIndex = 186;
		System.Windows.Forms.TextBox textBox220 = this.txtRate015;
		location = new System.Drawing.Point(11, 427);
		textBox220.Location = location;
		System.Windows.Forms.TextBox textBox221 = this.txtRate015;
		margin = new System.Windows.Forms.Padding(4);
		textBox221.Margin = margin;
		this.txtRate015.MaxLength = 10;
		this.txtRate015.Name = "txtRate015";
		System.Windows.Forms.TextBox textBox222 = this.txtRate015;
		size = new System.Drawing.Size(61, 22);
		textBox222.Size = size;
		this.txtRate015.TabIndex = 175;
		System.Windows.Forms.TextBox textBox223 = this.txtRound04;
		location = new System.Drawing.Point(83, 109);
		textBox223.Location = location;
		System.Windows.Forms.TextBox textBox224 = this.txtRound04;
		margin = new System.Windows.Forms.Padding(4);
		textBox224.Margin = margin;
		this.txtRound04.MaxLength = 10;
		this.txtRound04.Name = "txtRound04";
		System.Windows.Forms.TextBox textBox225 = this.txtRound04;
		size = new System.Drawing.Size(61, 22);
		textBox225.Size = size;
		this.txtRound04.TabIndex = 185;
		System.Windows.Forms.TextBox textBox226 = this.txtRate016;
		location = new System.Drawing.Point(11, 455);
		textBox226.Location = location;
		System.Windows.Forms.TextBox textBox227 = this.txtRate016;
		margin = new System.Windows.Forms.Padding(4);
		textBox227.Margin = margin;
		this.txtRate016.MaxLength = 10;
		this.txtRate016.Name = "txtRate016";
		System.Windows.Forms.TextBox textBox228 = this.txtRate016;
		size = new System.Drawing.Size(61, 22);
		textBox228.Size = size;
		this.txtRate016.TabIndex = 176;
		System.Windows.Forms.TextBox textBox229 = this.txtRound03;
		location = new System.Drawing.Point(83, 80);
		textBox229.Location = location;
		System.Windows.Forms.TextBox textBox230 = this.txtRound03;
		margin = new System.Windows.Forms.Padding(4);
		textBox230.Margin = margin;
		this.txtRound03.MaxLength = 10;
		this.txtRound03.Name = "txtRound03";
		System.Windows.Forms.TextBox textBox231 = this.txtRound03;
		size = new System.Drawing.Size(61, 22);
		textBox231.Size = size;
		this.txtRound03.TabIndex = 184;
		System.Windows.Forms.TextBox textBox232 = this.txtRate017;
		location = new System.Drawing.Point(11, 484);
		textBox232.Location = location;
		System.Windows.Forms.TextBox textBox233 = this.txtRate017;
		margin = new System.Windows.Forms.Padding(4);
		textBox233.Margin = margin;
		this.txtRate017.MaxLength = 10;
		this.txtRate017.Name = "txtRate017";
		System.Windows.Forms.TextBox textBox234 = this.txtRate017;
		size = new System.Drawing.Size(61, 22);
		textBox234.Size = size;
		this.txtRate017.TabIndex = 177;
		System.Windows.Forms.TextBox textBox235 = this.txtRound02;
		location = new System.Drawing.Point(83, 52);
		textBox235.Location = location;
		System.Windows.Forms.TextBox textBox236 = this.txtRound02;
		margin = new System.Windows.Forms.Padding(4);
		textBox236.Margin = margin;
		this.txtRound02.MaxLength = 10;
		this.txtRound02.Name = "txtRound02";
		System.Windows.Forms.TextBox textBox237 = this.txtRound02;
		size = new System.Drawing.Size(61, 22);
		textBox237.Size = size;
		this.txtRound02.TabIndex = 183;
		System.Windows.Forms.TextBox textBox238 = this.txtRate018;
		location = new System.Drawing.Point(11, 512);
		textBox238.Location = location;
		System.Windows.Forms.TextBox textBox239 = this.txtRate018;
		margin = new System.Windows.Forms.Padding(4);
		textBox239.Margin = margin;
		this.txtRate018.MaxLength = 10;
		this.txtRate018.Name = "txtRate018";
		System.Windows.Forms.TextBox textBox240 = this.txtRate018;
		size = new System.Drawing.Size(61, 22);
		textBox240.Size = size;
		this.txtRate018.TabIndex = 178;
		System.Windows.Forms.TextBox textBox241 = this.txtRound01;
		location = new System.Drawing.Point(83, 24);
		textBox241.Location = location;
		System.Windows.Forms.TextBox textBox242 = this.txtRound01;
		margin = new System.Windows.Forms.Padding(4);
		textBox242.Margin = margin;
		this.txtRound01.MaxLength = 10;
		this.txtRound01.Name = "txtRound01";
		System.Windows.Forms.TextBox textBox243 = this.txtRound01;
		size = new System.Drawing.Size(61, 22);
		textBox243.Size = size;
		this.txtRound01.TabIndex = 182;
		System.Windows.Forms.TextBox textBox244 = this.txtRate019;
		location = new System.Drawing.Point(11, 540);
		textBox244.Location = location;
		System.Windows.Forms.TextBox textBox245 = this.txtRate019;
		margin = new System.Windows.Forms.Padding(4);
		textBox245.Margin = margin;
		this.txtRate019.MaxLength = 10;
		this.txtRate019.Name = "txtRate019";
		System.Windows.Forms.TextBox textBox246 = this.txtRate019;
		size = new System.Drawing.Size(61, 22);
		textBox246.Size = size;
		this.txtRate019.TabIndex = 179;
		System.Windows.Forms.TextBox textBox247 = this.txtRate021;
		location = new System.Drawing.Point(11, 597);
		textBox247.Location = location;
		System.Windows.Forms.TextBox textBox248 = this.txtRate021;
		margin = new System.Windows.Forms.Padding(4);
		textBox248.Margin = margin;
		this.txtRate021.MaxLength = 10;
		this.txtRate021.Name = "txtRate021";
		System.Windows.Forms.TextBox textBox249 = this.txtRate021;
		size = new System.Drawing.Size(61, 22);
		textBox249.Size = size;
		this.txtRate021.TabIndex = 181;
		System.Windows.Forms.TextBox textBox250 = this.txtRate020;
		location = new System.Drawing.Point(11, 569);
		textBox250.Location = location;
		System.Windows.Forms.TextBox textBox251 = this.txtRate020;
		margin = new System.Windows.Forms.Padding(4);
		textBox251.Margin = margin;
		this.txtRate020.MaxLength = 10;
		this.txtRate020.Name = "txtRate020";
		System.Windows.Forms.TextBox textBox252 = this.txtRate020;
		size = new System.Drawing.Size(61, 22);
		textBox252.Size = size;
		this.txtRate020.TabIndex = 180;
		this.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView4 = this.DataGridView2;
		location = new System.Drawing.Point(87, 412);
		dataGridView4.Location = location;
		System.Windows.Forms.DataGridView dataGridView5 = this.DataGridView2;
		margin = new System.Windows.Forms.Padding(4);
		dataGridView5.Margin = margin;
		this.DataGridView2.Name = "DataGridView2";
		System.Windows.Forms.DataGridView dataGridView6 = this.DataGridView2;
		size = new System.Drawing.Size(13, 12);
		dataGridView6.Size = size;
		this.DataGridView2.TabIndex = 129;
		this.grpGSTRate.Controls.Add(this.txtRound21);
		this.grpGSTRate.Controls.Add(this.Label15);
		this.grpGSTRate.Controls.Add(this.txtRound20);
		this.grpGSTRate.Controls.Add(this.Label13);
		this.grpGSTRate.Controls.Add(this.txtRound19);
		this.grpGSTRate.Controls.Add(this.txtRate1);
		this.grpGSTRate.Controls.Add(this.txtRound18);
		this.grpGSTRate.Controls.Add(this.txtRate2);
		this.grpGSTRate.Controls.Add(this.txtRound17);
		this.grpGSTRate.Controls.Add(this.txtRate3);
		this.grpGSTRate.Controls.Add(this.txtRound16);
		this.grpGSTRate.Controls.Add(this.txtRate4);
		this.grpGSTRate.Controls.Add(this.txtRound15);
		this.grpGSTRate.Controls.Add(this.txtRate5);
		this.grpGSTRate.Controls.Add(this.txtRound14);
		this.grpGSTRate.Controls.Add(this.txtRate6);
		this.grpGSTRate.Controls.Add(this.txtRound13);
		this.grpGSTRate.Controls.Add(this.txtRate7);
		this.grpGSTRate.Controls.Add(this.txtRound12);
		this.grpGSTRate.Controls.Add(this.txtRate8);
		this.grpGSTRate.Controls.Add(this.txtRound11);
		this.grpGSTRate.Controls.Add(this.txtRate9);
		this.grpGSTRate.Controls.Add(this.txtRound10);
		this.grpGSTRate.Controls.Add(this.txtRate10);
		this.grpGSTRate.Controls.Add(this.txtRound9);
		this.grpGSTRate.Controls.Add(this.txtRate11);
		this.grpGSTRate.Controls.Add(this.txtRound8);
		this.grpGSTRate.Controls.Add(this.txtRate12);
		this.grpGSTRate.Controls.Add(this.txtRound7);
		this.grpGSTRate.Controls.Add(this.txtRate13);
		this.grpGSTRate.Controls.Add(this.txtRound6);
		this.grpGSTRate.Controls.Add(this.txtRate14);
		this.grpGSTRate.Controls.Add(this.txtRound5);
		this.grpGSTRate.Controls.Add(this.txtRate15);
		this.grpGSTRate.Controls.Add(this.txtRound4);
		this.grpGSTRate.Controls.Add(this.txtRate16);
		this.grpGSTRate.Controls.Add(this.txtRound3);
		this.grpGSTRate.Controls.Add(this.txtRate17);
		this.grpGSTRate.Controls.Add(this.txtRound2);
		this.grpGSTRate.Controls.Add(this.txtRate18);
		this.grpGSTRate.Controls.Add(this.txtRound1);
		this.grpGSTRate.Controls.Add(this.txtRate19);
		this.grpGSTRate.Controls.Add(this.txtRate21);
		this.grpGSTRate.Controls.Add(this.txtRate20);
		System.Windows.Forms.GroupBox groupBox7 = this.grpGSTRate;
		location = new System.Drawing.Point(43, 17);
		groupBox7.Location = location;
		this.grpGSTRate.Name = "grpGSTRate";
		System.Windows.Forms.GroupBox groupBox8 = this.grpGSTRate;
		size = new System.Drawing.Size(49, 17);
		groupBox8.Size = size;
		this.grpGSTRate.TabIndex = 137;
		this.grpGSTRate.TabStop = false;
		System.Windows.Forms.TextBox textBox253 = this.txtRound21;
		location = new System.Drawing.Point(83, 595);
		textBox253.Location = location;
		System.Windows.Forms.TextBox textBox254 = this.txtRound21;
		margin = new System.Windows.Forms.Padding(4);
		textBox254.Margin = margin;
		this.txtRound21.MaxLength = 10;
		this.txtRound21.Name = "txtRound21";
		System.Windows.Forms.TextBox textBox255 = this.txtRound21;
		size = new System.Drawing.Size(61, 22);
		textBox255.Size = size;
		this.txtRound21.TabIndex = 202;
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label196 = this.Label15;
		location = new System.Drawing.Point(80, 7);
		label196.Location = location;
		System.Windows.Forms.Label label197 = this.Label15;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label197.Margin = margin;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label198 = this.Label15;
		size = new System.Drawing.Size(71, 16);
		label198.Size = size;
		this.Label15.TabIndex = 139;
		this.Label15.Text = "Rounded";
		System.Windows.Forms.TextBox textBox256 = this.txtRound20;
		location = new System.Drawing.Point(83, 567);
		textBox256.Location = location;
		System.Windows.Forms.TextBox textBox257 = this.txtRound20;
		margin = new System.Windows.Forms.Padding(4);
		textBox257.Margin = margin;
		this.txtRound20.MaxLength = 10;
		this.txtRound20.Name = "txtRound20";
		System.Windows.Forms.TextBox textBox258 = this.txtRound20;
		size = new System.Drawing.Size(61, 22);
		textBox258.Size = size;
		this.txtRound20.TabIndex = 201;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label199 = this.Label13;
		location = new System.Drawing.Point(8, 7);
		label199.Location = location;
		System.Windows.Forms.Label label200 = this.Label13;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label200.Margin = margin;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label201 = this.Label13;
		size = new System.Drawing.Size(76, 16);
		label201.Size = size;
		this.Label13.TabIndex = 138;
		this.Label13.Text = "GST Rate";
		System.Windows.Forms.TextBox textBox259 = this.txtRound19;
		location = new System.Drawing.Point(83, 538);
		textBox259.Location = location;
		System.Windows.Forms.TextBox textBox260 = this.txtRound19;
		margin = new System.Windows.Forms.Padding(4);
		textBox260.Margin = margin;
		this.txtRound19.MaxLength = 10;
		this.txtRound19.Name = "txtRound19";
		System.Windows.Forms.TextBox textBox261 = this.txtRound19;
		size = new System.Drawing.Size(61, 22);
		textBox261.Size = size;
		this.txtRound19.TabIndex = 200;
		System.Windows.Forms.TextBox textBox262 = this.txtRate1;
		location = new System.Drawing.Point(11, 26);
		textBox262.Location = location;
		System.Windows.Forms.TextBox textBox263 = this.txtRate1;
		margin = new System.Windows.Forms.Padding(4);
		textBox263.Margin = margin;
		this.txtRate1.MaxLength = 10;
		this.txtRate1.Name = "txtRate1";
		System.Windows.Forms.TextBox textBox264 = this.txtRate1;
		size = new System.Drawing.Size(61, 22);
		textBox264.Size = size;
		this.txtRate1.TabIndex = 161;
		System.Windows.Forms.TextBox textBox265 = this.txtRound18;
		location = new System.Drawing.Point(83, 510);
		textBox265.Location = location;
		System.Windows.Forms.TextBox textBox266 = this.txtRound18;
		margin = new System.Windows.Forms.Padding(4);
		textBox266.Margin = margin;
		this.txtRound18.MaxLength = 10;
		this.txtRound18.Name = "txtRound18";
		System.Windows.Forms.TextBox textBox267 = this.txtRound18;
		size = new System.Drawing.Size(61, 22);
		textBox267.Size = size;
		this.txtRound18.TabIndex = 199;
		System.Windows.Forms.TextBox textBox268 = this.txtRate2;
		location = new System.Drawing.Point(11, 54);
		textBox268.Location = location;
		System.Windows.Forms.TextBox textBox269 = this.txtRate2;
		margin = new System.Windows.Forms.Padding(4);
		textBox269.Margin = margin;
		this.txtRate2.MaxLength = 10;
		this.txtRate2.Name = "txtRate2";
		System.Windows.Forms.TextBox textBox270 = this.txtRate2;
		size = new System.Drawing.Size(61, 22);
		textBox270.Size = size;
		this.txtRate2.TabIndex = 162;
		System.Windows.Forms.TextBox textBox271 = this.txtRound17;
		location = new System.Drawing.Point(83, 482);
		textBox271.Location = location;
		System.Windows.Forms.TextBox textBox272 = this.txtRound17;
		margin = new System.Windows.Forms.Padding(4);
		textBox272.Margin = margin;
		this.txtRound17.MaxLength = 10;
		this.txtRound17.Name = "txtRound17";
		System.Windows.Forms.TextBox textBox273 = this.txtRound17;
		size = new System.Drawing.Size(61, 22);
		textBox273.Size = size;
		this.txtRound17.TabIndex = 198;
		System.Windows.Forms.TextBox textBox274 = this.txtRate3;
		location = new System.Drawing.Point(11, 82);
		textBox274.Location = location;
		System.Windows.Forms.TextBox textBox275 = this.txtRate3;
		margin = new System.Windows.Forms.Padding(4);
		textBox275.Margin = margin;
		this.txtRate3.MaxLength = 10;
		this.txtRate3.Name = "txtRate3";
		System.Windows.Forms.TextBox textBox276 = this.txtRate3;
		size = new System.Drawing.Size(61, 22);
		textBox276.Size = size;
		this.txtRate3.TabIndex = 163;
		System.Windows.Forms.TextBox textBox277 = this.txtRound16;
		location = new System.Drawing.Point(83, 453);
		textBox277.Location = location;
		System.Windows.Forms.TextBox textBox278 = this.txtRound16;
		margin = new System.Windows.Forms.Padding(4);
		textBox278.Margin = margin;
		this.txtRound16.MaxLength = 10;
		this.txtRound16.Name = "txtRound16";
		System.Windows.Forms.TextBox textBox279 = this.txtRound16;
		size = new System.Drawing.Size(61, 22);
		textBox279.Size = size;
		this.txtRound16.TabIndex = 197;
		System.Windows.Forms.TextBox textBox280 = this.txtRate4;
		location = new System.Drawing.Point(11, 111);
		textBox280.Location = location;
		System.Windows.Forms.TextBox textBox281 = this.txtRate4;
		margin = new System.Windows.Forms.Padding(4);
		textBox281.Margin = margin;
		this.txtRate4.MaxLength = 10;
		this.txtRate4.Name = "txtRate4";
		System.Windows.Forms.TextBox textBox282 = this.txtRate4;
		size = new System.Drawing.Size(61, 22);
		textBox282.Size = size;
		this.txtRate4.TabIndex = 164;
		System.Windows.Forms.TextBox textBox283 = this.txtRound15;
		location = new System.Drawing.Point(83, 425);
		textBox283.Location = location;
		System.Windows.Forms.TextBox textBox284 = this.txtRound15;
		margin = new System.Windows.Forms.Padding(4);
		textBox284.Margin = margin;
		this.txtRound15.MaxLength = 10;
		this.txtRound15.Name = "txtRound15";
		System.Windows.Forms.TextBox textBox285 = this.txtRound15;
		size = new System.Drawing.Size(61, 22);
		textBox285.Size = size;
		this.txtRound15.TabIndex = 196;
		System.Windows.Forms.TextBox textBox286 = this.txtRate5;
		location = new System.Drawing.Point(11, 139);
		textBox286.Location = location;
		System.Windows.Forms.TextBox textBox287 = this.txtRate5;
		margin = new System.Windows.Forms.Padding(4);
		textBox287.Margin = margin;
		this.txtRate5.MaxLength = 10;
		this.txtRate5.Name = "txtRate5";
		System.Windows.Forms.TextBox textBox288 = this.txtRate5;
		size = new System.Drawing.Size(61, 22);
		textBox288.Size = size;
		this.txtRate5.TabIndex = 165;
		System.Windows.Forms.TextBox textBox289 = this.txtRound14;
		location = new System.Drawing.Point(83, 396);
		textBox289.Location = location;
		System.Windows.Forms.TextBox textBox290 = this.txtRound14;
		margin = new System.Windows.Forms.Padding(4);
		textBox290.Margin = margin;
		this.txtRound14.MaxLength = 10;
		this.txtRound14.Name = "txtRound14";
		System.Windows.Forms.TextBox textBox291 = this.txtRound14;
		size = new System.Drawing.Size(61, 22);
		textBox291.Size = size;
		this.txtRound14.TabIndex = 195;
		System.Windows.Forms.TextBox textBox292 = this.txtRate6;
		location = new System.Drawing.Point(11, 169);
		textBox292.Location = location;
		System.Windows.Forms.TextBox textBox293 = this.txtRate6;
		margin = new System.Windows.Forms.Padding(4);
		textBox293.Margin = margin;
		this.txtRate6.MaxLength = 10;
		this.txtRate6.Name = "txtRate6";
		System.Windows.Forms.TextBox textBox294 = this.txtRate6;
		size = new System.Drawing.Size(61, 22);
		textBox294.Size = size;
		this.txtRate6.TabIndex = 166;
		System.Windows.Forms.TextBox textBox295 = this.txtRound13;
		location = new System.Drawing.Point(83, 366);
		textBox295.Location = location;
		System.Windows.Forms.TextBox textBox296 = this.txtRound13;
		margin = new System.Windows.Forms.Padding(4);
		textBox296.Margin = margin;
		this.txtRound13.MaxLength = 10;
		this.txtRound13.Name = "txtRound13";
		System.Windows.Forms.TextBox textBox297 = this.txtRound13;
		size = new System.Drawing.Size(61, 22);
		textBox297.Size = size;
		this.txtRound13.TabIndex = 194;
		System.Windows.Forms.TextBox textBox298 = this.txtRate7;
		location = new System.Drawing.Point(11, 197);
		textBox298.Location = location;
		System.Windows.Forms.TextBox textBox299 = this.txtRate7;
		margin = new System.Windows.Forms.Padding(4);
		textBox299.Margin = margin;
		this.txtRate7.MaxLength = 10;
		this.txtRate7.Name = "txtRate7";
		System.Windows.Forms.TextBox textBox300 = this.txtRate7;
		size = new System.Drawing.Size(61, 22);
		textBox300.Size = size;
		this.txtRate7.TabIndex = 167;
		System.Windows.Forms.TextBox textBox301 = this.txtRound12;
		location = new System.Drawing.Point(83, 336);
		textBox301.Location = location;
		System.Windows.Forms.TextBox textBox302 = this.txtRound12;
		margin = new System.Windows.Forms.Padding(4);
		textBox302.Margin = margin;
		this.txtRound12.MaxLength = 10;
		this.txtRound12.Name = "txtRound12";
		System.Windows.Forms.TextBox textBox303 = this.txtRound12;
		size = new System.Drawing.Size(61, 22);
		textBox303.Size = size;
		this.txtRound12.TabIndex = 193;
		System.Windows.Forms.TextBox textBox304 = this.txtRate8;
		location = new System.Drawing.Point(11, 225);
		textBox304.Location = location;
		System.Windows.Forms.TextBox textBox305 = this.txtRate8;
		margin = new System.Windows.Forms.Padding(4);
		textBox305.Margin = margin;
		this.txtRate8.MaxLength = 10;
		this.txtRate8.Name = "txtRate8";
		System.Windows.Forms.TextBox textBox306 = this.txtRate8;
		size = new System.Drawing.Size(61, 22);
		textBox306.Size = size;
		this.txtRate8.TabIndex = 168;
		System.Windows.Forms.TextBox textBox307 = this.txtRound11;
		location = new System.Drawing.Point(83, 308);
		textBox307.Location = location;
		System.Windows.Forms.TextBox textBox308 = this.txtRound11;
		margin = new System.Windows.Forms.Padding(4);
		textBox308.Margin = margin;
		this.txtRound11.MaxLength = 10;
		this.txtRound11.Name = "txtRound11";
		System.Windows.Forms.TextBox textBox309 = this.txtRound11;
		size = new System.Drawing.Size(61, 22);
		textBox309.Size = size;
		this.txtRound11.TabIndex = 192;
		System.Windows.Forms.TextBox textBox310 = this.txtRate9;
		location = new System.Drawing.Point(11, 254);
		textBox310.Location = location;
		System.Windows.Forms.TextBox textBox311 = this.txtRate9;
		margin = new System.Windows.Forms.Padding(4);
		textBox311.Margin = margin;
		this.txtRate9.MaxLength = 10;
		this.txtRate9.Name = "txtRate9";
		System.Windows.Forms.TextBox textBox312 = this.txtRate9;
		size = new System.Drawing.Size(61, 22);
		textBox312.Size = size;
		this.txtRate9.TabIndex = 169;
		System.Windows.Forms.TextBox textBox313 = this.txtRound10;
		location = new System.Drawing.Point(83, 280);
		textBox313.Location = location;
		System.Windows.Forms.TextBox textBox314 = this.txtRound10;
		margin = new System.Windows.Forms.Padding(4);
		textBox314.Margin = margin;
		this.txtRound10.MaxLength = 10;
		this.txtRound10.Name = "txtRound10";
		System.Windows.Forms.TextBox textBox315 = this.txtRound10;
		size = new System.Drawing.Size(61, 22);
		textBox315.Size = size;
		this.txtRound10.TabIndex = 191;
		System.Windows.Forms.TextBox textBox316 = this.txtRate10;
		location = new System.Drawing.Point(11, 282);
		textBox316.Location = location;
		System.Windows.Forms.TextBox textBox317 = this.txtRate10;
		margin = new System.Windows.Forms.Padding(4);
		textBox317.Margin = margin;
		this.txtRate10.MaxLength = 10;
		this.txtRate10.Name = "txtRate10";
		System.Windows.Forms.TextBox textBox318 = this.txtRate10;
		size = new System.Drawing.Size(61, 22);
		textBox318.Size = size;
		this.txtRate10.TabIndex = 170;
		System.Windows.Forms.TextBox textBox319 = this.txtRound9;
		location = new System.Drawing.Point(83, 252);
		textBox319.Location = location;
		System.Windows.Forms.TextBox textBox320 = this.txtRound9;
		margin = new System.Windows.Forms.Padding(4);
		textBox320.Margin = margin;
		this.txtRound9.MaxLength = 10;
		this.txtRound9.Name = "txtRound9";
		System.Windows.Forms.TextBox textBox321 = this.txtRound9;
		size = new System.Drawing.Size(61, 22);
		textBox321.Size = size;
		this.txtRound9.TabIndex = 190;
		System.Windows.Forms.TextBox textBox322 = this.txtRate11;
		location = new System.Drawing.Point(11, 310);
		textBox322.Location = location;
		System.Windows.Forms.TextBox textBox323 = this.txtRate11;
		margin = new System.Windows.Forms.Padding(4);
		textBox323.Margin = margin;
		this.txtRate11.MaxLength = 10;
		this.txtRate11.Name = "txtRate11";
		System.Windows.Forms.TextBox textBox324 = this.txtRate11;
		size = new System.Drawing.Size(61, 22);
		textBox324.Size = size;
		this.txtRate11.TabIndex = 171;
		System.Windows.Forms.TextBox textBox325 = this.txtRound8;
		location = new System.Drawing.Point(83, 223);
		textBox325.Location = location;
		System.Windows.Forms.TextBox textBox326 = this.txtRound8;
		margin = new System.Windows.Forms.Padding(4);
		textBox326.Margin = margin;
		this.txtRound8.MaxLength = 10;
		this.txtRound8.Name = "txtRound8";
		System.Windows.Forms.TextBox textBox327 = this.txtRound8;
		size = new System.Drawing.Size(61, 22);
		textBox327.Size = size;
		this.txtRound8.TabIndex = 189;
		System.Windows.Forms.TextBox textBox328 = this.txtRate12;
		location = new System.Drawing.Point(11, 338);
		textBox328.Location = location;
		System.Windows.Forms.TextBox textBox329 = this.txtRate12;
		margin = new System.Windows.Forms.Padding(4);
		textBox329.Margin = margin;
		this.txtRate12.MaxLength = 10;
		this.txtRate12.Name = "txtRate12";
		System.Windows.Forms.TextBox textBox330 = this.txtRate12;
		size = new System.Drawing.Size(61, 22);
		textBox330.Size = size;
		this.txtRate12.TabIndex = 172;
		System.Windows.Forms.TextBox textBox331 = this.txtRound7;
		location = new System.Drawing.Point(83, 195);
		textBox331.Location = location;
		System.Windows.Forms.TextBox textBox332 = this.txtRound7;
		margin = new System.Windows.Forms.Padding(4);
		textBox332.Margin = margin;
		this.txtRound7.MaxLength = 10;
		this.txtRound7.Name = "txtRound7";
		System.Windows.Forms.TextBox textBox333 = this.txtRound7;
		size = new System.Drawing.Size(61, 22);
		textBox333.Size = size;
		this.txtRound7.TabIndex = 188;
		System.Windows.Forms.TextBox textBox334 = this.txtRate13;
		location = new System.Drawing.Point(11, 368);
		textBox334.Location = location;
		System.Windows.Forms.TextBox textBox335 = this.txtRate13;
		margin = new System.Windows.Forms.Padding(4);
		textBox335.Margin = margin;
		this.txtRate13.MaxLength = 10;
		this.txtRate13.Name = "txtRate13";
		System.Windows.Forms.TextBox textBox336 = this.txtRate13;
		size = new System.Drawing.Size(61, 22);
		textBox336.Size = size;
		this.txtRate13.TabIndex = 173;
		System.Windows.Forms.TextBox textBox337 = this.txtRound6;
		location = new System.Drawing.Point(83, 167);
		textBox337.Location = location;
		System.Windows.Forms.TextBox textBox338 = this.txtRound6;
		margin = new System.Windows.Forms.Padding(4);
		textBox338.Margin = margin;
		this.txtRound6.MaxLength = 10;
		this.txtRound6.Name = "txtRound6";
		System.Windows.Forms.TextBox textBox339 = this.txtRound6;
		size = new System.Drawing.Size(61, 22);
		textBox339.Size = size;
		this.txtRound6.TabIndex = 187;
		System.Windows.Forms.TextBox textBox340 = this.txtRate14;
		location = new System.Drawing.Point(11, 398);
		textBox340.Location = location;
		System.Windows.Forms.TextBox textBox341 = this.txtRate14;
		margin = new System.Windows.Forms.Padding(4);
		textBox341.Margin = margin;
		this.txtRate14.MaxLength = 10;
		this.txtRate14.Name = "txtRate14";
		System.Windows.Forms.TextBox textBox342 = this.txtRate14;
		size = new System.Drawing.Size(61, 22);
		textBox342.Size = size;
		this.txtRate14.TabIndex = 174;
		System.Windows.Forms.TextBox textBox343 = this.txtRound5;
		location = new System.Drawing.Point(83, 137);
		textBox343.Location = location;
		System.Windows.Forms.TextBox textBox344 = this.txtRound5;
		margin = new System.Windows.Forms.Padding(4);
		textBox344.Margin = margin;
		this.txtRound5.MaxLength = 10;
		this.txtRound5.Name = "txtRound5";
		System.Windows.Forms.TextBox textBox345 = this.txtRound5;
		size = new System.Drawing.Size(61, 22);
		textBox345.Size = size;
		this.txtRound5.TabIndex = 186;
		System.Windows.Forms.TextBox textBox346 = this.txtRate15;
		location = new System.Drawing.Point(11, 427);
		textBox346.Location = location;
		System.Windows.Forms.TextBox textBox347 = this.txtRate15;
		margin = new System.Windows.Forms.Padding(4);
		textBox347.Margin = margin;
		this.txtRate15.MaxLength = 10;
		this.txtRate15.Name = "txtRate15";
		System.Windows.Forms.TextBox textBox348 = this.txtRate15;
		size = new System.Drawing.Size(61, 22);
		textBox348.Size = size;
		this.txtRate15.TabIndex = 175;
		System.Windows.Forms.TextBox textBox349 = this.txtRound4;
		location = new System.Drawing.Point(83, 109);
		textBox349.Location = location;
		System.Windows.Forms.TextBox textBox350 = this.txtRound4;
		margin = new System.Windows.Forms.Padding(4);
		textBox350.Margin = margin;
		this.txtRound4.MaxLength = 10;
		this.txtRound4.Name = "txtRound4";
		System.Windows.Forms.TextBox textBox351 = this.txtRound4;
		size = new System.Drawing.Size(61, 22);
		textBox351.Size = size;
		this.txtRound4.TabIndex = 185;
		System.Windows.Forms.TextBox textBox352 = this.txtRate16;
		location = new System.Drawing.Point(11, 455);
		textBox352.Location = location;
		System.Windows.Forms.TextBox textBox353 = this.txtRate16;
		margin = new System.Windows.Forms.Padding(4);
		textBox353.Margin = margin;
		this.txtRate16.MaxLength = 10;
		this.txtRate16.Name = "txtRate16";
		System.Windows.Forms.TextBox textBox354 = this.txtRate16;
		size = new System.Drawing.Size(61, 22);
		textBox354.Size = size;
		this.txtRate16.TabIndex = 176;
		System.Windows.Forms.TextBox textBox355 = this.txtRound3;
		location = new System.Drawing.Point(83, 80);
		textBox355.Location = location;
		System.Windows.Forms.TextBox textBox356 = this.txtRound3;
		margin = new System.Windows.Forms.Padding(4);
		textBox356.Margin = margin;
		this.txtRound3.MaxLength = 10;
		this.txtRound3.Name = "txtRound3";
		System.Windows.Forms.TextBox textBox357 = this.txtRound3;
		size = new System.Drawing.Size(61, 22);
		textBox357.Size = size;
		this.txtRound3.TabIndex = 184;
		System.Windows.Forms.TextBox textBox358 = this.txtRate17;
		location = new System.Drawing.Point(11, 484);
		textBox358.Location = location;
		System.Windows.Forms.TextBox textBox359 = this.txtRate17;
		margin = new System.Windows.Forms.Padding(4);
		textBox359.Margin = margin;
		this.txtRate17.MaxLength = 10;
		this.txtRate17.Name = "txtRate17";
		System.Windows.Forms.TextBox textBox360 = this.txtRate17;
		size = new System.Drawing.Size(61, 22);
		textBox360.Size = size;
		this.txtRate17.TabIndex = 177;
		System.Windows.Forms.TextBox textBox361 = this.txtRound2;
		location = new System.Drawing.Point(83, 52);
		textBox361.Location = location;
		System.Windows.Forms.TextBox textBox362 = this.txtRound2;
		margin = new System.Windows.Forms.Padding(4);
		textBox362.Margin = margin;
		this.txtRound2.MaxLength = 10;
		this.txtRound2.Name = "txtRound2";
		System.Windows.Forms.TextBox textBox363 = this.txtRound2;
		size = new System.Drawing.Size(61, 22);
		textBox363.Size = size;
		this.txtRound2.TabIndex = 183;
		System.Windows.Forms.TextBox textBox364 = this.txtRate18;
		location = new System.Drawing.Point(11, 512);
		textBox364.Location = location;
		System.Windows.Forms.TextBox textBox365 = this.txtRate18;
		margin = new System.Windows.Forms.Padding(4);
		textBox365.Margin = margin;
		this.txtRate18.MaxLength = 10;
		this.txtRate18.Name = "txtRate18";
		System.Windows.Forms.TextBox textBox366 = this.txtRate18;
		size = new System.Drawing.Size(61, 22);
		textBox366.Size = size;
		this.txtRate18.TabIndex = 178;
		System.Windows.Forms.TextBox textBox367 = this.txtRound1;
		location = new System.Drawing.Point(83, 24);
		textBox367.Location = location;
		System.Windows.Forms.TextBox textBox368 = this.txtRound1;
		margin = new System.Windows.Forms.Padding(4);
		textBox368.Margin = margin;
		this.txtRound1.MaxLength = 10;
		this.txtRound1.Name = "txtRound1";
		System.Windows.Forms.TextBox textBox369 = this.txtRound1;
		size = new System.Drawing.Size(61, 22);
		textBox369.Size = size;
		this.txtRound1.TabIndex = 182;
		System.Windows.Forms.TextBox textBox370 = this.txtRate19;
		location = new System.Drawing.Point(11, 540);
		textBox370.Location = location;
		System.Windows.Forms.TextBox textBox371 = this.txtRate19;
		margin = new System.Windows.Forms.Padding(4);
		textBox371.Margin = margin;
		this.txtRate19.MaxLength = 10;
		this.txtRate19.Name = "txtRate19";
		System.Windows.Forms.TextBox textBox372 = this.txtRate19;
		size = new System.Drawing.Size(61, 22);
		textBox372.Size = size;
		this.txtRate19.TabIndex = 179;
		System.Windows.Forms.TextBox textBox373 = this.txtRate21;
		location = new System.Drawing.Point(11, 597);
		textBox373.Location = location;
		System.Windows.Forms.TextBox textBox374 = this.txtRate21;
		margin = new System.Windows.Forms.Padding(4);
		textBox374.Margin = margin;
		this.txtRate21.MaxLength = 10;
		this.txtRate21.Name = "txtRate21";
		System.Windows.Forms.TextBox textBox375 = this.txtRate21;
		size = new System.Drawing.Size(61, 22);
		textBox375.Size = size;
		this.txtRate21.TabIndex = 181;
		System.Windows.Forms.TextBox textBox376 = this.txtRate20;
		location = new System.Drawing.Point(11, 569);
		textBox376.Location = location;
		System.Windows.Forms.TextBox textBox377 = this.txtRate20;
		margin = new System.Windows.Forms.Padding(4);
		textBox377.Margin = margin;
		this.txtRate20.MaxLength = 10;
		this.txtRate20.Name = "txtRate20";
		System.Windows.Forms.TextBox textBox378 = this.txtRate20;
		size = new System.Drawing.Size(61, 22);
		textBox378.Size = size;
		this.txtRate20.TabIndex = 180;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label202 = this.Label2;
		location = new System.Drawing.Point(67, 4);
		label202.Location = location;
		System.Windows.Forms.Label label203 = this.Label2;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label203.Margin = margin;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label204 = this.Label2;
		size = new System.Drawing.Size(120, 16);
		label204.Size = size;
		this.Label2.TabIndex = 130;
		this.Label2.Text = "Selecet Account";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label205 = this.Label3;
		location = new System.Drawing.Point(338, 4);
		label205.Location = location;
		System.Windows.Forms.Label label206 = this.Label3;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label206.Margin = margin;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label207 = this.Label3;
		size = new System.Drawing.Size(108, 16);
		label207.Size = size;
		this.Label3.TabIndex = 131;
		this.Label3.Text = "Account Name";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label208 = this.Label5;
		location = new System.Drawing.Point(207, 4);
		label208.Location = location;
		System.Windows.Forms.Label label209 = this.Label5;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label209.Margin = margin;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label210 = this.Label5;
		size = new System.Drawing.Size(89, 16);
		label210.Size = size;
		this.Label5.TabIndex = 132;
		this.Label5.Text = "Short Name";
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button70 = this.Button2;
		location = new System.Drawing.Point(521, 634);
		button70.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button71 = this.Button2;
		size = new System.Drawing.Size(26, 30);
		button71.Size = size;
		this.Button2.TabIndex = 133;
		this.Button2.TabStop = false;
		this.Button2.Text = "&Calculator";
		this.Button2.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label7.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label211 = this.Label7;
		location = new System.Drawing.Point(13, 641);
		label211.Location = location;
		System.Windows.Forms.Label label212 = this.Label7;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label212.Margin = margin;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label213 = this.Label7;
		size = new System.Drawing.Size(275, 16);
		label213.Size = size;
		this.Label7.TabIndex = 134;
		this.Label7.Text = "\"Please Do Not Skip Bill Setting Index\"";
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label214 = this.Label9;
		location = new System.Drawing.Point(13, 672);
		label214.Location = location;
		System.Windows.Forms.Label label215 = this.Label9;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label215.Margin = margin;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label216 = this.Label9;
		size = new System.Drawing.Size(367, 16);
		label216.Size = size;
		this.Label9.TabIndex = 135;
		this.Label9.Text = "\"Please Do not Delete the Bill Index during the year\"";
		this.grpGSTApplicable.Controls.Add(this.chk21);
		this.grpGSTApplicable.Controls.Add(this.chk20);
		this.grpGSTApplicable.Controls.Add(this.chk19);
		this.grpGSTApplicable.Controls.Add(this.chk18);
		this.grpGSTApplicable.Controls.Add(this.chk17);
		this.grpGSTApplicable.Controls.Add(this.chk16);
		this.grpGSTApplicable.Controls.Add(this.chk15);
		this.grpGSTApplicable.Controls.Add(this.chk14);
		this.grpGSTApplicable.Controls.Add(this.chk13);
		this.grpGSTApplicable.Controls.Add(this.chk12);
		this.grpGSTApplicable.Controls.Add(this.chk11);
		this.grpGSTApplicable.Controls.Add(this.chk10);
		this.grpGSTApplicable.Controls.Add(this.chk9);
		this.grpGSTApplicable.Controls.Add(this.chk8);
		this.grpGSTApplicable.Controls.Add(this.chk7);
		this.grpGSTApplicable.Controls.Add(this.chk6);
		this.grpGSTApplicable.Controls.Add(this.chk5);
		this.grpGSTApplicable.Controls.Add(this.chk4);
		this.grpGSTApplicable.Controls.Add(this.chk3);
		this.grpGSTApplicable.Controls.Add(this.chk2);
		this.grpGSTApplicable.Controls.Add(this.chk1);
		this.grpGSTApplicable.Controls.Add(this.Label11);
		System.Windows.Forms.GroupBox groupBox9 = this.grpGSTApplicable;
		location = new System.Drawing.Point(524, -1);
		groupBox9.Location = location;
		this.grpGSTApplicable.Name = "grpGSTApplicable";
		System.Windows.Forms.GroupBox groupBox10 = this.grpGSTApplicable;
		size = new System.Drawing.Size(121, 625);
		groupBox10.Size = size;
		this.grpGSTApplicable.TabIndex = 136;
		this.grpGSTApplicable.TabStop = false;
		this.chk21.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chk21;
		location = new System.Drawing.Point(58, 602);
		checkBox.Location = location;
		this.chk21.Name = "chk21";
		System.Windows.Forms.CheckBox checkBox2 = this.chk21;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chk21.TabIndex = 160;
		this.chk21.UseVisualStyleBackColor = true;
		this.chk20.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chk20;
		location = new System.Drawing.Point(58, 573);
		checkBox3.Location = location;
		this.chk20.Name = "chk20";
		System.Windows.Forms.CheckBox checkBox4 = this.chk20;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chk20.TabIndex = 159;
		this.chk20.UseVisualStyleBackColor = true;
		this.chk19.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chk19;
		location = new System.Drawing.Point(58, 545);
		checkBox5.Location = location;
		this.chk19.Name = "chk19";
		System.Windows.Forms.CheckBox checkBox6 = this.chk19;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chk19.TabIndex = 158;
		this.chk19.UseVisualStyleBackColor = true;
		this.chk18.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chk18;
		location = new System.Drawing.Point(58, 517);
		checkBox7.Location = location;
		this.chk18.Name = "chk18";
		System.Windows.Forms.CheckBox checkBox8 = this.chk18;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chk18.TabIndex = 157;
		this.chk18.UseVisualStyleBackColor = true;
		this.chk17.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chk17;
		location = new System.Drawing.Point(58, 489);
		checkBox9.Location = location;
		this.chk17.Name = "chk17";
		System.Windows.Forms.CheckBox checkBox10 = this.chk17;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chk17.TabIndex = 156;
		this.chk17.UseVisualStyleBackColor = true;
		this.chk16.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chk16;
		location = new System.Drawing.Point(58, 456);
		checkBox11.Location = location;
		this.chk16.Name = "chk16";
		System.Windows.Forms.CheckBox checkBox12 = this.chk16;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chk16.TabIndex = 155;
		this.chk16.UseVisualStyleBackColor = true;
		this.chk15.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chk15;
		location = new System.Drawing.Point(58, 428);
		checkBox13.Location = location;
		this.chk15.Name = "chk15";
		System.Windows.Forms.CheckBox checkBox14 = this.chk15;
		size = new System.Drawing.Size(15, 14);
		checkBox14.Size = size;
		this.chk15.TabIndex = 154;
		this.chk15.UseVisualStyleBackColor = true;
		this.chk14.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chk14;
		location = new System.Drawing.Point(58, 400);
		checkBox15.Location = location;
		this.chk14.Name = "chk14";
		System.Windows.Forms.CheckBox checkBox16 = this.chk14;
		size = new System.Drawing.Size(15, 14);
		checkBox16.Size = size;
		this.chk14.TabIndex = 153;
		this.chk14.UseVisualStyleBackColor = true;
		this.chk13.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chk13;
		location = new System.Drawing.Point(58, 372);
		checkBox17.Location = location;
		this.chk13.Name = "chk13";
		System.Windows.Forms.CheckBox checkBox18 = this.chk13;
		size = new System.Drawing.Size(15, 14);
		checkBox18.Size = size;
		this.chk13.TabIndex = 152;
		this.chk13.UseVisualStyleBackColor = true;
		this.chk12.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chk12;
		location = new System.Drawing.Point(58, 343);
		checkBox19.Location = location;
		this.chk12.Name = "chk12";
		System.Windows.Forms.CheckBox checkBox20 = this.chk12;
		size = new System.Drawing.Size(15, 14);
		checkBox20.Size = size;
		this.chk12.TabIndex = 151;
		this.chk12.UseVisualStyleBackColor = true;
		this.chk11.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chk11;
		location = new System.Drawing.Point(58, 315);
		checkBox21.Location = location;
		this.chk11.Name = "chk11";
		System.Windows.Forms.CheckBox checkBox22 = this.chk11;
		size = new System.Drawing.Size(15, 14);
		checkBox22.Size = size;
		this.chk11.TabIndex = 150;
		this.chk11.UseVisualStyleBackColor = true;
		this.chk10.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chk10;
		location = new System.Drawing.Point(58, 287);
		checkBox23.Location = location;
		this.chk10.Name = "chk10";
		System.Windows.Forms.CheckBox checkBox24 = this.chk10;
		size = new System.Drawing.Size(15, 14);
		checkBox24.Size = size;
		this.chk10.TabIndex = 149;
		this.chk10.UseVisualStyleBackColor = true;
		this.chk9.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chk9;
		location = new System.Drawing.Point(58, 259);
		checkBox25.Location = location;
		this.chk9.Name = "chk9";
		System.Windows.Forms.CheckBox checkBox26 = this.chk9;
		size = new System.Drawing.Size(15, 14);
		checkBox26.Size = size;
		this.chk9.TabIndex = 148;
		this.chk9.UseVisualStyleBackColor = true;
		this.chk8.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chk8;
		location = new System.Drawing.Point(58, 229);
		checkBox27.Location = location;
		this.chk8.Name = "chk8";
		System.Windows.Forms.CheckBox checkBox28 = this.chk8;
		size = new System.Drawing.Size(15, 14);
		checkBox28.Size = size;
		this.chk8.TabIndex = 147;
		this.chk8.UseVisualStyleBackColor = true;
		this.chk7.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox29 = this.chk7;
		location = new System.Drawing.Point(58, 201);
		checkBox29.Location = location;
		this.chk7.Name = "chk7";
		System.Windows.Forms.CheckBox checkBox30 = this.chk7;
		size = new System.Drawing.Size(15, 14);
		checkBox30.Size = size;
		this.chk7.TabIndex = 146;
		this.chk7.UseVisualStyleBackColor = true;
		this.chk6.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox31 = this.chk6;
		location = new System.Drawing.Point(58, 173);
		checkBox31.Location = location;
		this.chk6.Name = "chk6";
		System.Windows.Forms.CheckBox checkBox32 = this.chk6;
		size = new System.Drawing.Size(15, 14);
		checkBox32.Size = size;
		this.chk6.TabIndex = 145;
		this.chk6.UseVisualStyleBackColor = true;
		this.chk5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox33 = this.chk5;
		location = new System.Drawing.Point(58, 145);
		checkBox33.Location = location;
		this.chk5.Name = "chk5";
		System.Windows.Forms.CheckBox checkBox34 = this.chk5;
		size = new System.Drawing.Size(15, 14);
		checkBox34.Size = size;
		this.chk5.TabIndex = 144;
		this.chk5.UseVisualStyleBackColor = true;
		this.chk4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox35 = this.chk4;
		location = new System.Drawing.Point(58, 116);
		checkBox35.Location = location;
		this.chk4.Name = "chk4";
		System.Windows.Forms.CheckBox checkBox36 = this.chk4;
		size = new System.Drawing.Size(15, 14);
		checkBox36.Size = size;
		this.chk4.TabIndex = 143;
		this.chk4.UseVisualStyleBackColor = true;
		this.chk3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox37 = this.chk3;
		location = new System.Drawing.Point(58, 88);
		checkBox37.Location = location;
		this.chk3.Name = "chk3";
		System.Windows.Forms.CheckBox checkBox38 = this.chk3;
		size = new System.Drawing.Size(15, 14);
		checkBox38.Size = size;
		this.chk3.TabIndex = 142;
		this.chk3.UseVisualStyleBackColor = true;
		this.chk2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox39 = this.chk2;
		location = new System.Drawing.Point(58, 60);
		checkBox39.Location = location;
		this.chk2.Name = "chk2";
		System.Windows.Forms.CheckBox checkBox40 = this.chk2;
		size = new System.Drawing.Size(15, 14);
		checkBox40.Size = size;
		this.chk2.TabIndex = 141;
		this.chk2.UseVisualStyleBackColor = true;
		this.chk1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox41 = this.chk1;
		location = new System.Drawing.Point(58, 32);
		checkBox41.Location = location;
		this.chk1.Name = "chk1";
		System.Windows.Forms.CheckBox checkBox42 = this.chk1;
		size = new System.Drawing.Size(15, 14);
		checkBox42.Size = size;
		this.chk1.TabIndex = 140;
		this.chk1.UseVisualStyleBackColor = true;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label217 = this.Label11;
		location = new System.Drawing.Point(7, 7);
		label217.Location = location;
		System.Windows.Forms.Label label218 = this.Label11;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label218.Margin = margin;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label219 = this.Label11;
		size = new System.Drawing.Size(118, 16);
		label219.Size = size;
		this.Label11.TabIndex = 137;
		this.Label11.Text = "GST Applicable";
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label17.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label220 = this.Label17;
		location = new System.Drawing.Point(80, 600);
		label220.Location = location;
		System.Windows.Forms.Label label221 = this.Label17;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label221.Margin = margin;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label222 = this.Label17;
		size = new System.Drawing.Size(87, 16);
		label222.Size = size;
		this.Label17.TabIndex = 138;
		this.Label17.Text = "GST Account";
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label19.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label223 = this.Label19;
		location = new System.Drawing.Point(80, 571);
		label223.Location = location;
		System.Windows.Forms.Label label224 = this.Label19;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label224.Margin = margin;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label225 = this.Label19;
		size = new System.Drawing.Size(87, 16);
		label225.Size = size;
		this.Label19.TabIndex = 139;
		this.Label19.Text = "GST Account";
		this.grpLimitApplicable.Controls.Add(this.chkl21);
		this.grpLimitApplicable.Controls.Add(this.chkl20);
		this.grpLimitApplicable.Controls.Add(this.chkl19);
		this.grpLimitApplicable.Controls.Add(this.chkl18);
		this.grpLimitApplicable.Controls.Add(this.chkl17);
		this.grpLimitApplicable.Controls.Add(this.chkl16);
		this.grpLimitApplicable.Controls.Add(this.chkl15);
		this.grpLimitApplicable.Controls.Add(this.chkl14);
		this.grpLimitApplicable.Controls.Add(this.chkl13);
		this.grpLimitApplicable.Controls.Add(this.chkl12);
		this.grpLimitApplicable.Controls.Add(this.chkl11);
		this.grpLimitApplicable.Controls.Add(this.chkl10);
		this.grpLimitApplicable.Controls.Add(this.chkl9);
		this.grpLimitApplicable.Controls.Add(this.chkl8);
		this.grpLimitApplicable.Controls.Add(this.chkl7);
		this.grpLimitApplicable.Controls.Add(this.chkl6);
		this.grpLimitApplicable.Controls.Add(this.chkl5);
		this.grpLimitApplicable.Controls.Add(this.chkl4);
		this.grpLimitApplicable.Controls.Add(this.chkl3);
		this.grpLimitApplicable.Controls.Add(this.chkl2);
		this.grpLimitApplicable.Controls.Add(this.chkl1);
		this.grpLimitApplicable.Controls.Add(this.Label25);
		System.Windows.Forms.GroupBox groupBox11 = this.grpLimitApplicable;
		location = new System.Drawing.Point(648, 0);
		groupBox11.Location = location;
		this.grpLimitApplicable.Name = "grpLimitApplicable";
		System.Windows.Forms.GroupBox groupBox12 = this.grpLimitApplicable;
		size = new System.Drawing.Size(108, 625);
		groupBox12.Size = size;
		this.grpLimitApplicable.TabIndex = 140;
		this.grpLimitApplicable.TabStop = false;
		this.chkl21.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox43 = this.chkl21;
		location = new System.Drawing.Point(52, 602);
		checkBox43.Location = location;
		this.chkl21.Name = "chkl21";
		System.Windows.Forms.CheckBox checkBox44 = this.chkl21;
		size = new System.Drawing.Size(15, 14);
		checkBox44.Size = size;
		this.chkl21.TabIndex = 160;
		this.chkl21.UseVisualStyleBackColor = true;
		this.chkl20.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox45 = this.chkl20;
		location = new System.Drawing.Point(52, 573);
		checkBox45.Location = location;
		this.chkl20.Name = "chkl20";
		System.Windows.Forms.CheckBox checkBox46 = this.chkl20;
		size = new System.Drawing.Size(15, 14);
		checkBox46.Size = size;
		this.chkl20.TabIndex = 159;
		this.chkl20.UseVisualStyleBackColor = true;
		this.chkl19.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox47 = this.chkl19;
		location = new System.Drawing.Point(52, 545);
		checkBox47.Location = location;
		this.chkl19.Name = "chkl19";
		System.Windows.Forms.CheckBox checkBox48 = this.chkl19;
		size = new System.Drawing.Size(15, 14);
		checkBox48.Size = size;
		this.chkl19.TabIndex = 158;
		this.chkl19.UseVisualStyleBackColor = true;
		this.chkl18.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox49 = this.chkl18;
		location = new System.Drawing.Point(52, 517);
		checkBox49.Location = location;
		this.chkl18.Name = "chkl18";
		System.Windows.Forms.CheckBox checkBox50 = this.chkl18;
		size = new System.Drawing.Size(15, 14);
		checkBox50.Size = size;
		this.chkl18.TabIndex = 157;
		this.chkl18.UseVisualStyleBackColor = true;
		this.chkl17.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox51 = this.chkl17;
		location = new System.Drawing.Point(52, 489);
		checkBox51.Location = location;
		this.chkl17.Name = "chkl17";
		System.Windows.Forms.CheckBox checkBox52 = this.chkl17;
		size = new System.Drawing.Size(15, 14);
		checkBox52.Size = size;
		this.chkl17.TabIndex = 156;
		this.chkl17.UseVisualStyleBackColor = true;
		this.chkl16.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox53 = this.chkl16;
		location = new System.Drawing.Point(52, 456);
		checkBox53.Location = location;
		this.chkl16.Name = "chkl16";
		System.Windows.Forms.CheckBox checkBox54 = this.chkl16;
		size = new System.Drawing.Size(15, 14);
		checkBox54.Size = size;
		this.chkl16.TabIndex = 155;
		this.chkl16.UseVisualStyleBackColor = true;
		this.chkl15.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox55 = this.chkl15;
		location = new System.Drawing.Point(52, 428);
		checkBox55.Location = location;
		this.chkl15.Name = "chkl15";
		System.Windows.Forms.CheckBox checkBox56 = this.chkl15;
		size = new System.Drawing.Size(15, 14);
		checkBox56.Size = size;
		this.chkl15.TabIndex = 154;
		this.chkl15.UseVisualStyleBackColor = true;
		this.chkl14.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox57 = this.chkl14;
		location = new System.Drawing.Point(52, 400);
		checkBox57.Location = location;
		this.chkl14.Name = "chkl14";
		System.Windows.Forms.CheckBox checkBox58 = this.chkl14;
		size = new System.Drawing.Size(15, 14);
		checkBox58.Size = size;
		this.chkl14.TabIndex = 153;
		this.chkl14.UseVisualStyleBackColor = true;
		this.chkl13.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox59 = this.chkl13;
		location = new System.Drawing.Point(52, 372);
		checkBox59.Location = location;
		this.chkl13.Name = "chkl13";
		System.Windows.Forms.CheckBox checkBox60 = this.chkl13;
		size = new System.Drawing.Size(15, 14);
		checkBox60.Size = size;
		this.chkl13.TabIndex = 152;
		this.chkl13.UseVisualStyleBackColor = true;
		this.chkl12.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox61 = this.chkl12;
		location = new System.Drawing.Point(52, 343);
		checkBox61.Location = location;
		this.chkl12.Name = "chkl12";
		System.Windows.Forms.CheckBox checkBox62 = this.chkl12;
		size = new System.Drawing.Size(15, 14);
		checkBox62.Size = size;
		this.chkl12.TabIndex = 151;
		this.chkl12.UseVisualStyleBackColor = true;
		this.chkl11.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox63 = this.chkl11;
		location = new System.Drawing.Point(52, 315);
		checkBox63.Location = location;
		this.chkl11.Name = "chkl11";
		System.Windows.Forms.CheckBox checkBox64 = this.chkl11;
		size = new System.Drawing.Size(15, 14);
		checkBox64.Size = size;
		this.chkl11.TabIndex = 150;
		this.chkl11.UseVisualStyleBackColor = true;
		this.chkl10.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox65 = this.chkl10;
		location = new System.Drawing.Point(52, 287);
		checkBox65.Location = location;
		this.chkl10.Name = "chkl10";
		System.Windows.Forms.CheckBox checkBox66 = this.chkl10;
		size = new System.Drawing.Size(15, 14);
		checkBox66.Size = size;
		this.chkl10.TabIndex = 149;
		this.chkl10.UseVisualStyleBackColor = true;
		this.chkl9.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox67 = this.chkl9;
		location = new System.Drawing.Point(52, 259);
		checkBox67.Location = location;
		this.chkl9.Name = "chkl9";
		System.Windows.Forms.CheckBox checkBox68 = this.chkl9;
		size = new System.Drawing.Size(15, 14);
		checkBox68.Size = size;
		this.chkl9.TabIndex = 148;
		this.chkl9.UseVisualStyleBackColor = true;
		this.chkl8.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox69 = this.chkl8;
		location = new System.Drawing.Point(52, 229);
		checkBox69.Location = location;
		this.chkl8.Name = "chkl8";
		System.Windows.Forms.CheckBox checkBox70 = this.chkl8;
		size = new System.Drawing.Size(15, 14);
		checkBox70.Size = size;
		this.chkl8.TabIndex = 147;
		this.chkl8.UseVisualStyleBackColor = true;
		this.chkl7.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox71 = this.chkl7;
		location = new System.Drawing.Point(52, 201);
		checkBox71.Location = location;
		this.chkl7.Name = "chkl7";
		System.Windows.Forms.CheckBox checkBox72 = this.chkl7;
		size = new System.Drawing.Size(15, 14);
		checkBox72.Size = size;
		this.chkl7.TabIndex = 146;
		this.chkl7.UseVisualStyleBackColor = true;
		this.chkl6.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox73 = this.chkl6;
		location = new System.Drawing.Point(52, 173);
		checkBox73.Location = location;
		this.chkl6.Name = "chkl6";
		System.Windows.Forms.CheckBox checkBox74 = this.chkl6;
		size = new System.Drawing.Size(15, 14);
		checkBox74.Size = size;
		this.chkl6.TabIndex = 145;
		this.chkl6.UseVisualStyleBackColor = true;
		this.chkl5.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox75 = this.chkl5;
		location = new System.Drawing.Point(52, 145);
		checkBox75.Location = location;
		this.chkl5.Name = "chkl5";
		System.Windows.Forms.CheckBox checkBox76 = this.chkl5;
		size = new System.Drawing.Size(15, 14);
		checkBox76.Size = size;
		this.chkl5.TabIndex = 144;
		this.chkl5.UseVisualStyleBackColor = true;
		this.chkl4.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox77 = this.chkl4;
		location = new System.Drawing.Point(52, 116);
		checkBox77.Location = location;
		this.chkl4.Name = "chkl4";
		System.Windows.Forms.CheckBox checkBox78 = this.chkl4;
		size = new System.Drawing.Size(15, 14);
		checkBox78.Size = size;
		this.chkl4.TabIndex = 143;
		this.chkl4.UseVisualStyleBackColor = true;
		this.chkl3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox79 = this.chkl3;
		location = new System.Drawing.Point(52, 88);
		checkBox79.Location = location;
		this.chkl3.Name = "chkl3";
		System.Windows.Forms.CheckBox checkBox80 = this.chkl3;
		size = new System.Drawing.Size(15, 14);
		checkBox80.Size = size;
		this.chkl3.TabIndex = 142;
		this.chkl3.UseVisualStyleBackColor = true;
		this.chkl2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox81 = this.chkl2;
		location = new System.Drawing.Point(52, 60);
		checkBox81.Location = location;
		this.chkl2.Name = "chkl2";
		System.Windows.Forms.CheckBox checkBox82 = this.chkl2;
		size = new System.Drawing.Size(15, 14);
		checkBox82.Size = size;
		this.chkl2.TabIndex = 141;
		this.chkl2.UseVisualStyleBackColor = true;
		this.chkl1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox83 = this.chkl1;
		location = new System.Drawing.Point(52, 32);
		checkBox83.Location = location;
		this.chkl1.Name = "chkl1";
		System.Windows.Forms.CheckBox checkBox84 = this.chkl1;
		size = new System.Drawing.Size(15, 14);
		checkBox84.Size = size;
		this.chkl1.TabIndex = 140;
		this.chkl1.UseVisualStyleBackColor = true;
		this.Label25.AutoSize = true;
		this.Label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label226 = this.Label25;
		location = new System.Drawing.Point(7, 7);
		label226.Location = location;
		System.Windows.Forms.Label label227 = this.Label25;
		margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		label227.Margin = margin;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label228 = this.Label25;
		size = new System.Drawing.Size(94, 16);
		label228.Size = size;
		this.Label25.TabIndex = 137;
		this.Label25.Text = "GST Exampt";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(8f, 16f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(789, 697);
		this.ClientSize = size;
		this.Controls.Add(this.grpLimitApplicable);
		this.Controls.Add(this.grpGSTApplicable);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.grpVisible);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.lblName21);
		this.Controls.Add(this.txtShname21);
		this.Controls.Add(this.lblName20);
		this.Controls.Add(this.Label24);
		this.Controls.Add(this.txtShname20);
		this.Controls.Add(this.lblName19);
		this.Controls.Add(this.Label26);
		this.Controls.Add(this.txtShname19);
		this.Controls.Add(this.lblName18);
		this.Controls.Add(this.Label28);
		this.Controls.Add(this.txtShname18);
		this.Controls.Add(this.lblName17);
		this.Controls.Add(this.Label30);
		this.Controls.Add(this.txtShname17);
		this.Controls.Add(this.lblName16);
		this.Controls.Add(this.Label32);
		this.Controls.Add(this.txtShname16);
		this.Controls.Add(this.lblName15);
		this.Controls.Add(this.Label34);
		this.Controls.Add(this.txtShname15);
		this.Controls.Add(this.lblName14);
		this.Controls.Add(this.Label36);
		this.Controls.Add(this.txtShname14);
		this.Controls.Add(this.lblName13);
		this.Controls.Add(this.Label38);
		this.Controls.Add(this.txtShname13);
		this.Controls.Add(this.lblName12);
		this.Controls.Add(this.Label40);
		this.Controls.Add(this.txtShname12);
		this.Controls.Add(this.Label42);
		this.Controls.Add(this.btnSelect21);
		this.Controls.Add(this.btnSelect20);
		this.Controls.Add(this.btnSelect19);
		this.Controls.Add(this.btnSelect18);
		this.Controls.Add(this.btnSelect17);
		this.Controls.Add(this.btnSelect16);
		this.Controls.Add(this.btnSelect15);
		this.Controls.Add(this.btnSelect14);
		this.Controls.Add(this.btnSelect13);
		this.Controls.Add(this.lblName11);
		this.Controls.Add(this.btnSelect12);
		this.Controls.Add(this.txtShname11);
		this.Controls.Add(this.lblName10);
		this.Controls.Add(this.Label22);
		this.Controls.Add(this.txtShname10);
		this.Controls.Add(this.lblName9);
		this.Controls.Add(this.Label20);
		this.Controls.Add(this.txtShname9);
		this.Controls.Add(this.lblName8);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.txtShname8);
		this.Controls.Add(this.lblName7);
		this.Controls.Add(this.Label16);
		this.Controls.Add(this.txtShname7);
		this.Controls.Add(this.lblName6);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.txtShname6);
		this.Controls.Add(this.lblName5);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.txtShname5);
		this.Controls.Add(this.lblName4);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.txtShname4);
		this.Controls.Add(this.lblName3);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.txtShname3);
		this.Controls.Add(this.lblName2);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.txtShname2);
		this.Controls.Add(this.lblName1);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtShname1);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnSelect11);
		this.Controls.Add(this.btnSelect10);
		this.Controls.Add(this.btnSelect9);
		this.Controls.Add(this.btnSelect8);
		this.Controls.Add(this.btnSelect7);
		this.Controls.Add(this.btnSelect6);
		this.Controls.Add(this.btnSelect5);
		this.Controls.Add(this.btnSelect4);
		this.Controls.Add(this.btnSelect3);
		this.Controls.Add(this.btnSelect2);
		this.Controls.Add(this.btnSelect1);
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.Label19);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		margin = new System.Windows.Forms.Padding(4);
		this.Margin = margin;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBillSetting";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmBillSetting";
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.grpVisible.ResumeLayout(false);
		this.grpVisible.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
		this.grpGSTRate.ResumeLayout(false);
		this.grpGSTRate.PerformLayout();
		this.grpGSTApplicable.ResumeLayout(false);
		this.grpGSTApplicable.PerformLayout();
		this.grpLimitApplicable.ResumeLayout(false);
		this.grpLimitApplicable.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmBillSetting_Load(object sender, EventArgs e)
	{
		lblAccCode1.Text = "-";
		lblAccCode2.Text = "-";
		lblAccCode3.Text = "-";
		lblAccCode4.Text = "-";
		lblAccCode5.Text = "-";
		lblAccCode6.Text = "-";
		lblAccCode7.Text = "-";
		lblAccCode8.Text = "-";
		lblAccCode9.Text = "-";
		lblAccCode10.Text = "-";
		lblAccCode11.Text = "-";
		lblAccCode12.Text = "-";
		lblAccCode13.Text = "-";
		lblAccCode14.Text = "-";
		lblAccCode15.Text = "-";
		lblAccCode16.Text = "-";
		lblAccCode17.Text = "-";
		lblAccCode18.Text = "-";
		lblAccCode19.Text = "-";
		lblAccCode20.Text = "-";
		lblAccCode21.Text = "-";
		lblName1.Text = "-";
		lblName2.Text = "-";
		lblName3.Text = "-";
		lblName4.Text = "-";
		lblName5.Text = "-";
		lblName6.Text = "-";
		lblName7.Text = "-";
		lblName8.Text = "-";
		lblName9.Text = "-";
		lblName10.Text = "-";
		lblName11.Text = "-";
		lblName12.Text = "-";
		lblName13.Text = "-";
		lblName14.Text = "-";
		lblName15.Text = "-";
		lblName16.Text = "-";
		lblName17.Text = "-";
		lblName18.Text = "-";
		lblName19.Text = "-";
		lblName20.Text = "-";
		lblName21.Text = "-";
		txtCode1.Text = "0";
		txtCode2.Text = "0";
		txtCode3.Text = "0";
		txtCode4.Text = "0";
		txtCode5.Text = "0";
		txtCode6.Text = "0";
		txtCode7.Text = "0";
		txtCode8.Text = "0";
		txtCode9.Text = "0";
		txtCode10.Text = "0";
		txtCode11.Text = "0";
		txtCode12.Text = "0";
		txtCode13.Text = "0";
		txtCode14.Text = "0";
		txtCode15.Text = "0";
		txtCode16.Text = "0";
		txtCode17.Text = "0";
		txtCode18.Text = "0";
		txtCode19.Text = "0";
		txtCode20.Text = "0";
		txtCode21.Text = "0";
		OleDbConnection selectConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
		OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT SocBillSetting.SocAccountMainId, SocBillSetting.AccIndex, SocBillSetting.AccShortName, SocAccount.AccName, SocAccount.AccCode, SocBillSetting.IsGST, SocBillSetting.GSTRate, SocBillSetting.GSTRoundedupto, SocBillSetting.GSTRate0, SocBillSetting.GSTRoundedupto0, SocBillSetting.IsGSTLimit FROM (SocAccountMain INNER JOIN SocAccount ON SocAccountMain.SocAccountMainId = SocAccount.SocAccountMainId) INNER JOIN SocBillSetting ON SocAccount.SocAccountMainId = SocBillSetting.SocAccountMainId ORDER BY SocBillSetting.AccIndex", selectConnection);
		DataTable dataTable = new DataTable("SocBillSetting");
		oleDbDataAdapter.Fill(dataTable);
		DataGridView1.DataSource = dataTable;
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.AllowUserToAddRows = false;
		OleDbDataAdapter oleDbDataAdapter2 = new OleDbDataAdapter("SELECT SocBillMaster.Amt01, SocBillMaster.Amt02, SocBillMaster.Amt03, SocBillMaster.Amt04, SocBillMaster.Amt05, SocBillMaster.Amt06, SocBillMaster.Amt07, SocBillMaster.Amt08, SocBillMaster.Amt09, SocBillMaster.Amt10, SocBillMaster.Amt11, SocBillMaster.Amt12, SocBillMaster.Amt13, SocBillMaster.Amt14, SocBillMaster.Amt15, SocBillMaster.Amt16, SocBillMaster.Amt17, SocBillMaster.Amt18, SocBillMaster.Amt19, SocBillMaster.Amt20, SocBillMaster.Amt21 FROM SocBillMaster", selectConnection);
		DataTable dataTable2 = new DataTable("SocBillMaster");
		oleDbDataAdapter2.Fill(dataTable2);
		DataGridView2.DataSource = dataTable2;
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.AllowUserToAddRows = false;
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
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)1, false))
				{
					txtCode1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk1.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound1.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate01.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound01.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl1.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)2, false))
				{
					txtCode2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk2.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound2.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate02.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound02.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl2.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)3, false))
				{
					txtCode3.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname3.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName3.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode3.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk3.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate3.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound3.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate03.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound03.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl3.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)4, false))
				{
					txtCode4.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname4.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName4.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode4.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk4.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate4.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound4.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate04.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound04.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl4.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)5, false))
				{
					txtCode5.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname5.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName5.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode5.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk5.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate5.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound5.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate05.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound05.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl5.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)6, false))
				{
					txtCode6.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname6.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName6.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode6.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk6.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate6.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound6.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate06.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound06.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl6.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)7, false))
				{
					txtCode7.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname7.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName7.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode7.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk7.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate7.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound7.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate07.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound07.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl7.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)8, false))
				{
					txtCode8.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname8.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName8.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode8.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk8.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate8.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound8.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate08.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound08.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl8.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)9, false))
				{
					txtCode9.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname9.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName9.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode9.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk9.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate9.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound9.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate09.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound09.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl9.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)10, false))
				{
					txtCode10.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname10.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName10.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode10.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk10.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate10.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound10.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate010.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound010.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl10.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)11, false))
				{
					txtCode11.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname11.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName11.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode11.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk11.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate11.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound11.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate011.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound011.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl11.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)12, false))
				{
					txtCode12.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname12.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName12.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode12.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk12.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate12.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound12.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate012.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound012.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl12.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)13, false))
				{
					txtCode13.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname13.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName13.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode13.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk13.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate13.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound13.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate013.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound013.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl13.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)14, false))
				{
					txtCode14.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname14.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName14.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode14.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk14.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate14.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound14.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate014.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound014.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl14.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)15, false))
				{
					txtCode15.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname15.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName15.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode15.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk15.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate15.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound15.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate015.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound015.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl15.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)16, false))
				{
					txtCode16.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname16.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName16.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode16.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk16.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate16.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound16.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate016.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound016.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl16.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)17, false))
				{
					txtCode17.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname17.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName17.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode17.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk17.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate17.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound17.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate017.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound017.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl17.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)18, false))
				{
					txtCode18.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname18.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName18.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode18.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk18.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate18.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound18.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate018.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound018.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl18.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)19, false))
				{
					txtCode19.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname19.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName19.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode19.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk19.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate19.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound19.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate019.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound019.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl19.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)20, false))
				{
					txtCode20.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname20.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName20.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode20.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk20.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate20.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound20.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate020.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound020.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl20.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				if (Operators.ConditionalCompareObjectEqual(DataGridView1.Rows[num2].Cells[1].Value, (object)21, false))
				{
					txtCode21.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[0].Value);
					txtShname21.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[2].Value);
					lblName21.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[3].Value);
					lblAccCode21.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[4].Value);
					chk21.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[5].Value);
					txtRate21.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[6].Value);
					txtRound21.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[7].Value);
					txtRate021.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[8].Value);
					txtRound021.Text = Conversions.ToString(DataGridView1.Rows[num2].Cells[9].Value);
					chkl21.Checked = Conversions.ToBoolean(DataGridView1.Rows[num2].Cells[10].Value);
				}
				num2++;
			}
			if (Operators.CompareString(Constant.soconlinesrno.Trim().Substring(15, 3), "777", false) == 0)
			{
				grpLimitApplicable.Visible = true;
				grpGSTApplicable.Visible = true;
				grpGSTRate.Visible = true;
				btnSelect20.Visible = false;
				chk20.Visible = false;
				txtRate20.Visible = false;
				txtRound20.Visible = false;
				txtRate020.Visible = false;
				txtRound020.Visible = false;
				btnSelect21.Visible = false;
				chk21.Visible = false;
				txtRate21.Visible = false;
				txtRound21.Visible = false;
				txtRate021.Visible = false;
				txtRound021.Visible = false;
				chkl20.Visible = false;
				chkl21.Visible = false;
			}
			else
			{
				grpLimitApplicable.Visible = false;
				grpGSTApplicable.Visible = false;
				grpGSTRate.Visible = false;
				btnSelect20.Visible = true;
				btnSelect21.Visible = true;
			}
			grpVisible.Visible = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1082: Unknown result type (might be due to invalid IL or missing references)
		//IL_117e: Unknown result type (might be due to invalid IL or missing references)
		//IL_127a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1376: Unknown result type (might be due to invalid IL or missing references)
		//IL_1472: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if ((Operators.CompareString(txtCode1.Text, "0", false) != 0) & (Operators.CompareString(txtShname1.Text.Trim(), "", false) == 0))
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
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num2].Cells[0].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.1 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num2++;
				}
			}
			if ((Operators.CompareString(txtCode2.Text, "0", false) != 0) & (Operators.CompareString(txtShname2.Text.Trim(), "", false) == 0))
			{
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
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num6].Cells[1].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num6].Cells[1].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.2 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num6++;
				}
			}
			if ((Operators.CompareString(txtCode3.Text, "0", false) != 0) & (Operators.CompareString(txtShname3.Text.Trim(), "", false) == 0))
			{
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
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[2].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num9].Cells[2].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.3 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num9++;
				}
			}
			if ((Operators.CompareString(txtCode4.Text, "0", false) != 0) & (Operators.CompareString(txtShname4.Text.Trim(), "", false) == 0))
			{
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
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[3].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num12].Cells[3].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.4 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num12++;
				}
			}
			if ((Operators.CompareString(txtCode5.Text, "0", false) != 0) & (Operators.CompareString(txtShname5.Text.Trim(), "", false) == 0))
			{
				int num14 = DataGridView2.RowCount - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num4 = num14;
					if (num16 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num15].Cells[4].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num15].Cells[4].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.5 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num15++;
				}
			}
			if ((Operators.CompareString(txtCode6.Text, "0", false) != 0) & (Operators.CompareString(txtShname6.Text.Trim(), "", false) == 0))
			{
				int num17 = DataGridView2.RowCount - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					int num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[5].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num18].Cells[5].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.6 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num18++;
				}
			}
			if ((Operators.CompareString(txtCode7.Text, "0", false) != 0) & (Operators.CompareString(txtShname7.Text.Trim(), "", false) == 0))
			{
				int num20 = DataGridView2.RowCount - 1;
				int num21 = 0;
				while (true)
				{
					int num22 = num21;
					int num4 = num20;
					if (num22 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[6].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num21].Cells[6].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.7 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num21++;
				}
			}
			if ((Operators.CompareString(txtCode8.Text, "0", false) != 0) & (Operators.CompareString(txtShname8.Text.Trim(), "", false) == 0))
			{
				int num23 = DataGridView2.RowCount - 1;
				int num24 = 0;
				while (true)
				{
					int num25 = num24;
					int num4 = num23;
					if (num25 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num24].Cells[7].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num24].Cells[7].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.8 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num24++;
				}
			}
			if ((Operators.CompareString(txtCode9.Text, "0", false) != 0) & (Operators.CompareString(txtShname9.Text.Trim(), "", false) == 0))
			{
				int num26 = DataGridView2.RowCount - 1;
				int num27 = 0;
				while (true)
				{
					int num28 = num27;
					int num4 = num26;
					if (num28 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num27].Cells[8].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num27].Cells[8].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.9 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num27++;
				}
			}
			if ((Operators.CompareString(txtCode10.Text, "0", false) != 0) & (Operators.CompareString(txtShname10.Text.Trim(), "", false) == 0))
			{
				int num29 = DataGridView2.RowCount - 1;
				int num30 = 0;
				while (true)
				{
					int num31 = num30;
					int num4 = num29;
					if (num31 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num30].Cells[9].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num30].Cells[9].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.10 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num30++;
				}
			}
			if ((Operators.CompareString(txtCode11.Text, "0", false) != 0) & (Operators.CompareString(txtShname11.Text.Trim(), "", false) == 0))
			{
				int num32 = DataGridView2.RowCount - 1;
				int num33 = 0;
				while (true)
				{
					int num34 = num33;
					int num4 = num32;
					if (num34 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num33].Cells[10].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num33].Cells[10].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.11 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num33++;
				}
			}
			if ((Operators.CompareString(txtCode12.Text, "0", false) != 0) & (Operators.CompareString(txtShname12.Text.Trim(), "", false) == 0))
			{
				int num35 = DataGridView2.RowCount - 1;
				int num36 = 0;
				while (true)
				{
					int num37 = num36;
					int num4 = num35;
					if (num37 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num36].Cells[11].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num36].Cells[11].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.12 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num36++;
				}
			}
			if ((Operators.CompareString(txtCode13.Text, "0", false) != 0) & (Operators.CompareString(txtShname13.Text.Trim(), "", false) == 0))
			{
				int num38 = DataGridView2.RowCount - 1;
				int num39 = 0;
				while (true)
				{
					int num40 = num39;
					int num4 = num38;
					if (num40 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num39].Cells[12].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num39].Cells[12].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.13 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num39++;
				}
			}
			if ((Operators.CompareString(txtCode14.Text, "0", false) != 0) & (Operators.CompareString(txtShname14.Text.Trim(), "", false) == 0))
			{
				int num41 = DataGridView2.RowCount - 1;
				int num42 = 0;
				while (true)
				{
					int num43 = num42;
					int num4 = num41;
					if (num43 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num42].Cells[13].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num42].Cells[13].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.14 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num42++;
				}
			}
			if ((Operators.CompareString(txtCode15.Text, "0", false) != 0) & (Operators.CompareString(txtShname15.Text.Trim(), "", false) == 0))
			{
				int num44 = DataGridView2.RowCount - 1;
				int num45 = 0;
				while (true)
				{
					int num46 = num45;
					int num4 = num44;
					if (num46 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num45].Cells[14].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num45].Cells[14].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.15 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num45++;
				}
			}
			if ((Operators.CompareString(txtCode16.Text, "0", false) != 0) & (Operators.CompareString(txtShname16.Text.Trim(), "", false) == 0))
			{
				int num47 = DataGridView2.RowCount - 1;
				int num48 = 0;
				while (true)
				{
					int num49 = num48;
					int num4 = num47;
					if (num49 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num48].Cells[15].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num48].Cells[15].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.16 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num48++;
				}
			}
			if ((Operators.CompareString(txtCode17.Text, "0", false) != 0) & (Operators.CompareString(txtShname17.Text.Trim(), "", false) == 0))
			{
				int num50 = DataGridView2.RowCount - 1;
				int num51 = 0;
				while (true)
				{
					int num52 = num51;
					int num4 = num50;
					if (num52 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num51].Cells[16].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num51].Cells[16].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.17 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num51++;
				}
			}
			if ((Operators.CompareString(txtCode18.Text, "0", false) != 0) & (Operators.CompareString(txtShname18.Text.Trim(), "", false) == 0))
			{
				int num53 = DataGridView2.RowCount - 1;
				int num54 = 0;
				while (true)
				{
					int num55 = num54;
					int num4 = num53;
					if (num55 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[17].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num54].Cells[17].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.18 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num54++;
				}
			}
			if ((Operators.CompareString(txtCode19.Text, "0", false) != 0) & (Operators.CompareString(txtShname19.Text.Trim(), "", false) == 0))
			{
				int num56 = DataGridView2.RowCount - 1;
				int num57 = 0;
				while (true)
				{
					int num58 = num57;
					int num4 = num56;
					if (num58 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num57].Cells[18].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num57].Cells[18].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.19 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num57++;
				}
			}
			if ((Operators.CompareString(txtCode20.Text, "0", false) != 0) & (Operators.CompareString(txtShname20.Text.Trim(), "", false) == 0))
			{
				int num59 = DataGridView2.RowCount - 1;
				int num60 = 0;
				while (true)
				{
					int num61 = num60;
					int num4 = num59;
					if (num61 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num60].Cells[19].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num60].Cells[19].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.20 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num60++;
				}
			}
			if ((Operators.CompareString(txtCode21.Text, "0", false) != 0) & (Operators.CompareString(txtShname21.Text.Trim(), "", false) == 0))
			{
				int num62 = DataGridView2.RowCount - 1;
				int num63 = 0;
				while (true)
				{
					int num64 = num63;
					int num4 = num62;
					if (num64 > num4)
					{
						break;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num63].Cells[20].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(DataGridView2.Rows[num63].Cells[20].Value)) != 0.0)
					{
						Interaction.MsgBox((object)"Cannot Delete Bill Head No.21 First zero master", (MsgBoxStyle)0, (object)null);
						return;
					}
					num63++;
				}
			}
			if (!chk1.Checked)
			{
				chkl1.Checked = false;
			}
			if (!chk2.Checked)
			{
				chkl2.Checked = false;
			}
			if (!chk3.Checked)
			{
				chkl3.Checked = false;
			}
			if (!chk4.Checked)
			{
				chkl4.Checked = false;
			}
			if (!chk5.Checked)
			{
				chkl5.Checked = false;
			}
			if (!chk6.Checked)
			{
				chkl6.Checked = false;
			}
			if (!chk7.Checked)
			{
				chkl7.Checked = false;
			}
			if (!chk8.Checked)
			{
				chkl8.Checked = false;
			}
			if (!chk9.Checked)
			{
				chkl9.Checked = false;
			}
			if (!chk10.Checked)
			{
				chkl10.Checked = false;
			}
			if (!chk11.Checked)
			{
				chkl11.Checked = false;
			}
			if (!chk12.Checked)
			{
				chkl12.Checked = false;
			}
			if (!chk13.Checked)
			{
				chkl13.Checked = false;
			}
			if (!chk14.Checked)
			{
				chkl14.Checked = false;
			}
			if (!chk15.Checked)
			{
				chkl15.Checked = false;
			}
			if (!chk16.Checked)
			{
				chkl16.Checked = false;
			}
			if (!chk17.Checked)
			{
				chkl17.Checked = false;
			}
			if (!chk18.Checked)
			{
				chkl18.Checked = false;
			}
			if (!chk19.Checked)
			{
				chkl19.Checked = false;
			}
			if (!chk20.Checked)
			{
				chkl20.Checked = false;
			}
			if (!chk21.Checked)
			{
				chkl21.Checked = false;
			}
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Constant.socDataPath + Constant.SocDataFile);
			string cmdText = "Delete * FROM SocBillSetting";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			oleDbCommand.ExecuteNonQuery();
			oleDbConnection.Close();
			if ((Operators.CompareString(txtCode1.Text, "0", false) != 0) & (Operators.CompareString(txtShname1.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode1.Text)) + "',1,'" + txtShname1.Text + "'," + Conversions.ToString(chk1.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate1.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound1.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate01.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound01.Text)) + "," + Conversions.ToString(chkl1.Checked) + ")";
				OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand2.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode2.Text, "0", false) != 0) & (Operators.CompareString(txtShname2.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode2.Text)) + "',2,'" + txtShname2.Text + "'," + Conversions.ToString(chk2.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate2.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound2.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate02.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound02.Text)) + "," + Conversions.ToString(chkl2.Checked) + ")";
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand3.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode3.Text, "0", false) != 0) & (Operators.CompareString(txtShname3.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode3.Text)) + "',3,'" + txtShname3.Text + "'," + Conversions.ToString(chk3.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate3.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound3.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate03.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound03.Text)) + "," + Conversions.ToString(chkl3.Checked) + ")";
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand4.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode4.Text, "0", false) != 0) & (Operators.CompareString(txtShname4.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode4.Text)) + "',4,'" + txtShname4.Text + "'," + Conversions.ToString(chk4.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate4.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound4.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate04.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound04.Text)) + "," + Conversions.ToString(chkl4.Checked) + ")";
				OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand5.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode5.Text, "0", false) != 0) & (Operators.CompareString(txtShname5.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode5.Text)) + "',5,'" + txtShname5.Text + "'," + Conversions.ToString(chk5.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate5.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound5.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate05.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound05.Text)) + "," + Conversions.ToString(chkl5.Checked) + ")";
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand6.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode6.Text, "0", false) != 0) & (Operators.CompareString(txtShname6.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode6.Text)) + "',6,'" + txtShname6.Text + "'," + Conversions.ToString(chk6.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate6.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound6.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate06.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound06.Text)) + "," + Conversions.ToString(chkl6.Checked) + ")";
				OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand7.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode7.Text, "0", false) != 0) & (Operators.CompareString(txtShname7.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode7.Text)) + "',7,'" + txtShname7.Text + "'," + Conversions.ToString(chk7.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate7.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound7.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate07.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound07.Text)) + "," + Conversions.ToString(chkl7.Checked) + ")";
				OleDbCommand oleDbCommand8 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand8.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode8.Text, "0", false) != 0) & (Operators.CompareString(txtShname8.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode8.Text)) + "',8,'" + txtShname8.Text + "'," + Conversions.ToString(chk8.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate8.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound8.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate08.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound08.Text)) + "," + Conversions.ToString(chkl8.Checked) + ")";
				OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand9.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode9.Text, "0", false) != 0) & (Operators.CompareString(txtShname9.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode9.Text)) + "',9,'" + txtShname9.Text + "'," + Conversions.ToString(chk9.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate9.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound9.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate09.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound09.Text)) + "," + Conversions.ToString(chkl9.Checked) + ")";
				OleDbCommand oleDbCommand10 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand10.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode10.Text, "0", false) != 0) & (Operators.CompareString(txtShname10.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode10.Text)) + "',10,'" + txtShname10.Text + "'," + Conversions.ToString(chk10.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate10.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound10.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate010.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound010.Text)) + "," + Conversions.ToString(chkl10.Checked) + ")";
				OleDbCommand oleDbCommand11 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand11.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode11.Text, "0", false) != 0) & (Operators.CompareString(txtShname11.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode11.Text)) + "',11,'" + txtShname11.Text + "'," + Conversions.ToString(chk11.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate11.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound11.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate011.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound011.Text)) + "," + Conversions.ToString(chkl11.Checked) + ")";
				OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand12.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode12.Text, "0", false) != 0) & (Operators.CompareString(txtShname12.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode12.Text)) + "',12,'" + txtShname12.Text + "'," + Conversions.ToString(chk12.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate12.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound12.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate012.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound012.Text)) + "," + Conversions.ToString(chkl12.Checked) + ")";
				OleDbCommand oleDbCommand13 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand13.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode13.Text, "0", false) != 0) & (Operators.CompareString(txtShname13.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode13.Text)) + "',13,'" + txtShname13.Text + "'," + Conversions.ToString(chk13.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate13.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound13.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate013.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound013.Text)) + "," + Conversions.ToString(chkl13.Checked) + ")";
				OleDbCommand oleDbCommand14 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand14.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode14.Text, "0", false) != 0) & (Operators.CompareString(txtShname14.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode14.Text)) + "',14,'" + txtShname14.Text + "'," + Conversions.ToString(chk14.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate14.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound14.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate014.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound014.Text)) + "," + Conversions.ToString(chkl14.Checked) + ")";
				OleDbCommand oleDbCommand15 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand15.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode15.Text, "0", false) != 0) & (Operators.CompareString(txtShname15.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode15.Text)) + "',15,'" + txtShname15.Text + "'," + Conversions.ToString(chk15.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate15.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound15.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate015.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound015.Text)) + "," + Conversions.ToString(chkl15.Checked) + ")";
				OleDbCommand oleDbCommand16 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand16.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode16.Text, "0", false) != 0) & (Operators.CompareString(txtShname16.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode16.Text)) + "',16,'" + txtShname16.Text + "'," + Conversions.ToString(chk16.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate16.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound16.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate016.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound016.Text)) + "," + Conversions.ToString(chkl16.Checked) + ")";
				OleDbCommand oleDbCommand17 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand17.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode17.Text, "0", false) != 0) & (Operators.CompareString(txtShname17.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode17.Text)) + "',17,'" + txtShname17.Text + "'," + Conversions.ToString(chk17.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate17.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound17.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate017.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound017.Text)) + "," + Conversions.ToString(chkl17.Checked) + ")";
				OleDbCommand oleDbCommand18 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand18.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode18.Text, "0", false) != 0) & (Operators.CompareString(txtShname18.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode18.Text)) + "',18,'" + txtShname18.Text + "'," + Conversions.ToString(chk18.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate18.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound18.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate018.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound018.Text)) + "," + Conversions.ToString(chkl18.Checked) + ")";
				OleDbCommand oleDbCommand19 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand19.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode19.Text, "0", false) != 0) & (Operators.CompareString(txtShname19.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode19.Text)) + "',19,'" + txtShname19.Text + "'," + Conversions.ToString(chk19.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate19.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound19.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate019.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound019.Text)) + "," + Conversions.ToString(chkl19.Checked) + ")";
				OleDbCommand oleDbCommand20 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand20.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode20.Text, "0", false) != 0) & (Operators.CompareString(txtShname20.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode20.Text)) + "',20,'" + txtShname20.Text + "'," + Conversions.ToString(chk20.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate20.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound20.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate020.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound020.Text)) + "," + Conversions.ToString(chkl20.Checked) + ")";
				OleDbCommand oleDbCommand21 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand21.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			if ((Operators.CompareString(txtCode21.Text, "0", false) != 0) & (Operators.CompareString(txtShname21.Text.Trim(), "", false) != 0))
			{
				cmdText = "Insert Into SocBillSetting (SocAccountMainId, AccIndex, AccShortName, IsGST, GSTRate, GSTRoundedupto, GSTRate0, GSTRoundedupto0, IsGSTLimit ) values ('" + Conversions.ToString(Conversion.Val(txtCode21.Text)) + "',21,'" + txtShname21.Text + "'," + Conversions.ToString(chk21.Checked) + "," + Conversions.ToString(Conversion.Val(txtRate21.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound21.Text)) + "," + Conversions.ToString(Conversion.Val(txtRate021.Text)) + "," + Conversions.ToString(Conversion.Val(txtRound021.Text)) + "," + Conversions.ToString(chkl21.Checked) + ")";
				OleDbCommand oleDbCommand22 = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				oleDbCommand22.ExecuteNonQuery();
				oleDbConnection.Close();
			}
			oleDbConnection.Close();
			Close();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName1.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode1.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode1.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName1.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName2.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode2.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode2.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName2.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName3.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode3.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode3.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName3.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect4_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName4.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode4.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode4.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName4.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect5_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName5.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode5.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode5.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName5.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect6_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName6.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode6.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode6.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName6.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect7_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName7.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode7.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode7.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName7.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect8_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName8.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode8.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode8.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName8.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect9_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName9.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode9.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode9.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName9.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect10_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName10.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode10.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode10.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName10.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect11_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName11.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode11.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode11.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName11.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect12_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName12.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode12.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode12.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName12.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect13_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName13.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode13.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode13.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName13.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect14_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName14.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode14.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode14.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName14.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect15_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName15.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode15.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode15.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName15.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect16_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName16.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode16.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode16.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName16.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect17_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName17.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode17.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode17.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName17.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect18_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName18.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode18.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode18.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName18.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect19_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName19.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode19.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode19.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName19.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect20_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName20.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode20.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode20.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName20.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void btnSelect21_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmConstantGrid.lblGridLocation.Text = "P";
		MyProject.Forms.frmConstantGrid.lblConstStat.Text = Conversions.ToString(Conversion.Val(MyProject.Forms.frmConstantGrid.lblConstStat.Text.ToString()) - 1.0);
		if (Operators.CompareString(lblName21.Text, "-", false) != 0)
		{
			Constant.SearchStr = lblAccCode21.Text;
		}
		else
		{
			Constant.SearchStr = "";
		}
		MyProject.Forms.frmAccount.ShowDialog();
		if (Constant.SearchStat & (MyProject.Forms.frmAccount.DataGridView2.SelectedRows.Count == 1))
		{
			txtCode21.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[0].Value);
			lblName21.Text = Conversions.ToString(MyProject.Forms.frmAccount.DataGridView2.CurrentRow.Cells[2].Value);
		}
		Constant.SearchStat = false;
		Constant.SearchStr = "";
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Process process = new Process();
		process.StartInfo.FileName = "Calc.exe";
		process.Start();
	}
}
