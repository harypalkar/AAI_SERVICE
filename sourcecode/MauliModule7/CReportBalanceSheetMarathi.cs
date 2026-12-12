using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace MauliModule7;

public class CReportBalanceSheetMarathi : ReportClass
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	public override string ResourceName
	{
		get
		{
			return "CReportBalanceSheetMarathi.rpt";
		}
		set
		{
		}
	}

	public override bool NewGenerator
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public override string FullResourceName
	{
		get
		{
			return "MauliModule7.CReportBalanceSheetMarathi.rpt";
		}
		set
		{
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section Section1 => ((ReportDocument)this).ReportDefinition.Sections[0];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section2 => ((ReportDocument)this).ReportDefinition.Sections[1];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section PageHeaderSection2 => ((ReportDocument)this).ReportDefinition.Sections[2];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection2 => ((ReportDocument)this).ReportDefinition.Sections[3];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section4 => ((ReportDocument)this).ReportDefinition.Sections[4];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section ReportFooterSection2 => ((ReportDocument)this).ReportDefinition.Sections[5];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section5 => ((ReportDocument)this).ReportDefinition.Sections[6];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_SocietyName => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[0];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_TitleLine1 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[1];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_PeriodDateTo => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[2];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_FYEAR => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[3];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_RType => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[4];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_AuthoName => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[5];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_AuthoAmt => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[6];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L1 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[7];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_L2 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[8];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L3 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[9];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L4 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[10];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L5 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[11];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_L6 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[12];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_L1Bold => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[13];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L2Bold => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[14];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L3Bold => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[15];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L4Bold => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[16];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_L5Bold => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[17];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_L6Bold => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[18];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_LPrint => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[19];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_PrevDate => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[20];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_CurrDate => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[21];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_PrintDate => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[22];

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

	public CReportBalanceSheetMarathi()
	{
		__ENCAddToList(this);
	}
}
