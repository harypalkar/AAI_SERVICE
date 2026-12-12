using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace MauliModule7;

public class CReportBillRegister21headWithName : ReportClass
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	public override string ResourceName
	{
		get
		{
			return "CReportBillRegister21headWithName.rpt";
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
			return "MauliModule7.CReportBillRegister21headWithName.rpt";
		}
		set
		{
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section1 => ((ReportDocument)this).ReportDefinition.Sections[0];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section Section2 => ((ReportDocument)this).ReportDefinition.Sections[1];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section PageHeaderSection1 => ((ReportDocument)this).ReportDefinition.Sections[2];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section PageHeaderSection2 => ((ReportDocument)this).ReportDefinition.Sections[3];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section PageHeaderSection3 => ((ReportDocument)this).ReportDefinition.Sections[4];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section Section3 => ((ReportDocument)this).ReportDefinition.Sections[5];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection1 => ((ReportDocument)this).ReportDefinition.Sections[6];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection2 => ((ReportDocument)this).ReportDefinition.Sections[7];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section DetailSection3 => ((ReportDocument)this).ReportDefinition.Sections[8];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection4 => ((ReportDocument)this).ReportDefinition.Sections[9];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section Section4 => ((ReportDocument)this).ReportDefinition.Sections[10];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section ReportFooterSection2 => ((ReportDocument)this).ReportDefinition.Sections[11];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section ReportFooterSection1 => ((ReportDocument)this).ReportDefinition.Sections[12];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section ReportFooterSection3 => ((ReportDocument)this).ReportDefinition.Sections[13];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section Section5 => ((ReportDocument)this).ReportDefinition.Sections[14];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_SocietyName => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[0];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_TitleLine1 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[1];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_FYEAR => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[2];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_PeriodDateTo => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[3];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_PeriodDateFrom => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[4];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H1 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[5];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H2 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[6];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H3 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[7];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H4 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[8];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H5 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[9];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H6 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[10];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H7 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[11];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H8 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[12];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H9 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[13];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H10 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[14];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H11 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[15];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H12 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[16];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H13 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[17];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H14 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[18];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H15 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[19];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H16 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[20];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H17 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[21];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H18 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[22];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H19 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[23];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H20 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[24];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H21 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[25];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H22 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[26];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H23 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[27];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H24 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[28];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H25 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[29];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_H26 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[30];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_H27 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[31];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_PNarration => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[32];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_vArea => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[33];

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

	public CReportBillRegister21headWithName()
	{
		__ENCAddToList(this);
	}
}
