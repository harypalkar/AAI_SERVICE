using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace MauliModule7;

public class CReportBillFullPageWithReceipt21HeadNew3 : ReportClass
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	public override string ResourceName
	{
		get
		{
			return "CReportBillFullPageWithReceipt21HeadNew3.rpt";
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
			return "MauliModule7.CReportBillFullPageWithReceipt21HeadNew3.rpt";
		}
		set
		{
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section1 => ((ReportDocument)this).ReportDefinition.Sections[0];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section2 => ((ReportDocument)this).ReportDefinition.Sections[1];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section GroupHeaderSection1 => ((ReportDocument)this).ReportDefinition.Sections[2];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section3 => ((ReportDocument)this).ReportDefinition.Sections[3];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section DetailSection8 => ((ReportDocument)this).ReportDefinition.Sections[4];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection9 => ((ReportDocument)this).ReportDefinition.Sections[5];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section DetailSection10 => ((ReportDocument)this).ReportDefinition.Sections[6];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section DetailSection6 => ((ReportDocument)this).ReportDefinition.Sections[7];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection5 => ((ReportDocument)this).ReportDefinition.Sections[8];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection7 => ((ReportDocument)this).ReportDefinition.Sections[9];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section DetailSection2 => ((ReportDocument)this).ReportDefinition.Sections[10];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section DetailSection3 => ((ReportDocument)this).ReportDefinition.Sections[11];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section DetailSection4 => ((ReportDocument)this).ReportDefinition.Sections[12];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section DetailSection1 => ((ReportDocument)this).ReportDefinition.Sections[13];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section GroupFooterSection1 => ((ReportDocument)this).ReportDefinition.Sections[14];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Section GroupFooterSection4 => ((ReportDocument)this).ReportDefinition.Sections[15];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section GroupFooterSection5 => ((ReportDocument)this).ReportDefinition.Sections[16];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section4 => ((ReportDocument)this).ReportDefinition.Sections[17];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Section Section5 => ((ReportDocument)this).ReportDefinition.Sections[18];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_SocietyName => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[0];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t1 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[1];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t2 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[2];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t3 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[3];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t4 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[4];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t5 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[5];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t6 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[6];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t7 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[7];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t8 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[8];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_PBldg => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[9];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t9 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[10];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t10 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[11];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t11 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[12];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t12 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[13];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_PType => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[14];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t13 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[15];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t14 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[16];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t15 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[17];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t16 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[18];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t17 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[19];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t18 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[20];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t19 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[21];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t20 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[22];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t21 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[23];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t22 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[24];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t23 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[25];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t24 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[26];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t25 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[27];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t26 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[28];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_t27 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[29];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_t28 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[30];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_RctFrom => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[31];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_RctTo => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[32];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_tbold1 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[33];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_tbold2 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[34];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_tbold3 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[35];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_tbold4 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[36];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_tbold5 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[37];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_tbold6 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[38];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_tbold7 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[39];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_tbold8 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[40];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_tbold9 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[41];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_tbold10 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[42];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_tbold11 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[43];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_tbold12 => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[44];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_printbreceipt => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[45];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_ReceiptName => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[46];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_PrintQRcode => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[47];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_QRcodepath => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[48];

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IParameterField Parameter_PrintSign => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[49];

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IParameterField Parameter_Signpath => (IParameterField)(object)((ReportDocument)this).DataDefinition.ParameterFields[50];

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

	public CReportBillFullPageWithReceipt21HeadNew3()
	{
		__ENCAddToList(this);
	}
}
